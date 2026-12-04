using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Req_RequestInvoice — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.BE.cs:2049-2078 (ReqInvoiceStatus, ReqInvoiceType, ReqInvoiceExportType),
/// Const.Main.BE.cs:1466 (InvoiceStatus).
/// </summary>
public static class ReqRequestInvoiceConst
{
    public static class Status
    {
        public const string Pending = "P";      // Mới tạo
        public const string Issued = "F";       // Đã phát hành
        public const string Replaced = "C";     // Đã thay thế
        public const string Adjusted = "A";     // Đã điều chỉnh
        public const string Reject = "R";       // Đã từ chối / hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Mới tạo (P)",
            [Issued] = "Đã phát hành (F)",
            [Replaced] = "Đã thay thế (C)",
            [Adjusted] = "Đã điều chỉnh (A)",
            [Reject] = "Đã từ chối/hủy (R)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class InvoiceStatus
    {
        public const string Pending = "PENDING";    // Đã cấp số chờ ký
        public const string Approved = "APPROVED";  // Đã ký
        public const string SentTCT = "SENTTCT";    // Đã gửi cơ quan thuế
        public const string Issued = "ISSUED";      // Đã phát hành thành công
        public const string Canceled = "CANCELED";  // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ ký (PENDING)",
            [Approved] = "Đã ký (APPROVED)",
            [SentTCT] = "Đã gửi thuế (SENTTCT)",
            [Issued] = "Đã phát hành (ISSUED)",
            [Canceled] = "Đã hủy (CANCELED)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class InvoiceType
    {
        public const string Base = "BASE";          // Hóa đơn gốc
        public const string Adjusted = "ADJUSTED";  // Hóa đơn điều chỉnh
        public const string Replaced = "REPLACED";  // Hóa đơn thay thế

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Base] = "BASE — Hóa đơn gốc",
            [Adjusted] = "ADJUSTED — Hóa đơn điều chỉnh",
            [Replaced] = "REPLACED — Hóa đơn thay thế"
        };
    }

    public static class ExportType
    {
        public const string Before = "BEFORE";      // Xuất trước: phát hành HĐ xong mới sinh giao dịch giao xe
        public const string After = "AFTER";        // Xuất sau: sinh giao dịch ngay khi lưu đề nghị (PDI bắt buộc = 1)

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Before] = "BEFORE — Xuất trước",
            [After] = "AFTER — Xuất sau"
        };
    }
}

