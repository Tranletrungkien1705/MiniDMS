using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số loại mẫu in hợp đồng/chứng từ — port 1:1 từ Const.Main.BE.cs:1889-1916 (TempPrintType).
/// </summary>
public static class DlrMstDealerContractFormPrintConst
{
    public static class TempPrintTypeConst
    {
        public const string DlrContract = "DLRCONTRACT";
        public const string CTDealerContract = "CTDEALERCONTRACT";
        public const string CTDealerContractESign = "CTDEALERCONTRACTESIGN";
        public const string CarDlvOrder = "CARDLVORDER";
        public const string TranspReq = "TRANSPREQ";
        public const string DlvMinutes = "DLVMINUTES";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [DlrContract] = "Hợp đồng bán lẻ (DLRCONTRACT)",
            [CTDealerContract] = "Hợp đồng đại lý (CTDEALERCONTRACT)",
            [CTDealerContractESign] = "Ký HĐ đại lý (CTDEALERCONTRACTESIGN)",
            [CarDlvOrder] = "Lệnh xuất xe (CARDLVORDER)",
            [TranspReq] = "Yêu cầu vận tải (TRANSPREQ)",
            [DlvMinutes] = "Biên bản giao nhận (DLVMINUTES)"
        };
    }
}

/// <summary>
/// Thực thể Dlr_Mst_DealerContractFormPrint — Mẫu in hợp đồng bán lẻ của đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Dlr_Mst_DealerContractFormPrint.cs:48-61 (11 cột)
/// - DlrMstDealerContractFormPrintController.cs &amp; Master.cs:42034-42550
/// </summary>
public class DlrMstDealerContractFormPrint : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã mẫu in — khóa duy nhất trong Org (TempPrint).</summary>
    [Required, MaxLength(60)]
    public string TempPrint { get; set; } = "";

    /// <summary>Mã đại lý áp dụng mẫu in (DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Loại mẫu in theo TempPrintType (Const.Main.BE.cs:1889).</summary>
    [Required, MaxLength(60)]
    public string TempPrintType { get; set; } = DlrMstDealerContractFormPrintConst.TempPrintTypeConst.DlrContract;

    /// <summary>Tên mẫu in hiển thị (TempPrintName).</summary>
    [Required, MaxLength(200)]
    public string TempPrintName { get; set; } = "";

    /// <summary>Nội dung JSON/template mẫu in (TempPrintBody).</summary>
    public string? TempPrintBody { get; set; }

    /// <summary>Thời điểm tạo UTC (CreateDTimeUTC).</summary>
    public DateTime CreateDTimeUTC { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Trạng thái hoạt động: 1=Hoạt động, 0=Ngừng (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Thời điểm cập nhật cuối UTC (LogLUDTimeUTC).</summary>
    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật cuối (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
