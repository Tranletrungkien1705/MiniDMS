using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể WO_Schedule — Kế hoạch sản xuất Work Order theo ngày tạo (Header).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - WOSchedule.cs:434-467 (WO_Schedule, WO_ScheduleDetail, WO_ScheduleDetailDate)
/// - WOScheduleController.cs &amp; Contract.cs:4381-6052
/// </summary>
public class WOSchedule : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Ngày lập kế hoạch YYYY-MM-DD — khóa duy nhất trong Org (WO_Schedule.CreatedDate).</summary>
    [Required, MaxLength(15)]
    public string CreatedDate { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");

    /// <summary>Người tạo kế hoạch (WO_Schedule.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Đường dẫn file import ETA (WO_Schedule.FilePath).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Ghi chú kế hoạch.</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<WOScheduleDetail> Details { get; set; } = [];
    public List<WOScheduleDetailDate> DetailDates { get; set; } = [];
}

/// <summary>
/// Thực thể WO_ScheduleDetail — Chi tiết Work Order / Spec / Màu trong kế hoạch sản xuất.
/// </summary>
public class WOScheduleDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int WOScheduleId { get; set; }

    [JsonIgnore]
    public WOSchedule? Header { get; set; }

    /// <summary>Ngày lập kế hoạch (CreatedDate).</summary>
    [Required, MaxLength(15)]
    public string CreatedDate { get; set; } = "";

    /// <summary>Số lệnh sản xuất Work Order (WorkOrderNo).</summary>
    [Required, MaxLength(60)]
    public string WorkOrderNo { get; set; } = "";

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã dòng xe (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã màu kết hợp ngoại/nội thất (ColorCode).</summary>
    [Required, MaxLength(40)]
    public string ColorCode { get; set; } = "";

    /// <summary>Số lượng đặt hàng (QtyOrder).</summary>
    public int QtyOrder { get; set; }

    /// <summary>Số lượng sản xuất (QtyProduct).</summary>
    public int QtyProduct { get; set; }

    /// <summary>Số lượng còn lại (QtyRemain).</summary>
    public int QtyRemain { get; set; }

    /// <summary>Số lượng đã sản xuất hiện tại (QtyCurrProduct).</summary>
    public int QtyCurrProduct { get; set; }

    /// <summary>Số lượng dự kiến hiện tại (QtyCurrEstimate).</summary>
    public int QtyCurrEstimate { get; set; }

    /// <summary>Tổng hiện tại (QtyCurrTotal).</summary>
    public int QtyCurrTotal { get; set; }

    /// <summary>Số lượng xác nhận đặt hàng (QtyCFOrder).</summary>
    public int QtyCFOrder { get; set; }

    /// <summary>Số lượng đặt hàng còn lại (QtyRemainOrder).</summary>
    public int QtyRemainOrder { get; set; }
}

/// <summary>
/// Thực thể WO_ScheduleDetailDate — Phân bổ sản lượng dự kiến theo từng ngày (PlanDate).
/// </summary>
public class WOScheduleDetailDate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int WOScheduleId { get; set; }

    [JsonIgnore]
    public WOSchedule? Header { get; set; }

    /// <summary>Ngày lập kế hoạch (CreatedDate).</summary>
    [Required, MaxLength(15)]
    public string CreatedDate { get; set; } = "";

    /// <summary>Số lệnh sản xuất (WorkOrderNo).</summary>
    [Required, MaxLength(60)]
    public string WorkOrderNo { get; set; } = "";

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã dòng xe (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã màu (ColorCode).</summary>
    [Required, MaxLength(40)]
    public string ColorCode { get; set; } = "";

    /// <summary>Ngày kế hoạch ETA YYYY-MM-DD (PlanDate).</summary>
    [Required, MaxLength(15)]
    public string PlanDate { get; set; } = "";

    /// <summary>Sản lượng kế hoạch trong ngày (QtyPlan).</summary>
    public int QtyPlan { get; set; }
}
