using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// Services cho 15 Báo cáo Rpt* (#60..#74) — MiniDMS Turbo-B Wave 5
// Port 1:1 từ 2023.3.DMS.Sales (RptSellCustomerDealerForSaleMst .. RptStatisticHTCStock01)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave5ServiceCollectionExtensions
{
    public static IServiceCollection AddTurboBWave5Reports(this IServiceCollection services)
    {
        services.AddScoped<IRptSellCustomerDealerForSaleMstService, RptSellCustomerDealerForSaleMstService>();
        services.AddScoped<IRptShareHTCStock03Service, RptShareHTCStock03Service>();
        services.AddScoped<IRptSMCertificateService, RptSMCertificateService>();
        services.AddScoped<IRptSPLSPSupportRetailService, RptSPLSPSupportRetailService>();
        services.AddScoped<IRptStatisticDealerStock21Service, RptStatisticDealerStock21Service>();
        services.AddScoped<IRptStatisticDealerStockForSaleMstService, RptStatisticDealerStockForSaleMstService>();
        services.AddScoped<IRptStatisticDMS40CarDeliveryOrderService, RptStatisticDMS40CarDeliveryOrderService>();
        services.AddScoped<IRptStatisticGrpDealer01Service, RptStatisticGrpDealer01Service>();
        services.AddScoped<IRptStatisticGrpDealer02Service, RptStatisticGrpDealer02Service>();
        services.AddScoped<IRptStatisticGrpDealer03Service, RptStatisticGrpDealer03Service>();
        services.AddScoped<IRptStatisticGrpDealerInStock02Service, RptStatisticGrpDealerInStock02Service>();
        services.AddScoped<IRptStatisticHTCBackOrderDealer01Service, RptStatisticHTCBackOrderDealer01Service>();
        services.AddScoped<IRptStatisticHTCBackOrderSpecCode01Service, RptStatisticHTCBackOrderSpecCode01Service>();
        services.AddScoped<IRptStatisticHTCCarDocReqService, RptStatisticHTCCarDocReqService>();
        services.AddScoped<IRptStatisticHTCStock01Service, RptStatisticHTCStock01Service>();
        return services;
    }
}

public static class TurboBWave5ReportHelper
{
    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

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
        foreach (var g in GrpDealerCodes) map[g.Key] = g.Value;

        var ords = await db.OrdSalesOrderRoots.AsNoTracking()
            .Where(o => o.DealerName != null && o.DealerName != "")
            .Select(o => new { o.DealerCode, o.DealerName })
            .ToListAsync();
        foreach (var o in ords) map.TryAdd(o.DealerCode, o.DealerName!);

        var deals = await db.DlsDeals.AsNoTracking()
            .Where(d => d.DealerName != null && d.DealerName != "")
            .Select(d => new { d.DealerCode, d.DealerName })
            .ToListAsync();
        foreach (var d in deals) map.TryAdd(d.DealerCode, d.DealerName!);

        var cdos = await db.CarDeliveryOrders.AsNoTracking()
            .Where(x => x.md_DealerName != null && x.md_DealerName != "")
            .Select(x => new { x.DealerCode, x.md_DealerName })
            .ToListAsync();
        foreach (var x in cdos) map.TryAdd(x.DealerCode, x.md_DealerName!);

        var bps = await db.BplBusinessPlans.AsNoTracking()
            .Where(x => x.DealerName != null && x.DealerName != "")
            .Select(x => new { x.DealerCode, x.DealerName })
            .ToListAsync();
        foreach (var x in bps) map.TryAdd(x.DealerCode, x.DealerName!);

        return map;
    }

    public static string AreaFromDealerPrefix(string? dealerCode)
    {
        var c = (dealerCode ?? "").Trim().ToUpperInvariant();
        if (c.StartsWith("VN")) return "MB";
        if (c.StartsWith("VC")) return "MT";
        if (c.StartsWith("VS")) return "MN";
        return "";
    }

    public static List<string> SplitCsvCodes(string? raw)
        => string.IsNullOrWhiteSpace(raw)
            ? []
            : raw.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                 .Where(x => x.Length > 0)
                 .Distinct(StringComparer.OrdinalIgnoreCase)
                 .ToList();

    // 6 đại lý nội bộ nhóm ĐL theo Common.cs:2890
    public static readonly IReadOnlyDictionary<string, string> GrpDealerCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["VN009"] = "Hyundai Giải Phóng (VN009)",
        ["VN068"] = "Hyundai Phạm Văn Đồng (VN068)",
        ["VN063"] = "Hyundai Đông Đô (VN063)",
        ["VN012"] = "Hyundai Lê Văn Lương (VN012)",
        ["VN064"] = "Hyundai Hà Đông (VN064)",
        ["VS086"] = "Hyundai Ngọc An (VS086)"
    };

    public static string ClassifyDeliveryRange(DateTime refDate, DateTime today)
    {
        var r = refDate.Date;
        var t = today.Date;
        var beginThisWeek = t.AddDays(-(((int)t.DayOfWeek + 6) % 7));
        var next1Week = beginThisWeek.AddDays(7);
        var next2Week = beginThisWeek.AddDays(14);
        if (r <= t) return "DlvImmediate";
        if (r < next1Week) return "DlvThisWeek";
        if (r < next2Week) return "DlvNextWeek";
        return "DlvOverNextWeek";
    }

    public static string ClassifyBackOrderDays(int dutyDays) => dutyDays switch
    {
        < 0 => "  < 0",
        <= 15 => " 00-15",
        <= 30 => "16-30",
        <= 45 => "31-45",
        <= 60 => "46-60",
        _ => "Trên 61"
    };

    public static string ClassifyDocReqDays(int dutyDays) => dutyDays switch
    {
        <= 2 => " 00-02",
        <= 6 => "03-06",
        <= 15 => "07-15",
        <= 30 => "16-30",
        _ => "Trên 30"
    };

    public static string? ClassifyDeliveryEndDays(int? days) => days switch
    {
        null or <= 0 => null,
        <= 15 => " 1-15",
        <= 30 => "16-30",
        <= 60 => "31-60",
        <= 90 => "61-90",
        <= 180 => "91-180",
        <= 360 => "181-360",
        _ => "Trên 360"
    };

    public static (string DutyPercentRange, string DutyDaysRange, string DeliveryRangeType) ClassifyDutyBuckets(decimal dutyPct, int dutyDays, DateTime refDate, DateTime today)
    {
        var pctRange = dutyPct <= 0m ? "  0%" : dutyPct < 100m ? " > 0% và < 100%" : "100%";
        return (pctRange, ClassifyBackOrderDays(dutyDays), ClassifyDeliveryRange(refDate, today));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// Shared Core: DealerStock + Retail (#60, #64, #65, #70)
// ═══════════════════════════════════════════════════════════════════════════

internal static class TurboBWave5DealerStockCore
{
    public sealed class CarStockSnapshot
    {
        public CarCar Car { get; init; } = null!;
        public CarVin? Vin { get; init; }
        public DlsDeal? Deal { get; init; }
        public DlsDealDetail? DealDetail { get; init; }
        public CarDeliveryOrder? Cdo { get; init; }
        public CarDeliveryOrderDetail? CdoDetail { get; init; }
        public OrdSalesOrderRoot? So { get; init; }
        public DlrContract? Contract { get; init; }
        public MstSalesMan? SalesMan { get; init; }
        public DlsDealerCustomer? Customer { get; init; }
        public string DealerName { get; init; } = "";
        public string ZoneCode { get; init; } = "";
        public string ZoneName { get; init; } = "";
        public string HTCStaffInCharge { get; init; } = "";
        public decimal PaidAmount { get; init; }
        public DateTime? LastPaidDate { get; init; }
        public DateTime? CocOnlyCompletedDate { get; init; }
        public DateTime? Cmp1PaymentEndDateCbu30Ckd15 { get; init; }
        public decimal Cmp1AmountAccumCbu30Ckd15 { get; init; }
        public decimal GuaranteeAmount { get; init; }
        public decimal DutyPercent { get; init; }
        public string MyStatus { get; init; } = "";
        public string StatusValue { get; init; } = "";
    }

    public static async Task<List<CarStockSnapshot>> LoadSnapshotsAsync(AppDbContext db, DateTime? asOfEnd = null, bool requireOutCdo = true)
    {
        var cars = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.FlagEarlyCancel == CarVinConst.Flag.Inactive && c.CarCancelDate == null)
            .OrderBy(c => c.CarId)
            .ToListAsync();

        var vins = await db.CarVins.AsNoTracking()
            .ToDictionaryAsync(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var dealRows = await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null
                && d.DeliveryStatus != DlsDealConst.DeliveryStatus.Cancel
                && d.FlagCurrent == CarVinConst.Flag.Active)
            .ToListAsync();

        var dealByCar = dealRows
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DeliveryDate ?? x.Deal!.DealDate).First(), StringComparer.OrdinalIgnoreCase);

        var cdoRows = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
            .ToListAsync();

        var cdoByCar = cdoRows
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DeliveryEndDate ?? x.DeliveryOutDate ?? x.DeliveryOrder?.CreatedDate).First(), StringComparer.OrdinalIgnoreCase);

        var soMap = (await db.OrdSalesOrderRoots.AsNoTracking().ToListAsync())
            .GroupBy(o => o.SORCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var ctrMap = (await db.DlrContracts.AsNoTracking().ToListAsync())
            .GroupBy(c => c.DlrContractNo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var smMap = (await db.MstSalesMen.AsNoTracking().ToListAsync())
            .GroupBy(s => s.SMCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var custMap = (await db.DlsDealerCustomers.AsNoTracking().ToListAsync())
            .GroupBy(c => c.CustomerCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var pmtGroups = await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => d.Payment != null
                && (d.Payment.PaymentStatus == CarCarConst.Stage.Approved || d.Payment.PaymentStatus == CarCarConst.Stage.Finished)
                && string.IsNullOrWhiteSpace(d.GuaranteeNo))
            .Select(d => new
            {
                d.CarId,
                d.Amount,
                Status = d.Payment!.PaymentStatus,
                EndDate = d.Payment.PaymentEndDate ?? d.Payment.ApprovedDate ?? d.Payment.CreatedDate
            })
            .AsNoTracking().ToListAsync();

        var pmtByCar = pmtGroups
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var deposits = g.Where(x => x.Status == CarCarConst.Stage.Finished).OrderBy(x => x.EndDate).ToList();
                    return (
                        Paid: g.Sum(x => x.Amount),
                        LastDate: g.Max(x => (DateTime?)x.EndDate),
                        DepositPaid: deposits.Sum(x => x.Amount),
                        DepositLastDate: deposits.Count > 0 ? deposits.Max(x => (DateTime?)x.EndDate) : null,
                        DepositTimeline: deposits.Select(x => (x.EndDate, x.Amount)).ToList());
                },
                StringComparer.OrdinalIgnoreCase);

        var todayRef = DateTime.Today;
        var grtGroups = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && (d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Rejected
                && (d.DateExpired == null || d.DateExpired >= todayRef))
            .Select(d => new { d.CarId, d.GuaranteeValue })
            .ToListAsync();

        var grtByCar = grtGroups
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue), StringComparer.OrdinalIgnoreCase);

        var dlrCtrDtls = (await db.CtDealerContractDetails.AsNoTracking()
            .Where(d => d.DlrCtrStatusDtl != "R" && d.DlrCtrStatusDtl != "C")
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var bpMap = await db.BplBusinessPlans.AsNoTracking()
            .Where(b => b.HTCStaffInCharge != null && b.HTCStaffInCharge != "")
            .OrderByDescending(b => b.YearPlan)
            .ToListAsync();
        var staffByDealer = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var b in bpMap) staffByDealer.TryAdd(b.DealerCode, b.HTCStaffInCharge!);

        var areaMap = await TurboBWave5ReportHelper.BuildDealerAreaMapAsync(db);
        var dealerNameMap = await TurboBWave5ReportHelper.BuildDealerNameMapAsync(db);

        var list = new List<CarStockSnapshot>(cars.Count);
        foreach (var c in cars)
        {
            if (asOfEnd.HasValue && c.CreatedDate > asOfEnd.Value) continue;

            vins.TryGetValue(c.VIN ?? "", out var vin);
            dealByCar.TryGetValue(c.CarId, out var dtl);
            var deal = dtl?.Deal;
            cdoByCar.TryGetValue(c.CarId, out var cdoDtl);
            var cdo = cdoDtl?.DeliveryOrder;

            var effEnd = asOfEnd ?? DateTime.MaxValue;
            var hasOutCdo = cdoDtl != null
                && (cdoDtl.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || cdoDtl.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
                && cdoDtl.DeliveryOutDate.HasValue
                && cdoDtl.DeliveryOutDate.Value <= effEnd;

            if (requireOutCdo && !hasOutCdo) continue;

            OrdSalesOrderRoot? so = null;
            if (!string.IsNullOrWhiteSpace(c.SOCode)) soMap.TryGetValue(c.SOCode, out so);

            DlrContract? ctr = null;
            if (!string.IsNullOrWhiteSpace(deal?.DlrContractNo)) ctrMap.TryGetValue(deal.DlrContractNo, out ctr);
            else if (!string.IsNullOrWhiteSpace(c.DlrCtrNo)) ctrMap.TryGetValue(c.DlrCtrNo, out ctr);

            MstSalesMan? sm = null;
            if (!string.IsNullOrWhiteSpace(deal?.SMCode)) smMap.TryGetValue(deal.SMCode, out sm);

            DlsDealerCustomer? cust = null;
            var custCode = deal?.CustomerCodeBuyer ?? deal?.CustomerCodeDriver;
            if (!string.IsNullOrWhiteSpace(custCode)) custMap.TryGetValue(custCode, out cust);

            pmtByCar.TryGetValue(c.CarId, out var pmt);
            grtByCar.TryGetValue(c.CarId, out var grtVal);

            var soldDate = dtl?.DeliveryDate ?? deal?.DealDate;
            var isSellRange = dtl != null
                && deal != null
                && deal.FlagInitDeal == CarVinConst.Flag.Inactive
                && (dtl.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved || dtl.DeliveryStatus == DlsDealConst.DeliveryStatus.Finish)
                && (!soldDate.HasValue || soldDate.Value <= effEnd);
            var isSellCustomer = isSellRange && string.IsNullOrWhiteSpace(deal!.DealerCodeBuyer);
            var isSellDealer = isSellRange && !string.IsNullOrWhiteSpace(deal!.DealerCodeBuyer);

            var isInStock = !isSellRange && hasOutCdo
                && (cdoDtl!.DeliveryEndDate.HasValue && cdoDtl.DeliveryEndDate.Value <= effEnd || cdoDtl.ConfirmStatus == CarDeliveryOrderConst.Status.Finished && !cdoDtl.DeliveryEndDate.HasValue);

            var isBuyDealer = isInStock && deal != null && deal.FlagInitDeal == CarVinConst.Flag.Inactive && !string.IsNullOrWhiteSpace(deal.DealerCodeBuyer);
            var isOnWay = !isSellRange && hasOutCdo && !isInStock;

            var myStatus = isSellCustomer ? "SELLCUSTOMER"
                : isSellDealer ? "SELLDEALER"
                : isBuyDealer ? "BUYDEALER"
                : isInStock ? "INSTOCK"
                : isOnWay ? "ONWAY"
                : "BOChuaXuatKho";
            var statusVal = myStatus switch
            {
                "SELLCUSTOMER" => "Đã bán lẻ",
                "SELLDEALER" => "Đã bán ngang",
                "BUYDEALER" => "Mua ngang tồn kho",
                "INSTOCK" => "Tồn kho ĐL",
                "ONWAY" => "Đang đi đường",
                _ => "BO chưa xuất kho"
            };

            DateTime? cocOnlyDate = (pmt.DepositPaid + grtVal >= c.UnitPriceActual && c.UnitPriceActual > 0) ? pmt.DepositLastDate : null;

            DateTime? cmp1Date = null;
            decimal cmp1Accum = 0m;
            if (pmt.DepositTimeline is { Count: > 0 } && c.UnitPriceActual > 0)
            {
                dlrCtrDtls.TryGetValue(c.CarId, out var ctrDtl);
                var minPct = string.Equals(c.AssemblyStatus, "CBU", StringComparison.OrdinalIgnoreCase) ? 30m : 15m;
                var basePrice = ctrDtl != null && ctrDtl.UnitPrice > 0 ? ctrDtl.UnitPrice : c.UnitPriceActual;
                var threshold = minPct / 100m * basePrice;
                decimal running = 0m;
                foreach (var (dt, amt) in pmt.DepositTimeline)
                {
                    running += amt;
                    if (running >= threshold)
                    {
                        cmp1Date = dt;
                        cmp1Accum = running;
                        break;
                    }
                }
            }

            var dCode = deal?.DealerCode ?? c.DealerCode;
            var zone = deal?.AreaNameDealer ?? so?.AreaCode ?? (areaMap.TryGetValue(dCode, out var ac) ? ac : TurboBWave5ReportHelper.AreaFromDealerPrefix(dCode));
            var zoneName = so?.AreaName ?? zone;
            var dName = deal?.DealerName ?? so?.DealerName ?? cdo?.md_DealerName ?? (dealerNameMap.TryGetValue(dCode, out var dn) ? dn : dCode);
            var staff = so?.HTCStaffInCharge ?? ctr?.HTCStaffInCharge ?? (staffByDealer.TryGetValue(dCode, out var st) ? st : "");
            var dutyPct = c.UnitPriceActual > 0
                ? Math.Min(100m, Math.Round((pmt.Paid + grtVal) * 100m / c.UnitPriceActual, 2))
                : c.DutyCompletePercent;

            list.Add(new CarStockSnapshot
            {
                Car = c,
                Vin = vin,
                Deal = deal,
                DealDetail = dtl,
                Cdo = cdo,
                CdoDetail = cdoDtl,
                So = so,
                Contract = ctr,
                SalesMan = sm,
                Customer = cust,
                DealerName = dName,
                ZoneCode = zone,
                ZoneName = zoneName,
                HTCStaffInCharge = staff,
                PaidAmount = pmt.Paid,
                LastPaidDate = pmt.LastDate,
                CocOnlyCompletedDate = cocOnlyDate,
                Cmp1PaymentEndDateCbu30Ckd15 = cmp1Date,
                Cmp1AmountAccumCbu30Ckd15 = cmp1Accum,
                GuaranteeAmount = grtVal,
                DutyPercent = dutyPct,
                MyStatus = myStatus,
                StatusValue = statusVal
            });
        }

        return list;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 60. RptSellCustomerDealerForSaleMst — Báo cáo bán lẻ ĐL
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSellCustomerDealerForSaleMstService
{
    Task<PagedResult<RptSellCustomerDealer_ForSale_MstDto>> SearchAsync(RptSellCustomerDealerForSaleMstSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSellCustomerDealerForSaleMstSearchFilter filter);
}

public class RptSellCustomerDealerForSaleMstService(AppDbContext db) : IRptSellCustomerDealerForSaleMstService
{
    private async Task<List<RptSellCustomerDealer_ForSale_MstDto>> QueryAllAsync(RptSellCustomerDealerForSaleMstSearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptSellCustomerDealer_ForSale_Mst_Get);
        if (f.DateFrom.HasValue && f.DateTo.HasValue && f.DateFrom.Value.Date > f.DateTo.Value.Date)
            throw new CarDomainException(TurboBWave5Errors.RptStatistic_DealerStock_21_InvalidInput, "Từ ngày không được lớn hơn Đến ngày.", 400);

        var dFrom = f.DateFrom?.Date ?? DateTime.MinValue;
        var dTo = f.DateTo.HasValue ? f.DateTo.Value.Date.AddDays(1).AddTicks(-1) : DateTime.MaxValue;
        var dc = f.DealerCode?.Trim();

        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, requireOutCdo: true);
        var rows = new List<RptSellCustomerDealer_ForSale_MstDto>();
        foreach (var s in snaps)
        {
            if (s.MyStatus != "SELLCUSTOMER" || s.DealDetail == null || s.Deal == null) continue;
            if (!string.IsNullOrWhiteSpace(s.Deal.DealerCodeBuyer) || s.Deal.FlagInitDeal != CarVinConst.Flag.Inactive || string.IsNullOrWhiteSpace(s.DealDetail.DealNoPrevious))
                continue;
            var dlvDate = s.DealDetail.DeliveryDate ?? s.Deal.DealDate;
            if (dlvDate < dFrom || dlvDate > dTo) continue;
            if (!string.IsNullOrEmpty(dc) && !string.Equals(s.Deal.DealerCode, dc, StringComparison.OrdinalIgnoreCase)) continue;

            var c = s.Car;
            var v = s.Vin;
            var d = s.Deal;
            var dtl = s.DealDetail;
            var cusArea = d.AreaNameCus ?? s.Customer?.ProvinceName ?? d.BuyerProvince ?? "";

            rows.Add(new RptSellCustomerDealer_ForSale_MstDto
            {
                CARID = c.CarId,
                CVMODELCODE = v?.ModelCode ?? c.ModelCode,
                NEXTDLSDDEALERCODEOWNER = d.DealerCodeBuyer ?? d.DealerCode,
                CVCOLORCODE = v?.ColorCode ?? c.ColorCode,
                COLOR_VN_COMBINED = dtl.ColorNameVN ?? c.ColorCode,
                DLSDDEALERCODEOWNER = d.DealerCode,
                DEALERNAME = s.DealerName,
                DLSDDEALERCODESOURCE = c.DealerCode,
                NEXTDLSDDLSDDEALNO = d.DealNo,
                SPECDESCRIPTION = c.SpecDescription ?? dtl.SpecDescription,
                MYSTATUS = "SELLCUSTOMER",
                VIN = c.VIN ?? dtl.VIN,
                TT_CARID = 1,
                CVCUSTOMSCLEARANCEDATE = v?.CustomsClearanceDate,
                DUTYCOMPLETEDDATE = c.TotalCompletedDate ?? s.LastPaidDate,
                TOTALCOMPLETEDDATE = c.TotalCompletedDate,
                CMP1_PAYMENTENDDATE_CBU30_CKD15 = s.Cmp1PaymentEndDateCbu30Ckd15 ?? c.DepositDutyEndDate,
                COCONLY_COMPLETEDDATE = s.CocOnlyCompletedDate,
                CCSPECCODE = c.SpecCode,
                CVCOLORCODE1 = v?.ColorCode ?? c.ColorCode,
                CVMODELCODE1 = v?.ModelCode ?? c.ModelCode,
                DLSDPRONVINCENAMEBUYER = d.BuyerProvince ?? s.Customer?.ProvinceName,
                DLSDDEALERNAMEOWNER = s.DealerName,
                PRODUCTIONMONTH = v?.ProductionMonth,
                PRODUCTIONYEAR = v?.ProductionYearActual ?? (v?.ProductionMonth?.Length >= 4 ? v.ProductionMonth[..4] : null),
                SOCODE = c.SOCode,
                OSODAPPROVEDDATE = s.So?.ApprDTime ?? c.ApprovedDate,
                SALESTYPENAMEVN = s.Contract?.SalesTypeNameVN ?? d.SalesType,
                NEXTDLSDDDELIVERYMONTH = dlvDate.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                DCD_UNITPRICE = dtl.Price > 0 ? dtl.Price : c.UnitPriceActual,
                AREACODECUS = cusArea,
                AREANAMECUS = cusArea,
                AREACODEDEALER = s.ZoneCode,
                AREANAMEDEALER = s.ZoneName,
                HTCSTAFFINCHARGE = s.HTCStaffInCharge,
                CODATE = v?.CODate,
                COYEAR = v?.CODate?.Year.ToString(CultureInfo.InvariantCulture),
                SMCODE = d.SMCode,
                SMNAME = s.SalesMan?.SMName ?? s.Contract?.SMName,
                DDDDELIVERYDATE = dtl.DeliveryDate,
                DD2DEALDATE = d.DealDate,
                DCCREATEDDATE = s.Contract?.CreatedDate ?? d.CreatedDate
            });
        }

        return rows.OrderByDescending(r => r.DDDDELIVERYDATE ?? r.DD2DEALDATE).ThenBy(r => r.CARID).ToList();
    }

    public async Task<PagedResult<RptSellCustomerDealer_ForSale_MstDto>> SearchAsync(RptSellCustomerDealerForSaleMstSearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSellCustomerDealerForSaleMstSearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã xe", x => x.CARID),
            ("VIN", x => x.VIN),
            ("Đại lý bán", x => x.DLSDDEALERCODEOWNER),
            ("Tên đại lý", x => x.DEALERNAME),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Màu", x => x.COLOR_VN_COMBINED),
            ("Số Deal", x => x.NEXTDLSDDLSDDEALNO),
            ("Ngày giao KH", x => x.DDDDELIVERYDATE),
            ("Ngày Deal", x => x.DD2DEALDATE),
            ("Giá bán", x => x.DCD_UNITPRICE),
            ("Tỉnh KH", x => x.DLSDPRONVINCENAMEBUYER),
            ("TVBH", x => x.SMNAME),
            ("Vùng ĐL", x => x.AREANAMEDEALER));
}

