using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// Services cho 15 Báo cáo Rpt* cuối cùng (#75..#89) — MiniDMS Turbo-B Wave 6 FINAL-B
// Port 1:1 từ 2023.3.DMS.Sales (RptStatisticHTCStock01NotMapVin .. RptXuatHoSo)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave6ServiceCollectionExtensions
{
    public static IServiceCollection AddTurboBWave6Reports(this IServiceCollection services)
    {
        services.AddScoped<IRptStatisticHTCStock01NotMapVinService, RptStatisticHTCStock01NotMapVinService>();
        services.AddScoped<IRptStatisticHTCStock02Service, RptStatisticHTCStock02Service>();
        services.AddScoped<IRptStatisticHTCStock03Service, RptStatisticHTCStock03Service>();
        services.AddScoped<IRptStatisticHTCStockOut01Service, RptStatisticHTCStockOut01Service>();
        services.AddScoped<IRptStatisticHTCStockOut02Service, RptStatisticHTCStockOut02Service>();
        services.AddScoped<IRptStatisticHTCStockOutOnWayService, RptStatisticHTCStockOutOnWayService>();
        services.AddScoped<IRptStatisticPIInStockService, RptStatisticPIInStockService>();
        services.AddScoped<IRptStockAndSalesDealerService, RptStockAndSalesDealerService>();
        services.AddScoped<IRptStockInHTCService, RptStockInHTCService>();
        services.AddScoped<IRptTheoDoiKiemTraDatHangService, RptTheoDoiKiemTraDatHangService>();
        services.AddScoped<IRptTongHopXeDaiLyService, RptTongHopXeDaiLyService>();
        services.AddScoped<IRptTonHoSoNganHangService, RptTonHoSoNganHangService>();
        services.AddScoped<IRptUpdSalesManByDelearService, RptUpdSalesManByDelearService>();
        services.AddScoped<IRptWOOrderAndSchedule01Service, RptWOOrderAndSchedule01Service>();
        services.AddScoped<IRptXuatHoSoService, RptXuatHoSoService>();
        return services;
    }
}

public static class TurboBWave6ReportHelper
{
    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static string ExactLikePat(string raw)
        => raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public static void ValidateDateRange(DateTime? from, DateTime? to, string errorCode, string label)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            throw new CarDomainException(errorCode, $"Khoảng thời gian {label} không hợp lệ: Từ ngày ({from:yyyy-MM-dd}) lớn hơn Đến ngày ({to:yyyy-MM-dd}).", 400);
    }

    public static void ValidateFlagDataWh(string? flagDataWh, string errorCode)
    {
        if (string.IsNullOrWhiteSpace(flagDataWh)) return;
        var v = flagDataWh.Trim().ToUpperInvariant();
        if (v is not ("0" or "1" or "Y" or "N" or "TRUE" or "FALSE"))
            throw new CarDomainException(errorCode, $"Tham số FlagDataWH '{flagDataWh}' không hợp lệ (chỉ nhận 0/1/Y/N/true/false).", 400);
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
                    decimal dec => dec.ToString("0.####", CultureInfo.InvariantCulture),
                    double dbl => dbl.ToString("0.####", CultureInfo.InvariantCulture),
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

    public static async Task<Dictionary<string, string>> BuildDealerAreaMapAsync(AppDbContext db)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var ords = await db.OrdSalesOrderRoots.AsNoTracking()
            .Where(o => o.AreaCode != null && o.AreaCode != "")
            .Select(o => new { o.DealerCode, o.AreaCode })
            .ToListAsync();
        foreach (var o in ords) map.TryAdd(o.DealerCode, o.AreaCode!);

        var deals = await db.DlsDeals.AsNoTracking()
            .Where(d => d.AreaNameDealer != null && d.AreaNameDealer != "")
            .Select(d => new { d.DealerCode, d.AreaNameDealer })
            .ToListAsync();
        foreach (var d in deals) map.TryAdd(d.DealerCode, d.AreaNameDealer!);
        return map;
    }

    public static async Task<Dictionary<string, string>> BuildDealerNameMapAsync(AppDbContext db)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var bpls = await db.BplBusinessPlans.AsNoTracking()
            .Where(b => b.DealerName != null && b.DealerName != "")
            .Select(b => new { b.DealerCode, b.DealerName })
            .ToListAsync();
        foreach (var b in bpls) map.TryAdd(b.DealerCode, b.DealerName!);

        var ords = await db.OrdSalesOrderRoots.AsNoTracking()
            .Where(o => o.DealerName != null && o.DealerName != "")
            .Select(o => new { o.DealerCode, o.DealerName })
            .ToListAsync();
        foreach (var o in ords) map.TryAdd(o.DealerCode, o.DealerName!);

        var sms = await db.MstSalesMen.AsNoTracking()
            .Where(s => s.DealerName != null && s.DealerName != "")
            .Select(s => new { s.DealerCode, s.DealerName })
            .ToListAsync();
        foreach (var s in sms) map.TryAdd(s.DealerCode, s.DealerName!);
        return map;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 75. RptStatisticHTCStock01NotMapVin — Xe tồn chưa MapVIN
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStock01NotMapVinService
{
    Task<PagedResult<RptStatistic_HTCStock01NotMapVinDto>> SearchAsync(RptStatisticHTCStock01NotMapVinSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStock01NotMapVinSearchFilter filter);
}

public class RptStatisticHTCStock01NotMapVinService(AppDbContext db) : IRptStatisticHTCStock01NotMapVinService
{
    private async Task<List<RptStatistic_HTCStock01NotMapVinDto>> QueryAllAsync(RptStatisticHTCStock01NotMapVinSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_HTCStock01_NotMapVin_Get);
        var tDate = (f.TDate ?? DateTime.Today).Date;
        var dealerFilter = (f.DealerCode ?? "").Trim();

