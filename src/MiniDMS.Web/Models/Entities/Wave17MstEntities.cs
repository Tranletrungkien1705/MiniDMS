using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// 1. Thực thể Mst_CustomerBase — Danh mục nhóm/nguồn khách hàng cơ sở.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CustomerBase.cs &amp; MstCustomerBaseController.cs.
/// </summary>
public class MstCustomerBase : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhóm khách hàng cơ sở (CustomerBaseCode).</summary>
    [Required, MaxLength(60)]
    public string CustomerBaseCode { get; set; } = "";

    /// <summary>Tên nhóm khách hàng cơ sở (CustomerBaseName).</summary>
    [Required, MaxLength(250)]
    public string CustomerBaseName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLuBy { get; set; }
}

/// <summary>
/// 2. Thực thể Mst_CustomerType — Danh mục loại khách hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CustomerType.cs &amp; MstCustomerTypeController.cs.
/// </summary>
public class MstCustomerType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã loại khách hàng (CustomerType).</summary>
    [Required, MaxLength(60)]
    public string CustomerType { get; set; } = "";

    /// <summary>Tên loại khách hàng (CustomerTypeName).</summary>
    [Required, MaxLength(250)]
    public string CustomerTypeName { get; set; } = "";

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
/// 3. Thực thể Mst_Dealer — Danh mục Đại lý Hyundai (đủ 47 cột thực tế).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Dealer.cs &amp; MstDealerController.cs.
/// </summary>
public class MstDealer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Loại đại lý (DealerType).</summary>
    [MaxLength(60)]
    public string? DealerType { get; set; }

    /// <summary>Mã tỉnh/thành (ProvinceCode).</summary>
    [MaxLength(60)]
    public string? ProvinceCode { get; set; }

    /// <summary>Mã khu vực (AreaCode).</summary>
    [MaxLength(60)]
    public string? AreaCode { get; set; }

    /// <summary>Tên khu vực (AreaName).</summary>
    [MaxLength(200)]
    public string? AreaName { get; set; }

    /// <summary>Mã vùng cha (AreaRootCode).</summary>
    [MaxLength(60)]
    public string? AreaRootCode { get; set; }

    /// <summary>Tên vùng cha (AreaRootName).</summary>
    [MaxLength(200)]
    public string? AreaRootName { get; set; }

    /// <summary>Mã đơn vị kinh doanh (BUCode).</summary>
    [MaxLength(60)]
    public string? BUCode { get; set; }

    /// <summary>Mẫu phân cấp đơn vị (BUPattern).</summary>
    [MaxLength(120)]
    public string? BUPattern { get; set; }

    /// <summary>Tên đại lý (DealerName).</summary>
    [Required, MaxLength(250)]
    public string DealerName { get; set; } = "";

    /// <summary>Cờ đại lý trực thuộc 1/0 (FlagDirect).</summary>
    [Required, MaxLength(5)]
    public string FlagDirect { get; set; } = "0";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Quy mô đại lý (DealerScale).</summary>
    [MaxLength(60)]
    public string? DealerScale { get; set; }

    [MaxLength(60)]
    public string? DealerPhoneNo { get; set; }
    [MaxLength(60)]
    public string? DealerFaxNo { get; set; }

    [MaxLength(250)]
    public string? CompanyName { get; set; }
    [MaxLength(400)]
    public string? CompanyAddress { get; set; }
    [MaxLength(400)]
    public string? ShowroomAddress { get; set; }
    [MaxLength(400)]
    public string? GarageAddress { get; set; }
    [MaxLength(60)]
    public string? GaragePhoneNo { get; set; }
    [MaxLength(60)]
    public string? GarageFaxNo { get; set; }

    [MaxLength(150)]
    public string? DirectorName { get; set; }
    [MaxLength(60)]
    public string? DirectorPhoneNo { get; set; }
    [MaxLength(150)]
    public string? DirectorEmail { get; set; }

    [MaxLength(150)]
    public string? SalesManagerName { get; set; }
    [MaxLength(60)]
    public string? SalesManagerPhoneNo { get; set; }
    [MaxLength(150)]
    public string? SalesManagerEmail { get; set; }

    [MaxLength(150)]
    public string? GarageManagerName { get; set; }
    [MaxLength(60)]
    public string? GarageManagerPhoneNo { get; set; }
    [MaxLength(150)]
    public string? GarageManagerEmail { get; set; }

    [MaxLength(60)]
    public string? TaxCode { get; set; }
    [MaxLength(150)]
    public string? ContactName { get; set; }
    [MaxLength(150)]
    public string? Signer { get; set; }
    [MaxLength(150)]
    public string? SignerPosition { get; set; }
    [MaxLength(150)]
    public string? CtrNoSigner { get; set; }
    [MaxLength(150)]
    public string? CtrNoSignerPosition { get; set; }
    [MaxLength(150)]
    public string? HTCSTAFFINCHARGE { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }

    [MaxLength(400)]
    public string? DealerAddress01 { get; set; }
    [MaxLength(400)]
    public string? DealerAddress02 { get; set; }
    [MaxLength(400)]
    public string? DealerAddress03 { get; set; }
    [MaxLength(400)]
    public string? DealerAddress04 { get; set; }
    [MaxLength(400)]
    public string? DealerAddress05 { get; set; }

    /// <summary>Cờ thuộc TCG 1/0 (FlagTCG).</summary>
    [Required, MaxLength(5)]
    public string FlagTCG { get; set; } = "0";

    /// <summary>Cờ tự động tạo LXX 1/0 (FlagAutoLXX).</summary>
    [Required, MaxLength(5)]
    public string FlagAutoLXX { get; set; } = "0";

    /// <summary>Cờ tự động map VIN 1/0 (FlagAutoMapVIN).</summary>
    [Required, MaxLength(5)]
    public string FlagAutoMapVIN { get; set; } = "0";

    /// <summary>Cờ tự động duyệt SO 1/0 (FlagAutoSOAppr).</summary>
    [Required, MaxLength(5)]
    public string FlagAutoSOAppr { get; set; } = "0";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 4. Thực thể Mst_DealerInventoryThreshold — Ngưỡng tồn kho tối thiểu theo Đại lý &amp; Model.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DealerInventoryThreshold.cs &amp; MstDealerInventoryThresholdController.cs.