// ═══════════════════════════════════════════════════════════════════════════
// 61. RptShareHTCStock03 — Thông tin kế hoạch giao xe (chia sẻ 2 tuần)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptShareHTCStock03Service
{
    Task<PagedResult<RptShare_HTCStock03Dto>> SearchAsync(RptShareHTCStock03SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptShareHTCStock03SearchFilter filter);
}

public class RptShareHTCStock03Service(AppDbContext db) : IRptShareHTCStock03Service
{
    private static readonly HashSet<string> ValidRanges = new(StringComparer.OrdinalIgnoreCase)
    {
        "ALL", "DlvImmediate", "DlvThisWeek", "DlvNextWeek", "DlvOverNextWeek"
    };

    private async Task<List<RptShare_HTCStock03Dto>> QueryAllAsync(RptShareHTCStock03SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptShare_HTCStock03_Get);
        var rangeFilter = f.DeliveryRangeType?.Trim() ?? "";
        if (!string.IsNullOrEmpty(rangeFilter) && !ValidRanges.Contains(rangeFilter))
            throw new CarDomainException(TurboBWave5Errors.RptShare_HTCStock03_InvalidInput, $"Khoảng thời gian giao xe '{f.DeliveryRangeType}' không hợp lệ.", 400);

        var today = DateTime.Today;
        var tEnd = today.AddDays(1).AddTicks(-1);
        var beginThisWeek = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var next2Week = beginThisWeek.AddDays(14);
        var refMax = new DateTime(2100, 1, 1);

