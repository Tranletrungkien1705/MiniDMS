using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 10 (happy + negative 400/404/409 + partial PUT anti-wipe cho đủ 8 cụm port 1:1):
/// 1. DlrContractCancelController (Dlr_ContractCancel)
/// 2. DlrCtrCancelMinutesController (DMS40_DlrCtr_CancelMinutes)
/// 3. DlrCAController (Dlr_CA)
/// 4. DlrStorageLocalController (Dlr_StorageLocal)
/// 5. DLSDealerCustomerController (DLS_DealerCustomer)
/// 6. StoRearrangeCBController (Sto_RearrangeCB)
/// 7. StoTranspReqDTController (Sto_TranspReq_DongThung)
/// 8. PmtTransportInsController (Pmt_TransportIns)
/// </summary>
public class Wave10Tests
{
    private static (
        AppDbContext db,
        IDlrContractCancelService cancelSvc,
        IDlrCtrCancelMinutesService minutesSvc,
        IDlrCAService caSvc,
        IDlrStorageLocalService storageLocalSvc,
        IDlsDealerCustomerService custSvc,
        IStoRearrangeCBService rearrangeCBSvc,
        IStoTranspReqDTService transpReqDTSvc,
        IPmtTransportInsService transportInsSvc,
        SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        db.SaveChanges();

        return (
            db,
            new DlrContractCancelService(db),
            new DlrCtrCancelMinutesService(db),
            new DlrCAService(db),
            new DlrStorageLocalService(db),
            new DlsDealerCustomerService(db),
            new StoRearrangeCBService(db),
            new StoTranspReqDTService(db),
            new PmtTransportInsService(db),
            conn
        );
    }

