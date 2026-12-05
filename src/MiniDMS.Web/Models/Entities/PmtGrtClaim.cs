using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Pmt_GrtClaim — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class PmtGrtClaimConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt/ký (A)",
            [Cancel] = "Đã hủy (C)",
            [Rejected] = "Đã từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class TypeCode
    {
        public const string DN = "DN";
        public const string YC = "YC";
    }
}

/// <summary>
/// Thực thể Pmt_GrtClaim — Công văn yêu cầu thanh toán bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Pmt_GrtClaim.cs + Const.Main.cs (TblPmt_GrtClaim).
/// </summary>
public class PmtGrtClaim : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số công văn — khóa nghiệp vụ duy nhất trong Org (Pmt_GrtClaim.GrtClaimNo).</summary>
    [Required, MaxLength(60)]
    public string GrtClaimNo { get; set; } = "";

    /// <summary>Ngày tạo công văn (Pmt_GrtClaim.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo công văn (TblPmt_GrtClaim.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Mã đại lý (Pmt_GrtClaim.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Pmt_GrtClaim.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Ngày ký công văn (Pmt_GrtClaim.SignDate).</summary>
    public DateTime? SignDate { get; set; }

    /// <summary>Trạng thái ký: P / A / C / R (Pmt_GrtClaim.SignStatus).</summary>
    [MaxLength(10)]
    public string SignStatus { get; set; } = PmtGrtClaimConst.Status.Pending;

    /// <summary>Tên file ký CV (Pmt_GrtClaim.FileName).</summary>
    [MaxLength(250)]
    public string? FileName { get; set; }

    /// <summary>File ký đã lưu (TblPmt_GrtClaim.FileSigned).</summary>
    [MaxLength(500)]
    public string? FileSigned { get; set; }

    /// <summary>Link file (Pmt_GrtClaim.FileLink).</summary>
    [MaxLength(500)]
    public string? FileLink { get; set; }

    /// <summary>Link file khớp ELB (Pmt_GrtClaim.FileUrl).</summary>
    [MaxLength(500)]
    public string? FileUrl { get; set; }

    /// <summary>Pháp nhân: 1=HTC, 2=HTV (Pmt_GrtClaim.FlagisHTC).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Tên pháp nhân HTC/HTV (Pmt_GrtClaim.FlagisHTCName).</summary>
    [MaxLength(50)]
    public string? FlagisHTCName { get; set; }

    /// <summary>Loại công văn: DN/YC (TblPmt_GrtClaim.GrtClaimTypeCode).</summary>
    [MaxLength(20)]
    public string? GrtClaimTypeCode { get; set; } = PmtGrtClaimConst.TypeCode.DN;

    /// <summary>Ghi chú (Pmt_GrtClaim.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>ID file đính kèm (Pmt_GrtClaim.FileId).</summary>
    [MaxLength(100)]
    public string? FileId { get; set; }

    /// <summary>Loại file (Pmt_GrtClaim.FileType).</summary>
    [MaxLength(50)]
    public string? FileType { get; set; }

    /// <summary>Tên đầy đủ file (Pmt_GrtClaim.FileFullName).</summary>
    [MaxLength(250)]
    public string? FileFullName { get; set; }

    /// <summary>Đường dẫn file server (Pmt_GrtClaim.FileUrlFS).</summary>
    [MaxLength(500)]
    public string? FileUrlFS { get; set; }

    /// <summary>Ngày hủy (TblPmt_GrtClaim.CancelDate).</summary>
    public DateTime? CancelDate { get; set; }

    /// <summary>Người hủy (TblPmt_GrtClaim.CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblPmt_GrtClaim.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblPmt_GrtClaim.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtGrtClaimDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Pmt_GrtClaimDetail — Chi tiết xe trong công văn yêu cầu thanh toán bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Pmt_GrtClaimDetail.cs + Const.Main.cs (TblPmt_GrtClaimDetail).
/// </summary>
public class PmtGrtClaimDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtGrtClaimId { get; set; }
    [JsonIgnore]
    public PmtGrtClaim? Header { get; set; }

    /// <summary>Số công văn (Pmt_GrtClaimDetail.GrtClaimNo).</summary>
    [Required, MaxLength(60)]
    public string GrtClaimNo { get; set; } = "";

    /// <summary>Mã xe (Pmt_GrtClaimDetail.CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN (Pmt_GrtClaimDetail.VIN).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mã model (Pmt_GrtClaimDetail.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Mã spec (Pmt_GrtClaimDetail.SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Đặc tả xe (Pmt_GrtClaimDetail.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu (Pmt_GrtClaimDetail.ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu tiếng Việt (Pmt_GrtClaimDetail.Color_VN).</summary>
    [MaxLength(150)]
    public string? Color_VN { get; set; }

    /// <summary>Số bảo lãnh ngân hàng (Pmt_GrtClaimDetail.BankGuaranteeNo).</summary>
    [MaxLength(80)]
    public string? BankGuaranteeNo { get; set; }

    /// <summary>Ngày mở bảo lãnh (Pmt_GrtClaimDetail.DateOpen).</summary>
    public DateTime? DateOpen { get; set; }

    /// <summary>Số hợp đồng đại lý (Pmt_GrtClaimDetail.DlrCtrNo).</summary>
    [MaxLength(60)]
    public string? DlrCtrNo { get; set; }

    /// <summary>Cờ hợp đồng điện tử DMS 4.0 (Pmt_GrtClaimDetail.FlagDealerContractDMS40).</summary>
    [MaxLength(5)]
    public string? FlagDealerContractDMS40 { get; set; }

    /// <summary>Ngày giao giấy tờ (Pmt_GrtClaimDetail.DateStart).</summary>
    public DateTime? DateStart { get; set; }

    /// <summary>Giá xe thực tế (Pmt_GrtClaimDetail.UnitPriceActual).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>Giá trị bảo lãnh (Pmt_GrtClaimDetail.GuaranteeValue).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal GuaranteeValue { get; set; }

    /// <summary>Ngày hết hạn thanh toán (Pmt_GrtClaimDetail.DateEnd).</summary>
    public DateTime? DateEnd { get; set; }

    /// <summary>Tên ngân hàng bảo lãnh (Pmt_GrtClaimDetail.BankName).</summary>
    [MaxLength(200)]
    public string? BankName { get; set; }

    /// <summary>Ngân hàng giám sát (Pmt_GrtClaimDetail.BankCodeMonitor).</summary>
    [MaxLength(50)]
    public string? BankCodeMonitor { get; set; }

    /// <summary>Trạng thái ký theo VIN: P / A / C / R (Pmt_GrtClaimDetail.VinSignStatus).</summary>
    [MaxLength(10)]
    public string VinSignStatus { get; set; } = PmtGrtClaimConst.Status.Pending;

    /// <summary>Mã đại lý (Pmt_GrtClaimDetail.DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Mã ngân hàng bảo lãnh (Pmt_GrtClaimDetail.PMGBankCode).</summary>
    [MaxLength(50)]
    public string? PMGBankCode { get; set; }

    /// <summary>Pháp nhân của xe (Pmt_GrtClaimDetail.CVFlagisHTC).</summary>
    [MaxLength(5)]
    public string? CVFlagisHTC { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblPmt_GrtClaimDetail.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblPmt_GrtClaimDetail.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
