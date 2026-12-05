using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho DMS40_DlrCtr_CancelBankMD — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs CancelBankMDStatus).
/// </summary>
public static class DlrCtrCancelBankMDConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Finished = "F";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Ngân hàng đã duyệt (A)",
            [Finished] = "Hoàn thành (F)",
            [Rejected] = "Từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể DMS40_DlrCtr_CancelBankMD — Yêu cầu hủy hợp đồng đại lý có bảo lãnh ngân hàng MĐ.
/// Port 1:1 từ 2023.3.DMS.Sales: DMS40_DlrCtr_CancelBankMD.cs + Const.Main.cs.
/// </summary>
public class Dms40DlrCtrCancelBankMD : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã hủy NHBL — khóa nghiệp vụ duy nhất trong Org (DMS40_DlrCtr_CancelBankMD.CancelBankMDNo).</summary>
    [Required, MaxLength(60)]
    public string CancelBankMDNo { get; set; } = "";

    /// <summary>Ngày tạo (DMS40_DlrCtr_CancelBankMD.CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (DMS40_DlrCtr_CancelBankMD.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Số hợp đồng đại lý (DMS40_DlrCtr_CancelBankMD.DlrCtrNo).</summary>
    [Required, MaxLength(60)]
    public string DlrCtrNo { get; set; } = "";

    /// <summary>Mã ngân hàng phát hành bảo lãnh (DMS40_DlrCtr_CancelBankMD.BankCodeMD).</summary>
    [MaxLength(50)]
    public string? BankCodeMD { get; set; }

    /// <summary>Tên ngân hàng (DMS40_DlrCtr_CancelBankMD.MBBankName).</summary>
    [MaxLength(200)]
    public string? MBBankName { get; set; }

    /// <summary>Trạng thái: P/A/F/R (DMS40_DlrCtr_CancelBankMD.CancelBankMDStatus).</summary>
    [MaxLength(10)]
    public string CancelBankMDStatus { get; set; } = DlrCtrCancelBankMDConst.Status.Pending;

    /// <summary>Mã đại lý (DMS40_DlrCtr_CancelBankMD.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Ghi chú Ngân hàng (DMS40_DlrCtr_CancelBankMD.RemarkBank).</summary>
    [MaxLength(500)]
    public string? RemarkBank { get; set; }

    /// <summary>Ghi chú Đại lý (DMS40_DlrCtr_CancelBankMD.RemarkDlr).</summary>
    [MaxLength(500)]
    public string? RemarkDlr { get; set; }

    /// <summary>Ngày duyệt hoàn thành (DMS40_DlrCtr_CancelBankMD.ApprovedDTime).</summary>
    public DateTime? ApprovedDTime { get; set; }

    /// <summary>Người duyệt (DMS40_DlrCtr_CancelBankMD.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày hoàn thành hủy NHBL (DMS40_DlrCtr_CancelBankMD.FinishDTime).</summary>
    public DateTime? FinishDTime { get; set; }

    /// <summary>Người hoàn thành hủy NHBL (DMS40_DlrCtr_CancelBankMD.FinishBy).</summary>
    [MaxLength(100)]
    public string? FinishBy { get; set; }

    /// <summary>Ngày hủy yêu cầu (DMS40_DlrCtr_CancelBankMD.CancelDTime).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy yêu cầu (DMS40_DlrCtr_CancelBankMD.CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Ngày từ chối (DMS40_DlrCtr_CancelBankMD.RejectDTime).</summary>
    public DateTime? RejectDTime { get; set; }

    /// <summary>Người từ chối (DMS40_DlrCtr_CancelBankMD.RejectBy).</summary>
    [MaxLength(100)]
    public string? RejectBy { get; set; }

    /// <summary>Ngày cập nhật nghiệp vụ gần nhất (DMS40_DlrCtr_CancelBankMD.LUDTime).</summary>
    public DateTime? LUDTime { get; set; }

    /// <summary>Người cập nhật nghiệp vụ gần nhất (DMS40_DlrCtr_CancelBankMD.LUBy).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (DMS40_DlrCtr_CancelBankMD.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (DMS40_DlrCtr_CancelBankMD.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
