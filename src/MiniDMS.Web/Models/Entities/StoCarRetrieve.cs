using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Sto_CarRetrieve — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class StoCarRetrieveConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Rejected = "R";
        public const string Finished = "F";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Rejected] = "Từ chối (R)",
            [Finished] = "Hoàn thành (F)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Sto_CarRetrieve — Lệnh thu hồi xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_CarRetrieve.cs + Const.Main.cs (TblSto_CarRetrieve).
/// </summary>
public class StoCarRetrieve : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số lệnh thu hồi — khóa nghiệp vụ duy nhất trong Org (Sto_CarRetrieve.RetrieveOrderNo).</summary>
    [Required, MaxLength(60)]
    public string RetrieveOrderNo { get; set; } = "";

    /// <summary>Mã đại lý (Sto_CarRetrieve.DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Tên đại lý (Sto_CarRetrieve.md_DealerName).</summary>
    [MaxLength(200)]
    public string? md_DealerName { get; set; }

    /// <summary>Ngày tạo lệnh (Sto_CarRetrieve.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo lệnh (Sto_CarRetrieve.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái lệnh: P / A / R / F (Sto_CarRetrieve.RetrieveStatus).</summary>
    [MaxLength(10)]
    public string RetrieveStatus { get; set; } = StoCarRetrieveConst.Status.Pending;

    /// <summary>Ngày duyệt lệnh (Sto_CarRetrieve.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt lệnh (Sto_CarRetrieve.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ghi chú (Sto_CarRetrieve.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_CarRetrieve.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_CarRetrieve.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<StoCarRetrieveDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Sto_CarRetrieveDetail — Chi tiết xe trong lệnh thu hồi xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Sto_CarRetrieveDetail.cs + Const.Main.cs (TblSto_CarRetrieveDetail).
/// </summary>
public class StoCarRetrieveDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int StoCarRetrieveId { get; set; }
    [JsonIgnore]
    public StoCarRetrieve? Header { get; set; }

    /// <summary>Số lệnh thu hồi (Sto_CarRetrieveDetail.RetrieveOrderNo).</summary>
    [Required, MaxLength(60)]
    public string RetrieveOrderNo { get; set; } = "";

    /// <summary>Mã xe (Sto_CarRetrieveDetail.CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số lệnh xuất xe (Sto_CarRetrieveDetail.DeliveryOrderNo).</summary>
    [MaxLength(60)]
    public string? DeliveryOrderNo { get; set; }

    /// <summary>Mã kho thu hồi (Sto_CarRetrieveDetail.StorageCode).</summary>
    [MaxLength(50)]
    public string? StorageCode { get; set; }

    /// <summary>Số khung VIN (Sto_CarRetrieveDetail.VIN).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mã đại lý (Sto_CarRetrieveDetail.DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Ngày xuất thu hồi (Sto_CarRetrieveDetail.RetrieveOutDate).</summary>
    public DateTime? RetrieveOutDate { get; set; }

    /// <summary>Ngày nhận xe thu hồi thực tế (Sto_CarRetrieveDetail.RetrieveEndDate).</summary>
    public DateTime? RetrieveEndDate { get; set; }

    /// <summary>Ghi chú (Sto_CarRetrieveDetail.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày dự kiến bắt đầu (Sto_CarRetrieveDetail.ExpectedStartDate).</summary>
    public DateTime? ExpectedStartDate { get; set; }

    /// <summary>Ngày dự kiến kết thúc (Sto_CarRetrieveDetail.ExpectedEndDate).</summary>
    public DateTime? ExpectedEndDate { get; set; }

    /// <summary>Trạng thái chi tiết: P / A / R / F (Sto_CarRetrieveDetail.RetrieveDtlStatus).</summary>
    [MaxLength(10)]
    public string RetrieveDtlStatus { get; set; } = StoCarRetrieveConst.Status.Pending;

    /// <summary>Số LXX gần nhất (Sto_CarRetrieveDetail.LastDeliveryOrderNo).</summary>
    [MaxLength(60)]
    public string? LastDeliveryOrderNo { get; set; }

    /// <summary>Kho xuất tương ứng (Sto_CarRetrieveDetail.LastStorageCode).</summary>
    [MaxLength(50)]
    public string? LastStorageCode { get; set; }

    /// <summary>Ngày xuất tương ứng (Sto_CarRetrieveDetail.LastDeliveryOutDate).</summary>
    public DateTime? LastDeliveryOutDate { get; set; }

    /// <summary>Cờ xe sắp hủy (Sto_CarRetrieveDetail.FlagEarlyCancel).</summary>
    [MaxLength(5)]
    public string? FlagEarlyCancel { get; set; }

    /// <summary>Số máy (Sto_CarRetrieveDetail.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Mã model (Sto_CarRetrieveDetail.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Tên màu ngoại thất tiếng Việt (Sto_CarRetrieveDetail.ColorExtNameVn).</summary>
    [MaxLength(150)]
    public string? ColorExtNameVn { get; set; }

    /// <summary>Số đơn hàng (Sto_CarRetrieveDetail.SOCode).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Đặc tả xe (Sto_CarRetrieveDetail.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mô tả spec thực tế (Sto_CarRetrieveDetail.AC_SpecDescription).</summary>
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_CarRetrieveDetail.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_CarRetrieveDetail.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
