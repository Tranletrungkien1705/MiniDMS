using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Sto_StorageRearrange — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class StoStorageRearrangeConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Đã duyệt C1 (A1)",
            [Approved2] = "Đã duyệt C2 (A2)",
            [Rejected] = "Từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Sto_StorageRearrange — Lệnh điều chuyển kho.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_StorageRearrange.cs + Const.Main.cs (TblSto_StorageRearrange).
/// </summary>
public class StoStorageRearrange : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số lệnh điều chuyển — khóa nghiệp vụ duy nhất trong Org (Sto_StorageRearrange.StorageRearrangeNo).</summary>
    [Required, MaxLength(60)]
    public string StorageRearrangeNo { get; set; } = "";

    /// <summary>Ghi chú (Sto_StorageRearrange.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày tạo lệnh (Sto_StorageRearrange.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo lệnh (TblSto_StorageRearrange.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái điều chuyển: P / A1 / A2 / R (Sto_StorageRearrange.RearrangeStatus).</summary>
    [MaxLength(10)]
    public string RearrangeStatus { get; set; } = StoStorageRearrangeConst.Status.Pending;

    /// <summary>Ngày duyệt cấp 1 (TblSto_StorageRearrange.ApprovedDate1).</summary>
    public DateTime? ApprovedDate1 { get; set; }

    /// <summary>Người duyệt cấp 1 (TblSto_StorageRearrange.ApprovedBy1).</summary>
    [MaxLength(100)]
    public string? ApprovedBy1 { get; set; }

    /// <summary>Ngày duyệt cấp 2 (TblSto_StorageRearrange.ApprovedDate2).</summary>
    public DateTime? ApprovedDate2 { get; set; }

    /// <summary>Người duyệt cấp 2 (TblSto_StorageRearrange.ApprovedBy2).</summary>
    [MaxLength(100)]
    public string? ApprovedBy2 { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_StorageRearrange.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_StorageRearrange.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<StoStorageRearrangeDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Sto_StorageRearrangeDetail — Chi tiết xe trong lệnh điều chuyển kho.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_StorageRearrangeDetail.cs + Const.Main.cs (TblSto_StorageRearrangeDetail).
/// </summary>
public class StoStorageRearrangeDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int StoStorageRearrangeId { get; set; }
    [JsonIgnore]
    public StoStorageRearrange? Header { get; set; }

    /// <summary>Số lệnh điều chuyển (Sto_StorageRearrangeDetail.StorageRearrangeNo).</summary>
    [Required, MaxLength(60)]
    public string StorageRearrangeNo { get; set; } = "";

    /// <summary>Số khung VIN (Sto_StorageRearrangeDetail.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Kho xuất (Sto_StorageRearrangeDetail.StorageCodeFrom).</summary>
    [MaxLength(50)]
    public string? StorageCodeFrom { get; set; }

    /// <summary>Kho đến (Sto_StorageRearrangeDetail.StorageCodeTo).</summary>
    [Required, MaxLength(50)]
    public string StorageCodeTo { get; set; } = "";

    /// <summary>Ngày vận tải dự kiến (Sto_StorageRearrangeDetail.ExpectedStartDate).</summary>
    public DateTime? ExpectedStartDate { get; set; }

    /// <summary>Ngày giao xe dự kiến (Sto_StorageRearrangeDetail.ExpectedEndDate).</summary>
    public DateTime? ExpectedEndDate { get; set; }

    /// <summary>Ghi chú (Sto_StorageRearrangeDetail.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Mã model (Sto_StorageRearrangeDetail.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Mã màu (Sto_StorageRearrangeDetail.ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu tiếng Việt (Sto_StorageRearrangeDetail.Color_Name_TV).</summary>
    [MaxLength(150)]
    public string? Color_Name_TV { get; set; }

    /// <summary>Số máy (Sto_StorageRearrangeDetail.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Mã spec (Sto_StorageRearrangeDetail.SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Đặc tả xe (Sto_StorageRearrangeDetail.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã spec thực tế (Sto_StorageRearrangeDetail.ActualSpec).</summary>
    [MaxLength(50)]
    public string? ActualSpec { get; set; }

    /// <summary>Đặc tả xe thực tế (Sto_StorageRearrangeDetail.AC_SpecDescription).</summary>
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Số Serial (Sto_StorageRearrangeDetail.SerialNo).</summary>
    [MaxLength(60)]
    public string? SerialNo { get; set; }

    /// <summary>Ngày xuất kho (Sto_StorageRearrangeDetail.RearrangeOutDate).</summary>
    public DateTime? RearrangeOutDate { get; set; }

    /// <summary>Ngày nhận xe (Sto_StorageRearrangeDetail.RearrangeEndDate).</summary>
    public DateTime? RearrangeEndDate { get; set; }

    /// <summary>Trạng thái chi tiết: P / A1 / A2 / R (TblSto_StorageRearrangeDetail.RearrangeDtlStatus).</summary>
    [MaxLength(10)]
    public string RearrangeDtlStatus { get; set; } = StoStorageRearrangeConst.Status.Pending;

    /// <summary>Ngày xác nhận (TblSto_StorageRearrangeDetail.ConfirmDate).</summary>
    public DateTime? ConfirmDate { get; set; }

    /// <summary>Người xác nhận (TblSto_StorageRearrangeDetail.ConfirmBy).</summary>
    [MaxLength(100)]
    public string? ConfirmBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_StorageRearrangeDetail.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_StorageRearrangeDetail.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
