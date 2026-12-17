using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// Services cho 15 Báo cáo Rpt* tiếp theo (#45..#59) — MiniDMS Turbo-B Wave 4
// Port 1:1 từ 2023.3.DMS.Sales (RptPmtGuaranteeBankMarketSum01 .. RptSalesReport)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave4ServiceCollectionExtensions
{
    public static IServiceCollection AddTurboBWave4Reports(this IServiceCollection services)
    {
        services.AddScoped<IRptPmtGuaranteeBankMarketSum01Service, RptPmtGuaranteeBankMarketSum01Service>();
        services.AddScoped<IRptPmtPaymentDtlByDealerService, RptPmtPaymentDtlByDealerService>();
        services.AddScoped<IRptPmtPaymentLoanBankMarketSum01Service, RptPmtPaymentLoanBankMarketSum01Service>();
        services.AddScoped<IRptPrincipleContractService, RptPrincipleContractService>();
        services.AddScoped<IRptProfileGuaranteeEffectService, RptProfileGuaranteeEffectService>();
        services.AddScoped<IRptQuotaForDealerService, RptQuotaForDealerService>();
        services.AddScoped<IRptReportCarDocReqService, RptReportCarDocReqService>();
        services.AddScoped<IRptRevenueHTCInvoiceService, RptRevenueHTCInvoiceService>();
        services.AddScoped<IRptSaleBaoCaoTongHopGetService, RptSaleBaoCaoTongHopGetService>();
        services.AddScoped<IRptSalesBalanceOrderService, RptSalesBalanceOrderService>();
        services.AddScoped<IRptSalesCtmCare01Service, RptSalesCtmCare01Service>();
        services.AddScoped<IRptSalesDelivery01Service, RptSalesDelivery01Service>();
        services.AddScoped<IRptSalesExpectedTargetService, RptSalesExpectedTargetService>();
        services.AddScoped<IRptSalesPeriod01Service, RptSalesPeriod01Service>();
        services.AddScoped<IRptSalesReportService, RptSalesReportService>();
        return services;
    }
}

public static class TurboBWave4ReportHelper
{
    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static void ValidateDateRange(DateTime? from, DateTime? to, string errorCode, string label)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            throw new CarDomainException(errorCode, $"Khoảng thời gian {label} không hợp lệ: Từ ngày ({from:yyyy-MM-dd}) lớn hơn Đến ngày ({to:yyyy-MM-dd}).", 400);
    }

    public static string MapFlagHtc(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        var s = raw.Trim().ToUpperInvariant();
        return s switch
        {
            "HTC" => "1",
            "HTV" => "2",
            _ => s
        };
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
        foreach (var o in ords)
            map.TryAdd(o.DealerCode, o.AreaCode!);
        var deals = await db.DlsDeals.AsNoTracking()
            .Where(d => d.AreaNameDealer != null && d.AreaNameDealer != "")
            .Select(d => new { d.DealerCode, d.AreaNameDealer })
            .ToListAsync();
        foreach (var d in deals)
            map.TryAdd(d.DealerCode, d.AreaNameDealer!);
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
}

// ═══════════════════════════════════════════════════════════════════════════
// 45. RptPmtGuaranteeBankMarketSum01 — Tổng hợp thị phần bảo lãnh ngân hàng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPmtGuaranteeBankMarketSum01Service
{
    Task<PagedResult<Rpt_PmtGuaranteeBankMarketSum_01Dto>> SearchAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter);
    Task<PagedResult<Rpt_PmtGuaranteeBankMarketSum_01DetailDto>> SearchDetailAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter);
}

public class RptPmtGuaranteeBankMarketSum01Service(AppDbContext db) : IRptPmtGuaranteeBankMarketSum01Service
{
    private async Task<List<Rpt_PmtGuaranteeBankMarketSum_01DetailDto>> QueryDetailsAsync(RptPmtGuaranteeBankMarketSum01SearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.OpenDateFrom, f.OpenDateTo, TurboBWave4Errors.Rpt_PmtGuaranteeBankMarketSum_01_InvalidInput, "ngày mở bảo lãnh");

        var q = db.PmtGuarantees.AsNoTracking()
            .Include(g => g.Details)
            .Where(g => g.GuaranteeStatus == CarCarConst.Stage.Approved);

        if (f.OpenDateFrom.HasValue)
        {
            var dFrom = new DateTime(f.OpenDateFrom.Value.Year, f.OpenDateFrom.Value.Month, 1);
            q = q.Where(g => g.DateOpen >= dFrom);
        }
        if (f.OpenDateTo.HasValue)
        {
            var dTo = new DateTime(f.OpenDateTo.Value.Year, f.OpenDateTo.Value.Month, 1).AddMonths(1).AddDays(-1);
            q = q.Where(g => g.DateOpen <= dTo);
        }
        if (!string.IsNullOrWhiteSpace(f.Dealer))
        {
            var dc = f.Dealer.Trim();
            q = q.Where(g => g.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.Bank))
        {
            var bk = f.Bank.Trim();
            q = q.Where(g => g.BankCode == bk);
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeType))
        {
            var gt = TurboBWave4ReportHelper.LikePat(f.GuaranteeType);
            q = q.Where(g => EF.Functions.Like(g.GuaranteeType, gt, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.GrtPaidStatus))
        {
            var st = f.GrtPaidStatus.Trim().ToUpperInvariant();
            if (st is "PAID" or "1") q = q.Where(g => g.DateEnd != null);
            else if (st is "UNPAID" or "0") q = q.Where(g => g.DateEnd == null);
            else if (DateTime.TryParse(st, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dtEnd))
                q = q.Where(g => g.DateEnd != null && g.DateEnd.Value.Date == dtEnd.Date);
        }

        var flagHtc = TurboBWave4ReportHelper.MapFlagHtc(f.FlagHTC);
        var guarantees = await q.OrderBy(g => g.DateOpen).ThenBy(g => g.BankCode).AsNoTracking().ToListAsync();

        var carIds = guarantees.SelectMany(g => g.Details.Where(d => d.GuaranteeDetailStatus == CarCarConst.Stage.Approved).Select(d => d.CarId)).Distinct().ToList();
        var carHtcMap = carIds.Count == 0
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId))
                .GroupBy(c => c.CarId).ToDictionaryAsync(g => g.Key, g => g.First().FlagisHTC, StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_PmtGuaranteeBankMarketSum_01DetailDto>();
        foreach (var g in guarantees)
        {
            var approvedDtls = g.Details.Where(d => d.GuaranteeDetailStatus == CarCarConst.Stage.Approved).ToList();
            if (approvedDtls.Count == 0) continue;

            var firstCarHtc = approvedDtls
                .Select(d => carHtcMap.TryGetValue(d.CarId, out var h) ? h : g.FlagisHTC)
                .FirstOrDefault() ?? g.FlagisHTC;

            if (!string.IsNullOrEmpty(flagHtc) && !string.Equals(firstCarHtc, flagHtc, StringComparison.OrdinalIgnoreCase))
                continue;

            var fee = g.Fee ?? 0m;
            var gAmt = g.TotalAmount != 0m ? g.TotalAmount : approvedDtls.Sum(d => d.GuaranteeValue);
            rows.Add(new Rpt_PmtGuaranteeBankMarketSum_01DetailDto
            {
                GUARANTEE_NO = g.GuaranteeNo,
                BANKGUARANTEENO = g.BankGuaranteeNo,
                BANKCODE = g.BankCode,
                BANKCODEPARENT = g.BankCode,
                DEALERCODE = g.DealerCode,
                DEALERNAME = g.DealerCode,
                GUARANTEETYPE = g.GuaranteeType,
                GUARANTEESTATUS = g.GuaranteeStatus,
                DATEOPEN = g.DateOpen,
                DATEEND = g.DateEnd,
                MONTHOPEN = g.DateOpen.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                TOTALAMOUNT = gAmt,
                FEE = fee,
                TOTALAMOUNTFEE = gAmt * fee / 100m,
                FLAGISHTC = firstCarHtc
            });
        }
        return rows;
    }

    private async Task<List<Rpt_PmtGuaranteeBankMarketSum_01Dto>> QuerySummaryAsync(RptPmtGuaranteeBankMarketSum01SearchFilter f)
    {
        var details = await QueryDetailsAsync(f);
        var monthTotals = details.GroupBy(x => x.MONTHOPEN)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.TOTALAMOUNT));

        var bankNameMap = await db.PmtGuarantees.AsNoTracking()
            .Where(g => g.BankName != null && g.BankName != "")
            .GroupBy(g => g.BankCode)
            .ToDictionaryAsync(g => g.Key, g => g.First().BankName!, StringComparer.OrdinalIgnoreCase);

        return details
            .GroupBy(x => (Bank: x.BANKCODEPARENT ?? "", Month: x.MONTHOPEN))
            .Select(g =>
            {
                var totalAmt = g.Sum(x => x.TOTALAMOUNT);
                var totalFee = g.Sum(x => x.TOTALAMOUNTFEE);
                var monthAll = monthTotals.GetValueOrDefault(g.Key.Month, 0m);
                return new Rpt_PmtGuaranteeBankMarketSum_01Dto
                {
                    BANKCODEPARENT = g.Key.Bank,
                    BANKNAME = bankNameMap.TryGetValue(g.Key.Bank, out var bn) ? bn : g.Key.Bank,
                    MONTHOPEN = g.Key.Month,
                    TOTALAMOUNT = totalAmt,
                    MARKETPERCENT = monthAll != 0m ? Math.Round((totalAmt / monthAll) * 100m, 2) : 0m,
                    FEEAVG = totalAmt != 0m ? Math.Round((totalFee / totalAmt) * 100m, 4) : 0m
                };
            })
            .OrderBy(x => x.MONTHOPEN).ThenByDescending(x => x.TOTALAMOUNT)
            .ToList();
    }

    public async Task<PagedResult<Rpt_PmtGuaranteeBankMarketSum_01Dto>> SearchAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QuerySummaryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_PmtGuaranteeBankMarketSum_01DetailDto>> SearchDetailAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QuerySummaryAsync(filter),
            ("BANKCODEPARENT", r => r.BANKCODEPARENT), ("BANKNAME", r => r.BANKNAME),
            ("MONTHOPEN", r => r.MONTHOPEN), ("TOTALAMOUNT", r => r.TOTALAMOUNT),
            ("MARKETPERCENT", r => r.MARKETPERCENT), ("FEEAVG", r => r.FEEAVG));

    public async Task<byte[]> ExportDetailCsvAsync(RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryDetailsAsync(filter),
            ("GUARANTEE_NO", r => r.GUARANTEE_NO), ("BANKGUARANTEENO", r => r.BANKGUARANTEENO),
            ("BANKCODE", r => r.BANKCODE), ("DEALERCODE", r => r.DEALERCODE),
            ("GUARANTEETYPE", r => r.GUARANTEETYPE), ("MONTHOPEN", r => r.MONTHOPEN),
            ("TOTALAMOUNT", r => r.TOTALAMOUNT), ("FEE", r => r.FEE), ("FLAGISHTC", r => r.FLAGISHTC));
}

// ═══════════════════════════════════════════════════════════════════════════
// 46. RptPmtPaymentDtlByDealer — Công nợ chi tiết đại lý
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPmtPaymentDtlByDealerService
{
    Task<PagedResult<Rpt_PmtPaymentDtl_ByDealerDto>> SearchAsync(RptPmtPaymentDtlByDealerSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPmtPaymentDtlByDealerSearchFilter filter);
}

public class RptPmtPaymentDtlByDealerService(AppDbContext db) : IRptPmtPaymentDtlByDealerService
{
    private async Task<List<Rpt_PmtPaymentDtl_ByDealerDto>> QueryAsync(RptPmtPaymentDtlByDealerSearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.RptDateStart, f.RptDateEnd, TurboBWave4Errors.Rpt_PmtPaymentDtl_ByDealer_Get, "kỳ báo cáo công nợ");

        int rptYear = DateTime.Today.Year;
        if (!string.IsNullOrWhiteSpace(f.RptYear))
        {
            if (!int.TryParse(f.RptYear.Trim(), out rptYear) || rptYear < 1900 || rptYear > 2100)
                throw new CarDomainException(TurboBWave4Errors.Rpt_PmtPaymentDtl_ByDealer_HQ, $"Năm báo cáo '{f.RptYear}' không hợp lệ.", 400);
        }

        var yearStart = new DateTime(rptYear, 1, 1);
        var dStart = (f.RptDateStart ?? new DateTime(rptYear, DateTime.Today.Month, 1)).Date;
        var dEnd = (f.RptDateEnd ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);
        var flagHtc = TurboBWave4ReportHelper.MapFlagHtc(f.FlagIsHTC);

