using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Dlr_DriveTest — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs Stage).
/// </summary>
public static class DlrDriveTestConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Rejected] = "Từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class DriverTestGroups
    {
        public const string Showroom = "SHOWROOM";
        public const string Event = "EVENT";
        public const string Home = "HOME";
    }
}

/// <summary>
/// Thực thể Dlr_DriveTest — Quản lý hồ sơ lái thử xe đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_DriveTest.cs + Const.Main.cs (TblDlr_DriveTest).
/// </summary>
public class DlrDriveTest : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã lái thử — khóa nghiệp vụ duy nhất trong Org (Dlr_DriveTest.DriveTestCode).</summary>
    [Required, MaxLength(60)]
    public string DriveTestCode { get; set; } = "";

    /// <summary>Loại lái thử (Dlr_DriveTest.DriverTestGroup).</summary>
    [MaxLength(50)]
    public string? DriverTestGroup { get; set; }

    /// <summary>Xe lái thử (Dlr_DriveTest.DriverTestType).</summary>
    [MaxLength(50)]
    public string? DriverTestType { get; set; }

    /// <summary>Mã model (Dlr_DriveTest.ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên model (Dlr_DriveTest.ModelName).</summary>
    [MaxLength(200)]
    public string? ModelName { get; set; }

    /// <summary>Biển số xe lái thử (Dlr_DriveTest.DrvTestPlateNo).</summary>
    [MaxLength(30)]
    public string? DrvTestPlateNo { get; set; }

    /// <summary>Ngày lái thử (Dlr_DriveTest.DriveDTime).</summary>
    public DateTime DriveDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Ngày lái thử hiển thị (Dlr_DriveTest.DriveDTimeCopy).</summary>
    [MaxLength(30)]
    public string? DriveDTimeCopy { get; set; }

    /// <summary>Mã khách hàng (Dlr_DriveTest.CustomerCode).</summary>
    [Required, MaxLength(60)]
    public string CustomerCode { get; set; } = "";

    /// <summary>Họ tên khách hàng (Dlr_DriveTest.FullName).</summary>
    [MaxLength(200)]
    public string? FullName { get; set; }

    /// <summary>Họ tên khách hàng tiếng Anh (Dlr_DriveTest.FullNameEN).</summary>
    [MaxLength(200)]
    public string? FullNameEN { get; set; }

    /// <summary>Số giấy tờ tùy thân (Dlr_DriveTest.IDCardNo).</summary>
    [MaxLength(50)]
    public string? IDCardNo { get; set; }

    /// <summary>Loại giấy tờ tùy thân (Dlr_DriveTest.IDCardType).</summary>
    [MaxLength(50)]
    public string? IDCardType { get; set; }

    /// <summary>Giới tính (Dlr_DriveTest.Gender).</summary>
    [MaxLength(20)]
    public string? Gender { get; set; }

    /// <summary>Giới tính hiển thị (Dlr_DriveTest.GenderCopy).</summary>
    [MaxLength(20)]
    public string? GenderCopy { get; set; }

    /// <summary>Năm sinh / nhóm tuổi (Dlr_DriveTest.RangeAgeCode).</summary>
    [MaxLength(20)]
    public string? RangeAgeCode { get; set; }

    /// <summary>Địa chỉ (Dlr_DriveTest.Address).</summary>
    [MaxLength(300)]
    public string? Address { get; set; }

    /// <summary>Giấy phép lái xe (Dlr_DriveTest.DriverLicenseNo).</summary>
    [MaxLength(60)]
    public string? DriverLicenseNo { get; set; }

    /// <summary>Số GPLX trường alias nguồn (Dlr_DriveTest.DriverLisence).</summary>
    [MaxLength(60)]
    public string? DriverLisence { get; set; }

    /// <summary>Số điện thoại (Dlr_DriveTest.PhoneNo).</summary>
    [MaxLength(30)]
    public string? PhoneNo { get; set; }

    /// <summary>Email khách hàng (Dlr_DriveTest.Email).</summary>
    [MaxLength(150)]
    public string? Email { get; set; }

    /// <summary>Mã số thuế (Dlr_DriveTest.TaxCode).</summary>
    [MaxLength(50)]
    public string? TaxCode { get; set; }

    /// <summary>Mã tỉnh/thành phố (Dlr_DriveTest.ProvinceCode).</summary>
    [MaxLength(30)]
    public string? ProvinceCode { get; set; }

    /// <summary>Tên tỉnh/thành phố (Dlr_DriveTest.ProvinceName).</summary>
    [MaxLength(150)]
    public string? ProvinceName { get; set; }

    /// <summary>Mã Spec (Dlr_DriveTest.SpecCode).</summary>
    [MaxLength(50)]
    public string? SpecCode { get; set; }

    /// <summary>Mã màu (Dlr_DriveTest.ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Số khung VIN xe lái thử (Dlr_DriveTest.DrvTestVIN).</summary>
    [MaxLength(50)]
    public string? DrvTestVIN { get; set; }

    /// <summary>Số máy xe lái thử (Dlr_DriveTest.DrvTestEngineNo).</summary>
    [MaxLength(60)]
    public string? DrvTestEngineNo { get; set; }

    /// <summary>Mã đại lý (Dlr_DriveTest.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Dlr_DriveTest.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Trạng thái hồ sơ lái thử: P / A / R (Dlr_DriveTest.DriverTestStatus).</summary>
    [MaxLength(10)]
    public string DriverTestStatus { get; set; } = DlrDriveTestConst.Status.Pending;

    /// <summary>Cờ hoạt động: 1 / 0 (Dlr_DriveTest.FlagActive).</summary>
    [MaxLength(5)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Ngày tạo (TblDlr_DriveTest.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (TblDlr_DriveTest.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt (TblDlr_DriveTest.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt (TblDlr_DriveTest.ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblDlr_DriveTest.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblDlr_DriveTest.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
