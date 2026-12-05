using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Mst_SalesMan — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:19105-19125 (SMStatus, SMType).
/// </summary>
public static class MstSalesManConst
{
    public static class Status
    {
        public const string NghiViec = "0";     // Nghỉ việc
        public const string ChinhThuc = "1";    // Chính thức
        public const string ThuViec = "2";      // Thử việc
        public const string CongTacVien = "3";  // Cộng tác viên

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [ChinhThuc] = "Chính thức (1)",
            [ThuViec] = "Thử việc (2)",
            [CongTacVien] = "Cộng tác viên (3)",
            [NghiViec] = "Nghỉ việc (0)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class SalesManType
    {
        public const string TVBH = "TVBH";
        public const string GDDH = "GDDH";
        public const string GDBH = "GDBH";
        public const string GDDV = "GDDV";
        public const string GVDTNB = "GVDTNB";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [TVBH] = "Tư vấn bán hàng (TVBH)",
            [GDBH] = "Giám đốc bán hàng (GDBH)",
            [GDDH] = "Giám đốc điều hành (GDDH)",
            [GDDV] = "Giám đốc dịch vụ (GDDV)",
            [GVDTNB] = "Giảng viên đào tạo nội bộ (GVDTNB)"
        };
    }

    public static class Gender
    {
        public const string Nam = "1";
        public const string Nu = "0";
    }
}

