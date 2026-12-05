using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ Sto_RearrangeCB — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class StoRearrangeCBConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Rejected] = "Từ chối / Hủy duyệt (R)"
        };

        public static string Get(string? status)
            => !string.IsNullOrWhiteSpace(status) && Labels.TryGetValue(status, out var label) ? label : (status ?? "-");
    }
}

/// <summary>
/// Thực thể Sto_RearrangeCB — Lệnh điều chuyển kho đóng thùng.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_RearrangeCB.cs + StoRearrangeCBController.cs.
/// </summary>
public class StoRearrangeCB : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số lệnh điều chuyển đóng thùng — khóa nghiệp vụ duy nhất trong Org (StoRearCBNo).</summary>
    [Required, MaxLength(60)]
    public string StoRearCBNo { get; set; } = "";

    /// <summary>Ghi chú lệnh điều chuyển đóng thùng (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày tạo lệnh (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo lệnh (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt lệnh (ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt lệnh (ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Trạng thái lệnh: P / A / R (RearCBStatus).</summary>
    [Required, MaxLength(10)]
    public string RearCBStatus { get; set; } = StoRearrangeCBConst.Status.Pending;

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<StoRearrangeCBDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Sto_RearrangeCBDetail — Chi tiết xe điều chuyển kho đóng thùng.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_RearrangeCBDetail.cs (24 cột).
/// </summary>
public class StoRearrangeCBDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int StoRearrangeCBId { get; set; }

    [JsonIgnore]
    public StoRearrangeCB? Header { get; set; }

    /// <summary>Số lệnh điều chuyển đóng thùng (StoRearCBNo).</summary>
    [Required, MaxLength(60)]
    public string StoRearCBNo { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Kho xuất (StorageCodeFrom).</summary>
    [MaxLength(50)]
    public string? StorageCodeFrom { get; set; }

    /// <summary>Kho đến đóng thùng (StorageCodeTo).</summary>
    [Required, MaxLength(50)]
    public string StorageCodeTo { get; set; } = "";

    /// <summary>Ngày dự kiến vận tải (ExpectedStartDate).</summary>
    public DateTime? ExpectedStartDate { get; set; }

    /// <summary>Ngày dự kiến giao xe (ExpectedEndDate).</summary>
    public DateTime? ExpectedEndDate { get; set; }

    /// <summary>Số yêu cầu đóng thùng tham chiếu (CBReqNo).</summary>
    [Required, MaxLength(60)]
    public string CBReqNo { get; set; } = "";

    /// <summary>Ghi chú chi tiết (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Mã model (ModelCode).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã màu (ColorCode).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Số máy (EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả (SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Đặc tả thực tế (ActualSpec).</summary>
    [MaxLength(60)]
    public string? ActualSpec { get; set; }

    /// <summary>Mô tả đặc tả thực tế (AC_SpecDescription).</summary>
    [MaxLength(250)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Số serial (SerialNo).</summary>
    [MaxLength(80)]
    public string? SerialNo { get; set; }

    /// <summary>Ngày xuất kho đóng thùng (RearCBOutDate).</summary>
    public DateTime? RearCBOutDate { get; set; }

    /// <summary>Ngày nhận xe sau đóng thùng (RearCBEndDate).</summary>
    public DateTime? RearCBEndDate { get; set; }

    /// <summary>Loại thùng (LoaiThung).</summary>
    [MaxLength(80)]
    public string? LoaiThung { get; set; }

    /// <summary>Ngày nghiệm thu đóng thùng (InspectionDate).</summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>Trạng thái đóng thùng (TypeCB).</summary>
    [MaxLength(30)]
    public string? TypeCB { get; set; }

    /// <summary>Trạng thái chi tiết lệnh: P / A / R (RearCBDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string RearCBDtlStatus { get; set; } = StoRearrangeCBConst.Status.Pending;

    /// <summary>Tên màu tiếng Việt (Color_Name_TV).</summary>
    [MaxLength(100)]
    public string? Color_Name_TV { get; set; }

    /// <summary>Mã màu ngoại thất (ColorExtCode).</summary>
    [MaxLength(40)]
    public string? ColorExtCode { get; set; }

    /// <summary>Tên màu ngoại thất tiếng Việt (ColorExtNameVN).</summary>
    [MaxLength(100)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
