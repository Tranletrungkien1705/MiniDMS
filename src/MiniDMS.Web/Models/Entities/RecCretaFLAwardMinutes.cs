using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái biên bản Creta FL — khớp Const.Main.cs:19144-19152.
/// </summary>
public static class CretaFLAwardMinutesConst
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
/// Thực thể Rec_CretaFLAwardMinutes — Biên bản đối soát trao thưởng Creta FL (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Rec_CretaFLAwardMinutes.cs &amp; Rec_CretaFLAwardMinutesDetail.cs
/// - RecCretaFLAwardMinutesController.cs &amp; Payment.cs:75057-78350
/// </summary>
public class RecCretaFLAwardMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số biên bản (CretaFLAwardMinutesNo).</summary>
    [Required, MaxLength(60)]
    public string CretaFLAwardMinutesNo { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Trạng thái: P/A1/A2/F/R/C (CretaFLAwardMinutesStatus).</summary>
    [Required, MaxLength(10)]
    public string CretaFLAwardMinutesStatus { get; set; } = CretaFLAwardMinutesConst.Status.Pending;

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime? App1DTime { get; set; }

    [MaxLength(100)]
    public string? App1By { get; set; }

    public DateTime? App2DTime { get; set; }

    [MaxLength(100)]
    public string? App2By { get; set; }

    public DateTime? DLSignDTime { get; set; }

    [MaxLength(100)]
    public string? DLSignBy { get; set; }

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

    public List<RecCretaFLAwardMinutesDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết biên bản Creta FL (Rec_CretaFLAwardMinutesDetail).</summary>
public class RecCretaFLAwardMinutesDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RecCretaFLAwardMinutesId { get; set; }

    [JsonIgnore]
    public RecCretaFLAwardMinutes? Header { get; set; }

    [Required, MaxLength(60)]
    public string CretaFLAwardMinutesNo { get; set; } = "";

    [MaxLength(50)]
    public string? DealerCode { get; set; }

    [MaxLength(30)]
    public string? TransactionDate { get; set; }

    [MaxLength(60)]
    public string? MemberCode { get; set; }

    [MaxLength(30)]
    public string? LicensePlate { get; set; }

    [MaxLength(40)]
    public string? PointType { get; set; }

    [MaxLength(30)]
    public string? PointExpireDate { get; set; }

    [MaxLength(60)]
    public string? TransactionCode { get; set; }

    [MaxLength(30)]
    public string? DecreaseTransactionDate { get; set; }

    [Required, MaxLength(80)]
    public string RefNo { get; set; } = "";

    public decimal PointsBeforeVAT { get; set; }
    public decimal VAT { get; set; }
    public decimal VATAmount { get; set; }
    public decimal PointsWithVAT { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
