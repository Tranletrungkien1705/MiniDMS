using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ DMS40_DlrCtr_CancelMinutes — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs:18383-18421).
/// </summary>
public static class DlrCtrCancelMinutesConst
{
    public static class MinutesStatus
    {
        public const string NotSign = "NS";   // Chưa ký hoàn tất
        public const string Signed = "S";     // Đã ký hoàn tất
        public const string Adjusted = "AJ";  // Điều chỉnh
        public const string Cancel = "C";     // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [NotSign] = "Chưa ký hoàn tất (NS)",
            [Signed] = "Đã ký hoàn tất (S)",
            [Adjusted] = "Điều chỉnh (AJ)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => !string.IsNullOrWhiteSpace(status) && Labels.TryGetValue(status, out var label) ? label : (status ?? "-");
    }

    public static class SignStatus
    {
        public const string Pending = "P";    // Chờ ký / duyệt
        public const string Approved = "A";   // Đại lý đã ký
        public const string Approved1 = "A1"; // HTC duyệt C1
        public const string Approved2 = "A2"; // HTC duyệt C2
        public const string Cancel = "C";     // Đã hủy
        public const string Rejected = "R";   // Từ chối

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ ký (P)",
            [Approved] = "Đã ký ĐL (A)",
            [Approved1] = "HTC duyệt C1 (A1)",
            [Approved2] = "HTC duyệt C2 (A2)",
            [Cancel] = "Đã hủy (C)",
            [Rejected] = "Từ chối (R)"
        };

        public static string Get(string? status)
            => !string.IsNullOrWhiteSpace(status) && Labels.TryGetValue(status, out var label) ? label : (status ?? "-");
    }
}

/// <summary>
/// Thực thể DMS40_DlrCtr_CancelMinutes — Biên bản hủy hợp đồng đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: DMS40_DlrCtr_CancelMinutes.cs + DlrCtrCancelMinutesController.cs.
/// </summary>
public class Dms40DlrCtrCancelMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số biên bản hủy — khóa nghiệp vụ duy nhất trong Org (CancelMinutesNo).</summary>
    [Required, MaxLength(60)]
    public string CancelMinutesNo { get; set; } = "";

    /// <summary>Số hợp đồng đại lý bị hủy (DlrCtrNo).</summary>
    [Required, MaxLength(60)]
    public string DlrCtrNo { get; set; } = "";

    /// <summary>Mã đại lý liên quan (strWhereClause_DMS40_DlrCtr_CancelMinutes.DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Thời điểm tạo biên bản (CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo biên bản (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm đại lý ký biên bản hủy (DlrApprDTime).</summary>
    public DateTime? DlrApprDTime { get; set; }

    /// <summary>Người ký phía đại lý (DlrApprBy).</summary>
    [MaxLength(100)]
    public string? DlrApprBy { get; set; }

    /// <summary>Thời điểm HTC duyệt cấp 1 (HTCAppr1DTime).</summary>
    public DateTime? HTCAppr1DTime { get; set; }

    /// <summary>Người duyệt cấp 1 phía HTC (HTCAppr1By).</summary>
    [MaxLength(100)]
    public string? HTCAppr1By { get; set; }

    /// <summary>Thời điểm HTC ký/duyệt cấp 2 (HTCAppr2DTime).</summary>
    public DateTime? HTCAppr2DTime { get; set; }

    /// <summary>Người ký/duyệt cấp 2 phía HTC (HTCAppr2By).</summary>
    [MaxLength(100)]
    public string? HTCAppr2By { get; set; }

    /// <summary>Trạng thái ký đại lý: P / A / C (DlrSignCcMnStatus).</summary>
    [Required, MaxLength(10)]
    public string DlrSignCcMnStatus { get; set; } = DlrCtrCancelMinutesConst.SignStatus.Pending;

    /// <summary>Trạng thái ký HTC: P / A1 / A2 / R (HTCSignCcMnStatus).</summary>
    [Required, MaxLength(10)]
    public string HTCSignCcMnStatus { get; set; } = DlrCtrCancelMinutesConst.SignStatus.Pending;

    /// <summary>Tên file PDF ký số biên bản hủy (FileName).</summary>
    [MaxLength(250)]
    public string? FileName { get; set; }

    /// <summary>Trạng thái tổng thể biên bản hủy: NS / S / C (CancelMinutesStatus).</summary>
    [Required, MaxLength(10)]
    public string CancelMinutesStatus { get; set; } = DlrCtrCancelMinutesConst.MinutesStatus.NotSign;

    /// <summary>Ghi chú biên bản hủy (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Đường dẫn lưu trữ file ký (FilePath).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>URL tải file ký (FileUrl).</summary>
    [MaxLength(500)]
    public string? FileUrl { get; set; }

    /// <summary>Ngày tạo hiển thị/export (CreateDate).</summary>
    public DateTime? CreateDate { get; set; }

    /// <summary>Ngày ký đại lý hiển thị/export (DlrApprDate).</summary>
    public DateTime? DlrApprDate { get; set; }

    /// <summary>Ngày ký HTC hiển thị/export (HTCAppr2Date).</summary>
    public DateTime? HTCAppr2Date { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
