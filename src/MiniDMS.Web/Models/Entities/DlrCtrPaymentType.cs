using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể DlrCtr_PaymentType — Danh mục phương thức thanh toán hợp đồng đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - DlrCtr_PaymentType.cs:33-37
/// - Const.Main.cs:16756-16760 (DlrCtr_PaymentType)
/// - DlrCtrPaymentTypeController.cs &amp; DMS40.0.34.Contract.cs:15812
/// </summary>
public class DlrCtrPaymentType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã phương thức thanh toán (DlrCtr_PaymentType.DCPType).</summary>
    [Required, MaxLength(50)]
    public string DCPType { get; set; } = "";

    /// <summary>Tên phương thức thanh toán (DlrCtr_PaymentType.DCPTypeName).</summary>
    [Required, MaxLength(200)]
    public string DCPTypeName { get; set; } = "";

    /// <summary>Cờ hoạt động: 1=Hoạt động, 0=Ngừng (Const.Main.cs:16758).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Ghi chú mô tả điều kiện áp dụng.</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
