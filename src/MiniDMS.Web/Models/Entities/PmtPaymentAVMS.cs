using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Pmt_PaymentAVMS — Tổng hợp thanh toán AVM theo kỳ (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Pmt_PaymentAVMS.cs &amp; Pmt_PaymentAVMSDetail.cs
/// - PmtPaymentAVMSController.cs &amp; Payment.cs:68800-69155
/// </summary>
public class PmtPaymentAVMS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string PaymentAVMSNo { get; set; } = "";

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

    public List<PmtPaymentAVMSDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán AVM theo kỳ (Pmt_PaymentAVMSDetail).</summary>
public class PmtPaymentAVMSDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtPaymentAVMSId { get; set; }

    [JsonIgnore]
    public PmtPaymentAVMS? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentAVMSNo { get; set; } = "";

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

    public decimal VAT { get; set; }

    [MaxLength(60)]
    public string? PaymentAVMNo { get; set; }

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
