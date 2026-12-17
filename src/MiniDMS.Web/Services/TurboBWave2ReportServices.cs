using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// Services cho 15 Báo cáo Rpt* tiếp theo — MiniDMS Turbo-B Wave 2
// Port 1:1 từ 2023.3.DMS.Sales (RptDlrContractInstock .. RptMatchInvDealerAndContract)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave2ServiceCollectionExtensions
{
    public static IServiceCollection AddTurboBWave2Reports(this IServiceCollection services)
    {
        services.AddScoped<IRptDlrContractInstockService, RptDlrContractInstockService>();
        services.AddScoped<IRptDLSDealDetailLoanEUBankMarketSum01Service, RptDLSDealDetailLoanEUBankMarketSum01Service>();
        services.AddScoped<IRptDLSDealLoanEUBankMarketSum01Service, RptDLSDealLoanEUBankMarketSum01Service>();
        services.AddScoped<IRptDMS40OrdSalesOrderRootService, RptDMS40OrdSalesOrderRootService>();
        services.AddScoped<IRptDuBaoDatHang5THTMVService, RptDuBaoDatHang5THTMVService>();
        services.AddScoped<IRptDuKienDongTienTTService, RptDuKienDongTienTTService>();
        services.AddScoped<IRptEstimateDeliveryPlanService, RptEstimateDeliveryPlanService>();
        services.AddScoped<IRptGoiYDatHangService, RptGoiYDatHangService>();
        services.AddScoped<IRptGuaranteeDebit01Service, RptGuaranteeDebit01Service>();
        services.AddScoped<IRptHMCReportV2Service, RptHMCReportV2Service>();
        services.AddScoped<IRptHRSalesManService, RptHRSalesManService>();
        services.AddScoped<IRptMapVINService, RptMapVINService>();
        services.AddScoped<IRptMasterService, RptMasterService>();
        services.AddScoped<IRptMasterDataService, RptMasterDataService>();
        services.AddScoped<IRptMatchInvDealerAndContractService, RptMatchInvDealerAndContractService>();
        return services;
    }
}

public static class TurboBWave2ReportHelper
{
    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static void ValidateDateRange(DateTime? from, DateTime? to, string errorCode, string label)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            throw new CarDomainException(errorCode, $"Khoảng thời gian {label} không hợp lệ: Từ ngày ({from:yyyy-MM-dd}) lớn hơn Đến ngày ({to:yyyy-MM-dd}).", 400);
    }

    public static (string FromMonth, string ToMonth) ValidateMonthRange(string? rawFrom, string? rawTo, string errorCode, string label)
    {
        var mf = NormalizeMonth(rawFrom, errorCode);
        var mt = NormalizeMonth(rawTo, errorCode);
        if (!string.IsNullOrEmpty(mf) && !string.IsNullOrEmpty(mt) && string.CompareOrdinal(mf, mt) > 0)
            throw new CarDomainException(errorCode, $"Khoảng tháng {label} không hợp lệ: Từ tháng ({mf}) lớn hơn Đến tháng ({mt}).", 400);
        return (mf, mt);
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
// 15. RptDlrContractInstock — Thống kê tuổi tồn Hợp đồng bán lẻ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDlrContractInstockService
{
    Task<PagedResult<Rpt_DlrContractInstockDto>> SearchAsync(RptDlrContractInstockSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDlrContractInstockSearchFilter filter);
}

public class RptDlrContractInstockService(AppDbContext db) : IRptDlrContractInstockService
{
    private static DateTime ParseDateBegin(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new DateTime(1900, 1, 1);
        var s = raw.Trim();
        if (s.Length == 4 && int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var yr))
        {
            if (yr < 1900 || yr > 2100)
                throw new CarDomainException(TurboBWave2Errors.RptDlrContractInstock_InvalidBeginDate, $"Năm gốc '{raw}' không hợp lệ (1900..2100).", 400);
            return new DateTime(yr, 1, 1);
        }
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return new DateTime(dt.Year, 1, 1);
        throw new CarDomainException(TurboBWave2Errors.RptDlrContractInstock_InvalidBeginDate, $"Ngày/năm gốc '{raw}' không hợp lệ.", 400);
    }

    private static string CalcInstockBucket(int days) => days switch
    {
        >= 0 and <= 14 => "0-14 Ngày",
        >= 15 and <= 30 => "15-30 Ngày",
        >= 31 and <= 60 => "31-60 Ngày",
        >= 61 and <= 90 => "61-90 Ngày",
        > 90 => ">90 Ngày",
        _ => "Khác"
    };

    private async Task<List<Rpt_DlrContractInstockDto>> QueryAsync(RptDlrContractInstockSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.CreatedDateFrom, f.CreatedDateTo, TurboBWave2Errors.RptDlrContractInstock_InvalidCreateDate, "ngày tạo hợp đồng");
        var dateBegin = ParseDateBegin(f.DateBegin);
        if (f.CreatedDateFrom.HasValue && dateBegin > f.CreatedDateFrom.Value.Date)
            throw new CarDomainException(TurboBWave2Errors.RptDlrContractInstock_BeginAfterCreate, $"Ngày gốc ({dateBegin:yyyy-MM-dd}) không được lớn hơn Từ ngày ({f.CreatedDateFrom:yyyy-MM-dd}).", 400);

        var q = db.DlrContracts.AsNoTracking()
            .Include(c => c.Details)
            .Where(c => c.DealerCodeBuyer == null && c.DlrCtrStatus == DlrContractConst.Status.Approved && c.CreatedDate >= dateBegin);

        if (!string.IsNullOrWhiteSpace(f.MDDealerCodeConditionList))
        {
            var dc = f.MDDealerCodeConditionList.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.MAAreaCodeConditonList))
        {
            var ac = f.MAAreaCodeConditonList.Trim();
            q = q.Where(c => c.AreaNameDealer == ac);
        }
        if (f.CreatedDateTo.HasValue)
        {
            var dt = f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.CreatedDate <= dt);
        }

        var contracts = await q.OrderBy(c => c.CreatedDate).AsNoTracking().ToListAsync();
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
        var today = DateTime.Today;
        var rows = new List<Rpt_DlrContractInstockDto>();

        foreach (var c in contracts)
        {
            var isDauKy = f.CreatedDateFrom.HasValue && c.CreatedDate.Date < f.CreatedDateFrom.Value.Date;
            foreach (var d in c.Details)
            {
                if (modelFilter != null && !string.Equals(d.ModelCode, modelFilter, StringComparison.OrdinalIgnoreCase)) continue;
                var liveDeal = dealDtls.Count(x => x.Deal!.DlrContractNo == c.DlrContractNo && x.ModelCode == d.ModelCode && x.SpecCode == d.SpecCode && x.ColorCode == d.ColorCode && x.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved);
                var liveCancel = cancelDtls.Where(x => x.DlrContractNo == c.DlrContractNo && x.ModelCode == d.ModelCode && x.SpecCode == d.SpecCode && x.ColorCode == d.ColorCode).Sum(x => x.Qty);
                var giaoTotal = Math.Max(d.QtyDelivery, liveDeal);
                var huyTotal = Math.Max(d.QtyCancel, liveCancel);

                var tonDau = isDauKy ? Math.Max(0, d.Qty - giaoTotal - huyTotal) : 0;
                var phatSinh = isDauKy ? 0 : d.Qty;
                var giao = isDauKy ? 0 : giaoTotal;
                var huy = isDauKy ? 0 : huyTotal;
                var tonCuoi = tonDau + phatSinh - giao - huy;
                if (tonCuoi <= 0) continue;

                var rangeDate = Math.Max(0, (int)(today - c.CreatedDate.Date).TotalDays);
                rows.Add(new Rpt_DlrContractInstockDto
                {
                    DCDEALERCODE = c.DealerCode,
                    DEALERNAME = c.DealerCode,
                    MODELCODE = d.ModelCode,
                    COLORCODE = d.ColorCode,
                    SPECCODE = d.SpecCode,
                    SPECDESCRIPTION = d.SpecDescription,
                    DCCREATEDDATE = c.CreatedDate,
                    DLRCONTRACTNO = c.DlrContractNo,
                    TONDAUCHUAGIAO = tonDau,
                    PHATSINHTRONGKY = phatSinh,
                    GIAOXETRONGKY = giao,
                    SOLUONGHUY = huy,
                    TONCUOICHUAGIAO = tonCuoi,
                    RANGEDATE = rangeDate,
                    RD_INSTOCK = CalcInstockBucket(rangeDate),
                    CREATEDDATE = c.CreatedDate,
                    CUSTOMERCODE = c.CustomerCode,
                    FULLNAME = c.FullName,
                    DDC_SOHUU_CUSTOMERCODE = c.CustomerCode,
                    DDC_SOHUU_FULLNAME = c.FullName,
                    MP_PROVINCECODE = c.ProvinceCode,
                    M_PROVINCENAME = c.ProvinceName,
                    MD_DISTRICTNAME = c.DistrictName,
                    DLRCONTRACTNOUSER = c.DlrContractNoUser,
                    ADDRESS = c.Address,
                    SMCODE = c.SMCode,
                    SMNAME = c.SMName,
                    SALESTYPE = c.SalesType,
                    SALESTYPENAMEVN = c.SalesTypeNameVN,
                    BANKCODE = c.BankCode,
                    BANKNAME = c.BankName,
                    DLVEXPECTEDDATE = d.DlvExpectedDate,
                    UNITPRICE = d.UnitPrice,
                    TOTALPRICE = d.UnitPrice * tonCuoi,
                    AREACODEDEALER = c.AreaNameDealer,
                    AREANAMEDEALER = c.AreaNameDealer,
                    HTCSTAFFINCHARGE = c.HTCStaffInCharge,
                    COLOREXTNAMEVN = d.ColorPairVn,
                    ZONECODE = f.ZoneCode,
                    ZONENAME = f.ZoneCode
                });
            }
        }

        return rows.OrderByDescending(r => r.RANGEDATE).ThenBy(r => r.DCDEALERCODE).ToList();
    }

    public async Task<PagedResult<Rpt_DlrContractInstockDto>> SearchAsync(RptDlrContractInstockSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDlrContractInstockSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DCDEALERCODE", r => r.DCDEALERCODE),
            ("DLRCONTRACTNO", r => r.DLRCONTRACTNO),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("COLORCODE", r => r.COLORCODE),
            ("TONDAUCHUAGIAO", r => r.TONDAUCHUAGIAO),
            ("PHATSINHTRONGKY", r => r.PHATSINHTRONGKY),
            ("GIAOXETRONGKY", r => r.GIAOXETRONGKY),
            ("SOLUONGHUY", r => r.SOLUONGHUY),
            ("TONCUOICHUAGIAO", r => r.TONCUOICHUAGIAO),
            ("RANGEDATE", r => r.RANGEDATE),
            ("RD_INSTOCK", r => r.RD_INSTOCK),
            ("FULLNAME", r => r.FULLNAME),
            ("BANKCODE", r => r.BANKCODE),
            ("UNITPRICE", r => r.UNITPRICE),
            ("TOTALPRICE", r => r.TOTALPRICE),
            ("CREATEDDATE", r => r.CREATEDDATE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 16. RptDLSDealDetailLoanEUBankMarketSum01 — Chi tiết vay NH KH bán lẻ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDLSDealDetailLoanEUBankMarketSum01Service
{
    Task<PagedResult<Rpt_DLSDealDetailLoanEUBankMarketSum01Dto>> SearchAsync(RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter);
}

public class RptDLSDealDetailLoanEUBankMarketSum01Service(AppDbContext db) : IRptDLSDealDetailLoanEUBankMarketSum01Service
{
    private async Task<List<Rpt_DLSDealDetailLoanEUBankMarketSum01Dto>> QueryAsync(RptDLSDealDetailLoanEUBankMarketSum01SearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DeliveryFrom, f.DeliveryTo, TurboBWave2Errors.RptDLSDealDetailLoanBank_InvalidInput, "ngày giao dịch");

        var q = db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.Deal.SalesType != "F7");

        if (!string.IsNullOrWhiteSpace(f.Dealer))
        {
            var dc = f.Dealer.Trim();
            q = q.Where(d => d.Deal!.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var bc = f.BankCode.Trim();
            q = q.Where(d => d.Deal!.BankCode == bc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(d => d.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.VIN);
            q = q.Where(d => d.VIN != null && EF.Functions.Like(d.VIN, pat, "\\"));
        }
        if (f.DeliveryFrom.HasValue)
        {
            var df = f.DeliveryFrom.Value.Date;
            q = q.Where(d => d.Deal!.DealDate >= df);
        }
        if (f.DeliveryTo.HasValue)
        {
            var dt = f.DeliveryTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.Deal!.DealDate <= dt);
        }

        var list = await q.OrderByDescending(d => d.Deal!.DealDate).AsNoTracking().ToListAsync();
        var carIds = list.Select(x => x.CarId).Distinct().ToList();
        var cars = await db.CarCars.AsNoTracking()
            .Where(c => carIds.Contains(c.CarId))
            .ToDictionaryAsync(c => c.CarId);

        return list.Select(d =>
        {
            var deal = d.Deal!;
            cars.TryGetValue(d.CarId, out var car);
            var price = car?.UnitPriceActual ?? d.UnitPrice;
            var hasBank = !string.IsNullOrWhiteSpace(deal.BankCode);
            return new Rpt_DLSDealDetailLoanEUBankMarketSum01Dto
            {
                CARID = d.CarId,
                DEALNO = d.DealNo,
                BANKCODE = deal.BankCode,
                DEALDATE = deal.DealDate,
                DEALMONTH = deal.DealDate.ToString("yyyy-MM-01", CultureInfo.InvariantCulture),
                DELIVERYDATE = d.DeliveryDate,
                DELIVERYMONTH = d.DeliveryDate?.ToString("yyyy-MM-01", CultureInfo.InvariantCulture),
                SALESTYPE = deal.SalesType,
                DEALERCODE = deal.DealerCode,
                DEALERNAME = deal.DealerName ?? deal.DealerCode,
                PROVINCECODE = deal.BuyerProvince,
                PROVINCENAME = deal.BuyerProvince,
                MODELCODE = d.ModelCode ?? car?.ModelCode,
                SPECDESCRIPTION = d.SpecDescription ?? car?.SpecDescription,
                COYEAR = d.COYear,
                VIN = d.VIN ?? car?.VIN,
                MP_BUYER_PROVINCECODE = deal.BuyerProvince,
                MP_BUYER_PROVINCENAME = deal.BuyerProvince,
                MD_BUYER_DISTRICTNAME = deal.BuyerDistrictName,
                DLSDC_BUYER_DATEOFBIRTH = deal.BuyerDOB,
                DLSDC_DRIVER_DATEOFBIRTH = deal.DriverDOB,
                MP_DRIVER_PROVINCECODE = deal.DriverProvince,
                MP_DRIVER_PROVINCENAME = deal.DriverProvince,
                MD_DRIVER_DISTRICTNAME = deal.DriverDistrictName,
                AREACODEDEALER = deal.AreaNameDealer,
                AREANAMEDEALER = deal.AreaNameDealer,
                BANKNAME = deal.BankName ?? deal.BankCode,
                UNITPRICE = price,
                UNITPERCENT = price > 0 ? Math.Round(d.Price * 100m / price, 2) : 0m,
                CARQTY = 1,
                PAYMENTMETHOD = hasBank ? "Vay ngân hàng" : "Tiền mặt"
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_DLSDealDetailLoanEUBankMarketSum01Dto>> SearchAsync(RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("CARID", r => r.CARID),
            ("DEALNO", r => r.DEALNO),
            ("DEALERCODE", r => r.DEALERCODE),
            ("VIN", r => r.VIN),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("BANKCODE", r => r.BANKCODE),
            ("BANKNAME", r => r.BANKNAME),
            ("PAYMENTMETHOD", r => r.PAYMENTMETHOD),
            ("DEALDATE", r => r.DEALDATE),
            ("DELIVERYDATE", r => r.DELIVERYDATE),
            ("UNITPRICE", r => r.UNITPRICE),
            ("UNITPERCENT", r => r.UNITPERCENT),
            ("CARQTY", r => r.CARQTY));
}

// ═══════════════════════════════════════════════════════════════════════════
// 17. RptDLSDealLoanEUBankMarketSum01 — Tổng hợp thị phần NH vay KH
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDLSDealLoanEUBankMarketSum01Service
{
    Task<PagedResult<Rpt_DLSDealLoanEUBankMarketSum01Dto>> SearchAsync(RptDLSDealLoanEUBankMarketSum01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDLSDealLoanEUBankMarketSum01SearchFilter filter);
}

public class RptDLSDealLoanEUBankMarketSum01Service(AppDbContext db) : IRptDLSDealLoanEUBankMarketSum01Service
{
    private async Task<List<Rpt_DLSDealLoanEUBankMarketSum01Dto>> QueryAsync(RptDLSDealLoanEUBankMarketSum01SearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DealDateFrom, f.DealDateTo, TurboBWave2Errors.RptDLSDealLoanBank_InvalidInput, "ngày giao dịch");

        var q = db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null && d.Deal.SalesType != DlsDealConst.SalesType.SellToDealer && !string.IsNullOrWhiteSpace(d.Deal.BankCode));

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.Deal!.DealerCode == dc);
        }
        if (f.DealDateFrom.HasValue)
        {
            var df = f.DealDateFrom.Value.Date;
            q = q.Where(d => d.Deal!.DealDate >= df);
        }
        if (f.DealDateTo.HasValue)
        {
            var dt = f.DealDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.Deal!.DealDate <= dt);
        }

        var items = await q.AsNoTracking().ToListAsync();
        var byMonthTotal = items
            .GroupBy(x => x.Deal!.DealDate.ToString("yyyy-MM-01", CultureInfo.InvariantCulture))
            .ToDictionary(g => g.Key, g => g.Count());

        var bankFilter = string.IsNullOrWhiteSpace(f.BankCode) ? null : f.BankCode.Trim();
        var grouped = items
            .GroupBy(x => new
            {
                BankCode = x.Deal!.BankCode!.Trim(),
                BankName = string.IsNullOrWhiteSpace(x.Deal!.BankName) ? x.Deal!.BankCode!.Trim() : x.Deal!.BankName!.Trim(),
                DealMonth = x.Deal!.DealDate.ToString("yyyy-MM-01", CultureInfo.InvariantCulture)
            })
            .Where(g => bankFilter == null || string.Equals(g.Key.BankCode, bankFilter, StringComparison.OrdinalIgnoreCase))
            .Select(g =>
            {
                var qty = g.Count();
                var qtyAll = byMonthTotal.GetValueOrDefault(g.Key.DealMonth, qty);
                return new Rpt_DLSDealLoanEUBankMarketSum01Dto
                {
                    BankCode = g.Key.BankCode,
                    DealMonth = g.Key.DealMonth,
                    BankName = g.Key.BankName,
                    Qty = qty,
                    QtyAll = qtyAll,
                    BankPercent = qtyAll > 0 ? Math.Round(qty * 100m / qtyAll, 2) : 0m
                };
            })
            .OrderByDescending(x => x.DealMonth).ThenByDescending(x => x.Qty)
            .ToList();

        return grouped;
    }

    public async Task<PagedResult<Rpt_DLSDealLoanEUBankMarketSum01Dto>> SearchAsync(RptDLSDealLoanEUBankMarketSum01SearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDLSDealLoanEUBankMarketSum01SearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("BankCode", r => r.BankCode),
            ("BankName", r => r.BankName),
            ("DealMonth", r => r.DealMonth),
            ("Qty", r => r.Qty),
            ("QtyAll", r => r.QtyAll),
            ("BankPercent", r => r.BankPercent));
}