    [Fact]
    public async Task DlrContractCancel_And_DlrCtrCancelMinutes_Workflow_And_Negative()
    {
        var (db, cancelSvc, minutesSvc, _, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            // 1. Dlr_ContractCancel: RC5 bắt buộc Remark (400)
            var exRc5 = await Assert.ThrowsAsync<CarDomainException>(() => cancelSvc.CreateDLAsync(new DlrContractCancelCreateReq
            {
                ContractCNo = "2606DNH99001",
                DealerCode = "VS058",
                Cars = [new DlrContractCancelCarInput { DlrContractNo = "HD-BL-99", CtrCarId = "CC-99", CtrCTDNo = "LYDO-RC5", CtrCType = "RC5", Remark = "" }]
            }, "dlr"));
            Assert.Equal("ErridNDMSSales.Dlr_ContractCancel_Save_RemarkInvalid", exRc5.ErrorCode);

            var createdCancel = await cancelSvc.CreateDLAsync(new DlrContractCancelCreateReq
            {
                ContractCNo = "2606DNH99001",
                DealerCode = "VS058",
                DealerName = "Hyundai BD",
                Remark = "Huy theo yeu cau",
                Cars = [new DlrContractCancelCarInput { DlrContractNo = "HD-BL-99", CtrCarId = "CC-99", CtrCTDNo = "LYDO-RC5", CtrCType = "RC5", Remark = "Khach doi mau", ModelCode = "BN7I-CKD" }]
            }, "dlr");
            Assert.Equal("A", createdCancel.ContractCancelStatus);
            Assert.Single(createdCancel.Cars);
            Assert.Single(createdCancel.Details);

            // Tạo lại khi đã A -> 409
            var exApproved = await Assert.ThrowsAsync<CarDomainException>(() => cancelSvc.CreateDLAsync(new DlrContractCancelCreateReq
            {
                ContractCNo = "2606DNH99001",
                DealerCode = "VS058",
                Cars = [new DlrContractCancelCarInput { DlrContractNo = "HD-BL-99", CtrCarId = "CC-99", CtrCTDNo = "LYDO-01" }]
            }, "dlr"));
            Assert.Equal("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidContractCancelStatus", exApproved.ErrorCode);
            Assert.Equal(409, exApproved.StatusCode);

            // Search IN + LIKE
            var foundCancel = await cancelSvc.SearchAsync(new DlrContractCancelSearchFilter { DealerCode = "VS058,VS059", CtrCarId = "CC-9" });
            Assert.Equal(1, foundCancel.TotalCount);

            // 2. DMS40_DlrCtr_CancelMinutes: Seed CtDealerContract đã ký (S) để kiểm chứng đồng bộ khi Approve2HQ
            db.CtDealerContracts.Add(new CtDealerContract
            {
                DlrCtrNo = "HD-DL-W10-01",
                DealerCode = "VS058",
                DCPType = CtDealerContractConst.DcpType.DepositAndGuarantee,
                DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Signed,
                DlrSignStatus = CtDealerContractConst.SignStatus.Approved,
                HTCSignStatus = CtDealerContractConst.SignStatus.Approved2
            });
            await db.SaveChangesAsync();

            var bb = await minutesSvc.CreateDLAsync(new DlrCtrCancelMinutesCreateReq
            {
                CancelMinutesNo = "2606BBH99001",
                DlrCtrNo = "HD-DL-W10-01",
                DealerCode = "VS058",
                Remark = "BB huy test"
            }, "dlr");
            Assert.Equal("NS", bb.CancelMinutesStatus);

            // Negative: file không phải .pdf -> 400
            var exPdf = await Assert.ThrowsAsync<CarDomainException>(() => minutesSvc.ApproveDLAsync("2606BBH99001", "signed.docx", "dlr"));
            Assert.Equal("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_DlrApprove_Input_InvalidFileType", exPdf.ErrorCode);

            bb = await minutesSvc.ApproveDLAsync("2606BBH99001", "bb-dl.pdf", "dlr");
            Assert.Equal("A", bb.DlrSignCcMnStatus);

            bb = await minutesSvc.Approve1HQAsync("2606BBH99001", "hq1");
            Assert.Equal("A1", bb.HTCSignCcMnStatus);

            // Negative: xóa khi đã duyệt -> 409
            var exDel = await Assert.ThrowsAsync<CarDomainException>(() => minutesSvc.DeleteDLAsync("2606BBH99001", "dlr"));
            Assert.Equal("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", exDel.ErrorCode);

            bb = await minutesSvc.Approve2HQAsync("2606BBH99001", "bb-htc.pdf", "hq2");
            Assert.Equal("A2", bb.HTCSignCcMnStatus);
            Assert.Equal("S", bb.CancelMinutesStatus);

            var updatedCtr = await db.CtDealerContracts.AsNoTracking().FirstAsync(c => c.DlrCtrNo == "HD-DL-W10-01");
            Assert.Equal(CtDealerContractConst.DlrCtrStatus.Cancel, updatedCtr.DlrCtrStatus);
            Assert.Equal("2606BBH99001", updatedCtr.CancelMinutesNo);

            // JSON cycle check
            var json = JsonSerializer.Serialize(createdCancel);
            Assert.Contains("2606DNH99001", json);
        }
    }

