using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ DLS_DealerCustomer — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs).
/// </summary>
public static class DlsDealerCustomerConst
{
    public static class Genders
    {
        public const string Male = "M";
        public const string Female = "F";
        public const string Other = "O";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Male] = "Nam (M)",
            [Female] = "Nữ (F)",
            [Other] = "Khác / Tổ chức (O)"
        };
    }

    public static class CustomerTypes
    {
        public const string Individual = "CANHAN";
        public const string Corporate = "TOCHUC";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Individual] = "Cá nhân (CANHAN)",
            [Corporate] = "Tổ chức / Doanh nghiệp (TOCHUC)"
        };
    }
}

/// <summary>
/// Thực thể DLS_DealerCustomer — Quản lý danh mục Khách hàng Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: DLS_DealerCustomer.cs (28 cột) + DLSDealerCustomerController.cs.
/// </summary>
public class DlsDealerCustomer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã khách hàng — khóa nghiệp vụ duy nhất trong Org (DLS_DealerCustomer.CustomerCode).</summary>
    [Required, MaxLength(60)]
    public string CustomerCode { get; set; } = "";

    /// <summary>Mã đại lý tạo khách hàng (DLS_DealerCustomer.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý tạo (DLS_DealerCustomer.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Họ và tên khách hàng (DLS_DealerCustomer.FullName).</summary>
    [Required, MaxLength(200)]
    public string FullName { get; set; } = "";

    /// <summary>Tên khách hàng tiếng Anh (DLS_DealerCustomer.FullNameEN).</summary>
    [MaxLength(200)]
    public string? FullNameEN { get; set; }

    /// <summary>Giới tính: M / F / O (DLS_DealerCustomer.Gender).</summary>
    [Required, MaxLength(10)]
    public string Gender { get; set; } = DlsDealerCustomerConst.Genders.Male;

    /// <summary>Địa chỉ liên hệ (DLS_DealerCustomer.Address).</summary>
    [Required, MaxLength(300)]
    public string Address { get; set; } = "";

    /// <summary>Số điện thoại (DLS_DealerCustomer.PhoneNo).</summary>
    [Required, MaxLength(30)]
    public string PhoneNo { get; set; } = "";

    /// <summary>Mã số thuế (DLS_DealerCustomer.TaxCode).</summary>
    [MaxLength(50)]
    public string? TaxCode { get; set; }

    /// <summary>Mã Tỉnh/TP (DLS_DealerCustomer.ProvinceCode).</summary>
    [Required, MaxLength(30)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Mã nguồn khách hàng (DLS_DealerCustomer.CustomerBaseCode).</summary>
    [Required, MaxLength(50)]
    public string CustomerBaseCode { get; set; } = "";

    /// <summary>Ngày sinh nhật / Thành lập (DLS_DealerCustomer.DateOfBirth).</summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>Email khách hàng (DLS_DealerCustomer.Email).</summary>
    [MaxLength(150)]
    public string? Email { get; set; }

    /// <summary>Loại giấy tờ tùy thân (DLS_DealerCustomer.IDCardType).</summary>
    [MaxLength(30)]
    public string? IDCardType { get; set; }

    /// <summary>Số CMND/CCCD/Hộ chiếu/ĐKKD (DLS_DealerCustomer.IDCardNo).</summary>
    [Required, MaxLength(50)]
    public string IDCardNo { get; set; } = "";

    /// <summary>Mã Quận/Huyện hoặc Xã/Phường (DLS_DealerCustomer.DistrictCode).</summary>
    [Required, MaxLength(30)]
    public string DistrictCode { get; set; } = "";

    /// <summary>Người đại diện (DLS_DealerCustomer.RepresentName).</summary>
    [MaxLength(150)]
    public string? RepresentName { get; set; }

    /// <summary>Chức vụ người đại diện (DLS_DealerCustomer.Position).</summary>
    [MaxLength(100)]
    public string? Position { get; set; }

    /// <summary>Tài khoản ngân hàng khách hàng (DLS_DealerCustomer.CusAccountBank).</summary>
    [MaxLength(100)]
    public string? CusAccountBank { get; set; }

    /// <summary>Ngày tạo hồ sơ khách hàng (DLS_DealerCustomer.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Số giấy phép lái xe (DLS_DealerCustomer.DriverLicenseNo).</summary>
    [MaxLength(50)]
    public string? DriverLicenseNo { get; set; }

    /// <summary>Mã nhóm tuổi / Năm sinh (DLS_DealerCustomer.RangeAgeCode).</summary>
    [MaxLength(30)]
    public string? RangeAgeCode { get; set; }

    /// <summary>Mã Tỉnh/TP đăng ký MPV (DLS_DealerCustomer.MPVProvinceCode).</summary>
    [MaxLength(30)]
    public string? MPVProvinceCode { get; set; }

    /// <summary>Tên Tỉnh/TP (DLS_DealerCustomer.ProvinceName).</summary>
    [MaxLength(120)]
    public string? ProvinceName { get; set; }

    /// <summary>Tên Quận/Huyện / Xã/Phường (DLS_DealerCustomer.DistrictName).</summary>
    [MaxLength(120)]
    public string? DistrictName { get; set; }

    /// <summary>Mã loại khách hàng (DLS_DealerCustomer.CustomerType).</summary>
    [MaxLength(30)]
    public string? CustomerType { get; set; } = DlsDealerCustomerConst.CustomerTypes.Individual;

    /// <summary>Tên loại khách hàng (DLS_DealerCustomer.CustomerTypeName).</summary>
    [MaxLength(100)]
    public string? CustomerTypeName { get; set; }

    /// <summary>Tên nguồn khách hàng (DLS_DealerCustomer.CustomerBaseName).</summary>
    [MaxLength(150)]
    public string? CustomerBaseName { get; set; }

    /// <summary>Cờ hoạt động: 1=Active, 0=Inactive.</summary>
    [Required, MaxLength(2)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