// ═══════════════════════════════════════════════════════════════════════════
// 18. RptDMS40OrdSalesOrderRoot — Báo cáo đơn hàng tổng đại lý DMS40
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDMS40OrdSalesOrderRootService
{
    Task<PagedResult<Rpt_DMS40_Ord_SalesOrderRootDto>> SearchAsync(RptDMS40OrdSalesOrderRootSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDMS40OrdSalesOrderRootSearchFilter filter);
}

public class RptDMS40OrdSalesOrderRootService(AppDbContext db) : IRptDMS40OrdSalesOrderRootService
{
    private async Task<List<Rpt_DMS40_Ord_SalesOrderRootDto>> QueryAsync(RptDMS40OrdSalesOrderRootSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.LUDTimeFrom, f.LUDTimeTo, TurboBWave2Errors.RptDMS40OrdSalesOrderRoot_Error, "ngày đặt hàng");
        var (mFrom, mTo) = TurboBWave2ReportHelper.ValidateMonthRange(f.MonthOrderFrom, f.MonthOrderTo, TurboBWave2Errors.RptDMS40OrdSalesOrderRoot_Error, "tháng đơn hàng");

        var q = db.OrdSalesOrderRootDetails.AsNoTracking()
            .Include(d => d.SalesOrderRoot)
            .Where(d => d.SalesOrderRoot != null);

        if (!string.IsNullOrWhiteSpace(f.SORCode))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.SORCode);
            q = q.Where(d => EF.Functions.Like(d.SORCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.SalesOrderRoot!.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SOType))
        {
            var st = f.SOType.Trim();
            q = q.Where(d => d.SalesOrderRoot!.SOType == st);
        }
        if (!string.IsNullOrWhiteSpace(f.SORStatus))
        {
            var ss = f.SORStatus.Trim();
            q = q.Where(d => d.SalesOrderRoot!.SORStatus == ss);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(d => d.ModelCode == mc);
        }
        if (f.LUDTimeFrom.HasValue)
        {
            var df = f.LUDTimeFrom.Value.Date;
            q = q.Where(d => d.SalesOrderRoot!.LUDTime >= df);
        }
        if (f.LUDTimeTo.HasValue)
        {
            var dt = f.LUDTimeTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.SalesOrderRoot!.LUDTime <= dt);
        }

        var items = await q.OrderByDescending(d => d.SalesOrderRoot!.LUDTime).AsNoTracking().ToListAsync();
        if (!string.IsNullOrEmpty(mFrom))
            items = items.Where(d => string.CompareOrdinal(d.SalesOrderRoot!.OrderMonth ?? d.SalesOrderRoot.MonthOrder ?? "", mFrom) >= 0).ToList();
        if (!string.IsNullOrEmpty(mTo))
            items = items.Where(d => string.CompareOrdinal(d.SalesOrderRoot!.OrderMonth ?? d.SalesOrderRoot.MonthOrder ?? "", mTo) <= 0).ToList();

        return items.Select(d =>
        {
            var h = d.SalesOrderRoot!;
            var apprQty = d.Approved2QuantityTotal > 0 ? d.Approved2QuantityTotal : d.Approved1QuantityTotal;
            return new Rpt_DMS40_Ord_SalesOrderRootDto
            {
                DealerCode = h.DealerCode,
                SORCode = h.SORCode,
                SOType = h.SOType,
                SPCode = h.SPCode,
                SOCode = h.SORCode,
                SpecCode = d.SpecCode,
                ModelCode = d.ModelCode,
                ColorCode = d.ColorCode,
                LUDTime = h.LUDTime,
                RequestedQuantity = d.RequestedQuantity,
                ApprovedDate = d.Approved2Date ?? d.Approved1Date ?? h.ApprDTime,
                ApprovedQuantity = apprQty,
                CancelQuantityTotal = d.CancelQuantityTotal,
                UnApprovedQuantityTotal = d.UnApprovedQuantityTotal,
                UnitPriceInit = d.UnitPriceInit,
                TotalAmount = d.TotalAmount > 0 ? d.TotalAmount : d.UnitPriceInit * d.RequestedQuantity,
                SORStatus = h.SORStatus,
                mcm_ModelCode = d.ModelCode,
                mcm_ModelName = d.ModelName,
                mcs_SpecCode = d.SpecCode,
                mcs_SpecDescription = d.SpecDescription,
                mcs_OCNCode = d.OCNDescription,
                mcc_ColorCode = d.ColorCode,
                mcc_ColorName = d.Color_Int_Ext_VN,
                AreaCodeDealer = h.AreaCode,
                AreaNameDealer = h.AreaName,
                HTCStaffInCharge = h.HTCStaffInCharge,
                dosor_MonthOrder = h.OrderMonth ?? h.MonthOrder,
                TongSLDat = d.RequestedQuantity,
                ColorExtNameVN = d.Color_Int_Ext_VN,
                ColorIntNameVN = d.Color_Int_Ext_EN
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_DMS40_Ord_SalesOrderRootDto>> SearchAsync(RptDMS40OrdSalesOrderRootSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDMS40OrdSalesOrderRootSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DealerCode", r => r.DealerCode),
            ("SORCode", r => r.SORCode),
            ("SOType", r => r.SOType),
            ("SPCode", r => r.SPCode),
            ("ModelCode", r => r.ModelCode),
            ("SpecCode", r => r.SpecCode),
            ("mcs_SpecDescription", r => r.mcs_SpecDescription),
            ("ColorCode", r => r.ColorCode),
            ("RequestedQuantity", r => r.RequestedQuantity),
            ("ApprovedQuantity", r => r.ApprovedQuantity),
            ("CancelQuantityTotal", r => r.CancelQuantityTotal),
            ("UnApprovedQuantityTotal", r => r.UnApprovedQuantityTotal),
            ("UnitPriceInit", r => r.UnitPriceInit),
            ("TotalAmount", r => r.TotalAmount),
            ("SORStatus", r => r.SORStatus),
            ("dosor_MonthOrder", r => r.dosor_MonthOrder));
}

// ═══════════════════════════════════════════════════════════════════════════
// 19. RptDuBaoDatHang5THTMV — Dự báo đặt hàng 5 tháng HTMV
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDuBaoDatHang5THTMVService
{
    Task<PagedResult<Rpt_DuBaoDatHang5THTMVDetailDto>> SearchAsync(RptDuBaoDatHang5THTMVSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDuBaoDatHang5THTMVSearchFilter filter);
}

public class RptDuBaoDatHang5THTMVService(AppDbContext db) : IRptDuBaoDatHang5THTMVService
{
    private async Task<List<Rpt_DuBaoDatHang5THTMVDetailDto>> QueryAsync(RptDuBaoDatHang5THTMVSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave2Errors.RptDuBaoDatHang5THTMV_UpdateMulti, "ngày dự báo");

        var q = db.OrdOrderPlanHTMVDetails.AsNoTracking()
            .Include(d => d.Header)
            .Where(d => d.Header != null);

        if (!string.IsNullOrWhiteSpace(f.RptDBDH5TCode))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.RptDBDH5TCode);
            q = q.Where(d => EF.Functions.Like(d.OrderPlanNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(d => d.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            q = q.Where(d => d.SpecCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagIsMonth))
        {
            var fm = f.FlagIsMonth.Trim();
            q = q.Where(d => d.Header!.FlagIsMonth == fm);
        }
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            q = q.Where(d => d.Header!.PeriodDate >= df);
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.Header!.PeriodDate <= dt);
        }

        var planDetails = await q.OrderByDescending(d => d.Header!.PeriodDate).ThenBy(d => d.ModelCode).AsNoTracking().ToListAsync();
        var today = DateTime.Today;
        var deals = await db.DlsDealDetails.AsNoTracking()
            .Include(x => x.Deal)
            .Where(x => x.Deal != null && x.Deal.DealerCodeBuyer == null && x.Deal.DealDate >= today.AddMonths(-12))
            .ToListAsync();

        var result = new List<Rpt_DuBaoDatHang5THTMVDetailDto>();
        foreach (var d in planDetails)
        {
            var specDeals = deals.Where(x => x.SpecCode == d.SpecCode && x.ModelCode == d.ModelCode).ToList();
            var m12 = specDeals.Count;
            var m6 = specDeals.Count(x => x.Deal!.DealDate >= today.AddMonths(-6));
            var m3 = specDeals.Count(x => x.Deal!.DealDate >= today.AddMonths(-3));
            var m1 = specDeals.Count(x => x.Deal!.DealDate >= today.AddMonths(-1));
            var avg12 = Math.Round(m12 / 12m, 2);
            var avg6 = Math.Round(m6 / 6m, 2);
            var avg3 = Math.Round(m3 / 3m, 2);
            var qtyChoose = avg3 > 0 ? avg3 : (avg6 > 0 ? avg6 : (avg12 > 0 ? avg12 : Math.Max(1m, m1)));

            var totalStorage = d.QtyStockDealer + d.QtyBOApp + d.QtyStock + d.QtyBOHTMV;
            var n0 = d.QtySalesOrderPlan;
            var n1 = d.QtySalesOrder;
            var n2 = d.QtyHTMVApp;
            var n3 = d.QtySalesOrderP;
            var n4 = d.QtyBOHTMV;

            decimal Tbbh(int planQty) => qtyChoose == 0m ? 0m : Math.Round((totalStorage + planQty) / qtyChoose - 3m, 2);

            result.Add(new Rpt_DuBaoDatHang5THTMVDetailDto
            {
                RptDBDH5TCode = d.OrderPlanNo,
                FlagIsMonth = d.Header!.FlagIsMonth,
                MonthOrWeek = d.Header.PeriodDate.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                CreatedDate = d.Header.CreatedDate,
                Status = "A",
                SpecCode = d.SpecCode,
                ModelCode = d.ModelCode,
                QtySellCusMonth12 = avg12,
                QtySellCusMonth6 = avg6,
                QtySellCusMonth3 = avg3,
                QtySellCusMonth1 = m1,
                QtyChoose = qtyChoose,
                QtyStorageDealer = d.QtyStockDealer,
                QtyBODealer = d.QtyBOApp,
                QtyStorageHTV = d.QtyStock,
                QtyBOHTMV = d.QtyBOHTMV,
                TotalStorage = totalStorage,
                QtyPlanMonthN = n0,
                QtyPlanMonthN1 = n1,
                QtyPlanMonthN2 = n2,
                QtyPlanMonthN3 = n3,
                QtyPlanMonthN4 = n4,
                SpecDescription = d.SpecDescription,
                ModelName = d.ModelName,
                QtyTBBHMonthN = Tbbh(n0),
                QtyTBBHMonthN1 = Tbbh(n1),
                QtyTBBHMonthN2 = Tbbh(n2),
                QtyTBBHMonthN3 = Tbbh(n3),
                QtyTBBHMonthN4 = Tbbh(n4)
            });
        }
        return result;
    }

    public async Task<PagedResult<Rpt_DuBaoDatHang5THTMVDetailDto>> SearchAsync(RptDuBaoDatHang5THTMVSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDuBaoDatHang5THTMVSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("RptDBDH5TCode", r => r.RptDBDH5TCode),
            ("MonthOrWeek", r => r.MonthOrWeek),
            ("ModelCode", r => r.ModelCode),
            ("SpecCode", r => r.SpecCode),
            ("SpecDescription", r => r.SpecDescription),
            ("QtySellCusMonth12", r => r.QtySellCusMonth12),
            ("QtyChoose", r => r.QtyChoose),
            ("QtyStorageDealer", r => r.QtyStorageDealer),
            ("QtyStorageHTV", r => r.QtyStorageHTV),
            ("TotalStorage", r => r.TotalStorage),
            ("QtyPlanMonthN", r => r.QtyPlanMonthN),
            ("QtyPlanMonthN1", r => r.QtyPlanMonthN1),
            ("QtyPlanMonthN2", r => r.QtyPlanMonthN2),
            ("QtyTBBHMonthN", r => r.QtyTBBHMonthN),
            ("QtyTBBHMonthN1", r => r.QtyTBBHMonthN1));
}

