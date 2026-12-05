using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Mng_Quota — Quản lý hạn mức Quota đặt xe theo Đại lý và Spec xe.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:6342-6356 (TblMng_Quota)
/// - Mng_Quota.cs:9-22 (12 cột model)
/// - MngQuotaController.cs &amp; Master.cs
/// Tổng: 12 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class MngQuota : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý áp dụng quota (TblMng_Quota.DealerCode :6344).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã đặc tả xe (TblMng_Quota.SpecCode :6345).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Số lượng quota hiện tại (TblMng_Quota.QtyQuota :6346).</summary>
    public decimal QtyQuota { get; set; }

    /// <summary>Cờ hoạt động: 1=Hoạt động, 0=Ngừng (TblMng_Quota.FlagActive :6347).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Người cập nhật quota (TblMng_Quota.UpdateBy :6350).</summary>
    [MaxLength(100)]
    public string? UpdateBy { get; set; }

    /// <summary>Thời điểm cập nhật quota (TblMng_Quota.UpdateDTime :6351).</summary>
    public DateTime? UpdateDTime { get; set; }

    /// <summary>Tên đại lý cache từ Mst_Dealer (TblMng_Quota.md_DealerName :6352).</summary>
    [MaxLength(200)]
    public string? md_DealerName { get; set; }

    /// <summary>Mã dòng xe cache từ Mst_CarModel (TblMng_Quota.mcm_ModelCode :6353).</summary>
    [MaxLength(50)]
    public string? mcm_ModelCode { get; set; }

    /// <summary>Tên dòng xe cache từ Mst_CarModel (TblMng_Quota.mcm_ModelName :6354).</summary>
    [MaxLength(150)]
    public string? mcm_ModelName { get; set; }

    /// <summary>Mô tả đặc tả xe cache từ Mst_CarSpec (TblMng_Quota.mcs_SpecDescription :6355).</summary>
    [MaxLength(200)]
    public string? mcs_SpecDescription { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblMng_Quota.LogLUDateTime :6348).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblMng_Quota.LogLUBy :6349).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
