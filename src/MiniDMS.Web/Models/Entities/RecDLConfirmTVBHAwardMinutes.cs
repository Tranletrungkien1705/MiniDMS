using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái biên bản đại lý xác nhận TVBH — khớp Const.Main.cs:19159-19167.
/// </summary>
public static class DLConfirmTVBHAwardMinutesConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Rejected = "R";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Pending] = "Mới tạo (P)",
            [Approved1] = "Duyệt A1 (A1)",
            [Approved2] = "Duyệt A2 (A2)",
            [Finished] = "Đã ký (F)",
            [Rejected] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? code) => code != null && Labels.TryGetValue(code, out var l) ? l : code ?? "";
    }
}

/// <summary>
/// Thực thể Rec_DLConfirmTVBHAwardMinutes — Biên bản đại lý xác nhận trao thưởng TVBH (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Rec_DLConfirmTVBHAwardMinutes.cs &amp; Rec_DLConfirmTVBHAwardMinutesDetail.cs
/// - RecDLConfirmTVBHAwardMinutesController.cs &amp; Payment.cs:78818-82600
/// </summary>
public class RecDLConfirmTVBHAwardMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DLConfirmTVBHAwardMinutesNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    [MaxLength(200)]
    public string? DealerName { get; set; }

    [Required, MaxLength(10)]
    public string DLConfirmTVBHAwardMinutesStatus { get; set; } = DLConfirmTVBHAwardMinutesConst.Status.Pending;

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime? App1DTime { get; set; }

    [MaxLength(100)]
    public string? App1By { get; set; }

    public DateTime? App2DTime { get; set; }

    [MaxLength(100)]
    public string? App2By { get; set; }

    public DateTime? FinishDTime { get; set; }

    [MaxLength(100)]
    public string? FinishBy { get; set; }

    [MaxLength(300)]
    public string? FilePath { get; set; }

    [MaxLength(200)]
    public string? FileName { get; set; }

    [MaxLength(400)]
    public string? FileUrl { get; set; }

    public DateTime? RejectDTime { get; set; }

    [MaxLength(100)]
    public string? RejectBy { get; set; }

    public DateTime? CancelDTime { get; set; }

    [MaxLength(100)]
    public string? CancelBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<RecDLConfirmTVBHAwardMinutesDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết biên bản đại lý xác nhận TVBH (Rec_DLConfirmTVBHAwardMinutesDetail).</summary>
public class RecDLConfirmTVBHAwardMinutesDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RecDLConfirmTVBHAwardMinutesId { get; set; }

    [JsonIgnore]
    public RecDLConfirmTVBHAwardMinutes? Header { get; set; }

    [Required, MaxLength(60)]
    public string DLConfirmTVBHAwardMinutesNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(50)]
    public string? DealerCode { get; set; }

    [MaxLength(80)]
    public string? OficialDisNumber { get; set; }

    [MaxLength(60)]
    public string? SMCode { get; set; }

    [MaxLength(150)]
    public string? SMName { get; set; }

    public decimal SupportCosts { get; set; }

    [MaxLength(40)]
    public string? SMPhoneNo { get; set; }

    [MaxLength(40)]
    public string? IdentityCardNo { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
