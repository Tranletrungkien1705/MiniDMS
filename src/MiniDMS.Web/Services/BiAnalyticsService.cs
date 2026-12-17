using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public sealed record BankCreditUtilizationRow(
    string DealerCode,
    string DealerName,
    string BankCode,
    string BankName,
    string CreditContractNo,
    decimal CreditLimit,
    decimal ActiveGuaranteeTotal,
    decimal OpenExposure,
    decimal AvailableLimit,
    decimal UtilizationPercent,
    int ActiveGuaranteeCount,
    int ExpiringSoonCount,
    int OverdueCount,
    decimal OverdueAmount,
    string RiskLevel);

public sealed record GuaranteeAgingBucket(string Bucket, int Count, decimal Amount);

public sealed record CreditGuaranteeBiResponse(
    DateTime GeneratedAt,
    decimal TotalCreditLimit,
    decimal TotalOpenExposure,
    decimal TotalAvailableLimit,
    decimal OverallUtilizationPercent,
    int TotalActiveGuarantees,
    int ExpiringSoonGuarantees,
    int OverdueGuarantees,
    decimal OverdueAmount,
    List<GuaranteeAgingBucket> AgingBuckets,
    List<BankCreditUtilizationRow> Items);

public sealed record WorkflowStageMetric(
    string Key,
    string Label,
    int Total,
    int Pending,
    int Approved,
    int Finished,
    string Hint);

public sealed record WorkflowFunnelBiResponse(
    DateTime GeneratedAt,
    List<WorkflowStageMetric> Stages);

public interface IBiAnalyticsService
{
    Task<CreditGuaranteeBiResponse> GetCreditGuaranteeUtilizationAsync(string? dealerCode = null, string? bankCode = null);
    Task<WorkflowFunnelBiResponse> GetWorkflowFunnelAsync();
    Task<byte[]> ExportCreditUtilizationXlsxAsync(string? dealerCode = null, string? bankCode = null);
    Task<byte[]> ExportCreditUtilizationPdfAsync(string? dealerCode = null, string? bankCode = null);
}

public class BiAnalyticsService(AppDbContext db) : IBiAnalyticsService
{
    static BiAnalyticsService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<CreditGuaranteeBiResponse> GetCreditGuaranteeUtilizationAsync(string? dealerCode = null, string? bankCode = null)
    {
        var today = DateTime.Today;
        var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(d => d.DealerCode, d => d.DealerName, StringComparer.OrdinalIgnoreCase);
        var banks = await db.MstBanks.AsNoTracking().ToDictionaryAsync(b => b.BankCode, b => b.BankName, StringComparer.OrdinalIgnoreCase);

        var bdQuery = db.MstBankDealers.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(dealerCode))
        {
            var dc = dealerCode.Trim();
            bdQuery = bdQuery.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(bankCode))
        {
            var bc = bankCode.Trim();
            bdQuery = bdQuery.Where(x => x.BankCode == bc);
        }
        var bankDealers = await bdQuery.OrderBy(x => x.DealerCode).ThenBy(x => x.BankCode).AsNoTracking().ToListAsync();