        var outCarIds = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
                && d.DeliveryOutDate != null && d.DeliveryOutDate <= tEnd)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var q = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.FlagEarlyCancel == CarVinConst.Flag.Inactive && c.CarCancelDate == null);
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput) && !string.Equals(f.DealerCodeInput.Trim(), "HTV", StringComparison.OrdinalIgnoreCase))
        {
            var dc = f.DealerCodeInput.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }

        var cars = await q.OrderBy(c => c.DealerCode).ThenBy(c => c.CarId).AsNoTracking().ToListAsync();
        var vins = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var pmtMap = (await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => d.Payment != null
                && (d.Payment.PaymentStatus == CarCarConst.Stage.Approved || d.Payment.PaymentStatus == CarCarConst.Stage.Finished)
                && string.IsNullOrWhiteSpace(d.GuaranteeNo))
            .Select(d => new { d.CarId, d.Amount })
            .ToListAsync())
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount), StringComparer.OrdinalIgnoreCase);

        var grtMap = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && (d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Rejected)
            .Select(d => new { d.CarId, d.GuaranteeValue })
            .ToListAsync())
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue), StringComparer.OrdinalIgnoreCase);

        var cdoMap = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus != CarDeliveryOrderConst.Status.Cancel && d.ConfirmStatus != CarDeliveryOrderConst.Status.Rejected)
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<RptShare_HTCStock03Dto>(cars.Count);
        foreach (var c in cars)
        {
            if (outCarIds.Contains(c.CarId)) continue;
            vins.TryGetValue(c.VIN ?? "", out var v);
            pmtMap.TryGetValue(c.CarId, out var paid);
            grtMap.TryGetValue(c.CarId, out var grtVal);
            cdoMap.TryGetValue(c.CarId, out var cdo);

            var pct = c.UnitPriceActual > 0 ? Math.Min(100m, Math.Round((paid + grtVal) * 100m / c.UnitPriceActual, 2)) : c.DutyCompletePercent;
            var pmtPct = c.UnitPriceActual > 0 ? Math.Min(100m, Math.Round(paid * 100m / c.UnitPriceActual, 2)) : 0m;
            var grtPct = c.UnitPriceActual > 0 ? Math.Min(100m, Math.Round(grtVal * 100m / c.UnitPriceActual, 2)) : 0m;
            var refDate = v?.CQStartDate ?? v?.CQExpectedDate ?? refMax;
            if (refDate >= next2Week) continue;
            var dutyDays = Math.Max(0, (int)(today - refDate.Date).TotalDays);
            var (_, _, dlvRange) = TurboBWave5ReportHelper.ClassifyDutyBuckets(pct, dutyDays, refDate, today);

            if (!string.IsNullOrEmpty(rangeFilter) && !string.Equals(rangeFilter, "ALL", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(dlvRange, rangeFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            var lt = v?.LoaiThung;
            var ltText = !string.IsNullOrWhiteSpace(lt) && CarVinConst.LoaiThung.Labels.TryGetValue(lt, out var lbl) ? lbl : lt;

            rows.Add(new RptShare_HTCStock03Dto
            {
                CARID = c.CarId,
                CCSPECCODE = c.SpecCode,
                CCMODELCODE = c.ModelCode,
                CCCOLORCODE = c.ColorCode,
                UNITPRICEACTUAL = c.UnitPriceActual,
                VIN = c.VIN,
                CVSPECCODE = v?.SpecCode ?? c.SpecCode,
                CVMODELCODE = v?.ModelCode ?? c.ModelCode,
                CVCOLORCODE = v?.ColorCode ?? c.ColorCode,
                TYPECB = v?.TypeCB,
                LOAITHUNG = lt,
                ACTUALSPEC = v?.ActualSpec,
                SERIALNO = v?.SerialNo,
                PRODUCTIONYEARACTUAL = v?.ProductionYearActual,
                LOAITHUNGTEXT = ltText,
                DEALERCODE = c.DealerCode,
                FLAGDIRECT = "0",
                CVSPECDESCRIPTION = c.SpecDescription,
                CVMODELNAME = v?.ModelCode ?? c.ModelCode,
                CVCOLOREXTCODE = v?.ColorCode ?? c.ColorCode,
                DELIVERYORDERNO = cdo?.DeliveryOrderNo,
                SOCODE = c.SOCode,
                REFDATE = refDate,
                DELIVERYRANGETYPE = dlvRange,
                DEPOSITAMOUNTTOTAL = paid,
                DUTYCOMPLETEDPERCENT = pct,
                DUTYCOMPLETEDPERCENT_AF = pct,
                GRT_PERCENT = grtPct,
                PAYMENT_DEPOSIT_PERCENT = pmtPct,
                DUTYDAYS = dutyDays,
                FLAGAUTOLXX = c.FlagCarDeliveryOrder,
                TOTAL = 1m,
                TOTAL1 = 1m,
                COUPLE_COLOR_CODE = v?.ColorCode ?? c.ColorCode
            });
        }

        return rows;
    }

    public async Task<PagedResult<RptShare_HTCStock03Dto>> SearchAsync(RptShareHTCStock03SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptShareHTCStock03SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã xe", x => x.CARID),
            ("Đại lý", x => x.DEALERCODE),
            ("VIN", x => x.VIN),
            ("Model", x => x.CCMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Màu", x => x.CCCOLORCODE),
            ("Giá thực tế", x => x.UNITPRICEACTUAL),
            ("Đã TT", x => x.DEPOSITAMOUNTTOTAL),
            ("% Nghĩa vụ", x => x.DUTYCOMPLETEDPERCENT),
            ("Số ngày nghĩa vụ", x => x.DUTYDAYS),
            ("Nhóm ngày", x => x.DELIVERYRANGETYPE),
            ("Số LXX", x => x.DELIVERYORDERNO));
}

// ═══════════════════════════════════════════════════════════════════════════
// 62. RptSMCertificate — Báo cáo chứng chỉ TVBH / nhân viên đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSMCertificateService
{
    Task<PagedResult<Rpt_SMCertificateDto>> SearchAsync(RptSMCertificateSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSMCertificateSearchFilter filter);
}

public class RptSMCertificateService(AppDbContext db) : IRptSMCertificateService
{
    private async Task<List<Rpt_SMCertificateDto>> QueryAllAsync(RptSMCertificateSearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.Rpt_SMCertificate_Get);
        var hrMonth = TurboBWave5ReportHelper.NormalizeMonth(f.HRMonth, TurboBWave5Errors.Rpt_SMCertificate_Get);
        DateTime? monthStart = null;
        DateTime? monthEnd = null;
        if (!string.IsNullOrEmpty(hrMonth))
        {
            monthStart = DateTime.ParseExact(hrMonth + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            monthEnd = monthStart.Value.AddMonths(1).AddDays(-1);
        }

        var excludedDealers = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "VKL01", "VU005", "VU008" };
        var q = db.MstSalesMen.AsNoTracking()
            .Include(s => s.Certificates)
            .Where(s => s.FlagActive == CarVinConst.Flag.Active
                && !excludedDealers.Contains(s.DealerCode)
                && (s.SMStatus == MstSalesManConst.Status.ChinhThuc || s.SMStatus == MstSalesManConst.Status.ThuViec));

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(s => s.DealerCode == dc);
        }

        var staff = await q.AsNoTracking().ToListAsync();
        if (monthStart.HasValue && monthEnd.HasValue)
        {
            staff = staff.Where(s =>
                (!s.SMStartDate.HasValue || s.SMStartDate.Value <= monthEnd.Value)
                && (!s.SMEndDate.HasValue || s.SMEndDate.Value >= monthStart.Value))
                .ToList();
        }

        var areaMap = await TurboBWave5ReportHelper.BuildDealerAreaMapAsync(db);
        var dealerNameMap = await TurboBWave5ReportHelper.BuildDealerNameMapAsync(db);
        var effectiveMonth = string.IsNullOrEmpty(hrMonth) ? DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture) : hrMonth;

        var rows = staff
            .GroupBy(s => new { s.DealerCode, s.SMType })
            .Select(g =>
            {
                var first = g.First();
                var areaCode = areaMap.TryGetValue(g.Key.DealerCode, out var ac) ? ac : TurboBWave5ReportHelper.AreaFromDealerPrefix(g.Key.DealerCode);
                var dealerName = !string.IsNullOrWhiteSpace(first.DealerName)
                    ? first.DealerName
                    : (dealerNameMap.TryGetValue(g.Key.DealerCode, out var dn) ? dn : g.Key.DealerCode);
                var total = g.Count();
                var certified = g.Count(s =>
                    (!string.IsNullOrWhiteSpace(s.CertificateCode) && !string.Equals(s.CertificateCode.Trim(), "NONE", StringComparison.OrdinalIgnoreCase))
                    || s.Certificates.Any(c => !string.IsNullOrWhiteSpace(c.CertificateCode)
                        && !string.Equals(c.CertificateCode.Trim(), "NONE", StringComparison.OrdinalIgnoreCase)
                        && (!monthEnd.HasValue || !c.EffStartCertificate.HasValue || c.EffStartCertificate.Value <= monthEnd.Value)
                        && (!monthStart.HasValue || !c.EffEndCertificate.HasValue || c.EffEndCertificate.Value >= monthStart.Value)));
                return new Rpt_SMCertificateDto
                {
                    AreaCode = areaCode,
                    AreaName = areaCode,
                    DealerCode = g.Key.DealerCode,
                    DealerName = dealerName,
                    HRMonth = effectiveMonth,
                    SMType = g.Key.SMType,
                    TotalQtySM = total,
                    TotalQtySMOtherNone = certified,
                    Rate = total > 0 ? (int)Math.Round(certified * 100.0 / total) : 0
                };
            })
            .OrderBy(r => r.DealerCode)
            .ThenBy(r => r.SMType)
            .ToList();

        return rows;
    }

    public async Task<PagedResult<Rpt_SMCertificateDto>> SearchAsync(RptSMCertificateSearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSMCertificateSearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Khu vực", x => x.AreaCode),
            ("Mã ĐL", x => x.DealerCode),
            ("Tên ĐL", x => x.DealerName),
            ("Tháng HR", x => x.HRMonth),
            ("Loại NV", x => x.SMType),
            ("Tổng NV", x => x.TotalQtySM),
            ("NV có chứng chỉ", x => x.TotalQtySMOtherNone),
            ("Tỷ lệ (%)", x => x.Rate));
}

// ═══════════════════════════════════════════════════════════════════════════
// 63. RptSPLSPSupportRetail — Báo cáo Chính sách hỗ trợ bán lẻ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSPLSPSupportRetailService
{
    Task<PagedResult<Rpt_SPL_SPSupportRetailDto>> SearchAsync(RptSPLSPSupportRetailSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSPLSPSupportRetailSearchFilter filter);
}

public class RptSPLSPSupportRetailService(AppDbContext db) : IRptSPLSPSupportRetailService
{
    private async Task<List<Rpt_SPL_SPSupportRetailDto>> QueryAllAsync(RptSPLSPSupportRetailSearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateDateRange(f.TDate_From, f.TDate_To, TurboBWave5Errors.Rpt_SPL_SPSupportRetail_InvalidDateInput, "ngày hỗ trợ");
        TurboBWave5ReportHelper.ValidateDateRange(f.HTCDatePayment_From, f.HTCDatePayment_To, TurboBWave5Errors.Rpt_SPL_SPSupportRetail_InvalidDateInput, "ngày HTC thanh toán");
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.Rpt_SPL_SPSupportRetail);

        var q = db.SplSPSupportRetails.AsNoTracking();
        var dealers = TurboBWave5ReportHelper.SplitCsvCodes(f.DealerCodeConditionList);
        if (dealers.Count > 0) q = q.Where(x => dealers.Contains(x.DealerCode));
        var spsrList = TurboBWave5ReportHelper.SplitCsvCodes(f.SPSRCodeConditionList);
        if (spsrList.Count > 0) q = q.Where(x => spsrList.Contains(x.SPSRCode));

        if (f.TDate_From.HasValue)
        {
            var df = f.TDate_From.Value.Date;
            q = q.Where(x => x.DateSupport >= df);
        }
        if (f.TDate_To.HasValue)
        {
            var dt = f.TDate_To.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(x => x.DateSupport <= dt);
        }
        if (f.HTCDatePayment_From.HasValue)
        {
            var df = f.HTCDatePayment_From.Value.Date;
            q = q.Where(x => x.HTCDatePayment >= df);
        }
        if (f.HTCDatePayment_To.HasValue)
        {
            var dt = f.HTCDatePayment_To.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(x => x.HTCDatePayment <= dt);
        }
        if (!string.IsNullOrWhiteSpace(f.SPNo))
        {
            var pat = TurboBWave5ReportHelper.LikePat(f.SPNo);
            q = q.Where(x => x.SPNo != null && EF.Functions.Like(x.SPNo, pat, "\\"));
        }