        // Car_VIN chưa map với Car_Car (cc.CarId is null) theo Report.2.cs:10858-10899
        var mappedVins = (await db.CarCars.AsNoTracking()
            .Where(c => c.VIN != null && c.VIN != "")
            .Select(c => c.VIN!)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var qVins = db.CarVins.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.ModelCode);
            qVins = qVins.Where(v => v.ModelCode != null && EF.Functions.Like(v.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.SpecCode);
            qVins = qVins.Where(v => v.SpecCode != null && EF.Functions.Like(v.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.StorageCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.StorageCode);
            qVins = qVins.Where(v => v.StorageCodeCurrent != null && EF.Functions.Like(v.StorageCodeCurrent, pat, "\\"));
        }

        var vins = await qVins.AsNoTracking().ToListAsync();
        var plMap = (await db.CtPackingLists.AsNoTracking().ToListAsync())
            .GroupBy(p => p.PackingListNo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<RptStatistic_HTCStock01NotMapVinDto>();
        foreach (var v in vins)
        {
            if (mappedVins.Contains(v.VIN)) continue;
            const string htcDealer = "HTC";
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(htcDealer, dealerFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            CtPackingList? pl = null;
            if (!string.IsNullOrWhiteSpace(v.PackingListNo))
                plMap.TryGetValue(v.PackingListNo, out pl);

            int? myDays = v.StoreDate.HasValue ? (int)(tDate - v.StoreDate.Value.Date).TotalDays : null;
            rows.Add(new RptStatistic_HTCStock01NotMapVinDto
            {
                VIN = v.VIN,
                VINLISTNO = v.VINListNo,
                PACKINGLISTNO = v.PackingListNo,
                PRODUCTIONMONTH = v.ProductionMonth,
                CVSPECCODE = v.SpecCode,
                CVMODELCODE = v.ModelCode,
                CVMODELNAME = v.ModelCode,
                CVCOLORCODE = v.ColorCode,
                ENGINENO = v.EngineNo,
                KEYNO = v.KeyNo,
                STORAGECODEINIT = v.StorageCodeInit,
                STORAGECODECURRENT = v.StorageCodeCurrent,
                STOREDATE = v.StoreDate,
                FLAGREPAIR = v.FlagRepair,
                REPAIRREMARK = v.RepairRemark,
                CQEXPECTEDDATE = v.CQExpectedDate,
                CQSTARTDATE = v.CQStartDate,
                CQENDDATE = v.CQEndDate,
                CUSTOMSCLEARANCEDATE = v.CustomsClearanceDate,
                CODATE = v.CODate,
                DOCUMENTSSTATUS = v.DocumentsStatus,
                TYPECB = v.TypeCB,
                LOAITHUNG = v.LoaiThung,
                ACTUALSPEC = v.ActualSpec ?? v.SpecCode,
                SERIALNO = v.SerialNo,
                PRODUCTIONYEARACTUAL = v.ProductionYearActual,
                DEALERCODE = htcDealer,
                DEALERNAME = htcDealer,
                ISHTC = "1",
                CVSPECDESCRIPTION = v.InvoiceSpecName ?? v.SpecCode,
                AC_SPECDESCRIPTION = v.InvoiceSpecName ?? v.ActualSpec ?? v.SpecCode,
                DECLARATIONNO = v.DeclarationNo ?? pl?.DeclarationNo,
                PORTCODE = pl?.PortCode,
                SHIPPINGDATESTART = pl?.ShippingDateStart,
                SHIPPINGDATEEND = pl?.ShippingDateEnd,
                LCNO = pl?.LCNo,
                MYDAYS = myDays,
                TOTAL = 1
            });
        }

        return rows.OrderBy(r => r.DEALERCODE).ThenBy(r => r.CVMODELCODE).ThenBy(r => r.VIN).ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCStock01NotMapVinDto>> SearchAsync(RptStatisticHTCStock01NotMapVinSearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStock01NotMapVinSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("VIN", x => x.VIN),
            ("Số PL", x => x.PACKINGLISTNO),
            ("Tháng SX", x => x.PRODUCTIONMONTH),
            ("Mã Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Spec thực tế", x => x.ACTUALSPEC),
            ("Mã màu", x => x.CVCOLORCODE),
            ("Số máy", x => x.ENGINENO),
            ("Kho hiện tại", x => x.STORAGECODECURRENT),
            ("Ngày về kho", x => x.STOREDATE),
            ("Ngày thông quan", x => x.CUSTOMSCLEARANCEDATE),
            ("Ngày C/O", x => x.CODATE),
            ("Trạng thái giấy tờ", x => x.DOCUMENTSSTATUS),
            ("Số TKHQ", x => x.DECLARATIONNO),
            ("Số LC", x => x.LCNO),
            ("Tuổi tồn (ngày)", x => x.MYDAYS),
            ("Tổng", x => x.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 76. RptStatisticHTCStock02 — Báo cáo xe tồn chưa MapVIN (Car_VIN + PDI_VIN)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStock02Service
{
    Task<PagedResult<RptStatistic_HTCStock02Dto>> SearchAsync(RptStatisticHTCStock02SearchFilter filter);
    Task<PagedResult<RptMaster_TonKhoHTCDto>> SearchSummaryAsync(RptStatisticHTCStock02SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStock02SearchFilter filter);
}

public class RptStatisticHTCStock02Service(AppDbContext db) : IRptStatisticHTCStock02Service
{
    private static string BucketRange(int? myDays)
    {
        if (!myDays.HasValue) return "";
        var d = myDays.Value;
        if (d >= 0 && d <= 14) return "0-14";
        if (d >= 15 && d <= 30) return "15-30";
        if (d >= 31 && d <= 90) return "31-90";
        if (d >= 91 && d <= 180) return "91-180";
        if (d >= 181 && d <= 360) return "181-360";
        if (d >= 361) return ">360"; // parity RptStatisticHTCStock02Controller.cs:234
        return "";
    }

    private async Task<List<RptStatistic_HTCStock02Dto>> QueryAllAsync(RptStatisticHTCStock02SearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_HTCStock02);
        var tDate = (f.TDate ?? DateTime.Today).Date;
        var modelFilter = (f.ModelCode ?? "").Trim();
        var specFilter = (f.SpecCode ?? "").Trim();
        var rangeFilter = (f.Range_Date ?? "").Trim();

        var mappedVins = (await db.CarCars.AsNoTracking()
            .Where(c => c.VIN != null && c.VIN != "")
            .Select(c => c.VIN!)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var plMap = (await db.CtPackingLists.AsNoTracking().ToListAsync())
            .GroupBy(p => p.PackingListNo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<RptStatistic_HTCStock02Dto>();

        // 1. Car_VIN chưa map Car_Car và đã có PackingListNo (Report.1.cs:21931-21948)
        var qVins = db.CarVins.AsNoTracking()
            .Where(v => v.PackingListNo != null && v.PackingListNo != "");
        if (!string.IsNullOrEmpty(modelFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(modelFilter);
            qVins = qVins.Where(v => v.ModelCode != null && EF.Functions.Like(v.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrEmpty(specFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(specFilter);
            qVins = qVins.Where(v => (v.SpecCode != null && EF.Functions.Like(v.SpecCode, pat, "\\"))
                || (v.ActualSpec != null && EF.Functions.Like(v.ActualSpec, pat, "\\")));
        }

        foreach (var v in await qVins.AsNoTracking().ToListAsync())
        {
            if (mappedVins.Contains(v.VIN)) continue;
            CtPackingList? pl = null;
            if (!string.IsNullOrWhiteSpace(v.PackingListNo))
                plMap.TryGetValue(v.PackingListNo, out pl);

            int? myDays = v.CQStartDate.HasValue
                ? (int)(tDate - v.CQStartDate.Value.Date).TotalDays
                : null;
            var range = BucketRange(myDays);
            if (!string.IsNullOrEmpty(rangeFilter) && !string.Equals(range, rangeFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            var unitPrice = (v.TCGUnitPrice ?? 0m) > 0m ? (v.TCGUnitPrice ?? 0m) : (v.TInvoicePrice ?? 0m);
            var prodYear = !string.IsNullOrWhiteSpace(v.ProductionMonth) && v.ProductionMonth.Length >= 4
                ? v.ProductionMonth[..4]
                : v.ProductionYearActual;

            rows.Add(new RptStatistic_HTCStock02Dto
            {
                VIN = v.VIN,
                PACKINGLISTNO = v.PackingListNo,
                PRODUCTIONMONTH = v.ProductionMonth,
                PRODUCTION_YEAR = prodYear,
                CVSPECCODE = v.SpecCode,
                CVMODELCODE = v.ModelCode,
                CVMODELNAME = v.ModelCode,
                CVCOLORCODE = v.ColorCode,
                ENGINENO = v.EngineNo,
                KEYNO = v.KeyNo,
                STORAGECODECURRENT = v.StorageCodeCurrent,
                STOREDATE = v.StoreDate,
                FLAGREPAIR = v.FlagRepair,
                REPAIRREMARK = v.RepairRemark,
                CQEXPECTEDDATE = v.CQExpectedDate,
                CQSTARTDATE = v.CQStartDate,
                CQENDDATE = v.CQEndDate,
                CUSTOMSCLEARANCEDATE = v.CustomsClearanceDate,
                CODATE = v.CODate,
                COYEAR = v.CODate?.ToString("yyyy"),
                DOCUMENTSSTATUS = v.DocumentsStatus,
                TYPECB = v.TypeCB,
                LOAITHUNG = v.LoaiThung,
                ACTUALSPEC = v.ActualSpec ?? v.SpecCode,
                SERIALNO = v.SerialNo,
                DEALERCODE = "HTC",
                DEALERNAME = "HTC",
                CVSPECDESCRIPTION = v.InvoiceSpecName ?? v.SpecCode,
                AC_SPECDESCRIPTION = v.InvoiceSpecName ?? v.ActualSpec ?? v.SpecCode,
                LCNO = pl?.LCNo,
                DECLARATIONNO = v.DeclarationNo ?? pl?.DeclarationNo,
                PORTCODE = pl?.PortCode,
                CTPL_SHIPPINGDATESTART = pl?.ShippingDateStart,
                CTPL_SHIPPINGDATEEND = pl?.ShippingDateEnd,
                CV_STOREDATE = v.StoreDate,
                CV_CQSTARTDATE = v.CQStartDate,
                CV_CQENDDATE = v.CQEndDate,
                CTT_TAXPAYMENTDATE = v.TaxPaymentDate,
                CV_CUSTOMSCLEARANCEDATE = v.CustomsClearanceDate,
                CV_CODATE = v.CODate,
                CV_REPAIRREMARK = v.RepairRemark,
                CV_DRFULLDOCDATE = v.DRFullDocDate,
                CV_PRODUCTIONYEARACTUAL = v.ProductionYearActual,
                TOTAL = 1,
                MYDAYS = myDays,
                RANGE_DATE = range,
                UNITPRICE = unitPrice,
                TOTALPRICE = unitPrice
            });
        }

        // 2. PDI_VIN tồn kho PDI (PDIStorageStatus == 'P') theo Report.1.cs:21966-21974
        var qPdi = db.PdiVins.AsNoTracking()
            .Where(p => p.FlagActive == CarVinConst.Flag.Active && p.PDIStorageStatus == PdiVinConst.StorageStatus.Pending);
        if (!string.IsNullOrEmpty(modelFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(modelFilter);
            qPdi = qPdi.Where(p => EF.Functions.Like(p.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrEmpty(specFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(specFilter);
            qPdi = qPdi.Where(p => EF.Functions.Like(p.SpecCode, pat, "\\"));
        }

        foreach (var pv in await qPdi.AsNoTracking().ToListAsync())
        {
            if (rows.Any(r => string.Equals(r.VIN, pv.VIN, StringComparison.OrdinalIgnoreCase)))
                continue;

            int? myDays = pv.FinishDTime.HasValue ? (int)(tDate - pv.FinishDTime.Value.Date).TotalDays : null;
            var range = BucketRange(myDays);
            if (!string.IsNullOrEmpty(rangeFilter) && !string.Equals(range, rangeFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            rows.Add(new RptStatistic_HTCStock02Dto
            {
                VIN = pv.VIN,
                PRODUCTION_YEAR = pv.VINYear,
                CVSPECCODE = pv.SpecCode,
                CVMODELCODE = pv.ModelCode,
                CVMODELNAME = pv.ModelName ?? pv.ModelCode,
                CVCOLORCODE = pv.ColorCode,
                ENGINENO = pv.EngineNo,
                KEYNO = pv.KeyNo,
                STORAGECODECURRENT = "PDI",
                ACTUALSPEC = pv.SpecCode,
                DEALERCODE = "HTC",
                DEALERNAME = "HTC",
                CVSPECDESCRIPTION = pv.SpecDescription ?? pv.SpecCode,
                AC_SPECDESCRIPTION = pv.SpecDescription ?? pv.SpecCode,
                CVCOLOREXTNAMEVN = pv.ColorExtNameVN,
                CVCOLORINTNAMEVN = pv.ColorIntNameVN,
                CV_PRODUCTIONYEARACTUAL = pv.VINYear,
                TOTAL = 1,
                MYDAYS = myDays,
                RANGE_DATE = range,
                UNITPRICE = 0m,
                TOTALPRICE = 0m
            });
        }

        return rows.OrderBy(r => r.CVMODELCODE).ThenBy(r => r.CVSPECCODE).ThenBy(r => r.VIN).ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCStock02Dto>> SearchAsync(RptStatisticHTCStock02SearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptMaster_TonKhoHTCDto>> SearchSummaryAsync(RptStatisticHTCStock02SearchFilter filter)
    {
        var all = await QueryAllAsync(filter);
        var grouped = all
            .GroupBy(x => (x.CVMODELCODE ?? "", x.ACTUALSPEC ?? "", x.CVCOLORCODE ?? "", x.RANGE_DATE ?? ""))
            .Select(g =>
            {
                var first = g.First();
                var colorName = string.Join("/", new[] { first.CVCOLOREXTNAMEVN, first.CVCOLORINTNAMEVN }.Where(s => !string.IsNullOrWhiteSpace(s)));
                return new RptMaster_TonKhoHTCDto
                {
                    CVModelCode = first.CVMODELCODE,
                    CVActualSpec = first.ACTUALSPEC,
                    CVColorCode = first.CVCOLORCODE,
                    ModelName = first.CVMODELNAME,
                    AC_SpecDescription = first.AC_SPECDESCRIPTION,
                    ColorName = colorName,
                    Range_Date = first.RANGE_DATE,
                    TotalPrice = g.Sum(x => x.TOTALPRICE),
                    TOTAL = g.Sum(x => x.TOTAL)
                };
            })
            .OrderBy(r => r.CVModelCode)
            .ThenBy(r => r.CVActualSpec)
            .ThenBy(r => r.Range_Date)
            .ToList();
        return TurboBWave6ReportHelper.PageList(grouped, filter.PageIndex, filter.PageSize);
    }

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStock02SearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("VIN", x => x.VIN),
            ("Số PL", x => x.PACKINGLISTNO),
            ("Năm SX", x => x.PRODUCTION_YEAR),
            ("Mã Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Đặc tả thực tế", x => x.AC_SPECDESCRIPTION),
            ("Mã màu", x => x.CVCOLORCODE),
            ("Số máy", x => x.ENGINENO),
            ("Kho hiện tại", x => x.STORAGECODECURRENT),
            ("Ngày về kho", x => x.STOREDATE),
            ("Ngày kiểm tra CL", x => x.CV_CQSTARTDATE),
            ("Số ngày tồn kho", x => x.RANGE_DATE),
            ("Giá xe kế hoạch", x => x.UNITPRICE),
            ("Tổng giá trị", x => x.TOTALPRICE),
            ("Tổng", x => x.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 77. RptStatisticHTCStock03 — Thống kê tồn kho HTC theo tuần giao xe
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStock03Service
{
    Task<PagedResult<RptStatistic_HTCStock03Dto>> SearchAsync(RptStatisticHTCStock03SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStock03SearchFilter filter);
}

public class RptStatisticHTCStock03Service(AppDbContext db) : IRptStatisticHTCStock03Service
{
    private async Task<List<RptStatistic_HTCStock03Dto>> QueryAllAsync(RptStatisticHTCStock03SearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_HTCStock03_HQ);
        var tDate = (f.TDate ?? DateTime.Today).Date;
        var tEnd = tDate.AddDays(1).AddTicks(-1);
        var beginThisWeek = tDate.AddDays(-(int)tDate.DayOfWeek);
        var next1Week = beginThisWeek.AddDays(7);
        var next2Week = beginThisWeek.AddDays(14);
        var refMax = new DateTime(2100, 1, 1);

        var zoneFilter = (f.ZoneCode ?? "").Trim();
        var rangeFilter = (f.DeliveryRangeType ?? "").Trim();

        var cdodOutCarIds = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved
                      || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
                     && d.DeliveryOutDate != null
                     && d.DeliveryOutDate <= tEnd)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var cdoLatest = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved
                     || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First(), StringComparer.OrdinalIgnoreCase);

        var carsByVin = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelDate == null && c.VIN != null && c.VIN != "")
            .ToListAsync())
            .GroupBy(c => c.VIN!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var grtByCar = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                     && (d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                     && d.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                     && d.GuaranteeDetailStatus != CarCarConst.Stage.Rejected)
            .AsNoTracking().ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Guarantee!, StringComparer.OrdinalIgnoreCase);

        var dealerArea = await TurboBWave6ReportHelper.BuildDealerAreaMapAsync(db);
        var dealerNames = await TurboBWave6ReportHelper.BuildDealerNameMapAsync(db);
        var vins = await db.CarVins.AsNoTracking().ToListAsync();

        var rows = new List<RptStatistic_HTCStock03Dto>();
        foreach (var v in vins)
        {
            carsByVin.TryGetValue(v.VIN, out var cc);
            if (cc != null && cdodOutCarIds.Contains(cc.CarId)) continue;

            var refDate = (v.CQStartDate ?? v.CQExpectedDate ?? refMax).Date;
            if (refDate >= next2Week) continue; // Report.2.cs:994: t.RefDate < @strTDate_Next2Week

            string dlvRange;
            if (refDate <= tDate) dlvRange = "DlvImmediate";
            else if (refDate < next1Week) dlvRange = "DlvThisWeek";
            else dlvRange = "DlvNextWeek";

            if (!string.IsNullOrEmpty(rangeFilter) && !string.Equals(dlvRange, rangeFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            var dealerCode = cc?.DealerCode ?? "HTC";
            dealerArea.TryGetValue(dealerCode, out var zone);
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(zone, zoneFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            dealerNames.TryGetValue(dealerCode, out var dealerName);
            CarDeliveryOrderDetail? cdo = null;
            PmtGuarantee? grt = null;
            if (cc != null)
            {
                cdoLatest.TryGetValue(cc.CarId, out cdo);
                grtByCar.TryGetValue(cc.CarId, out grt);
            }

            rows.Add(new RptStatistic_HTCStock03Dto
            {
                VIN = v.VIN,
                CARID = cc?.CarId,
                DEALERCODE = dealerCode,
                DEALERNAME = dealerName ?? dealerCode,
                CCSPECCODE = cc?.SpecCode,
                CCMODELCODE = cc?.ModelCode,
                CCCOLORCODE = cc?.ColorCode,
                CVSPECCODE = v.SpecCode,
                CVMODELCODE = v.ModelCode,
                CVMODELNAME = v.ModelCode,
                CVCOLORCODE = v.ColorCode,
                ACTUALSPEC = v.ActualSpec ?? v.SpecCode,
                AC_SPECDESCRIPTION = cc?.SpecDescription ?? v.InvoiceSpecName ?? v.SpecCode,
                STORAGECODECURRENT = v.StorageCodeCurrent,
                STOREDATE = v.StoreDate,
                CQEXPECTEDDATE = v.CQExpectedDate,
                CQSTARTDATE = v.CQStartDate,
                CQENDDATE = v.CQEndDate,
                CUSTOMSCLEARANCEDATE = v.CustomsClearanceDate,
                CODATE = v.CODate,
                DOCUMENTSSTATUS = v.DocumentsStatus,
                SOCODE = cc?.SOCode,
                GUARANTEENO = grt?.GuaranteeNo,
                BANKCODE = grt?.BankCode,
                DELIVERYORDERNO = cdo?.DeliveryOrderNo,
                DELIVERYOUTDATE = cdo?.DeliveryOutDate,
                REFDATE = v.CQStartDate ?? v.CQExpectedDate,
                DELIVERYRANGETYPE = dlvRange,
                ZONECODE = zone,
                ZONENAME = zone,
                TOTAL = 1m
            });
        }

        return rows.OrderBy(r => r.DELIVERYRANGETYPE).ThenBy(r => r.DEALERCODE).ThenBy(r => r.VIN).ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCStock03Dto>> SearchAsync(RptStatisticHTCStock03SearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStock03SearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("VIN", x => x.VIN),
            ("Mã xe", x => x.CARID),
            ("Đại lý", x => x.DEALERCODE),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Mã màu", x => x.CVCOLORCODE),
            ("Ngày kiểm tra CL", x => x.CQSTARTDATE),
            ("Ngày dự kiến CL", x => x.CQEXPECTEDDATE),
            ("Ngày tham chiếu", x => x.REFDATE),
            ("Phân loại giao xe", x => x.DELIVERYRANGETYPE),
            ("Phân vùng", x => x.ZONECODE),
            ("Số LXX", x => x.DELIVERYORDERNO),
            ("Tổng", x => x.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 78. RptStatisticHTCStockOut01 — Báo cáo LXX, xuất kho
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStockOut01Service
{
    Task<PagedResult<RptStatistic_HTCStockOut01_DetailDto>> SearchAsync(RptStatisticHTCStockOut01SearchFilter filter);
    Task<PagedResult<RptStatistic_HTCStockOut01SummaryDto>> SearchSummaryAsync(RptStatisticHTCStockOut01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStockOut01SearchFilter filter);
}

public class RptStatisticHTCStockOut01Service(AppDbContext db) : IRptStatisticHTCStockOut01Service
{
    private static void ValidateFilters(RptStatisticHTCStockOut01SearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_HTCStockOut01_Get);
        TurboBWave6ReportHelper.ValidateDateRange(f.OSOApprovedDate2From, f.OSOApprovedDate2To,
            TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidOSOApprovedDate2From, "duyệt ĐH C2");
        TurboBWave6ReportHelper.ValidateDateRange(f.CDODeliveryOutDateFrom, f.CDODeliveryOutDateTo,
            TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidCDODeliveryOutDateFrom, "xuất kho");
        TurboBWave6ReportHelper.ValidateDateRange(f.OSOApprovedDateFrom, f.OSOApprovedDateTo,
            TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidOSOApprovedDateFrom, "xác nhận ĐH");
        TurboBWave6ReportHelper.ValidateDateRange(f.CDOApprovedDate2From, f.CDOApprovedDate2To,
            TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidCDOApprovedDate2From, "duyệt LXX A2");
        TurboBWave6ReportHelper.ValidateDateRange(f.CDOCreatedDateFrom, f.CDOCreatedDateTo,
            TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidCDOCreatedDateFrom, "tạo LXX");
        TurboBWave6ReportHelper.ValidateDateRange(f.HTCInvoiceDateFrom, f.HTCInvoiceDateTo,
            TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidHTCInvoiceDateFrom, "xuất hóa đơn HTC");
    }

    private async Task<List<RptStatistic_HTCStockOut01_DetailDto>> QueryDetailAsync(RptStatisticHTCStockOut01SearchFilter f)
    {
        ValidateFilters(f);

        var qDtl = db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null
                     && (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved
                         || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished));

        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.DealerCodeInput);
            qDtl = qDtl.Where(d => EF.Functions.Like(d.DeliveryOrder!.DealerCode, pat, "\\"));
        }
        if (f.CDODeliveryOutDateFrom.HasValue)
            qDtl = qDtl.Where(d => d.DeliveryOutDate != null && d.DeliveryOutDate >= f.CDODeliveryOutDateFrom.Value.Date);
        if (f.CDODeliveryOutDateTo.HasValue)
            qDtl = qDtl.Where(d => d.DeliveryOutDate != null && d.DeliveryOutDate <= f.CDODeliveryOutDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.CDOApprovedDate2From.HasValue)
            qDtl = qDtl.Where(d => d.DeliveryOrder!.ApprovedDate2 != null && d.DeliveryOrder.ApprovedDate2 >= f.CDOApprovedDate2From.Value.Date);
        if (f.CDOApprovedDate2To.HasValue)
            qDtl = qDtl.Where(d => d.DeliveryOrder!.ApprovedDate2 != null && d.DeliveryOrder.ApprovedDate2 <= f.CDOApprovedDate2To.Value.Date.AddDays(1).AddTicks(-1));
        if (f.CDOCreatedDateFrom.HasValue)
            qDtl = qDtl.Where(d => d.DeliveryOrder!.CreatedDate >= f.CDOCreatedDateFrom.Value.Date);
        if (f.CDOCreatedDateTo.HasValue)
            qDtl = qDtl.Where(d => d.DeliveryOrder!.CreatedDate <= f.CDOCreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var dtls = await qDtl.AsNoTracking().ToListAsync();
        if (dtls.Count == 0) return [];

        var carsById = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelDate == null)
            .ToListAsync())
            .ToDictionary(c => c.CarId, StringComparer.OrdinalIgnoreCase);

        var vinMap = (await db.CarVins.AsNoTracking().ToListAsync())
            .ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var soMap = (await db.OrdSalesOrderRoots.AsNoTracking().ToListAsync())
            .ToDictionary(o => o.SORCode, StringComparer.OrdinalIgnoreCase);

        var invMap = (await db.VatHtcInvoiceDetails.AsNoTracking()
            .Include(i => i.Invoice)
            .Where(i => i.HTCStatusDetail == VatHtcInvoiceConst.Status.Finished
                     && i.Invoice != null && i.Invoice.VatHTCStatus == VatHtcInvoiceConst.Status.Finished)
            .ToListAsync())
            .GroupBy(i => i.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.HTCInvoiceCode).First(), StringComparer.OrdinalIgnoreCase);

        var grtByCar = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(g => g.Guarantee)
            .Where(g => g.Guarantee != null
                     && (g.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || g.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                     && g.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                     && g.GuaranteeDetailStatus != CarCarConst.Stage.Rejected)
            .AsNoTracking().ToListAsync())
            .GroupBy(g => g.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Guarantee!, StringComparer.OrdinalIgnoreCase);

        var dealerArea = await TurboBWave6ReportHelper.BuildDealerAreaMapAsync(db);
        var dealerNames = await TurboBWave6ReportHelper.BuildDealerNameMapAsync(db);

        var soFilter = (f.SOCode ?? "").Trim();
        var modelFilter = (f.ModelCode ?? "").Trim();
        var zoneFilter = (f.ZoneCode ?? "").Trim();

        var rows = new List<RptStatistic_HTCStockOut01_DetailDto>();
        foreach (var d in dtls)
        {
            if (!carsById.TryGetValue(d.CarId, out var cc)) continue;
            if (!string.IsNullOrEmpty(soFilter) && !string.Equals(cc.SOCode, soFilter, StringComparison.OrdinalIgnoreCase)) continue;

            CarVin? cv = null;
            if (!string.IsNullOrWhiteSpace(cc.VIN)) vinMap.TryGetValue(cc.VIN, out cv);
            var mCode = cv?.ModelCode ?? cc.ModelCode;
            if (!string.IsNullOrEmpty(modelFilter) && !string.Equals(mCode, modelFilter, StringComparison.OrdinalIgnoreCase)) continue;

            OrdSalesOrderRoot? so = null;
            if (!string.IsNullOrWhiteSpace(cc.SOCode)) soMap.TryGetValue(cc.SOCode, out so);
            var osoAppr2 = so?.ApprDTime ?? cc.ApprovedDate;
            var osodAppr = cc.ApprovedDate ?? so?.ApprDTime;

            if (f.OSOApprovedDate2From.HasValue && (!osoAppr2.HasValue || osoAppr2.Value < f.OSOApprovedDate2From.Value.Date)) continue;
            if (f.OSOApprovedDate2To.HasValue && (!osoAppr2.HasValue || osoAppr2.Value > f.OSOApprovedDate2To.Value.Date.AddDays(1).AddTicks(-1))) continue;
            if (f.OSOApprovedDateFrom.HasValue && (!osodAppr.HasValue || osodAppr.Value < f.OSOApprovedDateFrom.Value.Date)) continue;
            if (f.OSOApprovedDateTo.HasValue && (!osodAppr.HasValue || osodAppr.Value > f.OSOApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1))) continue;

            VatHtcInvoiceDetail? inv = null;
            if (!string.IsNullOrWhiteSpace(cc.VIN)) invMap.TryGetValue(cc.VIN, out inv);
            var invDate = inv?.Invoice?.HTCInvoiceDate;
            if (f.HTCInvoiceDateFrom.HasValue && (!invDate.HasValue || invDate.Value < f.HTCInvoiceDateFrom.Value.Date)) continue;
            if (f.HTCInvoiceDateTo.HasValue && (!invDate.HasValue || invDate.Value > f.HTCInvoiceDateTo.Value.Date.AddDays(1).AddTicks(-1))) continue;

            var dlrCode = d.DeliveryOrder!.DealerCode;
            dealerArea.TryGetValue(dlrCode, out var area);
            var zone = so?.AreaCode ?? area;
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(zone, zoneFilter, StringComparison.OrdinalIgnoreCase)) continue;

            dealerNames.TryGetValue(dlrCode, out var dlrName);
            grtByCar.TryGetValue(cc.CarId, out var grt);

            rows.Add(new RptStatistic_HTCStockOut01_DetailDto
            {
                CARID = cc.CarId,
                VIN = cc.VIN,
                DEALERCODE = dlrCode,
                DEALERNAME = dlrName ?? dlrCode,
                CCSPECCODE = cc.SpecCode,
                CCMODELCODE = cc.ModelCode,
                CCCOLORCODE = cc.ColorCode,
                CVSPECCODE = cv?.SpecCode ?? d.SpecCode,
                CVMODELCODE = mCode,
                CVMODELNAME = mCode,
                CVCOLORCODE = cv?.ColorCode ?? d.ColorCode,
                ENGINENO = cv?.EngineNo ?? d.CVEngineNo,
                ACTUALSPEC = cv?.ActualSpec ?? d.ActualSpec ?? cc.SpecCode,
                AC_SPECDESCRIPTION = d.AC_SpecDescription ?? cc.SpecDescription ?? d.SpecDescription,
                SOCODE = cc.SOCode,
                OSO_APPROVEDDATE2 = osoAppr2,
                OSOD_APPROVEDDATE = osodAppr,
                DELIVERYORDERNO = d.DeliveryOrderNo,
                CDO_APPROVEDDATE2 = d.DeliveryOrder.ApprovedDate2,
                CDOD_DELIVERYOUTDATE = d.DeliveryOutDate,
                CDOD_DELIVERYOUTMONTH = d.DeliveryOutDate?.ToString("yyyy-MM"),
                HTCINVOICECODE = inv?.HTCInvoiceCode,
                HTCINVOICEDATE = invDate,
                HTCINVOICEDATEMONTH = invDate?.ToString("yyyy-MM"),
                PRODUCTIONYEAR = cv?.VINYear ?? cv?.ProductionYearActual,
                COYEAR = cv?.CODate?.ToString("yyyy"),
                ZONECODE = zone,
                ZONENAME = so?.AreaName ?? zone,
                AREACODE = area,
                GUARANTEENO = grt?.GuaranteeNo ?? d.PMGBankGuaranteeNo,
                BANKCODE = grt?.BankCode ?? d.BankCode,
                UNITPRICEACTUAL = cc.UnitPriceActual,
                TOTAL = 1
            });
        }

        return rows.OrderByDescending(r => r.CDOD_DELIVERYOUTDATE).ThenBy(r => r.DEALERCODE).ThenBy(r => r.CARID).ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCStockOut01_DetailDto>> SearchAsync(RptStatisticHTCStockOut01SearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryDetailAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_HTCStockOut01SummaryDto>> SearchSummaryAsync(RptStatisticHTCStockOut01SearchFilter filter)
    {
        var details = await QueryDetailAsync(filter);
        var grouped = details
            .GroupBy(x => (x.CVMODELCODE ?? "", x.CVSPECCODE ?? "", x.ACTUALSPEC ?? ""))
            .Select(g =>
            {
                var first = g.First();
                return new RptStatistic_HTCStockOut01SummaryDto
                {
                    CVModelCode = first.CVMODELCODE,
                    CVSpecCode = first.CVSPECCODE,
                    CVSpecDescription = first.AC_SPECDESCRIPTION,
                    ActualSpec = first.ACTUALSPEC,
                    AC_SpecDescription = first.AC_SPECDESCRIPTION,
                    Total = g.Sum(x => x.TOTAL)
                };
            })
            .OrderBy(r => r.CVModelCode)
            .ThenBy(r => r.CVSpecCode)
            .ToList();
        return TurboBWave6ReportHelper.PageList(grouped, filter.PageIndex, filter.PageSize);
    }

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStockOut01SearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryDetailAsync(filter),
            ("Mã xe", x => x.CARID),
            ("VIN", x => x.VIN),
            ("Đại lý", x => x.DEALERCODE),
            ("Tên đại lý", x => x.DEALERNAME),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Spec thực tế", x => x.ACTUALSPEC),
            ("Số đơn hàng", x => x.SOCODE),
            ("Số LXX", x => x.DELIVERYORDERNO),
            ("Ngày xuất kho", x => x.CDOD_DELIVERYOUTDATE),
            ("Ngày duyệt LXX A2", x => x.CDO_APPROVEDDATE2),
            ("Số HĐ HTC", x => x.HTCINVOICECODE),
            ("Ngày HĐ HTC", x => x.HTCINVOICEDATE),
            ("Phân vùng", x => x.ZONECODE),
            ("Số bảo lãnh", x => x.GUARANTEENO),
            ("Đơn giá", x => x.UNITPRICEACTUAL),
            ("Tổng", x => x.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 79. RptStatisticHTCStockOut02 — Xuất kho HTC theo ngày 1..31 (Dealer/Model)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStockOut02Service
{
    Task<PagedResult<RptStatistic_HTCStockOut02Dto>> SearchAsync(RptStatisticHTCStockOut02SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStockOut02SearchFilter filter);
}

public class RptStatisticHTCStockOut02Service(AppDbContext db) : IRptStatisticHTCStockOut02Service
{
    private async Task<List<RptStatistic_HTCStockOut02Dto>> QueryAllAsync(RptStatisticHTCStockOut02SearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_HTCStockOut02_Get);
        var rptType = string.IsNullOrWhiteSpace(f.ReportType) ? "Dealer" : f.ReportType.Trim();
        if (!string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(rptType, "Model", StringComparison.OrdinalIgnoreCase))
        {
            throw new CarDomainException(TurboBWave6Errors.RptStatistic_HTCStockOut02X_InvalidGroupByList,
                $"ReportType '{f.ReportType}' không hợp lệ (chỉ nhận 'Dealer' hoặc 'Model').", 400);
        }

        var normMonth = TurboBWave6ReportHelper.NormalizeMonth(f.MonthReport, TurboBWave6Errors.RptStatistic_HTCStockOut02_Get);
        var mStart = string.IsNullOrEmpty(normMonth)
            ? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            : DateTime.ParseExact(normMonth, "yyyy-MM", CultureInfo.InvariantCulture);
        var mEnd = mStart.AddMonths(1).AddTicks(-1);

        var dealerFilterSet = string.IsNullOrWhiteSpace(f.LstDealerCode)
            ? null
            : f.LstDealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var modelFilterSet = string.IsNullOrWhiteSpace(f.LstModelCode)
            ? null
            : f.LstModelCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var dtls = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOutDate != null
                     && d.DeliveryOutDate >= mStart && d.DeliveryOutDate <= mEnd
                     && (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished))
            .ToListAsync();

        var carsById = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelDate == null)
            .ToListAsync())
            .ToDictionary(c => c.CarId, StringComparer.OrdinalIgnoreCase);
        var dealerNames = await TurboBWave6ReportHelper.BuildDealerNameMapAsync(db);

        var bucket = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in dtls)
        {
            if (!carsById.TryGetValue(d.CarId, out var cc)) continue;
            var dealerCode = d.DeliveryOrder?.DealerCode ?? cc.DealerCode;
            if (dealerFilterSet != null && !dealerFilterSet.Contains(dealerCode)) continue;
            if (modelFilterSet != null && !modelFilterSet.Contains(cc.ModelCode)) continue;

            var key = string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase) ? dealerCode : cc.ModelCode;
            if (!bucket.TryGetValue(key, out var days))
            {
                days = new int[32];
                bucket[key] = days;
            }
            var day = d.DeliveryOutDate!.Value.Day;
            if (day >= 1 && day <= 31) days[day]++;
        }

        var rows = new List<RptStatistic_HTCStockOut02Dto>();
        foreach (var (key, days) in bucket)
        {
            var isDealer = string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase);
            dealerNames.TryGetValue(key, out var dName);
            rows.Add(new RptStatistic_HTCStockOut02Dto
            {
                DealerCode = isDealer ? key : null,
                DealerName = isDealer ? (dName ?? key) : null,
                CCModelCode = isDealer ? null : key,
                TOTAL = days.Skip(1).Sum(),
                Day01 = days[1], Day02 = days[2], Day03 = days[3], Day04 = days[4], Day05 = days[5],
                Day06 = days[6], Day07 = days[7], Day08 = days[8], Day09 = days[9], Day10 = days[10],
                Day11 = days[11], Day12 = days[12], Day13 = days[13], Day14 = days[14], Day15 = days[15],
                Day16 = days[16], Day17 = days[17], Day18 = days[18], Day19 = days[19], Day20 = days[20],
                Day21 = days[21], Day22 = days[22], Day23 = days[23], Day24 = days[24], Day25 = days[25],
                Day26 = days[26], Day27 = days[27], Day28 = days[28], Day29 = days[29], Day30 = days[30],
                Day31 = days[31]
            });
        }

        var sorted = rows.OrderByDescending(x => x.TOTAL).ThenBy(x => x.DealerCode ?? x.CCModelCode).ToList();
        int rank = 0, lastTotal = int.MinValue, idx = 0;
        foreach (var row in sorted)
        {
            idx++;
            if (row.TOTAL != lastTotal)
            {
                rank = idx;
                lastTotal = row.TOTAL;
            }
            row.LEVEL = rank;
        }
        return sorted;
    }

    public async Task<PagedResult<RptStatistic_HTCStockOut02Dto>> SearchAsync(RptStatisticHTCStockOut02SearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStockOut02SearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Hạng (LEVEL)", x => x.LEVEL),
            ("Đại lý", x => x.DealerCode),
            ("Tên đại lý", x => x.DealerName),
            ("Model", x => x.CCModelCode),
            ("Tổng", x => x.TOTAL),
            ("D01", x => x.Day01), ("D02", x => x.Day02), ("D03", x => x.Day03), ("D04", x => x.Day04), ("D05", x => x.Day05),
            ("D06", x => x.Day06), ("D07", x => x.Day07), ("D08", x => x.Day08), ("D09", x => x.Day09), ("D10", x => x.Day10),
            ("D11", x => x.Day11), ("D12", x => x.Day12), ("D13", x => x.Day13), ("D14", x => x.Day14), ("D15", x => x.Day15),
            ("D16", x => x.Day16), ("D17", x => x.Day17), ("D18", x => x.Day18), ("D19", x => x.Day19), ("D20", x => x.Day20),
            ("D21", x => x.Day21), ("D22", x => x.Day22), ("D23", x => x.Day23), ("D24", x => x.Day24), ("D25", x => x.Day25),
            ("D26", x => x.Day26), ("D27", x => x.Day27), ("D28", x => x.Day28), ("D29", x => x.Day29), ("D30", x => x.Day30),
            ("D31", x => x.Day31));
}

// ═══════════════════════════════════════════════════════════════════════════
// 80. RptStatisticHTCStockOutOnWay — Báo cáo xe trên đường
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStockOutOnWayService
{
    Task<PagedResult<RptStatistic_HTCStockOutOnWayDto>> SearchAsync(RptStatisticHTCStockOutOnWaySearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStockOutOnWaySearchFilter filter);
}

public class RptStatisticHTCStockOutOnWayService(AppDbContext db) : IRptStatisticHTCStockOutOnWayService
{
    private async Task<List<RptStatistic_HTCStockOutOnWayDto>> QueryAllAsync(RptStatisticHTCStockOutOnWaySearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_HTCStockOutOnWay_Get);
        var tEnd = (f.TDate ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

        var qDtl = db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null
                     && (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
                     && d.DeliveryOutDate != null && d.DeliveryOutDate <= tEnd
                     && d.DeliveryEndDate == null);

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.DealerCode);
            qDtl = qDtl.Where(d => EF.Functions.Like(d.DeliveryOrder!.DealerCode, pat, "\\"));
        }

        var dtls = await qDtl.AsNoTracking().ToListAsync();
        if (dtls.Count == 0) return [];

        var carsById = (await db.CarCars.AsNoTracking().ToListAsync())
            .ToDictionary(c => c.CarId, StringComparer.OrdinalIgnoreCase);
        var vinMap = (await db.CarVins.AsNoTracking().ToListAsync())
            .ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var transpMap = (await db.StoTranspReqDetails.AsNoTracking()
            .Include(t => t.TranspReq)
            .Where(t => t.TranspReq != null && (t.TranspReqDtlStatus == "A" || t.TranspReqDtlStatus == "F"))
            .ToListAsync())
            .GroupBy(t => (t.CarId ?? "", t.RefOrdNo), TupleOrdinalComparer.Instance)
            .ToDictionary(g => g.Key, g => g.First(), TupleOrdinalComparer.Instance);

        var transpFilter = (f.TransporterCode ?? "").Trim();
        var rows = new List<RptStatistic_HTCStockOutOnWayDto>();

        foreach (var d in dtls)
        {
            carsById.TryGetValue(d.CarId, out var cc);
            CarVin? cv = null;
            var vin = cc?.VIN ?? d.DeliveryVIN;
            if (!string.IsNullOrWhiteSpace(vin)) vinMap.TryGetValue(vin, out cv);

            transpMap.TryGetValue((d.CarId, d.DeliveryOrderNo), out var trDtl);
            var trCode = trDtl?.TranspReq?.TransporterCode;
            if (!string.IsNullOrEmpty(transpFilter) && !string.Equals(trCode, transpFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            rows.Add(new RptStatistic_HTCStockOutOnWayDto
            {
                CARID = d.CarId,
                DEALERCODE = d.DeliveryOrder!.DealerCode,
                CCSPECCODE = cc?.SpecCode ?? d.SpecCode,
                CCMODELCODE = cc?.ModelCode ?? d.ModelCode,
                CCCOLORCODE = cc?.ColorCode ?? d.ColorCode,
                CCSOCODE = cc?.SOCode ?? d.OSOSOCode,
                VIN = vin,
                CVSPECCODE = cv?.SpecCode,
                CVMODELCODE = cv?.ModelCode ?? d.ModelCode,
                CVCOLORCODE = cv?.ColorCode ?? d.VINColorCode,
                CVENGINENO = cv?.EngineNo ?? d.CVEngineNo,
                CVKEYNO = cv?.KeyNo,
                TYPECB = cv?.TypeCB ?? trDtl?.TypeCB,
                LOAITHUNG = cv?.LoaiThung,
                LOAITHUNGTEXT = cv?.LoaiThung,
                DELIVERYORDERNO = d.DeliveryOrderNo,
                CDODSTORAGECODE = d.StorageCode,
                CDODDELIVERYVIN = d.DeliveryVIN,
                CDODDELIVERYSTARTDATE = d.DeliveryStartDate,
                CDODDELIVERYOUTDATE = d.DeliveryOutDate,
                CDODDELIVERYEXPECTEDDATE = d.DeliveryExpectedDate,
                CDODTRANSPORTMINUTESEXPECTEDDATE = d.TransportMinutesExpectedDate,
                TRANSPORTREQNO = trDtl?.TranspReqNo,
                CTRTRANSPORTERCODE = trCode,
                TRANSPORTERNAME = trDtl?.TranspReq?.TransporterName,
                SPECDESCRIPTION = cc?.SpecDescription ?? d.SpecDescription,
                COLOR_VN_COMBINED = d.VIN_Color_VN_Combined ?? trDtl?.ColorExtNameVN,
                TOTAL = 1m
            });
        }

        return rows.OrderByDescending(r => r.CDODDELIVERYOUTDATE).ThenBy(r => r.DEALERCODE).ThenBy(r => r.CARID).ToList();
    }

    private sealed class TupleOrdinalComparer : IEqualityComparer<(string, string)>
    {
        public static readonly TupleOrdinalComparer Instance = new();
        public bool Equals((string, string) x, (string, string) y)
            => string.Equals(x.Item1, y.Item1, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item2, y.Item2, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode((string, string) obj)
            => HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Item1),
                                StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Item2));
    }

    public async Task<PagedResult<RptStatistic_HTCStockOutOnWayDto>> SearchAsync(RptStatisticHTCStockOutOnWaySearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStockOutOnWaySearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã xe", x => x.CARID),
            ("Mã đại lý", x => x.DEALERCODE),
            ("VIN", x => x.VIN),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Số đơn hàng", x => x.CCSOCODE),
            ("Số LXX", x => x.DELIVERYORDERNO),
            ("Kho xuất", x => x.CDODSTORAGECODE),
            ("Ngày xuất kho", x => x.CDODDELIVERYOUTDATE),
            ("Ngày đến dự kiến", x => x.CDODDELIVERYEXPECTEDDATE),
            ("Số YC vận tải", x => x.TRANSPORTREQNO),
            ("Mã nhà VT", x => x.CTRTRANSPORTERCODE),
            ("Tên nhà VT", x => x.TRANSPORTERNAME),
            ("Tổng", x => x.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 81. RptStatisticPIInStock — Báo cáo Tồn PI
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticPIInStockService
{
    Task<PagedResult<RptStatistic_PIInStockDto>> SearchAsync(RptStatisticPIInStockSearchFilter filter);
    Task<PagedResult<RptStatistic_PIInStockDetailDto>> SearchDetailAsync(RptStatisticPIInStockSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticPIInStockSearchFilter filter);
}

public class RptStatisticPIInStockService(AppDbContext db) : IRptStatisticPIInStockService
{
    private async Task<(List<RptStatistic_PIInStockDto> Summary, List<RptStatistic_PIInStockDetailDto> Details)> ComputeAsync(RptStatisticPIInStockSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStatistic_PIInStock_Get);
        if (!f.DateTo.HasValue)
        {
            throw new CarDomainException(TurboBWave6Errors.RptStatisticPIInStock_Search_DateToNullOrEmpty,
                "Ngày chốt tồn PI (DateTo) không được để trống.", 400);
        }

        var dateToEnd = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
        var mFrom = TurboBWave6ReportHelper.NormalizeMonth(f.ProductMonthFrom, TurboBWave6Errors.RptStatistic_PIInStock_Get);
        var mTo = TurboBWave6ReportHelper.NormalizeMonth(f.ProductMonthTo, TurboBWave6Errors.RptStatistic_PIInStock_Get);
        if (!string.IsNullOrEmpty(mFrom) && !string.IsNullOrEmpty(mTo) && string.CompareOrdinal(mFrom, mTo) > 0)
            throw new CarDomainException(TurboBWave6Errors.RptStatistic_PIInStock_Get,
                $"Tháng sản xuất từ ({mFrom}) lớn hơn tháng đến ({mTo}).", 400);

        var pis = await db.OrdPerformanceInvoices.AsNoTracking()
            .Include(p => p.Details)
            .ToListAsync();

        var filteredDtls = new List<(OrdPerformanceInvoice Header, OrdPerformanceInvoiceDetail Dtl)>();
        var woSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var pi in pis)
        {
            var pm = pi.ProductionMonth.Length >= 7 ? pi.ProductionMonth[..7] : pi.ProductionMonth;
            if (!string.IsNullOrEmpty(mFrom) && string.CompareOrdinal(pm, mFrom) < 0) continue;
            if (!string.IsNullOrEmpty(mTo) && string.CompareOrdinal(pm, mTo) > 0) continue;

            foreach (var d in pi.Details)
            {
                if (d.Quantity <= 0) continue;
                filteredDtls.Add((pi, d));
                if (!string.IsNullOrWhiteSpace(d.WorkOrderNo)) woSet.Add(d.WorkOrderNo);
            }
        }

        var pls = (await db.CtPackingLists.AsNoTracking().ToListAsync())
            .ToDictionary(p => p.PackingListNo, StringComparer.OrdinalIgnoreCase);
        var lcs = (await db.CtLcs.AsNoTracking().ToListAsync())
            .ToDictionary(l => l.LCNo, StringComparer.OrdinalIgnoreCase);
        var vins = await db.CarVins.AsNoTracking()
            .Where(v => v.WorkOrderNo != null && v.PackingListNo != null && v.PackingListNo != "")
            .ToListAsync();

        var piCount = new Dictionary<(string Contract, string Wo, string Model, string Spec, string Color), int>(PiKeyComparer.Instance);
        var shipCount = new Dictionary<(string Contract, string Wo, string Model, string Spec, string Color), int>(PiKeyComparer.Instance);
        var portCount = new Dictionary<(string Contract, string Wo, string Model, string Spec, string Color), int>(PiKeyComparer.Instance);
        var details = new List<RptStatistic_PIInStockDetailDto>();

        foreach (var (hdr, d) in filteredDtls)
        {
            var key = (d.ContractNo ?? "", d.WorkOrderNo, d.ModelCode, d.SpecCode, d.ColorCode);
            piCount[key] = piCount.GetValueOrDefault(key) + d.Quantity;
            details.Add(new RptStatistic_PIInStockDetailDto
            {
                LoaiDuLieu = "PI",
                CCOCONTRACTNO = d.ContractNo,
                WWOWORKORDERNO = d.WorkOrderNo,
                PRODUCTIONMONTH = hdr.ProductionMonth,
                MODELCODE = d.ModelCode,
                SPECCODE = d.SpecCode,
                COLORCODE = d.ColorCode,
                QUANTITY = d.Quantity
            });
        }

        foreach (var v in vins)
        {
            if (string.IsNullOrWhiteSpace(v.WorkOrderNo) || !woSet.Contains(v.WorkOrderNo)) continue;
            if (string.IsNullOrWhiteSpace(v.PackingListNo) || !pls.TryGetValue(v.PackingListNo, out var pl)) continue;
            var contractNo = pl.ContractNo ?? (lcs.TryGetValue(pl.LCNo, out var lc) ? lc.ContractNo : "");
            var key = (contractNo, v.WorkOrderNo, v.ModelCode ?? "", v.SpecCode ?? "", v.ColorCode ?? "");
            if (!piCount.ContainsKey(key)) continue;

            if (pl.ShippingDateEnd.HasValue && pl.ShippingDateEnd.Value <= dateToEnd)
            {
                portCount[key] = portCount.GetValueOrDefault(key) + 1;
                details.Add(new RptStatistic_PIInStockDetailDto
                {
                    LoaiDuLieu = "DaToiCang",
                    CCOCONTRACTNO = contractNo,
                    WWOWORKORDERNO = v.WorkOrderNo,
                    VIN = v.VIN,
                    PACKINGLISTNO = v.PackingListNo,
                    PRODUCTIONMONTH = v.ProductionMonth,
                    MODELCODE = v.ModelCode,
                    SPECCODE = v.SpecCode,
                    COLORCODE = v.ColorCode,
                    QUANTITY = 1,
                    SHIPPINGDATESTART = pl.ShippingDateStart,
                    SHIPPINGDATEEND = pl.ShippingDateEnd
                });
            }
            else if (pl.ShippingDateStart.HasValue && pl.ShippingDateStart.Value <= dateToEnd)
            {
                shipCount[key] = shipCount.GetValueOrDefault(key) + 1;
                details.Add(new RptStatistic_PIInStockDetailDto
                {
                    LoaiDuLieu = "DaLenTau",
                    CCOCONTRACTNO = contractNo,
                    WWOWORKORDERNO = v.WorkOrderNo,
                    VIN = v.VIN,
                    PACKINGLISTNO = v.PackingListNo,
                    PRODUCTIONMONTH = v.ProductionMonth,
                    MODELCODE = v.ModelCode,
                    SPECCODE = v.SpecCode,
                    COLORCODE = v.ColorCode,
                    QUANTITY = 1,
                    SHIPPINGDATESTART = pl.ShippingDateStart,
                    SHIPPINGDATEEND = pl.ShippingDateEnd
                });
            }
        }

        var summary = piCount
            .Select(kv =>
            {
                var (contract, wo, model, spec, color) = kv.Key;
                var slPi = kv.Value;
                var slTau = shipCount.GetValueOrDefault(kv.Key);
                var slCang = portCount.GetValueOrDefault(kv.Key);
                return new RptStatistic_PIInStockDto
                {
                    CCOCONTRACTNO = contract,
                    WWOWORKORDERNO = wo,
                    MODELCODE = model,
                    SPECCODE = spec,
                    COLORCODE = color,
                    SOLUONGPI = slPi,
                    SOLUONGDALENTAU = slTau,
                    SOLUONGDATOICANG = slCang,
                    SOLUONGTONPI = slPi - slTau - slCang
                };
            })
            .OrderBy(r => r.CCOCONTRACTNO)
            .ThenBy(r => r.WWOWORKORDERNO)
            .ThenBy(r => r.MODELCODE)
            .ToList();

        return (summary, details);
    }

    private sealed class PiKeyComparer : IEqualityComparer<(string, string, string, string, string)>
    {
        public static readonly PiKeyComparer Instance = new();
        public bool Equals((string, string, string, string, string) x, (string, string, string, string, string) y)
            => string.Equals(x.Item1, y.Item1, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item2, y.Item2, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item3, y.Item3, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item4, y.Item4, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item5, y.Item5, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode((string, string, string, string, string) o)
            => HashCode.Combine(
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item1),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item2),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item3),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item4),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item5));
    }

    public async Task<PagedResult<RptStatistic_PIInStockDto>> SearchAsync(RptStatisticPIInStockSearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_PIInStockDetailDto>> SearchDetailAsync(RptStatisticPIInStockSearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticPIInStockSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("Số HĐ ngoại", x => x.CCOCONTRACTNO),
            ("WorkOrderNo", x => x.WWOWORKORDERNO),
            ("Model", x => x.MODELCODE),
            ("Spec", x => x.SPECCODE),
            ("Mã màu", x => x.COLORCODE),
            ("SL PI", x => x.SOLUONGPI),
            ("SL Đã lên tàu", x => x.SOLUONGDALENTAU),
            ("SL Đã tới cảng", x => x.SOLUONGDATOICANG),
            ("SL Tồn PI", x => x.SOLUONGTONPI));
}

// ═══════════════════════════════════════════════════════════════════════════
// 82. RptStockAndSalesDealer — So sánh tồn kho và bán hàng đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStockAndSalesDealerService
{
    Task<PagedResult<Rpt_StockAndSalesDealerDto>> SearchAsync(RptStockAndSalesDealerSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStockAndSalesDealerSearchFilter filter);
}

public class RptStockAndSalesDealerService(AppDbContext db) : IRptStockAndSalesDealerService
{
    private async Task<List<Rpt_StockAndSalesDealerDto>> QueryAllAsync(RptStockAndSalesDealerSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.Rpt_StockAndSalesDealer_Get);

        // Source RptStockAndSalesDealerController.cs:138: strQtyMonth = intQtymonth + 3
        var qtyMonthCalc = Math.Max(1, (f.QtyMonth ?? 0) + 3);
        var monthOldT1End = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddTicks(-1);
        var saleWindowStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-qtyMonthCalc);

        var statusSet = string.IsNullOrWhiteSpace(f.Status)
            ? null
            : f.Status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var dealerFilter = (f.DealerCode ?? "").Trim();
        var currMonth = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);

        var cars = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.FlagEarlyCancel == CarVinConst.Flag.Inactive && c.CarCancelDate == null)
            .ToListAsync();

        var cdos = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First(), StringComparer.OrdinalIgnoreCase);

        var deals = await db.DlsDeals.AsNoTracking().Include(d => d.Details).ToListAsync();
        var retailCarIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var buyDealerByCar = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var saleCounts = new Dictionary<(string Dealer, string Model), int>(DMComparer.Instance);
        var carMap = cars.ToDictionary(c => c.CarId, StringComparer.OrdinalIgnoreCase);

        foreach (var deal in deals)
        {
            foreach (var dd in deal.Details)
            {
                if (string.IsNullOrWhiteSpace(dd.CarId)) continue;
                if (dd.DeliveryStatus == DlsDealConst.DeliveryStatus.Cancel) continue;

                if (string.IsNullOrWhiteSpace(deal.DealerCodeBuyer))
                {
                    // Bán lẻ tới NTD
                    retailCarIds.Add(dd.CarId);
                    var delivDate = dd.DeliveryDate ?? deal.DealDate;
                    if (delivDate >= saleWindowStart && delivDate <= monthOldT1End && carMap.TryGetValue(dd.CarId, out var c))
                    {
                        var key = (deal.DealerCode, c.ModelCode);
                        saleCounts[key] = saleCounts.GetValueOrDefault(key) + 1;
                    }
                }
                else if (deal.FlagInitDeal == "0" && dd.DeliveryDate.HasValue && dd.DeliveryDate.Value.Date <= DateTime.Today)
                {
                    // Mua ngang giữa 2 ĐL đã nhập kho (MyStt_StockIn = '1') -> đổi đại lý sở hữu sang DealerCodeBuyer
                    buyDealerByCar[dd.CarId] = deal.DealerCodeBuyer;
                }
            }
        }

        var stockCounts = new Dictionary<(string Dealer, string Model), int>(DMComparer.Instance);
        var dealersSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var modelsSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var c in cars)
        {
            if (retailCarIds.Contains(c.CarId)) continue;
            cdos.TryGetValue(c.CarId, out var cdo);
            string st;
            var effectiveDealer = c.DealerCode;
            if (buyDealerByCar.TryGetValue(c.CarId, out var buyDlr))
            {
                st = "BUYDEALER";
                effectiveDealer = buyDlr;
            }
            else if (cdo != null && cdo.DeliveryOutDate.HasValue)
                st = cdo.DeliveryEndDate.HasValue ? "INSTOCK" : "ONWAY";
            else if (c.DeliveryStatus == CarCarConst.Stage.Approved)
                st = "BOChuaXuatKho";
            else if (!string.IsNullOrWhiteSpace(c.VIN))
                st = "BODangMapVIN";
            else
            {
                var ordMonth = (c.ApprovedDate ?? c.CreatedDate).ToString("yyyy-MM", CultureInfo.InvariantCulture);
                var cmp = string.CompareOrdinal(ordMonth, currMonth);
                st = cmp < 0 ? "BOKhongVINQuaKhu" : (cmp == 0 ? "BOKhongVINHienTai" : "BOKhongVINTuongLai");
            }

            if (statusSet != null && !statusSet.Contains(st)) continue;
            var key = (effectiveDealer, c.ModelCode);
            stockCounts[key] = stockCounts.GetValueOrDefault(key) + 1;
            dealersSet.Add(effectiveDealer);
            modelsSet.Add(c.ModelCode);
        }

        if (statusSet == null || statusSet.Contains("OrderNotAppr"))
        {
            var pendingOrds = await db.OrdSalesOrderRoots.AsNoTracking()
                .Include(o => o.Details)
                .Where(o => o.SORStatus == OrdSalesOrderRootConst.Status.Pending)
                .ToListAsync();
            foreach (var o in pendingOrds)
            {
                foreach (var d in o.Details.Where(x => x.QtyRemain > 0))
                {
                    var mdl = d.ModelCode ?? "";
                    var key = (o.DealerCode, mdl);
                    stockCounts[key] = stockCounts.GetValueOrDefault(key) + d.QtyRemain;
                    dealersSet.Add(o.DealerCode);
                    modelsSet.Add(mdl);
                }
            }
        }

        foreach (var (dlr, mdl) in saleCounts.Keys)
        {
            dealersSet.Add(dlr);
            modelsSet.Add(mdl);
        }

        var dealerNames = await TurboBWave6ReportHelper.BuildDealerNameMapAsync(db);
        var rows = new List<Rpt_StockAndSalesDealerDto>();
        foreach (var dlr in dealersSet)
        {
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(dlr, dealerFilter, StringComparison.OrdinalIgnoreCase))
                continue;
            dealerNames.TryGetValue(dlr, out var dlrName);
            foreach (var mdl in modelsSet)
            {
                var key = (dlr, mdl);
                var qtyTk = stockCounts.GetValueOrDefault(key);
                var qtySale = saleCounts.GetValueOrDefault(key);
                if (qtyTk == 0 && qtySale == 0) continue;

                // Source RptStockAndSalesDealerController.cs:284: Math.Ceiling(QtySaleAvg)
                var avgRaw = (decimal)qtySale / qtyMonthCalc;
                var avgCeil = Math.Ceiling(avgRaw);
                var tile = avgCeil > 0 ? Math.Round(qtyTk / avgCeil, 2) : 0m;

                rows.Add(new Rpt_StockAndSalesDealerDto
                {
                    DEALERCODE = dlr,
                    DEALERNAME = dlrName ?? dlr,
                    MODELCODE = mdl,
                    MODELNAME = mdl,
                    QTYTONKHO = qtyTk,
                    QTYSALETOTAL = qtySale,
                    QTYSALEAVG = avgCeil,
                    TILE = tile,
                    QTYMONTHCALC = qtyMonthCalc
                });
            }
        }

        return rows.OrderBy(r => r.DEALERCODE).ThenBy(r => r.MODELCODE).ToList();
    }

    private sealed class DMComparer : IEqualityComparer<(string, string)>
    {
        public static readonly DMComparer Instance = new();
        public bool Equals((string, string) x, (string, string) y)
            => string.Equals(x.Item1, y.Item1, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item2, y.Item2, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode((string, string) o)
            => HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item1),
                                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item2));
    }

    public async Task<PagedResult<Rpt_StockAndSalesDealerDto>> SearchAsync(RptStockAndSalesDealerSearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStockAndSalesDealerSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã đại lý", x => x.DEALERCODE),
            ("Tên đại lý", x => x.DEALERNAME),
            ("Model", x => x.MODELCODE),
            ("Số tháng tính", x => x.QTYMONTHCALC),
            ("Tồn kho ĐL", x => x.QTYTONKHO),
            ("Tổng bán lẻ", x => x.QTYSALETOTAL),
            ("TB bán/tháng", x => x.QTYSALEAVG),
            ("Tỉ lệ tồn/bán", x => x.TILE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 83. RptStockInHTC — Báo cáo tồn kho HTC (theo Model/Màu/Spec)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStockInHTCService
{
    Task<PagedResult<RptStockInHTCDto>> SearchAsync(RptStockInHTCSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStockInHTCSearchFilter filter);
}

public class RptStockInHTCService(AppDbContext db) : IRptStockInHTCService
{
    private async Task<List<RptStockInHTCDto>> QueryAllAsync(RptStockInHTCSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptStockInHTC_Get);

        // Report.2.cs:11756-11780: Car_Car cc where cc.VIN IS NOT NULL and cc.DealerCode = 'HTC'
        // and cc.CarId NOT IN (select CarId from Car_DeliveryOrderDetail where DeliveryOutDate is not null)
        var outCarIds = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.DeliveryOutDate != null)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var qCars = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                     && c.CarCancelDate == null
                     && c.VIN != null && c.VIN != ""
                     && EF.Functions.Like(c.DealerCode, "HTC", "\\"));

        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.ModelCode);
            qCars = qCars.Where(c => EF.Functions.Like(c.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.ColorCode);
            qCars = qCars.Where(c => c.ColorCode != null && EF.Functions.Like(c.ColorCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.SpecCode);
            qCars = qCars.Where(c => EF.Functions.Like(c.SpecCode, pat, "\\"));
        }

        var cars = (await qCars.AsNoTracking().ToListAsync())
            .Where(c => !outCarIds.Contains(c.CarId))
            .ToList();

        return cars
            .GroupBy(c => (c.ModelCode, c.ColorCode ?? "", c.SpecCode))
            .Select(g =>
            {
                var first = g.First();
                return new RptStockInHTCDto
                {
                    MODELCODE = first.ModelCode,
                    COLORCODE = first.ColorCode,
                    SPECCODE = first.SpecCode,
                    SPECDESCRIPTION = first.SpecDescription ?? first.SpecCode,
                    COLOR_VN_COMBINED = first.ColorCode,
                    TOTAL = g.Count()
                };
            })
            .OrderBy(r => r.MODELCODE)
            .ThenBy(r => r.SPECCODE)
            .ThenBy(r => r.COLORCODE)
            .ToList();
    }

    public async Task<PagedResult<RptStockInHTCDto>> SearchAsync(RptStockInHTCSearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStockInHTCSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã Model", x => x.MODELCODE),
            ("Mã màu", x => x.COLORCODE),
            ("Mã Spec", x => x.SPECCODE),
            ("Đặc tả xe", x => x.SPECDESCRIPTION),
            ("Tên màu", x => x.COLOR_VN_COMBINED),
            ("Tổng số", x => x.TOTAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 84. RptTheoDoiKiemTraDatHang — Theo dõi kiểm tra đặt hàng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptTheoDoiKiemTraDatHangService
{
    Task<PagedResult<Rpt_TheoDoiKiemTraDatHangDto>> SearchAsync(RptTheoDoiKiemTraDatHangSearchFilter filter);
    Task<List<Rpt_TheoDoiKiemTraDatHangPlanDto>> SearchPlanAsync(RptTheoDoiKiemTraDatHangSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptTheoDoiKiemTraDatHangSearchFilter filter);
}

public class RptTheoDoiKiemTraDatHangService(AppDbContext db) : IRptTheoDoiKiemTraDatHangService
{
    private static int ParseYear(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new CarDomainException(TurboBWave6Errors.Rpt_TheoDoiKiemTraDatHang_InvalidYearPlan,
                "Năm kế hoạch (YearPlan) không được để trống.", 400);

        var s = raw.Trim();
        if (s.Length == 4 && int.TryParse(s, out var y4) && y4 is >= 2000 and <= 2100)
            return y4;
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt.Year;

        throw new CarDomainException(TurboBWave6Errors.Rpt_TheoDoiKiemTraDatHang_InvalidYearPlan,
            $"Năm kế hoạch '{raw}' không hợp lệ (định dạng yyyy hoặc yyyy-MM-dd).", 400);
    }

    private static int ParseMonthFromField(string? raw, int expectedYear)
    {
        if (string.IsNullOrWhiteSpace(raw)) return 0;
        var s = raw.Trim();
        if (!s.StartsWith(expectedYear.ToString(), StringComparison.Ordinal)) return 0;
        if (s.Length >= 7 && int.TryParse(s.Substring(5, 2), out var m) && m is >= 1 and <= 12)
            return m;
        return 0;
    }

    private async Task<List<Rpt_TheoDoiKiemTraDatHangDto>> QuerySpecAsync(RptTheoDoiKiemTraDatHangSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.Rpt_TheoDoiKiemTraDatHang_Get);
        var year = ParseYear(f.YearPlan);
        var prevDecPrefix = $"{year - 1}-12";
        var yearPrefix = $"{year}-";
        var dealerFilter = (f.DealerCodeInput ?? "").Trim();

        var qEst = db.PlanEstimateOrders.AsNoTracking()
            .Include(e => e.Details)
            .Where(e => e.PLEOrdStatus == PlanEstimateOrderConst.Status.Approved2);
        if (!string.IsNullOrEmpty(dealerFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(dealerFilter);
            qEst = qEst.Where(e => EF.Functions.Like(e.DealerCode, pat, "\\"));
        }
        var estHeaders = await qEst.AsNoTracking().ToListAsync();

        var qOrd = db.OrdSalesOrderRoots.AsNoTracking()
            .Include(o => o.Details)
            .Where(o => o.SOType == OrdSalesOrderRootConst.SOType.Plan);
        if (!string.IsNullOrEmpty(dealerFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(dealerFilter);
            qOrd = qOrd.Where(o => EF.Functions.Like(o.DealerCode, pat, "\\"));
        }
        var ordHeaders = await qOrd.AsNoTracking().ToListAsync();

        var map = new Dictionary<(string Model, string Spec), Rpt_TheoDoiKiemTraDatHangDto>(MSComparer.Instance);
        Rpt_TheoDoiKiemTraDatHangDto GetOrAdd(string model, string spec, string? desc)
        {
            var key = (model, spec);
            if (!map.TryGetValue(key, out var dto))
            {
                dto = new Rpt_TheoDoiKiemTraDatHangDto
                {
                    ModelCode = model,
                    ModelName = model,
                    SpecCode = spec,
                    SpecDescription = desc ?? spec
                };
                map[key] = dto;
            }
            return dto;
        }

        foreach (var e in estHeaders)
        {
            var isPrevDec = e.MonthEstimate.StartsWith(prevDecPrefix, StringComparison.Ordinal);
            var m = ParseMonthFromField(e.MonthEstimate, year);
            if (!isPrevDec && m == 0) continue;

            foreach (var d in e.Details)
            {
                var dto = GetOrAdd(d.ModelCode, d.SpecCode, d.MCS_SpecDescription);
                if (isPrevDec) dto.QtyEOrdN1_Old += d.QtyEOrdN1;
                else AddEst(dto, m, d.QtyEOrdN1);
            }
        }

        foreach (var o in ordHeaders)
        {
            var mStr = o.MonthOrder ?? o.OrderMonth ?? "";
            if (!mStr.StartsWith(yearPrefix, StringComparison.Ordinal)) continue;
            var m = ParseMonthFromField(mStr, year);
            if (m == 0) continue;

            foreach (var d in o.Details)
            {
                var dto = GetOrAdd(d.ModelCode, d.SpecCode, d.SpecDescription);
                if (!string.IsNullOrWhiteSpace(d.ModelName)) dto.ModelName = d.ModelName;
                AddOrd(dto, m, d.RequestedQuantity);
            }
        }

        foreach (var dto in map.Values)
        {
            for (int i = 1; i <= 12; i++)
            {
                var ord = GetOrd(dto, i);
                var estPrev = i == 1 ? dto.QtyEOrdN1_Old : GetEst(dto, i - 1);
                var pct = (ord > 0 && estPrev > 0) ? $"{(ord * 100.0 / estPrev):0.0}%" : "0.0%";
                SetSpecPct(dto, i, pct);
            }
        }

        return map.Values.OrderBy(r => r.ModelCode).ThenBy(r => r.SpecCode).ToList();
    }

    private static void AddOrd(Rpt_TheoDoiKiemTraDatHangDto d, int m, int v)
    {
        switch (m)
        {
            case 1: d.OrdN1 += v; break; case 2: d.OrdN2 += v; break; case 3: d.OrdN3 += v; break;
            case 4: d.OrdN4 += v; break; case 5: d.OrdN5 += v; break; case 6: d.OrdN6 += v; break;
            case 7: d.OrdN7 += v; break; case 8: d.OrdN8 += v; break; case 9: d.OrdN9 += v; break;
            case 10: d.OrdN10 += v; break; case 11: d.OrdN11 += v; break; case 12: d.OrdN12 += v; break;
        }
    }

    private static void AddEst(Rpt_TheoDoiKiemTraDatHangDto d, int m, int v)
    {
        switch (m)
        {
            case 1: d.EstN1 += v; break; case 2: d.EstN2 += v; break; case 3: d.EstN3 += v; break;
            case 4: d.EstN4 += v; break; case 5: d.EstN5 += v; break; case 6: d.EstN6 += v; break;
            case 7: d.EstN7 += v; break; case 8: d.EstN8 += v; break; case 9: d.EstN9 += v; break;
            case 10: d.EstN10 += v; break; case 11: d.EstN11 += v; break; case 12: d.EstN12 += v; break;
        }
    }

    private static int GetOrd(Rpt_TheoDoiKiemTraDatHangDto d, int m) => m switch
    {
        1 => d.OrdN1, 2 => d.OrdN2, 3 => d.OrdN3, 4 => d.OrdN4, 5 => d.OrdN5, 6 => d.OrdN6,
        7 => d.OrdN7, 8 => d.OrdN8, 9 => d.OrdN9, 10 => d.OrdN10, 11 => d.OrdN11, 12 => d.OrdN12, _ => 0
    };

    private static int GetEst(Rpt_TheoDoiKiemTraDatHangDto d, int m) => m switch
    {
        1 => d.EstN1, 2 => d.EstN2, 3 => d.EstN3, 4 => d.EstN4, 5 => d.EstN5, 6 => d.EstN6,
        7 => d.EstN7, 8 => d.EstN8, 9 => d.EstN9, 10 => d.EstN10, 11 => d.EstN11, 12 => d.EstN12, _ => 0
    };

    private static void SetSpecPct(Rpt_TheoDoiKiemTraDatHangDto d, int m, string pct)
    {
        switch (m)
        {
            case 1: d.DBKtraDH_KHDH_SpecN1 = pct; break; case 2: d.DBKtraDH_KHDH_SpecN2 = pct; break;
            case 3: d.DBKtraDH_KHDH_SpecN3 = pct; break; case 4: d.DBKtraDH_KHDH_SpecN4 = pct; break;
            case 5: d.DBKtraDH_KHDH_SpecN5 = pct; break; case 6: d.DBKtraDH_KHDH_SpecN6 = pct; break;
            case 7: d.DBKtraDH_KHDH_SpecN7 = pct; break; case 8: d.DBKtraDH_KHDH_SpecN8 = pct; break;
            case 9: d.DBKtraDH_KHDH_SpecN9 = pct; break; case 10: d.DBKtraDH_KHDH_SpecN10 = pct; break;
            case 11: d.DBKtraDH_KHDH_SpecN11 = pct; break; case 12: d.DBKtraDH_KHDH_SpecN12 = pct; break;
        }
    }

    private sealed class MSComparer : IEqualityComparer<(string, string)>
    {
        public static readonly MSComparer Instance = new();
        public bool Equals((string, string) x, (string, string) y)
            => string.Equals(x.Item1, y.Item1, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item2, y.Item2, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode((string, string) o)
            => HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item1),
                                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item2));
    }

    public async Task<PagedResult<Rpt_TheoDoiKiemTraDatHangDto>> SearchAsync(RptTheoDoiKiemTraDatHangSearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QuerySpecAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<List<Rpt_TheoDoiKiemTraDatHangPlanDto>> SearchPlanAsync(RptTheoDoiKiemTraDatHangSearchFilter filter)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(filter.FlagDataWH, TurboBWave6Errors.Rpt_TheoDoiKiemTraDatHang_Get);
        var year = ParseYear(filter.YearPlan);
        var yearStr = year.ToString();
        var dealerFilter = (filter.DealerCodeInput ?? "").Trim();

        var qBpl = db.BplBusinessPlans.AsNoTracking()
            .Include(b => b.Details)
            .Where(b => b.BusinessPlanStatus == BplBusinessPlanConst.Status.Approve2
                     && b.Version == BplBusinessPlanConst.VersionPlan.Actual
                     && b.YearPlan.StartsWith(yearStr));
        if (!string.IsNullOrEmpty(dealerFilter))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(dealerFilter);
            qBpl = qBpl.Where(b => EF.Functions.Like(b.DealerCode, pat, "\\"));
        }

        var plans = await qBpl.AsNoTracking().ToListAsync();
        var byModel = new Dictionary<string, Rpt_TheoDoiKiemTraDatHangPlanDto>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in plans)
        {
            foreach (var d in p.Details)
            {
                if (!byModel.TryGetValue(d.ModelCode, out var row))
                {
                    row = new Rpt_TheoDoiKiemTraDatHangPlanDto { ModelCode = d.ModelCode, ModelName = d.ModelName ?? d.ModelCode };
                    byModel[d.ModelCode] = row;
                }
                row.Ord_QtyM1 += d.Ord_QtyM1; row.Ord_QtyM2 += d.Ord_QtyM2; row.Ord_QtyM3 += d.Ord_QtyM3;
                row.Ord_QtyM4 += d.Ord_QtyM4; row.Ord_QtyM5 += d.Ord_QtyM5; row.Ord_QtyM6 += d.Ord_QtyM6;
                row.Ord_QtyM7 += d.Ord_QtyM7; row.Ord_QtyM8 += d.Ord_QtyM8; row.Ord_QtyM9 += d.Ord_QtyM9;
                row.Ord_QtyM10 += d.Ord_QtyM10; row.Ord_QtyM11 += d.Ord_QtyM11; row.Ord_QtyM12 += d.Ord_QtyM12;
            }
        }

        var list = byModel.Values.ToList();
        foreach (var r in list)
        {
            r.Ord_QtyYear = r.Ord_QtyM1 + r.Ord_QtyM2 + r.Ord_QtyM3 + r.Ord_QtyM4 + r.Ord_QtyM5 + r.Ord_QtyM6
                          + r.Ord_QtyM7 + r.Ord_QtyM8 + r.Ord_QtyM9 + r.Ord_QtyM10 + r.Ord_QtyM11 + r.Ord_QtyM12;
        }
        var grandTotal = list.Sum(r => r.Ord_QtyYear);
        if (grandTotal > 0)
        {
            foreach (var r in list)
                r.Ord_Rate = Math.Round(r.Ord_QtyYear * 100m / grandTotal, 2);
        }
        return list.OrderBy(r => r.ModelCode).ToList();
    }

    public async Task<byte[]> ExportCsvAsync(RptTheoDoiKiemTraDatHangSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QuerySpecAsync(filter),
            ("Model", x => x.ModelCode),
            ("Spec", x => x.SpecCode),
            ("Đặc tả", x => x.SpecDescription),
            ("KH ĐH T12 năm trước", x => x.QtyEOrdN1_Old),
            ("ĐH T1", x => x.OrdN1), ("KH T1", x => x.EstN1), ("Tỉ lệ T1", x => x.DBKtraDH_KHDH_SpecN1),
            ("ĐH T2", x => x.OrdN2), ("KH T2", x => x.EstN2), ("Tỉ lệ T2", x => x.DBKtraDH_KHDH_SpecN2),
            ("ĐH T3", x => x.OrdN3), ("KH T3", x => x.EstN3), ("Tỉ lệ T3", x => x.DBKtraDH_KHDH_SpecN3),
            ("ĐH T4", x => x.OrdN4), ("KH T4", x => x.EstN4), ("Tỉ lệ T4", x => x.DBKtraDH_KHDH_SpecN4),
            ("ĐH T5", x => x.OrdN5), ("KH T5", x => x.EstN5), ("Tỉ lệ T5", x => x.DBKtraDH_KHDH_SpecN5),
            ("ĐH T6", x => x.OrdN6), ("KH T6", x => x.EstN6), ("Tỉ lệ T6", x => x.DBKtraDH_KHDH_SpecN6),
            ("ĐH T7", x => x.OrdN7), ("KH T7", x => x.EstN7), ("Tỉ lệ T7", x => x.DBKtraDH_KHDH_SpecN7),
            ("ĐH T8", x => x.OrdN8), ("KH T8", x => x.EstN8), ("Tỉ lệ T8", x => x.DBKtraDH_KHDH_SpecN8),
            ("ĐH T9", x => x.OrdN9), ("KH T9", x => x.EstN9), ("Tỉ lệ T9", x => x.DBKtraDH_KHDH_SpecN9),
            ("ĐH T10", x => x.OrdN10), ("KH T10", x => x.EstN10), ("Tỉ lệ T10", x => x.DBKtraDH_KHDH_SpecN10),
            ("ĐH T11", x => x.OrdN11), ("KH T11", x => x.EstN11), ("Tỉ lệ T11", x => x.DBKtraDH_KHDH_SpecN11),
            ("ĐH T12", x => x.OrdN12), ("KH T12", x => x.EstN12), ("Tỉ lệ T12", x => x.DBKtraDH_KHDH_SpecN12),
            ("Tổng ĐH", x => x.TotalOrd), ("Tổng KH", x => x.TotalEst));
}

// ═══════════════════════════════════════════════════════════════════════════
// 85. RptTongHopXeDaiLy — Báo cáo tổng hợp tình trạng xe đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptTongHopXeDaiLyService
{
    Task<PagedResult<Rpt_SummaryCarAtDealerDto>> SearchAsync(RptTongHopXeDaiLySearchFilter filter);
    Task<PagedResult<Rpt_SummaryCarAtDealerDetailDto>> SearchDetailAsync(RptTongHopXeDaiLySearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptTongHopXeDaiLySearchFilter filter);
}

public class RptTongHopXeDaiLyService(AppDbContext db) : IRptTongHopXeDaiLyService
{
    public static string TransMyStatus(string input) => input switch
    {
        "SELLCUSTOMER" => "Đã Bán Lẻ",
        "SELLDEALER" => "Đã Bán Ngang",
        "INSTOCK" => "Tại Kho",
        "ONWAY" => "Đang Trên Đường",
        "BUYDEALER" => "Tồn Mua Ngang",
        "UNKNOWN" => "Ngoại lệ",
        "BOChuaXuatKho" => "BO Xe Đã LXX Chưa Xuất Kho",
        "BODangMapVIN" => "BO Xe Đang MAPVIN",
        "BOKhongVINQuaKhu" => "BO tháng N- (Không Vin)",
        "BOKhongVINHienTai" => "BO tháng N (Không Vin)",
        "BOKhongVINTuongLai" => "BO Tháng N + (Không Vin)",
        "OrderNotAppr" => "Đơn hàng chưa xác nhận A2",
        "DlrContractNoDeal" => "HĐ bán lẻ chưa giao xe",
        "EstimateDeliveryPlan" => "Dự kiến giao xe",
        _ => input
    };

