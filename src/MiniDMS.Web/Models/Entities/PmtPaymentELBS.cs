using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Pmt_PaymentELBS — Tổng hợp thanh toán Tem năng lượng (ELB) theo kỳ (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Pmt_PaymentELBS.cs &amp; Pmt_PaymentELBSDetail.cs
/// - PmtPaymentELBSController.cs &amp; Payment.cs:69156-69950
/// </summary>
public class PmtPaymentELBS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string PaymentELBSNo { get; set; } = "";

    public decimal AmountTotal { get; set; }
    public decimal VATAmountTotal { get; set; }
    public decimal VAT { get; set; }

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    [MaxLength(300)]
    public string? FilePath { get; set; }

    public DateTime PmtPeriodStartDTime { get; set; }
    public DateTime PmtPeriodEndDTime { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentELBSDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán Tem NL theo kỳ (Pmt_PaymentELBSDetail).</summary>
public class PmtPaymentELBSDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtPaymentELBSId { get; set; }

    [JsonIgnore]
    public PmtPaymentELBS? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentELBSNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(60)]
    public string? EngineNo { get; set; }

    [MaxLength(30)]
    public string? InStorageDate { get; set; }

    [MaxLength(60)]
    public string? PaymentELBNo { get; set; }

    [MaxLength(30)]
    public string? InvoiceDateFactory { get; set; }

    public decimal VAT { get; set; }

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(60)]
    public string? AVMCode { get; set; }

    public decimal UnitPrice { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    [MaxLength(50)]
    public string? ModelCode { get; set; }

    [MaxLength(150)]
    public string? ModelName { get; set; }

    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }

    [MaxLength(150)]
    public string? AVMName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
