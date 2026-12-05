using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Sto_CBReq — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class StoCBReqConst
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
            [Rejected] = "Từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Sto_CBReq — Yêu cầu đóng thùng (Chuyển bãi đóng thùng).
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_CBReq.cs + Const.Main.cs (TblSto_CBReq).
/// </summary>
public class StoCBReq : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số yêu cầu đóng thùng — khóa nghiệp vụ duy nhất trong Org (Sto_CBReq.CBReqNo).</summary>
    [Required, MaxLength(60)]
    public string CBReqNo { get; set; } = "";

    /// <summary>Ngày tạo yêu cầu (Sto_CBReq.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo yêu cầu (TblSto_CBReq.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái yêu cầu: P / A / R (Sto_CBReq.CBReqStatus).</summary>
    [MaxLength(10)]
    public string CBReqStatus { get; set; } = StoCBReqConst.Status.Pending;

    /// <summary>Ngày duyệt (TblSto_CBReq.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt (TblSto_CBReq.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ghi chú (Sto_CBReq.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_CBReq.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_CBReq.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<StoCBReqDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Sto_CBReqDetail — Chi tiết xe trong yêu cầu đóng thùng.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_CBReqDetail.cs + Const.Main.cs (TblSto_CBReqDetail).
/// </summary>
public class StoCBReqDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int StoCBReqId { get; set; }
    [JsonIgnore]
    public StoCBReq? Header { get; set; }

    /// <summary>Số yêu cầu đóng thùng (Sto_CBReqDetail.CBReqNo).</summary>
    [Required, MaxLength(60)]
    public string CBReqNo { get; set; } = "";

    /// <summary>Số khung VIN (Sto_CBReqDetail.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã model (Sto_CBReqDetail.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Mã spec (Sto_CBReqDetail.SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Đặc tả xe (Sto_CBReqDetail.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã spec thực tế (Sto_CBReqDetail.ActualSpec).</summary>
    [MaxLength(50)]
    public string? ActualSpec { get; set; }

    /// <summary>Đặc tả xe thực tế (Sto_CBReqDetail.AC_SpecDescription).</summary>
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Số Serial (Sto_CBReqDetail.SerialNo).</summary>
    [MaxLength(60)]
    public string? SerialNo { get; set; }

    /// <summary>Số máy (Sto_CBReqDetail.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Mã màu (Sto_CBReqDetail.ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu tiếng Việt (Sto_CBReqDetail.Color_Name_TV).</summary>
    [MaxLength(150)]
    public string? Color_Name_TV { get; set; }

    /// <summary>Mã màu ngoại thất (Sto_CBReqDetail.ColorExtCode).</summary>
    [MaxLength(50)]
    public string? ColorExtCode { get; set; }

    /// <summary>Tên màu ngoại thất (Sto_CBReqDetail.ColorExtNameVN).</summary>
    [MaxLength(150)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Kho xuất (Sto_CBReqDetail.StorageCodeFrom).</summary>
    [MaxLength(50)]
    public string? StorageCodeFrom { get; set; }

    /// <summary>Kho đến (Sto_CBReqDetail.StorageCodeTo).</summary>
    [Required, MaxLength(50)]
    public string StorageCodeTo { get; set; } = "";

    /// <summary>Nơi đến (Sto_CBReqDetail.StorageNameTo).</summary>
    [MaxLength(200)]
    public string? StorageNameTo { get; set; }

    /// <summary>Trạng thái đóng thùng (Sto_CBReqDetail.CVTypeCB).</summary>
    [MaxLength(20)]
    public string? CVTypeCB { get; set; }

    /// <summary>Loại thùng (Sto_CBReqDetail.LoaiThung).</summary>
    [MaxLength(50)]
    public string? LoaiThung { get; set; }

    /// <summary>Ngày xuất kho đóng thùng (Sto_CBReqDetail.RearCBOutDate).</summary>
    public DateTime? RearCBOutDate { get; set; }

    /// <summary>Ngày nhận xe đóng thùng (Sto_CBReqDetail.RearCBEndDate).</summary>
    public DateTime? RearCBEndDate { get; set; }

    /// <summary>Trạng thái chi tiết: P / A / R (TblSto_CBReqDetail.CBReqDtlStatus).</summary>
    [MaxLength(10)]
    public string CBReqDtlStatus { get; set; } = StoCBReqConst.Status.Pending;

    /// <summary>Ghi chú (Sto_CBReqDetail.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_CBReqDetail.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_CBReqDetail.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
