using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số trạng thái giao dịch ngân hàng — khớp Const.Main.cs:18245-18278.
/// </summary>
public static class RQBankingTransConst
{
    public static class BkTransStatus
    {
        public const string Null = "N";
        public const string Pending = "P";
        public const string Pending1 = "P1";
        public const string Cancel = "C";
        public const string Approve = "A";
        public const string Approve1 = "A1";
        public const string Approve2 = "A2";
        public const string Finish = "F";
        public const string Rejected = "R";
        public const string Decline = "D";

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Null] = "Chưa xác định (N)",
            [Pending] = "Chờ gửi ngân hàng (P)",
            [Pending1] = "Chờ xử lý (P1)",
            [Approve] = "Đã gửi ngân hàng (A)",
            [Approve1] = "Đã duyệt 1 (A1)",
            [Approve2] = "Đã duyệt 2 (A2)",
            [Finish] = "Hoàn thành (F)",
            [Rejected] = "Từ chối (R)",
            [Decline] = "Ngân hàng từ chối (D)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? code) => code != null && Labels.TryGetValue(code, out var l) ? l : code ?? "";
    }

    public static class BkTransBankStatus
    {
        public const string Null = "N";
        public const string Pending = "P";
        public const string Pending1 = "P1";
        public const string Cancel = "C";
        public const string Approve = "A0";
        public const string Approve1 = "A1";
        public const string Approve2 = "A2";
        public const string Finish = "F";
        public const string Rejected = "R";
    }
}

/// <summary>
/// Thực thể RQ_BankingTransactions — Yêu cầu giao dịch kết nối ngân hàng (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - RQ_BankingTransactions.cs:9-296
/// - RQBankingTransactionsController.cs &amp; ConnectBanking.cs:203-2900
/// </summary>
public class RQBankingTransaction : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị giao dịch ngân hàng (RQ_BankingTransNo).</summary>
    [Required, MaxLength(60)]
    public string RQ_BankingTransNo { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (MD_DealerName).</summary>
    [MaxLength(200)]
    public string? MD_DealerName { get; set; }

    /// <summary>MST / Số ĐKKD đại lý (MD_TaxCode).</summary>
    [MaxLength(50)]
    public string? MD_TaxCode { get; set; }

    /// <summary>Mã ngân hàng (BankCode).</summary>
    [Required, MaxLength(50)]
    public string BankCode { get; set; } = "";

    /// <summary>Tên ngân hàng (MB_BankName).</summary>
    [MaxLength(200)]
    public string? MB_BankName { get; set; }

    /// <summary>Mã số thuế giao dịch (BizResNumber).</summary>
    [MaxLength(60)]
    public string? BizResNumber { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Trạng thái đề nghị (BkTransStatus: P/A/F/R/C).</summary>
    [Required, MaxLength(15)]
    public string BkTransStatus { get; set; } = RQBankingTransConst.BkTransStatus.Pending;

    /// <summary>Trạng thái tại ngân hàng (BkTransBankStatus).</summary>
    [Required, MaxLength(15)]
    public string BkTransBankStatus { get; set; } = RQBankingTransConst.BkTransBankStatus.Pending;

    /// <summary>Mã hồ sơ tại ngân hàng (RefBankCode).</summary>
    [MaxLength(80)]
    public string? RefBankCode { get; set; }

    /// <summary>Ghi chú từ ngân hàng (BankRemark).</summary>
    [MaxLength(500)]
    public string? BankRemark { get; set; }

    /// <summary>Ngày tạo (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày gửi/duyệt (ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người gửi/duyệt (ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày hoàn thành (FinishDate).</summary>
    public DateTime? FinishDate { get; set; }

    /// <summary>Người hoàn thành (FinishBy).</summary>
    [MaxLength(100)]
    public string? FinishBy { get; set; }

    /// <summary>Ngày hủy (CancelDate).</summary>
    public DateTime? CancelDate { get; set; }

    /// <summary>Người hủy (CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Thời điểm cập nhật (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<RQBankingTransPmt> Pmts { get; set; } = [];
    public List<RQBankingTransPmtDtl> PmtDtls { get; set; } = [];
    public List<RQBankingTransGrt> Grts { get; set; } = [];
    public List<RQBankingTransGrtDtl> GrtDtls { get; set; } = [];
    public List<RQBankingTransAttachFile> AttachFiles { get; set; } = [];
}

/// <summary>Tab Giải ngân thanh toán (RQ_BankingTransPmt).</summary>
public class RQBankingTransPmt : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RQBankingTransactionId { get; set; }

    [JsonIgnore]
    public RQBankingTransaction? Header { get; set; }

    [Required, MaxLength(60)]
    public string RQ_BankingTransNo { get; set; } = "";

    [MaxLength(30)]
    public string? BkTransType { get; set; }

    [MaxLength(60)]
    public string? PaymentNo { get; set; }

    [MaxLength(30)]
    public string? PaymentType { get; set; }

    [MaxLength(30)]
    public string? DisbursementType { get; set; }

    public decimal TransferAmount { get; set; }
    public int LoanPeriod { get; set; }

    [MaxLength(30)]
    public string? LoanPeriodDate { get; set; }

    [MaxLength(300)]
    public string? TransferRemark { get; set; }

    public decimal InterestRate { get; set; }

    [MaxLength(200)]
    public string? ReceivingUnit { get; set; }

    [MaxLength(60)]
    public string? BankAccountReceive { get; set; }

    [MaxLength(200)]
    public string? BankNameReceive { get; set; }

    [MaxLength(120)]
    public string? ProvinceName { get; set; }

    [MaxLength(30)]
    public string? DisbursementRequestDate { get; set; }

    [MaxLength(30)]
    public string? FirstInterestPmtDate { get; set; }

    [MaxLength(60)]
    public string? CreditContractNo { get; set; }

    [MaxLength(30)]
    public string? CreditContractDate { get; set; }

    [MaxLength(300)]
    public string? Purpose { get; set; }

    [MaxLength(60)]
    public string? PaymentAccount { get; set; }

    public decimal LoanLimit { get; set; }
    public decimal AmountDisbursed { get; set; }

    [MaxLength(60)]
    public string? LDNo { get; set; }

    public decimal DisbursementAmount { get; set; }

    [MaxLength(30)]
    public string? DisbursementDate { get; set; }

    [MaxLength(300)]
    public string? Remark { get; set; }

    [MaxLength(60)]
    public string? InvoiceNo { get; set; }

    [MaxLength(150)]
    public string? Representative { get; set; }

    [MaxLength(10)]
    public string? FlagAuthority { get; set; }

    [MaxLength(300)]
    public string? AuthorityInfo { get; set; }

    [MaxLength(60)]
    public string? PaymentBankCode { get; set; }
}

