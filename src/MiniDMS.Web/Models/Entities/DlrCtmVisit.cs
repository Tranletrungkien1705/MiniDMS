using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số giới tính cho DLR_CtmVisit — port 1:1 từ Const.Main.BE.cs:275-280 (Gender).
/// </summary>
public static class DlrCtmVisitConst
{
    public static class Gender
    {
        public const string Male = "0";
        public const string FeMale = "1";
        public const string Other = "2";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Male] = "Nam (0)",
            [FeMale] = "Nữ (1)",
            [Other] = "Khác (2)"
        };

        public static string Get(string? code)
            => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var val) ? val : (code ?? "");
    }
}

/// <summary>
/// Thực thể DLR_CtmVisit — Nhật ký khách hàng ghé thăm showroom đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Dlr_CtmVisit.cs:14-21
/// - DealerRetail.cs:33776-33795 (DLR_CtmVisit_CreateX)
/// - DlrCtmVisitController.cs
/// </summary>
public class DlrCtmVisit : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý tạo (Dlr_CtmVisit.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã lượt khách ghé thăm (Dlr_CtmVisit.CtmVisitCode).</summary>
    [Required, MaxLength(60)]
    public string CtmVisitCode { get; set; } = "";

    /// <summary>Giới tính: 0=Nam, 1=Nữ, 2=Khác (Const.Main.BE.cs Gender).</summary>
    [Required, MaxLength(5)]
    public string Gender { get; set; } = DlrCtmVisitConst.Gender.Male;

    /// <summary>Mã nhóm độ tuổi quan tâm (Dlr_CtmVisit.RangeAgeCode).</summary>
    [MaxLength(50)]
    public string? RangeAgeCode { get; set; }

    /// <summary>Mã dòng xe khách hàng quan tâm (Dlr_CtmVisit.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Thời điểm ghé thăm showroom (DealerRetail.cs VisitDTime).</summary>
    public DateTime VisitDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Cờ hoạt động: 1=Hoạt động, 0=Ngừng (DealerRetail.cs FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Ngày tạo (DealerRetail.cs CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (DealerRetail.cs CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (DealerRetail.cs LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (DealerRetail.cs LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
