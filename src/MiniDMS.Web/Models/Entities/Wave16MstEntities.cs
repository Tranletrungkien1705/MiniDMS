using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// 1. Thực thể Mst_AmplitudeApprOrd — Biên độ duyệt đơn hàng &amp; kế hoạch dự kiến theo Đại lý/Model.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_AmplitudeApprOrd.cs &amp; MstAmplitudeApprOrdController.cs.
/// </summary>
public class MstAmplitudeApprOrd : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã model (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Biên độ đặt hàng tối đa % (AmplitudeOrdMax).</summary>
    public decimal AmplitudeOrdMax { get; set; }

    /// <summary>Biên độ kế hoạch dự kiến tối đa % (AmplitudePlanMax).</summary>
    public decimal AmplitudePlanMax { get; set; }

    /// <summary>Tên đại lý (md_DealerName).</summary>
    [MaxLength(200)]
    public string? md_DealerName { get; set; }

    /// <summary>Tên model (mcm_ModelName).</summary>
    [MaxLength(200)]
    public string? mcm_ModelName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 2. Thực thể Mst_ATMV_NewSpec — Thiết lập Auto Map VIN cho Spec sản phẩm mới.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_ATMV_NewSpec.cs &amp; MstATMVNewSpecController.cs.
/// </summary>
public class MstATMVNewSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã thiết lập Auto Map VIN Spec mới (ATMVNSCode).</summary>
    [Required, MaxLength(60)]
    public string ATMVNSCode { get; set; } = "";

    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public ICollection<MstATMVNewSpecDtl> Details { get; set; } = new List<MstATMVNewSpecDtl>();
}

