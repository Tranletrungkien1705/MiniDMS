using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho RD_ReqInvoice — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class RDReqInvoiceConst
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

    public static class TypeReq
    {
        public const string Dealer = "DEALER";
        public const string Bank = "BANK";
        public const string BankBL = "BANKBL";
        public const string BankLC = "BANKLC";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Dealer] = "Đại lý (DEALER)",
            [Bank] = "Ngân hàng (BANK)",
            [BankBL] = "Ngân hàng BL (BANKBL)",
            [BankLC] = "Ngân hàng L/C (BANKLC)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể RD_ReqInvoice — Đề nghị giao hồ sơ / xuất hóa đơn RD.
/// Port 1:1 từ 2023.3.DMS.Sales: RD_ReqInvoice.cs.
/// </summary>
public class RDReqInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số ĐN giao hồ sơ — khóa nghiệp vụ duy nhất trong Org (RD_ReqInvoice.ReqIVNo).</summary>
    [Required, MaxLength(60)]
    public string ReqIVNo { get; set; } = "";

    /// <summary>Ghi chú (RD_ReqInvoice.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày tạo ĐN giao hồ sơ (RD_ReqInvoice.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Trạng thái ĐN giao hồ sơ: P/A/C (RD_ReqInvoice.ReqIVStatus).</summary>
    [MaxLength(10)]
    public string ReqIVStatus { get; set; } = RDReqInvoiceConst.Status.Pending;

    /// <summary>Người tạo (RD_ReqInvoice.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái giao hồ sơ (RD_ReqInvoice.DMReqStatus).</summary>
    [MaxLength(10)]
    public string DMReqStatus { get; set; } = RDReqInvoiceConst.Status.Pending;

    /// <summary>Ngày duyệt (RD_ReqInvoice.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt (RD_ReqInvoice.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<RDReqInvoiceDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể RD_ReqInvoiceDtl — Chi tiết xe trong Đề nghị giao hồ sơ RD.
/// Port 1:1 từ 2023.3.DMS.Sales: RD_ReqInvoiceDtl.cs.
/// </summary>
public class RDReqInvoiceDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int RDReqInvoiceId { get; set; }
    [JsonIgnore]
    public RDReqInvoice? Header { get; set; }

    /// <summary>Số đề nghị giao hồ sơ (RD_ReqInvoiceDtl.ReqIVNo).</summary>
    [Required, MaxLength(60)]
    public string ReqIVNo { get; set; } = "";

    /// <summary>VIN (RD_ReqInvoiceDtl.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe (RD_ReqInvoiceDtl.CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Mã đại lý (RD_ReqInvoiceDtl.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Loại ĐN giao hồ sơ DEALER/BANK/BANKBL/BANKLC (RD_ReqInvoiceDtl.TypeRDReqIv).</summary>
    [Required, MaxLength(30)]
    public string TypeRDReqIv { get; set; } = RDReqInvoiceConst.TypeReq.Dealer;

    /// <summary>Ngân hàng bàn giao tài sản (RD_ReqInvoiceDtl.MortageBankCode).</summary>
    [Required, MaxLength(50)]
    public string MortageBankCode { get; set; } = "";

    /// <summary>Mô tả spec thực tế (RD_ReqInvoiceDtl.AC_SpecDescription).</summary>
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Trạng thái chi tiết ĐN giao hồ sơ: P/A/C (RD_ReqInvoiceDtl.RDReqIvDtlStatus).</summary>
    [MaxLength(10)]
    public string RDReqIvDtlStatus { get; set; } = RDReqInvoiceConst.Status.Pending;

    /// <summary>Số máy (RD_ReqInvoiceDtl.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Số đăng kiểm (RD_ReqInvoiceDtl.CQNo).</summary>
    [MaxLength(60)]
    public string? CQNo { get; set; }

    /// <summary>Số nguồn gốc (RD_ReqInvoiceDtl.CONo).</summary>
    [MaxLength(60)]
    public string? CONo { get; set; }

    /// <summary>Số TKHQ (RD_ReqInvoiceDtl.DeclarationNo).</summary>
    [MaxLength(60)]
    public string? DeclarationNo { get; set; }

    /// <summary>Số hóa đơn HTV (RD_ReqInvoiceDtl.HTCInvoiceNo).</summary>
    [MaxLength(60)]
    public string? HTCInvoiceNo { get; set; }

    /// <summary>Hóa đơn TCG (RD_ReqInvoiceDtl.TCGInvoiceNo).</summary>
    [MaxLength(60)]
    public string? TCGInvoiceNo { get; set; }

    /// <summary>Hóa đơn nhà máy (RD_ReqInvoiceDtl.InvoiceNoFactory).</summary>
    [MaxLength(60)]
    public string? InvoiceNoFactory { get; set; }

    /// <summary>Tên đại lý (RD_ReqInvoiceDtl.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Số bảo lãnh (RD_ReqInvoiceDtl.GuaranteeNo).</summary>
    [MaxLength(60)]
    public string? GuaranteeNo { get; set; }

    /// <summary>Ngày hết hạn bảo lãnh (RD_ReqInvoiceDtl.PGDateExpired).</summary>
    public DateTime? PGDateExpired { get; set; }

    /// <summary>Số BBBG (RD_ReqInvoiceDtl.TransportMinutesNo).</summary>
    [MaxLength(60)]
    public string? TransportMinutesNo { get; set; }

    /// <summary>Ngân hàng bảo lãnh (RD_ReqInvoiceDtl.PGBankCode).</summary>
    [MaxLength(50)]
    public string? PGBankCode { get; set; }

    /// <summary>Ngân hàng giám sát (RD_ReqInvoiceDtl.PGBankCodeMonitor).</summary>
    [MaxLength(50)]
    public string? PGBankCodeMonitor { get; set; }

    /// <summary>Số hợp đồng (RD_ReqInvoiceDtl.DlrCtrNo).</summary>
    [MaxLength(60)]
    public string? DlrCtrNo { get; set; }

    /// <summary>Là HĐĐT 0/1 (RD_ReqInvoiceDtl.FlagDealerContractDMS40).</summary>
    [MaxLength(5)]
    public string? FlagDealerContractDMS40 { get; set; }

    /// <summary>Tên tỉnh (RD_ReqInvoiceDtl.ProvinceName).</summary>
    [MaxLength(150)]
    public string? ProvinceName { get; set; }

    /// <summary>Ngày duyệt chi tiết.</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt chi tiết.</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }
}
