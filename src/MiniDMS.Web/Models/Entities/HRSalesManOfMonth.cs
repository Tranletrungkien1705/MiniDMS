using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể HR_SalesManOfMonth — Chốt danh sách nhân viên bán hàng theo tháng của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:13918-13928 (TblHR_SalesManOfMonth)
/// - HRSalesManOfMonthController.cs &amp; MasterData.HR.cs:7987-8500
/// </summary>
public class HRSalesManOfMonth : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (TblHR_SalesManOfMonth.DealerCode :13920).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tháng chốt nhân sự dạng YYYY-MM-01 (TblHR_SalesManOfMonth.HRMonth :13921).</summary>
    [Required, MaxLength(15)]
    public string HRMonth { get; set; } = "";

    /// <summary>Số lượng NVBH đang làm việc (TblHR_SalesManOfMonth.QtySMWorking :13922).</summary>
    public int QtySMWorking { get; set; }

    /// <summary>Số lượng NVBH đã nghỉ/ngừng việc (TblHR_SalesManOfMonth.QtySMNoWorking :13923).</summary>
    public int QtySMNoWorking { get; set; }

    /// <summary>Thời điểm tạo chốt tháng (TblHR_SalesManOfMonth.CreatedDateTime :13924).</summary>
    public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (TblHR_SalesManOfMonth.CreatedBy :13925).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblHR_SalesManOfMonth.LogLUDateTime :13926).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblHR_SalesManOfMonth.LogLUBy :13927).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<HRSalesManOfMonthDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể HR_SalesManOfMonthDtl — Chi tiết hồ sơ nhân viên bán hàng theo tháng.
