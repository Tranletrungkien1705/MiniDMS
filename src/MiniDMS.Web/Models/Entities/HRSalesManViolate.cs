using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số loại vi phạm chế tài HR_SalesManViolate — Const.Main.cs:19129 (ViolateTypeId).
/// </summary>
public static class HRSalesManViolateConst
{
    public static class ViolateType
    {
        public const string TamThoi = "TT";   // Chế tài tạm thời (bắt buộc ViolateDateEnd > Today)
        public const string VinhVien = "VV";  // Chế tài vĩnh viễn

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [TamThoi] = "Tạm thời (TT)",
            [VinhVien] = "Vĩnh viễn (VV)"
        };

        public static string Get(string? type)
            => !string.IsNullOrWhiteSpace(type) && Labels.TryGetValue(type, out var label) ? label : (type ?? "");
    }
}

/// <summary>
/// Thực thể HR_SalesManViolate — Quản lý nhân viên bán hàng vi phạm chế tài.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:13877-13903 (TblHR_SalesManViolate)
/// - HR_SalesManViolate.cs:11-33
/// - HRSalesManViolateController.cs &amp; MasterData.HR.cs
/// Tổng: 24 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class HRSalesManViolate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhân viên bán hàng (TblHR_SalesManViolate.SMCode :13879).</summary>
    [Required, MaxLength(50)]
    public string SMCode { get; set; } = "";

    /// <summary>Lần vi phạm chế tài thứ N của nhân viên (TblHR_SalesManViolate.ViolateNumber :13880).</summary>
    public int ViolateNumber { get; set; } = 1;

    /// <summary>Mã đại lý của nhân viên (TblHR_SalesManViolate.DealerCode :13881).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Ngày bắt đầu áp dụng chế tài (TblHR_SalesManViolate.ViolateDateStart :13882).</summary>
    public DateTime ViolateDateStart { get; set; } = DateTime.Today;

    /// <summary>Ngày kết thúc chế tài (TblHR_SalesManViolate.ViolateDateEnd :13883).</summary>
    public DateTime? ViolateDateEnd { get; set; }

    /// <summary>Loại vi phạm chế tài: TT=Tạm thời, VV=Vĩnh viễn (TblHR_SalesManViolate.ViolateTypeId :13884).</summary>
    [Required, MaxLength(10)]
    public string ViolateTypeId { get; set; } = HRSalesManViolateConst.ViolateType.TamThoi;

    /// <summary>Tên loại vi phạm chế tài cache (TblHR_SalesManViolate.ViolateTypeName :13902).</summary>
    [MaxLength(150)]
    public string? ViolateTypeName { get; set; }

    /// <summary>Mã nhân viên Hyundai toàn hệ thống (TblHR_SalesManViolate.SMHyundaiCode :13885).</summary>
    [Required, MaxLength(50)]
    public string SMHyundaiCode { get; set; } = "";

    /// <summary>Họ và tên nhân viên (TblHR_SalesManViolate.SMName :13886).</summary>
    [MaxLength(150)]
    public string? SMName { get; set; }

    /// <summary>Ngày sinh nhân viên (TblHR_SalesManViolate.SMDateOfBirth :13887).</summary>
    public DateTime? SMDateOfBirth { get; set; }

    /// <summary>Số CMND/CCCD nhân viên (TblHR_SalesManViolate.IdentityCardNo :13888).</summary>
    [MaxLength(50)]
    public string? IdentityCardNo { get; set; }

    /// <summary>Số điện thoại nhân viên (TblHR_SalesManViolate.SMPhoneNo :13889).</summary>
    [MaxLength(50)]
    public string? SMPhoneNo { get; set; }

    /// <summary>Mã loại nhân viên (TblHR_SalesManViolate.SMType :13890).</summary>
    [MaxLength(50)]
    public string? SMType { get; set; }

    /// <summary>Tên loại nhân viên cache (HR_SalesManViolate.cs:25 — msmt_SMTypeName).</summary>
    [MaxLength(150)]
    public string? msmt_SMTypeName { get; set; }

    /// <summary>Trạng thái nhân viên lúc ghi nhận vi phạm (TblHR_SalesManViolate.SMStatus :13891).</summary>
    [MaxLength(10)]
    public string? SMStatus { get; set; }

    /// <summary>Tên hiển thị trạng thái (TblHR_SalesManViolate.SMStatusView :13901).</summary>
    [MaxLength(100)]
    public string? SMStatusView { get; set; }

    /// <summary>Ghi chú vi phạm (TblHR_SalesManViolate.Remark :13892).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hiệu lực: 1=Hoạt động, 0=Không hoạt động (TblHR_SalesManViolate.FlagActive :13893).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Ngày tạo bản ghi (TblHR_SalesManViolate.CreatedDate :13894).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo bản ghi (TblHR_SalesManViolate.CreatedBy :13895).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblHR_SalesManViolate.UpdateDTime :13896).</summary>
    public DateTime? UpdateDTime { get; set; }

    /// <summary>Người cập nhật gần nhất (TblHR_SalesManViolate.UpdateBy :13897).</summary>
    [MaxLength(100)]
    public string? UpdateBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblHR_SalesManViolate.LogLUDateTime :13898).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblHR_SalesManViolate.LogLUBy :13899).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
