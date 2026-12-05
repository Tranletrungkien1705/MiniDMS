using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể St_MinInvBalance — Thiết lập định mức tồn kho tối thiểu (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - St_MinInvBalance.cs:186-233
/// - StMinInvBalanceController.cs &amp; Master.cs:74956-75795
/// </summary>
public class StMinInvBalance : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã thiết lập tự sinh theo sequence STMININV (St_MinInvBalance.StMinInvNo).</summary>
    [Required, MaxLength(60)]
    public string StMinInvNo { get; set; } = "";

    /// <summary>Ngưỡng tồn kho tối thiểu (St_MinInvBalance.TotalQty).</summary>
    public int TotalQty { get; set; }

    /// <summary>1=Áp dụng tất cả đại lý, 0=Theo danh sách đại lý (St_MinInvBalance.FlagAllDealer).</summary>
    [Required, MaxLength(5)]
    public string FlagAllDealer { get; set; } = "0";

    /// <summary>Thời điểm tạo (CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm ngừng hoạt động (InactiveDTime).</summary>
    public DateTime? InactiveDTime { get; set; }

    /// <summary>Người ngừng hoạt động (InactiveBy).</summary>
    [MaxLength(100)]
    public string? InactiveBy { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hoạt động: 1=Hoạt động, 0=Ngừng (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Thời điểm cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<StMinInvBalanceSpec> Specs { get; set; } = [];
    public List<StMinInvBalanceDealer> Dealers { get; set; } = [];
}

/// <summary>
/// Thực thể St_MinInvBalanceSpec — Danh sách Spec xe áp dụng định mức tồn kho tối thiểu.
/// </summary>
public class StMinInvBalanceSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int StMinInvBalanceId { get; set; }

    [JsonIgnore]
    public StMinInvBalance? Header { get; set; }

    /// <summary>Mã thiết lập (StMinInvNo).</summary>
    [Required, MaxLength(60)]
    public string StMinInvNo { get; set; } = "";

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả spec cache từ Mst_CarSpec (MCS_SpecDescription).</summary>
    [MaxLength(200)]
    public string? MCS_SpecDescription { get; set; }

    /// <summary>Mã model cache từ Mst_CarSpec (MCS_ModelCode).</summary>
    [MaxLength(50)]
    public string? MCS_ModelCode { get; set; }

    /// <summary>Thời điểm cập nhật (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể St_MinInvBalanceDealer — Danh sách đại lý áp dụng định mức tồn kho tối thiểu.
/// </summary>
public class StMinInvBalanceDealer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int StMinInvBalanceId { get; set; }

    [JsonIgnore]
    public StMinInvBalance? Header { get; set; }

    /// <summary>Mã thiết lập (StMinInvNo).</summary>
    [Required, MaxLength(60)]
    public string StMinInvNo { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý cache từ Mst_Dealer (MD_DealerName).</summary>
    [MaxLength(200)]
    public string? MD_DealerName { get; set; }

    /// <summary>Thời điểm cập nhật (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
