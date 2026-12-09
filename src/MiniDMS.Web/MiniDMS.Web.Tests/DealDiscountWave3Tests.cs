using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 3 cho 2 cụm DLS_Deal &amp; PRD_PaymentReqDiscount (2023.3.DMS.Sales):
/// - Guard + mã lỗi nguồn ErridNDMSSales.*
/// - Side-effect LIVE lên Car_Car.DeliveryStatus, bảo hành WarrantyDate/WarrantyExpiresDate,
///   và duyệt 2 cấp PRD (P → A1 → A2 + auto AmountHTCAppr)
/// - Partial Update chống wipe cột &amp; exact `=` cho tra mã
/// </summary>
public class DealDiscountWave3Tests
{
    private static (AppDbContext db, ICarVinService vinSvc, ICarCarService carSvc, IDlsDealService dealSvc, IPrdPaymentReqDiscountService prdSvc, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        db.SaveChanges();

        return (db, new CarVinService(db), new CarCarService(db), new DlsDealService(db), new PrdPaymentReqDiscountService(db), conn);
    }

    [Fact]
    public async Task DlsDeal_FullFlow_Guards_PartialUpdate_SideEffects_AndCancel()
    {
        var (_, vinSvc, carSvc, dealSvc, _, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST888001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "W3H/BLK",
                VINYear = "2026",
                DocumentsStatus = "A",
                FlagisHTC = "1"
            }, "seed");

            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-DEAL-001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "W3H/BLK",
                VIN = "RLUGT41DBST888001",
                FlagMapVIN = "1",
                UnitPriceInit = 520_000_000m,
                UnitPriceActual = 515_000_000m,
                PaymentStatus = "F",
                DeliveryStatus = "A", // đã giao về kho đại lý (Approved) mới được tạo giao dịch bán lẻ
                FlagActive = "1"
            }, "seed");

            // Guard FlagPDI='0' thiếu ReasonNotPDI → 400
            var exPdi = await Assert.ThrowsAsync<CarDomainException>(() => dealSvc.CreateDLAsync(new DlsDealCreateReq
            {
                DealNo = "2612DEAL00001",
                DealerCode = "VS058",
                SalesType = "P1",
                FlagPDIEnabled = false,
                Details = [new DlsDealDetailInputItem { CarId = "CAR-DEAL-001", CtrCarId = "CTR-001" }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.DLSDeal_CreateDL_ReasonNotPDINullOrEmpty", exPdi.ErrorCode);

            // Guard TableDetailBeBlank
            var exBlank = await Assert.ThrowsAsync<CarDomainException>(() => dealSvc.CreateDLAsync(new DlsDealCreateReq
            {
                DealNo = "2612DEAL00001",
                DealerCode = "VS058",
                SalesType = "P1",
                Details = []
            }, "dl"));
            Assert.Equal("ErridNDMSSales.DLS_Deal_Create_TableDetailBeBlank", exBlank.ErrorCode);

            // CreateDL thành công + kiểm công thức PmtType & side-effect CarCar.DeliveryStatus='P'
            var created = await dealSvc.CreateDLAsync(new DlsDealCreateReq
            {
                DealNo = "2612DEAL00001",
                DealerCode = "VS058",
                DealNoUser = "HDBL-001",
                SalesType = "P1",
                CustomerCodeBuyer = "CTM001",
                BuyerName = "Trần Văn An",
                BuyerPhone = "0909000111",
                BankCode = "TCB",
                FlagPDIEnabled = true,
                Details = [new DlsDealDetailInputItem { CarId = "CAR-DEAL-001", CtrCarId = "CTR-001", Price = 515_000_000m }]
            }, "dl");

            Assert.Equal("Trả góp", created.PmtType);
            Assert.Equal("1", created.FlagPDI);
            Assert.Equal("RLUGT41DBST888001", created.Details[0].VIN);
            // P0-6: DlsDeal không ghi đè DeliveryStatus của lệnh xuất xe (vẫn giữ "A")
            Assert.Equal("A", (await carSvc.GetByCarIdAsync("CAR-DEAL-001"))!.Car.DeliveryStatus);

            // Partial PUT không wipe BuyerPhone / DealNoUser
            var patched = await dealSvc.UpdateCustomerCodeDriverAsync("2612DEAL00001", new DlsDealUpdateReq { BuyerName = "Trần Văn Bình" }, "dl");
            Assert.Equal("Trần Văn Bình", patched.BuyerName);
            Assert.Equal("0909000111", patched.BuyerPhone);
            Assert.Equal("HDBL-001", patched.DealNoUser);

            // LIKE cho DealNo, CustomerCode, CarId & IN cho SalesType (chuẩn nguồn DlsDealController.cs:7234-7311)
            Assert.Single((await dealSvc.SearchAsync(new DlsDealSearchFilter { DealNo = "2612DEAL", CustomerCode = "CTM", CarId = "DEAL-001", SalesType = "P1,F7" })).Items);
            Assert.NotNull(await dealSvc.GetByDealNoAsync("2612DEAL00001"));
            Assert.Null(await dealSvc.GetByDealNoAsync("2612DEAL"));

            // Update PlateNo trước khi có Hóa đơn KH → bị chặn InvalidCusInvoiceNo
            var exInv = await Assert.ThrowsAsync<CarDomainException>(() =>
                dealSvc.UpdateDtlPlateNoAsync("2612DEAL00001", new DlsDealUpdPlateNoReq("CAR-DEAL-001", "30A-999.99"), "dl"));
            Assert.Equal("ErridNDMSSales.DLS_Deal_Update_NormalInfo_InvalidCusInvoiceNo", exInv.ErrorCode);

            // Approve (P → A) → CarCar.DeliveryStatus='A' + WarrantyDate/WarrantyExpiresDate
            var approved = await dealSvc.ApproveAsync("2612DEAL00001", new DlsDealApproveReq("CAR-DEAL-001", "1", null, new DateTime(2026, 6, 1)), "hq");
            Assert.Equal("A", approved.Details[0].DeliveryStatus);
            Assert.Equal(new DateTime(2029, 6, 1), approved.Details[0].WarrantyExpiresDate);
            Assert.Equal("A", (await carSvc.GetByCarIdAsync("CAR-DEAL-001"))!.Car.DeliveryStatus);

            // Cập nhật Hóa đơn KH + Biển số + Đính kèm file
            await dealSvc.UpdateDtlCusInvoiceNoAsync("2612DEAL00001", new DlsDealUpdCusInvoiceReq("CAR-DEAL-001", "INV-2026-01", new DateTime(2026, 6, 2), "QINV01", null), "dl");
            var plateUpdated = await dealSvc.UpdateDtlPlateNoAsync("2612DEAL00001", new DlsDealUpdPlateNoReq("CAR-DEAL-001", "30A-999.99"), "dl");
            Assert.Equal("30A-999.99", plateUpdated.PlateNo);

            // Kiểm chứng CtmCareFlag='1' → chặn sửa biển số
            await dealSvc.UpdateMultiCtmCareInfHQAsync([new DlsDealMultiCtmCareItem("2612DEAL00001", "1", "OK")], "hq");
            var exCare = await Assert.ThrowsAsync<CarDomainException>(() =>
                dealSvc.UpdateDtlPlateNoAsync("2612DEAL00001", new DlsDealUpdPlateNoReq("CAR-DEAL-001", "30A-111.11"), "dl"));
            Assert.Equal("ErridNDMSSales.DLS_Deal_Update_NormalInfo_InvalidCtmCareFlag", exCare.ErrorCode);

            // Cancel (A → C) → P0-6: DlsDeal không ghi đè CarCar.DeliveryStatus (xe vẫn thuộc kho đại lý "A")
            var cancelled = await dealSvc.CancelAsync("2612DEAL00001", "hq");
            Assert.Equal("C", cancelled.Details[0].DeliveryStatus);
            Assert.Equal("A", (await carSvc.GetByCarIdAsync("CAR-DEAL-001"))!.Car.DeliveryStatus);
        }
    }

    [Fact]
    public async Task PrdPaymentReqDiscount_FullFlow_Guards_TwoLevelApprove_AndCancel()
    {
        var (_, vinSvc, carSvc, _, prdSvc, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST777001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "R2P/BLK",
                ProductionMonth = "2026-06",
                DocumentsStatus = "A",
                FlagisHTC = "1"
            }, "seed");

            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-PRD-001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                VIN = "RLUGT41DBST777001",
                UnitPriceInit = 520_000_000m,
                UnitPriceActual = 515_000_000m,
                FlagActive = "1"
            }, "seed");

            // Guard PRDiscountNo quá ngắn (< 5 ký tự theo Const.Main.BE.cs:106 HTCConst.MinLengthCode = 5)
            var exShort = await Assert.ThrowsAsync<CarDomainException>(() => prdSvc.CreateDLAsync(new PrdDiscountCreateReq
            {
                PRDiscountNo = "ABCD",
                SPSRCode = "CSBH-01",
                DealerCode = "VS058",
                Details = [new PrdDiscountDetailInputItem { VIN = "RLUGT41DBST777001", AmountDealerRequest = 10_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.PaymentPaymentCreate_InvalidstrPRDiscountNo", exShort.ErrorCode);

            // CreateDL thành công
            var created = await prdSvc.CreateDLAsync(new PrdDiscountCreateReq
            {
                PRDiscountNo = "2612PRD00001",
                SPSRCode = "CSBH-01",
                DealerCode = "VS058",
                AreaRootCode = "MN",
                Remark = "Ghi chú ban đầu",
                Details = [new PrdDiscountDetailInputItem { VIN = "RLUGT41DBST777001", AmountDealerRequest = 12_000_000m, CustomerName = "Taxi Mai Linh" }]
            }, "dl");

            Assert.Equal("P", created.PRDiscountStatus);
            Assert.Equal("CAR-PRD-001", created.Details[0].CarId);

            // Guard cùng VIN + SPSRCode không được đề nghị 2 lần → 409
            var exDupVin = await Assert.ThrowsAsync<CarDomainException>(() => prdSvc.CreateDLAsync(new PrdDiscountCreateReq
            {
                PRDiscountNo = "2612PRD00002",
                SPSRCode = "CSBH-01",
                DealerCode = "VS058",
                Details = [new PrdDiscountDetailInputItem { VIN = "RLUGT41DBST777001", AmountDealerRequest = 5_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.PRD_PaymentReqDiscount_Create_VINUsed", exDupVin.ErrorCode);

            // Guard UpdateDtlHQ khi đang P → bị chặn (phải A1/A2)
            var exAmtP = await Assert.ThrowsAsync<CarDomainException>(() =>
                prdSvc.UpdateDtlHQAsync([new PrdDiscountApproveAmountItem("2612PRD00001", "RLUGT41DBST777001", 10_000_000m)], "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", exAmtP.ErrorCode);

            // Partial UpdateDL không wipe Remark / AreaRootCode
            var updated = await prdSvc.UpdateDLAsync("2612PRD00001", new PrdDiscountUpdateReq { MD_DealerName = "Hyundai BD" }, "dl");
            Assert.Equal("Ghi chú ban đầu", updated.Remark);
            Assert.Equal("MN", updated.AreaRootCode);

            // Approve1HQ (P → A1) -> CancelHQ (A1 → P) -> Approve1HQ (P → A1)
            var a1 = await prdSvc.Approve1HQAsync("2612PRD00001", "hq");
            Assert.Equal("A1", a1.PRDiscountStatus);
            var backToP = await prdSvc.CancelHQAsync("2612PRD00001", new PrdDiscountCancelReq("Kiểm tra lại", false), "hq");
            Assert.Equal("P", backToP.PRDiscountStatus);
            await prdSvc.Approve1HQAsync("2612PRD00001", "hq");

            // UpdateDtlHQ lúc A1 -> Approve2HQ (A1 → A2)
            await prdSvc.UpdateDtlHQAsync([new PrdDiscountApproveAmountItem("2612PRD00001", "RLUGT41DBST777001", 11_000_000m)], "hq");
            var a2 = await prdSvc.Approve2HQAsync("2612PRD00001", "hq");
            Assert.Equal("A2", a2.PRDiscountStatus);
            Assert.Equal(11_000_000m, a2.Details[0].AmountHTCAppr);
            Assert.NotNull(a2.Appr2Date);

            // Exact `=` cho tra mã SPSRCode & PRDiscountStatus
            Assert.Empty((await prdSvc.SearchAsync(new PrdPaymentReqDiscountSearchFilter { SPSRCode = "CSBH" })).Items);
            Assert.Single((await prdSvc.SearchAsync(new PrdPaymentReqDiscountSearchFilter { SPSRCode = "CSBH-01", PRDiscountStatus = "A2" })).Items);

            // DeleteDL khi A2 → bị chặn 409
            var exDel = await Assert.ThrowsAsync<CarDomainException>(() => prdSvc.DeleteDLAsync("2612PRD00001", "dl"));
            Assert.Equal("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", exDel.ErrorCode);
        }
    }

    [Fact]
    public async Task DlsDeal_DealerToDealer_AutoEnforcePDI_And_BlockDeleteDL()
    {
        var (_, vinSvc, carSvc, dealSvc, _, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST888099",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "W3H/BLK",
                VINYear = "2026",
                DocumentsStatus = "A",
                FlagisHTC = "1"
            }, "seed");

            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-F7-001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "W3H/BLK",
                VIN = "RLUGT41DBST888099",
                FlagMapVIN = "1",
                UnitPriceInit = 520_000_000m,
                UnitPriceActual = 515_000_000m,
                PaymentStatus = "F",
                DeliveryStatus = "A", // đã giao về kho đại lý (Approved) mới được tạo giao dịch bán ngang
                FlagActive = "1"
            }, "seed");

            // Tạo giao dịch bán ngang F7 (có DealerCodeBuyer)
            var created = await dealSvc.CreateHQAsync(new DlsDealCreateReq
            {
                DealNo = "2612DEALF7001",
                DealerCode = "VS058",
                DealerCodeBuyer = "DL001",
                SalesType = "F7",
                DealerSaleName = "Showroom Bình Dương",
                BankName = "Techcombank",
                FlagPDIEnabled = true,
                Details = [new DlsDealDetailInputItem { CarId = "CAR-F7-001", CtrCarId = "CTR-F7", Price = 515_000_000m }]
            }, "hq");

            // Nullable partial update giữ nguyên DealerSaleName & BankName
            var patched = await dealSvc.UpdateCustomerCodeDriverAsync("2612DEALF7001", new DlsDealUpdateReq { BuyerName = "ĐL DL001" }, "dl");
            Assert.Equal("Showroom Bình Dương", patched.DealerSaleName);
            Assert.Equal("Techcombank", patched.BankName);

            // Guard DeleteDLAsync chặn giao dịch bán ngang
            var exDelF7 = await Assert.ThrowsAsync<CarDomainException>(() => dealSvc.DeleteDLAsync("2612DEALF7001", "dl"));
            Assert.Equal("ErridNDMSSales.DLS_Deal_Delete_CannotDeleteDealWithAnotherDealer", exDelF7.ErrorCode);

            // ApproveAsync tự ép FlagPDI="0" và ReasonNotPDI="Giao dịch bán ngang" dù truyền FlagPDI="1"
            var approved = await dealSvc.ApproveAsync("2612DEALF7001", new DlsDealApproveReq("CAR-F7-001", "1", "Bị bỏ qua"), "hq");
            Assert.Equal("0", approved.FlagPDI);
            Assert.Equal("Giao dịch bán ngang", approved.ReasonNotPDI);

            // DeleteAdminHQAsync (isForce=true) xóa được giao dịch bán ngang
            await dealSvc.DeleteAdminHQAsync("2612DEALF7001", "hq");
            Assert.Null(await dealSvc.GetByDealNoAsync("2612DEALF7001"));
        }
    }
}
