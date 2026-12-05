using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Pmt_GrtClaimExt — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs GrtClaimExtStatus).
/// </summary>
public static class PmtGrtClaimExtConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt/ký (A)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Pmt_GrtClaimExt — Công văn đề nghị gia hạn bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Pmt_GrtClaimExt.cs + Const.Main.cs (TblPmt_GrtClaimExt).
/// </summary>
public class PmtGrtClaimExt : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số công văn gia hạn — khóa nghiệp vụ duy nhất trong Org (Pmt_GrtClaimExt.GrtClaimExtNo).</summary>
    [Required, MaxLength(60)]
    public string GrtClaimExtNo { get; set; } = "";

    /// <summary>Ngày tạo công văn (Pmt_GrtClaimExt.CreatedDateTime).</summary>
    public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (TblPmt_GrtClaimExt.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Mã đại lý (Pmt_GrtClaimExt.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Pmt_GrtClaimExt.MD_DealerName).</summary>
    [MaxLength(200)]
    public string? MD_DealerName { get; set; }

    /// <summary>Số ngày đề nghị gia hạn (Pmt_GrtClaimExt.NumberOfGuaranteeExt).</summary>
    public int NumberOfGuaranteeExt { get; set; }

    /// <summary>Số lượng xe đề nghị gia hạn (Pmt_GrtClaimExt.TotalCarId_NoStart).</summary>
    public int TotalCarId_NoStart { get; set; }

    /// <summary>Ngày ký công văn (Pmt_GrtClaimExt.SignDateTime).</summary>
    public DateTime? SignDateTime { get; set; }

    /// <summary>Người ký (TblPmt_GrtClaimExt.SignBy).</summary>
    [MaxLength(100)]
    public string? SignBy { get; set; }

    /// <summary>Trạng thái công văn gia hạn: P / A / C (Pmt_GrtClaimExt.GrtClaimExtStatus).</summary>
    [MaxLength(10)]
    public string GrtClaimExtStatus { get; set; } = PmtGrtClaimExtConst.Status.Pending;

    /// <summary>Tên file ký CV (Pmt_GrtClaimExt.FileName).</summary>
    [MaxLength(250)]
    public string? FileName { get; set; }

    /// <summary>File ký đã lưu (TblPmt_GrtClaimExt.FileSigned).</summary>
    [MaxLength(500)]
    public string? FileSigned { get; set; }

    /// <summary>Link file khớp ELB (Pmt_GrtClaimExt.FileUrl).</summary>
    [MaxLength(500)]
    public string? FileUrl { get; set; }

    /// <summary>Ghi chú (Pmt_GrtClaimExt.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Pháp nhân: 1=HTC, 2=HTV (Pmt_GrtClaimExt.FlagisHTC).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Tên pháp nhân HTC/HTV (Pmt_GrtClaimExt.FlagisHTCName).</summary>
    [MaxLength(50)]
    public string? FlagisHTCName { get; set; }

    /// <summary>ID file đính kèm (Pmt_GrtClaimExt.FileId).</summary>
    [MaxLength(100)]
    public string? FileId { get; set; }

    /// <summary>Loại file (Pmt_GrtClaimExt.FileType).</summary>
    [MaxLength(50)]
    public string? FileType { get; set; }

    /// <summary>Tên đầy đủ file (Pmt_GrtClaimExt.FileFullName).</summary>
    [MaxLength(250)]
    public string? FileFullName { get; set; }

    /// <summary>Đường dẫn file server (Pmt_GrtClaimExt.FileUrlFS).</summary>
    [MaxLength(500)]
    public string? FileUrlFS { get; set; }

    /// <summary>Ngày hủy (TblPmt_GrtClaimExt.CancelDateTime).</summary>
    public DateTime? CancelDateTime { get; set; }

    /// <summary>Người hủy (TblPmt_GrtClaimExt.CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Thời điểm cập nhật nghiệp vụ (TblPmt_GrtClaimExt.LUDateTime).</summary>
    public DateTime? LUDateTime { get; set; }

    /// <summary>Người cập nhật nghiệp vụ (TblPmt_GrtClaimExt.LUBy).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblPmt_GrtClaimExt.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblPmt_GrtClaimExt.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtGrtClaimExtDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Pmt_GrtClaimExtDtl — Chi tiết xe trong công văn gia hạn bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Pmt_GrtClaimExtDtl.cs + Const.Main.cs (TblPmt_GrtClaimExtDtl).
/// </summary>
public class PmtGrtClaimExtDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtGrtClaimExtId { get; set; }
    [JsonIgnore]
    public PmtGrtClaimExt? Header { get; set; }

    /// <summary>Số công văn gia hạn (Pmt_GrtClaimExtDtl.GrtClaimExtNo).</summary>
    [Required, MaxLength(60)]
    public string GrtClaimExtNo { get; set; } = "";

    /// <summary>Mã xe (Pmt_GrtClaimExtDtl.CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN (Pmt_GrtClaimExtDtl.VIN).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mã model (Pmt_GrtClaimExtDtl.CC_ModelCode).</summary>
    [MaxLength(50)]
    public string? CC_ModelCode { get; set; }

    /// <summary>Mã spec (Pmt_GrtClaimExtDtl.MCS_SpecCode).</summary>
    [MaxLength(50)]
    public string? MCS_SpecCode { get; set; }

    /// <summary>Đặc tả xe (Pmt_GrtClaimExtDtl.MCS_SpecDescription).</summary>
    [MaxLength(200)]
    public string? MCS_SpecDescription { get; set; }

    /// <summary>Mã màu (TblPmt_GrtClaimExtDtl.ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Số đơn hàng (Pmt_GrtClaimExtDtl.CC_SOCode).</summary>
    [MaxLength(60)]
    public string? CC_SOCode { get; set; }

    /// <summary>Số bảo lãnh (Pmt_GrtClaimExtDtl.GuaranteeNo).</summary>
    [MaxLength(60)]
    public string? GuaranteeNo { get; set; }

    /// <summary>Số bảo lãnh ngân hàng (Pmt_GrtClaimExtDtl.PG_BankGuaranteeNo).</summary>
    [MaxLength(80)]
    public string? PG_BankGuaranteeNo { get; set; }

    /// <summary>Tên ngân hàng bảo lãnh (Pmt_GrtClaimExtDtl.MB_Guarentee_BankName).</summary>
    [MaxLength(200)]
    public string? MB_Guarentee_BankName { get; set; }

    /// <summary>Mã ngân hàng bảo lãnh (TblPmt_GrtClaimExtDtl.GrtBankCode).</summary>
    [MaxLength(50)]
    public string? GrtBankCode { get; set; }

    /// <summary>Mã ngân hàng giám sát (TblPmt_GrtClaimExtDtl.MonitorBankCode).</summary>
    [MaxLength(50)]
    public string? MonitorBankCode { get; set; }

    /// <summary>Loại BL/LC (Pmt_GrtClaimExtDtl.PG_GuaranteeType).</summary>
    [MaxLength(30)]
    public string? PG_GuaranteeType { get; set; }

    /// <summary>Ngày mở bảo lãnh (Pmt_GrtClaimExtDtl.PG_DateOpen).</summary>
    public DateTime? PG_DateOpen { get; set; }

    /// <summary>Ngày hết hạn bảo lãnh (Pmt_GrtClaimExtDtl.GRTDateExpired).</summary>
    public DateTime? GRTDateExpired { get; set; }

    /// <summary>Ngày hiệu lực (Pmt_GrtClaimExtDtl.GRTDateStart).</summary>
    public DateTime? GRTDateStart { get; set; }

    /// <summary>Ngày giao giấy tờ (TblPmt_GrtClaimExtDtl.DocDeliveryReqDate).</summary>
    public DateTime? DocDeliveryReqDate { get; set; }

    /// <summary>% Bảo lãnh (Pmt_GrtClaimExtDtl.Grt_Percent).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Grt_Percent { get; set; }

    /// <summary>Giá trị bảo lãnh (Pmt_GrtClaimExtDtl.PGD_GuaranteeValue).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PGD_GuaranteeValue { get; set; }

    /// <summary>Giá trị bảo lãnh gốc (Pmt_GrtClaimExtDtl.PMGD_GuaranteeValueOrg).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMGD_GuaranteeValueOrg { get; set; }

    /// <summary>Giá xe thực tế (Pmt_GrtClaimExtDtl.CC_UnitPriceActual).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal CC_UnitPriceActual { get; set; }

    /// <summary>Ngày hết hạn thanh toán (Pmt_GrtClaimExtDtl.PG_DateEnd).</summary>
    public DateTime? PG_DateEnd { get; set; }

    /// <summary>Số hợp đồng đại lý (Pmt_GrtClaimExtDtl.D4CTDC_DlrCtrNo).</summary>
    [MaxLength(60)]
    public string? D4CTDC_DlrCtrNo { get; set; }

    /// <summary>Cờ hợp đồng điện tử DMS 4.0 (Pmt_GrtClaimExtDtl.CC_FlagDealerContractDMS40).</summary>
    [MaxLength(5)]
    public string? CC_FlagDealerContractDMS40 { get; set; }

    /// <summary>Số BBBG (Pmt_GrtClaimExtDtl.CTMD_TransportMinutesNo).</summary>
    [MaxLength(60)]
    public string? CTMD_TransportMinutesNo { get; set; }

    /// <summary>Trạng thái chi tiết: P / A / C (Pmt_GrtClaimExtDtl.GrtClaimExtStatusDtl).</summary>
    [MaxLength(10)]
    public string GrtClaimExtStatusDtl { get; set; } = PmtGrtClaimExtConst.Status.Pending;

    /// <summary>Thời điểm cập nhật hệ thống (TblPmt_GrtClaimExtDtl.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblPmt_GrtClaimExtDtl.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
