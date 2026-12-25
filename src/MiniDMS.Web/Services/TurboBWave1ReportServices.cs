using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// Services cho 14 Báo cáo Rpt* — MiniDMS Turbo-B Wave 1
// Port 1:1 từ 2023.3.DMS.Sales (14 controller đầu tiên theo alphabet)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave1ServiceCollectionExtensions
{
    public static IServiceCollection AddTurboBWave1Reports(this IServiceCollection services)
    {
        services.AddScoped<IRptAddressDeliveryActualAndPlanForGPSService, RptAddressDeliveryActualAndPlanForGPSService>();
        services.AddScoped<IRptBaoCaoMoiService, RptBaoCaoMoiService>();
        services.AddScoped<IRptBaoCaoXeThieuBBBGService, RptBaoCaoXeThieuBBBGService>();
        services.AddScoped<IRptBCSupportDealerSalesService, RptBCSupportDealerSalesService>();
        services.AddScoped<IRptBLDenHanThanhToanService, RptBLDenHanThanhToanService>();
        services.AddScoped<IRptBusinessPlanSummaryService, RptBusinessPlanSummaryService>();
        services.AddScoped<IRptCarAllocationByAreaService, RptCarAllocationByAreaService>();
        services.AddScoped<IRptCarColorChangeHistoryService, RptCarColorChangeHistoryService>();
        services.AddScoped<IRptCarDeliveryOrderExpectService, RptCarDeliveryOrderExpectService>();
        services.AddScoped<IRptCarDeliveryOutButNotDutyCompleteService, RptCarDeliveryOutButNotDutyCompleteService>();
        services.AddScoped<IRptCompletedCarMonthlyService, RptCompletedCarMonthlyService>();
        services.AddScoped<IRptDebitReport02NewService, RptDebitReport02NewService>();
        services.AddScoped<IRptDelayguaranteePaymentRealTimeService, RptDelayguaranteePaymentRealTimeService>();
        services.AddScoped<IRptDlrContractService, RptDlrContractService>();
        return services;
    }
}

public static class TurboBWave1ReportHelper
{
    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static void ValidateDateRange(DateTime? from, DateTime? to, string errorCode, string label)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            throw new CarDomainException(errorCode, $"Khoảng thời gian {label} không hợp lệ: Từ ngày ({from:yyyy-MM-dd}) lớn hơn Đến ngày ({to:yyyy-MM-dd}).", 400);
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

    public static string NormalizeMonth(string? raw, string errorCode)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        var s = raw.Trim();
        if (DateTime.TryParseExact(s, ["yyyy-MM", "yyyy-MM-dd", "yyyyMM"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            return dt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        throw new CarDomainException(errorCode, $"Tháng báo cáo '{raw}' không hợp lệ (định dạng yyyy-MM).", 400);
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 1. RptAddressDeliveryActualAndPlanForGPS — Báo cáo KH-TT địa điểm ĐL nhận xe
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptAddressDeliveryActualAndPlanForGPSService
{
    Task<PagedResult<Rpt_AddressDeliveryActualAndPlanDto>> SearchAsync(RptAddressDeliveryActualAndPlanForGPSSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptAddressDeliveryActualAndPlanForGPSSearchFilter filter);
    Task<PagedResult<Rpt_WarningDealRetailDto>> SearchWarningDealRetailAsync(RptWarningDealRetailForGPSSearchFilter filter);
    Task<byte[]> ExportWarningDealRetailCsvAsync(RptWarningDealRetailForGPSSearchFilter filter);
}

public class RptAddressDeliveryActualAndPlanForGPSService(AppDbContext db) : IRptAddressDeliveryActualAndPlanForGPSService
{
    private async Task<List<Rpt_AddressDeliveryActualAndPlanDto>> QueryAsync(RptAddressDeliveryActualAndPlanForGPSSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.DlvEndDateFrom, f.DlvEndDateTo, TurboBWave1Errors.RptAddressDelivery_InvalidTo, "ngày nhận xe");

        var q = db.StoDlvMinutes.AsNoTracking().Where(x => x.TranspReqType != "STORAGEREARRANGE");
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(x => EF.Functions.Like(x.VIN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (f.DlvEndDateFrom.HasValue)
        {
            var dFrom = f.DlvEndDateFrom.Value.Date;
            q = q.Where(x => x.DlvEndDate != null && x.DlvEndDate >= dFrom);
        }
        if (f.DlvEndDateTo.HasValue)
        {
            var dTo = f.DlvEndDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(x => x.DlvEndDate != null && x.DlvEndDate <= dTo);
        }

        var mins = await q.OrderByDescending(x => x.DlvEndDate ?? x.DlvStartDate).AsNoTracking().ToListAsync();
        var vins = mins.Select(m => m.VIN).Distinct().ToList();
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>()
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);

        return mins.Select(m =>
        {
            vinMap.TryGetValue(m.VIN, out var cv);
            return new Rpt_AddressDeliveryActualAndPlanDto
            {
                DlvMnNo = m.DlvMnNo,
                TranspReqNo = m.TranspReqNo,
                GPSDvNo = m.GPSDvNo,
                GPSDvAddress = m.GPSDvAddress ?? m.TAddress,
                GPSDvResponse = m.GPSDvResponse,
                TDistrictCode = m.TDistrictCode,
                CarId = m.CarId,
                ModelCode = m.ModelCode ?? cv?.ModelCode,
                VIN = m.VIN,
                ActualSpec = m.CVActualSpec ?? cv?.ActualSpec ?? m.SpecCode,
                SpecDescription = m.SpecDescription ?? m.AC_SpecDescription,
                ColorCode = m.ColorCode ?? cv?.ColorCode,
                TProvinceCode = m.TProvinceCode,
                DlvEndDate = m.DlvEndDate,
                DlvEndDateTime = m.TApprovedDate ?? m.DlvEndDate,
                MP_ProvinceName = m.ProvinceNameTo,
                md_DistrictName = m.DistrictNameTo,
                md_DealerCode = m.DealerCode,
                md_DealerName = m.DealerName
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_AddressDeliveryActualAndPlanDto>> SearchAsync(RptAddressDeliveryActualAndPlanForGPSSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptAddressDeliveryActualAndPlanForGPSSearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("DlvMnNo", r => r.DlvMnNo),
            ("TranspReqNo", r => r.TranspReqNo),
            ("GPSDvNo", r => r.GPSDvNo),
            ("GPSDvAddress", r => r.GPSDvAddress),
            ("GPSDvResponse", r => r.GPSDvResponse),
            ("CarId", r => r.CarId),
            ("VIN", r => r.VIN),
            ("ModelCode", r => r.ModelCode),
            ("ActualSpec", r => r.ActualSpec),
            ("SpecDescription", r => r.SpecDescription),
            ("ColorCode", r => r.ColorCode),
            ("md_DealerCode", r => r.md_DealerCode),
            ("md_DealerName", r => r.md_DealerName),
            ("TProvinceCode", r => r.TProvinceCode),
            ("MP_ProvinceName", r => r.MP_ProvinceName),
            ("TDistrictCode", r => r.TDistrictCode),
            ("md_DistrictName", r => r.md_DistrictName),
            ("DlvEndDate", r => r.DlvEndDate),
            ("DlvEndDateTime", r => r.DlvEndDateTime));
    }

    private async Task<List<Rpt_WarningDealRetailDto>> QueryWarningAsync(RptWarningDealRetailForGPSSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.UnMapDateTimeFrom, f.UnMapDateTimeTo, TurboBWave1Errors.RptWarningDealRetail_InvalidTo, "thời điểm tháo GPS");

        var q = db.MngDeviceCars.AsNoTracking().Where(x => x.DeviceTypeCode == "GPS");
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(x => EF.Functions.Like(x.VIN, pat, "\\"));
        }
        if (f.UnMapDateTimeFrom.HasValue)
        {
            var dFrom = f.UnMapDateTimeFrom.Value.Date;
            q = q.Where(x => x.LogLUDateTime >= dFrom);
        }
        if (f.UnMapDateTimeTo.HasValue)
        {
            var dTo = f.UnMapDateTimeTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(x => x.LogLUDateTime <= dTo);
        }

        var devices = await q.OrderByDescending(x => x.LogLUDateTime).AsNoTracking().ToListAsync();
        var vins = devices.Select(d => d.VIN).Distinct().ToList();
        var dealDetails = vins.Count == 0
            ? []
            : await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal).Where(d => d.VIN != null && vins.Contains(d.VIN)).ToListAsync();
        var mins = vins.Count == 0
            ? []
            : await db.StoDlvMinutes.AsNoTracking().Where(m => vins.Contains(m.VIN)).ToListAsync();

        var ddMap = dealDetails.GroupBy(d => d.VIN!).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DeliveryDate).First());
        var minMap = mins.GroupBy(m => m.VIN).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DlvEndDate).First());

        var warnings = new List<Rpt_WarningDealRetailDto>();
        foreach (var dev in devices)
        {
            ddMap.TryGetValue(dev.VIN, out var dd);
            minMap.TryGetValue(dev.VIN, out var m);
            var unMap = dev.InputInvoiceDate ?? dev.LogLUDateTime;
            var dlvCalc = dd?.DeliveryDate ?? DateTime.Today;
            var hours = (decimal)(dlvCalc - unMap).TotalHours;
            if (hours <= 24m) continue;
            if (m?.DlvEndDate != null && unMap < m.DlvEndDate.Value) continue;
            warnings.Add(new Rpt_WarningDealRetailDto
            {
                AutoId = dev.Id,
                CarId = dd?.CarId ?? m?.CarId,
                VIN = dev.VIN,
                ModelCode = dev.ModelCode ?? dd?.ModelCode,
                ModelName = dd?.ModelName ?? dev.ModelCode,
                ColorCode = dev.ColorCode ?? dd?.ColorCode,
                ColorExtName = dev.ColorName,
                ColorExtNameVN = dd?.ColorNameVN ?? dev.ColorName,
                md_DealerCode = dd?.Deal?.DealerCode ?? m?.DealerCode,
                md_DealerName = dd?.Deal?.DealerName ?? m?.DealerName,
                SpecDescription = dev.SpecDescription ?? dd?.SpecDescription,
                DealNo = dd?.DealNo,
                DeliveryDate_Calc = dlvCalc,
                UnMapDateTime = unMap,
                DeliveryDate = dd?.DeliveryDate,
                DlvEndDate = m?.DlvEndDate,
                DealerReciveDate = m?.DlvEndDate,
                TotalHourCalc = Math.Round(hours, 2)
            });
        }
        return warnings;
    }

    public async Task<PagedResult<Rpt_WarningDealRetailDto>> SearchWarningDealRetailAsync(RptWarningDealRetailForGPSSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryWarningAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportWarningDealRetailCsvAsync(RptWarningDealRetailForGPSSearchFilter filter)
    {
        var rows = await QueryWarningAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("AutoId", r => r.AutoId),
            ("CarId", r => r.CarId),
            ("VIN", r => r.VIN),
            ("ModelCode", r => r.ModelCode),
            ("SpecDescription", r => r.SpecDescription),
            ("ColorCode", r => r.ColorCode),
            ("md_DealerCode", r => r.md_DealerCode),
            ("md_DealerName", r => r.md_DealerName),
            ("DealNo", r => r.DealNo),
            ("UnMapDateTime", r => r.UnMapDateTime),
            ("DeliveryDate", r => r.DeliveryDate),
            ("DlvEndDate", r => r.DlvEndDate),
            ("TotalHourCalc", r => r.TotalHourCalc));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 2. RptBaoCaoMoi — Báo cáo tổng hợp tình trạng xe chưa bán của Đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptBaoCaoMoiService
{
    Task<PagedResult<Rpt_BaoCaoMoiDto>> SearchAsync(RptBaoCaoMoiSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptBaoCaoMoiSearchFilter filter);
}

public class RptBaoCaoMoiService(AppDbContext db) : IRptBaoCaoMoiService
{
    private async Task<List<Rpt_BaoCaoMoiDto>> QueryAsync(RptBaoCaoMoiSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave1Errors.RptBaoCaoMoi_InvalidTo, "ngày tạo xe");

        var q = db.CarCars.AsNoTracking().Where(c => c.FlagActive == CarVinConst.Flag.Active && c.FlagEarlyCancel == CarVinConst.Flag.Inactive && c.CarCancelType == CarCarConst.CancelType.NONE);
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
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            q = q.Where(c => c.SpecCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            q = q.Where(c => c.CreatedDate >= df);
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.CreatedDate <= dt);
        }

        var cars = await q.OrderByDescending(c => c.CreatedDate).AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToList();
        var vins = cars.Where(c => !string.IsNullOrWhiteSpace(c.VIN)).Select(c => c.VIN!).Distinct().ToList();
        var soCodes = cars.Where(c => !string.IsNullOrWhiteSpace(c.SOCode)).Select(c => c.SOCode!).Distinct().ToList();

        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>()
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);
        var soMap = soCodes.Count == 0
            ? new Dictionary<string, OrdSalesOrderRoot>()
            : await db.OrdSalesOrderRoots.AsNoTracking().Where(s => soCodes.Contains(s.SORCode)).ToDictionaryAsync(s => s.SORCode, s => s);

