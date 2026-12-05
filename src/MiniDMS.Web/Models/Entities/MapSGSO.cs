using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Map_SG_SO — Phân quyền Nhóm người dùng (Sys_Group) với Đối tượng chức năng (Sys_Object).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:6433-6439 (TblMap_SG_SO)
/// - Map_SG_SO.cs:271-291
/// - MapSGSOController.cs &amp; System.cs:16588-17450
/// </summary>
public class MapSGSO : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhóm người dùng (TblMap_SG_SO.GroupCode :6435).</summary>
    [Required, MaxLength(60)]
    public string GroupCode { get; set; } = "";

    /// <summary>Mã đối tượng chức năng / menu / button (TblMap_SG_SO.ObjectCode :6436).</summary>
    [Required, MaxLength(100)]
    public string ObjectCode { get; set; } = "";

    /// <summary>Tên nhóm người dùng cache (sg_GroupName).</summary>
    [MaxLength(200)]
    public string? sg_GroupName { get; set; }

    /// <summary>Tên đối tượng chức năng cache (Map_SG_SO.so_ObjectName).</summary>
    [MaxLength(200)]
    public string? so_ObjectName { get; set; }

    /// <summary>Mã dịch vụ (Map_SG_SO.so_ServiceCode).</summary>
    [MaxLength(50)]
    public string? so_ServiceCode { get; set; }

    /// <summary>Loại đối tượng: MENU / BTN / FUNC (Map_SG_SO.so_ObjectType).</summary>
    [MaxLength(30)]
    public string? so_ObjectType { get; set; }

    /// <summary>Cờ thực thi modal (Map_SG_SO.so_FlagExecModal).</summary>
    [MaxLength(5)]
    public string? so_FlagExecModal { get; set; }

    /// <summary>Cờ hoạt động đối tượng: 1=Hoạt động, 0=Ngừng (Map_SG_SO.so_FlagActive).</summary>
    [Required, MaxLength(5)]
    public string so_FlagActive { get; set; } = "1";

    /// <summary>Loại người dùng nghiệp vụ theo BizUserType: MAIN.HQ / MAIN.DL / ... (Map_SG_SO.BizUserType).</summary>
    [MaxLength(30)]
    public string? BizUserType { get; set; } = "MAIN.HQ";

    /// <summary>Thời điểm cập nhật hệ thống (TblMap_SG_SO.LogLUDateTime :6437).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblMap_SG_SO.LogLUBy :6438).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
