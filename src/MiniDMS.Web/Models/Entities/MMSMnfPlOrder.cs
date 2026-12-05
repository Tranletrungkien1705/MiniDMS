using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái và loại đơn hàng cho cụm MMS_MnfPl_Order — port 1:1 từ 2023.3.DMS.Sales.
/// </summary>
public static class MMSMnfPlOrderConst
{
    public static class Status
    {
        public const string Pending = "P";    // Mới tạo / Chờ duyệt
        public const string Approved = "A";   // Đã duyệt
        public const string Cancel = "C";     // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? code)
            => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var val) ? val : (code ?? "");
    }

    public static class OrdTypeConst
    {
        public const string Monthly = "MONTHLY";
        public const string Additional = "ADDITIONAL";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Monthly] = "Đặt hàng tháng (MONTHLY)",
            [Additional] = "Đặt hàng bổ sung (ADDITIONAL)"
        };
    }
}

/// <summary>
/// Thực thể MMS_MnfPl_Order — Kế hoạch đặt hàng sản xuất (MTO) gửi nhà máy MMS.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:15751-15768 (TblMMS_MnfPl_Order)
/// - MMS_MnfPl_Order.cs:29-39 (MnfPl_Order)
/// - MMSMnfPlOrderController.cs &amp; MMS.cs
/// Tổng: 14 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class MMSMnfPlOrder : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đơn hàng kế hoạch sản xuất — khóa duy nhất trong Org (TblMMS_MnfPl_Order.OrderNo :15753).</summary>
    [Required, MaxLength(60)]
    public string OrderNo { get; set; } = "";

    /// <summary>Nhóm đặt hàng, mặc định MTO (TblMMS_MnfPl_Order.OrdCategoryType :15754).</summary>
    [Required, MaxLength(20)]
    public string OrdCategoryType { get; set; } = "MTO";

    /// <summary>Loại đơn hàng: MONTHLY / ADDITIONAL (TblMMS_MnfPl_Order.OrdType :15755).</summary>
    [Required, MaxLength(30)]
    public string OrdType { get; set; } = MMSMnfPlOrderConst.OrdTypeConst.Monthly;

    /// <summary>Tháng đặt hàng YYYY-MM (TblMMS_MnfPl_Order.OrdMonth :15756).</summary>
    [Required, MaxLength(15)]
    public string OrdMonth { get; set; } = DateTime.Today.ToString("yyyy-MM");

    /// <summary>Ghi chú đơn hàng (TblMMS_MnfPl_Order.Remark :15763).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Trạng thái đơn hàng: P / A / C (TblMMS_MnfPl_Order.OrderStatus :15764).</summary>
    [Required, MaxLength(10)]
    public string OrderStatus { get; set; } = MMSMnfPlOrderConst.Status.Pending;

    /// <summary>Thời điểm tạo (TblMMS_MnfPl_Order.CreateDTime :15757).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (TblMMS_MnfPl_Order.CreateBy :15758).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Ngày duyệt đơn hàng (TblMMS_MnfPl_Order.ApprDate :15762).</summary>
    public DateTime? ApprDate { get; set; }

    /// <summary>Thời điểm duyệt đơn hàng (TblMMS_MnfPl_Order.ApprDTime :15761).</summary>
    public DateTime? ApprDTime { get; set; }

    /// <summary>Thời điểm cập nhật cuối (TblMMS_MnfPl_Order.LUDTime :15759).</summary>
    public DateTime? LUDTime { get; set; }

    /// <summary>Người cập nhật cuối (TblMMS_MnfPl_Order.LUBy :15760).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm ghi nhận hệ thống (TblMMS_MnfPl_Order.LogLUDTime :15765).</summary>
    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người ghi nhận hệ thống (TblMMS_MnfPl_Order.LogLUBy :15766).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<MMSMnfPlOrderSpec> Details { get; set; } = [];
}

