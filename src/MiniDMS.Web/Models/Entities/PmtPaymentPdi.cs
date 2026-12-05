using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Pmt_PaymentPDI — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:18515-18555 (PmtPDIStatus, HTVSignStatus, TCMSSignStatus).
/// </summary>
public static class PmtPaymentPdiConst
{
    public static class Status
    {
        public const string Pending = "P";      // Chờ duyệt
        public const string Approved1 = "A1";   // Đã duyệt cấp 1
        public const string Approved2 = "A2";   // Đã duyệt cấp 2
        public const string Finished = "F";     // Đã ký hoàn tất
        public const string Rejected = "R";     // Từ chối
        public const string Cancel = "C";       // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Duyệt C1 (A1)",
            [Approved2] = "Duyệt C2 (A2)",
            [Finished] = "Hoàn tất (F)",
            [Rejected] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class SignStatus
    {
        public const string Pending = "P";
        public const string Approved = "A";

        public static string Get(string? status) => status == Approved ? "Đã ký (A)" : "Chờ ký (P)";
    }
}

/// <summary>
/// Thực thể Pmt_PaymentPDI — Bảng kê thanh toán chi phí kiểm tra PDI và Rửa xe.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:17173-17212 (TblPmt_PaymentPDI)
/// - Pmt_PaymentPDI.cs &amp; PmtPaymentPDIController.cs &amp; PaymentPDI.cs
/// </summary>
public class PmtPaymentPdi : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số thanh toán PDI — khóa duy nhất trong Org (PmtPDINo).</summary>
    [Required, MaxLength(50)]
    public string PmtPDINo { get; set; } = "";

    /// <summary>Tháng thanh toán dạng yyyy-MM-01 (PmtMonth).</summary>
    public DateTime PmtMonth { get; set; } = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    /// <summary>Ngày tạo phiếu (CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo phiếu (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Kỳ thanh toán từ ngày (PmtPeriodStartDTime).</summary>
    public DateTime PmtPeriodStartDTime { get; set; } = DateTime.Today.AddDays(-7);

    /// <summary>Kỳ thanh toán đến ngày (PmtPeriodEndDTime).</summary>
    public DateTime PmtPeriodEndDTime { get; set; } = DateTime.Today;

    /// <summary>Thuế suất VAT (%) (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    /// <summary>Tổng tiền PDI nhập trước VAT = SUM(PDINAmount).</summary>
    public decimal PDINTotalAmount { get; set; }

    /// <summary>Tổng tiền PDI xuất trước VAT = SUM(PDIXAmount).</summary>
    public decimal PDIXTotalAmount { get; set; }

    /// <summary>Tổng tiền PDI trước VAT = SUM(PDIAmount).</summary>
    public decimal PDITotalAmount { get; set; }

    /// <summary>Tổng tiền rửa xe trước VAT = SUM(RXAmount).</summary>
    public decimal RXTotalAmount { get; set; }

    /// <summary>Trạng thái HTV ký số: P=Chờ ký, A=Đã ký (HTVSignStatus).</summary>
    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = PmtPaymentPdiConst.SignStatus.Pending;

    /// <summary>Ngày HTV ký số (HTVSignDTime).</summary>
    public DateTime? HTVSignDTime { get; set; }

    /// <summary>Người HTV ký số (HTVSignBy).</summary>
    [MaxLength(100)]
    public string? HTVSignBy { get; set; }

    /// <summary>Trạng thái TCMS ký số: P=Chờ ký, A=Đã ký (TCMSSignStatus).</summary>
    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = PmtPaymentPdiConst.SignStatus.Pending;

    /// <summary>Ngày TCMS ký số (TCMSSignDTime).</summary>
    public DateTime? TCMSSignDTime { get; set; }

    /// <summary>Người TCMS ký số (TCMSSignBy).</summary>
    [MaxLength(100)]
    public string? TCMSSignBy { get; set; }

    /// <summary>Đường dẫn file chi phí PDI đã ký (PDIFilePath).</summary>
    [MaxLength(500)]
    public string? PDIFilePath { get; set; }

    /// <summary>Đường dẫn file chi phí rửa xe đã ký (RXFilePath).</summary>
    [MaxLength(500)]
    public string? RXFilePath { get; set; }

    /// <summary>Trạng thái thanh toán: P, A1, A2, F, R, C (PmtPDIStatus).</summary>
    [Required, MaxLength(10)]
    public string PmtPDIStatus { get; set; } = PmtPaymentPdiConst.Status.Pending;

    /// <summary>Ngày duyệt cấp 1 (App1DTime).</summary>
    public DateTime? App1DTime { get; set; }

    /// <summary>Người duyệt cấp 1 (App1By).</summary>
    [MaxLength(100)]
    public string? App1By { get; set; }

    /// <summary>Ngày duyệt cấp 2 (App2DTime).</summary>
    public DateTime? App2DTime { get; set; }

    /// <summary>Người duyệt cấp 2 (App2By).</summary>
    [MaxLength(100)]
    public string? App2By { get; set; }

    /// <summary>Ngày từ chối (RejectDTime).</summary>
    public DateTime? RejectDTime { get; set; }

    /// <summary>Người từ chối (RejectBy).</summary>
    [MaxLength(100)]
    public string? RejectBy { get; set; }

