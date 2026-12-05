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

    // W15 Audit Queue Fixes Verification (Items #1-#10)
    [Fact]
    public async Task Wave15_AuditQueue_Fixes_AllTenItems()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;

        // #1 ReportPivotRetailContract: DateBegin/CreatedDateFrom/CountTuan/TypeReport 0-1
        var retailSvc = new ReportPivotRetailContractService(db);
        var exEmptyDate = await Assert.ThrowsAsync<CarDomainException>(() =>
            retailSvc.SearchAsync(new ReportPivotRetailContractFilter { TypeReport = "0" }));
        Assert.Equal("ErridNDMSSales.Report_PivotRetailContract_DateFromlessDateBeginIsEmpty", exEmptyDate.ErrorCode);
        var exYearOrder = await Assert.ThrowsAsync<CarDomainException>(() =>
            retailSvc.SearchAsync(new ReportPivotRetailContractFilter { TypeReport = "1", DateBegin = "2027", CreatedDateFrom = "2026-06-01" }));
        Assert.Equal("ErridNDMSSales.Report_PivotRetailContract_DateFromlessDateBegin", exYearOrder.ErrorCode);
        var exWeekCnt = await Assert.ThrowsAsync<CarDomainException>(() =>
            retailSvc.SearchAsync(new ReportPivotRetailContractFilter { TypeReport = "0", DateBegin = "2026", CreatedDateFrom = "2026-06-01", CountTuan = "16" }));
        Assert.Equal("ErridNDMSSales.Report_PivotRetailContract_CountTuanInValid", exWeekCnt.ErrorCode);
        await retailSvc.CreateAsync(new ReportPivotRetailContractCreateReq { TypeReport = "0", DCDEALERCODE = "DL09", MODELCODE = "M1", SPECCODE = "S1", CREATEDDATE = "2026-06-10" });
        Assert.Single((await retailSvc.SearchAsync(new ReportPivotRetailContractFilter { TypeReport = "0", DateBegin = "2026", CreatedDateFrom = "2026-06-01", CountTuan = "4" })).Items);

        // #2 ReportPivotRevenueBySpec: RptYear guard & _01.._12 sum
        var revSvc = new ReportPivotRevenueBySpecService(db);
        await Assert.ThrowsAsync<CarDomainException>(() =>
            revSvc.CreateAsync(new ReportPivotRevenueBySpecCreateReq { RptYear = "1899", DEALERCODE = "DL1", MODELCODE = "M1", ACTUALSPEC = "S1" }));
        var rv12 = await revSvc.CreateAsync(new ReportPivotRevenueBySpecCreateReq
        {
            RptYear = "2026", DEALERCODE = "DL1", MODELCODE = "M1", ACTUALSPEC = "S1",
            SOLUONG_01 = 1, TONGDOANHTHU_01 = 100m, SOLUONG_03 = 2, TONGDOANHTHU_03 = 300m, SOLUONG_12 = 4, TONGDOANHTHU_12 = 600m
        });
        Assert.Equal(7, rv12.SOLUONG);
        Assert.Equal(1000m, rv12.TONGDOANHTHU);

        // #3 PmtPaymentGPS: CostGPSEndDate <= StartDate + cross-doc dup VIN + 6 filters
        var gpsSvc = new PmtPaymentGPSService(db);
        var exGpsDate = await Assert.ThrowsAsync<CarDomainException>(() => gpsSvc.CreateHQAsync(new PmtPaymentGPSCreateReq
        {
            PmtMonth = "2026-06", Details = [new PmtPaymentGPSDtlInput { VIN = "VG1", CostGPSStartDate = "2026-06-10", CostGPSEndDate = "2026-06-05", PriceGPS = 100m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidCostGPSDate", exGpsDate.ErrorCode);
        await gpsSvc.CreateHQAsync(new PmtPaymentGPSCreateReq
        {
            PaymentGPSNo = "GPS-Q1", PmtMonth = "2026-06",
            Details = [new PmtPaymentGPSDtlInput { VIN = "VG1", CostGPSStartDate = "2026-06-01", CostGPSEndDate = "2026-06-30", PriceGPS = 100m }]
        }, "u1");
        var exGpsDupVin = await Assert.ThrowsAsync<CarDomainException>(() => gpsSvc.CreateHQAsync(new PmtPaymentGPSCreateReq
        {
            PaymentGPSNo = "GPS-Q2", PmtMonth = "2026-06", Details = [new PmtPaymentGPSDtlInput { VIN = "VG1", PriceGPS = 100m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidVin", exGpsDupVin.ErrorCode);
        Assert.Single((await gpsSvc.SearchHQAsync(new PmtPaymentGPSSearchFilter { PaymentGPSNo = "GPS-Q1", VIN = "VG1", HTVSignStatus = "P" })).Items);

        // #4 PmtPaymentPremium + #5 PmtPaymentPremiumS 2-child-doc VAT GroupBy(PaymentPremiumNo)
        var pSvc = new PmtPaymentPremiumService(db);
        var sSvc = new PmtPaymentPremiumSService(db);
        await pSvc.CreateHQAsync(new PmtPaymentPremiumCreateReq
        {
            PaymentPremiumNo = "PREM-G1", VAT = 8m,
            Details = [new PmtPaymentPremiumDtlInput { VIN = "VP-1", UnitPrice = 106m }] // 106 * 8% = 8.48 -> 8
        }, "u1");
        // Cannot create second while PREM-G1 is P
        var exPrevPrem = await Assert.ThrowsAsync<CarDomainException>(() => pSvc.CreateHQAsync(new PmtPaymentPremiumCreateReq
        {
            PaymentPremiumNo = "PREM-G2", VAT = 8m, Details = [new PmtPaymentPremiumDtlInput { VIN = "VP-2", UnitPrice = 106m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentPremium_Create_InvalidPrevPaymentPremiumStatus", exPrevPrem.ErrorCode);
        // Keyed UpdateHQAsync VIN not found
        var exPremVin404 = await Assert.ThrowsAsync<CarDomainException>(() => pSvc.UpdateHQAsync("PREM-G1", new PmtPaymentPremiumUpdateReq
        {
            Details = [new PmtPaymentPremiumDtlInput { VIN = "NO-SUCH-VIN", UnitPrice = 200m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentPremium_Update_Input_Detail_VINNotFound", exPremVin404.ErrorCode);
        await pSvc.Approve1HQAsync("PREM-G1", "u1"); await pSvc.Approve2HQAsync("PREM-G1", "u2");
        await pSvc.TCMSESignHQAsync("PREM-G1", "t1.pdf", "t"); await pSvc.HTVESignHQAsync("PREM-G1", "h1.pdf", "h");
        // Dup VIN even after F -> InvalidVINExist
        var exPremDupVin = await Assert.ThrowsAsync<CarDomainException>(() => pSvc.CreateHQAsync(new PmtPaymentPremiumCreateReq
        {
            PaymentPremiumNo = "PREM-G2", VAT = 8m, Details = [new PmtPaymentPremiumDtlInput { VIN = "VP-1", UnitPrice = 106m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentPremium_Create_Input_Detail_VINExistPaymentPremium", exPremDupVin.ErrorCode);
        await pSvc.CreateHQAsync(new PmtPaymentPremiumCreateReq
        {
            PaymentPremiumNo = "PREM-G2", VAT = 8m,
            Details = [new PmtPaymentPremiumDtlInput { VIN = "VP-2", UnitPrice = 106m }] // 106 * 8% = 8.48 -> 8
        }, "u1");
        await pSvc.Approve1HQAsync("PREM-G2", "u1"); await pSvc.Approve2HQAsync("PREM-G2", "u2");
        await pSvc.TCMSESignHQAsync("PREM-G2", "t2.pdf", "t"); await pSvc.HTVESignHQAsync("PREM-G2", "h2.pdf", "h");

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var ps = await sSvc.CreateHQAsync(new PmtPaymentPremiumSCreateReq
        {
            PaymentPremiumSNo = "PREMS-G1", PmtPeriodStartDTime = today, PmtPeriodEndDTime = today
        }, "u1");
        Assert.Equal(212m, ps.AmountTotal);
        Assert.Equal(16m, ps.VATAmountTotal); // 8 + 8 = 16 (NOT Round(212*8%=16.96) = 17)
        Assert.Single((await sSvc.SearchHQAsync(new PmtPaymentPremiumSSearchFilter { PaymentPremiumSNo = "PREMS-G1", VIN = "VP-2" })).Items);

        // #6 PmtPaymentStorage: continuous period, prev status, keyed update + VAT lock, delete R
        var stgSvc = new PmtPaymentStorageService(db);
        await stgSvc.CreateHQAsync(new PmtPaymentStorageCreateReq
        {
            PaymentStorageNo = "STG-Q1", PmtMonth = "2026-07", PmtPeriodStartDTime = "2026-07-01", PmtPeriodEndDTime = "2026-07-10", VAT = 10m,
            Details = [new PmtPaymentStorageDtlInput { VIN = "VS1", RefNo = "R1", AmountBCP = 100m, AmountLK = 200m }]
        }, "u1");
        var exStgVin = await Assert.ThrowsAsync<CarDomainException>(() => stgSvc.UpdateHQAsync("STG-Q1", new PmtPaymentStorageUpdateReq
        {
            VAT = 5m, Details = [new PmtPaymentStorageDtlInput { VIN = "VS1", RefNo = "BAD-REF", AmountBCP = 50m, AmountLK = 50m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentStorage_Update_Input_Detail_VINNotFound", exStgVin.ErrorCode);
        var stgUpd = await stgSvc.UpdateHQAsync("STG-Q1", new PmtPaymentStorageUpdateReq
        {
            VAT = 5m, Details = [new PmtPaymentStorageDtlInput { VIN = "VS1", RefNo = "R1", AmountBCP = 200m, AmountLK = 300m }]
        }, "u1");
        Assert.Equal(10m, stgUpd.VAT); // VAT locked
        Assert.Equal(500m, stgUpd.AmountTotal);

        var exGap = await Assert.ThrowsAsync<CarDomainException>(() => stgSvc.CreateHQAsync(new PmtPaymentStorageCreateReq
        {
            PaymentStorageNo = "STG-Q2", PmtMonth = "2026-07", PmtPeriodStartDTime = "2026-07-12", PmtPeriodEndDTime = "2026-07-15",
            Details = [new PmtPaymentStorageDtlInput { VIN = "VS2", RefNo = "R2", AmountBCP = 100m, AmountLK = 100m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodNotContinuous", exGap.ErrorCode);

        var exPrevStg = await Assert.ThrowsAsync<CarDomainException>(() => stgSvc.CreateHQAsync(new PmtPaymentStorageCreateReq
        {
            PaymentStorageNo = "STG-Q2", PmtMonth = "2026-07", PmtPeriodStartDTime = "2026-07-11", PmtPeriodEndDTime = "2026-07-15",
            Details = [new PmtPaymentStorageDtlInput { VIN = "VS2", RefNo = "R2", AmountBCP = 100m, AmountLK = 100m }]
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Pmt_PaymentStorage_Create_InvalidPrevPaymentStorageStatus", exPrevStg.ErrorCode);
        await stgSvc.RejectHQAsync("STG-Q1", "u2");
        await stgSvc.DeleteHQAsync("STG-Q1"); // R allowed

        // #7-#10 MstArea, MstBank, MstBankAccount, MstBankDealer
        var areaSvc = new MstAreaService(db);
        var exRoot = await Assert.ThrowsAsync<CarDomainException>(() => areaSvc.CreateAsync(new MstAreaCreateReq { AreaCode = "HN", AreaName = "HN", AreaRootCode = "NO-PARENT" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_Area_Create_InvalidAreaRootCode", exRoot.ErrorCode);
        await areaSvc.CreateAsync(new MstAreaCreateReq { AreaCode = "MB", AreaName = "Miền Bắc", Level = "1" }, "u1");
        var childArea = await areaSvc.CreateAsync(new MstAreaCreateReq { AreaCode = "MB-D", AreaName = "Đông Bắc", AreaRootCode = "MB" }, "u1");
        Assert.Equal("2", childArea.Level);
        Assert.Single((await areaSvc.SearchAsync(new MstAreaFilter { Level = "2" })).Items);

        var bankSvc = new MstBankService(db);
        var exProv = await Assert.ThrowsAsync<CarDomainException>(() => bankSvc.CreateAsync(new MstBankCreateReq { BankCode = "BIDV", BankName = "BIDV", ProvinceCode = "NO-PROV" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_Bank_Inmport_InvalidProvinceCode", exProv.ErrorCode);
        var exFlag = await Assert.ThrowsAsync<CarDomainException>(() => bankSvc.CreateAsync(new MstBankCreateReq { BankCode = "BIDV", BankName = "BIDV", FlagPaymentBank = "2" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_Bank_Create_InvalidFlagPaymentBank", exFlag.ErrorCode);

        var accSvc = new MstBankAccountService(db);
        var exDlrEmpty = await Assert.ThrowsAsync<CarDomainException>(() => accSvc.CreateAsync(new MstBankAccountCreateReq { AccountNo = "999", BankCode = "VCB", DealerCode = "", AccountName = "TK" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_BankAccount_Create_DealerCodeNullOrEmpty", exDlrEmpty.ErrorCode);

        var bdSvc = new MstBankDealerService(db);
        var exBdFlag = await Assert.ThrowsAsync<CarDomainException>(() => bdSvc.CreateAsync(new MstBankDealerCreateReq { DealerCode = "DL1", BankCode = "VCB", FlagBankGrt = "9" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_BankDealer_Create_InvalidFlagBankGrt", exBdFlag.ErrorCode);
    }
}
