using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm VAT_HTCInvoice — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.BE.cs:1475-1491 (SourceInvoiceCode, InvoiceAdjType), Const.Main.cs:17976 (FlagIsHTC).
/// </summary>
public static class VatHtcInvoiceConst
{
    public static class Status
    {
        public const string Pending = "P";   // Chờ phát hành
        public const string Finished = "F";  // Đã phát hành
        public const string Cancel = "C";    // Đã hủy / thu hồi

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ phát hành (P)",
            [Finished] = "Đã phát hành (F)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class SourceCode
    {
        public const string InvoiceRoot = "INVOICEROOT";
        public const string InvoiceAdj = "INVOICEADJ";
        public const string InvoiceReplace = "INVOICEREPLACE";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [InvoiceRoot] = "Hóa đơn gốc (INVOICEROOT)",
            [InvoiceAdj] = "Hóa đơn điều chỉnh (INVOICEADJ)",
            [InvoiceReplace] = "Hóa đơn thay thế (INVOICEREPLACE)"
        };

        public static string Get(string? code)
            => code != null && Labels.TryGetValue(code, out var label) ? label : (code ?? "");
    }

    public static class AdjType
    {
        public const string Normal = "NORMAL";
        public const string AdjIncrease = "ADJINCREASE";
        public const string AdjDecrease = "ADJDESCREASE";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Normal] = "Thường (NORMAL)",
            [AdjIncrease] = "Điều chỉnh tăng (ADJINCREASE)",
            [AdjDecrease] = "Điều chỉnh giảm (ADJDESCREASE)"
        };
    }

    public static class FlagHtc
    {
        public const string HTC = "1";
        public const string HTCLD = "2";
    }
}

