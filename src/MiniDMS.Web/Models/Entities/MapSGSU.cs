using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Map_SG_SU — Gán Người dùng (Sys_User) vào Nhóm phân quyền (Sys_Group).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:6426-6432 (TblMap_SG_SU)
/// - Map_SG_SU.cs:302-312
/// - MapSGSUController.cs &amp; System.cs:24375-24950
/// </summary>
public class MapSGSU : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhóm người dùng (TblMap_SG_SU.GroupCode :6428).</summary>
    [Required, MaxLength(60)]
    public string GroupCode { get; set; } = "";

    /// <summary>Mã người dùng / email đăng nhập (TblMap_SG_SU.UserCode :6429).</summary>
    [Required, MaxLength(120)]
    public string UserCode { get; set; } = "";

    /// <summary>Tên nhóm người dùng cache (Map_SG_SU.sg_GroupName).</summary>
    [MaxLength(200)]
    public string? sg_GroupName { get; set; }

    /// <summary>Tên người dùng cache (Map_SG_SU.su_UserName).</summary>
    [MaxLength(200)]
    public string? su_UserName { get; set; }

    /// <summary>Cờ hoạt động của nhóm: 1=Hoạt động, 0=Ngừng (Map_SG_SU.sg_FlagActive).</summary>
    [Required, MaxLength(5)]
    public string sg_FlagActive { get; set; } = "1";

    /// <summary>Mã đối tác kênh truy cập theo Sys_Partner: WEBHTC / DESKTOPAPPHTC (Const.Main.BE.cs:2018).</summary>
    [Required, MaxLength(30)]
    public string PartnerCode { get; set; } = "WEBHTC";

    /// <summary>Thời điểm cập nhật hệ thống (TblMap_SG_SU.LogLUDateTime :6430).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblMap_SG_SU.LogLUBy :6431).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
