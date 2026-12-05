using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Mng_ReportData_Month — Quản lý file chốt dữ liệu tháng (HQ).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:19171-19180 (TblMng_ReportData_Month)
/// - Mng_ReportData_Month.cs:165-174 (7 cột)
/// - MngReportDataMonthController.cs &amp; Report.3.cs:9468-10032
/// </summary>
public class MngReportDataMonth : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Khóa tự tăng nguồn (TblMng_ReportData_Month.AutoID :19173).</summary>
    public long AutoID { get; set; }

    /// <summary>Tháng dữ liệu dạng YYYY-MM-DD (TblMng_ReportData_Month.RptMonth :19174).</summary>
    [Required, MaxLength(15)]
    public string RptMonth { get; set; } = "";

    /// <summary>Tên gói/bộ dữ liệu tháng (TblMng_ReportData_Month.RptName :19175).</summary>
    [Required, MaxLength(200)]
    public string RptName { get; set; } = "";

    /// <summary>Đường dẫn file tổng hợp (TblMng_ReportData_Month.FilePath :19176).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Đường dẫn file chi tiết (TblMng_ReportData_Month.FilePathDtl :19177).</summary>
    [MaxLength(500)]
    public string? FilePathDtl { get; set; }

    /// <summary>Ngày cập nhật cuối (TblMng_ReportData_Month.LogLUDateTime :19178).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật cuối (TblMng_ReportData_Month.LogLUBy :19179).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
