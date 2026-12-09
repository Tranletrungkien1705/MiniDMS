using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 9 (happy + negative 400/404/409 + partial PUT anti-wipe cho đủ 8 cụm port 1:1):
/// 1. PmtGrtClaimController (Pmt_GrtClaim)
/// 2. PmtGrtClaimExtController (Pmt_GrtClaimExt)
/// 3. ReqPaymentDiscountController (Req_PaymentDiscount)
/// 4. StoCarRetrieveController (Sto_CarRetrieve)
/// 5. StoCBReqController (Sto_CBReq)
/// 6. StoStorageRearrangeController (Sto_StorageRearrange)
/// 7. DlrDriveTestController (Dlr_DriveTest)
/// 8. DlrPDIRequestController (Dlr_PDIRequest)
/// </summary>
public class Wave9Tests
{
    private static (
        AppDbContext db,
        ICarVinService vinSvc,
        ICarCarService carSvc,
        IPmtGrtClaimService grtClaimSvc,
        IPmtGrtClaimExtService grtClaimExtSvc,
        IReqPaymentDiscountService discountSvc,
        IStoCarRetrieveService retrieveSvc,
        IStoCBReqService cbReqSvc,
        IStoStorageRearrangeService rearrangeSvc,
        IDlrDriveTestService driveTestSvc,
        IDlrPDIRequestService pdiSvc,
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
            new PmtGrtClaimService(db),
            new PmtGrtClaimExtService(db),
            new ReqPaymentDiscountService(db),
            new StoCarRetrieveService(db),
            new StoCBReqService(db),
            new StoStorageRearrangeService(db),
            new DlrDriveTestService(db),
            new DlrPDIRequestService(db),
            conn
        );
    }

    private static async Task SeedCarAndVinAsync(ICarVinService vinSvc, ICarCarService carSvc, string vin, string carId, string dealerCode = "VS058", string flagHtc = "1")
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
            CQStartDate = DateTime.Today.AddDays(-5),
            DocumentsStatus = "A",
            FlagisHTC = flagHtc
        }, "seed");

        await carSvc.CreateAsync(new CarCar
        {
            CarId = carId,
            DealerCode = dealerCode,
            SOCode = "SO-2026-W9",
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
            PaymentStatus = "P",
            DeliveryStatus = "P",
            FlagActive = "1"
        }, "seed");
    }

    [Fact]
    public async Task PmtGrtClaim_And_PmtGrtClaimExt_FullWorkflow_Negative_AntiWipe()
    {
        var (_, vinSvc, carSvc, claimSvc, extSvc, _, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990001", "CAR-W9-01", "VS058", "1");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990002", "CAR-W9-02", "VS058", "2");

            // 1. Pmt_GrtClaim: Negative 400 (khác FlagisHTC), 404 (not found), 409 (trùng số CV)
            var exMismatch = await Assert.ThrowsAsync<CarDomainException>(() => claimSvc.CreateHQAsync(new PmtGrtClaimCreateReq
            {
                GrtClaimNo = "2606GC99001",
                DealerCode = "VS058",
                FlagisHTC = "1",
                Details = [new PmtGrtClaimDtlInput { CarId = "CAR-W9-02", PMGBankCode = "TCB", BankCodeMonitor = "TCB" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_FlagisHTCMismatch", exMismatch.ErrorCode);

            var gc = await claimSvc.CreateHQAsync(new PmtGrtClaimCreateReq
            {
                GrtClaimNo = "2606GC99001",
                DealerCode = "VS058",
                DealerName = "Hyundai BD",
                FlagisHTC = "1",
                Remark = "Ghi chú gốc",
                Details = [new PmtGrtClaimDtlInput { CarId = "CAR-W9-01", BankGuaranteeNo = "BL-W9-1", PMGBankCode = "TCB", BankCodeMonitor = "TCB" }]
            }, "hq");
            Assert.Equal("P", gc.SignStatus);

            // JSON serialize check (0 cycle thanks to [JsonIgnore])
            var json = JsonSerializer.Serialize(gc);
            Assert.Contains("2606GC99001", json);

            // Partial PUT anti-wipe: chỉ sửa Remark -> giữ nguyên DealerName & Details
            var gcUpdated = await claimSvc.UpdateHQAsync("2606GC99001", new PmtGrtClaimUpdateReq { Remark = "Ghi chú mới" }, "hq");
            Assert.Equal("Hyundai BD", gcUpdated.DealerName);
            Assert.Equal("Ghi chú mới", gcUpdated.Remark);
            Assert.Single(gcUpdated.Details);

            // Negative 409 duplicate
            var exDup = await Assert.ThrowsAsync<CarDomainException>(() => claimSvc.CreateHQAsync(new PmtGrtClaimCreateReq
            {
                GrtClaimNo = "2606GC99001",
                DealerCode = "VS058",
                Details = [new PmtGrtClaimDtlInput { CarId = "CAR-W9-01" }]
            }, "hq"));
            Assert.Equal(409, exDup.StatusCode);
            Assert.Equal("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoExist", exDup.ErrorCode);

            // Search LIKE + IN
            Assert.Equal(1, (await claimSvc.SearchAsync(new PmtGrtClaimSearchFilter { GrtClaimNo = "GC99", DealerCode = "VS058,VS059" })).TotalCount);

            // Approve -> Delete bị chặn (400) -> Reject từ A bị chặn -> Cancel -> Reject từ C
            await claimSvc.ApproveAndSignHQAsync("2606GC99001", "signed.pdf", "hq");
            var exDelApproved = await Assert.ThrowsAsync<CarDomainException>(() => claimSvc.DeleteHQAsync("2606GC99001", "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", exDelApproved.ErrorCode);
            var exRejA = await Assert.ThrowsAsync<CarDomainException>(() => claimSvc.RejectHQAsync("2606GC99001", "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", exRejA.ErrorCode);
            var cancelled = await claimSvc.CancelHQAsync("2606GC99001", "hq");
            Assert.Equal("C", cancelled.SignStatus);
            var rejectedFromC = await claimSvc.RejectHQAsync("2606GC99001", "hq");
            Assert.Equal("R", rejectedFromC.SignStatus);

            // 2. Pmt_GrtClaimExt: Happy + Negative 400 (NumberOfGuaranteeExt <= 0)/404 + Partial PUT anti-wipe
            var exExtDays = await Assert.ThrowsAsync<CarDomainException>(() => extSvc.SaveHQAsync(new PmtGrtClaimExtCreateReq
            {
                GrtClaimExtNo = "2606GE99000",
                DealerCode = "VS058",
                NumberOfGuaranteeExt = 0,
                FlagisHTC = "1",
                Details = [new PmtGrtClaimExtDtlInput { CarId = "CAR-W9-01" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.PmtGrtClaimExt_GenAuto_NumberOfDaysInvalid", exExtDays.ErrorCode);

            var exExtNotFound = await Assert.ThrowsAsync<CarDomainException>(() => extSvc.ApproveHQAsync("NO-EXT", null, "hq"));
            Assert.Equal(404, exExtNotFound.StatusCode);

            var ext = await extSvc.SaveHQAsync(new PmtGrtClaimExtCreateReq
            {
                GrtClaimExtNo = "2606GE99001",
                DealerCode = "VS058",
                MD_DealerName = "Hyundai BD",
                NumberOfGuaranteeExt = 45,
                FlagisHTC = "1",
                Remark = "GH lần 1",
                Details = [new PmtGrtClaimExtDtlInput { CarId = "CAR-W9-01", GuaranteeNo = "BL-01", GrtBankCode = "TCB" }]
            }, "hq");
            Assert.Equal("P", ext.GrtClaimExtStatus);

            var extUpd = await extSvc.UpdateHQAsync("2606GE99001", new PmtGrtClaimExtUpdateReq { Remark = "GH mới" }, "hq");
            Assert.Equal(45, extUpd.NumberOfGuaranteeExt);
            Assert.Equal("Hyundai BD", extUpd.MD_DealerName);
            Assert.Single(extUpd.Details);

            await extSvc.ApproveHQAsync("2606GE99001", "ext.pdf", "hq");
            var extC = await extSvc.CancelHQAsync("2606GE99001", "hq");
            Assert.Equal("C", extC.GrtClaimExtStatus);
        }
    }

    [Fact]
    public async Task ReqPaymentDiscount_FullWorkflow_Negative_AntiWipe()
    {
        var (_, vinSvc, carSvc, _, _, discSvc, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990003", "CAR-W9-03");

            // Negative 400: empty DateEndFrom / empty details
            var exNoDate = await Assert.ThrowsAsync<CarDomainException>(() => discSvc.SaveAsync(new ReqPaymentDiscountCreateReq
            {
                PaymentDiscountNo = "2606CK99000",
                DealerCode = "VS058",
                Details = [new ReqPaymentDiscountDtlInput { CarId = "CAR-W9-03" }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.ReqPaymentDiscountCreate_Input_DateEndFromIsEmpty", exNoDate.ErrorCode);

            var exEmpty = await Assert.ThrowsAsync<CarDomainException>(() => discSvc.SaveAsync(new ReqPaymentDiscountCreateReq
            {
                PaymentDiscountNo = "2606CK99001",
                DealerCode = "VS058",
                DateEndFrom = DateTime.Today.AddDays(-10),
                DateEndTo = DateTime.Today,
                Details = []
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlNotFound", exEmpty.ErrorCode);

            var created = await discSvc.SaveAsync(new ReqPaymentDiscountCreateReq
            {
                PaymentDiscountNo = "2606CK99001",
                DealerCode = "VS058",
                DealerName = "Hyundai BD",
                CompanyName = "Cty BD",
                DiscountPercent = 2.0m,
                DateEndFrom = DateTime.Today.AddDays(-10),
                DateEndTo = DateTime.Today,
                Details = [new ReqPaymentDiscountDtlInput { CarId = "CAR-W9-03", GuaranteeNo = "BL-03", BankCode = "TCB" }]
            }, "dl");
            Assert.Equal("NS", created.PmtDctStatus);
            Assert.True(created.SUMTotalDiscountPrice > 0m);
            var origSum = created.SUMTotalDiscountPrice;

            // Partial PUT anti-wipe: chỉ sửa DiscountPercent -> recalculates detail & SUMTotalDiscountPrice while preserving Details
            var updated = await discSvc.UpdateAsync("2606CK99001", new ReqPaymentDiscountUpdateReq { DiscountPercent = 2.5m }, "dl");
            Assert.Equal("Cty BD", updated.CompanyName);
            Assert.Equal("Hyundai BD", updated.DealerName);
            Assert.Single(updated.Details);
            Assert.Equal(2.5m, updated.Details[0].DiscountPercentPhase1);
            Assert.True(updated.SUMTotalDiscountPrice > origSum);

            // Negative 400: SignDL trước khi HTC duyệt
            var exJump = await Assert.ThrowsAsync<CarDomainException>(() => discSvc.SignDLAsync("2606CK99001", "dl.pdf", "dl"));
            Assert.Equal("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", exJump.ErrorCode);

            // ApproveHQ -> SignDL -> SignHQ -> F
            await discSvc.ApproveHQAsync("2606CK99001", "hq");
            await discSvc.SignDLAsync("2606CK99001", "dl.pdf", "dl");
            var finished = await discSvc.SignHQAsync("2606CK99001", "hq.pdf", "hq");
            Assert.Equal("F", finished.PmtDctStatus);
            Assert.Equal("A2", finished.HTCSignStatus);
        }
    }

    [Fact]
    public async Task StoCarRetrieve_StoCBReq_StoStorageRearrange_FullWorkflow_Negative_AntiWipe()
    {
        var (db, vinSvc, carSvc, _, _, _, retSvc, cbSvc, reaSvc, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990004", "CAR-W9-04");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990005", "CAR-W9-05");

            // Guard nghiệp vụ: chỉ thu hồi xe đã giao cho đại lý (DeliveryStatus A = LXX duyệt cấp 2, hoặc F = đã nhận xe)
            var car04 = await db.CarCars.FirstAsync(c => c.CarId == "CAR-W9-04");
            car04.DeliveryStatus = "F";
            await db.SaveChangesAsync();

            // 1. Sto_CarRetrieve: Negative wrong dealer + duplicate active retrieve (409) + Partial PUT anti-wipe
            var exWrongDealer = await Assert.ThrowsAsync<CarDomainException>(() => retSvc.CreateHQAsync(new StoCarRetrieveCreateReq
            {
                RetrieveOrderNo = "2606CR99001",
                DealerCode = "OTHER",
                Details = [new StoCarRetrieveDtlInput { CarId = "CAR-W9-04" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.StorageCarRetrieveCreate_CarBelongToAnotherDealer", exWrongDealer.ErrorCode);

            var cr = await retSvc.CreateHQAsync(new StoCarRetrieveCreateReq
            {
                RetrieveOrderNo = "2606CR99001",
                DealerCode = "VS058",
                md_DealerName = "Hyundai BD",
                Remark = "TH gốc",
                Details = [new StoCarRetrieveDtlInput { CarId = "CAR-W9-04", StorageCode = "KHO-NB" }]
            }, "hq");
            Assert.Equal("P", cr.RetrieveStatus);

            var crUpd = await retSvc.UpdateHQAsync("2606CR99001", new StoCarRetrieveUpdateReq { Remark = "TH mới" }, "hq");
            Assert.Equal("Hyundai BD", crUpd.md_DealerName);
            Assert.Single(crUpd.Details);

            var exDupCar = await Assert.ThrowsAsync<CarDomainException>(() => retSvc.CreateHQAsync(new StoCarRetrieveCreateReq
            {
                RetrieveOrderNo = "2606CR99002",
                DealerCode = "VS058",
                Details = [new StoCarRetrieveDtlInput { CarId = "CAR-W9-04" }]
            }, "hq"));
            Assert.Equal(409, exDupCar.StatusCode);
            Assert.Equal("ErridNDMSSales.CarRetrieve_Create_ExistOther_NotFinshised", exDupCar.ErrorCode);

            await retSvc.ApproveHQAsync("2606CR99001", false, "hq");
            // P0-7: Lệnh thu hồi đã duyệt (A) không được phép xóa dòng xe
            await Assert.ThrowsAsync<CarDomainException>(() => retSvc.DeleteDtlHQAsync("2606CR99001", "CAR-W9-04", "hq"));
            Assert.NotNull(await retSvc.GetByNoAsync("2606CR99001"));

            // 2. Sto_CBReq: Create -> Partial PUT anti-wipe -> Approve -> Negative duplicate pending (409)
            var cb = await cbSvc.CreateHQAsync(new StoCBReqCreateReq
            {
                CBReqNo = "2606CB99001",
                Remark = "Đóng thùng gốc",
                Details = [new StoCBReqDtlInput { VIN = "RLUGT41DBST990004", StorageCodeTo = "KHO-DT", LoaiThung = "KIN" }]
            }, "hq");
            Assert.Equal("P", cb.CBReqStatus);

            var exDupVinCb = await Assert.ThrowsAsync<CarDomainException>(() => cbSvc.CreateHQAsync(new StoCBReqCreateReq
            {
                CBReqNo = "2606CB99002",
                Details = [new StoCBReqDtlInput { VIN = "RLUGT41DBST990004", StorageCodeTo = "KHO-DT" }]
            }, "hq"));
            Assert.Equal(409, exDupVinCb.StatusCode);
            Assert.Equal("ErridNDMSSales.Sto_CBReqCreate_ExistCBReqNoForVIN", exDupVinCb.ErrorCode);

            var cbUpd = await cbSvc.UpdateDetailHQAsync("2606CB99001", new StoCBReqUpdateReq { Remark = "Đóng thùng mới" }, "hq");
            Assert.Equal("KHO-DT", cbUpd.Details[0].StorageCodeTo);
            var cbA = await cbSvc.ApproveHQAsync("2606CB99001", false, null, "hq");
            Assert.Equal("A", cbA.CBReqStatus);

            // 3. Sto_StorageRearrange: Create -> Partial PUT anti-wipe -> Approve1 -> Approve2 (updates CarVin.StorageCodeCurrent)
            var exBadDate = await Assert.ThrowsAsync<CarDomainException>(() => reaSvc.CreateHQAsync(new StoStorageRearrangeCreateReq
            {
                StorageRearrangeNo = "2606DC99001",
                Details = [new StoStorageRearrangeDtlInput { VIN = "RLUGT41DBST990005", StorageCodeTo = "KHO-MN", ExpectedStartDate = DateTime.Today, ExpectedEndDate = DateTime.Today.AddDays(-1) }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Sto_StorageRearrange_Create_InvalidRearrangeEndDate", exBadDate.ErrorCode);

            var rea = await reaSvc.CreateHQAsync(new StoStorageRearrangeCreateReq
            {
                StorageRearrangeNo = "2606DC99001",
                Remark = "ĐC gốc",
                Details = [new StoStorageRearrangeDtlInput { VIN = "RLUGT41DBST990005", StorageCodeTo = "KHO-MN" }]
            }, "hq");
            var reaUpd = await reaSvc.DetailUpdateHQAsync("2606DC99001", new StoStorageRearrangeUpdateReq { Remark = "ĐC mới" }, "hq");
            Assert.Equal("KHO-MN", reaUpd.Details[0].StorageCodeTo);

            // Negative jump Approve2 before Approve1
            var exJumpA2 = await Assert.ThrowsAsync<CarDomainException>(() => reaSvc.Approve2HQAsync("2606DC99001", false, null, "hq2"));
            Assert.Equal("ErridNDMSSales.CommonAppData_StorageStorageRearrangeStatusNotMatched", exJumpA2.ErrorCode);

            await reaSvc.Approve1HQAsync("2606DC99001", false, null, "hq1");
            var reaA2 = await reaSvc.Approve2HQAsync("2606DC99001", false, null, "hq2");
            Assert.Equal("A2", reaA2.RearrangeStatus);
            var movedVin = await db.CarVins.AsNoTracking().FirstAsync(v => v.VIN == "RLUGT41DBST990005");
            Assert.Equal("KHO-MN", movedVin.StorageCodeCurrent);
        }
    }

    [Fact]
    public async Task DlrDriveTest_And_DlrPDIRequest_FullWorkflow_Negative_AntiWipe()
    {
        var (_, vinSvc, carSvc, _, _, _, _, _, _, dtSvc, pdiSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990006", "CAR-W9-06");

            // 1. Dlr_DriveTest: Negative empty GPLX & ModelCode -> Create -> Partial PUT anti-wipe -> Approve -> Delete blocked
            var exNoModel = await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.CreateDLAsync(new DlrDriveTestCreateReq
            {
                DriveTestCode = "2606DT99000",
                DealerCode = "VS058",
                ModelCode = "",
                CustomerCode = "KH-01",
                DriverLicenseNo = "GPLX-1"
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Dlr_DriveTest_Create_DL", exNoModel.ErrorCode);

            var exNoLic = await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.CreateDLAsync(new DlrDriveTestCreateReq
            {
                DriveTestCode = "2606DT99001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                CustomerCode = "KH-01",
                DriverLicenseNo = ""
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Dlr_DriveTest_Create_InvalidDriverLisence", exNoLic.ErrorCode);

            var dt = await dtSvc.CreateDLAsync(new DlrDriveTestCreateReq
            {
                DriveTestCode = "2606DT99001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                CustomerCode = "KH-01",
                FullName = "Trần Văn Thử",
                DriverLicenseNo = "GPLX-999",
                DrvTestPlateNo = "61A-12345"
            }, "dl");
            Assert.Equal("P", dt.DriverTestStatus);

            var dtUpd = await dtSvc.UpdateHQAsync("2606DT99001", new DlrDriveTestUpdateReq { PhoneNo = "0909888777" }, "hq");
            Assert.Equal("Trần Văn Thử", dtUpd.FullName);
            Assert.Equal("GPLX-999", dtUpd.DriverLicenseNo);
            Assert.Equal("0909888777", dtUpd.PhoneNo);

            await dtSvc.ApproveHQAsync("2606DT99001", false, "hq");
            var exDelDt = await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.DeleteHQAsync("2606DT99001", "hq"));
            Assert.Equal("ErridNDMSSales.Dlr_DriveTest_CheckDB_DrTestStatusNotMatched", exDelDt.ErrorCode);

            // 2. Dlr_PDIRequest: Negative VIN not found (404) -> Create -> Partial PUT anti-wipe -> Approve -> Delete blocked
            var exNoVin = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.CreateDLAsync(new DlrPDIRequestCreateReq
            {
                DlrPDIReqNo = "2606PDI99001",
                DealerCode = "VS058",
                Details = [new DlrPDIRequestDtlInput { VIN = "NO-SUCH-VIN" }]
            }, "dl"));
            Assert.Equal(404, exNoVin.StatusCode);
            Assert.Equal("ErridNDMSSales.CommonAppData_CarVINNotFound", exNoVin.ErrorCode);

            var pdi = await pdiSvc.CreateDLAsync(new DlrPDIRequestCreateReq
            {
                DlrPDIReqNo = "2606PDI99001",
                DealerCode = "VS058",
                FlagAccessory = "1",
                Remark = "PDI gốc",
                Details = [new DlrPDIRequestDtlInput { VIN = "RLUGT41DBST990006", DlrContractNo = "HD-99", DDCFullName = "Khách PDI" }]
            }, "dl");
            Assert.Equal("P", pdi.DlrPDIReqStatus);

            var pdiUpd = await pdiSvc.UpdateDLAsync("2606PDI99001", new DlrPDIRequestUpdateReq { Remark = "PDI mới" }, "dl");
            Assert.Equal("1", pdiUpd.FlagAccessory);
            Assert.Single(pdiUpd.Details);

            await pdiSvc.ApproveDLAsync("2606PDI99001", null, "dl");
            var exDelPdi = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.DeleteDLAsync("2606PDI99001", "dl"));
            Assert.Equal("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoStatusNotMatched", exDelPdi.ErrorCode);
        }
    }
}
