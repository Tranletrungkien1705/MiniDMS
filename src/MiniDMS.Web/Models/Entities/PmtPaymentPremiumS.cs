using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Pmt_PaymentPremiumS — Tổng hợp thanh toán dán Tem Premium theo kỳ (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Pmt_PaymentPremiumS.cs &amp; Pmt_PaymentPremiumSDetail.cs
/// - PmtPaymentPremiumSController.cs &amp; Payment.cs:70265-71350
/// </summary>
public class PmtPaymentPremiumS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số thanh toán Premium theo kỳ (PaymentPremiumSNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentPremiumSNo { get; set; } = "";

    /// <summary>Tổng tiền chưa VAT (AmountTotal).</summary>
    public decimal AmountTotal { get; set; }

    /// <summary>Tổng tiền VAT (VATAmountTotal).</summary>
    public decimal VATAmountTotal { get; set; }

    /// <summary>Thuế suất VAT % (VAT).</summary>
    public decimal? VAT { get; set; }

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

    public List<PmtPaymentPremiumSDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết tổng hợp thanh toán Premium theo kỳ (Pmt_PaymentPremiumSDetail).</summary>
public class PmtPaymentPremiumSDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtPaymentPremiumSId { get; set; }
    [JsonIgnore]
    public PmtPaymentPremiumS? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentPremiumSNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(60)]
    public string? EngineNo { get; set; }
    [MaxLength(20)]
    public string? InStorageDate { get; set; }

    /// <summary>Số thanh toán Premium theo ngày nguồn (PaymentPremiumNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentPremiumNo { get; set; } = "";

    [MaxLength(20)]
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