/// <summary>
/// Thực thể VAT_HTCInvoice — Hóa đơn VAT bán xe từ HTC/HTV xuất cho Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16251-16287 (TblVAT_HTCInvoice)
/// - VAT_HTCInvoice.cs &amp; VATHTCInvoiceController.cs &amp; InvoiceHTC.cs
/// </summary>
public class VatHtcInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tham chiếu hóa đơn HTC — khóa duy nhất trong Org (HTCInvoiceCode).</summary>
    [Required, MaxLength(50)]
    public string HTCInvoiceCode { get; set; } = "";

    /// <summary>Mã đại lý mua hàng (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Ngày tạo (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Trạng thái hóa đơn: P=Chờ phát hành, F=Đã phát hành, C=Đã hủy (VatHTCStatus).</summary>
    [Required, MaxLength(10)]
    public string VatHTCStatus { get; set; } = VatHtcInvoiceConst.Status.Pending;

    /// <summary>Ký hiệu hóa đơn (InvoiceIDCode).</summary>
    [MaxLength(50)]
    public string? InvoiceIDCode { get; set; }

    /// <summary>Loại mẫu hóa đơn: HTC (InvoiceIDType).</summary>
    [Required, MaxLength(20)]
    public string InvoiceIDType { get; set; } = "HTC";

    /// <summary>Số hóa đơn VAT HTC đã phát hành (HTCInvoiceNo).</summary>
    [MaxLength(50)]
    public string? HTCInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn VAT HTC (HTCInvoiceDate).</summary>
    public DateTime? HTCInvoiceDate { get; set; }

    /// <summary>Thuế suất GTGT % (VAT).</summary>
    public decimal VAT { get; set; } = 10m;

    /// <summary>Mã ngân hàng bảo lãnh (BankCode).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Tên ngân hàng (BankName).</summary>
    [MaxLength(150)]
    public string? BankName { get; set; }

    /// <summary>Tên người mua hàng (Buyer_Name).</summary>
    [MaxLength(150)]
    public string? Buyer_Name { get; set; }

    /// <summary>Tên đơn vị mua hàng (Buyer_Company).</summary>
    [MaxLength(250)]
    public string? Buyer_Company { get; set; }

    /// <summary>Địa chỉ người mua hàng (Buyer_Address).</summary>
    [MaxLength(300)]
    public string? Buyer_Address { get; set; }

    /// <summary>Số tài khoản người mua (Buyer_AccountNo).</summary>
    [MaxLength(50)]
    public string? Buyer_AccountNo { get; set; }

    /// <summary>Hình thức thanh toán (Buyer_Payment).</summary>
    [MaxLength(50)]
    public string? Buyer_Payment { get; set; } = "CK";

    /// <summary>Mã số thuế người mua (Buyer_Tax).</summary>
    [MaxLength(50)]
    public string? Buyer_Tax { get; set; }

    /// <summary>Ngày duyệt/phát hành (ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt/phát hành (ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Loại nguồn hóa đơn: INVOICEROOT, INVOICEADJ, INVOICEREPLACE (SourceInvoiceCode).</summary>
    [Required, MaxLength(30)]
    public string SourceInvoiceCode { get; set; } = VatHtcInvoiceConst.SourceCode.InvoiceRoot;

    /// <summary>Tên loại hóa đơn (SourceInvoiceName).</summary>
    [MaxLength(150)]
    public string? SourceInvoiceName { get; set; }

    /// <summary>Kiểu điều chỉnh: NORMAL, ADJINCREASE, ADJDESCREASE (InvoiceAdjType).</summary>
    [Required, MaxLength(30)]
    public string InvoiceAdjType { get; set; } = VatHtcInvoiceConst.AdjType.Normal;

    /// <summary>Mã tra cứu HĐĐT HTC (OS_HDDT_InvoiceCode).</summary>
    [MaxLength(100)]
    public string? OS_HDDT_InvoiceCode { get; set; }

    /// <summary>Mã RefNo HĐĐT (OS_HDDT_RefNo).</summary>
    [MaxLength(100)]
    public string? OS_HDDT_RefNo { get; set; }

    /// <summary>Mã hóa đơn gốc khi điều chỉnh/thay thế (RefNo).</summary>
    [MaxLength(50)]
    public string? RefNo { get; set; }

    /// <summary>Cờ hiển thị hóa đơn gốc (FlagView).</summary>
    [MaxLength(5)]
    public string FlagView { get; set; } = "1";

    /// <summary>Mẫu số hóa đơn (TInvoiceCode).</summary>
    [MaxLength(50)]
    public string? TInvoiceCode { get; set; }

    /// <summary>Lý do điều chỉnh/thay thế/xóa bỏ (Adj_DeleteReason).</summary>
    [MaxLength(500)]
    public string? Adj_DeleteReason { get; set; }

    /// <summary>Cờ hóa đơn import (FlagImport).</summary>
    [MaxLength(5)]
    public string FlagImport { get; set; } = "0";

    /// <summary>Số biên bản/phiếu in điều chỉnh (InvoicePrintNo).</summary>
    [MaxLength(50)]
    public string? InvoicePrintNo { get; set; }

    /// <summary>Nội dung trước điều chỉnh (BeforeAdj_DeleteRemark).</summary>
    [MaxLength(500)]
    public string? BeforeAdj_DeleteRemark { get; set; }

    /// <summary>Nội dung sau điều chỉnh (AfterAdj_DeleteRemark).</summary>
    [MaxLength(500)]
    public string? AfterAdj_DeleteRemark { get; set; }

    /// <summary>Pháp nhân: 1=HTC, 2=HTCLD (FlagisHTC).</summary>
    [Required, MaxLength(5)]
    public string FlagisHTC { get; set; } = VatHtcInvoiceConst.FlagHtc.HTC;

    /// <summary>Không kiểm tra đề nghị giấy tờ (FlagNotCheckDocReq).</summary>
    [MaxLength(5)]
    public string FlagNotCheckDocReq { get; set; } = "0";

    /// <summary>Đơn vị bán (DonViBan).</summary>
    [MaxLength(200)]
    public string? DonViBan { get; set; }

    /// <summary>Địa chỉ đơn vị bán (DonViBan_DiaChi).</summary>
    [MaxLength(300)]
    public string? DonViBan_DiaChi { get; set; }

    /// <summary>MST đơn vị bán (DonViBan_MaSoThue).</summary>
    [MaxLength(50)]
    public string? DonViBan_MaSoThue { get; set; }

    /// <summary>Số hóa đơn gốc tham chiếu (Root_HTCInvoiceNo).</summary>
    [MaxLength(50)]
    public string? Root_HTCInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn gốc tham chiếu (Root_HTCInvoiceDate).</summary>
    public DateTime? Root_HTCInvoiceDate { get; set; }

    /// <summary>Ký hiệu hóa đơn gốc (Root_InvoiceIDCode).</summary>
    [MaxLength(50)]
    public string? Root_InvoiceIDCode { get; set; }

    /// <summary>Số tra cứu HĐĐT gốc (Root_OS_HDDT_InvoiceCode).</summary>
    [MaxLength(100)]
    public string? Root_OS_HDDT_InvoiceCode { get; set; }

    /// <summary>Cộng tiền hàng trước thuế (CongTien_Hang).</summary>
    public decimal CongTien_Hang { get; set; }

    /// <summary>Cộng tiền thuế GTGT (CongTien_ThueGTGT).</summary>
    public decimal CongTien_ThueGTGT { get; set; }

    /// <summary>Tổng cộng tiền thanh toán (CongTien_TT).</summary>
    public decimal CongTien_TT { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<VatHtcInvoiceDetail> Details { get; set; } = [];
    public List<VatHtcInvoiceDeviceDetail> DeviceDetails { get; set; } = [];
}

