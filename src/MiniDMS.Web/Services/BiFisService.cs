using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Controllers;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class BiFisIndicatorFilter
{
    public string? DomainCode { get; set; }
    public string? ReportGroup { get; set; }
    public string? DealerCode { get; set; }
    public string? PeriodCode { get; set; }
    public string? SyncStatus { get; set; }
    public string? KeyWord { get; set; }
    public int? Page { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 15;
}

public class BiFisIndicatorUpsertReq
{
    public string IndicatorCode { get; set; } = "";
    public string DomainCode { get; set; } = "BHMKT";
    public string ReportGroup { get; set; } = "";
    public string ReportTitle { get; set; } = "";
    public string IndicatorName { get; set; } = "";
    public string FactTableName { get; set; } = "";
    public string? DimensionKeys { get; set; }
    public string? DataSource { get; set; } = "DMS";
    public string? SyncFrequency { get; set; } = "Daily";
    public string? PeriodCode { get; set; }
    public string? DealerCode { get; set; } = "ALL";
    public string? ModelCode { get; set; } = "ALL";
    public string? Unit { get; set; } = "Xe";
    public decimal TargetValue { get; set; }
    public decimal ActualValue { get; set; }
    public decimal PreviousValue { get; set; }
    public string? SyncStatus { get; set; }
    public string? FlagActive { get; set; } = "1";
    public string? Remark { get; set; }
}

public class BiFisSyncReq
{
    public string? DomainCode { get; set; } = "ALL";
    public string? PeriodCode { get; set; }
}

public sealed record BiFisDomainSummary(
    string DomainCode,
    string DomainTitle,
    string SpecReference,
    int TotalIndicators,
    int SyncedCount,
    int WarningCount,
    decimal AvgFulfillmentPercent);

public sealed record BiFisOverviewRes(
    DateTime GeneratedAt,
    int TotalIndicators,
    int SyncedCount,
    int WarningCount,
    decimal AvgFulfillmentPercent,
    decimal TotalWholesaleRevenue,
    int ActiveVehicles,
    int MappedVins,
    int ActiveDealers,
    int ActiveSalesMen,
    int IssuedCertificates,
    List<BiFisDomainSummary> Domains,
    BiFisSyncLog? LastSync);

public sealed record BiFisFeedSection(
    string Code,
    string Title,
    string FactTable,
    string SourceSystem,
    string Frequency,
    IReadOnlyList<string> Columns,
    IReadOnlyList<Dictionary<string, object?>> Rows);

public sealed record BiFisDomainFeedRes(
    string DomainCode,
    string DomainTitle,
    string SpecName,
    DateTime GeneratedAt,
    List<BiFisFeedSection> Sections);

public sealed record BiFisSalesSummaryItem(
    string PeriodCode,
    string DealerCode,
    string DealerName,
    string ModelCode,
    int WholesaleUnits,
    decimal WholesaleRevenue,
    int RetailUnits,
    decimal RetailRevenue,
    int DeliveredUnits,
    decimal RetailToWholesaleRatio);

public sealed record BiFisSalesSummaryRes(
    DateTime GeneratedAt,
    string PeriodCode,
    int TotalWholesaleUnits,
    decimal TotalWholesaleRevenue,
    int TotalRetailUnits,
    decimal TotalRetailRevenue,
    int TotalDeliveredUnits,
    List<BiFisSalesSummaryItem> Items);

public sealed record BiFisAgingBucket(
    string BucketCode,
    string BucketLabel,
    int VinCount,
    int MortgagedCount,
    decimal EstimatedValue);

public sealed record BiFisVinAgingRow(
    string VIN,
    string ModelCode,
    string SpecCode,
    string StorageCode,
    string DealerCode,
    string DealerName,
    string MortageBankCode,
    string StoreDate,
    int AgingDays,
    string AgingBucket,
    decimal UnitPrice,
    string GuaranteeStatus);

public sealed record BiFisInventoryAgingRes(
    DateTime GeneratedAt,
    int TotalVins,
    int MortgagedVins,
    decimal AvgAgingDays,
    decimal TotalGuaranteeExposure,
    decimal TotalCreditLimit,
    List<BiFisAgingBucket> Buckets,
    List<BiFisVinAgingRow> Items);

public sealed record BiFisDealerKpiRow(
    int Rank,
    string DealerCode,
    string DealerName,
    string AreaCode,
    string PeriodCode,
    decimal TargetUnits,
    decimal ActualUnits,
    decimal FulfillmentPercent,
    decimal WholesaleRevenue,
    int RetailUnits,
    int ActiveSalesMen,
    int IssuedCertificates,
    string Tier);

public sealed record BiFisDealerKpiRes(
    DateTime GeneratedAt,
    string PeriodCode,
    int TotalDealers,
    decimal AvgFulfillmentPercent,
    List<BiFisDealerKpiRow> Items);

public interface IBiFisService
{
    Task<BiFisOverviewRes> GetOverviewAsync();
    Task<PagedResult<BiFisIndicator>> SearchIndicatorsAsync(BiFisIndicatorFilter filter);
    Task<BiFisIndicator?> GetIndicatorAsync(int id);
    Task<BiFisIndicator> CreateIndicatorAsync(BiFisIndicatorUpsertReq req, string user);
    Task<BiFisIndicator> UpdateIndicatorAsync(int id, BiFisIndicatorUpsertReq req, string user);
    Task DeleteIndicatorAsync(int id);
    Task<BiFisDomainFeedRes> GetDomainFeedAsync(string domainCode, string? dealerCode = null, string? periodCode = null);
    Task<BiFisSalesSummaryRes> GetSalesSummaryAsync(string? dealerCode = null, string? modelCode = null, string? periodCode = null);
    Task<BiFisInventoryAgingRes> GetInventoryAgingAsync(string? dealerCode = null, string? bankCode = null);
    Task<BiFisDealerKpiRes> GetDealerKpiAsync(string? dealerCode = null, string? periodCode = null);
    Task<BiFisSyncLog> RunSyncAsync(BiFisSyncReq? req, string user);
    Task<PagedResult<BiFisSyncLog>> SearchLogsAsync(int? page, int pageIndex, int pageSize);
    Task<byte[]> ExportExcelAsync(string? domainCode = null, string? periodCode = null);
    Task<byte[]> ExportPdfAsync(string? domainCode = null, string? periodCode = null);
}

public class BiFisService(AppDbContext db) : IBiFisService
{
    static BiFisService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public static string NormalizeDomain(string? raw)
    {
        var d = (raw ?? "BHMKT").Trim().ToUpperInvariant().Replace("-", "_");
        return d switch
        {
            "TCKT" => "TCKT",
            "BHMKT" or "BH" or "MKT" => "BHMKT",
            "DICHVU" or "DV" => "DICHVU",
            "PTDL_CSKH" or "PTDLCSKH" or "PTDL" or "CSKH" => "PTDL_CSKH",
            _ => "BHMKT"
        };
    }

    private static (int PageIdx, int PageSz) ResolvePaging(int? page, int pageIndex, int pageSize)
    {
        var sz = pageSize <= 0 ? 15 : Math.Min(pageSize, 200);
        var idx = page.HasValue && page.Value >= 1 ? page.Value - 1 : Math.Max(0, pageIndex);
        return (idx, sz);
    }

    private static void RecomputeMetrics(BiFisIndicator item)
    {
        item.VariancePercent = item.PreviousValue != 0m
            ? Math.Round((item.ActualValue - item.PreviousValue) * 100m / Math.Abs(item.PreviousValue), 2)
            : (item.ActualValue > 0m ? 100m : 0m);
        item.FulfillmentPercent = item.TargetValue > 0m
            ? Math.Round(item.ActualValue * 100m / item.TargetValue, 2)
            : (item.ActualValue > 0m ? 100m : 0m);
        if (string.IsNullOrWhiteSpace(item.SyncStatus))
            item.SyncStatus = item.TargetValue > 0m && item.FulfillmentPercent < 60m ? "WARNING" : "SYNCED";
    }

    public async Task<BiFisOverviewRes> GetOverviewAsync()
    {
        var indicators = await db.BiFisIndicators.AsNoTracking().ToListAsync();
        var lastLog = await db.BiFisSyncLogs.AsNoTracking().OrderByDescending(x => x.SyncedAt).FirstOrDefaultAsync();

        var totalWholesaleRev = (await db.VatHtcInvoices.AsNoTracking().Select(x => x.CongTien_TT).ToListAsync()).Sum();
        if (totalWholesaleRev == 0m)
            totalWholesaleRev = (await db.PmtPayments.AsNoTracking().Where(p => p.PaymentStatus != "C").Select(p => p.PaymentValue).ToListAsync()).Sum();

        var activeVehicles = await db.CarCars.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var mappedVins = await db.CarCars.AsNoTracking().CountAsync(x => x.FlagActive == "1" && !string.IsNullOrWhiteSpace(x.VIN));
        var activeDealers = await db.MstDealers.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var activeSalesMen = await db.MstSalesMen.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var issuedCerts = await db.MstSalesManCertificates.AsNoTracking().CountAsync();

        var domainMeta = new[]
        {
            ("TCKT", "Tài chính Kế toán (KT.01–KT.03)", "Cấu trúc Dữ liệu TCKT (Doanh thu · Ngân sách · Dòng tiền TCF)"),
            ("BHMKT", "Bán hàng & Marketing (BH.01–06, MKT.01–06)", "Cấu trúc Dữ liệu BHMKT Ver 1.4"),
            ("DICHVU", "Dịch vụ & Bảo hành (DV.01–DV.18)", "Cấu trúc Dữ liệu Dịch vụ Ver 1.2"),
            ("PTDL_CSKH", "Phát triển ĐL & CSKH (PTDL.01–09, CSKH.01–10)", "Cấu trúc Dữ liệu PTDL + CSKH Ver 1.3")
        };

        var domains = domainMeta.Select(dm =>
        {
            var sub = indicators.Where(x => x.DomainCode == dm.Item1).ToList();
            return new BiFisDomainSummary(
                dm.Item1,
                dm.Item2,
                dm.Item3,
                sub.Count,
                sub.Count(x => x.SyncStatus == "SYNCED"),
                sub.Count(x => x.SyncStatus == "WARNING"),
                sub.Count > 0 ? Math.Round(sub.Average(x => x.FulfillmentPercent), 1) : 0m);
        }).ToList();

        return new BiFisOverviewRes(
            DateTime.UtcNow,
            indicators.Count,
            indicators.Count(x => x.SyncStatus == "SYNCED"),
            indicators.Count(x => x.SyncStatus == "WARNING"),
            indicators.Count > 0 ? Math.Round(indicators.Average(x => x.FulfillmentPercent), 1) : 0m,
            totalWholesaleRev,
            activeVehicles,
            mappedVins,
            activeDealers,
            activeSalesMen,
            issuedCerts,
            domains,
            lastLog);
    }

    public async Task<PagedResult<BiFisIndicator>> SearchIndicatorsAsync(BiFisIndicatorFilter f)
    {
        var q = db.BiFisIndicators.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.DomainCode) && !string.Equals(f.DomainCode, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var dom = NormalizeDomain(f.DomainCode);
            q = q.Where(x => x.DomainCode == dom);
        }
        if (!string.IsNullOrWhiteSpace(f.ReportGroup))
        {
            var rg = f.ReportGroup.Trim();
            q = q.Where(x => EF.Functions.Like(x.ReportGroup, $"%{rg}%"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => EF.Functions.Like(x.DealerCode, $"%{dc}%"));
        }
        if (!string.IsNullOrWhiteSpace(f.PeriodCode))
        {
            var pr = f.PeriodCode.Trim();
            q = q.Where(x => x.PeriodCode == pr);
        }
        if (!string.IsNullOrWhiteSpace(f.SyncStatus))
        {
            var st = f.SyncStatus.Trim().ToUpperInvariant();
            q = q.Where(x => x.SyncStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.IndicatorCode, pat)
                || EF.Functions.Like(x.IndicatorName, pat)
                || EF.Functions.Like(x.FactTableName, pat)
                || EF.Functions.Like(x.ReportTitle, pat));
        }

        var (idx, sz) = ResolvePaging(f.Page, f.PageIndex, f.PageSize);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DomainCode).ThenBy(x => x.IndicatorCode).ThenBy(x => x.DealerCode)
            .Skip(idx * sz).Take(sz).AsNoTracking().ToListAsync();
        return new PagedResult<BiFisIndicator>(items, total, idx, sz);
    }

    public Task<BiFisIndicator?> GetIndicatorAsync(int id)
        => db.BiFisIndicators.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<BiFisIndicator> CreateIndicatorAsync(BiFisIndicatorUpsertReq req, string user)
    {
        var code = (req.IndicatorCode ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErrDMS.BiFis_InvalidIndicatorCode", "Mã chỉ tiêu FIS (IndicatorCode) không được trống.");
        if (string.IsNullOrWhiteSpace(req.IndicatorName))
            throw new CarDomainException("ErrDMS.BiFis_InvalidIndicatorName", "Tên chỉ tiêu phân tích không được trống.");

        var period = string.IsNullOrWhiteSpace(req.PeriodCode) ? DateTime.Today.ToString("yyyy-MM") : req.PeriodCode.Trim();
        var dealer = string.IsNullOrWhiteSpace(req.DealerCode) ? "ALL" : req.DealerCode.Trim().ToUpperInvariant();
        if (await db.BiFisIndicators.AsNoTracking().AnyAsync(x => x.IndicatorCode == code && x.PeriodCode == period && x.DealerCode == dealer))
            throw new CarDomainException("ErrDMS.BiFis_IndicatorDuplicate", $"Chỉ tiêu '{code}' kỳ '{period}' đại lý '{dealer}' đã tồn tại.", 409);

        var entity = new BiFisIndicator
        {
            IndicatorCode = code,
            DomainCode = NormalizeDomain(req.DomainCode),
            ReportGroup = string.IsNullOrWhiteSpace(req.ReportGroup) ? code.Split('.')[0] : req.ReportGroup.Trim().ToUpperInvariant(),
            ReportTitle = string.IsNullOrWhiteSpace(req.ReportTitle) ? "Báo cáo phân tích FIS" : req.ReportTitle.Trim(),
            IndicatorName = req.IndicatorName.Trim(),
            FactTableName = string.IsNullOrWhiteSpace(req.FactTableName) ? "F_DMS_Fact" : req.FactTableName.Trim(),
            DimensionKeys = req.DimensionKeys?.Trim(),
            DataSource = string.IsNullOrWhiteSpace(req.DataSource) ? "DMS" : req.DataSource.Trim(),
            SyncFrequency = string.IsNullOrWhiteSpace(req.SyncFrequency) ? "Daily" : req.SyncFrequency.Trim(),
            PeriodCode = period,
            DealerCode = dealer,
            ModelCode = string.IsNullOrWhiteSpace(req.ModelCode) ? "ALL" : req.ModelCode.Trim().ToUpperInvariant(),
            Unit = string.IsNullOrWhiteSpace(req.Unit) ? "Xe" : req.Unit.Trim(),
            TargetValue = req.TargetValue,
            ActualValue = req.ActualValue,
            PreviousValue = req.PreviousValue,
            SyncStatus = req.SyncStatus?.Trim().ToUpperInvariant() ?? "",
            FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
            Remark = req.Remark?.Trim(),
            LastSyncedAt = DateTime.UtcNow,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        RecomputeMetrics(entity);
        db.BiFisIndicators.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<BiFisIndicator> UpdateIndicatorAsync(int id, BiFisIndicatorUpsertReq req, string user)
    {
        var entity = await db.BiFisIndicators.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new CarDomainException("ErrDMS.BiFis_NotFound", $"Không tìm thấy chỉ tiêu FIS #{id}.", 404);

        if (!string.IsNullOrWhiteSpace(req.DomainCode)) entity.DomainCode = NormalizeDomain(req.DomainCode);
        if (!string.IsNullOrWhiteSpace(req.ReportGroup)) entity.ReportGroup = req.ReportGroup.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(req.ReportTitle)) entity.ReportTitle = req.ReportTitle.Trim();
        if (!string.IsNullOrWhiteSpace(req.IndicatorName)) entity.IndicatorName = req.IndicatorName.Trim();
        if (!string.IsNullOrWhiteSpace(req.FactTableName)) entity.FactTableName = req.FactTableName.Trim();
        if (req.DimensionKeys is not null) entity.DimensionKeys = req.DimensionKeys.Trim();
        if (!string.IsNullOrWhiteSpace(req.DataSource)) entity.DataSource = req.DataSource.Trim();
        if (!string.IsNullOrWhiteSpace(req.SyncFrequency)) entity.SyncFrequency = req.SyncFrequency.Trim();
        if (!string.IsNullOrWhiteSpace(req.ModelCode)) entity.ModelCode = req.ModelCode.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(req.Unit)) entity.Unit = req.Unit.Trim();
        entity.TargetValue = req.TargetValue;
        entity.ActualValue = req.ActualValue;
        entity.PreviousValue = req.PreviousValue;
        entity.SyncStatus = req.SyncStatus?.Trim().ToUpperInvariant() ?? "";
        if (!string.IsNullOrWhiteSpace(req.FlagActive)) entity.FlagActive = req.FlagActive.Trim();
        if (req.Remark is not null) entity.Remark = req.Remark.Trim();
        entity.LastSyncedAt = DateTime.UtcNow;
        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        RecomputeMetrics(entity);

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteIndicatorAsync(int id)
    {
        var entity = await db.BiFisIndicators.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new CarDomainException("ErrDMS.BiFis_NotFound", $"Không tìm thấy chỉ tiêu FIS #{id}.", 404);
        db.BiFisIndicators.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<BiFisDomainFeedRes> GetDomainFeedAsync(string domainCode, string? dealerCode = null, string? periodCode = null)
    {
        var dom = NormalizeDomain(domainCode);
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var today = DateTime.Today;

        switch (dom)
        {
            case "TCKT":
            {
                var invQuery = db.VatHtcInvoices.AsNoTracking();
                if (dc != null) invQuery = invQuery.Where(x => x.DealerCode == dc);
                var invoices = await invQuery.OrderByDescending(x => x.HTCInvoiceDate ?? x.CreatedDate).Take(30).ToListAsync();
                var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);

                var revRows = invoices.Select(v => new Dictionary<string, object?>
                {
                    ["ngayHoaDon"] = (v.HTCInvoiceDate ?? v.CreatedDate).ToString("dd/MM/yyyy"),
                    ["maHoaDon"] = v.HTCInvoiceNo ?? v.HTCInvoiceCode,
                    ["loaiHoaDon"] = VatHtcInvoiceConst.SourceCode.Get(v.SourceInvoiceCode),
                    ["maKhachHang"] = v.DealerCode,
                    ["tenDaiLy"] = dealers.TryGetValue(v.DealerCode ?? "", out var dn) ? dn : v.Buyer_Company ?? v.Buyer_Name ?? v.DealerCode,
                    ["tongTienTruocThue"] = v.CongTien_Hang,
                    ["thueVAT"] = v.CongTien_ThueGTGT,
                    ["tongTien"] = v.CongTien_TT,
                    ["trangThai"] = v.VatHTCStatus,
                    ["loaiDoanhThu"] = "Bán xe phân phối"
                }).ToList();

                if (revRows.Count == 0)
                {
                    var pmtFallback = await db.PmtPayments.AsNoTracking()
                        .Where(p => dc == null || p.DealerCode == dc)
                        .OrderByDescending(p => p.CreatedDate).Take(20).ToListAsync();
                    revRows = pmtFallback.Select(p => new Dictionary<string, object?>
                    {
                        ["ngayHoaDon"] = p.CreatedDate.ToString("dd/MM/yyyy"),
                        ["maHoaDon"] = p.PaymentNo,
                        ["loaiHoaDon"] = "Chứng từ thanh toán xe",
                        ["maKhachHang"] = p.DealerCode,
                        ["tenDaiLy"] = dealers.TryGetValue(p.DealerCode, out var dn) ? dn : p.DealerCode,
                        ["tongTienTruocThue"] = Math.Round(p.PaymentValue / 1.1m, 0),
                        ["thueVAT"] = p.PaymentValue - Math.Round(p.PaymentValue / 1.1m, 0),
                        ["tongTien"] = p.PaymentValue,
                        ["trangThai"] = p.PaymentStatus,
                        ["loaiDoanhThu"] = "Thanh toán mua xe"
                    }).ToList();
                }

                var bdQuery = db.MstBankDealers.AsNoTracking().Where(x => x.FlagActive == "1");
                if (dc != null) bdQuery = bdQuery.Where(x => x.DealerCode == dc);
                var bds = await bdQuery.ToListAsync();
                var grts = await db.PmtGuarantees.AsNoTracking()
                    .Where(g => g.GuaranteeStatus != "C" && (dc == null || g.DealerCode == dc))
                    .ToListAsync();

                var hdtdRows = bds.Select(bd =>
                {
                    var matchingG = grts.Where(g => string.Equals(g.DealerCode, bd.DealerCode, StringComparison.OrdinalIgnoreCase)
                                                    && string.Equals(g.BankCode, bd.BankCode, StringComparison.OrdinalIgnoreCase)).ToList();
                    var disbursed = matchingG.Sum(g => g.AllocatedAmount);
                    var remain = matchingG.Where(g => g.DateEnd == null).Sum(g => g.AvailableGuarantee);
                    return new Dictionary<string, object?>
                    {
                        ["soHopDongTinDung"] = bd.CreditContractNo ?? $"HDTD-{bd.BankCode}-{bd.DealerCode}",
                        ["ngayKy"] = bd.CreditContractDate ?? "2026-01-15",
                        ["maDaiLy"] = bd.DealerCode,
                        ["nganHang"] = bd.BankName ?? bd.BankCode,
                        ["hanMucTinDung"] = bd.CreditAmount,
                        ["duNoDaPhatHanh"] = disbursed,
                        ["duNoConLai"] = remain,
                        ["loaiTien"] = "VNĐ"
                    };
                }).ToList();

                var prdList = await db.PrdPaymentReqDiscounts.AsNoTracking().Include(x => x.Details)
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderByDescending(x => x.CreatedDate).Take(20).ToListAsync();
                var costRows = prdList.Select(x => new Dictionary<string, object?>
                {
                    ["ngayChungTu"] = x.CreatedDate.ToString("dd/MM/yyyy"),
                    ["maChiTieu"] = x.PRDiscountNo,
                    ["boPhanDaiLy"] = x.DealerCode,
                    ["loaiKhoanMuc"] = "Chiết khấu thanh toán / Hỗ trợ bán hàng",
                    ["taiKhoanNo"] = "5211",
                    ["taiKhoanCo"] = "1311",
                    ["soTien"] = x.Details.Sum(d => d.AmountHTCAppr > 0 ? d.AmountHTCAppr : d.AmountDealerRequest),
                    ["trangThai"] = x.PRDiscountStatus
                }).ToList();

                return new BiFisDomainFeedRes(
                    "TCKT",
                    "Tài chính Kế toán (KT.01 – KT.03)",
                    "Đặc tả TCKT · F_Doanh thu thực tế / F_Chi phí / F_HDTD",
                    DateTime.UtcNow,
                    [
                        new("KT.01", "KT.01 · F_Doanh thu thực tế theo Hóa đơn & Thanh toán", "F_Doanh thu thực tế", "DMS + 3A", "Daily",
                            ["Ngày HĐ", "Số chứng từ/HĐ", "Loại HĐ", "Mã ĐL", "Tên Đại lý", "Trước thuế", "VAT", "Tổng tiền", "Trạng thái", "Loại doanh thu"],
                            revRows),
                        new("KT.02", "KT.02 · F_Chi phí & Chiết khấu hỗ trợ đại lý", "F_Chi phí / F_Ngân sách", "DMS + 3A", "Daily",
                            ["Ngày CT", "Số phiếu CK", "Đại lý", "Khoản mục", "TK Nợ", "TK Có", "Giá trị (VNĐ)", "Trạng thái"],
                            costRows),
                        new("KT.03", "KT.03 · F_HDTD & Dòng tiền bảo lãnh ngân hàng", "F_HDTD / F_LichTraNoVay", "TCF + DMS", "Daily",
                            ["Số HĐ Tín dụng", "Ngày ký", "Mã ĐL", "Ngân hàng", "Hạn mức (VNĐ)", "Đã phân bổ (VNĐ)", "Dư nợ BL mở (VNĐ)", "Loại tiền"],
                            hdtdRows)
                    ]);
            }

            case "DICHVU":
            {
                var pdiList = await db.DlrPDIRequests.AsNoTracking()
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderByDescending(x => x.CreatedDate).Take(25).ToListAsync();
                var pdiRows = pdiList.Select(x => new Dictionary<string, object?>
                {
                    ["maPhieu"] = x.DlrPDIReqNo,
                    ["ngayThucHien"] = x.CreatedDate.ToString("dd/MM/yyyy"),
                    ["loaiDichVu"] = x.FlagAccessory == "1" ? "PDI + Phụ kiện" : "Kiểm tra PDI",
                    ["maDaiLy"] = x.DealerCode,
                    ["trangThai"] = x.DlrPDIReqStatus,
                    ["ghiChu"] = x.Remark ?? "Đạt chuẩn xuất xưởng"
                }).ToList();

                var pdiVinList = await db.PdiVins.AsNoTracking()
                    .OrderByDescending(x => x.LogLUDateTime).Take(25).ToListAsync();
                var pdiVinRows = pdiVinList.Select(x => new Dictionary<string, object?>
                {
                    ["soVin"] = x.VIN,
                    ["model"] = x.ModelCode ?? "HYUNDAI",
                    ["spec"] = x.SpecCode ?? "-",
                    ["ngayPdi"] = (x.FinishDTime ?? x.PLDTime ?? x.LogLUDateTime).ToString("dd/MM/yyyy"),
                    ["ketQuaPdi"] = string.IsNullOrWhiteSpace(x.PDIStorageStatus) ? "PASS" : x.PDIStorageStatus,
                    ["nguoiCapNhat"] = x.LogLUBy ?? "system"
                }).ToList();

                var wList = await db.MstWarrantyExpiress.AsNoTracking()
                    .OrderBy(x => x.ModelCode).Take(20).ToListAsync();
                var warrantyRows = wList.Select(x => new Dictionary<string, object?>
                {
                    ["modelCode"] = x.ModelCode,
                    ["tenModel"] = x.mcm_ModelName ?? x.ModelCode,
                    ["thoiHanThang"] = x.WarrantyExpires,
                    ["gioiHanKm"] = x.WarrantyKM,
                    ["trangThai"] = x.FlagActive == "1" ? "Hiệu lực" : "Ngừng"
                }).ToList();

                return new BiFisDomainFeedRes(
                    "DICHVU",
                    "Dịch vụ & Bảo hành (DV.01 – DV.18)",
                    "Đặc tả Dịch vụ Ver 1.2 · F_Service_Transactions / F_Accessory / PDI / Bảo hành",
                    DateTime.UtcNow,
                    [
                        new("DV.01", "DV.01 · Yêu cầu dịch vụ & Kiểm tra PDI đại lý (F_Service_Transactions)", "F_Service_Transactions", "DMS-DV", "12 hours",
                            ["Mã phiếu PDI", "Ngày yêu cầu", "Loại DV", "Mã ĐL", "Trạng thái", "Ghi chú"],
                            pdiRows),
                        new("DV.18", "DV.18 · Kết quả kiểm tra PDI theo VIN (Pdi_Vin)", "F_Accessory_Transactions / PDI", "DMS-DV", "12 hours",
                            ["Số VIN", "Model", "Spec", "Ngày PDI", "Kết quả PDI", "Cập nhật bởi"],
                            pdiVinRows),
                        new("DV.10", "DV.10 · Chính sách thời hạn bảo hành theo dòng xe (Product)", "Product / Mst_WarrantyExpires", "DMS-DV", "12 hours",
                            ["Mã Model", "Tên dòng xe", "Thời hạn (Tháng)", "Giới hạn (Km)", "Trạng thái"],
                            warrantyRows)
                    ]);
            }

            case "PTDL_CSKH":
            {
                var dealerList = await db.MstDealers.AsNoTracking()
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderBy(x => x.DealerCode).Take(30).ToListAsync();
                var dealerRows = dealerList.Select(x => new Dictionary<string, object?>
                {
                    ["agencyId"] = x.DealerCode,
                    ["agencyName"] = x.DealerName,
                    ["provinceCode"] = x.ProvinceCode ?? "-",
                    ["areaCode"] = x.AreaCode ?? "-",
                    ["classify"] = x.DealerType ?? "3S",
                    ["status"] = x.FlagActive == "1" ? "Đang hoạt động" : "Dừng hoạt động",
                    ["address"] = x.ShowroomAddress ?? x.CompanyAddress ?? x.DealerAddress01 ?? "-"
                }).ToList();

                var smList = await db.MstSalesMen.AsNoTracking().Include(x => x.Certificates)
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderBy(x => x.SMCode).Take(30).ToListAsync();
                var smRows = smList.Select(x => new Dictionary<string, object?>
                {
                    ["smCode"] = x.SMCode,
                    ["smHyundaiCode"] = x.SMHyundaiCode,
                    ["smName"] = x.SMName,
                    ["dealerCode"] = x.DealerCode,
                    ["smType"] = x.SMType,
                    ["soChungChi"] = x.Certificates.Count,
                    ["ngayVaoLam"] = x.SMStartDate.HasValue ? x.SMStartDate.Value.ToString("dd/MM/yyyy") : "-",
                    ["ngayNghiViec"] = x.SMEndDate.HasValue ? x.SMEndDate.Value.ToString("dd/MM/yyyy") : "-",
                    ["trangThai"] = MstSalesManConst.Status.Get(x.SMStatus)
                }).ToList();

                var cskhList = await db.DlrCtmVisits.AsNoTracking()
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderByDescending(x => x.VisitDTime).Take(25).ToListAsync();
                var cskhRows = cskhList.Select(x => new Dictionary<string, object?>
                {
                    ["visitCode"] = x.CtmVisitCode,
                    ["visitDate"] = x.VisitDTime.ToString("dd/MM/yyyy"),
                    ["dealerCode"] = x.DealerCode,
                    ["customerName"] = $"{x.Gender ?? "KH"} ({x.RangeAgeCode ?? "N/A"})",
                    ["modelCode"] = x.ModelCode ?? "-",
                    ["nguon"] = "Showroom / HCC",
                    ["trangThai"] = x.FlagActive == "1" ? "DONE" : "INACTIVE"
                }).ToList();

                return new BiFisDomainFeedRes(
                    "PTDL_CSKH",
                    "Phát triển Đại lý & CSKH (PTDL.01–09, CSKH.01–10)",
                    "Đặc tả PTDL+CSKH Ver 1.3 · D_Agency / D_Employee / F_SSI / F_CSI / F_Program",
                    DateTime.UtcNow,
                    [
                        new("PTDL.05", "PTDL.05 · Danh mục Đại lý mạng lưới (D_Agency)", "D_Agency", "DMS", "Daily",
                            ["AgencyId", "Tên Đại lý", "Tỉnh/TP", "Khu vực", "Phân loại", "Trạng thái", "Địa chỉ"],
                            dealerRows),
                        new("PTDL.06", "PTDL.06 · Nhân sự TVBH & Chứng chỉ đào tạo (D_Employee)", "D_Employee", "DMS + ThiOnline", "Daily",
                            ["Mã NV", "Mã HTC", "Họ và tên", "Đại lý", "Chức danh", "Số chứng chỉ", "Ngày bắt đầu", "Ngày nghỉ", "Trạng thái"],
                            smRows),
                        new("CSKH.08", "CSKH.08 · Tiếp xúc khách hàng & Kiểm chứng bán lẻ", "F_Program_Transactions / F_Check", "HCC + DMS", "Daily",
                            ["Mã lượt", "Ngày tiếp xúc", "Đại lý", "Khách hàng", "Dòng xe quan tâm", "Nguồn", "Trạng thái"],
                            cskhRows)
                    ]);
            }

            default:
            {
                var vins = await db.CarVins.AsNoTracking().OrderByDescending(x => x.StoreDate).Take(30).ToListAsync();
                var invRows = vins.Select(v =>
                {
                    var ageDays = v.StoreDate.HasValue ? Math.Max(0, (int)(today - v.StoreDate.Value.Date).TotalDays) : 0;
                    return new Dictionary<string, object?>
                    {
                        ["vin"] = v.VIN,
                        ["modelCode"] = v.ModelCode ?? "-",
                        ["specCode"] = v.SpecCode ?? "-",
                        ["colorCode"] = v.ColorCode ?? "-",
                        ["storageCode"] = v.StorageCodeCurrent ?? v.StorageCodeInit ?? "KHO-HTC",
                        ["storeDate"] = v.StoreDate?.ToString("dd/MM/yyyy") ?? "-",
                        ["tuoiTonKhoNgay"] = ageDays,
                        ["tcgPrice"] = v.TCGUnitPrice ?? 0m
                    };
                }).ToList();

                var wsList = await db.CarCars.AsNoTracking()
                    .Where(x => x.FlagActive == "1" && (dc == null || x.DealerCode == dc))
                    .OrderByDescending(x => x.LogLUDateTime).Take(30).ToListAsync();
                var wsRows = wsList.Select(x => new Dictionary<string, object?>
                {
                    ["carId"] = x.CarId,
                    ["soCode"] = x.SOCode,
                    ["dealerCode"] = x.DealerCode,
                    ["modelSpec"] = $"{x.ModelCode} / {x.SpecCode}",
                    ["vin"] = string.IsNullOrWhiteSpace(x.VIN) ? "Chưa MapVIN" : x.VIN,
                    ["unitPriceActual"] = x.UnitPriceActual,
                    ["paymentStatus"] = x.PaymentStatus,
                    ["deliveryStatus"] = x.DeliveryStatus
                }).ToList();

                var retailList = await db.DlsDeals.AsNoTracking()
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderByDescending(x => x.DealDate).Take(25).ToListAsync();
                var retailRows = retailList.Select(x => new Dictionary<string, object?>
                {
                    ["dealNo"] = x.DealNo,
                    ["dealDate"] = x.DealDate.ToString("dd/MM/yyyy"),
                    ["dealerCode"] = x.DealerCode,
                    ["buyerName"] = x.BuyerName ?? "-",
                    ["salesType"] = x.SalesType,
                    ["dlrContractNo"] = x.DlrContractNo ?? "-",
                    ["status"] = x.ApproveDTime != null ? "Đã duyệt" : "Chờ duyệt"
                }).ToList();

                var tdList = await db.DlrDriveTests.AsNoTracking()
                    .Where(x => dc == null || x.DealerCode == dc)
                    .OrderByDescending(x => x.DriveDTime).Take(20).ToListAsync();
                var tdRows = tdList.Select(x => new Dictionary<string, object?>
                {
                    ["driveTestNo"] = x.DriveTestCode,
                    ["testDate"] = x.DriveDTime.ToString("dd/MM/yyyy"),
                    ["dealerCode"] = x.DealerCode,
                    ["customerName"] = x.FullName ?? "-",
                    ["modelCode"] = x.ModelCode ?? "-",
                    ["plateNo"] = x.DrvTestPlateNo ?? "-",
                    ["status"] = x.DriverTestStatus ?? "COMPLETED"
                }).ToList();

                return new BiFisDomainFeedRes(
                    "BHMKT",
                    "Bán hàng & Marketing (BH.01–06, MKT.01–06)",
                    "Đặc tả BHMKT Ver 1.4 · Inventory_ / F_WholeSale / F_Transactions / TestDriver",
                    DateTime.UtcNow,
                    [
                        new("BH.02", "BH.02 · Tồn kho xe & Tuổi tồn kho theo VIN (Product / Inventory_)", "Product / Inventory_", "DMS-BH", "12 hours",
                            ["Số VIN", "Model", "Spec", "Màu", "Kho hiện tại", "Ngày nhập kho", "Tuổi tồn (ngày)", "Giá gốc (VNĐ)"],
                            invRows),
                        new("BH.04", "BH.04 · Phân phối bán buôn cho Đại lý (F_WholeSale_Transactions)", "F_WholeSale_Transactions", "DMS-BH", "12 hours",
                            ["Mã xe", "Số SOR", "Đại lý", "Model / Spec", "Số VIN", "Giá thực tế (VNĐ)", "TT Thanh toán", "TT Giao xe"],
                            wsRows),
                        new("BH.05", "BH.05 · Giao dịch bán lẻ & Hợp đồng khách hàng (F_Transactions)", "F_Transactions / Contract", "DMS-BH", "12 hours",
                            ["Mã Deal", "Ngày GD", "Đại lý", "Khách hàng", "Loại BH", "HĐ bán lẻ", "Trạng thái"],
                            retailRows),
                        new("MKT.02", "MKT.02 · Sự kiện Lái thử xe (TestDriver)", "TestDriver", "DMS-BH", "12 hours",
                            ["Mã phiếu", "Ngày lái thử", "Đại lý", "Khách hàng", "Dòng xe", "Biển số xe", "Trạng thái"],
                            tdRows)
                    ]);
            }
        }
    }

    public async Task<BiFisSyncLog> RunSyncAsync(BiFisSyncReq? req, string user)
    {
        var sw = Stopwatch.StartNew();
        var dom = string.IsNullOrWhiteSpace(req?.DomainCode) || string.Equals(req.DomainCode, "ALL", StringComparison.OrdinalIgnoreCase)
            ? "ALL"
            : NormalizeDomain(req.DomainCode);
        var period = string.IsNullOrWhiteSpace(req?.PeriodCode) ? DateTime.Today.ToString("yyyy-MM") : req.PeriodCode.Trim();

        // Tính lại các chỉ tiêu định lượng trực tiếp từ dữ liệu giao dịch thật trong DMS
        var activeVins = await db.CarVins.AsNoTracking().CountAsync();
        var activeCars = await db.CarCars.AsNoTracking().CountAsync(c => c.FlagActive == "1");
        var wholesaleRev = (await db.VatHtcInvoices.AsNoTracking().Select(x => x.CongTien_TT).ToListAsync()).Sum();
        if (wholesaleRev == 0m)
            wholesaleRev = (await db.PmtPayments.AsNoTracking().Select(x => x.PaymentValue).ToListAsync()).Sum();
        var retailDeals = await db.DlsDeals.AsNoTracking().CountAsync();
        var activeDealers = await db.MstDealers.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var pdiRequests = await db.DlrPDIRequests.AsNoTracking().CountAsync();
        var activeSm = await db.MstSalesMen.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var totalCerts = await db.MstSalesManCertificates.AsNoTracking().CountAsync();
        var totalCreditLimit = (await db.MstBankDealers.AsNoTracking().Where(x => x.FlagActive == "1").Select(x => x.CreditAmount).ToListAsync()).Sum();
        var driveTests = await db.DlrDriveTests.AsNoTracking().CountAsync();

        var query = db.BiFisIndicators.AsQueryable();
        if (dom != "ALL") query = query.Where(x => x.DomainCode == dom);
        var rows = await query.ToListAsync();

        var now = DateTime.UtcNow;
        foreach (var row in rows)
        {
            row.ActualValue = row.IndicatorCode switch
            {
                "KT.01.01" => Math.Round(wholesaleRev / 1_000_000m, 2),
                "KT.03.01" => Math.Round(totalCreditLimit / 1_000_000m, 2),
                "BH.02.01" => activeVins,
                "BH.04.01" => activeCars,
                "BH.05.01" => retailDeals,
                "MKT.02.01" => driveTests,
                "DV.01.01" or "DV.18.01" => pdiRequests,
                "PTDL.05.01" => activeDealers,
                "PTDL.06.01" => Math.Max(activeSm, totalCerts),
                _ => row.ActualValue
            };
            row.PeriodCode = string.IsNullOrWhiteSpace(row.PeriodCode) ? period : row.PeriodCode;
            row.LastSyncedAt = now;
            row.LogLUDateTime = now;
            row.LogLUBy = user;
            row.SyncStatus = "";
            RecomputeMetrics(row);
        }

        sw.Stop();
        var log = new BiFisSyncLog
        {
            BatchCode = $"FIS-{now:yyyyMMddHHmmss}",
            DomainCode = dom,
            FeedEndpoint = $"/api/v1/bi-fis/feeds/{(dom == "ALL" ? "all" : dom.ToLowerInvariant())}",
            RecordCount = rows.Count,
            Status = "SUCCESS",
            DurationMs = Math.Max(1, (int)sw.ElapsedMilliseconds),
            SummaryText = $"Đồng bộ {rows.Count} chỉ tiêu BI FIS ({dom}) từ dữ liệu thật DMS (VIN={activeVins}, Car={activeCars}, Deal={retailDeals}, ĐL={activeDealers}, Cert={totalCerts}).",
            TriggeredBy = user,
            SyncedAt = now
        };
        db.BiFisSyncLogs.Add(log);
        await db.SaveChangesAsync();
        return log;
    }

    public async Task<PagedResult<BiFisSyncLog>> SearchLogsAsync(int? page, int pageIndex, int pageSize)
    {
        var (idx, sz) = ResolvePaging(page, pageIndex, pageSize);
        var q = db.BiFisSyncLogs.AsNoTracking();
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.SyncedAt).Skip(idx * sz).Take(sz).ToListAsync();
        return new PagedResult<BiFisSyncLog>(items, total, idx, sz);
    }

    public async Task<byte[]> ExportExcelAsync(string? domainCode = null, string? periodCode = null)
    {
        var q = db.BiFisIndicators.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(domainCode) && !string.Equals(domainCode, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var dom = NormalizeDomain(domainCode);
            q = q.Where(x => x.DomainCode == dom);
        }
        if (!string.IsNullOrWhiteSpace(periodCode))
            q = q.Where(x => x.PeriodCode == periodCode.Trim());

        var indicators = await q.OrderBy(x => x.DomainCode).ThenBy(x => x.IndicatorCode).AsNoTracking().ToListAsync();
        var logs = await db.BiFisSyncLogs.AsNoTracking().OrderByDescending(x => x.SyncedAt).Take(50).ToListAsync();

        using var pkg = new ExcelPackage();
        var wsAll = pkg.Workbook.Worksheets.Add("BI_FIS_Indicators");
        ApiExportPdfController.WriteStyledTableSheet(
            wsAll,
            "TỔNG HỢP CHỈ TIÊU TÍCH HỢP API BI FIS (4 PHÂN HỆ)",
            $"Tổng số chỉ tiêu: {indicators.Count} · Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            ["Mã chỉ tiêu", "Phân hệ", "Nhóm BC", "Tên chỉ tiêu phân tích", "Bảng Fact/Dim", "Nguồn", "Tần suất", "Kỳ", "Đại lý", "ĐVT", "Kế hoạch", "Thực tế", "Kỳ trước", "% Hoàn thành", "Trạng thái"],
            indicators.Select(x => (IReadOnlyList<string>)[
                x.IndicatorCode, x.DomainCode, x.ReportGroup, x.IndicatorName, x.FactTableName, x.DataSource,
                x.SyncFrequency, x.PeriodCode, x.DealerCode, x.Unit,
                x.TargetValue.ToString("N2"), x.ActualValue.ToString("N2"), x.PreviousValue.ToString("N2"),
                $"{x.FulfillmentPercent:N1}%", x.SyncStatus
            ]).ToList());

        foreach (var dom in new[] { "TCKT", "BHMKT", "DICHVU", "PTDL_CSKH" })
        {
            var feed = await GetDomainFeedAsync(dom);
            if (feed.Sections.Count == 0) continue;
            var firstSec = feed.Sections[0];
            var wsDom = pkg.Workbook.Worksheets.Add($"Feed_{dom}");
            var rows = firstSec.Rows.Select(r => (IReadOnlyList<string>)r.Values.Select(v => v?.ToString() ?? "").ToList()).ToList();
            ApiExportPdfController.WriteStyledTableSheet(
                wsDom,
                $"{feed.DomainTitle} — {firstSec.Title}",
                $"Fact Table: {firstSec.FactTable} · Nguồn: {firstSec.SourceSystem}",
                firstSec.Columns,
                rows);
        }

        var wsLog = pkg.Workbook.Worksheets.Add("Sync_Logs");
        ApiExportPdfController.WriteStyledTableSheet(
            wsLog,
            "NHẬT KÝ ĐỒNG BỘ API BI FIS",
            $"Hiển thị {logs.Count} phiên gần nhất",
            ["Mã Batch", "Phân hệ", "Endpoint", "Số bản ghi", "Trạng thái", "Thời lượng (ms)", "Tóm tắt", "Người chạy", "Thời điểm"],
            logs.Select(l => (IReadOnlyList<string>)[
                l.BatchCode, l.DomainCode, l.FeedEndpoint, l.RecordCount.ToString(), l.Status,
                l.DurationMs.ToString(), l.SummaryText ?? "", l.TriggeredBy ?? "", l.SyncedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
            ]).ToList());

        return pkg.GetAsByteArray();
    }

    public async Task<byte[]> ExportPdfAsync(string? domainCode = null, string? periodCode = null)
    {
        var ov = await GetOverviewAsync();
        var q = db.BiFisIndicators.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(domainCode) && !string.Equals(domainCode, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var dom = NormalizeDomain(domainCode);
            q = q.Where(x => x.DomainCode == dom);
        }
        if (!string.IsNullOrWhiteSpace(periodCode))
            q = q.Where(x => x.PeriodCode == periodCode.Trim());
        var indicators = await q.OrderBy(x => x.DomainCode).ThenBy(x => x.IndicatorCode).Take(80).AsNoTracking().ToListAsync();

        var kpis = new List<DmsPdfRenderer.PdfKpiCard>
        {
            new("Tổng chỉ tiêu FIS", $"{ov.TotalIndicators}", $"Đồng bộ: {ov.SyncedCount} · Cảnh báo: {ov.WarningCount}"),
            new("Hoàn thành TB", $"{ov.AvgFulfillmentPercent:N1}%", "Theo 4 bộ đặc tả FIS"),
            new("Mạng lưới & Nhân sự", $"{ov.ActiveDealers} ĐL", $"TVBH: {ov.ActiveSalesMen} · Chứng chỉ: {ov.IssuedCertificates}"),
            new("Kho xe & VIN", $"{ov.ActiveVehicles} xe", $"Đã MapVIN: {ov.MappedVins}")
        };

        var sections = new List<DmsPdfRenderer.PdfSectionTable>
        {
            new("2. TỔNG QUAN 4 PHÂN HỆ BI FIS (TCKT · BHMKT · DỊCH VỤ · PTDL & CSKH)",
                ["Mã phân hệ", "Tên phân hệ", "Tài liệu đặc tả", "Số chỉ tiêu", "Đã sync", "Cảnh báo", "Hoàn thành TB"],
                ov.Domains.Select(d => (IReadOnlyList<string>)[
                    d.DomainCode, d.DomainTitle, d.SpecReference, d.TotalIndicators.ToString(),
                    d.SyncedCount.ToString(), d.WarningCount.ToString(), $"{d.AvgFulfillmentPercent:N1}%"
                ]).ToList(),
                [1.0f, 2.2f, 2.5f, 0.8f, 0.8f, 0.8f, 1.0f]),
            new("3. CHI TIẾT CHỈ TIÊU ĐỒNG BỘ BI FIS",
                ["Mã CT", "Phân hệ", "Chỉ tiêu phân tích", "Fact Table", "Kỳ", "Kế hoạch", "Thực tế", "% Đạt", "TT"],
                indicators.Select(x => (IReadOnlyList<string>)[
                    x.IndicatorCode, x.DomainCode, x.IndicatorName, x.FactTableName, x.PeriodCode,
                    $"{x.TargetValue:N0} {x.Unit}", $"{x.ActualValue:N0} {x.Unit}", $"{x.FulfillmentPercent:N1}%", x.SyncStatus
                ]).ToList(),
                [0.9f, 0.9f, 2.6f, 1.6f, 0.8f, 1.1f, 1.1f, 0.7f, 0.8f])
        };

        return DmsPdfRenderer.RenderSummaryPdf(
            "BÁO CÁO TÍCH HỢP KHO DỮ LIỆU API BI FIS",
            "Đối chiếu 4 bộ đặc tả cấu trúc dữ liệu: Tài chính Kế toán · Bán hàng MKT · Dịch vụ · PTDL & CSKH",
            kpis,
            sections,
            landscape: true);
    }

    public async Task<BiFisSalesSummaryRes> GetSalesSummaryAsync(string? dealerCode = null, string? modelCode = null, string? periodCode = null)
    {
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var mc = string.IsNullOrWhiteSpace(modelCode) ? null : modelCode.Trim();
        var period = string.IsNullOrWhiteSpace(periodCode) ? DateTime.Today.ToString("yyyy-MM") : periodCode.Trim();

        var dealers = await db.MstDealers.AsNoTracking()
            .ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);

        var carQ = db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1");
        if (dc != null) carQ = carQ.Where(c => c.DealerCode == dc);
        if (mc != null) carQ = carQ.Where(c => c.ModelCode == mc);
        var cars = await carQ.ToListAsync();

        var dealDetails = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
            .Where(d => d.Deal != null
                && (dc == null || d.Deal.DealerCode == dc)
                && (mc == null || d.ModelCode == mc))
            .ToListAsync();

        var wholesaleGroups = cars
            .GroupBy(c => new
            {
                Dealer = string.IsNullOrWhiteSpace(c.DealerCode) ? "ALL" : c.DealerCode,
                Model = string.IsNullOrWhiteSpace(c.ModelCode) ? "HYUNDAI" : c.ModelCode
            })
            .ToDictionary(
                g => $"{g.Key.Dealer}|{g.Key.Model}",
                g => (Units: g.Count(), Revenue: g.Sum(x => x.UnitPriceActual > 0 ? x.UnitPriceActual : x.UnitPriceInit), Delivered: g.Count(x => x.DeliveryStatus is "A" or "F")),
                StringComparer.OrdinalIgnoreCase);

        var retailGroups = dealDetails
            .GroupBy(d => new
            {
                Dealer = d.Deal?.DealerCode ?? "ALL",
                Model = string.IsNullOrWhiteSpace(d.ModelCode) ? "HYUNDAI" : d.ModelCode!
            })
            .ToDictionary(
                g => $"{g.Key.Dealer}|{g.Key.Model}",
                g => (Units: g.Count(), Revenue: g.Sum(x => x.Price > 0 ? x.Price : 0m)),
                StringComparer.OrdinalIgnoreCase);

        var allKeys = wholesaleGroups.Keys.Union(retailGroups.Keys, StringComparer.OrdinalIgnoreCase).OrderBy(k => k).ToList();
        var items = new List<BiFisSalesSummaryItem>(allKeys.Count);
        foreach (var k in allKeys)
        {
            var parts = k.Split('|');
            var dCode = parts[0];
            var mCode = parts.Length > 1 ? parts[1] : "HYUNDAI";
            wholesaleGroups.TryGetValue(k, out var w);
            retailGroups.TryGetValue(k, out var r);
            var ratio = w.Units > 0 ? Math.Round(r.Units * 100m / w.Units, 1) : (r.Units > 0 ? 100m : 0m);
            items.Add(new BiFisSalesSummaryItem(
                period,
                dCode,
                dealers.TryGetValue(dCode, out var dn) ? dn : dCode,
                mCode,
                w.Units,
                w.Revenue,
                r.Units,
                r.Revenue,
                w.Delivered,
                ratio));
        }

        return new BiFisSalesSummaryRes(
            DateTime.UtcNow,
            period,
            items.Sum(i => i.WholesaleUnits),
            items.Sum(i => i.WholesaleRevenue),
            items.Sum(i => i.RetailUnits),
            items.Sum(i => i.RetailRevenue),
            items.Sum(i => i.DeliveredUnits),
            items);
    }

    public async Task<BiFisInventoryAgingRes> GetInventoryAgingAsync(string? dealerCode = null, string? bankCode = null)
    {
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var bc = string.IsNullOrWhiteSpace(bankCode) ? null : bankCode.Trim();
        var today = DateTime.Today;

        var dealers = await db.MstDealers.AsNoTracking()
            .ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);
        var carsByVin = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == "1" && !string.IsNullOrWhiteSpace(c.VIN))
            .ToListAsync())
            .GroupBy(c => c.VIN!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var vins = await db.CarVins.AsNoTracking().OrderByDescending(v => v.StoreDate ?? v.InStorageDate).ToListAsync();
        var grts = await db.PmtGuarantees.AsNoTracking()
            .Where(g => g.GuaranteeStatus != "C" && (dc == null || g.DealerCode == dc) && (bc == null || g.BankCode == bc))
            .ToListAsync();
        var bankDealers = await db.MstBankDealers.AsNoTracking()
            .Where(b => b.FlagActive == "1" && (dc == null || b.DealerCode == dc) && (bc == null || b.BankCode == bc))
            .ToListAsync();

        var rows = new List<BiFisVinAgingRow>();
        foreach (var v in vins)
        {
            carsByVin.TryGetValue(v.VIN, out var car);
            var dCode = car?.DealerCode ?? "HQ";
            if (dc != null && !string.Equals(dCode, dc, StringComparison.OrdinalIgnoreCase)) continue;
            var bank = v.MortageBankCode ?? "";
            if (bc != null && !string.Equals(bank, bc, StringComparison.OrdinalIgnoreCase)) continue;

            var storeDt = v.StoreDate ?? v.InStorageDate ?? today;
            var aging = Math.Max(0, (today - storeDt.Date).Days);
            var bucket = aging <= 30 ? "0-30" : aging <= 60 ? "31-60" : aging <= 90 ? "61-90" : ">90";
            var price = car?.UnitPriceActual > 0 ? car.UnitPriceActual : (v.TInvoicePrice ?? v.TCGUnitPrice ?? 750_000_000m);
            var gStatus = string.IsNullOrWhiteSpace(bank)
                ? "Không thế chấp"
                : (v.MortageEndDate.HasValue ? "Đã giải chấp" : "Đang thế chấp NH");

            rows.Add(new BiFisVinAgingRow(
                v.VIN,
                v.ModelCode ?? car?.ModelCode ?? "-",
                v.SpecCode ?? car?.SpecCode ?? "-",
                v.StorageCodeCurrent ?? v.StorageCodeInit ?? "KHO-HQ",
                dCode,
                dealers.TryGetValue(dCode, out var dn) ? dn : dCode,
                string.IsNullOrWhiteSpace(bank) ? "-" : bank,
                storeDt.ToString("dd/MM/yyyy"),
                aging,
                bucket,
                price,
                gStatus));
        }

        var bucketDefs = new[]
        {
            ("0-30", "0–30 ngày (Chuẩn quay vòng)"),
            ("31-60", "31–60 ngày (Theo dõi)"),
            ("61-90", "61–90 ngày (Cảnh báo tồn)"),
            (">90", "Trên 90 ngày (Tồn lâu / Ưu tiên xả kho)")
        };
        var buckets = bucketDefs.Select(b =>
        {
            var matched = rows.Where(r => r.AgingBucket == b.Item1).ToList();
            return new BiFisAgingBucket(
                b.Item1,
                b.Item2,
                matched.Count,
                matched.Count(r => r.GuaranteeStatus == "Đang thế chấp NH"),
                matched.Sum(r => r.UnitPrice));
        }).ToList();

        var avgAging = rows.Count > 0 ? Math.Round((decimal)rows.Average(r => r.AgingDays), 1) : 0m;
        var exposure = grts.Where(g => g.DateEnd == null).Sum(g => g.AvailableGuarantee > 0 ? g.AvailableGuarantee : g.TotalAmount);
        var creditLimit = bankDealers.Sum(b => b.CreditAmount);

        return new BiFisInventoryAgingRes(
            DateTime.UtcNow,
            rows.Count,
            rows.Count(r => r.GuaranteeStatus == "Đang thế chấp NH"),
            avgAging,
            exposure,
            creditLimit,
            buckets,
            rows);
    }

    public async Task<BiFisDealerKpiRes> GetDealerKpiAsync(string? dealerCode = null, string? periodCode = null)
    {
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var period = string.IsNullOrWhiteSpace(periodCode) ? DateTime.Today.ToString("yyyy-MM") : periodCode.Trim();

        var dealersQ = db.MstDealers.AsNoTracking().Where(d => d.FlagActive == "1");
        if (dc != null) dealersQ = dealersQ.Where(d => d.DealerCode == dc);
        var dealers = await dealersQ.OrderBy(d => d.DealerCode).ToListAsync();

        var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1").ToListAsync();
        var deals = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal).Where(d => d.Deal != null).ToListAsync();
        var indicators = await db.BiFisIndicators.AsNoTracking().Where(i => i.FlagActive == "1").ToListAsync();
        var salesmen = await db.MstSalesMen.AsNoTracking().Where(s => s.FlagActive == "1").ToListAsync();
        var certs = await db.MstSalesManCertificates.AsNoTracking().ToListAsync();

        var rawRows = dealers.Select(d =>
        {
            var dCars = cars.Where(c => string.Equals(c.DealerCode, d.DealerCode, StringComparison.OrdinalIgnoreCase)).ToList();
            var dDeals = deals.Where(x => string.Equals(x.Deal?.DealerCode, d.DealerCode, StringComparison.OrdinalIgnoreCase)).ToList();
            var dInds = indicators.Where(i => string.Equals(i.DealerCode, d.DealerCode, StringComparison.OrdinalIgnoreCase)).ToList();
            var dSm = salesmen.Where(s => string.Equals(s.DealerCode, d.DealerCode, StringComparison.OrdinalIgnoreCase)).ToList();
            var smCodes = dSm.Select(s => s.SMCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var dCerts = certs.Count(c => smCodes.Contains(c.SMCode));

            var target = dInds.Count > 0 ? dInds.Sum(i => i.TargetValue) : Math.Max(10m, dCars.Count * 1.2m);
            var actual = dInds.Count > 0 ? dInds.Sum(i => i.ActualValue) : (decimal)dCars.Count;
            var pct = target > 0m ? Math.Round(actual * 100m / target, 1) : (actual > 0m ? 100m : 0m);
            var rev = dCars.Sum(c => c.UnitPriceActual > 0 ? c.UnitPriceActual : c.UnitPriceInit);
            var tier = pct >= 90m ? "A (Xuất sắc)" : pct >= 70m ? "B (Đạt chỉ tiêu)" : "C (Cần cải thiện)";

            return new
            {
                d.DealerCode,
                d.DealerName,
                AreaCode = d.AreaCode ?? "ALL",
                Target = Math.Round(target, 1),
                Actual = Math.Round(actual, 1),
                Fulfillment = pct,
                Revenue = rev,
                RetailUnits = dDeals.Count,
                ActiveSalesMen = dSm.Count,
                IssuedCertificates = dCerts,
                Tier = tier
            };
        })
        .OrderByDescending(x => x.Fulfillment)
        .ThenByDescending(x => x.Revenue)
        .ToList();

        var ranked = rawRows.Select((x, idx) => new BiFisDealerKpiRow(
            idx + 1, x.DealerCode, x.DealerName, x.AreaCode, period,
            x.Target, x.Actual, x.Fulfillment, x.Revenue, x.RetailUnits,
            x.ActiveSalesMen, x.IssuedCertificates, x.Tier)).ToList();

        var avgFul = ranked.Count > 0 ? Math.Round(ranked.Average(r => r.FulfillmentPercent), 1) : 0m;
        return new BiFisDealerKpiRes(DateTime.UtcNow, period, ranked.Count, avgFul, ranked);
    }
}