        var items = await q.OrderByDescending(x => x.DateSupport ?? x.CreatedDate).ThenBy(x => x.VIN).AsNoTracking().ToListAsync();
        var polMap = (await db.SplSalesPolicyMsts.AsNoTracking().ToListAsync())
            .GroupBy(p => p.SPSRCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var vinMap = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN, StringComparer.OrdinalIgnoreCase);
        var dealMap = (await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null
                && d.VIN != null && d.VIN != ""
                && d.DeliveryStatus != DlsDealConst.DeliveryStatus.Cancel
                && string.IsNullOrWhiteSpace(d.Deal.DealerCodeBuyer)
                && d.Deal.FlagInitDeal == CarVinConst.Flag.Inactive
                && !string.IsNullOrWhiteSpace(d.DealNoPrevious))
            .AsNoTracking().ToListAsync())
            .GroupBy(d => d.VIN!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var smMap = (await db.MstSalesMen.AsNoTracking().ToListAsync())
            .GroupBy(s => s.SMCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var prdMap = (await db.PrdPaymentReqDiscounts.AsNoTracking().ToListAsync())
            .GroupBy(p => p.PRDiscountNo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var areaMap = await TurboBWave5ReportHelper.BuildDealerAreaMapAsync(db);
        var bpMap = (await db.BplBusinessPlans.AsNoTracking()
            .Where(b => b.HTCStaffInCharge != null && b.HTCStaffInCharge != "")
            .ToListAsync())
            .GroupBy(b => b.DealerCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().HTCStaffInCharge!, StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_SPL_SPSupportRetailDto>(items.Count);
        foreach (var x in items)
        {
            polMap.TryGetValue(x.SPSRCode, out var pol);
            vinMap.TryGetValue(x.VIN, out var v);
            dealMap.TryGetValue(x.VIN, out var dd);
            PrdPaymentReqDiscount? prd = null;
            if (!string.IsNullOrWhiteSpace(x.PRDiscountNo)) prdMap.TryGetValue(x.PRDiscountNo, out prd);
            MstSalesMan? sm = null;
            if (!string.IsNullOrWhiteSpace(dd?.Deal?.SMCode)) smMap.TryGetValue(dd.Deal.SMCode, out sm);

            rows.Add(new Rpt_SPL_SPSupportRetailDto
            {
                DealerCode = x.DealerCode,
                TOTAL = 1m,
                SPSRCode = x.SPSRCode,
                ModelCode = x.ModelCode ?? dd?.ModelCode ?? v?.ModelCode,
                ModelName = dd?.ModelName ?? x.ModelCode,
                SpecCode = x.SpecCode ?? dd?.SpecCode ?? v?.SpecCode,
                SpecDesc = dd?.SpecDescription ?? x.SpecCode,
                AmountSupport = x.AmountHTCAppr > 0 ? x.AmountHTCAppr : x.AmountSupport,
                SPNo = x.SPNo ?? pol?.SPNo,
                VIN = x.VIN,
                DateSupport = x.DateSupport,
                DeliveryDate = dd?.DeliveryDate ?? x.CDODDeliveryOutDate,
                Approved_Date = x.OSODApprovedDate,
                Remark = x.Remark,
                FormBusinessSupportName = pol?.FormBusinessSupportCode ?? pol?.Remark,
                SPSRType = pol?.SPSRType,
                AreaName = dd?.Deal?.AreaNameDealer ?? (areaMap.TryGetValue(x.DealerCode, out var ac) ? ac : TurboBWave5ReportHelper.AreaFromDealerPrefix(x.DealerCode)),
                HTCStaffInCharge = bpMap.TryGetValue(x.DealerCode, out var st) ? st : null,
                PRDiscountNo = x.PRDiscountNo,
                DealDate = dd?.Deal?.DealDate,
                CreatedDate = prd?.CreatedDate ?? x.CreatedDate,
                Appr2Date = prd?.Appr2Date,
                ProductionMonth = v?.ProductionMonth,
                SMName = sm?.SMName,
                HTCDatePayment = x.HTCDatePayment
            });
        }
        return rows;
    }

    public async Task<PagedResult<Rpt_SPL_SPSupportRetailDto>> SearchAsync(RptSPLSPSupportRetailSearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSPLSPSupportRetailSearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã ĐL", x => x.DealerCode),
            ("Mã CSBH", x => x.SPSRCode),
            ("Số hiệu CS", x => x.SPNo),
            ("VIN", x => x.VIN),
            ("Model", x => x.ModelCode),
            ("Spec", x => x.SpecCode),
            ("Số tiền hỗ trợ", x => x.AmountSupport),
            ("Ngày hỗ trợ", x => x.DateSupport),
            ("Ngày giao KH", x => x.DeliveryDate),
            ("Phiếu CK", x => x.PRDiscountNo),
            ("Ngày HTC TT", x => x.HTCDatePayment));
}

// ═══════════════════════════════════════════════════════════════════════════
// 64. RptStatisticDealerStock21 — Tổng hợp trạng thái xe tại ĐL (Mst + Detail)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticDealerStock21Service
{
    Task<PagedResult<RptStatistic_DealerStock_21_MstDto>> SearchAsync(RptStatisticDealerStock21SearchFilter filter);
    Task<PagedResult<RptStatistic_DealerStock_21DetailDto>> SearchDetailAsync(RptStatisticDealerStock21SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticDealerStock21SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptStatisticDealerStock21SearchFilter filter);
}

public class RptStatisticDealerStock21Service(AppDbContext db) : IRptStatisticDealerStock21Service
{
    private async Task<List<RptStatistic_DealerStock_21DetailDto>> BuildDealerStock21RowsAsync(RptStatisticDealerStock21SearchFilter f, string invalidInputErrCode)
    {
        if (!f.Date_From.HasValue)
            throw new CarDomainException(invalidInputErrCode, "Vui lòng nhập Từ ngày (Date_From).", 400);
        TurboBWave5ReportHelper.ValidateDateRange(f.Date_From, f.Date_To, invalidInputErrCode, "trạng thái xe đại lý");
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_DealerStock_21_Mst);

        var dFrom = f.Date_From.Value.Date;
        var dTo = (f.Date_To ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);
        var zoneFilter = f.ZoneCode?.Trim();
        var dealerFilter = f.DealerCode?.Trim();

        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, dTo, requireOutCdo: true);
        var rows = new List<RptStatistic_DealerStock_21DetailDto>();

        foreach (var s in snaps)
        {
            var c = s.Car;
            var dCode = s.Deal?.DealerCode ?? c.DealerCode;
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(dCode, dealerFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(s.ZoneCode, zoneFilter, StringComparison.OrdinalIgnoreCase)) continue;

            if (s.MyStatus == "SELLCUSTOMER" || s.MyStatus == "SELLDEALER")
            {
                var dlvDate = s.DealDetail?.DeliveryDate ?? s.Deal?.DealDate;
                if (dlvDate.HasValue && dlvDate.Value < dFrom) continue;
            }

            rows.Add(new RptStatistic_DealerStock_21DetailDto
            {
                CarID = c.CarId,
                CVMODELCODE = s.Vin?.ModelCode ?? c.ModelCode,
                NEXTDLSDDEALERCODEOWNER = s.Deal?.DealerCodeBuyer ?? s.Deal?.DealerCode,
                CVCOLORCODE = s.Vin?.ColorCode ?? c.ColorCode,
                COLOR_VN_COMBINED = s.DealDetail?.ColorNameVN ?? c.ColorCode,
                DLSDDEALERCODEOWNER = dCode,
                DLSDDEALERCODESOURCE = c.DealerCode,
                NEXTDLSDDLSDDEALNO = s.Deal?.DealNo,
                SPECDESCRIPTION = c.SpecDescription,
                MyStatus = s.MyStatus,
                STATUSVALUE = s.StatusValue,
                VIN = c.VIN,
                TT_CARID = 1,
                CVCUSTOMSCLEARANCEDATE = s.Vin?.CustomsClearanceDate,
                DUTYCOMPLETEDDATE = c.TotalCompletedDate ?? s.LastPaidDate,
                TOTALCOMPLETEDDATE = c.TotalCompletedDate,
                CMP1_PAYMENTENDDATE_CBU30_CKD15 = s.Cmp1PaymentEndDateCbu30Ckd15 ?? c.DepositDutyEndDate,
                COCONLY_COMPLETEDDATE = s.CocOnlyCompletedDate,
                CCSPECCODE = c.SpecCode,
                ZoneCode = s.ZoneCode,
                ZoneName = s.ZoneName,
                CTRCARID = s.DealDetail?.CtrCarId,
                OS_HDDT_INVOICECODE = s.DealDetail?.OS_HDDT_InvoiceCode,
                DEALNO = s.Deal?.DealNo,
                PLATENO = s.DealDetail?.PlateNo,
                DELIVERYDATE = s.DealDetail?.DeliveryDate,
                DELIVERYSTATUS = s.DealDetail?.DeliveryStatus,
                DEALERCODEFIRSTOWNER = c.DealerCode,
                CDODDELIVERYOUTDATE = s.CdoDetail?.DeliveryOutDate,
                CDODDELIVERYENDDATE = s.CdoDetail?.DeliveryEndDate,
                DLSDSALESTYPE = s.Deal?.SalesType,
                DLSDDEALDATE = s.Deal?.DealDate,
                DLSDFLAGINITDEAL = s.Deal?.FlagInitDeal,
                DCDLRCONTRACTNO = s.Deal?.DlrContractNo ?? c.DlrCtrNo,
                DSMSMCODE = s.Deal?.SMCode,
                DSMSMNAME = s.SalesMan?.SMName ?? s.Contract?.SMName,
                NEXTDLSDDDELIVERYDATE = s.DealDetail?.DeliveryDate,
                CMP1_AMOUNTACCUM_CBU30_CKD15 = s.Cmp1AmountAccumCbu30Ckd15 > 0 ? s.Cmp1AmountAccumCbu30Ckd15 : s.PaidAmount,
                PMPDAMOUNTTOTAL = s.PaidAmount
            });
        }
        return rows;
    }

    private async Task<List<RptStatistic_DealerStock_21_MstDto>> QueryMasterAllAsync(RptStatisticDealerStock21SearchFilter f)
    {
        var details = await BuildDealerStock21RowsAsync(f, TurboBWave5Errors.RptStatistic_DealerStock_21_MstX_InvalidInput);
        return details
            .GroupBy(x => (
                DealerOwner: x.DLSDDEALERCODEOWNER ?? "",
                Zone: x.ZoneCode ?? "",
                Status: x.MyStatus,
                Model: x.CVMODELCODE ?? "",
                Spec: x.CCSPECCODE ?? ""))
            .Select(g =>
            {
                var first = g.First();
                return new RptStatistic_DealerStock_21_MstDto
                {
                    CarID = first.CarID,
                    CVMODELCODE = first.CVMODELCODE,
                    NEXTDLSDDEALERCODEOWNER = first.NEXTDLSDDEALERCODEOWNER,
                    CVCOLORCODE = first.CVCOLORCODE,
                    COLOR_VN_COMBINED = first.COLOR_VN_COMBINED,
                    DLSDDEALERCODEOWNER = first.DLSDDEALERCODEOWNER,
                    DLSDDEALERCODESOURCE = first.DLSDDEALERCODESOURCE,
                    NEXTDLSDDLSDDEALNO = first.NEXTDLSDDLSDDEALNO,
                    SPECDESCRIPTION = first.SPECDESCRIPTION,
                    MyStatus = first.MyStatus,
                    STATUSVALUE = first.STATUSVALUE,
                    VIN = first.VIN,
                    TT_CARID = g.Sum(i => i.TT_CARID),
                    CVCUSTOMSCLEARANCEDATE = first.CVCUSTOMSCLEARANCEDATE,
                    DUTYCOMPLETEDDATE = first.DUTYCOMPLETEDDATE,
                    TOTALCOMPLETEDDATE = first.TOTALCOMPLETEDDATE,
                    CMP1_PAYMENTENDDATE_CBU30_CKD15 = first.CMP1_PAYMENTENDDATE_CBU30_CKD15,
                    COCONLY_COMPLETEDDATE = first.COCONLY_COMPLETEDDATE,
                    CCSPECCODE = first.CCSPECCODE,
                    ZoneCode = first.ZoneCode,
                    ZoneName = first.ZoneName,
                    CTRCARID = first.CTRCARID,
                    OS_HDDT_INVOICECODE = first.OS_HDDT_INVOICECODE,
                    OS_HDDT_INVOICELINK = first.OS_HDDT_INVOICELINK
                };
            })
            .OrderBy(r => r.DLSDDEALERCODEOWNER)
            .ThenBy(r => r.MyStatus)
            .ThenBy(r => r.CVMODELCODE)
            .ToList();
    }

    public async Task<PagedResult<RptStatistic_DealerStock_21_MstDto>> SearchAsync(RptStatisticDealerStock21SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryMasterAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_DealerStock_21DetailDto>> SearchDetailAsync(RptStatisticDealerStock21SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await BuildDealerStock21RowsAsync(filter, TurboBWave5Errors.RptStatistic_DealerStock_21X_InvalidInput), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticDealerStock21SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryMasterAllAsync(filter),
            ("Đại lý", x => x.DLSDDEALERCODEOWNER),
            ("Vùng", x => x.ZoneCode),
            ("Trạng thái", x => x.MyStatus),
            ("Diễn giải", x => x.STATUSVALUE),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Số lượng xe", x => x.TT_CARID));

    public async Task<byte[]> ExportDetailCsvAsync(RptStatisticDealerStock21SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await BuildDealerStock21RowsAsync(filter, TurboBWave5Errors.RptStatistic_DealerStock_21X_InvalidInput),
            ("Mã xe", x => x.CarID),
            ("VIN", x => x.VIN),
            ("Trạng thái", x => x.MyStatus),
            ("Diễn giải", x => x.STATUSVALUE),
            ("Đại lý", x => x.DLSDDEALERCODEOWNER),
            ("Vùng", x => x.ZoneCode),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Số Deal", x => x.NEXTDLSDDLSDDEALNO),
            ("Ngày xuất kho", x => x.CDODDELIVERYOUTDATE),
            ("Ngày nhận ĐL", x => x.CDODDELIVERYENDDATE),
            ("Ngày giao KH", x => x.DELIVERYDATE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 65. RptStatisticDealerStockForSaleMst — Phân tích bán hàng & tồn kho ĐL
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticDealerStockForSaleMstService
{
    Task<PagedResult<RptStatistic_DealerStock_ForSale_MstDto>> SearchAsync(RptStatisticDealerStockForSaleMstSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticDealerStockForSaleMstSearchFilter filter);
}

public class RptStatisticDealerStockForSaleMstService(AppDbContext db) : IRptStatisticDealerStockForSaleMstService
{
    private async Task<List<RptStatistic_DealerStock_ForSale_MstDto>> QueryAllAsync(RptStatisticDealerStockForSaleMstSearchFilter f)
    {
        if (!f.DateFrom.HasValue)
            throw new CarDomainException(TurboBWave5Errors.RptStatistic_DealerStock_ForSale_Mst_InvalidInput, "Vui lòng nhập Từ ngày (DateFrom).", 400);
        if (f.DateTo.HasValue && f.DateFrom.Value.Date > f.DateTo.Value.Date)
            throw new CarDomainException(TurboBWave5Errors.RptStatistic_DealerStock_21_InvalidInput, "Từ ngày không được lớn hơn Đến ngày.", 400);
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_DealerStock_ForSale_Mst_Get);

        var dFrom = f.DateFrom.Value.Date;
        var dTo = (f.DateTo ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);
        var zoneFilter = f.ZoneCode?.Trim();
        var dealerFilter = f.DealerCode?.Trim();

        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, dTo, requireOutCdo: true);
        var rows = new List<RptStatistic_DealerStock_ForSale_MstDto>();

        foreach (var s in snaps)
        {
            var c = s.Car;
            var dCode = s.Deal?.DealerCode ?? c.DealerCode;
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(dCode, dealerFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(s.ZoneCode, zoneFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (s.MyStatus == "SELLCUSTOMER")
            {
                var dlvDate = s.DealDetail?.DeliveryDate ?? s.Deal?.DealDate;
                if (dlvDate.HasValue && dlvDate.Value < dFrom) continue;
            }

            var priceNew = s.DealDetail?.Price;
            decimal? ratePrice = (priceNew.HasValue && c.UnitPriceActual > 0) ? Math.Round(priceNew.Value / c.UnitPriceActual, 4) : null;
            var cusArea = s.Deal?.AreaNameCus ?? s.Customer?.ProvinceName ?? s.Deal?.BuyerProvince ?? "";

            rows.Add(new RptStatistic_DealerStock_ForSale_MstDto
            {
                CARID = c.CarId,
                CVMODELCODE = s.Vin?.ModelCode ?? c.ModelCode,
                NEXTDLSDDEALERCODEOWNER = s.Deal?.DealerCodeBuyer ?? s.Deal?.DealerCode,
                CVCOLORCODE = s.Vin?.ColorCode ?? c.ColorCode,
                COLOR_VN_COMBINED = s.DealDetail?.ColorNameVN ?? c.ColorCode,
                DLSDDEALERCODEOWNER = dCode,
                DEALERNAME = s.DealerName,
                DLSDDEALERCODESOURCE = c.DealerCode,
                NEXTDLSDDLSDDEALNO = s.Deal?.DealNo,
                SPECDESCRIPTION = c.SpecDescription,
                MYSTATUS = s.MyStatus,
                STATUSVALUE = s.StatusValue,
                VIN = c.VIN,
                TT_CARID = 1,
                CVCUSTOMSCLEARANCEDATE = s.Vin?.CustomsClearanceDate,
                DUTYCOMPLETEDDATE = c.TotalCompletedDate ?? s.LastPaidDate,
                TOTALCOMPLETEDDATE = c.TotalCompletedDate,
                CMP1_PAYMENTENDDATE_CBU30_CKD15 = s.Cmp1PaymentEndDateCbu30Ckd15 ?? c.DepositDutyEndDate,
                COCONLY_COMPLETEDDATE = s.CocOnlyCompletedDate,
                CCSPECCODE = c.SpecCode,
                DLSDPRONVINCENAMEBUYER = s.Deal?.BuyerProvince ?? s.Customer?.ProvinceName,
                DLSDDEALERNAMEOWNER = s.DealerName,
                PRODUCTIONMONTH = s.Vin?.ProductionMonth,
                PRODUCTIONYEAR = s.Vin?.ProductionYearActual,
                SOCODE = c.SOCode,
                OSODAPPROVEDDATE = s.So?.ApprDTime ?? c.ApprovedDate,
                SALESTYPENAMEVN = s.Contract?.SalesTypeNameVN ?? s.Deal?.SalesType,
                NEXTDLSDDDELIVERYMONTH = s.DealDetail?.DeliveryDate?.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                DCD_UNITPRICE = s.DealDetail?.Price,
                AREACODECUS = cusArea,
                AREANAMECUS = cusArea,
                AREACODEDEALER = s.ZoneCode,
                AREANAMEDEALER = s.ZoneName,
                HTCSTAFFINCHARGE = s.HTCStaffInCharge,
                CODATE = s.Vin?.CODate,
                COYEAR = s.Vin?.CODate?.Year.ToString(CultureInfo.InvariantCulture),
                SMCODE = s.Deal?.SMCode,
                SMNAME = s.SalesMan?.SMName ?? s.Contract?.SMName,
                SMHYUNDAICODE = s.SalesMan?.SMHyundaiCode,
                DDDDELIVERYDATE = s.DealDetail?.DeliveryDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DD2DEALDATE = s.Deal?.DealDate,
                DCCREATEDDATE = s.Contract?.CreatedDate,
                DISTRICTNAME = s.Deal?.BuyerDistrictName ?? s.Customer?.DistrictName,
                PRICENEW = priceNew,
                UNITPRICEACTUAL = c.UnitPriceActual,
                RATEPRICE = ratePrice,
                FLAGTESTCAR = c.FlagTestCar,
                ZONECODE = s.ZoneCode,
                ZONENAME = s.ZoneName
            });
        }
        return rows;
    }

    public async Task<PagedResult<RptStatistic_DealerStock_ForSale_MstDto>> SearchAsync(RptStatisticDealerStockForSaleMstSearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticDealerStockForSaleMstSearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã xe", x => x.CARID),
            ("VIN", x => x.VIN),
            ("Trạng thái", x => x.MYSTATUS),
            ("Đại lý", x => x.DLSDDEALERCODEOWNER),
            ("Vùng", x => x.ZONECODE),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Giá thực tế", x => x.UNITPRICEACTUAL),
            ("Giá bán", x => x.PRICENEW),
            ("Tỷ lệ giá", x => x.RATEPRICE),
            ("TVBH", x => x.SMNAME),
            ("Ngày giao KH", x => x.DDDDELIVERYDATE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 66. RptStatisticDMS40CarDeliveryOrder — Xe đủ ĐK tạo LXX đang ĐC nội bộ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticDMS40CarDeliveryOrderService
{
    Task<PagedResult<Rpt_Statistic_DMS40CarDeliveryOrderDto>> SearchAsync(RptStatisticDMS40CarDeliveryOrderSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticDMS40CarDeliveryOrderSearchFilter filter);
}

public class RptStatisticDMS40CarDeliveryOrderService(AppDbContext db) : IRptStatisticDMS40CarDeliveryOrderService
{
    private async Task<List<Rpt_Statistic_DMS40CarDeliveryOrderDto>> QueryAllAsync(RptStatisticDMS40CarDeliveryOrderSearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.Rpt_Statistic_DMS40CarDeliveryOrder_HQ);

        var q = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                && c.CarCancelDate == null
                && c.FlagMapVIN == CarVinConst.Flag.Active
                && c.VIN != null && c.VIN != "");

        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput) && !string.Equals(f.DealerCodeInput.Trim(), "HTV", StringComparison.OrdinalIgnoreCase))
        {
            var dc = f.DealerCodeInput.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.Vin))
        {
            var pat = TurboBWave5ReportHelper.LikePat(f.Vin);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }

        var cars = await q.OrderBy(c => c.CarId).AsNoTracking().ToListAsync();
        var vins = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        // Xe đã có LXX đang active (P/A/F) sẽ bị loại
        var carsWithLxx = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Pending
                || d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved
                || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Chuyển kho / thu hồi / đóng thùng chưa hoàn tất (Common.cs:8020-8075 logic double-negation -> PHẢI có ít nhất 1 lệnh ĐC chưa xong)
        var openRearrangeByVin = (await db.StoStorageRearrangeDetails.AsNoTracking()
            .Include(d => d.Header)
            .Where(d => d.RearrangeDtlStatus != "R" && d.RearrangeDtlStatus != "C" && d.RearrangeEndDate == null)
            .ToListAsync())
            .GroupBy(d => d.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Header?.CreatedDate).First(), StringComparer.OrdinalIgnoreCase);

        var openRetrieveByCar = (await db.StoCarRetrieveDetails.AsNoTracking()
            .Where(d => d.RetrieveDtlStatus != "R" && d.RetrieveDtlStatus != "C" && d.RetrieveEndDate == null)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var openRearCbByVin = (await db.StoRearrangeCBDetails.AsNoTracking()
            .Where(d => d.RearCBDtlStatus != "R" && d.RearCBDtlStatus != "C" && d.RearCBEndDate == null)
            .Select(d => d.VIN)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var finishedRearCbKeys = (await db.StoRearrangeCBDetails.AsNoTracking()
            .Where(d => d.RearCBDtlStatus != "R" && d.RearCBDtlStatus != "C" && d.RearCBEndDate != null)
            .Select(d => new { d.CBReqNo, d.VIN })
            .ToListAsync())
            .Select(x => $"{x.CBReqNo}|{x.VIN}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var openCbReqByVin = (await db.StoCBReqDetails.AsNoTracking()
            .Where(d => d.CBReqDtlStatus != "R" && d.CBReqDtlStatus != "C")
            .Select(d => new { d.CBReqNo, d.VIN })
            .ToListAsync())
            .Where(x => !finishedRearCbKeys.Contains($"{x.CBReqNo}|{x.VIN}"))
            .Select(x => x.VIN)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var pmtMap = (await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => d.Payment != null
                && (d.Payment.PaymentStatus == CarCarConst.Stage.Approved || d.Payment.PaymentStatus == CarCarConst.Stage.Finished)
                && string.IsNullOrWhiteSpace(d.GuaranteeNo))
            .Select(d => new { d.CarId, d.Amount })
            .ToListAsync())
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount), StringComparer.OrdinalIgnoreCase);

        var todayRef = DateTime.Today;
        var grtMap = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && (d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Rejected
                && (d.DateExpired == null || d.DateExpired >= todayRef))
            .Select(d => new { d.CarId, d.GuaranteeValue })
            .ToListAsync())
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue), StringComparer.OrdinalIgnoreCase);

        var dlvMinByVin = (await db.StoDlvMinutes.AsNoTracking()
            .Where(m => (m.FDlvMnStatus == StoDlvMinutesConst.Status.Pending && m.TDlvMnStatus == StoDlvMinutesConst.Status.Pending)
                     || (m.FDlvMnStatus == StoDlvMinutesConst.Status.Approved && m.TDlvMnStatus == StoDlvMinutesConst.Status.Pending))
            .ToListAsync())
            .GroupBy(m => m.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DlvStartDate).First(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_Statistic_DMS40CarDeliveryOrderDto>();
        var idx = 1;
        foreach (var c in cars)
        {
            if (carsWithLxx.Contains(c.CarId)) continue;
            if (!vins.TryGetValue(c.VIN!, out var v)) continue;
            if (v.StoreDate == null || v.CQStartDate == null) continue;
            if (v.TaxPaymentDate == null && !string.Equals(v.TypeCB, "Y", StringComparison.OrdinalIgnoreCase)) continue;

            pmtMap.TryGetValue(c.CarId, out var paid);
            grtMap.TryGetValue(c.CarId, out var grtVal);
            var dutyAmountAf = c.DutyCompletePercent >= 100m && paid + grtVal == 0m ? c.UnitPriceActual : paid + grtVal;
            var dutyPctAf = c.UnitPriceActual > 0 ? Math.Min(100m, Math.Round(dutyAmountAf * 100m / c.UnitPriceActual, 2)) : c.DutyCompletePercent;
            if (dutyPctAf < 100m && c.DutyCompletePercent < 100m) continue;

            openRearrangeByVin.TryGetValue(c.VIN!, out var ssr);
            var hasOpenTransfer = ssr != null || openRetrieveByCar.Contains(c.CarId) || openRearCbByVin.Contains(c.VIN!) || openCbReqByVin.Contains(c.VIN!);
            if (!hasOpenTransfer) continue;

            dlvMinByVin.TryGetValue(c.VIN!, out var sdm);
            var pmtPct = c.UnitPriceActual > 0 ? Math.Min(100m, Math.Round(paid * 100m / c.UnitPriceActual, 2)) : 0m;

            rows.Add(new Rpt_Statistic_DMS40CarDeliveryOrderDto
            {
                Index = idx++,
                CarId = c.CarId,
                SOCode = c.SOCode,
                SpecCode = c.SpecCode,
                ModelCode = c.ModelCode,
                ColorCode = c.ColorCode,
                DealerCode = c.DealerCode,
                UnitPriceInit = c.UnitPriceInit,
                UnitPriceActual = c.UnitPriceActual,
                PaymentStatus = c.PaymentStatus,
                DeliveryStatus = c.DeliveryStatus,
                FlagActive = c.FlagActive,
                VIN = c.VIN,
                DlrCtrNo = c.DlrCtrNo,
                FlagisHTC = c.FlagisHTC,
                cv_VIN = v.VIN,
                mcm_ModelName = v.ModelCode ?? c.ModelCode,
                mcs_SpecDescription = c.SpecDescription,
                mcc_ColorName = c.ColorCode,
                CQStartDate = v.CQStartDate,
                TaxPaymentDate = v.TaxPaymentDate,
                DutyCompletedAmount_AF = dutyAmountAf,
                PMPDAmountTotal = paid,
                CarDueDate = c.DepositDutyEndDate,
                ssr_StorageRearrangeNo = ssr?.StorageRearrangeNo,
                ssr_CreatedDate = ssr?.Header?.CreatedDate,
                sdm_DlvStartDate = sdm?.DlvStartDate,
                PMT_PERCENT = (double)pmtPct,
                DUTYCOMPLETEPERCENT_AF = (double)dutyPctAf
            });
        }
        return rows;
    }

    public async Task<PagedResult<Rpt_Statistic_DMS40CarDeliveryOrderDto>> SearchAsync(RptStatisticDMS40CarDeliveryOrderSearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticDMS40CarDeliveryOrderSearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("STT", x => x.Index),
            ("Mã xe", x => x.CarId),
            ("VIN", x => x.VIN),
            ("Đại lý", x => x.DealerCode),
            ("Model", x => x.ModelCode),
            ("Spec", x => x.SpecCode),
            ("Giá thực tế", x => x.UnitPriceActual),
            ("Đã TT", x => x.PMPDAmountTotal),
            ("% Nghĩa vụ AF", x => x.DUTYCOMPLETEPERCENT_AF),
            ("Số ĐC kho", x => x.ssr_StorageRearrangeNo),
            ("Ngày tạo ĐC", x => x.ssr_CreatedDate),
            ("Ngày xuất BBGN", x => x.sdm_DlvStartDate));
}