        var carQ = db.CarCars.AsNoTracking().Where(c => c.CreatedDate >= yearStart && c.CarCancelDate == null);
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            carQ = carQ.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrEmpty(flagHtc))
            carQ = carQ.Where(c => c.FlagisHTC == flagHtc);

        var cars = await carQ.OrderBy(c => c.DealerCode).ThenBy(c => c.CarId).AsNoTracking().ToListAsync();
        if (cars.Count == 0) return [];

        var carIds = cars.Select(c => c.CarId).ToList();
        var vins = cars.Where(c => !string.IsNullOrWhiteSpace(c.VIN)).Select(c => c.VIN!).Distinct().ToList();

        var pmtDtls = await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => carIds.Contains(d.CarId) && d.Payment != null)
            .ToListAsync();

        // Lọc ứng viên 1:1 theo Common.cs:8484-8519: PaymentStatus != "F" HOẶC max(PaymentEndDate của PmtPayment.Finished) >= dEnd
        var pmtMaxEnd = pmtDtls
            .Where(d => d.Payment!.PaymentStatus == CarCarConst.Stage.Finished && d.Payment.PaymentEndDate.HasValue)
            .GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Max(x => x.Payment!.PaymentEndDate!.Value), StringComparer.OrdinalIgnoreCase);

        var candidateCars = cars.Where(c =>
            c.PaymentStatus != CarCarConst.Stage.Finished
            || (pmtMaxEnd.TryGetValue(c.CarId, out var maxDt) && maxDt >= dEnd.Date)).ToList();

        if (candidateCars.Count == 0) return [];

        var candIds = candidateCars.Select(c => c.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>(StringComparer.OrdinalIgnoreCase)
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN))
                .GroupBy(v => v.VIN).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var dlvMap = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => candIds.Contains(d.CarId) && (d.ConfirmStatus == "P" || d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
            .GroupBy(d => d.CarId)
            .ToDictionaryAsync(g => g.Key, g => g.OrderByDescending(x => x.DeliveryOutDate).First().DeliveryOutDate, StringComparer.OrdinalIgnoreCase);

        var invDtls = vins.Count == 0
            ? []
            : await db.VatHtcInvoiceDetails.AsNoTracking()
                .Include(d => d.Invoice)
                .Where(d => vins.Contains(d.VIN) && d.HTCStatusDetail != "R" && d.HTCStatusDetail != "C"
                            && d.Invoice != null && (d.Invoice.SourceInvoiceCode == "INVOICEREPLACE" || d.Invoice.SourceInvoiceCode == "INVOICEROOT")
                            && d.Invoice.VatHTCStatus != "R" && d.Invoice.VatHTCStatus != "C")
                .ToListAsync();
        var invDateByVin = invDtls.GroupBy(x => x.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Invoice!.HTCInvoiceDate).First().Invoice!.HTCInvoiceDate, StringComparer.OrdinalIgnoreCase);

        var grtDtls = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => candIds.Contains(d.CarId) && d.GuaranteeDetailStatus == CarCarConst.Stage.Approved && d.Guarantee != null)
            .ToListAsync();
        var grtByCar = grtDtls.GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var docReqs = await db.CarDocReqDetails.AsNoTracking()
            .Include(d => d.DocReqList)
            .Where(d => candIds.Contains(d.CarId) && d.DRDtlStatus != "C" && d.DRDtlStatus != "R"
                        && d.DocReqList != null && d.DocReqList.TypeCRR == CarDocReqListConst.DocReqType.Dealer)
            .ToListAsync();
        var loanSupportByCar = docReqs.GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().LoanSupportDateEnd, StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_PmtPaymentDtl_ByDealerDto>();
        foreach (var c in candidateCars)
        {
            CarVin? cv = null;
            if (!string.IsNullOrWhiteSpace(c.VIN)) vinMap.TryGetValue(c.VIN, out cv);

            dlvMap.TryGetValue(c.CarId, out var dlvOutDate);
            DateTime? invDate = null;
            if (!string.IsNullOrWhiteSpace(c.VIN)) invDateByVin.TryGetValue(c.VIN, out invDate);
            var mortageEnd = cv?.MortageEndDate;
            var apprDate = c.ApprovedDate;

            var carPmts = pmtDtls.Where(p => string.Equals(p.CarId, c.CarId, StringComparison.OrdinalIgnoreCase)
                                             && p.Payment!.PaymentStatus == CarCarConst.Stage.Finished
                                             && p.Payment.PaymentEndDate.HasValue
                                             && p.Payment.PaymentEndDate.Value <= dEnd).ToList();

            var beginBefore = carPmts
                .Where(p => p.Payment!.PaymentEndDate!.Value.Date < dStart && (!apprDate.HasValue || apprDate.Value.Date > p.Payment.PaymentEndDate.Value.Date))
                .Sum(p => p.Amount);
            var beginAfter = carPmts
                .Where(p => p.Payment!.PaymentEndDate!.Value.Date < dStart && apprDate.HasValue && apprDate.Value.Date <= p.Payment.PaymentEndDate.Value.Date)
                .Sum(p => p.Amount);
            var pmtIn = carPmts
                .Where(p => p.Payment!.PaymentEndDate!.Value.Date >= dStart && p.Payment.PaymentEndDate.Value.Date <= dEnd.Date)
                .Sum(p => p.Amount);

            var totalPmtEnd = beginAfter + beginBefore + pmtIn;
            var cocPmts = carPmts.Where(p => string.IsNullOrWhiteSpace(p.GuaranteeNo)).ToList();
            var totalCoc = cocPmts.Sum(p => p.Amount);
            var totalCocVtc = cocPmts.Where(p => p.Payment!.Funds != PmtPaymentConst.Funds.Loan).Sum(p => p.Amount);
            var totalCocVv = cocPmts.Where(p => p.Payment!.Funds == PmtPaymentConst.Funds.Loan).Sum(p => p.Amount);

            grtByCar.TryGetValue(c.CarId, out var grt);
            var grtVal = grt?.GuaranteeValue ?? 0m;
            var isTcgBank = string.Equals(grt?.Guarantee?.BankCode, "TCGBANK", StringComparison.OrdinalIgnoreCase);

            var grtPaidNonTcg = carPmts
                .Where(p => !string.IsNullOrWhiteSpace(p.GuaranteeNo) && !string.Equals(p.PMGBankCode, "TCGBANK", StringComparison.OrdinalIgnoreCase))
                .Sum(p => p.Amount);
            var grtPaidTcg = carPmts
                .Where(p => !string.IsNullOrWhiteSpace(p.GuaranteeNo) && string.Equals(p.PMGBankCode, "TCGBANK", StringComparison.OrdinalIgnoreCase))
                .Sum(p => p.Amount);

            decimal noDateStartNoInv = 0m, noDateStartInv = 0m, effGrtVal = 0m, effGrtTcg = 0m;
            if (grt != null)
            {
                if (!isTcgBank)
                {
                    var rem = grtVal - grtPaidNonTcg;
                    if (!grt.DateStart.HasValue || grt.DateStart.Value.Date > dEnd.Date)
                    {
                        if (!invDate.HasValue || invDate.Value.Date > dEnd.Date) noDateStartNoInv = rem;
                        else noDateStartInv = rem;
                    }
                    else
                    {
                        effGrtVal = rem;
                    }
                }
                else
                {
                    effGrtTcg = grtVal - grtPaidTcg;
                }
            }

            loanSupportByCar.TryGetValue(c.CarId, out var loanSupportEnd);

            rows.Add(new Rpt_PmtPaymentDtl_ByDealerDto
            {
                cc_DealerCode = c.DealerCode,
                CARID = c.CarId,
                MCS_SPECDESCRIPTION = c.SpecDescription ?? c.SpecCode,
                OSOD_SOCODE = c.SOCode,
                PERIODBEGIN_OSOD_APPROVEDDATE = apprDate.HasValue && apprDate.Value.Date < dStart ? apprDate : null,
                PERIODBEGIN_CDOD_DELIVERYOUTDATE = dlvOutDate.HasValue && dlvOutDate.Value.Date < dStart ? dlvOutDate : null,
                PERIODBEGIN_VHI_HTCINVOICEDATE = invDate.HasValue && invDate.Value.Date < dStart ? invDate : null,
                PERIODBEGIN_CV_MORTAGEENDDATE = mortageEnd.HasValue && mortageEnd.Value.Date < dStart ? mortageEnd : null,
                UnitPriceActual = c.UnitPriceActual,
                GiaCCDK = c.UnitPriceActual,
                GiaCCPS = c.UnitPriceActual,
                GiaCCCK = c.UnitPriceActual,
                TOTALAMONTBEGINBEFOREDATEAPPR = beginBefore,
                TOTALAMONTBEGINAFTERDATEAPPR = beginAfter,
                PERIODBEGIN_NOPMT = c.UnitPriceActual - beginAfter,
                PERIODIN_APPROVEDDATE = apprDate.HasValue && apprDate.Value.Date >= dStart && apprDate.Value.Date <= dEnd.Date ? apprDate : null,
                PERIODIN_CDOD_DELIVERYOUTDATE = dlvOutDate.HasValue && dlvOutDate.Value.Date >= dStart && dlvOutDate.Value.Date <= dEnd.Date ? dlvOutDate : null,
                PERIODIN_VHI_HTCINVOICEDATE = invDate.HasValue && invDate.Value.Date >= dStart && invDate.Value.Date <= dEnd.Date ? invDate : null,
                PERIODIN_CV_MORTAGEENDDATE = mortageEnd.HasValue && mortageEnd.Value.Date >= dStart && mortageEnd.Value.Date <= dEnd.Date ? mortageEnd : null,
                TOTALAMOUNTIN = pmtIn,
                PERIODEND_OSOD_APPROVEDDATE = apprDate.HasValue && apprDate.Value.Date <= dEnd.Date ? apprDate : null,
                PERIODEND_CDOD_DELIVERYOUTDATE = dlvOutDate.HasValue && dlvOutDate.Value.Date <= dEnd.Date ? dlvOutDate : null,
                PERIODEND_VHI_HTCINVOICEDATE = invDate.HasValue && invDate.Value.Date <= dEnd.Date ? invDate : null,
                PERIODEND_CV_MORTAGEENDDATE = mortageEnd.HasValue && mortageEnd.Value.Date <= dEnd.Date ? mortageEnd : null,
                PERIODEND_TOTALAMONTGUARANTEE = totalPmtEnd - totalCoc,
                PERIODEND_TOTALPMTCOC = totalCoc,
                PERIODEND_TOTALPMTCOC_VTC = totalCocVtc,
                PERIODEND_TOTALPMTCOC_VV = totalCocVv,
                PERIODEND_TOTALNOPMTCOC = c.UnitPriceActual - totalCoc - grtVal,
                DEPOSITDUTYENDDATE = c.DepositDutyEndDate,
                PERIODEND_NODATESTARTGUARANTEEVALUE_NOHTCINVOICEDATE = noDateStartNoInv,
                PERIODEND_NODATESTARTGUARANTEEVALUE_HTCINVOICEDATE = noDateStartInv,
                PERIODEND_GUARANTEEVALUE = effGrtVal,
                DATESTART = grt?.DateStart,
                DATEEXPIRED = grt?.DateExpired,
                PERIODEND_GUARANTEEVALUETCG = effGrtTcg,
                LOANSUPPORTDATEEND = isTcgBank ? loanSupportEnd : null
            });
        }

        return rows;
    }

    public async Task<PagedResult<Rpt_PmtPaymentDtl_ByDealerDto>> SearchAsync(RptPmtPaymentDtlByDealerSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPmtPaymentDtlByDealerSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("cc_DealerCode", r => r.cc_DealerCode), ("CARID", r => r.CARID),
            ("MCS_SPECDESCRIPTION", r => r.MCS_SPECDESCRIPTION), ("OSOD_SOCODE", r => r.OSOD_SOCODE),
            ("UnitPriceActual", r => r.UnitPriceActual), ("TOTALAMONTBEGINBEFOREDATEAPPR", r => r.TOTALAMONTBEGINBEFOREDATEAPPR),
            ("TOTALAMONTBEGINAFTERDATEAPPR", r => r.TOTALAMONTBEGINAFTERDATEAPPR), ("PERIODBEGIN_NOPMT", r => r.PERIODBEGIN_NOPMT),
            ("TOTALAMOUNTIN", r => r.TOTALAMOUNTIN), ("PERIODEND_TOTALPMTCOC", r => r.PERIODEND_TOTALPMTCOC),
            ("PERIODEND_TOTALAMONTGUARANTEE", r => r.PERIODEND_TOTALAMONTGUARANTEE), ("PERIODEND_TOTALNOPMTCOC", r => r.PERIODEND_TOTALNOPMTCOC),
            ("PERIODEND_GUARANTEEVALUE", r => r.PERIODEND_GUARANTEEVALUE), ("PERIODEND_GUARANTEEVALUETCG", r => r.PERIODEND_GUARANTEEVALUETCG));
}

// ═══════════════════════════════════════════════════════════════════════════
// 47. RptPmtPaymentLoanBankMarketSum01 — Tổng hợp thị phần thanh toán vay NH
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPmtPaymentLoanBankMarketSum01Service
{
    Task<PagedResult<Rpt_PmtPaymentLoanBankMarketSum_01Dto>> SearchAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter);
    Task<PagedResult<Rpt_PmtPaymentLoanBankMarketSum_01DetailDto>> SearchDetailAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter);
}

public class RptPmtPaymentLoanBankMarketSum01Service(AppDbContext db) : IRptPmtPaymentLoanBankMarketSum01Service
{
    private async Task<List<Rpt_PmtPaymentLoanBankMarketSum_01DetailDto>> QueryDetailsAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.MoneyIncomeFrom, f.MoneyIncomeTo, TurboBWave4Errors.Rpt_PmtPaymentLoanBankMarketSum_01_InvalidInput, "ngày tiền về");

        var q = db.PmtPayments.AsNoTracking()
            .Include(p => p.Details)
            .Where(p => p.Funds == PmtPaymentConst.Funds.Loan && p.PaymentStatus == CarCarConst.Stage.Finished);

        if (f.MoneyIncomeFrom.HasValue)
        {
            var dFrom = f.MoneyIncomeFrom.Value.Date;
            q = q.Where(p => p.PaymentEndDate >= dFrom);
        }
        if (f.MoneyIncomeTo.HasValue)
        {
            var dTo = f.MoneyIncomeTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(p => p.PaymentEndDate <= dTo);
        }
        if (!string.IsNullOrWhiteSpace(f.Dealer))
        {
            var dc = f.Dealer.Trim();
            q = q.Where(p => p.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.Bank))
        {
            var bk = f.Bank.Trim();
            q = q.Where(p => p.BankLending == bk);
        }

        var flagHtc = TurboBWave4ReportHelper.MapFlagHtc(f.FlagHTC);
        var payments = await q.OrderBy(p => p.PaymentEndDate).AsNoTracking().ToListAsync();

        var carIds = payments.SelectMany(p => p.Details.Select(d => d.CarId)).Distinct().ToList();
        var carHtcMap = carIds.Count == 0
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId))
                .GroupBy(c => c.CarId).ToDictionaryAsync(g => g.Key, g => g.First().FlagisHTC, StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_PmtPaymentLoanBankMarketSum_01DetailDto>();
        foreach (var p in payments)
        {
            if (p.Details.Count == 0) continue;
            if (!string.IsNullOrEmpty(flagHtc))
            {
                var hasHtcMatch = p.Details.Any(d => string.Equals(carHtcMap.TryGetValue(d.CarId, out var h) ? h : d.FlagisHTC, flagHtc, StringComparison.OrdinalIgnoreCase));
                if (!hasHtcMatch) continue;
            }
            var month = (p.PaymentEndDate ?? p.CreatedDate).ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var bankParent = string.IsNullOrWhiteSpace(p.BankLending) ? (p.BankCodeSend ?? "") : p.BankLending!;
            var pAmt = p.TotalAmount != 0m ? p.TotalAmount : p.Details.Sum(d => d.Amount);
            rows.Add(new Rpt_PmtPaymentLoanBankMarketSum_01DetailDto
            {
                PAYMENTNO = p.PaymentNo,
                BANKLENDING = p.BankLending,
                BANKCODEPARENT = bankParent,
                DEALERCODE = p.DealerCode,
                PAYMENTENDDATE = p.PaymentEndDate,
                PAYMENTENDMONTH = month,
                TOTALAMOUNT = pAmt,
                INTERESTRATE = p.InterestRate ?? 0m,
                PAYMENTSTATUS = p.PaymentStatus,
                BANKCODERECEIVE = p.BankCodeReceive,
                BANKNAMERECEIVE = p.BankNameReceive,
                BANKCODESEND = p.BankCodeSend,
                BANKNAMESEND = p.BankNameSend,
                FUNDS = p.Funds
            });
        }
        return rows;
    }

    private async Task<List<Rpt_PmtPaymentLoanBankMarketSum_01Dto>> QuerySummaryAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter f)
    {
        var details = await QueryDetailsAsync(f);
        var monthTotals = details.GroupBy(x => x.PAYMENTENDMONTH)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.TOTALAMOUNT));

        return details
            .GroupBy(x => (Bank: x.BANKCODEPARENT ?? "", Month: x.PAYMENTENDMONTH))
            .Select(g =>
            {
                var totalAmt = g.Sum(x => x.TOTALAMOUNT);
                var totalInterest = g.Sum(x => x.TOTALAMOUNT * x.INTERESTRATE / 100m);
                var monthAll = monthTotals.GetValueOrDefault(g.Key.Month, 0m);
                var bankName = g.First().BANKNAMESEND ?? g.Key.Bank;
                return new Rpt_PmtPaymentLoanBankMarketSum_01Dto
                {
                    BANKCODEPARENT = g.Key.Bank,
                    BANKNAME = bankName,
                    PAYMENTENDMONTH = g.Key.Month,
                    TOTALAMOUNT = totalAmt,
                    MARKETPERCENT = monthAll != 0m ? Math.Round((totalAmt / monthAll) * 100m, 2) : 0m,
                    INTERESTRATEAVG = totalAmt != 0m ? Math.Round((totalInterest / totalAmt) * 100m, 4) : 0m
                };
            })
            .OrderBy(x => x.PAYMENTENDMONTH).ThenByDescending(x => x.TOTALAMOUNT)
            .ToList();
    }

    public async Task<PagedResult<Rpt_PmtPaymentLoanBankMarketSum_01Dto>> SearchAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QuerySummaryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_PmtPaymentLoanBankMarketSum_01DetailDto>> SearchDetailAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QuerySummaryAsync(filter),
            ("BANKCODEPARENT", r => r.BANKCODEPARENT), ("BANKNAME", r => r.BANKNAME),
            ("PAYMENTENDMONTH", r => r.PAYMENTENDMONTH), ("TOTALAMOUNT", r => r.TOTALAMOUNT),
            ("MARKETPERCENT", r => r.MARKETPERCENT), ("INTERESTRATEAVG", r => r.INTERESTRATEAVG));

    public async Task<byte[]> ExportDetailCsvAsync(RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryDetailsAsync(filter),
            ("PAYMENTNO", r => r.PAYMENTNO), ("BANKLENDING", r => r.BANKLENDING),
            ("DEALERCODE", r => r.DEALERCODE), ("PAYMENTENDMONTH", r => r.PAYMENTENDMONTH),
            ("TOTALAMOUNT", r => r.TOTALAMOUNT), ("INTERESTRATE", r => r.INTERESTRATE),
            ("PAYMENTSTATUS", r => r.PAYMENTSTATUS), ("FUNDS", r => r.FUNDS));
}

// ═══════════════════════════════════════════════════════════════════════════
// 48. RptPrincipleContract — Quản lý thông tin HĐNT
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptPrincipleContractService
{
    Task<PagedResult<Rpt_PrincipleContractDto>> SearchAsync(RptPrincipleContractSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptPrincipleContractSearchFilter filter);
}

public class RptPrincipleContractService(AppDbContext db) : IRptPrincipleContractService
{
    private async Task<List<Rpt_PrincipleContractDto>> QueryAsync(RptPrincipleContractSearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.PrincipleContractDateFrom, f.PrincipleContractDateTo, TurboBWave4Errors.Rpt_PrincipleContract_Get, "ngày HĐ nguyên tắc");
        TurboBWave4ReportHelper.ValidateDateRange(f.CreateDTimeFrom, f.CreateDTimeTo, TurboBWave4Errors.Rpt_PrincipleContract_Get, "ngày tạo HĐ nguyên tắc");

