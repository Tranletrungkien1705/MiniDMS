using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Auto_MapVIN_StorageRate — Cấu hình tỷ lệ phân bổ MapVIN theo Kho và 3 Miền (MB/MT/MN).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:5423-5439 (TblAuto_MapVIN_StorageRate)
/// - Auto_MapVIN_StorageRate.cs:323-338
/// - AutoMapVINStorageRateController.cs &amp; Master.1.cs:16732-17710
/// </summary>
public class AutoMapVINStorageRate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kho (TblAuto_MapVIN_StorageRate.StorageCode :5425).</summary>
    [Required, MaxLength(50)]
    public string StorageCode { get; set; } = "";

    /// <summary>Mã dòng xe (TblAuto_MapVIN_StorageRate.ModelCode :5426).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên dòng xe cache (TblAuto_MapVIN_StorageRate.ModelName :5427).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã đặc tả xe (TblAuto_MapVIN_StorageRate.SpecCode :5428).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả đặc tả xe cache (TblAuto_MapVIN_StorageRate.SpecDescription :5429).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu ngoại thất (TblAuto_MapVIN_StorageRate.ColorExtCode :5430).</summary>
    [Required, MaxLength(30)]
    public string ColorExtCode { get; set; } = "";

    /// <summary>Tên màu ngoại thất tiếng Việt (TblAuto_MapVIN_StorageRate.ColorExtNameVN :5431).</summary>
    [MaxLength(120)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Giá trị tham chiếu MBT (TblAuto_MapVIN_StorageRate.MBTVal :5432).</summary>
    public decimal MBTVal { get; set; }

    /// <summary>Tỷ lệ map Miền Bắc % (TblAuto_MapVIN_StorageRate.MBVal :5433).</summary>
    public decimal MBVal { get; set; }

    /// <summary>Tỷ lệ map Miền Trung % (TblAuto_MapVIN_StorageRate.MTVal :5434).</summary>
    public decimal MTVal { get; set; }

    /// <summary>Tỷ lệ map Miền Nam % (TblAuto_MapVIN_StorageRate.MNVal :5435).</summary>
    public decimal MNVal { get; set; }

    /// <summary>Cờ hoạt động: 1=Hoạt động, 0=Ngừng (TblAuto_MapVIN_StorageRate.FlagActive :5436).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Thời điểm cập nhật hệ thống (TblAuto_MapVIN_StorageRate.LogLUDateTime :5437).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblAuto_MapVIN_StorageRate.LogLUBy :5438).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
