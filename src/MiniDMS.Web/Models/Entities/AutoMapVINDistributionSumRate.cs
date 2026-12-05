using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Auto_MapVIN_DistributionSumRate — Tỷ lệ phân bổ tổng hợp MapVIN theo Model/Spec/Màu và 3 Miền (MB/MT/MN).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Auto_MapVIN_DistributionSumRate.cs
/// - AutoMapVINDistributionSumRateController.cs &amp; Master.1.cs:19696-20650
/// </summary>
public class AutoMapVINDistributionSumRate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã dòng xe (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên dòng xe (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả đặc tả xe (SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu ngoại thất (ColorExtCode).</summary>
    [Required, MaxLength(30)]
    public string ColorExtCode { get; set; } = "";

    /// <summary>Tên màu ngoại thất tiếng Việt (ColorExtNameVN).</summary>
    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Tỷ lệ Cầu map Miền Bắc % (MBVal).</summary>
    public decimal MBVal { get; set; }

    /// <summary>Tỷ lệ Cầu map Miền Trung % (MTVal).</summary>
    public decimal MTVal { get; set; }

    /// <summary>Tỷ lệ Cầu map Miền Nam % (MNVal).</summary>
    public decimal MNVal { get; set; }

    /// <summary>Cờ hoạt động: 1=Hoạt động, 0=Ngừng.</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Thời điểm cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