    private async Task<(List<Rpt_SummaryCarAtDealerDto> Summary, List<Rpt_SummaryCarAtDealerDetailDto> Details)> ComputeAsync(RptTongHopXeDaiLySearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.Rpt_SummaryCarAtDealer_Get);
        var dlrFilter = (f.DealerCodeInput ?? "").Trim();
        var areaFilter = (f.AreaCode ?? "").Trim();
        var zoneFilter = (f.ZoneCode ?? "").Trim();
        var statusFilter = (f.StatusChung ?? "").Trim();
        var currMonth = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);

        var cars = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.FlagEarlyCancel == CarVinConst.Flag.Inactive && c.CarCancelDate == null)
            .ToListAsync();

        var cdos = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First(), StringComparer.OrdinalIgnoreCase);

        var vinMap = (await db.CarVins.AsNoTracking().ToListAsync())
            .ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var grtByCar = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Where(g => g.GuaranteeDetailStatus == "A" || g.GuaranteeDetailStatus == "F")
            .ToListAsync())
            .GroupBy(g => g.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue), StringComparer.OrdinalIgnoreCase);

        var deals = await db.DlsDeals.AsNoTracking().Include(d => d.Details).ToListAsync();
        var soldRetailCarIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var buyDealerByCar = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var deal in deals)
        {
            foreach (var dd in deal.Details)
            {
                if (string.IsNullOrWhiteSpace(dd.CarId)) continue;
                if (dd.DeliveryStatus == DlsDealConst.DeliveryStatus.Cancel) continue;
                if (string.IsNullOrWhiteSpace(deal.DealerCodeBuyer))
                    soldRetailCarIds.Add(dd.CarId);
                else if (deal.FlagInitDeal == "0" && dd.DeliveryDate.HasValue && dd.DeliveryDate.Value.Date <= DateTime.Today)
                    buyDealerByCar[dd.CarId] = deal.DealerCodeBuyer;
            }
        }

        var dealerArea = await TurboBWave6ReportHelper.BuildDealerAreaMapAsync(db);
        var dealerNames = await TurboBWave6ReportHelper.BuildDealerNameMapAsync(db);
        var details = new List<Rpt_SummaryCarAtDealerDetailDto>();

        void TryAddDetail(string carId, string dealer, string? soCode, DateTime? apprDate, string model, string spec,
            string? vin, decimal price, decimal grtVal, DateTime? outDate, DateTime? endDate, string stCode, int qty)
        {
            if (!string.IsNullOrEmpty(dlrFilter) && !string.Equals(dealer, dlrFilter, StringComparison.OrdinalIgnoreCase)) return;
            dealerArea.TryGetValue(dealer, out var area);
            if (!string.IsNullOrEmpty(areaFilter) && !string.Equals(area, areaFilter, StringComparison.OrdinalIgnoreCase)) return;
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(area, zoneFilter, StringComparison.OrdinalIgnoreCase)) return;

            var stText = TransMyStatus(stCode);
            if (!string.IsNullOrEmpty(statusFilter)
                && !string.Equals(stCode, statusFilter, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(stText, statusFilter, StringComparison.OrdinalIgnoreCase))
                return;

            dealerNames.TryGetValue(dealer, out var dlrName);
            details.Add(new Rpt_SummaryCarAtDealerDetailDto
            {
                CARID = carId,
                CCDEALERCODE = dealer,
                CCDEALERNAME = dlrName ?? dealer,
                OSOSOCODE = soCode,
                OSODAPPROVEDDATE = apprDate,
                MODELCODE = model,
                SPECCODE = spec,
                CVVIN = vin,
                UNITPRICEACTUAL = price,
                PMGDGUARANTEEVALUE = grtVal,
                CDODDELIVERYOUTDATE = outDate,
                CDODDELIVERYENDDATE = endDate,
                STATUSCODE = stCode,
                STATUSCHUNG = stText,
                ZONECODE = area,
                ZONENAME = area,
                TOTAL = qty
            });
        }

        foreach (var c in cars)
        {
            if (soldRetailCarIds.Contains(c.CarId)) continue;
            cdos.TryGetValue(c.CarId, out var cdo);
            CarVin? cv = null;
            if (!string.IsNullOrWhiteSpace(c.VIN)) vinMap.TryGetValue(c.VIN, out cv);
            grtByCar.TryGetValue(c.CarId, out var grtVal);

            string stCode;
            var effectiveDealer = c.DealerCode;
            if (buyDealerByCar.TryGetValue(c.CarId, out var buyDlr))
            {
                stCode = "BUYDEALER";
                effectiveDealer = buyDlr;
            }
            else if (cdo != null && cdo.DeliveryOutDate.HasValue)
            {
                stCode = cdo.DeliveryEndDate.HasValue ? "INSTOCK" : "ONWAY";
            }
            else if (c.DeliveryStatus == CarCarConst.Stage.Approved)
            {
                stCode = "BOChuaXuatKho";
            }
            else if (!string.IsNullOrWhiteSpace(c.VIN))
            {
                stCode = "BODangMapVIN";
            }
            else
            {
                var ordMonth = (c.ApprovedDate ?? c.CreatedDate).ToString("yyyy-MM", CultureInfo.InvariantCulture);
                var cmp = string.CompareOrdinal(ordMonth, currMonth);
                stCode = cmp < 0 ? "BOKhongVINQuaKhu" : (cmp == 0 ? "BOKhongVINHienTai" : "BOKhongVINTuongLai");
            }

            TryAddDetail(c.CarId, effectiveDealer, c.SOCode, c.ApprovedDate, c.ModelCode,
                cv?.ActualSpec ?? c.SpecCode, c.VIN, c.UnitPriceActual, grtVal,
                cdo?.DeliveryOutDate, cdo?.DeliveryEndDate, stCode, 1);
        }

        // OrderNotAppr: OrdSalesOrderRoot trạng thái P còn QtyRemain > 0
        var pendingOrds = await db.OrdSalesOrderRoots.AsNoTracking()
            .Include(o => o.Details)
            .Where(o => o.SORStatus == OrdSalesOrderRootConst.Status.Pending)
            .ToListAsync();
        foreach (var o in pendingOrds)
        {
            foreach (var d in o.Details.Where(x => x.QtyRemain > 0))
            {
                TryAddDetail($"CARID.{o.SORCode}", o.DealerCode, o.SORCode, o.OrderDate, d.ModelCode, d.SpecCode,
                    null, d.UnitPrice, 0m, null, null, "OrderNotAppr", d.QtyRemain);
            }
        }

        // DlrContractNoDeal: DlrContract trạng thái A còn Qty - QtyDelivery > 0
        var activeCtrs = await db.DlrContracts.AsNoTracking()
            .Include(c => c.Details)
            .Where(c => c.DlrCtrStatus == DlrContractConst.Status.Approved)
            .ToListAsync();
        foreach (var ctr in activeCtrs)
        {
            foreach (var d in ctr.Details)
            {
                var rem = d.Qty - d.QtyCancel - d.QtyDelivery;
                if (rem <= 0) continue;
                TryAddDetail($"CARID.{ctr.DlrContractNo}", ctr.DealerCode, null, ctr.ContractDate, d.ModelCode, d.SpecCode,
                    null, d.UnitPrice, 0m, null, null, "DlrContractNoDeal", rem);
            }
        }

        var summary = details
            .GroupBy(x => (x.CCDEALERCODE ?? "", x.MODELCODE ?? "", x.SPECCODE ?? "", x.STATUSCODE))
            .Select(g =>
            {
                var first = g.First();
                return new Rpt_SummaryCarAtDealerDto
                {
                    CCDEALERCODE = first.CCDEALERCODE,
                    CCDEALERNAME = first.CCDEALERNAME,
                    MODELCODE = first.MODELCODE,
                    MCM_MODELNAME = first.MODELCODE,
                    CV_ACTUALSPEC = first.SPECCODE,
                    MCS_SPECDESCRIPTION = first.SPECCODE,
                    STATUSCODE = first.STATUSCODE,
                    STATUSCHUNG = first.STATUSCHUNG,
                    QTY = g.Sum(x => x.TOTAL),
                    ZONECODE = first.ZONECODE,
                    ZONENAME = first.ZONENAME,
                    AREACODE = first.ZONECODE
                };
            })
            .OrderBy(r => r.CCDEALERCODE)
            .ThenBy(r => r.MODELCODE)
            .ThenBy(r => r.STATUSCODE)
            .ToList();

        return (summary, details);
    }

    public async Task<PagedResult<Rpt_SummaryCarAtDealerDto>> SearchAsync(RptTongHopXeDaiLySearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_SummaryCarAtDealerDetailDto>> SearchDetailAsync(RptTongHopXeDaiLySearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptTongHopXeDaiLySearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("Mã đại lý", x => x.CCDEALERCODE),
            ("Tên đại lý", x => x.CCDEALERNAME),
            ("Mã model", x => x.MODELCODE),
            ("Mã spec", x => x.CV_ACTUALSPEC),
            ("Mã trạng thái", x => x.STATUSCODE),
            ("Trạng thái", x => x.STATUSCHUNG),
            ("Số lượng", x => x.QTY),
            ("Mã phân vùng", x => x.ZONECODE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 86. RptTonHoSoNganHang — Báo cáo tồn hồ sơ ở Ngân hàng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptTonHoSoNganHangService
{
    Task<PagedResult<Rpt_TonHoSoNganHangDto>> SearchAsync(RptTonHoSoNganHangSearchFilter filter);
    Task<PagedResult<Rpt_TonHoSoNganHang_ChiTietDto>> SearchDetailAsync(RptTonHoSoNganHangSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptTonHoSoNganHangSearchFilter filter);
}

public class RptTonHoSoNganHangService(AppDbContext db) : IRptTonHoSoNganHangService
{
    private async Task<(List<Rpt_TonHoSoNganHangDto> Summary, List<Rpt_TonHoSoNganHang_ChiTietDto> Details)> ComputeAsync(RptTonHoSoNganHangSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.Rpt_TonHoSoNganHang_Get);
        var refDate = (f.TDate_To ?? DateTime.Today).Date;

        // Common.cs:5228-5234: DocumentsStatus == 'A' and MortageEndDate is null
        var qVins = db.CarVins.AsNoTracking()
            .Where(v => v.DocumentsStatus == "A" && v.MortageEndDate == null);
        if (!string.IsNullOrWhiteSpace(f.MortageBankCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.MortageBankCode);
            qVins = qVins.Where(v => v.MortageBankCode != null && EF.Functions.Like(v.MortageBankCode, pat, "\\"));
        }

        var vins = await qVins.AsNoTracking().ToListAsync();
        if (vins.Count == 0) return ([], []);

        var pls = (await db.CtPackingLists.AsNoTracking().ToListAsync())
            .ToDictionary(p => p.PackingListNo, StringComparer.OrdinalIgnoreCase);
        var carsByVin = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null && c.VIN != "")
            .ToListAsync())
            .GroupBy(c => c.VIN!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var ctrsByCar = (await db.CtDealerContractDetails.AsNoTracking()
            .Where(d => d.DlrCtrStatusDtl != "R" && d.DlrCtrStatusDtl != "C")
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var htcByVin = (await db.VatHtcInvoiceDetails.AsNoTracking()
            .Include(i => i.Invoice)
            .Where(i => i.HTCStatusDetail != "R" && i.HTCStatusDetail != "C"
                     && i.Invoice != null && i.Invoice.VatHTCStatus != "R" && i.Invoice.VatHTCStatus != "C")
            .ToListAsync())
            .GroupBy(i => i.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Invoice!.HTCInvoiceNo, StringComparer.OrdinalIgnoreCase);
        var tcgByVin = (await db.VatTcgInvoiceDetails.AsNoTracking()
            .Include(i => i.Header)
            .Where(i => i.TCGStatusDetail != "R" && i.TCGStatusDetail != "C"
                     && i.Header != null && i.Header.VatTCGStatus != "R" && i.Header.VatTCGStatus != "C")
            .ToListAsync())
            .GroupBy(i => i.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Header!.TCGInvoiceNo, StringComparer.OrdinalIgnoreCase);

        var details = new List<Rpt_TonHoSoNganHang_ChiTietDto>();
        foreach (var v in vins)
        {
            int? tuoiHoSo = v.CODate.HasValue ? (int)(refDate - v.CODate.Value.Date).TotalDays : null;
            var tuoiTonHs = v.MortageStartDate.HasValue ? Math.Max(0, (int)(refDate - v.MortageStartDate.Value.Date).TotalDays) : 0;
            var bankCode = string.IsNullOrWhiteSpace(v.MortageBankCode) ? "Blank" : v.MortageBankCode;
            var unitPrice = (v.TCGUnitPrice ?? 0m) > 0m ? (v.TCGUnitPrice ?? 0m) : (v.TInvoicePrice ?? 0m);

            carsByVin.TryGetValue(v.VIN, out var cc);
            CtDealerContractDetail? dcd = null;
            if (cc != null) ctrsByCar.TryGetValue(cc.CarId, out dcd);
            CtPackingList? pl = null;
            if (!string.IsNullOrWhiteSpace(v.PackingListNo)) pls.TryGetValue(v.PackingListNo, out pl);
            htcByVin.TryGetValue(v.VIN, out var htcNo);
            tcgByVin.TryGetValue(v.VIN, out var tcgNo);

            var d = new Rpt_TonHoSoNganHang_ChiTietDto
            {
                VIN = v.VIN,
                EngineNo = v.EngineNo,
                ActualSpec = v.ActualSpec ?? v.SpecCode,
                AC_SpecDescription = cc?.SpecDescription ?? v.InvoiceSpecName ?? v.SpecCode,
                CQNo = v.CQNo,
                CONo = v.CONo,
                CODate = v.CODate,
                DeclarationNo = v.DeclarationNo ?? pl?.DeclarationNo,
                DealerContractNo = dcd?.DlrCtrNo,
                LCNo = pl?.LCNo,
                DRFullDocDate = v.DRFullDocDate,
                DocumentsStatus = v.DocumentsStatus,
                SpecCode = v.SpecCode,
                TuoiHoSo = tuoiHoSo,
                MortageBankCode = bankCode,
                BankName = bankCode,
                TuoiTonHS = tuoiTonHs,
                MortageStartDate = v.MortageStartDate,
                InvoiceNoFactory = v.InvoiceNoFactory,
                HTCInvoiceNo = htcNo,
                TCGInvoiceNo = tcgNo,
                UnitPrice = unitPrice
            };

            if (tuoiHoSo.HasValue)
            {
                if (tuoiHoSo.Value >= 0 && tuoiHoSo.Value <= 90) { d.SLTuoiHoSo_0_90 = 1; d.GTTuoiHoSo_0_90 = unitPrice; }
                else if (tuoiHoSo.Value >= 91 && tuoiHoSo.Value <= 180) { d.SLTuoiHoSo_91_180 = 1; d.GTTuoiHoSo_91_180 = unitPrice; }
                else if (tuoiHoSo.Value >= 181 && tuoiHoSo.Value <= 270) { d.SLTuoiHoSo_181_270 = 1; d.GTTuoiHoSo_181_270 = unitPrice; }
                else if (tuoiHoSo.Value >= 271 && tuoiHoSo.Value <= 360) { d.SLTuoiHoSo_271_360 = 1; d.GTTuoiHoSo_271_360 = unitPrice; }
                else if (tuoiHoSo.Value > 360) { d.SLTuoiHoSo_360 = 1; d.GTTuoiHoSo_360 = unitPrice; }
            }

            details.Add(d);
        }

        var summary = details
            .GroupBy(x => (x.MortageBankCode, x.BankName))
            .Select(g =>
            {
                var s = new Rpt_TonHoSoNganHangDto
                {
                    MortageBankCode = g.Key.MortageBankCode,
                    BankName = g.Key.BankName,
                    SLTuoiHoSo_0_90 = g.Sum(x => x.SLTuoiHoSo_0_90),
                    SLTuoiHoSo_91_180 = g.Sum(x => x.SLTuoiHoSo_91_180),
                    SLTuoiHoSo_181_270 = g.Sum(x => x.SLTuoiHoSo_181_270),
                    SLTuoiHoSo_271_360 = g.Sum(x => x.SLTuoiHoSo_271_360),
                    SLTuoiHoSo_360 = g.Sum(x => x.SLTuoiHoSo_360),
                    GTTuoiHoSo_0_90 = g.Sum(x => x.GTTuoiHoSo_0_90),
                    GTTuoiHoSo_91_180 = g.Sum(x => x.GTTuoiHoSo_91_180),
                    GTTuoiHoSo_181_270 = g.Sum(x => x.GTTuoiHoSo_181_270),
                    GTTuoiHoSo_271_360 = g.Sum(x => x.GTTuoiHoSo_271_360),
                    GTTuoiHoSo_360 = g.Sum(x => x.GTTuoiHoSo_360)
                };
                s.SLTuoiHoSo = s.SLTuoiHoSo_0_90 + s.SLTuoiHoSo_91_180 + s.SLTuoiHoSo_181_270 + s.SLTuoiHoSo_271_360 + s.SLTuoiHoSo_360;
                s.GTTuoiHoSo = s.GTTuoiHoSo_0_90 + s.GTTuoiHoSo_91_180 + s.GTTuoiHoSo_181_270 + s.GTTuoiHoSo_271_360 + s.GTTuoiHoSo_360;
                return s;
            })
            .OrderBy(r => r.MortageBankCode)
            .ToList();

        return (summary, details);
    }

    public async Task<PagedResult<Rpt_TonHoSoNganHangDto>> SearchAsync(RptTonHoSoNganHangSearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_TonHoSoNganHang_ChiTietDto>> SearchDetailAsync(RptTonHoSoNganHangSearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptTonHoSoNganHangSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("Mã NH BG TS", x => x.MortageBankCode),
            ("Tên Ngân hàng", x => x.BankName),
            ("Tổng SL", x => x.SLTuoiHoSo),
            ("Tổng Giá trị", x => x.GTTuoiHoSo),
            ("SL 0-90d", x => x.SLTuoiHoSo_0_90), ("GT 0-90d", x => x.GTTuoiHoSo_0_90),
            ("SL 91-180d", x => x.SLTuoiHoSo_91_180), ("GT 91-180d", x => x.GTTuoiHoSo_91_180),
            ("SL 181-270d", x => x.SLTuoiHoSo_181_270), ("GT 181-270d", x => x.GTTuoiHoSo_181_270),
            ("SL 271-360d", x => x.SLTuoiHoSo_271_360), ("GT 271-360d", x => x.GTTuoiHoSo_271_360),
            ("SL >360d", x => x.SLTuoiHoSo_360), ("GT >360d", x => x.GTTuoiHoSo_360));
}

// ═══════════════════════════════════════════════════════════════════════════
// 87. RptUpdSalesManByDelear — Báo cáo theo dõi cập nhật nhân viên
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptUpdSalesManByDelearService
{
    Task<PagedResult<Rpt_UpdSalesManByDealerDto>> SearchAsync(RptUpdSalesManByDelearSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptUpdSalesManByDelearSearchFilter filter);
}

public class RptUpdSalesManByDelearService(AppDbContext db) : IRptUpdSalesManByDelearService
{
    private async Task<List<Rpt_UpdSalesManByDealerDto>> QueryAllAsync(RptUpdSalesManByDelearSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.Rpt_UpdSalesManByDealer_HQ);

        var q = db.MstSalesMen.AsNoTracking()
            .Where(s => s.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = TurboBWave6ReportHelper.ExactLikePat(f.DealerCode);
            q = q.Where(s => EF.Functions.Like(s.DealerCode, pat, "\\"));
        }

        var salesMen = await q.AsNoTracking().ToListAsync();
        return salesMen
            .GroupBy(s => s.DealerCode, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var latest = g.OrderByDescending(x => x.LastestUpdDateTime ?? x.LogLUDateTime).First();
                return new Rpt_UpdSalesManByDealerDto
                {
                    DealerCode = latest.DealerCode,
                    DealerName = latest.DealerName ?? latest.DealerCode,
                    SMCode = latest.SMCode,
                    LastestUpdDateTime = latest.LastestUpdDateTime ?? latest.LogLUDateTime
                };
            })
            .OrderByDescending(r => r.LastestUpdDateTime)
            .ThenBy(r => r.DealerCode)
            .ToList();
    }

    public async Task<PagedResult<Rpt_UpdSalesManByDealerDto>> SearchAsync(RptUpdSalesManByDelearSearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptUpdSalesManByDelearSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã đại lý", x => x.DealerCode),
            ("Tên đại lý", x => x.DealerName),
            ("Mã TVBH mới nhất", x => x.SMCode),
            ("Thời điểm cập nhật", x => x.LastestUpdDateTime));
}

// ═══════════════════════════════════════════════════════════════════════════
// 88. RptWOOrderAndSchedule01 — Tổng hợp tình trạng hàng hóa (WO & Schedule)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptWOOrderAndSchedule01Service
{
    Task<PagedResult<RptWO_OrderAndSchedule_01Dto>> SearchAsync(RptWOOrderAndSchedule01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptWOOrderAndSchedule01SearchFilter filter);
}

public class RptWOOrderAndSchedule01Service(AppDbContext db) : IRptWOOrderAndSchedule01Service
{
    private static bool IsActiveFlag(string? v)
        => string.Equals(v?.Trim(), "1", StringComparison.OrdinalIgnoreCase)
        || string.Equals(v?.Trim(), "true", StringComparison.OrdinalIgnoreCase);

    private async Task<List<RptWO_OrderAndSchedule_01Dto>> QueryAllAsync(RptWOOrderAndSchedule01SearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.RptWO_OrderAndSchedule_01);
        var tEnd = DateTime.Today.AddDays(1).AddTicks(-1);
        var soTypeFilter = (f.SOType ?? "").Trim();

        var bySpec = IsActiveFlag(f.IsSpecCode);
        var byColor = IsActiveFlag(f.IsColorCode);
        var byColorExt = IsActiveFlag(f.IsColorExtName);
        var byColorInt = IsActiveFlag(f.IsColorIntName);

        var outCarIds = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
                     && d.DeliveryOutDate != null && d.DeliveryOutDate <= tEnd)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var pmtByCar = (await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => d.Payment != null
                && d.Payment.PaymentStatus == CarCarConst.Stage.Finished
                && string.IsNullOrWhiteSpace(d.GuaranteeNo))
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount), StringComparer.OrdinalIgnoreCase);

        var grtByCar = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Where(g => g.GuaranteeDetailStatus == "A" || g.GuaranteeDetailStatus == "F")
            .ToListAsync())
            .GroupBy(g => g.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue), StringComparer.OrdinalIgnoreCase);

        var cars = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelDate == null)
            .ToListAsync();
        var ords = await db.OrdSalesOrderRoots.AsNoTracking().Include(o => o.Details).ToListAsync();
        var ordByCode = ords.ToDictionary(o => o.SORCode, StringComparer.OrdinalIgnoreCase);

        var vins = await db.CarVins.AsNoTracking().ToListAsync();
        var pls = (await db.CtPackingLists.AsNoTracking().ToListAsync())
            .ToDictionary(p => p.PackingListNo, StringComparer.OrdinalIgnoreCase);
        var piDtls = await db.OrdPerformanceInvoiceDetails.AsNoTracking().ToListAsync();
        var pdis = await db.PdiVins.AsNoTracking().Where(p => p.FlagActive == CarVinConst.Flag.Active).ToListAsync();
        var mnfSpecs = await db.MMSMnfPlOrderSpecs.AsNoTracking().ToListAsync();

        var groups = new Dictionary<(string SpecDesc, string Spec, string Color, string ColorExt, string ColorInt), RptWO_OrderAndSchedule_01Dto>(WoKeyComparer.Instance);
        RptWO_OrderAndSchedule_01Dto GetOrAdd(string? model, string? spec, string? specDesc, string? color, string? colorExt, string? colorInt)
        {
            var kSpecDesc = string.IsNullOrWhiteSpace(specDesc) ? (spec ?? "") : specDesc!;
            var kSpec = bySpec ? (spec ?? "") : "";
            var kColor = byColor ? (color ?? "") : "";
            var kExt = byColorExt ? (colorExt ?? "") : "";
            var kInt = byColorInt ? (colorInt ?? "") : "";
            var key = (kSpecDesc, kSpec, kColor, kExt, kInt);
            if (!groups.TryGetValue(key, out var dto))
            {
                dto = new RptWO_OrderAndSchedule_01Dto
                {
                    MCS_MODELCODE = model,
                    MCS_SPECCODE = bySpec ? spec : null,
                    MCS_SPECDESCRIPTION = kSpecDesc,
                    MCC_COLORCODE = byColor ? color : null,
                    MCC_COLOREXTNAMEVN = byColorExt ? colorExt : null,
                    MCC_COLORINTNAMEVN = byColorInt ? colorInt : null
                };
                groups[key] = dto;
            }
            return dto;
        }

        // 1. Đơn hàng đã xác nhận chưa xuất kho (SOApprove)
        foreach (var c in cars)
        {
            if (outCarIds.Contains(c.CarId)) continue;
            OrdSalesOrderRoot? so = null;
            if (!string.IsNullOrWhiteSpace(c.SOCode)) ordByCode.TryGetValue(c.SOCode, out so);
            if (so == null || so.SORStatus != OrdSalesOrderRootConst.Status.Approved) continue;
            if (!string.IsNullOrEmpty(soTypeFilter) && !string.Equals(so.SOType, soTypeFilter, StringComparison.OrdinalIgnoreCase)) continue;

            pmtByCar.TryGetValue(c.CarId, out var paid);
            grtByCar.TryGetValue(c.CarId, out var grt);
            var duty = paid + grt;

            var dto = GetOrAdd(c.ModelCode, c.SpecCode, c.SpecDescription ?? c.SpecCode, c.ColorCode, c.ColorCode, null);
            dto.PMPD_DUTYCOMPLETED_CA++;
            if (duty <= 0m) dto.PMPD_DUTYCOMPLETED_C0++;
            else if (duty < c.UnitPriceActual) dto.PMPD_DUTYCOMPLETED_C1++;
            else dto.PMPD_DUTYCOMPLETED_C100++;
        }

        // 2. Đơn hàng chưa xác nhận (P)
        foreach (var o in ords.Where(x => x.SORStatus == OrdSalesOrderRootConst.Status.Pending))
        {
            if (!string.IsNullOrEmpty(soTypeFilter) && !string.Equals(o.SOType, soTypeFilter, StringComparison.OrdinalIgnoreCase)) continue;
            foreach (var d in o.Details)
            {
                var dto = GetOrAdd(d.ModelCode, d.SpecCode, d.SpecDescription ?? d.SpecCode, d.ColorCode, d.Color_Int_Ext_VN, null);
                dto.OSOD_REQUESTEDQTY += d.RequestedQuantity;
            }
        }

        // 3. VIN InStock / AtPort / OnShip
        var vinToCarOut = cars.Where(c => !string.IsNullOrWhiteSpace(c.VIN) && outCarIds.Contains(c.CarId))
            .Select(c => c.VIN!).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var v in vins)
        {
            if (vinToCarOut.Contains(v.VIN)) continue;
            CtPackingList? pl = null;
            if (!string.IsNullOrWhiteSpace(v.PackingListNo)) pls.TryGetValue(v.PackingListNo, out pl);

            var dto = GetOrAdd(v.ModelCode, v.SpecCode, v.InvoiceSpecName ?? v.SpecCode, v.ColorCode, v.ColorCode, null);
            if (v.CQStartDate.HasValue && v.CQStartDate.Value <= tEnd)
                dto.CVINSTOCK_QTY++;
            else if (pl != null && pl.ShippingDateEnd.HasValue && pl.ShippingDateEnd.Value <= tEnd)
                dto.CVATPORT_QTY++;
            else if (pl != null && pl.CreatedDate <= tEnd && (!pl.ShippingDateEnd.HasValue || pl.ShippingDateEnd.Value > tEnd))
                dto.CVONSHIP_QTY++;
        }

        // 4. WO Order & Schedule (từ OrdPerformanceInvoiceDetails + MMSMnfPlOrderSpecs + PdiVins)
        foreach (var d in piDtls)
        {
            var dto = GetOrAdd(d.ModelCode, d.SpecCode, d.SpecCode, d.ColorCode, d.ColorCode, null);
            dto.WOSCHD_QTYORDER += d.Quantity;
        }
        foreach (var pv in pdis)
        {
            var dto = GetOrAdd(pv.ModelCode, pv.SpecCode, pv.SpecDescription ?? pv.SpecCode, pv.ColorCode, pv.ColorExtNameVN, pv.ColorIntNameVN);
            dto.WOSCHD_QTYVIN++;
        }
        foreach (var ms in mnfSpecs)
        {
            var dto = GetOrAdd(ms.ModelCode, ms.SpecCode, ms.SpecDescription ?? ms.SpecCode, ms.ColorCode, ms.VIN_Color_Vn_Combined, null);
            dto.WOSCHD_QTYPRODUCT += ms.QtyMapLot;
            dto.WOSCHD_QTYREMAINORDER += ms.QtyRemain;
            dto.WOSCHD_QTYPLAN += ms.QtyMonthN0;
        }

        // 5. Compute TOTAL1, TOTAL2, CHENHLECH theo RptWOOrderAndSchedule01Controller.cs:300-345
        bool hasOrdCheck = IsActiveFlag(f.CheckC0) || IsActiveFlag(f.CheckC1) || IsActiveFlag(f.CheckC100) || IsActiveFlag(f.CheckChuaXN);
        bool hasGoodsCheck = IsActiveFlag(f.CheckXeDangShip) || IsActiveFlag(f.CheckXeChuaCoLSX) || IsActiveFlag(f.CheckXeCoLSX)
                          || IsActiveFlag(f.CheckXeOCang) || IsActiveFlag(f.CheckXeSXXong) || IsActiveFlag(f.CheckXeTonKho);

        foreach (var dto in groups.Values)
        {
            dto.WOSCHD_QTYREMAIN = Math.Max(0, dto.WOSCHD_QTYORDER - dto.WOSCHD_QTYPRODUCT);
            dto.WOSCHD_QTYFRAMING = Math.Max(0, dto.WOSCHD_QTYPRODUCT - dto.WOSCHD_QTYVIN);

            int t1 = 0;
            if (IsActiveFlag(f.CheckC0)) t1 += dto.PMPD_DUTYCOMPLETED_C0;
            if (IsActiveFlag(f.CheckC1)) t1 += dto.PMPD_DUTYCOMPLETED_C1;
            if (IsActiveFlag(f.CheckC100)) t1 += dto.PMPD_DUTYCOMPLETED_C100;
            if (IsActiveFlag(f.CheckChuaXN)) t1 += dto.OSOD_REQUESTEDQTY;

            int t2 = 0;
            if (IsActiveFlag(f.CheckXeDangShip)) t2 += dto.CVONSHIP_QTY;
            if (IsActiveFlag(f.CheckXeChuaCoLSX)) t2 += dto.WOSCHD_QTYREMAINORDER;
            if (IsActiveFlag(f.CheckXeCoLSX)) t2 += dto.WOSCHD_QTYPLAN;
            if (IsActiveFlag(f.CheckXeOCang)) t2 += dto.CVATPORT_QTY;
            if (IsActiveFlag(f.CheckXeSXXong)) t2 += dto.WOSCHD_QTYFRAMING;
            if (IsActiveFlag(f.CheckXeTonKho)) t2 += dto.CVINSTOCK_QTY;

            dto.TOTAL1 = t1;
            dto.TOTAL2 = t2;
            dto.CHENHLECH = (hasOrdCheck && hasGoodsCheck) ? (t2 - t1) : 0;
        }

        return groups.Values.OrderBy(r => r.MCS_MODELCODE).ThenBy(r => r.MCS_SPECDESCRIPTION).ToList();
    }

    private sealed class WoKeyComparer : IEqualityComparer<(string, string, string, string, string)>
    {
        public static readonly WoKeyComparer Instance = new();
        public bool Equals((string, string, string, string, string) x, (string, string, string, string, string) y)
            => string.Equals(x.Item1, y.Item1, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item2, y.Item2, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item3, y.Item3, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item4, y.Item4, StringComparison.OrdinalIgnoreCase)
            && string.Equals(x.Item5, y.Item5, StringComparison.OrdinalIgnoreCase);
        public int GetHashCode((string, string, string, string, string) o)
            => HashCode.Combine(
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item1),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item2),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item3),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item4),
                StringComparer.OrdinalIgnoreCase.GetHashCode(o.Item5));
    }

    public async Task<PagedResult<RptWO_OrderAndSchedule_01Dto>> SearchAsync(RptWOOrderAndSchedule01SearchFilter filter)
        => TurboBWave6ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptWOOrderAndSchedule01SearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Model", x => x.MCS_MODELCODE),
            ("SpecCode", x => x.MCS_SPECCODE),
            ("Mô tả Spec", x => x.MCS_SPECDESCRIPTION),
            ("Mã màu", x => x.MCC_COLORCODE),
            ("ĐH C0", x => x.PMPD_DUTYCOMPLETED_C0),
            ("ĐH C1", x => x.PMPD_DUTYCOMPLETED_C1),
            ("ĐH C100", x => x.PMPD_DUTYCOMPLETED_C100),
            ("ĐH Chưa XN", x => x.OSOD_REQUESTEDQTY),
            ("Xe tồn kho", x => x.CVINSTOCK_QTY),
            ("Xe ở cảng", x => x.CVATPORT_QTY),
            ("Xe đang ship", x => x.CVONSHIP_QTY),
            ("SX xong (Framing)", x => x.WOSCHD_QTYFRAMING),
            ("Có LSX", x => x.WOSCHD_QTYPLAN),
            ("Chưa có LSX", x => x.WOSCHD_QTYREMAINORDER),
            ("Tổng ĐH (TOTAL1)", x => x.TOTAL1),
            ("Tổng Hàng (TOTAL2)", x => x.TOTAL2),
            ("Chênh lệch", x => x.CHENHLECH));
}

