using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Req_PaymentDiscount — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs PmtDctStatus / DlrSignStatus / HTCSignStatus).
/// </summary>
public static class ReqPaymentDiscountConst
{
    public static class PmtDctStatus
    {
        public const string NotSign = "NS";
        public const string Finished = "F";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [NotSign] = "Chờ ký (NS)",
            [Finished] = "Hoàn thành (F)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class SignStatus
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt/ký (P)",
            [Approved] = "Đã duyệt (A)",
            [Approved1] = "Đã ký C1 (A1)",
            [Approved2] = "Đã ký C2 (A2)",
            [Rejected] = "Từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Req_PaymentDiscount — Đề nghị thanh toán chiết khấu bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Req_PaymentDiscount.cs + Const.Main.cs (TblReq_PaymentDiscount).
/// </summary>
public class ReqPaymentDiscount : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị — khóa nghiệp vụ duy nhất trong Org (Req_PaymentDiscount.PaymentDiscountNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentDiscountNo { get; set; } = "";

    /// <summary>Ngày tạo đề nghị (Req_PaymentDiscount.CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đề nghị (Req_PaymentDiscount.CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblReq_PaymentDiscount.LUDTime).</summary>
    public DateTime? LUDTime { get; set; }

    /// <summary>Người cập nhật gần nhất (TblReq_PaymentDiscount.LUBy).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Mã đại lý (Req_PaymentDiscount.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Req_PaymentDiscount.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Tên công ty (Req_PaymentDiscount.CompanyName).</summary>
    [MaxLength(200)]
    public string? CompanyName { get; set; }

    /// <summary>Số xe hưởng chiết khấu (Req_PaymentDiscount.QtyCar).</summary>
    public int QtyCar { get; set; }

    /// <summary>Tổng tiền hưởng chiết khấu (Req_PaymentDiscount.SUMTotalDiscountPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal SUMTotalDiscountPrice { get; set; }

    /// <summary>Tỷ lệ chiết khấu % (Req_PaymentDiscount.DiscountPercent).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal DiscountPercent { get; set; }

    /// <summary>Tỷ lệ phạt % (Req_PaymentDiscount.PenaltyPercent).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal PenaltyPercent { get; set; }

    /// <summary>Ngày tất toán bảo lãnh từ (Req_PaymentDiscount.DateEndFrom).</summary>
    public DateTime? DateEndFrom { get; set; }

    /// <summary>Ngày tất toán bảo lãnh đến (Req_PaymentDiscount.DateEndTo).</summary>
    public DateTime? DateEndTo { get; set; }

    /// <summary>Ngày HTC duyệt (Req_PaymentDiscount.HTCApprDTime).</summary>
    public DateTime? HTCApprDTime { get; set; }

    /// <summary>Người HTC duyệt (TblReq_PaymentDiscount.HTCApprBy).</summary>
    [MaxLength(100)]
    public string? HTCApprBy { get; set; }

    /// <summary>Ngày đại lý ký ĐN (Req_PaymentDiscount.DlrSignDTime).</summary>
    public DateTime? DlrSignDTime { get; set; }

    /// <summary>Người đại lý ký (TblReq_PaymentDiscount.DlrSignBy).</summary>
    [MaxLength(100)]
    public string? DlrSignBy { get; set; }

    /// <summary>Ngày HTV/HTC ký ĐN (Req_PaymentDiscount.HTCSignDTime).</summary>
    public DateTime? HTCSignDTime { get; set; }

    /// <summary>Người HTV/HTC ký (TblReq_PaymentDiscount.HTCSignBy).</summary>
    [MaxLength(100)]
    public string? HTCSignBy { get; set; }

    /// <summary>Ngày từ chối (TblReq_PaymentDiscount.RejectDTime).</summary>
    public DateTime? RejectDTime { get; set; }

    /// <summary>Người từ chối (TblReq_PaymentDiscount.RejectBy).</summary>
    [MaxLength(100)]
    public string? RejectBy { get; set; }

    /// <summary>Ngày hủy (TblReq_PaymentDiscount.CancelDTime).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy (TblReq_PaymentDiscount.CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Trạng thái ký đại lý: P / A1 (TblReq_PaymentDiscount.DlrSignStatus).</summary>
    [MaxLength(10)]
    public string DlrSignStatus { get; set; } = ReqPaymentDiscountConst.SignStatus.Pending;

    /// <summary>Tên trạng thái ký đại lý (Req_PaymentDiscount.DlrSignStatusName).</summary>
    [MaxLength(100)]
    public string? DlrSignStatusName { get; set; }

    /// <summary>Trạng thái ký HTC: P / A / A2 / R (TblReq_PaymentDiscount.HTCSignStatus).</summary>
    [MaxLength(10)]
    public string HTCSignStatus { get; set; } = ReqPaymentDiscountConst.SignStatus.Pending;

    /// <summary>Tên trạng thái ký HTC (Req_PaymentDiscount.HTCSignStatusName).</summary>
    [MaxLength(100)]
    public string? HTCSignStatusName { get; set; }

    /// <summary>Trạng thái đề nghị: NS / F / C (TblReq_PaymentDiscount.PmtDctStatus).</summary>
    [MaxLength(10)]
    public string PmtDctStatus { get; set; } = ReqPaymentDiscountConst.PmtDctStatus.NotSign;

    /// <summary>Tên trạng thái đề nghị (Req_PaymentDiscount.PmtDctStatusName).</summary>
    [MaxLength(100)]
    public string? PmtDctStatusName { get; set; }

    /// <summary>Tên file ĐN đã ký (Req_PaymentDiscount.FileName).</summary>
    [MaxLength(250)]
    public string? FileName { get; set; }

    /// <summary>ID file đính kèm (Req_PaymentDiscount.FileId).</summary>
    [MaxLength(100)]
    public string? FileId { get; set; }

    /// <summary>Loại file (Req_PaymentDiscount.FileType).</summary>
    [MaxLength(50)]
    public string? FileType { get; set; }

    /// <summary>Tên đầy đủ file (Req_PaymentDiscount.FileFullName).</summary>
    [MaxLength(250)]
    public string? FileFullName { get; set; }

    /// <summary>Đường dẫn file server (Req_PaymentDiscount.FileUrlFS).</summary>
    [MaxLength(500)]
    public string? FileUrlFS { get; set; }

    /// <summary>Đường dẫn file (Req_PaymentDiscount.FilePath).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblReq_PaymentDiscount.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblReq_PaymentDiscount.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<ReqPaymentDiscountDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Req_PaymentDiscountDtl — Chi tiết xe hưởng chiết khấu thanh toán bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Req_PaymentDiscountDtl.cs + Const.Main.cs (TblReq_PaymentDiscountDtl).
/// </summary>
public class ReqPaymentDiscountDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int ReqPaymentDiscountId { get; set; }
    [JsonIgnore]
    public ReqPaymentDiscount? Header { get; set; }

    /// <summary>Số đề nghị (Req_PaymentDiscountDtl.PaymentDiscountNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentDiscountNo { get; set; } = "";

    /// <summary>Mã đại lý (TblReq_PaymentDiscountDtl.DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Số BL/LC (Req_PaymentDiscountDtl.GuaranteeNo).</summary>
    [MaxLength(60)]
    public string? GuaranteeNo { get; set; }

    /// <summary>Số BL ngân hàng (Req_PaymentDiscountDtl.BankGuaranteeNo).</summary>
    [MaxLength(80)]
    public string? BankGuaranteeNo { get; set; }

    /// <summary>Ngày trên thư BL (Req_PaymentDiscountDtl.DateOpen).</summary>
    public DateTime? DateOpen { get; set; }

    /// <summary>Ngân hàng phát hành (Req_PaymentDiscountDtl.BankCode).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Mô tả xe (Req_PaymentDiscountDtl.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Số đơn hàng (Req_PaymentDiscountDtl.SOCode).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Mã xe (Req_PaymentDiscountDtl.CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN (Req_PaymentDiscountDtl.VIN).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Ngày tất toán bảo lãnh header (Req_PaymentDiscountDtl.PG_DateEnd).</summary>
    public DateTime? PG_DateEnd { get; set; }

    /// <summary>Cờ hủy chi tiết BL (Req_PaymentDiscountDtl.FlagGuaranteeCarCancel).</summary>
    [MaxLength(5)]
    public string? FlagGuaranteeCarCancel { get; set; }

    /// <summary>Đơn giá (Req_PaymentDiscountDtl.UnitPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    /// <summary>Đơn giá thực tế (Req_PaymentDiscountDtl.UnitPriceActual).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>Giá trị bảo lãnh (Req_PaymentDiscountDtl.PGD_GuaranteeValue).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PGD_GuaranteeValue { get; set; }

    /// <summary>Ngày hiệu lực / giao hồ sơ (Req_PaymentDiscountDtl.PGD_DateStart).</summary>
    public DateTime? PGD_DateStart { get; set; }

    /// <summary>Số ngày hiệu lực (Req_PaymentDiscountDtl.PG_Term).</summary>
    public int PG_Term { get; set; }

    /// <summary>Hạn thanh toán tất toán (Req_PaymentDiscountDtl.PGD_DateEnd).</summary>
    public DateTime? PGD_DateEnd { get; set; }

    /// <summary>Ngày thanh toán đợt 1 (Req_PaymentDiscountDtl.PaymentEndDatePhase1).</summary>
    public DateTime? PaymentEndDatePhase1 { get; set; }

    /// <summary>Số tiền lần 1 (Req_PaymentDiscountDtl.AmountPhase1).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountPhase1 { get; set; }

    /// <summary>Số ngày hưởng CK lần 1 (Req_PaymentDiscountDtl.DiscountDateNumberPhase1).</summary>
    public int DiscountDateNumberPhase1 { get; set; }

    /// <summary>Tỷ lệ chiết khấu đợt 1 (Req_PaymentDiscountDtl.DiscountPercentPhase1).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal DiscountPercentPhase1 { get; set; }

    /// <summary>Tiền chiết khấu đợt 1 (Req_PaymentDiscountDtl.DiscountPricePhase1).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountPricePhase1 { get; set; }

    /// <summary>Ngày thanh toán đợt 2 (Req_PaymentDiscountDtl.PaymentEndDatePhase2).</summary>
    public DateTime? PaymentEndDatePhase2 { get; set; }

    /// <summary>Số tiền lần 2 (Req_PaymentDiscountDtl.AmountPhase2).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountPhase2 { get; set; }

    /// <summary>Số ngày hưởng CK lần 2 (Req_PaymentDiscountDtl.DiscountDateNumberPhase2).</summary>
    public int DiscountDateNumberPhase2 { get; set; }

    /// <summary>Tỷ lệ chiết khấu đợt 2 (Req_PaymentDiscountDtl.DiscountPercentPhase2).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal DiscountPercentPhase2 { get; set; }

    /// <summary>Tiền chiết khấu đợt 2 (Req_PaymentDiscountDtl.DiscountPricePhase2).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountPricePhase2 { get; set; }

    /// <summary>Ngày thanh toán đợt 3 (Req_PaymentDiscountDtl.PaymentEndDatePhase3).</summary>
    public DateTime? PaymentEndDatePhase3 { get; set; }

    /// <summary>Số tiền lần 3 (Req_PaymentDiscountDtl.AmountPhase3).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountPhase3 { get; set; }

    /// <summary>Số ngày hưởng CK lần 3 (Req_PaymentDiscountDtl.DiscountDateNumberPhase3).</summary>
    public int DiscountDateNumberPhase3 { get; set; }

    /// <summary>Tỷ lệ chiết khấu đợt 3 (Req_PaymentDiscountDtl.DiscountPercentPhase3).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal DiscountPercentPhase3 { get; set; }

    /// <summary>Tiền chiết khấu đợt 3 (Req_PaymentDiscountDtl.DiscountPricePhase3).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountPricePhase3 { get; set; }

    /// <summary>Tổng tiền đã thanh toán (Req_PaymentDiscountDtl.TotalAmount).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    /// <summary>Tổng tiền chiết khấu (Req_PaymentDiscountDtl.TotalDiscountPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalDiscountPrice { get; set; }

    /// <summary>Trạng thái chi tiết (TblReq_PaymentDiscountDtl.PmtDctDtlStatus).</summary>
    [MaxLength(10)]
    public string PmtDctDtlStatus { get; set; } = ReqPaymentDiscountConst.SignStatus.Pending;

    /// <summary>Thời điểm cập nhật hệ thống (TblReq_PaymentDiscountDtl.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblReq_PaymentDiscountDtl.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
