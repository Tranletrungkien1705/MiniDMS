using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Ord_PerformanceInvoice — Hóa đơn chiếu lệ (PI).
/// Port 1:1 từ 2023.3.DMS.Sales: Ord_PerformanceInvoice.cs.
/// </summary>
public class OrdPerformanceInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số RefNo — khóa nghiệp vụ duy nhất trong Org (Ord_PerformanceInvoice.RefNo).</summary>
    [Required, MaxLength(60)]
    public string RefNo { get; set; } = "";

    /// <summary>Tháng sản xuất yyyy-MM (Ord_PerformanceInvoice.ProductionMonth).</summary>
    [Required, MaxLength(20)]
    public string ProductionMonth { get; set; } = "";

    /// <summary>Tháng đặt hàng yyyy-MM (Ord_PerformanceInvoice.OrderMonth).</summary>
    [Required, MaxLength(20)]
    public string OrderMonth { get; set; } = "";

    /// <summary>Tháng dự kiến giao/về cảng yyyy-MM (Ord_PerformanceInvoice.ExpectedMonth).</summary>
    [MaxLength(20)]
    public string? ExpectedMonth { get; set; }

    /// <summary>Ngày tạo (Ord_PerformanceInvoice.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Có tạo Packing List tự động 0/1 (Ord_PerformanceInvoice.FlagAutoPL).</summary>
    [MaxLength(5)]
    public string FlagAutoPL { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Người tạo (Ord_PerformanceInvoice.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<OrdPerformanceInvoiceDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Ord_PerformanceInvoiceDetail — Chi tiết xe trong Performance Invoice.
/// Port 1:1 từ 2023.3.DMS.Sales: Ord_PerformanceInvoiceDetail.cs.
/// </summary>
public class OrdPerformanceInvoiceDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int OrdPerformanceInvoiceId { get; set; }
    [JsonIgnore]
    public OrdPerformanceInvoice? Header { get; set; }

    /// <summary>Số RefNo (Ord_PerformanceInvoiceDetail.RefNo).</summary>
    [Required, MaxLength(60)]
    public string RefNo { get; set; } = "";

    /// <summary>L/C tạm (Ord_PerformanceInvoiceDetail.LCTemp).</summary>
    [Required, MaxLength(60)]
    public string LCTemp { get; set; } = "";

    /// <summary>Đặc tả xe (Ord_PerformanceInvoiceDetail.SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã model (Ord_PerformanceInvoiceDetail.ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã màu (Ord_PerformanceInvoiceDetail.ColorCode).</summary>
    [Required, MaxLength(50)]
    public string ColorCode { get; set; } = "";

    /// <summary>Lệnh sản xuất (Ord_PerformanceInvoiceDetail.WorkOrderNo).</summary>
    [Required, MaxLength(60)]
    public string WorkOrderNo { get; set; } = "";

    /// <summary>Mã cảng (Ord_PerformanceInvoiceDetail.PortCode).</summary>
    [Required, MaxLength(30)]
    public string PortCode { get; set; } = "";

    /// <summary>Nhà máy (Ord_PerformanceInvoiceDetail.PlantCode).</summary>
    [Required, MaxLength(30)]
    public string PlantCode { get; set; } = "";

    /// <summary>Số lượng (Ord_PerformanceInvoiceDetail.Quantity).</summary>
    public int Quantity { get; set; }

    /// <summary>Tháng đặt hàng (Ord_PerformanceInvoiceDetail.OrderMonth).</summary>
    [MaxLength(20)]
    public string? OrderMonth { get; set; }

    /// <summary>Tháng sản xuất (Ord_PerformanceInvoiceDetail.ProductionMonth).</summary>
    [MaxLength(20)]
    public string? ProductionMonth { get; set; }

    /// <summary>Số hợp đồng ngoại (Ord_PerformanceInvoiceDetail.ContractNo).</summary>
    [MaxLength(60)]
    public string? ContractNo { get; set; }
}
