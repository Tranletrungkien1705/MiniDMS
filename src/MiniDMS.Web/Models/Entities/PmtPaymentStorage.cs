using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán chi phí lưu kho (PaymentStorage.cs PmtStorageStatus).
/// </summary>
public static class PmtStorageStatusConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Duyệt A1 (A1)",
            [Approved2] = "Duyệt A2 (A2)",
            [Finished] = "Hoàn thành (F)",
            [Rejected] = "Từ chối (R)"
        };

        public static string Get(string? code) => code != null && Labels.TryGetValue(code, out var l) ? l : code ?? "";
    }
}

/// <summary>
/// Thực thể Pmt_PaymentStorage — Thanh toán chi phí lưu kho xe (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Pmt_PaymentStorage.cs &amp; Pmt_PaymentStorageDetail.cs
/// - PmtPaymentStorageController.cs &amp; PaymentStorage.cs:1-3765
/// </summary>
public class PmtPaymentStorage : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số thanh toán lưu kho (PaymentStorageNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentStorageNo { get; set; } = "";

    /// <summary>Tháng TT chuẩn hóa yyyy-MM-01 (PmtMonth).</summary>
    [Required, MaxLength(10)]
    public string PmtMonth { get; set; } = "";

    public DateTime CreateDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime PmtPeriodStartDTime { get; set; }
    public DateTime PmtPeriodEndDTime { get; set; }

    /// <summary>Thuế suất VAT % (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    /// <summary>Tổng tiền trước VAT = SUM(detail.AmountTotal).</summary>
    public decimal AmountTotal { get; set; }

    /// <summary>Tiền VAT tính toán = AmountTotal * VAT / 100 (AmountVAT).</summary>
    public decimal AmountVAT { get; set; }

    /// <summary>Tổng tiền sau VAT = AmountTotal + AmountVAT (AmountVATTotal).</summary>
    public decimal AmountVATTotal { get; set; }

    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = "P";
    public DateTime? HTVSignDTime { get; set; }
    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = "P";
    public DateTime? TCMSSignDTime { get; set; }
    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    [MaxLength(300)]
    public string? FilePath { get; set; }
    [MaxLength(200)]
    public string? FileName { get; set; }
    [MaxLength(400)]
    public string? FileUrl { get; set; }

    /// <summary>Trạng thái chứng từ: P -> A1 -> A2 -> F / R (PaymentStorageStatus).</summary>
    [Required, MaxLength(10)]
    public string PaymentStorageStatus { get; set; } = PmtStorageStatusConst.Status.Pending;

    public DateTime? App1DTime { get; set; }
    [MaxLength(100)]
    public string? App1By { get; set; }
    public DateTime? App2DTime { get; set; }
    [MaxLength(100)]
    public string? App2By { get; set; }
    public DateTime? RejectDTime { get; set; }
    [MaxLength(100)]
    public string? RejectBy { get; set; }

    [MaxLength(300)]
    public string? FileInvPath { get; set; }
    [MaxLength(200)]
    public string? FileInvName { get; set; }
    [MaxLength(400)]
    public string? FileInvUrl { get; set; }
    public DateTime? FileInvUpDTime { get; set; }
    [MaxLength(100)]
    public string? FileInvUpBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentStorageDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán chi phí lưu kho theo VIN (Pmt_PaymentStorageDetail).</summary>
public class PmtPaymentStorageDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtPaymentStorageId { get; set; }
    [JsonIgnore]
    public PmtPaymentStorage? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentStorageNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [Required, MaxLength(60)]
    public string RefNo { get; set; } = "";

    /// <summary>Tổng phí lưu kho = AmountBCP + AmountLK (AmountTotal).</summary>
    public decimal AmountTotal { get; set; }

    [MaxLength(60)]
    public string? CarId { get; set; }
    [MaxLength(60)]
    public string? StorageCode { get; set; }
    [MaxLength(20)]
    public string? StorageDateIn { get; set; }
    [MaxLength(20)]
    public string? InvoiceFactoryDate { get; set; }
    [MaxLength(60)]
    public string? PackingListNo { get; set; }
    [MaxLength(60)]
    public string? DeliveryOrderNo { get; set; }
    [MaxLength(60)]
    public string? StorageRearrangeNoIn { get; set; }
    [MaxLength(60)]
    public string? StorageRearrangeNoOut { get; set; }
    [MaxLength(60)]
    public string? RetrieveOrderNo { get; set; }
    [MaxLength(20)]
    public string? StorageDateOut { get; set; }
    [MaxLength(60)]
    public string? DealerCode { get; set; }
    [MaxLength(20)]
    public string? DateBegin { get; set; }
    public int DelayTransport { get; set; }
    [MaxLength(20)]
    public string? DateEnd { get; set; }
    public int DateCount { get; set; }

    /// <summary>Chi phí bạt che phủ (AmountBCP).</summary>
    public decimal AmountBCP { get; set; }

    /// <summary>Chi phí lưu kho (AmountLK).</summary>
    public decimal AmountLK { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    [MaxLength(50)]
    public string? ModelCode { get; set; }
    [MaxLength(150)]
    public string? ModelName { get; set; }
    [MaxLength(60)]
    public string? ActualSpec { get; set; }
    [MaxLength(200)]
    public string? ActualSpecDescription { get; set; }
    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }
    [MaxLength(30)]
    public string? CdoApprovedDate2 { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
