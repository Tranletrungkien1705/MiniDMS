using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ Pmt_TransportIns — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs:18525, 19039).
/// </summary>
public static class PmtTransportInsConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Rejected = "R";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Đã duyệt C1 (A1)",
            [Approved2] = "Đã duyệt C2 (A2)",
            [Finished] = "Hoàn tất ký (F)",
            [Rejected] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => !string.IsNullOrWhiteSpace(status) && Labels.TryGetValue(status, out var label) ? label : (status ?? "-");
    }

    public static class SignStatus
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ ký (P)",
            [Approved] = "Đã ký (A)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => !string.IsNullOrWhiteSpace(status) && Labels.TryGetValue(status, out var label) ? label : (status ?? "-");
    }
}

/// <summary>
/// Thực thể Pmt_TransportIns — Thanh toán phí bảo hiểm &amp; vận chuyển xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Pmt_TransportIns.cs + PmtTransportInsController.cs.
/// </summary>
public class PmtTransportIns : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số chứng từ thanh toán bảo hiểm VC — khóa nghiệp vụ duy nhất trong Org (TransportInsNo).</summary>
    [Required, MaxLength(60)]
    public string TransportInsNo { get; set; } = "";

    /// <summary>Tháng thanh toán định dạng yyyy-MM (PmtMonth).</summary>
    [Required, MaxLength(20)]
    public string PmtMonth { get; set; } = "";

    /// <summary>Tháng thanh toán hiển thị giao diện MM/yyyy (PmtMonthView).</summary>
    [MaxLength(20)]
    public string? PmtMonthView { get; set; }

    /// <summary>Ngày tạo chứng từ (CreateDateTime).</summary>
    public DateTime CreateDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo chứng từ (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Tổng tiền trước VAT (TotalAmount).</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Thuế suất VAT % (VAT).</summary>
    public decimal VAT { get; set; } = 8m;

    /// <summary>Tiền thuế VAT (UnitPriceVAT).</summary>
    public decimal UnitPriceVAT { get; set; }

    /// <summary>Tổng tiền sau VAT (TotalAmountVAT).</summary>
    public decimal TotalAmountVAT { get; set; }

    /// <summary>Ngày HTV ký duyệt (HTVSignDTime).</summary>
    public DateTime? HTVSignDTime { get; set; }

    /// <summary>Trạng thái HTV ký: P / A / C (HTVSignStatus).</summary>
    [Required, MaxLength(10)]
    public string HTVSignStatus { get; set; } = PmtTransportInsConst.SignStatus.Pending;

    /// <summary>Ngày TCMS ký duyệt (TCMSSignDTime).</summary>
    public DateTime? TCMSSignDTime { get; set; }

    /// <summary>Trạng thái TCMS ký: P / A / C (TCMSSignStatus).</summary>
    [Required, MaxLength(10)]
    public string TCMSSignStatus { get; set; } = PmtTransportInsConst.SignStatus.Pending;

    /// <summary>Trạng thái chứng từ: P / A1 / A2 / F / C (TransportInsStatus).</summary>
    [Required, MaxLength(10)]
    public string TransportInsStatus { get; set; } = PmtTransportInsConst.Status.Pending;

    /// <summary>Đường dẫn file chứng từ đã ký (FilePath).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Ghi chú chứng từ.</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtTransportInsDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Pmt_TransportInsDetail — Chi tiết thanh toán bảo hiểm vận chuyển theo VIN.
/// Port 1:1 từ 2023.3.DMS.Sales: Pmt_TransportInsDetail (Pmt_TransportIns.cs:26-56).
/// </summary>
public class PmtTransportInsDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int PmtTransportInsId { get; set; }

    [JsonIgnore]
    public PmtTransportIns? Header { get; set; }

    /// <summary>Số chứng từ thanh toán tham chiếu master (TransportInsNo).</summary>
    [Required, MaxLength(60)]
    public string TransportInsNo { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Số biên bản giao nhận (DlvMnNo).</summary>
    [MaxLength(60)]
    public string? DlvMnNo { get; set; }

    /// <summary>Mã xe (CarId).</summary>
    [MaxLength(50)]
    public string? CarId { get; set; }

    /// <summary>Tên tỉnh đến (TProvinceName).</summary>
    [MaxLength(120)]
    public string? TProvinceName { get; set; }

    /// <summary>Ngày đến theo định mức (ExpectedDlvEndDate).</summary>
    public DateTime? ExpectedDlvEndDate { get; set; }

    /// <summary>Ngày đến thực tế (InvEndDate).</summary>
    public DateTime? InvEndDate { get; set; }

    /// <summary>Phí vận chuyển (TransportCost).</summary>
    public decimal TransportCost { get; set; }

    /// <summary>Tiền phạt giao chậm (DelayPenaty).</summary>
    public decimal DelayPenaty { get; set; }

    /// <summary>Lý do sửa nơi đến (FProvinceRemark).</summary>
    [MaxLength(300)]
    public string? FProvinceRemark { get; set; }

    /// <summary>Lý do sửa ngày định mức (StandardRemark).</summary>
    [MaxLength(300)]
    public string? StandardRemark { get; set; }

    /// <summary>Ghi chú chi tiết (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Mã model (ModelCode).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Tên model (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã spec (SpecCode).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả spec (SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã kho đi (FStorageCode).</summary>
    [MaxLength(50)]
    public string? FStorageCode { get; set; }

    /// <summary>Tên tỉnh đi (FProvinceName).</summary>
    [MaxLength(120)]
    public string? FProvinceName { get; set; }

    /// <summary>Mã kho đến (TStorageCode).</summary>
    [MaxLength(50)]
    public string? TStorageCode { get; set; }

    /// <summary>Ngày xuất kho (InvStartDate).</summary>
    public DateTime? InvStartDate { get; set; }

    /// <summary>Hạn mức số ngày vận tải (ExpectedDays).</summary>
    public int ExpectedDays { get; set; }

    /// <summary>Số ngày chậm (DelayDate).</summary>
    public int DelayDate { get; set; }

    /// <summary>Giá xe tính bảo hiểm (PriceCar).</summary>
    public decimal PriceCar { get; set; }

    /// <summary>Phí bảo hiểm vận chuyển (InsuranceCost).</summary>
    public decimal InsuranceCost { get; set; }

    /// <summary>Tổng phí của dòng xe (TotalPrice).</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Loại lệnh vận tải (TranspReqType).</summary>
    [MaxLength(40)]
    public string? TranspReqType { get; set; }

    /// <summary>Số động cơ (EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Số hợp đồng bảo hiểm (InsuranceContractNo).</summary>
    [MaxLength(80)]
    public string? InsuranceContractNo { get; set; }

    /// <summary>Trạng thái chi tiết: P / A1 / A2 / F / C (TrasportInsDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string TrasportInsDtlStatus { get; set; } = PmtTransportInsConst.Status.Pending;

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