    [Fact]
    public async Task DlrCA_DlrStorageLocal_And_DlsDealerCustomer_CRUD_AntiWipe_Negative()
    {
        var (db, _, _, caSvc, stoSvc, custSvc, _, _, _, conn) = NewEnv();
        using (conn)
        {
            // 1. Dlr_CA + CheckESign + Anti-wipe
            var ca = await caSvc.CreateAsync(new DlrCACreateReq
            {
                AutoId = "CA-W10-01",
                DealerCode = "VS058",
                CAIssuer = "VNPT-CA",
                CASubject = "CN=Hyundai BD"
            }, "admin");
            Assert.Equal("1", ca.FlagActive);

            var esignOk = await caSvc.CheckESignAsync(new DlrCACheckESignReq { DealerCode = "VS058", CAIssuer = "VNPT-CA", CASubject = "CN=Hyundai BD" });
            Assert.Equal("CA-W10-01", esignOk.AutoId);

            // Partial PUT chỉ đổi FlagActive=0, không wipe CAIssuer/CASubject
            ca = await caSvc.UpdateAsync("CA-W10-01", new DlrCAUpdateReq { FlagActive = "0" }, "admin");
            Assert.Equal("VNPT-CA", ca.CAIssuer);
            Assert.Equal("CN=Hyundai BD", ca.CASubject);
            Assert.Equal("0", ca.FlagActive);

            var exCaInactive = await Assert.ThrowsAsync<CarDomainException>(() => caSvc.CheckESignAsync(new DlrCACheckESignReq { DealerCode = "VS058", CAIssuer = "VNPT-CA", CASubject = "CN=Hyundai BD" }));
            Assert.Equal("ErridNDMSSales.Dlr_CA_CheckDB_FlagActiveNotMatched", exCaInactive.ErrorCode);

            // 2. Dlr_StorageLocal + Anti-wipe + composite key
            var sto = await stoSvc.CreateAsync(new DlrStorageLocalCreateReq
            {
                StorageCode = "KHO-W10",
                StorageName = "Kho Showroom W10",
                DealerCode = "VS058",
                DealerName = "Hyundai BD"
            }, "admin");
            sto = await stoSvc.UpdateAsync("KHO-W10", "VS058", new DlrStorageLocalUpdateReq { FlagActive = "0" }, "admin");
            Assert.Equal("Kho Showroom W10", sto.StorageName);
            Assert.Equal("Hyundai BD", sto.DealerName);
            Assert.Equal("0", sto.FlagActive);

            var exFlag = await Assert.ThrowsAsync<CarDomainException>(() => stoSvc.UpdateAsync("KHO-W10", "VS058", new DlrStorageLocalUpdateReq { FlagActive = "9" }, "admin"));
            Assert.Equal("ErridNDMSSales.Dlr_StorageLocal_Update_FlagActiveInvalid", exFlag.ErrorCode);

            // 3. DLS_DealerCustomer + Validation + ExistDeal guard + Anti-wipe
            var exSpecialId = await Assert.ThrowsAsync<CarDomainException>(() => custSvc.CreateAsync(new DlsDealerCustomerCreateReq
            {
                DealerCode = "VS058",
                FullName = "Nguyen Van A",
                Gender = "M",
                PhoneNo = "0909888777",
                Address = "123 Le Loi",
                ProvinceCode = "74",
                DistrictCode = "718",
                CustomerBaseCode = "WALKIN",
                IDCardNo = "079-090-111"
            }, "dlr"));
            Assert.Equal("ErridNDMSSales.DLSDealerCustomer_Create_Input_IDCardNoContainSpecialCharacter", exSpecialId.ErrorCode);

            var cust = await custSvc.CreateAsync(new DlsDealerCustomerCreateReq
            {
                CustomerCode = "2606KH99001",
                DealerCode = "VS058",
                FullName = "Tran Thi B",
                Gender = "F",
                PhoneNo = "0909888777",
                Address = "123 Le Loi",
                ProvinceCode = "74",
                DistrictCode = "718",
                CustomerBaseCode = "WALKIN",
                IDCardNo = "079090111222",
                Email = "b@example.com"
            }, "dlr");

            // Partial PUT chỉ đổi PhoneNo
            cust = await custSvc.UpdateAsync("2606KH99001", new DlsDealerCustomerUpdateReq { PhoneNo = "0909111333" }, "dlr");
            Assert.Equal("Tran Thi B", cust.FullName);
            Assert.Equal("b@example.com", cust.Email);
            Assert.Equal("0909111333", cust.PhoneNo);

            // Tạo DlsDeal gắn với khách hàng -> chặn Delete (409)
            db.DlsDeals.Add(new DlsDeal { DealNo = "DEAL-W10-01", DealerCode = "VS058", CustomerCodeBuyer = "2606KH99001" });
            await db.SaveChangesAsync();

            var exInUse = await Assert.ThrowsAsync<CarDomainException>(() => custSvc.DeleteAsync("2606KH99001"));
            Assert.Equal("ErridNDMSSales.DLS_DealerCustomer_Delete_CustomerInUse", exInUse.ErrorCode);
            Assert.Equal(409, exInUse.StatusCode);
        }
    }