        var q = db.CtDealerContracts.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(f.PrincipleContractNo))
        {
            var pat = TurboBWave4ReportHelper.LikePat(f.PrincipleContractNo);
            q = q.Where(c => EF.Functions.Like(c.DlrCtrNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(c => c.DealerCode == dc);
        }
        if (f.PrincipleContractDateFrom.HasValue)
        {
            var dFrom = f.PrincipleContractDateFrom.Value.Date;
            q = q.Where(c => c.ContractDate >= dFrom);
        }
        if (f.PrincipleContractDateTo.HasValue)
        {
            var dTo = f.PrincipleContractDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.ContractDate <= dTo);
        }
        if (f.CreateDTimeFrom.HasValue)
        {
            var cFrom = f.CreateDTimeFrom.Value.Date;
            q = q.Where(c => c.CreateDTime >= cFrom);
        }
        if (f.CreateDTimeTo.HasValue)
        {
            var cTo = f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(c => c.CreateDTime <= cTo);
        }
        if (!string.IsNullOrWhiteSpace(f.NPPSignStatus))
        {
            var st = f.NPPSignStatus.Trim();
            q = q.Where(c => c.HTCSignStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerSignStatus))
        {
            var st = f.DealerSignStatus.Trim();
            q = q.Where(c => c.DlrSignStatus == st);
        }

        var items = await q.OrderBy(c => c.DlrCtrNo).AsNoTracking().ToListAsync();
        var caMap = await db.DlrCAs.AsNoTracking()
            .Where(ca => ca.FlagActive == "1")
            .GroupBy(ca => ca.DealerCode)
            .ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        return items.Select((c, idx) =>
        {
            caMap.TryGetValue(c.DealerCode, out var ca);
            return new Rpt_PrincipleContractDto
            {
                MyIdxSeq = idx,
                PrincipleContractNo = c.DlrCtrNo,
                DealerCode = c.DealerCode,
                PrincipleContractDate = c.ContractDate,
                PrincipleContractExpectedDate = c.ContractDate?.AddYears(1),
                BankInfo = string.IsNullOrWhiteSpace(c.BankNameMD) ? c.BankCodeMD : $"{c.BankCodeMD} - {c.BankNameMD}",
                Representative = ca?.CASubject ?? c.DlrApprBy ?? c.DealerCode,
                JobTitle = ca?.CAIssuer ?? "Đại diện đại lý",
                CreateDTime = c.CreateDTime,
                CreateBy = c.CreateBy,
                DealerSignStatus = c.DlrSignStatus,
                DealerSignDTime = c.DlrApprDTime,
                DealerSignBy = c.DlrApprBy,
                NPPSignStatus = c.HTCSignStatus,
                NPPSignDTime = c.HTCAppr2DTime ?? c.HTCAppr1DTime,
                NPPSignBy = c.HTCAppr2By ?? c.HTCAppr1By,
                FilePath = c.FilePath,
                FileName = c.FileName,
                FileUrl = c.FileUrl,
                FlagActive = c.DlrCtrStatus == CtDealerContractConst.DlrCtrStatus.Cancel ? "0" : "1",
                LogLUDateTime = c.LogLUDateTime,
                LogLUBy = c.LogLUBy
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_PrincipleContractDto>> SearchAsync(RptPrincipleContractSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptPrincipleContractSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("MyIdxSeq", r => r.MyIdxSeq), ("PrincipleContractNo", r => r.PrincipleContractNo),
            ("DealerCode", r => r.DealerCode), ("PrincipleContractDate", r => r.PrincipleContractDate),
            ("PrincipleContractExpectedDate", r => r.PrincipleContractExpectedDate), ("BankInfo", r => r.BankInfo),
            ("Representative", r => r.Representative), ("JobTitle", r => r.JobTitle),
            ("DealerSignStatus", r => r.DealerSignStatus), ("NPPSignStatus", r => r.NPPSignStatus),
            ("CreateDTime", r => r.CreateDTime), ("FlagActive", r => r.FlagActive));
}

// ═══════════════════════════════════════════════════════════════════════════
// 49. RptProfileGuaranteeEffect — Hồ sơ hiệu lực bảo lãnh (42 cột)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptProfileGuaranteeEffectService
{
    Task<PagedResult<Rpt_ProfileGuaranteeEffectDto>> SearchAsync(RptProfileGuaranteeEffectSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptProfileGuaranteeEffectSearchFilter filter);
}

public class RptProfileGuaranteeEffectService(AppDbContext db) : IRptProfileGuaranteeEffectService
{
    private async Task<List<Rpt_ProfileGuaranteeEffectDto>> QueryAsync(RptProfileGuaranteeEffectSearchFilter f)
    {
        if (f.ApprovedDateFrom.HasValue && f.ApprovedDateTo.HasValue && f.ApprovedDateFrom.Value.Date > f.ApprovedDateTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.Rpt_ProfileGuaranteeEffect_InvalidApprovedDateTo, "Ngày xác nhận ĐH Từ lớn hơn Đến.", 400);
        if (f.MortageEndDateFrom.HasValue && f.MortageEndDateTo.HasValue && f.MortageEndDateFrom.Value.Date > f.MortageEndDateTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.Rpt_ProfileGuaranteeEffect_InvalidMortageEndDateTo, "Ngày giao hồ sơ Từ lớn hơn Đến.", 400);
        if (f.DateStartFrom.HasValue && f.DateStartTo.HasValue && f.DateStartFrom.Value.Date > f.DateStartTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.Rpt_ProfileGuaranteeEffect_InvalidDateStartTo, "Ngày hiệu lực Từ lớn hơn Đến.", 400);
        if (f.DateEndFrom.HasValue && f.DateEndTo.HasValue && f.DateEndFrom.Value.Date > f.DateEndTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.Rpt_ProfileGuaranteeEffect_InvalidDateEndTo, "Ngày kết thúc Từ lớn hơn Đến.", 400);

        var carQ = db.CarCars.AsNoTracking().Where(c => c.SOCode != null && c.SOCode != "");
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var cid = f.CarId.Trim();
            carQ = carQ.Where(c => c.CarId == cid);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            carQ = carQ.Where(c => c.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var dcn = f.DlrCtrNo.Trim();
            carQ = carQ.Where(c => c.DlrCtrNo == dcn);
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var so = f.SOCode.Trim();
            carQ = carQ.Where(c => c.SOCode == so);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vin = f.VIN.Trim();
            carQ = carQ.Where(c => c.VIN == vin);
        }
        if (f.ApprovedDateFrom.HasValue)
        {
            var dFrom = f.ApprovedDateFrom.Value.Date;
            carQ = carQ.Where(c => c.ApprovedDate >= dFrom);
        }
        if (f.ApprovedDateTo.HasValue)
        {
            var dTo = f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1);
            carQ = carQ.Where(c => c.ApprovedDate <= dTo);
        }

        var cars = await carQ.OrderBy(c => c.CarId).AsNoTracking().ToListAsync();
        if (cars.Count == 0) return [];

        var carIds = cars.Select(c => c.CarId).ToList();
        var vins = cars.Where(c => !string.IsNullOrWhiteSpace(c.VIN)).Select(c => c.VIN!).Distinct().ToList();

        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>(StringComparer.OrdinalIgnoreCase)
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN))
                .GroupBy(v => v.VIN).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var grtDtls = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(d => d.Guarantee)
            .Where(d => carIds.Contains(d.CarId) && d.GuaranteeDetailStatus != "R" && d.GuaranteeDetailStatus != "C" && d.Guarantee != null)
            .ToListAsync();
        var grtByCar = grtDtls.GroupBy(d => d.CarId, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var pmtDtls = await db.PmtPaymentDetails.AsNoTracking()
            .Include(d => d.Payment)
            .Where(d => carIds.Contains(d.CarId) && d.Payment != null && d.Payment.PaymentStatus == CarCarConst.Stage.Finished)
            .ToListAsync();

        var docReqs = vins.Count == 0
            ? []
            : await db.CarDocReqDetails.AsNoTracking()
                .Include(d => d.DocReqList)
                .Where(d => vins.Contains(d.VIN) && d.DRDtlStatus != "R" && d.DRDtlStatus != "C" && d.DocReqList != null)
                .ToListAsync();

        var tcgInvs = vins.Count == 0
            ? []
            : await db.VatTcgInvoiceDetails.AsNoTracking()
                .Include(d => d.Header)
                .Where(d => vins.Contains(d.VIN) && d.TCGStatusDetail != "R" && d.TCGStatusDetail != "C"
                            && d.Header != null && (d.Header.SourceInvoiceCode == "INVOICEREPLACE" || d.Header.SourceInvoiceCode == "INVOICEROOT")
                            && d.Header.VatTCGStatus != "R" && d.Header.VatTCGStatus != "C")
                .ToListAsync();

        var htcInvs = vins.Count == 0
            ? []
            : await db.VatHtcInvoiceDetails.AsNoTracking()
                .Include(d => d.Invoice)
                .Where(d => vins.Contains(d.VIN) && d.HTCStatusDetail != "R" && d.HTCStatusDetail != "C"
                            && d.Invoice != null && (d.Invoice.SourceInvoiceCode == "INVOICEREPLACE" || d.Invoice.SourceInvoiceCode == "INVOICEROOT")
                            && d.Invoice.VatHTCStatus != "R" && d.Invoice.VatHTCStatus != "C")
                .ToListAsync();

        var cdodMap = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => carIds.Contains(d.CarId) && (d.ConfirmStatus == "P" || d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
            .GroupBy(d => d.CarId)
            .ToDictionaryAsync(g => g.Key, g => g.OrderByDescending(x => x.DeliveryOutDate).First(), StringComparer.OrdinalIgnoreCase);

        var dlvMinMap = vins.Count == 0
            ? new Dictionary<string, DateTime?>(StringComparer.OrdinalIgnoreCase)
            : await db.StoDlvMinutes.AsNoTracking()
                .Where(m => vins.Contains(m.VIN) && m.TranspReqType == StoTranspReqConst.TranspReqType.CarTransport
                            && m.FDlvMnStatus != "R" && m.FDlvMnStatus != "C" && m.TDlvMnStatus != "R" && m.TDlvMnStatus != "C")
                .GroupBy(m => m.VIN)
                .ToDictionaryAsync(g => g.Key, g => g.First().DlvEndDate, StringComparer.OrdinalIgnoreCase);

        var tminMap = await db.CarTransportMinutesDetails.AsNoTracking()
            .Include(d => d.Header)
            .Where(d => carIds.Contains(d.CarId) && d.TransportMinutesDtlStatus != "R" && d.TransportMinutesDtlStatus != "C"
                        && d.Header != null && d.Header.TransportMinutesStatus != "R" && d.Header.TransportMinutesStatus != "C")
            .GroupBy(d => d.CarId)
            .ToDictionaryAsync(g => g.Key, g => g.First().Header!, StringComparer.OrdinalIgnoreCase);

        var dealerNameMap = await db.DlsDeals.AsNoTracking()
            .Where(d => d.DealerName != null)
            .GroupBy(d => d.DealerCode)
            .ToDictionaryAsync(g => g.Key, g => g.First().DealerName!, StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_ProfileGuaranteeEffectDto>();
        foreach (var c in cars)
        {
            CarVin? cv = null;
            if (!string.IsNullOrWhiteSpace(c.VIN)) vinMap.TryGetValue(c.VIN, out cv);
            grtByCar.TryGetValue(c.CarId, out var pgd);
            var pg = pgd?.Guarantee;

            if (!string.IsNullOrWhiteSpace(f.StatusMortageEnd) && !string.Equals(cv?.StatusMortageEnd, f.StatusMortageEnd.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(f.DocumentsStatus) && !string.Equals(cv?.DocumentsStatus, f.DocumentsStatus.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            if (f.MortageEndDateFrom.HasValue && (!cv?.MortageEndDate.HasValue == true || cv!.MortageEndDate!.Value.Date < f.MortageEndDateFrom.Value.Date)) continue;
            if (f.MortageEndDateTo.HasValue && (!cv?.MortageEndDate.HasValue == true || cv!.MortageEndDate!.Value.Date > f.MortageEndDateTo.Value.Date)) continue;
            if (f.DateStartFrom.HasValue && (!pgd?.DateStart.HasValue == true || pgd!.DateStart!.Value.Date < f.DateStartFrom.Value.Date)) continue;
            if (f.DateStartTo.HasValue && (!pgd?.DateStart.HasValue == true || pgd!.DateStart!.Value.Date > f.DateStartTo.Value.Date)) continue;
            if (f.DateEndFrom.HasValue && (!pgd?.DateEnd.HasValue == true || pgd!.DateEnd!.Value.Date < f.DateEndFrom.Value.Date)) continue;
            if (f.DateEndTo.HasValue && (!pgd?.DateEnd.HasValue == true || pgd!.DateEnd!.Value.Date > f.DateEndTo.Value.Date)) continue;
            if (!string.IsNullOrWhiteSpace(f.GrtBankCode) && !string.Equals(pg?.BankCode, f.GrtBankCode.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(f.BankGuaranteeNo) && !string.Equals(pg?.BankGuaranteeNo, f.BankGuaranteeNo.Trim(), StringComparison.OrdinalIgnoreCase)) continue;

            var maxPmtEnd = pmtDtls.Where(p => string.Equals(p.CarId, c.CarId, StringComparison.OrdinalIgnoreCase) && p.Payment!.PaymentEndDate.HasValue)
                .Select(p => p.Payment!.PaymentEndDate!.Value).DefaultIfEmpty().Max();
            if (f.PaymentEndDateTo.HasValue && (maxPmtEnd == default || maxPmtEnd.Date > f.PaymentEndDateTo.Value.Date)) continue;

            // Xác định TypeReport: "1" (SPECIAL/DEALER), "0" (NORMAL không có SPECIAL)
            var vinDocs = string.IsNullOrWhiteSpace(c.VIN)
                ? []
                : docReqs.Where(d => string.Equals(d.VIN, c.VIN, StringComparison.OrdinalIgnoreCase)).ToList();
            string typeCode = "";
            if (vinDocs.Any(d => d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Special || d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Dealer))
                typeCode = "1";
            else if (vinDocs.Any(d => d.DocReqList!.TypeCRR == CarDocReqListConst.DocReqType.Normal))
                typeCode = "0";

            if (!string.IsNullOrWhiteSpace(f.TypeReport) && !string.Equals(typeCode, f.TypeReport.Trim(), StringComparison.OrdinalIgnoreCase)) continue;

            var grtPmtAF = pmtDtls
                .Where(p => string.Equals(p.CarId, c.CarId, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(p.GuaranteeNo))
                .Sum(p => p.Amount);
            var grtVal = pgd?.GuaranteeValue ?? 0m;

            cdodMap.TryGetValue(c.CarId, out var cdod);
            DateTime? sdmDlvEnd = null;
            if (!string.IsNullOrWhiteSpace(c.VIN)) dlvMinMap.TryGetValue(c.VIN, out sdmDlvEnd);
            tminMap.TryGetValue(c.CarId, out var ctm);

            var vtcg = string.IsNullOrWhiteSpace(c.VIN) ? null : tcgInvs.FirstOrDefault(x => string.Equals(x.VIN, c.VIN, StringComparison.OrdinalIgnoreCase))?.Header;
            var vhtc = string.IsNullOrWhiteSpace(c.VIN) ? null : htcInvs.FirstOrDefault(x => string.Equals(x.VIN, c.VIN, StringComparison.OrdinalIgnoreCase))?.Invoice;

            rows.Add(new Rpt_ProfileGuaranteeEffectDto
            {
                cc_CarId = c.CarId,
                cv_VIN = cv?.VIN ?? c.VIN,
                cv_EngineNo = cv?.EngineNo,
                cv_CONo = cv?.CONo,
                osod_ApprovedDate = c.ApprovedDate,
                mcs_SpecDescription = c.SpecDescription ?? c.SpecCode,
                cc_UnitPriceActual = c.UnitPriceActual,
                pgd_GuaranteeValue = grtVal,
                pgd_DateStart = pgd?.DateStart,
                pgd_DateEnd = pgd?.DateEnd,
                GuarenteePmtAmount_AF = grtPmtAF,
                GuaranteeValue_Remain = grtVal - grtPmtAF,
                pg_BankGuaranteeNo = pg?.BankGuaranteeNo,
                pg_GuaranteeType = pg?.GuaranteeType,
                pg_BankCode = pg?.BankCode,
                pg_BankCodeMonitor = pg?.BankCodeMonitor,
                pg_DateOpen = pg?.DateOpen,
                pg_DateExpired = pg?.DateExpired,
                pg_TermActual = pg?.TermActual,
                ct_lrCtrNo = c.DlrCtrNo,
                cc_SOCode = c.SOCode,
                cdod_DeliveryOutDate = cdod?.DeliveryOutDate,
                sdm_DlvEndDate = sdmDlvEnd,
                ctm_TransportMinutesNo = ctm?.TransportMinutesNo,
                ctm_HTCAppr2DateTime = ctm?.HTCAppr2DateTime,
                vhtci_HTCInvoiceCode = vhtc?.HTCInvoiceNo,
                vtcgi_TCGInvoiceCode = vtcg?.TCGInvoiceNo,
                cv_InvoiceNoFactory = cv?.InvoiceNoFactory,
                cv_InvoiceFactorySearch = cv?.InvoiceFactorySearch,
                md_DealerCode = c.DealerCode,
                md_DealerName = dealerNameMap.TryGetValue(c.DealerCode, out var dn) ? dn : c.DealerCode,
                TextReport = typeCode switch { "0" => "Giao hồ sơ theo QĐN", "1" => "Giao hồ sơ trực tiếp Đại lý", _ => "" },
                cv_MortageEndDate = cv?.MortageEndDate,
                cv_MortageBankCode = cv?.HandOverBankCode,
                vattcg_TCGInvoiceCode = vtcg?.TCGInvoiceCode,
                vattcg_TCGInvoiceDate = vtcg?.TCGInvoiceDate,
                vattcg_TCGInvoiceNo = vtcg?.TCGInvoiceNo,
                vattcg_OS_HDDT_InvoiceCode = vtcg?.OS_HDDT_InvoiceCode,
                vathtc_HTCInvoiceCode = vhtc?.HTCInvoiceCode,
                vathtc_HTCInvoiceDate = vhtc?.HTCInvoiceDate,
                vathtc_HTCInvoiceNo = vhtc?.HTCInvoiceNo,
                vathtc_OS_HDDT_InvoiceCode = vhtc?.OS_HDDT_InvoiceCode
            });
        }
        return rows;
    }

    public async Task<PagedResult<Rpt_ProfileGuaranteeEffectDto>> SearchAsync(RptProfileGuaranteeEffectSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptProfileGuaranteeEffectSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("cc_CarId", r => r.cc_CarId), ("cv_VIN", r => r.cv_VIN), ("cv_EngineNo", r => r.cv_EngineNo),
            ("md_DealerCode", r => r.md_DealerCode), ("md_DealerName", r => r.md_DealerName),
            ("pg_BankGuaranteeNo", r => r.pg_BankGuaranteeNo), ("pg_BankCode", r => r.pg_BankCode),
            ("pgd_GuaranteeValue", r => r.pgd_GuaranteeValue), ("GuarenteePmtAmount_AF", r => r.GuarenteePmtAmount_AF),
            ("GuaranteeValue_Remain", r => r.GuaranteeValue_Remain), ("TextReport", r => r.TextReport),
            ("cv_MortageEndDate", r => r.cv_MortageEndDate), ("vathtc_HTCInvoiceNo", r => r.vathtc_HTCInvoiceNo),
            ("vattcg_TCGInvoiceNo", r => r.vattcg_TCGInvoiceNo));
}

// ═══════════════════════════════════════════════════════════════════════════
// 50. RptQuotaForDealer — Theo dõi Quota từng đại lý (Mng_Quota)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptQuotaForDealerService
{
    Task<PagedResult<Rpt_QuotaForDealerDto>> SearchAsync(RptQuotaForDealerSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptQuotaForDealerSearchFilter filter);
}

public class RptQuotaForDealerService(AppDbContext db) : IRptQuotaForDealerService
{
    private async Task<List<Rpt_QuotaForDealerDto>> QueryAsync(RptQuotaForDealerSearchFilter f)
    {
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fl = f.FlagActive.Trim();
            if (fl != "0" && fl != "1")
                throw new CarDomainException(TurboBWave4Errors.Mng_Quota_Get, $"Trạng thái FlagActive '{f.FlagActive}' không hợp lệ (chỉ nhận '0' hoặc '1').", 400);
        }

        var q = db.MngQuotas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = TurboBWave4ReportHelper.LikePat(f.SpecCode);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fl = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fl);
        }

        var rows = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.SpecCode)
            .AsNoTracking()
            .ToListAsync();

        return rows.Select(x => new Rpt_QuotaForDealerDto
        {
            DealerCode = x.DealerCode,
            md_DealerName = x.md_DealerName ?? x.DealerCode,
            SpecCode = x.SpecCode,
            mcm_ModelCode = x.mcm_ModelCode,
            mcm_ModelName = x.mcm_ModelName,
            mcs_SpecDescription = x.mcs_SpecDescription,
            QtyQuota = x.QtyQuota,
            FlagActive = x.FlagActive,
            UpdateBy = x.UpdateBy,
            UpdateDTime = x.UpdateDTime,
            LogLUDateTime = x.LogLUDateTime,
            LogLUBy = x.LogLUBy
        }).ToList();
    }

    public async Task<PagedResult<Rpt_QuotaForDealerDto>> SearchAsync(RptQuotaForDealerSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptQuotaForDealerSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DealerCode", r => r.DealerCode), ("md_DealerName", r => r.md_DealerName),
            ("SpecCode", r => r.SpecCode), ("mcm_ModelCode", r => r.mcm_ModelCode),
            ("mcm_ModelName", r => r.mcm_ModelName), ("mcs_SpecDescription", r => r.mcs_SpecDescription),
            ("QtyQuota", r => r.QtyQuota), ("FlagActive", r => r.FlagActive),
            ("UpdateDTime", r => r.UpdateDTime), ("UpdateBy", r => r.UpdateBy));
}

// ═══════════════════════════════════════════════════════════════════════════
// 51. RptReportCarDocReq — Báo cáo đề nghị giấy tờ
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptReportCarDocReqService
{
    Task<PagedResult<Rpt_ReportCarDocReqDto>> SearchAsync(RptReportCarDocReqSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptReportCarDocReqSearchFilter filter);
}

public class RptReportCarDocReqService(AppDbContext db) : IRptReportCarDocReqService
{
    private async Task<List<Rpt_ReportCarDocReqDto>> QueryAsync(RptReportCarDocReqSearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave4Errors.Rpt_ReportCarDocReq_InvalidInput_CVMortageEndDate, "ngày giao hồ sơ");

        var q = db.CarVins.AsNoTracking().AsQueryable();
        if (f.DateFrom.HasValue)
        {
            var dFrom = f.DateFrom.Value.Date;
            q = q.Where(v => v.MortageEndDate >= dFrom);
        }
        if (f.DateTo.HasValue)
        {
            var dTo = f.DateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(v => v.MortageEndDate <= dTo);
        }
        if (!string.IsNullOrWhiteSpace(f.Status))
        {
            var st = f.Status.Trim();
            q = q.Where(v => v.StatusMortageEnd == st);
        }
        if (!string.IsNullOrWhiteSpace(f.VinNo))
        {
            var pat = TurboBWave4ReportHelper.LikePat(f.VinNo);
            q = q.Where(v => EF.Functions.Like(v.VIN, pat, "\\"));
        }

        var vinList = await q.OrderBy(v => v.VIN).AsNoTracking().ToListAsync();
        if (vinList.Count == 0) return [];

        var vins = vinList.Select(v => v.VIN).ToList();
        var carMap = await db.CarCars.AsNoTracking()
            .Where(c => c.VIN != null && vins.Contains(c.VIN))
            .GroupBy(c => c.VIN!)
            .ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var carIds = carMap.Values.Select(c => c.CarId).Distinct().ToList();
        var docReqs = await db.CarDocReqDetails.AsNoTracking()
            .Include(d => d.DocReqList)
            .Where(d => vins.Contains(d.VIN) && d.DRDtlStatus != "R" && d.DRDtlStatus != "C")
            .ToListAsync();
        var docMap = docReqs.GroupBy(d => d.VIN, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var grtMap = carIds.Count == 0
            ? new Dictionary<string, PmtGuaranteeDetail>(StringComparer.OrdinalIgnoreCase)
            : await db.PmtGuaranteeDetails.AsNoTracking()
                .Include(d => d.Guarantee)
                .Where(d => carIds.Contains(d.CarId) && d.GuaranteeDetailStatus != "R" && d.GuaranteeDetailStatus != "C")
                .GroupBy(d => d.CarId)
                .ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        return vinList.Select((v, idx) =>
        {
            carMap.TryGetValue(v.VIN, out var cc);
            docMap.TryGetValue(v.VIN, out var cdr);
            PmtGuaranteeDetail? pgd = null;
            if (cc != null) grtMap.TryGetValue(cc.CarId, out pgd);

            return new Rpt_ReportCarDocReqDto
            {
                INDEX = idx + 1,
                VIN = v.VIN,
                MODELCODE = v.ModelCode,
                ENGINENO = v.EngineNo,
                MORTAGEENDDATE = v.MortageEndDate,
                BILLNO = v.BillNo,
                STATUSMORTAGEEND = v.StatusMortageEnd,
                DRFULLDOCDATE = v.DRFullDocDate,
                DREXPECTEDDATE = v.DRExpectedDate,
                REDEEMDATE = v.RedeemDate,
                TYPECB = v.TypeCB,
                LOAITHUNG = v.LoaiThung,
                ACTUALSPEC = v.ActualSpec,
                SERIALNO = v.SerialNo,
                LOCATION = v.Location,
                INSPECTIONDATE = v.InspectionDate,
                DECLARATIONNO = v.DeclarationNo,
                DOCDELIVERYREQDATE = v.DocDeliveryReqDate,
                TCGUNITPRICE = v.TCGUnitPrice,
                TAXPAYMENTDATE = v.TaxPaymentDate,
                FGFORMNO = v.FGFormNo,
                ISSUEDDATE = v.IssuedDate,
                QCNO = v.QCNo,
                CLEARANCEFORMNO = v.ClearanceFormNo,
                CLEARANCEFORMDATE = v.ClearanceFormDate,
                CABINCERTIFICATENO = v.CabinCertificateNo,
                CABINCONO = v.CabinCONo,
                CABININVOICENO = v.CabinInvoiceNo,
                CABININVOICEDATE = v.CabinInvoiceDate,
                CABINCERTIFICATEDATE = v.CabinCertificateDate,
                TINVOICEPRICE = v.TInvoicePrice,
                FLAGSELLOSHTC = v.FlagSellOSHTC,
                FLAGINVOICEADJ = v.FlagInvoiceAdj,
                HANDOVERBANKCODE = v.HandOverBankCode,
                INVOICEFACTORYSEARCH = v.InvoiceFactorySearch,
                FLAGISHTC = v.FlagisHTC,
                INVOICENOTRANSFERRED = v.InvoiceNoTransferred,
                INVOICETRANSFERREDDATE = v.InvoiceTransferredDate,
                INVOICETRANSFERREDSEARCH = v.InvoiceTransferredSearch,
                BATTERYNO = v.BatteryNo,
                FLAGDOCREQ = v.FlagDocReq,
                AVNCODE = v.AVNCode,
                AVNDATE = v.AVNDate,
                AVNDATEIMPORT = v.AVNDateImport,
                INVOICESPECNAME = v.InvoiceSpecName,
                PRODUCTIONYEARACTUAL = v.ProductionYearActual,
                VINYEAR = v.VINYear,
                CDRLDRLISTCODE = cdr?.DRListCode,
                CDRLCREATEDDATE = cdr?.DocReqList?.CreatedDate,
                PGDDATESTART = pgd?.DateStart,
                PGDGUARANTEENO = pgd?.GuaranteeNo,
                CDRDDRDTLSTATUS = cdr?.DRDtlStatus,
                MBBANKNAME = pgd?.Guarantee?.BankName ?? pgd?.Guarantee?.BankCode ?? cdr?.BankName,
                MCSSPECDESCRIPTION = cc?.SpecDescription ?? v.InvoiceSpecName ?? v.ActualSpec
            };
        }).ToList();
    }

    public async Task<PagedResult<Rpt_ReportCarDocReqDto>> SearchAsync(RptReportCarDocReqSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptReportCarDocReqSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("INDEX", r => r.INDEX), ("VIN", r => r.VIN), ("MODELCODE", r => r.MODELCODE),
            ("ENGINENO", r => r.ENGINENO), ("MORTAGEENDDATE", r => r.MORTAGEENDDATE),
            ("STATUSMORTAGEEND", r => r.STATUSMORTAGEEND), ("DECLARATIONNO", r => r.DECLARATIONNO),
            ("CDRLDRLISTCODE", r => r.CDRLDRLISTCODE), ("CDRLCREATEDDATE", r => r.CDRLCREATEDDATE),
            ("CDRDDRDTLSTATUS", r => r.CDRDDRDTLSTATUS), ("PGDGUARANTEENO", r => r.PGDGUARANTEENO),
            ("MBBANKNAME", r => r.MBBANKNAME), ("MCSSPECDESCRIPTION", r => r.MCSSPECDESCRIPTION));
}

// ═══════════════════════════════════════════════════════════════════════════
// 52. RptRevenueHTCInvoice — Doanh thu hóa đơn HTC theo 12 tháng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptRevenueHTCInvoiceService
{
    Task<PagedResult<Rpt_Revenue_HTCInvoiceDto>> SearchAsync(RptRevenueHTCInvoiceSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptRevenueHTCInvoiceSearchFilter filter);
}

public class RptRevenueHTCInvoiceService(AppDbContext db) : IRptRevenueHTCInvoiceService
{
    private async Task<List<Rpt_Revenue_HTCInvoiceDto>> QueryAsync(RptRevenueHTCInvoiceSearchFilter f)
    {
        int year = DateTime.Today.Year;
        if (!string.IsNullOrWhiteSpace(f.strnrptYear))
        {
            if (!int.TryParse(f.strnrptYear.Trim(), out year) || year < 1900 || year > 2100)
                throw new CarDomainException(TurboBWave4Errors.RptStatistic_DealerStock_21_InvalidInput, $"Năm báo cáo '{f.strnrptYear}' không hợp lệ (1900..2100).", 400);
        }
        var typeRpt = string.IsNullOrWhiteSpace(f.TypeReport) ? "0" : f.TypeReport.Trim();
        if (typeRpt != "0" && typeRpt != "1")
            throw new CarDomainException(TurboBWave4Errors.Rpt_Revenue_HTCInvoice_Get, $"Loại báo cáo TypeReport '{f.TypeReport}' không hợp lệ ('0' hoặc '1').", 400);

        var dFrom = new DateTime(year, 1, 1);
        var dTo = new DateTime(year, 12, 31, 23, 59, 59);

        var dtls = await db.VatHtcInvoiceDetails.AsNoTracking()
            .Include(d => d.Invoice)
            .Where(d => d.HTCStatusDetail == VatHtcInvoiceConst.Status.Finished
                        && d.Invoice != null
                        && d.Invoice.VatHTCStatus == VatHtcInvoiceConst.Status.Finished
                        && d.Invoice.HTCInvoiceDate >= dFrom && d.Invoice.HTCInvoiceDate <= dTo)
            .AsNoTracking().ToListAsync();

        var vins = dtls.Select(d => d.VIN).Distinct().ToList();
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>(StringComparer.OrdinalIgnoreCase)
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN))
                .GroupBy(v => v.VIN).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var lines = dtls.Select(d =>
        {
            var inv = d.Invoice!;
            var sign = inv.InvoiceAdjType == VatHtcInvoiceConst.AdjType.AdjDecrease ? -1m : 1m;
            var qty = (inv.SourceInvoiceCode != VatHtcInvoiceConst.SourceCode.InvoiceReplace && inv.SourceInvoiceCode != VatHtcInvoiceConst.SourceCode.InvoiceRoot) ? 0 : 1;
            var amt = (d.DonGia != 0m ? d.DonGia : d.HTCUnitPrice) * sign;
            vinMap.TryGetValue(d.VIN, out var cv);
            return new
            {
                inv.DealerCode,
                DealerName = inv.Buyer_Company ?? inv.DealerCode,
                CompanyName = inv.Buyer_Company ?? inv.DealerCode,
                ModelCode = d.ModelCode ?? cv?.ModelCode ?? "",
                ActualSpec = d.ActualSpec ?? cv?.ActualSpec ?? d.SpecCode ?? "",
                SpecDescription = d.SpecDescription ?? cv?.InvoiceSpecName ?? "",
                AssemblyStatus = d.CarType ?? "CKD",
                Month = inv.HTCInvoiceDate!.Value.Month,
                Qty = qty,
                Amount = amt
            };
        }).ToList();

        if (typeRpt == "0")
        {
            return lines.GroupBy(x => (x.DealerCode, x.DealerName, x.CompanyName))
                .Select(g =>
                {
                    var dto = new Rpt_Revenue_HTCInvoiceDto
                    {
                        DEALERCODE = g.Key.DealerCode,
                        DEALERNAME = g.Key.DealerName,
                        COMPANYNAME = g.Key.CompanyName
                    };
                    FillMonths(dto, g.Select(x => (x.Month, x.Qty, x.Amount)));
                    return dto;
                })
                .OrderBy(x => x.DEALERCODE)
                .ToList();
        }
        else
        {
            return lines.GroupBy(x => (x.ModelCode, x.ActualSpec, x.SpecDescription, x.AssemblyStatus))
                .Select(g =>
                {
                    var dto = new Rpt_Revenue_HTCInvoiceDto
                    {
                        MODELCODE = g.Key.ModelCode,
                        ACTUALSPEC = g.Key.ActualSpec,
                        SPECDESCRIPTION = g.Key.SpecDescription,
                        ASSEMBLYSTATUS = g.Key.AssemblyStatus
                    };
                    FillMonths(dto, g.Select(x => (x.Month, x.Qty, x.Amount)));
                    return dto;
                })
                .OrderBy(x => x.MODELCODE).ThenBy(x => x.ACTUALSPEC)
                .ToList();
        }
    }

    private static void FillMonths(Rpt_Revenue_HTCInvoiceDto dto, IEnumerable<(int Month, int Qty, decimal Amount)> items)
    {
        var byM = items.GroupBy(x => x.Month).ToDictionary(g => g.Key, g => (Qty: g.Sum(x => x.Qty), Amt: g.Sum(x => x.Amount)));
        (int Q, decimal A) M(int m) => byM.TryGetValue(m, out var v) ? v : (0, 0m);
        (dto.SOLUONG_01, dto.TONGDOANHTHU_01) = M(1);
        (dto.SOLUONG_02, dto.TONGDOANHTHU_02) = M(2);
        (dto.SOLUONG_03, dto.TONGDOANHTHU_03) = M(3);
        (dto.SOLUONG_04, dto.TONGDOANHTHU_04) = M(4);
        (dto.SOLUONG_05, dto.TONGDOANHTHU_05) = M(5);
        (dto.SOLUONG_06, dto.TONGDOANHTHU_06) = M(6);
        (dto.SOLUONG_07, dto.TONGDOANHTHU_07) = M(7);
        (dto.SOLUONG_08, dto.TONGDOANHTHU_08) = M(8);
        (dto.SOLUONG_09, dto.TONGDOANHTHU_09) = M(9);
        (dto.SOLUONG_10, dto.TONGDOANHTHU_10) = M(10);
        (dto.SOLUONG_11, dto.TONGDOANHTHU_11) = M(11);
        (dto.SOLUONG_12, dto.TONGDOANHTHU_12) = M(12);
        dto.SOLUONG = dto.SOLUONG_01 + dto.SOLUONG_02 + dto.SOLUONG_03 + dto.SOLUONG_04 + dto.SOLUONG_05 + dto.SOLUONG_06
                    + dto.SOLUONG_07 + dto.SOLUONG_08 + dto.SOLUONG_09 + dto.SOLUONG_10 + dto.SOLUONG_11 + dto.SOLUONG_12;
        dto.TONGDOANHTHU = dto.TONGDOANHTHU_01 + dto.TONGDOANHTHU_02 + dto.TONGDOANHTHU_03 + dto.TONGDOANHTHU_04
                         + dto.TONGDOANHTHU_05 + dto.TONGDOANHTHU_06 + dto.TONGDOANHTHU_07 + dto.TONGDOANHTHU_08
                         + dto.TONGDOANHTHU_09 + dto.TONGDOANHTHU_10 + dto.TONGDOANHTHU_11 + dto.TONGDOANHTHU_12;
    }

    public async Task<PagedResult<Rpt_Revenue_HTCInvoiceDto>> SearchAsync(RptRevenueHTCInvoiceSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptRevenueHTCInvoiceSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DEALERCODE", r => r.DEALERCODE), ("DEALERNAME", r => r.DEALERNAME),
            ("MODELCODE", r => r.MODELCODE), ("ACTUALSPEC", r => r.ACTUALSPEC),
            ("SOLUONG_01", r => r.SOLUONG_01), ("TONGDOANHTHU_01", r => r.TONGDOANHTHU_01),
            ("SOLUONG_06", r => r.SOLUONG_06), ("TONGDOANHTHU_06", r => r.TONGDOANHTHU_06),
            ("SOLUONG_12", r => r.SOLUONG_12), ("TONGDOANHTHU_12", r => r.TONGDOANHTHU_12),
            ("SOLUONG", r => r.SOLUONG), ("TONGDOANHTHU", r => r.TONGDOANHTHU));
}

// ═══════════════════════════════════════════════════════════════════════════
// 53. RptSaleBaoCaoTongHopGet — Báo cáo tổng hợp theo đại lý (27 chỉ tiêu)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSaleBaoCaoTongHopGetService
{
    Task<PagedResult<Rpt_Sale_BaoCaoTongHopGetDto>> SearchAsync(RptSaleBaoCaoTongHopGetSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSaleBaoCaoTongHopGetSearchFilter filter);
}

public class RptSaleBaoCaoTongHopGetService(AppDbContext db) : IRptSaleBaoCaoTongHopGetService
{
    private static readonly HashSet<string> HiddenDealers = new(StringComparer.OrdinalIgnoreCase) { "HTC", "VKL01", "HTCV", "HTCVN" };

    private async Task<List<Rpt_Sale_BaoCaoTongHopGetDto>> QueryAsync(RptSaleBaoCaoTongHopGetSearchFilter f)
    {
        if (f.TDateReport.HasValue && f.TDateReport.Value.Year < 1900)
            throw new CarDomainException(TurboBWave4Errors.Rpt_Sale_BaoCaoTongHopGet_InvalidInput, "Ngày báo cáo TDateReport không hợp lệ.", 400);

        var tDate = (f.TDateReport ?? DateTime.Today).Date;
        var monthStart = new DateTime(tDate.Year, tDate.Month, 1);
        var prevMonthStart = monthStart.AddMonths(-1);
        var prevYearStart = new DateTime(tDate.Year - 1, tDate.Month, 1);
        var prevYearEnd = prevYearStart.AddMonths(1).AddDays(-1);
        var endOfDay = tDate.AddDays(1).AddTicks(-1);

        var areaMap = await TurboBWave4ReportHelper.BuildDealerAreaMapAsync(db);
        var cars = await db.CarCars.AsNoTracking().ToListAsync();
        var dlvDtls = await db.CarDeliveryOrderDetails.AsNoTracking().Include(d => d.DeliveryOrder).Where(d => d.DeliveryOrder != null).ToListAsync();
        var dealDtls = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal).Where(d => d.Deal != null).ToListAsync();
        var contracts = await db.DlrContracts.AsNoTracking().Include(c => c.Details).ToListAsync();
        var salesmen = await db.MstSalesMen.AsNoTracking().Where(s => s.FlagActive == "1").ToListAsync();

        var allDealers = cars.Select(c => c.DealerCode)
            .Concat(dlvDtls.Select(d => d.DeliveryOrder!.DealerCode))
            .Concat(dealDtls.Select(d => d.Deal!.DealerCode))
            .Concat(contracts.Select(c => c.DealerCode))
            .Concat(salesmen.Select(s => s.DealerCode))
            .Where(d => !string.IsNullOrWhiteSpace(d) && !HiddenDealers.Contains(d))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            allDealers = allDealers.Where(d => string.Equals(d, dc, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var prevDate = tDate.AddYears(-1);
        var prevDateEnd = prevDate.AddDays(1).AddTicks(-1);
        var soldRetailCarIds = dealDtls
            .Where(d => d.Deal!.DealerCodeBuyer == null && (d.DeliveryStatus == "A" || d.DeliveryStatus == "F") && d.DeliveryDate <= endOfDay)
            .Select(d => d.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var soldRetailBeforePrevYearIds = dealDtls
            .Where(d => d.Deal!.DealerCodeBuyer == null && (d.DeliveryStatus == "A" || d.DeliveryStatus == "F") && d.DeliveryDate <= prevDateEnd)
            .Select(d => d.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var custCodesBcth = dealDtls
            .Select(d => d.Deal!.CustomerCodeBuyer ?? d.Deal.CustomerCodeDriver)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var custMapBcth = custCodesBcth.Count == 0
            ? new Dictionary<string, DlsDealerCustomer>(StringComparer.OrdinalIgnoreCase)
            : await db.DlsDealerCustomers.AsNoTracking().Where(c => custCodesBcth.Contains(c.CustomerCode))
                .GroupBy(c => c.CustomerCode).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<Rpt_Sale_BaoCaoTongHopGetDto>();
        foreach (var dc in allDealers)
        {
            var areaPrefix = TurboBWave4ReportHelper.AreaFromDealerPrefix(dc);
            var zoneCode = areaMap.TryGetValue(dc, out var az) ? az : areaPrefix;
            if (!string.IsNullOrWhiteSpace(f.ZoneCode) && !string.Equals(zoneCode, f.ZoneCode.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            var dCars = cars.Where(c => string.Equals(c.DealerCode, dc, StringComparison.OrdinalIgnoreCase) && c.CreatedDate <= endOfDay).ToList();
            var dDlvs = dlvDtls.Where(d => string.Equals(d.DeliveryOrder!.DealerCode, dc, StringComparison.OrdinalIgnoreCase)
                                           && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F")).ToList();
            var dDeals = dealDtls.Where(d => string.Equals(d.Deal!.DealerCode, dc, StringComparison.OrdinalIgnoreCase)
                                             && (d.DeliveryStatus == "A" || d.DeliveryStatus == "F")).ToList();

            var doanhSoBanHang = dDlvs.Count(d => d.DeliveryOutDate >= monthStart && d.DeliveryOutDate <= endOfDay);
            var banLeDeals = dDeals.Where(d => d.Deal!.DealerCodeBuyer == null && d.DeliveryDate >= monthStart && d.DeliveryDate <= endOfDay).ToList();
            var banLe = banLeDeals.Count;
            var xeBanTaiTinh = banLeDeals.Count(d =>
            {
                var deal = d.Deal!;
                var custCode = deal.CustomerCodeBuyer ?? deal.CustomerCodeDriver;
                custMapBcth.TryGetValue(custCode ?? "", out var cust);
                var dealerArea = deal.AreaNameDealer ?? zoneCode;
                var cusArea = deal.AreaNameCus ?? cust?.ProvinceName ?? deal.BuyerProvince;
                if (string.IsNullOrWhiteSpace(cusArea) || string.IsNullOrWhiteSpace(dealerArea)) return false;
                return string.Equals(cusArea.Trim(), dealerArea.Trim(), StringComparison.OrdinalIgnoreCase);
            });
            var banNgang = dDeals.Count(d => !string.IsNullOrWhiteSpace(d.Deal!.DealerCodeBuyer) && d.DeliveryDate >= monthStart && d.DeliveryDate <= endOfDay);
            var muaNgang = dealDtls.Count(d => string.Equals(d.Deal!.DealerCodeBuyer, dc, StringComparison.OrdinalIgnoreCase) && d.DeliveryDate >= monthStart && d.DeliveryDate <= endOfDay);
            var banTaxi = dDeals.Count(d => (d.Deal!.SalesType ?? "").Contains("TAXI", StringComparison.OrdinalIgnoreCase) && d.DeliveryDate >= monthStart && d.DeliveryDate <= endOfDay);
            var doanhSoTtc = dCars.Count(c => c.TTCStatus == "1" && c.CreatedDate >= monthStart && c.CreatedDate <= endOfDay);
            var tvbh = salesmen.Count(s => string.Equals(s.DealerCode, dc, StringComparison.OrdinalIgnoreCase));
            var tonKho = dCars.Count(c => c.FlagActive == "1" && c.CarCancelType == CarCarConst.CancelType.NONE && c.DeliveryStatus == CarCarConst.Stage.Approved && !soldRetailCarIds.Contains(c.CarId));
            var tonKhoNamTruoc = dCars.Count(c => c.FlagActive == "1" && c.CarCancelType == CarCarConst.CancelType.NONE && c.CreatedDate <= prevDateEnd && c.DeliveryStatus == CarCarConst.Stage.Approved && !soldRetailBeforePrevYearIds.Contains(c.CarId));
            var boTon = dCars.Count(c => c.FlagActive == "1" && c.CarCancelType == CarCarConst.CancelType.NONE && c.DeliveryStatus != CarCarConst.Stage.Approved && c.DeliveryStatus != CarCarConst.Stage.Finished);
            var nhapKhoHtc = dCars.Count(c => c.FlagActive == "1" && c.CreatedDate >= monthStart && c.CreatedDate <= endOfDay);
            var chuaGiaoHd = contracts.Where(ct => string.Equals(ct.DealerCode, dc, StringComparison.OrdinalIgnoreCase) && ct.DlrCtrStatus != DlrContractConst.Status.Cancel)
                .SelectMany(ct => ct.Details).Sum(dtl => Math.Max(0, dtl.Qty - dtl.QtyCancel - dtl.QtyDelivery));
            var dsNamTruoc = dDlvs.Count(d => d.DeliveryOutDate >= prevYearStart && d.DeliveryOutDate <= prevYearEnd);
            var dsThangTruoc = dDlvs.Count(d => d.DeliveryOutDate >= prevMonthStart && d.DeliveryOutDate < monthStart);
            var ton6Thang = dCars.Count(c => c.FlagActive == "1" && c.CreatedDate <= tDate.AddMonths(-6) && !soldRetailCarIds.Contains(c.CarId));
            var phatSinh = contracts.Where(ct => string.Equals(ct.DealerCode, dc, StringComparison.OrdinalIgnoreCase) && ct.CreatedDate >= monthStart && ct.CreatedDate <= endOfDay)
                .SelectMany(ct => ct.Details).Sum(dtl => dtl.Qty);

            rows.Add(new Rpt_Sale_BaoCaoTongHopGetDto
            {
                DealerCode = dc,
                AreaPrefix = areaPrefix,
                ZoneCode = zoneCode,
                ZoneName = zoneCode switch { "MB" => "Miền Bắc", "MT" => "Miền Trung", "MN" => "Miền Nam", _ => zoneCode },
                Sale_DoanhSoBanHang = doanhSoBanHang,
                Sale_BanLe = banLe,
                Sale_BanXeTaxi = banTaxi,
                Sale_BanNgang = banNgang,
                Sale_DoanhSoTTC = doanhSoTtc,
                Sale_XeBanTaiTinh = xeBanTaiTinh,
                Sale_TVBH = tvbh,
                Sale_TonKho = tonKho,
                Sale_XeChuaGiaoTrongHD = chuaGiaoHd,
                Sale_BOTon = boTon,
                Sale_NhapKhoHTC = nhapKhoHtc,
                Sale_MuaNgang = muaNgang,
                Sale_TonKhoNamTruoc = tonKhoNamTruoc,
                Sale_DoanhSoBanHangNamTruoc = dsNamTruoc,
                Sale_DoanhSoBanHangThangTruoc = dsThangTruoc,
                Sale_TonKho6Thang = ton6Thang,
                Sale_PhatSinhTrongKy = phatSinh
            });
        }

        var ordered = rows
            .OrderBy(r => r.ZoneCode switch { "MB" => 0, "MT" => 1, "MN" => 2, _ => 3 })
            .ThenBy(r => r.DealerCode)
            .ToList();
        for (int i = 0; i < ordered.Count; i++) ordered[i].Index = i + 1;
        return ordered;
    }

    public async Task<PagedResult<Rpt_Sale_BaoCaoTongHopGetDto>> SearchAsync(RptSaleBaoCaoTongHopGetSearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSaleBaoCaoTongHopGetSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("Index", r => r.Index), ("DealerCode", r => r.DealerCode), ("ZoneCode", r => r.ZoneCode),
            ("Sale_DoanhSoBanHang", r => r.Sale_DoanhSoBanHang), ("Sale_BanLe", r => r.Sale_BanLe),
            ("Sale_BanNgang", r => r.Sale_BanNgang), ("Sale_TonKho", r => r.Sale_TonKho),
            ("Sale_BOTon", r => r.Sale_BOTon), ("Sale_XeChuaGiaoTrongHD", r => r.Sale_XeChuaGiaoTrongHD),
            ("Sale_NhapKhoHTC", r => r.Sale_NhapKhoHTC), ("Sale_TVBH", r => r.Sale_TVBH),
            ("Sale_PhatSinhTrongKy", r => r.Sale_PhatSinhTrongKy));
}

// ═══════════════════════════════════════════════════════════════════════════
// 54. RptSalesBalanceOrder — Cân đối Bán hàng - Đặt hàng - Sản xuất - Tồn kho
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSalesBalanceOrderService
{
    Task<PagedResult<Rpt_SalesBalanceOrderDto>> SearchAsync(RptSalesBalanceOrderSearchFilter filter);
    Task<PagedResult<Rpt_SalesBalanceOrderDtlDto>> SearchDetailAsync(RptSalesBalanceOrderSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSalesBalanceOrderSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptSalesBalanceOrderSearchFilter filter);
}

public class RptSalesBalanceOrderService(AppDbContext db) : IRptSalesBalanceOrderService
{
    private async Task<(List<Rpt_SalesBalanceOrderDto> Masters, List<Rpt_SalesBalanceOrderDtlDto> Details)> ComputeAsync(RptSalesBalanceOrderSearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.DateFrom, f.DateTo, TurboBWave4Errors.Rpt_SalesBalanceOrder_Get, "ngày tạo báo cáo SBO");

        var flagMonth = string.IsNullOrWhiteSpace(f.ReportType) ? "" : f.ReportType.Trim().ToUpperInvariant() switch
        {
            "THANG" or "1" => "1",
            "TUAN" or "0" => "0",
            _ => throw new CarDomainException(TurboBWave4Errors.Rpt_SalesBalanceOrder_Get, $"Loại báo cáo '{f.ReportType}' không hợp lệ (Thang/Tuan).", 400)
        };

        var refDate = (f.DateTo ?? DateTime.Today).Date;
        var monthStart = new DateTime(refDate.Year, refDate.Month, 1);
        var endDay = refDate.AddDays(1).AddTicks(-1);
        var sboNo = string.IsNullOrWhiteSpace(f.SBONo) ? $"SBO-{refDate:yyyyMM}" : f.SBONo.Trim();
        var actualFlagMonth = string.IsNullOrEmpty(flagMonth) ? "1" : flagMonth;

        var vins = await db.CarVins.AsNoTracking().ToListAsync();
        var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1" && c.CarCancelType == CarCarConst.CancelType.NONE).ToListAsync();
        var dlvDtls = await db.CarDeliveryOrderDetails.AsNoTracking().Where(d => d.ConfirmStatus == "A" || d.ConfirmStatus == "F").ToListAsync();
        var dealDtls = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal).Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null).ToListAsync();
        var piDtls = await db.OrdPerformanceInvoiceDetails.AsNoTracking().ToListAsync();
        var bplDtls = await db.BplBusinessPlanDetails.AsNoTracking().ToListAsync();
        var ords = await db.OrdSalesOrderRootDetails.AsNoTracking().Include(o => o.SalesOrderRoot).ToListAsync();
        var contractsSbo = await db.DlrContracts.AsNoTracking().Include(c => c.Details).Where(c => c.DlrCtrStatus != DlrContractConst.Status.Cancel).ToListAsync();

        var shippedVins = dlvDtls.Where(d => !string.IsNullOrWhiteSpace(d.DeliveryVIN)).Select(d => d.DeliveryVIN!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var soldCarIds = dealDtls.Where(d => d.DeliveryStatus == "A" || d.DeliveryStatus == "F").Select(d => d.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var specs = cars.Select(c => (c.ModelCode, c.SpecCode, Desc: c.SpecDescription ?? c.SpecCode))
            .Concat(vins.Select(v => (ModelCode: v.ModelCode ?? "", SpecCode: v.ActualSpec ?? v.SpecCode ?? "", Desc: v.InvoiceSpecName ?? v.SpecCode ?? "")))
            .Where(x => !string.IsNullOrWhiteSpace(x.SpecCode))
            .GroupBy(x => x.SpecCode, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

        if (!string.IsNullOrWhiteSpace(f.ModelCode))
            specs = specs.Where(s => string.Equals(s.ModelCode, f.ModelCode.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        var curMonthStr = refDate.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var nextMonthStr = refDate.AddMonths(1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var prevMonthStart = monthStart.AddMonths(-1);
        var prevMonthEnd = monthStart.AddTicks(-1);
        var daysInMonth = DateTime.DaysInMonth(refDate.Year, refDate.Month);

        var details = new List<Rpt_SalesBalanceOrderDtlDto>();
        var salesMonthAgoMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var sp in specs)
        {
            var htcStock = vins.Count(v => string.Equals(v.ActualSpec ?? v.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && !shippedVins.Contains(v.VIN));
            var dlStock = cars.Count(c => string.Equals(c.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && c.DeliveryStatus == CarCarConst.Stage.Approved && !soldCarIds.Contains(c.CarId));
            var boBal = cars.Count(c => string.Equals(c.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && c.DeliveryStatus != CarCarConst.Stage.Approved && c.DeliveryStatus != CarCarConst.Stage.Finished);
            var soldInMonth = dealDtls.Count(d => string.Equals(d.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && d.DeliveryDate >= monthStart && d.DeliveryDate <= endDay);
            var soldPrevMonth = dealDtls.Count(d => string.Equals(d.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && d.DeliveryDate >= prevMonthStart && d.DeliveryDate <= prevMonthEnd);
            var sold12M = dealDtls.Count(d => string.Equals(d.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && d.DeliveryDate >= refDate.AddMonths(-12) && d.DeliveryDate <= endDay);
            var planNow = piDtls.Where(p => string.Equals(p.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && p.ProductionMonth == curMonthStr).Sum(p => p.Quantity);
            var planNext = piDtls.Where(p => string.Equals(p.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && p.ProductionMonth == nextMonthStr).Sum(p => p.Quantity);
            var ordAppr = ords.Where(o => string.Equals(o.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && (o.SalesOrderRoot?.SORStatus == OrdSalesOrderRootConst.Status.Approved || o.SalesOrderRoot?.SORStatus == OrdSalesOrderRootConst.Status.Finished)).Sum(o => o.Approved2Quantity);
            var rtlTarget = bplDtls.Where(b => string.Equals(b.ModelCode, sp.ModelCode, StringComparison.OrdinalIgnoreCase)).Sum(b => b.Rtl_QtyM);
            var wsTarget = bplDtls.Where(b => string.Equals(b.ModelCode, sp.ModelCode, StringComparison.OrdinalIgnoreCase)).Sum(b => b.Ord_QtyM);

            var spContracts = contractsSbo.SelectMany(ct => ct.Details.Where(dtl => string.Equals(dtl.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase)).Select(dtl => (ct.CreatedDate, dtl))).ToList();
            var phatSinhTrongKy = spContracts.Where(x => x.CreatedDate >= monthStart && x.CreatedDate <= endDay).Sum(x => x.dtl.Qty);
            var phatSinhCungKy = spContracts.Where(x => x.CreatedDate >= prevMonthStart && x.CreatedDate <= prevMonthEnd).Sum(x => x.dtl.Qty);
            var tonCuoiChuaGiao = spContracts.Sum(x => Math.Max(0, x.dtl.Qty - x.dtl.QtyCancel - x.dtl.QtyDelivery));

            var contractGrowth = phatSinhCungKy == 0 ? 0m : Math.Round((decimal)phatSinhTrongKy / phatSinhCungKy - 1m, 4);
            var salesGrowth = soldPrevMonth == 0 ? 0m : Math.Round((decimal)soldInMonth / soldPrevMonth - 1m, 4);
            var progressContract = actualFlagMonth == "1"
                ? (decimal)phatSinhTrongKy
                : (refDate.Day <= 1 ? 0m : Math.Round((decimal)phatSinhTrongKy / (refDate.Day - 1) * daysInMonth, 2));
            var progressSales = actualFlagMonth == "1"
                ? (decimal)soldInMonth
                : (refDate.Day <= 1 ? 0m : Math.Round((decimal)soldInMonth / (refDate.Day - 1) * daysInMonth, 2));

            var salesMonthAgo = actualFlagMonth == "1" ? soldInMonth : soldPrevMonth;
            salesMonthAgoMap[sp.SpecCode] = salesMonthAgo;

            var avg12 = sold12M / 12m;
            var balHtcHtmv = htcStock;
            var balAll = htcStock + dlStock;
            var totalPg = balAll + planNow;

            details.Add(new Rpt_SalesBalanceOrderDtlDto
            {
                SBONo = sboNo,
                ModelCode = sp.ModelCode,
                SpecCode = sp.SpecCode,
                SpecDescription = sp.Desc,
                QtyBlance_HTC = htcStock,
                QtyBlance_HTMV = 0,
                QtyBalance_DL = dlStock,
                TonCuoiChuaGiao = tonCuoiChuaGiao,
                PHATSINHTRONGKY = phatSinhTrongKy,
                PHATSINHCUNGKY = phatSinhCungKy,
                Qty_BOBalance = boBal,
                Total_SpecOrder = ordAppr,
                QTYPLAN_Now = planNow,
                QTYPLAN_Next = planNext,
                QtyLXX_HTC = dlvDtls.Count(d => string.Equals(d.SpecCode, sp.SpecCode, StringComparison.OrdinalIgnoreCase) && d.DeliveryOutDate >= monthStart && d.DeliveryOutDate <= endDay),
                Total_QtyMN = soldInMonth,
                Total_QtyMAG = soldPrevMonth,
                QtySold = soldInMonth,
                Sum_Sales12M = sold12M,
                Avg_Sales12M = Math.Round(avg12, 2),
                QtySalesTarget = rtlTarget,
                QtyTargetWholesale = wsTarget,
                QtyBalanceHTC_HTMV = balHtcHtmv,
                QtyBalanceHTC_HTMV_DL = balAll,
                TotalBalance_Avg_Sales12M = avg12 != 0m ? Math.Round(balAll / avg12, 2) : balAll,
                TotalPG = totalPg,
                TotalPG_Avg_Sales12M = avg12 != 0m ? Math.Round(totalPg / avg12, 2) : totalPg,
                Contract_Growth = contractGrowth,
                Sales_Growth = salesGrowth,
                ProGress_Contract = progressContract,
                ProGress_Sales = progressSales,
                Sold_BalanceContract = tonCuoiChuaGiao + soldInMonth,
                Total_BalanceDL = dlStock + rtlTarget + wsTarget,
                Total_BalanceHTC = balHtcHtmv + planNow - wsTarget,
                Total_BalanceALL = dlStock + rtlTarget + balHtcHtmv + planNow,
                BalanceAfterExceptedOrder = balHtcHtmv + planNow - boBal,
                BalanceExcepted = balHtcHtmv + planNow - boBal - ordAppr,
                BalanceHTCNext = balHtcHtmv + planNow - boBal - ordAppr + planNext,
                Total_SX = balHtcHtmv + planNow
            });
        }

        var sumBalAll = details.Sum(d => (decimal)d.QtyBalanceHTC_HTMV_DL);
        var sumSales12 = details.Sum(d => (decimal)d.Sum_Sales12M);
        var sumSalesMonthAgo = details.Sum(d => (decimal)salesMonthAgoMap.GetValueOrDefault(d.SpecCode));
        var sumPg = details.Sum(d => (decimal)d.TotalPG);
        foreach (var d in details)
        {
            var salesMonthAgo = (decimal)salesMonthAgoMap.GetValueOrDefault(d.SpecCode);
            d.BalanceRate = sumBalAll != 0m ? Math.Round(d.QtyBalanceHTC_HTMV_DL / sumBalAll, 4) : 0m;
            d.SalesRate_11M = sumSales12 != 0m ? Math.Round(d.Sum_Sales12M / sumSales12, 4) : 0m;
            d.SalesRate_1M = sumSalesMonthAgo != 0m ? Math.Round(salesMonthAgo / sumSalesMonthAgo, 4) : 0m;
            d.PlanRate = sumPg != 0m ? Math.Round(d.TotalPG / sumPg, 4) : 0m;
            d.SalesRate = (sumSales12 != 0m && sumSalesMonthAgo != 0m)
                ? Math.Round(d.SalesRate_11M * 0.4m + d.SalesRate_1M * 0.6m, 4)
                : 0m;
        }

        var master = new Rpt_SalesBalanceOrderDto
        {
            Index = 1,
            SBONo = sboNo,
            PeriodDate = refDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            FlagIsMonth = actualFlagMonth,
            CreatedDate = refDate,
            CreatedBy = "SYSTEM",
            QtyBalanceHTC = details.Sum(d => d.QtyBlance_HTC),
            QtyBalanceHTMV = details.Sum(d => d.QtyBlance_HTMV),
            QtyBalanceDL = details.Sum(d => d.QtyBalance_DL),
            QtyBalanceHTC_HTMV_DL = details.Sum(d => d.QtyBalanceHTC_HTMV_DL),
            QtyOrderApprove = details.Sum(d => d.Total_SpecOrder),
            QtySoldInPeriod = details.Sum(d => d.Total_QtyMN)
        };

        var masters = new List<Rpt_SalesBalanceOrderDto> { master };
        if (f.DateFrom.HasValue && master.CreatedDate.Date < f.DateFrom.Value.Date) masters.Clear();
        if (f.DateTo.HasValue && master.CreatedDate.Date > f.DateTo.Value.Date) masters.Clear();

        return (masters, details);
    }

    public async Task<PagedResult<Rpt_SalesBalanceOrderDto>> SearchAsync(RptSalesBalanceOrderSearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Masters, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_SalesBalanceOrderDtlDto>> SearchDetailAsync(RptSalesBalanceOrderSearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSalesBalanceOrderSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Masters,
            ("Index", r => r.Index), ("SBONo", r => r.SBONo), ("PeriodDate", r => r.PeriodDate),
            ("FlagIsMonth", r => r.FlagIsMonth), ("QtyBalanceHTC", r => r.QtyBalanceHTC),
            ("QtyBalanceDL", r => r.QtyBalanceDL), ("QtyBalanceHTC_HTMV_DL", r => r.QtyBalanceHTC_HTMV_DL),
            ("QtyOrderApprove", r => r.QtyOrderApprove), ("QtySoldInPeriod", r => r.QtySoldInPeriod));

    public async Task<byte[]> ExportDetailCsvAsync(RptSalesBalanceOrderSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Details,
            ("SBONo", r => r.SBONo), ("ModelCode", r => r.ModelCode), ("SpecCode", r => r.SpecCode),
            ("SpecDescription", r => r.SpecDescription), ("QtyBlance_HTC", r => r.QtyBlance_HTC),
            ("QtyBalance_DL", r => r.QtyBalance_DL), ("Qty_BOBalance", r => r.Qty_BOBalance),
            ("QTYPLAN_Now", r => r.QTYPLAN_Now), ("Total_QtyMN", r => r.Total_QtyMN),
            ("BalanceRate", r => r.BalanceRate), ("PlanRate", r => r.PlanRate));
}

// ═══════════════════════════════════════════════════════════════════════════
// 55. RptSalesCtmCare01 — Thống kê xe được kiểm chứng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSalesCtmCare01Service
{
    Task<PagedResult<RptSales_CtmCare_01Dto>> SearchAsync(RptSalesCtmCare01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSalesCtmCare01SearchFilter filter);
}

public class RptSalesCtmCare01Service(AppDbContext db) : IRptSalesCtmCare01Service
{
    private async Task<List<RptSales_CtmCare_01Dto>> QueryAsync(RptSalesCtmCare01SearchFilter f)
    {
        if (f.DeliveryDateFrom.HasValue && f.DeliveryDateTo.HasValue && f.DeliveryDateFrom.Value.Date > f.DeliveryDateTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.RptSales_CtmCare_01_InvalidDeliveryDateTo, "Ngày giao xe Từ lớn hơn Đến.", 400);
        if (f.CreateDealDateFrom.HasValue && f.CreateDealDateTo.HasValue && f.CreateDealDateFrom.Value.Date > f.CreateDealDateTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.RptSales_CtmCare_01_InvalidCreateDealDateTo, "Ngày tạo Deal Từ lớn hơn Đến.", 400);
        if (f.CtmCareUpdDateFrom.HasValue && f.CtmCareUpdDateTo.HasValue && f.CtmCareUpdDateFrom.Value.Date > f.CtmCareUpdDateTo.Value.Date)
            throw new CarDomainException(TurboBWave4Errors.RptSales_CtmCare_01_InvalidCtmCareUpdDateTo, "Ngày cập nhật kiểm chứng Từ lớn hơn Đến.", 400);

        var q = db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => d.DeliveryDate != null
                        && d.Deal != null
                        && d.Deal.DealerCodeBuyer == null
                        && d.Deal.FlagInitDeal == CarVinConst.Flag.Inactive
                        && d.Deal.CtmCareFlag == CarVinConst.Flag.Active);

        if (f.DeliveryDateFrom.HasValue)
        {
            var df = f.DeliveryDateFrom.Value.Date;
            q = q.Where(d => d.DeliveryDate >= df);
        }
        if (f.DeliveryDateTo.HasValue)
        {
            var dt = f.DeliveryDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.DeliveryDate <= dt);
        }
        if (f.CreateDealDateFrom.HasValue)
        {
            var df = f.CreateDealDateFrom.Value.Date;
            q = q.Where(d => d.Deal!.CreatedDate >= df);
        }
        if (f.CreateDealDateTo.HasValue)
        {
            var dt = f.CreateDealDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.Deal!.CreatedDate <= dt);
        }
        if (f.CtmCareUpdDateFrom.HasValue)
        {
            var df = f.CtmCareUpdDateFrom.Value.Date;
            q = q.Where(d => d.Deal!.CtmCareUpdDate >= df);
        }
        if (f.CtmCareUpdDateTo.HasValue)
        {
            var dt = f.CtmCareUpdDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(d => d.Deal!.CtmCareUpdDate <= dt);
        }

        var dtls = await q.OrderByDescending(d => d.DeliveryDate).AsNoTracking().ToListAsync();
        if (dtls.Count == 0) return [];

        var carIds = dtls.Select(d => d.CarId).Distinct().ToList();
        var carMap = await db.CarCars.AsNoTracking().Where(c => carIds.Contains(c.CarId))
            .GroupBy(c => c.CarId).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var vins = dtls.Select(d => d.VIN).Concat(carMap.Values.Select(c => c.VIN)).Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v!).Distinct().ToList();
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>(StringComparer.OrdinalIgnoreCase)
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN))
                .GroupBy(v => v.VIN).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var custCodes = dtls
            .Select(d => d.Deal!.CustomerCodeBuyer ?? d.Deal.CustomerCodeDriver)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c!)
            .Distinct()
            .ToList();
        var custMap = custCodes.Count == 0
            ? new Dictionary<string, DlsDealerCustomer>(StringComparer.OrdinalIgnoreCase)
            : await db.DlsDealerCustomers.AsNoTracking().Where(c => custCodes.Contains(c.CustomerCode))
                .GroupBy(c => c.CustomerCode).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var staffByDealer = (await db.BplBusinessPlans.AsNoTracking()
            .Where(b => !string.IsNullOrWhiteSpace(b.HTCStaffInCharge))
            .OrderByDescending(b => b.LogLUDateTime)
            .ToListAsync())
            .GroupBy(b => b.DealerCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().HTCStaffInCharge!, StringComparer.OrdinalIgnoreCase);

        var areaMap = await TurboBWave4ReportHelper.BuildDealerAreaMapAsync(db);
        var zoneFilter = string.IsNullOrWhiteSpace(f.ZoneCode) ? null : f.ZoneCode.Trim();

        var rows = new List<RptSales_CtmCare_01Dto>();
        foreach (var d in dtls)
        {
            var deal = d.Deal!;
            carMap.TryGetValue(d.CarId, out var cc);
            var vinStr = cc?.VIN ?? d.VIN;
            CarVin? cv = null;
            if (!string.IsNullOrWhiteSpace(vinStr)) vinMap.TryGetValue(vinStr, out cv);
            DlsDealerCustomer? cust = null;
            var custKey = deal.CustomerCodeBuyer ?? deal.CustomerCodeDriver;
            if (!string.IsNullOrWhiteSpace(custKey)) custMap.TryGetValue(custKey, out cust);

            var zoneCode = areaMap.TryGetValue(deal.DealerCode, out var z) ? z : TurboBWave4ReportHelper.AreaFromDealerPrefix(deal.DealerCode);
            if (zoneFilter != null && !string.Equals(zoneCode, zoneFilter, StringComparison.OrdinalIgnoreCase)) continue;

            rows.Add(new RptSales_CtmCare_01Dto
            {
                DEALNO = d.DealNo,
                CARID = d.CarId,
                OS_HDDT_INVOICECODE = d.OS_HDDT_InvoiceCode,
                OS_HDDT_INVOICELINK = d.OS_HDDT_InvoiceLink,
                DEALNOPREVIOUS = d.DealNoPrevious,
                PLATENO = d.PlateNo,
                DELIVERYDATE = d.DeliveryDate,
                DELIVERYSTATUS = d.DeliveryStatus,
                CONFIRMDATE = d.ConfirmDate,
                CONFIRMBY = d.ConfirmBy,
                FLAGCURRENT = d.FlagCurrent,
                CUSINVOICENO = d.CusInvoiceNo,
                CUSINVOICEDATE = d.CusInvoiceDate,
                WARRANTYEXPIRESDATE = d.WarrantyExpiresDate,
                CUSCONFIRMEDWARRANTYDATE = d.CusConfirmedWarrantyDate,
                SBHONLINECARID = d.SBHOnlineCarId,
                PRICE = d.Price,
                WARRANTYKM = d.WarrantyKM,
                TT_CARID = 1m,
                DLSD_DEALERCODE = deal.DealerCode,
                DLSD_SALESTYPE = deal.SalesType,
                DLSD_DEALDATE = deal.DealDate,
                DLSD_CREATEDDATE = deal.CreatedDate,
                DLSD_FLAGINITDEAL = deal.FlagInitDeal,
                DLSD_CTMCAREFLAG = deal.CtmCareFlag,
                DLSD_CTMCAREUPDDATE = deal.CtmCareUpdDate,
                CC_DEALERCODE = cc?.DealerCode ?? deal.DealerCode,
                CV_VIN = vinStr,
                CV_SPECCODE = cv?.SpecCode ?? d.SpecCode,
                CV_MODELCODE = cv?.ModelCode ?? d.ModelCode,
                CV_COLORCODE = cv?.ColorCode ?? d.ColorCode,
                CV_ENGINENO = cv?.EngineNo,
                CV_KEYNO = cv?.KeyNo,
                ACTUALSPEC = cv?.ActualSpec ?? d.ActualSpec,
                SERIALNO = cv?.SerialNo,
                DLSDC_DRIVER_PROVINCECODE = cust?.ProvinceCode,
                AREANAMECUS = deal.AreaNameCus,
                AREANAMEDEALER = deal.AreaNameDealer,
                HTCSTAFFINCHARGE = staffByDealer.GetValueOrDefault(deal.DealerCode),
                CC_UNITPRICEACTUAL = cc?.UnitPriceActual ?? d.UnitPrice,
                SPECDESCRIPTION = d.SpecDescription ?? cc?.SpecDescription,
                AC_SPECDESCRIPTION = cv?.InvoiceSpecName ?? d.SpecDescription,
                PROVINCENAME = cust?.ProvinceName ?? deal.BuyerProvince ?? deal.DriverProvince,
                ZONECODE = zoneCode,
                ZONENAME = zoneCode switch { "MB" => "Miền Bắc", "MT" => "Miền Trung", "MN" => "Miền Nam", _ => zoneCode },
                CTRCARID = d.CtrCarId
            });
        }
        return rows;
    }

    public async Task<PagedResult<RptSales_CtmCare_01Dto>> SearchAsync(RptSalesCtmCare01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList(await QueryAsync(filter), filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSalesCtmCare01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv(await QueryAsync(filter),
            ("DEALNO", r => r.DEALNO), ("CARID", r => r.CARID), ("CV_VIN", r => r.CV_VIN),
            ("DLSD_DEALERCODE", r => r.DLSD_DEALERCODE), ("CV_MODELCODE", r => r.CV_MODELCODE),
            ("SPECDESCRIPTION", r => r.SPECDESCRIPTION), ("DELIVERYDATE", r => r.DELIVERYDATE),
            ("DLSD_CTMCAREUPDDATE", r => r.DLSD_CTMCAREUPDDATE), ("ZONECODE", r => r.ZONECODE),
            ("TT_CARID", r => r.TT_CARID), ("CC_UNITPRICEACTUAL", r => r.CC_UNITPRICEACTUAL));
}

// ═══════════════════════════════════════════════════════════════════════════
// 56. RptSalesDelivery01 — Báo cáo bán hàng - giao xe
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSalesDelivery01Service
{
    Task<PagedResult<RptSales_Delivery_01Dto>> SearchAsync(RptSalesDelivery01SearchFilter filter);
    Task<PagedResult<RptSales_Delivery_01DetailDto>> SearchDetailAsync(RptSalesDelivery01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSalesDelivery01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptSalesDelivery01SearchFilter filter);
}

public class RptSalesDelivery01Service(AppDbContext db) : IRptSalesDelivery01Service
{
    private async Task<(string TypeRpt, List<RptSales_Delivery_01Dto> Summary, List<RptSales_Delivery_01DetailDto> Details)> ComputeAsync(RptSalesDelivery01SearchFilter f)
    {
        var typeRpt = string.IsNullOrWhiteSpace(f.TypeRpt) ? "Model" : f.TypeRpt.Trim();
        if (!string.Equals(typeRpt, "Model", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(typeRpt, "Dealer", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(TurboBWave4Errors.RptSales_Delivery_01_InvalidGroupByList, $"TypeRpt '{f.TypeRpt}' không hợp lệ (chỉ nhận 'Model' hoặc 'Dealer').", 400);

        var tDate = (f.TDate ?? DateTime.Today).Date;
        var tEnd = tDate.AddDays(1).AddTicks(-1);
        var monthNStart = new DateTime(tDate.Year, tDate.Month, 1);
        var monthN = monthNStart.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var monthN1 = monthNStart.AddMonths(-1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var monthN2 = monthNStart.AddMonths(-2).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var yearStart = new DateTime(tDate.Year, 1, 1);

        var areaMap = await TurboBWave4ReportHelper.BuildDealerAreaMapAsync(db);
        var carQ = db.CarCars.AsNoTracking()
            .Where(c => c.CreatedDate <= tEnd && (c.CarCancelDate == null || c.CarCancelDate > tEnd));

        if (string.Equals(typeRpt, "Model", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(f.Dealer))
        {
            var dc = f.Dealer.Trim();
            carQ = carQ.Where(c => c.DealerCode == dc);
        }

        var cars = await carQ.AsNoTracking().ToListAsync();
        if (string.Equals(typeRpt, "Model", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(f.Area))
        {
            var ar = f.Area.Trim();
            cars = cars.Where(c => string.Equals(areaMap.TryGetValue(c.DealerCode, out var a) ? a : TurboBWave4ReportHelper.AreaFromDealerPrefix(c.DealerCode), ar, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var carIds = cars.Select(c => c.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var cdods = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => carIds.Contains(d.CarId) && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
            .ToListAsync();

        var soldRetailIds = (await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => carIds.Contains(d.CarId) && (d.DeliveryStatus == "A" || d.DeliveryStatus == "F")
                        && d.Deal != null && d.Deal.DealerCodeBuyer == null && d.DeliveryDate <= tEnd)
            .Select(d => d.CarId).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var soMonths = await db.OrdSalesOrderRoots.AsNoTracking()
            .Where(o => o.OrderMonth != null)
            .GroupBy(o => o.SORCode)
            .ToDictionaryAsync(g => g.Key, g => g.First().OrderMonth!, StringComparer.OrdinalIgnoreCase);

        var details = new List<RptSales_Delivery_01DetailDto>();
        foreach (var c in cars)
        {
            var cDlv = cdods.Where(d => string.Equals(d.CarId, c.CarId, StringComparison.OrdinalIgnoreCase)).ToList();
            var dlvOut = cDlv.OrderByDescending(x => x.DeliveryOutDate).FirstOrDefault()?.DeliveryOutDate;
            var dlvEnd = cDlv.OrderByDescending(x => x.DeliveryEndDate).FirstOrDefault()?.DeliveryEndDate;

            int inMonth = cDlv.Any(d => d.DeliveryOutDate >= monthNStart && d.DeliveryOutDate <= tEnd) ? 1 : 0;
            int inYear = cDlv.Any(d => d.DeliveryOutDate >= yearStart && d.DeliveryOutDate <= tEnd) ? 1 : 0;
            int dlrStock = cDlv.Any(d => d.ConfirmStatus == "F" && d.DeliveryEndDate.HasValue && d.DeliveryEndDate.Value <= tEnd) && !soldRetailIds.Contains(c.CarId) ? 1 : 0;

            bool hasActiveOut = cDlv.Any(d => d.DeliveryOutDate.HasValue && d.DeliveryOutDate.Value <= tEnd);
            int boMapVin = !hasActiveOut && !string.IsNullOrWhiteSpace(c.VIN) ? 1 : 0;
            var ordMonth = !string.IsNullOrWhiteSpace(c.SOCode) && soMonths.TryGetValue(c.SOCode, out var om) ? om : (c.OrderMonth ?? "");
            int boFreeN2 = !hasActiveOut && string.IsNullOrWhiteSpace(c.VIN) && ordMonth == monthN2 ? 1 : 0;
            int boFreeN1 = !hasActiveOut && string.IsNullOrWhiteSpace(c.VIN) && ordMonth == monthN1 ? 1 : 0;
            int boFreeN = !hasActiveOut && string.IsNullOrWhiteSpace(c.VIN) && ordMonth == monthN ? 1 : 0;

            if (inYear + dlrStock + boMapVin + boFreeN2 + boFreeN1 + boFreeN == 0) continue;

            details.Add(new RptSales_Delivery_01DetailDto
            {
                CARID = c.CarId,
                CCDEALERCODE = c.DealerCode,
                CCSOCODE = c.SOCode,
                CCSPECCODE = c.SpecCode,
                CCMODELCODE = c.ModelCode,
                CCCOLORCODE = c.ColorCode,
                VIN = c.VIN,
                CCCREATEDDATE = c.CreatedDate,
                OSOORDERMONTH = ordMonth,
                CDODDELIVERYOUTDATE = dlvOut,
                CDODDELIVERYENDDATE = dlvEnd,
                Z_CAR_DLV_INMONTH = inMonth,
                Z_CAR_DLV_INYEAR = inYear,
                Z_CAR_DEALERINSTOCK = dlrStock,
                Z_CAR_BO_MAPVIN = boMapVin,
                Z_CAR_BO_FREEN2 = boFreeN2,
                Z_CAR_BO_FREEN1 = boFreeN1,
                Z_CAR_BO_FREEN = boFreeN
            });
        }

        List<RptSales_Delivery_01Dto> summary;
        if (string.Equals(typeRpt, "Model", StringComparison.OrdinalIgnoreCase))
        {
            var specDescMap = cars.Where(c => !string.IsNullOrWhiteSpace(c.SpecDescription))
                .GroupBy(c => c.SpecCode).ToDictionary(g => g.Key, g => g.First().SpecDescription!, StringComparer.OrdinalIgnoreCase);
            summary = details.GroupBy(d => (Spec: d.CCSPECCODE ?? "", Model: d.CCMODELCODE ?? ""))
                .Select(g => BuildSummaryRow(g, specDescMap.TryGetValue(g.Key.Spec, out var sd) ? sd : g.Key.Spec, null, null, null, g.Key.Spec, g.Key.Model))
                .OrderBy(x => x.CCMODELCODE).ThenBy(x => x.CCSPECCODE)
                .ToList();
        }
        else
        {
            summary = details.GroupBy(d =>
                {
                    var dc = d.CCDEALERCODE ?? "";
                    var area = areaMap.TryGetValue(dc, out var a) ? a : TurboBWave4ReportHelper.AreaFromDealerPrefix(dc);
                    return (Dealer: dc, Area: area);
                })
                .Select(g => BuildSummaryRow(g, null, g.Key.Dealer, g.Key.Dealer, g.Key.Area, null, null))
                .OrderBy(x => x.MPVAreaCode).ThenBy(x => x.CCDEALERCODE)
                .ToList();
        }

        return (typeRpt, summary, details);
    }

    private static RptSales_Delivery_01Dto BuildSummaryRow(
        IEnumerable<RptSales_Delivery_01DetailDto> g,
        string? specDesc, string? dealerCode, string? dealerName, string? area, string? specCode, string? modelCode)
    {
        var list = g.ToList();
        var dlvMonth = list.Sum(x => x.Z_CAR_DLV_INMONTH);
        var dlvYear = list.Sum(x => x.Z_CAR_DLV_INYEAR);
        var dlrStock = list.Sum(x => x.Z_CAR_DEALERINSTOCK);
        var mapVin = list.Sum(x => x.Z_CAR_BO_MAPVIN);
        var n2 = list.Sum(x => x.Z_CAR_BO_FREEN2);
        var n1 = list.Sum(x => x.Z_CAR_BO_FREEN1);
        var n0 = list.Sum(x => x.Z_CAR_BO_FREEN);
        var bo = mapVin + n2 + n1 + n0;
        return new RptSales_Delivery_01Dto
        {
            CCDEALERCODE = dealerCode,
            CCDEALERNAME = dealerName,
            MPVAreaCode = area,
            CCSPECCODE = specCode,
            CCMODELCODE = modelCode,
            SPECDESCRIPTION = specDesc,
            Z_CAR_DLV_INMONTH = dlvMonth,
            Z_CAR_DLV_INYEAR = dlvYear,
            Z_CAR_DEALERINSTOCK = dlrStock,
            Z_CAR_BO_MAPVIN = mapVin,
            Z_CAR_BO_FREEN2 = n2,
            Z_CAR_BO_FREEN1 = n1,
            Z_CAR_BO_FREEN = n0,
            Z_CAR_BO = bo,
            Z_CAR_DLSINSTOCKANDBO = dlrStock + bo,
            FIELD_DP_DELIVERED_AND_MAPPED = dlvMonth + mapVin,
            FIELD_DP_YTD_AND_BO = dlvYear + bo
        };
    }

    public async Task<PagedResult<RptSales_Delivery_01Dto>> SearchAsync(RptSalesDelivery01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptSales_Delivery_01DetailDto>> SearchDetailAsync(RptSalesDelivery01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSalesDelivery01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("CCDEALERCODE", r => r.CCDEALERCODE), ("MPVAreaCode", r => r.MPVAreaCode),
            ("CCMODELCODE", r => r.CCMODELCODE), ("CCSPECCODE", r => r.CCSPECCODE),
            ("Z_CAR_DLV_INMONTH", r => r.Z_CAR_DLV_INMONTH), ("Z_CAR_DLV_INYEAR", r => r.Z_CAR_DLV_INYEAR),
            ("Z_CAR_DEALERINSTOCK", r => r.Z_CAR_DEALERINSTOCK), ("Z_CAR_BO_MAPVIN", r => r.Z_CAR_BO_MAPVIN),
            ("Z_CAR_BO", r => r.Z_CAR_BO), ("Z_CAR_DLSINSTOCKANDBO", r => r.Z_CAR_DLSINSTOCKANDBO),
            ("FIELD_DP_DELIVERED_AND_MAPPED", r => r.FIELD_DP_DELIVERED_AND_MAPPED), ("FIELD_DP_YTD_AND_BO", r => r.FIELD_DP_YTD_AND_BO));

    public async Task<byte[]> ExportDetailCsvAsync(RptSalesDelivery01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Details,
            ("CARID", r => r.CARID), ("CCDEALERCODE", r => r.CCDEALERCODE), ("VIN", r => r.VIN),
            ("CCMODELCODE", r => r.CCMODELCODE), ("CCSPECCODE", r => r.CCSPECCODE),
            ("Z_CAR_DLV_INMONTH", r => r.Z_CAR_DLV_INMONTH), ("Z_CAR_DLV_INYEAR", r => r.Z_CAR_DLV_INYEAR),
            ("Z_CAR_DEALERINSTOCK", r => r.Z_CAR_DEALERINSTOCK), ("Z_CAR_BO_MAPVIN", r => r.Z_CAR_BO_MAPVIN));
}

// ═══════════════════════════════════════════════════════════════════════════
// 57. RptSalesExpectedTarget — Báo cáo chỉ tiêu kinh doanh kỳ vọng
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSalesExpectedTargetService
{
    Task<PagedResult<Rpt_SalesExpectedTargetDto>> SearchAsync(RptSalesExpectedTargetSearchFilter filter);
    Task<PagedResult<Rpt_SalesExpectedTargetDtlDto>> SearchDetailAsync(RptSalesExpectedTargetSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSalesExpectedTargetSearchFilter filter);
}

public class RptSalesExpectedTargetService(AppDbContext db) : IRptSalesExpectedTargetService
{
    private async Task<(List<Rpt_SalesExpectedTargetDto> Masters, List<Rpt_SalesExpectedTargetDtlDto> Details)> ComputeAsync(RptSalesExpectedTargetSearchFilter f)
    {
        TurboBWave4ReportHelper.ValidateDateRange(f.createDateFrom, f.createDateTo, TurboBWave4Errors.Rpt_SalesExpectedTarget_Get, "ngày tạo chỉ tiêu kỳ vọng");

        var q = db.BplBusinessPlans.AsNoTracking().Include(b => b.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.rptSaleExpTgNo))
        {
            var pat = TurboBWave4ReportHelper.LikePat(f.rptSaleExpTgNo);
            q = q.Where(b => EF.Functions.Like(b.BusinessPlanCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.yearRpt))
        {
            var yr = f.yearRpt.Trim();
            q = q.Where(b => b.YearPlan == yr);
        }
        if (f.createDateFrom.HasValue)
        {
            var df = f.createDateFrom.Value.Date;
            q = q.Where(b => b.CreatedDTime >= df);
        }
        if (f.createDateTo.HasValue)
        {
            var dt = f.createDateTo.Value.Date.AddDays(1).AddTicks(-1);
            q = q.Where(b => b.CreatedDTime <= dt);
        }

        var plans = await q.OrderBy(b => b.BusinessPlanCode).AsNoTracking().ToListAsync();
        var deals = await db.DlsDealDetails.AsNoTracking().Include(d => d.Deal)
            .Where(d => d.Deal != null && d.Deal.DealerCodeBuyer == null && (d.DeliveryStatus == "A" || d.DeliveryStatus == "F"))
            .ToListAsync();

        var masters = new List<Rpt_SalesExpectedTargetDto>();
        var details = new List<Rpt_SalesExpectedTargetDtlDto>();
        int stt = 0;

        foreach (var p in plans)
        {
            stt++;
            var totalSale = p.Details.Sum(d =>
                d.Rtl_QtyM1 + d.Rtl_QtyM2 + d.Rtl_QtyM3 + d.Rtl_QtyM4 + d.Rtl_QtyM5 + d.Rtl_QtyM6
                + d.Rtl_QtyM7 + d.Rtl_QtyM8 + d.Rtl_QtyM9 + d.Rtl_QtyM10 + d.Rtl_QtyM11 + d.Rtl_QtyM12);
            if (totalSale == 0m) totalSale = p.Details.Sum(d => d.Rtl_TotalQtyDeal);

            masters.Add(new Rpt_SalesExpectedTargetDto
            {
                STT = stt,
                CreateDTime = p.CreatedDTime,
                RptSaleExpTgNo = p.BusinessPlanCode,
                YearRpt = p.YearPlan,
                TotalSaleAmount = totalSale,
                CreateBy = p.CreatedBy,
                DealerCode = p.DealerCode,
                BusinessPlanStatus = p.BusinessPlanStatus
            });

            int.TryParse(p.YearPlan, out var yrInt);
            var prevYr = yrInt > 0 ? yrInt - 1 : DateTime.Today.Year - 1;
            foreach (var d in p.Details)
            {
                var ctdk = d.Rtl_QtyM1 + d.Rtl_QtyM2 + d.Rtl_QtyM3 + d.Rtl_QtyM4 + d.Rtl_QtyM5 + d.Rtl_QtyM6
                         + d.Rtl_QtyM7 + d.Rtl_QtyM8 + d.Rtl_QtyM9 + d.Rtl_QtyM10 + d.Rtl_QtyM11 + d.Rtl_QtyM12;
                var prevActual = deals.Count(x => string.Equals(x.Deal!.DealerCode, p.DealerCode, StringComparison.OrdinalIgnoreCase)
                                                  && string.Equals(x.ModelCode, d.ModelCode, StringComparison.OrdinalIgnoreCase)
                                                  && (x.DeliveryDate ?? x.Deal.DealDate).Year == prevYr);
                details.Add(new Rpt_SalesExpectedTargetDtlDto
                {
                    RptSaleExpTgNo = p.BusinessPlanCode,
                    AreaRootCode = p.AreaNameDealer ?? TurboBWave4ReportHelper.AreaFromDealerPrefix(p.DealerCode),
                    DealerCode = p.DealerCode,
                    ModelCode = d.ModelCode,
                    CTDLDangKy_YN = ctdk,
                    TongSLXeDLBanRa_YM1 = prevActual,
                    DeXuatCTKV = Math.Max(ctdk, prevActual)
                });
            }
        }
        return (masters, details);
    }

    public async Task<PagedResult<Rpt_SalesExpectedTargetDto>> SearchAsync(RptSalesExpectedTargetSearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Masters, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<Rpt_SalesExpectedTargetDtlDto>> SearchDetailAsync(RptSalesExpectedTargetSearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSalesExpectedTargetSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Masters,
            ("STT", r => r.STT), ("CreateDTime", r => r.CreateDTime),
            ("RptSaleExpTgNo", r => r.RptSaleExpTgNo), ("YearRpt", r => r.YearRpt),
            ("TotalSaleAmount", r => r.TotalSaleAmount), ("CreateBy", r => r.CreateBy),
            ("DealerCode", r => r.DealerCode), ("BusinessPlanStatus", r => r.BusinessPlanStatus));
}

// ═══════════════════════════════════════════════════════════════════════════
// 58. RptSalesPeriod01 — Tình hình kinh doanh theo đại lý và model
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSalesPeriod01Service
{
    Task<PagedResult<RptSales_Period_01Dto>> SearchAsync(RptSalesPeriod01SearchFilter filter);
    Task<PagedResult<RptSales_Period_01DetailDto>> SearchDetailAsync(RptSalesPeriod01SearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSalesPeriod01SearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptSalesPeriod01SearchFilter filter);
}

public class RptSalesPeriod01Service(AppDbContext db) : IRptSalesPeriod01Service
{
    private async Task<(List<RptSales_Period_01Dto> Summary, List<RptSales_Period_01DetailDto> Details)> ComputeAsync(RptSalesPeriod01SearchFilter f)
    {
        var rptType = string.IsNullOrWhiteSpace(f.ReportType) ? "Dealer" : f.ReportType.Trim();
        if (!string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(rptType, "Model", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(TurboBWave4Errors.RptSales_Period_01_GroupByModeCode, $"ReportType '{f.ReportType}' không hợp lệ ('Dealer' hoặc 'Model').", 400);

        var periodType = string.IsNullOrWhiteSpace(f.Type) ? "Month" : f.Type.Trim();
        int year = f.Year ?? DateTime.Today.Year;
        if (year < 1900 || year > 2100)
            throw new CarDomainException(TurboBWave4Errors.RptSales_Period_01_Get, $"Năm '{year}' không hợp lệ.", 400);

        DateTime dtFrom, dtTo;
        if (string.Equals(periodType, "Year", StringComparison.OrdinalIgnoreCase))
        {
            dtFrom = new DateTime(year, 1, 1);
            dtTo = new DateTime(year, 12, 31, 23, 59, 59);
        }
        else if (string.Equals(periodType, "Quarter", StringComparison.OrdinalIgnoreCase))
        {
            int qtr = f.Quarter ?? ((DateTime.Today.Month - 1) / 3 + 1);
            if (qtr < 1 || qtr > 4)
                throw new CarDomainException(TurboBWave4Errors.RptSales_Period_01_Get, $"Quý '{qtr}' không hợp lệ (1..4).", 400);
            int mFrom = (qtr - 1) * 3 + 1;
            int mTo = qtr * 3;
            dtFrom = new DateTime(year, mFrom, 1);
            dtTo = new DateTime(year, mTo, DateTime.DaysInMonth(year, mTo), 23, 59, 59);
        }
        else if (string.Equals(periodType, "Month", StringComparison.OrdinalIgnoreCase))
        {
            int mo = f.Month ?? DateTime.Today.Month;
            if (mo < 1 || mo > 12)
                throw new CarDomainException(TurboBWave4Errors.RptSales_Period_01_Get, $"Tháng '{mo}' không hợp lệ (1..12).", 400);
            dtFrom = new DateTime(year, mo, 1);
            dtTo = new DateTime(year, mo, DateTime.DaysInMonth(year, mo), 23, 59, 59);
        }
        else
        {
            throw new CarDomainException(TurboBWave4Errors.RptSales_Period_01_Get, $"Loại kỳ '{f.Type}' không hợp lệ ('Year', 'Quarter', 'Month').", 400);
        }

        var dealerFilter = string.Equals(rptType, "Model", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(f.Dealer)
            ? f.Dealer.Trim()
            : null;

        var carQ = db.CarCars.AsNoTracking().AsQueryable();
        if (dealerFilter != null) carQ = carQ.Where(c => c.DealerCode == dealerFilter);
        var cars = await carQ.ToListAsync();

        var carIds = cars.Select(c => c.CarId).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var cdods = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => carIds.Contains(d.CarId) && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
            .ToListAsync();
        var deals = await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .Where(d => carIds.Contains(d.CarId) && (d.DeliveryStatus == "A" || d.DeliveryStatus == "F")
                        && d.Deal != null && d.Deal.DealerCodeBuyer == null)
            .ToListAsync();

        var details = new List<RptSales_Period_01DetailDto>();
        foreach (var c in cars)
        {
            bool activeFrom = c.CreatedDate <= dtFrom && (!c.CarCancelDate.HasValue || c.CarCancelDate.Value > dtFrom);
            bool activeTo = c.CreatedDate <= dtTo && (!c.CarCancelDate.HasValue || c.CarCancelDate.Value > dtTo);

            var cDlv = cdods.Where(d => string.Equals(d.CarId, c.CarId, StringComparison.OrdinalIgnoreCase)).ToList();
            var cDeal = deals.Where(d => string.Equals(d.CarId, c.CarId, StringComparison.OrdinalIgnoreCase)).OrderByDescending(d => d.DeliveryDate).FirstOrDefault();

            bool soldFrom = cDeal?.DeliveryDate != null && cDeal.DeliveryDate.Value <= dtFrom;
            bool soldTo = cDeal?.DeliveryDate != null && cDeal.DeliveryDate.Value <= dtTo;

            int inStockFrom = activeFrom && !soldFrom && cDlv.Any(d => d.ConfirmStatus == "F" && d.DeliveryEndDate.HasValue && d.DeliveryEndDate.Value <= dtFrom) ? 1 : 0;
            int boFrom = activeFrom && !cDlv.Any(d => d.DeliveryOutDate.HasValue && d.DeliveryOutDate.Value <= dtFrom) ? 1 : 0;
            int cancelIn = c.FlagActive == "0" && c.CarCancelDate.HasValue && c.CarCancelDate.Value >= dtFrom && c.CarCancelDate.Value <= dtTo ? 1 : 0;
            int receivedIn = activeTo && cDlv.Any(d => d.ConfirmStatus == "F" && d.DeliveryEndDate.HasValue && d.DeliveryEndDate.Value >= dtFrom && d.DeliveryEndDate.Value <= dtTo) ? 1 : 0;
            int soldIn = activeTo && cDeal?.DeliveryDate != null && cDeal.DeliveryDate.Value >= dtFrom && cDeal.DeliveryDate.Value <= dtTo ? 1 : 0;
            int inStockTo = activeTo && !soldTo && cDlv.Any(d => d.ConfirmStatus == "F" && d.DeliveryEndDate.HasValue && d.DeliveryEndDate.Value <= dtTo) ? 1 : 0;
            int boTo = activeTo && !cDlv.Any(d => d.DeliveryOutDate.HasValue && d.DeliveryOutDate.Value <= dtTo) ? 1 : 0;

            if (inStockFrom + boFrom + cancelIn + receivedIn + soldIn + inStockTo + boTo == 0) continue;

            details.Add(new RptSales_Period_01DetailDto
            {
                CARID = c.CarId,
                CCDEALERCODE = c.DealerCode,
                CCSOCODE = c.SOCode,
                CCSPECCODE = c.SpecCode,
                CCMODELCODE = c.ModelCode,
                VIN = c.VIN,
                CCCREATEDDATE = c.CreatedDate,
                CDODDELIVERYENDDATE = cDlv.FirstOrDefault()?.DeliveryEndDate,
                DLSDDDELIVERYDATE = cDeal?.DeliveryDate,
                Z_CAR_DEALERINSTOCK_FROM = inStockFrom,
                Z_CAR_BO_FROM = boFrom,
                Z_CAR_CANCEL = cancelIn,
                Z_CAR_RECEIVED = receivedIn,
                Z_CAR_SOLD = soldIn,
                Z_CAR_DEALERINSTOCK_TO = inStockTo,
                Z_CAR_BO_TO = boTo
            });
        }

        var ordQ = db.OrdSalesOrderRootDetails.AsNoTracking()
            .Include(d => d.SalesOrderRoot)
            .Where(d => d.SalesOrderRoot != null
                        && d.SalesOrderRoot.CreateDTime >= dtFrom && d.SalesOrderRoot.CreateDTime <= dtTo
                        && (d.SalesOrderRoot.SORStatus == OrdSalesOrderRootConst.Status.Approved || d.SalesOrderRoot.SORStatus == OrdSalesOrderRootConst.Status.Finished));
        if (dealerFilter != null) ordQ = ordQ.Where(d => d.SalesOrderRoot!.DealerCode == dealerFilter);
        var ords = await ordQ.AsNoTracking().ToListAsync();

        List<RptSales_Period_01Dto> summary;
        if (string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase))
        {
            var dealerKeys = details.Select(d => d.CCDEALERCODE ?? "")
                .Concat(ords.Select(o => o.SalesOrderRoot!.DealerCode))
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(k => k);

            summary = dealerKeys.Select(dc =>
            {
                var dRows = details.Where(x => string.Equals(x.CCDEALERCODE, dc, StringComparison.OrdinalIgnoreCase)).ToList();
                var oRows = ords.Where(x => string.Equals(x.SalesOrderRoot!.DealerCode, dc, StringComparison.OrdinalIgnoreCase)).ToList();
                return new RptSales_Period_01Dto
                {
                    MDDEALERCODE = dc,
                    MDDEALERNAME = oRows.FirstOrDefault()?.SalesOrderRoot?.DealerName ?? dc,
                    Z_CAR_DEALERINSTOCK_FROM = dRows.Sum(x => x.Z_CAR_DEALERINSTOCK_FROM),
                    Z_CAR_BO_FROM = dRows.Sum(x => x.Z_CAR_BO_FROM),
                    Z_CAR_CANCEL = dRows.Sum(x => x.Z_CAR_CANCEL),
                    Z_CAR_RECEIVED = dRows.Sum(x => x.Z_CAR_RECEIVED),
                    Z_CAR_SOLD = dRows.Sum(x => x.Z_CAR_SOLD),
                    Z_CAR_DEALERINSTOCK_TO = dRows.Sum(x => x.Z_CAR_DEALERINSTOCK_TO),
                    Z_CAR_BO_TO = dRows.Sum(x => x.Z_CAR_BO_TO),
                    Z_CAR_ORDER_REQUEST = oRows.Sum(x => x.RequestedQuantity),
                    Z_CAR_ORDER_APPROVE = oRows.Sum(x => x.Approved2Quantity)
                };
            }).ToList();
        }
        else
        {
            var specKeys = details.Select(d => d.CCSPECCODE ?? "")
                .Concat(ords.Select(o => o.SpecCode))
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(k => k);
            var specDescMap = cars.Where(c => !string.IsNullOrWhiteSpace(c.SpecDescription))
                .GroupBy(c => c.SpecCode).ToDictionary(g => g.Key, g => g.First().SpecDescription!, StringComparer.OrdinalIgnoreCase);

            summary = specKeys.Select(sc =>
            {
                var dRows = details.Where(x => string.Equals(x.CCSPECCODE, sc, StringComparison.OrdinalIgnoreCase)).ToList();
                var oRows = ords.Where(x => string.Equals(x.SpecCode, sc, StringComparison.OrdinalIgnoreCase)).ToList();
                var mc = dRows.FirstOrDefault()?.CCMODELCODE ?? oRows.FirstOrDefault()?.ModelCode;
                return new RptSales_Period_01Dto
                {
                    CCSPECCODE = sc,
                    CCMODELCODE = mc,
                    SPECDESCRIPTION = specDescMap.TryGetValue(sc, out var sd) ? sd : (oRows.FirstOrDefault()?.SpecDescription ?? sc),
                    Z_CAR_DEALERINSTOCK_FROM = dRows.Sum(x => x.Z_CAR_DEALERINSTOCK_FROM),
                    Z_CAR_BO_FROM = dRows.Sum(x => x.Z_CAR_BO_FROM),
                    Z_CAR_CANCEL = dRows.Sum(x => x.Z_CAR_CANCEL),
                    Z_CAR_RECEIVED = dRows.Sum(x => x.Z_CAR_RECEIVED),
                    Z_CAR_SOLD = dRows.Sum(x => x.Z_CAR_SOLD),
                    Z_CAR_DEALERINSTOCK_TO = dRows.Sum(x => x.Z_CAR_DEALERINSTOCK_TO),
                    Z_CAR_BO_TO = dRows.Sum(x => x.Z_CAR_BO_TO),
                    Z_CAR_ORDER_REQUEST = oRows.Sum(x => x.RequestedQuantity),
                    Z_CAR_ORDER_APPROVE = oRows.Sum(x => x.Approved2Quantity)
                };
            }).ToList();
        }

        return (summary, details);
    }

    public async Task<PagedResult<RptSales_Period_01Dto>> SearchAsync(RptSalesPeriod01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptSales_Period_01DetailDto>> SearchDetailAsync(RptSalesPeriod01SearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSalesPeriod01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("MDDEALERCODE", r => r.MDDEALERCODE), ("CCMODELCODE", r => r.CCMODELCODE),
            ("CCSPECCODE", r => r.CCSPECCODE), ("Z_CAR_DEALERINSTOCK_FROM", r => r.Z_CAR_DEALERINSTOCK_FROM),
            ("Z_CAR_BO_FROM", r => r.Z_CAR_BO_FROM), ("Z_CAR_CANCEL", r => r.Z_CAR_CANCEL),
            ("Z_CAR_RECEIVED", r => r.Z_CAR_RECEIVED), ("Z_CAR_SOLD", r => r.Z_CAR_SOLD),
            ("Z_CAR_DEALERINSTOCK_TO", r => r.Z_CAR_DEALERINSTOCK_TO), ("Z_CAR_BO_TO", r => r.Z_CAR_BO_TO),
            ("Z_CAR_ORDER_REQUEST", r => r.Z_CAR_ORDER_REQUEST), ("Z_CAR_ORDER_APPROVE", r => r.Z_CAR_ORDER_APPROVE));

    public async Task<byte[]> ExportDetailCsvAsync(RptSalesPeriod01SearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Details,
            ("CARID", r => r.CARID), ("CCDEALERCODE", r => r.CCDEALERCODE), ("VIN", r => r.VIN),
            ("CCMODELCODE", r => r.CCMODELCODE), ("CCSPECCODE", r => r.CCSPECCODE),
            ("Z_CAR_DEALERINSTOCK_FROM", r => r.Z_CAR_DEALERINSTOCK_FROM), ("Z_CAR_RECEIVED", r => r.Z_CAR_RECEIVED),
            ("Z_CAR_SOLD", r => r.Z_CAR_SOLD), ("Z_CAR_DEALERINSTOCK_TO", r => r.Z_CAR_DEALERINSTOCK_TO));
}

// ═══════════════════════════════════════════════════════════════════════════
// 59. RptSalesReport — Sales Report (Xuất kho HTC theo ngày 1..31 + Rank)
// ═══════════════════════════════════════════════════════════════════════════

public interface IRptSalesReportService
{
    Task<PagedResult<RptStatistic_HTCStockOut02Dto>> SearchAsync(RptSalesReportSearchFilter filter);
    Task<PagedResult<RptStatistic_HTCStockOut02DetailDto>> SearchDetailAsync(RptSalesReportSearchFilter filter);
    Task<byte[]> ExportCsvAsync(RptSalesReportSearchFilter filter);
    Task<byte[]> ExportDetailCsvAsync(RptSalesReportSearchFilter filter);
}

public class RptSalesReportService(AppDbContext db) : IRptSalesReportService
{
    private async Task<(List<RptStatistic_HTCStockOut02Dto> Summary, List<RptStatistic_HTCStockOut02DetailDto> Details)> ComputeAsync(RptSalesReportSearchFilter f)
    {
        var rptType = string.IsNullOrWhiteSpace(f.ReportType) ? "Dealer" : f.ReportType.Trim();
        if (!string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(rptType, "Model", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(TurboBWave4Errors.RptStatistic_HTCStockOut02X_InvalidGroupByList, $"ReportType '{f.ReportType}' không hợp lệ ('Dealer' hoặc 'Model').", 400);

        var normMonth = TurboBWave4ReportHelper.NormalizeMonth(f.MonthReport, TurboBWave4Errors.RptStatistic_HTCStockOut02_Get);
        var mDate = string.IsNullOrEmpty(normMonth)
            ? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
            : DateTime.ParseExact(normMonth, "yyyy-MM", CultureInfo.InvariantCulture);
        var mEnd = mDate.AddMonths(1).AddTicks(-1);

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
                        && d.DeliveryOutDate >= mDate && d.DeliveryOutDate <= mEnd
                        && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F"))
            .ToListAsync();

        var carIds = dtls.Select(d => d.CarId).Distinct().ToList();
        var activeCars = carIds.Count == 0
            ? new Dictionary<string, CarCar>(StringComparer.OrdinalIgnoreCase)
            : await db.CarCars.AsNoTracking()
                .Where(c => carIds.Contains(c.CarId) && c.FlagActive == CarVinConst.Flag.Active)
                .GroupBy(c => c.CarId).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var vins = activeCars.Values.Where(c => !string.IsNullOrWhiteSpace(c.VIN)).Select(c => c.VIN!).Distinct().ToList();
        var vinMap = vins.Count == 0
            ? new Dictionary<string, CarVin>(StringComparer.OrdinalIgnoreCase)
            : await db.CarVins.AsNoTracking().Where(v => vins.Contains(v.VIN))
                .GroupBy(v => v.VIN).ToDictionaryAsync(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var details = new List<RptStatistic_HTCStockOut02DetailDto>();
        foreach (var d in dtls)
        {
            if (!activeCars.TryGetValue(d.CarId, out var cc)) continue;
            if (string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase) && dealerFilterSet != null && !dealerFilterSet.Contains(cc.DealerCode)) continue;
            if (string.Equals(rptType, "Model", StringComparison.OrdinalIgnoreCase) && modelFilterSet != null && !modelFilterSet.Contains(cc.ModelCode)) continue;

            CarVin? cv = null;
            if (!string.IsNullOrWhiteSpace(cc.VIN)) vinMap.TryGetValue(cc.VIN, out cv);
            var outDate = d.DeliveryOutDate!.Value;

            details.Add(new RptStatistic_HTCStockOut02DetailDto
            {
                CarId = cc.CarId,
                VIN = cc.VIN,
                DealerCode = cc.DealerCode,
                CCModelCode = cc.ModelCode,
                CCSpecCode = cc.SpecCode,
                CCColorCode = cc.ColorCode,
                EngineNo = cv?.EngineNo ?? d.CVEngineNo,
                DeliveryOrderNo = d.DeliveryOrderNo,
                DeliveryOutDate = outDate,
                DeliveryDay = outDate.Day,
                UnitPriceActual = cc.UnitPriceActual,
                GuaranteeNo = d.PMGBankGuaranteeNo,
                BankCode = d.BankCode
            });
        }

        var grouped = string.Equals(rptType, "Dealer", StringComparison.OrdinalIgnoreCase)
            ? details.GroupBy(x => x.DealerCode ?? "").Select(g => BuildDayRow(g.Key, null, g.ToList())).ToList()
            : details.GroupBy(x => x.CCModelCode ?? "").Select(g => BuildDayRow(null, g.Key, g.ToList())).ToList();

        // Sort descending by TOTAL & tính dense competition rank (LEVEL) 1:1 với processSalesDataTableReport
        grouped = grouped.OrderByDescending(x => x.TOTAL).ThenBy(x => x.DealerCode ?? x.CCModelCode).ToList();
        int count = 0, lastRank = 0, lastTotal = int.MaxValue;
        foreach (var row in grouped)
        {
            count++;
            if (row.TOTAL < lastTotal)
            {
                row.LEVEL = count;
                lastRank = count;
            }
            else
            {
                row.LEVEL = lastRank;
            }
            lastTotal = row.TOTAL;
        }

        return (grouped, details);
    }

    private static RptStatistic_HTCStockOut02Dto BuildDayRow(string? dealerCode, string? modelCode, List<RptStatistic_HTCStockOut02DetailDto> rows)
    {
        var dayCounts = new int[32];
        foreach (var r in rows)
        {
            if (r.DeliveryDay >= 1 && r.DeliveryDay <= 31) dayCounts[r.DeliveryDay]++;
        }
        return new RptStatistic_HTCStockOut02Dto
        {
            DealerCode = dealerCode,
            DealerName = dealerCode,
            CCModelCode = modelCode,
            TOTAL = rows.Count,
            Day01 = dayCounts[1], Day02 = dayCounts[2], Day03 = dayCounts[3], Day04 = dayCounts[4], Day05 = dayCounts[5],
            Day06 = dayCounts[6], Day07 = dayCounts[7], Day08 = dayCounts[8], Day09 = dayCounts[9], Day10 = dayCounts[10],
            Day11 = dayCounts[11], Day12 = dayCounts[12], Day13 = dayCounts[13], Day14 = dayCounts[14], Day15 = dayCounts[15],
            Day16 = dayCounts[16], Day17 = dayCounts[17], Day18 = dayCounts[18], Day19 = dayCounts[19], Day20 = dayCounts[20],
            Day21 = dayCounts[21], Day22 = dayCounts[22], Day23 = dayCounts[23], Day24 = dayCounts[24], Day25 = dayCounts[25],
            Day26 = dayCounts[26], Day27 = dayCounts[27], Day28 = dayCounts[28], Day29 = dayCounts[29], Day30 = dayCounts[30],
            Day31 = dayCounts[31]
        };
    }

    public async Task<PagedResult<RptStatistic_HTCStockOut02Dto>> SearchAsync(RptSalesReportSearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Summary, filter.PageIndex, filter.PageSize);

    public async Task<PagedResult<RptStatistic_HTCStockOut02DetailDto>> SearchDetailAsync(RptSalesReportSearchFilter filter)
        => TurboBWave4ReportHelper.PageList((await ComputeAsync(filter)).Details, filter.PageIndex, filter.PageSize);

    public async Task<byte[]> ExportCsvAsync(RptSalesReportSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Summary,
            ("LEVEL", r => r.LEVEL), ("DealerCode", r => r.DealerCode), ("CCModelCode", r => r.CCModelCode),
            ("TOTAL", r => r.TOTAL),
            ("Day01", r => r.Day01), ("Day05", r => r.Day05), ("Day10", r => r.Day10),
            ("Day15", r => r.Day15), ("Day20", r => r.Day20), ("Day25", r => r.Day25), ("Day31", r => r.Day31));

    public async Task<byte[]> ExportDetailCsvAsync(RptSalesReportSearchFilter filter)
        => TurboBWave4ReportHelper.BuildCsv((await ComputeAsync(filter)).Details,
            ("CarId", r => r.CarId), ("VIN", r => r.VIN), ("DealerCode", r => r.DealerCode),
            ("CCModelCode", r => r.CCModelCode), ("CCSpecCode", r => r.CCSpecCode),
            ("DeliveryOrderNo", r => r.DeliveryOrderNo), ("DeliveryOutDate", r => r.DeliveryOutDate),
            ("DeliveryDay", r => r.DeliveryDay), ("UnitPriceActual", r => r.UnitPriceActual));
}
