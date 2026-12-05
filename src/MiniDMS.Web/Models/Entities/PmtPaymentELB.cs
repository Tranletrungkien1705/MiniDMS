using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán Tem NL (ELB) — khớp Const.Main.cs:18794-18812.
/// </summary>
public static class PaymentELBConst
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
/// Thực thể Pmt_PaymentELB — Thanh toán dán Tem năng lượng (ELB) theo ngày (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Pmt_PaymentELB.cs &amp; Pmt_PaymentELBDetail.cs
/// - PmtPaymentELBController.cs &amp; Payment.cs:51300-52000
/// </summary>
public class PmtPaymentELB : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string PaymentELBNo { get; set; } = "";

    public decimal AmountTotal { get; set; }
    public decimal VAT { get; set; }

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime? HTVSignDTime { get; set; }

    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = PaymentELBConst.Status.Pending;

    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    public DateTime? TCMSSignDTime { get; set; }

    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = PaymentELBConst.Status.Pending;

    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    [Required, MaxLength(10)]
    public string PaymentELBStatus { get; set; } = PaymentELBConst.Status.Pending;

    [MaxLength(300)]
    public string? FilePath { get; set; }

    [MaxLength(200)]
    public string? FileName { get; set; }

    [MaxLength(400)]
    public string? FileUrl { get; set; }

    [MaxLength(300)]
    public string? FileInvPath { get; set; }

    [MaxLength(200)]
    public string? FileInvName { get; set; }

    [MaxLength(400)]
    public string? FileInvUrl { get; set; }

    public DateTime? FileInvUpDTime { get; set; }

    [MaxLength(100)]
    public string? FileInvUpBy { get; set; }

    public DateTime? App1DTime { get; set; }

    [MaxLength(100)]
    public string? App1By { get; set; }

    public DateTime? App2DTime { get; set; }

    [MaxLength(100)]
    public string? App2By { get; set; }

    public DateTime? RejectDTime { get; set; }

    [MaxLength(100)]
    public string? RejectBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentELBDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán Tem NL (Pmt_PaymentELBDetail).</summary>
public class PmtPaymentELBDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtPaymentELBId { get; set; }

    [JsonIgnore]
    public PmtPaymentELB? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentELBNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(60)]
    public string? EngineNo { get; set; }

    [MaxLength(30)]
    public string? InStorageDate { get; set; }

    [MaxLength(30)]
    public string? InvoiceDateFactory { get; set; }

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(60)]
    public string? AVMCode { get; set; }

    public decimal UnitPrice { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    [Required, MaxLength(10)]
    public string PaymentELBDtlStatus { get; set; } = PaymentELBConst.Status.Pending;

    [MaxLength(50)]
    public string? ModelCode { get; set; }

    [MaxLength(150)]
    public string? ModelName { get; set; }

    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    [MaxLength(30)]
    public string? ColorCode { get; set; }

    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }

    [MaxLength(150)]
    public string? AVMName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