/// <summary>
/// Chi tiết Mst_ATMV_NewSpecDtl — Danh sách Spec &amp; số lượng map VIN theo ngày hiệu lực.
/// </summary>
public class MstATMVNewSpecDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MstATMVNewSpecId { get; set; }
    [JsonIgnore]
    public MstATMVNewSpec? Header { get; set; }

    [Required, MaxLength(60)]
    public string ATMVNSCode { get; set; } = "";

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Ngày bắt đầu hiệu lực (EffDateStart).</summary>
    [MaxLength(20)]
    public string? EffDateStart { get; set; }

    /// <summary>Ngày kết thúc hiệu lực (EffDateEnd).</summary>
    [MaxLength(20)]
    public string? EffDateEnd { get; set; }

    /// <summary>Số lượng map (QtyMap).</summary>
    public int QtyMap { get; set; }

    [MaxLength(60)]
    public string? mcs_SpecCode { get; set; }
    [MaxLength(60)]
    public string? mcs_ModelCode { get; set; }
    [MaxLength(250)]
    public string? mcs_SpecDescription { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 3. Thực thể Mst_AVM — Danh mục thiết bị Camera 360 AVM.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_AVM.cs &amp; MstAVMController.cs.
/// </summary>
public class MstAVM : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string AVMCode { get; set; } = "";

    [Required, MaxLength(200)]
    public string AVMName { get; set; } = "";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 4. Thực thể Mst_AVMSpec — Ánh xạ thiết bị AVM theo Spec xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_AVMSpec.cs &amp; MstAVMSpecController.cs.
/// </summary>
public class MstAVMSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string AVMCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 5. Thực thể Mst_AVN — Danh mục thiết bị màn hình AVN.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_AVN.cs &amp; MstAVNController.cs.
/// </summary>
public class MstAVN : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string AVNCode { get; set; } = "";

    [Required, MaxLength(200)]
    public string AVNName { get; set; } = "";

    [MaxLength(100)]
    public string? AVNCodeUser { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 6. Thực thể Mst_CabinCertificate — Danh mục giấy chứng nhận chất lượng thùng / cabin xe tải.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CabinCertificate.cs &amp; MstCabinCertificateController.cs.
/// </summary>
public class MstCabinCertificate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số giấy chứng nhận thùng (CabinCertificateNo).</summary>
    [Required, MaxLength(80)]
    public string CabinCertificateNo { get; set; } = "";

    /// <summary>Loại xe (CarType).</summary>
    [Required, MaxLength(80)]
    public string CarType { get; set; } = "";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreatedBy { get; set; }
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 7. Thực thể Mst_Calendar — Lịch ngày làm việc / ngày nghỉ hệ thống.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Mst_Calendar.cs &amp; MstCalendarController.cs.
/// </summary>
public class MstCalendar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Loại lịch (CalendarType, mặc định WORKINGDAY).</summary>
    [Required, MaxLength(40)]
    public string CalendarType { get; set; } = "WORKINGDAY";

    /// <summary>Ngày yyyy-MM-dd (Date).</summary>
    [Required, MaxLength(20)]
    public string Date { get; set; } = "";

    /// <summary>Giá trị trạng thái ngày 1/0 (StatusValue).</summary>
    [Required, MaxLength(10)]
    public string StatusValue { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 8. Thực thể Mst_CarAllocationByArea — Tỷ lệ phân bổ xe theo 3 miền (MB/MT/MN).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarAllocationByArea.cs &amp; MstCarAllocationByAreaController.cs.
/// </summary>
public class MstCarAllocationByArea : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";
    [MaxLength(200)]
    public string? ModelName { get; set; }

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Tỷ lệ phân bổ Miền Bắc % (MBPercent).</summary>
    public decimal MBPercent { get; set; }

    /// <summary>Tỷ lệ phân bổ Miền Trung % (MTPercent).</summary>
    public decimal MTPercent { get; set; }

    /// <summary>Tỷ lệ phân bổ Miền Nam % (MNPercent).</summary>
    public decimal MNPercent { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 9. Thực thể Mst_CarCancelType — Danh mục loại hủy xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarCancelType.cs &amp; MstCarCancelTypeController.cs.
/// </summary>
public class MstCarCancelType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string CarCancelType { get; set; } = "";

    [Required, MaxLength(200)]
    public string CarCancelTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 10. Thực thể Mst_CarColor — Danh mục màu xe (ngoại thất / nội thất / chi phí màu) theo Model &amp; Spec.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarColor.cs &amp; MstCarColorController.cs.
/// </summary>
public class MstCarColor : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ColorCode { get; set; } = "";

    [MaxLength(500)]
    public string? SpecCode { get; set; }

    [MaxLength(40)]
    public string? ColorExtType { get; set; }
    [MaxLength(40)]
    public string? ColorExtCode { get; set; }
    [MaxLength(150)]
    public string? ColorExtName { get; set; }
    [MaxLength(150)]
    public string? ColorExtNameVN { get; set; }

    [MaxLength(40)]
    public string? ColorIntCode { get; set; }
    [MaxLength(150)]
    public string? ColorIntName { get; set; }
    [MaxLength(150)]
    public string? ColorIntNameVN { get; set; }

    /// <summary>Chi phí màu (ColorFee).</summary>
    public decimal ColorFee { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(300)]
    public string? Remark { get; set; }

    [MaxLength(300)]
    public string? Color_Int_Ext_VN { get; set; }
    [MaxLength(300)]
    public string? Color_Int_Ext_EN { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 11. Thực thể Mst_CarDriverTest — Danh mục xe lái thử của đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarDriverTest.cs &amp; MstCarDriverTestController.cs.
/// </summary>
public class MstCarDriverTest : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Biển số xe lái thử (DrvTestPlateNo).</summary>
    [Required, MaxLength(40)]
    public string DrvTestPlateNo { get; set; } = "";

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ColorCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    [Required, MaxLength(40)]
    public string DrvTestVIN { get; set; } = "";

    [MaxLength(300)]
    public string? Remark { get; set; }
    [MaxLength(60)]
    public string? DrvTestEngineNo { get; set; }

    public decimal Price { get; set; }
    public decimal AmountSupport1 { get; set; }
    [MaxLength(20)]
    public string? DateSupport1 { get; set; }
    public decimal AmountSupport2 { get; set; }
    [MaxLength(20)]
    public string? DateSupport2 { get; set; }
    [MaxLength(80)]
    public string? ClaimNoSupport { get; set; }
    [MaxLength(80)]
    public string? CarDrvTestGPS { get; set; }

    [MaxLength(200)]
    public string? DealerName { get; set; }
    [MaxLength(200)]
    public string? ModelName { get; set; }
    [MaxLength(250)]
    public string? SpecDescription { get; set; }
    [MaxLength(300)]
    public string? Color_Int_Ext_EN { get; set; }
    [MaxLength(300)]
    public string? Color_Int_Ext_VN { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(150)]
    public string? ColorIntName { get; set; }
    [MaxLength(150)]
    public string? ColorIntnameVN { get; set; }
    [MaxLength(150)]
    public string? ColorExtname { get; set; }
    [MaxLength(150)]
    public string? ColorExtnameVN { get; set; }
    [MaxLength(60)]
    public string? StdOptCode { get; set; }
    [MaxLength(60)]
    public string? OCNCode { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 12. Thực thể Mst_CardType — Danh mục loại giấy tờ tùy thân (CMND/CCCD/Hộ chiếu...).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CardType.cs &amp; MstCardTypeController.cs.
/// </summary>
public class MstCardType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(40)]
    public string IDCardType { get; set; } = "";

    [Required, MaxLength(200)]
    public string IDCardTypeName { get; set; } = "";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 13. Thực thể Mst_CarInvoice — Cấu hình thông tin xuất hóa đơn theo Spec xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarInvoice.cs &amp; MstCarInvoiceController.cs.
/// </summary>
public class MstCarInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [MaxLength(100)]
    public string? VehiclesType { get; set; }

    public int NumberOfSeats { get; set; }

    [MaxLength(100)]
    public string? CarType { get; set; }

    public decimal VAT { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 14. Thực thể Mst_CarModel — Danh mục dòng xe (Model thương mại &amp; Model sản xuất).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarModel.cs &amp; MstCarModelController.cs.
/// </summary>
public class MstCarModel : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ModelProductionCode { get; set; } = "";

    [Required, MaxLength(200)]
    public string ModelName { get; set; } = "";

    [MaxLength(60)]
    public string? SegmentType { get; set; }

    public int QuotaDate { get; set; }

    /// <summary>Model có lập kế hoạch kinh doanh 1/0 (FlagBusinessPlan).</summary>
    [Required, MaxLength(5)]
    public string FlagBusinessPlan { get; set; } = "1";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Ảnh mẫu xe: URL /api/v1/media/{id} (bảng MediaAssets).</summary>
    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 15. Thực thể Mst_CarOCN — Danh mục mã cấu hình tùy chọn (OCN) theo Model xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarOCN.cs &amp; MstCarOCNController.cs.
/// </summary>
public class MstCarOCN : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string OCNCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string OCNDescription { get; set; } = "";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 16. Thực thể Mst_CarPrice — Bảng giá bán buôn xe theo SOType, Spec, Model, Color, WSPriceGroup &amp; năm SX.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarPrice.cs &amp; MstCarPriceController.cs.
/// </summary>
public class MstCarPrice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(40)]
    public string SOType { get; set; } = "";

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    [Required, MaxLength(20)]
    public string EffectiveDate { get; set; } = "";

    public decimal UnitPrice { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ColorCode { get; set; } = "";

    [Required, MaxLength(40)]
    public string WSPriceGroupCode { get; set; } = "ALL";

    public int ProductionYear { get; set; } = 2026;

    [MaxLength(150)]
    public string? WSPriceGroupName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 17. Thực thể Mst_CarSpec — Danh mục đặc tả kỹ thuật xe (Spec).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarSpec.cs &amp; MstCarSpecController.cs.
/// </summary>
public class MstCarSpec : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [MaxLength(60)]
    public string? RootSpec { get; set; }

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string SpecDescription { get; set; } = "";

    [Required, MaxLength(60)]
    public string StdOptCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string OCNCode { get; set; } = "";

    [MaxLength(250)]
    public string? OCNDescription { get; set; }

    [Required, MaxLength(60)]
    public string GradeCode { get; set; } = "";

    /// <summary>Trạng thái lắp ráp CKD / CBU (AssemblyStatus).</summary>
    [Required, MaxLength(20)]
    public string AssemblyStatus { get; set; } = "CKD";

    [Required, MaxLength(5)]
    public string FlagAmbulance { get; set; } = "0";

    [Required, MaxLength(5)]
    public string FlagInvoiceFactory { get; set; } = "1";

    public int NumberOfSeats { get; set; } = 5;
    public int QuotaDate { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public decimal UnitPrice { get; set; }

    [Required, MaxLength(5)]
    public string FlagDepositPmt { get; set; } = "0";

    [MaxLength(60)]
    public string? OriginNo { get; set; }
    [MaxLength(150)]
    public string? OriginName { get; set; }
    [MaxLength(300)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 18. Thực thể Mst_CarStdOpt — Danh mục Standard Option &amp; Grade theo Model xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CarStdOpt.cs &amp; MstCarStdOptController.cs.
/// </summary>
public class MstCarStdOpt : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string StdOptCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string GradeCode { get; set; } = "";

    [Required, MaxLength(250)]
    public string StdOptDescription { get; set; } = "";

    [Required, MaxLength(250)]
    public string GradeDescription { get; set; } = "";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 19. Thực thể Mst_ContractUpdateType — Danh mục loại điều chỉnh hợp đồng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_ContractUpdateType.cs &amp; MstContractUpdateTypeController.cs.
/// </summary>
public class MstContractUpdateType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string ContractUpdateType { get; set; } = "";

    [Required, MaxLength(200)]
    public string ContractUpdateTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 20. Thực thể Mst_CostType — Danh mục loại chi phí.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CostType.cs &amp; MstCostTypeController.cs.
/// </summary>
public class MstCostType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string CostTypeCode { get; set; } = "";

    [Required, MaxLength(200)]
    public string CostTypeName { get; set; } = "";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 21. Thực thể Mst_CtmRangeAge — Danh mục khoảng độ tuổi khách hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CtmRangeAge.cs &amp; MstCtmRangeAgeController.cs.
/// </summary>
public class MstCtmRangeAge : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(40)]
    public string RangeAgeCode { get; set; } = "";

    [Required, MaxLength(150)]
    public string RangeAgeName { get; set; } = "";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 22. Thực thể Mst_CtrCancelTypeDtl — Danh mục chi tiết lý do hủy hợp đồng bán lẻ.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_CtrCancelTypeDtl.cs &amp; MstCtrCancelTypeDtlController.cs.
/// </summary>
public class MstCtrCancelTypeDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string CtrCTDNo { get; set; } = "";

    [Required, MaxLength(250)]
    public string CtrCTDName { get; set; } = "";

    [Required, MaxLength(40)]
    public string CtrCType { get; set; } = "";

    [MaxLength(200)]
    public string? mcct_CtrCTypeName { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