        var grtDetails = carIds.Count == 0 ? [] : await db.PmtGuaranteeDetails.AsNoTracking().Where(g => carIds.Contains(g.CarId) && (g.GuaranteeDetailStatus == CarCarConst.Stage.Approved || g.GuaranteeDetailStatus == CarCarConst.Stage.Finished)).ToListAsync();
        var pmtDetails = carIds.Count == 0 ? [] : await db.PmtPaymentDetails.AsNoTracking().Include(p => p.Payment).Where(p => carIds.Contains(p.CarId) && p.Payment != null && (p.Payment.PaymentStatus == CarCarConst.Stage.Approved || p.Payment.PaymentStatus == CarCarConst.Stage.Finished)).ToListAsync();
        var dlvDetails = carIds.Count == 0 ? [] : await db.CarDeliveryOrderDetails.AsNoTracking().Where(d => carIds.Contains(d.CarId)).ToListAsync();
        var dealDetails = carIds.Count == 0 ? [] : await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal).Where(d => carIds.Contains(d.CarId)).ToListAsync();

        var grtByCar = grtDetails.GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue));
        var pmtByCar = pmtDetails.GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
        var pmtDepByCar = pmtDetails.Where(p => string.IsNullOrEmpty(p.GuaranteeNo)).GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
        var dlvByCar = dlvDetails.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.DeliveryOutDate).First());
        var dealByCar = dealDetails.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.LogLUDateTime).First());

        var today = DateTime.Today;
        var rows = new List<Rpt_BaoCaoMoiDto>();
        foreach (var c in cars)
        {
            dealByCar.TryGetValue(c.CarId, out var deal);
            // Loại xe đã bán lẻ cho khách tiêu dùng (DealerCodeBuyer == null && DeliveryDate != null)
            if (deal?.Deal?.DealerCodeBuyer == null && deal?.DeliveryDate != null) continue;

            CarVin? cv = c.VIN != null && vinMap.TryGetValue(c.VIN, out var vFound) ? vFound : null;
            OrdSalesOrderRoot? so = c.SOCode != null && soMap.TryGetValue(c.SOCode, out var sFound) ? sFound : null;
            var grtVal = grtByCar.TryGetValue(c.CarId, out var gv) ? gv : 0m;
            var pmtVal = pmtByCar.TryGetValue(c.CarId, out var pv) ? pv : 0m;
            var depVal = pmtDepByCar.TryGetValue(c.CarId, out var dv) ? dv : 0m;
            dlvByCar.TryGetValue(c.CarId, out var dlv);

            var price = c.UnitPriceActual > 0 ? c.UnitPriceActual : 1m;
            var grtPct = Math.Round(grtVal * 100m / price, 2);
            var pmtPct = Math.Round(depVal * 100m / price, 2);
            var dutyPct = c.DutyCompletePercent > 0 ? c.DutyCompletePercent : Math.Min(100m, Math.Round((grtVal + pmtVal) * 100m / price, 2));

            var dutyDaysDlv = dlv?.DeliveryEndDate.HasValue == true && dlv.DeliveryEndDate.Value.Date < today
                ? (int)(today - dlv.DeliveryEndDate.Value.Date).TotalDays
                : 0;
            var dutyDays = c.DepositDutyEndDate.HasValue && c.DepositDutyEndDate.Value.Date < today
                ? (int)(today - c.DepositDutyEndDate.Value.Date).TotalDays
                : 0;

            var statusChung = deal?.Deal?.DealerCodeBuyer != null
                ? "BUYDEALER"
                : c.FlagMapVIN == CarVinConst.Flag.Inactive
                    ? "BODangMapVIN"
                    : c.DeliveryStatus == CarCarConst.Stage.Approved
                        ? "INSTOCK"
                        : c.FlagCarDeliveryOrder == CarVinConst.Flag.Active
                            ? "ONWAY"
                            : "BOChuaXuatKho";

            var pctRange = dutyPct <= 0m ? "0%" : dutyPct < 100m ? ">0% và <100%" : "100%";
            var agingRange = dutyDaysDlv switch
            {
                <= 0 => "0",
                <= 15 => "1-15",
                <= 30 => "16-30",
                <= 60 => "31-60",
                <= 90 => "61-90",
                <= 180 => "91-180",
                <= 360 => "181-360",
                _ => "Trên 360"
            };

            rows.Add(new Rpt_BaoCaoMoiDto
            {
                CCDEALERCODE = c.DealerCode,
                CCDEALERNAME = so?.DealerName ?? c.DealerCode,
                CARID = c.CarId,
                CCFLAGMAPVIN = c.FlagMapVIN,
                OSOSOCODE = c.SOCode,
                OSODAPPROVEDDATE = c.ApprovedDate ?? so?.ApprDTime,
                OSODAPPROVEDMONTH = (c.ApprovedDate ?? so?.ApprDTime)?.ToString("yyyy-MM"),
                MODELCODE = c.ModelCode,
                SPECCODE = c.SpecCode,
                CVCOLOREXTCODE = cv?.ColorCode ?? c.ColorCode,
                CVCOLOREXTNAMEVN = cv?.ColorCode ?? c.ColorCode,
                UNITPRICEACTUAL = c.UnitPriceActual,
                PMGDGUARANTEEVALUE = grtVal,
                DUTYDAYSDELIVERYENDDATE = dutyDaysDlv,
                CDODDELIVERYOUTDATE = dlv?.DeliveryOutDate,
                CDODDELIVERYENDDATE = dlv?.DeliveryEndDate,
                STATUSCHUNG = statusChung,
                CVPRODUCTIONMONTH = cv?.ProductionMonth,
                CVDOCUMENTSSTATUS = cv?.DocumentsStatus,
                DEPOSITDUTYENDDATE = c.DepositDutyEndDate,
                CVVIN = c.VIN,
                CVSTOREDATE = cv?.StoreDate,
                CVCODATE = cv?.CODate,
                CVPRODTMONTH = cv?.ProductionMonth,
                CVPRODTYEAR = cv?.ProductionYearActual,
                MYSTT_SELL = deal != null ? "SELLINRANGE" : "UNSOLD",
                DLSDDDEALNOPREVIOUS = deal?.DealNoPrevious,
                DLSDDDELIVERYDATE = deal?.DeliveryDate,
                DLSDDDELIVERYSTATUS = deal?.DeliveryStatus,
                DLSDDFLAGCURRENT = deal?.FlagCurrent,
                DLSDDEALERCODEOWNER = deal?.Deal?.DealerCode ?? c.DealerCode,
                DLSDDEALERCODESOURCE = c.DealerCode,
                DEALERCODEFIRSTOWNER = c.DealerCode,
                DELIVERYRANGETYPE = dlv?.DeliveryExpectedDate.HasValue == true ? "DlvThisWeek" : "DlvImmediate",
                PMPDAMOUNTTOTAL_DEPOSIT = depVal,
                DUTYCOMPLETEDPERCENT_RANGE = pctRange,
                MCSSPECDESCRIPTION = c.SpecDescription,
                DUTYDAYSDELIVERYENDDATE_RANGE = agingRange,
                TOTAL = 1,
                AREACODEDEALER = so?.AreaCode,
                AREANAMEDEALER = so?.AreaName,
                HTCSTAFFINCHARGE = so?.HTCStaffInCharge,
                COYEAR = deal?.COYear ?? cv?.ProductionYearActual,
                DOSOR_ORDERMONTH = c.OrderMonth ?? so?.OrderMonth,
                PRODUCTIONYEARACTUAL = cv?.ProductionYearActual,
                CUSTOMSCLEARANCEDATE = cv?.CustomsClearanceDate,
                FLAGTESTCAR = c.FlagTestCar,
                TRANSDELIVERYRANGETYPE = dlv?.DeliveryExpectedDate.HasValue == true ? "Tuần này" : "Giao ngay",
                TrangThaiBackOrderText = statusChung,
                GRT_PERCENT = grtPct,
                PAYMENT_DEPOSIT_PERCENT = pmtPct,
                DUTYCOMPLETEDPERCENT = dutyPct,
                DUTYDAYS = dutyDays,
                FLAGAUTOLXX = c.FlagCarDeliveryOrder
            });
        }
        return rows;
    }

    public async Task<PagedResult<Rpt_BaoCaoMoiDto>> SearchAsync(RptBaoCaoMoiSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptBaoCaoMoiSearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("CCDEALERCODE", r => r.CCDEALERCODE),
            ("CCDEALERNAME", r => r.CCDEALERNAME),
            ("CARID", r => r.CARID),
            ("CVVIN", r => r.CVVIN),
            ("OSOSOCODE", r => r.OSOSOCODE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("MCSSPECDESCRIPTION", r => r.MCSSPECDESCRIPTION),
            ("CVCOLOREXTCODE", r => r.CVCOLOREXTCODE),
            ("UNITPRICEACTUAL", r => r.UNITPRICEACTUAL),
            ("PMGDGUARANTEEVALUE", r => r.PMGDGUARANTEEVALUE),
            ("PMPDAMOUNTTOTAL_DEPOSIT", r => r.PMPDAMOUNTTOTAL_DEPOSIT),
            ("GRT_PERCENT", r => r.GRT_PERCENT),
            ("PAYMENT_DEPOSIT_PERCENT", r => r.PAYMENT_DEPOSIT_PERCENT),
            ("DUTYCOMPLETEDPERCENT", r => r.DUTYCOMPLETEDPERCENT),
            ("STATUSCHUNG", r => r.STATUSCHUNG),
            ("DEPOSITDUTYENDDATE", r => r.DEPOSITDUTYENDDATE),
            ("DUTYDAYS", r => r.DUTYDAYS));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 3. RptBaoCaoXeThieuBBBG — Báo cáo xe thiếu Biên bản bàn giao
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptBaoCaoXeThieuBBBGService
{
    Task<PagedResult<Rpt_BaoCaoXeThieuBBBGDto>> SearchAsync(RptBaoCaoXeThieuBBBGSearchFilter filter);
    Task<PagedResult<Rpt_BaoCaoXeThieuBBBG_DetailDto>> SearchDetailAsync(RptBaoCaoXeThieuBBBGSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptBaoCaoXeThieuBBBGSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptBaoCaoXeThieuBBBGSearchFilter filter);
}

public class RptBaoCaoXeThieuBBBGService(AppDbContext db) : IRptBaoCaoXeThieuBBBGService
{
    private async Task<List<Rpt_BaoCaoXeThieuBBBG_DetailDto>> QueryDetailsAsync(RptBaoCaoXeThieuBBBGSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.ReportFrom, f.ReportTo, TurboBWave1Errors.RptBaoCaoXeThieuBBBG_Get, "ngày xuất kho");

        var reportTo = (f.ReportTo ?? DateTime.Today).Date;
        var q = db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null
                && d.DeliveryOrder.DealerCode != "VS056"
                && d.ConfirmStatus != CarDeliveryOrderConst.Status.Cancel
                && d.ConfirmStatus != CarCarConst.Stage.Rejected
                && d.PaymentPercent < 60m
                && (d.OSOSOCode == null || (!EF.Functions.Like(d.OSOSOCode, "%TCG%") && !EF.Functions.Like(d.OSOSOCode, "%CKTT%") && !EF.Functions.Like(d.OSOSOCode, "%TBDB%"))));

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.DeliveryOrder!.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(d => d.DeliveryVIN != null && EF.Functions.Like(d.DeliveryVIN, pat, "\\"));
        }
        if (f.ReportFrom.HasValue)
        {
            var df = f.ReportFrom.Value.Date;
            q = q.Where(d => (d.DeliveryOutDate ?? d.DeliveryStartDate) >= df);
        }

        var dlvDetails = await q.AsNoTracking().ToListAsync();
        var mins = await db.StoDlvMinutes.AsNoTracking().ToListAsync();
        var minByVin = mins.GroupBy(m => m.VIN).ToDictionary(g => g.Key, g => g.First());

        var result = new List<Rpt_BaoCaoXeThieuBBBG_DetailDto>();
        foreach (var d in dlvDetails)
        {
            StoDlvMinutes? m = d.DeliveryVIN != null && minByVin.TryGetValue(d.DeliveryVIN, out var mf) ? mf : null;
            // Xe thiếu BBBG: chưa có StoDlvMinutes hoặc TDlvMnStatus chưa hoàn thành ("A")
            if (m != null && m.TDlvMnStatus == StoDlvMinutesConst.Status.Approved) continue;

            var start = (d.DeliveryOutDate ?? d.DeliveryStartDate ?? d.DeliveryOrder!.CreatedDate).Date;
            var expectedEnd = (d.DeliveryExpectedDate ?? m?.ExpectedDlvEndDate ?? start.AddDays(3)).Date;
            var rawLateDays = (int)(reportTo - expectedEnd).TotalDays;
            var lateDays = Math.Max(0, rawLateDays);

            var r1_2 = rawLateDays is >= 1 and <= 2 ? 1 : 0;
            var r3_6 = rawLateDays is >= 3 and <= 6 ? 1 : 0;
            var r7_10 = rawLateDays is >= 7 and <= 10 ? 1 : 0;
            var r11_15 = rawLateDays is >= 11 and <= 15 ? 1 : 0;
            var r15 = rawLateDays > 15 ? 1 : 0;

            result.Add(new Rpt_BaoCaoXeThieuBBBG_DetailDto
            {
                VIN = d.DeliveryVIN,
                TRANSPREQTYPE = m?.TranspReqType ?? "CARTRANSPORT",
                DLVMNNO = m?.DlvMnNo,
                EXPECTEDDAYS = (int)(expectedEnd - start).TotalDays,
                EXPECTEDDLVENDDATE = expectedEnd,
                XNBBBGDK = m?.TDlvMnStatus ?? "P",
                TTCHAMBBBG = rawLateDays > 0 ? "CHAM" : "TRONG_DM",
                SONGAYCHAMBBBG = lateDays,
                DAYS_RANGEBBBG = rawLateDays switch { <= 0 => "Trong ĐM", <= 2 => "1-2", <= 6 => "3-6", <= 10 => "7-10", <= 15 => "11-15", _ => ">15" },
                TRONGDINHMUC = rawLateDays <= 0 ? "1" : "0",
                DAYS_RANGEBBBG_1_2 = r1_2,
                DAYS_RANGEBBBG_3_6 = r3_6,
                DAYS_RANGEBBBG_7_10 = r7_10,
                DAYS_RANGEBBBG_11_15 = r11_15,
                DAYS_RANGEBBBG_15 = r15,
                DEALERCODE = d.DeliveryOrder!.DealerCode,
                DEALERNAME = d.DeliveryOrder.md_DealerName ?? d.DeliveryOrder.DealerCode,
                SPECCODE = d.SpecCode,
                MODELCODE = d.ModelCode,
                COLORCODE = d.ColorCode,
                SOCODE = d.OSOSOCode,
                CARID = d.CarId,
                SPECDESCRIPTION = d.SpecDescription,
                DELIVERYOUTDATE = d.DeliveryOutDate,
                DELIVERYEXPECTEDDATE = d.DeliveryExpectedDate,
                DELIVERYENDDATE = d.DeliveryEndDate,
                STORAGECODE = d.StorageCode,
                DELIVERYREMARK = d.DeliveryRemark,
                CONFIRMSTATUS = d.ConfirmStatus,
                DELIVERYORDERNO = d.DeliveryOrderNo,
                TRANSPORTERCODE = m?.TransporterCode,
                TPROVINCECODE = m?.TProvinceCode,
                DLVSTARTDATE = d.DeliveryStartDate,
                DLVENDDATE = d.DeliveryEndDate,
                PAYMENT_DEPOSIT_PERCENT = d.PaymentPercent,
                DATERPT = reportTo
            });
        }
        return result.OrderByDescending(x => x.SONGAYCHAMBBBG).ToList();
    }

    public async Task<PagedResult<Rpt_BaoCaoXeThieuBBBGDto>> SearchAsync(RptBaoCaoXeThieuBBBGSearchFilter filter)
    {
        var details = await QueryDetailsAsync(filter);
        var grouped = details.GroupBy(d => new { d.DEALERCODE, d.DEALERNAME })
            .Select(g => new Rpt_BaoCaoXeThieuBBBGDto
            {
                DEALERCODE = g.Key.DEALERCODE,
                DEALERNAME = g.Key.DEALERNAME,
                TONGSOVIN = g.Count(),
                SOVINCHAMTRONGDINHMUC = g.Count(x => x.TRONGDINHMUC == "1"),
                TONGSONGAYCHAMTHEODAILY = g.Sum(x => x.SONGAYCHAMBBBG),
                DAYS_RANGEBBBG_1_2 = g.Sum(x => x.DAYS_RANGEBBBG_1_2),
                DAYS_RANGEBBBG_3_6 = g.Sum(x => x.DAYS_RANGEBBBG_3_6),
                DAYS_RANGEBBBG_7_10 = g.Sum(x => x.DAYS_RANGEBBBG_7_10),
                DAYS_RANGEBBBG_11_15 = g.Sum(x => x.DAYS_RANGEBBBG_11_15),
                DAYS_RANGEBBBG_15 = g.Sum(x => x.DAYS_RANGEBBBG_15),
                TONGCHAMBBBG = g.Count(x => x.SONGAYCHAMBBBG > 0),
                AREACODEDEALER = g.First().AREACODEDEALER,
                AREANAMEDEALER = g.First().AREANAMEDEALER,
                HTCSTAFFINCHARGE = g.First().HTCSTAFFINCHARGE
            })
            .OrderByDescending(x => x.TONGSOVIN)
            .ToList();
        return TurboBWave1ReportHelper.PageList(grouped, filter.PageIndex, filter.PageSize);
    }

    public async Task<PagedResult<Rpt_BaoCaoXeThieuBBBG_DetailDto>> SearchDetailAsync(RptBaoCaoXeThieuBBBGSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptBaoCaoXeThieuBBBGSearchFilter filter)
    {
        var summary = (await SearchAsync(new RptBaoCaoXeThieuBBBGSearchFilter
        {
            ReportFrom = filter.ReportFrom, ReportTo = filter.ReportTo,
            DealerCode = filter.DealerCode, VIN = filter.VIN, PageIndex = 0, PageSize = 500
        })).Items;
        return TurboBWave1ReportHelper.BuildCsv(summary,
            ("DEALERCODE", r => r.DEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("TONGSOVIN", r => r.TONGSOVIN),
            ("SOVINCHAMTRONGDINHMUC", r => r.SOVINCHAMTRONGDINHMUC),
            ("TONGSONGAYCHAMTHEODAILY", r => r.TONGSONGAYCHAMTHEODAILY),
            ("DAYS_RANGEBBBG_1_2", r => r.DAYS_RANGEBBBG_1_2),
            ("DAYS_RANGEBBBG_3_6", r => r.DAYS_RANGEBBBG_3_6),
            ("DAYS_RANGEBBBG_7_10", r => r.DAYS_RANGEBBBG_7_10),
            ("DAYS_RANGEBBBG_11_15", r => r.DAYS_RANGEBBBG_11_15),
            ("DAYS_RANGEBBBG_15", r => r.DAYS_RANGEBBBG_15),
            ("TONGCHAMBBBG", r => r.TONGCHAMBBBG));
    }

    public async Task<byte[]> ExportDetailCsvAsync(RptBaoCaoXeThieuBBBGSearchFilter filter)
    {
        var rows = await QueryDetailsAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("DEALERCODE", r => r.DEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("VIN", r => r.VIN),
            ("CARID", r => r.CARID),
            ("DELIVERYORDERNO", r => r.DELIVERYORDERNO),
            ("DLVMNNO", r => r.DLVMNNO),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("DELIVERYOUTDATE", r => r.DELIVERYOUTDATE),
            ("EXPECTEDDLVENDDATE", r => r.EXPECTEDDLVENDDATE),
            ("SONGAYCHAMBBBG", r => r.SONGAYCHAMBBBG),
            ("DAYS_RANGEBBBG", r => r.DAYS_RANGEBBBG));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 4. RptBCSupportDealerSales — Báo cáo hỗ trợ bán hàng / Deal đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptBCSupportDealerSalesService
{
    Task<RptBCSupportDealerSalesResult> SearchAsync(RptBCSupportDealerSalesSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptBCSupportDealerSalesSearchFilter filter);
}

public class RptBCSupportDealerSalesService(AppDbContext db) : IRptBCSupportDealerSalesService
{
    private async Task<(List<DLS_UpdDto> Deals, List<DLS_DealerCustomer_UpdDto> Customers)> QueryAsync(RptBCSupportDealerSalesSearchFilter f)
    {
        if (f.indexCmbSupportType < 0 || f.indexCmbSupportType > 7)
            throw new CarDomainException(TurboBWave1Errors.RptBCSupportDealerSales_InvalidSupportType, $"Loại hỗ trợ ({f.indexCmbSupportType}) không hợp lệ (chỉ nhận 0..7).", 400);

        TurboBWave1ReportHelper.ValidateDateRange(f.DateUpdFrom, f.DateUpdTo, TurboBWave1Errors.RptSupportDealHistory_Get, "ngày cập nhật");

        if (f.indexCmbSupportType == 7)
        {
            var cq = db.DlsDealerCustomers.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(f.CtmCode))
            {
                var pat = TurboBWave1ReportHelper.LikePat(f.CtmCode);
                cq = cq.Where(c => EF.Functions.Like(c.CustomerCode, pat, "\\"));
            }
            if (f.DateUpdFrom.HasValue)
            {
                var df = f.DateUpdFrom.Value.Date;
                cq = cq.Where(c => c.LogLUDateTime >= df);
            }
            if (f.DateUpdTo.HasValue)
            {
                var dt = f.DateUpdTo.Value.Date.AddDays(1).AddTicks(-1);
                cq = cq.Where(c => c.LogLUDateTime <= dt);
            }
            var custs = await cq.OrderByDescending(c => c.LogLUDateTime).AsNoTracking().ToListAsync();
            var dtos = custs.Select(c => new DLS_DealerCustomer_UpdDto
            {
                CustomerCode = c.CustomerCode,
                UpdDTime = c.LogLUDateTime,
                UpdBy = c.LogLUBy,
                DealerCode = c.DealerCode,
                FullName = c.FullName,
                FullNameEN = c.FullNameEN,
                Address = c.Address,
                PhoneNo = c.PhoneNo,
                TaxCode = c.TaxCode,
                ProvinceCode = c.ProvinceCode,
                CreatedDate = c.CreatedDate,
                CreatedBy = c.LogLUBy,
                LogLUDateTime = c.LogLUDateTime,
                LogLUBy = c.LogLUBy,
                IDCardType = c.IDCardType,
                IDCardNo = c.IDCardNo,
                Email = c.Email,
                CustomerBaseCode = c.CustomerBaseCode,
                Gender = c.Gender,
                DateOfBirth = c.DateOfBirth?.ToString("yyyy-MM-dd"),
                RangeAgeCode = c.RangeAgeCode,
                DriverLicenseNo = c.DriverLicenseNo,
                DistrictCode = c.DistrictCode,
                RepresentName = c.RepresentName,
                Position = c.Position,
                CusAccountBank = c.CusAccountBank
            }).ToList();
            return ([], dtos);
        }

        var dq = db.DlsDeals.AsNoTracking()
            .Include(d => d.Details)
            .Include(d => d.AttachFiles)
            .AsQueryable();

        dq = f.indexCmbSupportType switch
        {
            1 => dq.Where(d => d.CtmCareFlag == CarVinConst.Flag.Active || d.CtmCareUpdDate != null),
            2 => dq.Where(d => !string.IsNullOrEmpty(d.SalesType)),
            3 => dq.Where(d => d.DealDate != default),
            4 => dq.Where(d => d.AttachFiles.Any()),
            5 => dq.Where(d => d.Details.Any(x => !string.IsNullOrEmpty(x.PlateNo))),
            6 => dq.Where(d => d.FlagInitDeal == CarVinConst.Flag.Active || d.DealerCodeBuyer == null),
            _ => dq
        };

        if (!string.IsNullOrWhiteSpace(f.DealNo))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.DealNo);
            dq = dq.Where(d => EF.Functions.Like(d.DealNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.CtmCode))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.CtmCode);
            dq = dq.Where(d =>
                (d.CustomerCodeBuyer != null && EF.Functions.Like(d.CustomerCodeBuyer, pat, "\\")) ||
                (d.CustomerCodeHolder != null && EF.Functions.Like(d.CustomerCodeHolder, pat, "\\")) ||
                (d.CustomerCodeDriver != null && EF.Functions.Like(d.CustomerCodeDriver, pat, "\\")));
        }
        if (f.DateUpdFrom.HasValue)
        {
            var df = f.DateUpdFrom.Value.Date;
            dq = dq.Where(d => d.LogLUDateTime >= df);
        }
        if (f.DateUpdTo.HasValue)
        {
            var dt = f.DateUpdTo.Value.Date.AddDays(1).AddTicks(-1);
            dq = dq.Where(d => d.LogLUDateTime <= dt);
        }

        var deals = await dq.OrderByDescending(d => d.LogLUDateTime).AsNoTracking().ToListAsync();
        var dealDtos = deals.Select(d =>
        {
            var dtl = d.Details.FirstOrDefault();
            var att = d.AttachFiles.FirstOrDefault();
            return new DLS_UpdDto
            {
                DealNo = d.DealNo,
                UpdDTime = d.LogLUDateTime,
                UpdBy = d.LogLUBy,
                DealDate = d.DealDate,
                SalesType = d.SalesType,
                CustomerCodeBuyer = d.CustomerCodeBuyer,
                CustomerCodeHolder = d.CustomerCodeHolder,
                CustomerCodeDriver = d.CustomerCodeDriver,
                CtmCareFlag = d.CtmCareFlag,
                CtmCareUpdDate = d.CtmCareUpdDate,
                CtmCareUpdBy = d.CtmCareUpdBy,
                FlagDel = "0",
                LogLUDateTime = d.LogLUDateTime,
                LogLUBy = d.LogLUBy,
                Buyer_Name = d.BuyerName,
                Holder_Name = d.HolderName,
                Driver_Name = d.DriverName,
                DlsFileName = att?.DlsFileName ?? att?.FileName,
                CarId = dtl?.CarId,
                PlateNo = dtl?.PlateNo
            };
        }).ToList();
        return (dealDtos, []);
    }

    public async Task<RptBCSupportDealerSalesResult> SearchAsync(RptBCSupportDealerSalesSearchFilter filter)
    {
        var (deals, custs) = await QueryAsync(filter);
        return new RptBCSupportDealerSalesResult
        {
            SupportType = filter.indexCmbSupportType,
            Deals = TurboBWave1ReportHelper.PageList(deals, filter.PageIndex, filter.PageSize),
            Customers = TurboBWave1ReportHelper.PageList(custs, filter.PageIndex, filter.PageSize)
        };
    }

    public async Task<byte[]> ExportCsvAsync(RptBCSupportDealerSalesSearchFilter filter)
    {
        var (deals, custs) = await QueryAsync(filter);
        if (filter.indexCmbSupportType == 7)
        {
            return TurboBWave1ReportHelper.BuildCsv(custs,
                ("CustomerCode", r => r.CustomerCode),
                ("DealerCode", r => r.DealerCode),
                ("FullName", r => r.FullName),
                ("PhoneNo", r => r.PhoneNo),
                ("Address", r => r.Address),
                ("IDCardNo", r => r.IDCardNo),
                ("UpdDTime", r => r.UpdDTime),
                ("UpdBy", r => r.UpdBy));
        }
        return TurboBWave1ReportHelper.BuildCsv(deals,
            ("DealNo", r => r.DealNo),
            ("CarId", r => r.CarId),
            ("DealDate", r => r.DealDate),
            ("SalesType", r => r.SalesType),
            ("CustomerCodeBuyer", r => r.CustomerCodeBuyer),
            ("Buyer_Name", r => r.Buyer_Name),
            ("CtmCareFlag", r => r.CtmCareFlag),
            ("PlateNo", r => r.PlateNo),
            ("DlsFileName", r => r.DlsFileName),
            ("UpdDTime", r => r.UpdDTime),
            ("UpdBy", r => r.UpdBy));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 5. RptBLDenHanThanhToan — Báo cáo bảo lãnh đến hạn / quá hạn thanh toán
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptBLDenHanThanhToanService
{
    Task<PagedResult<Rpt_BLDenHanThanhToanDto>> SearchAsync(RptBLDenHanThanhToanSearchFilter filter);
    Task<PagedResult<Rpt_BLDenHanThanhToan_ChiTietDto>> SearchDetailAsync(RptBLDenHanThanhToanSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptBLDenHanThanhToanSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptBLDenHanThanhToanSearchFilter filter);
}

public class RptBLDenHanThanhToanService(AppDbContext db) : IRptBLDenHanThanhToanService
{
    private async Task<List<Rpt_BLDenHanThanhToan_ChiTietDto>> QueryDetailsAsync(RptBLDenHanThanhToanSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.TDate_From, f.TDate_To, TurboBWave1Errors.RptBLDenHanThanhToan_InvalidDate, "ngày bảo lãnh");

        var q = db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && d.GuaranteeDetailStatus == CarCarConst.Stage.Approved
                && d.Guarantee.BankCode != "TCGBANK"
                && d.Guarantee.BankCode != "DEALER");

        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var bc = f.BankCode.Trim();
            q = q.Where(d => d.Guarantee!.BankCode == bc);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.Guarantee!.DealerCode == dc);
        }
        if (f.TDate_From.HasValue)
        {
            var df = f.TDate_From.Value.Date;
            q = q.Where(d => (d.DateEnd ?? d.DateExpired) >= df);
        }
        if (f.TDate_To.HasValue)
        {
            var dt = f.TDate_To.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => (d.DateEnd ?? d.DateExpired) <= dt);
        }

        var list = await q.AsNoTracking().ToListAsync();
        var carIds = list.Select(x => x.CarId).Distinct().ToList();
        var vins = list.Where(x => x.VIN != null).Select(x => x.VIN!).Distinct().ToList();
        var cars = carIds.Count == 0
            ? new Dictionary<string, CarCar>()
            : await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId)).ToDictionaryAsync(c => c.CarId, c => c);
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>()
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);
        var pmtDtls = carIds.Count == 0
            ? []
            : await db.PmtPaymentDetails.AsNoTracking().Include(p => p.Payment)
                .Where(p => carIds.Contains(p.CarId) && p.Payment != null && (p.Payment.PaymentStatus == CarCarConst.Stage.Approved || p.Payment.PaymentStatus == CarCarConst.Stage.Finished))
                .ToListAsync();

        var today = DateTime.Today;
        var rows = new List<Rpt_BLDenHanThanhToan_ChiTietDto>();
        foreach (var d in list)
        {
            cars.TryGetValue(d.CarId, out var car);
            CarVin? cv = d.VIN != null && vinMap.TryGetValue(d.VIN, out var vf) ? vf : null;
            var carPmts = pmtDtls.Where(p => p.CarId == d.CarId).ToList();
            var price = d.UnitPriceActual > 0 ? d.UnitPriceActual : (car?.UnitPriceActual ?? 0m);
            var paidAll = Math.Max(carPmts.Sum(p => p.Amount), d.PMPDAmount_SumForGuarantee);
            var accumPct = car?.DutyCompletePercent > 0 ? car.DutyCompletePercent : (price > 0 ? Math.Round(paidAll * 100m / price, 2) : 0m);
            var pmtMax100 = carPmts.Where(p => p.Payment?.PaymentEndDate != null).Select(p => p.Payment!.PaymentEndDate).DefaultIfEmpty(car?.TotalCompletedDate).Max();

            if (f.ReportType == 1)
            {
                if (accumPct < 100m) continue;
                var endDt = (d.DateEnd ?? d.DateExpired).Date;
                if (pmtMax100.HasValue && pmtMax100.Value.Date < endDt) continue;
            }
            else
            {
                if (accumPct >= 100m) continue;
            }

            var endDate = (d.DateEnd ?? d.DateExpired).Date;
            var refDate = f.ReportType == 1 ? (pmtMax100?.Date ?? today) : today;
            var ngayCham = Math.Max(0, (int)(refDate - endDate).TotalDays);
            var remain = d.PMPDGuaranteeRemain > 0 ? d.PMPDGuaranteeRemain : Math.Max(0m, d.GuaranteeValue - d.PMPDAmount_SumForGuarantee);
            var amountTtc = f.ReportType == 1 ? paidAll : carPmts.Where(p => string.IsNullOrEmpty(p.GuaranteeNo)).Sum(p => p.Amount);

            rows.Add(new Rpt_BLDenHanThanhToan_ChiTietDto
            {
                AC_SPECDESCRIPTION = cv?.ActualSpec ?? d.SpecDescription ?? car?.SpecDescription,
                VIN = d.VIN,
                ENGINENO = cv?.EngineNo,
                CQNO = cv?.CQNo,
                CONO = cv?.CONo,
                TRANSPORTMINUTESNO = d.TransportMinutesNo,
                DEALERCODE = d.Guarantee!.DealerCode,
                DEALERNAME = d.Guarantee.DealerCode,
                GUARANTEENO = d.GuaranteeNo,
                DATEOPEN = d.Guarantee.DateOpen,
                DATEEXPIRED = d.DateExpired,
                BANKCODE = d.Guarantee.BankCode,
                BANKNAME = d.Guarantee.BankName ?? d.Guarantee.BankCode,
                BANKCODEMONITOR = d.Guarantee.BankCodeMonitor,
                DATESTART = d.DateStart,
                DATEEND = d.DateEnd,
                PAYMENTENDDATEMAX_100PT = pmtMax100,
                UNITPRICEACTUAL = d.UnitPriceActual,
                PERCENTGUARANTEE = d.GuaranteePercent,
                GUARANTEEVALUE = d.GuaranteeValue,
                GUARANTEEVALUENOPAYMENT = remain,
                PMPPERCENTACCUM = accumPct,
                NGAYCHAM = ngayCham,
                AMOUNTTOTAL_TTC = amountTtc,
                CARID = d.CarId
            });
        }
        return rows.OrderByDescending(x => x.NGAYCHAM).ToList();
    }

    public async Task<PagedResult<Rpt_BLDenHanThanhToanDto>> SearchAsync(RptBLDenHanThanhToanSearchFilter filter)
    {
        var details = await QueryDetailsAsync(filter);
        var grouped = details.GroupBy(d => new { d.BANKCODE, d.BANKNAME })
            .Select(g => new Rpt_BLDenHanThanhToanDto
            {
                BankCode = g.Key.BANKCODE,
                BankName = g.Key.BANKNAME,
                NgayCham_0 = g.Count(x => x.NGAYCHAM == 0),
                NgayCham_1_2 = g.Count(x => x.NGAYCHAM is >= 1 and <= 2),
                NgayCham_3_6 = g.Count(x => x.NGAYCHAM is >= 3 and <= 6),
                NgayCham_6 = g.Count(x => x.NGAYCHAM > 6),
                CountCarId = g.Count(),
                GuaranteeValueNoPayment = g.Sum(x => x.GUARANTEEVALUENOPAYMENT),
                SumAmountTotal_TTC = g.Sum(x => x.AMOUNTTOTAL_TTC)
            })
            .OrderByDescending(x => x.GuaranteeValueNoPayment)
            .ToList();
        return TurboBWave1ReportHelper.PageList(grouped, filter.PageIndex, filter.PageSize);
    }

    public async Task<PagedResult<Rpt_BLDenHanThanhToan_ChiTietDto>> SearchDetailAsync(RptBLDenHanThanhToanSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptBLDenHanThanhToanSearchFilter filter)
    {
        var summary = (await SearchAsync(new RptBLDenHanThanhToanSearchFilter
        {
            TDate_From = filter.TDate_From, TDate_To = filter.TDate_To, ReportType = filter.ReportType,
            BankCode = filter.BankCode, DealerCode = filter.DealerCode, PageIndex = 0, PageSize = 500
        })).Items;
        return TurboBWave1ReportHelper.BuildCsv(summary,
            ("BankCode", r => r.BankCode),
            ("BankName", r => r.BankName),
            ("NgayCham_0", r => r.NgayCham_0),
            ("NgayCham_1_2", r => r.NgayCham_1_2),
            ("NgayCham_3_6", r => r.NgayCham_3_6),
            ("NgayCham_6", r => r.NgayCham_6),
            ("CountCarId", r => r.CountCarId),
            ("GuaranteeValueNoPayment", r => r.GuaranteeValueNoPayment),
            ("SumAmountTotal_TTC", r => r.SumAmountTotal_TTC));
    }

    public async Task<byte[]> ExportDetailCsvAsync(RptBLDenHanThanhToanSearchFilter filter)
    {
        var rows = await QueryDetailsAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("BANKCODE", r => r.BANKCODE),
            ("BANKNAME", r => r.BANKNAME),
            ("DEALERCODE", r => r.DEALERCODE),
            ("GUARANTEENO", r => r.GUARANTEENO),
            ("CARID", r => r.CARID),
            ("VIN", r => r.VIN),
            ("DATEOPEN", r => r.DATEOPEN),
            ("DATEEND", r => r.DATEEND),
            ("DATEEXPIRED", r => r.DATEEXPIRED),
            ("GUARANTEEVALUE", r => r.GUARANTEEVALUE),
            ("GUARANTEEVALUENOPAYMENT", r => r.GUARANTEEVALUENOPAYMENT),
            ("NGAYCHAM", r => r.NGAYCHAM),
            ("AMOUNTTOTAL_TTC", r => r.AMOUNTTOTAL_TTC));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 6. RptBusinessPlanSummary — Báo cáo tổng hợp kế hoạch kinh doanh
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptBusinessPlanSummaryService
{
    Task<PagedResult<Rpt_BusinessPlan_SummaryDto>> SearchAsync(RptBusinessPlanSummarySearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptBusinessPlanSummarySearchFilter filter);
}