/// <summary>Tab Giải ngân thanh toán — Chi tiết xe (RQ_BankingTransPmtDtl).</summary>
public class RQBankingTransPmtDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RQBankingTransactionId { get; set; }

    [JsonIgnore]
    public RQBankingTransaction? Header { get; set; }

    [Required, MaxLength(60)]
    public string RQ_BankingTransNo { get; set; } = "";

    [MaxLength(30)]
    public string? BkTransType { get; set; }

    [Required, MaxLength(60)]
    public string CarId { get; set; } = "";

    [MaxLength(60)]
    public string? DlrCtrNo { get; set; }

    public decimal PMTPercent { get; set; }
    public decimal PMTAmount { get; set; }
    public decimal AmountActual { get; set; }

    [MaxLength(60)]
    public string? HTCInvoiceNo { get; set; }

    [MaxLength(50)]
    public string? ModelCode { get; set; }

    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    [MaxLength(50)]
    public string? VIN { get; set; }

    [MaxLength(60)]
    public string? SoCode { get; set; }
}

/// <summary>Tab Phát hành bảo lãnh (RQ_BankingTransGrt).</summary>
public class RQBankingTransGrt : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RQBankingTransactionId { get; set; }

    [JsonIgnore]
    public RQBankingTransaction? Header { get; set; }

    [Required, MaxLength(60)]
    public string RQ_BankingTransNo { get; set; } = "";

    [MaxLength(30)]
    public string? BkTransType { get; set; }

    [MaxLength(30)]
    public string? GuaranteeType { get; set; }

    public decimal TotalAmount { get; set; }
    public int DateExpiredValue { get; set; }

    [MaxLength(60)]
    public string? GrtForm { get; set; }

    [MaxLength(200)]
    public string? GrtReceive { get; set; }

    [MaxLength(300)]
    public string? GrtReceiveAddress { get; set; }

    [MaxLength(60)]
    public string? BizResNumber { get; set; }

    [MaxLength(150)]
    public string? GrtRecPerson { get; set; }

    [MaxLength(30)]
    public string? DisbursementRequestDate { get; set; }

    [MaxLength(60)]
    public string? MDNo { get; set; }

    public decimal GrtAmount { get; set; }

    [MaxLength(30)]
    public string? GrtDateStart { get; set; }

    [MaxLength(30)]
    public string? GrtDateEnd { get; set; }

    [MaxLength(150)]
    public string? GrtRecPosition { get; set; }

    [MaxLength(150)]
    public string? GrtRecDepartment { get; set; }

    [MaxLength(300)]
    public string? GrtRecPersonAddress { get; set; }
}

/// <summary>Tab Phát hành bảo lãnh — Chi tiết xe (RQ_BankingTransGrtDtl).</summary>
public class RQBankingTransGrtDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RQBankingTransactionId { get; set; }

    [JsonIgnore]
    public RQBankingTransaction? Header { get; set; }

    [Required, MaxLength(60)]
    public string RQ_BankingTransNo { get; set; } = "";

    [MaxLength(30)]
    public string? BkTransType { get; set; }

    [Required, MaxLength(60)]
    public string CarId { get; set; } = "";

    [MaxLength(60)]
    public string? DlrCtrNo { get; set; }

    public decimal GrtPercent { get; set; }
    public decimal GrtAmount { get; set; }
    public decimal AmountActual { get; set; }

    [MaxLength(50)]
    public string? ModelCode { get; set; }

    [MaxLength(150)]
    public string? ModelName { get; set; }

    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    [MaxLength(50)]
    public string? VIN { get; set; }

    [MaxLength(60)]
    public string? SOCode { get; set; }

    [MaxLength(30)]
    public string? AssemblyStatus { get; set; }
}

/// <summary>Tab Tài liệu đính kèm (RQ_BankingTransAttachFile).</summary>
public class RQBankingTransAttachFile : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int RQBankingTransactionId { get; set; }

    [JsonIgnore]
    public RQBankingTransaction? Header { get; set; }

    [Required, MaxLength(60)]
    public string RQ_BankingTransNo { get; set; } = "";

    public int FileIndex { get; set; }

    [MaxLength(60)]
    public string? BkTransFileType { get; set; }

    [MaxLength(300)]
    public string? BkTransFilePath { get; set; }

    [MaxLength(200)]
    public string? BkTransFileName { get; set; }

    [MaxLength(5)]
    public string? FlagDlrCtr { get; set; }
}