// ═══════════════════════════════════════════════════════════════════════════
// 20. RptDuKienDongTienTT — Dự kiến dòng tiền thanh toán bảo lãnh
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptDuKienDongTienTTService
{
    Task<PagedResult<Rpt_DuKienDongTienTTDto>> SearchAsync(RptDuKienDongTienTTSearchFilter filter);
    Task<PagedResult<Rpt_DuKienDongTienTT_ChiTietDto>> SearchDetailAsync(RptDuKienDongTienTTSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptDuKienDongTienTTSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptDuKienDongTienTTSearchFilter filter);
}

public class RptDuKienDongTienTTService(AppDbContext db) : IRptDuKienDongTienTTService
{
    private async Task<List<Rpt_DuKienDongTienTT_ChiTietDto>> QueryDetailsAsync(RptDuKienDongTienTTSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.TDateFrom, f.TDateTo, TurboBWave2Errors.RptDuKienDongTienTT_InvalidDate, "ngày kết thúc bảo lãnh");

        var q = db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => d.Guarantee != null
                && d.GuaranteeDetailStatus != "R" && d.GuaranteeDetailStatus != "C"
                && d.Guarantee.GuaranteeStatus != "R" && d.Guarantee.GuaranteeStatus != "C"
                && d.Guarantee.BankCode != "DEALER" && d.Guarantee.BankCode != "TCGBANK"
                && !string.IsNullOrEmpty(d.Guarantee.BankCodeMonitor)
                && d.DateStart != null);

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(d => d.Guarantee!.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var bc = f.BankCode.Trim();
            q = q.Where(d => d.Guarantee!.BankCode == bc || d.Guarantee.BankCodeMonitor == bc);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.VIN);
            q = q.Where(d => d.VIN != null && EF.Functions.Like(d.VIN, pat, "\\"));
        }
        if (f.TDateFrom.HasValue)
        {
            var df = f.TDateFrom.Value.Date;
            q = q.Where(d => (d.DateEnd ?? d.DateExpired) >= df);
        }
        if (f.TDateTo.HasValue)
        {
            var dt = f.TDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => (d.DateEnd ?? d.DateExpired) <= dt);
        }

        var gDetails = await q.OrderBy(d => d.DateEnd ?? d.DateExpired).AsNoTracking().ToListAsync();
        var carIds = gDetails.Select(x => x.CarId).Distinct().ToList();
        var cars = await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId)).ToDictionaryAsync(c => c.CarId);
        var vins = gDetails.Where(x => !string.IsNullOrEmpty(x.VIN)).Select(x => x.VIN!).Distinct().ToList();
        var carVins = await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN);
        var pmtDetails = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => carIds.Contains(p.CarId) && p.Payment != null && (p.Payment.PaymentStatus == "A" || p.Payment.PaymentStatus == "F"))
            .ToListAsync();

        var result = new List<Rpt_DuKienDongTienTT_ChiTietDto>();
        foreach (var d in gDetails)
        {
            var g = d.Guarantee!;
            cars.TryGetValue(d.CarId, out var car);
            var price = car?.UnitPriceActual ?? d.UnitPriceActual;
            var paidTotal = pmtDetails.Where(p => p.CarId == d.CarId).Sum(p => p.Amount);
            var paidGrt = pmtDetails.Where(p => p.CarId == d.CarId && !string.IsNullOrEmpty(p.GuaranteeNo)).Sum(p => p.Amount);
            var accumPct = price > 0 ? Math.Round(paidTotal * 100m / price, 2) : 0m;
            if (accumPct >= 100m) continue;

            CarVin? cv = null;
            if (!string.IsNullOrEmpty(d.VIN)) carVins.TryGetValue(d.VIN, out cv);

            result.Add(new Rpt_DuKienDongTienTT_ChiTietDto
            {
                CarId = d.CarId,
                PMPPercentAccum = accumPct,
                VIN = d.VIN ?? car?.VIN,
                BankCode = g.BankCode,
                BankCodeMonitor = g.BankCodeMonitor,
                UnitPriceActual = price,
                SpecCode = d.SpecCode ?? car?.SpecCode,
                EngineNo = cv?.EngineNo,
                CQNo = cv?.CQNo,
                CONo = cv?.CONo,
                DealerCode = g.DealerCode,
                DealerName = g.DealerCode,
                GuaranteeNo = d.GuaranteeNo,
                DateOpen = g.DateOpen,
                DateExpired = d.DateExpired,
                DateStart = d.DateStart,
                DateEnd = d.DateEnd ?? d.DateExpired,
                PMPPercentGrt = d.GuaranteePercent,
                GuaranteeValue = d.GuaranteeValue,
                GuaranteeValueNoPayment = Math.Max(0m, d.GuaranteeValue - paidGrt),
                TransportMinutesNo = d.TransportMinutesNo,
                AC_SpecDescription = d.SpecDescription ?? car?.SpecDescription
            });
        }
        return result;
    }

    public async Task<PagedResult<Rpt_DuKienDongTienTTDto>> SearchAsync(RptDuKienDongTienTTSearchFilter filter)
    {
        var details = await QueryDetailsAsync(filter);
        var summary = details.GroupBy(x => new { x.BankCode, x.BankCodeMonitor })
            .Select(g => new Rpt_DuKienDongTienTTDto
            {
                BankCode = g.Key.BankCode,
                BankCodeMonitor = g.Key.BankCodeMonitor,
                BankName_BL = g.Key.BankCode,
                BankName_GS = g.Key.BankCodeMonitor,
                CountCarId = g.Select(x => x.CarId).Distinct().Count(),
                GuaranteeValue = g.Sum(x => x.GuaranteeValue),
                AmountCarid = g.Sum(x => x.UnitPriceActual),
                GuaranteeValueNoPayment = g.Sum(x => x.GuaranteeValueNoPayment)
            })
            .OrderBy(x => x.BankCode).ThenBy(x => x.BankCodeMonitor)
            .ToList();
        return TurboBWave2ReportHelper.PageList(summary, filter.PageIndex, filter.PageSize);
    }

    public async Task<PagedResult<Rpt_DuKienDongTienTT_ChiTietDto>> SearchDetailAsync(RptDuKienDongTienTTSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptDuKienDongTienTTSearchFilter filter)
    {
        var paged = await SearchAsync(new RptDuKienDongTienTTSearchFilter
        {
            DealerCode = filter.DealerCode, BankCode = filter.BankCode,
            TDateFrom = filter.TDateFrom, TDateTo = filter.TDateTo, VIN = filter.VIN,
            PageIndex = 0, PageSize = 500
        });
        return TurboBWave2ReportHelper.BuildCsv(paged.Items,
            ("BankCode", r => r.BankCode),
            ("BankCodeMonitor", r => r.BankCodeMonitor),
            ("BankName_BL", r => r.BankName_BL),
            ("BankName_GS", r => r.BankName_GS),
            ("CountCarId", r => r.CountCarId),
            ("GuaranteeValue", r => r.GuaranteeValue),
            ("AmountCarid", r => r.AmountCarid),
            ("GuaranteeValueNoPayment", r => r.GuaranteeValueNoPayment));
    }

    public async Task<byte[]> ExportDetailCsvAsync(RptDuKienDongTienTTSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryDetailsAsync(filter),
            ("CarId", r => r.CarId),
            ("VIN", r => r.VIN),
            ("GuaranteeNo", r => r.GuaranteeNo),
            ("DealerCode", r => r.DealerCode),
            ("BankCode", r => r.BankCode),
            ("BankCodeMonitor", r => r.BankCodeMonitor),
            ("PMPPercentAccum", r => r.PMPPercentAccum),
            ("UnitPriceActual", r => r.UnitPriceActual),
            ("GuaranteeValue", r => r.GuaranteeValue),
            ("GuaranteeValueNoPayment", r => r.GuaranteeValueNoPayment),
            ("DateEnd", r => r.DateEnd));
}

// ═══════════════════════════════════════════════════════════════════════════
// 21. RptEstimateDeliveryPlan — Kế hoạch dự kiến giao xe map VIN
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptEstimateDeliveryPlanService
{
    Task<PagedResult<DMS40_Rpt_EstimateDeliveryPlanDto>> SearchAsync(RptEstimateDeliveryPlanSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptEstimateDeliveryPlanSearchFilter filter);
}

public class RptEstimateDeliveryPlanService(AppDbContext db) : IRptEstimateDeliveryPlanService
{
    private async Task<List<DMS40_Rpt_EstimateDeliveryPlanDto>> QueryAsync(RptEstimateDeliveryPlanSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave2Errors.RptEstimateDeliveryPlan_InvalidDateTo, "kế hoạch giao xe");
        if (f.DateFrom == null && f.DateTo.HasValue)
            throw new CarDomainException(TurboBWave2Errors.RptEstimateDeliveryPlan_DateFromNull, "Vui lòng chọn Từ ngày kế hoạch giao xe.", 400);

        var q = db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                     && c.CarCancelType == CarCarConst.CancelType.NONE
                     && c.DeliveryStatus != CarCarConst.Stage.Approved
                     && c.DeliveryStatus != CarCarConst.Stage.Finished);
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
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.SOCode);
            q = q.Where(c => c.SOCode != null && EF.Functions.Like(c.SOCode, pat, "\\"));
        }
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            q = q.Where(c => (c.MapVINDate ?? c.ApprovedDate ?? c.CreatedDate) >= df);
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => (c.MapVINDate ?? c.ApprovedDate ?? c.CreatedDate) <= dt);
        }

        var cars = await q.AsNoTracking().ToListAsync();
        var orders = await db.OrdSalesOrderRoots.AsNoTracking().ToDictionaryAsync(o => o.SORCode);

        return cars.GroupBy(c => new
        {
            c.DealerCode,
            c.SpecCode,
            c.ModelCode,
            ColorCode = c.ColorCode ?? "",
            SOCode = c.SOCode ?? "",
            Date = (c.MapVINDate ?? c.ApprovedDate ?? c.CreatedDate).Date
        })
        .Select(g =>
        {
            orders.TryGetValue(g.Key.SOCode, out var ord);
            var mapQty = g.Count(x => !string.IsNullOrWhiteSpace(x.VIN));
            var notMapQty = g.Count(x => string.IsNullOrWhiteSpace(x.VIN));
            var apprDate = ord?.ApprDTime ?? g.First().ApprovedDate;
            return new DMS40_Rpt_EstimateDeliveryPlanDto
            {
                DEALERCODE = g.Key.DealerCode,
                SPECCODE = g.Key.SpecCode,
                MODELCODE = g.Key.ModelCode,
                COLOREXTCODE = g.Key.ColorCode,
                DATE = g.Key.Date,
                APPROVEDDATE = apprDate,
                APPROVEDMONTH = apprDate?.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                SOCODE = g.Key.SOCode,
                QTYCANMAPVIN = g.Count(),
                QTYCAN = g.Count(),
                QTYMAP = mapQty,
                QTYNOTMAP = notMapQty,
                MODELNAME = g.Key.ModelCode,
                DEALERNAME = ord?.DealerName ?? g.Key.DealerCode,
                SPECDESCRIPTION = g.First().SpecDescription,
                COLOREXTNAMEVN = g.Key.ColorCode,
                AREACODEDEALER = ord?.AreaCode,
                AREANAMEDEALER = ord?.AreaName,
                HTCStaffInCharge = ord?.HTCStaffInCharge,
                ZONECODE = f.ZoneCode,
                ZONENAME = f.ZoneCode
            };
        })
        .OrderByDescending(r => r.DATE).ThenBy(r => r.DEALERCODE)
        .ToList();
    }

    public async Task<PagedResult<DMS40_Rpt_EstimateDeliveryPlanDto>> SearchAsync(RptEstimateDeliveryPlanSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptEstimateDeliveryPlanSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DEALERCODE", r => r.DEALERCODE),
            ("SOCODE", r => r.SOCODE),
            ("MODELCODE", r => r.MODELCODE),
            ("SPECCODE", r => r.SPECCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION),
            ("COLOREXTCODE", r => r.COLOREXTCODE),
            ("DATE", r => r.DATE),
            ("APPROVEDMONTH", r => r.APPROVEDMONTH),
            ("QTYCANMAPVIN", r => r.QTYCANMAPVIN),
            ("QTYMAP", r => r.QTYMAP),
            ("QTYNOTMAP", r => r.QTYNOTMAP));
}

// ═══════════════════════════════════════════════════════════════════════════
// 22. RptGoiYDatHang — Báo cáo Gợi ý đặt hàng đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptGoiYDatHangService
{
    Task<PagedResult<Rpt_GoiYDatHangDto>> SearchAsync(RptGoiYDatHangSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptGoiYDatHangSearchFilter filter);
}

public class RptGoiYDatHangService(AppDbContext db) : IRptGoiYDatHangService
{
    private async Task<List<Rpt_GoiYDatHangDto>> QueryAsync(RptGoiYDatHangSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave2Errors.RptGoiYDatHang_Error, "gợi ý đặt hàng");
        var tkboMonths = f.MonthsStockTarget ?? 1.5m;
        if (tkboMonths < 0m)
            throw new CarDomainException(TurboBWave2Errors.RptGoiYDatHang_Error, "Số tháng tồn kho mục tiêu không được âm.", 400);