public class RptBusinessPlanSummaryService(AppDbContext db) : IRptBusinessPlanSummaryService
{
    private async Task<List<Rpt_BusinessPlan_SummaryDto>> QueryAsync(RptBusinessPlanSummarySearchFilter f)
    {
        if (string.IsNullOrWhiteSpace(f.YearPlan))
            throw new CarDomainException(TurboBWave1Errors.RptBusinessPlanSummary_InvalidYear, "Năm kế hoạch (YearPlan) không được rỗng.", 400);
        if (string.IsNullOrWhiteSpace(f.BusinessPlanStatus))
            throw new CarDomainException(TurboBWave1Errors.RptBusinessPlanSummary_InvalidStatus, "Trạng thái kế hoạch (BusinessPlanStatus) không được rỗng.", 400);
        TurboBWave1ReportHelper.ValidateDateRange(f.CreatedFrom, f.CreatedTo, TurboBWave1Errors.RptBusinessPlanSummary_InvalidYear, "ngày tạo BPL");

        var q = db.BplBusinessPlans.AsNoTracking().Include(b => b.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            q = q.Where(b => b.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.BusinessPlanStatus))
        {
            var st = f.BusinessPlanStatus.Trim();
            q = q.Where(b => b.BusinessPlanStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.Version))
        {
            var ver = f.Version.Trim();
            q = q.Where(b => b.Version == ver);
        }
        if (!string.IsNullOrWhiteSpace(f.YearPlan))
        {
            var yp = f.YearPlan.Trim();
            q = q.Where(b => b.YearPlan == yp);
        }
        if (f.TimesPlan.HasValue)
        {
            var tp = f.TimesPlan.Value;
            q = q.Where(b => b.TimesPlan == tp);
        }
        if (f.CreatedFrom.HasValue)
        {
            var df = f.CreatedFrom.Value.Date;
            q = q.Where(b => b.CreatedDTime >= df);
        }
        if (f.CreatedTo.HasValue)
        {
            var dt = f.CreatedTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(b => b.CreatedDTime <= dt);
        }

        var plans = await q.OrderBy(b => b.DealerCode).ThenBy(b => b.YearPlan).AsNoTracking().ToListAsync();
        var modelFilter = string.IsNullOrWhiteSpace(f.ModelCode) ? null : f.ModelCode.Trim();
        var rows = new List<Rpt_BusinessPlan_SummaryDto>();

        foreach (var p in plans)
        {
            foreach (var d in p.Details)
            {
                if (modelFilter != null && !string.Equals(d.ModelCode, modelFilter, StringComparison.OrdinalIgnoreCase)) continue;
                var rtlMonths = new[] { d.Rtl_QtyM1, d.Rtl_QtyM2, d.Rtl_QtyM3, d.Rtl_QtyM4, d.Rtl_QtyM5, d.Rtl_QtyM6, d.Rtl_QtyM7, d.Rtl_QtyM8, d.Rtl_QtyM9, d.Rtl_QtyM10, d.Rtl_QtyM11, d.Rtl_QtyM12 };
                var ordMonths = new[] { d.Ord_QtyM1, d.Ord_QtyM2, d.Ord_QtyM3, d.Ord_QtyM4, d.Ord_QtyM5, d.Ord_QtyM6, d.Ord_QtyM7, d.Ord_QtyM8, d.Ord_QtyM9, d.Ord_QtyM10, d.Ord_QtyM11, d.Ord_QtyM12 };
                var boMonths = new[] { d.BO_QtyM1, d.BO_QtyM2, d.BO_QtyM3, d.BO_QtyM4, d.BO_QtyM5, d.BO_QtyM6, d.BO_QtyM7, d.BO_QtyM8, d.BO_QtyM9, d.BO_QtyM10, d.BO_QtyM11, d.BO_QtyM12 };
                for (int m = 0; m < 12; m++)
                {
                    var monthLabel = $"{p.YearPlan}-{(m + 1):D2}";
                    if (rtlMonths[m] != 0)
                    {
                        rows.Add(new Rpt_BusinessPlan_SummaryDto
                        {
                            PlanType = "RETAIL",
                            mcm_ModelCode = d.ModelCode,
                            mcm_ModelName = d.ModelName ?? d.ModelCode,
                            AreaCodeDealer = p.AreaNameDealer,
                            AreaNameDealer = p.AreaNameDealer,
                            HTCStaffInCharge = p.HTCStaffInCharge,
                            BusinessPlanStatus = p.BusinessPlanStatus,
                            md_DealerCode = p.DealerCode,
                            md_DealerName = p.DealerName ?? p.DealerCode,
                            ModelCode = d.ModelCode,
                            MonthPlan = monthLabel,
                            QtyMonth = rtlMonths[m]
                        });
                    }
                    if (ordMonths[m] != 0)
                    {
                        rows.Add(new Rpt_BusinessPlan_SummaryDto
                        {
                            PlanType = "ORDER",
                            mcm_ModelCode = d.ModelCode,
                            mcm_ModelName = d.ModelName ?? d.ModelCode,
                            AreaCodeDealer = p.AreaNameDealer,
                            AreaNameDealer = p.AreaNameDealer,
                            HTCStaffInCharge = p.HTCStaffInCharge,
                            BusinessPlanStatus = p.BusinessPlanStatus,
                            md_DealerCode = p.DealerCode,
                            md_DealerName = p.DealerName ?? p.DealerCode,
                            ModelCode = d.ModelCode,
                            MonthPlan = monthLabel,
                            QtyMonth = ordMonths[m]
                        });
                    }
                    if (boMonths[m] != 0)
                    {
                        rows.Add(new Rpt_BusinessPlan_SummaryDto
                        {
                            PlanType = "BO",
                            mcm_ModelCode = d.ModelCode,
                            mcm_ModelName = d.ModelName ?? d.ModelCode,
                            AreaCodeDealer = p.AreaNameDealer,
                            AreaNameDealer = p.AreaNameDealer,
                            HTCStaffInCharge = p.HTCStaffInCharge,
                            BusinessPlanStatus = p.BusinessPlanStatus,
                            md_DealerCode = p.DealerCode,
                            md_DealerName = p.DealerName ?? p.DealerCode,
                            ModelCode = d.ModelCode,
                            MonthPlan = monthLabel,
                            QtyMonth = boMonths[m]
                        });
                    }
                }
            }
        }
        return rows;
    }

