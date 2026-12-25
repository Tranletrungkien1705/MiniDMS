using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

/// <summary>
/// Công thức chiết khấu/phạt thanh toán bảo lãnh và nghĩa vụ thanh toán theo chính sách bán hàng.
/// Nguồn 2010.HTC: RptSQLQuery.mySql_RptPayment_01_TCKT, f_DiscountRate_Get_01, f_WorkingDate_Get_01, BizHTC.Common RatioDebtPolicy_V20.
/// </summary>
public sealed class RptPayment01TcktCalculator(
    IEnumerable<MstDiscount> discounts, IEnumerable<string> workingDates, IEnumerable<MstSalesPolicy> policies)
{
    private const decimal DaysOfYear = 360m;
    /// <summary>Nhập liệu không được muộn quá 2 ngày làm việc (HTC_DiscountPolicy_MaxDeclare_WorkingDays).</summary>
    private const int MaxDeclareWorkingDays = 2;
    /// <summary>Trước ngày này không xét nhập liệu muộn.</summary>
    private static readonly DateTime LateEntryRuleStart = new(2012, 10, 1);

    private readonly List<MstDiscount> _discounts = discounts.ToList();
    private readonly List<string> _workingDates = workingDates.Distinct().Order(StringComparer.Ordinal).ToList();
    private readonly List<MstSalesPolicy> _policies = policies.ToList();

    public static async Task<RptPayment01TcktCalculator> LoadAsync(AppDbContext db) => new(
        await db.MstDiscounts.AsNoTracking().ToListAsync(),
        // StatusValue '0' là ngày thường, '1' là ngày nghỉ (f_WorkingDate_Get_01).
        await db.MstCalendars.AsNoTracking().Where(x => x.CalendarType == "WORKINGDAY" && x.StatusValue == "0").Select(x => x.Date).ToListAsync(),
        await db.MstSalesPolicys.AsNoTracking().ToListAsync());

    private static string Key(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Cấu hình Mst_Discount hiệu lực tại ngày; để trống ngày kết thúc là còn hiệu lực (như MstDiscountService.GetActiveAsync).</summary>
    public MstDiscount? DiscountOn(DateTime date)
    {
        var d = Key(date);
        return _discounts
            .Where(x => string.CompareOrdinal(x.EffectiveDate, d) <= 0
                && (string.IsNullOrEmpty(x.EffectiveDateEnd) || string.CompareOrdinal(x.EffectiveDateEnd, d) >= 0))
            .MaxBy(x => x.EffectiveDate, StringComparer.Ordinal);
    }

    /// <summary>Ngày làm việc gần nhất từ ngày nhập trở đi, lùi 2 ngày làm việc; null nếu lịch không phủ tới.</summary>
    private string? EarliestTimelyPaymentDate(DateTime createdDate)
    {
        var i = _workingDates.BinarySearch(Key(createdDate), StringComparer.Ordinal);
        if (i < 0) i = ~i;
        return i < _workingDates.Count && i >= MaxDeclareWorkingDays ? _workingDates[i - MaxDeclareWorkingDays] : null;
    }

    /// <summary>
    /// Tiền chiết khấu (dương) hoặc phạt (âm) của một lần thanh toán bảo lãnh = Amount * số ngày * tỉ lệ / 36000.
    /// Value null kèm Warning khi thiếu dữ liệu nền để tính.
    /// </summary>
    public (decimal? Value, string? Warning) DiscountValue(
        decimal amount, string? flagDtlDiscount, DateTime? paymentEndDate, DateTime? guaranteeDateEnd, DateTime createdDate)
    {
        if (flagDtlDiscount != "1") return (0m, null);
        if (paymentEndDate == null) return (null, "Thanh toán chưa có ngày nổi tiền");
        if (guaranteeDateEnd == null) return (null, "Chi tiết bảo lãnh chưa có ngày kết thúc");

        var paid = paymentEndDate.Value.Date;
        var discount = DiscountOn(paid);
        if (discount == null) return (null, $"Chưa cấu hình tỉ lệ chiết khấu/phạt cho ngày {paid:dd/MM/yyyy}");

        var days = (guaranteeDateEnd.Value.Date - paid).Days;
        decimal percent;
        if (days < 0)
            percent = discount.PenaltyPercent;
        else if (paid < LateEntryRuleStart)
            percent = discount.DiscountPercent;
        else
        {
            var timelyFrom = EarliestTimelyPaymentDate(createdDate);
            if (timelyFrom == null) return (null, $"Lịch làm việc chưa phủ ngày nhập thanh toán {createdDate:dd/MM/yyyy}");
            percent = string.CompareOrdinal(timelyFrom, Key(paid)) <= 0 ? discount.DiscountPercent : 0m;
        }
        return (amount * days * percent / (100m * DaysOfYear), null);
    }

    /// <summary>Tỉ lệ phải thu theo chính sách (0..1); null khi đơn hàng không có chính sách bán hàng hợp lệ.</summary>
    public decimal? DebtPolicyRatio(string? soType, string? spCode, string? assemblyStatus, bool delivered)
    {
        var policy = _policies.Find(p => string.Equals(p.SPCode, spCode, StringComparison.OrdinalIgnoreCase));
        string? percent;
        switch (soType?.ToUpperInvariant(), assemblyStatus?.ToUpperInvariant())
        {
            case ("U", _): percent = policy?.SOU_P01; break;
            case ("P", "CBU"): percent = delivered ? policy?.SOP_P01 : policy?.SOP_P11; break;
            case ("P", "CKD"): percent = delivered ? policy?.SOP_P02 : policy?.SOP_P12; break;
            default: return 1m;
        }
        return decimal.TryParse(percent, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v / 100m : null;
    }

    /// <summary>Ngày đầu tiên tổng thanh toán lũy kế đạt lượng phải thu theo chính sách.</summary>
    public static DateTime? DebtPolicyPaymentEndDate(IEnumerable<(DateTime? PaymentEndDate, decimal Amount)> payments, decimal? debtValue)
    {
        var accum = 0m;
        foreach (var g in payments.Where(p => p.PaymentEndDate != null).GroupBy(p => p.PaymentEndDate!.Value.Date).OrderBy(g => g.Key))
        {
            accum += g.Sum(p => p.Amount);
            if (accum >= debtValue) return g.Key;
        }
        return null;
    }

    /// <summary>Điền các cột chiết khấu/phạt và nghĩa vụ thanh toán của một xe.</summary>
    public void Apply(RptPayment_01Dto row, OrdSalesOrderRoot? so, string? assemblyStatus, bool delivered,
        PmtGuaranteeDetail? activeGuarantee, IEnumerable<PmtGuaranteeDetail> carGuarantees, List<PmtPaymentDetail> carPayments, DateTime today)
    {
        row.DEBTPOLICY_RATIO = DebtPolicyRatio(so?.SOType, so?.SPCode, assemblyStatus, delivered);
        row.DEBTPOLICY_VALUE = row.UNITPRICEACTUAL * row.DEBTPOLICY_RATIO;
        row.DEBTPOLICY_PAYMENTENDDATE = DebtPolicyPaymentEndDate(carPayments.Select(p => (p.Payment?.PaymentEndDate, p.Amount)), row.DEBTPOLICY_VALUE);

        var lines = carPayments.Where(p => !string.IsNullOrEmpty(p.GuaranteeNo)).Select(p =>
        {
            // Lấy chi tiết của chính bảo lãnh được thanh toán, có thể khác bảo lãnh đang hiệu lực.
            var grt = carGuarantees.FirstOrDefault(g => string.Equals(g.GuaranteeNo, p.GuaranteeNo, StringComparison.OrdinalIgnoreCase));
            var paid = p.Payment?.PaymentEndDate;
            var (value, warning) = grt == null
                ? (null, $"Không tìm thấy chi tiết bảo lãnh {p.GuaranteeNo}")
                : DiscountValue(p.Amount, grt.FlagDtlDiscount, paid, grt.DateEnd, p.Payment?.CreatedDate ?? DateTime.MinValue);
            var discount = paid != null ? DiscountOn(paid.Value) : null;
            return new
            {
                Days = grt?.DateEnd != null && paid != null ? (grt.DateEnd.Value.Date - paid.Value.Date).Days : 0,
                DiscountPercent = discount?.DiscountPercent ?? 0m,
                PenaltyPercent = discount?.PenaltyPercent ?? 0m,
                Value = value ?? 0m,
                Warning = warning
            };
        }).ToList();

        if (lines.ElementAtOrDefault(0) is { } pm1)
            (row.PM1_DISCOUNTDAYS, row.PM1_DISCOUNTPERCENT, row.PM1_PENALTYPERCENT, row.PM1_DISCOUNTVALUE) = (pm1.Days, pm1.DiscountPercent, pm1.PenaltyPercent, pm1.Value);
        if (lines.ElementAtOrDefault(1) is { } pm2)
            (row.PM2_DISCOUNTDAYS, row.PM2_DISCOUNTPERCENT, row.PM2_PENALTYPERCENT, row.PM2_DISCOUNTVALUE) = (pm2.Days, pm2.DiscountPercent, pm2.PenaltyPercent, pm2.Value);
        if (lines.ElementAtOrDefault(2) is { } pm3)
            (row.PM3_DISCOUNTDAYS, row.PM3_DISCOUNTPERCENT, row.PM3_PENALTYPERCENT, row.PM3_DISCOUNTVALUE) = (pm3.Days, pm3.DiscountPercent, pm3.PenaltyPercent, pm3.Value);

        row.GUARANTEEDISCOUNT = lines.Sum(l => l.Value);
        // Mẫu TCKT lấy thẳng T; nguồn đã bỏ bước so T với D.
        row.DISCOUNTVALUE = row.PM1_DISCOUNTVALUE + row.PM2_DISCOUNTVALUE + row.PM3_DISCOUNTVALUE;
        row.DISCOUNTVALUE_D = activeGuarantee?.GuaranteeValue * activeGuarantee?.Guarantee?.Term * DiscountOn(today)?.DiscountPercent / 100m / DaysOfYear;
        var warnings = lines.Where(l => l.Warning != null).Select(l => l.Warning).Distinct().ToList();
        row.DISCOUNTWARNING = warnings.Count > 0 ? string.Join("; ", warnings) : null;
    }

    public static byte[] Export(List<RptPayment_01Dto> rows)
        => TurboBWave3ReportHelper.BuildCsv(rows,
            ("CARID", r => r.CARID), ("VIN", r => r.VIN), ("DEALERCODE", r => r.DEALERCODE), ("MD_DEALERNAME", r => r.MD_DEALERNAME),
            ("SOCODE", r => r.SOCODE), ("MYMODELCODE", r => r.MYMODELCODE), ("SPECCODE", r => r.SPECCODE),
            ("UNITPRICEACTUAL", r => r.UNITPRICEACTUAL), ("PMG_BANKGUARANTEENO", r => r.PMG_BANKGUARANTEENO),
            ("PMGD_GUARANTEEVALUE", r => r.PMGD_GUARANTEEVALUE), ("GUARANTEECOMPLETEDAMOUNT", r => r.GUARANTEECOMPLETEDAMOUNT),
            ("TOTALCOMPLETEDAMOUNT", r => r.TOTALCOMPLETEDAMOUNT), ("TOTALCOMPLETEDDATE", r => r.TOTALCOMPLETEDDATE),
            ("CPTCSTATUS", r => r.CPTCSTATUS), ("OSO_FLAGPMTDELAYDONE", r => r.OSO_FLAGPMTDELAYDONE),
            ("DEBTPOLICY_PAYMENTENDDATE", r => r.DEBTPOLICY_PAYMENTENDDATE),
            ("PM1_DISCOUNTDAYS", r => r.PM1_DISCOUNTDAYS), ("PM1_DISCOUNTPERCENT", r => r.PM1_DISCOUNTPERCENT),
            ("PM1_PENALTYPERCENT", r => r.PM1_PENALTYPERCENT), ("PM1_DISCOUNTVALUE", r => r.PM1_DISCOUNTVALUE),
            ("PM2_DISCOUNTDAYS", r => r.PM2_DISCOUNTDAYS), ("PM2_DISCOUNTPERCENT", r => r.PM2_DISCOUNTPERCENT),
            ("PM2_PENALTYPERCENT", r => r.PM2_PENALTYPERCENT), ("PM2_DISCOUNTVALUE", r => r.PM2_DISCOUNTVALUE),
            ("PM3_DISCOUNTDAYS", r => r.PM3_DISCOUNTDAYS), ("PM3_DISCOUNTPERCENT", r => r.PM3_DISCOUNTPERCENT),
            ("PM3_PENALTYPERCENT", r => r.PM3_PENALTYPERCENT), ("PM3_DISCOUNTVALUE", r => r.PM3_DISCOUNTVALUE),
            ("DISCOUNTVALUE", r => r.DISCOUNTVALUE), ("DISCOUNTWARNING", r => r.DISCOUNTWARNING));
}
