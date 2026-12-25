using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

/// <summary>
/// Chiết khấu/phạt của báo cáo data TTC-CK (FrmDataTTCCK), nguồn 2010.HTC RptPayment_01_New20210601_Mst (BizHTC.zTemp.cs:24433).
/// Khác mẫu TCKT: chặn trần số ngày theo kỳ hạn bảo lãnh, bỏ chiết khấu/phạt với đơn KCK, không xét cờ chi tiết và nhập liệu muộn.
/// </summary>
public static class RptPayment01MstDiscount
{
    private const decimal PercentDaysOfYear = 36000m;   // 100 * HTCConst.DayOfYear (360)
    private const string NoDiscountPolicy = "KCK";

    /// <summary>Dương là chiết khấu, âm là phạt.</summary>
    public static decimal Value(decimal amount, int days, int term, decimal discountPercent, decimal penaltyPercent, string? spCode)
    {
        if (string.Equals(spCode?.Trim(), NoDiscountPolicy, StringComparison.OrdinalIgnoreCase)) return 0m;
        return days < 0 ? days * penaltyPercent * amount / PercentDaysOfYear
                        : Math.Min(days, term) * discountPercent * amount / PercentDaysOfYear;
    }

    /// <summary>Điền cột chiết khấu/phạt PM1-3, tổng chiết khấu và nợ chính sách của một xe.</summary>
    public static void Apply(RptPayment_01Dto row, RptPayment01TcktCalculator config, OrdSalesOrderRoot? so, string? assemblyStatus,
        bool delivered, IEnumerable<PmtGuaranteeDetail> carGuarantees, List<PmtPaymentDetail> carPayments)
    {
        row.DEBTPOLICY_RATIO = config.DebtPolicyRatio(so?.SOType, so?.SPCode, assemblyStatus, delivered);
        row.DEBTPOLICY_VALUE = row.UNITPRICEACTUAL * row.DEBTPOLICY_RATIO;
        row.DEBTPOLICY_PAYMENTENDDATE = RptPayment01TcktCalculator.DebtPolicyPaymentEndDate(
            carPayments.Select(p => (p.Payment?.PaymentEndDate, p.Amount)), row.DEBTPOLICY_VALUE);

        var warnings = new List<string>();
        var lines = carPayments.Where(p => !string.IsNullOrEmpty(p.GuaranteeNo)).Select(p =>
        {
            // Lấy chi tiết của chính bảo lãnh được thanh toán, có thể khác bảo lãnh đang hiệu lực.
            var grt = carGuarantees.FirstOrDefault(g => string.Equals(g.GuaranteeNo, p.GuaranteeNo, StringComparison.OrdinalIgnoreCase));
            var paid = p.Payment?.PaymentEndDate?.Date;
            var discount = paid is { } d ? config.DiscountOn(d) : null;
            if (paid is null) warnings.Add("Thanh toán chưa có ngày nổi tiền");
            else if (discount is null) warnings.Add($"Chưa cấu hình tỉ lệ chiết khấu/phạt cho ngày {paid:dd/MM/yyyy}");
            if (grt is null) warnings.Add($"Không tìm thấy chi tiết bảo lãnh {p.GuaranteeNo}");
            else if (grt.DateEnd is null) warnings.Add("Chi tiết bảo lãnh chưa có ngày kết thúc");

            var days = (grt?.DateEnd?.Date - paid)?.Days;
            return (Days: days ?? 0, DiscountPercent: discount?.DiscountPercent ?? 0m, PenaltyPercent: discount?.PenaltyPercent ?? 0m,
                Value: days is { } n && discount is not null
                    ? Value(p.Amount, n, grt!.Guarantee?.Term ?? 0, discount.DiscountPercent, discount.PenaltyPercent, so?.SPCode)
                    : 0m);
        }).ToList();

        (row.PM1_DISCOUNTDAYS, row.PM1_DISCOUNTPERCENT, row.PM1_PENALTYPERCENT, row.PM1_DISCOUNTVALUE) = lines.ElementAtOrDefault(0);
        (row.PM2_DISCOUNTDAYS, row.PM2_DISCOUNTPERCENT, row.PM2_PENALTYPERCENT, row.PM2_DISCOUNTVALUE) = lines.ElementAtOrDefault(1);
        (row.PM3_DISCOUNTDAYS, row.PM3_DISCOUNTPERCENT, row.PM3_PENALTYPERCENT, row.PM3_DISCOUNTVALUE) = lines.ElementAtOrDefault(2);

        row.GUARANTEEDISCOUNT = lines.Sum(l => l.Value);
        // Cột "Số tiền chiết khấu" = T = PM1 + PM2 + PM3; nguồn đã bỏ bước so T với D.
        row.DISCOUNTVALUE = row.PM1_DISCOUNTVALUE + row.PM2_DISCOUNTVALUE + row.PM3_DISCOUNTVALUE;
        row.DISCOUNTWARNING = warnings.Count > 0 ? string.Join("; ", warnings.Distinct()) : null;
    }
}