    public async Task<PagedResult<Rpt_BusinessPlan_SummaryDto>> SearchAsync(RptBusinessPlanSummarySearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptBusinessPlanSummarySearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("PlanType", r => r.PlanType),
            ("md_DealerCode", r => r.md_DealerCode),
            ("md_DealerName", r => r.md_DealerName),
            ("ModelCode", r => r.ModelCode),
            ("mcm_ModelName", r => r.mcm_ModelName),
            ("BusinessPlanStatus", r => r.BusinessPlanStatus),
            ("MonthPlan", r => r.MonthPlan),
            ("QtyMonth", r => r.QtyMonth),
            ("AreaNameDealer", r => r.AreaNameDealer),
            ("HTCStaffInCharge", r => r.HTCStaffInCharge));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 7. RptCarAllocationByArea — Báo cáo phân bổ xe theo khu vực (MB/MT/MN)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptCarAllocationByAreaService
{
    Task<PagedResult<Rpt_CarAllocationByAreaDto>> SearchAsync(RptCarAllocationByAreaSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptCarAllocationByAreaSearchFilter filter);
}

public class RptCarAllocationByAreaService(AppDbContext db) : IRptCarAllocationByAreaService
{
    private async Task<List<Rpt_CarAllocationByAreaDto>> QueryAsync(RptCarAllocationByAreaSearchFilter f)
    {
        if (string.IsNullOrWhiteSpace(f.ReportMonth))
            throw new CarDomainException(TurboBWave1Errors.RptCarAllocationByArea_ReportMonthNull, "Tháng báo cáo (ReportMonth) không được rỗng.", 400);

        var normMonth = TurboBWave1ReportHelper.NormalizeMonth(f.ReportMonth, TurboBWave1Errors.RptCarAllocationByArea_Get);
        var cq = db.CarCars.AsNoTracking().Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelType == CarCarConst.CancelType.NONE);
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            cq = cq.Where(c => c.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            cq = cq.Where(c => c.SpecCode == sc);
        }

        var targetYear = int.Parse(normMonth[..4]);
        var cars = await cq.Where(c => c.OrderMonth == null || c.OrderMonth == normMonth || c.CreatedDate.Year == targetYear).AsNoTracking().ToListAsync();
        var soCodes = cars.Where(c => !string.IsNullOrWhiteSpace(c.SOCode)).Select(c => c.SOCode!).Distinct().ToList();
        var soMap = soCodes.Count == 0
            ? new Dictionary<string, OrdSalesOrderRoot>()
            : await db.OrdSalesOrderRoots.AsNoTracking().Where(s => soCodes.Contains(s.SORCode)).ToDictionaryAsync(s => s.SORCode, s => s);

        var freeVins = await db.CarVins.AsNoTracking().ToListAsync();
        var mappedVinSet = (await db.CarCars.AsNoTracking()
                .Where(c => !string.IsNullOrEmpty(c.VIN))
                .Select(c => c.VIN!)
                .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        static string MapAreaBucket(string? area)
        {
            var u = (area ?? "").ToUpperInvariant();
            if (u.Contains("MT") || u.Contains("TRUNG")) return "MT";
            if (u.Contains("MN") || u.Contains("NAM")) return "MN";
            return "MB";
        }

        return cars.GroupBy(c => new { c.ModelCode, c.SpecCode })
            .Select(g =>
            {
                int mapMb = 0, mapMt = 0, mapMn = 0, pbMb = 0, pbMt = 0, pbMn = 0;
                foreach (var c in g)
                {
                    var area = c.SOCode != null && soMap.TryGetValue(c.SOCode, out var so) ? so.AreaCode : c.MapByAreaRootCode;
                    var bucket = MapAreaBucket(area);
                    var isMapped = c.FlagMapVIN == CarVinConst.Flag.Active;
                    if (bucket == "MT") { pbMt++; if (isMapped) mapMt++; }
                    else if (bucket == "MN") { pbMn++; if (isMapped) mapMn++; }
                    else { pbMb++; if (isMapped) mapMb++; }
                }
                var stockHt = freeVins.Count(v => v.SpecCode == g.Key.SpecCode && !mappedVinSet.Contains(v.VIN));
                var slMap = mapMb + mapMt + mapMn;
                return new Rpt_CarAllocationByAreaDto
                {
                    RPTDATE = normMonth,
                    MODELCODE = g.Key.ModelCode,
                    MODELNAME = g.Key.ModelCode,
                    SPECCODE = g.Key.SpecCode,
                    SPECDESCRIPTION = g.First().SpecDescription,
                    SLMAPVINAREAMB = mapMb,
                    SLMAPVINAREAMT = mapMt,
                    SLMAPVINAREAMN = mapMn,
                    SLXEPHANBOMB = pbMb,
                    SLXEPHANBOMT = pbMt,
                    SLXEPHANBOMN = pbMn,
                    SLXECONTHIEUMB = pbMb - mapMb,
                    SLXECONTHIEUMT = pbMt - mapMt,
                    SLXECONTHIEUMN = pbMn - mapMn,
                    SLMAPVIN = slMap,
                    SLTONKHOHT = stockHt,
                    SLTONG = slMap + stockHt
                };
            })
            .OrderBy(x => x.MODELCODE).ThenBy(x => x.SPECCODE)
            .ToList();
    }