/// <summary>
/// Thực thể VAT_HTCInvoiceDetail — Chi tiết xe trong Hóa đơn VAT HTC.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16288-16309 (TblVAT_HTCInvoiceDetail).
/// </summary>
public class VatHtcInvoiceDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int VatHtcInvoiceId { get; set; }

    [JsonIgnore]
    public VatHtcInvoice? Invoice { get; set; }

    /// <summary>Mã tham chiếu hóa đơn (HTCInvoiceCode).</summary>
    [Required, MaxLength(50)]
    public string HTCInvoiceCode { get; set; } = "";

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã ngân hàng (BankCode).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Giá xe HTC gồm VAT (HTCUnitPrice).</summary>
    public decimal HTCUnitPrice { get; set; }

    /// <summary>Thuế suất VAT xe % (HTCVAT).</summary>
    public decimal HTCVAT { get; set; } = 10m;

    /// <summary>Chênh lệch giá điều chỉnh (DiffPrice).</summary>
    public decimal DiffPrice { get; set; }

    /// <summary>Đơn giá trước VAT (DonGia).</summary>
    public decimal DonGia { get; set; }

    /// <summary>Tiền thuế GTGT dòng xe (TienThueGTGT).</summary>
    public decimal TienThueGTGT { get; set; }

    /// <summary>Giá xe sau điều chỉnh (UnitPriceNew).</summary>
    public decimal UnitPriceNew { get; set; }

    /// <summary>Nhãn hiệu xe (BrandName).</summary>
    [MaxLength(100)]
    public string? BrandName { get; set; } = "HYUNDAI";

    /// <summary>Loại xe (CarType).</summary>
    [MaxLength(100)]
    public string? CarType { get; set; }

    /// <summary>Ngày thông quan (CustomsClearanceDate).</summary>
    public DateTime? CustomsClearanceDate { get; set; }

    /// <summary>Số hóa đơn nhà máy (InvoiceNoFactory).</summary>
    [MaxLength(50)]
    public string? InvoiceNoFactory { get; set; }

    /// <summary>Số tra cứu hóa đơn nhà máy (InvoiceFactorySearch).</summary>
    [MaxLength(100)]
    public string? InvoiceFactorySearch { get; set; }

    /// <summary>Tháng sản xuất (ProductionMonth).</summary>
    [MaxLength(20)]
    public string? ProductionMonth { get; set; }

    /// <summary>Năm sản xuất (ProductionYear).</summary>
    [MaxLength(10)]
    public string? ProductionYear { get; set; }

    /// <summary>Trạng thái chi tiết: P, F, C (HTCStatusDetail).</summary>
    [Required, MaxLength(10)]
    public string HTCStatusDetail { get; set; } = VatHtcInvoiceConst.Status.Pending;

    /// <summary>Ngày duyệt chi tiết (ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt chi tiết (ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Mã Model (ModelCode).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Mã Spec (SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả Spec (SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Spec thực tế (ActualSpec).</summary>
    [MaxLength(50)]
    public string? ActualSpec { get; set; }

    /// <summary>Số máy (EngineNo).</summary>
    [MaxLength(50)]
    public string? EngineNo { get; set; }

    /// <summary>Số đơn hàng (OSO_SOCode).</summary>
    [MaxLength(50)]
    public string? OSO_SOCode { get; set; }

    /// <summary>Giá TInvoice (TInvoicePrice).</summary>
    public decimal TInvoicePrice { get; set; }

    /// <summary>Số hóa đơn TCG (TCGInvoiceNo).</summary>
    [MaxLength(50)]
    public string? TCGInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn TCG (TCGInvoiceDate).</summary>
    public DateTime? TCGInvoiceDate { get; set; }

    /// <summary>Tổng tiền thiết bị trước VAT (DevicePriceTotal).</summary>
    public decimal DevicePriceTotal { get; set; }

    /// <summary>Tiền thuế GTGT thiết bị (DeviceVATTotal).</summary>
    public decimal DeviceVATTotal { get; set; }

    /// <summary>Tổng tiền thiết bị gồm VAT (DeviceVATPriceTotal).</summary>
    public decimal DeviceVATPriceTotal { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể VAT_HTCInvoiceDeviceDetail — Chi tiết thiết bị gắn kèm xe trong Hóa đơn VAT HTC.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16310-16320 (TblVAT_HTCInvoiceDeviceDetail).
/// </summary>
public class VatHtcInvoiceDeviceDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int VatHtcInvoiceId { get; set; }

    [JsonIgnore]
    public VatHtcInvoice? Invoice { get; set; }

    [Required, MaxLength(50)]
    public string HTCInvoiceCode { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [Required, MaxLength(50)]
    public string DeviceTypeCode { get; set; } = "";

    [MaxLength(150)]
    public string? DeviceTypeName { get; set; }

    [MaxLength(50)]
    public string? SpecCode { get; set; }

    [Required, MaxLength(50)]
    public string DeviceCode { get; set; } = "";

    [MaxLength(200)]
    public string? DeviceName { get; set; }

    public DateTime? EffectiveDate { get; set; }

    public decimal VAT { get; set; } = 10m;
    public decimal Price { get; set; }
    public decimal VATTotal { get; set; }
    public decimal PriceVAT { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