/// </summary>
public class MstDealerInventoryThreshold : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã model (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Số lượng ngưỡng (Qty).</summary>
    public decimal Qty { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(250)]
    public string? MD_DealerName { get; set; }
    [MaxLength(250)]
    public string? MCM_ModelName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 5. Thực thể Mst_DealerSale — Danh mục điểm bán hàng của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DealerSale.cs &amp; MstDealerSaleController.cs.
/// </summary>
public class MstDealerSale : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    [MaxLength(250)]
    public string? DealerName { get; set; }

    /// <summary>Mã điểm bán hàng (DealerSaleCode).</summary>
    [Required, MaxLength(60)]
    public string DealerSaleCode { get; set; } = "";

    /// <summary>Tên điểm bán hàng (DealerSaleName).</summary>
    [Required, MaxLength(250)]
    public string DealerSaleName { get; set; } = "";

    [MaxLength(400)]
    public string? DealerSaleAddress { get; set; }
    [MaxLength(60)]
    public string? ProvinceCode { get; set; }
    [MaxLength(200)]
    public string? ProvinceName { get; set; }
    [MaxLength(60)]
    public string? DistrictCode { get; set; }
    [MaxLength(200)]
    public string? DistrictName { get; set; }
    [MaxLength(60)]
    public string? DealerScale { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreateBy { get; set; }
    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 6. Thực thể Mst_DealerSalesGroupType — Nhóm loại hình bán hàng của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DealerSalesGroupType.cs &amp; MstDealerSalesGroupTypeController.cs.
/// </summary>
public class MstDealerSalesGroupType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string SalesGroupType { get; set; } = "";

    [Required, MaxLength(250)]
    public string SalesGroupTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 7. Thực thể Mst_DealerSalesType — Loại hình bán hàng của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DealerSalesType.cs &amp; MstDealerSalesTypeController.cs.
/// </summary>
public class MstDealerSalesType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string SalesType { get; set; } = "";

    [MaxLength(60)]
    public string? SalesGroupType { get; set; }

    [Required, MaxLength(250)]
    public string SalesTypeName { get; set; } = "";

    [MaxLength(250)]
    public string? SalesTypeNameVN { get; set; }

    [MaxLength(500)]
    public string? SalesTypeDescription { get; set; }

    [MaxLength(500)]
    public string? SalesTypeDescriptionVN { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 8. Thực thể Mst_DealerType — Danh mục loại đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DealerType.cs &amp; MstDealerTypeController.cs.
/// </summary>
public class MstDealerType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DealerType { get; set; } = "";

    [Required, MaxLength(250)]
    public string DealerTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 9. Thực thể Mst_DealerZone — Phân vùng thị trường của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DealerZone.cs &amp; MstDealerZoneController.cs.
/// </summary>
public class MstDealerZone : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ZoneCode { get; set; } = "";

    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(250)]
    public string? MD_DealerName { get; set; }
    [MaxLength(250)]
    public string? MZ_ZoneName { get; set; }

    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 10. Thực thể Mst_DelayTransports — Thời gian trễ vận chuyển từ Kho đến Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DelayTransports.cs &amp; MstDelayTransportsController.cs.
/// </summary>
public class MstDelayTransports : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string StorageCode { get; set; } = "";

    [MaxLength(250)]
    public string? StorageName { get; set; }

    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    [MaxLength(250)]
    public string? DealerName { get; set; }

    /// <summary>Số ngày/giờ trễ vận chuyển (DelayTransport).</summary>
    public int DelayTransport { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 11. Thực thể Mst_Department — Danh mục phòng ban.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Department.cs &amp; MstDepartmentController.cs.
/// </summary>
public class MstDepartment : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DepartmentCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string DepartmentName { get; set; } = "";

    [MaxLength(500)]
    public string? DepartmentDesc { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 12. Thực thể Mst_DevicePrice_Spec — Đơn giá thiết bị gắn thêm theo Spec xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DevicePrice_Spec.cs &amp; MstDevicePriceSpecController.cs.
/// </summary>
public class MstDevicePriceSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DeviceTypeCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string DeviceCode { get; set; } = "";

    [Required, MaxLength(20)]
    public string EffectiveDate { get; set; } = "";

    [Required, MaxLength(250)]
    public string DeviceName { get; set; } = "";

    public decimal Price { get; set; }
    public decimal VAT { get; set; }
    public decimal PriceVAT { get; set; }

    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 13. Thực thể Mst_DeviceType — Danh mục loại thiết bị (GPS, AVM, AVN...).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DeviceType.cs &amp; MstDeviceTypeController.cs.
/// </summary>
public class MstDeviceType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DeviceTypeCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string DeviceTypeName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 14. Thực thể Mst_DeviceType_Spec — Thiết lập loại thiết bị tương thích theo Spec xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DeviceType_Spec.cs &amp; MstDeviceTypeSpecController.cs.
/// </summary>
public class MstDeviceTypeSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DeviceTypeCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(250)]
    public string? DeviceTypeName { get; set; }
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 15. Thực thể Mst_Discount — Cấu hình tỷ lệ chiết khấu &amp; lãi phạt theo ngày hiệu lực.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Discount.cs &amp; MstDiscountController.cs.
/// </summary>
public class MstDiscount : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(20)]
    public string EffectiveDate { get; set; } = "";

    [MaxLength(20)]
    public string? EffectiveDateEnd { get; set; }

    public decimal DiscountPercent { get; set; }
    public decimal PenaltyPercent { get; set; }
    public decimal FnExpPercent { get; set; }
    public decimal PmtDsTCGPercent { get; set; }
    public decimal PenaltyPercentTCKT { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 16. Thực thể Mst_District — Danh mục Quận/Huyện theo Tỉnh/Thành phố.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Mst_District.cs &amp; MstDistrictController.cs.
/// </summary>
public class MstDistrict : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DistrictCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ProvinceCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string DistrictName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 17. Thực thể Mst_DOATCondition — Điều kiện tạo lệnh xuất xe (LXX) tự động.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_DOATCondition.cs &amp; MstDOATConditionController.cs.
/// </summary>
public class MstDOATCondition : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DOATConditionCode { get; set; } = "";

    [Required, MaxLength(20)]
    public string EffDateStart { get; set; } = "";

    [Required, MaxLength(20)]
    public string EffDateEnd { get; set; } = "";

    [Required, MaxLength(5)]
    public string FlagCQEndDate { get; set; } = "0";

    [Required, MaxLength(5)]
    public string FlagTaxPaymentDate { get; set; } = "0";

    [Required, MaxLength(5)]
    public string FlagPtmCoc { get; set; } = "0";

    [Required, MaxLength(5)]
    public string FlagModel { get; set; } = "0";

    public decimal ValFrom { get; set; }
    public decimal ValTo { get; set; }

    [Required, MaxLength(5)]
    public string FlagDutyComplete { get; set; } = "0";

    public decimal DutyCompleteValFrom { get; set; }
    public decimal DutyCompleteValTo { get; set; }

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public ICollection<MstDOATConditionDtl> Details { get; set; } = new List<MstDOATConditionDtl>();
}

/// <summary>
/// Chi tiết Mst_DOATConditionDtl — Danh sách Model áp dụng trong điều kiện tạo LXX tự động.
/// </summary>
public class MstDOATConditionDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MstDOATConditionId { get; set; }
    [JsonIgnore]
    public MstDOATCondition? Header { get; set; }

    [Required, MaxLength(60)]
    public string DOATConditionCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";
}

/// <summary>
/// 18. Thực thể Mst_EmailStaffWarning — Cấu hình email nhân viên nhận cảnh báo.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_EmailStaffWarning.cs &amp; MstEmailStaffWarningController.cs.
/// </summary>
public class MstEmailStaffWarning : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string EmailSWCode { get; set; } = "";

    [MaxLength(500)]
    public string? EmailSWValue { get; set; }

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
/// 19. Thực thể Mst_FormBusinessSupport — Danh mục hình thức hỗ trợ kinh doanh.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_FormBusinessSupport.cs &amp; MstFormBusinessSupportController.cs.
/// </summary>
public class MstFormBusinessSupport : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string FormBusinessSupportCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string FormBusinessSupportName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 20. Thực thể Mst_InsuranceCompany — Danh mục công ty bảo hiểm.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_InsuranceCompany.cs &amp; MstInsuranceCompanyController.cs.
/// </summary>
public class MstInsuranceCompany : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string InsCompanyCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string InsCompanyName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(500)]
    public string? Remark { get; set; }

    [MaxLength(60)]
    public string? BizUserType { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreatedBy { get; set; }
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 21. Thực thể Mst_InsuranceFee — Cấu hình tỷ lệ phí bảo hiểm vận chuyển theo Hợp đồng BH.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_InsuranceFee.cs &amp; MstInsuranceFeeController.cs.
/// </summary>
public class MstInsuranceFee : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(80)]
    public string InsuranceContractNo { get; set; } = "";

    public decimal InsurancePercent { get; set; }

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
/// 22. Thực thể Mst_InsuranceType — Danh mục loại hình &amp; tỷ lệ phí bảo hiểm theo Hãng BH.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_InsuranceType.cs &amp; MstInsuranceTypeController.cs.
/// </summary>
public class MstInsuranceType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string InsCompanyCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string InsTypeCode { get; set; } = "";

    [Required, MaxLength(20)]
    public string EffectiveDate { get; set; } = "";

    [Required, MaxLength(250)]
    public string InsTypeName { get; set; } = "";

    public decimal Rate { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreatedBy { get; set; }
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 23. Thực thể Mst_InventoryCost — Cấu hình chi phí lưu kho theo Kho &amp; Loại chi phí.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_InventoryCost.cs &amp; MstInventoryCostController.cs.
/// </summary>
public class MstInventoryCost : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string StorageCode { get; set; } = "";

    [MaxLength(250)]
    public string? StorageName { get; set; }

    [Required, MaxLength(60)]
    public string CostTypeCode { get; set; } = "";

    [MaxLength(250)]
    public string? CostTypeName { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(500)]
    public string? ListModelCode { get; set; }

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public ICollection<MstInventoryCostModel> Models { get; set; } = new List<MstInventoryCostModel>();
}

