using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Mng_Device_Car — Quản lý thiết bị gắn theo xe (AVN/GPS/...) và hóa đơn đầu vào.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16449-16460 (TblMng_Device_Car)
/// - Mng_Device_Car.cs:9-19 (9 cột model + LogLUDateTime, LogLUBy)
/// - MngDeviceCarController.cs &amp; InvoiceHTC.cs
/// Tổng: 11 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class MngDeviceCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số khung VIN (TblMng_Device_Car.VIN :16451).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã loại thiết bị (TblMng_Device_Car.DeviceTypeCode :16452).</summary>
    [Required, MaxLength(50)]
    public string DeviceTypeCode { get; set; } = "";

    /// <summary>Mã đặc tả xe (TblMng_Device_Car.SpecCode :16453).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã dòng xe (TblMng_Device_Car.ModelCode :16454).</summary>
    [MaxLength(50)]
    public string? ModelCode { get; set; }

    /// <summary>Mô tả đặc tả xe (Mng_Device_Car.cs:13 — SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu xe (TblMng_Device_Car.ColorCode :16455).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu xe (Mng_Device_Car.cs:15 — ColorName).</summary>
    [MaxLength(150)]
    public string? ColorName { get; set; }

    /// <summary>Số hóa đơn đầu vào thiết bị (TblMng_Device_Car.InputInvoiceNo :16456).</summary>
    [MaxLength(60)]
    public string? InputInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn đầu vào thiết bị (TblMng_Device_Car.InputInvoiceDate :16457).</summary>
    public DateTime? InputInvoiceDate { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblMng_Device_Car.LogLUDateTime :16458).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblMng_Device_Car.LogLUBy :16459).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