// ═══════════════════════════════════════════════════════════════════════════
// 89. RptXuatHoSo — Báo cáo Xuất hồ sơ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptXuatHoSoService
{
    Task<PagedResult<Rpt_XuatHoSoDto>> SearchAsync(RptXuatHoSoSearchFilter filter);
    Task<PagedResult<Rpt_XuatHoSo_ChiTietDto>> SearchDetailAsync(RptXuatHoSoSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptXuatHoSoSearchFilter filter);
}

public class RptXuatHoSoService(AppDbContext db) : IRptXuatHoSoService
{
    private async Task<(List<Rpt_XuatHoSoDto> Summary, List<Rpt_XuatHoSo_ChiTietDto> Details)> ComputeAsync(RptXuatHoSoSearchFilter f)
    {
        TurboBWave6ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave6Errors.Rpt_XuatHoSo);
        TurboBWave6ReportHelper.ValidateDateRange(f.TDate_From, f.TDate_To,
            TurboBWave6Errors.Rpt_XuatHoSo_InvalidDateInput, "giao hồ sơ");

        var dFrom = f.TDate_From?.Date ?? new DateTime(1900, 1, 1);
        var dTo = (f.TDate_To?.Date ?? new DateTime(2100, 1, 1)).AddDays(1).AddTicks(-1);