// ═══════════════════════════════════════════════════════════════════════════
// 67. RptStatisticGrpDealer01 — Bán hàng và tồn kho ĐL nội bộ (RIGHT JOIN 6 ĐL)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticGrpDealer01Service
{
    Task<PagedResult<RptStatistic_GrpDealer01Dto>> SearchAsync(RptStatisticGrpDealer01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticGrpDealer01SearchFilter filter);
}

public class RptStatisticGrpDealer01Service(AppDbContext db) : IRptStatisticGrpDealer01Service
{
    private static readonly HashSet<string> ValidGroupCols = new(StringComparer.OrdinalIgnoreCase)
    {
        "MDDEALERCODE", "MDDEALERNAME", "DEALERCODE",
        "CCMODELCODE", "CCSPECCODE", "CCCOLORCODE",
        "CVMODELCODE", "CVSPECCODE", "CVCOLORCODE"
    };

    private async Task<List<RptStatistic_GrpDealer01Dto>> QueryAllAsync(RptStatisticGrpDealer01SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_GrpDealer01_HQ);
        var groupCols = TurboBWave5ReportHelper.SplitCsvCodes(f.GroupByList);
        foreach (var col in groupCols)
        {
            if (!ValidGroupCols.Contains(col))
                throw new CarDomainException(TurboBWave5Errors.RptStatistic_GrpDealer01_InvalidGroupByList, $"Trường nhóm '{col}' không hợp lệ trong GroupByList.", 400);
        }
        if (groupCols.Count == 0) groupCols = ["MDDEALERCODE", "CCMODELCODE"];

        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var yearStart = new DateTime(today.Year, 1, 1);
        var zoneFilter = f.ZoneCode?.Trim();

        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, requireOutCdo: true);
        var grpDealers = TurboBWave5ReportHelper.GrpDealerCodes;

        var rawItems = new List<RptStatistic_GrpDealer01Dto>();
        foreach (var s in snaps)
        {
            var dCode = s.Deal?.DealerCode ?? s.Car.DealerCode;
            if (!grpDealers.TryGetValue(dCode, out var mdName)) continue;

            var zone = string.IsNullOrEmpty(s.ZoneCode) ? TurboBWave5ReportHelper.AreaFromDealerPrefix(dCode) : s.ZoneCode;
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(zone, zoneFilter, StringComparison.OrdinalIgnoreCase)) continue;

            int ttDate = 0, ttMonth = 0, ttYear = 0, ttStock = 0;
            if (s.MyStatus == "SELLCUSTOMER")
            {
                var dt = (s.DealDetail?.DeliveryDate ?? s.Deal?.DealDate)?.Date;
                if (dt == today) ttDate = 1;
                if (dt.HasValue && dt.Value >= monthStart && dt.Value <= today) ttMonth = 1;
                if (dt.HasValue && dt.Value >= yearStart && dt.Value <= today) ttYear = 1;
            }
            else if (s.MyStatus == "INSTOCK"
                && s.CdoDetail?.ConfirmStatus == CarDeliveryOrderConst.Status.Finished
                && s.CdoDetail.DeliveryEndDate.HasValue)
            {
                ttStock = 1;
            }

            if (ttDate + ttMonth + ttYear + ttStock == 0) continue;

            rawItems.Add(new RptStatistic_GrpDealer01Dto
            {
                MDDEALERCODE = dCode,
                MDDEALERNAME = mdName,
                DEALERCODE = dCode,
                CCMODELCODE = s.Car.ModelCode,
                CCSPECCODE = s.Car.SpecCode,
                CCCOLORCODE = s.Car.ColorCode,
                CVMODELCODE = s.Vin?.ModelCode ?? s.Car.ModelCode,
                CVSPECCODE = s.Vin?.SpecCode ?? s.Car.SpecCode,
                CVCOLORCODE = s.Vin?.ColorCode ?? s.Car.ColorCode,
                ZONECODE = zone,
                ZONENAME = zone,
                TT_DATE = ttDate,
                TT_MONTH = ttMonth,
                TT_YEAR = ttYear,
                TT_STOCK = ttStock
            });
        }

        // RIGHT JOIN đảm bảo 6 ĐL nội bộ luôn hiện diện dù 0 xe
        var presentDealers = rawItems.Select(x => x.MDDEALERCODE).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in grpDealers)
        {
            var zone = TurboBWave5ReportHelper.AreaFromDealerPrefix(kv.Key);
            if (!string.IsNullOrEmpty(zoneFilter) && !string.Equals(zone, zoneFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (presentDealers.Contains(kv.Key)) continue;
            rawItems.Add(new RptStatistic_GrpDealer01Dto
            {
                MDDEALERCODE = kv.Key,
                MDDEALERNAME = kv.Value,
                DEALERCODE = kv.Key,
                ZONECODE = zone,
                ZONENAME = zone
            });
        }

        bool has(string name) => groupCols.Any(c => c.Equals(name, StringComparison.OrdinalIgnoreCase));
        var grouped = rawItems
            .GroupBy(x => (
                MdDealerCode: has("MDDEALERCODE") || has("DEALERCODE") ? x.MDDEALERCODE : "",
                MdDealerName: has("MDDEALERNAME") ? (x.MDDEALERNAME ?? "") : "",
                CcModel: has("CCMODELCODE") ? x.CCMODELCODE : null,
                CcSpec: has("CCSPECCODE") ? x.CCSPECCODE : null,
                CcColor: has("CCCOLORCODE") ? x.CCCOLORCODE : null,
                CvModel: has("CVMODELCODE") ? x.CVMODELCODE : null,
                CvSpec: has("CVSPECCODE") ? x.CVSPECCODE : null,
                CvColor: has("CVCOLORCODE") ? x.CVCOLORCODE : null,
                Zone: has("ZONECODE") ? x.ZONECODE : ""
            ))
            .Select(g => new RptStatistic_GrpDealer01Dto
            {
                MDDEALERCODE = g.Key.MdDealerCode,
                MDDEALERNAME = has("MDDEALERNAME") ? g.First().MDDEALERNAME : "",
                DEALERCODE = has("DEALERCODE") || has("MDDEALERCODE") ? g.First().DEALERCODE : "",
                CCMODELCODE = g.Key.CcModel,
                CCSPECCODE = g.Key.CcSpec,
                CCCOLORCODE = g.Key.CcColor,
                CVMODELCODE = g.Key.CvModel,
                CVSPECCODE = g.Key.CvSpec,
                CVCOLORCODE = g.Key.CvColor,
                ZONECODE = g.Key.Zone,
                ZONENAME = has("ZONECODE") ? g.First().ZONENAME : "",
                TT_DATE = g.Sum(i => i.TT_DATE),
                TT_MONTH = g.Sum(i => i.TT_MONTH),
                TT_YEAR = g.Sum(i => i.TT_YEAR),
                TT_STOCK = g.Sum(i => i.TT_STOCK)
            })
            .OrderBy(r => r.MDDEALERCODE)
            .ThenBy(r => r.CCMODELCODE)
            .ToList();

        return grouped;
    }

    public async Task<PagedResult<RptStatistic_GrpDealer01Dto>> SearchAsync(RptStatisticGrpDealer01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticGrpDealer01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã ĐL", x => x.MDDEALERCODE),
            ("Tên ĐL", x => x.MDDEALERNAME),
            ("Vùng", x => x.ZONECODE),
            ("Model", x => x.CCMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Bán trong ngày", x => x.TT_DATE),
            ("Bán trong tháng", x => x.TT_MONTH),
            ("Bán trong năm", x => x.TT_YEAR),
            ("Tồn kho ĐL", x => x.TT_STOCK));
}

// ═══════════════════════════════════════════════════════════════════════════
// 68. RptStatisticGrpDealer02 — Thống kê nhóm ĐL - Doanh số
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticGrpDealer02Service
{
    Task<PagedResult<RptStatistic_GrpDealer02Dto>> SearchAsync(RptStatisticGrpDealer02SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticGrpDealer02SearchFilter filter);
}

public class RptStatisticGrpDealer02Service(AppDbContext db) : IRptStatisticGrpDealer02Service
{
    private async Task<List<RptStatistic_GrpDealer02Dto>> QueryAllAsync(RptStatisticGrpDealer02SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave5Errors.RptStatistic_GrpDealer02, "doanh số nhóm ĐL");
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_GrpDealer02);

        var dFrom = f.DateFrom?.Date;
        var dTo = f.DateTo?.Date.AddDays(1).AddTicks(-1);
        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, requireOutCdo: true);
        var grpDealers = TurboBWave5ReportHelper.GrpDealerCodes;

        var rows = new List<RptStatistic_GrpDealer02Dto>();
        foreach (var s in snaps)
        {
            if (s.MyStatus != "SELLCUSTOMER" || s.Deal == null || s.DealDetail == null) continue;
            if (!string.IsNullOrWhiteSpace(s.Deal.DealerCodeBuyer)) continue;
            if (s.CdoDetail?.ConfirmStatus != CarDeliveryOrderConst.Status.Finished || !s.CdoDetail.DeliveryEndDate.HasValue) continue;
            var dCode = s.Deal.DealerCode;
            if (!grpDealers.TryGetValue(dCode, out var mdName)) continue;

            var dt = s.DealDetail.DeliveryDate ?? s.Deal.DealDate;
            if (dFrom.HasValue && dt < dFrom.Value) continue;
            if (dTo.HasValue && dt > dTo.Value) continue;

            rows.Add(new RptStatistic_GrpDealer02Dto
            {
                MDDEALERCODE = dCode,
                MDDEALERNAME = mdName,
                CARID = s.Car.CarId,
                CCSPECCODE = s.Car.SpecCode,
                CCMODELCODE = s.Car.ModelCode,
                CCCOLORCODE = s.Car.ColorCode,
                UNITPRICEACTUAL = s.Car.UnitPriceActual,
                VIN = s.Car.VIN,
                CVSPECCODE = s.Vin?.SpecCode ?? s.Car.SpecCode,
                CVMODELCODE = s.Vin?.ModelCode ?? s.Car.ModelCode,
                CVCOLORCODE = s.Vin?.ColorCode ?? s.Car.ColorCode,
                CVSPECDESCRIPTION = s.Car.SpecDescription,
                CVMODELNAME = s.DealDetail.ModelName ?? s.Car.ModelCode,
                SOCODE = s.Car.SOCode,
                DELIVERYORDERNO = s.CdoDetail?.DeliveryOrderNo,
                DELIVERYOUTDATE = s.CdoDetail?.DeliveryOutDate,
                DELIVERYENDDATE = s.CdoDetail?.DeliveryEndDate,
                DLSDDDEALNO = s.Deal.DealNo,
                DLSDDDELIVERYDATE = s.DealDetail.DeliveryDate,
                DLSDDDELIVERYSTATUS = s.DealDetail.DeliveryStatus,
                TT_CARID = 1
            });
        }
        var present = rows.Select(x => x.MDDEALERCODE).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in grpDealers)
        {
            if (present.Contains(kv.Key)) continue;
            rows.Add(new RptStatistic_GrpDealer02Dto
            {
                MDDEALERCODE = kv.Key,
                MDDEALERNAME = kv.Value,
                TT_CARID = 0
            });
        }
        return rows.OrderByDescending(r => r.DLSDDDELIVERYDATE).ThenBy(r => r.MDDEALERCODE).ToList();
    }

    public async Task<PagedResult<RptStatistic_GrpDealer02Dto>> SearchAsync(RptStatisticGrpDealer02SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticGrpDealer02SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã ĐL", x => x.MDDEALERCODE),
            ("Tên ĐL", x => x.MDDEALERNAME),
            ("Mã xe", x => x.CARID),
            ("VIN", x => x.VIN),
            ("Model", x => x.CCMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Giá thực tế", x => x.UNITPRICEACTUAL),
            ("Số Deal", x => x.DLSDDDEALNO),
            ("Ngày giao KH", x => x.DLSDDDELIVERYDATE),
            ("Trạng thái", x => x.DLSDDDELIVERYSTATUS));
}

