using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Chỉ tiêu &amp; dữ liệu tích hợp API.BI.FIS across 4 phân hệ nguồn:
/// 1) TCKT (KT.01..KT.03), 2) BHMKT (BH.01..BH.06, MKT.01..MKT.06),
/// 3) DICHVU (DV.01..DV.18), 4) PTDL_CSKH (PTDL.01..PTDL.09, CSKH.01..CSKH.10).
/// </summary>
public class BiFisIndicator : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã chỉ tiêu chuẩn hóa (VD: KT.01.01, BH.02.01, MKT.02.01, DV.01.01, PTDL.05.01, CSKH.04.01).</summary>
    [Required, MaxLength(40)]
    public string IndicatorCode { get; set; } = "";

    /// <summary>Phân hệ FIS: TCKT | BHMKT | DICHVU | PTDL_CSKH.</summary>
    [Required, MaxLength(20)]
    public string DomainCode { get; set; } = "BHMKT";

    /// <summary>Nhóm báo cáo FIS (VD: KT.01, BH.02, DV.01, PTDL.06, CSKH.05).</summary>
    [Required, MaxLength(20)]
    public string ReportGroup { get; set; } = "";

    /// <summary>Tên nhóm báo cáo theo tài liệu đặc tả FIS.</summary>
    [Required, MaxLength(200)]
    public string ReportTitle { get; set; } = "";

    /// <summary>Tên chỉ tiêu phân tích cụ thể.</summary>
    [Required, MaxLength(250)]
    public string IndicatorName { get; set; } = "";

    /// <summary>Bảng Fact/Dim nguồn ánh xạ (VD: F_WholeSale_Transactions, F_Service_Transactions, F_SSI).</summary>
    [Required, MaxLength(120)]
    public string FactTableName { get; set; } = "";

    /// <summary>Các chiều phân tích (Thời gian, Model, Spec, Màu, Khu vực, Đại lý...).</summary>
    [MaxLength(250)]
    public string? DimensionKeys { get; set; }

    /// <summary>Hệ thống nguồn dữ liệu (DMS, 3A, TCF, HCC, Hyundai Me, Excel).</summary>
    [MaxLength(80)]
    public string DataSource { get; set; } = "DMS";

    /// <summary>Tần suất đồng bộ dữ liệu (Daily | 12 hours | Monthly).</summary>
    [MaxLength(30)]
    public string SyncFrequency { get; set; } = "Daily";

    /// <summary>Kỳ thống kê yyyy-MM hoặc yyyy-Qx.</summary>
    [Required, MaxLength(20)]
    public string PeriodCode { get; set; } = "2026-12";

    /// <summary>Mã đại lý áp dụng (ALL nếu toàn mạng lưới).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "ALL";

    /// <summary>Mã dòng xe áp dụng (ALL nếu tất cả dòng xe).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Đơn vị tính (VNĐ, Xe, Lượt, Điểm, %, Chứng chỉ, Đại lý).</summary>
    [MaxLength(30)]
    public string Unit { get; set; } = "Xe";

    /// <summary>Giá trị kế hoạch / chỉ tiêu (Target).</summary>
    public decimal TargetValue { get; set; }

    /// <summary>Giá trị thực tế tính toán hoặc ghi nhận (Actual).</summary>
    public decimal ActualValue { get; set; }

    /// <summary>Giá trị kỳ trước để đối chiếu biến động.</summary>
    public decimal PreviousValue { get; set; }

    /// <summary>Chênh lệch % so với kỳ trước.</summary>
    public decimal VariancePercent { get; set; }

    /// <summary>Tỷ lệ hoàn thành % = Actual / Target * 100.</summary>
    public decimal FulfillmentPercent { get; set; }

    /// <summary>Trạng thái đồng bộ FIS: SYNCED | PENDING | WARNING.</summary>
    [Required, MaxLength(20)]
    public string SyncStatus { get; set; } = "SYNCED";

    public DateTime? LastSyncedAt { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Nhật ký đồng bộ batch API.BI.FIS (lưu lịch sử đẩy/tính feed sang kho dữ liệu BI).
/// </summary>
public class BiFisSyncLog : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string BatchCode { get; set; } = "";

    [Required, MaxLength(20)]
    public string DomainCode { get; set; } = "ALL";

    [Required, MaxLength(150)]
    public string FeedEndpoint { get; set; } = "/api/v1/bi-fis/sync";

    public int RecordCount { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "SUCCESS";

    public int DurationMs { get; set; }

    [MaxLength(1000)]
    public string? SummaryText { get; set; }

    [MaxLength(100)]
    public string? TriggeredBy { get; set; }

    public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
}
