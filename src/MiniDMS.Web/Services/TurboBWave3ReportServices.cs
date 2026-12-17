using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// Services cho 15 Báo cáo Rpt* tiếp theo (#30..#44) — MiniDMS Turbo-B Wave 3
// Port 1:1 từ 2023.3.DMS.Sales (RptMinimumSurvivalRealTime .. RptPlanRetail)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave3ServiceCollectionExtensions
{
    public static IServiceCollection AddTurboBWave3Reports(this IServiceCollection services)
    {
        services.AddScoped<IRptMinimumSurvivalRealTimeService, RptMinimumSurvivalRealTimeService>();
        services.AddScoped<IRptNhapXuatTonTrongKyService, RptNhapXuatTonTrongKyService>();
        services.AddScoped<IRptNXTQuyenDoiNoService, RptNXTQuyenDoiNoService>();
        services.AddScoped<IRptPayment01Service, RptPayment01Service>();
        services.AddScoped<IRptPayment01TCKTService, RptPayment01TCKTService>();
        services.AddScoped<IRptPenaltyPmtDelayService, RptPenaltyPmtDelayService>();
        services.AddScoped<IRptPivotDlrCtmVisitService, RptPivotDlrCtmVisitService>();
        services.AddScoped<IRptPivotDlrTestDriverService, RptPivotDlrTestDriverService>();
        services.AddScoped<IRptPivotPlanRetailService, RptPivotPlanRetailService>();
        services.AddScoped<IRptPivotQLDatHangTraHangService, RptPivotQLDatHangTraHangService>();
        services.AddScoped<IRptPivotRearrangeCBService, RptPivotRearrangeCBService>();
        services.AddScoped<IRptPivotShippingReportService, RptPivotShippingReportService>();
        services.AddScoped<IRptPivotTransPlanService, RptPivotTransPlanService>();
        services.AddScoped<IRptPivotTransPlanFService, RptPivotTransPlanFService>();
        services.AddScoped<IRptPlanRetailService, RptPlanRetailService>();
        return services;
    }
}

public static class TurboBWave3ReportHelper
{
    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static void ValidateDateRange(DateTime? from, DateTime? to, string errorCode, string label)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            throw new CarDomainException(errorCode, $"Khoảng thời gian {label} không hợp lệ: Từ ngày ({from:yyyy-MM-dd}) lớn hơn Đến ngày ({to:yyyy-MM-dd}).", 400);
    }

    public static string NormalizeMonth(string? raw, string errorCode)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        var s = raw.Trim();
        if (DateTime.TryParseExact(s, ["yyyy-MM", "yyyy-MM-dd", "yyyyMM"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            return dt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        throw new CarDomainException(errorCode, $"Tháng '{raw}' không hợp lệ (định dạng yyyy-MM).", 400);
    }

    public static PagedResult<T> PageList<T>(List<T> all, int pageIndex, int pageSize)
    {
        var idx = pageIndex < 0 ? 0 : pageIndex;
        var size = pageSize <= 0 ? 50 : Math.Min(pageSize, 500);
        return new PagedResult<T>(all.Skip(idx * size).Take(size).ToList(), all.Count, idx, size);
    }

    public static byte[] BuildCsv<T>(IEnumerable<T> rows, params (string Header, Func<T, object?> Getter)[] columns)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", columns.Select(c => CsvEscape(c.Header))));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(",", columns.Select(c =>
            {
                var v = c.Getter(row);
                var s = v switch
                {
                    null => "",
                    DateTime dt => dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    decimal dec => dec.ToString("0.##", CultureInfo.InvariantCulture),
                    double dbl => dbl.ToString("0.##", CultureInfo.InvariantCulture),
                    _ => Convert.ToString(v, CultureInfo.InvariantCulture) ?? ""
                };
                return CsvEscape(s);
            })));
        }
        return new UTF8Encoding(false).GetBytes(sb.ToString());
    }

    private static string CsvEscape(string s)
    {
        if (s.Contains('"') || s.Contains(',') || s.Contains('\n') || s.Contains('\r'))
            return $"\"{s.Replace("\"", "\"\"")}\"";
        return s;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 30. RptMinimumSurvivalRealTime — Chênh lệch tồn kho tối thiểu theo đặc tả
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptMinimumSurvivalRealTimeService
{
    Task<PagedResult<RptMinimumSurvival_RealTimeDto>> SearchAsync(RptMinimumSurvivalRealTimeSearchFilter filter);
    Task<RptMinimumSurvivalShortageDto> CheckShortageAsync(string? dealerCodeInput);
    Task<byte[]> ExportCsvAsync(RptMinimumSurvivalRealTimeSearchFilter filter);
}

public class RptMinimumSurvivalRealTimeService(AppDbContext db) : IRptMinimumSurvivalRealTimeService
{
    private async Task<List<RptMinimumSurvival_RealTimeDto>> QueryAsync(RptMinimumSurvivalRealTimeSearchFilter f)
    {
        var today = DateTime.Today;
        var dealerFilter = string.IsNullOrWhiteSpace(f.DealerCodeInput) ? null : f.DealerCodeInput.Trim();
        var modelFilter = string.IsNullOrWhiteSpace(f.ModelCode) ? null : f.ModelCode.Trim();
        var specFilter = string.IsNullOrWhiteSpace(f.SpecCode) ? null : f.SpecCode.Trim();

        var carsQ = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.FlagEarlyCancel == CarVinConst.Flag.Inactive);
        if (dealerFilter != null) carsQ = carsQ.Where(c => c.DealerCode == dealerFilter);
        if (modelFilter != null) carsQ = carsQ.Where(c => c.ModelCode == modelFilter);
        if (specFilter != null) carsQ = carsQ.Where(c => c.SpecCode == specFilter);
        var cars = await carsQ.ToListAsync();

        var quotasQ = db.MngQuotas.AsNoTracking().Where(q => q.FlagActive == CarVinConst.Flag.Active);
        if (dealerFilter != null) quotasQ = quotasQ.Where(q => q.DealerCode == dealerFilter);
        if (modelFilter != null) quotasQ = quotasQ.Where(q => q.mcm_ModelCode == modelFilter);
        if (specFilter != null) quotasQ = quotasQ.Where(q => q.SpecCode == specFilter);
        var quotas = await quotasQ.ToListAsync();

        var cdoDtls = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
            .ToListAsync();
        var cdoByCar = cdoDtls.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First());

        var retailSoldIds = (await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.DeliveryDate != null && d.DeliveryDate <= today)
            .Select(d => d.CarId)
            .ToListAsync()).ToHashSet();

        // Xe tồn thực tế tại đại lý: đã xuất kho HTC (DeliveryOutDate <= today hoặc DeliveryStatus A/F) và chưa giao bán lẻ KH cuối
        var stockCars = cars.Where(c =>
        {
            if (retailSoldIds.Contains(c.CarId)) return false;
            if (cdoByCar.TryGetValue(c.CarId, out var cdo))
                return cdo.DeliveryOutDate == null || cdo.DeliveryOutDate.Value.Date <= today;
            return c.DeliveryStatus == CarCarConst.Stage.Approved || c.DeliveryStatus == CarCarConst.Stage.Finished;
        }).ToList();

        var keys = stockCars.Select(c => (c.DealerCode, c.ModelCode, c.SpecCode))
            .Concat(quotas.Select(q => (q.DealerCode, ModelCode: q.mcm_ModelCode ?? "", q.SpecCode)))
            .Distinct()
            .OrderBy(k => k.DealerCode).ThenBy(k => k.ModelCode).ThenBy(k => k.SpecCode)
            .ToList();

        var rows = new List<RptMinimumSurvival_RealTimeDto>(keys.Count);
        foreach (var k in keys)
        {
            var qtyCar = stockCars.Count(c => c.DealerCode == k.DealerCode && c.ModelCode == k.ModelCode && c.SpecCode == k.SpecCode);
            var qMatch = quotas.Where(q => q.DealerCode == k.DealerCode && q.SpecCode == k.SpecCode && (k.ModelCode == "" || q.mcm_ModelCode == null || q.mcm_ModelCode == k.ModelCode)).ToList();
            var qtyMin = (int)qMatch.Sum(x => x.QtyQuota);
            var remain = qtyCar - qtyMin;
            if (f.OnlyShortage && remain >= 0) continue;

            var sampleCar = stockCars.FirstOrDefault(c => c.DealerCode == k.DealerCode && c.ModelCode == k.ModelCode && c.SpecCode == k.SpecCode);
            var sampleQuota = qMatch.FirstOrDefault();
            rows.Add(new RptMinimumSurvival_RealTimeDto
            {
                DealerCode = k.DealerCode,
                DealerName = sampleQuota?.md_DealerName ?? k.DealerCode,
                ModelCode = k.ModelCode,
                ModelName = sampleQuota?.mcm_ModelName ?? k.ModelCode,
                SpecCode = k.SpecCode,
                SpecDescription = sampleCar?.SpecDescription ?? sampleQuota?.mcs_SpecDescription ?? k.SpecCode,
                QtyMinCar = qtyMin,
                QtyCar = qtyCar,
                QtyRemain = remain
            });
        }
        return rows;
    }

    public async Task<PagedResult<RptMinimumSurvival_RealTimeDto>> SearchAsync(RptMinimumSurvivalRealTimeSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<RptMinimumSurvivalShortageDto> CheckShortageAsync(string? dealerCodeInput)
    {
        var items = await QueryAsync(new RptMinimumSurvivalRealTimeSearchFilter { DealerCodeInput = dealerCodeInput, OnlyShortage = true });
        return new RptMinimumSurvivalShortageDto
        {
            HasShortage = items.Count > 0,
            ShortageCount = items.Count,
            Message = items.Count > 0 ? $"Có {items.Count} đặc tả thiếu tồn kho tối thiểu." : "Đạt chuẩn tồn kho tối thiểu.",
            Items = items
        };
    }

    public async Task<byte[]> ExportCsvAsync(RptMinimumSurvivalRealTimeSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DealerCode", r => r.DealerCode), ("DealerName", r => r.DealerName),
            ("ModelCode", r => r.ModelCode), ("ModelName", r => r.ModelName),
            ("SpecCode", r => r.SpecCode), ("SpecDescription", r => r.SpecDescription),
            ("QtyMinCar", r => r.QtyMinCar), ("QtyCar", r => r.QtyCar), ("QtyRemain", r => r.QtyRemain));
}

// ═══════════════════════════════════════════════════════════════════════════
// 31. RptNhapXuatTonTrongKy — Báo cáo Nhập Xuất Tồn hồ sơ thế chấp trong kỳ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptNhapXuatTonTrongKyService
{
    Task<PagedResult<Rpt_NhapXuatTonTrongKyDto>> SearchAsync(RptNhapXuatTonTrongKySearchFilter filter);
    Task<PagedResult<Rpt_NhapXuatTonTrongKy_ChiTietDto>> SearchDetailAsync(RptNhapXuatTonTrongKySearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptNhapXuatTonTrongKySearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptNhapXuatTonTrongKySearchFilter filter);
}

public class RptNhapXuatTonTrongKyService(AppDbContext db) : IRptNhapXuatTonTrongKyService
{
    private async Task<List<Rpt_NhapXuatTonTrongKy_ChiTietDto>> QueryDetailAsync(RptNhapXuatTonTrongKySearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.TDate_From, f.TDate_To, TurboBWave3Errors.Rpt_NhapXuatTonTrongKy_InvalidDateInput, "nhập xuất tồn hồ sơ");
        var df = f.TDate_From?.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var dt = f.TDate_To?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Today.AddDays(1).AddTicks(-1);

        var vinQ = db.CarVins.AsNoTracking()
            .Where(v => !string.IsNullOrEmpty(v.MortageBankCode) && v.DocumentsStatus == CarCarConst.Stage.Approved);

