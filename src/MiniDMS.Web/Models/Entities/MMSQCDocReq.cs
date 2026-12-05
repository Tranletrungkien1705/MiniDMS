using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái và loại giao hồ sơ cho cụm MMS_QC_DocReq — port 1:1 từ 2023.3.DMS.Sales.
/// </summary>
public static class MMSQCDocReqConst
{
    public static class Status
    {
        public const string Pending = "P";    // Chờ duyệt
        public const string Approved = "A";   // Đã duyệt
        public const string Cancel = "C";     // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? code)
            => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var val) ? val : (code ?? "");
    }

    public static class DocDeliverType
    {
        public const string Normal = "NORMAL";
        public const string Express = "EXPRESS";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Normal] = "Giao thường (NORMAL)",
            [Express] = "Giao gấp (EXPRESS)"
        };
    }
}

/// <summary>
/// Thực thể MMS_QC_DocReq — Đề nghị giao hồ sơ QC từ nhà máy MMS.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16916-16929 (TblQC_DocReq)
/// - MMS_QC_DocReq.cs:9-18
/// - MMSQCDocReqController.cs &amp; MMS.cs
/// Tổng: 11 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class MMSQCDocReq : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị giao hồ sơ QC — khóa duy nhất trong Org (TblQC_DocReq.DocReqNo :16918).</summary>
    [Required, MaxLength(60)]
    public string DocReqNo { get; set; } = "";

    /// <summary>Thời điểm tạo đề nghị (TblQC_DocReq.CreateDTime :16919).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đề nghị (TblQC_DocReq.CreateBy :16920).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Trạng thái đề nghị: P / A / C (TblQC_DocReq.DocReqStatus :16924).</summary>
    [Required, MaxLength(10)]
    public string DocReqStatus { get; set; } = MMSQCDocReqConst.Status.Pending;

    /// <summary>Thời điểm duyệt đề nghị (TblQC_DocReq.ApprDTime :16921).</summary>
    public DateTime? ApprDTime { get; set; }

    /// <summary>Người duyệt đề nghị (TblQC_DocReq.ApprBy :16922).</summary>
    [MaxLength(100)]
    public string? ApprBy { get; set; }

    /// <summary>Ghi chú đề nghị (TblQC_DocReq.Remark :16923).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật cuối (TblQC_DocReq.LUDTime :16927).</summary>
    public DateTime? LUDTime { get; set; }

    /// <summary>Người cập nhật cuối (TblQC_DocReq.LUBy :16928).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm ghi nhận hệ thống (TblQC_DocReq.LogLUDTime :16925).</summary>
    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người ghi nhận hệ thống (TblQC_DocReq.LogLUBy :16926).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<MMSQCDocReqDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể MMS_QC_DocReqDtl — Chi tiết VIN trong Đề nghị giao hồ sơ QC.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16931-16967 (TblQC_DocReqDtl)
