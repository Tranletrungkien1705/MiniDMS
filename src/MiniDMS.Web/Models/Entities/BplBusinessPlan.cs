using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm BPL_BusinessPlan — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs (BusinessPlanStatus, VersionPlan).
/// </summary>
public static class BplBusinessPlanConst
{
    public static class Status
    {
        public const string Pending = "P";      // Chờ duyệt
        public const string Approve = "A";      // Đã duyệt chi tiết
        public const string Approve1 = "A1";    // Duyệt cấp 1
        public const string Approve2 = "A2";    // Duyệt cấp 2 (chính thức)

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approve1] = "Duyệt C1 (A1)",
            [Approve2] = "Duyệt C2 (A2)",
            [Approve] = "Đã duyệt (A)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class VersionPlan
    {
        public const string Init = "INIT";      // Kế hoạch khởi tạo
        public const string Actual = "ACTUAL";  // Kế hoạch hiệu lực

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Init] = "Khởi tạo (INIT)",
            [Actual] = "Hiệu lực (ACTUAL)"
        };
    }
}

/// <summary>
/// Thực thể BPL_BusinessPlan — Kế hoạch kinh doanh năm của đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:15671-15686 (TblBPL_BusinessPlan), BPL_BusinessPlan.cs, BusinessPlan.cs.
/// </summary>
public class BplBusinessPlan : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kế hoạch kinh doanh — khóa duy nhất trong Org (BusinessPlanCode).</summary>
    [Required, MaxLength(50)]
    public string BusinessPlanCode { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (md_DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Năm kế hoạch yyyy (YearPlan).</summary>
    [Required, MaxLength(10)]
    public string YearPlan { get; set; } = "";

    /// <summary>Trạng thái kế hoạch: P, A1, A2 (BusinessPlanStatus).</summary>
    [Required, MaxLength(10)]
    public string BusinessPlanStatus { get; set; } = BplBusinessPlanConst.Status.Pending;

    /// <summary>Phiên bản kế hoạch: INIT, ACTUAL (Version).</summary>
    [Required, MaxLength(20)]
    public string Version { get; set; } = BplBusinessPlanConst.VersionPlan.Init;

    /// <summary>Kế hoạch lần thứ mấy trong năm (TimesPlan).</summary>
    public int? TimesPlan { get; set; }

    /// <summary>Vùng đại lý (AreaNameDealer).</summary>
    [MaxLength(100)]
    public string? AreaNameDealer { get; set; }

    /// <summary>Nhân viên NPP phụ trách (HTCStaffInCharge).</summary>
    [MaxLength(100)]
    public string? HTCStaffInCharge { get; set; }

    /// <summary>Ngày tạo kế hoạch (CreatedDTime).</summary>
    public DateTime CreatedDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo kế hoạch (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt cấp 1 (Appr1DTime).</summary>
    public DateTime? Appr1DTime { get; set; }

    /// <summary>Người duyệt cấp 1 (Appr1By).</summary>
    [MaxLength(100)]
    public string? Appr1By { get; set; }

    /// <summary>Ngày duyệt cấp 2 (Appr2DTime).</summary>
    public DateTime? Appr2DTime { get; set; }

    /// <summary>Người duyệt cấp 2 (Appr2By).</summary>
    [MaxLength(100)]
    public string? Appr2By { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<BplBusinessPlanDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể BPL_BusinessPlanDtl — Chi tiết kế hoạch kinh doanh theo dòng xe (ModelCode) và 12 tháng.
/// Port 1:1 từ Const.Main.cs:15688-15737 (TblBPL_BusinessPlanDtl).
/// </summary>
public class BplBusinessPlanDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int BplBusinessPlanId { get; set; }

    [JsonIgnore]
    public BplBusinessPlan? BusinessPlan { get; set; }

    [Required, MaxLength(50)]
    public string BusinessPlanCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [MaxLength(150)]
    public string? ModelName { get; set; }

    [Required, MaxLength(10)]
    public string YearPlan { get; set; } = "";

    [Required, MaxLength(10)]
    public string BusinessPlanDtlStatus { get; set; } = BplBusinessPlanConst.Status.Pending;

    [Required, MaxLength(20)]
    public string VersionDtl { get; set; } = BplBusinessPlanConst.VersionPlan.Init;

    // ── Nhóm Bán lẻ (Rtl_*) ──
    public decimal Rtl_TotalQtyDeal { get; set; }
    public decimal Rtl_QtyM { get; set; }
    public decimal Rtl_QtyM1 { get; set; }
    public decimal Rtl_QtyM2 { get; set; }
    public decimal Rtl_QtyM3 { get; set; }
    public decimal Rtl_QtyM4 { get; set; }
    public decimal Rtl_QtyM5 { get; set; }
    public decimal Rtl_QtyM6 { get; set; }
    public decimal Rtl_QtyM7 { get; set; }
    public decimal Rtl_QtyM8 { get; set; }
    public decimal Rtl_QtyM9 { get; set; }
    public decimal Rtl_QtyM10 { get; set; }
    public decimal Rtl_QtyM11 { get; set; }
    public decimal Rtl_QtyM12 { get; set; }

    // ── Nhóm Đặt hàng (Ord_*) ──
    public decimal Ord_QtyM { get; set; }
    public decimal Ord_QtyM1 { get; set; }
    public decimal Ord_QtyM2 { get; set; }
    public decimal Ord_QtyM3 { get; set; }
    public decimal Ord_QtyM4 { get; set; }
    public decimal Ord_QtyM5 { get; set; }
    public decimal Ord_QtyM6 { get; set; }
    public decimal Ord_QtyM7 { get; set; }
    public decimal Ord_QtyM8 { get; set; }
    public decimal Ord_QtyM9 { get; set; }
    public decimal Ord_QtyM10 { get; set; }
    public decimal Ord_QtyM11 { get; set; }
    public decimal Ord_QtyM12 { get; set; }

    // ── Nhóm Tồn kho & BackOrder (BO_*) ──
    public decimal BO_TotalQtyBO { get; set; }
    public decimal BO_QtyM1 { get; set; }
    public decimal BO_QtyM2 { get; set; }
    public decimal BO_QtyM3 { get; set; }
    public decimal BO_QtyM4 { get; set; }
    public decimal BO_QtyM5 { get; set; }
    public decimal BO_QtyM6 { get; set; }
    public decimal BO_QtyM7 { get; set; }
    public decimal BO_QtyM8 { get; set; }
    public decimal BO_QtyM9 { get; set; }
    public decimal BO_QtyM10 { get; set; }
    public decimal BO_QtyM11 { get; set; }
    public decimal BO_QtyM12 { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public decimal TotalOrdYear =>
        Ord_QtyM1 + Ord_QtyM2 + Ord_QtyM3 + Ord_QtyM4 + Ord_QtyM5 + Ord_QtyM6 +
        Ord_QtyM7 + Ord_QtyM8 + Ord_QtyM9 + Ord_QtyM10 + Ord_QtyM11 + Ord_QtyM12;

    public decimal TotalRtlYear =>
        Rtl_QtyM1 + Rtl_QtyM2 + Rtl_QtyM3 + Rtl_QtyM4 + Rtl_QtyM5 + Rtl_QtyM6 +
        Rtl_QtyM7 + Rtl_QtyM8 + Rtl_QtyM9 + Rtl_QtyM10 + Rtl_QtyM11 + Rtl_QtyM12;

    public decimal TotalBoYear =>
        BO_QtyM1 + BO_QtyM2 + BO_QtyM3 + BO_QtyM4 + BO_QtyM5 + BO_QtyM6 +
        BO_QtyM7 + BO_QtyM8 + BO_QtyM9 + BO_QtyM10 + BO_QtyM11 + BO_QtyM12;
}
