using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho RD_ReqRedeem — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class RDReqRedeemConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class TypeDMReq
    {
        public const string Direct = "DIRECT";
        public const string Guarantee = "GUARANTEE";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Direct] = "Trực tiếp (DIRECT)",
            [Guarantee] = "Bảo lãnh (GUARANTEE)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể RD_ReqRedeem — Đề nghị giải chấp hồ sơ RD.
/// Port 1:1 từ 2023.3.DMS.Sales: RD_ReqRedeem.cs.
/// </summary>
public class RDReqRedeem : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số ĐN giải chấp — khóa nghiệp vụ duy nhất trong Org (RD_ReqRedeem.ReqDMNo).</summary>
    [Required, MaxLength(60)]
    public string ReqDMNo { get; set; } = "";

    /// <summary>Ghi chú (RD_ReqRedeem.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày tạo ĐN giải chấp (RD_ReqRedeem.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Trạng thái giải chấp: P/A/C (RD_ReqRedeem.DMReqStatus).</summary>
    [MaxLength(10)]
    public string DMReqStatus { get; set; } = RDReqRedeemConst.Status.Pending;

    /// <summary>Người tạo (RD_ReqRedeem.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt (RD_ReqRedeem.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt (RD_ReqRedeem.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<RDReqRedeemDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể RD_ReqRedeemDtl — Chi tiết xe trong Đề nghị giải chấp RD.
/// Port 1:1 từ 2023.3.DMS.Sales: RD_ReqRedeemDtl.cs.
/// </summary>
public class RDReqRedeemDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int RDReqRedeemId { get; set; }
    [JsonIgnore]
    public RDReqRedeem? Header { get; set; }

    /// <summary>Số ĐN giải chấp (RD_ReqRedeemDtl.ReqDMNo).</summary>
    [Required, MaxLength(60)]
    public string ReqDMNo { get; set; } = "";

    /// <summary>Loại giải chấp DIRECT/GUARANTEE (RD_ReqRedeemDtl.TypeDMReq).</summary>
    [Required, MaxLength(30)]
    public string TypeDMReq { get; set; } = RDReqRedeemConst.TypeDMReq.Direct;

    /// <summary>Mô tả spec thực tế (RD_ReqRedeemDtl.AC_SpecDescription).</summary>
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>VIN (RD_ReqRedeemDtl.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>CarId (RD_ReqRedeemDtl.CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số máy (RD_ReqRedeemDtl.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Số đăng kiểm (RD_ReqRedeemDtl.CQNo).</summary>
    [MaxLength(60)]
    public string? CQNo { get; set; }

    /// <summary>Số nguồn gốc (RD_ReqRedeemDtl.CONo).</summary>
    [MaxLength(60)]
    public string? CONo { get; set; }

    /// <summary>Số TKHQ (RD_ReqRedeemDtl.DeclarationNo).</summary>
    [MaxLength(60)]
    public string? DeclarationNo { get; set; }

    /// <summary>Ngân hàng bàn giao tài sản (RD_ReqRedeemDtl.MortageBankCode).</summary>
    [Required, MaxLength(50)]
    public string MortageBankCode { get; set; } = "";

    /// <summary>Mã đại lý (RD_ReqRedeemDtl.DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Tên đại lý (RD_ReqRedeemDtl.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Số bảo lãnh (RD_ReqRedeemDtl.GuaranteeNo).</summary>
    [MaxLength(60)]
    public string? GuaranteeNo { get; set; }

    /// <summary>Số ĐNGT (RD_ReqRedeemDtl.DRListCode).</summary>
    [MaxLength(60)]
    public string? DRListCode { get; set; }

    /// <summary>Trạng thái giấy tờ (RD_ReqRedeemDtl.DocumentsStatus).</summary>
    [MaxLength(20)]
    public string? DocumentsStatus { get; set; }

    /// <summary>Ngày tạo ĐNGT (RD_ReqRedeemDtl.CDRLCreatedDate).</summary>
    public DateTime? CDRLCreatedDate { get; set; }

    /// <summary>Trạng thái ĐNGT chi tiết (RD_ReqRedeemDtl.CDRDDRDtlStatus).</summary>
    [MaxLength(20)]
    public string? CDRDDRDtlStatus { get; set; }

    /// <summary>Ngân hàng BL (RD_ReqRedeemDtl.PGBankCode).</summary>
    [MaxLength(50)]
    public string? PGBankCode { get; set; }

    /// <summary>Ngân hàng giám sát (RD_ReqRedeemDtl.PGBankCodeMonitor).</summary>
    [MaxLength(50)]
    public string? PGBankCodeMonitor { get; set; }

    /// <summary>Trạng thái ĐN giải chấp chi tiết: P/A/C (RD_ReqRedeemDtl.DMReqDtlStatus).</summary>
    [MaxLength(10)]
    public string DMReqDtlStatus { get; set; } = RDReqRedeemConst.Status.Pending;

    /// <summary>Ngày đề nghị giải chấp (RD_ReqRedeemDtl.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Ngày duyệt ĐN giải chấp (RD_ReqRedeemDtl.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt ĐN giải chấp (RD_ReqRedeemDtl.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }
}
