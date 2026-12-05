using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán bảo dưỡng — khớp Const.Main.cs:18567 (PmtBDStatus).
/// </summary>
public static class PmtBDStatusConst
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
/// Thực thể Pmt_PaymentBD — Thanh toán chi phí bảo trì/bảo dưỡng xe lưu kho (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Pmt_PaymentBD.cs &amp; Pmt_PaymentBDDetail.cs
/// - PmtPaymentBDController.cs &amp; PaymentBD.cs:125-3500
/// </summary>
public class PmtPaymentBD : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string PaymentBDNo { get; set; } = "";

    /// <summary>Tháng thanh toán chuẩn hóa yyyy-MM-01 (PmtMonth).</summary>
    [Required, MaxLength(10)]
    public string PmtMonth { get; set; } = "";

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime PmtPeriodStartDTime { get; set; }
    public DateTime PmtPeriodEndDTime { get; set; }

    public decimal VAT { get; set; }
    public decimal AmountTotal { get; set; }

    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = PmtBDStatusConst.Status.Pending;

    public DateTime? HTVSignDTime { get; set; }

    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = PmtBDStatusConst.Status.Pending;

    public DateTime? TCMSSignDTime { get; set; }

    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    [MaxLength(300)]
    public string? FilePath { get; set; }

    [Required, MaxLength(10)]
    public string PaymentBDStatus { get; set; } = PmtBDStatusConst.Status.Pending;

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

    public DateTime? FileInvUpDTime { get; set; }

    [MaxLength(100)]
    public string? FileInvUpBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentBDDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán bảo dưỡng (Pmt_PaymentBDDetail).</summary>
public class PmtPaymentBDDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtPaymentBDId { get; set; }

    [JsonIgnore]
    public PmtPaymentBD? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentBDNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(80)]
    public string? RefNo { get; set; }

    public decimal AmountTotal { get; set; }

    [MaxLength(50)]
    public string? StorageCode { get; set; }

    [MaxLength(30)]
    public string? StorageDateIn { get; set; }

    [MaxLength(30)]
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

    [MaxLength(30)]
    public string? StorageDateOut { get; set; }

    [MaxLength(30)]
    public string? LatePmtBDDate { get; set; }

    [MaxLength(30)]
    public string? BDDate1 { get; set; }

    [MaxLength(30)]
    public string? BDDate2 { get; set; }

    public int BDCount { get; set; }
    public decimal BDAmount { get; set; }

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

    [MaxLength(60)]
    public string? EngineNo { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