        if (!string.IsNullOrWhiteSpace(f.MortageBankCode))
        {
            var bank = f.MortageBankCode.Trim();
            vinQ = vinQ.Where(v => v.MortageBankCode == bank);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.VIN);
            vinQ = vinQ.Where(v => EF.Functions.Like(v.VIN, pat, "\\"));
        }

        var vins = await vinQ.OrderBy(v => v.MortageBankCode).ThenBy(v => v.VIN).AsNoTracking().ToListAsync();
        if (vins.Count == 0) return [];

        var vinSet = vins.Select(v => v.VIN).ToHashSet();
        var carsByVin = (await db.CarCars.AsNoTracking().Where(c => c.VIN != null && vinSet.Contains(c.VIN)).ToListAsync())
            .GroupBy(c => c.VIN!).ToDictionary(g => g.Key, g => g.First());
        var carIds = carsByVin.Values.Select(c => c.CarId).ToHashSet();

        var ctrByCar = (await db.CtDealerContractDetails.AsNoTracking()
            .Where(d => carIds.Contains(d.CarId) && d.DlrCtrStatusDtl != "R" && d.DlrCtrStatusDtl != "C")
            .ToListAsync()).GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.First());

        var plNos = vins.Where(v => !string.IsNullOrEmpty(v.PackingListNo)).Select(v => v.PackingListNo!).Distinct().ToList();
        var plByNo = plNos.Count == 0 ? [] : await db.CtPackingLists.AsNoTracking().Where(p => plNos.Contains(p.PackingListNo)).ToDictionaryAsync(p => p.PackingListNo);

        var tcgDtls = await db.VatTcgInvoiceDetails.AsNoTracking().Include(d => d.Header)
            .Where(d => vinSet.Contains(d.VIN) && d.TCGStatusDetail != "R" && d.TCGStatusDetail != "C")
            .ToListAsync();
        var tcgByVin = tcgDtls.Where(d => d.Header != null && d.Header.VatTCGStatus != "R" && d.Header.VatTCGStatus != "C")
            .GroupBy(d => d.VIN).ToDictionary(g => g.Key, g => g.First().Header!.TCGInvoiceNo);

        var htcDtls = await db.VatHtcInvoiceDetails.AsNoTracking().Include(d => d.Invoice)
            .Where(d => vinSet.Contains(d.VIN) && d.HTCStatusDetail != "R" && d.HTCStatusDetail != "C")
            .ToListAsync();
        var htcByVin = htcDtls.Where(d => d.Invoice != null && d.Invoice.VatHTCStatus != "R" && d.Invoice.VatHTCStatus != "C")
            .GroupBy(d => d.VIN).ToDictionary(g => g.Key, g => g.First().Invoice!.HTCInvoiceNo);

        var result = new List<Rpt_NhapXuatTonTrongKy_ChiTietDto>();
        foreach (var v in vins)
        {
            var isDauKy = v.MortageStartDate.HasValue && v.MortageStartDate.Value.Date < df && (!v.MortageEndDate.HasValue || v.MortageEndDate.Value.Date > df);
            var isTang = v.MortageStartDate.HasValue && v.MortageStartDate.Value >= df && v.MortageStartDate.Value <= dt;
            var isGiam = v.MortageStartDate.HasValue && v.MortageEndDate.HasValue && v.MortageEndDate.Value >= df && v.MortageEndDate.Value <= dt;
            var isCuoiKy = v.MortageStartDate.HasValue && !v.MortageEndDate.HasValue;

            if (!isDauKy && !isTang && !isGiam && !isCuoiKy) continue;

            carsByVin.TryGetValue(v.VIN, out var car);
            var unitPrice = car?.UnitPriceInit ?? v.TCGUnitPrice ?? 0m;
            var unitPriceActual = car?.UnitPriceActual ?? v.TInvoicePrice ?? unitPrice;
            string? ctrNo = car != null && ctrByCar.TryGetValue(car.CarId, out var ctr) ? ctr.DlrCtrNo : null;
            string? lcNo = !string.IsNullOrEmpty(v.PackingListNo) && plByNo.TryGetValue(v.PackingListNo, out var pl) ? pl.LCNo : null;

            int dk = isDauKy ? 1 : 0, tk = isTang ? 1 : 0, gk = isGiam ? 1 : 0, ck = isCuoiKy ? 1 : 0;
            result.Add(new Rpt_NhapXuatTonTrongKy_ChiTietDto
            {
                VIN = v.VIN,
                DauKy = dk,
                Tang = tk,
                Giam = gk,
                CuoiKy = ck,
                EngineNo = v.EngineNo,
                CQNo = v.CQNo,
                AC_SpecDescription = v.InvoiceSpecName ?? car?.SpecDescription ?? v.ActualSpec ?? v.SpecCode,
                CONo = v.CONo,
                DeclarationNo = v.DeclarationNo,
                DealerContractNo = ctrNo,
                LCNo = lcNo,
                DRFullDocDate = v.DRFullDocDate,
                DocumentsStatus = v.DocumentsStatus,
                SpecCode = v.SpecCode,
                ActualSpec = v.ActualSpec,
                UnitPrice = unitPrice,
                MortageBankCode = v.MortageBankCode,
                MortageStartDate = v.MortageStartDate,
                DealerCode = car?.DealerCode,
                UnitPriceActual = unitPriceActual,
                MortageEndDate = v.MortageEndDate,
                InvoiceNoFactory = v.InvoiceNoFactory,
                TCGInvoiceNo = tcgByVin.GetValueOrDefault(v.VIN),
                HTCInvoiceNo = htcByVin.GetValueOrDefault(v.VIN),
                DRDtlStatus = v.StatusMortageEnd,
                GiaTriDauKy = dk * unitPrice,
                GiaTriTang = tk * unitPrice,
                GiaTriGiam = gk * unitPrice,
                GiaTriCuoiKy = ck * unitPrice
            });
        }
        return result;
    }

    private async Task<List<Rpt_NhapXuatTonTrongKyDto>> QuerySummaryAsync(RptNhapXuatTonTrongKySearchFilter f)
    {
        var details = await QueryDetailAsync(f);
        return details.GroupBy(d => d.MortageBankCode ?? "")
            .OrderBy(g => g.Key)
            .Select(g => new Rpt_NhapXuatTonTrongKyDto
            {
                MortageBankCode = g.Key,
                SoLuongDauKy = g.Sum(x => x.DauKy),
                SoLuongTang = g.Sum(x => x.Tang),
                SoLuongGiam = g.Sum(x => x.Giam),
                SoLuongCuoiKy = g.Sum(x => x.CuoiKy),
                GiaTriDauKy = g.Sum(x => x.GiaTriDauKy),
                GiaTriTang = g.Sum(x => x.GiaTriTang),
                GiaTriGiam = g.Sum(x => x.GiaTriGiam),
                GiaTriCuoiKy = g.Sum(x => x.GiaTriCuoiKy)
            }).ToList();
    }

    public async Task<PagedResult<Rpt_NhapXuatTonTrongKyDto>> SearchAsync(RptNhapXuatTonTrongKySearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QuerySummaryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_NhapXuatTonTrongKy_ChiTietDto>> SearchDetailAsync(RptNhapXuatTonTrongKySearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryDetailAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptNhapXuatTonTrongKySearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QuerySummaryAsync(filter),
            ("MortageBankCode", r => r.MortageBankCode),
            ("SoLuongDauKy", r => r.SoLuongDauKy), ("SoLuongTang", r => r.SoLuongTang),
            ("SoLuongGiam", r => r.SoLuongGiam), ("SoLuongCuoiKy", r => r.SoLuongCuoiKy),
            ("GiaTriDauKy", r => r.GiaTriDauKy), ("GiaTriTang", r => r.GiaTriTang),
            ("GiaTriGiam", r => r.GiaTriGiam), ("GiaTriCuoiKy", r => r.GiaTriCuoiKy));

    public async Task<byte[]> ExportDetailCsvAsync(RptNhapXuatTonTrongKySearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryDetailAsync(filter),
            ("VIN", r => r.VIN), ("MortageBankCode", r => r.MortageBankCode),
            ("DauKy", r => r.DauKy), ("Tang", r => r.Tang), ("Giam", r => r.Giam), ("CuoiKy", r => r.CuoiKy),
            ("GiaTriDauKy", r => r.GiaTriDauKy), ("GiaTriTang", r => r.GiaTriTang),
            ("GiaTriGiam", r => r.GiaTriGiam), ("GiaTriCuoiKy", r => r.GiaTriCuoiKy),
            ("DealerCode", r => r.DealerCode), ("LCNo", r => r.LCNo), ("TCGInvoiceNo", r => r.TCGInvoiceNo), ("HTCInvoiceNo", r => r.HTCInvoiceNo));
}

// ═══════════════════════════════════════════════════════════════════════════
// 32. RptNXTQuyenDoiNo — Báo cáo Nhập Xuất Tồn Quyền đòi nợ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptNXTQuyenDoiNoService
{
    Task<PagedResult<Rpt_NXT_QuyenDoiNoDto>> SearchAsync(RptNXTQuyenDoiNoSearchFilter filter);
    Task<PagedResult<Rpt_NXT_QuyenDoiNo_ChiTietDto>> SearchDetailAsync(RptNXTQuyenDoiNoSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptNXTQuyenDoiNoSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptNXTQuyenDoiNoSearchFilter filter);
}

public class RptNXTQuyenDoiNoService(AppDbContext db) : IRptNXTQuyenDoiNoService
{
    private async Task<List<Rpt_NXT_QuyenDoiNo_ChiTietDto>> QueryDetailAsync(RptNXTQuyenDoiNoSearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.TDate_From, f.TDate_To, TurboBWave3Errors.Rpt_NXT_QuyenDoiNo_InvalidDateInput, "NXT quyền đòi nợ");
        var df = f.TDate_From?.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var dt = f.TDate_To?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Today.AddDays(1).AddTicks(-1);

        var docReqs = await db.CarDocReqDetails.AsNoTracking()
            .Include(d => d.DocReqList)
            .Where(d => d.DocReqList != null && d.DRDtlStatus != "R" && d.DRDtlStatus != "C")
            .ToListAsync();

        var specialCarIds = docReqs.Where(d => d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Special).Select(d => d.CarId).ToHashSet();
        var normalCarIds = docReqs.Where(d => d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Normal).Select(d => d.CarId).ToHashSet();
        var excludedCarIds = specialCarIds.Intersect(normalCarIds).ToHashSet();

        var eligibleDocByCar = docReqs
            .Where(d => d.DRDtlStatus == "F" && (d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Normal || d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Dealer) && !excludedCarIds.Contains(d.CarId))
            .GroupBy(d => d.CarId)
            .ToDictionary(g => g.Key, g => g.First());

        if (eligibleDocByCar.Count == 0) return [];

        var carIds = eligibleDocByCar.Keys.ToList();
        var grtDtlsQ = db.PmtGuaranteeDetails.AsNoTracking()
            .Include(g => g.Guarantee)
            .Where(g => g.Guarantee != null
                && g.GuaranteeDetailStatus == CarCarConst.Stage.Approved
                && g.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved
                && g.DateStart != null
                && !string.IsNullOrEmpty(g.Guarantee.BankCodeMonitor)
                && carIds.Contains(g.CarId));
        if (!string.IsNullOrWhiteSpace(f.BankCodeMonitor))
        {
            var bm = f.BankCodeMonitor.Trim();
            grtDtlsQ = grtDtlsQ.Where(g => g.Guarantee!.BankCodeMonitor == bm);
        }
        var grtDtls = await grtDtlsQ.AsNoTracking().ToListAsync();
        if (grtDtls.Count == 0) return [];

