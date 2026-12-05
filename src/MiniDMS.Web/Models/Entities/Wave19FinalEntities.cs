using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

// =====================================================================
// Wave 19 FINAL-A: 26 Controller phi-Rpt* cuối cùng (100% non-Rpt* DONE)
// =====================================================================

/// <summary>
/// 1. Thực thể Mst_StorageAreaRate — Tỷ lệ cầu map kho theo vùng miền.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_StorageAreaRate.cs &amp; MstStorageAreaRateController.cs.
/// </summary>
public class MstStorageAreaRate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kho (StorageCode).</summary>
    [Required, MaxLength(60)]
    public string StorageCode { get; set; } = "";

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên model xe (ModelName).</summary>
    [MaxLength(200)]
    public string? ModelName { get; set; }

    /// <summary>Mã spec xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Đặc tả xe (SpecDescription).</summary>
    [MaxLength(300)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu ngoại thất (ColorExtCode).</summary>
    [Required, MaxLength(60)]
    public string ColorExtCode { get; set; } = "";

    /// <summary>Tên màu ngoại thất (ColorExtNameVN).</summary>
    [MaxLength(200)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Tỷ lệ MBT (MBTVal).</summary>
    public decimal MBTVal { get; set; }

    /// <summary>Tỷ lệ cầu map Miền Bắc % (MBVal).</summary>
    public decimal MBVal { get; set; }

    /// <summary>Tỷ lệ cầu map Miền Trung % (MTVal).</summary>
    public decimal MTVal { get; set; }

    /// <summary>Tỷ lệ cầu map Miền Nam % (MNVal).</summary>
    public decimal MNVal { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 2. Thực thể Mst_StorageGlobal — Danh mục kho toàn cầu theo Model.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_StorageGlobal.cs &amp; MstStorageGlobalController.cs.
/// </summary>
public class MstStorageGlobal : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kho (StorageCode).</summary>
    [Required, MaxLength(60)]
    public string StorageCode { get; set; } = "";

    /// <summary>Tên kho (StorageName).</summary>
    [MaxLength(250)]
    public string? StorageName { get; set; }

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên model xe (ModelName).</summary>
    [MaxLength(200)]
    public string? ModelName { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 3. Thực thể Mst_SysConfigInvoice — Cấu hình hóa đơn điện tử QInvoice theo đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_SysConfigInvoice.cs &amp; MstSysConfigInvoiceController.cs.
/// </summary>
public class MstSysConfigInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (DealerName).</summary>
    [MaxLength(250)]
    public string? DealerName { get; set; }

    /// <summary>Mã số thuế (MST).</summary>
    [Required, MaxLength(30)]
    public string MST { get; set; } = "";

    /// <summary>Tài khoản QInvoice (UserCodeInvoice).</summary>
    [MaxLength(120)]
    public string? UserCodeInvoice { get; set; }

    /// <summary>Mật khẩu QInvoice (UserPassInvoice — ẩn khỏi JSON API).</summary>
    [JsonIgnore]
    [MaxLength(200)]
    public string? UserPassInvoice { get; set; }

    /// <summary>Org QInvoice (OrgIDInvoice).</summary>
    [MaxLength(60)]
    public string? OrgIDInvoice { get; set; }

    /// <summary>Network QInvoice (NetworkIDInvoice).</summary>
    [MaxLength(60)]
    public string? NetworkIDInvoice { get; set; }

    /// <summary>Mẫu hóa đơn (TInvoiceCode).</summary>
    [Required, MaxLength(60)]
    public string TInvoiceCode { get; set; } = "";

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 4. Thực thể Mst_TCGCarPrice — Bảng giá xe TCG theo Loại đơn, Spec và Ngày hiệu lực.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TCGCarPrice.cs &amp; MstTCGCarPriceController.cs.
/// </summary>
public class MstTCGCarPrice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Loại đơn hàng (SOType).</summary>
    [Required, MaxLength(60)]
    public string SOType { get; set; } = "";

    /// <summary>Mã spec xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Đặc tả xe (SpecDescription).</summary>
    [MaxLength(300)]
    public string? SpecDescription { get; set; }

    /// <summary>Ngày hiệu lực yyyy-MM-dd (EffectiveDate).</summary>
    [Required, MaxLength(20)]
    public string EffectiveDate { get; set; } = "";

    /// <summary>Đơn giá xe TCG (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 5. Thực thể Mst_TCGCarSalePrice — Giá bán xe TCG theo Spec.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TCGCarSalePrice.cs &amp; MstTCGCarSalePriceController.cs.
/// </summary>
public class MstTCGCarSalePrice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã spec xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Đặc tả xe (SpecDescription).</summary>
    [MaxLength(300)]
    public string? SpecDescription { get; set; }

    /// <summary>Đơn giá bán TCG (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 6. Thực thể Mst_Training — Danh mục khóa đào tạo.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Training.cs &amp; MstTrainingController.cs.
/// </summary>
public class MstTraining : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã khóa đào tạo hệ thống (TrainingCode).</summary>
    [Required, MaxLength(60)]
    public string TrainingCode { get; set; } = "";

    /// <summary>Mã khóa đào tạo người dùng nhập (TrainingUserCode).</summary>
    [Required, MaxLength(60)]
    public string TrainingUserCode { get; set; } = "";

    /// <summary>Tên khóa đào tạo (TrainingName).</summary>
    [Required, MaxLength(250)]
    public string TrainingName { get; set; } = "";

    /// <summary>Bộ phận đào tạo (TrainingDepartment).</summary>
    [Required, MaxLength(60)]
    public string TrainingDepartment { get; set; } = "";

    /// <summary>Tên bộ phận đào tạo (TrainingDepartmentName).</summary>
    [MaxLength(200)]
    public string? TrainingDepartmentName { get; set; }

    /// <summary>Đơn vị tổ chức (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý tổ chức (DealerName).</summary>
    [MaxLength(250)]
    public string? DealerName { get; set; }

    /// <summary>Loại giảng viên: NOIBO / BENTHU3 (Trainer).</summary>
    [Required, MaxLength(60)]
    public string Trainer { get; set; } = "";

    /// <summary>Tên giảng viên (TrainerName).</summary>
    [MaxLength(200)]
    public string? TrainerName { get; set; }

    /// <summary>Tên loại giảng viên (TrainerTypeName).</summary>
    [MaxLength(200)]
    public string? TrainerTypeName { get; set; }

    /// <summary>Mô tả khóa đào tạo (Description).</summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>STT hiển thị (MyIdxSeq).</summary>
    public int MyIdxSeq { get; set; }

    /// <summary>STT xuất Excel (STT).</summary>
    public int STT { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDatetime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<MstTrainingDtl> Details { get; set; } = [];
}

/// <summary>
/// 7. Thực thể Mst_TrainingDtl — Chi tiết đào tạo nhân sự theo khóa.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TrainingDtl.cs &amp; MstTrainingDtlController.cs.
/// </summary>
public class MstTrainingDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int? MstTrainingId { get; set; }
    [JsonIgnore]
    public MstTraining? Header { get; set; }

    /// <summary>Mã chi tiết khóa đào tạo hệ thống (TrainingDtlCode).</summary>
    [Required, MaxLength(60)]
    public string TrainingDtlCode { get; set; } = "";

    /// <summary>Mã khóa đào tạo hệ thống (TrainingCode).</summary>
    [Required, MaxLength(60)]
    public string TrainingCode { get; set; } = "";

    /// <summary>Mã nhân sự Hyundai (SMHyundaiCode).</summary>
    [Required, MaxLength(60)]
    public string SMHyundaiCode { get; set; } = "";

    /// <summary>Mã nhân sự (SMCode).</summary>
    [MaxLength(60)]
    public string? SMCode { get; set; }

    /// <summary>Hình thức đào tạo (FormalityTraining).</summary>
    [MaxLength(120)]
    public string? FormalityTraining { get; set; }

    /// <summary>Ngày tổ chức yyyy-MM-dd (OrganizeDate).</summary>
    [Required, MaxLength(20)]
    public string OrganizeDate { get; set; } = "";

    /// <summary>Địa điểm đào tạo (Place).</summary>
    [Required, MaxLength(250)]
    public string Place { get; set; } = "";

    /// <summary>Kết quả / Điểm đầu vào (ResultIn).</summary>
    [MaxLength(60)]
    public string? ResultIn { get; set; }

    /// <summary>Kết quả / Điểm đầu ra (ResultOut).</summary>
    [MaxLength(60)]
    public string? ResultOut { get; set; }

    /// <summary>Mã khóa hiển thị (MST_TrainingUserCode).</summary>
    [MaxLength(60)]
    public string? MST_TrainingUserCode { get; set; }

    /// <summary>Bộ phận đào tạo (MST_TrainingDepartment).</summary>
    [MaxLength(60)]
    public string? MST_TrainingDepartment { get; set; }

    /// <summary>Tên khóa (MST_TrainingName).</summary>
    [MaxLength(250)]
    public string? MST_TrainingName { get; set; }

    /// <summary>Mã nhân sự cache (MS_SMHyundaiCode).</summary>
    [MaxLength(60)]
    public string? MS_SMHyundaiCode { get; set; }

    /// <summary>Họ và tên nhân sự (MS_SMName).</summary>
    [MaxLength(200)]
    public string? MS_SMName { get; set; }

    /// <summary>Mã đại lý (MD_DealerCode).</summary>
    [MaxLength(60)]
    public string? MD_DealerCode { get; set; }

    /// <summary>Tên đại lý (MD_DealerName).</summary>
    [MaxLength(250)]
    public string? MD_DealerName { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 8a. Thực thể Mst_TranspFeeVer — Phiên bản biểu cước vận chuyển.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TranspFee.cs &amp; MstTranspFeeController.cs.
/// </summary>
public class MstTranspFeeVer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã phiên bản biểu cước vận chuyển (TFVCode).</summary>
    [Required, MaxLength(60)]
    public string TFVCode { get; set; } = "";

    /// <summary>Ngày tạo yyyy-MM-dd (CreatedDate).</summary>
    [Required, MaxLength(20)]
    public string CreatedDate { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<MstTranspFee> Details { get; set; } = [];
}

/// <summary>
/// 8b. Thực thể Mst_TranspFee — Chi tiết cước phí vận chuyển theo tuyến, ĐVVT và Model.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TranspFee.cs &amp; MstTranspFeeController.cs.
/// </summary>
public class MstTranspFee : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int MstTranspFeeVerId { get; set; }
    [JsonIgnore]
    public MstTranspFeeVer? Version { get; set; }

    /// <summary>Mã phiên bản biểu cước (TFVCode).</summary>
    [Required, MaxLength(60)]
    public string TFVCode { get; set; } = "";

    /// <summary>Mã tỉnh giao (ProvinceCodeFrom).</summary>
    [Required, MaxLength(40)]
    public string ProvinceCodeFrom { get; set; } = "";

    /// <summary>Mã huyện giao (DistrictCodeFrom).</summary>
    [Required, MaxLength(40)]
    public string DistrictCodeFrom { get; set; } = "";

    /// <summary>Mã tỉnh nhận (ProvinceCodeTo).</summary>
    [Required, MaxLength(40)]
    public string ProvinceCodeTo { get; set; } = "";

    /// <summary>Mã huyện nhận (DistrictCodeTo).</summary>
    [Required, MaxLength(40)]
    public string DistrictCodeTo { get; set; } = "";

    /// <summary>Mã đơn vị vận tải (TransporterCode).</summary>
    [Required, MaxLength(60)]
    public string TransporterCode { get; set; } = "";

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Giá trị cước phí vận chuyển (ValFee).</summary>
    public decimal ValFee { get; set; }

    /// <summary>Số ngày dự kiến (ExpectedDays).</summary>
    public int ExpectedDays { get; set; }

    /// <summary>Tên tỉnh giao (ProvinceNameFrom).</summary>
    [MaxLength(150)]
    public string? ProvinceNameFrom { get; set; }

    /// <summary>Tên tỉnh nhận (ProvinceNameTo).</summary>
    [MaxLength(150)]
    public string? ProvinceNameTo { get; set; }

    /// <summary>Tên huyện giao (DistrictNameFrom).</summary>
    [MaxLength(150)]
    public string? DistrictNameFrom { get; set; }

    /// <summary>Tên huyện nhận (DistrictNameTo).</summary>
    [MaxLength(150)]
    public string? DistrictNameTo { get; set; }

    /// <summary>Tên ĐVVT (TransporterName).</summary>
    [MaxLength(250)]
    public string? TransporterName { get; set; }

    /// <summary>Tên model xe (ModelName).</summary>
    [MaxLength(200)]
    public string? ModelName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 9. Thực thể Mst_Transporter — Danh mục đơn vị vận tải.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Transporter.cs &amp; MstTransporterController.cs.
/// </summary>
public class MstTransporter : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>STT hiển thị (MyIdxSeq).</summary>
    public int MyIdxSeq { get; set; }

    /// <summary>Mã đơn vị vận tải (TransporterCode).</summary>
    [Required, MaxLength(60)]
    public string TransporterCode { get; set; } = "";

    /// <summary>Tên đơn vị vận tải (TransporterName).</summary>
    [Required, MaxLength(250)]
    public string TransporterName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Số hợp đồng vận chuyển (TransportContractNo).</summary>
    [Required, MaxLength(80)]
    public string TransportContractNo { get; set; } = "";

    /// <summary>Địa chỉ (Address).</summary>
    [MaxLength(300)]
    public string? Address { get; set; }

    /// <summary>Số điện thoại (PhoneNo).</summary>
    [MaxLength(40)]
    public string? PhoneNo { get; set; }

    /// <summary>Số Fax (FaxNo).</summary>
    [MaxLength(40)]
    public string? FaxNo { get; set; }

    /// <summary>Tên giám đốc (DirectorFullName).</summary>
    [MaxLength(150)]
    public string? DirectorFullName { get; set; }

    /// <summary>SĐT giám đốc (DirectorPhoneNo).</summary>
    [MaxLength(40)]
    public string? DirectorPhoneNo { get; set; }

    /// <summary>Tên người đại diện (ContactorFullName).</summary>
    [MaxLength(150)]
    public string? ContactorFullName { get; set; }

    /// <summary>SĐT người đại diện (ContactorPhoneNo).</summary>
    [MaxLength(40)]
    public string? ContactorPhoneNo { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Loại đơn vị: VT.HO / VT.CN (BizUserType).</summary>
    [MaxLength(30)]
    public string? BizUserType { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 10. Thực thể Mst_TransporterCar — Danh mục xe chuyên chở của ĐVVT.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TransporterCar.cs &amp; MstTransporterCarController.cs.
/// </summary>
public class MstTransporterCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đơn vị vận tải (TransporterCode).</summary>
    [Required, MaxLength(60)]
    public string TransporterCode { get; set; } = "";

    /// <summary>Biển số xe (PlateNo).</summary>
    [Required, MaxLength(40)]
    public string PlateNo { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 11. Thực thể Mst_TransporterDriver — Danh mục tài xế của ĐVVT.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_TransporterDriver.cs &amp; MstTransporterDriverController.cs.
/// </summary>
public class MstTransporterDriver : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đơn vị vận tải (TransporterCode).</summary>
    [Required, MaxLength(60)]
    public string TransporterCode { get; set; } = "";

    /// <summary>Số CMND/CCCD tài xế (DriverId).</summary>
    [Required, MaxLength(40)]
    public string DriverId { get; set; } = "";

    /// <summary>Họ tên tài xế (DriverFullName).</summary>
    [Required, MaxLength(150)]
    public string DriverFullName { get; set; } = "";

    /// <summary>Số bằng lái xe / hộ chiếu (DriverLicenseNo).</summary>
    [Required, MaxLength(60)]
    public string DriverLicenseNo { get; set; } = "";

    /// <summary>Số điện thoại tài xế (DriverPhoneNo).</summary>
    [MaxLength(40)]
    public string? DriverPhoneNo { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 12. Thực thể Mst_UnitPriceAVN — Đơn giá đầu AVN.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_UnitPriceAVN.cs &amp; MstUnitPriceAVNController.cs.
/// </summary>
public class MstUnitPriceAVN : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đầu AVN hệ thống (AVNCode).</summary>
    [Required, MaxLength(60)]
    public string AVNCode { get; set; } = "";

    /// <summary>Mã đầu AVN người dùng (AVNCodeUser).</summary>
    [MaxLength(60)]
    public string? AVNCodeUser { get; set; }

    /// <summary>Tên đầu AVN (AVNName).</summary>
    [MaxLength(250)]
    public string? AVNName { get; set; }

    /// <summary>Đơn giá AVN (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 13. Thực thể Mst_UnitPriceGPS — Đơn giá thiết bị GPS theo hợp đồng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_UnitPriceGPS.cs &amp; MstUnitPriceGPSController.cs.
/// </summary>
public class MstUnitPriceGPS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số hợp đồng GPS (ContractNo).</summary>
    [Required, MaxLength(80)]
    public string ContractNo { get; set; } = "";

    /// <summary>Đơn giá GPS đã gồm VAT (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Ngày hiệu lực yyyy-MM-dd (EffStartDate).</summary>
    [Required, MaxLength(20)]
    public string EffStartDate { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 14. Thực thể Mst_UPAVMSpec — Đơn giá AVM theo Spec xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_UPAVMSpec.cs &amp; MstUPAVMSpecController.cs.
/// </summary>
public class MstUPAVMSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã AVM (AVMCode).</summary>
    [Required, MaxLength(60)]
    public string AVMCode { get; set; } = "";

    /// <summary>Mã spec xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả spec xe (SpecDescription).</summary>
    [MaxLength(300)]
    public string? SpecDescription { get; set; }

    /// <summary>Đơn giá AVM theo Spec (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 15. Thực thể Mst_VINProductionYear_Actual — Năm sản xuất thực tế theo ký tự VIN.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_VINProductionYear_Actual.cs &amp; MstVINProductionYearActualController.cs.
/// </summary>
public class MstVINProductionYearActual : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Loại xe lắp ráp/nhập khẩu (AssemblyStatus).</summary>
    [Required, MaxLength(40)]
    public string AssemblyStatus { get; set; } = "";

    /// <summary>Ký tự năm sản xuất trên VIN (VINCharacters).</summary>
    [Required, MaxLength(10)]
    public string VINCharacters { get; set; } = "";

    /// <summary>Năm sản xuất thực tế (ProductionYear).</summary>
    [Required, MaxLength(10)]
    public string ProductionYear { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 16. Thực thể Mst_WarrantyExpires — Thời hạn bảo hành theo Model xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_WarrantyExpires.cs &amp; MstWarrantyExpiresController.cs.
/// </summary>
public class MstWarrantyExpires : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Thời gian bảo hành theo tháng (WarrantyExpires).</summary>
    public int WarrantyExpires { get; set; }

    /// <summary>Km giới hạn bảo hành (WarrantyKM).</summary>
    public int WarrantyKM { get; set; }

    /// <summary>Tên model xe (mcm_ModelName).</summary>
    [MaxLength(200)]
    public string? mcm_ModelName { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 17. Thực thể Mst_WSPriceGroup — Nhóm giá bán buôn/bán sỉ.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_WSPriceGroup.cs &amp; MstWSPriceGroupController.cs.
/// </summary>
public class MstWSPriceGroup : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhóm giá bán sỉ (WSPriceGroupCode).</summary>
    [Required, MaxLength(60)]
    public string WSPriceGroupCode { get; set; } = "";

    /// <summary>Tên nhóm giá bán sỉ (WSPriceGroupName).</summary>
    [Required, MaxLength(250)]
    public string WSPriceGroupName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 18. Thực thể Mst_WSPriceGroupProvince — Mapping Nhóm giá bán sỉ với Tỉnh/Thành phố.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_WSPriceGroupProvince.cs &amp; MstWSPriceGroupProvinceController.cs.
/// </summary>
public class MstWSPriceGroupProvince : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhóm giá bán sỉ (WSPriceGroupCode).</summary>
    [Required, MaxLength(60)]
    public string WSPriceGroupCode { get; set; } = "";

    /// <summary>Mã tỉnh/thành phố (ProvinceCode).</summary>
    [Required, MaxLength(40)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Tên nhóm giá bán sỉ enrich (WSPriceGroupName).</summary>
    [MaxLength(250)]
    public string? WSPriceGroupName { get; set; }

    /// <summary>Tên tỉnh/thành phố enrich (ProvinceName).</summary>
    [MaxLength(150)]
    public string? ProvinceName { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 19. Thực thể Mst_Zone — Phân vùng thị trường HTV.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Zone.cs &amp; MstZoneController.cs.
/// </summary>
public class MstZone : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã phân vùng HTV (ZoneCode).</summary>
    [Required, MaxLength(60)]
    public string ZoneCode { get; set; } = "";

    /// <summary>Tên phân vùng HTV (ZoneName).</summary>
    [Required, MaxLength(250)]
    public string ZoneName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 20. Thực thể MMS_MstCarColor — Danh mục màu xe đồng bộ MMS.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/MMS_MnfPl_Order.cs (MMS_Mst_CarColor) &amp; MMSMstCarColorController.cs.
/// </summary>
public class MMSMstCarColor : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã màu kết hợp (ColorCode).</summary>
    [Required, MaxLength(60)]
    public string ColorCode { get; set; } = "";

    /// <summary>Tên màu tiếng Việt kết hợp (Color_VN_Combined).</summary>
    [MaxLength(300)]
    public string? Color_VN_Combined { get; set; }

    /// <summary>Tên màu tiếng Anh kết hợp (Color_EN_Combined).</summary>
    [MaxLength(300)]
    public string? Color_EN_Combined { get; set; }

    /// <summary>Tên màu ngoại thất VN (ColorExtNameVN).</summary>
    [MaxLength(150)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Tên màu nội thất VN (ColorIntNameVN).</summary>
    [MaxLength(150)]
    public string? ColorIntNameVN { get; set; }

    /// <summary>Tên màu ngoại thất EN (ColorExtNameEN).</summary>
    [MaxLength(150)]
    public string? ColorExtNameEN { get; set; }

    /// <summary>Tên màu nội thất EN (ColorIntNameEN).</summary>
    [MaxLength(150)]
    public string? ColorIntNameEN { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 21. Thực thể MMS_MstCarModel — Danh mục Model xe đồng bộ MMS.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/MMS_Mst_CarModel.cs &amp; MMSMstCarModelController.cs.
/// </summary>
public class MMSMstCarModel : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã sản xuất model (ModelProductionCode).</summary>
    [MaxLength(60)]
    public string? ModelProductionCode { get; set; }

    /// <summary>Loại model (ModelType).</summary>
    [MaxLength(60)]
    public string? ModelType { get; set; }

    /// <summary>Tên model xe (ModelName).</summary>
    [Required, MaxLength(200)]
    public string ModelName { get; set; } = "";

    /// <summary>Phân khúc xe (SegmentType).</summary>
    [MaxLength(60)]
    public string? SegmentType { get; set; }

    /// <summary>Cờ sử dụng thép XLR 1/0 (FlagUseSteelXLR).</summary>
    [MaxLength(5)]
    public string? FlagUseSteelXLR { get; set; }

    /// <summary>Cờ xe điện 1/0 (FlagUseElectric).</summary>
    [MaxLength(5)]
    public string? FlagUseElectric { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 22. Thực thể MMS_MstCarSpec — Danh mục Spec xe đồng bộ MMS.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/MMS_MnfPl_Order.cs (MMS_Mst_CarSpec) &amp; MMSMstCarSpecController.cs.
/// </summary>
public class MMSMstCarSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã spec xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả spec xe (SpecDescription).</summary>
    [Required, MaxLength(300)]
    public string SpecDescription { get; set; } = "";

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 23. Thực thể MMS_MstMnfPlOrderType — Danh mục loại đơn hàng kế hoạch sản xuất MMS.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/MMS_MnfPl_Order.cs (Mst_MnfPlOrderType) &amp; MMSMstMnfPlOrderTypeController.cs.
/// </summary>
public class MMSMstMnfPlOrderType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã loại đơn hàng KHSX (OrdType).</summary>
    [Required, MaxLength(60)]
    public string OrdType { get; set; } = "";

    /// <summary>Tên loại đơn hàng KHSX (OrdTypeName).</summary>
    [Required, MaxLength(200)]
    public string OrdTypeName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 24a. Thực thể Sys_Group — Nhóm quyền người dùng hệ thống.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Sys_Group.cs &amp; SysGroupController.cs.
/// </summary>
public class SysGroup : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhóm người dùng (GroupCode).</summary>
    [Required, MaxLength(60)]
    public string GroupCode { get; set; } = "";

    /// <summary>Tên nhóm người dùng (GroupName).</summary>
    [Required, MaxLength(200)]
    public string GroupName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Mã số thuế tổ chức (MST).</summary>
    [MaxLength(30)]
    public string? MST { get; set; }

    /// <summary>Mã đối tác kênh (PartnerCode).</summary>
    [MaxLength(30)]
    public string? PartnerCode { get; set; }

    /// <summary>Đơn vị sử dụng: MAIN.HQ / MAIN.DL / BANK.HO / BANK.CN / VT.HO / VT.CN / BH.HO / BH.CN (BizUserType).</summary>
    [MaxLength(30)]
    public string? BizUserType { get; set; } = "MAIN.HQ";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<SysAccess> Accesses { get; set; } = [];
    public List<SysUserInGroup> UsersInGroup { get; set; } = [];
}

/// <summary>
/// 24b. Thực thể Sys_Access — Chi tiết đối tượng phân quyền thuộc Nhóm người dùng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Sys_Access.cs.
/// </summary>
public class SysAccess : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int SysGroupId { get; set; }
    [JsonIgnore]
    public SysGroup? Group { get; set; }

    /// <summary>Mã nhóm người dùng (GroupCode).</summary>
    [Required, MaxLength(60)]
    public string GroupCode { get; set; } = "";

    /// <summary>Mã đối tượng phân quyền (ObjectCode).</summary>
    [Required, MaxLength(100)]
    public string ObjectCode { get; set; } = "";

    /// <summary>Tên đối tượng (so_ObjectName).</summary>
    [MaxLength(200)]
    public string? so_ObjectName { get; set; }

    /// <summary>Mã dịch vụ (so_ServiceCode).</summary>
    [MaxLength(50)]
    public string? so_ServiceCode { get; set; }

    /// <summary>Loại đối tượng MENU / BTN / FUNC (so_ObjectType).</summary>
    [MaxLength(30)]
    public string? so_ObjectType { get; set; }

    /// <summary>Cờ modal (so_FlagExecModal).</summary>
    [MaxLength(5)]
    public string? so_FlagExecModal { get; set; }

    /// <summary>Cờ hoạt động đối tượng (so_FlagActive).</summary>
    [MaxLength(5)]
    public string? so_FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 24c. Thực thể Sys_UserInGroup — Chi tiết thành viên thuộc Nhóm người dùng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Sys_UserInGroup.cs.
/// </summary>
public class SysUserInGroup : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int SysGroupId { get; set; }
    [JsonIgnore]
    public SysGroup? Group { get; set; }

    /// <summary>Mã nhóm người dùng (GroupCode).</summary>
    [Required, MaxLength(60)]
    public string GroupCode { get; set; } = "";

    /// <summary>Mã người dùng (UserCode).</summary>
    [Required, MaxLength(120)]
    public string UserCode { get; set; } = "";

    /// <summary>Mã số thuế (MST).</summary>
    [MaxLength(30)]
    public string? MST { get; set; }

    /// <summary>Tên người dùng (su_UserName).</summary>
    [MaxLength(200)]
    public string? su_UserName { get; set; }

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 25. Thực thể Sys_User — Người dùng hệ thống (ẩn UserPassword &amp; VerificationCode khỏi JSON API).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Sys_User.cs &amp; SysUserController.cs.
/// </summary>
public class SysUser : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã người dùng / tài khoản đăng nhập (UserCode).</summary>
    [Required, MaxLength(120)]
    public string UserCode { get; set; } = "";

    /// <summary>Họ và tên người dùng (UserName).</summary>
    [Required, MaxLength(200)]
    public string UserName { get; set; } = "";

    /// <summary>Mật khẩu đã băm SHA-256 (UserPassword — KHÔNG BAO GIỜ trả về JSON API hoặc HTML).</summary>
    [JsonIgnore]
    [MaxLength(200)]
    public string UserPassword { get; set; } = "";

    /// <summary>Email liên hệ (Email).</summary>
    [MaxLength(150)]
    public string? Email { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [MaxLength(60)]
    public string? DealerCode { get; set; }

    /// <summary>Mã ngân hàng (BankCode).</summary>
    [MaxLength(40)]
    public string? BankCode { get; set; }

    /// <summary>Mã ĐVVT (TransporterCode).</summary>
    [MaxLength(60)]
    public string? TransporterCode { get; set; }

    /// <summary>Mã công ty bảo hiểm (InsCompanyCode).</summary>
    [MaxLength(60)]
    public string? InsCompanyCode { get; set; }

    /// <summary>Ngôn ngữ (Language).</summary>
    [MaxLength(20)]
    public string? Language { get; set; } = "vi";

    /// <summary>Số điện thoại (PhoneNo).</summary>
    [MaxLength(40)]
    public string? PhoneNo { get; set; }

    /// <summary>Múi giờ (TimeZone).</summary>
    [MaxLength(30)]
    public string? TimeZone { get; set; } = "7";

    /// <summary>UserID hệ thống (UserID).</summary>
    [MaxLength(80)]
    public string? UserID { get; set; }

    /// <summary>Cờ quản trị hệ thống 1/0 (FlagSysAdmin).</summary>
    [Required, MaxLength(5)]
    public string FlagSysAdmin { get; set; } = "0";

    /// <summary>Cờ xem toàn hệ thống 1/0 (FlagSysViewer).</summary>
    [Required, MaxLength(5)]
    public string FlagSysViewer { get; set; } = "0";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Tên đại lý cache (md_DealerName).</summary>
    [MaxLength(250)]
    public string? md_DealerName { get; set; }

    /// <summary>Tên ngân hàng cache (mb_BankName).</summary>
    [MaxLength(200)]
    public string? mb_BankName { get; set; }

    /// <summary>Tên ĐVVT cache (mt_TransporterName).</summary>
    [MaxLength(250)]
    public string? mt_TransporterName { get; set; }

    /// <summary>Tên công ty BH cache (mic_InsCompanyName).</summary>
    [MaxLength(250)]
    public string? mic_InsCompanyName { get; set; }

    /// <summary>Loại người dùng hệ thống (BizUserType).</summary>
    [MaxLength(30)]
    public string? BizUserType { get; set; } = "MAIN.HQ";

    [MaxLength(60)]
    public string? SUDealerCode { get; set; }
    [MaxLength(40)]
    public string? SUBankCode { get; set; }
    [MaxLength(5)]
    public string? SUFlagActive { get; set; }
    [MaxLength(60)]
    public string? SUTransporterCode { get; set; }
    [MaxLength(60)]
    public string? SUInsCompanyCode { get; set; }
    [MaxLength(40)]
    public string? NetworkID { get; set; }
    [MaxLength(30)]
    public string? MST { get; set; }
    [MaxLength(60)]
    public string? OrganCode { get; set; }
    [MaxLength(60)]
    public string? DepartmentCode { get; set; }
    [MaxLength(100)]
    public string? Position { get; set; }

    /// <summary>Mã xác thực bảo mật (VerificationCode — ẩn khỏi JSON API).</summary>
    [JsonIgnore]
    [MaxLength(120)]
    public string? VerificationCode { get; set; }

    [MaxLength(300)]
    public string? Avatar { get; set; }
    [MaxLength(80)]
    public string? UUID { get; set; }
    [MaxLength(5)]
    public string? FlagDLAdmin { get; set; } = "0";
    [MaxLength(5)]
    public string? FlagNNTAdmin { get; set; } = "0";
    [MaxLength(60)]
    [Column("LegacyOrgID")]
    [JsonPropertyName("legacyOrgId")]
    public string? OrgID { get; set; }
    [MaxLength(60)]
    public string? CustomerCodeSys { get; set; }
    [MaxLength(60)]
    public string? CustomerCode { get; set; }
    [MaxLength(200)]
    public string? CustomerName { get; set; }
    [MaxLength(80)]
    public string? ACId { get; set; }
    [MaxLength(300)]
    public string? ACAvatar { get; set; }
    [MaxLength(150)]
    public string? ACEmail { get; set; }
    [MaxLength(20)]
    public string? ACLanguage { get; set; }
    [MaxLength(200)]
    public string? ACName { get; set; }
    [MaxLength(40)]
    public string? ACPhone { get; set; }
    [MaxLength(30)]
    public string? ACTimeZone { get; set; }
    [MaxLength(60)]
    public string? mo_OrganCode { get; set; }
    [MaxLength(200)]
    public string? mo_OrganName { get; set; }
    [MaxLength(60)]
    public string? mdept_DepartmentCode { get; set; }
    [MaxLength(200)]
    public string? mdept_DepartmentName { get; set; }
    [MaxLength(60)]
    public string? mnnt_DealerType { get; set; }
    [MaxLength(60)]
    public string? ctitctg_CustomerGrpCode { get; set; }
    [MaxLength(5)]
    public string? md_FlagTCG { get; set; }
    [MaxLength(5)]
    public string? FlagOrdTCG { get; set; }

    /// <summary>Mã đối tác (PartnerCode).</summary>
    [MaxLength(60)]
    public string? PartnerCode { get; set; }

    /// <summary>Cờ tài khoản hội sở HQ 1/0 (FlagHQ).</summary>
    [MaxLength(5)]
    public string? FlagHQ { get; set; } = "0";

    /// <summary>Mã phân vùng đại lý (ZoneCode).</summary>
    [MaxLength(60)]
    public string? ZoneCode { get; set; }

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 26. Thực thể ZTemp_MstProvince — Danh mục tỉnh/thành phố (ZTempMstProvinceController).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Mst_Province.cs &amp; ZTempMstProvinceController.cs.
/// </summary>
public class ZTempMstProvince : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tỉnh/thành phố (ProvinceCode).</summary>
    [Required, MaxLength(40)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Mã khu vực (AreaCode).</summary>
    [MaxLength(40)]
    public string? AreaCode { get; set; }

    /// <summary>Tên tỉnh/thành phố (ProvinceName).</summary>
    [Required, MaxLength(150)]
    public string ProvinceName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 27. Thực thể Mst_LoaiThung — Danh mục loại thùng xe chuyên dùng (MstLoaiThungController .cs).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_LoaiThung.cs &amp; MstLoaiThungController .cs.
/// </summary>
public class MstLoaiThung : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã loại thùng (LoaiThung).</summary>
    [Required, MaxLength(60)]
    public string LoaiThung { get; set; } = "";

    /// <summary>Tên loại thùng (TenLoaiThung).</summary>
    [Required, MaxLength(200)]
    public string TenLoaiThung { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
