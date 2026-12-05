using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái thanh toán phí quản lý GPS (Const.Main.cs PaymentGPSStatus).
/// </summary>
public static class PmtGPSStatusConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Duyệt A1 (A1)",
            [Approved2] = "Duyệt A2 (A2)",
            [Finished] = "Hoàn thành (F)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? code) => code != null && Labels.TryGetValue(code, out var l) ? l : code ?? "";
    }
}

/// <summary>
/// Thực thể Pmt_PaymentGPS — Chứng từ thanh toán phí quản lý GPS (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Pmt_PaymentGPS.cs
/// - PmtPaymentGPSController.cs &amp; Payment.cs:18298-22020
/// </summary>
public class PmtPaymentGPS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số chứng từ thanh toán GPS (PaymentGPSNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentGPSNo { get; set; } = "";

    /// <summary>Tháng thanh toán yyyy-MM-01 (PmtMonth).</summary>
    [Required, MaxLength(10)]
    public string PmtMonth { get; set; } = "";

    /// <summary>Tháng hiển thị yyyy-MM (PmtMonthView).</summary>
    [MaxLength(10)]
    public string? PmtMonthView { get; set; }

    /// <summary>Ngày giờ tạo chứng từ (CreateDateTime).</summary>
    public DateTime CreateDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Tổng tiền trước VAT (AmountTotal).</summary>
    public decimal AmountTotal { get; set; }

    /// <summary>Thuế suất VAT % (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    /// <summary>Tiền thuế VAT (UnitPriceVAT).</summary>
    public decimal UnitPriceVAT { get; set; }

    /// <summary>Tổng tiền sau VAT (TotalAmountVAT).</summary>
    public decimal TotalAmountVAT { get; set; }

    /// <summary>Ngày HTV ký số (HTVSignDTime).</summary>
    public DateTime? HTVSignDTime { get; set; }

    /// <summary>Trạng thái HTV ký: P/A (HTVSignStatus).</summary>
    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = "P";

    /// <summary>Ngày TCMS ký số (TCMSSignDTime).</summary>
    public DateTime? TCMSSignDTime { get; set; }

    /// <summary>Trạng thái TCMS ký: P/A (TCMSSignStatus).</summary>
    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = "P";

    /// <summary>Trạng thái chứng từ: P/A1/A2/F/C (PaymentGPSStatus).</summary>
    [Required, MaxLength(10)]
    public string PaymentGPSStatus { get; set; } = PmtGPSStatusConst.Status.Pending;

    /// <summary>Đường dẫn tệp thanh toán đã ký (FilePath).</summary>
    [MaxLength(300)]
    public string? FilePath { get; set; }

    public DateTime? App1DTime { get; set; }
    [MaxLength(100)]
    public string? App1By { get; set; }

    public DateTime? App2DTime { get; set; }
    [MaxLength(100)]
    public string? App2By { get; set; }

    public DateTime? CancelDTime { get; set; }
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentGPSDetail> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết thanh toán phí quản lý GPS theo VIN (Pmt_PaymentGPSDetail).
/// </summary>
public class PmtPaymentGPSDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtPaymentGPSId { get; set; }
    [JsonIgnore]
    public PmtPaymentGPS? Header { get; set; }

    /// <summary>Số chứng từ thanh toán GPS (PaymentGPSNo).</summary>
    [Required, MaxLength(60)]
    public string PaymentGPSNo { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(50)]
    public string? ModelCode { get; set; }
    [MaxLength(150)]
    public string? ModelName { get; set; }
    [MaxLength(60)]
    public string? SpecCode { get; set; }
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã thiết bị GPS (GPSID).</summary>
    [MaxLength(60)]
    public string? GPSID { get; set; }

    /// <summary>Ngày map GPS (GPSStartDate).</summary>
    [MaxLength(20)]
    public string? GPSStartDate { get; set; }

    /// <summary>Ngày khai báo bán lẻ (RetailDate).</summary>
    [MaxLength(20)]
    public string? RetailDate { get; set; }

    /// <summary>Số ngày tính phí GPS dự kiến (PlanCostGPSDate).</summary>
    public int PlanCostGPSDate { get; set; }

    /// <summary>Đơn giá phí quản lý GPS (PriceGPS).</summary>
    public decimal PriceGPS { get; set; }

    /// <summary>Số hợp đồng GPS (ContractGPS).</summary>
    [MaxLength(60)]
    public string? ContractGPS { get; set; }

    /// <summary>Ngày bắt đầu tính phí GPS (CostGPSStartDate).</summary>
    [MaxLength(20)]
    public string? CostGPSStartDate { get; set; }

    /// <summary>Ngày kết thúc tính phí GPS (CostGPSEndDate).</summary>
    [MaxLength(20)]
    public string? CostGPSEndDate { get; set; }

    /// <summary>Số ngày khấu trừ (DeductDate).</summary>
    public int DeductDate { get; set; }

    /// <summary>Số ngày tính phí GPS thực tế (ActualCostGPSDate).</summary>
    public int ActualCostGPSDate { get; set; }

    /// <summary>Thành tiền phí quản lý GPS (AmountGPS).</summary>
    public decimal AmountGPS { get; set; }

    /// <summary>Trạng thái chi tiết: P/A1/A2/F/C (PaymentGPSDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string PaymentGPSDtlStatus { get; set; } = PmtGPSStatusConst.Status.Pending;

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
