using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm CT_PackingList — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs (PLType, PLStatus).
/// </summary>
public static class CtPackingListConst
{
    public static class PLType
    {
        public const string HMC = "HMC";    // Nhập khẩu Hyundai Motor Company
        public const string HTMV = "HTMV";  // Lắp ráp Hyundai Thành Công Việt Nam

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [HMC] = "Nhập khẩu (HMC)",
            [HTMV] = "Nhà máy (HTMV)"
        };
    }

    public static class PLStatus
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Finished = "F";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ xử lý (P)",
            [Approved] = "Đã cập nhật tàu (A)",
            [Finished] = "Hoàn thành (F)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể CT_PackingList — Phiếu đóng gói lô xe nhập kho/nhập khẩu.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:17449-17463 (TblCT_PackingList), CTPackingListController.cs, Car.cs.
/// </summary>
public class CtPackingList : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số Packing List — khóa duy nhất trong Org (PackingListNo).</summary>
    [Required, MaxLength(60)]
    public string PackingListNo { get; set; } = "";

    /// <summary>Số hợp đồng ngoại tham chiếu qua LC (ContractNo).</summary>
    [MaxLength(60)]
    public string? ContractNo { get; set; }

    /// <summary>Số thư tín dụng LC (LCNo).</summary>
    [Required, MaxLength(60)]
    public string LCNo { get; set; } = "";

    /// <summary>Số tờ khai hải quan nếu có (DeclarationNo).</summary>
    [MaxLength(80)]
    public string? DeclarationNo { get; set; }

    /// <summary>Mã cảng nhập (PortCode).</summary>
    [MaxLength(40)]
    public string? PortCode { get; set; }

    /// <summary>Ngày tạo PL (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo PL (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày lên tàu (ShippingDateStart).</summary>
    public DateTime? ShippingDateStart { get; set; }

    /// <summary>Ngày dự kiến tàu đến cảng (ShippingDateEndExpected).</summary>
    public DateTime? ShippingDateEndExpected { get; set; }

    /// <summary>Ngày tàu đến cảng thực tế (ShippingDateEnd).</summary>
    public DateTime? ShippingDateEnd { get; set; }

    /// <summary>Loại Packing List: HMC, HTMV (PLType).</summary>
    [Required, MaxLength(20)]
    public string PLType { get; set; } = CtPackingListConst.PLType.HMC;

    /// <summary>Trạng thái PL: P, A, F (PLStatus).</summary>
    [Required, MaxLength(10)]
    public string PLStatus { get; set; } = CtPackingListConst.PLStatus.Pending;

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