/// Port 1:1 từ Const.Main.cs:13929-13965 &amp; HR_SalesManOfMonthDtl.cs:94-154.
/// </summary>
public class HRSalesManOfMonthDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int HRSalesManOfMonthId { get; set; }

    [JsonIgnore]
    public HRSalesManOfMonth? Header { get; set; }

    /// <summary>Mã đại lý (TblHR_SalesManOfMonthDtl.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tháng chốt YYYY-MM-01 (TblHR_SalesManOfMonthDtl.HRMonth).</summary>
    [Required, MaxLength(15)]
    public string HRMonth { get; set; } = "";

    /// <summary>Mã nhân viên tại đại lý (TblHR_SalesManOfMonthDtl.SMCode).</summary>
    [Required, MaxLength(60)]
    public string SMCode { get; set; } = "";

    /// <summary>Mã nhân viên Hyundai hệ thống (HR_SalesManOfMonthDtl.SMHyundaiCode).</summary>
    [MaxLength(60)]
    public string? SMHyundaiCode { get; set; }

    /// <summary>Họ và tên nhân viên (TblHR_SalesManOfMonthDtl.SMName).</summary>
    [Required, MaxLength(200)]
    public string SMName { get; set; } = "";

    /// <summary>Giới tính: 0=Nam, 1=Nữ (TblHR_SalesManOfMonthDtl.SMGender).</summary>
    [MaxLength(10)]
    public string? SMGender { get; set; }

    /// <summary>Ngày sinh (TblHR_SalesManOfMonthDtl.SMDateOfBirth).</summary>
    [MaxLength(20)]
    public string? SMDateOfBirth { get; set; }

    /// <summary>Số điện thoại (TblHR_SalesManOfMonthDtl.SMPhoneNo).</summary>
    [MaxLength(30)]
    public string? SMPhoneNo { get; set; }

    /// <summary>Email (TblHR_SalesManOfMonthDtl.SMEmail).</summary>
    [MaxLength(150)]
    public string? SMEmail { get; set; }

    /// <summary>Số CMND/CCCD (IdentityCardNo).</summary>
    [MaxLength(40)]
    public string? IdentityCardNo { get; set; }

    /// <summary>Địa chỉ liên hệ (TblHR_SalesManOfMonthDtl.SMAddress).</summary>
    [MaxLength(300)]
    public string? SMAddress { get; set; }

    /// <summary>Mã tỉnh/thành phố quê quán (ProvinceCode).</summary>
    [MaxLength(30)]
    public string? ProvinceCode { get; set; }

    /// <summary>Tên tỉnh/thành phố quê quán (ProvinceName).</summary>
    [MaxLength(100)]
    public string? ProvinceName { get; set; }

    /// <summary>Mã trình độ chuyên môn (QualificationCode).</summary>
    [MaxLength(30)]
    public string? QualificationCode { get; set; }

    /// <summary>Tên trình độ chuyên môn (QualificationName).</summary>
    [MaxLength(100)]
    public string? QualificationName { get; set; }

    /// <summary>Chuyên ngành đào tạo (SMSpecialized).</summary>
    [MaxLength(150)]
    public string? SMSpecialized { get; set; }

    /// <summary>Số năm kinh nghiệm (SMYearExperence).</summary>
    [MaxLength(20)]
    public string? SMYearExperence { get; set; }

    /// <summary>Ngày bắt đầu làm việc (SMStartDate).</summary>
    [MaxLength(20)]
    public string? SMStartDate { get; set; }

    /// <summary>Ngày kết thúc làm việc (SMEndDate).</summary>
    [MaxLength(20)]
    public string? SMEndDate { get; set; }

    /// <summary>Số ngày làm việc trong hệ thống (DaysOfService).</summary>
    public int DaysOfService { get; set; }

    /// <summary>Chuỗi hiển thị số năm làm việc (YearsOfService).</summary>
    [MaxLength(80)]
    public string? YearsOfService { get; set; }

    /// <summary>Mã phòng ban (DepartmentCode).</summary>
    [MaxLength(50)]
    public string? DepartmentCode { get; set; }

    /// <summary>Tên phòng ban (DepartmentName).</summary>
    [MaxLength(150)]
    public string? DepartmentName { get; set; }

    /// <summary>Chức vụ (SMPosition).</summary>
    [MaxLength(100)]
    public string? SMPosition { get; set; }

    /// <summary>Mã chức vụ (SMPositionCode).</summary>
    [MaxLength(50)]
    public string? SMPositionCode { get; set; }

    /// <summary>Mã loại nhân viên (SMType).</summary>
    [MaxLength(50)]
    public string? SMType { get; set; }

    /// <summary>Tên loại nhân viên (SMTypeName).</summary>
    [MaxLength(150)]
    public string? SMTypeName { get; set; }

    /// <summary>Trạng thái nhân viên (SMStatus).</summary>
    [MaxLength(30)]
    public string? SMStatus { get; set; }

    /// <summary>Tên trạng thái nhân viên (SMStatusName).</summary>
    [MaxLength(100)]
    public string? SMStatusName { get; set; }

    /// <summary>Mã chứng chỉ (CertificateCode).</summary>
    [MaxLength(60)]
    public string? CertificateCode { get; set; }

    /// <summary>Ngày hết hạn chứng chỉ (EffEndCertificate).</summary>
    [MaxLength(20)]
    public string? EffEndCertificate { get; set; }

    /// <summary>Cờ hoạt động NVBH: 1=Đang làm, 0=Nghỉ (SMFlagActive).</summary>
    [Required, MaxLength(5)]
    public string SMFlagActive { get; set; } = "1";

    /// <summary>Trạng thái BĐH (BDHStatus).</summary>
    [MaxLength(30)]
    public string? BDHStatus { get; set; }

    /// <summary>Xếp loại chất lượng (QualityRank).</summary>
    [MaxLength(30)]
    public string? QualityRank { get; set; }

    /// <summary>Số lần vi phạm chế tài (ViolateNumber).</summary>
    public int ViolateNumber { get; set; }

    /// <summary>Mã điểm bán hàng (DealerSaleCode).</summary>
    [MaxLength(50)]
    public string? DealerSaleCode { get; set; }

    /// <summary>Tên điểm bán hàng (DealerSaleName).</summary>
    [MaxLength(150)]
    public string? DealerSaleName { get; set; }

    /// <summary>Website liên kết (WebsiteLink).</summary>
    [MaxLength(300)]
    public string? WebsiteLink { get; set; }

    /// <summary>Facebook cá nhân (FacebookLink).</summary>
    [MaxLength(300)]
    public string? FacebookLink { get; set; }

    /// <summary>Fanpage (FanpageLink).</summary>
    [MaxLength(300)]
    public string? FanpageLink { get; set; }

    /// <summary>Nhóm cộng đồng (GroupLink).</summary>
    [MaxLength(300)]
    public string? GroupLink { get; set; }

    /// <summary>Liên kết Zalo (ZaloLink).</summary>
    [MaxLength(300)]
    public string? ZaloLink { get; set; }

    /// <summary>Danh sách đại lý Hyundai (ListDealerHyundai).</summary>
    [MaxLength(500)]
    public string? ListDealerHyundai { get; set; }

    /// <summary>Tài khoản HTA (AccountHTA).</summary>
    [MaxLength(150)]
    public string? AccountHTA { get; set; }

    /// <summary>Ngày bắt đầu thử thách (ChallengeStartDate).</summary>
    [MaxLength(30)]
    public string? ChallengeStartDate { get; set; }

    /// <summary>Ngày kết thúc thử thách (ChallengeEndDate).</summary>
    [MaxLength(30)]
    public string? ChallengeEndDate { get; set; }

    /// <summary>Người cập nhật trạng thái (UpdateStatusBy).</summary>
    [MaxLength(100)]
    public string? UpdateStatusBy { get; set; }

    /// <summary>Thời điểm cập nhật trạng thái (UpdateStatusDtime).</summary>
    public DateTime? UpdateStatusDtime { get; set; }

    /// <summary>Mã loại vi phạm (ViolateTypeId).</summary>
    [MaxLength(60)]
    public string? ViolateTypeId { get; set; }

    /// <summary>Tên loại vi phạm (ViolateTypeName).</summary>
    [MaxLength(200)]
    public string? ViolateTypeName { get; set; }

    /// <summary>Ngày bắt đầu vi phạm (ViolateDateStart).</summary>
    [MaxLength(30)]
    public string? ViolateDateStart { get; set; }

    /// <summary>Ngày kết thúc vi phạm (ViolateDateEnd).</summary>
    [MaxLength(30)]
    public string? ViolateDateEnd { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
