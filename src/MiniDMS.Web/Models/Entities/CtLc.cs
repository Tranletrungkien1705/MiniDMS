using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể CT_LC — Thư tín dụng (Letter of Credit) gắn với Hợp đồng ngoại.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:12692-12698 (TblCT_LC), CTLCController.cs, Contract.cs.
/// </summary>
public class CtLc : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số thư tín dụng LC — khóa duy nhất trong Org (LCNo).</summary>
    [Required, MaxLength(60)]
    public string LCNo { get; set; } = "";

    /// <summary>Số hợp đồng ngoại (ContractNo).</summary>
    [Required, MaxLength(60)]
    public string ContractNo { get; set; } = "";

    /// <summary>Tên ngân hàng mở LC (BankName).</summary>
    [Required, MaxLength(200)]
    public string BankName { get; set; } = "";

    /// <summary>Ngày tạo LC (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo LC (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