        // Common.cs:5441-5510
        var docDtls = await db.CarDocReqDetails.AsNoTracking()
            .Include(d => d.DocReqList)
            .Where(d => d.DocReqList != null && d.DRDtlStatus != "R" && d.DRDtlStatus != "C")
            .ToListAsync();

        var specialVins = docDtls
            .Where(d => d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Special)
            .Select(d => d.VIN)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var vins = (await db.CarVins.AsNoTracking()
            .Where(v => v.MortageEndDate != null && v.MortageEndDate >= dFrom && v.MortageEndDate <= dTo)
            .ToListAsync())
            .ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        if (vins.Count == 0) return ([], []);

        var carsByVin = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null && c.VIN != "")
            .ToListAsync())
            .GroupBy(c => c.VIN!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var pls = (await db.CtPackingLists.AsNoTracking().ToListAsync())
            .ToDictionary(p => p.PackingListNo, StringComparer.OrdinalIgnoreCase);

        var ctrsByCar = (await db.CtDealerContractDetails.AsNoTracking()
            .Where(d => d.DlrCtrStatusDtl != "R" && d.DlrCtrStatusDtl != "C")
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var htcByVin = (await db.VatHtcInvoiceDetails.AsNoTracking()
            .Include(i => i.Invoice)
            .Where(i => i.HTCStatusDetail != "R" && i.HTCStatusDetail != "C"
                     && i.Invoice != null && i.Invoice.SourceInvoiceCode == VatHtcInvoiceConst.SourceCode.InvoiceRoot)
            .ToListAsync())
            .GroupBy(i => i.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Invoice!.HTCInvoiceNo, StringComparer.OrdinalIgnoreCase);

        var tcgByVin = (await db.VatTcgInvoiceDetails.AsNoTracking()
            .Include(i => i.Header)
            .Where(i => i.TCGStatusDetail != "R" && i.TCGStatusDetail != "C"
                     && i.Header != null && i.Header.SourceInvoiceCode == VatTcgInvoiceConst.SourceCode.InvoiceRoot)
            .ToListAsync())
            .GroupBy(i => i.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Header!.TCGInvoiceNo, StringComparer.OrdinalIgnoreCase);

        var details = new List<Rpt_XuatHoSo_ChiTietDto>();
        foreach (var d in docDtls)
        {
            if (!vins.TryGetValue(d.VIN, out var v)) continue;
            var typeCrr = d.DocReqList!.TypeCRR;
            string typeReport;
            string textReport;
            if (typeCrr == CarDocReqListConst.DocReqType.Special || typeCrr == CarDocReqListConst.DocReqType.Dealer)
            {
                typeReport = "1";
                textReport = "Giao hồ sơ trực tiếp Đại lý";
            }
            else if (typeCrr == CarDocReqListConst.DocReqType.Normal && !specialVins.Contains(d.VIN))
            {
                typeReport = "0";
                textReport = "Giao hồ sơ theo QĐN";
            }
            else continue;

            carsByVin.TryGetValue(v.VIN, out var cc);
            CtPackingList? pl = null;
            if (!string.IsNullOrWhiteSpace(v.PackingListNo)) pls.TryGetValue(v.PackingListNo, out pl);
            CtDealerContractDetail? dcd = null;
            if (cc != null) ctrsByCar.TryGetValue(cc.CarId, out dcd);
            htcByVin.TryGetValue(v.VIN, out var htcNo);
            tcgByVin.TryGetValue(v.VIN, out var tcgNo);

            var unitPrice = (v.TCGUnitPrice ?? 0m) > 0m ? (v.TCGUnitPrice ?? 0m) : (v.TInvoicePrice ?? 0m);
            details.Add(new Rpt_XuatHoSo_ChiTietDto
            {
                VIN = v.VIN,
                TypeReport = typeReport,
                TextReport = textReport,
                DRListCode = d.DRListCode,
                DRDtlStatus = d.DRDtlStatus,
                EngineNo = v.EngineNo,
                CQNo = v.CQNo,
                AC_SpecDescription = cc?.SpecDescription ?? v.InvoiceSpecName ?? v.SpecCode,
                CONo = v.CONo,
                DeclarationNo = v.DeclarationNo ?? pl?.DeclarationNo,
                DealerContractNo = dcd?.DlrCtrNo,
                LCNo = pl?.LCNo,
                DRFullDocDate = v.DRFullDocDate,
                DocumentsStatus = v.DocumentsStatus,
                SpecCode = v.SpecCode,
                ActualSpec = v.ActualSpec ?? v.SpecCode,
                UnitPrice = unitPrice,
                MortageBankCode = v.MortageBankCode,
                MortageStartDate = v.MortageStartDate,
                DealerCode = cc?.DealerCode ?? d.DealerCode,
                UnitPriceActual = cc?.UnitPriceActual ?? d.UnitPriceActual,
                MortageEndDate = v.MortageEndDate,
                InvoiceNoFactory = v.InvoiceNoFactory ?? d.InvoiceNoFactory,
                TCGInvoiceNo = tcgNo ?? d.TCGInvoiceNo,
                HTCInvoiceNo = htcNo ?? d.HTCInvoiceNo
            });
        }

        var summary = details
            .GroupBy(x => (x.TypeReport, x.TextReport))
            .Select(g => new Rpt_XuatHoSoDto
            {
                TypeReport = g.Key.TypeReport,
                TextReport = g.Key.TextReport,
                SoLuong = g.Count(),
                GiaTri = g.Sum(x => x.UnitPrice)
            })
            .OrderBy(r => r.TypeReport)
            .ToList();

        return (summary, details);
    }

    public async Task<PagedResult<Rpt_XuatHoSoDto>> SearchAsync(RptXuatHoSoSearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_XuatHoSo_ChiTietDto>> SearchDetailAsync(RptXuatHoSoSearchFilter filter)
        => TurboBWave6ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptXuatHoSoSearchFilter filter)
        => TurboBWave6ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("Mã loại", x => x.TypeReport),
            ("Loại giao hồ sơ", x => x.TextReport),
            ("Số lượng", x => x.SoLuong),
            ("Giá trị", x => x.GiaTri));
}
