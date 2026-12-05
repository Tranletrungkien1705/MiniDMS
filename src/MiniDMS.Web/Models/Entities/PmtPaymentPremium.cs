using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán dán Tem Premium (Const.Main.cs:18910 PaymentPremiumStatus).
/// </summary>
public static class PmtPremiumStatusConst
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
/// Thực thể Pmt_PaymentPremium — Thanh toán dán Tem Premium theo ngày (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Pmt_PaymentPremium.cs &amp; Pmt_PaymentPremiumDetail.cs
/// - PmtPaymentPremiumController.cs &amp; Payment.cs:54718-59950
/// </summary>
public class PmtPaymentPremium : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số thanh toán dán Tem Premium (PaymentPremiumNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentPremiumNo { get; set; } = "";

    /// <summary>Tổng tiền chưa VAT = Sum(UnitPrice) (AmountTotal).</summary>
    public decimal AmountTotal { get; set; }

    /// <summary>Thuế suất VAT % (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime? HTVSignDTime { get; set; }
    /// <summary>Trạng thái HTV ký/duyệt: P -> A1 -> A2 -> F / R (HTVSignStatus).</summary>
    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = "P";
    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    public DateTime? TCMSSignDTime { get; set; }
    /// <summary>Trạng thái TCMS ký: P -> A (TCMSSignStatus).</summary>
    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = "P";
    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    /// <summary>Trạng thái chứng từ: P/F/R/C (PaymentPremiumStatus).</summary>
    [Required, MaxLength(10)]
    public string PaymentPremiumStatus { get; set; } = PmtPremiumStatusConst.Status.Pending;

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

    public List<PmtPaymentPremiumDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán dán Tem Premium theo VIN (Pmt_PaymentPremiumDetail).</summary>
public class PmtPaymentPremiumDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtPaymentPremiumId { get; set; }
    [JsonIgnore]
    public PmtPaymentPremium? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentPremiumNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(60)]
    public string? EngineNo { get; set; }
    [MaxLength(20)]
    public string? InStorageDate { get; set; }
    [MaxLength(20)]
    public string? InvoiceDateFactory { get; set; }
    [MaxLength(60)]
    public string? SpecCode { get; set; }
    [MaxLength(60)]
    public string? AVMCode { get; set; }
    public decimal UnitPrice { get; set; }
    [MaxLength(300)]
    public string? Remark { get; set; }

    [Required, MaxLength(10)]
    public string PaymentPremiumDtlStatus { get; set; } = PmtPremiumStatusConst.Status.Pending;

    [MaxLength(50)]
    public string? ModelCode { get; set; }
    [MaxLength(150)]
    public string? ModelName { get; set; }
    [MaxLength(200)]
    public string? SpecDescription { get; set; }
    [MaxLength(40)]
    public string? ColorCode { get; set; }
    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }
    [MaxLength(150)]
    public string? AVMName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
