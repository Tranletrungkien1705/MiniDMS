using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 5:
/// - Vá 5 điểm AUDIT_FIX_QUEUE_MiniDMS_W4 (Car_DeliveryOrder &amp; Sto_TranspReq)
/// - 4 cụm mới: Ord_SalesOrderRoot, CT_DealerContract, Sto_DlvMinutes, Req_RequestInvoice
/// </summary>
public class Wave5Tests
{
    private static (
        AppDbContext db,
        ICarVinService vinSvc,
        ICarCarService carSvc,
        ICarDeliveryOrderService lxxSvc,
        IStoTranspReqService ycvtSvc,
        IOrdSalesOrderRootService sorSvc,
        ICtDealerContractService ctrSvc,
        IStoDlvMinutesService bbgnSvc,
        IReqRequestInvoiceService invSvc,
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
            new CarVinService(db),
            new CarCarService(db),
            new CarDeliveryOrderService(db),
            new StoTranspReqService(db),
            new OrdSalesOrderRootService(db),
            new CtDealerContractService(db),
            new StoDlvMinutesService(db),
            new ReqRequestInvoiceService(db),
            conn
        );
    }

    private static async Task SeedCarAndVinAsync(ICarVinService vinSvc, ICarCarService carSvc, string vin, string carId)
    {
        await vinSvc.CreateAsync(new CarVin
        {
            VIN = vin,
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ActualSpec = "BN7I-STD-01",
            ColorCode = "W3H/BLK",
            EngineNo = "ENG-" + carId,
            VINYear = "2026",
            StorageCodeInit = "KHO-NB",
            StorageCodeCurrent = "KHO-NB",
            CQStartDate = DateTime.Today.AddDays(-3),
            DocumentsStatus = "A",
            FlagisHTC = "1"
        }, "seed");

        await carSvc.CreateAsync(new CarCar
        {
            CarId = carId,
            DealerCode = "VS058",
            SOCode = "SO-2026-001",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            SpecDescription = "Accent 1.5 AT",
            ColorCode = "W3H/BLK",
            AssemblyStatus = "CKD",
            VIN = vin,
            FlagMapVIN = "1",
            FlagAllowChangeVIN = "1",
            UnitPriceInit = 520_000_000m,
            UnitPriceActual = 515_000_000m,
            PaymentStatus = "F", // đủ 100% thanh toán → qua guard Approve2 LXX
            DeliveryStatus = "P",
            FlagActive = "1"
        }, "seed");
    }

    [Fact]
    public async Task Wave4_AuditQueue_All5Fixes_Verified()
    {
        var (db, vinSvc, carSvc, lxxSvc, ycvtSvc, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880001", "CAR-W4-01");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880002", "CAR-W4-02");

            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX88001",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-W4-01" }]
            }, "hq");

            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX88002",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-W4-02" }]
            }, "hq");
            await lxxSvc.Approve1ConfirmHQAsync("2612LXX88002", "hq_checker1");
            var a2 = await lxxSvc.Approve2ConfirmHQAsync("2612LXX88002", "hq_checker2");

            // Fix #2: Approve2 không tự gán sớm DeliveryOutDate
            Assert.Null(a2.Details[0].DeliveryOutDate);

            // Fix #1: DeliveryOrderStatus hỗ trợ IN (P,A2)
            var inRes = await lxxSvc.SearchAsync(new CarDeliveryOrderSearchFilter { DeliveryOrderStatus = "P,A2" });
            Assert.Equal(2, inRes.TotalCount);

            // Fix #4: Tạo YCVT ở trạng thái P, sau đó gán DeliveryOutDate != null → ApproveHQ bị chặn
            var ycvt = await ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT88002",
                DealerCode = "VS058",
                TransporterCode = "TCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST880002", CarId = "CAR-W4-02", RefOrdNo = "2612LXX88002" }]
            }, "hq");

            var dtl = await db.CarDeliveryOrderDetails.FirstAsync(d => d.DeliveryOrderNo == "2612LXX88002");
            dtl.DeliveryOutDate = DateTime.Today;
            await db.SaveChangesAsync();

            var exAppr = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.ApproveHQAsync(ycvt.TranspReqNo, "hq"));
            Assert.Equal("ErridNDMSSales.Sto_TranspReq_Approve_InvalidDeliveryDtlStatus_OrInvalidDate_XuatXe", exAppr.ErrorCode);

            var exCreate = await Assert.ThrowsAsync<CarDomainException>(() => ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT88003",
                DealerCode = "VS058",
                TransporterCode = "OTHERTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST880002", CarId = "CAR-W4-02", RefOrdNo = "2612LXX88002" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_TransportReq_Create_InvalidDeliveryDtlStatus_orInvalidDate", exCreate.ErrorCode);

            // Fix #3: StoTranspReq Search IN trên TransporterCode, RefOrdNo, CarId + TranspReqType mặc định CARTRANSPORT
            var ycvtSearch = await ycvtSvc.SearchAsync(new StoTranspReqSearchFilter
            {
                TransporterCode = "TCTRANS,VT2",
                RefOrdNo = "2612LXX88002,OTHER",
                CarId = "CAR-W4-02,OTHER"
            });
            Assert.Equal(1, ycvtSearch.TotalCount);
        }
    }

    [Fact]
    public async Task OrdSalesOrderRoot_Guards_Workflow_PartialPut_And_Export()
    {
        var (_, _, _, _, _, sorSvc, _, _, _, conn) = NewEnv();
        using (conn)
        {
            // Plan order requires SPCode == CSC
            var exSp = await Assert.ThrowsAsync<CarDomainException>(() => sorSvc.CreateDLAsync(new OrdSalesOrderRootCreateReq
            {
                SORCode = "2612SOP00001",
                SOType = "P",
                DealerCode = "VS058",
                SPCode = "NG",
                MonthOrder = "2026-12",
                Details = [new OrdSalesOrderRootDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", UnitPriceInit = 500_000_000m, RequestedQuantity = 2 }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidSPCode", exSp.ErrorCode);

            var created = await sorSvc.CreateDLAsync(new OrdSalesOrderRootCreateReq
            {
                SORCode = "2612SOP00001",
                SOType = "P",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                SPCode = "CSC",
                MonthOrder = "2026-12",
                AreaCode = "MN",
                Details = [new OrdSalesOrderRootDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", UnitPriceInit = 500_000_000m, RequestedQuantity = 4 }]
            }, "dl");
            Assert.Equal("2027-01", created.ProductionMonth);
            Assert.Equal("2027-02", created.ExpectedMonth);

            // Partial PUT updates HTCStaffInCharge without wiping AreaCode/DealerName
            var patched = await sorSvc.UpdateDLAsync("2612SOP00001", new OrdSalesOrderRootUpdateReq { HTCStaffInCharge = "Lan Anh" }, "dl");
            Assert.Equal("Lan Anh", patched.HTCStaffInCharge);
            Assert.Equal("MN", patched.AreaCode);
            Assert.Equal("Hyundai Bình Dương", patched.DealerName);

            // Cancel1HQ rejects SOType=P
            var exCancel = await Assert.ThrowsAsync<CarDomainException>(() => sorSvc.Cancel1HQAsync("2612SOP00001", "hq"));
            Assert.Equal("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Cancel1_InvalidSOType", exCancel.ErrorCode);

            // Approve1HQ → FinishHQ
            var appr = await sorSvc.Approve1HQAsync("2612SOP00001", new OrdSalesOrderRootApproveReq
            {
                Details = [new OrdSalesOrderRootApproveItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", ApprovedQuantity = 3, ApprovedDate = DateTime.Today }]
            }, "hq");
            Assert.Equal("A", appr.SORStatus);
            Assert.Equal(1, appr.Details[0].QtyRemain);

            var fin = await sorSvc.FinishHQAsync("2612SOP00001", "hq");
            Assert.Equal("F", fin.SORStatus);
            Assert.Equal(1, fin.Details[0].UnApprovedQuantityTotal);

            var xlsx = await sorSvc.ExportExcelAsync(new OrdSalesOrderRootSearchFilter());
            Assert.True(xlsx.Length > 100);
        }
    }

    [Fact]
    public async Task CtDealerContract_Workflow_BankGuard_AdjustParent_And_PartialPut()
    {
        var (_, vinSvc, carSvc, _, _, _, ctrSvc, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST770001", "CAR-CTR-01");

            // Create 100% contract → test BankCodeMD guard
            var c100 = await ctrSvc.CreateDLAsync(new CtDealerContractCreateReq
            {
                DlrCtrNo = "HD-2612-00100",
                DealerCode = "VS058",
                DCPType = "100",
                Remark = "Hợp đồng trả thẳng",
                Details = [new CtDealerContractDetailInputItem { CarId = "CAR-CTR-01", OriginNo = "TK-100", ProductionYear = "2026", UnitPrice = 515_000_000m }]
            }, "dl");
            Assert.Equal(100m, c100.DepositPercent);
            Assert.Equal(0m, c100.GuaranteePercent);

            // Partial PUT updates Remark without wiping DCPType
            var patched = await ctrSvc.UpdateDLAsync("HD-2612-00100", new CtDealerContractUpdateReq { Remark = "Ghi chú mới" }, "dl");
            Assert.Equal("100", patched.DCPType);
            Assert.Equal("Ghi chú mới", patched.Remark);

            await ctrSvc.ApproveDLAsync("HD-2612-00100", new CtDealerContractApproveFileReq("HD_2612_00100_DL_Signed.pdf", null), "dl");
            await ctrSvc.Approve1HQAsync("HD-2612-00100", null, "hq1");
            var signed = await ctrSvc.Approve2HQAsync("HD-2612-00100", new CtDealerContractApproveFileReq("HD_2612_00100_HTC_Signed.pdf", null), "hq2");
            Assert.Equal("S", signed.DlrCtrStatus);
            Assert.Equal("HD-2612-00100", (await carSvc.GetByCarIdAsync("CAR-CTR-01"))!.Car.DlrCtrNo);

            // Guard: không gán NH bảo lãnh cho HĐ 100%
            var exBank100 = await Assert.ThrowsAsync<CarDomainException>(() => ctrSvc.UpdateBankCodeDLAsync("HD-2612-00100", new CtDealerContractBankReq("TCB", "Techcombank"), "dl"));
            Assert.Equal("ErridNDMSSales.DMS40_CT_DealerContract_UpdateBankCodeMD_InvalidDCPType100", exBank100.ErrorCode);

            // Điều chỉnh hợp đồng → khi Approve2, HĐ gốc chuyển AJ
            var adj = await ctrSvc.CreateAdjustHQAsync(new CtDealerContractCreateReq
            {
                DlrCtrNo = "HD-2612-00100-DC1",
                DlrCtrNoParent = "HD-2612-00100",
                DealerCode = "VS058",
                DCPType = "TTBL",
                Details = [new CtDealerContractDetailInputItem { CarId = "CAR-CTR-01", OriginNo = "TK-100", ProductionYear = "2026", UnitPrice = 510_000_000m }]
            }, "hq");
            Assert.Equal("1", adj.FlagDlrCtrAdjust);

            await ctrSvc.ApproveDLAsync("HD-2612-00100-DC1", new CtDealerContractApproveFileReq("HD_2612_00100_DC1_DL.pdf", null), "dl");
            await ctrSvc.Approve1HQAsync("HD-2612-00100-DC1", null, "hq1");
            await ctrSvc.Approve2HQAsync("HD-2612-00100-DC1", new CtDealerContractApproveFileReq("HD_2612_00100_DC1_HTC.pdf", null), "hq2");

            var parentAfter = await ctrSvc.GetByDlrCtrNoAsync("HD-2612-00100");
            Assert.Equal("AJ", parentAfter!.DlrCtrStatus);
        }
    }

    [Fact]
    public async Task StoDlvMinutes_And_ReqRequestInvoice_Lifecycle_Verified()
    {
        var (_, vinSvc, carSvc, lxxSvc, ycvtSvc, _, _, bbgnSvc, invSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST660001", "CAR-BBGN-01");
            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX66001",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-BBGN-01" }]
            }, "hq");
            await lxxSvc.Approve1ConfirmHQAsync("2612LXX66001", "hq_checker1");
            await lxxSvc.Approve2ConfirmHQAsync("2612LXX66001", "hq_checker2");

            await ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT66001",
                DealerCode = "VS058",
                TransporterCode = "TCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST660001", CarId = "CAR-BBGN-01", RefOrdNo = "2612LXX66001" }]
            }, "hq");
            await ycvtSvc.ApproveHQAsync("2612YCVT66001", "hq");

            // CreateHQ BBGN → ApproveHQ → UpdateAfterApproveHQ → UpdateFeeHQ → ConfirmDL (side-effect CarCar.DeliveryStatus=F)
            var bbgn = await bbgnSvc.CreateHQAsync(new StoDlvMinutesCreateReq
            {
                DlvMnNo = "2612BBGN66001",
                DealerCode = "VS058",
                VIN = "RLUGT41DBST660001",
                RefOrdNo = "2612LXX66001",
                TranspReqNo = "2612YCVT66001",
                TransporterCode = "TCTRANS",
                PlateNo = "30H-666.88",
                DriverId = "037090006666",
                DlvStartDate = DateTime.Today.AddDays(-1),
                FStorageCode = "KHO-NB",
                TStorageCode = "OTHER"
            }, "hq");
            Assert.Equal("P", bbgn.FDlvMnStatus);

            await bbgnSvc.ApproveHQAsync("2612BBGN66001", "hq");
            var corrected = await bbgnSvc.UpdateAfterApproveHQAsync("2612BBGN66001", new StoDlvMinutesUpdateReq { FRemark = "Hiệu chỉnh nhỏ" }, "hq");
            Assert.NotNull(corrected.CorrectDate);
            Assert.Equal("30H-666.88", corrected.PlateNo);

            await bbgnSvc.UpdateFeeOrFineHQAsync("2612BBGN66001", new StoDlvMinutesFeeReq(5_500_000m, null, "Cước chuẩn", "FEE"), "hq");

            var exBadDate = await Assert.ThrowsAsync<CarDomainException>(() => bbgnSvc.ConfirmDLAsync("2612BBGN66001", new StoDlvMinutesConfirmReq
            {
                DlvEndDate = DateTime.Today.AddDays(-5)
            }, "dl"));
            Assert.Equal("ErridNDMSSales.StoDlvMinutesConfirmDL_InvalidDlvEndDate", exBadDate.ErrorCode);

            var confirmed = await bbgnSvc.ConfirmDLAsync("2612BBGN66001", new StoDlvMinutesConfirmReq
            {
                DlvEndDate = DateTime.Today,
                TStatus_IA_Km = "25"
            }, "dl");
            Assert.Equal("A", confirmed.TDlvMnStatus);
            Assert.Equal("F", (await carSvc.GetByCarIdAsync("CAR-BBGN-01"))!.Car.DeliveryStatus);

            // Req_RequestInvoice: PDI guard (FlagPDI=0 requires ReasonNotPDI) + draft blocks Update + Issue + SignAndSentTCT
            var exPdi = await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateBaseAsync(new ReqRequestInvoiceCreateReq
            {
                ReqInvoiceNo = "2612XHD66001",
                DealerCode = "VS058",
                ReqInvoiceExportType = "BEFORE",
                DlrContractNo = "HD-VS058-2026-001",
                CustomerCode = "KH01",
                CustomerName = "Khách Test",
                FlagPDI = "0",
                Details = [new ReqRequestInvoiceDtlInputItem { CtrCarId = "CAR-BBGN-01", VIN = "RLUGT41DBST660001", UPAfterVAT = 515_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Req_RequestInvoice_CreateX_ReasonNotPDIIsEmpty", exPdi.ErrorCode);

            var inv = await invSvc.CreateBaseAsync(new ReqRequestInvoiceCreateReq
            {
                ReqInvoiceNo = "2612XHD66001",
                DealerCode = "VS058",
                ReqInvoiceExportType = "BEFORE",
                DlrContractNo = "HD-VS058-2026-001",
                CustomerCode = "KH01",
                CustomerName = "Khách Test",
                FlagPDI = "1",
                Details = [new ReqRequestInvoiceDtlInputItem { CtrCarId = "CAR-BBGN-01", VIN = "RLUGT41DBST660001", VAT = 10m, UPAfterVAT = 550_000_000m }]
            }, "dl");
            Assert.Equal(500_000_000m, inv.TotalTPBeforeVAT);

            await invSvc.AddInvoiceDraftAsync("2612XHD66001", "dl");
            var exDraftLock = await Assert.ThrowsAsync<CarDomainException>(() => invSvc.UpdateAsync("2612XHD66001", new ReqRequestInvoiceUpdateReq { Remark = "Sửa khi đang nháp" }, "dl"));
            Assert.Equal("ErridNDMSSales.Req_RequestInvoice_UpdateX_InvoiceDraftExist", exDraftLock.ErrorCode);

            await invSvc.DeleteInvoiceDraftAsync("2612XHD66001", "dl");
            var issued = await invSvc.AddInvoiceAsync("2612XHD66001", "dl");
            Assert.Equal("F", issued.ReqInvoiceStatus);
            Assert.Equal("ISSUED", issued.InvoiceStatus);
            Assert.NotNull(issued.InvoiceNo);

            var sent = await invSvc.SignAndSentTCTAsync("2612XHD66001", "dl");
            Assert.Equal("SENTTCT", sent.InvoiceStatus);
        }
    }
}
