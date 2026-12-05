using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Car_DocReqTCGList — port 1:1 từ 2023.3.DMS.Sales (CarDocReqTCGListController + DocReq.cs).
/// </summary>
public static class CarDocReqTcgConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Đã duyệt C1 (A1)",
            [Approved2] = "Đã duyệt C2 (A2)",
            [Finished] = "Hoàn thành (F)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public const string TypeCrrDealerTcg = "DEALERTCG";
}

/// <summary>
/// Thực thể Car_DocReqTCGList — Danh sách đề nghị giấy tờ TCG.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:15042-15058 (TblCar_DocReqTCGList) + Car_DocReqTCGList.cs.
/// </summary>
public class CarDocReqTcgList : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị giấy tờ TCG — khóa nghiệp vụ duy nhất trong Org (TblCar_DocReqTCGList.DRTCGListCode :15044).</summary>
    [Required, MaxLength(60)]
    public string DRTCGListCode { get; set; } = "";

    /// <summary>Ngày tạo đề nghị (TblCar_DocReqTCGList.CreatedDate :15045).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đề nghị (TblCar_DocReqTCGList.CreatedBy :15046).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái đề nghị: P / A1 / A2 / F / C (TblCar_DocReqTCGList.DRTCGListStatus :15047).</summary>
    [MaxLength(10)]
    public string DRTCGListStatus { get; set; } = CarDocReqTcgConst.Status.Pending;

    /// <summary>Ngày duyệt cấp 1 (TblCar_DocReqTCGList.ApprovedDate1 :15048).</summary>
    public DateTime? ApprovedDate1 { get; set; }

    /// <summary>Người duyệt cấp 1 (TblCar_DocReqTCGList.ApprovedBy1 :15049).</summary>
    [MaxLength(100)]
    public string? ApprovedBy1 { get; set; }

    /// <summary>Ngày duyệt cấp 2 (TblCar_DocReqTCGList.ApprovedDate2 :15050).</summary>
    public DateTime? ApprovedDate2 { get; set; }

    /// <summary>Người duyệt cấp 2 (TblCar_DocReqTCGList.ApprovedBy2 :15051).</summary>
    [MaxLength(100)]
    public string? ApprovedBy2 { get; set; }

    /// <summary>Ngày hủy (TblCar_DocReqTCGList.CancelDate :15052).</summary>
    public DateTime? CancelDate { get; set; }

    /// <summary>Người hủy (TblCar_DocReqTCGList.CancelBy :15053).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Loại đề nghị CRR (TblCar_DocReqTCGList.TypeCRR :15054).</summary>
    [MaxLength(30)]
    public string TypeCRR { get; set; } = CarDocReqTcgConst.TypeCrrDealerTcg;

    /// <summary>Ghi chú (TblCar_DocReqTCGList.Remark :15055).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblCar_DocReqTCGList.LogLUDateTime :15056).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (TblCar_DocReqTCGList.LogLUBy :15057).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CarDocReqTcgDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Car_DocReqTCGDtl — Chi tiết đề nghị giấy tờ TCG theo từng VIN/CarId.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:15059-15075 (TblCar_DocReqTCGDtl).
/// </summary>
public class CarDocReqTcgDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CarDocReqTcgListId { get; set; }
    [JsonIgnore]
    public CarDocReqTcgList? Header { get; set; }

    /// <summary>Số đề nghị giấy tờ TCG (TblCar_DocReqTCGDtl.DRTCGListCode :15061).</summary>
    [Required, MaxLength(60)]
    public string DRTCGListCode { get; set; } = "";

    /// <summary>Số khung VIN (TblCar_DocReqTCGDtl.VIN :15062).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe (TblCar_DocReqTCGDtl.CarId :15063).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Mã đại lý (TblCar_DocReqTCGDtl.DealerCode :15064).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Trạng thái chi tiết: P / A1 / A2 / F / C (TblCar_DocReqTCGDtl.DRTCGDtlStatus :15065).</summary>
    [MaxLength(10)]
    public string DRTCGDtlStatus { get; set; } = CarDocReqTcgConst.Status.Pending;

    /// <summary>Ngày hủy (TblCar_DocReqTCGDtl.CancelDate :15066).</summary>
    public DateTime? CancelDate { get; set; }

    /// <summary>Người hủy (TblCar_DocReqTCGDtl.CancelBy :15067).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Ghi chú chi tiết (TblCar_DocReqTCGDtl.Remark :15068).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày duyệt cấp 1 (TblCar_DocReqTCGDtl.ApprovedDate1 :15069).</summary>
    public DateTime? ApprovedDate1 { get; set; }

    /// <summary>Người duyệt cấp 1 (TblCar_DocReqTCGDtl.ApprovedBy1 :15070).</summary>
    [MaxLength(100)]
    public string? ApprovedBy1 { get; set; }

    /// <summary>Ngày duyệt cấp 2 (TblCar_DocReqTCGDtl.ApprovedDate2 :15071).</summary>
    public DateTime? ApprovedDate2 { get; set; }

    /// <summary>Người duyệt cấp 2 (TblCar_DocReqTCGDtl.ApprovedBy2 :15072).</summary>
    [MaxLength(100)]
    public string? ApprovedBy2 { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblCar_DocReqTCGDtl.LogLUDateTime :15073).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (TblCar_DocReqTCGDtl.LogLUBy :15074).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