        var carsQ = db.CarCars.AsNoTracking().Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelType == CarCarConst.CancelType.NONE);
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            carsQ = carsQ.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            carsQ = carsQ.Where(c => c.ModelCode == mc);
        }
        var cars = await carsQ.AsNoTracking().ToListAsync();
        var deals = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal).Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null).ToListAsync();
        var contractsQ = db.DlrContractDtls.AsNoTracking().Include(d => d.Header)
            .Where(d => d.Header != null && d.Header.DealerCodeBuyer == null && d.Header.DlrCtrStatus == DlrContractConst.Status.Approved);
        var plansQ = db.BplBusinessPlanDetails.AsNoTracking().Include(d => d.BusinessPlan)
            .Where(d => d.BusinessPlan != null && d.BusinessPlan.Version == BplBusinessPlanConst.VersionPlan.Actual);

        if (!string.IsNullOrWhiteSpace(f.AreaCode))
        {
            var ac = f.AreaCode.Trim();
            contractsQ = contractsQ.Where(c => c.Header!.AreaNameDealer == ac);
            plansQ = plansQ.Where(p => p.BusinessPlan!.AreaNameDealer == ac);
        }
        if (!string.IsNullOrWhiteSpace(f.HTCStaffInCharge))
        {
            var stf = TurboBWave2ReportHelper.LikePat(f.HTCStaffInCharge);
            contractsQ = contractsQ.Where(c => c.Header!.HTCStaffInCharge != null && EF.Functions.Like(c.Header.HTCStaffInCharge, stf, "\\"));
            plansQ = plansQ.Where(p => p.BusinessPlan!.HTCStaffInCharge != null && EF.Functions.Like(p.BusinessPlan.HTCStaffInCharge, stf, "\\"));
        }
        var contracts = await contractsQ.AsNoTracking().ToListAsync();
        var plans = await plansQ.ToListAsync();
        var ctrNos = contracts.Select(c => c.DlrContractNo).Distinct().ToList();
        var cancelDtls = ctrNos.Count == 0
            ? []
            : await db.DlrContractCancelDtls.AsNoTracking()
                .Include(x => x.Header)
                .Where(x => x.Header != null && x.Header.ContractCancelStatus == DlrContractCancelConst.Status.Approved && ctrNos.Contains(x.DlrContractNo))
                .ToListAsync();

        var allowedDealers = (!string.IsNullOrWhiteSpace(f.AreaCode) || !string.IsNullOrWhiteSpace(f.HTCStaffInCharge))
            ? contracts.Select(c => c.Header!.DealerCode).Concat(plans.Select(p => p.BusinessPlan!.DealerCode)).ToHashSet(StringComparer.OrdinalIgnoreCase)
            : null;
        if (allowedDealers != null)
            cars = cars.Where(c => allowedDealers.Contains(c.DealerCode)).ToList();

        var soldRetailCarIds = deals
            .Where(d => d.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved || d.DeliveryStatus == DlsDealConst.DeliveryStatus.Finish)
            .Select(d => d.CarId)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var now = DateTime.Today;
        var m0Date = now;
        var m1Date = now.AddMonths(1);
        var m2Date = now.AddMonths(2);
        static decimal GetPlanMonthRtl(BplBusinessPlanDtl? p, int month) => p == null ? 0m : month switch
        {
            1 => p.Rtl_QtyM1, 2 => p.Rtl_QtyM2, 3 => p.Rtl_QtyM3, 4 => p.Rtl_QtyM4,
            5 => p.Rtl_QtyM5, 6 => p.Rtl_QtyM6, 7 => p.Rtl_QtyM7, 8 => p.Rtl_QtyM8,
            9 => p.Rtl_QtyM9, 10 => p.Rtl_QtyM10, 11 => p.Rtl_QtyM11, 12 => p.Rtl_QtyM12,
            _ => 0m
        };

        var keys = cars.Select(c => (c.DealerCode, c.ModelCode, c.SpecCode, Color: c.ColorCode ?? ""))
            .Concat(contracts.Select(c => (c.Header!.DealerCode, c.ModelCode, c.SpecCode, Color: c.ColorCode)))
            .Where(k => string.IsNullOrWhiteSpace(f.DealerCode) || string.Equals(k.DealerCode, f.DealerCode.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(k => string.IsNullOrWhiteSpace(f.ModelCode) || string.Equals(k.ModelCode, f.ModelCode.Trim(), StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .ToList();

        var result = new List<Rpt_GoiYDatHangDto>();
        foreach (var k in keys)
        {
            var kDeals = deals.Where(d => d.Deal!.DealerCode == k.DealerCode && d.ModelCode == k.ModelCode && d.SpecCode == k.SpecCode).ToList();
            int CountM(int year, int month) => kDeals.Count(d => d.Deal!.DealDate.Year == year && d.Deal.DealDate.Month == month);
            var sum12 = kDeals.Count(d => d.Deal!.DealDate >= now.AddMonths(-12));
            var avgSale = Math.Round(sum12 / 12m, 0);

            var planM0 = plans.FirstOrDefault(p => p.BusinessPlan!.DealerCode == k.DealerCode && p.ModelCode == k.ModelCode && (p.BusinessPlan.YearPlan == m0Date.Year.ToString() || p.YearPlan == m0Date.Year.ToString()));
            var planM1 = plans.FirstOrDefault(p => p.BusinessPlan!.DealerCode == k.DealerCode && p.ModelCode == k.ModelCode && (p.BusinessPlan.YearPlan == m1Date.Year.ToString() || p.YearPlan == m1Date.Year.ToString())) ?? planM0;
            var planM2 = plans.FirstOrDefault(p => p.BusinessPlan!.DealerCode == k.DealerCode && p.ModelCode == k.ModelCode && (p.BusinessPlan.YearPlan == m2Date.Year.ToString() || p.YearPlan == m2Date.Year.ToString())) ?? planM0;
            var mn = GetPlanMonthRtl(planM0, m0Date.Month);
            var mn1 = GetPlanMonthRtl(planM1, m1Date.Month);
            var mn2 = GetPlanMonthRtl(planM2, m2Date.Month);
            var totalHtc = mn + mn1 + mn2;
            var qtyHdbl = contracts.Where(c => c.Header!.DealerCode == k.DealerCode && c.ModelCode == k.ModelCode && c.SpecCode == k.SpecCode)
                .Sum(c =>
                {
                    var liveCancel = cancelDtls.Where(x => x.DlrContractNo == c.DlrContractNo && x.ModelCode == c.ModelCode && x.SpecCode == c.SpecCode && x.ColorCode == c.ColorCode).Sum(x => x.Qty);
                    return Math.Max(0, c.Qty - c.QtyDelivery - Math.Max(c.QtyCancel, liveCancel));
                });
            // Tồn kho đại lý (InStock) + BO chưa xuất kho, loại bỏ xe đã bán lẻ khách hàng cuối
            var qtyTkboDauKy = cars.Count(c =>
                c.DealerCode == k.DealerCode && c.ModelCode == k.ModelCode && c.SpecCode == k.SpecCode
                && !soldRetailCarIds.Contains(c.CarId));
            var tkboCuoiKy = Math.Round(tkboMonths * avgSale, 0);
            var goiY = Math.Round(tkboCuoiKy + totalHtc - qtyTkboDauKy, 0);

            result.Add(new Rpt_GoiYDatHangDto
            {
                DealerCode = k.DealerCode,
                DealerName = k.DealerCode,
                ModelCode = k.ModelCode,
                Spec = k.SpecCode,
                ColorExtCode = k.Color,
                ColorExtNameVN = k.Color,
                Rtl_QtyMN = mn,
                Rtl_QtyMN1 = mn1,
                Rtl_QtyMN2 = mn2,
                QtyTotal_HTC = totalHtc,
                Qty_HDBL = qtyHdbl,
                Qty_TKBODauKy = qtyTkboDauKy,
                Qty_AvgSale = avgSale,
                Qty_TKBO = tkboMonths,
                Qty_TKBOCuoiKy = tkboCuoiKy,
                Qty_GoiYDatHang = goiY,
                T1_PreYear = CountM(now.Year - 1, 1), T2_PreYear = CountM(now.Year - 1, 2), T3_PreYear = CountM(now.Year - 1, 3),
                T4_PreYear = CountM(now.Year - 1, 4), T5_PreYear = CountM(now.Year - 1, 5), T6_PreYear = CountM(now.Year - 1, 6),
                T7_PreYear = CountM(now.Year - 1, 7), T8_PreYear = CountM(now.Year - 1, 8), T9_PreYear = CountM(now.Year - 1, 9),
                T10_PreYear = CountM(now.Year - 1, 10), T11_PreYear = CountM(now.Year - 1, 11), T12_PreYear = CountM(now.Year - 1, 12),
                T1 = CountM(now.Year, 1), T2 = CountM(now.Year, 2), T3 = CountM(now.Year, 3),
                T4 = CountM(now.Year, 4), T5 = CountM(now.Year, 5), T6 = CountM(now.Year, 6),
                T7 = CountM(now.Year, 7), T8 = CountM(now.Year, 8), T9 = CountM(now.Year, 9),
                T10 = CountM(now.Year, 10), T11 = CountM(now.Year, 11), T12 = CountM(now.Year, 12)
            });
        }
        return result.OrderBy(r => r.DealerCode).ThenBy(r => r.ModelCode).ThenBy(r => r.Spec).ToList();
    }

    public async Task<PagedResult<Rpt_GoiYDatHangDto>> SearchAsync(RptGoiYDatHangSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptGoiYDatHangSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DealerCode", r => r.DealerCode),
            ("ModelCode", r => r.ModelCode),
            ("Spec", r => r.Spec),
            ("ColorExtCode", r => r.ColorExtCode),
            ("Rtl_QtyMN", r => r.Rtl_QtyMN),
            ("Rtl_QtyMN1", r => r.Rtl_QtyMN1),
            ("Rtl_QtyMN2", r => r.Rtl_QtyMN2),
            ("QtyTotal_HTC", r => r.QtyTotal_HTC),
            ("Qty_HDBL", r => r.Qty_HDBL),
            ("Qty_TKBODauKy", r => r.Qty_TKBODauKy),
            ("Qty_AvgSale", r => r.Qty_AvgSale),
            ("Qty_TKBO", r => r.Qty_TKBO),
            ("Qty_TKBOCuoiKy", r => r.Qty_TKBOCuoiKy),
            ("Qty_GoiYDatHang", r => r.Qty_GoiYDatHang));
}

// ═══════════════════════════════════════════════════════════════════════════
// 23. RptGuaranteeDebit01 — Báo cáo công nợ bảo lãnh
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptGuaranteeDebit01Service
{
    Task<PagedResult<RptGuarantee_Debit_01Dto>> SearchAsync(RptGuaranteeDebit01SearchFilter filter);
    Task<PagedResult<RptGuarantee_Debit_01_DetailCarDto>> SearchDetailAsync(RptGuaranteeDebit01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptGuaranteeDebit01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptGuaranteeDebit01SearchFilter filter);
}

public class RptGuaranteeDebit01Service(AppDbContext db) : IRptGuaranteeDebit01Service
{
    private async Task<List<PmtGuarantee>> QueryHeadersAsync(RptGuaranteeDebit01SearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DateOpenFrom, f.DateOpenTo, TurboBWave2Errors.RptGuaranteeDebit01_InvalidGroupBy, "ngày phát hành BL");
        TurboBWave2ReportHelper.ValidateDateRange(f.DateEndFrom, f.DateEndTo, TurboBWave2Errors.RptGuaranteeDebit01_InvalidGroupBy, "ngày tất toán BL");

        var q = db.PmtGuarantees.AsNoTracking().Include(g => g.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.GuaranteeNo);
            q = q.Where(g => EF.Functions.Like(g.GuaranteeNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(g => g.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var bc = f.BankCode.Trim();
            q = q.Where(g => g.BankCode == bc);
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeStatus))
        {
            var gs = f.GuaranteeStatus.Trim();
            q = q.Where(g => g.GuaranteeStatus == gs);
        }
        if (f.DateOpenFrom.HasValue) q = q.Where(g => g.DateOpen >= f.DateOpenFrom.Value.Date);
        if (f.DateOpenTo.HasValue) q = q.Where(g => g.DateOpen <= f.DateOpenTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.DateEndFrom.HasValue) q = q.Where(g => g.DateEnd != null && g.DateEnd >= f.DateEndFrom.Value.Date);
        if (f.DateEndTo.HasValue) q = q.Where(g => g.DateEnd != null && g.DateEnd <= f.DateEndTo.Value.Date.AddDays(1).AddTicks(-1));

        return await q.OrderByDescending(g => g.DateOpen).AsNoTracking().ToListAsync();
    }

    private async Task<List<RptGuarantee_Debit_01Dto>> QueryAllAsync(RptGuaranteeDebit01SearchFilter filter)
    {
        var headers = await QueryHeadersAsync(filter);
        var pmtDetails = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => !string.IsNullOrEmpty(p.GuaranteeNo) && p.Payment != null && p.Payment.PaymentStatus == "F")
            .ToListAsync();

        return headers.Select(g =>
        {
            var actDtls = g.Details.Where(d => d.GuaranteeDetailStatus != "R" && d.GuaranteeDetailStatus != "C").ToList();
            var effDtls = actDtls.Where(d => (d.GuaranteeDetailStatus == "A" || d.GuaranteeDetailStatus == "F")
                && (!filter.SpecialPMGDStartDateTo.HasValue || (d.DateStart.HasValue && d.DateStart <= filter.SpecialPMGDStartDateTo.Value.Date.AddDays(1).AddTicks(-1))))
                .ToList();
            var effValue = effDtls.Sum(d => d.GuaranteeValue);
            var effReceived = pmtDetails
                .Where(p => p.GuaranteeNo == g.GuaranteeNo
                    && (!filter.SpecialPMPPaymentDateEndTo.HasValue || (p.Payment!.PaymentEndDate.HasValue && p.Payment.PaymentEndDate <= filter.SpecialPMPPaymentDateEndTo.Value.Date.AddDays(1).AddTicks(-1))))
                .Sum(p => p.Amount);
            var discVal = effDtls.Sum(d => d.PMPDDiscount_Sum);

            return new RptGuarantee_Debit_01Dto
            {
                GUARANTEENO = g.GuaranteeNo,
                DEALERCODE = g.DealerCode,
                BANKCODE = g.BankCode,
                BANKGUARANTEENO = g.BankGuaranteeNo,
                DATEOPEN = g.DateOpen,
                DATEEND = g.DateEnd,
                DATEEXPIRED = g.DateExpired,
                TERM = g.Term,
                TERMACTUAL = g.TermActual,
                TERMWARNING = g.TermWarning,
                TOTALAMOUNT = g.TotalAmount,
                DISCOUNTPMTDATE = g.DiscountPmtDate,
                DISCOUNTPMTVALUE = g.DiscountPmtValue ?? 0m,
                GUARANTEESTATUS = g.GuaranteeStatus,
                CREATEDDATE = g.CreatedDate,
                CREATEDBY = g.CreatedBy,
                APPROVEDDATE = g.ApprovedDate,
                APPROVEDBY = g.ApprovedBy,
                REMARK = g.Remark,
                LOGLUDATETIME = g.LogLUDateTime,
                LOGLUBY = g.LogLUBy,
                BANKCODEMONITOR = g.BankCodeMonitor,
                DATEEND_DISCOUNT = g.DateEnd_Discount,
                GUARANTEETYPE = g.GuaranteeType,
                REMARKREJECT = g.RemarkReject,
                DATERECIEVEGRTROOT = g.DateRecieveGrtRoot,
                TYPEFEE = g.TypeFee,
                FEE = g.Fee ?? 0m,
                TT_ALLCOUNT = g.Details.Count,
                TT_ALLVALUE = g.Details.Sum(d => d.GuaranteeValue),
                TT_ACTCOUNT = actDtls.Count,
                TT_ACTVALUE = actDtls.Sum(d => d.GuaranteeValue),
                TT_EFFCOUNT = effDtls.Count,
                TT_EFFVALUE = effValue,
                TT_EFFRECEIVED = effReceived,
                TT_DISCOUNTVALUE = discVal,
                TT_EFFREMAIN = effValue - effReceived,
                BANKNAME = g.BankName ?? g.BankCode,
                ZONECODE = filter.ZoneCode,
                ZONENAME = filter.ZoneCode
            };
        }).ToList();
    }

    public async Task<PagedResult<RptGuarantee_Debit_01Dto>> SearchAsync(RptGuaranteeDebit01SearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAllAsync(filter), filter.PageIndex, filter.PageSize);

    private async Task<List<RptGuarantee_Debit_01_DetailCarDto>> QueryAllDetailsAsync(RptGuaranteeDebit01SearchFilter filter)
    {
        var headers = await QueryHeadersAsync(filter);
        var gNos = headers.Select(g => g.GuaranteeNo).ToHashSet();
        var pmts = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => p.GuaranteeNo != null && gNos.Contains(p.GuaranteeNo) && p.Payment != null && p.Payment.PaymentStatus == "F")
            .ToListAsync();
        if (filter.SpecialPMPPaymentDateEndTo.HasValue)
        {
            var dtPay = filter.SpecialPMPPaymentDateEndTo.Value.Date.AddDays(1).AddTicks(-1);
            pmts = pmts.Where(p => p.Payment!.PaymentEndDate.HasValue && p.Payment.PaymentEndDate <= dtPay).ToList();
        }

        var details = new List<RptGuarantee_Debit_01_DetailCarDto>();
        foreach (var g in headers)
        {
            foreach (var d in g.Details.Where(x => (x.GuaranteeDetailStatus == "A" || x.GuaranteeDetailStatus == "F")
                && (!filter.SpecialPMGDStartDateTo.HasValue || (x.DateStart.HasValue && x.DateStart <= filter.SpecialPMGDStartDateTo.Value.Date.AddDays(1).AddTicks(-1)))))
            {
                var carPmts = pmts.Where(p => p.GuaranteeNo == g.GuaranteeNo && p.CarId == d.CarId).ToList();
                var latestPmt = carPmts.OrderByDescending(p => p.Payment?.PaymentEndDate).FirstOrDefault();
                details.Add(new RptGuarantee_Debit_01_DetailCarDto
                {
                    CarId = d.CarId,
                    VIN = d.VIN,
                    DealerCode = g.DealerCode,
                    ZoneCode = filter.ZoneCode,
                    ZoneName = filter.ZoneCode,
                    PMGDGuaranteeNo = d.GuaranteeNo,
                    PMGDGuaranteeValue = d.GuaranteeValue,
                    PMGDGuaranteeValueOrg = d.GuaranteeValueOrg,
                    PMGDDateStart = d.DateStart,
                    PMGDDateEnd = d.DateEnd,
                    PMGDGuaranteeDetailStatus = d.GuaranteeDetailStatus,
                    PMGDateOpen = g.DateOpen,
                    PMGDateEnd = g.DateEnd,
                    PMPDPaymentNo = carPmts.Count == 0 ? null : string.Join(", ", carPmts.Select(p => p.PaymentNo).Distinct()),
                    PMPDAmount = carPmts.Sum(p => p.Amount),
                    PMPPaymentEndDate = latestPmt?.Payment?.PaymentEndDate,
                    PMPPaymentStatus = latestPmt?.Payment?.PaymentStatus
                });
            }
        }
        return details;
    }

    public async Task<PagedResult<RptGuarantee_Debit_01_DetailCarDto>> SearchDetailAsync(RptGuaranteeDebit01SearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAllDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptGuaranteeDebit01SearchFilter filter)
    {
        var allRows = await QueryAllAsync(filter);
        return TurboBWave2ReportHelper.BuildCsv(allRows,
            ("GUARANTEENO", r => r.GUARANTEENO),
            ("DEALERCODE", r => r.DEALERCODE),
            ("BANKCODE", r => r.BANKCODE),
            ("BANKNAME", r => r.BANKNAME),
            ("DATEOPEN", r => r.DATEOPEN),
            ("DATEEXPIRED", r => r.DATEEXPIRED),
            ("TOTALAMOUNT", r => r.TOTALAMOUNT),
            ("TT_EFFCOUNT", r => r.TT_EFFCOUNT),
            ("TT_EFFVALUE", r => r.TT_EFFVALUE),
            ("TT_EFFRECEIVED", r => r.TT_EFFRECEIVED),
            ("TT_DISCOUNTVALUE", r => r.TT_DISCOUNTVALUE),
            ("TT_EFFREMAIN", r => r.TT_EFFREMAIN),
            ("GUARANTEESTATUS", r => r.GUARANTEESTATUS));
    }

    public async Task<byte[]> ExportDetailCsvAsync(RptGuaranteeDebit01SearchFilter filter)
    {
        var allRows = await QueryAllDetailsAsync(filter);
        return TurboBWave2ReportHelper.BuildCsv(allRows,
            ("CarId", r => r.CarId),
            ("VIN", r => r.VIN),
            ("DealerCode", r => r.DealerCode),
            ("PMGDGuaranteeNo", r => r.PMGDGuaranteeNo),
            ("PMGDGuaranteeValue", r => r.PMGDGuaranteeValue),
            ("PMPDPaymentNo", r => r.PMPDPaymentNo),
            ("PMPDAmount", r => r.PMPDAmount),
            ("PMPPaymentStatus", r => r.PMPPaymentStatus));
    }
}

