using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 15 Turbo-A (11 controller nghiệp vụ/pivot phi-Rpt* còn lại + 5 controller Mst* đầu tiên):
/// Happy path CRUD + State Machine + Anti-wipe + LIKE escape + Negative (400/404/409).
/// </summary>
public class Wave15Tests
{
    private static (SqliteConnection Conn, AppDbContext Db) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org
        {
            Id = TenantContext.DefaultOrgId,
            Name = "Hyundai Thành Công",
            ApiKey = TenantContext.DefaultApiKey
        });
        db.SaveChanges();
        return (conn, db);
    }

    // 1. ESign
    [Fact]
    public async Task ESign_Upload_Search_Delete_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var svc = new ESignService(db);

        var exSize = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UploadFileAsync(new ESignUploadReq { FileName = "a.pdf", FileSizeBytes = 0 }, "u1"));
        Assert.Equal("ErridNDMSSales.ESignUploadFile_InvalidFileSize", exSize.ErrorCode);

        var exExt = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UploadFileAsync(new ESignUploadReq { FileName = "a.docx", FileSizeBytes = 1024 }, "u1"));
        Assert.Equal("ErridNDMSSales.ESignUploadFile_InvalidPdfFile", exExt.ErrorCode);

        var f1 = await svc.UploadFileAsync(new ESignUploadReq { FileName = "hopdong_50%.pdf", FileSizeBytes = 4096, BusinessCode = "PmtStorage", RecordKey = "S-1" }, "u1");
        await svc.UploadFileAsync(new ESignUploadReq { FileName = "hopdong_50X.pdf", FileSizeBytes = 4096, BusinessCode = "PmtStorage", RecordKey = "S-2" }, "u1");

        var found = await svc.SearchAsync(new ESignSearchFilter { KeyWord = "50%" });
        Assert.Single(found.Items);
        Assert.Contains("50%", found.Items[0].FileName);

        await svc.DeleteAsync(f1.Id);
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync(f1.Id));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 2. InvoiceTempInvoice
    [Fact]
    public async Task InvoiceTempInvoice_Crud_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var svc = new InvoiceTempInvoiceService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() => svc.GetByDealerCodeAsync(""));
        Assert.Equal("ErridNDMSSales.InvoiceTempInvoiceGetAllActive_InvalidDealerCode", ex400.ErrorCode);

        var created = await svc.CreateAsync(new InvoiceTempInvoiceCreateReq
        {
            TInvoiceCode = "T01", DealerCode = "DL01", TInvoiceName = "HĐ GTGT", MST = "0101234567", FormNo = "1", Sign = "C26T"
        }, "u1");

        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateAsync(new InvoiceTempInvoiceCreateReq
        {
            TInvoiceCode = "T01", DealerCode = "DL01", TInvoiceName = "Dup"
        }, "u1"));
        Assert.Equal(409, ex409.StatusCode);

        var upd = await svc.UpdateAsync(created.Id, new InvoiceTempInvoiceUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("0101234567", upd.MST);
        Assert.Equal("0", upd.FlagActive);

        var byDealer = await svc.GetByDealerCodeAsync("DL01");
        Assert.Empty(byDealer);
    }

    // 3-7. PivotKHSX, PivotMnfPlanMnfSummary, PivotPDI, ReportPivotRetailContract, ReportPivotRevenueBySpec
    [Fact]
    public async Task PivotControllers_Search_Create_Export_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;

        // PivotKHSX
        var khsxSvc = new PivotKHSXService(db);
        var exMonth = await Assert.ThrowsAsync<CarDomainException>(() => khsxSvc.SearchAsync(new PivotKHSXFilter(), requireMonth: true));
        Assert.Equal("Rpt_CarAllocationByArea_ReportMonthIsNotNull", exMonth.ErrorCode);
        var k1 = await khsxSvc.CreateAsync(new PivotKHSXCreateReq
        {
            MNFPLNO = "KHSX-01", SHOPCCCODE = "ASSY1", SPECCODE = "SP1", MODELCODE = "MD1", COLORCODE = "W3H", DATE = "2026-06-15", QTYPLAN = 20, MONHTMNFIDX = "2.5"
        }, "u1");
        Assert.Equal(2, k1.SHOPCCCODEIDX);
        Assert.Equal(5, k1.LOTIDX);
        var khsxRes = await khsxSvc.SearchAsync(new PivotKHSXFilter { DateFrom = "2026-06-01" }, requireMonth: true);
        Assert.Single(khsxRes.Items);

        // PivotMnfPlanMnfSummary
        var mnfSvc = new PivotMnfPlanMnfSummaryService(db);
        var m1 = await mnfSvc.CreateAsync(new PivotMnfSummaryCreateReq
        {
            LOTNO = "L01", SHOPCCCODE = "ASSY1", ORDERNO = "O01", SPECCODE = "SP1", MODELCODE = "MD1", COLORCODE = "W3H", EFFDATE = "2026-06-15", QTYMNF = 18, QTYPLAN = 20
        });
        Assert.Equal(-2, m1.QTYRESULT);
        Assert.Single((await mnfSvc.SearchAsync(new PivotMnfSummaryFilter { KeyWord = "L01" })).Items);

        // PivotPDI (uses PdiVins)
        db.PdiVins.Add(new PdiVin { VIN = "RLH_PDI_01", ModelCode = "MD1", SpecCode = "SP1", ColorCode = "W3H", OrdMonthMMSDelivery = "2026-06", PDIStorageStatus = "P" });
        await db.SaveChangesAsync();
        var pdiSvc = new PivotPDIService(db);
        var pdiSummary = await pdiSvc.SummaryAsync(new PivotPDIFilter { OrdMonthMMSDelivery = "2026-06" });
        Assert.Single(pdiSummary);
        Assert.Equal(1, pdiSummary[0].TotalCount);

        // ReportPivotRetailContract
        var retailSvc = new ReportPivotRetailContractService(db);
        var r1 = await retailSvc.CreateAsync(new ReportPivotRetailContractCreateReq
        {
            TypeReport = "THANG", DCDEALERCODE = "DL01", MODELCODE = "MD1", SPECCODE = "SP1", TONDAUCHUAGIAO = 4, PHATSINHTRONGKY = 6, GIAOXETRONGKY = 5, SOLUONGHUY = 1
        });
        Assert.Equal(4, r1.TONCUOICHUAGIAO);
        Assert.Single((await retailSvc.SearchAsync(new ReportPivotRetailContractFilter { DealerCode = "DL01" })).Items);

        // ReportPivotRevenueBySpec
        var revSvc = new ReportPivotRevenueBySpecService(db);
        var rv1 = await revSvc.CreateAsync(new ReportPivotRevenueBySpecCreateReq
        {
            RptYear = "2026", DEALERCODE = "DL01", MODELCODE = "MD1", ACTUALSPEC = "SP1", SOLUONG_01 = 2, TONGDOANHTHU_01 = 1_000_000_000m, SOLUONG_02 = 3, TONGDOANHTHU_02 = 1_500_000_000m
        });
        Assert.Equal(5, rv1.SOLUONG);
        Assert.Equal(2_500_000_000m, rv1.TONGDOANHTHU);
        var exRev409 = await Assert.ThrowsAsync<CarDomainException>(() => revSvc.CreateAsync(new ReportPivotRevenueBySpecCreateReq
        {
            RptYear = "2026", DEALERCODE = "DL01", MODELCODE = "MD1", ACTUALSPEC = "SP1"
        }));
        Assert.Equal(409, exRev409.StatusCode);
    }

    // 8. PmtPaymentGPS
    [Fact]
    public async Task PmtPaymentGPS_Workflow_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var svc = new PmtPaymentGPSService(db);

        var exNoDtl = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateHQAsync(new PmtPaymentGPSCreateReq { PmtMonth = "2026-06", Details = [] }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentGPS_Save_Input_Pmt_PaymentGPSDetailTblNotFound", exNoDtl.ErrorCode);

        var created = await svc.CreateHQAsync(new PmtPaymentGPSCreateReq
        {
            PaymentGPSNo = "GPS-001", PmtMonth = "2026-06", VAT = 10m,
            Details = [new PmtPaymentGPSDtlInput { VIN = "VIN01", PlanCostGPSDate = 30, DeductDate = 5, PriceGPS = 20_000m }]
        }, "u1");
        Assert.Equal(500_000m, created.AmountTotal);
        Assert.Equal(550_000m, created.TotalAmountVAT);

        // Partial PUT anti-wipe: Details omitted -> preserved
        var upd = await svc.UpdateHQAsync("GPS-001", new PmtPaymentGPSUpdateReq { VAT = 8m }, "u2");
        Assert.Single(upd.Details);
        Assert.Equal(540_000m, upd.TotalAmountVAT);

        await svc.Approve1HQAsync("GPS-001", "u1");
        await svc.Approve2HQAsync("GPS-001", "u2");
        // HTV cannot sign before TCMS
        var exOrder = await Assert.ThrowsAsync<CarDomainException>(() => svc.HTVApproveAndSignHQAsync("GPS-001", "htv.pdf", "u3"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_StatusNotMatched", exOrder.ErrorCode);

        await svc.TCMSApproveAndSignHQAsync("GPS-001", "tcms.pdf", "tcms");
        var fin = await svc.HTVApproveAndSignHQAsync("GPS-001", "htv.pdf", "htv");
        Assert.Equal("F", fin.PaymentGPSStatus);
        Assert.Equal("A", fin.HTVSignStatus);
    }

    // 9 & 10. PmtPaymentPremium & PmtPaymentPremiumS
    [Fact]
    public async Task PmtPaymentPremium_And_PremiumS_Workflow_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var pSvc = new PmtPaymentPremiumService(db);
        var sSvc = new PmtPaymentPremiumSService(db);

        var p1 = await pSvc.CreateHQAsync(new PmtPaymentPremiumCreateReq
        {
            PaymentPremiumNo = "PREM-001", VAT = 10m,
            Details = [new PmtPaymentPremiumDtlInput { VIN = "VIN-P1", UnitPrice = 1_000_000m }]
        }, "u1");
        // Partial PUT anti-wipe
        var pUpd = await pSvc.UpdateHQAsync("PREM-001", new PmtPaymentPremiumUpdateReq { VAT = 8m }, "u1");
        Assert.Single(pUpd.Details);
        Assert.Equal(8m, pUpd.VAT);

        await pSvc.Approve1HQAsync("PREM-001", "u1");
        await pSvc.Approve2HQAsync("PREM-001", "u2");
        await pSvc.TCMSESignHQAsync("PREM-001", "tcms.pdf", "tcms");
        var pFin = await pSvc.HTVESignHQAsync("PREM-001", "htv.pdf", "htv");
        Assert.Equal("F", pFin.PaymentPremiumStatus);

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var s1 = await sSvc.CreateHQAsync(new PmtPaymentPremiumSCreateReq
        {
            PaymentPremiumSNo = "PREMS-001", PmtPeriodStartDTime = today, PmtPeriodEndDTime = today
        }, "u1");
        Assert.Equal(1_000_000m, s1.AmountTotal);
        Assert.Equal(80_000m, s1.VATAmountTotal);

        // Overlap period -> 409
        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() => sSvc.CreateHQAsync(new PmtPaymentPremiumSCreateReq
        {
            PaymentPremiumSNo = "PREMS-002", PmtPeriodStartDTime = today, PmtPeriodEndDTime = today
        }, "u1"));
        Assert.Equal(409, ex409.StatusCode);
    }

    // 11. PmtPaymentStorage
    [Fact]
    public async Task PmtPaymentStorage_Workflow_Overlap_AntiWipe()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var svc = new PmtPaymentStorageService(db);

        // Period outside month -> 400
        var exMonth = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateHQAsync(new PmtPaymentStorageCreateReq
        {
            PmtMonth = "2026-06", PmtPeriodStartDTime = "2026-05-30", PmtPeriodEndDTime = "2026-06-05",
            Details = [new PmtPaymentStorageDtlInput { VIN = "V1", AmountBCP = 100, AmountLK = 200 }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodStartDTimeNotInPmtMonth", exMonth.ErrorCode);

        var stg = await svc.CreateHQAsync(new PmtPaymentStorageCreateReq
        {
            PaymentStorageNo = "STG-001", PmtMonth = "2026-06", PmtPeriodStartDTime = "2026-06-01", PmtPeriodEndDTime = "2026-06-15", VAT = 10m,
            Details = [new PmtPaymentStorageDtlInput { VIN = "V1", AmountBCP = 200_000m, AmountLK = 800_000m }]
        }, "u1");
        Assert.Equal(1_000_000m, stg.AmountTotal);
        Assert.Equal(1_100_000m, stg.AmountVATTotal);

        // Overlap -> 409
        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateHQAsync(new PmtPaymentStorageCreateReq
        {
            PaymentStorageNo = "STG-002", PmtMonth = "2026-06", PmtPeriodStartDTime = "2026-06-10", PmtPeriodEndDTime = "2026-06-20",
            Details = [new PmtPaymentStorageDtlInput { VIN = "V2", AmountBCP = 100, AmountLK = 100 }]
        }, "u1"));
        Assert.Equal(409, ex409.StatusCode);

        await svc.Approve1HQAsync("STG-001", "u1");
        await svc.Approve2HQAsync("STG-001", "u2");
        await svc.TCMSESignHQAsync("STG-001", "tcms.pdf", "tcms");
        var fin = await svc.HTVESignHQAsync("STG-001", "htv.pdf", "htv");
        Assert.Equal("F", fin.PaymentStorageStatus);
    }

    // 12-16. MstArea, MstProvince, MstBank, MstBankAccount, MstBankDealer
    [Fact]
    public async Task MstWave15_Crud_Validation_AntiWipe()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;

        var areaSvc = new MstAreaService(db);
        await areaSvc.CreateAsync(new MstAreaCreateReq { AreaCode = "MB", AreaName = "Miền Bắc", Level = "1" }, "u1");
        var areaUpd = await areaSvc.UpdateAsync("MB", new MstAreaUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Miền Bắc", areaUpd.AreaName);
        Assert.Equal("0", areaUpd.FlagActive);

        var provSvc = new MstProvinceService(db);
        await provSvc.CreateAsync(new MstProvinceCreateReq { ProvinceCode = "HN", AreaCode = "MB", ProvinceName = "Hà Nội" }, "u1");
        var provUpd = await provSvc.UpdateAsync("HN", new MstProvinceUpdateReq { AreaCode = "MB1" }, "u2");
        Assert.Equal("Hà Nội", provUpd.ProvinceName);

        var bankSvc = new MstBankService(db);
        var exMonitor = await Assert.ThrowsAsync<CarDomainException>(() => bankSvc.CreateAsync(new MstBankCreateReq
        {
            BankCode = "VCB-CN1", BankCodeParent = "VCB", BankName = "VCB CN1", FlagMonitorBank = "1"
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_Bank_Create_InvalidMonitorBank", exMonitor.ErrorCode);
        await bankSvc.CreateAsync(new MstBankCreateReq { BankCode = "VCB", BankCodeParent = "ALL", BankName = "Vietcombank", FlagMonitorBank = "1" }, "u1");
        Assert.Single(await bankSvc.GetAllActiveAsync());

        var accSvc = new MstBankAccountService(db);
        await accSvc.CreateAsync(new MstBankAccountCreateReq { AccountNo = "123456", BankCode = "VCB", DealerCode = "DL01", AccountName = "TK DL01" }, "u1");
        var accUpd = await accSvc.UpdateAsync("123456", "VCB", new MstBankAccountUpdateReq { FlagAccGrtClaim = "1" }, "u2");
        Assert.Equal("TK DL01", accUpd.AccountName);
        Assert.Equal("1", accUpd.FlagAccGrtClaim);

        var bdSvc = new MstBankDealerService(db);
        var exCredit = await Assert.ThrowsAsync<CarDomainException>(() => bdSvc.CreateAsync(new MstBankDealerCreateReq
        {
            DealerCode = "DL01", BankCode = "VCB", CreditAmount = -100m
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_BankDealer_Create_InvalidCreditAmount", exCredit.ErrorCode);
        await bdSvc.CreateAsync(new MstBankDealerCreateReq { DealerCode = "DL01", BankCode = "VCB", CreditAmount = 10_000_000m }, "u1");
        Assert.Single(await bdSvc.GetActiveByDealerAsync("DL01", forGrt: true));
    }
}
