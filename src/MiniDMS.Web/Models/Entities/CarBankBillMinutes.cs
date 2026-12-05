using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Car_BankBillMinutes — Biên bản bàn giao hối phiếu đòi tiền ngân hàng bảo lãnh.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:12677-12690 (TblCar_BankBillMinutes), CarBankBillMinutesController.cs, PaymentGrtExt.cs.
/// </summary>
public class CarBankBillMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số biên bản bàn giao hối phiếu — khóa duy nhất trong Org (BankBillMnNo).</summary>
    [Required, MaxLength(60)]
    public string BankBillMnNo { get; set; } = "";

    /// <summary>Mã ngân hàng phát hành bảo lãnh (BankGuarenteeCode).</summary>
    [MaxLength(50)]
    public string? BankGuarenteeCode { get; set; }

    /// <summary>Thời điểm tạo biên bản (CreatedDateTime).</summary>
    public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo biên bản (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày lập hối phiếu (BankBillDate).</summary>
    public DateTime? BankBillDate { get; set; }

    /// <summary>Ngày in biên bản hối phiếu (BankBillPrintDate).</summary>
    public DateTime? BankBillPrintDate { get; set; }

    /// <summary>Ghi chú biên bản (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Tên ngân hàng bảo lãnh (MB_BankName).</summary>
    [MaxLength(200)]
    public string? MB_BankName { get; set; }

    /// <summary>Ngày ngân hàng nhận hối phiếu (BankBillReciveDate).</summary>
    public DateTime? BankBillReciveDate { get; set; }

    /// <summary>Mã ngân hàng nhận hối phiếu (BankCode).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CarBankBillMinutesDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Car_BankBillMinutesDtl — Chi tiết xe trong Biên bản bàn giao hối phiếu ngân hàng.
/// Port 1:1 từ Const.Main.cs:12700-12734 (TblCar_BankBillMinutesDtl) &amp; Car_BankBillMinutesDtl.cs.
/// </summary>
public class CarBankBillMinutesDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CarBankBillMinutesId { get; set; }

    [JsonIgnore]
    public CarBankBillMinutes? BankBillMinutes { get; set; }

    [Required, MaxLength(60)]
    public string BankBillMnNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    [MaxLength(60)]
    public string? EngineNo { get; set; }

    [MaxLength(80)]
    public string? CabinCONo { get; set; }

    [MaxLength(80)]
    public string? CONo { get; set; }

    [MaxLength(80)]
    public string? DeclarationNo { get; set; }

    [MaxLength(80)]
    public string? BankGuaranteeNo { get; set; }

    [MaxLength(50)]
    public string? GuaranteeBankCode { get; set; }

    [MaxLength(80)]
    public string? HTCInvoiceNo { get; set; }

    [MaxLength(80)]
    public string? TCGInvoiceNo { get; set; }

    [MaxLength(80)]
    public string? TransportMinutesNo { get; set; }

    [MaxLength(80)]
    public string? InvoiceNoFactory { get; set; }

    [MaxLength(60)]
    public string? GuaranteeNo { get; set; }

    [MaxLength(80)]
    public string? DlrCtrNo { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GuarenteeAmont { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GuarenteePmtAmount_AF { get; set; }

    public DateTime? GuarenteeDateStart { get; set; }

    [MaxLength(80)]
    public string? QCNo { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ClaimAmount { get; set; }

    [MaxLength(200)]
    public string? MD_DealerName { get; set; }

    [MaxLength(200)]
    public string? MD_CompanyName { get; set; }

    public DateTime? GuarenteeDateOpen { get; set; }
    public DateTime? HTCInvoiceDate { get; set; }
    public int? NumberOfDaysDeferredPayment { get; set; }

    [MaxLength(80)]
    public string? CQNo { get; set; }

    [MaxLength(120)]
    public string? VH_OS_HDDT_InvoiceCode { get; set; }

    [MaxLength(120)]
    public string? VT_OS_HDDT_InvoiceCode { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