        var grtQuery = db.PmtGuarantees.AsNoTracking()
            .Where(g => g.GuaranteeStatus == "A" || g.GuaranteeStatus == "P");
        if (!string.IsNullOrWhiteSpace(dealerCode))
        {
            var dc = dealerCode.Trim();
            grtQuery = grtQuery.Where(g => g.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(bankCode))
        {
            var bc = bankCode.Trim();
            grtQuery = grtQuery.Where(g => g.BankCode == bc);
        }
        var activeGrts = await grtQuery.AsNoTracking().ToListAsync();

        var pairs = new Dictionary<string, (string Dealer, string Bank, decimal Limit, string? ContractNo, string? BankName, string? DealerName)>(StringComparer.OrdinalIgnoreCase);
        foreach (var bd in bankDealers)
        {
            var k = $"{bd.DealerCode}|{bd.BankCode}";
            pairs[k] = (bd.DealerCode, bd.BankCode, bd.CreditAmount, bd.CreditContractNo, bd.BankName, bd.DealerName);
        }
        foreach (var g in activeGrts)
        {
            var k = $"{g.DealerCode}|{g.BankCode}";
            if (!pairs.ContainsKey(k))
                pairs[k] = (g.DealerCode, g.BankCode, 0m, null, g.BankName, null);
        }

        var rows = new List<BankCreditUtilizationRow>();
        foreach (var kv in pairs.Values.OrderBy(x => x.Dealer).ThenBy(x => x.Bank))
        {
            var matching = activeGrts
                .Where(g => string.Equals(g.DealerCode, kv.Dealer, StringComparison.OrdinalIgnoreCase)
                         && string.Equals(g.BankCode, kv.Bank, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var activeTotal = matching.Sum(g => g.TotalAmount);
            var openExposure = matching.Where(g => g.DateEnd == null).Sum(g => g.AvailableGuarantee);
            var limit = kv.Limit;
            var available = limit > 0 ? Math.Max(0m, limit - openExposure) : 0m;
            var utilPct = limit > 0 ? Math.Round(openExposure * 100m / limit, 1) : (openExposure > 0 ? 100m : 0m);

            var expiringSoon = matching.Count(g => g.DateEnd == null && g.DateExpired.Date >= today && g.DateExpired.Date <= today.AddDays(5));
            var overdueList = matching.Where(g => g.DateEnd == null && g.DateExpired.Date < today && g.AvailableGuarantee > 0m).ToList();
            var overdueAmt = overdueList.Sum(g => g.AvailableGuarantee);

            var risk = overdueList.Count > 0 || utilPct >= 95m
                ? "HIGH"
                : (expiringSoon > 0 || utilPct >= 75m ? "MEDIUM" : "LOW");

            var dName = kv.DealerName ?? (dealers.TryGetValue(kv.Dealer, out var dn) ? dn : kv.Dealer);
            var bName = kv.BankName ?? (banks.TryGetValue(kv.Bank, out var bn) ? bn : kv.Bank);

            rows.Add(new BankCreditUtilizationRow(
                kv.Dealer,
                dName,
                kv.Bank,
                bName,
                kv.ContractNo ?? "—",
                limit,
                activeTotal,
                openExposure,
                available,
                utilPct,
                matching.Count,
                expiringSoon,
                overdueList.Count,
                overdueAmt,
                risk));
        }

        var openItems = activeGrts.Where(g => g.DateEnd == null && g.AvailableGuarantee > 0m).ToList();
        var buckets = new List<GuaranteeAgingBucket>
        {
            MakeBucket("Còn hạn (> 5 ngày)", openItems.Where(g => g.DateExpired.Date > today.AddDays(5))),
            MakeBucket("Sắp đến hạn (≤ 5 ngày)", openItems.Where(g => g.DateExpired.Date >= today && g.DateExpired.Date <= today.AddDays(5))),
            MakeBucket("Quá hạn 1–15 ngày", openItems.Where(g => g.DateExpired.Date < today && g.DateExpired.Date >= today.AddDays(-15))),
            MakeBucket("Quá hạn > 15 ngày", openItems.Where(g => g.DateExpired.Date < today.AddDays(-15)))
        };

        var totalLimit = rows.Sum(r => r.CreditLimit);
        var totalOpen = rows.Sum(r => r.OpenExposure);
        var totalAvail = totalLimit > 0 ? Math.Max(0m, totalLimit - totalOpen) : 0m;
        var overallPct = totalLimit > 0 ? Math.Round(totalOpen * 100m / totalLimit, 1) : 0m;

        return new CreditGuaranteeBiResponse(
            DateTime.Now,
            totalLimit,
            totalOpen,
            totalAvail,
            overallPct,
            openItems.Count,
            buckets[1].Count,
            buckets[2].Count + buckets[3].Count,
            buckets[2].Amount + buckets[3].Amount,
            buckets,
            rows);
    }

    public async Task<WorkflowFunnelBiResponse> GetWorkflowFunnelAsync()
    {
        var sorAll = await db.OrdSalesOrderRoots.AsNoTracking().Select(x => x.SORStatus).ToListAsync();
        var carAll = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1").Select(c => new { c.VIN, c.DeliveryStatus, c.PaymentStatus }).ToListAsync();
        var ctrAll = await db.CtDealerContracts.AsNoTracking().Select(c => new { c.DlrCtrStatus, c.HTCSignStatus, c.BankCodeMD }).ToListAsync();
        var grtAll = await db.PmtGuarantees.AsNoTracking().Select(g => g.GuaranteeStatus).ToListAsync();
        var doAll = await db.CarDeliveryOrders.AsNoTracking().Select(d => d.DeliveryOrderStatus).ToListAsync();
        var dealAll = await db.DlsDeals.AsNoTracking().Select(d => d.ApproveDTime != null).ToListAsync();
        var vatAll = await db.VatHtcInvoices.AsNoTracking().Select(v => v.VatHTCStatus).ToListAsync();

        var stages = new List<WorkflowStageMetric>
        {
            new("SOR", "1. Đặt hàng ĐL (SOR)",
                sorAll.Count,
                sorAll.Count(s => s == "P"),
                sorAll.Count(s => s == "A" || s == "A1" || s == "A2"),
                sorAll.Count(s => s == "F"),
                "P → A1/A2 → F"),
            new("CAR", "2. Xe & Ghép VIN",
                carAll.Count,
                carAll.Count(c => string.IsNullOrWhiteSpace(c.VIN)),
                carAll.Count(c => !string.IsNullOrWhiteSpace(c.VIN) && c.DeliveryStatus != "F"),
                carAll.Count(c => c.DeliveryStatus == "F"),
                "Sinh từ SOR & Auto_MapVIN"),
            new("CTR", "3. Hợp đồng ĐL (DC)",
                ctrAll.Count,
                ctrAll.Count(c => c.DlrCtrStatus == "NS"),
                ctrAll.Count(c => c.HTCSignStatus == "A1"),
                ctrAll.Count(c => c.DlrCtrStatus == "S"),
                "NS → ĐL ký → HTC A1/A2 (S)"),
            new("GRT", "4. Bảo lãnh NH",
                grtAll.Count,
                grtAll.Count(s => s == "P"),
                grtAll.Count(s => s == "A"),
                grtAll.Count(s => s == "F"),
                "Kiểm soát hạn mức Mst_BankDealer"),
            new("DO", "5. Lệnh xuất xe (LXX)",
                doAll.Count,
                doAll.Count(s => s == "P"),
                doAll.Count(s => s == "A1" || s == "A2"),
                doAll.Count(s => s == "F"),
                "P → A1 → A2 (Xuất kho) → F"),
            new("DEAL", "6. Bán lẻ & VAT",
                dealAll.Count,
                dealAll.Count(a => !a),
                vatAll.Count(s => s == "P"),
                dealAll.Count(a => a),
                $"Deal duyệt: {dealAll.Count(a => a)} · VAT phát hành: {vatAll.Count(s => s == "F")}")
        };

        return new WorkflowFunnelBiResponse(DateTime.Now, stages);
    }

    public async Task<byte[]> ExportCreditUtilizationXlsxAsync(string? dealerCode = null, string? bankCode = null)
    {
        var bi = await GetCreditGuaranteeUtilizationAsync(dealerCode, bankCode);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("HanMuc_BaoLanh");
        MiniDMS.Controllers.ApiExportPdfController.WriteStyledTableSheet(
            ws,
            "BÁO CÁO BI SỬ DỤNG HẠN MỨC TÍN DỤNG & BẢO LÃNH NGÂN HÀNG",
            $"Tổng hạn mức: {bi.TotalCreditLimit:N0} ₫ · Dư nợ BL đang mở: {bi.TotalOpenExposure:N0} ₫ ({bi.OverallUtilizationPercent}%) · Quá hạn: {bi.OverdueAmount:N0} ₫",
            ["Mã ĐL", "Tên Đại lý", "Mã NH", "Ngân hàng", "Số HĐ Tín dụng", "Hạn mức (₫)", "Dư nợ BL mở (₫)", "Còn khả dụng (₫)", "% Sử dụng", "SL BL", "Sắp hạn", "Quá hạn", "Giá trị quá hạn (₫)", "Mức rủi ro"],
            bi.Items.Select(r => (IReadOnlyList<string>)[
                r.DealerCode,
                r.DealerName,
                r.BankCode,
                r.BankName,
                r.CreditContractNo,
                r.CreditLimit.ToString("N0"),
                r.OpenExposure.ToString("N0"),
                r.AvailableLimit.ToString("N0"),
                $"{r.UtilizationPercent}%",
                r.ActiveGuaranteeCount.ToString(),
                r.ExpiringSoonCount.ToString(),
                r.OverdueCount.ToString(),
                r.OverdueAmount.ToString("N0"),
                r.RiskLevel
            ]).ToList());
        return pkg.GetAsByteArray();
    }

    public async Task<byte[]> ExportCreditUtilizationPdfAsync(string? dealerCode = null, string? bankCode = null)
    {
        var bi = await GetCreditGuaranteeUtilizationAsync(dealerCode, bankCode);
        var kpis = new List<DmsPdfRenderer.PdfKpiCard>
        {
            new("Tổng hạn mức BL", $"{bi.TotalCreditLimit:N0} ₫", "Theo Mst_BankDealer"),
            new("Dư nợ BL đang mở", $"{bi.TotalOpenExposure:N0} ₫", $"Tỷ lệ sử dụng: {bi.OverallUtilizationPercent}%"),
            new("Hạn mức khả dụng", $"{bi.TotalAvailableLimit:N0} ₫", $"{bi.TotalActiveGuarantees} thư BL đang hiệu lực"),
            new("Cảnh báo & Quá hạn", $"{bi.OverdueAmount:N0} ₫", $"Sắp hạn: {bi.ExpiringSoonGuarantees} · Quá hạn: {bi.OverdueGuarantees}")
        };
        var sections = new List<DmsPdfRenderer.PdfSectionTable>
        {
            new(
                "2. PHÂN BỔ TUỔI NỢ BẢO LÃNH NGÂN HÀNG (AGING)",
                ["Nhóm tuổi bảo lãnh", "Số lượng thư BL", "Dư nợ bảo lãnh (₫)"],
                bi.AgingBuckets.Select(b => (IReadOnlyList<string>)[b.Bucket, b.Count.ToString("N0"), b.Amount.ToString("N0")]).ToList(),
                [2.5f, 1.0f, 1.5f]),
            new(
                "3. CHI TIẾT HẠN MỨC & MỨC ĐỘ SỬ DỤNG THEO ĐẠI LÝ × NGÂN HÀNG",
                ["ĐL", "Tên Đại lý", "NH", "HĐ Tín dụng", "Hạn mức (₫)", "Đang mở (₫)", "% SD", "Quá hạn", "Rủi ro"],
                bi.Items.Select(r => (IReadOnlyList<string>)[
                    r.DealerCode,
                    r.DealerName,
                    r.BankCode,
                    r.CreditContractNo,
                    r.CreditLimit.ToString("N0"),
                    r.OpenExposure.ToString("N0"),
                    $"{r.UtilizationPercent}%",
                    $"{r.OverdueCount} ({r.OverdueAmount:N0})",
                    r.RiskLevel
                ]).ToList(),
                [0.7f, 1.8f, 0.7f, 1.2f, 1.2f, 1.2f, 0.7f, 1.3f, 0.7f])
        };

        return DmsPdfRenderer.RenderSummaryPdf(
            "BÁO CÁO BI HẠN MỨC TÍN DỤNG & BẢO LÃNH NGÂN HÀNG",
            $"Cập nhật lúc {bi.GeneratedAt:dd/MM/yyyy HH:mm} · Đơn vị tiền: VNĐ",
            kpis,
            sections,
            landscape: true,
            exportedAtInput: bi.GeneratedAt);
    }

    private static GuaranteeAgingBucket MakeBucket(string label, IEnumerable<PmtGuarantee> items)
    {
        var list = items.ToList();
        return new GuaranteeAgingBucket(label, list.Count, list.Sum(x => x.AvailableGuarantee));
    }
}
