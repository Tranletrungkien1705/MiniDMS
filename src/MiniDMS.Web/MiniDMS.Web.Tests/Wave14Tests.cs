using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 14 Turbo-A (14 controller nghiệp vụ phi-Rpt* 2023.3.DMS.Sales):
/// Positive CRUD + State Machine + Anti-wipe + LIKE escape + Negative (400/404/409).
/// </summary>
public class Wave14Tests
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

    // 1. AutoMapVINDistributionSumRate
    [Fact]
    public async Task AutoMapVINDistributionSumRate_Crud_AntiWipe_LikeEscape_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new AutoMapVINDistributionSumRateService(db);

        // Negative: tổng != 100 -> 400
        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new AutoMapVINDistributionSumRateCreateReq
            {
                ModelCode = "M1", SpecCode = "S1", ColorExtCode = "C1", MBVal = 40, MTVal = 30, MNVal = 20
            }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var c1 = await svc.CreateAsync(new AutoMapVINDistributionSumRateCreateReq
        {
            ModelCode = "BN7I_50%", SpecCode = "S1", ColorExtCode = "PW6", ModelName = "Accent",
            MBVal = 50, MTVal = 20, MNVal = 30
        }, "u1");
        await svc.CreateAsync(new AutoMapVINDistributionSumRateCreateReq
        {
            ModelCode = "BN7IX50X", SpecCode = "S1", ColorExtCode = "PW6",
            MBVal = 30, MTVal = 30, MNVal = 40
        }, "u1");

        // Duplicate -> 409
        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new AutoMapVINDistributionSumRateCreateReq
            {
                ModelCode = "BN7I_50%", SpecCode = "S1", ColorExtCode = "PW6", MBVal = 50, MTVal = 25, MNVal = 25
            }, "u1"));
        Assert.Equal(409, ex409.StatusCode);

        // LIKE escape %/_
        var found = await svc.SearchAsync(new AutoMapVINDistributionSumRateSearchFilter { KeyWord = "50%" });
        Assert.Single(found.Items);
        Assert.Equal("BN7I_50%", found.Items[0].ModelCode);

        // Partial update anti-wipe (ModelName omitted -> preserved)
        var upd = await svc.UpdateAsync("BN7I_50%", "S1", "PW6", new AutoMapVINDistributionSumRateUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Accent", upd.ModelName);
        Assert.Equal(50m, upd.MBVal);
        Assert.Equal("0", upd.FlagActive);

        await svc.DeleteAsync("BN7I_50%", "S1", "PW6", "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync("BN7I_50%", "S1", "PW6", "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 2. DlrContractDtlHis
    [Fact]
    public async Task DlrContractDtlHis_Snapshot_Search_GetByKey_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new DlrContractDtlHisService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() => svc.GetByKeyAsync("", "", ""));
        Assert.Equal(400, ex400.StatusCode);
        var exPartial = await Assert.ThrowsAsync<CarDomainException>(() => svc.GetByKeyAsync("2026-06-01 10:00:00", "HD1", ""));
        Assert.Equal(400, exPartial.StatusCode);

        await svc.CreateSnapshotAsync(new DlrContractDtlHisCreateReq
        {
            DealerCode = "VS058", DlrContractNo = "HD_50%_01", VersionDTimeCurr = "2026-06-01 10:00:00",
            UpdateBy = "u1", ModelCode = "BN7I", SpecCode = "S1", ColorCode = "PW6", Qty = 2
        }, "u1");
        await svc.CreateSnapshotAsync(new DlrContractDtlHisCreateReq
        {
            DealerCode = "VS058", DlrContractNo = "HDX50X01", VersionDTimeCurr = "2026-06-01 10:00:00",
            UpdateBy = "u1", ModelCode = "BN7I", SpecCode = "S2", ColorCode = "PW6", Qty = 1
        }, "u1");

        var search = await svc.SearchAsync(new DlrContractDtlHisSearchFilter { DlrContractNo = "50%" });
        Assert.Single(search.Items);
        Assert.Equal(2m, search.Items[0].TotalQty);

        var dtls = await svc.GetByKeyAsync("2026-06-01 10:00:00", "HD_50%_01", "u1");
        Assert.Single(dtls);
    }

    // 3. RQBankingTransactions
    [Fact]
    public async Task RQBankingTransactions_Workflow_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new RQBankingTransactionsService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateDLAsync(new RQBankingTransCreateReq { DealerCode = "", BankCode = "VCB" }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var c = await svc.CreateDLAsync(new RQBankingTransCreateReq
        {
            DealerCode = "VS058", BankCode = "VCB", BizResNumber = "010123", Remark = "Initial",
            Pmts = [new RQBankingTransPmtInput { TransferAmount = 100m, LoanPeriod = 6, InvoiceNo = "INV-01", Representative = "Rep A" }],
            PmtDtls = [new RQBankingTransPmtDtlInput { CarId = "CAR-1", VIN = "VIN1", PMTAmount = 100m }],
            Grts = [new RQBankingTransGrtInput { TotalAmount = 50m, GrtRecPosition = "GĐ" }],
            AttachFiles = [new RQBankingTransAttachFileInput { BkTransFileName = "hd.pdf", BkTransFileType = "GNBLTT" }]
        }, "u1");
        Assert.Equal("P", c.BkTransStatus);
        Assert.Single(c.AttachFiles);
        var json = JsonSerializer.Serialize(c);
        Assert.Contains("CAR-1", json);

        // Dup -> 409
        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateDLAsync(new RQBankingTransCreateReq { RQ_BankingTransNo = c.RQ_BankingTransNo, DealerCode = "VS058", BankCode = "VCB" }, "u1"));
        Assert.Equal(409, ex409.StatusCode);

        // Anti-wipe update + AttachFiles non-null replace (verify no double-remove bug)
        var u = await svc.UpdateDLAsync(c.RQ_BankingTransNo, new RQBankingTransUpdateReq { Remark = "Updated" }, "u2");
        Assert.Equal("010123", u.BizResNumber);
        Assert.Single(u.PmtDtls);
        Assert.Single(u.AttachFiles);

        var uAttach = await svc.UpdateDLAsync(c.RQ_BankingTransNo, new RQBankingTransUpdateReq
        {
            AttachFiles =
            [
                new RQBankingTransAttachFileInput { BkTransFileName = "hd2.pdf", BkTransFilePath = "/files/hd2.pdf", BkTransFileType = "GNBLTT" },
                new RQBankingTransAttachFileInput { BkTransFileName = "hd3.pdf", BkTransFilePath = "/files/hd3.pdf", BkTransFileType = "HDBH" }
            ]
        }, "u2");
        Assert.Equal(2, uAttach.AttachFiles.Count);
        Assert.Equal("hd2.pdf", uAttach.AttachFiles[0].BkTransFileName);
        Assert.Equal("Updated", uAttach.Remark);

        var pushed = await svc.PushBankDLAsync(c.RQ_BankingTransNo, "u2");
        Assert.Equal("A", pushed.BkTransStatus);

        // Cannot delete after push
        var exDel = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteDLAsync(c.RQ_BankingTransNo, "u2"));
        Assert.Equal(400, exDel.StatusCode);

        // Cannot cancel when BkTransBankStatus == A1/A2/A3 -> 409
        var cBankA1 = await svc.CreateDLAsync(new RQBankingTransCreateReq { DealerCode = "VS058", BankCode = "VCB" }, "u1");
        await svc.PushBankDLAsync(cBankA1.RQ_BankingTransNo, "u2");
        cBankA1.BkTransBankStatus = "A1";
        await db.SaveChangesAsync();
        var exBankCancel = await Assert.ThrowsAsync<CarDomainException>(() => svc.CancelDLAsync(cBankA1.RQ_BankingTransNo, "u2"));
        Assert.Equal(409, exBankCancel.StatusCode);

        var cancelled = await svc.CancelDLAsync(c.RQ_BankingTransNo, "u2");
        Assert.Equal("C", cancelled.BkTransStatus);

        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.PushBankDLAsync("NO_SUCH", "u1"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 4. RecCretaFLAwardMinutes
    [Fact]
    public async Task RecCretaFLAwardMinutes_Workflow_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new RecCretaFLAwardMinutesService(db);

        var exEmptyDealer = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RecCretaFLAwardMinutesCreateReq { DealerCode = "", Details = [new RecCretaFLAwardMinutesDtlInput { RefNo = "R0", PointsBeforeVAT = 100m }] }, "u1"));
        Assert.Equal("ErridNDMSSales.Rec_CretaFLAwardMinutes_Create_DealerCodeIsEmpty", exEmptyDealer.ErrorCode);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RecCretaFLAwardMinutesCreateReq { DealerCode = "VS058", Details = [] }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var c = await svc.CreateHQAsync(new RecCretaFLAwardMinutesCreateReq
        {
            DealerCode = "VS058", DealerName = "DL1",
            Details = [new RecCretaFLAwardMinutesDtlInput { RefNo = "R1", PointsBeforeVAT = 1000m, VAT = 10m }]
        }, "u1");
        Assert.Equal(1100m, c.Details[0].PointsWithVAT);

        var u = await svc.UpdateHQAsync(c.CretaFLAwardMinutesNo, new RecCretaFLAwardMinutesUpdateReq { FileName = "f1.pdf" }, "u2");
        Assert.Equal("DL1", u.DealerName);
        Assert.Single(u.Details);

        await svc.Approve1HQAsync(c.CretaFLAwardMinutesNo, "u2");
        await svc.Approve2HQAsync(c.CretaFLAwardMinutesNo, "u3");
        // Reject at A2 -> 409 (only P/A1 allowed)
        var exRejA2 = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync(c.CretaFLAwardMinutesNo, "u3"));
        Assert.Equal(409, exRejA2.StatusCode);

        var fin = await svc.DLESignDLAsync(c.CretaFLAwardMinutesNo, "signed.pdf", "u4");
        Assert.Equal("F", fin.CretaFLAwardMinutesStatus);

        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync("NO_SUCH", "u1"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 5. RecDLConfirmTVBHAwardMinutes
    [Fact]
    public async Task RecDLConfirmTVBHAwardMinutes_Workflow_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new RecDLConfirmTVBHAwardMinutesService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RecDLConfirmTVBHCreateReq { DealerCode = "VS058", Details = [] }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var exNoDis = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RecDLConfirmTVBHCreateReq { DealerCode = "VS058", Details = [new RecDLConfirmTVBHDtlInput { VIN = "V1", OficialDisNumber = "", SupportCosts = 1000m }] }, "u1"));
        Assert.Equal(400, exNoDis.StatusCode);

        var c = await svc.CreateHQAsync(new RecDLConfirmTVBHCreateReq
        {
            DealerCode = "VS058", DealerName = "DL1",
            Details = [new RecDLConfirmTVBHDtlInput { VIN = "V1", OficialDisNumber = "CV1", SMCode = "SM1", SupportCosts = 2_000_000m }]
        }, "u1");
        var u = await svc.UpdateHQAsync(c.DLConfirmTVBHAwardMinutesNo, new RecDLConfirmTVBHUpdateReq { FileName = "a.pdf" }, "u2");
        Assert.Equal("DL1", u.DealerName);
        Assert.Single(u.Details);

        await svc.Approve1HQAsync(c.DLConfirmTVBHAwardMinutesNo, "u2");
        await svc.Approve2HQAsync(c.DLConfirmTVBHAwardMinutesNo, "u3");
        var exRejA2 = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync(c.DLConfirmTVBHAwardMinutesNo, "u3"));
        Assert.Equal(409, exRejA2.StatusCode);

        var fin = await svc.DLESignDLAsync(c.DLConfirmTVBHAwardMinutesNo, "dl.pdf", "u4");
        Assert.Equal("F", fin.DLConfirmTVBHAwardMinutesStatus);

        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.Approve1HQAsync("NONE", "u1"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 6. RecHTVConfirmTVBHAwardMinutes
    [Fact]
    public async Task RecHTVConfirmTVBHAwardMinutes_Workflow_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new RecHTVConfirmTVBHAwardMinutesService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RecHTVConfirmTVBHCreateReq
            {
                Details = [new RecHTVConfirmTVBHDtlInput { DealerCode = "VS058", RefNo = "R1", TotalAmount = -1m }]
            }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var c = await svc.CreateHQAsync(new RecHTVConfirmTVBHCreateReq
        {
            Details = [new RecHTVConfirmTVBHDtlInput { DealerCode = "VS058", RefNo = "R1", TotalAmount = 5_000_000m }]
        }, "u1");
        await svc.Approve1HQAsync(c.HTVConfirmTVBHAwardMinutesNo, "u2");
        await svc.Approve2HQAsync(c.HTVConfirmTVBHAwardMinutesNo, "u3");
        var exRejA2 = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync(c.HTVConfirmTVBHAwardMinutesNo, "u3"));
        Assert.Equal(409, exRejA2.StatusCode);

        var fin = await svc.HTVESignHQAsync(c.HTVConfirmTVBHAwardMinutesNo, "htv.pdf", "u4");
        Assert.Equal("F", fin.HTVConfirmTVBHAwardMinutesStatus);

        var exReject = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync(c.HTVConfirmTVBHAwardMinutesNo, "u5"));
        Assert.Equal(409, exReject.StatusCode);
    }

    // 7. RecSaleAwardMinutes
    [Fact]
    public async Task RecSaleAwardMinutes_Workflow_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new RecSaleAwardMinutesService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateMultiHQAsync(new RecSaleAwardMinutesCreateReq
            {
                DealerCode = "VS058",
                Details = [new RecSaleAwardMinutesDtlInput { VIN = "V1", DocumentNo = "CV1", AmountAward = 0m }]
            }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var c = await svc.CreateMultiHQAsync(new RecSaleAwardMinutesCreateReq
        {
            DealerCode = "VS058", DealerName = "DL1",
            Details = [new RecSaleAwardMinutesDtlInput { VIN = "V1", DocumentNo = "CV1", AmountAward = 3_000_000m }]
        }, "u1");
        var exEmptyDoc = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateHQAsync(c.SaleAwardMinutesNo, new RecSaleAwardMinutesUpdateReq
            {
                Details = [new RecSaleAwardMinutesDtlInput { VIN = "V1", DocumentNo = "", AmountAward = 3_000_000m }]
            }, "u2"));
        Assert.Equal(400, exEmptyDoc.StatusCode);

        var u = await svc.UpdateHQAsync(c.SaleAwardMinutesNo, new RecSaleAwardMinutesUpdateReq { FileName = "s.pdf" }, "u2");
        Assert.Equal("DL1", u.DealerName);

        await svc.Approve1HQAsync(c.SaleAwardMinutesNo, "u2");
        await svc.Approve2HQAsync(c.SaleAwardMinutesNo, "u3");
        var exRejA2 = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync(c.SaleAwardMinutesNo, "u3"));
        Assert.Equal(409, exRejA2.StatusCode);

        var fin = await svc.FinishDLAsync(c.SaleAwardMinutesNo, "fin.pdf", "u4");
        Assert.Equal("F", fin.SaleAwardMinutesStatus);
    }

    // 8. PmtPaymentAVM & 9. PmtPaymentAVMS
    [Fact]
    public async Task PmtPaymentAVM_And_AVMS_Workflow_AutoCollect_Overlap()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var avmSvc = new PmtPaymentAVMService(db);
        var avmsSvc = new PmtPaymentAVMSService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            avmSvc.CreateHQAsync(new PmtPaymentAVMCreateReq { VAT = 10, Details = [] }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var avm = await avmSvc.CreateHQAsync(new PmtPaymentAVMCreateReq
        {
            VAT = 10m,
            Details = [new PmtPaymentAVMDtlInput { VIN = "VIN-AVM-01", AVMCode = "AVM1", UnitPrice = 5_000_000m }]
        }, "u1");
        var upd = await avmSvc.UpdateHQAsync(avm.PaymentAVMNo, new PmtPaymentAVMUpdateReq { FileInvName = "inv.pdf" }, "u2");
        Assert.Equal(10m, upd.VAT);
        Assert.Single(upd.Details);

        await avmSvc.Approve1HQAsync(avm.PaymentAVMNo, "u2");
        await avmSvc.Approve2HQAsync(avm.PaymentAVMNo, "u3");
        await avmSvc.TCMSESignHQAsync(avm.PaymentAVMNo, "tcms.pdf", "u4");
        var fin = await avmSvc.HTVESignHQAsync(avm.PaymentAVMNo, "htv.pdf", "u5");
        Assert.Equal("F", fin.PaymentAVMStatus);

        // AVMS auto-collects from finished AVM in period
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var avms = await avmsSvc.CreateHQAsync(new PmtPaymentAVMSCreateReq
        {
            PmtPeriodStartDTime = today,
            PmtPeriodEndDTime = today
        }, "u1");
        Assert.Equal(5_000_000m, avms.AmountTotal);
        Assert.Equal(500_000m, avms.VATAmountTotal);
        Assert.Single(avms.Details);

        // Overlap -> 409
        var exOverlap = await Assert.ThrowsAsync<CarDomainException>(() =>
            avmsSvc.CreateHQAsync(new PmtPaymentAVMSCreateReq
            {
                PmtPeriodStartDTime = today, PmtPeriodEndDTime = today,
                Details = [new PmtPaymentAVMSDtlInput { VIN = "VIN-AVM-02", UnitPrice = 1000m }]
            }, "u1"));
        Assert.Equal(409, exOverlap.StatusCode);

        // Mixed VAT -> 400
        var nextDay = DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd");
        var exMixedVat = await Assert.ThrowsAsync<CarDomainException>(() =>
            avmsSvc.CreateHQAsync(new PmtPaymentAVMSCreateReq
            {
                PmtPeriodStartDTime = nextDay, PmtPeriodEndDTime = nextDay,
                Details =
                [
                    new PmtPaymentAVMSDtlInput { VIN = "VIN-M1", UnitPrice = 1000m, VAT = 8m },
                    new PmtPaymentAVMSDtlInput { VIN = "VIN-M2", UnitPrice = 1000m, VAT = 10m }
                ]
            }, "u1"));
        Assert.Equal(400, exMixedVat.StatusCode);
    }

    // 10. PmtPaymentAVN & 11. PmtPaymentAVNS
    [Fact]
    public async Task PmtPaymentAVN_And_AVNS_Workflow_Overlap_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var avnSvc = new PmtPaymentAVNService(db);
        var avnsSvc = new PmtPaymentAVNSService(db);

        var avn = await avnSvc.CreateHQAsync(new PmtPaymentAVNCreateReq
        {
            VAT = 10m,
            Details = [new PmtPaymentAVNDtlInput { VIN = "VIN-AVN-01", AVNCode = "AVN10", UnitPrice = 8_000_000m }]
        }, "u1");
        await avnSvc.Approve1HQAsync(avn.PaymentAVNNo, "u2");
        await avnSvc.Approve2HQAsync(avn.PaymentAVNNo, "u3");
        await avnSvc.TCMSESignHQAsync(avn.PaymentAVNNo, "tcms.pdf", "u4");
        var fin = await avnSvc.HTVESignHQAsync(avn.PaymentAVNNo, "htv.pdf", "u5");
        Assert.Equal("F", fin.PaymentAVNStatus);

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var avns = await avnsSvc.CreateHQAsync(new PmtPaymentAVNSCreateReq
        {
            PmtPeriodStartDTime = today, PmtPeriodEndDTime = today
        }, "u1");
        Assert.Equal(8_000_000m, avns.AmountTotal);
        Assert.Equal(800_000m, avns.VATAmountTotal);

        await avnsSvc.Approve1HQAsync(avns.PaymentAVNSNo, "u2");
        await avnsSvc.Approve2HQAsync(avns.PaymentAVNSNo, "u3");
        await avnsSvc.TCMSESignHQAsync(avns.PaymentAVNSNo, "tcms.pdf", "u4");
        var finS = await avnsSvc.HTVESignHQAsync(avns.PaymentAVNSNo, "htv.pdf", "u5");
        Assert.Equal("F", finS.PaymentAVNSStatus);

        var nextDay = DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd");
        var exMixedVat = await Assert.ThrowsAsync<CarDomainException>(() =>
            avnsSvc.CreateHQAsync(new PmtPaymentAVNSCreateReq
            {
                PmtPeriodStartDTime = nextDay, PmtPeriodEndDTime = nextDay,
                Details =
                [
                    new PmtPaymentAVNSDtlInput { VIN = "VIN-N1", UnitPrice = 1000m, VAT = 8m },
                    new PmtPaymentAVNSDtlInput { VIN = "VIN-N2", UnitPrice = 1000m, VAT = 10m }
                ]
            }, "u1"));
        Assert.Equal(400, exMixedVat.StatusCode);

        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.DeleteHQAsync("NO_SUCH", "u1"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 12. PmtPaymentBD
    [Fact]
    public async Task PmtPaymentBD_Workflow_PeriodGuards_AntiWipe()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new PmtPaymentBDService(db);

        // Negative: period outside PmtMonth -> 400
        var exOutMonth = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new PmtPaymentBDCreateReq
            {
                PmtMonth = "2026-06", PmtPeriodStartDTime = "2026-05-30", PmtPeriodEndDTime = "2026-06-15",
                Details = [new PmtPaymentBDDtlInput { VIN = "V1", BDAmount = 1_000_000m }]
            }, "u1"));
        Assert.Equal(400, exOutMonth.StatusCode);

        var c = await svc.CreateHQAsync(new PmtPaymentBDCreateReq
        {
            PmtMonth = "2026-06", PmtPeriodStartDTime = "2026-06-01", PmtPeriodEndDTime = "2026-06-15", VAT = 10m,
            Details = [new PmtPaymentBDDtlInput { VIN = "V1", StorageCode = "K1", BDAmount = 1_500_000m }]
        }, "u1");
        Assert.Equal("2026-06-01", c.PmtMonth);
        Assert.Equal(1_500_000m, c.AmountTotal);

        // Overlap -> 409
        var exOverlap = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new PmtPaymentBDCreateReq
            {
                PmtMonth = "2026-06", PmtPeriodStartDTime = "2026-06-10", PmtPeriodEndDTime = "2026-06-20",
                Details = [new PmtPaymentBDDtlInput { VIN = "V2", BDAmount = 500_000m }]
            }, "u1"));
        Assert.Equal(409, exOverlap.StatusCode);

        var u = await svc.UpdateHQAsync(c.PaymentBDNo, new PmtPaymentBDUpdateReq { FileInvPath = "/inv/bd.pdf" }, "u2");
        Assert.Equal(10m, u.VAT);
        Assert.Single(u.Details);

        await svc.Approve1HQAsync(c.PaymentBDNo, "u2");
        // Reject at A1 -> 409 (BD only allows P/P/P)
        var exRejA1 = await Assert.ThrowsAsync<CarDomainException>(() => svc.RejectHQAsync(c.PaymentBDNo, "u2"));
        Assert.Equal(409, exRejA1.StatusCode);

        await svc.Approve2HQAsync(c.PaymentBDNo, "u3");
        await svc.TCMSESignHQAsync(c.PaymentBDNo, "tcms.pdf", "u4");
        var fin = await svc.HTVESignHQAsync(c.PaymentBDNo, "htv.pdf", "u5");
        Assert.Equal("F", fin.PaymentBDStatus);
    }

    // 13. PmtPaymentELB & 14. PmtPaymentELBS
    [Fact]
    public async Task PmtPaymentELB_And_ELBS_Workflow_AutoCollect_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var elbSvc = new PmtPaymentELBService(db);
        var elbsSvc = new PmtPaymentELBSService(db);

        var elb = await elbSvc.CreateHQAsync(new PmtPaymentELBCreateReq
        {
            VAT = 8m,
            Details = [new PmtPaymentELBDtlInput { VIN = "VIN-ELB-01", AVMCode = "ELB1", UnitPrice = 250_000m }]
        }, "u1");
        await elbSvc.Approve1HQAsync(elb.PaymentELBNo, "u2");
        await elbSvc.Approve2HQAsync(elb.PaymentELBNo, "u3");
        await elbSvc.TCMSESignHQAsync(elb.PaymentELBNo, "tcms.pdf", "u4");
        var fin = await elbSvc.HTVESignHQAsync(elb.PaymentELBNo, "htv.pdf", "u5");
        Assert.Equal("F", fin.PaymentELBStatus);

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var elbs = await elbsSvc.CreateHQAsync(new PmtPaymentELBSCreateReq
        {
            PmtPeriodStartDTime = today, PmtPeriodEndDTime = today
        }, "u1");
        Assert.Equal(250_000m, elbs.AmountTotal);
        Assert.Equal(20_000m, elbs.VATAmountTotal);

        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            elbsSvc.CreateHQAsync(new PmtPaymentELBSCreateReq
            {
                PmtPeriodStartDTime = today, PmtPeriodEndDTime = today,
                Details = [new PmtPaymentELBSDtlInput { VIN = "VIN-ELB-02", UnitPrice = 100m }]
            }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        var nextDay = DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd");
        var exMixedVat = await Assert.ThrowsAsync<CarDomainException>(() =>
            elbsSvc.CreateHQAsync(new PmtPaymentELBSCreateReq
            {
                PmtPeriodStartDTime = nextDay, PmtPeriodEndDTime = nextDay,
                Details =
                [
                    new PmtPaymentELBSDtlInput { VIN = "VIN-E1", UnitPrice = 1000m, VAT = 8m },
                    new PmtPaymentELBSDtlInput { VIN = "VIN-E2", UnitPrice = 1000m, VAT = 10m }
                ]
            }, "u1"));
        Assert.Equal(400, exMixedVat.StatusCode);
    }
}
