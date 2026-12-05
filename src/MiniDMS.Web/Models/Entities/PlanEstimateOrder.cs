using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Plan_EstimateOrder — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:19069-19077 (PLEOrdStatus).
/// </summary>
public static class PlanEstimateOrderConst
{
    public static class Status
    {
        public const string Pending = "P";      // Chờ duyệt
        public const string Approved1 = "A1";   // Đã duyệt cấp 1
        public const string Approved2 = "A2";   // Đã duyệt cấp 2
        public const string Cancel = "C";       // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Duyệt C1 (A1)",
            [Approved2] = "Duyệt C2 (A2)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể Plan_EstimateOrder — Kế hoạch đặt hàng dự kiến theo tháng của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:15818-15838 (TblPlan_EstimateOrder)
/// - Plan_EstimateOrder.cs &amp; PlanEstimateOrderController.cs &amp; Order.cs
/// </summary>
public class PlanEstimateOrder : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kế hoạch đặt hàng dự kiến — khóa duy nhất trong Org (PLEOrdNo).</summary>
    [Required, MaxLength(50)]
    public string PLEOrdNo { get; set; } = "";

    /// <summary>Mã đại lý lập kế hoạch (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tháng dự kiến đặt hàng dạng yyyy-MM (MonthEstimate).</summary>
    [Required, MaxLength(10)]
    public string MonthEstimate { get; set; } = "";

    /// <summary>Mã kế hoạch kinh doanh tham chiếu (BusinessPlanCode).</summary>
    [MaxLength(50)]
    public string? BusinessPlanCode { get; set; }

    /// <summary>Ngày tạo kế hoạch (CreatedDTime).</summary>
    public DateTime CreatedDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo kế hoạch (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt cấp 1 (Appr1DTime).</summary>
    public DateTime? Appr1DTime { get; set; }

    /// <summary>Người duyệt cấp 1 (Appr1By).</summary>
    [MaxLength(100)]
    public string? Appr1By { get; set; }

    /// <summary>Ngày duyệt cấp 2 (Appr2DTime).</summary>
    public DateTime? Appr2DTime { get; set; }

    /// <summary>Người duyệt cấp 2 (Appr2By).</summary>
    [MaxLength(100)]
    public string? Appr2By { get; set; }

    /// <summary>Ngày hủy kế hoạch (CancelDTime).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy kế hoạch (CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Trạng thái kế hoạch: P, A1, A2, C (PLEOrdStatus).</summary>
    [Required, MaxLength(10)]
    public string PLEOrdStatus { get; set; } = PlanEstimateOrderConst.Status.Pending;

    /// <summary>Ghi chú kế hoạch (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời gian cập nhật nghiệp vụ cuối (LUDateTime).</summary>
    public DateTime? LUDateTime { get; set; }

    /// <summary>Người cập nhật nghiệp vụ cuối (LUBy).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PlanEstimateOrderDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Plan_EstimateOrderDtl — Chi tiết dự báo đặt hàng &amp; bán lẻ theo Model + Spec.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:15839-15867 (TblPlan_EstimateOrderDtl).
/// </summary>
public class PlanEstimateOrderDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PlanEstimateOrderId { get; set; }

    [JsonIgnore]
    public PlanEstimateOrder? PlanEstimateOrder { get; set; }

    /// <summary>Số kế hoạch dự kiến (PLEOrdNo).</summary>
    [Required, MaxLength(50)]
    public string PLEOrdNo { get; set; } = "";

    /// <summary>Mã Model xe (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã Spec xe (SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả Spec xe hiển thị (MCS_SpecDescription).</summary>
    [MaxLength(200)]
    public string? MCS_SpecDescription { get; set; }

    /// <summary>SL bán khách lẻ lũy kế (QtySellCustomer).</summary>
    public int QtySellCustomer { get; set; }

    /// <summary>SL bán đại lý khác (QtySellDealer).</summary>
    public int QtySellDealer { get; set; }

    /// <summary>SL tồn kho hiện tại (QtyInStock).</summary>
    public int QtyInStock { get; set; }

    /// <summary>SL xe đang trên đường (QtyOnWay).</summary>
    public int QtyOnWay { get; set; }

    /// <summary>SL mua ngang đại lý (QtyBuyDealer).</summary>
    public int QtyBuyDealer { get; set; }

    /// <summary>SL chưa phân loại (QtyUnKnown).</summary>
    public int QtyUnKnown { get; set; }

    /// <summary>SL BO chưa xuất kho (QtyBOChuaXuatKho).</summary>
    public int QtyBOChuaXuatKho { get; set; }

    /// <summary>SL BO đang ghép VIN (QtyBODangMapVIN).</summary>
    public int QtyBODangMapVIN { get; set; }

    /// <summary>SL BO chưa VIN quá khứ (QtyBOKhongVINQuaKhu).</summary>
    public int QtyBOKhongVINQuaKhu { get; set; }

    /// <summary>SL BO chưa VIN tháng hiện tại (QtyBOKhongVINHienTai).</summary>
    public int QtyBOKhongVINHienTai { get; set; }

    /// <summary>SL BO chưa VIN tương lai (QtyBOKhongVINTuongLai).</summary>
    public int QtyBOKhongVINTuongLai { get; set; }

    /// <summary>SL đơn hàng đã có CarId (QtyOrdCarID).</summary>
    public int QtyOrdCarID { get; set; }

    /// <summary>SL đơn hàng chưa có CarId (QtyOrdNotCarID).</summary>
    public int QtyOrdNotCarID { get; set; }

    /// <summary>Dự báo đặt hàng T(N+1) (QtyEOrdN1).</summary>
    public int QtyEOrdN1 { get; set; }

    /// <summary>Dự kiến bán lẻ tháng N (QtyESellCusN0).</summary>
    public int QtyESellCusN0 { get; set; }

    /// <summary>Dự kiến bán lẻ tháng N+1 (QtyESellCusN1).</summary>
    public int QtyESellCusN1 { get; set; }

    /// <summary>Dự kiến bán lẻ tháng N+2 (QtyESellCusN2).</summary>
    public int QtyESellCusN2 { get; set; }

    /// <summary>Dự kiến bán lẻ tháng N+3 (QtyESellCusN3).</summary>
    public int QtyESellCusN3 { get; set; }

    /// <summary>Trạng thái chi tiết kế hoạch: P, A1, A2, C (PLEOrdDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string PLEOrdDtlStatus { get; set; } = PlanEstimateOrderConst.Status.Pending;

    public DateTime? LUDateTime { get; set; }

    [MaxLength(100)]
    public string? LUBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