// ═══════════════════════════════════════════════════════════════════════════
// 69. RptStatisticGrpDealer03 — Tồn kho chi tiết ĐL nội bộ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticGrpDealer03Service
{
    Task<PagedResult<RptStatistic_GrpDealer03Dto>> SearchAsync(RptStatisticGrpDealer03SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticGrpDealer03SearchFilter filter);
}

public class RptStatisticGrpDealer03Service(AppDbContext db) : IRptStatisticGrpDealer03Service
{
    private async Task<List<RptStatistic_GrpDealer03Dto>> QueryAllAsync(RptStatisticGrpDealer03SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_GrpDealer03);
        var dealerFilter = f.DealerCode?.Trim();

        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, requireOutCdo: true);
        var grpDealers = TurboBWave5ReportHelper.GrpDealerCodes;

        var rows = new List<RptStatistic_GrpDealer03Dto>();
        foreach (var s in snaps)
        {
            if (s.MyStatus != "INSTOCK") continue;
            if (s.CdoDetail?.ConfirmStatus != CarDeliveryOrderConst.Status.Finished || !s.CdoDetail.DeliveryEndDate.HasValue) continue;
            var dCode = s.Car.DealerCode;
            if (!grpDealers.TryGetValue(dCode, out var mdName)) continue;
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(dCode, dealerFilter, StringComparison.OrdinalIgnoreCase)) continue;

            rows.Add(new RptStatistic_GrpDealer03Dto
            {
                MDDEALERCODE = dCode,
                MDDEALERNAME = mdName,
                CARID = s.Car.CarId,
                CCSPECCODE = s.Car.SpecCode,
                CCMODELCODE = s.Car.ModelCode,
                CCCOLORCODE = s.Car.ColorCode,
                UNITPRICEACTUAL = s.Car.UnitPriceActual,
                VIN = s.Car.VIN,
                CVSPECCODE = s.Vin?.SpecCode ?? s.Car.SpecCode,
                CVMODELCODE = s.Vin?.ModelCode ?? s.Car.ModelCode,
                CVCOLORCODE = s.Vin?.ColorCode ?? s.Car.ColorCode,
                CVSPECDESCRIPTION = s.Car.SpecDescription,
                CVMODELNAME = s.Car.ModelCode,
                SOCODE = s.Car.SOCode,
                DELIVERYORDERNO = s.CdoDetail?.DeliveryOrderNo,
                DELIVERYOUTDATE = s.CdoDetail?.DeliveryOutDate,
                DELIVERYENDDATE = s.CdoDetail?.DeliveryEndDate,
                TT_CARID = 1
            });
        }
        var present = rows.Select(x => x.MDDEALERCODE).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var kv in grpDealers)
        {
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(kv.Key, dealerFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (present.Contains(kv.Key)) continue;
            rows.Add(new RptStatistic_GrpDealer03Dto
            {
                MDDEALERCODE = kv.Key,
                MDDEALERNAME = kv.Value,
                TT_CARID = 0
            });
        }
        return rows.OrderBy(r => r.MDDEALERCODE).ThenBy(r => r.CARID).ToList();
    }

    public async Task<PagedResult<RptStatistic_GrpDealer03Dto>> SearchAsync(RptStatisticGrpDealer03SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticGrpDealer03SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã ĐL", x => x.MDDEALERCODE),
            ("Tên ĐL", x => x.MDDEALERNAME),
            ("Mã xe", x => x.CARID),
            ("VIN", x => x.VIN),
            ("Model", x => x.CCMODELCODE),
            ("Spec", x => x.CCSPECCODE),
            ("Giá thực tế", x => x.UNITPRICEACTUAL),
            ("Số LXX", x => x.DELIVERYORDERNO),
            ("Ngày xuất kho", x => x.DELIVERYOUTDATE),
            ("Ngày nhận ĐL", x => x.DELIVERYENDDATE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 70. RptStatisticGrpDealerInStock02 — Thống kê tồn kho nhóm ĐL (02)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticGrpDealerInStock02Service
{
    Task<PagedResult<RptStatistic_GrpDealerInStock02Dto>> SearchAsync(RptStatisticGrpDealerInStock02SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticGrpDealerInStock02SearchFilter filter);
}

public class RptStatisticGrpDealerInStock02Service(AppDbContext db) : IRptStatisticGrpDealerInStock02Service
{
    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "ALL", "BOChuaXuatKho", "INSTOCK", "ONWAY", "BUYDEALER"
    };

    private async Task<List<RptStatistic_GrpDealerInStock02Dto>> QueryAllAsync(RptStatisticGrpDealerInStock02SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_GrpDealerInStock02_HQ);
        var stFilter = f.StatusChung?.Trim() ?? "";
        if (!string.IsNullOrEmpty(stFilter) && !ValidStatuses.Contains(stFilter))
            throw new CarDomainException(TurboBWave5Errors.RptStatistic_GrpDealerInStock02_InvalidInput, $"Trạng thái tồn kho '{f.StatusChung}' không hợp lệ.", 400);

        var dealerFilter = f.DealerCode?.Trim();
        var snaps = await TurboBWave5DealerStockCore.LoadSnapshotsAsync(db, requireOutCdo: false);
        var today = DateTime.Today;
        var rows = new List<RptStatistic_GrpDealerInStock02Dto>();

        foreach (var s in snaps)
        {
            if (s.MyStatus == "SELLCUSTOMER" || s.MyStatus == "SELLDEALER") continue;
            var c = s.Car;
            if (!string.IsNullOrEmpty(dealerFilter) && !string.Equals(c.DealerCode, dealerFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(stFilter) && !string.Equals(stFilter, "ALL", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(s.MyStatus, stFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            var refDate = s.Vin?.CQStartDate ?? s.Vin?.CQExpectedDate ?? new DateTime(2100, 1, 1);
            var dutyDays = c.DepositDutyEndDate.HasValue ? (int)(today - c.DepositDutyEndDate.Value.Date).TotalDays : 0;
            var (pctRange, _, dlvRange) = TurboBWave5ReportHelper.ClassifyDutyBuckets(s.DutyPercent, dutyDays, refDate, today);
            int? dlvEndDays = s.CdoDetail?.DeliveryEndDate.HasValue == true
                ? (int)(today - s.CdoDetail.DeliveryEndDate.Value.Date).TotalDays
                : null;
            var daysRange = s.MyStatus == "BOChuaXuatKho" ? null : TurboBWave5ReportHelper.ClassifyDeliveryEndDays(dlvEndDays);

            rows.Add(new RptStatistic_GrpDealerInStock02Dto
            {
                CCDealerCode = c.DealerCode,
                CCDealerName = s.DealerName,
                CarId = c.CarId,
                OSODApprovedDate = s.So?.ApprDTime ?? c.ApprovedDate,
                OSODApprovedMonth = (s.So?.ApprDTime ?? c.ApprovedDate)?.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                ModelCode = c.ModelCode,
                SpecCode = c.SpecCode,
                SpecDescription = c.SpecDescription,
                ModelName = c.ModelCode,
                CVColorExtCode = s.Vin?.ColorCode ?? c.ColorCode,
                CVColorExtNameVN = c.ColorCode,
                UnitPriceActual = c.UnitPriceActual,
                CDODDeliveryOutDate = s.CdoDetail?.DeliveryOutDate,
                CDODDeliveryEndDate = s.CdoDetail?.DeliveryEndDate,
                STATUSCHUNG = s.MyStatus,
                CVProdtMonth = s.Vin?.ProductionMonth,
                CVProdtYear = s.Vin?.ProductionYearActual,
                DutyCompletedPercent_Range = pctRange,
                OSOSOCode = c.SOCode,
                MCSSpecDescription = c.SpecDescription,
                DutyDaysDeliveryEndDate_Range = daysRange,
                DELIVERYRANGETYPE = dlvRange,
                PMGDGuaranteeValue = s.GuaranteeAmount,
                PMPDAMOUNTTOTAL_DEPOSIT = s.PaidAmount,
                TOTAL = 1m,
                AreaCodeDealer = s.ZoneCode,
                AreaNameDealer = s.ZoneName,
                HTCStaffInCharge = s.HTCStaffInCharge,
                CVCODate = s.Vin?.CODate,
                COYear = s.Vin?.CODate?.Year.ToString(CultureInfo.InvariantCulture),
                dosor_OrderMonth = s.So?.OrderMonth ?? c.OrderMonth,
                CCFlagMapVIN = c.FlagMapVIN
            });
        }
        return rows.OrderBy(r => r.CCDealerCode).ThenBy(r => r.CarId).ToList();
    }

    public async Task<PagedResult<RptStatistic_GrpDealerInStock02Dto>> SearchAsync(RptStatisticGrpDealerInStock02SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticGrpDealerInStock02SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã ĐL", x => x.CCDealerCode),
            ("Tên ĐL", x => x.CCDealerName),
            ("Mã xe", x => x.CarId),
            ("Trạng thái chung", x => x.STATUSCHUNG),
            ("Model", x => x.ModelCode),
            ("Spec", x => x.SpecCode),
            ("Giá thực tế", x => x.UnitPriceActual),
            ("Đã TT cọc", x => x.PMPDAMOUNTTOTAL_DEPOSIT),
            ("Giá trị BL", x => x.PMGDGuaranteeValue),
            ("Ngày xuất kho", x => x.CDODDeliveryOutDate),
            ("Ngày nhận ĐL", x => x.CDODDeliveryEndDate));
}

// ═══════════════════════════════════════════════════════════════════════════
// Shared Core: BackOrder (#71 & #72)
// ═══════════════════════════════════════════════════════════════════════════

internal static class TurboBWave5BackOrderCore
{
    public static async Task<List<RptStatistic_HTCBackOrderDetailDto>> QueryBackOrderDetailsAsync(
        AppDbContext db, string? dealerCode, string? specCode)
    {
        var today = DateTime.Today;
        var tEnd = today.AddDays(1).AddTicks(-1);

        var cdodOutCarIds = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished)
                && d.DeliveryOutDate != null && d.DeliveryOutDate <= tEnd)
            .Select(d => d.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var q = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                && c.FlagEarlyCancel == CarVinConst.Flag.Inactive
                && c.CarCancelDate == null);

        if (!string.IsNullOrWhiteSpace(dealerCode))
        {
            var dc = dealerCode.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(specCode))
        {
            var sc = specCode.Trim();
            q = q.Where(c => c.SpecCode == sc);
        }

        var cars = (await q.OrderBy(c => c.DealerCode).ThenBy(c => c.SpecCode).ThenBy(c => c.CarId).AsNoTracking().ToListAsync())
            .Where(c => !cdodOutCarIds.Contains(c.CarId))
            .ToList();
        var vins = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN, StringComparer.OrdinalIgnoreCase);
        var soMap = (await db.OrdSalesOrderRoots.AsNoTracking().ToListAsync())
            .GroupBy(o => o.SORCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var dealerNames = await TurboBWave5ReportHelper.BuildDealerNameMapAsync(db);

        var pmtMap = (await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => d.Payment != null
                && (d.Payment.PaymentStatus == CarCarConst.Stage.Approved || d.Payment.PaymentStatus == CarCarConst.Stage.Finished)
                && string.IsNullOrWhiteSpace(d.GuaranteeNo))
            .Select(d => new { d.CarId, d.Amount })
            .ToListAsync())
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount), StringComparer.OrdinalIgnoreCase);

        var grtMap = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && (d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Rejected)
            .Select(d => new { d.CarId, d.GuaranteeValue, d.GuaranteeNo, BankGrtNo = d.Guarantee.BankGuaranteeNo, BankCode = d.Guarantee.BankCode })
            .ToListAsync())
            .GroupBy(x => x.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => (Total: g.Sum(x => x.GuaranteeValue), First: g.First()),
                StringComparer.OrdinalIgnoreCase);

        var refMax = new DateTime(2100, 1, 1);
        var list = new List<RptStatistic_HTCBackOrderDetailDto>(cars.Count);
        foreach (var c in cars)
        {
            vins.TryGetValue(c.VIN ?? "", out var v);
            OrdSalesOrderRoot? so = null;
            if (!string.IsNullOrWhiteSpace(c.SOCode)) soMap.TryGetValue(c.SOCode, out so);

            pmtMap.TryGetValue(c.CarId, out var paid);
            grtMap.TryGetValue(c.CarId, out var grt);

            var pct = c.UnitPriceActual > 0
                ? Math.Min(100m, Math.Round((paid + grt.Total) * 100m / c.UnitPriceActual, 2))
                : c.DutyCompletePercent;
            var refDate = v?.CQStartDate ?? v?.CQExpectedDate ?? refMax;
            var dutyDays = c.DepositDutyEndDate.HasValue ? (int)(today - c.DepositDutyEndDate.Value.Date).TotalDays : 0;
            var (pctRange, daysRange, dlvRange) = TurboBWave5ReportHelper.ClassifyDutyBuckets(pct, dutyDays, refDate, today);

            list.Add(new RptStatistic_HTCBackOrderDetailDto
            {
                CarId = c.CarId,
                SOCode = c.SOCode,
                CCDealerCode = c.DealerCode,
                CCDealerName = dealerNames.TryGetValue(c.DealerCode, out var dn) ? dn : c.DealerCode,
                ModelCode = c.ModelCode,
                MCSSpecCode = c.SpecCode,
                MCSSpecDescription = c.SpecDescription ?? c.SpecCode,
                ColorCode = c.ColorCode,
                VIN = c.VIN,
                UnitPriceActual = c.UnitPriceActual,
                PMPDAmountTotal = paid,
                PMGDGuaranteeValue = grt.Total,
                PMGDGuaranteeNo = grt.First?.GuaranteeNo,
                PMGBankGuaranteeNo = grt.First?.BankGrtNo,
                PMGBankCode = grt.First?.BankCode,
                OSODApprovedDate = so?.ApprDTime ?? c.ApprovedDate,
                DepositDutyEndDate = c.DepositDutyEndDate,
                CVCQStartDate = v?.CQStartDate,
                CVCQExpectedDate = v?.CQExpectedDate,
                RefDate = refDate,
                DeliveryRangeType = dlvRange,
                DutyDays = dutyDays,
                DutyCompletedPercent = pct,
                DutyCompletedPercent_Range = pctRange,
                DutyDays_Range = daysRange,
                TOTAL = 1m
            });
        }
        return list;
    }

    public static (
        int P000, int P099, int P100, int P099X, int P100X,
        int P100_00_15, int P100_16_30, int P100_31_45, int P100_46_60, int P100_61_zz,
        int P099_00_15, int P099_16_30, int P099_31_45, int P099_46_60, int P099_61_zz)
        AggregateMatrix(IEnumerable<RptStatistic_HTCBackOrderDetailDto> rows)
    {
        int p000 = 0, p099 = 0, p100 = 0, p099x = 0, p100x = 0;
        int a1 = 0, a2 = 0, a3 = 0, a4 = 0, a5 = 0;
        int b1 = 0, b2 = 0, b3 = 0, b4 = 0, b5 = 0;
        foreach (var r in rows)
        {
            p100x++;
            if (r.DutyCompletedPercent < 100m)
            {
                p099x++;
                switch (r.DutyDays_Range)
                {
                    case "  < 0":
                    case " 00-15": b1++; break;
                    case "16-30": b2++; break;
                    case "31-45": b3++; break;
                    case "46-60": b4++; break;
                    default: b5++; break;
                }
            }
            if (r.DutyCompletedPercent <= 0m) p000++;
            else if (r.DutyCompletedPercent < 100m) p099++;
            else
            {
                p100++;
                switch (r.DutyDays_Range)
                {
                    case "  < 0":
                    case " 00-15": a1++; break;
                    case "16-30": a2++; break;
                    case "31-45": a3++; break;
                    case "46-60": a4++; break;
                    default: a5++; break;
                }
            }
        }
        return (p000, p099, p100, p099x, p100x, a1, a2, a3, a4, a5, b1, b2, b3, b4, b5);
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 71. RptStatisticHTCBackOrderDealer01 — Đơn hàng tồn đọng theo Đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCBackOrderDealer01Service
{
    Task<PagedResult<RptStatistic_HTCBackOrder_Dealer_01Dto>> SearchAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter);
    Task<PagedResult<RptStatistic_HTCBackOrderDetailDto>> SearchDetailAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter);
}

