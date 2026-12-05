using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Invoice_TempInvoice — Mẫu hóa đơn điện tử theo Đại lý (QInvoice).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/QInvoice/Invoice_TempInvoice.cs
/// - InvoiceTempInvoiceController.cs
/// </summary>
public class InvoiceTempInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã mẫu hóa đơn (TInvoiceCode).</summary>
    [Required, MaxLength(60)]
    public string TInvoiceCode { get; set; } = "";

    /// <summary>Mã NetworkID (NetworkID).</summary>
    [MaxLength(60)]
    public string? NetworkID { get; set; }

    /// <summary>Mã đại lý sở hữu mẫu hóa đơn (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã số thuế đơn vị phát hành (MST).</summary>
    [MaxLength(40)]
    public string? MST { get; set; }

    /// <summary>Phương thức thanh toán mặc định (PaymentMethodCode).</summary>
    [MaxLength(40)]
    public string? PaymentMethodCode { get; set; }

    /// <summary>Loại hóa đơn (InvoiceType).</summary>
    [MaxLength(40)]
    public string? InvoiceType { get; set; }

    /// <summary>Tên mẫu hóa đơn (TInvoiceName).</summary>
    [Required, MaxLength(200)]
    public string TInvoiceName { get; set; } = "";

    /// <summary>Mẫu số hóa đơn (FormNo).</summary>
    [MaxLength(60)]
    public string? FormNo { get; set; }

    /// <summary>Ký hiệu hóa đơn (Sign).</summary>
    [MaxLength(60)]
    public string? Sign { get; set; }

    /// <summary>Mã hóa đơn QInvoice (InvoiceCode).</summary>
    [MaxLength(60)]
    public string? InvoiceCode { get; set; }

    /// <summary>Tên người nộp thuế (NNTName).</summary>
    [MaxLength(250)]
    public string? NNTName { get; set; }

    /// <summary>Địa chỉ người nộp thuế (NNTAddress).</summary>
    [MaxLength(350)]
    public string? NNTAddress { get; set; }

    /// <summary>Điện thoại người nộp thuế (NNTPhone).</summary>
    [MaxLength(40)]
    public string? NNTPhone { get; set; }

    /// <summary>Fax người nộp thuế (NNTFax).</summary>
    [MaxLength(40)]
    public string? NNTFax { get; set; }

    /// <summary>Email người nộp thuế (NNTEmail).</summary>
    [MaxLength(150)]
    public string? NNTEmail { get; set; }

    /// <summary>Website người nộp thuế (NNTWebsite).</summary>
    [MaxLength(150)]
    public string? NNTWebsite { get; set; }

    /// <summary>Số tài khoản ngân hàng (NNTAccNo).</summary>
    [MaxLength(60)]
    public string? NNTAccNo { get; set; }

    /// <summary>Tên ngân hàng (NNTBankName).</summary>
    [MaxLength(200)]
    public string? NNTBankName { get; set; }

    /// <summary>Cờ kích hoạt 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Thời điểm cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
