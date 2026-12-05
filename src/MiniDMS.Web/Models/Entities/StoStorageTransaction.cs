using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số loại nghiệp vụ kho cho Sto_StorageTransaction — port 1:1 từ Const.Main.BE.cs:1098-1104 (RefType).
/// </summary>
public static class StoStorageTransactionConst
{
    public static class RefTypeConst
    {
        public const string In = "IN";
        public const string Out = "OUT";
        public const string Return = "RETURN";
        public const string ReqReturn = "REQRETURN";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [In] = "Nhập kho (IN)",
            [Out] = "Xuất kho (OUT)",
            [Return] = "Trả kho (RETURN)",
            [ReqReturn] = "Yêu cầu trả kho (REQRETURN)"
        };

        public static string Get(string? code)
            => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var val) ? val : (code ?? "");
    }
}

/// <summary>
/// Thực thể Sto_StorageTransaction — Lịch sử giao dịch nhập/xuất kho theo từng số khung VIN.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:13263-13278 (TblSto_StorageTransaction)
/// - Sto_StorageTransaction.cs:244-260 (14 cột)
/// - StoStorageTransactionController.cs &amp; Storage.cs:22580-22850
/// </summary>
public class StoStorageTransaction : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số khung VIN (TblSto_StorageTransaction.VIN :13265).</summary>
    [Required, MaxLength(40)]
    public string VIN { get; set; } = "";

    /// <summary>Mã chứng từ nghiệp vụ tạo giao dịch (TblSto_StorageTransaction.RefNo :13266).</summary>
    [Required, MaxLength(60)]
    public string RefNo { get; set; } = "";

    /// <summary>Loại nghiệp vụ tạo: IN / OUT / RETURN / REQRETURN (TblSto_StorageTransaction.RefType :13267).</summary>
    [Required, MaxLength(30)]
    public string RefType { get; set; } = StoStorageTransactionConst.RefTypeConst.In;

    /// <summary>Mã kho nhập (TblSto_StorageTransaction.StorageCode :13268).</summary>
    [Required, MaxLength(50)]
    public string StorageCode { get; set; } = "";

    /// <summary>Mã kho xuất chuyển tới (TblSto_StorageTransaction.StorageCodeTo :13269).</summary>
    [MaxLength(50)]
    public string? StorageCodeTo { get; set; }

    /// <summary>Thời điểm nhập kho (TblSto_StorageTransaction.DTimeFrom :13270).</summary>
    public DateTime DTimeFrom { get; set; } = DateTime.UtcNow;

    /// <summary>Thời điểm xuất kho (TblSto_StorageTransaction.DTimeTo :13271).</summary>
    public DateTime? DTimeTo { get; set; }

    /// <summary>Mã chứng từ nghiệp vụ xuất (TblSto_StorageTransaction.RefNoTo :13272).</summary>
    [MaxLength(60)]
    public string? RefNoTo { get; set; }

    /// <summary>Ngày tạo bản ghi (TblSto_StorageTransaction.CreatedDTime :13273).</summary>
    public DateTime CreatedDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo bản ghi (TblSto_StorageTransaction.CreatedBy :13274).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ghi chú giao dịch (TblSto_StorageTransaction.Remark :13275).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ nhập xuất trong cùng một ngày tại kho: 1=Có, 0=Không (TblSto_StorageTransaction.FlagInDay :13276).</summary>
    [Required, MaxLength(5)]
    public string FlagInDay { get; set; } = "0";

    /// <summary>Thời điểm cập nhật hệ thống (TblSto_StorageTransaction.LogLUDateTime :13277).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblSto_StorageTransaction.LogLUBy :13278).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
