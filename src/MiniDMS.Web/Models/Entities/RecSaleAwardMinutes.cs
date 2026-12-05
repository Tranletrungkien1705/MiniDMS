using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái biên bản trao thưởng bán hàng — khớp Const.Main.cs:18661-18669.
/// </summary>
public static class SaleAwardMinutesConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Rejected = "R";
        public const string Canceled = "C";

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Pending] = "Mới tạo (P)",
            [Approved1] = "Duyệt A1 (A1)",
            [Approved2] = "Duyệt A2 (A2)",
            [Finished] = "Hoàn thành/Đã ký (F)",
            [Rejected] = "Từ chối (R)",
            [Canceled] = "Đã hủy (C)"
        };

        public static string Get(string? code) => code != null && Labels.TryGetValue(code, out var l) ? l : code ?? "";
    }
}

/// <summary>
/// Thực thể Rec_SaleAwardMinutes — Biên bản xác nhận thưởng bán hàng (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Rec_SaleAwardMinutes.cs &amp; Rec_SaleAwardMinutesDtl.cs
/// - RecSaleAwardMinutesController.cs &amp; Minutes.cs:101-2700
/// </summary>
public class RecSaleAwardMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string SaleAwardMinutesNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    [MaxLength(200)]
    public string? DealerName { get; set; }

    [MaxLength(300)]
    public string? FilePath { get; set; }

    [MaxLength(200)]
    public string? FileName { get; set; }

    [MaxLength(400)]
    public string? FileUrl { get; set; }

    [Required, MaxLength(10)]
    public string SaleAwardMinutesStatus { get; set; } = SaleAwardMinutesConst.Status.Pending;

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(20)]
    public string? CreateDate { get; set; }

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime? Appr1DTime { get; set; }

    [MaxLength(20)]
    public string? Appr1Date { get; set; }

    [MaxLength(100)]
    public string? Appr1By { get; set; }

    public DateTime? Appr2DTime { get; set; }

    [MaxLength(20)]
    public string? Appr2Date { get; set; }

    [MaxLength(100)]
    public string? Appr2By { get; set; }

    public DateTime? FinishDTime { get; set; }

    [MaxLength(20)]
    public string? FinishDate { get; set; }

    [MaxLength(100)]
    public string? FinishBy { get; set; }

    public DateTime? RejectDTime { get; set; }

    [MaxLength(100)]
    public string? RejectBy { get; set; }

    public DateTime? CancelDTime { get; set; }

    [MaxLength(100)]
    public string? CancelBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<RecSaleAwardMinutesDtl> Details { get; set; } = [];
}

/// <summary>Chi tiết biên bản thưởng bán hàng (Rec_SaleAwardMinutesDtl).</summary>
public class RecSaleAwardMinutesDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RecSaleAwardMinutesId { get; set; }

    [JsonIgnore]
    public RecSaleAwardMinutes? Header { get; set; }

    [Required, MaxLength(60)]
    public string SaleAwardMinutesNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(50)]
    public string? DealerCode { get; set; }

    [Required, MaxLength(80)]
    public string DocumentNo { get; set; } = "";

    public decimal AmountAward { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    [MaxLength(60)]
    public string? CarId { get; set; }

    [MaxLength(200)]
    public string? DealerName { get; set; }

    [MaxLength(50)]
    public string? ModelCode { get; set; }

    [MaxLength(150)]
    public string? ModelName { get; set; }

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    [MaxLength(10)]
    public string? VINYear { get; set; }

    [MaxLength(30)]
    public string? DeliveryDate { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