    /// <summary>File hóa đơn PDI (PDIFileInvPath).</summary>
    [MaxLength(500)]
    public string? PDIFileInvPath { get; set; }

    /// <summary>Ngày upload hóa đơn PDI (PDIFileInvUpDTime).</summary>
    public DateTime? PDIFileInvUpDTime { get; set; }

    /// <summary>Người upload hóa đơn PDI (PDIFileInvUpBy).</summary>
    [MaxLength(100)]
    public string? PDIFileInvUpBy { get; set; }

    /// <summary>File hóa đơn rửa xe (RXFileInvPath).</summary>
    [MaxLength(500)]
    public string? RXFileInvPath { get; set; }

    /// <summary>Ngày upload hóa đơn rửa xe (RXFileInvUpDTime).</summary>
    public DateTime? RXFileInvUpDTime { get; set; }

    /// <summary>Người upload hóa đơn rửa xe (RXFileInvUpBy).</summary>
    [MaxLength(100)]
    public string? RXFileInvUpBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentPdiDetail> Details { get; set; } = [];

    [NotMapped]
    public decimal PDINTotalAmountAfterVAT => Math.Round(PDINTotalAmount * (1m + VAT / 100m), 0);
    [NotMapped]
    public decimal PDIXTotalAmountAfterVAT => Math.Round(PDIXTotalAmount * (1m + VAT / 100m), 0);
    [NotMapped]
    public decimal PDITotalAmountAfterVAT => Math.Round(PDITotalAmount * (1m + VAT / 100m), 0);
    [NotMapped]
    public decimal RXTotalAmountAfterVAT => Math.Round(RXTotalAmount * (1m + VAT / 100m), 0);
}

/// <summary>
/// Thực thể Pmt_PaymentPDIDetail — Chi tiết chi phí PDI nhập/xuất và Rửa xe theo từng VIN.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:17214-17238 (TblPmt_PaymentPDIDetail).
/// </summary>
public class PmtPaymentPdiDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtPaymentPdiId { get; set; }

    [JsonIgnore]
    public PmtPaymentPdi? PaymentPdi { get; set; }

    /// <summary>Số thanh toán PDI (PmtPDINo).</summary>
    [Required, MaxLength(50)]
    public string PmtPDINo { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe (CarId).</summary>
    [MaxLength(50)]
    public string? CarId { get; set; }

    /// <summary>RefNo nhập kho khởi tạo (RefNoInit).</summary>
    [MaxLength(50)]
    public string? RefNoInit { get; set; }

    /// <summary>Mã kho khởi tạo (StorageCodeInit).</summary>
    [MaxLength(50)]
    public string? StorageCodeInit { get; set; }

    /// <summary>Ngày nhập kho khởi tạo (StorageDateInit).</summary>
    public DateTime? StorageDateInit { get; set; }

    /// <summary>Ngày hóa đơn nhà máy (InvoiceFactoryDate).</summary>
    public DateTime? InvoiceFactoryDate { get; set; }

    /// <summary>RefNo tính phí (RefNoCost).</summary>
    [MaxLength(50)]
    public string? RefNoCost { get; set; }

    /// <summary>Mã kho tính phí (StorageCodeCost).</summary>
    [MaxLength(50)]
    public string? StorageCodeCost { get; set; }

    /// <summary>RefNo xuất kho (RefNoOut).</summary>
    [MaxLength(50)]
    public string? RefNoOut { get; set; }

    /// <summary>Mã kho xuất (StorageCodeOut).</summary>
    [MaxLength(50)]
    public string? StorageCodeOut { get; set; }

    /// <summary>Ngày xuất kho (StorageDateOut).</summary>
    public DateTime? StorageDateOut { get; set; }

    /// <summary>Số lệnh xuất xe (DeliveryOrderNo).</summary>
    [MaxLength(50)]
    public string? DeliveryOrderNo { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Chi phí PDI nhập kho (PDINAmount).</summary>
    public decimal PDINAmount { get; set; }

    /// <summary>Chi phí PDI xuất kho (PDIXAmount).</summary>
    public decimal PDIXAmount { get; set; }

    /// <summary>Tổng chi phí PDI = PDINAmount + PDIXAmount (PDIAmount).</summary>
    public decimal PDIAmount { get; set; }

    /// <summary>Chi phí rửa xe khi xuất kho (RXAmount).</summary>
    public decimal RXAmount { get; set; }

    /// <summary>Tổng cộng chi tiết = PDIAmount + RXAmount (TotalAmount).</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Ghi chú dòng xe (Remark).</summary>
    [MaxLength(300)]
    public string? Remark { get; set; }

    /// <summary>Mã model hiển thị (ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Tên model hiển thị (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Spec thực tế (ActualSpec).</summary>
    [MaxLength(50)]
    public string? ActualSpec { get; set; }

    /// <summary>Mô tả spec (ActualSpecDescription).</summary>
    [MaxLength(200)]
    public string? ActualSpecDescription { get; set; }

    /// <summary>Mã màu (ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu ngoại thất (ColorExtNameVN).</summary>
    [MaxLength(100)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Loại lắp ráp (AssemblyStatus).</summary>
    [MaxLength(20)]
    public string? AssemblyStatus { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