// ═══════════════════════════════════════════════════════════════════════════
// 24. RptHMCReportV2 — Báo cáo gửi HMC V2 (CKD A26BX / CBU A26AD)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptHMCReportV2Service
{
    Task<PagedResult<RptHMCReport_V2Dto>> SearchAsync(RptHMCReportV2SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptHMCReportV2SearchFilter filter);
}

public class RptHMCReportV2Service(AppDbContext db) : IRptHMCReportV2Service
{
    private static RptHMCReport_V2Dto MapHmcRow(int seq, string assembly, string deliveryType, string? dealerCode, string vin, DateTime rptDate, string? salesType)
    {
        var dt = deliveryType.PadRight(3, '0');
        var st = (salesType ?? "").PadRight(2, ' ');
        var distributor = string.Equals(assembly, "CBU", StringComparison.OrdinalIgnoreCase) ? "A26AD" : "A26BX";
        return new RptHMCReport_V2Dto
        {
            SEQUENCE = seq.ToString("D5", CultureInfo.InvariantCulture),
            DISTRIBUTORCODE = distributor,
            DEALERCODE = dealerCode,
            TRANSACTIONDATE = rptDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
            VIN = vin,
            F = dt[0].ToString(),
            G = dt[1].ToString(),
            H = dt[2].ToString(),
            I = "A",
            J = deliveryType == "010" ? "A" : "C",
            K = deliveryType == "001" ? "A" : "C",
            L = deliveryType == "010" ? "B" : (deliveryType == "001" ? "C" : "A"),
            M = deliveryType == "010" ? "A" : (deliveryType == "001" ? "B" : "C"),
            N = string.IsNullOrWhiteSpace(salesType) ? "" : st[0].ToString(),
            O = string.IsNullOrWhiteSpace(salesType) ? "" : st[1].ToString(),
            CREATEDDATE = rptDate,
            AssemblyStatus = string.Equals(assembly, "CBU", StringComparison.OrdinalIgnoreCase) ? "CBU" : "CKD",
            DeliveryType = deliveryType
        };
    }

    private async Task<List<RptHMCReport_V2Dto>> QueryAsync(RptHMCReportV2SearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.RptDateFrom, f.RptDateTo, TurboBWave2Errors.RptHMCReportV2_InvalidInput, "ngày báo cáo HMC");

        var df = f.RptDateFrom?.Date ?? DateTime.Today.AddYears(-1);
        var dt = f.RptDateTo?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Today.AddDays(1).AddTicks(-1);

