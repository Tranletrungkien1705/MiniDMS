using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Ord_OrderPlan_HTMV — Kế hoạch đặt hàng HTMV theo tuần/tháng.
/// Port 1:1 từ 2023.3.DMS.Sales: Ord_OrderPlan_HTMV.cs.
/// </summary>
public class OrdOrderPlanHTMV : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kế hoạch đặt hàng — khóa nghiệp vụ duy nhất trong Org (Ord_OrderPlan_HTMV.ORDERPLANNO).</summary>
    [Required, MaxLength(60)]
    public string OrderPlanNo { get; set; } = "";

    /// <summary>Ngày kỳ kế hoạch (Ord_OrderPlan_HTMV.PeriodDate).</summary>
    public DateTime PeriodDate { get; set; } = DateTime.Today;

    /// <summary>Loại kỳ: 1=Tháng, 0=Tuần (Ord_OrderPlan_HTMV.FlagIsMonth).</summary>
    [MaxLength(5)]
    public string FlagIsMonth { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Ngày tạo (Ord_OrderPlan_HTMV.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (Ord_OrderPlan_HTMV.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật (Ord_OrderPlan_HTMV.UpdateDTime).</summary>
    public DateTime? UpdateDTime { get; set; }

    /// <summary>Người cập nhật (Ord_OrderPlan_HTMV.UpdateBy).</summary>
    [MaxLength(100)]
    public string? UpdateBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (Ord_OrderPlan_HTMV.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (Ord_OrderPlan_HTMV.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<OrdOrderPlanHTMVDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Ord_OrderPlan_HTMVDetail — Chi tiết kế hoạch đặt hàng HTMV theo SpecCode.
/// Port 1:1 từ 2023.3.DMS.Sales: Ord_OrderPlan_HTMVDetail.cs.
/// </summary>
public class OrdOrderPlanHTMVDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int OrdOrderPlanHTMVId { get; set; }
    [JsonIgnore]
    public OrdOrderPlanHTMV? Header { get; set; }

    /// <summary>Mã kế hoạch (Ord_OrderPlan_HTMVDetail.OrderPlanNo).</summary>
    [Required, MaxLength(60)]
    public string OrderPlanNo { get; set; } = "";

    /// <summary>Đặc tả xe (Ord_OrderPlan_HTMVDetail.SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã model (Ord_OrderPlan_HTMVDetail.ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>SL B/O đã xác nhận (Ord_OrderPlan_HTMVDetail.QtyBOApp).</summary>
    public int QtyBOApp { get; set; }

    /// <summary>SL đơn hàng chưa xác nhận (Ord_OrderPlan_HTMVDetail.QtySalesOrderP).</summary>
    public int QtySalesOrderP { get; set; }

    /// <summary>SL tồn kho (Ord_OrderPlan_HTMVDetail.QtyStock).</summary>
    public int QtyStock { get; set; }

    /// <summary>SL B/O HTMV (Ord_OrderPlan_HTMVDetail.QtyBOHTMV).</summary>
    public int QtyBOHTMV { get; set; }

    /// <summary>SL tồn kho đại lý (Ord_OrderPlan_HTMVDetail.QtyStockDealer).</summary>
    public int QtyStockDealer { get; set; }

    /// <summary>Dự báo ĐH tuần/tháng (Ord_OrderPlan_HTMVDetail.QtySalesOrderPlan).</summary>
    public int QtySalesOrderPlan { get; set; }

    /// <summary>Đơn hàng tuần/tháng (Ord_OrderPlan_HTMVDetail.QtySalesOrder).</summary>
    public int QtySalesOrder { get; set; }

    /// <summary>HTMV xác nhận tuần/tháng (Ord_OrderPlan_HTMVDetail.QtyHTMVApp).</summary>
    public int QtyHTMVApp { get; set; }

    /// <summary>Mô tả xe (Ord_OrderPlan_HTMVDetail.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Tên model (Ord_OrderPlan_HTMVDetail.ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (Ord_OrderPlan_HTMVDetail.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (Ord_OrderPlan_HTMVDetail.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