/// <summary>
/// Thực thể Mst_SalesMan — Hồ sơ Nhân viên bán hàng / Tư vấn bán hàng Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:13676-13716 (TblMst_SalesMan)
/// - Mst_SalesMan.cs &amp; MstSalesManController.cs &amp; MasterData.HR.cs
/// </summary>
public class MstSalesMan : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhân viên nội bộ — khóa nghiệp vụ duy nhất trong Org (SMCode).</summary>
    [Required, MaxLength(50)]
    public string SMCode { get; set; } = "";

    /// <summary>Mã nhân viên Hyundai toàn hệ thống (SMHyundaiCode).</summary>
    [Required, MaxLength(50)]
    public string SMHyundaiCode { get; set; } = "";

    /// <summary>Mã đại lý quản lý nhân viên (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý cache (DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Họ và tên nhân viên (SMName).</summary>
    [Required, MaxLength(150)]
    public string SMName { get; set; } = "";

    /// <summary>Giới tính: 1=Nam, 0=Nữ (SMGender).</summary>
    [Required, MaxLength(10)]
    public string SMGender { get; set; } = MstSalesManConst.Gender.Nam;

    /// <summary>Ngày sinh (SMDateOfBirth).</summary>
    public DateTime? SMDateOfBirth { get; set; }

    /// <summary>Số điện thoại (SMPhoneNo).</summary>
    [MaxLength(50)]
    public string? SMPhoneNo { get; set; }

    /// <summary>Email — bắt buộc nếu loại nhân viên FlagEmail=1 (SMEmail).</summary>
    [MaxLength(150)]
    public string? SMEmail { get; set; }

    /// <summary>Số CMND / CCCD (IdentityCardNo).</summary>
    [Required, MaxLength(50)]
    public string IdentityCardNo { get; set; } = "";

    /// <summary>Địa chỉ cư trú (SMAddress).</summary>
    [MaxLength(300)]
    public string? SMAddress { get; set; }

    /// <summary>Mã tỉnh/thành quê quán (ProvinceCode).</summary>
    [MaxLength(50)]
    public string? ProvinceCode { get; set; }

    /// <summary>Tên tỉnh/thành quê quán (ProvinceName).</summary>
    [MaxLength(150)]
    public string? ProvinceName { get; set; }

    /// <summary>Mã trình độ chuyên môn (QualificationCode).</summary>
    [MaxLength(50)]
    public string? QualificationCode { get; set; }

    /// <summary>Tên trình độ chuyên môn (QualificationName).</summary>
    [MaxLength(150)]
    public string? QualificationName { get; set; }

    /// <summary>Chuyên ngành đào tạo (SMSpecialized).</summary>
    [MaxLength(150)]
    public string? SMSpecialized { get; set; }

    /// <summary>Số năm kinh nghiệm (SMYearExperence).</summary>
    [MaxLength(20)]
    public string? SMYearExperence { get; set; }

    /// <summary>Ngày bắt đầu làm việc (SMStartDate).</summary>
    public DateTime? SMStartDate { get; set; }

    /// <summary>Ngày kết thúc / nghỉ việc (SMEndDate).</summary>
    public DateTime? SMEndDate { get; set; }

    /// <summary>Số năm làm việc trong hệ thống (YearsOfService).</summary>
    [MaxLength(20)]
    public string? YearsOfService { get; set; }

    /// <summary>Danh sách đại lý Hyundai từng làm việc (ListDealerHyundai).</summary>
    [MaxLength(300)]
    public string? ListDealerHyundai { get; set; }

    /// <summary>Mã phòng ban (DepartmentCode).</summary>
    [Required, MaxLength(50)]
    public string DepartmentCode { get; set; } = "KD";

    /// <summary>Tên phòng ban (DepartmentName).</summary>
    [MaxLength(150)]
    public string? DepartmentName { get; set; }

    /// <summary>Mã chức vụ (SMPosition).</summary>
    [MaxLength(50)]
    public string? SMPosition { get; set; }

    /// <summary>Mã chức danh chuẩn (SMPostionCode).</summary>
    [MaxLength(50)]
    public string? SMPostionCode { get; set; }

    /// <summary>Tên chức vụ (PositionDesc).</summary>
    [MaxLength(150)]
    public string? PositionDesc { get; set; }

    /// <summary>Mã loại nhân viên: TVBH, GDBH, GDDH... (SMType).</summary>
    [Required, MaxLength(50)]
    public string SMType { get; set; } = MstSalesManConst.SalesManType.TVBH;

    /// <summary>Tên loại nhân viên (SMTypeName).</summary>
    [MaxLength(150)]
    public string? SMTypeName { get; set; }

    /// <summary>Mã chứng chỉ chính (CertificateCode).</summary>
    [MaxLength(50)]
    public string? CertificateCode { get; set; }

    /// <summary>Trạng thái làm việc: 0=Nghỉ việc, 1=Chính thức, 2=Thử việc, 3=CTV (SMStatus).</summary>
    [Required, MaxLength(10)]
    public string SMStatus { get; set; } = MstSalesManConst.Status.ThuViec;

    /// <summary>Cờ hoạt động: 1=Active, 0=Inactive (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Lý do nghỉ việc — bắt buộc khi SMStatus=0 (SMReason).</summary>
    [MaxLength(300)]
    public string? SMReason { get; set; }

    /// <summary>Mô tả công việc / ghi chú nghỉ việc (SMDesc).</summary>
    [MaxLength(500)]
    public string? SMDesc { get; set; }

    /// <summary>Website cá nhân/đại lý (WebsiteLink).</summary>
    [MaxLength(300)]
    public string? WebsiteLink { get; set; }

    /// <summary>Facebook cá nhân (FacebookLink).</summary>
    [MaxLength(300)]
    public string? FacebookLink { get; set; }

    /// <summary>Fanpage bán hàng (FanpageLink).</summary>
    [MaxLength(300)]
    public string? FanpageLink { get; set; }

    /// <summary>Group bán hàng (GroupLink).</summary>
    [MaxLength(300)]
    public string? GroupLink { get; set; }

    /// <summary>Zalo liên hệ (ZaloLink).</summary>
    [MaxLength(300)]
    public string? ZaloLink { get; set; }

    /// <summary>Tài khoản đào tạo HTA (AccountHTA).</summary>
    [MaxLength(100)]
    public string? AccountHTA { get; set; }

    /// <summary>Trạng thái Ban Điều Hành (BDHStatus).</summary>
    [MaxLength(50)]
    public string? BDHStatus { get; set; }

    /// <summary>Tên trạng thái BĐH (BDHStatusName).</summary>
    [MaxLength(150)]
    public string? BDHStatusName { get; set; }

    /// <summary>Ngày bắt đầu thử thách (ChallengeStartDate).</summary>
    public DateTime? ChallengeStartDate { get; set; }

    /// <summary>Ngày kết thúc thử thách (ChallengeEndDate).</summary>
    public DateTime? ChallengeEndDate { get; set; }

    /// <summary>Xếp loại chất lượng (QualityRank).</summary>
    [MaxLength(50)]
    public string? QualityRank { get; set; }

    /// <summary>Tên xếp loại chất lượng (QualityRankName).</summary>
    [MaxLength(150)]
    public string? QualityRankName { get; set; }

    /// <summary>Mã điểm bán hàng (DealerSaleCode).</summary>
    [MaxLength(50)]
    public string? DealerSaleCode { get; set; }

    /// <summary>Tên điểm bán hàng (DealerSaleName).</summary>
    [MaxLength(200)]
    public string? DealerSaleName { get; set; }

    /// <summary>Tổng số chứng chỉ (Total_Certificate).</summary>
    public int Total_Certificate { get; set; }

    /// <summary>Số chứng chỉ hết hạn (Certificate_EndDate).</summary>
    public int Certificate_EndDate { get; set; }

    /// <summary>Số khóa học đào tạo (Total_Training).</summary>
    public int Total_Training { get; set; }

    /// <summary>Mã loại vi phạm chế tài hiện hành (HSMV_ViolateTypeId).</summary>
    [MaxLength(50)]
    public string? HSMV_ViolateTypeId { get; set; }

    /// <summary>Tên loại vi phạm chế tài (HSMV_ViolateTypeName).</summary>
    [MaxLength(200)]
    public string? HSMV_ViolateTypeName { get; set; }

    /// <summary>Số lần vi phạm chế tài (HSMVD_ViolateNumber).</summary>
    public int HSMVD_ViolateNumber { get; set; }

    /// <summary>Ngày bắt đầu chế tài (HSMV_ViolateDateStart).</summary>
    public DateTime? HSMV_ViolateDateStart { get; set; }

    /// <summary>Ngày kết thúc chế tài (HSMV_ViolateDateEnd).</summary>
    public DateTime? HSMV_ViolateDateEnd { get; set; }

    /// <summary>Ghi chú chế tài (HSMV_Remark).</summary>
    [MaxLength(500)]
    public string? HSMV_Remark { get; set; }

    /// <summary>Người sửa trạng thái (UpdateStatusBy).</summary>
    [MaxLength(100)]
    public string? UpdateStatusBy { get; set; }

    /// <summary>Thời gian sửa trạng thái (UpdateStatusDtime).</summary>
    public DateTime? UpdateStatusDtime { get; set; }

    /// <summary>Thời gian cập nhật mới nhất (LastestUpdDateTime).</summary>
    public DateTime? LastestUpdDateTime { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<MstSalesManCertificate> Certificates { get; set; } = [];
}

