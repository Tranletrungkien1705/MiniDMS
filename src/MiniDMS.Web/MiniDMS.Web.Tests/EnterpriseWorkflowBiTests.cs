using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Kiểm thử chuỗi nghiệp vụ liên thông End-to-End (Blueprint Phase 2B):
/// 1. SOR CheckLimits + Quota/Amplitude Guard + FinishHQ tự động sinh Car_Car với giá/hạn thanh toán từ Master.
/// 2. PmtGuarantee kiểm soát trần hạn mức Mst_BankDealer.CreditAmount.
/// 3. Hủy NH Bảo lãnh 3 bên (P -> BankApprove A -> ApproveHQ F).
/// 4. Lệnh xuất xe (DO) A2 sinh Sto_StorageTransaction (OUT) & cập nhật Car_VIN.StorageCodeCurrent; F chốt giao.
/// 5. BiAnalyticsService thống kê sử dụng hạn mức & phễu luồng E2E + Export Excel/PDF.
/// </summary>
public class EnterpriseWorkflowBiTests
{
    private static (SqliteConnection Conn, AppDbContext Db) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Hyundai Thành Công", ApiKey = TenantContext.DefaultApiKey });
        db.SaveChanges();
        return (conn, db);
    }

    [Fact]
    public async Task Sor_QuotaGuard_CheckLimits_And_FinishGeneratesCarCars()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        db.MstDealers.Add(new MstDealer { DealerCode = "DL01", DealerName = "Hyundai Test", ProvinceCode = "HN", FlagActive = "1" });
        db.MstCarSpecs.Add(new MstCarSpec { ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", SpecDescription = "Tucson Đặc biệt", StdOptCode = "PRE", OCNCode = "OCN1", AssemblyStatus = "CKD", UnitPrice = 859_000_000m, FlagActive = "1" });
        db.MstCarPrices.Add(new MstCarPrice { SOType = "ALL", ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 855_000_000m });
        db.MngQuotas.Add(new MngQuota { DealerCode = "DL01", SpecCode = "NX4E-PRE-01", QtyQuota = 2m, FlagActive = "1" });
        db.MstAmplitudeApprOrds.Add(new MstAmplitudeApprOrd { DealerCode = "DL01", ModelCode = "NX4E-CKD", AmplitudeOrdMax = 50m, AmplitudePlanMax = 50m }); // max = 3
        db.MstPaymentTerms.Add(new MstPaymentTerm
        {
            PMTermNo = "PT-01",
            EffectiveDateFrom = "2026-01-01",
            EffectiveDateTo = "2026-12-31",
            DepositDutyEndDays = 10,
            GuaranteeEndDays = 45,
            Details = [new MstPaymentTermDetail { PMTermNo = "PT-01", ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", FlagDepositPmt = "1" }],
            Dealers = [new MstPaymentTermDealer { PMTermNo = "PT-01", DealerCode = "DL01" }]
        });
        await db.SaveChangesAsync();

        var sorSvc = new OrdSalesOrderRootService(db);
        var created = await sorSvc.CreateDLAsync(new OrdSalesOrderRootCreateReq
        {
            SORCode = "2612SOU99001",
            SOType = "U",
            DealerCode = "DL01",
            SPCode = "CSC",
            MonthOrder = "2026-12",
            Details = [new OrdSalesOrderRootDetailInputItem { ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", ColorCode = "W3H", RequestedQuantity = 4, UnitPriceInit = 0m }]
        }, "dl01");

        // CheckLimits flags requested qty 4 > max quota+amp (2 * 1.5 = 3)
        var check = await sorSvc.CheckLimitsAsync(created.SORCode);
        Assert.False(check.AllWithinLimits);
        Assert.Equal(855_000_000m, check.Lines[0].CatalogUnitPrice);

        // Approve1 with 4 -> blocked by OverQuota
        var exOver = await Assert.ThrowsAsync<CarDomainException>(() => sorSvc.Approve1HQAsync(created.SORCode, new OrdSalesOrderRootApproveReq
        {
            Details = [new OrdSalesOrderRootApproveItem { ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", ColorCode = "W3H", ApprovedQuantity = 4, ApprovedDate = DateTime.Today }]
        }, "hq"));
        Assert.Equal("ErridNDMSSales.Ord_SalesOrder_Approve1_OverQuota", exOver.ErrorCode);

        // Approve1 with 2 -> succeeds and resolves catalog price 855M
        var appr = await sorSvc.Approve1HQAsync(created.SORCode, new OrdSalesOrderRootApproveReq
        {
            Details = [new OrdSalesOrderRootApproveItem { ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", ColorCode = "W3H", ApprovedQuantity = 2, ApprovedDate = DateTime.Today }]
        }, "hq");
        Assert.Equal(855_000_000m, appr.Details[0].UnitPriceInit);

        // FinishHQ -> auto-generates 2 CarCar records with DepositDutyEndDate & GrtEndDate from MstPaymentTerm
        await sorSvc.FinishHQAsync(created.SORCode, "hq");
        var cars = await db.CarCars.AsNoTracking().Where(c => c.SOCode == created.SORCode).OrderBy(c => c.CarId).ToListAsync();
        Assert.Equal(2, cars.Count);
        Assert.Equal(855_000_000m, cars[0].UnitPriceActual);
        Assert.Equal(DateTime.Today.AddDays(10), cars[0].DepositDutyEndDate?.Date);
        Assert.Equal(DateTime.Today.AddDays(45), cars[0].GrtEndDate?.Date);
    }

    [Fact]
    public async Task BankCreditLimit_ThreePartyCancelBankMD_DoStorageTx_And_BiAnalytics()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        db.MstDealers.Add(new MstDealer { DealerCode = "DL01", DealerName = "Hyundai Giải Phóng", FlagActive = "1" });
        db.MstBanks.Add(new MstBank { BankCode = "VCB", BankName = "Vietcombank", FlagActive = "1" });
        db.MstBankDealers.Add(new MstBankDealer
        {
            DealerCode = "DL01",
            BankCode = "VCB",
            CreditContractNo = "HDTD-01",
            CreditAmount = 1_000_000_000m,
            FlagActive = "1"
        });
        db.CarVins.Add(new CarVin
        {
            VIN = "RLU2026TEST000001",
            ModelCode = "NX4E-CKD",
            SpecCode = "NX4E-PRE-01",
            ColorCode = "BLK",
            EngineNo = "ENG01",
            StorageCodeInit = "KHO-NB",
            StorageCodeCurrent = "KHO-NB",
            CQStartDate = DateTime.Today.AddDays(-2)
        });
        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-BI-01",
                DealerCode = "DL01",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ColorCode = "BLK",
                VIN = "RLU2026TEST000001",
                AssemblyStatus = "CKD",
                UnitPriceInit = 850_000_000m,
                UnitPriceActual = 850_000_000m,
                PaymentStatus = "P",
                DeliveryStatus = "P",
                FlagActive = "1",
                FlagAllowChangeVIN = "1"
            },
            new CarCar
            {
                CarId = "CAR-BI-02",
                DealerCode = "DL01",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ColorCode = "BLK",
                AssemblyStatus = "CKD",
                UnitPriceInit = 850_000_000m,
                UnitPriceActual = 850_000_000m,
                PaymentStatus = "P",
                DeliveryStatus = "N",
                FlagActive = "1"
            });
        db.CtDealerContracts.Add(new CtDealerContract
        {
            DlrCtrNo = "HD-3P-001",
            DealerCode = "DL01",
            BankCodeMD = "VCB",
            BankNameMD = "Vietcombank",
            DlrSignStatus = "A",
            HTCSignStatus = "A2",
            DlrCtrStatus = "S"
        });
        await db.SaveChangesAsync();

        // 1. PmtGuarantee credit limit enforcement
        var grtSvc = new PmtGuaranteeService(db);
        var g1 = await grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
        {
            GuaranteeNo = "2612GRT90001",
            BankGuaranteeNo = "VCB-BL-90001",
            DealerCode = "DL01",
            BankCode = "VCB",
            BankCodeMonitor = "VCB-GS",
            TotalAmount = 850_000_000m,
            Term = 30,
            TermActual = 30,
            DateOpen = DateTime.Today,
            DateExpired = DateTime.Today.AddDays(30),
            Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-BI-01", GuaranteeValue = 850_000_000m, NumberOfDaysDeferredPayment = 30 }]
        }, "dl01");
        await grtSvc.ApproveHQAsync(g1.GuaranteeNo, new PmtGuaranteeApproveReq(30, 30, "VCB-GS"), "hq");

        // Second guarantee of 400M pushes exposure to 1.1B > 1.0B limit -> 409 OverBankCreditLimit
        var exLimit = await Assert.ThrowsAsync<CarDomainException>(() => grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
        {
            GuaranteeNo = "2612GRT90002",
            BankGuaranteeNo = "VCB-BL-90002",
            DealerCode = "DL01",
            BankCode = "VCB",
            TotalAmount = 400_000_000m,
            Term = 30,
            TermActual = 30,
            DateOpen = DateTime.Today,
            DateExpired = DateTime.Today.AddDays(30),
            Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-BI-02", GuaranteeValue = 400_000_000m, NumberOfDaysDeferredPayment = 30 }]
        }, "dl01"));
        Assert.Equal("ErridNDMSSales.Pmt_Guarantee_OverBankCreditLimit", exLimit.ErrorCode);

        // 2. Three-party CancelBankMD flow (P -> BankApprove A -> ApproveHQ F)
        var cancelBankSvc = new DlrCtrCancelBankMDService(db);
        var cb = await cancelBankSvc.CreateDLAsync(new DlrCtrCancelBankMDCreateReq
        {
            CancelBankMDNo = "CBMD-3P-01",
            DlrCtrNo = "HD-3P-001",
            DealerCode = "DL01",
            BankCodeMD = "VCB",
            RemarkDlr = "Chuyển sang trả thẳng"
        }, "dl01");
        Assert.Equal("P", cb.CancelBankMDStatus);

        var bankAppr = await cancelBankSvc.BankApproveAsync(cb.CancelBankMDNo, "VCB đồng ý giải chấp", "vcb.officer");
        Assert.Equal("A", bankAppr.CancelBankMDStatus);
        // BankCodeMD stays until HQ finishes
        Assert.Equal("VCB", (await db.CtDealerContracts.AsNoTracking().FirstAsync(c => c.DlrCtrNo == "HD-3P-001")).BankCodeMD);

        var hqFin = await cancelBankSvc.ApproveHQAsync(cb.CancelBankMDNo, "HTC xác nhận", "hq.fin");
        Assert.Equal("F", hqFin.CancelBankMDStatus);
        Assert.Null((await db.CtDealerContracts.AsNoTracking().FirstAsync(c => c.DlrCtrNo == "HD-3P-001")).BankCodeMD);

        // 3. DO Approve2 creates StoStorageTransaction OUT & ConfirmDeliveryEnd closes DTimeTo
        var doSvc = new CarDeliveryOrderService(db);
        await doSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
        {
            DeliveryOrderNo = "2612LXX90001",
            DealerCode = "DL01",
            Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-BI-01" }]
        }, "hq");
        await doSvc.Approve1ConfirmHQAsync("2612LXX90001", "hq1");
        await doSvc.Approve2ConfirmHQAsync("2612LXX90001", "hq2");

        var stoOut = await db.StoStorageTransactions.AsNoTracking().FirstOrDefaultAsync(t => t.RefNo == "2612LXX90001");
        Assert.NotNull(stoOut);
        Assert.Equal("OUT", stoOut!.RefType);
        Assert.Equal("DL-DL01", (await db.CarVins.AsNoTracking().FirstAsync(v => v.VIN == "RLU2026TEST000001")).StorageCodeCurrent);

        await doSvc.ConfirmDeliveryEndAsync("2612LXX90001", new CarDeliveryOrderConfirmEndReq("CAR-BI-01", DateTime.Today, "Nhận đủ"), "dl01");
        var stoClosed = await db.StoStorageTransactions.AsNoTracking().FirstAsync(t => t.RefNo == "2612LXX90001");
        Assert.NotNull(stoClosed.DTimeTo);
        Assert.Equal("F", (await db.CarVins.AsNoTracking().FirstAsync(v => v.VIN == "RLU2026TEST000001")).DocumentsStatus);

        // 4. BI Analytics utilization & export
        var biSvc = new BiAnalyticsService(db);
        var bi = await biSvc.GetCreditGuaranteeUtilizationAsync();
        Assert.Equal(1_000_000_000m, bi.TotalCreditLimit);
        Assert.Equal(850_000_000m, bi.TotalOpenExposure);
        Assert.Equal(85.0m, bi.OverallUtilizationPercent);

        var xlsx = await biSvc.ExportCreditUtilizationXlsxAsync();
        Assert.Equal((byte)'P', xlsx[0]);
        var pdf = await biSvc.ExportCreditUtilizationPdfAsync();
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdf, 0, 5));
    }
}