/// <summary>
/// Thực thể Req_RequestInvoice — Đề nghị xuất hóa đơn bán lẻ đại lý (QInvoice / Hóa đơn khác).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:12549-12607 (TblReq_RequestInvoice)
/// - Req_RequestInvoice.cs (53 cột nghiệp vụ)
/// - ReqRequestInvoiceController.cs &amp; ReqInvoice.cs
/// </summary>
public class ReqRequestInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị xuất hóa đơn — khóa nghiệp vụ duy nhất trong Org (ReqInvoiceNo).</summary>
    [Required, MaxLength(50)]
    public string ReqInvoiceNo { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý cache (DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Loại đề nghị hóa đơn: BASE / ADJUSTED / REPLACED (ReqInvoiceType).</summary>
    [Required, MaxLength(30)]
    public string ReqInvoiceType { get; set; } = ReqRequestInvoiceConst.InvoiceType.Base;

    /// <summary>Tên loại hóa đơn (ReqInvoiceTypeName).</summary>
    [MaxLength(150)]
    public string? ReqInvoiceTypeName { get; set; }

    /// <summary>Loại xuất hóa đơn: BEFORE / AFTER (ReqInvoiceExportType).</summary>
    [Required, MaxLength(20)]
    public string ReqInvoiceExportType { get; set; } = ReqRequestInvoiceConst.ExportType.Before;

    /// <summary>Số đề nghị hóa đơn gốc nếu điều chỉnh/thay thế (ReqInvoiceBaseNo).</summary>
    [MaxLength(50)]
    public string? ReqInvoiceBaseNo { get; set; }

    /// <summary>Số hợp đồng bán lẻ đại lý tham chiếu (DlrContractNo).</summary>
    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    /// <summary>Kiểu bán của hợp đồng, vd F7=Bán ngang (SalesType).</summary>
    [MaxLength(20)]
    public string? SalesType { get; set; }

    /// <summary>Mã khách hàng (CustomerCode).</summary>
    [Required, MaxLength(50)]
    public string CustomerCode { get; set; } = "";

    /// <summary>Tên khách hàng sở hữu trên hóa đơn (CustomerName).</summary>
    [Required, MaxLength(250)]
    public string CustomerName { get; set; } = "";

    /// <summary>Loại khách hàng (CustomerType).</summary>
    [MaxLength(30)]
    public string? CustomerType { get; set; }

    /// <summary>Tên loại khách hàng (CustomerTypeName).</summary>
    [MaxLength(150)]
    public string? CustomerTypeName { get; set; }

    /// <summary>Địa chỉ xuất hóa đơn (CustomerAddress).</summary>
    [MaxLength(350)]
    public string? CustomerAddress { get; set; }

    /// <summary>Email nhận hóa đơn điện tử (CustomerEmail).</summary>
    [MaxLength(150)]
    public string? CustomerEmail { get; set; }

    /// <summary>Số điện thoại khách hàng (CustomerPhone).</summary>
    [MaxLength(50)]
    public string? CustomerPhone { get; set; }

    /// <summary>Mã số thuế / CCCD khách hàng (MST).</summary>
    [MaxLength(50)]
    public string? MST { get; set; }

    /// <summary>Mẫu hóa đơn QInvoice (TInvoiceCode).</summary>
    [MaxLength(50)]
    public string? TInvoiceCode { get; set; }

    /// <summary>Mã tra cứu hóa đơn (InvoiceCode).</summary>
    [MaxLength(80)]
    public string? InvoiceCode { get; set; }

    /// <summary>Số hóa đơn đã cấp số (InvoiceNo).</summary>
    [MaxLength(50)]
    public string? InvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn (InvoiceDate).</summary>
    public DateTime? InvoiceDate { get; set; }

    /// <summary>Mẫu số hóa đơn (InvoiceSign).</summary>
    [MaxLength(50)]
    public string? InvoiceSign { get; set; }

    /// <summary>Ký hiệu hóa đơn (FormNo).</summary>
    [MaxLength(50)]
    public string? FormNo { get; set; }

    /// <summary>Trạng thái hóa đơn: PENDING / APPROVED / SENTTCT / ISSUED / CANCELED (InvoiceStatus).</summary>
    [MaxLength(30)]
    public string? InvoiceStatus { get; set; }

    /// <summary>Tên trạng thái hóa đơn (InvoiceStatusName).</summary>
    [MaxLength(150)]
    public string? InvoiceStatusName { get; set; }

    /// <summary>Số hóa đơn gốc khi điều chỉnh/thay thế (InvoiceBaseNo).</summary>
    [MaxLength(50)]
    public string? InvoiceBaseNo { get; set; }

    /// <summary>Lý do điều chỉnh / thay thế / ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Trạng thái đề nghị: P / F / C / A / R (ReqInvoiceStatus).</summary>
    [Required, MaxLength(10)]
    public string ReqInvoiceStatus { get; set; } = ReqRequestInvoiceConst.Status.Pending;

    /// <summary>Tên trạng thái đề nghị (ReqInvoiceStatusName).</summary>
    [MaxLength(150)]
    public string? ReqInvoiceStatusName { get; set; }

    /// <summary>Cờ đã xuất hóa đơn: 0=Chưa xuất, 1=Đã xuất (FlagInvoice).</summary>
    [Required, MaxLength(5)]
    public string FlagInvoice { get; set; } = "0";

    /// <summary>Cờ xuất hóa đơn qua QInvoice: 1=QInvoice, 0=Khác (FlagIsQInvoice).</summary>
    [Required, MaxLength(5)]
    public string FlagIsQInvoice { get; set; } = "1";

    /// <summary>Cờ kiểm tra PDI: 1=Qua PDI, 0=Không qua PDI (FlagPDI).</summary>
    [Required, MaxLength(5)]
    public string FlagPDI { get; set; } = "1";

    /// <summary>Lý do không qua PDI — bắt buộc nếu FlagPDI=0 (ReasonNotPDI).</summary>
    [MaxLength(500)]
    public string? ReasonNotPDI { get; set; }

    /// <summary>Số lượng xe trên đề nghị (QtyCtrCarId).</summary>
    public int QtyCtrCarId { get; set; }

    /// <summary>Cộng tiền hàng trước VAT (TotalTPBeforeVAT).</summary>
    public decimal TotalTPBeforeVAT { get; set; }

    /// <summary>Tổng tiền thuế GTGT (TotalValVAT).</summary>
    public decimal TotalValVAT { get; set; }

    /// <summary>Tổng cộng tiền thanh toán sau VAT (TotalTPAfterVAT).</summary>
    public decimal TotalTPAfterVAT { get; set; }

    /// <summary>Nội dung lỗi QInvoice trả về nếu có (InvoiceError).</summary>
    [MaxLength(500)]
    public string? InvoiceError { get; set; }

    /// <summary>Ngày duyệt hợp đồng đại lý (dc_ApproveDTime).</summary>
    public DateTime? dc_ApproveDTime { get; set; }

    /// <summary>Ngày ký hợp đồng đại lý (dc_ContractDate).</summary>
    public DateTime? dc_ContractDate { get; set; }

    /// <summary>Đường dẫn file PDF hóa đơn (InvoiceFilePath).</summary>
    [MaxLength(500)]
    public string? InvoiceFilePath { get; set; }

    /// <summary>Tên file PDF hóa đơn (InvoiceFileName).</summary>
    [MaxLength(250)]
    public string? InvoiceFileName { get; set; }

    /// <summary>URL file PDF hóa đơn (InvoiceFileUrl).</summary>
    [MaxLength(500)]
    public string? InvoiceFileUrl { get; set; }

    // ── Audit thời gian / người thực hiện theo từng bước vòng đời hóa đơn ──
    public DateTime CreateDTime { get; set; } = DateTime.Now;
    [MaxLength(100)] public string? CreateBy { get; set; }
    public DateTime? InvoiceDTime { get; set; }
    [MaxLength(100)] public string? InvoiceBy { get; set; }
    public DateTime? IssuedDTime { get; set; }
    [MaxLength(100)] public string? IssuedBy { get; set; }
    public DateTime? ReplacedDTime { get; set; }
    [MaxLength(100)] public string? ReplacedBy { get; set; }
    public DateTime? AdjustedDTime { get; set; }
    [MaxLength(100)] public string? AdjustedBy { get; set; }
    public DateTime? RejectDTime { get; set; }
    [MaxLength(100)] public string? RejectBy { get; set; }
    public DateTime LogLUDTime { get; set; } = DateTime.Now;
    [MaxLength(100)] public string? LogLUBy { get; set; }

    public List<ReqRequestInvoiceDtl> Details { get; set; } = [];
    public List<ReqRequestInvoicePrd> Products { get; set; } = [];
}

/// <summary>
/// Chi tiết xe đề nghị xuất hóa đơn (Req_RequestInvoiceDtl).
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:12609-12641 &amp; Req_RequestInvoiceDtl.cs.
/// </summary>
public class ReqRequestInvoiceDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int ReqRequestInvoiceId { get; set; }

    [JsonIgnore]
    public ReqRequestInvoice? RequestInvoice { get; set; }

    /// <summary>Số đề nghị tham chiếu master (ReqInvoiceNo).</summary>
    [Required, MaxLength(50)]
    public string ReqInvoiceNo { get; set; } = "";

    /// <summary>Mã xe hợp đồng bán lẻ (CtrCarId).</summary>
    [Required, MaxLength(50)]
    public string CtrCarId { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Nhãn hiệu xe (BrandName).</summary>
    [MaxLength(100)]
    public string? BrandName { get; set; } = "HYUNDAI";

    /// <summary>Loại xe CKD/CBU (CarType).</summary>
    [MaxLength(30)]
    public string? CarType { get; set; }

    /// <summary>Giá bán trước VAT (UPBeforeVAT).</summary>
    public decimal UPBeforeVAT { get; set; }

    /// <summary>Thuế suất % VAT (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    /// <summary>Tiền thuế VAT (ValVAT).</summary>
    public decimal ValVAT { get; set; }

    /// <summary>Giá bán sau VAT (UPAfterVAT).</summary>
    public decimal UPAfterVAT { get; set; }

    /// <summary>Trạng thái chi tiết đề nghị: P / F / C / A / R (ReqInvoiceDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string ReqInvoiceDtlStatus { get; set; } = ReqRequestInvoiceConst.Status.Pending;

    [MaxLength(80)] public string? ModelCode { get; set; }
    [MaxLength(150)] public string? ModelName { get; set; }
    [MaxLength(80)] public string? SpecCode { get; set; }
    [MaxLength(250)] public string? SpecDescription { get; set; }
    [MaxLength(50)] public string? ColorCode { get; set; }
    [MaxLength(50)] public string? ColorExtCode { get; set; }
    [MaxLength(100)] public string? ColorExtNameVN { get; set; }
    [MaxLength(50)] public string? ColorIntCode { get; set; }
    [MaxLength(100)] public string? ColorIntNameVN { get; set; }
    [MaxLength(150)] public string? ColorName { get; set; }
    [MaxLength(80)] public string? EngineNo { get; set; }
    [MaxLength(20)] public string? NumberOfSeats { get; set; }
    [MaxLength(80)] public string? HTCInvoiceNo { get; set; }
    public DateTime? HTCInvoiceDate { get; set; }
    [MaxLength(10)] public string? ProductionYearActual { get; set; }
    [MaxLength(80)] public string? CQNo { get; set; }
    [MaxLength(80)] public string? FGFormNo { get; set; }
    [MaxLength(150)] public string? VINInfo { get; set; }
    public DateTime LogLUDTime { get; set; } = DateTime.Now;
    [MaxLength(100)] public string? LogLUBy { get; set; }
}

/// <summary>
/// Chi tiết hàng hóa / phụ kiện / chiết khấu kèm hóa đơn (Req_RequestInvoicePrd).
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:12643-12660 &amp; Req_RequestInvoicePrd.cs.
/// </summary>
public class ReqRequestInvoicePrd : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int ReqRequestInvoiceId { get; set; }

    [JsonIgnore]
    public ReqRequestInvoice? RequestInvoice { get; set; }

    [Required, MaxLength(50)]
    public string ReqInvoiceNo { get; set; } = "";

    /// <summary>STT dòng hàng hóa (Idx).</summary>
    public int Idx { get; set; }

    /// <summary>Mã hàng hóa / dịch vụ (ProductCode).</summary>
    [Required, MaxLength(80)]
    public string ProductCode { get; set; } = "";

    /// <summary>Tên hàng hóa / dịch vụ (ProductName).</summary>
    [Required, MaxLength(250)]
    public string ProductName { get; set; } = "";

    /// <summary>Đơn vị tính (Unit).</summary>
    [MaxLength(50)]
    public string? Unit { get; set; } = "Cái";

    /// <summary>Số lượng (Qty).</summary>
    public decimal Qty { get; set; } = 1m;

    /// <summary>Thuế suất % VAT (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    /// <summary>Đơn giá trước VAT (UP).</summary>
    public decimal UP { get; set; }

    /// <summary>Thành tiền trước VAT (TPBeforeVAT).</summary>
    public decimal TPBeforeVAT { get; set; }

    /// <summary>Tiền thuế VAT (ValVAT).</summary>
    public decimal ValVAT { get; set; }

    /// <summary>Thành tiền sau VAT (TPAfterVAT).</summary>
    public decimal TPAfterVAT { get; set; }

    /// <summary>Là hàng hóa: 1=Hàng hóa, 0=Ghi chú/Khác (FlagIsProduct).</summary>
    [Required, MaxLength(5)]
    public string FlagIsProduct { get; set; } = "1";

    /// <summary>Cờ dòng chiết khấu: 1=Chiết khấu, 0=Không (FlagIsDiscount).</summary>
    [Required, MaxLength(5)]
    public string FlagIsDiscount { get; set; } = "0";

    public DateTime LogLUDTime { get; set; } = DateTime.Now;
    [MaxLength(100)] public string? LogLUBy { get; set; }
}
