using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán AVN theo kỳ — khớp Const.Main.cs:18624-18639.
/// </summary>
public static class PaymentAVNSConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Rejected = "R";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Duyệt A1 (A1)",
            [Approved2] = "Duyệt A2 (A2)",
            [Finished] = "Hoàn thành (F)",
            [Rejected] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? code) => code != null && Labels.TryGetValue(code, out var l) ? l : code ?? "";
    }
}

/// <summary>
/// Thực thể Pmt_PaymentAVNS — Tổng hợp thanh toán AVN theo kỳ (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Pmt_PaymentAVNS.cs &amp; Pmt_PaymentAVNSDetail.cs
/// - PmtPaymentAVNSController.cs &amp; Payment.cs:66900-67400
/// </summary>
public class PmtPaymentAVNS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string PaymentAVNSNo { get; set; } = "";

    public decimal AmountTotal { get; set; }
    public decimal VATAmountTotal { get; set; }
    public decimal VAT { get; set; }

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = PaymentAVNSConst.Status.Pending;

    public DateTime? HTVSignDTime { get; set; }

    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = PaymentAVNSConst.Status.Pending;

    public DateTime? TCMSSignDTime { get; set; }

    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    [MaxLength(300)]
    public string? FilePath { get; set; }

    [MaxLength(200)]
    public string? FileName { get; set; }

    [MaxLength(400)]
    public string? FileUrl { get; set; }

    [Required, MaxLength(10)]
    public string PaymentAVNSStatus { get; set; } = PaymentAVNSConst.Status.Pending;

    public DateTime? App1DTime { get; set; }

    [MaxLength(100)]
    public string? App1By { get; set; }

    public DateTime? App2DTime { get; set; }

    [MaxLength(100)]
    public string? App2By { get; set; }

    public DateTime? RejectDTime { get; set; }

    [MaxLength(100)]
    public string? RejectlBy { get; set; }

    public DateTime PmtPeriodStartDTime { get; set; }
    public DateTime PmtPeriodEndDTime { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentAVNSDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán AVN theo kỳ (Pmt_PaymentAVNSDetail).</summary>
public class PmtPaymentAVNSDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtPaymentAVNSId { get; set; }

    [JsonIgnore]
    public PmtPaymentAVNS? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentAVNSNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(60)]
    public string? EngineNo { get; set; }

    [MaxLength(30)]
    public string? InStorageDate { get; set; }

    [MaxLength(30)]
    public string? InvoiceDateFactory { get; set; }

    [MaxLength(30)]
    public string? AVNDate { get; set; }

    [MaxLength(80)]
    public string? AVNSerialNo { get; set; }

    [MaxLength(80)]
    public string? AVNScreenSerialNo { get; set; }

    [MaxLength(60)]
    public string? AVNCode { get; set; }

    public decimal UnitPrice { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    [Required, MaxLength(10)]
    public string PaymentAVNSDtlStatus { get; set; } = PaymentAVNSConst.Status.Pending;

    [MaxLength(60)]
    public string? PaymentAVNNo { get; set; }

    public decimal VAT { get; set; }

    [MaxLength(50)]
    public string? ModelCode { get; set; }

    [MaxLength(150)]
    public string? ModelName { get; set; }

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }

    [MaxLength(150)]
    public string? AVNName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
