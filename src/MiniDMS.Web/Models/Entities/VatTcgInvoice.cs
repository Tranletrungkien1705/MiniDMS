using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho VAT_TCGInvoice — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class VatTcgInvoiceConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";
        public const string Finished = "F";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ phát hành (P)",
            [Approved] = "Đã phát hành (A)",
            [Cancel] = "Đã thu hồi/hủy (C)",
            [Finished] = "Hoàn thành (F)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class SourceCode
    {
        public const string InvoiceRoot = "INVOICEROOT";
        public const string InvoiceReplace = "INVOICEREPLACE";
        public const string InvoiceAdj = "INVOICEADJ";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [InvoiceRoot] = "HĐ gốc (INVOICEROOT)",
            [InvoiceReplace] = "HĐ thay thế (INVOICEREPLACE)",
            [InvoiceAdj] = "HĐ điều chỉnh (INVOICEADJ)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class InvoiceIdType
    {
        public const string TCG = "TCG";
        public const string HTC = "HTC";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [TCG] = "TCG",
            [HTC] = "HTC",
        };
    }

    public static class AdjType
    {
        public const string Normal = "NORMAL";
        public const string AdjIncrease = "ADJINCREASE";
        public const string AdjDecrease = "ADJDESCREASE";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Normal] = "Thông thường (NORMAL)",
            [AdjIncrease] = "Điều chỉnh tăng (ADJINCREASE)",
            [AdjDecrease] = "Điều chỉnh giảm (ADJDESCREASE)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể VAT_TCGInvoice — Hóa đơn VAT TCG xuất cho khách hàng / đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: VAT_TCGInvoice.cs.