    public async Task<PagedResult<Rpt_CarAllocationByAreaDto>> SearchAsync(RptCarAllocationByAreaSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptCarAllocationByAreaSearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("RPTDATE", r => r.RPTDATE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("SLMAPVINAREAMB", r => r.SLMAPVINAREAMB),
            ("SLMAPVINAREAMT", r => r.SLMAPVINAREAMT),
            ("SLMAPVINAREAMN", r => r.SLMAPVINAREAMN),
            ("SLXEPHANBOMB", r => r.SLXEPHANBOMB),
            ("SLXEPHANBOMT", r => r.SLXEPHANBOMT),
            ("SLXEPHANBOMN", r => r.SLXEPHANBOMN),
            ("SLXECONTHIEUMB", r => r.SLXECONTHIEUMB),
            ("SLXECONTHIEUMT", r => r.SLXECONTHIEUMT),
            ("SLXECONTHIEUMN", r => r.SLXECONTHIEUMN),
            ("SLMAPVIN", r => r.SLMAPVIN),
            ("SLTONKHOHT", r => r.SLTONKHOHT),
            ("SLTONG", r => r.SLTONG));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 8. RptCarColorChangeHistory — Báo cáo lịch sử đổi màu xe
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptCarColorChangeHistoryService
{
    Task<PagedResult<Rpt_CarColorChangeHistoryDto>> SearchAsync(RptCarColorChangeHistorySearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptCarColorChangeHistorySearchFilter filter);
}

public class RptCarColorChangeHistoryService(AppDbContext db) : IRptCarColorChangeHistoryService
{
    private async Task<List<Rpt_CarColorChangeHistoryDto>> QueryAsync(RptCarColorChangeHistorySearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.ChangeDateFrom, f.ChangeDateTo, TurboBWave1Errors.RptCarColorChangeHistory_Get, "ngày đổi màu");

        var q = db.CarCars.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.CarID))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.CarID);
            q = q.Where(c => EF.Functions.Like(c.CarId, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.SOCode);
            q = q.Where(c => c.SOCode != null && EF.Functions.Like(c.SOCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (f.ChangeDateFrom.HasValue)
        {
            var df = f.ChangeDateFrom.Value.Date;
            q = q.Where(c => c.LogLUDateTime >= df);
        }
        if (f.ChangeDateTo.HasValue)
        {
            var dt = f.ChangeDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.LogLUDateTime <= dt);
        }

        var cars = await q.OrderByDescending(c => c.LogLUDateTime).AsNoTracking().ToListAsync();
        var vins = cars.Where(c => !string.IsNullOrWhiteSpace(c.VIN)).Select(c => c.VIN!).Distinct().ToList();
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>()
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);

        var soCodes = cars.Where(c => !string.IsNullOrWhiteSpace(c.SOCode)).Select(c => c.SOCode!).Distinct().ToList();
        var soDtls = soCodes.Count == 0
            ? []
            : await db.OrdSalesOrderRootDetails.AsNoTracking().Where(d => soCodes.Contains(d.SORCode)).ToListAsync();

        var rows = new List<Rpt_CarColorChangeHistoryDto>();
        foreach (var c in cars)
        {
            CarVin? cv = c.VIN != null && vinMap.TryGetValue(c.VIN, out var vf) ? vf : null;
            var soDtl = soDtls.FirstOrDefault(s => s.SORCode == c.SOCode && s.SpecCode == c.SpecCode);
            var oldColor = soDtl?.ColorCode ?? cv?.ColorCode ?? c.ColorCode;
            var newColor = c.ColorCode ?? cv?.ColorCode;
            if (string.Equals(oldColor, newColor, StringComparison.OrdinalIgnoreCase)) continue;
            rows.Add(new Rpt_CarColorChangeHistoryDto
            {
                CARID = c.CarId,
                SOCODE = c.SOCode,
                MODELCODE = c.ModelCode,
                SPECCODE = c.SpecCode,
                CHANGEDATE = c.LogLUDateTime,
                DEALERCODE = c.DealerCode,
                OLDCOLORCODE = oldColor,
                CHANGEBY = c.LogLUBy ?? c.CreatedBy,
                NEWCOLORCODE = newColor,
                LOGLUDATETIME = c.LogLUDateTime,
                LOGLUBY = c.LogLUBy,
                NEWCOLORNAME = newColor,
                OLDCOLORNAME = oldColor,
                MODELNAME = soDtl?.ModelName ?? c.ModelCode,
                OCNDESCRIPTION = soDtl?.OCNDescription,
                SPECDESCRIPTION = c.SpecDescription
            });
        }
        return rows;
    }

