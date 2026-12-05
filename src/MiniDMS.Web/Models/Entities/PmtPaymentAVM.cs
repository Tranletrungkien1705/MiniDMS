using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán AVM — khớp Const.Main.cs:18641-18659.
/// </summary>
public static class PaymentAVMConst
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
/// Thực thể Pmt_PaymentAVM — Thanh toán thiết bị AVM theo ngày (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Pmt_PaymentAVM.cs &amp; Pmt_PaymentAVMDetail.cs
/// - PmtPaymentAVMController.cs &amp; Payment.cs:44220-47600
/// </summary>
public class PmtPaymentAVM : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string PaymentAVMNo { get; set; } = "";

    public decimal AmountTotal { get; set; }
    public decimal VAT { get; set; }

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreateBy { get; set; }

    public DateTime? HTVSignDTime { get; set; }

    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = PaymentAVMConst.Status.Pending;

    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    public DateTime? TCMSSignDTime { get; set; }

    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = PaymentAVMConst.Status.Pending;

    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    [Required, MaxLength(10)]
    public string PaymentAVMStatus { get; set; } = PaymentAVMConst.Status.Pending;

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

    public List<PmtPaymentAVMDetail> Details { get; set; } = [];
}

/// <summary>Chi tiết thanh toán AVM (Pmt_PaymentAVMDetail).</summary>
public class PmtPaymentAVMDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtPaymentAVMId { get; set; }

    [JsonIgnore]
    public PmtPaymentAVM? Header { get; set; }

    [Required, MaxLength(60)]
    public string PaymentAVMNo { get; set; } = "";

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
    public string PaymentAVMDtlStatus { get; set; } = PaymentAVMConst.Status.Pending;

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