/// <summary>
/// Thực thể Mst_SalesManCertificate — Chứng chỉ đào tạo của Nhân viên bán hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:14124-14139 (TblMst_SalesManCertificate).
/// </summary>
public class MstSalesManCertificate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int? MstSalesManId { get; set; }

    [JsonIgnore]
    public MstSalesMan? SalesMan { get; set; }

    /// <summary>Mã hệ thống chứng chỉ (SMCerNo).</summary>
    [Required, MaxLength(50)]
    public string SMCerNo { get; set; } = "";

    /// <summary>Mã nhân viên (SMCode).</summary>
    [Required, MaxLength(50)]
    public string SMCode { get; set; } = "";

    /// <summary>Mã nhân sự Hyundai (SMHyundaiCode).</summary>
    [MaxLength(50)]
    public string? SMHyundaiCode { get; set; }

    /// <summary>Họ và tên nhân viên (SMName).</summary>
    [MaxLength(150)]
    public string? SMName { get; set; }

    /// <summary>Phòng ban (DepartmentCode).</summary>
    [MaxLength(50)]
    public string? DepartmentCode { get; set; }

    /// <summary>Loại nhân viên (SMType).</summary>
    [MaxLength(50)]
    public string? SMType { get; set; }

    /// <summary>Đại lý (DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Mã chứng chỉ (CertificateCode).</summary>
    [Required, MaxLength(50)]
    public string CertificateCode { get; set; } = "";

    /// <summary>Tên chứng chỉ (CertificateName).</summary>
    [MaxLength(200)]
    public string? CertificateName { get; set; }

    /// <summary>Ngày cấp chứng chỉ (EffStartCertificate).</summary>
    public DateTime? EffStartCertificate { get; set; }

    /// <summary>Ngày kết thúc chứng chỉ (EffEndCertificate).</summary>
    public DateTime? EffEndCertificate { get; set; }

    /// <summary>Ghi chú chứng chỉ (Remark).</summary>
    [MaxLength(300)]
    public string? Remark { get; set; }

    /// <summary>Ngày giờ tạo chứng chỉ (CreateDateTime).</summary>
    public DateTime CreateDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo chứng chỉ (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Ngày giờ cập nhật chứng chỉ (UpdateDateTime).</summary>
    public DateTime? UpdateDateTime { get; set; }

    /// <summary>Người cập nhật chứng chỉ (UpdateBy).</summary>
    [MaxLength(100)]
    public string? UpdateBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
