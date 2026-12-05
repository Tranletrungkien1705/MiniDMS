using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể SPL_SPSupportRetail — Chi tiết xe được hỗ trợ bán lẻ theo chính sách bán hàng.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:14340-14357 (TblSPL_SPSupportRetail)
/// - SPL_SPSupportRetail.cs:9-26 (16 cột hiển thị/lưu)
/// - SPLSPSupportRetailController.cs &amp; SalesPolicy.cs
/// Tổng: 22 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class SplSPSupportRetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý được hỗ trợ (TblSPL_SPSupportRetail.DealerCode :14344).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Số chính sách bán hàng (TblSPL_SPSupportRetail.SPSRCode :14343).</summary>
    [Required, MaxLength(60)]
    public string SPSRCode { get; set; } = "";

    /// <summary>Số khung VIN được hỗ trợ (TblSPL_SPSupportRetail.VIN :14342).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã đặc tả xe (TblSPL_SPSupportRetail.SpecCode :14345).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mã dòng xe (TblSPL_SPSupportRetail.ModelCode :14346).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Số tiền HTC duyệt hỗ trợ (TblSPL_SPSupportRetail.AmountHTCAppr :14355).</summary>
    public decimal AmountHTCAppr { get; set; }

    /// <summary>Số tiền được hỗ trợ (TblSPL_SPSupportRetail.AmountSupport :14347).</summary>
    public decimal AmountSupport { get; set; }

    /// <summary>Tháng/ngày áp dụng hỗ trợ (TblSPL_SPSupportRetail.DateSupport :14348).</summary>
    public DateTime? DateSupport { get; set; }

    /// <summary>Ngày HTC thanh toán tiền hỗ trợ (TblSPL_SPSupportRetail.HTCDatePayment :14354).</summary>
    public DateTime? HTCDatePayment { get; set; }

    /// <summary>Ghi chú (TblSPL_SPSupportRetail.Remark :14349).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày xác nhận đơn hàng (SPL_SPSupportRetail.cs:19 — OSODApprovedDate).</summary>
    public DateTime? OSODApprovedDate { get; set; }

    /// <summary>Số đơn hàng gốc (SPL_SPSupportRetail.cs:20 — OSODSOCode).</summary>
    [MaxLength(60)]
    public string? OSODSOCode { get; set; }

    /// <summary>Số hóa đơn HTC (SPL_SPSupportRetail.cs:21 — HTCInvoiceNo).</summary>
    [MaxLength(60)]
    public string? HTCInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn HTC (SPL_SPSupportRetail.cs:22 — HTCInvoiceDate).</summary>
    public DateTime? HTCInvoiceDate { get; set; }

    /// <summary>Ngày giao xe (SPL_SPSupportRetail.cs:23 — CDODDeliveryOutDate).</summary>
    public DateTime? CDODDeliveryOutDate { get; set; }

    /// <summary>Ngày đủ điều kiện hỗ trợ (SPL_SPSupportRetail.cs:24 — DateFullStatus).</summary>
    public DateTime? DateFullStatus { get; set; }

    /// <summary>Số đề nghị thanh toán chiết khấu liên kết (TblSPL_SPSupportRetail.PRDiscountNo :14356).</summary>
    [MaxLength(60)]
    public string? PRDiscountNo { get; set; }

    /// <summary>Số hiệu văn bản chính sách (SPL_SPSupportRetail.cs:26 — SPNo).</summary>
    [MaxLength(100)]
    public string? SPNo { get; set; }

    /// <summary>Ngày tạo bản ghi (TblSPL_SPSupportRetail.CreatedDate :14350).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo bản ghi (TblSPL_SPSupportRetail.CreatedBy :14351).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSPL_SPSupportRetail.LogLUDateTime :14352).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSPL_SPSupportRetail.LogLUBy :14353).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