        var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1" && !string.IsNullOrEmpty(c.VIN)).ToListAsync();
        var vins = await db.CarVins.AsNoTracking().ToDictionaryAsync(v => v.VIN);
        var dlv = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
            .ToListAsync();
        var deals = await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.Deal.SalesType != "F6" && d.Deal.SalesType != "F7")
            .ToListAsync();

        var raw = new List<(string Assembly, string DeliveryType, string? DealerCode, string VIN, DateTime Date, string? SalesType)>();

        foreach (var d in deals.Where(x => (x.DeliveryDate ?? x.Deal!.DealDate) >= df && (x.DeliveryDate ?? x.Deal!.DealDate) <= dt))
        {
            var car = cars.FirstOrDefault(c => c.CarId == d.CarId);
            var vin = d.VIN ?? car?.VIN;
            if (string.IsNullOrWhiteSpace(vin)) continue;
            var asm = car?.AssemblyStatus ?? "CKD";
            raw.Add((asm, "001", d.Deal!.DealerCode, vin, d.DeliveryDate ?? d.Deal.DealDate, d.Deal.SalesType));
        }

        foreach (var o in dlv.Where(x => (x.DeliveryOrder!.ApprovedDate2 ?? x.DeliveryOrder.CreatedDate) >= df && (x.DeliveryOrder.ApprovedDate2 ?? x.DeliveryOrder.CreatedDate) <= dt))
        {
            var car = cars.FirstOrDefault(c => c.CarId == o.CarId);
            var vin = o.DeliveryVIN ?? car?.VIN;
            if (string.IsNullOrWhiteSpace(vin)) continue;
            var asm = car?.AssemblyStatus ?? "CKD";
            raw.Add((asm, "010", o.DeliveryOrder!.DealerCode, vin, o.DeliveryOrder.ApprovedDate2 ?? o.DeliveryOrder.CreatedDate, null));
        }

        foreach (var kv in vins.Values.Where(v => (v.StoreDate ?? v.LogLUDateTime) >= df && (v.StoreDate ?? v.LogLUDateTime) <= dt))
        {
            var car = cars.FirstOrDefault(c => c.VIN == kv.VIN);
            raw.Add((car?.AssemblyStatus ?? "CKD", "100", car?.DealerCode, kv.VIN, kv.StoreDate ?? kv.LogLUDateTime, null));
        }

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            raw = raw.Where(x => string.Equals(x.DealerCode, dc, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(f.AssemblyStatus))
        {
            var asm = f.AssemblyStatus.Trim();
            raw = raw.Where(x => string.Equals(x.Assembly, asm, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vKw = f.VIN.Trim();
            raw = raw.Where(x => x.VIN.Contains(vKw, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var ordered = raw.OrderByDescending(x => x.DeliveryType).ThenBy(x => x.VIN).ToList();
        return ordered.Select((r, idx) => MapHmcRow(idx + 1, r.Assembly, r.DeliveryType, r.DealerCode, r.VIN, r.Date, r.SalesType)).ToList();
    }

    public async Task<PagedResult<RptHMCReport_V2Dto>> SearchAsync(RptHMCReportV2SearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptHMCReportV2SearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("SEQUENCE", r => r.SEQUENCE),
            ("DISTRIBUTORCODE", r => r.DISTRIBUTORCODE),
            ("DEALERCODE", r => r.DEALERCODE),
            ("TRANSACTIONDATE", r => r.TRANSACTIONDATE),
            ("VIN", r => r.VIN),
            ("F", r => r.F), ("G", r => r.G), ("H", r => r.H), ("I", r => r.I), ("J", r => r.J),
            ("K", r => r.K), ("L", r => r.L), ("M", r => r.M), ("N", r => r.N), ("O", r => r.O),
            ("AssemblyStatus", r => r.AssemblyStatus),
            ("DeliveryType", r => r.DeliveryType));
}

// ═══════════════════════════════════════════════════════════════════════════
// 25. RptHRSalesMan — Báo cáo nhân sự bán hàng theo Đại lý / Vùng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptHRSalesManService
{
    Task<PagedResult<Rpt_HRSalesManDto>> SearchAsync(RptHRSalesManSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptHRSalesManSearchFilter filter);
}

public class RptHRSalesManService(AppDbContext db) : IRptHRSalesManService
{
    private async Task<List<Rpt_HRSalesManDto>> QueryAsync(RptHRSalesManSearchFilter f)
    {
        var mode = string.IsNullOrWhiteSpace(f.ReportMode) ? "Dealer" : f.ReportMode.Trim();
        var errCode = string.Equals(mode, "Area", StringComparison.OrdinalIgnoreCase)
            ? TurboBWave2Errors.RptHRSalesMan_TypeArea
            : TurboBWave2Errors.RptHRSalesMan_TypeDealer;

        if (!string.Equals(mode, "Dealer", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(mode, "Area", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(errCode, $"Chế độ báo cáo nhân sự '{mode}' không hợp lệ (Dealer|Area).", 400);

        var (mFrom, mTo) = TurboBWave2ReportHelper.ValidateMonthRange(f.HRMonthFrom, f.HRMonthTo, errCode, "tháng nhân sự");

        var q = db.MstSalesMen.AsNoTracking().Where(s => s.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(s => s.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SMType))
        {
            var st = f.SMType.Trim();
            q = q.Where(s => s.SMType == st);
        }
        if (!string.IsNullOrWhiteSpace(f.AreaCode))
        {
            var ac = f.AreaCode.Trim();
            q = q.Where(s => s.ProvinceCode == ac || s.ProvinceName == ac);
        }

        var isArea = string.Equals(mode, "Area", StringComparison.OrdinalIgnoreCase);
        var people = await q.AsNoTracking().ToListAsync();
        var rows = people.GroupBy(s =>
        {
            var dt = s.SMStartDate ?? s.LogLUDateTime;
            var ym = dt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            return new
            {
                DealerCode = isArea ? "" : s.DealerCode,
                DealerName = isArea ? "" : (s.DealerName ?? s.DealerCode),
                AreaCode = s.ProvinceCode ?? "ALL",
                HRMonth = ym,
                Quy = (dt.Month - 1) / 3 + 1,
                dt.Year,
                s.SMType
            };
        })
        .Where(g => (string.IsNullOrEmpty(mFrom) || string.CompareOrdinal(g.Key.HRMonth, mFrom) >= 0)
                 && (string.IsNullOrEmpty(mTo) || string.CompareOrdinal(g.Key.HRMonth, mTo) <= 0))
        .Select(g => new Rpt_HRSalesManDto
        {
            DEALERCODE = g.Key.DealerCode,
            DEALERNAME = g.Key.DealerName,
            AREACODE = g.Key.AreaCode,
            HRMONTH = g.Key.HRMonth,
            QUY = g.Key.Quy,
            YEAR = g.Key.Year,
            SMTYPE = g.Key.SMType,
            TOTALQTYSMWORKING = g.Count(s => s.SMStatus != MstSalesManConst.Status.NghiViec),
            TOTALQTYSMNOWORKING = g.Count(s => s.SMStatus == MstSalesManConst.Status.NghiViec)
        })
        .OrderByDescending(x => x.HRMONTH).ThenBy(x => x.AREACODE).ThenBy(x => x.DEALERCODE)
        .ToList();

        return rows;
    }

    public async Task<PagedResult<Rpt_HRSalesManDto>> SearchAsync(RptHRSalesManSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptHRSalesManSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DEALERCODE", r => r.DEALERCODE),
            ("DEALERNAME", r => r.DEALERNAME),
            ("AREACODE", r => r.AREACODE),
            ("HRMONTH", r => r.HRMONTH),
            ("QUY", r => r.QUY),
            ("YEAR", r => r.YEAR),
            ("SMTYPE", r => r.SMTYPE),
            ("TOTALQTYSMWORKING", r => r.TOTALQTYSMWORKING),
            ("TOTALQTYSMNOWORKING", r => r.TOTALQTYSMNOWORKING));
}

// ═══════════════════════════════════════════════════════════════════════════
// 26. RptMapVIN — Báo cáo tình trạng Map VIN
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptMapVINService
{
    Task<PagedResult<Rpt_MapVINDto>> SearchAsync(RptMapVINSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptMapVINSearchFilter filter);
}

public class RptMapVINService(AppDbContext db) : IRptMapVINService
{
    private async Task<List<Rpt_MapVINDto>> QueryAsync(RptMapVINSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.MapVINDateFrom, f.MapVINDateTo, TurboBWave2Errors.RptMapVIN_Get, "ngày Map VIN");

        var q = db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1" && !string.IsNullOrEmpty(c.VIN));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.SOCode);
            q = q.Where(c => c.SOCode != null && EF.Functions.Like(c.SOCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = TurboBWave2ReportHelper.LikePat(f.VIN);
            q = q.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.MapVINStorage))
        {
            var st = f.MapVINStorage.Trim();
            q = q.Where(c => c.MapVINStorage == st);
        }
        if (!string.IsNullOrWhiteSpace(f.MapVINType))
        {
            var mt = f.MapVINType.Trim();
            q = q.Where(c => c.MapVINType == mt);
        }
        if (f.MapVINDateFrom.HasValue)
        {
            var df = f.MapVINDateFrom.Value.Date;
            q = q.Where(c => c.MapVINDate != null && c.MapVINDate >= df);
        }
        if (f.MapVINDateTo.HasValue)
        {
            var dt = f.MapVINDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.MapVINDate != null && c.MapVINDate <= dt);
        }

        var cars = await q.OrderByDescending(c => c.MapVINDate).AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var vinKeys = cars.Where(c => !string.IsNullOrEmpty(c.VIN)).Select(c => c.VIN!).Distinct().ToList();
        var vins = await db.CarVins.AsNoTracking().Where(v => vinKeys.Contains(v.VIN)).ToDictionaryAsync(v => v.VIN);
        var soKeys = cars.Where(c => !string.IsNullOrEmpty(c.SOCode)).Select(c => c.SOCode!).Distinct().ToList();
        var orders = await db.OrdSalesOrderRoots.AsNoTracking().Where(o => soKeys.Contains(o.SORCode)).ToDictionaryAsync(o => o.SORCode);
        var depositPmts = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => carIds.Contains(p.CarId) && string.IsNullOrEmpty(p.GuaranteeNo) && p.Payment != null
                     && (p.Payment.PaymentStatus == CarCarConst.Stage.Approved || p.Payment.PaymentStatus == CarCarConst.Stage.Finished))
            .ToListAsync();
        var grtDtls = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => carIds.Contains(d.CarId) && (d.GuaranteeDetailStatus == CarCarConst.Stage.Approved || d.GuaranteeDetailStatus == CarCarConst.Stage.Finished))
            .ToListAsync();

        return cars.Select(c =>
        {
            CarVin? cv = null;
            if (!string.IsNullOrEmpty(c.VIN)) vins.TryGetValue(c.VIN, out cv);
            OrdSalesOrderRoot? ord = null;
            if (!string.IsNullOrEmpty(c.SOCode)) orders.TryGetValue(c.SOCode, out ord);

            var carDep = depositPmts.Where(p => string.Equals(p.CarId, c.CarId, StringComparison.OrdinalIgnoreCase)).ToList();
            var carGrt = grtDtls.Where(g => string.Equals(g.CarId, c.CarId, StringComparison.OrdinalIgnoreCase)).ToList();
            var depPaid = carDep.Sum(p => p.Amount);
            var grtVal = carGrt.Sum(g => g.GuaranteeValue);
            DateTime? cocCompletedDate = null;
            if (c.UnitPriceActual > 0m && depPaid + grtVal >= c.UnitPriceActual)
            {
                cocCompletedDate = grtVal >= c.UnitPriceActual
                    ? carGrt.Max(g => (DateTime?)g.Guarantee?.DateOpen)
                    : carDep.Max(p => p.Payment?.PaymentEndDate);
            }

            return new Rpt_MapVINDto
            {
                CARID = c.CarId,
                DEALERCODE = c.DealerCode,
                MD_DEALERCODE = c.DealerCode,
                MD_DEALERNAME = ord?.DealerName ?? c.DealerCode,
                MCS_SPECCODE = c.SpecCode,
                MCS_SPECDESCRIPTION = c.SpecDescription,
                MCC_COLORCODE = c.ColorCode,
                MCC_COLORNAME = c.ColorCode,
                CV_VIN = c.VIN,
                CV_SPECCODE = cv?.ActualSpec ?? cv?.SpecCode ?? c.SpecCode,
                CV_SPECDESCRIPTION = cv?.InvoiceSpecName ?? c.SpecDescription,
                CV_COLORCODE = cv?.ColorCode ?? c.ColorCode,
                CV_COLORNAME = cv?.ColorCode ?? c.ColorCode,
                MAPVINDATE = c.MapVINDate,
                MAPVINBY = c.MapVINBy,
                MAPVINSTORAGE = c.MapVINStorage ?? cv?.StorageCodeCurrent,
                OSO_CREATEDDATE = ord?.CreateDTime,
                OSO_APPROVEDDATE2 = ord?.ApprDTime,
                OSO_SOTYPE = ord?.SOType,
                OSO_SOCODE = c.SOCode,
                CV_PRODUCTIONMONTH = cv?.ProductionMonth,
                STOREDATE = cv?.StoreDate,
                COCONLY_COMPLETEDDATE = cocCompletedDate,
                OSOD_APPROVEDDATE = c.ApprovedDate
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_MapVINDto>> SearchAsync(RptMapVINSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptMapVINSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("CARID", r => r.CARID),
            ("DEALERCODE", r => r.DEALERCODE),
            ("CV_VIN", r => r.CV_VIN),
            ("MCS_SPECCODE", r => r.MCS_SPECCODE),
            ("MCS_SPECDESCRIPTION", r => r.MCS_SPECDESCRIPTION),
            ("MCC_COLORCODE", r => r.MCC_COLORCODE),
            ("MAPVINDATE", r => r.MAPVINDATE),
            ("MAPVINBY", r => r.MAPVINBY),
            ("MAPVINSTORAGE", r => r.MAPVINSTORAGE),
            ("OSO_SOCODE", r => r.OSO_SOCODE),
            ("CV_PRODUCTIONMONTH", r => r.CV_PRODUCTIONMONTH),
            ("STOREDATE", r => r.STOREDATE));
}

// ═══════════════════════════════════════════════════════════════════════════
// 27. RptMaster — Báo cáo tổng hợp Master 8 nhánh theo 12 tháng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptMasterService
{
    Task<PagedResult<RptMasterDto>> SearchAsync(RptMasterSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptMasterSearchFilter filter);
}

public class RptMasterService(AppDbContext db) : IRptMasterService
{
    private static readonly HashSet<string> ValidSections = new(StringComparer.OrdinalIgnoreCase)
    {
        "BanLe", "BanBuonHTC", "NhapHang", "Shipping", "TonKhoHTC", "TonKhoDaiLy", "DatHang", "SanXuat"
    };

    private async Task<List<RptMasterDto>> QueryAsync(RptMasterSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.TDateFrom, f.TDateTo, TurboBWave2Errors.RptMaster_InvalidInput, "báo cáo Master");
        var section = string.IsNullOrWhiteSpace(f.ReportSection) ? "BanLe" : f.ReportSection.Trim();
        if (!ValidSections.Contains(section))
            throw new CarDomainException(TurboBWave2Errors.RptMaster_InvalidInput, $"Nhánh báo cáo Master '{section}' không hợp lệ.", 400);

        var df = f.TDateFrom?.Date ?? new DateTime(DateTime.Today.Year, 1, 1);
        var dt = f.TDateTo?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Today.AddDays(1).AddTicks(-1);
        var dealerFilter = string.IsNullOrWhiteSpace(f.DealerCode) ? null : f.DealerCode.Trim();
        var modelFilter = string.IsNullOrWhiteSpace(f.ModelCode) ? null : f.ModelCode.Trim();
        var specFilter = string.IsNullOrWhiteSpace(f.SpecCode) ? null : f.SpecCode.Trim();

        var events = new List<(string Model, string? ModelName, string Spec, string? SpecDesc, string Color, int Month, int Qty)>();

        if (string.Equals(section, "BanLe", StringComparison.OrdinalIgnoreCase))
        {
            var items = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
                .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.Deal.DealDate >= df && d.Deal.DealDate <= dt)
                .ToListAsync();
            foreach (var x in items.Where(x => dealerFilter == null || x.Deal!.DealerCode == dealerFilter))
                events.Add((x.ModelCode ?? "", x.ModelName, x.SpecCode ?? "", x.SpecDescription, x.ColorCode ?? "", x.Deal!.DealDate.Month, 1));
        }
        else if (string.Equals(section, "BanBuonHTC", StringComparison.OrdinalIgnoreCase))
        {
            var items = await db.CarDeliveryOrderDetails.AsNoTracking().Include(d => d.DeliveryOrder)
                .Where(d => d.DeliveryOrder != null && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
                .ToListAsync();
            foreach (var x in items.Where(x => (dealerFilter == null || x.DeliveryOrder!.DealerCode == dealerFilter)
                && (x.DeliveryOutDate ?? x.DeliveryOrder!.CreatedDate) >= df
                && (x.DeliveryOutDate ?? x.DeliveryOrder!.CreatedDate) <= dt))
                events.Add((x.ModelCode ?? "", x.ModelCode, x.SpecCode ?? "", x.SpecDescription, x.ColorCode ?? "", (x.DeliveryOutDate ?? x.DeliveryOrder!.CreatedDate).Month, 1));
        }
        else if (string.Equals(section, "DatHang", StringComparison.OrdinalIgnoreCase))
        {
            var items = await db.OrdSalesOrderRootDetails.AsNoTracking().Include(d => d.SalesOrderRoot)
                .Where(d => d.SalesOrderRoot != null && d.SalesOrderRoot.LUDTime >= df && d.SalesOrderRoot.LUDTime <= dt)
                .ToListAsync();
            foreach (var x in items.Where(x => dealerFilter == null || x.SalesOrderRoot!.DealerCode == dealerFilter))
                events.Add((x.ModelCode, x.ModelName, x.SpecCode, x.SpecDescription, x.ColorCode, x.SalesOrderRoot!.LUDTime.Month, x.RequestedQuantity));
        }
        else if (string.Equals(section, "NhapHang", StringComparison.OrdinalIgnoreCase))
        {
            // Nhập hàng thực tế: CBU theo CtPackingList.ShippingDateEnd; CKD theo CarVin.CODate (Report.2.cs:23845-23915)
            var vins = await db.CarVins.AsNoTracking().ToListAsync();
            var pls = await db.CtPackingLists.AsNoTracking().Where(p => p.ShippingDateEnd != null).ToDictionaryAsync(p => p.PackingListNo);
            foreach (var v in vins)
            {
                DateTime? evtDate = null;
                if (!string.IsNullOrEmpty(v.PackingListNo) && pls.TryGetValue(v.PackingListNo, out var pl))
                    evtDate = pl.ShippingDateEnd;
                else if (string.IsNullOrEmpty(v.PackingListNo))
                    evtDate = v.CODate;
                if (evtDate.HasValue && evtDate.Value >= df && evtDate.Value <= dt)
                    events.Add((v.ModelCode ?? "", v.ModelCode, v.ActualSpec ?? v.SpecCode ?? "", v.InvoiceSpecName, v.ColorCode ?? "", evtDate.Value.Month, 1));
            }
        }
        else if (string.Equals(section, "TonKhoHTC", StringComparison.OrdinalIgnoreCase))
        {
            // Tồn kho HTC: CarVins tại kho HTC loại trừ xe đã xuất kho LXX (ConfirmStatus A/F) hoặc đã bán lẻ (Report.1.cs:22150-22240)
            var vins = await db.CarVins.AsNoTracking().ToListAsync();
            var shippedVins = (await db.CarDeliveryOrderDetails.AsNoTracking().Include(d => d.DeliveryOrder)
                .Where(d => d.DeliveryOrder != null && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
                .ToListAsync())
                .Where(d => !string.IsNullOrEmpty(d.DeliveryVIN) && (d.DeliveryOutDate ?? d.DeliveryOrder!.CreatedDate) <= dt)
                .Select(d => d.DeliveryVIN!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var soldVins = (await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
                .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved && d.Deal.DealDate <= dt)
                .ToListAsync())
                .Where(d => !string.IsNullOrEmpty(d.VIN))
                .Select(d => d.VIN!)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var v in vins)
            {
                if (shippedVins.Contains(v.VIN) || soldVins.Contains(v.VIN)) continue;
                var stockDate = v.StoreDate ?? v.CODate ?? v.LogLUDateTime;
                if (stockDate >= df && stockDate <= dt)
                    events.Add((v.ModelCode ?? "", v.ModelCode, v.ActualSpec ?? v.SpecCode ?? "", v.InvoiceSpecName, v.ColorCode ?? "", stockDate.Month, 1));
            }
        }
        else if (string.Equals(section, "SanXuat", StringComparison.OrdinalIgnoreCase))
        {
            // Sản xuất: PI CBU theo ProductionMonth trừ lượng đã xuất tàu trong kỳ + xe CKD nhập CO (Common.cs:11735-11918)
            var mFromPi = df.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var mToPi = dt.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var pis = await db.OrdPerformanceInvoiceDetails.AsNoTracking().Include(d => d.Header)
                .Where(d => d.Header != null)
                .ToListAsync();
            var shippedCbu = await db.CarVins.AsNoTracking()
                .Join(db.CtPackingLists.AsNoTracking().Where(p => p.ShippingDateStart >= df && p.ShippingDateStart <= dt),
                    v => v.PackingListNo, p => p.PackingListNo, (v, p) => new { v.ModelCode, Spec = v.ActualSpec ?? v.SpecCode ?? "", v.ColorCode, p.ContractNo })
                .ToListAsync();
            foreach (var d in pis)
            {
                var pm = string.IsNullOrWhiteSpace(d.ProductionMonth) ? d.Header!.ProductionMonth : d.ProductionMonth;
                if (string.IsNullOrEmpty(pm) || string.CompareOrdinal(pm, mFromPi) < 0 || string.CompareOrdinal(pm, mToPi) > 0) continue;
                if (!DateTime.TryParseExact(pm + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var pmDate)) continue;
                var shippedCount = shippedCbu.Count(s => s.ModelCode == d.ModelCode && s.Spec == d.SpecCode && (s.ColorCode ?? "") == d.ColorCode && (string.IsNullOrEmpty(d.ContractNo) || s.ContractNo == d.ContractNo));
                var qty = Math.Max(0, d.Quantity - shippedCount);
                if (qty > 0) events.Add((d.ModelCode, d.ModelCode, d.SpecCode, d.SpecCode, d.ColorCode, pmDate.Month, qty));
            }
            var ckdVins = await db.CarVins.AsNoTracking()
                .Where(v => string.IsNullOrEmpty(v.PackingListNo) && v.CODate != null && v.CODate >= df && v.CODate <= dt)
                .ToListAsync();
            foreach (var v in ckdVins)
                events.Add((v.ModelCode ?? "", v.ModelCode, v.ActualSpec ?? v.SpecCode ?? "", v.InvoiceSpecName, v.ColorCode ?? "", v.CODate!.Value.Month, 1));
        }
        else if (string.Equals(section, "Shipping", StringComparison.OrdinalIgnoreCase))
        {
            // Đang vận chuyển biển: PL có ShippingDateStart trong kỳ và chưa cập cảng hoặc cập cảng khác tháng (Report.2.cs:23978-24008)
            var pls = await db.CtPackingLists.AsNoTracking()
                .Where(p => p.ShippingDateStart != null && p.ShippingDateStart >= df && p.ShippingDateStart <= dt)
                .ToDictionaryAsync(p => p.PackingListNo);
            var vins = await db.CarVins.AsNoTracking().Where(v => v.PackingListNo != null).ToListAsync();
            foreach (var v in vins)
            {
                if (!pls.TryGetValue(v.PackingListNo!, out var pl) || !pl.ShippingDateStart.HasValue) continue;
                var start = pl.ShippingDateStart.Value;
                if (pl.ShippingDateEnd.HasValue && pl.ShippingDateEnd.Value.Year == start.Year && pl.ShippingDateEnd.Value.Month == start.Month) continue;
                events.Add((v.ModelCode ?? "", v.ModelCode, v.ActualSpec ?? v.SpecCode ?? "", v.InvoiceSpecName, v.ColorCode ?? "", start.Month, 1));
            }
        }
        else
        {
            // TonKhoDaiLy: Xe đại lý đã duyệt giao/nhận (DeliveryStatus == A) và chưa bán lẻ khách hàng cuối (Common.cs:9727-9935)
            var cars = await db.CarCars.AsNoTracking()
                .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelType == CarCarConst.CancelType.NONE && c.DeliveryStatus == CarCarConst.Stage.Approved)
                .ToListAsync();
            var soldRetailCarIds = (await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
                .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved && d.Deal.DealDate <= dt)
                .ToListAsync())
                .Select(d => d.CarId)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var c in cars.Where(c => (dealerFilter == null || c.DealerCode == dealerFilter) && !soldRetailCarIds.Contains(c.CarId)))
            {
                var stockDate = c.ApprovedDate ?? c.CreatedDate;
                if (stockDate >= df && stockDate <= dt)
                    events.Add((c.ModelCode, c.ModelCode, c.SpecCode, c.SpecDescription, c.ColorCode ?? "", stockDate.Month, 1));
            }
        }

        if (modelFilter != null) events = events.Where(e => string.Equals(e.Model, modelFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        if (specFilter != null) events = events.Where(e => string.Equals(e.Spec, specFilter, StringComparison.OrdinalIgnoreCase)).ToList();

        var grouped = events.GroupBy(e => (e.Model, e.Spec, e.Color))
            .OrderBy(g => g.Key.Model).ThenBy(g => g.Key.Spec).ThenBy(g => g.Key.Color)
            .Select((g, i) =>
            {
                int M(int m) => g.Where(x => x.Month == m).Sum(x => x.Qty);
                return new RptMasterDto
                {
                    Section = section,
                    INDEX = i + 1,
                    CVMODELCODE = g.Key.Model,
                    MODELNAME = g.First().ModelName ?? g.Key.Model,
                    CVACTUALSPEC = g.Key.Spec,
                    AC_SPECDESCRIPTION = g.First().SpecDesc ?? g.Key.Spec,
                    CVCOLORCODE = g.Key.Color,
                    COLORNAME = g.Key.Color,
                    Month_1 = M(1), Month_2 = M(2), Month_3 = M(3), Month_4 = M(4),
                    Month_5 = M(5), Month_6 = M(6), Month_7 = M(7), Month_8 = M(8),
                    Month_9 = M(9), Month_10 = M(10), Month_11 = M(11), Month_12 = M(12),
                    Total = g.Sum(x => x.Qty)
                };
            }).ToList();

        return grouped;
    }

    public async Task<PagedResult<RptMasterDto>> SearchAsync(RptMasterSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptMasterSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("Section", r => r.Section), ("INDEX", r => r.INDEX),
            ("CVMODELCODE", r => r.CVMODELCODE), ("CVACTUALSPEC", r => r.CVACTUALSPEC),
            ("AC_SPECDESCRIPTION", r => r.AC_SPECDESCRIPTION), ("CVCOLORCODE", r => r.CVCOLORCODE),
            ("Month_1", r => r.Month_1), ("Month_2", r => r.Month_2), ("Month_3", r => r.Month_3),
            ("Month_4", r => r.Month_4), ("Month_5", r => r.Month_5), ("Month_6", r => r.Month_6),
            ("Month_7", r => r.Month_7), ("Month_8", r => r.Month_8), ("Month_9", r => r.Month_9),
            ("Month_10", r => r.Month_10), ("Month_11", r => r.Month_11), ("Month_12", r => r.Month_12),
            ("Total", r => r.Total));
}

// ═══════════════════════════════════════════════════════════════════════════
// 28. RptMasterData — Báo cáo dữ liệu tổng hợp theo đại lý & tháng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptMasterDataService
{
    Task<PagedResult<Rpt_MasterDataDto>> SearchAsync(RptMasterDataSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptMasterDataSearchFilter filter);
}

public class RptMasterDataService(AppDbContext db) : IRptMasterDataService
{
    private async Task<List<Rpt_MasterDataDto>> QueryAsync(RptMasterDataSearchFilter f)
    {
        var (mFrom, mTo) = TurboBWave2ReportHelper.ValidateMonthRange(f.RptMonthFrom, f.RptMonthTo, TurboBWave2Errors.RptMasterData_Error, "tháng báo cáo");
        var rptType = string.IsNullOrWhiteSpace(f.RptType) ? null : f.RptType.Trim().ToUpperInvariant();
        var dealerFilter = string.IsNullOrWhiteSpace(f.DealerCode) ? null : f.DealerCode.Trim();
        var areaFilter = string.IsNullOrWhiteSpace(f.AreaCode) ? null : f.AreaCode.Trim();
        var modelFilter = string.IsNullOrWhiteSpace(f.ModelCode) ? null : f.ModelCode.Trim();

        // Map đại lý -> vùng để lọc đồng bộ AreaCode trên mọi RptType (Report.3.cs:1173-1203)
        var dealerAreaMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var ordAreas = await db.OrdSalesOrderRoots.AsNoTracking().Where(o => o.AreaCode != null).Select(o => new { o.DealerCode, o.AreaCode }).ToListAsync();
        foreach (var o in ordAreas) if (!dealerAreaMap.ContainsKey(o.DealerCode)) dealerAreaMap[o.DealerCode] = o.AreaCode!;
        var dealAreas = await db.DlsDeals.AsNoTracking().Where(d => d.AreaNameDealer != null).Select(d => new { d.DealerCode, d.AreaNameDealer }).ToListAsync();
        foreach (var d in dealAreas) if (!dealerAreaMap.ContainsKey(d.DealerCode)) dealerAreaMap[d.DealerCode] = d.AreaNameDealer!;

        var rows = new List<Rpt_MasterDataDto>();

        if (rptType is null or "BANLE")
        {
            var deals = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
                .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null).ToListAsync();
            rows.AddRange(deals
                .Where(d => areaFilter == null || string.Equals(d.Deal!.AreaNameDealer ?? (dealerAreaMap.TryGetValue(d.Deal.DealerCode, out var a) ? a : null), areaFilter, StringComparison.OrdinalIgnoreCase))
                .GroupBy(d => (d.Deal!.DealerCode, Model: d.ModelCode ?? "", Spec: d.SpecCode ?? "", Color: d.ColorCode ?? "", Month: d.Deal.DealDate.ToString("yyyy-MM", CultureInfo.InvariantCulture)))
                .Select(g => new Rpt_MasterDataDto
                {
                    RptType = "BANLE", DealerCode = g.Key.DealerCode, ModelCode = g.Key.Model, SpecCode = g.Key.Spec, ColorExtCode = g.Key.Color,
                    RptMonth = g.Key.Month, Qty = g.Count(), DealerName = g.First().Deal!.DealerName ?? g.Key.DealerCode,
                    ModelName = g.First().ModelName ?? g.Key.Model, SpecDescription = g.First().SpecDescription, ColorExtNameVN = g.First().ColorNameVN,
                    ZoneCode = f.ZoneCode, ZoneName = f.ZoneCode
                }));
        }

        if (rptType is null or "DATHANG")
        {
            var ords = await db.OrdSalesOrderRootDetails.AsNoTracking().Include(d => d.SalesOrderRoot)
                .Where(d => d.SalesOrderRoot != null).ToListAsync();
            rows.AddRange(ords
                .Where(d => areaFilter == null || string.Equals(d.SalesOrderRoot!.AreaCode, areaFilter, StringComparison.OrdinalIgnoreCase))
                .GroupBy(d => (d.SalesOrderRoot!.DealerCode, d.ModelCode, d.SpecCode, d.ColorCode, Month: d.SalesOrderRoot.OrderMonth ?? d.SalesOrderRoot.LUDTime.ToString("yyyy-MM", CultureInfo.InvariantCulture)))
                .Select(g => new Rpt_MasterDataDto
                {
                    RptType = "DATHANG", DealerCode = g.Key.DealerCode, ModelCode = g.Key.ModelCode, SpecCode = g.Key.SpecCode, ColorExtCode = g.Key.ColorCode,
                    RptMonth = g.Key.Month, Qty = g.Sum(x => x.RequestedQuantity), DealerName = g.First().SalesOrderRoot!.DealerName ?? g.Key.DealerCode,
                    ModelName = g.First().ModelName ?? g.Key.ModelCode, SpecDescription = g.First().SpecDescription, ColorExtNameVN = g.First().Color_Int_Ext_VN,
                    ZoneCode = f.ZoneCode, ZoneName = f.ZoneCode
                }));
        }

        if (rptType is null or "BANBUON")
        {
            var dlv = await db.CarDeliveryOrderDetails.AsNoTracking().Include(d => d.DeliveryOrder)
                .Where(d => d.DeliveryOrder != null && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F")).ToListAsync();
            rows.AddRange(dlv
                .Where(d => areaFilter == null || (dealerAreaMap.TryGetValue(d.DeliveryOrder!.DealerCode, out var a) && string.Equals(a, areaFilter, StringComparison.OrdinalIgnoreCase)))
                .GroupBy(d => (d.DeliveryOrder!.DealerCode, Model: d.ModelCode ?? "", Spec: d.SpecCode ?? "", Color: d.ColorCode ?? "", Month: (d.DeliveryOutDate ?? d.DeliveryOrder.CreatedDate).ToString("yyyy-MM", CultureInfo.InvariantCulture)))
                .Select(g => new Rpt_MasterDataDto
                {
                    RptType = "BANBUON", DealerCode = g.Key.DealerCode, ModelCode = g.Key.Model, SpecCode = g.Key.Spec, ColorExtCode = g.Key.Color,
                    RptMonth = g.Key.Month, Qty = g.Count(), DealerName = g.First().DeliveryOrder!.md_DealerName ?? g.Key.DealerCode,
                    ModelName = g.Key.Model, SpecDescription = g.First().SpecDescription, ColorExtNameVN = g.Key.Color,
                    ZoneCode = f.ZoneCode, ZoneName = f.ZoneCode
                }));
        }

        var needHtcStock = rptType is null or "TONKHOHTC" or "TONKHOHTCDAILY";
        var needDlrStock = rptType is null or "TONKHODAILY" or "TONKHOHTCDAILY";

        var htcStockRows = new List<Rpt_MasterDataDto>();
        if (needHtcStock)
        {
            var vins = await db.CarVins.AsNoTracking().ToListAsync();
            var shippedVins = (await db.CarDeliveryOrderDetails.AsNoTracking()
                .Where(d => (d.ConfirmStatus == "A" || d.ConfirmStatus == "F") && d.DeliveryVIN != null)
                .Select(d => d.DeliveryVIN!).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var carByVin = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null)
                .GroupBy(c => c.VIN!).ToDictionaryAsync(g => g.Key, g => g.First().DealerCode, StringComparer.OrdinalIgnoreCase);

            htcStockRows = vins.Where(v => !shippedVins.Contains(v.VIN))
                .Select(v => new
                {
                    DealerCode = carByVin.TryGetValue(v.VIN, out var dc) ? dc : "HTC",
                    Model = v.ModelCode ?? "",
                    Spec = v.ActualSpec ?? v.SpecCode ?? "",
                    Color = v.ColorCode ?? "",
                    SpecDesc = v.InvoiceSpecName,
                    Month = (v.StoreDate ?? v.CODate ?? v.LogLUDateTime).ToString("yyyy-MM", CultureInfo.InvariantCulture)
                })
                .Where(x => areaFilter == null || (dealerAreaMap.TryGetValue(x.DealerCode, out var a) && string.Equals(a, areaFilter, StringComparison.OrdinalIgnoreCase)))
                .GroupBy(x => (x.DealerCode, x.Model, x.Spec, x.Color, x.Month))
                .Select(g => new Rpt_MasterDataDto
                {
                    RptType = "TONKHOHTC", DealerCode = g.Key.DealerCode, ModelCode = g.Key.Model, SpecCode = g.Key.Spec, ColorExtCode = g.Key.Color,
                    RptMonth = g.Key.Month, Qty = g.Count(), DealerName = g.Key.DealerCode,
                    ModelName = g.Key.Model, SpecDescription = g.First().SpecDesc, ColorExtNameVN = g.Key.Color,
                    ZoneCode = f.ZoneCode, ZoneName = f.ZoneCode
                }).ToList();
            if (rptType is null or "TONKHOHTC") rows.AddRange(htcStockRows);
        }

        var dlrStockRows = new List<Rpt_MasterDataDto>();
        if (needDlrStock)
        {
            var cars = await db.CarCars.AsNoTracking()
                .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.CarCancelType == CarCarConst.CancelType.NONE && c.DeliveryStatus == CarCarConst.Stage.Approved)
                .ToListAsync();
            var soldCarIds = (await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
                .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && d.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved)
                .Select(d => d.CarId).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);

            dlrStockRows = cars.Where(c => !soldCarIds.Contains(c.CarId))
                .Where(c => areaFilter == null || (dealerAreaMap.TryGetValue(c.DealerCode, out var a) && string.Equals(a, areaFilter, StringComparison.OrdinalIgnoreCase)))
                .GroupBy(c => (c.DealerCode, c.ModelCode, c.SpecCode, Color: c.ColorCode ?? "", Month: (c.ApprovedDate ?? c.CreatedDate).ToString("yyyy-MM", CultureInfo.InvariantCulture)))
                .Select(g => new Rpt_MasterDataDto
                {
                    RptType = "TONKHODAILY", DealerCode = g.Key.DealerCode, ModelCode = g.Key.ModelCode, SpecCode = g.Key.SpecCode, ColorExtCode = g.Key.Color,
                    RptMonth = g.Key.Month, Qty = g.Count(), DealerName = g.Key.DealerCode,
                    ModelName = g.Key.ModelCode, SpecDescription = g.First().SpecDescription, ColorExtNameVN = g.Key.Color,
                    ZoneCode = f.ZoneCode, ZoneName = f.ZoneCode
                }).ToList();
            if (rptType is null or "TONKHODAILY") rows.AddRange(dlrStockRows);
        }

        if (rptType is null or "TONKHOHTCDAILY")
        {
            var combined = htcStockRows.Concat(dlrStockRows)
                .GroupBy(x => (DealerCode: x.DealerCode ?? "", Model: x.ModelCode ?? "", Spec: x.SpecCode ?? "", Color: x.ColorExtCode ?? "", Month: x.RptMonth ?? ""))
                .Select(g => new Rpt_MasterDataDto
                {
                    RptType = "TONKHOHTCDAILY", DealerCode = g.Key.DealerCode, ModelCode = g.Key.Model, SpecCode = g.Key.Spec, ColorExtCode = g.Key.Color,
                    RptMonth = g.Key.Month, Qty = g.Sum(x => x.Qty), DealerName = g.First().DealerName,
                    ModelName = g.First().ModelName, SpecDescription = g.First().SpecDescription, ColorExtNameVN = g.First().ColorExtNameVN,
                    ZoneCode = f.ZoneCode, ZoneName = f.ZoneCode
                });
            rows.AddRange(combined);
        }

        if (dealerFilter != null) rows = rows.Where(r => string.Equals(r.DealerCode, dealerFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        if (modelFilter != null) rows = rows.Where(r => string.Equals(r.ModelCode, modelFilter, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrEmpty(mFrom)) rows = rows.Where(r => string.CompareOrdinal(r.RptMonth ?? "", mFrom) >= 0).ToList();
        if (!string.IsNullOrEmpty(mTo)) rows = rows.Where(r => string.CompareOrdinal(r.RptMonth ?? "", mTo) <= 0).ToList();

        return rows.OrderByDescending(r => r.RptMonth).ThenBy(r => r.RptType).ThenBy(r => r.DealerCode).ToList();
    }

    public async Task<PagedResult<Rpt_MasterDataDto>> SearchAsync(RptMasterDataSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptMasterDataSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("RptType", r => r.RptType), ("DealerCode", r => r.DealerCode), ("DealerName", r => r.DealerName),
            ("ModelCode", r => r.ModelCode), ("SpecCode", r => r.SpecCode), ("SpecDescription", r => r.SpecDescription),
            ("ColorExtCode", r => r.ColorExtCode), ("RptMonth", r => r.RptMonth), ("Qty", r => r.Qty),
            ("ZoneCode", r => r.ZoneCode));
}

// ═══════════════════════════════════════════════════════════════════════════
// 29. RptMatchInvDealerAndContract — Khớp tồn kho đại lý & tồn HĐ bán lẻ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptMatchInvDealerAndContractService
{
    Task<PagedResult<Rpt_MatchInvDealerAndContractDto>> SearchAsync(RptMatchInvDealerAndContractSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptMatchInvDealerAndContractSearchFilter filter);
}

public class RptMatchInvDealerAndContractService(AppDbContext db) : IRptMatchInvDealerAndContractService
{
    private async Task<List<Rpt_MatchInvDealerAndContractDto>> QueryAsync(RptMatchInvDealerAndContractSearchFilter f)
    {
        TurboBWave2ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave2Errors.RptMatchInvDealerAndContract_Get, "khớp tồn kho & HĐBL");

        var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1").ToListAsync();
        var contracts = await db.DlrContractDtls.AsNoTracking().Include(d => d.Header)
            .Where(d => d.Header != null && d.Header.DealerCodeBuyer == null && d.Header.DlrCtrStatus == DlrContractConst.Status.Approved)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            cars = cars.Where(c => c.DealerCode == dc).ToList();
            contracts = contracts.Where(c => c.Header!.DealerCode == dc).ToList();
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            cars = cars.Where(c => c.ModelCode == mc).ToList();
            contracts = contracts.Where(c => c.ModelCode == mc).ToList();
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            cars = cars.Where(c => c.SpecCode == sc).ToList();
            contracts = contracts.Where(c => c.SpecCode == sc).ToList();
        }
        if (!string.IsNullOrWhiteSpace(f.AreaCode))
        {
            var ac = f.AreaCode.Trim();
            contracts = contracts.Where(c => c.Header!.AreaNameDealer == ac).ToList();
        }
        if (!string.IsNullOrWhiteSpace(f.HTCStaffInCharge))
        {
            var kw = f.HTCStaffInCharge.Trim();
            contracts = contracts.Where(c => (c.Header!.HTCStaffInCharge ?? "").Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (f.DateFrom.HasValue)
        {
            var df = f.DateFrom.Value.Date;
            contracts = contracts.Where(c => c.Header!.CreatedDate >= df).ToList();
        }
        if (f.DateTo.HasValue)
        {
            var dt = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            contracts = contracts.Where(c => c.Header!.CreatedDate <= dt).ToList();
        }

        var today = DateTime.Today;
        var ctrNos = contracts.Select(c => c.DlrContractNo).Distinct().ToList();
        var cancelDtls = ctrNos.Count == 0
            ? []
            : await db.DlrContractCancelDtls.AsNoTracking()
                .Include(x => x.Header)
                .Where(x => x.Header != null && x.Header.ContractCancelStatus == DlrContractCancelConst.Status.Approved && ctrNos.Contains(x.DlrContractNo))
                .ToListAsync();
        var soldRetailCarIds = (await db.DlsDealDetails.AsNoTracking()
            .Include(x => x.Deal)
            .Where(x => x.Deal != null && x.Deal.DealerCodeBuyer == null && x.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved)
            .Select(x => x.CarId)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var buyDeals = await db.DlsDealDetails.AsNoTracking()
            .Include(x => x.Deal)
            .Where(x => x.Deal != null && x.Deal.DealerCodeBuyer != null && x.DeliveryStatus == DlsDealConst.DeliveryStatus.Approved)
            .ToListAsync();

        static bool FlagOn(string? v) => string.IsNullOrWhiteSpace(v) || v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase);
        var fInStock = FlagOn(f.InStockFlag);
        var fOnWay = FlagOn(f.OnWayFlag);
        var fBuyDealer = FlagOn(f.BuyDealerFlag);
        var fBoChuaXuat = FlagOn(f.BOChuaXuatKhoFlag);
        var fBoDangMap = FlagOn(f.BODangMapVINFlag);
        var f0014 = FlagOn(f.Stock0014Flag);
        var f1530 = FlagOn(f.Stock1530Flag);
        var f3160 = FlagOn(f.Stock3160Flag);
        var f6190 = FlagOn(f.Stock6190Flag);
        var fGrt90 = FlagOn(f.StockGrt90Flag);

        var keys = cars.Select(c => (c.DealerCode, c.ModelCode, c.SpecCode, Color: c.ColorCode ?? ""))
            .Concat(contracts.Select(c => (c.Header!.DealerCode, c.ModelCode, c.SpecCode, Color: c.ColorCode)))
            .Distinct()
            .OrderBy(k => k.DealerCode).ThenBy(k => k.ModelCode).ThenBy(k => k.SpecCode)
            .ToList();

        var result = new List<Rpt_MatchInvDealerAndContractDto>();
        foreach (var k in keys)
        {
            var kCars = cars.Where(c => c.DealerCode == k.DealerCode && c.ModelCode == k.ModelCode && c.SpecCode == k.SpecCode && (c.ColorCode ?? "") == k.Color).ToList();
            var kCtrs = contracts.Where(c => c.Header!.DealerCode == k.DealerCode && c.ModelCode == k.ModelCode && c.SpecCode == k.SpecCode && c.ColorCode == k.Color).ToList();

            var rawInStock = kCars.Count(c => !string.IsNullOrWhiteSpace(c.VIN) && c.DeliveryStatus == CarCarConst.Stage.Approved && !soldRetailCarIds.Contains(c.CarId));
            var rawOnWay = kCars.Count(c => !string.IsNullOrWhiteSpace(c.VIN) && c.FlagCarDeliveryOrder == CarVinConst.Flag.Active && c.DeliveryStatus != CarCarConst.Stage.Approved);
            var rawBuyDealer = buyDeals.Count(b => b.Deal!.DealerCodeBuyer == k.DealerCode && b.ModelCode == k.ModelCode && b.SpecCode == k.SpecCode && (b.ColorCode ?? "") == k.Color);
            var rawBoChuaXuat = kCars.Count(c => !string.IsNullOrWhiteSpace(c.VIN) && c.FlagCarDeliveryOrder != CarVinConst.Flag.Active && c.DeliveryStatus != CarCarConst.Stage.Approved);
            var rawBoDangMap = kCars.Count(c => string.IsNullOrWhiteSpace(c.VIN));

            int s0014 = 0, s1530 = 0, s3160 = 0, s6190 = 0, sGrt90 = 0;
            foreach (var ctr in kCtrs)
            {
                var liveCancel = cancelDtls.Where(x => x.DlrContractNo == ctr.DlrContractNo && x.ModelCode == ctr.ModelCode && x.SpecCode == ctr.SpecCode && x.ColorCode == ctr.ColorCode).Sum(x => x.Qty);
                var rem = Math.Max(0, ctr.Qty - ctr.QtyDelivery - Math.Max(ctr.QtyCancel, liveCancel));
                if (rem <= 0) continue;
                var age = Math.Max(0, (int)(today - ctr.Header!.CreatedDate.Date).TotalDays);
                if (age <= 14) s0014 += rem;
                else if (age <= 30) s1530 += rem;
                else if (age <= 60) s3160 += rem;
                else if (age <= 90) s6190 += rem;
                else sGrt90 += rem;
            }

            var inStock = fInStock ? rawInStock : 0;
            var onWay = fOnWay ? rawOnWay : 0;
            var buyDealer = fBuyDealer ? rawBuyDealer : 0;
            var boChuaXuat = fBoChuaXuat ? rawBoChuaXuat : 0;
            var boDangMap = fBoDangMap ? rawBoDangMap : 0;

            var c0014 = f0014 ? s0014 : 0;
            var c1530 = f1530 ? s1530 : 0;
            var c3160 = f3160 ? s3160 : 0;
            var c6190 = f6190 ? s6190 : 0;
            var cGrt90 = fGrt90 ? sGrt90 : 0;

            var qtyContract = c0014 + c1530 + c3160 + c6190 + cGrt90;
            var qtyDealer = inStock + onWay + buyDealer + boChuaXuat + boDangMap;

            result.Add(new Rpt_MatchInvDealerAndContractDto
            {
                DealerCode = k.DealerCode,
                DealerName = k.DealerCode,
                AreaCode = kCtrs.FirstOrDefault()?.Header?.AreaNameDealer ?? f.AreaCode,
                AreaName = kCtrs.FirstOrDefault()?.Header?.AreaNameDealer ?? f.AreaCode,
                ZoneCode = f.ZoneCode,
                ZoneName = f.ZoneCode,
                HTCStaffInCharge = kCtrs.FirstOrDefault()?.Header?.HTCStaffInCharge ?? f.HTCStaffInCharge,
                ModelCode = k.ModelCode,
                SpecCode = k.SpecCode,
                SpecDescription = kCtrs.FirstOrDefault()?.SpecDescription ?? kCars.FirstOrDefault()?.SpecDescription,
                ColorCode = k.Color,
                InStock = inStock,
                OnWay = onWay,
                BuyDealer = buyDealer,
                BOChuaXuatKho = boChuaXuat,
                BODangMapVIN = boDangMap,
                Stock0014 = c0014,
                Stock1530 = c1530,
                Stock3160 = c3160,
                Stock6190 = c6190,
                StockGrt90 = cGrt90,
                QtyMatchDlCtr = Math.Min(qtyDealer, qtyContract),
                QtyCarDealer = qtyDealer,
                QtyCarContract = qtyContract,
                QtyPlanMap = boDangMap,
                QtyAvailMap = inStock + onWay + boChuaXuat,
                QtyPlanDelivery = onWay,
                QtyMatchByMonth = Math.Min(qtyDealer, qtyContract)
            });
        }
        return result;
    }

    public async Task<PagedResult<Rpt_MatchInvDealerAndContractDto>> SearchAsync(RptMatchInvDealerAndContractSearchFilter filter)
        => TurboBWave2ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptMatchInvDealerAndContractSearchFilter filter)
        => TurboBWave2ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DealerCode", r => r.DealerCode), ("ModelCode", r => r.ModelCode), ("SpecCode", r => r.SpecCode),
            ("ColorCode", r => r.ColorCode), ("InStock", r => r.InStock), ("OnWay", r => r.OnWay),
            ("BOChuaXuatKho", r => r.BOChuaXuatKho), ("BODangMapVIN", r => r.BODangMapVIN),
            ("Stock0014", r => r.Stock0014), ("Stock1530", r => r.Stock1530), ("Stock3160", r => r.Stock3160),
            ("Stock6190", r => r.Stock6190), ("StockGrt90", r => r.StockGrt90),
            ("QtyCarDealer", r => r.QtyCarDealer), ("QtyCarContract", r => r.QtyCarContract),
            ("QtyMatchDlCtr", r => r.QtyMatchDlCtr));
}