/// <summary>
/// Chi tiết Mst_InventoryCost_Model — Đơn giá chi phí lưu kho theo từng Model xe.
/// </summary>
public class MstInventoryCostModel : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MstInventoryCostId { get; set; }
    [JsonIgnore]
    public MstInventoryCost? Header { get; set; }

    [Required, MaxLength(60)]
    public string CostTypeCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string StorageCode { get; set; } = "";

    [MaxLength(250)]
    public string? StorageName { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [MaxLength(250)]
    public string? ModelName { get; set; }

    public decimal UnitPrice { get; set; }

    [MaxLength(5)]
    public string? MCM_IsActive { get; set; }

    [MaxLength(5)]
    public string? FlagExist { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 24. Thực thể Mst_InvoiceID — Danh mục ký hiệu/mẫu số hóa đơn (HTC &amp; TCG).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_InvoiceID.cs &amp; MstInvoiceIDController.cs.
/// </summary>
public class MstInvoiceID : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string InvoiceIDCode { get; set; } = "";

    /// <summary>Loại đơn vị xuất hóa đơn: HTC hoặc TCG (InvoiceIDType).</summary>
    [Required, MaxLength(20)]
    public string InvoiceIDType { get; set; } = "HTC";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 25. Thực thể Mst_InvoiceSetup — Thiết lập xuất hóa đơn HTMV / TCG theo Model xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_InvoiceSetup.cs &amp; MstInvoiceSetupController.cs.
/// </summary>
public class MstInvoiceSetup : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [MaxLength(250)]
    public string? ModelName { get; set; }

    /// <summary>Cờ xuất hóa đơn HTMV 1/0 (FlagInvoiceHTMV).</summary>
    [Required, MaxLength(5)]
    public string FlagInvoiceHTMV { get; set; } = "0";

    /// <summary>Cờ xuất hóa đơn TCG 1/0 (FlagInvoiceTCG).</summary>
    [Required, MaxLength(5)]
    public string FlagInvoiceTCG { get; set; } = "0";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 26. Thực thể Mst_MaintainTask — Danh mục công việc bảo dưỡng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_MaintainTask.cs &amp; MstMaintainTaskController.cs.
/// </summary>
public class MstMaintainTask : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string MtnTkCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string MtnTkName { get; set; } = "";

    [MaxLength(60)]
    public string? MtnTkType { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 27. Thực thể Mst_MaintainTaskItem — Hạng mục chi tiết của công việc bảo dưỡng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_MaintainTaskItem.cs &amp; MstMaintainTaskItemController.cs.
/// </summary>
public class MstMaintainTaskItem : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string MtnTkCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string MtnTkItemCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string MtnTkItemName { get; set; } = "";

    public int ViewIdx { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