    [Fact]
    public async Task StoRearrangeCB_StoTranspReqDT_And_PmtTransportIns_FullWorkflow()
    {
        var (db, _, _, _, _, _, rearrangeCBSvc, transpReqDTSvc, transportInsSvc, conn) = NewEnv();
        using (conn)
        {
            // Seed StoCBReq đã duyệt (A) cho CB-01 (guard W10)
            db.StoCBReqs.Add(new StoCBReq
            {
                CBReqNo = "CB-01",
                CBReqStatus = StoCBReqConst.Status.Approved,
                Details = [new StoCBReqDetail { CBReqNo = "CB-01", VIN = "RLUW1000000000001", CBReqDtlStatus = StoCBReqConst.Status.Approved }]
            });
            await db.SaveChangesAsync();

            // 1. Sto_RearrangeCB: ngày bắt đầu > ngày kết thúc -> 400, khác kho đến -> 400
            var exStoTo = await Assert.ThrowsAsync<CarDomainException>(() => rearrangeCBSvc.CreateHQAsync(new StoRearrangeCBCreateReq
            {
                StoRearCBNo = "2606DCB99000",
                Details =
                [
                    new StoRearrangeCBDtlInput { VIN = "RLUW1000000000001", CBReqNo = "CB-01", StorageCodeTo = "KHO-DT" },
                    new StoRearrangeCBDtlInput { VIN = "RLUW1000000000002", CBReqNo = "CB-01", StorageCodeTo = "KHO-KHAC" }
                ]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.StorageRearCBCreate_StorageCodeToInvalid", exStoTo.ErrorCode);

            var exDate = await Assert.ThrowsAsync<CarDomainException>(() => rearrangeCBSvc.CreateHQAsync(new StoRearrangeCBCreateReq
            {
                StoRearCBNo = "2606DCB99001",
                Details = [new StoRearrangeCBDtlInput { VIN = "RLUW1000000000001", CBReqNo = "CB-01", StorageCodeTo = "KHO-DT", ExpectedStartDate = DateTime.Today.AddDays(5), ExpectedEndDate = DateTime.Today }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.StorageRearCBCreate_InvalidRearrangeEndDate", exDate.ErrorCode);

            var rcb = await rearrangeCBSvc.CreateHQAsync(new StoRearrangeCBCreateReq
            {
                StoRearCBNo = "2606DCB99001",
                Remark = "DC dong thung W10",
                Details = [new StoRearrangeCBDtlInput { VIN = "RLUW1000000000001", CBReqNo = "CB-01", StorageCodeFrom = "KHO-NB", StorageCodeTo = "KHO-DT", LoaiThung = "THUNG-MUI-BAT" }]
            }, "hq");
            Assert.Equal("P", rcb.RearCBStatus);

            var dtlUpd = await rearrangeCBSvc.DetailUpdateHQAsync("2606DCB99001", new StoRearrangeCBDetailUpdateReq
            {
                VIN = "RLUW1000000000001",
                Remark = "Da cap nhat lich"
            }, "hq");
            Assert.Equal("THUNG-MUI-BAT", dtlUpd.LoaiThung);
            Assert.Equal("Da cap nhat lich", dtlUpd.Remark);

            // Negative StoTranspReqDT: tạo YCVT khi Sto_RearrangeCB chưa duyệt A -> 409
            var exNotAppr = await Assert.ThrowsAsync<CarDomainException>(() => transpReqDTSvc.CreateHQAsync(new StoTranspReqDTCreateReq
            {
                TranspReqNo = "2606VTDT99000",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDTDtlInput { VIN = "RLUW1000000000001", RefOrdNo = "2606DCB99001" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_RearCBStatusNotMatched", exNotAppr.ErrorCode);
            Assert.Equal(409, exNotAppr.StatusCode);

            rcb = await rearrangeCBSvc.ApproveHQAsync("2606DCB99001", "hq");
            Assert.Equal("A", rcb.RearCBStatus);

            // 2. StoTranspReqDT (STORAGEREARRCB): Negative empty TransporterCode (400), Approve not found (404), Happy workflow
            var exNoTrans = await Assert.ThrowsAsync<CarDomainException>(() => transpReqDTSvc.CreateHQAsync(new StoTranspReqDTCreateReq
            {
                TranspReqNo = "2606VTDT99000",
                TransporterCode = "",
                Details = [new StoTranspReqDTDtlInput { VIN = "RLUW1000000000001", RefOrdNo = "2606DCB99001" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTransporterCode", exNoTrans.ErrorCode);

            var exDt404 = await Assert.ThrowsAsync<CarDomainException>(() => transpReqDTSvc.ApproveHQAsync("NO-SUCH-VTDT", "hq"));
            Assert.Equal(404, exDt404.StatusCode);

            var ycvt = await transpReqDTSvc.CreateHQAsync(new StoTranspReqDTCreateReq
            {
                TranspReqNo = "2606VTDT99001",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDTDtlInput { VIN = "RLUW1000000000001", RefOrdNo = "2606DCB99001" }]
            }, "hq");
            Assert.Equal(StoTranspReqConst.TranspReqType.StorageRearrCB, ycvt.TranspReqType);
            Assert.Equal("THUNG-MUI-BAT", ycvt.Details[0].SCDLoaiThung);

            // Negative: Reject Sto_RearrangeCB khi đang có YCVT đóng thùng hiệu lực -> 409
            var exRejectRcb = await Assert.ThrowsAsync<CarDomainException>(() => rearrangeCBSvc.RejectHQAsync("2606DCB99001", "huy", "hq"));
            Assert.Equal("ErridNDMSSales.StorageRearCBApprove_ExistSto_TranspReq", exRejectRcb.ErrorCode);

            ycvt = await transpReqDTSvc.ApproveHQAsync("2606VTDT99001", "hq");
            Assert.Equal("A", ycvt.TranspReqStatus);
            var bbgn = await transpReqDTSvc.LoadForBBGNHQAsync("2606VTDT99001", "RLUW1000000000001");
            Assert.Single(bbgn.Details);

            // 3. Pmt_TransportIns: Negative cost < 0 -> 400, CRUD + state machine P -> A1 -> A2 -> TCMS Sign -> HTV Sign (F)
            var exCost = await Assert.ThrowsAsync<CarDomainException>(() => transportInsSvc.CreateHQAsync(new PmtTransportInsCreateReq
            {
                TransportInsNo = "2606BHVC99001",
                PmtMonth = "2026-06",
                Details = [new PmtTransportInsDtlInput { VIN = "RLUW1000000000001", TransportCost = -100m }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_TransportIns_Save_InvalidTransportCost", exCost.ErrorCode);

            var ins = await transportInsSvc.CreateHQAsync(new PmtTransportInsCreateReq
            {
                TransportInsNo = "2606BHVC99001",
                PmtMonth = "2026-06",
                Remark = "BHVC W10",
                Details = [new PmtTransportInsDtlInput { VIN = "RLUW1000000000001", TransportCost = 2_000_000m, InsuranceCost = 500_000m, DelayPenaty = 0m }]
            }, "hq");
            Assert.Equal(2_500_000m, ins.TotalAmount);
            Assert.Equal(2_700_000m, ins.TotalAmountVAT);

            // Partial PUT anti-wipe
            ins = await transportInsSvc.UpdateHQAsync("2606BHVC99001", new PmtTransportInsUpdateReq { Remark = "BHVC W10 Updated" }, "hq");
            Assert.Equal("2026-06", ins.PmtMonth);
            Assert.Single(ins.Details);

            ins = await transportInsSvc.Approve1HQAsync("2606BHVC99001", "hq1");
            Assert.Equal("A1", ins.TransportInsStatus);
            ins = await transportInsSvc.Approve2HQAsync("2606BHVC99001", "hq2");
            Assert.Equal("A2", ins.TransportInsStatus);

            // Negative: HTV sign trước TCMS sign -> 409
            var exHtvEarly = await Assert.ThrowsAsync<CarDomainException>(() => transportInsSvc.HTVApproveAndSignHQAsync("2606BHVC99001", "htv.pdf", "htv"));
            Assert.Equal("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", exHtvEarly.ErrorCode);

            ins = await transportInsSvc.TCMSApproveAndSignHQAsync("2606BHVC99001", "tcms.pdf", "tcms");
            Assert.Equal("A", ins.TCMSSignStatus);
            ins = await transportInsSvc.HTVApproveAndSignHQAsync("2606BHVC99001", "htv.pdf", "htv");
            Assert.Equal("A", ins.HTVSignStatus);
            Assert.Equal("F", ins.TransportInsStatus);

            // JSON cycle check trên 3 entity có Details
            Assert.Contains("2606DCB99001", JsonSerializer.Serialize(rcb));
            Assert.Contains("2606VTDT99001", JsonSerializer.Serialize(ycvt));
            Assert.Contains("2606BHVC99001", JsonSerializer.Serialize(ins));
        }
    }
}