public class RptStatisticHTCBackOrderDealer01Service(AppDbContext db) : IRptStatisticHTCBackOrderDealer01Service
{
    private async Task<List<RptStatistic_HTCBackOrderDetailDto>> QueryDetailAllAsync(RptStatisticHTCBackOrderDealer01SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_HTCBackOrder_Dealer_01_Get);
        return await TurboBWave5BackOrderCore.QueryBackOrderDetailsAsync(db, f.DealerCode, null);
    }

    private async Task<List<RptStatistic_HTCBackOrder_Dealer_01Dto>> QueryMasterAllAsync(RptStatisticHTCBackOrderDealer01SearchFilter f)
    {
        var details = await QueryDetailAllAsync(f);
        return details
            .GroupBy(x => x.CCDealerCode ?? "")
            .Select(g =>
            {
                var m = TurboBWave5BackOrderCore.AggregateMatrix(g);
                return new RptStatistic_HTCBackOrder_Dealer_01Dto
                {
                    CCDealerCode = g.Key,
                    CCDealerName = g.First().CCDealerName,
                    DutyCompletedPercent_000 = m.P000,
                    DutyCompletedPercent_099 = m.P099,
                    DutyCompletedPercent_100 = m.P100,
                    DutyCompletedPercent_099X = m.P099X,
                    DutyCompletedPercent_100X = m.P100X,
                    DutyCompletedPercent_100_00_15 = m.P100_00_15,
                    DutyCompletedPercent_100_16_30 = m.P100_16_30,
                    DutyCompletedPercent_100_31_45 = m.P100_31_45,
                    DutyCompletedPercent_100_46_60 = m.P100_46_60,
                    DutyCompletedPercent_100_61_zz = m.P100_61_zz,
                    DutyCompletedPercent_099_00_15 = m.P099_00_15,
                    DutyCompletedPercent_099_16_30 = m.P099_16_30,
                    DutyCompletedPercent_099_31_45 = m.P099_31_45,
                    DutyCompletedPercent_099_46_60 = m.P099_46_60,
                    DutyCompletedPercent_099_61_zz = m.P099_61_zz
                };
            })
            .OrderBy(r => r.CCDealerCode)
            .ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCBackOrder_Dealer_01Dto>> SearchAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryMasterAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_HTCBackOrderDetailDto>> SearchDetailAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryDetailAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryMasterAllAsync(filter),
            ("Mã ĐL", x => x.CCDealerCode),
            ("Tên ĐL", x => x.CCDealerName),
            ("0%", x => x.DutyCompletedPercent_000),
            ("<100%", x => x.DutyCompletedPercent_099),
            ("100%", x => x.DutyCompletedPercent_100),
            ("100% 0-15d", x => x.DutyCompletedPercent_100_00_15),
            ("100% 16-30d", x => x.DutyCompletedPercent_100_16_30),
            ("100% 31-45d", x => x.DutyCompletedPercent_100_31_45),
            ("100% 46-60d", x => x.DutyCompletedPercent_100_46_60),
            ("100% >60d", x => x.DutyCompletedPercent_100_61_zz));

    public async Task<byte[]> ExportDetailCsvAsync(RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryDetailAllAsync(filter),
            ("Mã xe", x => x.CarId),
            ("VIN", x => x.VIN),
            ("Đại lý", x => x.CCDealerCode),
            ("Spec", x => x.MCSSpecCode),
            ("% Nghĩa vụ", x => x.DutyCompletedPercent),
            ("Số ngày", x => x.DutyDays),
            ("Nhóm %", x => x.DutyCompletedPercent_Range));
}

// ═══════════════════════════════════════════════════════════════════════════
// 72. RptStatisticHTCBackOrderSpecCode01 — Đơn hàng tồn đọng theo Spec
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCBackOrderSpecCode01Service
{
    Task<PagedResult<RptStatistic_HTCBackOrder_SpecCode_01Dto>> SearchAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter);
    Task<PagedResult<RptStatistic_HTCBackOrderDetailDto>> SearchDetailAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter);
}

public class RptStatisticHTCBackOrderSpecCode01Service(AppDbContext db) : IRptStatisticHTCBackOrderSpecCode01Service
{
    private async Task<List<RptStatistic_HTCBackOrderDetailDto>> QueryDetailAllAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_HTCBackOrder_SpecCode_01_Get);
        return await TurboBWave5BackOrderCore.QueryBackOrderDetailsAsync(db, null, f.SpecCode);
    }

    private async Task<List<RptStatistic_HTCBackOrder_SpecCode_01Dto>> QueryMasterAllAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter f)
    {
        var details = await QueryDetailAllAsync(f);
        return details
            .GroupBy(x => x.MCSSpecCode ?? "")
            .Select(g =>
            {
                var m = TurboBWave5BackOrderCore.AggregateMatrix(g);
                return new RptStatistic_HTCBackOrder_SpecCode_01Dto
                {
                    MCSSpecCode = g.Key,
                    MCSSpecDescription = g.First().MCSSpecDescription,
                    DutyCompletedPercent_000 = m.P000,
                    DutyCompletedPercent_099 = m.P099,
                    DutyCompletedPercent_100 = m.P100,
                    DutyCompletedPercent_099X = m.P099X,
                    DutyCompletedPercent_100X = m.P100X,
                    DutyCompletedPercent_100_00_15 = m.P100_00_15,
                    DutyCompletedPercent_100_16_30 = m.P100_16_30,
                    DutyCompletedPercent_100_31_45 = m.P100_31_45,
                    DutyCompletedPercent_100_46_60 = m.P100_46_60,
                    DutyCompletedPercent_100_61_zz = m.P100_61_zz,
                    DutyCompletedPercent_099_00_15 = m.P099_00_15,
                    DutyCompletedPercent_099_16_30 = m.P099_16_30,
                    DutyCompletedPercent_099_31_45 = m.P099_31_45,
                    DutyCompletedPercent_099_46_60 = m.P099_46_60,
                    DutyCompletedPercent_099_61_zz = m.P099_61_zz
                };
            })
            .OrderBy(r => r.MCSSpecCode)
            .ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCBackOrder_SpecCode_01Dto>> SearchAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryMasterAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_HTCBackOrderDetailDto>> SearchDetailAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryDetailAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryMasterAllAsync(filter),
            ("Mã Spec", x => x.MCSSpecCode),
            ("Mô tả Spec", x => x.MCSSpecDescription),
            ("0%", x => x.DutyCompletedPercent_000),
            ("<100%", x => x.DutyCompletedPercent_099),
            ("100%", x => x.DutyCompletedPercent_100),
            ("100% 0-15d", x => x.DutyCompletedPercent_100_00_15),
            ("100% 16-30d", x => x.DutyCompletedPercent_100_16_30),
            ("100% 31-45d", x => x.DutyCompletedPercent_100_31_45),
            ("100% 46-60d", x => x.DutyCompletedPercent_100_46_60),
            ("100% >60d", x => x.DutyCompletedPercent_100_61_zz));

    public async Task<byte[]> ExportDetailCsvAsync(RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryDetailAllAsync(filter),
            ("Mã xe", x => x.CarId),
            ("VIN", x => x.VIN),
            ("Đại lý", x => x.CCDealerCode),
            ("Spec", x => x.MCSSpecCode),
            ("% Nghĩa vụ", x => x.DutyCompletedPercent),
            ("Số ngày", x => x.DutyDays),
            ("Nhóm %", x => x.DutyCompletedPercent_Range));
}

// ═══════════════════════════════════════════════════════════════════════════
// 73. RptStatisticHTCCarDocReq — Thống kê Đề nghị giấy tờ xe HTC
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCCarDocReqService
{
    Task<PagedResult<RptStatistic_HTC_CarDocReqDto>> SearchAsync(RptStatisticHTCCarDocReqSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCCarDocReqSearchFilter filter);
}

public class RptStatisticHTCCarDocReqService(AppDbContext db) : IRptStatisticHTCCarDocReqService
{
    private async Task<List<RptStatistic_HTC_CarDocReqDto>> QueryAllAsync(RptStatisticHTCCarDocReqSearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateDateRange(f.CreatedDateFrom, f.CreatedDateTo, TurboBWave5Errors.RptStatistic_HTC_CarDocReq, "ngày tạo ĐNGT");
        TurboBWave5ReportHelper.ValidateDateRange(f.ApprovedDateFrom, f.ApprovedDateTo, TurboBWave5Errors.RptStatistic_HTC_CarDocReq, "ngày duyệt ĐNGT");
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_HTC_CarDocReq);

        var q = db.CarDocReqDetails.AsNoTracking()
            .Include(d => d.DocReqList)
            .Where(d => d.DocReqList != null
                && d.DocReqList.DRListStatus == "A"
                && d.DRDtlStatus == "A");

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.DealerCode == dc);
        }
        if (f.CreatedDateFrom.HasValue)
        {
            var df = f.CreatedDateFrom.Value.Date;
            q = q.Where(d => d.DocReqList!.CreatedDate >= df);
        }
        if (f.CreatedDateTo.HasValue)
        {
            var dt = f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.DocReqList!.CreatedDate <= dt);
        }
        if (f.ApprovedDateFrom.HasValue)
        {
            var df = f.ApprovedDateFrom.Value.Date;
            q = q.Where(d => (d.DocReqList!.ApprovedDate2 ?? d.DocReqList.ApprovedDate1) >= df);
        }
        if (f.ApprovedDateTo.HasValue)
        {
            var dt = f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => (d.DocReqList!.ApprovedDate2 ?? d.DocReqList.ApprovedDate1) <= dt);
        }

        var dtls = await q.OrderBy(d => d.DealerCode).ThenBy(d => d.DRListCode).AsNoTracking().ToListAsync();
        var cars = await db.CarCars.AsNoTracking().ToDictionaryAsync(c => c.CarId, StringComparer.OrdinalIgnoreCase);
        var vins = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN, StringComparer.OrdinalIgnoreCase);
        var grtMap = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Where(g => g.GuaranteeDetailStatus != CarCarConst.Stage.Cancel && g.GuaranteeDetailStatus != CarCarConst.Stage.Rejected)
            .ToListAsync())
            .GroupBy(g => g.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DateStart).First(), StringComparer.OrdinalIgnoreCase);
        var dealerNames = await TurboBWave5ReportHelper.BuildDealerNameMapAsync(db);
        var today = DateTime.Today;
        var refMax = new DateTime(2100, 1, 1);

        var rows = new List<RptStatistic_HTC_CarDocReqDto>(dtls.Count);
        foreach (var d in dtls)
        {
            cars.TryGetValue(d.CarId, out var c);
            vins.TryGetValue(d.VIN, out var v);
            grtMap.TryGetValue(d.CarId, out var grt);
            if (v != null && v.MortageEndDate.HasValue && grt?.DateStart != null) continue;

            var pct = d.DutyCompleted_Percent > 0 ? d.DutyCompleted_Percent : (c?.DutyCompletePercent ?? 0m);
            var appr2 = d.DocReqList!.ApprovedDate2 ?? d.ApprovedDate2;
            var dutyDays = appr2.HasValue ? (int)(today - appr2.Value.Date).TotalDays : 0;
            var refDate = v?.CQStartDate ?? v?.CQExpectedDate ?? refMax;
            var (pctRange, _, dlvRange) = TurboBWave5ReportHelper.ClassifyDutyBuckets(pct, dutyDays, refDate, today);
            var daysRange = TurboBWave5ReportHelper.ClassifyDocReqDays(dutyDays);

            var dto = new RptStatistic_HTC_CarDocReqDto
            {
                CCDealerCode = d.DealerCode,
                CCDealerName = dealerNames.TryGetValue(d.DealerCode, out var dn) ? dn : d.DealerCode,
                MCSSpecCode = c?.SpecCode,
                MCSSpecDescription = d.AC_SpecDescription ?? c?.SpecDescription,
                DRListCode = d.DRListCode,
                DeclarationNo = v?.DeclarationNo,
                PMGBankGuaranteeNo = d.BankGuaranteeNo,
                CCCarId = d.CarId,
                CVVIN = d.VIN,
                MortageEndDate = d.MortageEndDate ?? v?.MortageEndDate,
                DRDtlStatus = d.DRDtlStatus,
                DutyCompletedPercent = pct,
                DutyDays = dutyDays,
                OSODApprovedDate = c?.ApprovedDate,
                DepositDutyEndDate = c?.DepositDutyEndDate,
                DeliveryRangeType = dlvRange,
                DutyDays_Range = daysRange,
                RefDate = refDate,
                DutyCompletedPercent_Range = pctRange,
                Total = 1m,
                SoCode = d.SOCode ?? c?.SOCode,
                BankGuaranteeNo = d.BankGuaranteeNo,
                DutyCompletedPercent_000 = pct <= 0m ? 1 : 0,
                DutyCompletedPercent_099 = pct > 0m && pct < 100m ? 1 : 0,
                DutyCompletedPercent_100 = pct >= 100m ? 1 : 0,
                DutyCompletedPercent_099X = pct < 100m ? 1 : 0,
                DutyCompletedPercent_100X = 1,
                DutyCompletedPercent_100_00_15 = pct >= 100m && dutyDays <= 15 ? 1 : 0,
                DutyCompletedPercent_100_16_30 = pct >= 100m && dutyDays >= 16 && dutyDays <= 30 ? 1 : 0,
                DutyCompletedPercent_100_31_45 = pct >= 100m && dutyDays >= 31 && dutyDays <= 45 ? 1 : 0,
                DutyCompletedPercent_100_46_60 = pct >= 100m && dutyDays >= 46 && dutyDays <= 60 ? 1 : 0,
                DutyCompletedPercent_100_61_zz = pct >= 100m && dutyDays >= 61 ? 1 : 0,
                DutyCompletedPercent_099_00_15 = pct < 100m && dutyDays <= 15 ? 1 : 0,
                DutyCompletedPercent_099_16_30 = pct < 100m && dutyDays >= 16 && dutyDays <= 30 ? 1 : 0,
                DutyCompletedPercent_099_31_45 = pct < 100m && dutyDays >= 31 && dutyDays <= 45 ? 1 : 0,
                DutyCompletedPercent_099_46_60 = pct < 100m && dutyDays >= 46 && dutyDays <= 60 ? 1 : 0,
                DutyCompletedPercent_099_61_zz = pct < 100m && dutyDays >= 61 ? 1 : 0
            };
            rows.Add(dto);
        }
        return rows;
    }

    public async Task<PagedResult<RptStatistic_HTC_CarDocReqDto>> SearchAsync(RptStatisticHTCCarDocReqSearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCCarDocReqSearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryAllAsync(filter),
            ("Mã ĐNGT", x => x.DRListCode),
            ("Mã ĐL", x => x.CCDealerCode),
            ("Mã xe", x => x.CCCarId),
            ("VIN", x => x.CVVIN),
            ("Spec", x => x.MCSSpecCode),
            ("Số TKHQ", x => x.DeclarationNo),
            ("Số BL", x => x.BankGuaranteeNo),
            ("Ngày giải chấp", x => x.MortageEndDate),
            ("Trạng thái", x => x.DRDtlStatus),
            ("% Nghĩa vụ", x => x.DutyCompletedPercent),
            ("Số ngày", x => x.DutyDays));
}