/// </summary>
public class VatTcgInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tham chiếu hóa đơn — khóa nghiệp vụ duy nhất trong Org (VAT_TCGInvoice.TCGInvoiceCode).</summary>
    [Required, MaxLength(60)]
    public string TCGInvoiceCode { get; set; } = "";

    /// <summary>Pháp nhân 1=HTC, 2=HTV (VAT_TCGInvoice.FlagisHTC).</summary>
    [Required, MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Cờ không kiểm tra ĐNGT 0/1 (VAT_TCGInvoice.FlagNotCheckDocReq).</summary>
    [MaxLength(5)]
    public string FlagNotCheckDocReq { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Ngày tạo (VAT_TCGInvoice.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Số hóa đơn (VAT_TCGInvoice.TCGInvoiceNo).</summary>
    [MaxLength(60)]
    public string? TCGInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn (VAT_TCGInvoice.TCGInvoiceDate).</summary>
    public DateTime? TCGInvoiceDate { get; set; }

    /// <summary>Ký hiệu hóa đơn (VAT_TCGInvoice.InvoiceIDCode).</summary>
    [MaxLength(40)]
    public string? InvoiceIDCode { get; set; }

    /// <summary>Thuế suất % (VAT_TCGInvoice.VAT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal VAT { get; set; } = 10m;

    /// <summary>Cộng tiền hàng (VAT_TCGInvoice.CongTien_Hang).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal CongTien_Hang { get; set; }

    /// <summary>Cộng tiền thuế GTGT (VAT_TCGInvoice.CongTien_ThueGTGT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal CongTien_ThueGTGT { get; set; }

    /// <summary>Tổng cộng tiền thanh toán (VAT_TCGInvoice.CongTien_TT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal CongTien_TT { get; set; }

    /// <summary>Trạng thái hóa đơn: P/A/C/F (VAT_TCGInvoice.VatTCGStatus).</summary>
    [MaxLength(10)]
    public string VatTCGStatus { get; set; } = VatTcgInvoiceConst.Status.Pending;

    /// <summary>Mã loại hóa đơn nguồn (VAT_TCGInvoice.SourceInvoiceCode).</summary>
    [MaxLength(50)]
    public string? SourceInvoiceCode { get; set; }

    /// <summary>Tên loại hóa đơn nguồn (VAT_TCGInvoice.SourceInvoiceName).</summary>
    [MaxLength(150)]
    public string? SourceInvoiceName { get; set; }

    /// <summary>Số hóa đơn gốc (VAT_TCGInvoice.Root_TCGInvoiceNo).</summary>
    [MaxLength(60)]
    public string? Root_TCGInvoiceNo { get; set; }

    /// <summary>Số tra cứu HĐĐT (VAT_TCGInvoice.OS_HDDT_InvoiceCode).</summary>
    [MaxLength(100)]
    public string? OS_HDDT_InvoiceCode { get; set; }

    /// <summary>Số tra cứu HĐ gốc (VAT_TCGInvoice.Root_OS_HDDT_InvoiceCode).</summary>
    [MaxLength(100)]
    public string? Root_OS_HDDT_InvoiceCode { get; set; }

    /// <summary>Ngày hóa đơn gốc (VAT_TCGInvoice.Root_TCGInvoiceDate).</summary>
    public DateTime? Root_TCGInvoiceDate { get; set; }

    /// <summary>Ký hiệu hóa đơn gốc (VAT_TCGInvoice.Root_InvoiceIDCode).</summary>
    [MaxLength(40)]
    public string? Root_InvoiceIDCode { get; set; }

    /// <summary>Kiểu điều chỉnh NORMAL/REPLACE/ADJUST (VAT_TCGInvoice.InvoiceAdjType).</summary>
    [MaxLength(30)]
    public string InvoiceAdjType { get; set; } = VatTcgInvoiceConst.AdjType.Normal;

    /// <summary>Lý do thay thế / điều chỉnh (VAT_TCGInvoice.Adj_DeleteReason).</summary>
    [MaxLength(500)]
    public string? Adj_DeleteReason { get; set; }

    /// <summary>Nội dung trước điều chỉnh (VAT_TCGInvoice.BeforeAdj_DeleteRemark).</summary>
    [MaxLength(500)]
    public string? BeforeAdj_DeleteRemark { get; set; }

    /// <summary>Nội dung sau điều chỉnh (VAT_TCGInvoice.AfterAdj_DeleteRemark).</summary>
    [MaxLength(500)]
    public string? AfterAdj_DeleteRemark { get; set; }

    /// <summary>Người duyệt/phát hành (VAT_TCGInvoice.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày duyệt/phát hành (VAT_TCGInvoice.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Số bản in hóa đơn (VAT_TCGInvoice.InvoicePrintNo).</summary>
    [MaxLength(60)]
    public string? InvoicePrintNo { get; set; }

    /// <summary>Người tạo (VAT_TCGInvoice.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Loại hóa đơn GTGT/CHUYENGIAO (VAT_TCGInvoice.InvoiceIDType).</summary>
    [MaxLength(40)]
    public string? InvoiceIDType { get; set; }

    /// <summary>Mã tham chiếu hóa đơn bị thay thế/điều chỉnh (VAT_TCGInvoice.RefNo).</summary>
    [MaxLength(60)]
    public string? RefNo { get; set; }

    /// <summary>Đơn vị bán (VAT_TCGInvoice.DonViBan).</summary>
    [MaxLength(200)]
    public string? DonViBan { get; set; }

    /// <summary>Địa chỉ đơn vị bán (VAT_TCGInvoice.DonViBan_DiaChi).</summary>
    [MaxLength(300)]
    public string? DonViBan_DiaChi { get; set; }

    /// <summary>MST đơn vị bán (VAT_TCGInvoice.DonViBan_MaSoThue).</summary>
    [MaxLength(50)]
    public string? DonViBan_MaSoThue { get; set; }

    /// <summary>Họ tên người mua hàng (VAT_TCGInvoice.MuaHang_Ten).</summary>
    [MaxLength(200)]
    public string? MuaHang_Ten { get; set; }

    /// <summary>Đơn vị bên mua hàng (VAT_TCGInvoice.MuaHang_DonVi).</summary>
    [MaxLength(200)]
    public string? MuaHang_DonVi { get; set; }

    /// <summary>Địa chỉ bên mua hàng (VAT_TCGInvoice.MuaHang_DiaChi).</summary>
    [MaxLength(300)]
    public string? MuaHang_DiaChi { get; set; }

    /// <summary>Hình thức thanh toán bên mua (VAT_TCGInvoice.MuaHang_HinhThucTT).</summary>
    [MaxLength(100)]
    public string? MuaHang_HinhThucTT { get; set; }

    /// <summary>MST bên mua hàng (VAT_TCGInvoice.MuaHang_MST).</summary>
    [MaxLength(50)]
    public string? MuaHang_MST { get; set; }

    /// <summary>Số tài khoản bên mua hàng (VAT_TCGInvoice.MuaHang_SoTK).</summary>
    [MaxLength(80)]
    public string? MuaHang_SoTK { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<VatTcgInvoiceDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể VAT_TCGInvoiceDetail — Chi tiết xe trên hóa đơn VAT TCG.
/// Port 1:1 từ 2023.3.DMS.Sales: VAT_TCGInvoiceDetail.cs.
/// </summary>
public class VatTcgInvoiceDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int VatTcgInvoiceId { get; set; }
    [JsonIgnore]
    public VatTcgInvoice? Header { get; set; }

    /// <summary>Mã tham chiếu hóa đơn (VAT_TCGInvoiceDetail.TCGInvoiceCode).</summary>
    [Required, MaxLength(60)]
    public string TCGInvoiceCode { get; set; } = "";

    /// <summary>VIN (VAT_TCGInvoiceDetail.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Giá xe hóa đơn (VAT_TCGInvoiceDetail.TCGUnitPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TCGUnitPrice { get; set; }

    /// <summary>Thuế suất % (VAT_TCGInvoiceDetail.TCGVAT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TCGVAT { get; set; } = 10m;

    /// <summary>Nhãn hiệu (VAT_TCGInvoiceDetail.BrandName).</summary>
    [MaxLength(100)]
    public string? BrandName { get; set; }

    /// <summary>Loại xe (VAT_TCGInvoiceDetail.CarType).</summary>
    [MaxLength(100)]
    public string? CarType { get; set; }

    /// <summary>Ngày thông quan (VAT_TCGInvoiceDetail.CustomsClearanceDate).</summary>
    public DateTime? CustomsClearanceDate { get; set; }

    /// <summary>Số hóa đơn nhà máy (VAT_TCGInvoiceDetail.InvoiceNoFactory).</summary>
    [MaxLength(60)]
    public string? InvoiceNoFactory { get; set; }

    /// <summary>Số tra cứu hóa đơn NM (VAT_TCGInvoiceDetail.InvoiceFactorySearch).</summary>
    [MaxLength(100)]
    public string? InvoiceFactorySearch { get; set; }

    /// <summary>Tháng sản xuất (VAT_TCGInvoiceDetail.ProductionMonth).</summary>
    [MaxLength(20)]
    public string? ProductionMonth { get; set; }

    /// <summary>Mã Spec (VAT_TCGInvoiceDetail.SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả spec (VAT_TCGInvoiceDetail.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Số máy (VAT_TCGInvoiceDetail.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Spec thực tế (VAT_TCGInvoiceDetail.ActualSpec).</summary>
    [MaxLength(50)]
    public string? ActualSpec { get; set; }

    /// <summary>Mô tả thực tế (VAT_TCGInvoiceDetail.AC_SpecDescription).</summary>
    [MaxLength(200)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Đơn giá chưa VAT (VAT_TCGInvoiceDetail.DonGia).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DonGia { get; set; }

    /// <summary>Tiền thuế GTGT (VAT_TCGInvoiceDetail.TienThueGTGT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TienThueGTGT { get; set; }

    /// <summary>Năm sản xuất (VAT_TCGInvoiceDetail.ProductionYear).</summary>
    [MaxLength(10)]
    public string? ProductionYear { get; set; }

    /// <summary>Số hóa đơn (VAT_TCGInvoiceDetail.TCGInvoiceNo).</summary>
    [MaxLength(60)]
    public string? TCGInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn (VAT_TCGInvoiceDetail.TCGInvoiceDate).</summary>
    public DateTime? TCGInvoiceDate { get; set; }

    /// <summary>Người duyệt (VAT_TCGInvoiceDetail.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày duyệt (VAT_TCGInvoiceDetail.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Trạng thái chi tiết: P/A/C/F (VAT_TCGInvoiceDetail.TCGStatusDetail).</summary>
    [MaxLength(10)]
    public string TCGStatusDetail { get; set; } = VatTcgInvoiceConst.Status.Pending;

    /// <summary>Số HĐ chuyển giao (VAT_TCGInvoiceDetail.InvoiceNoTransferred).</summary>
    [MaxLength(60)]
    public string? InvoiceNoTransferred { get; set; }

    /// <summary>Ngày HĐ chuyển giao (VAT_TCGInvoiceDetail.InvoiceTransferredDate).</summary>
    public DateTime? InvoiceTransferredDate { get; set; }

    /// <summary>Link tra cứu HĐ chuyển giao (VAT_TCGInvoiceDetail.InvoiceTransferredSearch).</summary>
    [MaxLength(150)]
    public string? InvoiceTransferredSearch { get; set; }

    /// <summary>Tổng tiền thuế GTGT (VAT_TCGInvoiceDetail.TongTienGTGT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTienGTGT { get; set; }

    /// <summary>Pháp nhân (VAT_TCGInvoiceDetail.FlagisHTC).</summary>
    [MaxLength(5)]
    public string? FlagisHTC { get; set; }

    /// <summary>Mã model (VAT_TCGInvoiceDetail.ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Số serial (VAT_TCGInvoiceDetail.SerialNo).</summary>
    [MaxLength(60)]
    public string? SerialNo { get; set; }

    /// <summary>Mã màu kết hợp (VAT_TCGInvoiceDetail.ColorCodeCombine).</summary>
    [MaxLength(50)]
    public string? ColorCodeCombine { get; set; }

    /// <summary>Tên màu kết hợp (VAT_TCGInvoiceDetail.ColorNameCombine).</summary>
    [MaxLength(150)]
    public string? ColorNameCombine { get; set; }

    /// <summary>Kho hiện tại (VAT_TCGInvoiceDetail.StorageCodeCurrent).</summary>
    [MaxLength(50)]
    public string? StorageCodeCurrent { get; set; }

    /// <summary>Số ĐNGT (VAT_TCGInvoiceDetail.CDR_DRListCode).</summary>
    [MaxLength(60)]
    public string? CDR_DRListCode { get; set; }

    /// <summary>Loại ĐNGT (VAT_TCGInvoiceDetail.CDR_TypeCRR).</summary>
    [MaxLength(30)]
    public string? CDR_TypeCRR { get; set; }

    /// <summary>Giá xe HĐ gốc (VAT_TCGInvoiceDetail.VTCGIDT_TInvoicePrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal VTCGIDT_TInvoicePrice { get; set; }

    /// <summary>Giá chênh phụ (VAT_TCGInvoiceDetail.DiffPriceSub).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiffPriceSub { get; set; }

    /// <summary>Chênh lệch giá điều chỉnh (VAT_TCGInvoiceDetail.DiffPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiffPrice { get; set; }

    /// <summary>Số tra cứu hóa đơn hiện tại (VAT_TCGInvoiceDetail.VTCGI_TCGInvoiceCode).</summary>
    [MaxLength(60)]
    public string? VTCGI_TCGInvoiceCode { get; set; }

    /// <summary>Mã tham chiếu hóa đơn hiện tại (VAT_TCGInvoiceDetail.RefNo).</summary>
    [MaxLength(60)]
    public string? RefNo { get; set; }

    /// <summary>Dữ liệu hóa đơn không check ĐNGT (VAT_TCGInvoiceDetail.FlagNotCheckDocReq).</summary>
    [MaxLength(5)]
    public string? FlagNotCheckDocReq { get; set; }

    /// <summary>Đơn vị tính (VAT_TCGInvoiceDetail.DVT).</summary>
    [MaxLength(30)]
    public string? DVT { get; set; } = "Chiếc";

    /// <summary>Số lượng (VAT_TCGInvoiceDetail.QTY).</summary>
    public int QTY { get; set; } = 1;

    /// <summary>Thành tiền (VAT_TCGInvoiceDetail.THANHTIEN).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal THANHTIEN { get; set; }
}