/// - MMS_QC_DocReqDtl.cs:9-38
/// Tổng: 30 cột nghiệp vụ + Id, OrgId, MMSQCDocReqId.
/// </summary>
public class MMSQCDocReqDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MMSQCDocReqId { get; set; }

    [JsonIgnore]
    public MMSQCDocReq? Header { get; set; }

    /// <summary>Số đề nghị giao HS tham chiếu master (TblQC_DocReqDtl.DocReqNo :16933).</summary>
    [Required, MaxLength(60)]
    public string DocReqNo { get; set; } = "";

    /// <summary>Số khung VIN (TblQC_DocReqDtl.VIN :16934).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Số VIN thực tế sau đối chiếu (TblQC_DocReqDtl.VinReal :16935).</summary>
    [MaxLength(50)]
    public string? VINReal { get; set; }

    /// <summary>Loại giao hồ sơ: NORMAL / EXPRESS (TblQC_DocReqDtl.DocDeliverTypeCode :16936).</summary>
    [MaxLength(30)]
    public string? DocDeliverTypeCode { get; set; } = MMSQCDocReqConst.DocDeliverType.Normal;

    /// <summary>Thời điểm tạo chi tiết (TblQC_DocReqDtl.CreateDTime :16937).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo chi tiết (TblQC_DocReqDtl.CreateBy :16938).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm duyệt chi tiết (TblQC_DocReqDtl.ApprDTime :16939).</summary>
    public DateTime? ApprDTime { get; set; }

    /// <summary>Người duyệt chi tiết (TblQC_DocReqDtl.ApprBy :16940).</summary>
    [MaxLength(100)]
    public string? ApprBy { get; set; }

    /// <summary>Ghi chú chi tiết (TblQC_DocReqDtl.Remark :16941).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Trạng thái chi tiết: P / A / C (TblQC_DocReqDtl.DocReqDtlStatus :16942).</summary>
    [Required, MaxLength(10)]
    public string DocReqDtlStatus { get; set; } = MMSQCDocReqConst.Status.Pending;

    /// <summary>Mã dòng xe từ Mnf_VIN (TblQC_DocReqDtl.Mv_ModelCode :16951).</summary>
    [MaxLength(50)]
    public string? Mv_ModelCode { get; set; }

    /// <summary>Mã đặc tả xe từ Mnf_VIN (TblQC_DocReqDtl.Mv_SpecCode :16948).</summary>
    [MaxLength(60)]
    public string? Mv_SpecCode { get; set; }

    /// <summary>Mã màu xe từ Mnf_VIN (TblQC_DocReqDtl.Mv_ColorCode :16952).</summary>
    [MaxLength(50)]
    public string? Mv_ColorCode { get; set; }

    /// <summary>Số máy từ Mnf_VIN (TblQC_DocReqDtl.Mv_EngineNo :16953).</summary>
    [MaxLength(60)]
    public string? Mv_EngineNo { get; set; }

    /// <summary>Số nguồn gốc từ Mnf_VIN (TblQC_DocReqDtl.Mv_OriginNo :16966).</summary>
    [MaxLength(60)]
    public string? Mv_OriginNo { get; set; }

    /// <summary>Số PXX từ Mnf_VIN (TblQC_DocReqDtl.Mv_FGFormNo :16957).</summary>
    [MaxLength(60)]
    public string? Mv_FGFormNo { get; set; }

    /// <summary>Ngày cấp PXX từ Mnf_VIN (TblQC_DocReqDtl.Mv_FGFormDate :16958).</summary>
    public DateTime? Mv_FGFormDate { get; set; }

    /// <summary>Số GCN chất lượng (TblQC_DocReqDtl.Mv_QCNo :16962).</summary>
    [MaxLength(60)]
    public string? Mv_QCNo { get; set; }

    /// <summary>Ngày cấp GCN (TblQC_DocReqDtl.Mv_IssueDate :16963).</summary>
    public DateTime? Mv_IssuedDate { get; set; }

    /// <summary>Số tờ khai BLK (TblQC_DocReqDtl.Mv_ClearanceFormNo :16959).</summary>
    [MaxLength(60)]
    public string? Mv_ClearanceFormNo { get; set; }

    /// <summary>Ngày tờ khai BLK (TblQC_DocReqDtl.Mv_ClearanceFormDate :16960).</summary>
    public DateTime? Mv_ClearanceFormDate { get; set; }

    /// <summary>Ngày PDI từ Mnf_VIN (TblQC_DocReqDtl.Mv_PDIDate :16964).</summary>
    public DateTime? Mv_PDIDate { get; set; }

    /// <summary>Số đơn hàng sản xuất (TblQC_DocReqDtl.Mv_OrderNo :16955).</summary>
    [MaxLength(60)]
    public string? Mv_OrderNo { get; set; }

    /// <summary>Tháng đặt hàng sản xuất (TblQC_DocReqDtl.Mv_OrdMonth :16956).</summary>
    [MaxLength(20)]
    public string? Mv_OrdMonth { get; set; }

    /// <summary>Mô tả đặc tả xe (TblQC_DocReqDtl.SpecDescription :16950).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Tên màu xe tiếng Việt (TblQC_DocReqDtl.Vin_Color_VN_Combined :16954).</summary>
    [MaxLength(150)]
    public string? Vin_Color_VN_Combined { get; set; }

    /// <summary>VIN thực tế từ Mnf_VIN (TblQC_DocReqDtl.Mv_VinReal :16947).</summary>
    [MaxLength(50)]
    public string? Mv_VinReal { get; set; }

    /// <summary>Cờ đã đổi số PXX (TblQC_DocReqDtl.Mv_FlagChangedFGFormNo :16961).</summary>
    [MaxLength(5)]
    public string? Mv_FlagChangedFGFormNo { get; set; }

    /// <summary>Trạng thái sẵn sàng giao hồ sơ (TblQC_DocReqDtl.Mv_AvailDocStatus :16965).</summary>
    [MaxLength(10)]
    public string? Mv_AvailDocStatus { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblQC_DocReqDtl.LogLUDTime :16943).</summary>
    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblQC_DocReqDtl.LogLUBy :16944).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
