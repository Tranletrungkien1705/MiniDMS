using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Car_DocReqList — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:18126-18137 (CarDocReqType), Const.Main.cs:60 (Stage).
/// </summary>
public static class CarDocReqListConst
{
    public static class Status
    {
        public const string Pending = "P";      // Chờ duyệt
        public const string Approved1 = "A1";   // Đã duyệt cấp 1
        public const string Approved2 = "A2";   // Đã duyệt cấp 2
        public const string Cancel = "C";       // Đã hủy
        public const string Rejected = "R";     // Từ chối

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Duyệt C1 (A1)",
            [Approved2] = "Duyệt C2 (A2)",
            [Cancel] = "Đã hủy (C)",
            [Rejected] = "Từ chối (R)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class DocReqType
    {
        public const string Normal = "NORMAL";     // Thường (Approve1 tự lên A2)
        public const string Special = "SPECIAL";   // Đặc biệt (cần Approve1 rồi Approve2)
        public const string Dealer = "DEALER";     // Đại lý tạo

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Normal] = "Thường (NORMAL)",
            [Special] = "Đặc biệt (SPECIAL)",
            [Dealer] = "Đại lý tạo (DEALER)"
        };

        public static string Get(string? type)
            => type != null && Labels.TryGetValue(type, out var label) ? label : (type ?? "");
    }
}

