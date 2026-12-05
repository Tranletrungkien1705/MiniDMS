using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể CT_TKHQ — Tờ khai hải quan xe nhập khẩu CBU.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16635-16640 (TblCT_TKHQ), CT_TKHQ.cs, CTTKHQController.cs, Contract.cs.
/// </summary>
public class CtTkhq : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số tờ khai hải quan — khóa duy nhất trong Org (DeclarationNo).</summary>
    [Required, MaxLength(80)]
    public string DeclarationNo { get; set; } = "";

    /// <summary>Mã cảng mở tờ khai (PortCode).</summary>
    [Required, MaxLength(40)]
    public string PortCode { get; set; } = "";

    /// <summary>Ngày mở tờ khai hải quan (OpenDate).</summary>
    public DateTime OpenDate { get; set; } = DateTime.Today;

    /// <summary>Ghi chú tờ khai (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày nộp thuế nhập khẩu (TaxPaymentDate).</summary>
    public DateTime? TaxPaymentDate { get; set; }

    /// <summary>Ngày tạo tờ khai (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo tờ khai (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