// ═══════════════════════════════════════════════════════════════════════════
// 74. RptStatisticHTCStock01 — Tồn kho HTC theo tuổi tồn (Master + Detail)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptStatisticHTCStock01Service
{
    Task<PagedResult<RptStatistic_HTCStock01Dto>> SearchAsync(RptStatisticHTCStock01SearchFilter filter);
    Task<PagedResult<RptStatistic_HTCStock01DetailDto>> SearchDetailAsync(RptStatisticHTCStock01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptStatisticHTCStock01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptStatisticHTCStock01SearchFilter filter);
}

public class RptStatisticHTCStock01Service(AppDbContext db) : IRptStatisticHTCStock01Service
{
    private async Task<List<RptStatistic_HTCStock01DetailDto>> QueryDetailAllAsync(RptStatisticHTCStock01SearchFilter f)
    {
        TurboBWave5ReportHelper.ValidateFlagDataWh(f.FlagDataWH, TurboBWave5Errors.RptStatistic_HTCStock01_Get);
        if (f.TDate.HasValue && f.TDate.Value.Year < 1900)
            throw new CarDomainException(TurboBWave5Errors.RptStatistic_HTCStock01_InvalidInput, $"Ngày báo cáo '{f.TDate:yyyy-MM-dd}' không hợp lệ.", 400);

        var tDate = (f.TDate ?? DateTime.Today).Date;
        var tEnd = tDate.AddDays(1).AddTicks(-1);
        var modelFilter = f.ModelCode?.Trim();
        var specFilter = f.SpecCode?.Trim();

        var cars = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                && c.CarCancelDate == null
                && c.CreatedDate <= tEnd)
            .ToListAsync();

        var vins = await db.CarVins.AsNoTracking().ToListAsync();
        var vinByCode = vins.ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var cdoByCar = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => d.ConfirmStatus != CarDeliveryOrderConst.Status.Cancel && d.ConfirmStatus != CarDeliveryOrderConst.Status.Rejected)
            .ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First(), StringComparer.OrdinalIgnoreCase);

        var grtByCar = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && (d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Approved || d.Guarantee.GuaranteeStatus == CarCarConst.Stage.Finished)
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Cancel
                && d.GuaranteeDetailStatus != CarCarConst.Stage.Rejected)
            .AsNoTracking().ToListAsync())
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Guarantee!, StringComparer.OrdinalIgnoreCase);

        var dlvMinVins = (await db.StoDlvMinutes.AsNoTracking()
            .Where(m => m.TranspReqType == "CARTRANSPORT"
                && m.FDlvMnStatus == StoDlvMinutesConst.Status.Approved
                && (m.TDlvMnStatus == StoDlvMinutesConst.Status.Approved || m.TDlvMnStatus == StoDlvMinutesConst.Status.Pending))
            .Select(m => m.VIN)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var mappedActiveVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rows = new List<RptStatistic_HTCStock01DetailDto>();

        foreach (var c in cars)
        {
            if (c.FlagMapVIN == CarVinConst.Flag.Active && !string.IsNullOrWhiteSpace(c.VIN))
                mappedActiveVins.Add(c.VIN);
            else
                continue;

            if (dlvMinVins.Contains(c.VIN!)) continue;

            vinByCode.TryGetValue(c.VIN!, out var v);
            cdoByCar.TryGetValue(c.CarId, out var cdo);

            // Nếu đã xuất kho trước hoặc tại tDate -> không còn nằm trong tồn kho HTC
            if (c.DeliveryStatus == CarCarConst.Stage.Finished && (cdo == null || (cdo.DeliveryOutDate ?? cdo.DeliveryEndDate ?? DateTime.MinValue) <= tEnd))
                continue;
            if (cdo != null && cdo.DeliveryOutDate.HasValue && cdo.DeliveryOutDate.Value <= tEnd)
                continue;

            var mCode = v?.ModelCode ?? c.ModelCode;
            var sCode = v?.SpecCode ?? c.SpecCode;
            if (!string.IsNullOrEmpty(modelFilter) && !string.Equals(mCode, modelFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(specFilter) && !string.Equals(sCode, specFilter, StringComparison.OrdinalIgnoreCase)) continue;

            var isLxxNotXKho = cdo != null && (cdo.ConfirmStatus == CarDeliveryOrderConst.Status.Approved || cdo.ConfirmStatus == CarDeliveryOrderConst.Status.Pending);
            var myDays = v?.StoreDate.HasValue == true ? Math.Max(0, (int)(tDate - v.StoreDate.Value.Date).TotalDays) : 0;
            grtByCar.TryGetValue(c.CarId, out var grt);

            rows.Add(new RptStatistic_HTCStock01DetailDto
            {
                VIN = c.VIN!,
                CARID = c.CarId,
                DEALERCODE = c.DealerCode,
                CVMODELCODE = mCode,
                CVMODELNAME = mCode,
                CVSPECCODE = sCode,
                CVSPECDESCRIPTION = c.SpecDescription,
                ACTUALSPEC = v?.ActualSpec ?? sCode,
                AC_SPECDESCRIPTION = c.SpecDescription,
                CVCOLORCODE = v?.ColorCode ?? c.ColorCode,
                STORAGECODECURRENT = v?.StorageCodeCurrent,
                STOREDATE = v?.StoreDate,
                SOCODE = c.SOCode,
                DECLARATIONNO = v?.DeclarationNo,
                GUARANTEENO = grt?.GuaranteeNo,
                BANKCODE = grt?.BankCode,
                DELIVERYORDERNO = cdo?.DeliveryOrderNo,
                DELIVERYOUTDATE = cdo?.DeliveryOutDate,
                MYDAYS = myDays,
                TOTAL_ALL = 1,
                TOTAL_MAPVINNOTLXX = (!isLxxNotXKho && c.DeliveryStatus == CarCarConst.Stage.Pending && !string.IsNullOrWhiteSpace(c.VIN)) ? 1 : 0,
                TOTAL_LXXNOTXKHO = isLxxNotXKho ? 1 : 0,
                TOTAL_NOTMAPVIN = 0
            });
        }

        // NOTMAPVIN: Car_VIN chưa ghép Car_Car active (giữ v.StoreDate == null vào bucket 0_14)
        foreach (var v in vins)
        {
            if (mappedActiveVins.Contains(v.VIN)) continue;
            if (dlvMinVins.Contains(v.VIN)) continue;
            if (v.StoreDate.HasValue && v.StoreDate.Value > tEnd) continue;
            if (!string.IsNullOrEmpty(modelFilter) && !string.Equals(v.ModelCode, modelFilter, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrEmpty(specFilter) && !string.Equals(v.SpecCode, specFilter, StringComparison.OrdinalIgnoreCase)) continue;

            var myDays = v.StoreDate.HasValue ? Math.Max(0, (int)(tDate - v.StoreDate.Value.Date).TotalDays) : 0;
            rows.Add(new RptStatistic_HTCStock01DetailDto
            {
                VIN = v.VIN,
                CVMODELCODE = v.ModelCode,
                CVMODELNAME = v.ModelCode,
                CVSPECCODE = v.SpecCode,
                CVSPECDESCRIPTION = v.InvoiceSpecName ?? v.SpecCode,
                ACTUALSPEC = v.ActualSpec ?? v.SpecCode,
                AC_SPECDESCRIPTION = v.InvoiceSpecName ?? v.SpecCode,
                CVCOLORCODE = v.ColorCode,
                STORAGECODECURRENT = v.StorageCodeCurrent,
                STOREDATE = v.StoreDate,
                DECLARATIONNO = v.DeclarationNo,
                MYDAYS = myDays,
                TOTAL_ALL = 1,
                TOTAL_MAPVINNOTLXX = 0,
                TOTAL_LXXNOTXKHO = 0,
                TOTAL_NOTMAPVIN = 1
            });
        }

        return rows.OrderBy(r => r.CVMODELCODE).ThenBy(r => r.CVSPECCODE).ThenBy(r => r.VIN).ToList();
    }

    private async Task<List<RptStatistic_HTCStock01Dto>> QueryMasterAllAsync(RptStatisticHTCStock01SearchFilter f)
    {
        var details = await QueryDetailAllAsync(f);
        return details
            .GroupBy(x => (x.CVMODELCODE ?? "", x.CVSPECCODE ?? "", x.ACTUALSPEC ?? ""))
            .Select(g =>
            {
                var first = g.First();
                var dto = new RptStatistic_HTCStock01Dto
                {
                    CVMODELCODE = first.CVMODELCODE,
                    CVMODELNAME = first.CVMODELNAME,
                    CVSPECCODE = first.CVSPECCODE,
                    CVSPECDESCRIPTION = first.CVSPECDESCRIPTION,
                    ACTUALSPEC = first.ACTUALSPEC,
                    AC_SPECDESCRIPTION = first.AC_SPECDESCRIPTION,
                    TOTAL_ALL = g.Count(),
                    TOTAL_MAPVINNOTLXX = g.Sum(x => x.TOTAL_MAPVINNOTLXX),
                    TOTAL_LXXNOTXKHO = g.Sum(x => x.TOTAL_LXXNOTXKHO),
                    TOTAL_NOTMAPVIN = g.Sum(x => x.TOTAL_NOTMAPVIN)
                };

                foreach (var x in g)
                {
                    var d = x.MYDAYS ?? 0;
                    if (d <= 14)
                    {
                        dto.TOTAL_MAPVINNOTLXX_0_14 += x.TOTAL_MAPVINNOTLXX;
                        dto.TOTAL_LXXNOTXKHO_0_14 += x.TOTAL_LXXNOTXKHO;
                        dto.TOTAL_NOTMAPVIN_0_14 += x.TOTAL_NOTMAPVIN;
                    }
                    else if (d <= 30)
                    {
                        dto.TOTAL_MAPVINNOTLXX_15_30 += x.TOTAL_MAPVINNOTLXX;
                        dto.TOTAL_LXXNOTXKHO_15_30 += x.TOTAL_LXXNOTXKHO;
                        dto.TOTAL_NOTMAPVIN_15_30 += x.TOTAL_NOTMAPVIN;
                    }
                    else if (d <= 90)
                    {
                        dto.TOTAL_MAPVINNOTLXX_31_90 += x.TOTAL_MAPVINNOTLXX;
                        dto.TOTAL_LXXNOTXKHO_31_90 += x.TOTAL_LXXNOTXKHO;
                        dto.TOTAL_NOTMAPVIN_31_90 += x.TOTAL_NOTMAPVIN;
                    }
                    else if (d <= 180)
                    {
                        dto.TOTAL_MAPVINNOTLXX_91_180 += x.TOTAL_MAPVINNOTLXX;
                        dto.TOTAL_LXXNOTXKHO_91_180 += x.TOTAL_LXXNOTXKHO;
                        dto.TOTAL_NOTMAPVIN_91_180 += x.TOTAL_NOTMAPVIN;
                    }
                    else if (d <= 360)
                    {
                        dto.TOTAL_MAPVINNOTLXX_181_360 += x.TOTAL_MAPVINNOTLXX;
                        dto.TOTAL_LXXNOTXKHO_181_360 += x.TOTAL_LXXNOTXKHO;
                        dto.TOTAL_NOTMAPVIN_181_360 += x.TOTAL_NOTMAPVIN;
                    }
                    else
                    {
                        dto.TOTAL_MAPVINNOTLXX_361_365000 += x.TOTAL_MAPVINNOTLXX;
                        dto.TOTAL_LXXNOTXKHO_361_365000 += x.TOTAL_LXXNOTXKHO;
                        dto.TOTAL_NOTMAPVIN_361_365000 += x.TOTAL_NOTMAPVIN;
                    }
                }
                return dto;
            })
            .OrderBy(r => r.CVMODELCODE)
            .ThenBy(r => r.CVSPECCODE)
            .ToList();
    }

    public async Task<PagedResult<RptStatistic_HTCStock01Dto>> SearchAsync(RptStatisticHTCStock01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryMasterAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_HTCStock01DetailDto>> SearchDetailAsync(RptStatisticHTCStock01SearchFilter filter)
        => TurboBWave5ReportHelper.PageList(await QueryDetailAllAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptStatisticHTCStock01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryMasterAllAsync(filter),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Spec thực tế", x => x.ACTUALSPEC),
            ("Tổng tồn", x => x.TOTAL_ALL),
            ("MapVIN chưa LXX", x => x.TOTAL_MAPVINNOTLXX),
            ("LXX chưa XKho", x => x.TOTAL_LXXNOTXKHO),
            ("Chưa MapVIN", x => x.TOTAL_NOTMAPVIN),
            ("0-14d MapVIN", x => x.TOTAL_MAPVINNOTLXX_0_14),
            ("15-30d MapVIN", x => x.TOTAL_MAPVINNOTLXX_15_30),
            ("31-90d MapVIN", x => x.TOTAL_MAPVINNOTLXX_31_90),
            ("91-180d MapVIN", x => x.TOTAL_MAPVINNOTLXX_91_180),
            ("181-360d MapVIN", x => x.TOTAL_MAPVINNOTLXX_181_360),
            (">360d MapVIN", x => x.TOTAL_MAPVINNOTLXX_361_365000));

    public async Task<byte[]> ExportDetailCsvAsync(RptStatisticHTCStock01SearchFilter filter)
        => TurboBWave5ReportHelper.BuildCsv(await QueryDetailAllAsync(filter),
            ("VIN", x => x.VIN),
            ("Mã xe", x => x.CARID),
            ("Đại lý", x => x.DEALERCODE),
            ("Model", x => x.CVMODELCODE),
            ("Spec", x => x.CVSPECCODE),
            ("Kho", x => x.STORAGECODECURRENT),
            ("Ngày nhập kho", x => x.STOREDATE),
            ("Tuổi tồn (ngày)", x => x.MYDAYS),
            ("MapVIN chưa LXX", x => x.TOTAL_MAPVINNOTLXX),
            ("LXX chưa XKho", x => x.TOTAL_LXXNOTXKHO),
            ("Chưa MapVIN", x => x.TOTAL_NOTMAPVIN));
}