        var cars = await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId) && c.VIN != null).ToDictionaryAsync(c => c.CarId);
        var vins = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN);
        var pmts = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => p.Payment != null && (p.Payment.PaymentStatus == "A" || p.Payment.PaymentStatus == "F") && p.Payment.PaymentEndDate != null && carIds.Contains(p.CarId))
            .ToListAsync();
        var pmtByCar = pmts.GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.ToList());

        var rows = new List<Rpt_NXT_QuyenDoiNo_ChiTietDto>();
        foreach (var gd in grtDtls)
        {
            if (!cars.TryGetValue(gd.CarId, out var car) || string.IsNullOrEmpty(car.VIN)) continue;
            if (!string.IsNullOrWhiteSpace(f.VIN) && !car.VIN.Contains(f.VIN.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            vins.TryGetValue(car.VIN, out var vin);
            var doc = eligibleDocByCar[gd.CarId];
            var dateStart = gd.DateStart!.Value;
            var unitPrice = car.UnitPriceActual;
            var carPmts = pmtByCar.GetValueOrDefault(gd.CarId, []);

            var paidBeforeFrom = carPmts.Where(p => p.Payment!.PaymentEndDate!.Value < df).Sum(p => p.Amount);
            var paidBeforeStart = carPmts.Where(p => p.Payment!.PaymentEndDate!.Value < dateStart).Sum(p => p.Amount);
            var paidBeforeTo = carPmts.Where(p => p.Payment!.PaymentEndDate!.Value <= dt).Sum(p => p.Amount);

            var pctBeforeFrom = unitPrice > 0 ? paidBeforeFrom * 100m / unitPrice : 0m;
            var pctBeforeTo = unitPrice > 0 ? paidBeforeTo * 100m / unitPrice : 0m;

            int slDauKy = dateStart < df && pctBeforeFrom < 100m ? 1 : 0;
            decimal gtDauKy = slDauKy == 1 ? Math.Max(0m, unitPrice - paidBeforeFrom) : 0m;

            int slTangKy = dateStart >= df && dateStart <= dt ? 1 : 0;
            decimal gtTangKy = slTangKy == 1 ? Math.Max(0m, unitPrice - paidBeforeStart) : 0m;

            var effStart = dateStart > df ? dateStart : df;
            var paidInPeriod = (slDauKy == 1 || slTangKy == 1)
                ? carPmts.Where(p => p.Payment!.PaymentEndDate!.Value >= effStart && p.Payment.PaymentEndDate.Value <= dt).Sum(p => p.Amount)
                : 0m;
            decimal gtGiamKy = Math.Min(gtDauKy + gtTangKy, paidInPeriod);
            int slGiamKy = gtGiamKy > 0m && pctBeforeTo >= 100m ? 1 : 0;

            int slCuoiKy = (slDauKy == 1 || slTangKy == 1) && pctBeforeTo < 100m ? 1 : 0;
            decimal gtCuoiKy = Math.Max(0m, gtDauKy + gtTangKy - gtGiamKy);

            if (slDauKy == 0 && slTangKy == 0 && slGiamKy == 0 && slCuoiKy == 0) continue;

            rows.Add(new Rpt_NXT_QuyenDoiNo_ChiTietDto
            {
                CARID = car.CarId,
                VIN = car.VIN,
                SLDAUKY = slDauKy,
                GIATRIDAUKY = gtDauKy,
                SLTANGKY = slTangKy,
                GIATRITANGKY = gtTangKy,
                SLGIAMKY = slGiamKy,
                GIATRIGIAMKY = gtGiamKy,
                SLCUOIKY = slCuoiKy,
                GIATRICUOIKY = gtCuoiKy,
                ENGINENO = vin?.EngineNo,
                CQNO = vin?.CQNo,
                CONO = vin?.CONo,
                TRANSPORTMINUTESNO = gd.TransportMinutesNo,
                DEALERCODE = car.DealerCode,
                DEALERNAME = car.DealerCode,
                GUARANTEENO = gd.GuaranteeNo,
                BANKCODE = gd.Guarantee!.BankCode,
                BANKCODEMONITOR = gd.Guarantee.BankCodeMonitor,
                DATEOPEN = gd.Guarantee.DateOpen,
                DATEEXPIRED = gd.DateExpired,
                DATESTART = gd.DateStart,
                DATEEND = gd.DateEnd,
                UNITPRICEACTUAL = unitPrice,
                GUARANTEEPERCENT = gd.GuaranteePercent,
                GUARANTEEVALUE = gd.GuaranteeValue,
                DRLISTCODE = doc.DRListCode,
                TYPECRR = doc.DocReqList!.TypeCRR
            });
        }
        return rows.OrderBy(r => r.BANKCODEMONITOR).ThenBy(r => r.CARID).ToList();
    }

    private async Task<List<Rpt_NXT_QuyenDoiNoDto>> QuerySummaryAsync(RptNXTQuyenDoiNoSearchFilter f)
    {
        var details = await QueryDetailAsync(f);
        return details.GroupBy(d => d.BANKCODEMONITOR ?? "")
            .OrderBy(g => g.Key)
            .Select(g => new Rpt_NXT_QuyenDoiNoDto
            {
                BankCodeMonitor = g.Key,
                SLDauKy = g.Sum(x => x.SLDAUKY),
                GiaTriDauKy = g.Sum(x => x.GIATRIDAUKY),
                SLTangKy = g.Sum(x => x.SLTANGKY),
                GiaTriTangKy = g.Sum(x => x.GIATRITANGKY),
                SLGiamKy = g.Sum(x => x.SLGIAMKY),
                GiaTriGiamKy = g.Sum(x => x.GIATRIGIAMKY),
                SLCuoiKy = g.Sum(x => x.SLCUOIKY),
                GiaTriCuoiKy = g.Sum(x => x.GIATRICUOIKY)
            }).ToList();
    }

    public async Task<PagedResult<Rpt_NXT_QuyenDoiNoDto>> SearchAsync(RptNXTQuyenDoiNoSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QuerySummaryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_NXT_QuyenDoiNo_ChiTietDto>> SearchDetailAsync(RptNXTQuyenDoiNoSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryDetailAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptNXTQuyenDoiNoSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QuerySummaryAsync(filter),
            ("BankCodeMonitor", r => r.BankCodeMonitor),
            ("SLDauKy", r => r.SLDauKy), ("GiaTriDauKy", r => r.GiaTriDauKy),
            ("SLTangKy", r => r.SLTangKy), ("GiaTriTangKy", r => r.GiaTriTangKy),
            ("SLGiamKy", r => r.SLGiamKy), ("GiaTriGiamKy", r => r.GiaTriGiamKy),
            ("SLCuoiKy", r => r.SLCuoiKy), ("GiaTriCuoiKy", r => r.GiaTriCuoiKy));

    public async Task<byte[]> ExportDetailCsvAsync(RptNXTQuyenDoiNoSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryDetailAsync(filter),
            ("CARID", r => r.CARID), ("VIN", r => r.VIN), ("BANKCODEMONITOR", r => r.BANKCODEMONITOR),
            ("SLDAUKY", r => r.SLDAUKY), ("GIATRIDAUKY", r => r.GIATRIDAUKY),
            ("SLTANGKY", r => r.SLTANGKY), ("GIATRITANGKY", r => r.GIATRITANGKY),
            ("SLGIAMKY", r => r.SLGIAMKY), ("GIATRIGIAMKY", r => r.GIATRIGIAMKY),
            ("SLCUOIKY", r => r.SLCUOIKY), ("GIATRICUOIKY", r => r.GIATRICUOIKY),
            ("GUARANTEENO", r => r.GUARANTEENO), ("DEALERCODE", r => r.DEALERCODE), ("DRLISTCODE", r => r.DRLISTCODE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 33 & 34. RptPayment01 & RptPayment01TCKT — Data thanh toán chậm (TTCK/TCKT)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPayment01Service
{
    Task<PagedResult<RptPayment_01Dto>> SearchAsync(RptPayment01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPayment01SearchFilter filter);
}

public interface IRptPayment01TCKTService
{
    Task<PagedResult<RptPayment_01Dto>> SearchAsync(RptPayment01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPayment01SearchFilter filter);
}

internal static class RptPayment01Shared
{
    public static async Task<List<RptPayment_01Dto>> QueryAsync(AppDbContext db, RptPayment01SearchFilter f, bool isTckt)
    {
        var err = isTckt ? TurboBWave3Errors.RptPayment_01_TCKT_Mst : TurboBWave3Errors.RptPayment_01_Mst;
        TurboBWave3ReportHelper.ValidateDateRange(f.DateOpenFrom, f.DateOpenTo, err, "ngày phát hành bảo lãnh");
        TurboBWave3ReportHelper.ValidateDateRange(f.OSODAppDateFrom, f.OSODAppDateTo, err, "ngày xác nhận đơn hàng");
        TurboBWave3ReportHelper.ValidateDateRange(f.DealDateFrom, f.DealDateTo, err, "ngày giao xe bán lẻ");
        TurboBWave3ReportHelper.ValidateDateRange(f.PMGDateEndFrom, f.PMGDateEndTo, err, "ngày kết thúc bảo lãnh");
        TurboBWave3ReportHelper.ValidateDateRange(f.PMGDCancelDTimeFrom, f.PMGDCancelDTimeTo, err, "ngày hủy chi tiết bảo lãnh");

        var flagHtc = f.FlagisHTC?.Trim().ToUpperInvariant() switch
        {
            "HTC" => "1",
            "HTV" => "2",
            _ => f.FlagisHTC?.Trim()
        };

        var q = db.CarCars.AsNoTracking().Where(c => c.FlagActive == CarVinConst.Flag.Active);
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.VIN);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SoCode))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.SoCode);
            q = q.Where(c => c.SOCode != null && EF.Functions.Like(c.SOCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(c => c.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.CPTCStatus))
        {
            var cs = f.CPTCStatus.Trim();
            q = q.Where(c => c.CPTCStatus == cs);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagEarlyCancel))
        {
            var fec = f.FlagEarlyCancel.Trim();
            q = q.Where(c => c.FlagEarlyCancel == fec);
        }
        if (!string.IsNullOrWhiteSpace(flagHtc))
        {
            q = q.Where(c => c.FlagisHTC == flagHtc);
        }
        if (f.OSODAppDateFrom.HasValue)
        {
            var df = f.OSODAppDateFrom.Value.Date;
            q = q.Where(c => c.ApprovedDate != null && c.ApprovedDate >= df);
        }
        if (f.OSODAppDateTo.HasValue)
        {
            var dt = f.OSODAppDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.ApprovedDate != null && c.ApprovedDate <= dt);
        }

        var cars = await q.OrderBy(c => c.CarId).AsNoTracking().ToListAsync();
        if (cars.Count == 0) return [];

        var carIds = cars.Select(c => c.CarId).ToHashSet();
        var vinKeys = cars.Where(c => !string.IsNullOrEmpty(c.VIN)).Select(c => c.VIN!).Distinct().ToList();
        var vinMap = vinKeys.Count == 0 ? [] : await db.CarVins.AsNoTracking().Where(v => vinKeys.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN);
        var soCodes = cars.Where(c => !string.IsNullOrEmpty(c.SOCode)).Select(c => c.SOCode!).Distinct().ToList();
        var sos = soCodes.Count == 0 ? [] : await db.OrdSalesOrderRoots.AsNoTracking().Where(s => soCodes.Contains(s.SORCode)).ToDictionaryAsync(s => s.SORCode);

        var grtDtls = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(g => g.Guarantee)
            .Where(g => g.Guarantee != null && carIds.Contains(g.CarId))
            .ToListAsync();
        var activeGrtByCar = grtDtls
            .Where(g => g.GuaranteeDetailStatus is "A" or "F" && g.Guarantee!.GuaranteeStatus is "A" or "F")
            .GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First());

        HashSet<string>? tcktAllowedCars = null;
        if (isTckt && (f.PMGDCancelDTimeFrom.HasValue || f.PMGDCancelDTimeTo.HasValue))
        {
            var cancelGrtNo = grtDtls
                .Where(g => g.Guarantee!.GuaranteeStatus == "A" && g.GuaranteeDetailStatus is "C" or "R"
                    && (!f.PMGDCancelDTimeFrom.HasValue || (g.CancelDTime != null && g.CancelDTime >= f.PMGDCancelDTimeFrom.Value.Date))
                    && (!f.PMGDCancelDTimeTo.HasValue || (g.CancelDTime != null && g.CancelDTime <= f.PMGDCancelDTimeTo.Value.Date.AddDays(1).AddTicks(-1))))
                .Select(g => g.GuaranteeNo).ToHashSet();
            tcktAllowedCars = grtDtls
                .Where(g => cancelGrtNo.Contains(g.GuaranteeNo) && g.GuaranteeDetailStatus == "A")
                .Select(g => g.CarId).ToHashSet();
        }

        var pmts = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => p.Payment != null && p.Payment.PaymentStatus == CarCarConst.Stage.Finished && carIds.Contains(p.CarId))
            .ToListAsync();
        var pmtByCar = pmts.GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.OrderBy(x => x.Payment!.PaymentEndDate ?? x.Payment!.CreatedDate).ToList());

        var cdos = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null && d.ConfirmStatus != "R" && d.ConfirmStatus != "C" && carIds.Contains(d.CarId))
            .ToListAsync();
        var cdoByCar = cdos.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First());

        var deals = await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null && carIds.Contains(d.CarId))
            .ToListAsync();
        var dealByCar = deals.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.First());

        var rows = new List<RptPayment_01Dto>();
        foreach (var c in cars)
        {
            if (isTckt && tcktAllowedCars != null && !tcktAllowedCars.Contains(c.CarId)) continue;

            activeGrtByCar.TryGetValue(c.CarId, out var gd);
            OrdSalesOrderRoot? so = !string.IsNullOrEmpty(c.SOCode) && sos.TryGetValue(c.SOCode, out var s) ? s : null;
            dealByCar.TryGetValue(c.CarId, out var dealDtl);
            cdoByCar.TryGetValue(c.CarId, out var cdo);

            if (!string.IsNullOrWhiteSpace(f.GrtNo) && (gd?.Guarantee?.BankGuaranteeNo ?? "").IndexOf(f.GrtNo.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
                continue;
            if (!string.IsNullOrWhiteSpace(f.Status) && !string.Equals(c.FlagPmtDelayDone, f.Status.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;
            if (f.DateOpenFrom.HasValue && (gd?.Guarantee == null || gd.Guarantee.DateOpen.Date < f.DateOpenFrom.Value.Date))
                continue;
            if (f.DateOpenTo.HasValue && (gd?.Guarantee == null || gd.Guarantee.DateOpen.Date > f.DateOpenTo.Value.Date))
                continue;
            if (f.PMGDateEndFrom.HasValue && (gd?.DateEnd == null || gd.DateEnd.Value.Date < f.PMGDateEndFrom.Value.Date))
                continue;
            if (f.PMGDateEndTo.HasValue && (gd?.DateEnd == null || gd.DateEnd.Value.Date > f.PMGDateEndTo.Value.Date))
                continue;
            if (f.DealDateFrom.HasValue && (dealDtl?.DeliveryDate == null || dealDtl.DeliveryDate.Value.Date < f.DealDateFrom.Value.Date))
                continue;
            if (f.DealDateTo.HasValue && (dealDtl?.DeliveryDate == null || dealDtl.DeliveryDate.Value.Date > f.DealDateTo.Value.Date))
                continue;
            if (!string.IsNullOrWhiteSpace(f.ZoneCode) && !string.Equals(so?.AreaCode, f.ZoneCode.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            var carPmts = pmtByCar.GetValueOrDefault(c.CarId, []);
            var deposits = carPmts.Where(p => string.IsNullOrEmpty(p.GuaranteeNo)).ToList();
            var grtPmts = carPmts.Where(p => !string.IsNullOrEmpty(p.GuaranteeNo)).ToList();

            var totalPaid = carPmts.Sum(p => p.Amount);
            var grtPaid = grtPmts.Sum(p => p.Amount);
            var depositPaid = deposits.Sum(p => p.Amount);
            var grtVal = gd?.GuaranteeValue ?? 0m;
            var unitPrice = c.UnitPriceActual;

            DateTime? cocCompleted = (depositPaid + grtVal) >= unitPrice && unitPrice > 0 ? deposits.LastOrDefault()?.Payment?.PaymentEndDate : null;
            DateTime? totalCompleted = totalPaid >= unitPrice && unitPrice > 0 ? carPmts.LastOrDefault()?.Payment?.PaymentEndDate : null;
            DateTime? cmpMinDate = null;
            decimal cmpMinAccum = 0m;
            DateTime? cmp60Date = null;
            decimal accum = 0m;
            var minRatio = isTckt ? 0.15m : (string.Equals(c.AssemblyStatus, "CKD", StringComparison.OrdinalIgnoreCase) ? 0.15m : 0.30m);
            foreach (var p in carPmts)
            {
                accum += p.Amount;
                if (cmpMinDate == null && unitPrice > 0 && accum >= minRatio * unitPrice)
                {
                    cmpMinDate = p.Payment?.PaymentEndDate;
                    cmpMinAccum = accum;
                }
                if (cmp60Date == null && unitPrice > 0 && accum >= 0.60m * unitPrice)
                    cmp60Date = p.Payment?.PaymentEndDate;
            }

            var d1 = deposits.ElementAtOrDefault(0);
            var d2 = deposits.ElementAtOrDefault(1);
            var d3 = deposits.ElementAtOrDefault(2);
            var g1 = grtPmts.ElementAtOrDefault(0);
            var g2 = grtPmts.ElementAtOrDefault(1);
            var g3 = grtPmts.ElementAtOrDefault(2);
            CarVin? vin = !string.IsNullOrEmpty(c.VIN) && vinMap.TryGetValue(c.VIN, out var vObj) ? vObj : null;
            var dutyDate = (depositPaid + grtVal) >= unitPrice && unitPrice > 0
                ? (gd?.Guarantee?.DateOpen, cocCompleted) switch
                {
                    (DateTime openDt, DateTime cocDt) => openDt >= cocDt ? openDt : cocDt,
                    (DateTime openDt, null) => openDt,
                    (null, DateTime cocDt) => cocDt,
                    _ => (DateTime?)null
                }
                : null;
            int DiscountDays(PmtPaymentDetail? pd)
                => gd?.DateEnd != null && pd?.Payment?.PaymentEndDate != null
                    ? (gd.DateEnd.Value.Date - pd.Payment.PaymentEndDate.Value.Date).Days
                    : 0;

            rows.Add(new RptPayment_01Dto
            {
                CARID = c.CarId,
                OSO_APPROVEDDATE2 = so?.ApprDTime ?? c.ApprovedDate,
                CARCANCELDATE = c.CarCancelDate,
                PMG_BANKCODE = gd?.Guarantee?.BankCode,
                DUTYCOMPLETEDDATE = dutyDate,
                DEALERCODE = c.DealerCode,
                DLRCTRNO = c.DlrCtrNo,
                FLAGDEALERCONTRACTDMS40 = c.FlagDealerContractDMS40,
                OSOD_DEPOSITDUTYENDDATE = c.DepositDutyEndDate,
                PMG_BANKGUARANTEENO = gd?.Guarantee?.BankGuaranteeNo,
                PMG_DATEOPEN = gd?.Guarantee?.DateOpen,
                PMGD_GUARANTEEVALUE = grtVal,
                DEBTPOLICY_PAYMENTENDDATE = c.DateEnd ?? gd?.DateExpired,
                PMGD_DATESTART = gd?.DateStart,
                TOTALCOMPLETEDDATE = totalCompleted ?? c.TotalCompletedDate,
                PM1_PAYMENTENDDATE = g1?.Payment?.PaymentEndDate,
                PM2_PAYMENTENDDATE = g2?.Payment?.PaymentEndDate,
                PM3_PAYMENTENDDATE = g3?.Payment?.PaymentEndDate,
                PMGD_GUARANTEEPERCENT = gd?.GuaranteePercent ?? 0m,
                SOCODE = c.SOCode,
                PMG_TERMACTUAL = c.TermActual ?? gd?.NumberOfDaysDeferredPayment ?? 0,
                PM1_DISCOUNTDAYS = DiscountDays(g1),
                PM2_DISCOUNTDAYS = DiscountDays(g2),
                PM3_DISCOUNTDAYS = DiscountDays(g3),
                PM1_PMTDTLAMOUNT = g1?.Amount ?? 0m,
                PM2_PMTDTLAMOUNT = g2?.Amount ?? 0m,
                PM3_PMTDTLAMOUNT = g3?.Amount ?? 0m,
                GUARANTEEDISCOUNT = gd?.PMPDDiscount_Sum ?? 0m,
                SPECCODE = c.SpecCode,
                SPECDESCRIPTION = c.SpecDescription,
                GUARANTEECOMPLETEDAMOUNT = grtPaid,
                TOTALCOMPLETEDAMOUNT = totalPaid,
                UNITPRICEACTUAL = unitPrice,
                VIN = c.VIN,
                PMGD_DATEEXPIRED = gd?.DateExpired,
                COCONLY_COMPLETEDDATE = cocCompleted,
                PMG_APPROVEDDATE = gd?.Guarantee?.ApprovedDate,
                CMP1_AMOUNTACCUM_CBU30_CKD15 = cmpMinAccum,
                CMP1_PAYMENTENDDATE_CBU30_CKD15 = cmpMinDate,
                PMGD_DATEEND = gd?.DateEnd,
                CPTCSTATUS = c.CPTCStatus,
                OSO_FLAGPMTDELAYDONE = c.FlagPmtDelayDone,
                OSOD_GRTENDDATE = c.GrtEndDate,
                CMP1_60_PAYMENTENDDATE = cmp60Date,
                CDOAPPROVEDDATE2 = cdo?.DeliveryOrder?.ApprovedDate2,
                CDODDELIVERYENDDATE = cdo?.DeliveryEndDate,
                CDODDELIVERYOUTDATE = cdo?.DeliveryOutDate,
                MYCOLORCODE = vin?.ColorCode ?? c.ColorCode,
                MYMODELCODE = vin?.ModelCode ?? c.ModelCode,
                MYSPECCODE = vin?.SpecCode ?? c.SpecCode,
                OSOD_APPROVEDDATE = c.ApprovedDate,
                MD_DEALERNAME = so?.DealerName ?? c.DealerCode,
                DISCOUNTVALUE = gd?.PMPDDiscount_Sum ?? 0m,
                FLAGEARLYCANCEL = c.FlagEarlyCancel,
                PM1_CREATEDDATE = d1?.Payment?.CreatedDate,
                PM2_CREATEDDATE = d2?.Payment?.CreatedDate,
                PM3_CREATEDDATE = d3?.Payment?.CreatedDate,
                PM1_TOTALAMOUNT = d1?.Amount ?? 0m,
                PM2_TOTALAMOUNT = d2?.Amount ?? 0m,
                PM3_TOTALAMOUNT = d3?.Amount ?? 0m,
                ZoneCode = so?.AreaCode,
                ZoneName = so?.AreaName
            });
        }
        return rows;
    }

    public static byte[] Export(List<RptPayment_01Dto> rows)
        => TurboBWave3ReportHelper.BuildCsv(rows,
            ("CARID", r => r.CARID), ("VIN", r => r.VIN), ("DEALERCODE", r => r.DEALERCODE), ("MD_DEALERNAME", r => r.MD_DEALERNAME),
            ("SOCODE", r => r.SOCODE), ("MYMODELCODE", r => r.MYMODELCODE), ("SPECCODE", r => r.SPECCODE),
            ("UNITPRICEACTUAL", r => r.UNITPRICEACTUAL), ("PMG_BANKGUARANTEENO", r => r.PMG_BANKGUARANTEENO),
            ("PMGD_GUARANTEEVALUE", r => r.PMGD_GUARANTEEVALUE), ("GUARANTEECOMPLETEDAMOUNT", r => r.GUARANTEECOMPLETEDAMOUNT),
            ("TOTALCOMPLETEDAMOUNT", r => r.TOTALCOMPLETEDAMOUNT), ("TOTALCOMPLETEDDATE", r => r.TOTALCOMPLETEDDATE),
            ("CPTCSTATUS", r => r.CPTCSTATUS), ("OSO_FLAGPMTDELAYDONE", r => r.OSO_FLAGPMTDELAYDONE));
}

public class RptPayment01Service(AppDbContext db) : IRptPayment01Service
{
    public async Task<PagedResult<RptPayment_01Dto>> SearchAsync(RptPayment01SearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await RptPayment01Shared.QueryAsync(db, filter, false), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPayment01SearchFilter filter)
        => RptPayment01Shared.Export(await RptPayment01Shared.QueryAsync(db, filter, false));
}

public class RptPayment01TCKTService(AppDbContext db) : IRptPayment01TCKTService
{
    public async Task<PagedResult<RptPayment_01Dto>> SearchAsync(RptPayment01SearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await RptPayment01Shared.QueryAsync(db, filter, true), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPayment01SearchFilter filter)
        => RptPayment01Shared.Export(await RptPayment01Shared.QueryAsync(db, filter, true));
}

// ═══════════════════════════════════════════════════════════════════════════
// 35. RptPenaltyPmtDelay — Báo cáo tính phạt thanh toán chậm theo đơn hàng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPenaltyPmtDelayService
{
    Task<PagedResult<Rpt_Ord_SalesOrder_CalcPmtDelayPenaltyDto>> SearchAsync(RptPenaltyPmtDelaySearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPenaltyPmtDelaySearchFilter filter);
}

public class RptPenaltyPmtDelayService(AppDbContext db) : IRptPenaltyPmtDelayService
{
    private async Task<List<Rpt_Ord_SalesOrder_CalcPmtDelayPenaltyDto>> QueryAsync(RptPenaltyPmtDelaySearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.ApprovedDate2From, f.ApprovedDate2To, TurboBWave3Errors.Rpt_PenaltyPmtDelay_Get, "ngày duyệt đơn hàng");
        var cappedTo = f.ApprovedDate2To.HasValue && f.ApprovedDate2To.Value.Date > DateTime.Today ? DateTime.Today : f.ApprovedDate2To?.Date;

        var soQ = db.OrdSalesOrderRoots.AsNoTracking()
            .Include(s => s.Details)
            .Where(s => !EF.Functions.Like(s.SORCode, "%TCG%", "\\"));
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var so = f.SOCode.Trim();
            soQ = soQ.Where(s => s.SORCode == so);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            soQ = soQ.Where(s => s.DealerCode == dc);
        }
        if (f.ApprovedDate2From.HasValue)
        {
            var df = f.ApprovedDate2From.Value.Date;
            soQ = soQ.Where(s => (s.ApprDTime ?? s.LUDTime) >= df);
        }
        if (cappedTo.HasValue)
        {
            var dt = cappedTo.Value.AddDays(1).AddTicks(-1);
            soQ = soQ.Where(s => (s.ApprDTime ?? s.LUDTime) <= dt);
        }

        var orders = await soQ.OrderBy(s => s.SORCode).AsNoTracking().ToListAsync();
        if (orders.Count == 0) return [];

        var soCodes = orders.Select(o => o.SORCode).ToHashSet();
        var carsQ = db.CarCars.AsNoTracking().Where(c => c.SOCode != null && soCodes.Contains(c.SOCode));
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var fh = f.FlagisHTC.Trim().ToUpperInvariant() switch
            {
                "HTC" => "1",
                "HTV" => "2",
                _ => f.FlagisHTC.Trim()
            };
            carsQ = carsQ.Where(c => c.FlagisHTC == fh);
        }
        if (!string.IsNullOrWhiteSpace(f.TTCStatus))
        {
            var ttc = f.TTCStatus.Trim();
            carsQ = carsQ.Where(c => c.FlagPmtDelayDone == ttc);
        }
        var cars = await carsQ.AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToHashSet();

        var pmts = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => p.Payment != null && p.Payment.PaymentStatus == CarCarConst.Stage.Finished && carIds.Contains(p.CarId))
            .ToListAsync();
        var pmtByCar = pmts.GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.OrderBy(x => x.Payment!.PaymentEndDate ?? x.Payment!.CreatedDate).ToList());

        var grts = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(g => g.Guarantee)
            .Where(g => g.Guarantee != null && (g.GuaranteeDetailStatus == "A" || g.GuaranteeDetailStatus == "F") && carIds.Contains(g.CarId))
            .ToListAsync();
        var grtByCar = grts.GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.First());

        var cdos = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null && d.ConfirmStatus != "R" && d.ConfirmStatus != "C" && carIds.Contains(d.CarId))
            .ToListAsync();
        var cdoByCar = cdos.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.First());

        const decimal penaltyPercent = 18m; // 18%/năm chuẩn chính sách phạt chậm TT (/360 ngày)
        var result = new List<Rpt_Ord_SalesOrder_CalcPmtDelayPenaltyDto>();

        foreach (var so in orders)
        {
            var totalApprovedQty = so.Details.Sum(d => d.Approved2QuantityTotal > 0 ? d.Approved2QuantityTotal : d.RequestedQuantity);
            var soCars = cars.Where(c => c.SOCode == so.SORCode && (c.PaymentStatus == "F" || c.CarCancelDate != null)).ToList();
            if (f.PaymentEndDateTo.HasValue)
            {
                var pmtTo = f.PaymentEndDateTo.Value.Date.AddDays(1).AddTicks(-1);
                soCars = soCars.Where(c =>
                {
                    if (c.CarCancelDate != null) return true;
                    var maxEnd = pmtByCar.GetValueOrDefault(c.CarId, []).Max(p => p.Payment?.PaymentEndDate);
                    return maxEnd.HasValue && maxEnd.Value <= pmtTo;
                }).ToList();
            }
            if (soCars.Count == 0 || (totalApprovedQty > 0 && soCars.Count != totalApprovedQty)) continue;

            int maxCoc = 0, maxOpenGrm = 0, maxPmtGrm = 0, max60 = 0, max40 = 0, max100 = 0;
            foreach (var c in soCars)
            {
                var cPmts = pmtByCar.GetValueOrDefault(c.CarId, []);
                grtByCar.TryGetValue(c.CarId, out var gd);
                cdoByCar.TryGetValue(c.CarId, out var cdo);

                var dateOpen = gd?.Guarantee?.DateOpen;
                var totalUnit = c.UnitPriceActual;
                var minRatio = string.Equals(c.AssemblyStatus, "CKD", StringComparison.OrdinalIgnoreCase) ? 0.15m : 0.30m;

                DateTime? minPmtDate = null, pmt60Date = null, pmt100Date = null;
                decimal acc = 0m, accDep = 0m;
                foreach (var p in cPmts)
                {
                    acc += p.Amount;
                    if (string.IsNullOrEmpty(p.GuaranteeNo))
                    {
                        accDep += p.Amount;
                        if (minPmtDate == null && totalUnit > 0 && accDep >= minRatio * totalUnit) minPmtDate = p.Payment?.PaymentEndDate;
                    }
                    if (pmt60Date == null && totalUnit > 0 && acc >= 0.60m * totalUnit) pmt60Date = p.Payment?.PaymentEndDate;
                    if (pmt100Date == null && totalUnit > 0 && acc >= totalUnit) pmt100Date = p.Payment?.PaymentEndDate;
                }

                if (dateOpen.HasValue)
                {
                    if (c.DepositDutyEndDate.HasValue && (minPmtDate ?? c.CarCancelDate).HasValue)
                        maxCoc = Math.Max(maxCoc, Math.Max(0, ((minPmtDate ?? c.CarCancelDate)!.Value.Date - c.DepositDutyEndDate.Value.Date).Days));
                    if (c.GrtEndDate.HasValue)
                        maxOpenGrm = Math.Max(maxOpenGrm, Math.Max(0, (dateOpen.Value.Date - c.GrtEndDate.Value.Date).Days));
                    if (gd?.DateEnd != null && (pmt100Date ?? c.CarCancelDate).HasValue)
                        maxPmtGrm = Math.Max(maxPmtGrm, Math.Max(0, ((pmt100Date ?? c.CarCancelDate)!.Value.Date - gd.DateEnd.Value.Date).Days));
                }
                else
                {
                    if (c.DepositDutyEndDate.HasValue && (pmt60Date ?? c.CarCancelDate).HasValue)
                        max60 = Math.Max(max60, Math.Max(0, ((pmt60Date ?? c.CarCancelDate)!.Value.Date - c.DepositDutyEndDate.Value.Date).Days));
                    if (cdo?.DeliveryOrder?.ApprovedDate2 != null && (pmt60Date ?? c.CarCancelDate).HasValue)
                        max40 = Math.Max(max40, Math.Max(0, ((pmt60Date ?? c.CarCancelDate)!.Value.Date - cdo.DeliveryOrder.ApprovedDate2.Value.Date).Days - 15));
                    if (c.GrtEndDate.HasValue && (pmt100Date ?? c.CarCancelDate).HasValue)
                        max100 = Math.Max(max100, Math.Max(0, ((pmt100Date ?? c.CarCancelDate)!.Value.Date - c.GrtEndDate.Value.Date).Days));
                }
            }

            var totalPrice = soCars.Sum(x => x.UnitPriceActual);
            var totalDelay = maxCoc + maxOpenGrm + maxPmtGrm + max100;
            var amountPenalty = Math.Round(totalDelay * ((penaltyPercent / 100m) / 360m) * totalPrice, 2);

            result.Add(new Rpt_Ord_SalesOrder_CalcPmtDelayPenaltyDto
            {
                DEALERCODE = so.DealerCode,
                DEALERNAME = so.DealerName ?? so.DealerCode,
                SOCODE = so.SORCode,
                OSO_APPROVEDDATE2 = so.ApprDTime,
                TOTALAPPROVEDQUANTITY = totalApprovedQty,
                TOTALUNITPRICEACTUAL = totalPrice,
                MAX_QTYDATEDELAYPMTCOC = maxCoc,
                MAX_QTYDATEDELAYOPENGRM = maxOpenGrm,
                MAX_QTYDATEDELAYPMTGRM = maxPmtGrm,
                MAX_QTYDATEDELAY60PMT = max60,
                MAX_QTYDATEDELAY100PMT = max100,
                MAX_QTYDELAY40PMTREMAIN = max40,
                TOTALDATEPENALTY = totalDelay,
                MDC_PENALTYPERCENT = penaltyPercent,
                AMOUNTPENALTYTTC = amountPenalty,
                PENALIZEACTUAL = amountPenalty
            });
        }
        return result;
    }

    public async Task<PagedResult<Rpt_Ord_SalesOrder_CalcPmtDelayPenaltyDto>> SearchAsync(RptPenaltyPmtDelaySearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPenaltyPmtDelaySearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DEALERCODE", r => r.DEALERCODE), ("DEALERNAME", r => r.DEALERNAME), ("SOCODE", r => r.SOCODE),
            ("TOTALAPPROVEDQUANTITY", r => r.TOTALAPPROVEDQUANTITY), ("TOTALUNITPRICEACTUAL", r => r.TOTALUNITPRICEACTUAL),
            ("MAX_QTYDATEDELAYPMTCOC", r => r.MAX_QTYDATEDELAYPMTCOC), ("MAX_QTYDATEDELAYOPENGRM", r => r.MAX_QTYDATEDELAYOPENGRM),
            ("MAX_QTYDATEDELAYPMTGRM", r => r.MAX_QTYDATEDELAYPMTGRM), ("MAX_QTYDATEDELAY60PMT", r => r.MAX_QTYDATEDELAY60PMT),
            ("MAX_QTYDATEDELAY100PMT", r => r.MAX_QTYDATEDELAY100PMT), ("TOTALDATEPENALTY", r => r.TOTALDATEPENALTY),
            ("AMOUNTPENALTYTTC", r => r.AMOUNTPENALTYTTC), ("PENALIZEACTUAL", r => r.PENALIZEACTUAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 36. RptPivotDlrCtmVisit — Báo cáo pivot thống kê khách thăm showroom
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotDlrCtmVisitService
{
    Task<PagedResult<RptPivot_DlrCtmVisitDto>> SearchAsync(RptPivotDlrCtmVisitSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotDlrCtmVisitSearchFilter filter);
}

public class RptPivotDlrCtmVisitService(AppDbContext db) : IRptPivotDlrCtmVisitService
{
    private async Task<List<RptPivot_DlrCtmVisitDto>> QueryAsync(RptPivotDlrCtmVisitSearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.VisitDateFrom, f.VisitDateTo, TurboBWave3Errors.RptPivot_DlrCtmVisit_InvalidInput, "ngày thăm showroom");

        var custQ = db.DlsDealerCustomers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            custQ = custQ.Where(c => c.DealerCode == dc);
        }
        if (f.VisitDateFrom.HasValue)
        {
            var df = f.VisitDateFrom.Value.Date;
            custQ = custQ.Where(c => c.CreatedDate >= df);
        }
        if (f.VisitDateTo.HasValue)
        {
            var dt = f.VisitDateTo.Value.Date.AddDays(1).AddTicks(-1);
            custQ = custQ.Where(c => c.CreatedDate <= dt);
        }

        var custs = await custQ.OrderByDescending(c => c.CreatedDate).AsNoTracking().ToListAsync();
        if (custs.Count == 0) return [];

        var codes = custs.Select(c => c.CustomerCode).ToHashSet();
        var testDrives = await db.DlrDriveTests.AsNoTracking()
            .Where(t => t.FlagActive == "1" && codes.Contains(t.CustomerCode))
            .ToListAsync();
        var tdByCust = testDrives.GroupBy(t => t.CustomerCode).ToDictionary(g => g.Key, g => g.First());

        var rows = new List<RptPivot_DlrCtmVisitDto>();
        foreach (var c in custs)
        {
            tdByCust.TryGetValue(c.CustomerCode, out var td);
            var modelCode = td?.ModelCode ?? "";
            if (!string.IsNullOrWhiteSpace(f.ModelCode) && !string.Equals(modelCode, f.ModelCode.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;
            var genderName = c.Gender switch { "M" or "0" => "Nam", "F" or "1" => "Nữ", _ => "Khác" };
            rows.Add(new RptPivot_DlrCtmVisitDto
            {
                CTMVISITCODE = $"VISIT-{c.CustomerCode}",
                DEALERCODE = c.DealerCode,
                MODELCODE = modelCode,
                GENDER = c.Gender,
                RANGEAGECODE = c.RangeAgeCode,
                FLAGACTIVE = "1",
                CREATEDDATE = c.CreatedDate,
                VISITDTIME = td?.DriveDTime ?? c.CreatedDate,
                LOGLUDATETIME = c.CreatedDate,
                DEALERNAME = c.DealerName ?? c.DealerCode,
                MODELNAME = td?.ModelName ?? modelCode,
                RANGEAGENAME = c.RangeAgeCode,
                TOTAL = 1m,
                GENDERNAME = genderName
            });
        }
        return rows;
    }

    public async Task<PagedResult<RptPivot_DlrCtmVisitDto>> SearchAsync(RptPivotDlrCtmVisitSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotDlrCtmVisitSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("CTMVISITCODE", r => r.CTMVISITCODE), ("DEALERCODE", r => r.DEALERCODE), ("DEALERNAME", r => r.DEALERNAME),
            ("MODELCODE", r => r.MODELCODE), ("MODELNAME", r => r.MODELNAME), ("GENDERNAME", r => r.GENDERNAME),
            ("RANGEAGECODE", r => r.RANGEAGECODE), ("VISITDTIME", r => r.VISITDTIME), ("TOTAL", r => r.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 37. RptPivotDlrTestDriver — Báo cáo pivot thống kê khách lái thử xe
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotDlrTestDriverService
{
    Task<PagedResult<RptPivot_Dlr_TestDriverDto>> SearchAsync(RptPivotDlrTestDriverSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotDlrTestDriverSearchFilter filter);
}

public class RptPivotDlrTestDriverService(AppDbContext db) : IRptPivotDlrTestDriverService
{
    private async Task<List<RptPivot_Dlr_TestDriverDto>> QueryAsync(RptPivotDlrTestDriverSearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.DriverDateFrom, f.DriverDateTo, TurboBWave3Errors.RptPivot_Dlr_TestDriver_InvalidInput, "ngày lái thử xe");

        var q = db.DlrDriveTests.AsNoTracking().Where(d => d.FlagActive == CarVinConst.Flag.Active);
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(d => d.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.DriverTestStatus))
        {
            var st = f.DriverTestStatus.Trim();
            q = q.Where(d => d.DriverTestStatus == st);
        }
        if (f.DriverDateFrom.HasValue)
        {
            var df = f.DriverDateFrom.Value.Date;
            q = q.Where(d => d.DriveDTime >= df);
        }
        if (f.DriverDateTo.HasValue)
        {
            var dt = f.DriverDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.DriveDTime <= dt);
        }

        var list = await q.OrderByDescending(d => d.DriveDTime).AsNoTracking().ToListAsync();
        if (list.Count == 0) return [];

        var custCodes = list.Select(x => x.CustomerCode).Distinct().ToList();
        var custs = await db.DlsDealerCustomers.AsNoTracking()
            .Where(c => custCodes.Contains(c.CustomerCode))
            .ToDictionaryAsync(c => c.CustomerCode);

        return list.Select(d =>
        {
            custs.TryGetValue(d.CustomerCode, out var c);
            var genderName = d.Gender switch { "0" or "M" => "Nam", "1" or "F" => "Nữ", _ => "" };
            return new RptPivot_Dlr_TestDriverDto
            {
                DRIVETESTCODE = d.DriveTestCode,
                CUSTOMERCODE = d.CustomerCode,
                DEALERCODE = d.DealerCode,
                DRIVERLICENSENO = d.DriverLicenseNo,
                MODELCODE = d.ModelCode,
                GENDER = d.Gender,
                RANGEAGECODE = d.RangeAgeCode,
                FLAGACTIVE = d.FlagActive,
                CREATEDDATE = d.CreatedDate,
                CREATEDBY = d.CreatedBy,
                DRIVEDTIME = d.DriveDTime,
                APPROVEDDATE = d.ApprovedDate,
                APPROVEDBY = d.ApprovedBy,
                DRIVERTESTSTATUS = d.DriverTestStatus,
                LOGLUDATETIME = d.LogLUDateTime,
                LOGLUBY = d.LogLUBy,
                DRVTESTPLATENO = d.DrvTestPlateNo,
                DRIVERTESTTYPE = d.DriverTestType,
                DRIVERTESTGROUP = d.DriverTestGroup,
                DEALERNAME = d.DealerName ?? d.DealerCode,
                MODELNAME = d.ModelName ?? d.ModelCode,
                RANGEAGENAME = d.RangeAgeCode,
                DDCFULLNAME = c?.FullName ?? d.FullName,
                DDCFULLNAMEEN = c?.FullNameEN ?? d.FullNameEN,
                DDCADDRESS = c?.Address ?? d.Address,
                DDCPHONENO = c?.PhoneNo ?? d.PhoneNo,
                DDCTAXCODE = c?.TaxCode ?? d.TaxCode,
                DDCEMAIL = c?.Email ?? d.Email,
                DDCIDCARDNO = c?.IDCardNo ?? d.IDCardNo,
                DDCIDCARDTYPE = c?.IDCardType ?? d.IDCardType,
                TOTAL = 1m,
                GENDERNAME = genderName
            };
        }).ToList();
    }

    public async Task<PagedResult<RptPivot_Dlr_TestDriverDto>> SearchAsync(RptPivotDlrTestDriverSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotDlrTestDriverSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DRIVETESTCODE", r => r.DRIVETESTCODE), ("DEALERCODE", r => r.DEALERCODE), ("DEALERNAME", r => r.DEALERNAME),
            ("MODELCODE", r => r.MODELCODE), ("MODELNAME", r => r.MODELNAME), ("DDCFULLNAME", r => r.DDCFULLNAME),
            ("DDCPHONENO", r => r.DDCPHONENO), ("GENDERNAME", r => r.GENDERNAME), ("DRVTESTPLATENO", r => r.DRVTESTPLATENO),
            ("DRIVERTESTGROUP", r => r.DRIVERTESTGROUP), ("DRIVEDTIME", r => r.DRIVEDTIME), ("TOTAL", r => r.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 38 & 44 Shared Engine — Dự kiến bán lẻ (Rpt_PlanRetail & Rpt_PivotPlanRetail)
// ═══════════════════════════════════════════════════════════════════════════

internal static class RptPlanRetailShared
{
    public static async Task<(List<Rpt_PlanRetailDto> Masters, List<Rpt_PlanRetailDtlDto> Details, List<Rpt_PivotPlanRetailDto> Pivots)> ComputeAsync(
        AppDbContext db,
        string? dealerCode, string? areaCode, string? staff, string? planMonth,
        string? modelCode, string? specCode, string? prStatus, int? planTimes,
        DateTime? approveFrom, DateTime? approveTo, DateTime? createFrom, DateTime? createTo,
        string errorCode)
    {
        TurboBWave3ReportHelper.ValidateDateRange(approveFrom, approveTo, errorCode, "ngày duyệt dự kiến bán lẻ");
        TurboBWave3ReportHelper.ValidateDateRange(createFrom, createTo, errorCode, "ngày tạo dự kiến bán lẻ");
        var normMonth = TurboBWave3ReportHelper.NormalizeMonth(planMonth, errorCode);

        var bplsQ = db.BplBusinessPlans.AsNoTracking().Include(b => b.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(dealerCode))
        {
            var dc = dealerCode.Trim();
            bplsQ = bplsQ.Where(b => b.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(areaCode))
        {
            var ac = areaCode.Trim();
            bplsQ = bplsQ.Where(b => b.AreaNameDealer == ac);
        }
        if (!string.IsNullOrWhiteSpace(staff))
        {
            var pat = TurboBWave3ReportHelper.LikePat(staff);
            bplsQ = bplsQ.Where(b => b.HTCStaffInCharge != null && EF.Functions.Like(b.HTCStaffInCharge, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(prStatus))
        {
            var st = prStatus.Trim();
            bplsQ = bplsQ.Where(b => b.BusinessPlanStatus == st);
        }
        if (planTimes.HasValue)
            bplsQ = bplsQ.Where(b => (b.TimesPlan ?? 1) == planTimes.Value);
        if (approveFrom.HasValue)
            bplsQ = bplsQ.Where(b => b.Appr2DTime != null && b.Appr2DTime >= approveFrom.Value.Date);
        if (approveTo.HasValue)
            bplsQ = bplsQ.Where(b => b.Appr2DTime != null && b.Appr2DTime <= approveTo.Value.Date.AddDays(1).AddTicks(-1));
        if (createFrom.HasValue)
            bplsQ = bplsQ.Where(b => b.CreatedDTime >= createFrom.Value.Date);
        if (createTo.HasValue)
            bplsQ = bplsQ.Where(b => b.CreatedDTime <= createTo.Value.Date.AddDays(1).AddTicks(-1));

        var bpls = await bplsQ.OrderBy(b => b.DealerCode).ThenBy(b => b.YearPlan).AsNoTracking().ToListAsync();
        if (bpls.Count == 0) return ([], [], []);

        var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1").ToListAsync();
        var deals = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
            .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null).ToListAsync();
        var ctrs = await db.DlrContractDtls.AsNoTracking().Include(d => d.Header)
            .Where(d => d.Header != null && d.Header.DlrCtrStatus == DlrContractConst.Status.Approved).ToListAsync();

        var masters = new List<Rpt_PlanRetailDto>();
        var details = new List<Rpt_PlanRetailDtlDto>();
        var pivots = new List<Rpt_PivotPlanRetailDto>();
        long seq = 0;

        foreach (var b in bpls)
        {
            var targetMonth = !string.IsNullOrEmpty(normMonth)
                ? normMonth
                : $"{(string.IsNullOrWhiteSpace(b.YearPlan) ? DateTime.Today.Year.ToString() : b.YearPlan)}-{(DateTime.Today.Month):D2}";
            var mNum = int.TryParse(targetMonth.Split('-').ElementAtOrDefault(1), out var mn) ? mn : DateTime.Today.Month;
            var times = b.TimesPlan ?? 1;

            var matchedDtls = b.Details.Where(d =>
                string.IsNullOrWhiteSpace(modelCode) || d.ModelCode == modelCode.Trim()).ToList();
            if (matchedDtls.Count == 0) continue;

            var idx = seq++;
            masters.Add(new Rpt_PlanRetailDto
            {
                MyIdxSeq = idx,
                DealerCode = b.DealerCode,
                md_DealerName = b.DealerName ?? b.DealerCode,
                PlanMonth = targetMonth,
                PlanTimes = times,
                HTCStaffInCharge = b.HTCStaffInCharge,
                AreaCode = b.AreaNameDealer,
                Remark = b.BusinessPlanCode,
                PRStatus = b.BusinessPlanStatus,
                CreateDTime = b.CreatedDTime,
                CreateBy = b.CreatedBy,
                ApproveDTime = b.Appr2DTime ?? b.Appr1DTime,
                ApproveBy = b.Appr2By ?? b.Appr1By,
                UpdateDTime = b.LogLUDateTime,
                UpdateBy = b.LogLUBy
            });

            foreach (var d in matchedDtls)
            {
                var planQty = mNum switch
                {
                    1 => d.Rtl_QtyM1, 2 => d.Rtl_QtyM2, 3 => d.Rtl_QtyM3, 4 => d.Rtl_QtyM4,
                    5 => d.Rtl_QtyM5, 6 => d.Rtl_QtyM6, 7 => d.Rtl_QtyM7, 8 => d.Rtl_QtyM8,
                    9 => d.Rtl_QtyM9, 10 => d.Rtl_QtyM10, 11 => d.Rtl_QtyM11, _ => d.Rtl_QtyM12
                };
                var specFilter = string.IsNullOrWhiteSpace(specCode) ? null : specCode.Trim();
                var retailSoldCarIds = deals.Where(x => x.DeliveryStatus is "A" or "F" or DlsDealConst.DeliveryStatus.Finish).Select(x => x.CarId).ToHashSet();
                var inv = cars.Count(c => c.DealerCode == b.DealerCode && c.ModelCode == d.ModelCode && (specFilter == null || c.SpecCode == specFilter) && c.DeliveryStatus == "A" && !retailSoldCarIds.Contains(c.CarId));
                var dlv = cars.Count(c => c.DealerCode == b.DealerCode && c.ModelCode == d.ModelCode && (specFilter == null || c.SpecCode == specFilter) && c.FlagCarDeliveryOrder == "1" && c.DeliveryStatus != "A");
                var bo = cars.Count(c => c.DealerCode == b.DealerCode && c.ModelCode == d.ModelCode && (specFilter == null || c.SpecCode == specFilter) && string.IsNullOrEmpty(c.VIN));
                var retailed = deals.Count(x => x.Deal!.DealerCode == b.DealerCode && x.ModelCode == d.ModelCode && (specFilter == null || x.SpecCode == specFilter) && x.Deal.DealDate.ToString("yyyy-MM", CultureInfo.InvariantCulture) == targetMonth);
                var ctrQty = ctrs.Where(x => x.Header!.DealerCode == b.DealerCode && x.ModelCode == d.ModelCode && (specFilter == null || x.SpecCode == specFilter)).Sum(x => Math.Max(0, x.Qty - x.QtyDelivery - x.QtyCancel));
                var matchedCtr = Math.Min(inv, ctrQty);
                var resolvedSpec = specFilter ?? cars.FirstOrDefault(c => c.DealerCode == b.DealerCode && c.ModelCode == d.ModelCode)?.SpecCode ?? d.ModelCode;

                var dtlDto = new Rpt_PlanRetailDtlDto
                {
                    MyIdxSeq = idx,
                    DealerCode = b.DealerCode,
                    PlanMonth = targetMonth,
                    PlanTimes = times,
                    ModelCode = d.ModelCode,
                    SpecCode = resolvedSpec,
                    SpecDescription = d.ModelName ?? d.ModelCode,
                    QtyInv = inv,
                    QtyDelivery = dlv,
                    QtyBODelivery = bo,
                    QtyCtrSignTarget = planQty,
                    QtyNewSignInMonth = ctrQty,
                    QtyNewSignPerTarget = planQty > 0 ? Math.Round(ctrQty * 100m / planQty, 2) : 0m,
                    QtyCtrInv = ctrQty,
                    QtyCtrMatchCarInv = matchedCtr,
                    QtyCtrNoMatchCar = Math.Max(0, ctrQty - matchedCtr),
                    QtyCarNotMatchCtrInv = Math.Max(0, inv - matchedCtr),
                    QtyPlan1st = planQty,
                    QtyRetailed = retailed,
                    QtyRetailedPerPlan = planQty > 0 ? Math.Round(retailed * 100m / planQty, 2) : 0m,
                    QtyRetailAndCtr = retailed + matchedCtr,
                    QtyRetailAndCtrPerPlan = planQty > 0 ? Math.Round((retailed + matchedCtr) * 100m / planQty, 2) : 0m,
                    QtyPlanInvMonth = Math.Max(0, inv + dlv - planQty)
                };
                details.Add(dtlDto);

                pivots.Add(new Rpt_PivotPlanRetailDto
                {
                    DealerCode = b.DealerCode,
                    MD_DealerName = b.DealerName ?? b.DealerCode,
                    PlanMonth = targetMonth,
                    PlanTimes = times,
                    HTCStaffInCharge = b.HTCStaffInCharge,
                    AreaCode = b.AreaNameDealer,
                    PRStatus = b.BusinessPlanStatus,
                    ModelCode = d.ModelCode,
                    ModelName = d.ModelName ?? d.ModelCode,
                    SpecCode = dtlDto.SpecCode,
                    SpecDescription = dtlDto.SpecDescription,
                    QtyInv = dtlDto.QtyInv,
                    QtyDelivery = dtlDto.QtyDelivery,
                    QtyBODelivery = dtlDto.QtyBODelivery,
                    QtyCtrSignTarget = dtlDto.QtyCtrSignTarget,
                    QtyNewSignInMonth = dtlDto.QtyNewSignInMonth,
                    QtyNewSignPerTarget = dtlDto.QtyNewSignPerTarget,
                    QtyCtrInv = dtlDto.QtyCtrInv,
                    QtyCtrMatchCarInv = dtlDto.QtyCtrMatchCarInv,
                    QtyCtrNoMatchCar = dtlDto.QtyCtrNoMatchCar,
                    QtyCarNotMatchCtrInv = dtlDto.QtyCarNotMatchCtrInv,
                    QtyPlan1st = dtlDto.QtyPlan1st,
                    QtyRetailed = dtlDto.QtyRetailed,
                    QtyRetailedPerPlan = dtlDto.QtyRetailedPerPlan,
                    QtyRetailAndCtr = dtlDto.QtyRetailAndCtr,
                    QtyRetailAndCtrPerPlan = dtlDto.QtyRetailAndCtrPerPlan,
                    QtyPlanInvMonth = dtlDto.QtyPlanInvMonth,
                    TOTAL = 1m
                });
            }
        }
        return (masters, details, pivots);
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 38. RptPivotPlanRetail — Báo cáo pivot dự kiến bán lẻ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotPlanRetailService
{
    Task<PagedResult<Rpt_PivotPlanRetailDto>> SearchAsync(RptPivotPlanRetailSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotPlanRetailSearchFilter filter);
}

public class RptPivotPlanRetailService(AppDbContext db) : IRptPivotPlanRetailService
{
    private async Task<List<Rpt_PivotPlanRetailDto>> QueryAsync(RptPivotPlanRetailSearchFilter f)
        => (await RptPlanRetailShared.ComputeAsync(db, f.DealerCode, f.AreaCode, f.HTCStaffInCharge, f.PlanMonth, f.ModelCode, f.SpecCode, null, null, null, null, null, null, TurboBWave3Errors.Rpt_PlanRetail_Get_ForPivot)).Pivots;

    public async Task<PagedResult<Rpt_PivotPlanRetailDto>> SearchAsync(RptPivotPlanRetailSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotPlanRetailSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DealerCode", r => r.DealerCode), ("MD_DealerName", r => r.MD_DealerName), ("PlanMonth", r => r.PlanMonth),
            ("ModelCode", r => r.ModelCode), ("SpecCode", r => r.SpecCode), ("QtyInv", r => r.QtyInv),
            ("QtyDelivery", r => r.QtyDelivery), ("QtyPlan1st", r => r.QtyPlan1st), ("QtyRetailed", r => r.QtyRetailed),
            ("QtyCtrInv", r => r.QtyCtrInv), ("QtyPlanInvMonth", r => r.QtyPlanInvMonth), ("TOTAL", r => r.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 39. RptPivotQLDatHangTraHang — Báo cáo Pivot QL Đặt hàng / Trả hàng MMS
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotQLDatHangTraHangService
{
    Task<PagedResult<Rpt_Statistic_MnfPlOrderDto>> SearchAsync(RptPivotQLDatHangTraHangSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotQLDatHangTraHangSearchFilter filter);
}

public class RptPivotQLDatHangTraHangService(AppDbContext db) : IRptPivotQLDatHangTraHangService
{
    private async Task<List<Rpt_Statistic_MnfPlOrderDto>> QueryAsync(RptPivotQLDatHangTraHangSearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.CreateDTimeFrom, f.CreateDTimeTo, TurboBWave3Errors.Rpt_Statistic_MnfPlOrder, "ngày tạo đơn hàng");
        TurboBWave3ReportHelper.ValidateDateRange(f.ApprDTimeFrom, f.ApprDTimeTo, TurboBWave3Errors.Rpt_Statistic_MnfPlOrder, "ngày duyệt đơn hàng");
        var normMonth = TurboBWave3ReportHelper.NormalizeMonth(f.OrdMonth, TurboBWave3Errors.Rpt_Statistic_MnfPlOrder);

        var q = db.MMSMnfPlOrders.AsNoTracking().Include(o => o.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.OrderNo))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.OrderNo);
            q = q.Where(o => EF.Functions.Like(o.OrderNo, pat, "\\"));
        }
        if (!string.IsNullOrEmpty(normMonth))
            q = q.Where(o => o.OrdMonth == normMonth);
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(o => o.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(o => o.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.ApprDTimeFrom.HasValue)
            q = q.Where(o => o.ApprDTime != null && o.ApprDTime >= f.ApprDTimeFrom.Value.Date);
        if (f.ApprDTimeTo.HasValue)
            q = q.Where(o => o.ApprDTime != null && o.ApprDTime <= f.ApprDTimeTo.Value.Date.AddDays(1).AddTicks(-1));

        var orders = await q.OrderBy(o => o.OrderNo).AsNoTracking().ToListAsync();
        if (orders.Count == 0) return [];

        var orderNos = orders.Select(o => o.OrderNo).ToHashSet();
        var pdiVins = await db.PdiVins.AsNoTracking()
            .Where(p => p.FlagActive == "1"
                && p.OrdCategoryTypeMMSDelivery == "MTO"
                && p.PDIStorageStatus == PdiVinConst.StorageStatus.Finished
                && p.OrderNoMMSDelivery != null
                && orderNos.Contains(p.OrderNoMMSDelivery))
            .AsNoTracking().ToListAsync();

        var result = new List<Rpt_Statistic_MnfPlOrderDto>();
        foreach (var o in orders)
        {
            foreach (var d in o.Details)
            {
                if (!string.IsNullOrWhiteSpace(f.ModelCode) && !string.Equals(d.ModelCode, f.ModelCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;
                var returned = pdiVins.Count(p => p.OrderNoMMSDelivery == o.OrderNo && p.ModelCode == d.ModelCode && p.SpecCode == d.SpecCode && p.ColorCode == d.ColorCode);
                var qtyAppr = d.QtyOrdMonthN0;
                var remain = Math.Max(0, qtyAppr - returned);

                if (string.Equals(f.OrderStatusQtyReturn, "DATRA", StringComparison.OrdinalIgnoreCase) && remain != 0) continue;
                if (string.Equals(f.OrderStatusQtyReturn, "CHUATRA", StringComparison.OrdinalIgnoreCase) && remain == 0) continue;

                result.Add(new Rpt_Statistic_MnfPlOrderDto
                {
                    ORDERNO = o.OrderNo,
                    MODELCODE = d.ModelCode,
                    COLORCODE = d.ColorCode,
                    SPECCODE = d.SpecCode,
                    QTYORDMONTHN0 = d.QtyOrdMonthN0,
                    QTYAPPRMONTHN0 = qtyAppr,
                    CREATEDTIME = o.CreateDTime,
                    APPRDTIME = o.ApprDTime,
                    ORDMONTH = o.OrdMonth,
                    APPRMONTH = o.ApprDTime?.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                    MODELNAME = d.ModelName ?? d.ModelCode,
                    SPECDESCRIPTION = d.SpecDescription ?? d.SpecCode,
                    COLORNAME = d.VIN_Color_Vn_Combined ?? d.ColorCode,
                    OCNCODE = d.SpecCode,
                    QTYVINPL = returned,
                    QTYREMAIN = remain,
                    TTDonHang = remain > 0 ? "Chưa trả hết" : "Đã trả hết"
                });
            }
        }
        return result;
    }

    public async Task<PagedResult<Rpt_Statistic_MnfPlOrderDto>> SearchAsync(RptPivotQLDatHangTraHangSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotQLDatHangTraHangSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("ORDERNO", r => r.ORDERNO), ("MODELCODE", r => r.MODELCODE), ("SPECCODE", r => r.SPECCODE),
            ("COLORCODE", r => r.COLORCODE), ("ORDMONTH", r => r.ORDMONTH),
            ("QTYORDMONTHN0", r => r.QTYORDMONTHN0), ("QTYVINPL", r => r.QTYVINPL),
            ("QTYREMAIN", r => r.QTYREMAIN), ("TTDonHang", r => r.TTDonHang));
}

// ═══════════════════════════════════════════════════════════════════════════
// 40. RptPivotRearrangeCB — Báo cáo Pivot điều chuyển đóng thùng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotRearrangeCBService
{
    Task<PagedResult<RptPivot_RearrangeCBDto>> SearchAsync(RptPivotRearrangeCBSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotRearrangeCBSearchFilter filter);
}

public class RptPivotRearrangeCBService(AppDbContext db) : IRptPivotRearrangeCBService
{
    private static string RangeBucket(int days) => days switch
    {
        < 0 => "      < 0",
        <= 5 => "     0-5",
        <= 10 => "    6-10",
        <= 15 => "   11-15",
        <= 20 => "  16-20",
        <= 25 => " 21-25",
        _ => "Trên 25"
    };

    private async Task<List<RptPivot_RearrangeCBDto>> QueryAsync(RptPivotRearrangeCBSearchFilter f)
    {
        var refDate = f.TDate?.Date ?? DateTime.Today;
        if (refDate.Year < 1900 || refDate.Year > 2100)
            throw new CarDomainException(TurboBWave3Errors.RptPivot_RearrangeCB_InvalidTDate, $"Ngày mốc '{refDate:yyyy-MM-dd}' không hợp lệ.", 400);

        var q = db.StoRearrangeCBDetails.AsNoTracking()
            .Include(d => d.Header)
            .Where(d => d.Header != null && d.Header.RearCBStatus == StoRearrangeCBConst.Status.Approved && d.RearCBDtlStatus == StoRearrangeCBConst.Status.Approved);
        if (!string.IsNullOrWhiteSpace(f.StorageCodeTo))
        {
            var st = f.StorageCodeTo.Trim();
            q = q.Where(d => d.StorageCodeTo == st);
        }
        if (!string.IsNullOrWhiteSpace(f.StoRearCBNo))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.StoRearCBNo);
            q = q.Where(d => EF.Functions.Like(d.StoRearCBNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.VIN);
            q = q.Where(d => EF.Functions.Like(d.VIN, pat, "\\"));
        }

        var dtls = await q.AsNoTracking().ToListAsync();
        if (dtls.Count == 0) return [];

        var vins = dtls.Select(d => d.VIN).Distinct().ToList();
        var vinMap = await db.CarVins.AsNoTracking()
            .Where(v => vins.Contains(v.VIN) && v.TypeCB == CarVinConst.TypeCB.ChuaDongThung)
            .ToDictionaryAsync(v => v.VIN);
        var cbDtls = await db.StoCBReqDetails.AsNoTracking()
            .Where(c => vins.Contains(c.VIN))
            .ToListAsync();

        var rows = new List<RptPivot_RearrangeCBDto>();
        foreach (var d in dtls)
        {
            if (!vinMap.TryGetValue(d.VIN, out var cv)) continue;
            var scd = cbDtls.FirstOrDefault(c => c.CBReqNo == d.CBReqNo && c.VIN == d.VIN);
            var appr = d.Header!.ApprovedDate ?? d.Header.CreatedDate;
            var days = (refDate - appr.Date).Days;

            rows.Add(new RptPivot_RearrangeCBDto
            {
                Range_Date = RangeBucket(days),
                TOTAL = 1m,
                ttVIN = d.VIN,
                StoRearCBNo = d.StoRearCBNo,
                StorageCodeTo = d.StorageCodeTo,
                ModelName = d.ModelCode ?? cv.ModelCode,
                SpecDescription = d.AC_SpecDescription ?? d.SpecDescription ?? cv.ActualSpec ?? cv.SpecCode,
                ColorIntNameVN = d.Color_Name_TV ?? cv.ColorCode,
                ColorExtNameVN = d.ColorExtNameVN ?? d.ColorCode,
                ApprovedDate = appr,
                SCDLoaiThung = scd?.LoaiThung ?? d.LoaiThung ?? cv.LoaiThung
            });
        }
        return rows.OrderBy(r => r.StoRearCBNo).ThenBy(r => r.ttVIN).ToList();
    }

    public async Task<PagedResult<RptPivot_RearrangeCBDto>> SearchAsync(RptPivotRearrangeCBSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotRearrangeCBSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("Range_Date", r => r.Range_Date), ("ttVIN", r => r.ttVIN), ("StoRearCBNo", r => r.StoRearCBNo),
            ("StorageCodeTo", r => r.StorageCodeTo), ("ModelName", r => r.ModelName),
            ("SpecDescription", r => r.SpecDescription), ("ApprovedDate", r => r.ApprovedDate),
            ("SCDLoaiThung", r => r.SCDLoaiThung), ("TOTAL", r => r.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 41. RptPivotShippingReport — Báo cáo Pivot thống kê Shipping
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotShippingReportService
{
    Task<PagedResult<Car_VIN_ShippingRptDto>> SearchAsync(RptPivotShippingReportSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotShippingReportSearchFilter filter);
}

public class RptPivotShippingReportService(AppDbContext db) : IRptPivotShippingReportService
{
    private async Task<List<Car_VIN_ShippingRptDto>> QueryAsync(RptPivotShippingReportSearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.ShippingDateStartFrom, f.ShippingDateStartTo, TurboBWave3Errors.Car_VIN_Get_ProfileForRpt, "ngày lên tàu");
        TurboBWave3ReportHelper.ValidateDateRange(f.ShippingDateEndFrom, f.ShippingDateEndTo, TurboBWave3Errors.Car_VIN_Get_ProfileForRpt, "ngày đến cảng");
        TurboBWave3ReportHelper.ValidateDateRange(f.CQStartDateFrom, f.CQStartDateTo, TurboBWave3Errors.Car_VIN_Get_ProfileForRpt, "ngày KTCL");
        TurboBWave3ReportHelper.ValidateDateRange(f.CTPLCreatedDateFrom, f.CTPLCreatedDateTo, TurboBWave3Errors.Car_VIN_Get_ProfileForRpt, "ngày tạo PL");
        TurboBWave3ReportHelper.ValidateDateRange(f.CODateFrom, f.CODateTo, TurboBWave3Errors.Car_VIN_Get_ProfileForRpt, "ngày xác nhận TKNG");

        var q = db.CarVins.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.VIN);
            q = q.Where(v => EF.Functions.Like(v.VIN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.WorkOrderNo))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.WorkOrderNo);
            q = q.Where(v => v.WorkOrderNo != null && EF.Functions.Like(v.WorkOrderNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.PackingListNo))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.PackingListNo);
            q = q.Where(v => v.PackingListNo != null && EF.Functions.Like(v.PackingListNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.StorageCodeCurrent))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.StorageCodeCurrent);
            q = q.Where(v => v.StorageCodeCurrent != null && EF.Functions.Like(v.StorageCodeCurrent, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.SpecCode);
            q = q.Where(v => v.SpecCode != null && EF.Functions.Like(v.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.ModelCode);
            q = q.Where(v => v.ModelCode != null && EF.Functions.Like(v.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorCode))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.ColorCode);
            q = q.Where(v => v.ColorCode != null && EF.Functions.Like(v.ColorCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DeclarationNo))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.DeclarationNo);
            q = q.Where(v => v.DeclarationNo != null && EF.Functions.Like(v.DeclarationNo, pat, "\\"));
        }
        if (f.CQStartDateFrom.HasValue)
            q = q.Where(v => v.CQStartDate != null && v.CQStartDate >= f.CQStartDateFrom.Value.Date);
        if (f.CQStartDateTo.HasValue)
            q = q.Where(v => v.CQStartDate != null && v.CQStartDate <= f.CQStartDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.FlagConfirmTkng == "1")
            q = q.Where(v => v.CODate != null);
        else if (f.FlagConfirmTkng == "0")
            q = q.Where(v => v.CODate == null);

        var vins = await q.OrderBy(v => v.VIN).AsNoTracking().ToListAsync();
        if (vins.Count == 0) return [];

        var vinSet = vins.Select(v => v.VIN).ToHashSet();
        var plNos = vins.Where(v => !string.IsNullOrEmpty(v.PackingListNo)).Select(v => v.PackingListNo!).Distinct().ToList();
        var declNos = vins.Where(v => !string.IsNullOrEmpty(v.DeclarationNo)).Select(v => v.DeclarationNo!).Distinct().ToList();

        var pls = plNos.Count == 0 ? [] : await db.CtPackingLists.AsNoTracking().Where(p => plNos.Contains(p.PackingListNo)).ToDictionaryAsync(p => p.PackingListNo);
        var lcNos = pls.Values.Select(p => p.LCNo).Distinct().ToList();
        var lcs = lcNos.Count == 0 ? [] : await db.CtLcs.AsNoTracking().Where(l => lcNos.Contains(l.LCNo)).ToDictionaryAsync(l => l.LCNo);
        var tkhqs = declNos.Count == 0 ? [] : await db.CtTkhqs.AsNoTracking().Where(t => declNos.Contains(t.DeclarationNo)).ToDictionaryAsync(t => t.DeclarationNo);
        var cars = (await db.CarCars.AsNoTracking().Where(c => c.VIN != null && vinSet.Contains(c.VIN)).ToListAsync())
            .GroupBy(c => c.VIN!).ToDictionary(g => g.Key, g => g.First());
        var dlvByVin = (await db.StoDlvMinutes.AsNoTracking()
                .Where(s => vinSet.Contains(s.VIN) && s.FDlvMnStatus != "R" && s.FDlvMnStatus != "C" && s.TDlvMnStatus != "R" && s.TDlvMnStatus != "C")
                .ToListAsync())
            .GroupBy(s => s.VIN).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DlvMnNo).First());
        var cbByVin = (await db.StoRearrangeCBDetails.AsNoTracking().Include(d => d.Header)
            .Where(d => d.Header != null && vinSet.Contains(d.VIN)).ToListAsync())
            .GroupBy(d => d.VIN).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Header!.CreatedDate).First());

        var now = DateTime.Now;
        var rows = new List<Car_VIN_ShippingRptDto>();
        foreach (var v in vins)
        {
            CtPackingList? pl = !string.IsNullOrEmpty(v.PackingListNo) && pls.TryGetValue(v.PackingListNo, out var p) ? p : null;
            CtLc? lc = pl != null && lcs.TryGetValue(pl.LCNo, out var l) ? l : null;
            CtTkhq? tkhq = !string.IsNullOrEmpty(v.DeclarationNo) && tkhqs.TryGetValue(v.DeclarationNo, out var t) ? t : null;
            cars.TryGetValue(v.VIN, out var car);
            dlvByVin.TryGetValue(v.VIN, out var sdm);
            cbByVin.TryGetValue(v.VIN, out var cb);

            if (!string.IsNullOrWhiteSpace(f.CarId) && (car?.CarId ?? "").IndexOf(f.CarId.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
                continue;
            if (!string.IsNullOrWhiteSpace(f.ContractNo) && (lc?.ContractNo ?? "").IndexOf(f.ContractNo.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
                continue;
            if (f.ShippingDateStartFrom.HasValue && (pl?.ShippingDateStart == null || pl.ShippingDateStart.Value.Date < f.ShippingDateStartFrom.Value.Date))
                continue;
            if (f.ShippingDateStartTo.HasValue && (pl?.ShippingDateStart == null || pl.ShippingDateStart.Value.Date > f.ShippingDateStartTo.Value.Date))
                continue;
            if (f.ShippingDateEndFrom.HasValue && (pl?.ShippingDateEnd == null || pl.ShippingDateEnd.Value.Date < f.ShippingDateEndFrom.Value.Date))
                continue;
            if (f.ShippingDateEndTo.HasValue && (pl?.ShippingDateEnd == null || pl.ShippingDateEnd.Value.Date > f.ShippingDateEndTo.Value.Date))
                continue;
            if (f.CTPLCreatedDateFrom.HasValue && (pl?.CreatedDate == null || pl.CreatedDate.Date < f.CTPLCreatedDateFrom.Value.Date))
                continue;
            if (f.CTPLCreatedDateTo.HasValue && (pl?.CreatedDate == null || pl.CreatedDate.Date > f.CTPLCreatedDateTo.Value.Date))
                continue;
            if (f.CODateFrom.HasValue && v.CODate.HasValue && v.CODate.Value.Date < f.CODateFrom.Value.Date)
                continue;
            if (f.CODateTo.HasValue && v.CODate.HasValue && v.CODate.Value.Date > f.CODateTo.Value.Date)
                continue;

            var onWay = sdm != null && sdm.FDlvMnStatus == "A" && sdm.TDlvMnStatus == "P" && (sdm.DlvEndDate == null || sdm.DlvEndDate > now);
            rows.Add(new Car_VIN_ShippingRptDto
            {
                VIN = v.VIN,
                EngineNo = v.EngineNo,
                ModelCode = v.ModelCode,
                WorkOrderNo = v.WorkOrderNo,
                SpecCode = v.SpecCode,
                ColorCode = v.ColorCode,
                ProductionMonth = v.ProductionMonth,
                VINYear = v.VINYear,
                StorageCodeCurrent = v.StorageCodeCurrent,
                StorageCodeInit = v.StorageCodeInit,
                StoreDate = v.StoreDate,
                StoreDateExpected = v.StoreDateExpected,
                CQStartDate = v.CQStartDate,
                CQEndDate = v.CQEndDate,
                CQExpectedDate = v.CQExpectedDate,
                CQEndDateExpected = v.CQEndDateExpected,
                CustomsClearanceDate = v.CustomsClearanceDate,
                CCDateExpected = v.CCDateExpected,
                CODate = v.CODate,
                CODateExpected = v.CODateExpected,
                Remark = v.Remark,
                DocDeliveryReqDate = v.DocDeliveryReqDate,
                CTPLPackingListNo = pl?.PackingListNo ?? v.PackingListNo,
                CTPLDeclarationNo = tkhq?.DeclarationNo ?? v.DeclarationNo,
                CTPLPortCode = pl?.PortCode ?? tkhq?.PortCode,
                CTPLShippingDateStart = pl?.ShippingDateStart,
                CTPLShippingDateEnd = pl?.ShippingDateEnd,
                CTPLShippingDateEndExpected = pl?.ShippingDateEndExpected,
                CTDOpenDate = tkhq?.OpenDate,
                CTTTaxPaymentDate = tkhq?.TaxPaymentDate ?? v.TaxPaymentDate,
                ContractNo = lc?.ContractNo ?? pl?.ContractNo,
                BankName = lc?.BankName,
                CCCarId = car?.CarId,
                CCDealerCode = car?.DealerCode,
                CCUnitPriceActual = car?.UnitPriceActual ?? 0m,
                CCFlagEarlyCancel = car?.FlagEarlyCancel,
                FlagIsOnWay = onWay ? "Y" : "N",
                src_RearCBStatus = cb?.Header?.RearCBStatus,
                TOTAL = 1m,
                COYear = v.CODate.HasValue ? $"{v.CODate.Value.Year}-01-01" : null,
                Color_Ext_Code = v.ColorCode,
                Color_Ext_Name_Vn = v.ColorCode,
                Spec_Desc = car?.SpecDescription ?? v.InvoiceSpecName ?? v.SpecCode,
                AC_Spec_Desc = v.InvoiceSpecName ?? v.ActualSpec
            });
        }
        return rows;
    }

    public async Task<PagedResult<Car_VIN_ShippingRptDto>> SearchAsync(RptPivotShippingReportSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotShippingReportSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryAsync(filter),
            ("ContractNo", r => r.ContractNo), ("CCCarId", r => r.CCCarId), ("VIN", r => r.VIN),
            ("WorkOrderNo", r => r.WorkOrderNo), ("ModelCode", r => r.ModelCode), ("SpecCode", r => r.SpecCode),
            ("CTPLPackingListNo", r => r.CTPLPackingListNo), ("CTPLDeclarationNo", r => r.CTPLDeclarationNo),
            ("StorageCodeCurrent", r => r.StorageCodeCurrent), ("FlagIsOnWay", r => r.FlagIsOnWay),
            ("CCDealerCode", r => r.CCDealerCode), ("CODate", r => r.CODate), ("TOTAL", r => r.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 42 & 43. RptPivotTransPlan & RptPivotTransPlanF — Pivot kế hoạch vận chuyển
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPivotTransPlanService
{
    Task<PagedResult<Rpt_PivotTransPlanDto>> SearchAsync(RptPivotTransPlanSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotTransPlanSearchFilter filter);
}

public interface IRptPivotTransPlanFService
{
    Task<PagedResult<Rpt_PivotTransPlanDto>> SearchAsync(RptPivotTransPlanSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPivotTransPlanSearchFilter filter);
}

internal static class RptPivotTransPlanShared
{
    public static async Task<List<Rpt_PivotTransPlanDto>> QueryAsync(AppDbContext db, RptPivotTransPlanSearchFilter f, bool onlyFinished)
    {
        var err = onlyFinished ? TurboBWave3Errors.Rpt_PivotTransPlanF : TurboBWave3Errors.Rpt_PivotTransPlan;
        if (!onlyFinished && !f.ExpectedDateFrom.HasValue)
            throw new CarDomainException(TurboBWave3Errors.Rpt_PivotTransPlan_Search_ExpectedDateFromNullOrEmpty, "Ngày dự kiến vận chuyển từ (ExpectedDateFrom) bắt buộc nhập.", 400);
        TurboBWave3ReportHelper.ValidateDateRange(f.ExpectedDateFrom, f.ExpectedDateTo, err, "ngày dự kiến vận chuyển");
        TurboBWave3ReportHelper.ValidateDateRange(f.SDMDlvStartDateFrom, f.SDMDlvStartDateTo, err, "ngày xuất kho thực tế");

        var khQ = db.StoTranspReqDetails.AsNoTracking().Include(d => d.TranspReq)
            .Where(d => d.TranspReq != null && (!onlyFinished || d.TranspReq.TranspReqStatus == StoTranspReqConst.Status.Finished));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            khQ = khQ.Where(d => d.TranspReq!.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            khQ = khQ.Where(d => d.CVModelCode == mc);
        }

        var khList = await khQ.AsNoTracking().ToListAsync();
        var result = new List<Rpt_PivotTransPlanDto>();

        foreach (var d in khList)
        {
            var expDate = d.ExpectedStartDate ?? d.TranspReq!.ApprovedDate ?? d.TranspReq.CreatedDate;
            if (f.ExpectedDateFrom.HasValue && expDate.Date < f.ExpectedDateFrom.Value.Date) continue;
            if (f.ExpectedDateTo.HasValue && expDate.Date > f.ExpectedDateTo.Value.Date) continue;

            result.Add(new Rpt_PivotTransPlanDto
            {
                VIN = d.VIN,
                MODELCODE = d.CVModelCode,
                NGAYCHUNGCHUNG = expDate,
                MCMMODELNAME = d.CVModelCode,
                MDDEALERNAME = d.TranspReq!.DealerCode,
                MDDEALERCODE = d.TranspReq.DealerCode,
                STORAGECODE = d.CDODStorageCode ?? d.TStorageCode,
                TRANSPORTERCODE = d.TranspReq.TransporterCode,
                TRANSPORTERNAME = d.TranspReq.TransporterName ?? d.TranspReq.TransporterCode,
                TENTINHGIAO = d.FProvinceCode,
                TENTINHNHAN = d.TProvinceCode,
                TINHGIAO_HUYENGIAO = d.FProvinceCode,
                TINHNHAN_HUYENNHAN = d.TProvinceCode,
                FLAG_CHUNGCHUNG = "KH",
                TOTAL = 1m,
                NGAYVT = expDate
            });
        }

        var ttQ = db.StoDlvMinutes.AsNoTracking()
            .Where(m => m.FDlvMnStatus != "R" && m.FDlvMnStatus != "C" && m.TDlvMnStatus != "R" && m.TDlvMnStatus != "C");
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            ttQ = ttQ.Where(m => m.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            ttQ = ttQ.Where(m => m.ModelCode == mc);
        }
        if (f.SDMDlvStartDateFrom.HasValue)
            ttQ = ttQ.Where(m => m.DlvStartDate >= f.SDMDlvStartDateFrom.Value.Date);
        if (f.SDMDlvStartDateTo.HasValue)
            ttQ = ttQ.Where(m => m.DlvStartDate <= f.SDMDlvStartDateTo.Value.Date.AddDays(1).AddTicks(-1));

        foreach (var m in await ttQ.AsNoTracking().ToListAsync())
        {
            result.Add(new Rpt_PivotTransPlanDto
            {
                VIN = m.VIN,
                MODELCODE = m.ModelCode,
                NGAYCHUNGCHUNG = m.DlvStartDate,
                MCMMODELNAME = m.ModelCode,
                MDDEALERNAME = m.DealerName ?? m.DealerCode,
                MDDEALERCODE = m.DealerCode,
                STORAGECODE = m.FStorageCode,
                TRANSPORTERCODE = m.TransporterCode,
                TRANSPORTERNAME = m.TransporterName ?? m.TransporterCode,
                TENTINHGIAO = m.ProvinceNameFrom ?? m.FProvinceCode,
                TENTINHNHAN = m.ProvinceNameTo ?? m.TProvinceCode,
                TENHUYENGIAO = m.DistrictNameFrom ?? m.FDistrictCode,
                TENHUYENNHAN = m.DistrictNameTo ?? m.TDistrictCode,
                TINHGIAO_HUYENGIAO = $"{m.ProvinceNameFrom ?? m.FProvinceCode} - {m.DistrictNameFrom ?? m.FDistrictCode}",
                TINHNHAN_HUYENNHAN = $"{m.ProvinceNameTo ?? m.TProvinceCode} - {m.DistrictNameTo ?? m.TDistrictCode}",
                FLAG_CHUNGCHUNG = "TT",
                TOTAL = 1m,
                NGAYVT = m.DlvStartDate
            });
        }

        return result.OrderBy(r => r.FLAG_CHUNGCHUNG).ThenByDescending(r => r.NGAYCHUNGCHUNG).ToList();
    }

    public static byte[] Export(List<Rpt_PivotTransPlanDto> rows)
        => TurboBWave3ReportHelper.BuildCsv(rows,
            ("FLAG_CHUNGCHUNG", r => r.FLAG_CHUNGCHUNG), ("VIN", r => r.VIN), ("MODELCODE", r => r.MODELCODE),
            ("MDDEALERCODE", r => r.MDDEALERCODE), ("MDDEALERNAME", r => r.MDDEALERNAME),
            ("STORAGECODE", r => r.STORAGECODE), ("TRANSPORTERCODE", r => r.TRANSPORTERCODE),
            ("TRANSPORTERNAME", r => r.TRANSPORTERNAME), ("TINHGIAO_HUYENGIAO", r => r.TINHGIAO_HUYENGIAO),
            ("TINHNHAN_HUYENNHAN", r => r.TINHNHAN_HUYENNHAN), ("NGAYVT", r => r.NGAYVT), ("TOTAL", r => r.TOTAL));
}

public class RptPivotTransPlanService(AppDbContext db) : IRptPivotTransPlanService
{
    public async Task<PagedResult<Rpt_PivotTransPlanDto>> SearchAsync(RptPivotTransPlanSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await RptPivotTransPlanShared.QueryAsync(db, filter, false), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotTransPlanSearchFilter filter)
        => RptPivotTransPlanShared.Export(await RptPivotTransPlanShared.QueryAsync(db, filter, false));
}

public class RptPivotTransPlanFService(AppDbContext db) : IRptPivotTransPlanFService
{
    public async Task<PagedResult<Rpt_PivotTransPlanDto>> SearchAsync(RptPivotTransPlanSearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await RptPivotTransPlanShared.QueryAsync(db, filter, true), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPivotTransPlanSearchFilter filter)
        => RptPivotTransPlanShared.Export(await RptPivotTransPlanShared.QueryAsync(db, filter, true));
}

// ═══════════════════════════════════════════════════════════════════════════
// 44. RptPlanRetail — Quản lý dự kiến bán lẻ (Master + Detail)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPlanRetailService
{
    Task<PagedResult<Rpt_PlanRetailDto>> SearchAsync(RptPlanRetailSearchFilter filter);
    Task<PagedResult<Rpt_PlanRetailDtlDto>> SearchDetailAsync(RptPlanRetailSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPlanRetailSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptPlanRetailSearchFilter filter);
}

public class RptPlanRetailService(AppDbContext db) : IRptPlanRetailService
{
    private Task<(List<Rpt_PlanRetailDto> Masters, List<Rpt_PlanRetailDtlDto> Details, List<Rpt_PivotPlanRetailDto> Pivots)> LoadAsync(RptPlanRetailSearchFilter f)
        => RptPlanRetailShared.ComputeAsync(db, f.DealerCode, f.AreaCode, f.HTCStaffInCharge, f.PlanMonth, f.ModelCode, f.SpecCode, f.PRStatus, f.PlanTimes, f.ApproveDateFrom, f.ApproveDateTo, f.CreateDateFrom, f.CreateDateTo, TurboBWave3Errors.Rpt_PlanRetail_Get);

    public async Task<PagedResult<Rpt_PlanRetailDto>> SearchAsync(RptPlanRetailSearchFilter filter)
        => TurboBWave3ReportHelper.PageList((await LoadAsync(filter)).Masters, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_PlanRetailDtlDto>> SearchDetailAsync(RptPlanRetailSearchFilter filter)
        => TurboBWave3ReportHelper.PageList((await LoadAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPlanRetailSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv((await LoadAsync(filter)).Masters,
            ("MyIdxSeq", r => r.MyIdxSeq), ("DealerCode", r => r.DealerCode), ("md_DealerName", r => r.md_DealerName),
            ("PlanMonth", r => r.PlanMonth), ("PlanTimes", r => r.PlanTimes), ("HTCStaffInCharge", r => r.HTCStaffInCharge),
            ("AreaCode", r => r.AreaCode), ("PRStatus", r => r.PRStatus), ("CreateDTime", r => r.CreateDTime), ("ApproveDTime", r => r.ApproveDTime));

    public async Task<byte[]> ExportDetailCsvAsync(RptPlanRetailSearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv((await LoadAsync(filter)).Details,
            ("DealerCode", r => r.DealerCode), ("PlanMonth", r => r.PlanMonth), ("PlanTimes", r => r.PlanTimes),
            ("ModelCode", r => r.ModelCode), ("SpecCode", r => r.SpecCode), ("QtyInv", r => r.QtyInv),
            ("QtyDelivery", r => r.QtyDelivery), ("QtyPlan1st", r => r.QtyPlan1st),
            ("QtyRetailed", r => r.QtyRetailed), ("QtyPlanInvMonth", r => r.QtyPlanInvMonth));
}