/// <summary>
/// Thực thể Car_DocReqList — Danh sách Đề nghị cấp/giao giấy tờ xe.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16835-16859 (TblCar_DocReqList)
/// - Car_DocReqList.cs &amp; CarDocReqListController.cs &amp; DocReq.cs
/// </summary>
public class CarDocReqList : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị giấy tờ — khóa duy nhất trong Org (DRListCode).</summary>
    [Required, MaxLength(50)]
    public string DRListCode { get; set; } = "";

    /// <summary>VIN đại diện nếu tạo 1 xe (VIN).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Ngày tạo đề nghị (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đề nghị (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái đề nghị: P, A1, A2, C (DRListStatus).</summary>
    [Required, MaxLength(10)]
    public string DRListStatus { get; set; } = CarDocReqListConst.Status.Pending;

    /// <summary>Ngày duyệt cấp 1 (ApprovedDate1).</summary>
    public DateTime? ApprovedDate1 { get; set; }

    /// <summary>Người duyệt cấp 1 (ApprovedBy1).</summary>
    [MaxLength(100)]
    public string? ApprovedBy1 { get; set; }

    /// <summary>Ngày duyệt cấp 2 (ApprovedDate2).</summary>
    public DateTime? ApprovedDate2 { get; set; }

    /// <summary>Người duyệt cấp 2 (ApprovedBy2).</summary>
    [MaxLength(100)]
    public string? ApprovedBy2 { get; set; }

    /// <summary>Ngày hủy (CancelDate).</summary>
    public DateTime? CancelDate { get; set; }

    /// <summary>Người hủy (CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Ghi chú đề nghị (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Loại đề nghị giấy tờ: NORMAL, SPECIAL, DEALER (TypeCRR).</summary>
    [Required, MaxLength(20)]
    public string TypeCRR { get; set; } = CarDocReqListConst.DocReqType.Dealer;

    /// <summary>Số đề nghị giấy tờ TCG tham chiếu (DRTCGListCode).</summary>
    [MaxLength(50)]
    public string? DRTCGListCode { get; set; }

    /// <summary>Trạng thái đề nghị TCG (DRTCGListStatus).</summary>
    [MaxLength(10)]
    public string? DRTCGListStatus { get; set; }

    /// <summary>Số tờ trình bảo lãnh/vay vốn (LetterRepresentationNo).</summary>
    [MaxLength(100)]
    public string? LetterRepresentationNo { get; set; }

    /// <summary>Ngày tờ trình (LetterRepresentationDate).</summary>
    public DateTime? LetterRepresentationDate { get; set; }

    /// <summary>Thời gian hỗ trợ vay vốn (ngày) (LoanSupportDay).</summary>
    public int? LoanSupportDay { get; set; }

    /// <summary>Ngày kết thúc hỗ trợ vay vốn (LoanSupportDateEnd).</summary>
    public DateTime? LoanSupportDateEnd { get; set; }

    /// <summary>Ngày hóa đơn TCG (TCGInvoiceDate).</summary>
    public DateTime? TCGInvoiceDate { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CarDocReqDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Car_DocReqDtl — Chi tiết từng xe trong Đề nghị giấy tờ.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:14727-14780 (TblCar_DocReqDtl) &amp; Car_DocReqDtl.cs.
/// </summary>
public class CarDocReqDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CarDocReqListId { get; set; }

    [JsonIgnore]
    public CarDocReqList? DocReqList { get; set; }

    /// <summary>Số đề nghị giấy tờ (DRListCode).</summary>
    [Required, MaxLength(50)]
    public string DRListCode { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe (CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Trạng thái dòng đề nghị: P, A1, A2, C, R (DRDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string DRDtlStatus { get; set; } = CarDocReqListConst.Status.Pending;

    public DateTime? ApprovedDate1 { get; set; }
    [MaxLength(100)]
    public string? ApprovedBy1 { get; set; }

    public DateTime? ApprovedDate2 { get; set; }
    [MaxLength(100)]
    public string? ApprovedBy2 { get; set; }

    public DateTime? CancelDate { get; set; }
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    public DateTime? RejectDate { get; set; }
    [MaxLength(100)]
    public string? RejectBy { get; set; }

    /// <summary>Ngày kết thúc hỗ trợ vay vốn (LoanSupportDateEnd).</summary>
    public DateTime? LoanSupportDateEnd { get; set; }

    /// <summary>Trạng thái xác nhận ngân hàng: P, A (BankApprStatus).</summary>
    [MaxLength(10)]
    public string? BankApprStatus { get; set; }

    public DateTime? BankApprDTime { get; set; }

    [MaxLength(100)]
    public string? BankApprBy { get; set; }

    /// <summary>Đại lý nhận giấy tờ (DealerCodeRecieve).</summary>
    [MaxLength(50)]
    public string? DealerCodeRecieve { get; set; }

    /// <summary>Tên đại lý nhận giấy tờ (DealerNameRecieve).</summary>
    [MaxLength(200)]
    public string? DealerNameRecieve { get; set; }

    /// <summary>Ghi chú dòng xe (Remark).</summary>
    [MaxLength(300)]
    public string? Remark { get; set; }

    // Display / snapshot fields từ Car_DocReqDtl.cs:
    [MaxLength(50)]
    public string? SOCode { get; set; }
    [MaxLength(50)]
    public string? ModelCode { get; set; }
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }
    [MaxLength(50)]
    public string? CVEngineNo { get; set; }
    [MaxLength(50)]
    public string? DeliveryOrderNo { get; set; }
    [MaxLength(50)]
    public string? BankGuaranteeNo { get; set; }
    [MaxLength(50)]
    public string? BankCode { get; set; }
    [MaxLength(150)]
    public string? BankName { get; set; }
    public decimal Grt_Percent { get; set; }
    public decimal DutyCompleted_Percent { get; set; }
    public decimal Payment_Percent { get; set; }
    public decimal UnitPriceActual { get; set; }
    public decimal PMPDAmountTotal { get; set; }
    [MaxLength(50)]
    public string? BillNo { get; set; }
    [MaxLength(50)]
    public string? StatusMortageEnd { get; set; }
    public DateTime? DRExpectedDate { get; set; }
    public DateTime? DRFullDocDate { get; set; }
    public DateTime? MortageEndDate { get; set; }
    [MaxLength(50)]
    public string? InvoiceNoFactory { get; set; }
    [MaxLength(50)]
    public string? TCGInvoiceNo { get; set; }
    [MaxLength(50)]
    public string? HTCInvoiceNo { get; set; }
    public DateTime? HTCInvoiceDate { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
