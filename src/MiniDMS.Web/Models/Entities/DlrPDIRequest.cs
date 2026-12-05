using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Dlr_PDIRequest — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class DlrPDIRequestConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Dlr_PDIRequest — Yêu cầu kiểm tra PDI trước giao xe đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_PDIRequest.cs + Const.Main.cs (TblDlr_PDIRequest).
/// </summary>
public class DlrPDIRequest : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số yêu cầu PDI — khóa nghiệp vụ duy nhất trong Org (Dlr_PDIRequest.DlrPDIReqNo).</summary>
    [Required, MaxLength(60)]
    public string DlrPDIReqNo { get; set; } = "";

    /// <summary>Mã đại lý (Dlr_PDIRequest.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Cờ lắp phụ kiện: 1 / 0 (Dlr_PDIRequest.FlagAccessory).</summary>
    [MaxLength(5)]
    public string FlagAccessory { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Nội dung ghi chú (Dlr_PDIRequest.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày tạo yêu cầu (Dlr_PDIRequest.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (Dlr_PDIRequest.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt (Dlr_PDIRequest.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt (TblDlr_PDIRequest.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Trạng thái yêu cầu PDI: P / A (Dlr_PDIRequest.DlrPDIReqStatus).</summary>
    [MaxLength(10)]
    public string DlrPDIReqStatus { get; set; } = DlrPDIRequestConst.Status.Pending;

    /// <summary>Thời điểm cập nhật hệ thống (TblDlr_PDIRequest.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblDlr_PDIRequest.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<DlrPDIRequestDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Dlr_PDIRequestDtl — Chi tiết xe yêu cầu PDI.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_PDIRequestDtl.cs + Const.Main.cs (TblDlr_PDIRequestDtl).
/// </summary>
public class DlrPDIRequestDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int DlrPDIRequestId { get; set; }
    [JsonIgnore]
    public DlrPDIRequest? Header { get; set; }

    /// <summary>Số yêu cầu PDI (Dlr_PDIRequestDtl.DlrPDIReqNo).</summary>
    [Required, MaxLength(60)]
    public string DlrPDIReqNo { get; set; } = "";

    /// <summary>Số khung VIN (Dlr_PDIRequestDtl.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã model (Dlr_PDIRequestDtl.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Tên model (Dlr_PDIRequestDtl.ModelName).</summary>
    [MaxLength(200)]
    public string? ModelName { get; set; }

    /// <summary>Mã spec (Dlr_PDIRequestDtl.SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Tên spec (Dlr_PDIRequestDtl.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Tên màu tiếng Việt (Dlr_PDIRequestDtl.Color_VN_Combined).</summary>
    [MaxLength(150)]
    public string? Color_VN_Combined { get; set; }

    /// <summary>Ngày giao xe dự kiến (Dlr_PDIRequestDtl.DlvExpectedDate).</summary>
    public DateTime? DlvExpectedDate { get; set; }

    /// <summary>Ngày giao xe dự kiến từ HĐĐL (Dlr_PDIRequestDtl.DCDDlvExpectedDate).</summary>
    public DateTime? DCDDlvExpectedDate { get; set; }

    /// <summary>Số hợp đồng bán lẻ (Dlr_PDIRequestDtl.DlrContractNo).</summary>
    [MaxLength(60)]
    public string? DlrContractNo { get; set; }

    /// <summary>Số hợp đồng (cột hợp đồng nguồn) (Dlr_PDIRequestDtl.DCDDlrContractNo).</summary>
    [MaxLength(60)]
    public string? DCDDlrContractNo { get; set; }

    /// <summary>CarId hợp đồng (Dlr_PDIRequestDtl.CtrCarId).</summary>
    [MaxLength(50)]
    public string? CtrCarId { get; set; }

    /// <summary>Tên khách hàng (Dlr_PDIRequestDtl.DDCFullName).</summary>
    [MaxLength(200)]
    public string? DDCFullName { get; set; }

    /// <summary>Số báo giá PDI (Dlr_PDIRequestDtl.RONo).</summary>
    [MaxLength(60)]
    public string? RONo { get; set; }

    /// <summary>Ngày tạo báo giá PDI (Dlr_PDIRequestDtl.ROCreatedDate).</summary>
    public DateTime? ROCreatedDate { get; set; }

    /// <summary>Trạng thái báo giá PDI (Dlr_PDIRequestDtl.ROStatus).</summary>
    [MaxLength(20)]
    public string? ROStatus { get; set; }

    /// <summary>Ngày kết thúc báo giá PDI (Dlr_PDIRequestDtl.ROFinishedDate).</summary>
    public DateTime? ROFinishedDate { get; set; }

    /// <summary>Số giao dịch bán lẻ (Dlr_PDIRequestDtl.DealNo).</summary>
    [MaxLength(60)]
    public string? DealNo { get; set; }

    /// <summary>Ngày giao dịch bán lẻ (Dlr_PDIRequestDtl.DealDate).</summary>
    public DateTime? DealDate { get; set; }

    /// <summary>Trạng thái chi tiết PDI: P / A (TblDlr_PDIRequestDtl.DlrPDIReqDtlStatus).</summary>
    [MaxLength(10)]
    public string DlrPDIReqDtlStatus { get; set; } = DlrPDIRequestConst.Status.Pending;

    /// <summary>Thời điểm cập nhật hệ thống (TblDlr_PDIRequestDtl.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblDlr_PDIRequestDtl.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