/// <summary>
/// Thực thể MMS_MnfPl_OrderSpec — Chi tiết Spec/Màu đặt hàng sản xuất tháng N..N+3.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:15770-15787 (TblMMS_MnfPl_OrderSpec)
/// - MMS_MnfPl_Order.cs:40-58 (MnfPl_OrderSpec)
/// Tổng: 19 cột nghiệp vụ + Id, OrgId, MMSMnfPlOrderId.
/// </summary>
public class MMSMnfPlOrderSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MMSMnfPlOrderId { get; set; }

    [JsonIgnore]
    public MMSMnfPlOrder? Header { get; set; }

    /// <summary>Số đơn hàng tham chiếu master (TblMMS_MnfPl_OrderSpec.OrderNo :15772).</summary>
    [Required, MaxLength(60)]
    public string OrderNo { get; set; } = "";

    /// <summary>Mã dòng xe (TblMMS_MnfPl_OrderSpec.ModelCode :15773).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên dòng xe (MnfPl_OrderSpec.ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã đặc tả xe (TblMMS_MnfPl_OrderSpec.SpecCode :15775).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả đặc tả xe (MnfPl_OrderSpec.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu xe (TblMMS_MnfPl_OrderSpec.ColorCode :15774).</summary>
    [Required, MaxLength(50)]
    public string ColorCode { get; set; } = "";

    /// <summary>Tên màu tiếng Việt kết hợp (MnfPl_OrderSpec.VIN_Color_Vn_Combined).</summary>
    [MaxLength(150)]
    public string? VIN_Color_Vn_Combined { get; set; }

    /// <summary>Số lượng đặt tháng N (TblMMS_MnfPl_OrderSpec.QtyOrdMonthN0 :15776).</summary>
    public int QtyOrdMonthN0 { get; set; }

    /// <summary>Số lượng giao ngay tháng N (TblMMS_MnfPl_OrderSpec.QtyDeliveryMonthN0 :15781).</summary>
    public int QtyDeliveryMonthN0 { get; set; }

    /// <summary>Số lượng đặt sản xuất tháng N (TblMMS_MnfPl_OrderSpec.QtyMonthN0 :15777).</summary>
    public int QtyMonthN0 { get; set; }

    /// <summary>Số lượng đặt tháng N+1 (TblMMS_MnfPl_OrderSpec.QtyMonthN1 :15778).</summary>
    public int QtyMonthN1 { get; set; }

    /// <summary>Số lượng đặt tháng N+2 (TblMMS_MnfPl_OrderSpec.QtyMonthN2 :15779).</summary>
    public int QtyMonthN2 { get; set; }

    /// <summary>Số lượng đặt tháng N+3 (TblMMS_MnfPl_OrderSpec.QtyMonthN3 :15780).</summary>
    public int QtyMonthN3 { get; set; }

    /// <summary>Số lượng đã sản xuất hoàn thành (MnfPl_OrderSpec.MV_T_QTYMNF).</summary>
    public int MV_T_QTYMNF { get; set; }

    /// <summary>Số lượng đã map Lot sản xuất (TblMMS_MnfPl_OrderSpec.QtyMapLot :15782).</summary>
    public int QtyMapLot { get; set; }

    /// <summary>Số lượng chưa map Lot sản xuất (TblMMS_MnfPl_OrderSpec.QtyRemain :15783).</summary>
    public int QtyRemain { get; set; }

    /// <summary>Trạng thái chi tiết Spec: P / A / C (TblMMS_MnfPl_OrderSpec.OrderStatusSpec :15784).</summary>
    [Required, MaxLength(10)]
    public string OrderStatusSpec { get; set; } = MMSMnfPlOrderConst.Status.Pending;

    /// <summary>Thời điểm cập nhật hệ thống (TblMMS_MnfPl_OrderSpec.LogLUDTime :15785).</summary>
    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblMMS_MnfPl_OrderSpec.LogLUBy :15786).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