    public async Task<PagedResult<Rpt_CarColorChangeHistoryDto>> SearchAsync(RptCarColorChangeHistorySearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptCarColorChangeHistorySearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("CARID", r => r.CARID),
            ("SOCODE", r => r.SOCODE),
            ("DEALERCODE", r => r.DEALERCODE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("OLDCOLORCODE", r => r.OLDCOLORCODE),
            ("NEWCOLORCODE", r => r.NEWCOLORCODE),
            ("CHANGEDATE", r => r.CHANGEDATE),
            ("CHANGEBY", r => r.CHANGEBY));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 9. RptCarDeliveryOrderExpect — Báo cáo xe dự kiến có Lệnh xuất xe
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptCarDeliveryOrderExpectService
{
    Task<PagedResult<Rpt_CarDeliveryOrderExpectDto>> SearchAsync(RptCarDeliveryOrderExpectSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptCarDeliveryOrderExpectSearchFilter filter);
}

public class RptCarDeliveryOrderExpectService(AppDbContext db) : IRptCarDeliveryOrderExpectService
{
    private async Task<List<Rpt_CarDeliveryOrderExpectDto>> QueryAsync(RptCarDeliveryOrderExpectSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave1Errors.RptCarDeliveryOrderExpect_Get, "ngày dự kiến LXX");

        var q = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                && c.CarCancelType == CarCarConst.CancelType.NONE
                && c.VIN != null
                && c.FlagCarDeliveryOrder == CarVinConst.Flag.Inactive
                && c.DeliveryStatus != CarCarConst.Stage.Approved);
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
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }
        if (f.FlagTTCoc == "1")
            q = q.Where(c => c.TTCStatus == "1" || c.PaymentStatus == CarCarConst.Stage.Approved);
        else if (f.FlagTTCoc == "0")
            q = q.Where(c => c.TTCStatus == "0");
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            q = q.Where(c => (c.DepositDutyEndDate ?? c.CreatedDate) >= df);
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => (c.DepositDutyEndDate ?? c.CreatedDate) <= dt);
        }

        var cars = await q.OrderBy(c => c.DepositDutyEndDate ?? c.CreatedDate).AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToList();
        var vins = cars.Where(c => c.VIN != null).Select(c => c.VIN!).Distinct().ToList();

        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>()
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);
        var grtMap = carIds.Count == 0
            ? new Dictionary<string, PmtGuaranteeDetail>()
            : (await db.PmtGuaranteeDetails.AsNoTracking().Include(g => g.Guarantee).Where(g => carIds.Contains(g.CarId)).ToListAsync())
              .GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.First());
        var pmtTotals = carIds.Count == 0
            ? new Dictionary<string, decimal>()
            : (await db.PmtPaymentDetails.AsNoTracking().Where(p => carIds.Contains(p.CarId)).ToListAsync())
              .GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));
        var dlvMap = carIds.Count == 0
            ? new Dictionary<string, CarDeliveryOrderDetail>()
            : (await db.CarDeliveryOrderDetails.AsNoTracking().Where(d => carIds.Contains(d.CarId)).ToListAsync())
              .GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.First());
        var invMap = carIds.Count == 0
            ? new Dictionary<string, string>()
            : (await db.CarInvoiceListDetails.AsNoTracking().Where(i => carIds.Contains(i.CarId)).ToListAsync())
              .GroupBy(i => i.CarId).ToDictionary(g => g.Key, g => g.First().InvoiceNo);

        return cars.Select(c =>
        {
            CarVin? cv = c.VIN != null && vinMap.TryGetValue(c.VIN, out var vf) ? vf : null;
            grtMap.TryGetValue(c.CarId, out var grt);
            var pmtTotal = pmtTotals.TryGetValue(c.CarId, out var pv) ? pv : 0m;
            dlvMap.TryGetValue(c.CarId, out var dlv);
            invMap.TryGetValue(c.CarId, out var invNo);
            var price = c.UnitPriceActual > 0 ? c.UnitPriceActual : 1m;
            var grtVal = grt?.GuaranteeValue ?? 0m;
            var grtPct = Math.Round(grtVal * 100m / price, 2);
            var pmtPct = Math.Round(pmtTotal * 100m / price, 2);
            var dutyPct = c.DutyCompletePercent > 0 ? c.DutyCompletePercent : Math.Min(100m, grtPct + pmtPct);

            return new Rpt_CarDeliveryOrderExpectDto
            {
                CARID = c.CarId,
                SOCODE = c.SOCode,
                SPECCODE = c.SpecCode,
                MODELCODE = c.ModelCode,
                COLORCODE = c.ColorCode,
                DEALERCODE = c.DealerCode,
                WORKORDERNOTEMP = c.WorkOrderNoTemp,
                UNITPRICEINIT = c.UnitPriceInit,
                UNITPRICEACTUAL = c.UnitPriceActual,
                PAYMENTSTATUS = c.PaymentStatus,
                DELIVERYSTATUS = c.DeliveryStatus,
                MAPVINRANKING = c.MapVINRanking,
                FLAGALLOWCHANGEVIN = c.FlagAllowChangeVIN,
                FLAGACTIVE = c.FlagActive,
                CREATEDDATE = c.CreatedDate,
                CREATEDBY = c.CreatedBy,
                VIN = c.VIN,
                MAPVINDATE = c.MapVINDate,
                MAPVINBY = c.MapVINBy,
                CARCANCELTYPE = c.CarCancelType,
                LOGLUDATETIME = c.LogLUDateTime,
                LOGLUBY = c.LogLUBy,
                TTCSTATUS = c.TTCStatus,
                CPTCSTATUS = c.CPTCStatus,
                MAPVINTYPE = c.MapVINType,
                MAPVINSTORAGE = c.MapVINStorage,
                FLAGDEALERCONTRACTDMS40 = c.FlagDealerContractDMS40,
                DLRCTRNO = c.DlrCtrNo,
                FLAGTESTCAR = c.FlagTestCar,
                ATMVTYPE = c.ATMVType,
                ATMVNO = c.ATMVNo,
                ROOTSPEC = c.RootSpec,
                TINVOICEPRICE = c.TInvoicePrice,
                FLAGINVOICEADJ = c.FlagInvoiceAdj,
                COLORCODEROOT = c.ColorCode,
                FLAGMAPVIN = c.FlagMapVIN,
                FLAGEARLYCANCEL = c.FlagEarlyCancel,
                FLAGISHTC = c.FlagisHTC,
                MAPBYAREAROOTCODE = c.MapByAreaRootCode,
                FLAGCARDELIVERYORDER = c.FlagCarDeliveryOrder,
                OSOSOCODE = c.SOCode,
                OSODAPPROVEDDATE = c.ApprovedDate,
                OSODDEPOSITDUTYENDDATE = c.DepositDutyEndDate,
                MCSSPECCODE = c.SpecCode,
                MCSSPECDESCRIPTION = c.SpecDescription,
                MCCCOLORCODE = c.ColorCode,
                CVMODELCODE = cv?.ModelCode,
                CVACTUALSPEC = cv?.ActualSpec,
                CVVIN = cv?.VIN,
                CVCOLORCODE = cv?.ColorCode,
                CVSTORAGECODECURRENT = cv?.StorageCodeCurrent,
                CVSTOREDATE = cv?.StoreDate,
                CVCQSTARTDATE = cv?.CQStartDate,
                CVCQEXPECTEDDATE = cv?.CQExpectedDate,
                CVCQENDDATE = cv?.CQEndDate,
                CVCODATE = cv?.CODate,
                CVDOCUMENTSSTATUS = cv?.DocumentsStatus,
                CVDOCDELIVERYREQDATE = cv?.DocDeliveryReqDate,
                CVTAXPAYMENTDATE = cv?.TaxPaymentDate,
                CVMORTAGEENDDATE = cv?.MortageEndDate,
                PMGBANKGUARANTEENO = grt?.Guarantee?.BankGuaranteeNo,
                PMGBANKCODE = grt?.Guarantee?.BankCode,
                PMGGUARANTEESTATUS = grt?.Guarantee?.GuaranteeStatus,
                PMGDATEOPEN = grt?.Guarantee?.DateOpen,
                PMGDGUARANTEENO = grt?.GuaranteeNo,
                PMGDGUARANTEEVALUE = grtVal,
                PMGDGUARANTEEVALUEORG = grt?.GuaranteeValueOrg ?? 0m,
                PMGDGUARANTEEDETAILSTATUS = grt?.GuaranteeDetailStatus,
                PMGDDATESTART = grt?.DateStart,
                PMGDDATEEND = grt?.DateEnd,
                CDODSTORAGECODE = dlv?.StorageCode,
                CDODDELIVERYSTARTDATE = dlv?.DeliveryStartDate,
                CDODDELIVERYOUTDATE = dlv?.DeliveryOutDate,
                CDODDELIVERYENDDATE = dlv?.DeliveryEndDate,
                MDDEALERCODE = c.DealerCode,
                MDDEALERNAME = c.DealerCode,
                CDOEXPECTEDDATEDF = dlv?.DeliveryExpectedDate ?? c.DepositDutyEndDate,
                CDOEXPECTEDDATEPM = c.DepositDutyEndDate,
                PMPDAMOUNTTOTAL = pmtTotal,
                DUTYCOMPLETEDDATE = c.TotalCompletedDate,
                CILDINVOICENO = invNo,
                DUTYCOMPLETEDDATETTC_TTBL = c.TotalCompletedDate,
                PMPDAMOUNTTOTAL_GUARANTEE = grtVal,
                PAYMENT_DEPOSIT_PERCENT = pmtPct,
                GRT_PERCENT = grtPct,
                DUTYCOMPLETED_PERCENT = dutyPct,
                DUTYCOMPLETED_PERCENT_AF = dutyPct,
                GRT_PAYMENT_LEFT = Math.Max(0m, c.UnitPriceActual - pmtTotal - grtVal)
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_CarDeliveryOrderExpectDto>> SearchAsync(RptCarDeliveryOrderExpectSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptCarDeliveryOrderExpectSearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("CARID", r => r.CARID),
            ("VIN", r => r.VIN),
            ("DEALERCODE", r => r.DEALERCODE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("MCSSPECDESCRIPTION", r => r.MCSSPECDESCRIPTION),
            ("UNITPRICEACTUAL", r => r.UNITPRICEACTUAL),
            ("PMPDAMOUNTTOTAL", r => r.PMPDAMOUNTTOTAL),
            ("PMGDGUARANTEEVALUE", r => r.PMGDGUARANTEEVALUE),
            ("PAYMENT_DEPOSIT_PERCENT", r => r.PAYMENT_DEPOSIT_PERCENT),
            ("GRT_PERCENT", r => r.GRT_PERCENT),
            ("DUTYCOMPLETED_PERCENT", r => r.DUTYCOMPLETED_PERCENT),
            ("CDOEXPECTEDDATEDF", r => r.CDOEXPECTEDDATEDF),
            ("PAYMENTSTATUS", r => r.PAYMENTSTATUS));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 10. RptCarDeliveryOutButNotDutyComplete — Xe đã xuất kho chưa hoàn thành NV
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptCarDeliveryOutButNotDutyCompleteService
{
    Task<PagedResult<RptCarDeliveryOut_ButNotDutyComplete_SummaryDto>> SearchAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter);
    Task<PagedResult<RptCarDeliveryOut_ButNotDutyComplete_DetailDto>> SearchDetailAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter);
}

public class RptCarDeliveryOutButNotDutyCompleteService(AppDbContext db) : IRptCarDeliveryOutButNotDutyCompleteService
{
    private async Task<List<RptCarDeliveryOut_ButNotDutyComplete_DetailDto>> QueryDetailsAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter f)
    {
        var rtype = string.IsNullOrWhiteSpace(f.ReportType) ? "Spec" : f.ReportType.Trim();
        if (!string.Equals(rtype, "Spec", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(rtype, "Dealer", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(TurboBWave1Errors.RptCarDeliveryOutNotDuty_InvalidGroup, $"ReportType '{f.ReportType}' không hợp lệ (chỉ Spec hoặc Dealer).", 400);

        TurboBWave1ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave1Errors.RptCarDeliveryOutNotDuty_Get, "ngày xuất kho");

        var q = db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOutDate != null);

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.DeliveryOrder != null && d.DeliveryOrder.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            q = q.Where(d => d.SpecCode == sc);
        }
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            q = q.Where(d => d.DeliveryOutDate >= df);
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.DeliveryOutDate <= dt);
        }

        var dlvs = await q.AsNoTracking().ToListAsync();
        var carIds = dlvs.Select(d => d.CarId).Distinct().ToList();
        var cars = carIds.Count == 0
            ? new Dictionary<string, CarCar>()
            : await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId)).ToDictionaryAsync(c => c.CarId, c => c);

        var today = DateTime.Today;
        var list = new List<RptCarDeliveryOut_ButNotDutyComplete_DetailDto>();
        foreach (var d in dlvs)
        {
            cars.TryGetValue(d.CarId, out var car);
            var pct = car?.DutyCompletePercent ?? (d.PaymentPercent + d.GuaranteePercent);
            if (pct >= 100m) continue;

            var days = Math.Max(1, (int)(today - d.DeliveryOutDate!.Value.Date).TotalDays);
            list.Add(new RptCarDeliveryOut_ButNotDutyComplete_DetailDto
            {
                CARID = d.CarId,
                SOCODE = car?.SOCode ?? d.OSOSOCode,
                SPECCODE = car?.SpecCode ?? d.SpecCode,
                MODELCODE = car?.ModelCode ?? d.ModelCode,
                COLORCODE = car?.ColorCode ?? d.ColorCode,
                DEALERCODE = car?.DealerCode ?? d.DeliveryOrder?.DealerCode,
                UNITPRICEINIT = car?.UnitPriceInit ?? d.UnitPriceActual,
                UNITPRICEACTUAL = car?.UnitPriceActual ?? d.UnitPriceActual,
                PAYMENTSTATUS = car?.PaymentStatus,
                DELIVERYSTATUS = car?.DeliveryStatus,
                FLAGACTIVE = car?.FlagActive ?? "1",
                CREATEDDATE = car?.CreatedDate ?? d.DeliveryOrder?.CreatedDate,
                VIN = car?.VIN ?? d.DeliveryVIN,
                FLAGMAPVIN = car?.FlagMapVIN,
                FLAGISHTC = car?.FlagisHTC,
                FLAGCARDELIVERYORDER = car?.FlagCarDeliveryOrder ?? "1",
                DLRCTRNO = car?.DlrCtrNo,
                DUTYCOMPLETEDAMOUNT = Math.Round((car?.UnitPriceActual ?? d.UnitPriceActual) * pct / 100m, 2),
                DUTYCOMPLETEDPERCENT = pct,
                MCSSPECCODE = d.SpecCode,
                MCSSPECDESCRIPTION = car?.SpecDescription ?? d.SpecDescription,
                CCDEALERCODE = car?.DealerCode ?? d.DeliveryOrder?.DealerCode,
                CCDEALERNAME = d.DeliveryOrder?.md_DealerName ?? car?.DealerCode,
                DELIVERYOUTDATE = d.DeliveryOutDate,
                TYPE1_15 = days is >= 1 and <= 15 ? 1 : 0,
                TYPE16_30 = days is >= 16 and <= 30 ? 1 : 0,
                TYPE31_60 = days is >= 31 and <= 60 ? 1 : 0,
                TYPE61_180 = days is >= 61 and <= 180 ? 1 : 0,
                TYPE181_360 = days is >= 181 and <= 360 ? 1 : 0,
                TYPE361 = days > 360 ? 1 : 0,
                DepositDutyEndDate = car?.DepositDutyEndDate,
                GrtEndDate = car?.GrtEndDate,
                FlagPmtDelayDone = car?.FlagPmtDelayDone
            });
        }
        return list.OrderByDescending(x => x.DELIVERYOUTDATE).ToList();
    }

    public async Task<PagedResult<RptCarDeliveryOut_ButNotDutyComplete_SummaryDto>> SearchAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
    {
        var details = await QueryDetailsAsync(filter);
        var byDealer = string.Equals(filter.ReportType, "Dealer", StringComparison.OrdinalIgnoreCase);

        var grouped = byDealer
            ? details.GroupBy(d => new { Key = d.CCDEALERCODE ?? "", Name = d.CCDEALERNAME ?? d.CCDEALERCODE })
                .Select(g => new RptCarDeliveryOut_ButNotDutyComplete_SummaryDto
                {
                    GroupKey = g.Key.Key,
                    DEALERCODE = g.Key.Key,
                    DEALERNAME = g.Key.Name,
                    SUM1_15 = g.Sum(x => x.TYPE1_15),
                    SUM16_30 = g.Sum(x => x.TYPE16_30),
                    SUM31_60 = g.Sum(x => x.TYPE31_60),
                    SUM61_180 = g.Sum(x => x.TYPE61_180),
                    SUM181_360 = g.Sum(x => x.TYPE181_360),
                    SUM361 = g.Sum(x => x.TYPE361),
                    TOTALCAR = g.Count()
                }).ToList()
            : details.GroupBy(d => new { Key = d.MCSSPECCODE ?? d.SPECCODE ?? "", Name = d.MCSSPECDESCRIPTION })
                .Select(g => new RptCarDeliveryOut_ButNotDutyComplete_SummaryDto
                {
                    GroupKey = g.Key.Key,
                    SPECCODE = g.Key.Key,
                    SPECDESCRIPTION = g.Key.Name,
                    SUM1_15 = g.Sum(x => x.TYPE1_15),
                    SUM16_30 = g.Sum(x => x.TYPE16_30),
                    SUM31_60 = g.Sum(x => x.TYPE31_60),
                    SUM61_180 = g.Sum(x => x.TYPE61_180),
                    SUM181_360 = g.Sum(x => x.TYPE181_360),
                    SUM361 = g.Sum(x => x.TYPE361),
                    TOTALCAR = g.Count()
                }).ToList();

        return TurboBWave1ReportHelper.PageList(grouped.OrderByDescending(x => x.TOTALCAR).ToList(), filter.PageIndex, filter.PageSize);
    }

    public async Task<PagedResult<RptCarDeliveryOut_ButNotDutyComplete_DetailDto>> SearchDetailAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
    {
        var summary = (await SearchAsync(new RptCarDeliveryOutButNotDutyCompleteSearchFilter
        {
            ReportType = filter.ReportType, DateFrom = filter.DateFrom, DateTo = filter.DateTo,
            DealerCode = filter.DealerCode, SpecCode = filter.SpecCode, PageIndex = 0, PageSize = 500
        })).Items;
        return TurboBWave1ReportHelper.BuildCsv(summary,
            ("GroupKey", r => r.GroupKey),
            ("SPECCODE", r => r.SPECCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("DEALERCODE", r => r.DEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("SUM1_15", r => r.SUM1_15),
            ("SUM16_30", r => r.SUM16_30),
            ("SUM31_60", r => r.SUM31_60),
            ("SUM61_180", r => r.SUM61_180),
            ("SUM181_360", r => r.SUM181_360),
            ("SUM361", r => r.SUM361),
            ("TOTALCAR", r => r.TOTALCAR));
    }

    public async Task<byte[]> ExportDetailCsvAsync(RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
    {
        var rows = await QueryDetailsAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("CARID", r => r.CARID),
            ("VIN", r => r.VIN),
            ("CCDEALERCODE", r => r.CCDEALERCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("MCSSPECDESCRIPTION", r => r.MCSSPECDESCRIPTION),
            ("DELIVERYOUTDATE", r => r.DELIVERYOUTDATE),
            ("UNITPRICEACTUAL", r => r.UNITPRICEACTUAL),
            ("DUTYCOMPLETEDPERCENT", r => r.DUTYCOMPLETEDPERCENT),
            ("DepositDutyEndDate", r => r.DepositDutyEndDate),
            ("GrtEndDate", r => r.GrtEndDate));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 11. RptCompletedCarMonthly — Báo cáo xe hoàn thành nghĩa vụ theo tháng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptCompletedCarMonthlyService
{
    Task<PagedResult<Rpt_CompletedCarMonthlyDto>> SearchAsync(RptCompletedCarMonthlySearchFilter filter, bool requireAtLeastOneFilter = true);
    Task<byte[]> ExportCsvAsync(RptCompletedCarMonthlySearchFilter filter, bool requireAtLeastOneFilter = true);
    Task<int> PerformMonthlySnapshotAsync(string periodMonth);
}

public class RptCompletedCarMonthlyService(AppDbContext db) : IRptCompletedCarMonthlyService
{
    private async Task<List<Rpt_CompletedCarMonthlyDto>> QueryAsync(RptCompletedCarMonthlySearchFilter f, bool requireAtLeastOneFilter)
    {
        var normMonth = TurboBWave1ReportHelper.NormalizeMonth(f.PeriodMonth, TurboBWave1Errors.RptCompletedCarMonthly_Get);
        var dc = string.IsNullOrWhiteSpace(f.DealerCode) ? null : f.DealerCode.Trim();

        if (requireAtLeastOneFilter && string.IsNullOrEmpty(normMonth) && string.IsNullOrEmpty(dc))
            throw new CarDomainException(TurboBWave1Errors.RptCompletedCarMonthly_InputEmpty, "Cần nhập ít nhất Tháng (PeriodMonth) hoặc Mã đại lý (DealerCode).", 400);

        var q = db.CarCars.AsNoTracking().Where(c =>
            c.DutyCompletePercent >= 100m
            || c.TotalCompletedDate != null
            || (c.FlagActive == CarVinConst.Flag.Inactive && c.CarCancelDate != null));
        if (!string.IsNullOrEmpty(dc))
            q = q.Where(c => c.DealerCode == dc);
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }
        if (!string.IsNullOrEmpty(normMonth))
        {
            var start = DateTime.ParseExact(normMonth + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var end = start.AddMonths(1);
            q = q.Where(c =>
                ((c.TotalCompletedDate ?? c.CreatedDate) >= start && (c.TotalCompletedDate ?? c.CreatedDate) < end)
                || (c.FlagActive == CarVinConst.Flag.Inactive && c.CarCancelDate != null && c.CarCancelDate >= start && c.CarCancelDate < end));
        }

        var cars = await q.OrderByDescending(c => c.TotalCompletedDate ?? c.CarCancelDate ?? c.LogLUDateTime).AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToList();
        var grtMap = carIds.Count == 0
            ? new Dictionary<string, PmtGuaranteeDetail>()
            : (await db.PmtGuaranteeDetails.AsNoTracking().Include(g => g.Guarantee).Where(g => carIds.Contains(g.CarId)).ToListAsync())
              .GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.First());
        var pmtMap = carIds.Count == 0
            ? new Dictionary<string, List<PmtPaymentDetail>>()
            : (await db.PmtPaymentDetails.AsNoTracking().Include(p => p.Payment)
                .Where(p => carIds.Contains(p.CarId) && p.Payment != null && (p.Payment.PaymentStatus == CarCarConst.Stage.Approved || p.Payment.PaymentStatus == CarCarConst.Stage.Finished))
                .ToListAsync())
              .GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.ToList());

        return cars.Select(c =>
        {
            grtMap.TryGetValue(c.CarId, out var grt);
            pmtMap.TryGetValue(c.CarId, out var pmts);
            var ttcEnd = pmts?.Where(p => p.Payment?.PaymentType_TTCORTTBL != "TTBL").Max(p => p.Payment?.PaymentEndDate);
            var ttblEnd = pmts?.Where(p => p.Payment?.PaymentType_TTCORTTBL == "TTBL").Max(p => p.Payment?.PaymentEndDate);
            var compDate = c.TotalCompletedDate ?? ttblEnd ?? ttcEnd;
            return new Rpt_CompletedCarMonthlyDto
            {
                PeriodMonth = !string.IsNullOrEmpty(normMonth) ? normMonth : compDate?.ToString("yyyy-MM"),
                DealerCode = c.DealerCode,
                CarId = c.CarId,
                VIN = c.VIN,
                SOCode = c.SOCode,
                ApprovedDate = c.ApprovedDate,
                CompletedPmtDate = compDate,
                CompletedDate = c.TotalCompletedDate ?? compDate,
                CarCancelDate = c.CarCancelDate,
                DepositDutyEndDate = c.DepositDutyEndDate,
                GrtEndDate = c.GrtEndDate,
                GuaranteeEndDate = grt?.DateEnd ?? grt?.DateExpired,
                PaymentEndDateTTC = ttcEnd,
                DateOpen = grt?.Guarantee?.DateOpen,
                PaymentEndDateTTBL = ttblEnd,
                UnitPriceActual = c.UnitPriceActual,
                LogLUDateTime = c.LogLUDateTime,
                LogLUBy = c.LogLUBy
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_CompletedCarMonthlyDto>> SearchAsync(RptCompletedCarMonthlySearchFilter filter, bool requireAtLeastOneFilter = true)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter, requireAtLeastOneFilter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptCompletedCarMonthlySearchFilter filter, bool requireAtLeastOneFilter = true)
    {
        var rows = await QueryAsync(filter, requireAtLeastOneFilter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("PeriodMonth", r => r.PeriodMonth),
            ("DealerCode", r => r.DealerCode),
            ("CarId", r => r.CarId),
            ("VIN", r => r.VIN),
            ("SOCode", r => r.SOCode),
            ("ApprovedDate", r => r.ApprovedDate),
            ("CompletedPmtDate", r => r.CompletedPmtDate),
            ("CompletedDate", r => r.CompletedDate),
            ("PaymentEndDateTTC", r => r.PaymentEndDateTTC),
            ("PaymentEndDateTTBL", r => r.PaymentEndDateTTBL),
            ("UnitPriceActual", r => r.UnitPriceActual));
    }

    public async Task<int> PerformMonthlySnapshotAsync(string periodMonth)
    {
        if (string.IsNullOrWhiteSpace(periodMonth))
            throw new CarDomainException(TurboBWave1Errors.RptCompletedCarMonthly_InputEmpty, "Tháng chốt số liệu (PeriodMonth) không được rỗng.", 400);
        var res = await QueryAsync(new RptCompletedCarMonthlySearchFilter { PeriodMonth = periodMonth }, true);
        return res.Count;
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 12. RptDebitReport02New — Báo cáo công nợ đại lý 02
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDebitReport02NewService
{
    Task<PagedResult<RptDebitReportDto>> SearchAsync(RptDebitReport02NewSearchFilter filter);
    Task<RptDebitReport02NewExportResult> GetFullExportDataAsync(RptDebitReport02NewSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDebitReport02NewSearchFilter filter);
}

public class RptDebitReport02NewService(AppDbContext db) : IRptDebitReport02NewService
{
    public async Task<RptDebitReport02NewExportResult> GetFullExportDataAsync(RptDebitReport02NewSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave1Errors.RptDebitReport02New_InvalidInput, "ngày hóa đơn / xuất kho / tạo xe");
        TurboBWave1ReportHelper.ValidateDateRange(f.PaymentDateFrom, f.PaymentDateTo, TurboBWave1Errors.RptDebitReport02New_InvalidInput, "ngày thanh toán");

        var cq = db.CarCars.AsNoTracking().Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelType == CarCarConst.CancelType.NONE);
        if (!string.IsNullOrWhiteSpace(f.Dealer))
        {
            var dealers = f.Dealer.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (dealers.Length == 1)
            {
                var dc = dealers[0];
                cq = cq.Where(c => c.DealerCode == dc);
            }
            else if (dealers.Length > 1)
            {
                cq = cq.Where(c => dealers.Contains(c.DealerCode));
            }
        }
        if (!string.IsNullOrWhiteSpace(f.FlagIsHTC))
        {
            var fh = f.FlagIsHTC.Trim().Equals("HTC", StringComparison.OrdinalIgnoreCase) ? "1"
                   : f.FlagIsHTC.Trim().Equals("HTV", StringComparison.OrdinalIgnoreCase) ? "2" : f.FlagIsHTC.Trim();
            cq = cq.Where(c => c.FlagisHTC == fh);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerType))
        {
            var dtFilter = f.DealerType.Trim();
            // Nguồn: strFlagTCG = DealerType (RptDebitReport02NewController.cs:192) ⇒ lọc theo Mst_Dealer.FlagTCG.
            cq = cq.Where(c => db.MstDealers.Any(d => d.DealerCode == c.DealerCode && d.FlagTCG == dtFilter));
        }

        var cars = await cq.AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToList();
        var vins = cars.Where(c => c.VIN != null).Select(c => c.VIN!).Distinct().ToList();
        var soCodes = cars.Where(c => c.SOCode != null).Select(c => c.SOCode!).Distinct().ToList();

        var invMap = carIds.Count == 0
            ? new Dictionary<string, CarInvoiceListDetail>()
            : (await db.CarInvoiceListDetails.AsNoTracking().Where(i => carIds.Contains(i.CarId)).ToListAsync())
              .GroupBy(i => i.CarId).ToDictionary(g => g.Key, g => g.First());
        var dlvMap = carIds.Count == 0
            ? new Dictionary<string, CarDeliveryOrderDetail>()
            : (await db.CarDeliveryOrderDetails.AsNoTracking().Include(d => d.DeliveryOrder).Where(d => carIds.Contains(d.CarId)).ToListAsync())
              .GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.First());
        // Chỉ xét tiền đã nổi trên tài khoản (PaymentStatus = F).
        var pmtList = carIds.Count == 0 ? [] : await db.PmtPaymentDetails.AsNoTracking().Include(p => p.Payment)
            .Where(p => carIds.Contains(p.CarId) && p.Payment != null && p.Payment.PaymentStatus == CarCarConst.Stage.Finished)
            .ToListAsync();
        if (f.PaymentDateFrom.HasValue) pmtList = pmtList.Where(p => (p.Payment?.PaymentEndDate ?? p.LogLUDateTime) >= f.PaymentDateFrom.Value.Date).ToList();
        if (f.PaymentDateTo.HasValue) pmtList = pmtList.Where(p => (p.Payment?.PaymentEndDate ?? p.LogLUDateTime) <= f.PaymentDateTo.Value.Date.AddDays(1).AddTicks(-1)).ToList();
        var pmtByCar = pmtList.GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

        var grtMap = carIds.Count == 0
            ? new Dictionary<string, PmtGuaranteeDetail>()
            : (await db.PmtGuaranteeDetails.AsNoTracking()
                .Where(g => carIds.Contains(g.CarId) && (g.GuaranteeDetailStatus == CarCarConst.Stage.Approved || g.GuaranteeDetailStatus == CarCarConst.Stage.Finished))
                .ToListAsync())
              .GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.First());
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>()
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);
        var soMap = soCodes.Count == 0
            ? new Dictionary<string, OrdSalesOrderRoot>()
            : await db.OrdSalesOrderRoots.AsNoTracking().Where(s => soCodes.Contains(s.SORCode)).ToDictionaryAsync(s => s.SORCode, s => s);

        // Chỉ dùng phần tỉ lệ nợ theo Mst_SalesPolicy nên không cần biểu chiết khấu và lịch làm việc.
        var policyCalc = new RptPayment01TcktCalculator([], [], await db.MstSalesPolicys.AsNoTracking().ToListAsync());

        var invoices = new List<RptDebitReport_RptInvoiceDto>();
        var dlvs = new List<RptDebitReport_RptDlvDto>();
        var ords = new List<RptDebitReport_RptOrdDto>();
        var matchedDealers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var today = DateTime.Today;
        var dfFilter = f.DateFrom?.Date;
        var dtFilterEnd = f.DateTo?.Date.AddDays(1).AddTicks(-1);

        foreach (var c in cars)
        {
            invMap.TryGetValue(c.CarId, out var inv);
            dlvMap.TryGetValue(c.CarId, out var dlv);
            grtMap.TryGetValue(c.CarId, out var grt);
            CarVin? cv = c.VIN != null && vinMap.TryGetValue(c.VIN, out var vf) ? vf : null;
            OrdSalesOrderRoot? so = c.SOCode != null && soMap.TryGetValue(c.SOCode, out var sf) ? sf : null;
            if (!string.IsNullOrWhiteSpace(f.ZoneCode) && !string.Equals(so?.AreaCode, f.ZoneCode.Trim(), StringComparison.OrdinalIgnoreCase)) continue;

            var received = pmtByCar.TryGetValue(c.CarId, out var pv) ? pv : 0m;
            var remain = Math.Max(0m, c.UnitPriceActual - received);
            var hasGrt = grt != null && grt.GuaranteeValue > 0 ? "1" : "0";
            var expRemain = grt?.DateEnd.HasValue == true ? (int)(grt.DateEnd.Value.Date - today).TotalDays : 0;

            if (inv != null)
            {
                if ((dfFilter.HasValue && inv.InvoiceDate < dfFilter.Value) || (dtFilterEnd.HasValue && inv.InvoiceDate > dtFilterEnd.Value)) continue;
                matchedDealers.Add(c.DealerCode);
                invoices.Add(new RptDebitReport_RptInvoiceDto
                {
                    CARID = c.CarId, DEALERCODE = c.DealerCode, DEALERCODEINIT = c.DealerCode,
                    UNITPRICEINIT = c.UnitPriceInit, UNITPRICEACTUAL = c.UnitPriceActual,
                    DELIVERYSTATUS = c.DeliveryStatus, VIN = c.VIN, CREATEDDATE = c.CreatedDate,
                    SOCODE = c.SOCode, TOTALRECEIVED = received, FLAGGUARANTEE = hasGrt,
                    INVOICEDATE = inv.InvoiceDate, DUTYCOMPLETEDDATETTC_TTBL = c.TotalCompletedDate,
                    CDODDELIVERYOUTDATE = dlv?.DeliveryOutDate, DATEEXPIREDREMAIN = expRemain,
                    MORTAGEENDDATE = cv?.MortageEndDate, APPROVEDDATE = c.ApprovedDate,
                    DEPOSITDUTYENDDATE = c.DepositDutyEndDate, DATESTART = grt?.DateStart, DATEEND = grt?.DateEnd,
                    CONPHAITHU = remain, ACTUALSPEC = cv?.ActualSpec ?? c.SpecCode, SPECDESCRIPTION = c.SpecDescription
                });
            }
            else if (dlv?.DeliveryOutDate != null || c.DeliveryStatus == CarCarConst.Stage.Approved)
            {
                var dlvRef = dlv?.DeliveryOrder?.ApprovedDate2 ?? dlv?.DeliveryOutDate ?? c.CreatedDate;
                if ((dfFilter.HasValue && dlvRef < dfFilter.Value) || (dtFilterEnd.HasValue && dlvRef > dtFilterEnd.Value)) continue;
                matchedDealers.Add(c.DealerCode);
                // Nhánh giao xe nguồn inner join đơn hàng ⇒ không có đơn thì không có số phải thu.
                var policyDebt = so is null ? 0m : c.UnitPriceActual * (policyCalc.DebtPolicyRatio(so.SOType, so.SPCode, c.AssemblyStatus, delivered: true) ?? 0m);
                dlvs.Add(new RptDebitReport_RptDlvDto
                {
                    CARID = c.CarId, DEALERCODE = c.DealerCode, DEALERCODEINIT = c.DealerCode,
                    UNITPRICEINIT = c.UnitPriceInit, UNITPRICEACTUAL = c.UnitPriceActual,
                    DELIVERYSTATUS = c.DeliveryStatus, VIN = c.VIN, CREATEDDATE = c.CreatedDate,
                    TOTALRECEIVED = received, SOCODE = c.SOCode, SOTYPE = so?.SOType,
                    ASSEMBLYSTATUS = c.AssemblyStatus, DEALERDEBT_POLICY = policyDebt,
                    DEALERDEBT_POLICY_REMAIN = Math.Max(0m, policyDebt - received), DUTYCOMPLETEDDATETTC_TTBL = c.TotalCompletedDate,
                    CDODDELIVERYOUTDATE = dlv?.DeliveryOutDate, FLAGGUARANTEE = hasGrt,
                    DATEEXPIREDREMAIN = expRemain, MORTAGEENDDATE = cv?.MortageEndDate,
                    APPROVEDDATE = c.ApprovedDate, DEPOSITDUTYENDDATE = c.DepositDutyEndDate,
                    DATESTART = grt?.DateStart, DATEEND = grt?.DateEnd, CONPHAITHU = remain,
                    ACTUALSPEC = cv?.ActualSpec ?? c.SpecCode, SERIALNO = cv?.SerialNo, SPECDESCRIPTION = c.SpecDescription
                });
            }
            else
            {
                if ((dfFilter.HasValue && c.CreatedDate < dfFilter.Value) || (dtFilterEnd.HasValue && c.CreatedDate > dtFilterEnd.Value)) continue;
                matchedDealers.Add(c.DealerCode);
                var policyDebt = c.UnitPriceActual * (policyCalc.DebtPolicyRatio(so?.SOType, so?.SPCode, c.AssemblyStatus, delivered: false) ?? 0m);
                ords.Add(new RptDebitReport_RptOrdDto
                {
                    CARID = c.CarId, DEALERCODE = c.DealerCode, DEALERCODEINIT = c.DealerCode,
                    UNITPRICEINIT = c.UnitPriceInit, UNITPRICEACTUAL = c.UnitPriceActual,
                    DELIVERYSTATUS = c.DeliveryStatus, VIN = c.VIN, CREATEDDATE = c.CreatedDate,
                    TOTALRECEIVED = received, SOCODE = c.SOCode, SOTYPE = so?.SOType,
                    ASSEMBLYSTATUS = c.AssemblyStatus, DEALERDEBT_POLICY = policyDebt,
                    DEALERDEBT_POLICY_REMAIN = Math.Max(0m, policyDebt - received), DATEEXPIREDREMAIN = expRemain,
                    MORTAGEENDDATE = cv?.MortageEndDate, APPROVEDDATE = c.ApprovedDate,
                    DEPOSITDUTYENDDATE = c.DepositDutyEndDate, DATESTART = grt?.DateStart, DATEEND = grt?.DateEnd,
                    DUTYCOMPLETEDDATETTC_TTBL = c.TotalCompletedDate, CONPHAITHU = remain,
                    ACTUALSPEC = cv?.ActualSpec ?? c.SpecCode, SERIALNO = cv?.SerialNo, SPECDESCRIPTION = c.SpecDescription
                });
            }
        }

        var dealerKeys = matchedDealers.OrderBy(x => x).ToList();
        var summary = dealerKeys.Select(dc =>
        {
            var invD = invoices.Where(x => x.DEALERCODE == dc).ToList();
            var dlvD = dlvs.Where(x => x.DEALERCODE == dc).ToList();
            var ordD = ords.Where(x => x.DEALERCODE == dc).ToList();
            var sampleSo = cars.Where(c => c.DealerCode == dc && c.SOCode != null && soMap.ContainsKey(c.SOCode)).Select(c => soMap[c.SOCode!]).FirstOrDefault();
            return new RptDebitReportDto
            {
                DEALERCODE = dc,
                DEALERNAME = sampleSo?.DealerName ?? dc,
                ZONECODE = sampleSo?.AreaCode,
                ZONENAME = sampleSo?.AreaName,
                RIT_QUANTITY = invD.Count,
                RIT_TOTAL = invD.Sum(x => x.UNITPRICEACTUAL),
                RIT_TOTALRECEIVED = invD.Sum(x => x.TOTALRECEIVED),
                RIT_REMAIN_GUARANTEE = invD.Where(x => x.FLAGGUARANTEE == "1").Sum(x => x.CONPHAITHU),
                RIT_REMAIN_NONEGUARANTEE = invD.Where(x => x.FLAGGUARANTEE != "1").Sum(x => x.CONPHAITHU),
                RDT_QUANTITY = dlvD.Count,
                RDT_TOTAL = dlvD.Sum(x => x.UNITPRICEACTUAL),
                RDT_TOTALRECEIVED = dlvD.Sum(x => x.TOTALRECEIVED),
                RDT_DEALERDEBT_POLICY_REMAIN = dlvD.Sum(x => x.DEALERDEBT_POLICY_REMAIN),
                RDT_REMAIN = dlvD.Sum(x => x.CONPHAITHU),
                ROT_QUANTITY = ordD.Count,
                ROT_TOTAL = ordD.Sum(x => x.UNITPRICEACTUAL),
                ROT_TOTALRECEIVED = ordD.Sum(x => x.TOTALRECEIVED),
                ROT_DEALERDEBT_POLICY_REMAIN = ordD.Sum(x => x.DEALERDEBT_POLICY_REMAIN)
            };
        }).ToList();

        return new RptDebitReport02NewExportResult
        {
            Summary = summary, Invoices = invoices, Deliveries = dlvs, Orders = ords
        };
    }

    public async Task<PagedResult<RptDebitReportDto>> SearchAsync(RptDebitReport02NewSearchFilter filter)
    {
        var full = await GetFullExportDataAsync(filter);
        return TurboBWave1ReportHelper.PageList(full.Summary, filter.PageIndex, filter.PageSize);
    }

    public async Task<byte[]> ExportCsvAsync(RptDebitReport02NewSearchFilter filter)
    {
        var full = await GetFullExportDataAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(full.Summary,
            ("DEALERCODE", r => r.DEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("ZONECODE", r => r.ZONECODE),
            ("RIT_QUANTITY", r => r.RIT_QUANTITY),
            ("RIT_TOTAL", r => r.RIT_TOTAL),
            ("RIT_TOTALRECEIVED", r => r.RIT_TOTALRECEIVED),
            ("RIT_REMAIN_GUARANTEE", r => r.RIT_REMAIN_GUARANTEE),
            ("RIT_REMAIN_NONEGUARANTEE", r => r.RIT_REMAIN_NONEGUARANTEE),
            ("RDT_QUANTITY", r => r.RDT_QUANTITY),
            ("RDT_TOTAL", r => r.RDT_TOTAL),
            ("RDT_REMAIN", r => r.RDT_REMAIN),
            ("ROT_QUANTITY", r => r.ROT_QUANTITY),
            ("ROT_TOTAL", r => r.ROT_TOTAL),
            ("ROT_DEALERDEBT_POLICY_REMAIN", r => r.ROT_DEALERDEBT_POLICY_REMAIN));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 13. RptDelayguaranteePaymentRealTime — Báo cáo xe chậm TT cọc / bảo lãnh
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDelayguaranteePaymentRealTimeService
{
    Task<PagedResult<RptDelayguaranteePayment_RealTimeDto>> SearchAsync(RptDelayguaranteePaymentRealTimeSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDelayguaranteePaymentRealTimeSearchFilter filter);
    Task<List<RptDelayguaranteePayment_RealTimeDto>> CheckDelayAsync(string? dealerCodeInput);
}

public class RptDelayguaranteePaymentRealTimeService(AppDbContext db) : IRptDelayguaranteePaymentRealTimeService
{
    private async Task<List<RptDelayguaranteePayment_RealTimeDto>> QueryAsync(RptDelayguaranteePaymentRealTimeSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave1Errors.RptDelayGuarantee_InvalidStdCode, "hạn thanh toán cọc");

        var today = DateTime.Today;
        var nearLimit = today.AddDays(2);
        var q = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                && c.FlagEarlyCancel == CarVinConst.Flag.Inactive
                && c.CarCancelType == CarCarConst.CancelType.NONE
                && c.DeliveryStatus != CarCarConst.Stage.Approved
                && c.DutyCompletePercent < 100m
                && (c.FlagPmtDelayDone == "1"
                    || (c.DepositDutyEndDate != null && c.DepositDutyEndDate <= nearLimit)
                    || (c.GrtEndDate != null && c.GrtEndDate <= nearLimit)));

        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(c => c.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave1ReportHelper.LikePat(f.VIN);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            q = q.Where(c => (c.DepositDutyEndDate ?? c.CreatedDate) >= df);
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => (c.DepositDutyEndDate ?? c.CreatedDate) <= dt);
        }

        var cars = await q.OrderBy(c => c.DepositDutyEndDate ?? c.CreatedDate).AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToList();
        var vins = cars.Where(c => c.VIN != null).Select(c => c.VIN!).Distinct().ToList();
        var soCodes = cars.Where(c => c.SOCode != null).Select(c => c.SOCode!).Distinct().ToList();

        var vinMap = vins.Count == 0 ? new Dictionary<string, CarVin>() : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN, v => v);
        var soMap = soCodes.Count == 0 ? new Dictionary<string, OrdSalesOrderRoot>() : await db.OrdSalesOrderRoots.AsNoTracking().Where(s => soCodes.Contains(s.SORCode)).ToDictionaryAsync(s => s.SORCode, s => s);
        var grtByCar = carIds.Count == 0 ? new Dictionary<string, decimal>() : (await db.PmtGuaranteeDetails.AsNoTracking().Where(g => carIds.Contains(g.CarId)).ToListAsync()).GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.GuaranteeValue));
        var pmtByCar = carIds.Count == 0 ? new Dictionary<string, decimal>() : (await db.PmtPaymentDetails.AsNoTracking().Where(p => carIds.Contains(p.CarId)).ToListAsync()).GroupBy(p => p.CarId).ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

        return cars.Select(c =>
        {
            CarVin? cv = c.VIN != null && vinMap.TryGetValue(c.VIN, out var vf) ? vf : null;
            OrdSalesOrderRoot? so = c.SOCode != null && soMap.TryGetValue(c.SOCode, out var sf) ? sf : null;
            var grtVal = grtByCar.TryGetValue(c.CarId, out var gv) ? gv : 0m;
            var pmtVal = pmtByCar.TryGetValue(c.CarId, out var pv) ? pv : 0m;
            var price = c.UnitPriceActual > 0 ? c.UnitPriceActual : 1m;
            var grtPct = Math.Round(grtVal * 100m / price, 2);
            var pmtPct = Math.Round(pmtVal * 100m / price, 2);
            var dutyPct = Math.Min(100m, grtPct + pmtPct);

            return new RptDelayguaranteePayment_RealTimeDto
            {
                PERIODMONTH = today.ToString("yyyy-MM"),
                CARID = c.CarId,
                AREACODE = so?.AreaCode,
                AREANAME = so?.AreaName,
                DEALERCODE = c.DealerCode,
                DEALERNAME = so?.DealerName ?? c.DealerCode,
                OSOSOCODE = c.SOCode,
                OSODAPPROVEDMONTH = c.ApprovedDate?.ToString("yyyy-MM"),
                OSODAPPROVEDDATE = c.ApprovedDate,
                MODELCODE = c.ModelCode,
                MODELNAME = c.ModelCode,
                SPECCODE = c.SpecCode,
                SPECDESCRIPTION = c.SpecDescription,
                CVCOLOREXTCODE = cv?.ColorCode ?? c.ColorCode,
                CVCOLOREXTNAMEVN = cv?.ColorCode ?? c.ColorCode,
                VIN = c.VIN,
                PRODUCTIONMONTH = cv?.ProductionMonth,
                UNITPRICEACTUAL = c.UnitPriceActual,
                PMGDGUARANTEEVALUE = grtVal,
                PMPDAMOUNTTOTAL_DEPOSIT = pmtVal,
                HTCSTAFFINCHARGE = so?.HTCStaffInCharge,
                STATUS = "DELAY",
                STOREDATE = cv?.StoreDate,
                DUTYCOMPLETEDPERCENT_RANGE = dutyPct <= 0m ? "0%" : dutyPct < 100m ? ">0% và <100%" : "100%",
                DEPOSITDUTYENDDATE = c.DepositDutyEndDate,
                GRT_PERCENT = grtPct,
                PAYMENT_DEPOSIT_PERCENT = pmtPct,
                TOTAL = 1
            };
        }).ToList();
    }

    public async Task<PagedResult<RptDelayguaranteePayment_RealTimeDto>> SearchAsync(RptDelayguaranteePaymentRealTimeSearchFilter filter)
        => TurboBWave1ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDelayguaranteePaymentRealTimeSearchFilter filter)
    {
        var rows = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("PERIODMONTH", r => r.PERIODMONTH),
            ("DEALERCODE", r => r.DEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("CARID", r => r.CARID),
            ("VIN", r => r.VIN),
            ("OSOSOCODE", r => r.OSOSOCODE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("UNITPRICEACTUAL", r => r.UNITPRICEACTUAL),
            ("PMGDGUARANTEEVALUE", r => r.PMGDGUARANTEEVALUE),
            ("PMPDAMOUNTTOTAL_DEPOSIT", r => r.PMPDAMOUNTTOTAL_DEPOSIT),
            ("GRT_PERCENT", r => r.GRT_PERCENT),
            ("PAYMENT_DEPOSIT_PERCENT", r => r.PAYMENT_DEPOSIT_PERCENT),
            ("DEPOSITDUTYENDDATE", r => r.DEPOSITDUTYENDDATE));
    }

    public async Task<List<RptDelayguaranteePayment_RealTimeDto>> CheckDelayAsync(string? dealerCodeInput)
    {
        if (string.IsNullOrWhiteSpace(dealerCodeInput))
            throw new CarDomainException(TurboBWave1Errors.RptDelayGuarantee_InvalidStdCode, "Mã đại lý kiểm tra chậm thanh toán không được rỗng.", 400);
        if (string.Equals(dealerCodeInput.Trim(), "HTC", StringComparison.OrdinalIgnoreCase))
            return [];
        return await QueryAsync(new RptDelayguaranteePaymentRealTimeSearchFilter { DealerCodeInput = dealerCodeInput });
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 14. RptDlrContract — Báo cáo thống kê hợp đồng bán lẻ (Dlr_Contract)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDlrContractService
{
    Task<PagedResult<Rpt_DlrContractDto>> SearchAsync(RptDlrContractSearchFilter filter);
    Task<List<Rpt_DlrContractDto>> SearchDetailAsync(RptDlrContractSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDlrContractSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptDlrContractSearchFilter filter);
}

public class RptDlrContractService(AppDbContext db) : IRptDlrContractService
{
    private async Task<(List<Rpt_DlrContractDto> Summary, List<Rpt_DlrContractDto> Details)> QueryAsync(RptDlrContractSearchFilter f)
    {
        TurboBWave1ReportHelper.ValidateDateRange(f.CreatedDateFrom, f.CreatedDateTo, TurboBWave1Errors.RptDlrContract_InvalidCreateDate, "ngày tạo hợp đồng");
        TurboBWave1ReportHelper.ValidateDateRange(f.DeliveryDateFrom, f.DeliveryDateTo, TurboBWave1Errors.RptDlrContract_InvalidDeliveryDate, "ngày dự kiến giao xe");
        if (f.DateBegin.HasValue && f.CreatedDateFrom.HasValue && f.DateBegin.Value.Date > f.CreatedDateFrom.Value.Date)
            throw new CarDomainException(TurboBWave1Errors.RptDlrContract_InvalidBeginDate, $"Ngày gốc ({f.DateBegin:yyyy-MM-dd}) không được lớn hơn Từ ngày ({f.CreatedDateFrom:yyyy-MM-dd}).", 400);

        var q = db.DlrContracts.AsNoTracking()
            .Include(c => c.Details)
            .Where(c => c.DealerCodeBuyer == null && (c.DlrCtrStatus == DlrContractConst.Status.Approved || c.DlrCtrStatus == "F"));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.AreaCode))
        {
            var ac = f.AreaCode.Trim();
            q = q.Where(c => c.AreaNameDealer == ac);
        }
        if (f.DateBegin.HasValue)
        {
            var dbeg = f.DateBegin.Value.Date;
            q = q.Where(c => (c.ApproveDTime ?? c.CreatedDate) >= dbeg);
        }
        if (f.CreatedDateTo.HasValue)
        {
            var dt = f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => (c.ApproveDTime ?? c.CreatedDate) <= dt);
        }

        var contracts = await q.OrderByDescending(c => c.ApproveDTime ?? c.CreatedDate).AsNoTracking().ToListAsync();
        var ctrNos = contracts.Select(c => c.DlrContractNo).Distinct().ToList();
        var cancelDtls = ctrNos.Count == 0
            ? []
            : await db.DlrContractCancelDtls.AsNoTracking()
                .Include(x => x.Header)
                .Where(x => x.Header != null && x.Header.ContractCancelStatus == DlrContractCancelConst.Status.Approved && ctrNos.Contains(x.DlrContractNo))
                .ToListAsync();
        var dealDtls = ctrNos.Count == 0
            ? []
            : await db.DlsDealDetails.AsNoTracking()
                .Include(x => x.Deal)
                .Where(x => x.Deal != null && x.Deal.DealerCodeBuyer == null && x.Deal.DlrContractNo != null && ctrNos.Contains(x.Deal.DlrContractNo))
                .ToListAsync();

        var modelFilter = string.IsNullOrWhiteSpace(f.ModelCode) ? null : f.ModelCode.Trim();
        var details = new List<Rpt_DlrContractDto>();

        foreach (var c in contracts)
        {
            var refDate = (c.ApproveDTime ?? c.CreatedDate).Date;
            var isDauKy = f.CreatedDateFrom.HasValue && refDate < f.CreatedDateFrom.Value.Date;
            foreach (var d in c.Details)
            {
                if (modelFilter != null && !string.Equals(d.ModelCode, modelFilter, StringComparison.OrdinalIgnoreCase)) continue;
                if (f.DeliveryDateFrom.HasValue && d.DlvExpectedDate.HasValue && d.DlvExpectedDate.Value.Date < f.DeliveryDateFrom.Value.Date) continue;
                if (f.DeliveryDateTo.HasValue && d.DlvExpectedDate.HasValue && d.DlvExpectedDate.Value.Date > f.DeliveryDateTo.Value.Date) continue;

                var liveDeal = dealDtls.Count(x => x.Deal!.DlrContractNo == c.DlrContractNo && x.ModelCode == d.ModelCode && x.SpecCode == d.SpecCode && x.ColorCode == d.ColorCode && x.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved);
                var liveCancel = cancelDtls.Where(x => x.DlrContractNo == c.DlrContractNo && x.ModelCode == d.ModelCode && x.SpecCode == d.SpecCode && x.ColorCode == d.ColorCode).Sum(x => x.Qty);
                var giaoTotal = Math.Max(d.QtyDelivery, liveDeal);
                var huyTotal = Math.Max(d.QtyCancel, liveCancel);

                var tonDau = isDauKy ? Math.Max(0, d.Qty - giaoTotal - huyTotal) : 0;
                var phatSinh = isDauKy ? 0 : d.Qty;
                var giaoTrongKy = isDauKy ? 0 : giaoTotal;
                var huy = isDauKy ? 0 : huyTotal;
                var tonCuoi = Math.Max(0, tonDau + phatSinh - giaoTrongKy - huy);
                details.Add(new Rpt_DlrContractDto
                {
                    DCDEALERCODE = c.DealerCode,
                    DEALERNAME = c.DealerCode,
                    SPECCODE = d.SpecCode,
                    MODELCODE = d.ModelCode,
                    COLORCODE = d.ColorCode,
                    SPECDESCRIPTION = d.SpecDescription,
                    COLOREXTCODE = d.ColorCode,
                    COLOREXTNAME = d.ColorPairEn,
                    COLOREXTNAMEVN = d.ColorPairVn,
                    DLRCONTRACTNO = c.DlrContractNo,
                    TONDAUCHUAGIAO = tonDau,
                    PHATSINHTRONGKY = phatSinh,
                    GIAOXETRONGKY = giaoTrongKy,
                    SOLUONGHUY = huy,
                    SOLUONGHUYRC = huy,
                    SOLUONGHUYPS = liveCancel,
                    TONCUOICHUAGIAO = tonCuoi,
                    AREACODEDEALER = c.AreaNameDealer,
                    AREANAMEDEALER = c.AreaNameDealer,
                    HTCSTAFFINCHARGE = c.HTCStaffInCharge,
                    SMNAME = c.SMName,
                    DDLCFULLNAME = c.FullName,
                    DDLCADDRESS = c.Address,
                    BANKCODE = c.BankCode,
                    BANKNAME = c.BankName,
                    SALESTYPENAMEVN = c.SalesTypeNameVN,
                    MPPROVINCENAME = c.ProvinceName,
                    MDTDISTRICTNAME = c.DistrictName,
                    UNITPRICE = d.UnitPrice,
                    CREATEDDATE = c.CreatedDate,
                    ZONECODE = f.ZoneCode,
                    ZONENAME = f.ZoneCode,
                    COLTHANG = c.CreatedDate.ToString("yyyy-MM"),
                    COLTONCUOICHUAGIAO = tonCuoi,
                    COLPHATSINHTRONGKY = phatSinh
                });
            }
        }

        var summary = details.GroupBy(x => new { x.DCDEALERCODE, x.MODELCODE, x.SPECCODE, x.SPECDESCRIPTION })
            .Select(g => new Rpt_DlrContractDto
            {
                DCDEALERCODE = g.Key.DCDEALERCODE,
                DEALERNAME = g.First().DEALERNAME,
                MODELCODE = g.Key.MODELCODE,
                SPECCODE = g.Key.SPECCODE,
                SPECDESCRIPTION = g.Key.SPECDESCRIPTION,
                TONDAUCHUAGIAO = g.Sum(x => x.TONDAUCHUAGIAO),
                PHATSINHTRONGKY = g.Sum(x => x.PHATSINHTRONGKY),
                GIAOXETRONGKY = g.Sum(x => x.GIAOXETRONGKY),
                SOLUONGHUY = g.Sum(x => x.SOLUONGHUY),
                SOLUONGHUYRC = g.Sum(x => x.SOLUONGHUYRC),
                SOLUONGHUYPS = g.Sum(x => x.SOLUONGHUYPS),
                TONCUOICHUAGIAO = g.Sum(x => x.TONCUOICHUAGIAO),
                AREACODEDEALER = g.First().AREACODEDEALER,
                AREANAMEDEALER = g.First().AREANAMEDEALER,
                HTCSTAFFINCHARGE = g.First().HTCSTAFFINCHARGE,
                UNITPRICE = g.Sum(x => x.UNITPRICE)
            })
            .OrderBy(x => x.DCDEALERCODE).ThenBy(x => x.MODELCODE).ThenBy(x => x.SPECCODE)
            .ToList();

        return (summary, details);
    }

    public async Task<PagedResult<Rpt_DlrContractDto>> SearchAsync(RptDlrContractSearchFilter filter)
    {
        var (summary, _) = await QueryAsync(filter);
        return TurboBWave1ReportHelper.PageList(summary, filter.PageIndex, filter.PageSize);
    }

    public async Task<List<Rpt_DlrContractDto>> SearchDetailAsync(RptDlrContractSearchFilter filter)
        => (await QueryAsync(filter)).Details;

    public async Task<byte[]> ExportCsvAsync(RptDlrContractSearchFilter filter)
    {
        var (summary, _) = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(summary,
            ("DCDEALERCODE", r => r.DCDEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("TONDAUCHUAGIAO", r => r.TONDAUCHUAGIAO),
            ("PHATSINHTRONGKY", r => r.PHATSINHTRONGKY),
            ("GIAOXETRONGKY", r => r.GIAOXETRONGKY),
            ("SOLUONGHUY", r => r.SOLUONGHUY),
            ("TONCUOICHUAGIAO", r => r.TONCUOICHUAGIAO),
            ("UNITPRICE", r => r.UNITPRICE));
    }

    public async Task<byte[]> ExportDetailCsvAsync(RptDlrContractSearchFilter filter)
    {
        var (_, details) = await QueryAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(details,
            ("DLRCONTRACTNO", r => r.DLRCONTRACTNO),
            ("DCDEALERCODE", r => r.DCDEALERCODE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("COLORCODE", r => r.COLORCODE),
            ("DDLCFULLNAME", r => r.DDLCFULLNAME),
            ("BANKCODE", r => r.BANKCODE),
            ("BANKNAME", r => r.BANKNAME),
            ("SALESTYPENAMEVN", r => r.SALESTYPENAMEVN),
            ("PHATSINHTRONGKY", r => r.PHATSINHTRONGKY),
            ("GIAOXETRONGKY", r => r.GIAOXETRONGKY),
            ("SOLUONGHUY", r => r.SOLUONGHUY),
            ("TONCUOICHUAGIAO", r => r.TONCUOICHUAGIAO),
            ("UNITPRICE", r => r.UNITPRICE),
            ("CREATEDDATE", r => r.CREATEDDATE));
    }
}
