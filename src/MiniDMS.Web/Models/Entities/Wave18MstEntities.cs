using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// 1. Thực thể Mst_MapVINSupplyDistributionSum — Danh mục tổng hợp cung ứng &amp; phân phối VIN.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_MapVINSupplyDistributionSum.cs &amp; MstMapVINSupplyDistributionSumController.cs.
/// </summary>
public class MstMapVINSupplyDistributionSum : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tổng hợp cung ứng/phân phối (SPDBSCode).</summary>
    [Required, MaxLength(60)]
    public string SPDBSCode { get; set; } = "";

    /// <summary>Tên nhóm tổng hợp cung ứng/phân phối (SPDBSName).</summary>
    [Required, MaxLength(250)]
    public string SPDBSName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 2. Thực thể Mst_Marriage — Danh mục tình trạng hôn nhân.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Marriage.cs &amp; MstMarriageController.cs.
/// </summary>
public class MstMarriage : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tình trạng hôn nhân (MarriageCode).</summary>
    [Required, MaxLength(60)]
    public string MarriageCode { get; set; } = "";

    /// <summary>Mô tả tình trạng hôn nhân (Description).</summary>
    [Required, MaxLength(250)]
    public string Description { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 3. Thực thể Mst_MinInventory — Danh mục tồn kho tối thiểu theo Model/Spec.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_MinInventory.cs &amp; MstMinInventoryController.cs.
/// </summary>
public class MstMinInventory : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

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

    /// <summary>Số lượng tồn kho tối thiểu (QtyInv).</summary>
    public decimal QtyInv { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 4. Thực thể Mst_MngRateTonKhoBanHang — Danh mục tỷ lệ ngưỡng tồn kho bán hàng theo Đại lý &amp; Model.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_MngRateTonKhoBanHang.cs &amp; MstMngRateTonKhoBanHangController.cs.
/// </summary>
public class MstMngRateTonKhoBanHang : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Ngưỡng bán hàng (NguongBH).</summary>
    public decimal NguongBH { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    /// <summary>Tên đại lý (md_DealerName).</summary>
    [MaxLength(250)]
    public string? md_DealerName { get; set; }

    /// <summary>Tên model xe (mcm_ModelName).</summary>
    [MaxLength(200)]
    public string? mcm_ModelName { get; set; }
}

/// <summary>
/// 5. Thực thể Mst_OrgCKS — Danh mục chữ ký số tổ chức / đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_OrgCKS.cs &amp; MstOrgCKSController.cs.
/// </summary>
public class MstOrgCKS : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Số serial chứng thư số (OrgCKSNumber).</summary>
    [Required, MaxLength(120)]
    public string OrgCKSNumber { get; set; } = "";

    /// <summary>Tổ chức cấp chứng thư số (OrgCKSOrg).</summary>
    [MaxLength(250)]
    public string? OrgCKSOrg { get; set; }

    /// <summary>Thời gian bắt đầu hiệu lực (EffDTimeStart).</summary>
    [MaxLength(30)]
    public string? EffDTimeStart { get; set; }

    /// <summary>Thời gian kết thúc hiệu lực (EffDTimeEnd).</summary>
    [MaxLength(30)]
    public string? EffDTimeEnd { get; set; }

    /// <summary>Thông tin Subject CTS (Subject).</summary>
    [MaxLength(400)]
    public string? Subject { get; set; }

    /// <summary>Mã số thuế (MST).</summary>
    [MaxLength(40)]
    public string? MST { get; set; }

    /// <summary>Tên doanh nghiệp người nộp thuế (NNTFullName).</summary>
    [MaxLength(300)]
    public string? NNTFullName { get; set; }

    /// <summary>Cờ hoạt động/phê duyệt 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "0";

    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 6. Thực thể Mst_ParamPDI — Danh mục tham số hệ thống PDI.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_ParamPDI.cs &amp; MstParamPDIController.cs.
/// </summary>
public class MstParamPDI : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tham số PDI (ParamCode).</summary>
    [Required, MaxLength(80)]
    public string ParamCode { get; set; } = "";

    /// <summary>Giá trị tham số PDI (ParamValue).</summary>
    [Required, MaxLength(250)]
    public string ParamValue { get; set; } = "0";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 7. Thực thể Mst_Part — Danh mục phụ tùng / vật tư.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Part.cs &amp; MstPartController.cs.
/// </summary>
public class MstPart : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã vật tư (PartCode).</summary>
    [Required, MaxLength(60)]
    public string PartCode { get; set; } = "";

    /// <summary>Tên vật tư (PartName).</summary>
    [Required, MaxLength(250)]
    public string PartName { get; set; } = "";

    /// <summary>Tên vật tư đầy đủ/tìm kiếm (PartNameFS).</summary>
    [MaxLength(250)]
    public string? PartNameFS { get; set; }

    /// <summary>Mô tả vật tư (PartDesc).</summary>
    [MaxLength(500)]
    public string? PartDesc { get; set; }

    /// <summary>Đơn vị chuẩn (PartUnitCodeStd).</summary>
    [MaxLength(40)]
    public string? PartUnitCodeStd { get; set; }

    /// <summary>Đơn vị thường dùng (PartUnitCodeDefault).</summary>
    [MaxLength(40)]
    public string? PartUnitCodeDefault { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 8a. Thực thể Mst_PaymentTerm — Danh mục điều khoản thanh toán (Header).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_PaymentTerm.cs &amp; MstPaymentTermController.cs.
/// </summary>
public class MstPaymentTerm : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã điều khoản thanh toán (PMTermNo).</summary>
    [Required, MaxLength(60)]
    public string PMTermNo { get; set; } = "";

    /// <summary>Ngày hiệu lực từ (EffectiveDateFrom).</summary>
    [Required, MaxLength(20)]
    public string EffectiveDateFrom { get; set; } = "";

    /// <summary>Ngày hiệu lực đến (EffectiveDateTo).</summary>
    [Required, MaxLength(20)]
    public string EffectiveDateTo { get; set; } = "";

    /// <summary>% Đặt cọc (DepositPercent).</summary>
    public decimal DepositPercent { get; set; }

    /// <summary>% Bảo lãnh (GuaranteePercent).</summary>
    public decimal GuaranteePercent { get; set; }

    /// <summary>Số ngày bảo lãnh (GuaranteeDays).</summary>
    public int GuaranteeDays { get; set; }

    /// <summary>Số ngày kết thúc nghĩa vụ cọc (DepositDutyEndDays).</summary>
    public int DepositDutyEndDays { get; set; }

    /// <summary>Số ngày kết thúc bảo lãnh (GuaranteeEndDays).</summary>
    public int GuaranteeEndDays { get; set; }

    /// <summary>Số ngày cọc theo ngày giao dịch (DepositDealDateDays).</summary>
    public int DepositDealDateDays { get; set; }

    /// <summary>% Hoàn thành điều kiện giao xe (DutyCompletePercent).</summary>
    public decimal DutyCompletePercent { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<MstPaymentTermDetail> Details { get; set; } = [];
    public List<MstPaymentTermDealer> Dealers { get; set; } = [];
}

/// <summary>
/// 8b. Chi tiết Model/Spec áp dụng điều khoản thanh toán (Mst_PaymentTermDetail).
/// </summary>
public class MstPaymentTermDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MstPaymentTermId { get; set; }

    [JsonIgnore]
    public MstPaymentTerm? Header { get; set; }

    [Required, MaxLength(60)]
    public string PMTermNo { get; set; } = "";

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Cờ áp dụng đặt cọc 1/0 (FlagDepositPmt).</summary>
    [Required, MaxLength(5)]
    public string FlagDepositPmt { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    [MaxLength(200)]
    public string? MCM_ModelName { get; set; }
    [MaxLength(300)]
    public string? MCS_SpecDescription { get; set; }
}

/// <summary>
/// 8c. Chi tiết Đại lý áp dụng điều khoản thanh toán (Mst_PaymentTermDealer).
/// </summary>
public class MstPaymentTermDealer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int MstPaymentTermId { get; set; }

    [JsonIgnore]
    public MstPaymentTerm? Header { get; set; }

    [Required, MaxLength(60)]
    public string PMTermNo { get; set; } = "";

    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    [MaxLength(250)]
    public string? MD_DealerName { get; set; }
}

/// <summary>
/// 9. Thực thể Mst_PaymentType — Danh mục hình thức thanh toán.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_PaymentType.cs &amp; MstPaymentTypeController.cs.
/// </summary>
public class MstPaymentType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã hình thức thanh toán (PaymentType).</summary>
    [Required, MaxLength(60)]
    public string PaymentType { get; set; } = "";

    /// <summary>Tên hình thức thanh toán (PaymentTypeName).</summary>
    [Required, MaxLength(250)]
    public string PaymentTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 10. Thực thể Mst_Plant — Danh mục nhà máy sản xuất / lắp ráp.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Plant.cs &amp; MstPlantController.cs.
/// </summary>
public class MstPlant : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nhà máy (PlantCode).</summary>
    [Required, MaxLength(60)]
    public string PlantCode { get; set; } = "";

    /// <summary>Tên nhà máy (PlantName).</summary>
    [Required, MaxLength(250)]
    public string PlantName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 11. Thực thể Mst_PointRegis — Danh mục địa điểm giao nhận xe đăng ký theo Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_PointRegis.cs &amp; MstPointRegisController.cs.
/// </summary>
public class MstPointRegis : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã địa điểm (PointRegisCode).</summary>
    [Required, MaxLength(60)]
    public string PointRegisCode { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên / Địa chỉ điểm giao xe (PointRegisName).</summary>
    [Required, MaxLength(300)]
    public string PointRegisName { get; set; } = "";

    /// <summary>Kinh độ (MapLongitude).</summary>
    [MaxLength(40)]
    public string? MapLongitude { get; set; }

    /// <summary>Vĩ độ (MapLatitude).</summary>
    [MaxLength(40)]
    public string? MapLatitude { get; set; }

    /// <summary>Bán kính cho phép (Radius).</summary>
    public decimal Radius { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    /// <summary>Tên đại lý (md_DealerName).</summary>
    [MaxLength(250)]
    public string? md_DealerName { get; set; }
}

/// <summary>
/// 12. Thực thể Mst_Port — Danh mục cảng biển / cảng nhập xuất.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Port.cs &amp; MstPortController.cs.
/// </summary>
public class MstPort : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã cảng (PortCode).</summary>
    [Required, MaxLength(60)]
    public string PortCode { get; set; } = "";

    /// <summary>Tên cảng (PortName).</summary>
    [Required, MaxLength(250)]
    public string PortName { get; set; } = "";

    /// <summary>Mã tỉnh/thành phố (ProvinceCode).</summary>
    [Required, MaxLength(60)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Địa chỉ cảng (PortAddress).</summary>
    [MaxLength(400)]
    public string? PortAddress { get; set; }

    /// <summary>Loại cảng (PortType).</summary>
    [Required, MaxLength(60)]
    public string PortType { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 13. Thực thể Mst_PortType — Danh mục loại cảng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_PortType.cs &amp; MstPortTypeController.cs.
/// </summary>
public class MstPortType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã loại cảng (PortType).</summary>
    [Required, MaxLength(60)]
    public string PortType { get; set; } = "";

    /// <summary>Tên loại cảng (PortTypeName).</summary>
    [Required, MaxLength(250)]
    public string PortTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 14. Thực thể Mst_Position — Danh mục chức vụ nhân sự.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Position.cs &amp; MstPositionController.cs.
/// </summary>
public class MstPosition : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã chức vụ (PositionCode).</summary>
    [Required, MaxLength(60)]
    public string PositionCode { get; set; } = "";

    /// <summary>Mô tả chức vụ (PositionDesc).</summary>
    [Required, MaxLength(250)]
    public string PositionDesc { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 15. Thực thể Mst_Qualification — Danh mục trình độ chuyên môn.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Qualification.cs &amp; MstQualificationController.cs.
/// </summary>
public class MstQualification : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã trình độ chuyên môn (QualificationCode).</summary>
    [Required, MaxLength(60)]
    public string QualificationCode { get; set; } = "";

    /// <summary>Tên trình độ chuyên môn (QualificationName).</summary>
    [Required, MaxLength(250)]
    public string QualificationName { get; set; } = "";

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
/// 16. Thực thể Mst_Quota — Danh mục chương trình Quota nâng cấp đơn hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Quota.cs &amp; MstQuotaController.cs.
/// </summary>
public class MstQuota : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã chương trình Quota (QuotaCode).</summary>
    [Required, MaxLength(60)]
    public string QuotaCode { get; set; } = "";

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên chương trình Quota (QuotaName).</summary>
    [Required, MaxLength(250)]
    public string QuotaName { get; set; } = "";

    /// <summary>Model điều kiện (ModelCondition).</summary>
    [Required, MaxLength(60)]
    public string ModelCondition { get; set; } = "";

    /// <summary>Model ưu đãi (ModelPromotion).</summary>
    [Required, MaxLength(60)]
    public string ModelPromotion { get; set; } = "";

    /// <summary>Mã spec điều kiện (SpecCodeCondition).</summary>
    [Required, MaxLength(60)]
    public string SpecCodeCondition { get; set; } = "";

    /// <summary>Mã spec ưu đãi (SpecCodePromotion).</summary>
    [Required, MaxLength(60)]
    public string SpecCodePromotion { get; set; } = "";

    /// <summary>Số lượng điều kiện (QtyCondition).</summary>
    public int QtyCondition { get; set; } = 1;

    /// <summary>Số lượng ưu đãi (QtyPromotion).</summary>
    public int QtyPromotion { get; set; } = 1;

    /// <summary>Ngày duyệt đơn hàng từ (SOApprDateFrom).</summary>
    [Required, MaxLength(20)]
    public string SOApprDateFrom { get; set; } = "";

    /// <summary>Ngày duyệt đơn hàng khởi tạo (SOApprDateToInit).</summary>
    [Required, MaxLength(20)]
    public string SOApprDateToInit { get; set; } = "";

    /// <summary>Ngày duyệt đơn hàng đến (SOApprDateTo).</summary>
    [Required, MaxLength(20)]
    public string SOApprDateTo { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    [MaxLength(250)]
    public string? md_DealerName { get; set; }
    [MaxLength(200)]
    public string? mcm1_ModelNameCondition { get; set; }
    [MaxLength(200)]
    public string? mcm2_ModelNamePromotion { get; set; }
    [MaxLength(300)]
    public string? mcs1_SpecDescriptionCondition { get; set; }
    [MaxLength(300)]
    public string? mcs2_SpecDescriptionPromotion { get; set; }
}

/// <summary>
/// 17. Thực thể Mst_RateApprOrderModelMax — Danh mục tỷ lệ duyệt đơn hàng tối đa theo Đại lý &amp; Model.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_RateApprOrderModelMax.cs &amp; MstRateApprOrderModelMaxController.cs.
/// </summary>
public class MstRateApprOrderModelMax : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (DealerCode).</summary>
    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã model xe (ModelCode).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tỷ lệ duyệt tối đa (RateApprMax).</summary>
    public decimal RateApprMax { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    [MaxLength(250)]
    public string? md_DealerName { get; set; }
    [MaxLength(200)]
    public string? mcm_ModelName { get; set; }
}

/// <summary>
/// 18. Thực thể Mst_RegistrationInfo — Danh mục thông tin đăng ký xe theo Năm &amp; Tỉnh/Thành.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_RegistrationInfo.cs &amp; MstRegistrationInfoController.cs.
/// </summary>
public class MstRegistrationInfo : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Năm đăng ký (RegistYear).</summary>
    [Required, MaxLength(10)]
    public string RegistYear { get; set; } = "";

    /// <summary>Mã tỉnh/thành (ProvinceCode).</summary>
    [Required, MaxLength(60)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Tên tỉnh/thành (ProvinceName).</summary>
    [MaxLength(200)]
    public string? ProvinceName { get; set; }

    /// <summary>Số lượng xe Hyundai đăng ký (Qty).</summary>
    public decimal Qty { get; set; }

    /// <summary>Thị phần % (RegistPercent).</summary>
    public decimal RegistPercent { get; set; }

    /// <summary>Tổng dung lượng thị trường (TotalAmount).</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 19. Thực thể Mst_ReqInvoiceType — Danh mục loại đề nghị xuất hóa đơn.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_ReqInvoiceType.cs &amp; MstReqInvoiceTypeController.cs.
/// </summary>
public class MstReqInvoiceType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã loại hóa đơn (ReqInvoiceType).</summary>
    [Required, MaxLength(60)]
    public string ReqInvoiceType { get; set; } = "";

    /// <summary>Tên loại hóa đơn (ReqInvoiceTypeName).</summary>
    [Required, MaxLength(250)]
    public string ReqInvoiceTypeName { get; set; } = "";

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

// 20. Mst_SalesManCertificate đã có trong Models/Entities/MstSalesMan.cs (dùng lại trực tiếp, đã mở MstSalesManId nullable).

/// <summary>
/// 21. Thực thể Mst_SalesManType — Danh mục loại nhân viên bán hàng theo Phòng ban.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_SalesManType.cs &amp; MstSalesManTypeController.cs.
/// </summary>
public class MstSalesManType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã phòng ban (DepartmentCode).</summary>
    [Required, MaxLength(60)]
    public string DepartmentCode { get; set; } = "";

    /// <summary>Mã loại nhân viên (SMType).</summary>
    [Required, MaxLength(60)]
    public string SMType { get; set; } = "";

    /// <summary>Tên loại nhân viên (SMTypeName).</summary>
    [Required, MaxLength(250)]
    public string SMTypeName { get; set; } = "";

    /// <summary>Cờ nhận email 1/0 (FlagEmail).</summary>
    [Required, MaxLength(5)]
    public string FlagEmail { get; set; } = "0";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 22. Thực thể Mst_SalesManTypeCertificate — Danh mục chứng chỉ theo Phòng ban &amp; Loại nhân viên.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_SalesManTypeCertificate.cs &amp; MstSalesManTypeCertificateController.cs.
/// </summary>
public class MstSalesManTypeCertificate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã phòng ban (DepartmentCode).</summary>
    [Required, MaxLength(60)]
    public string DepartmentCode { get; set; } = "";

    /// <summary>Mã loại nhân viên (SMType).</summary>
    [Required, MaxLength(60)]
    public string SMType { get; set; } = "";

    /// <summary>Mã chứng chỉ (CertificateCode).</summary>
    [Required, MaxLength(60)]
    public string CertificateCode { get; set; } = "";

    /// <summary>Tên chứng chỉ (CertificateName).</summary>
    [Required, MaxLength(250)]
    public string CertificateName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 23. Thực thể Mst_SalesOrderType — Danh mục loại đơn đặt hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_SalesOrderType.cs &amp; MstSalesOrderTypeController.cs.
/// </summary>
public class MstSalesOrderType : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã loại đơn hàng (SOType).</summary>
    [Required, MaxLength(60)]
    public string SOType { get; set; } = "";

    /// <summary>Tên loại đơn hàng (SOTypeName).</summary>
    [Required, MaxLength(250)]
    public string SOTypeName { get; set; } = "";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 24. Thực thể Mst_SalesPolicy — Danh mục chính sách bán hàng (17 cột thực tế).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Mst_SalesPolicy.cs &amp; MstSalesPolicyController.cs.
/// </summary>
public class MstSalesPolicy : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã chính sách bán hàng (SPCode).</summary>
    [Required, MaxLength(60)]
    public string SPCode { get; set; } = "";

    /// <summary>Tên chính sách bán hàng (SPName).</summary>
    [Required, MaxLength(250)]
    public string SPName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Thông số tỷ lệ thanh toán SOP_P01..SOP_P13.</summary>
    [MaxLength(50)] public string? SOP_P01 { get; set; }
    [MaxLength(50)] public string? SOP_P02 { get; set; }
    [MaxLength(50)] public string? SOP_P03 { get; set; }
    [MaxLength(50)] public string? SOP_P11 { get; set; }
    [MaxLength(50)] public string? SOP_P12 { get; set; }
    [MaxLength(50)] public string? SOP_P13 { get; set; }

    /// <summary>Thông số đơn vị/người dùng SOU_P01..SOU_P13.</summary>
    [MaxLength(50)] public string? SOU_P01 { get; set; }
    [MaxLength(50)] public string? SOU_P02 { get; set; }
    [MaxLength(50)] public string? SOU_P03 { get; set; }
    [MaxLength(50)] public string? SOU_P11 { get; set; }
    [MaxLength(50)] public string? SOU_P12 { get; set; }
    [MaxLength(50)] public string? SOU_P13 { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 25. Thực thể Mst_SettingRunJob — Danh mục cấu hình chạy Job tự động.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_SettingRunJob.cs &amp; MstSettingRunJobController.cs.
/// </summary>
public class MstSettingRunJob : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã Job (JobCode).</summary>
    [Required, MaxLength(80)]
    public string JobCode { get; set; } = "";

    /// <summary>Tên Job (JobName).</summary>
    [Required, MaxLength(250)]
    public string JobName { get; set; } = "";

    /// <summary>Cờ kích hoạt 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 26. Thực thể Mst_SourceInvoice — Danh mục nguồn xuất hóa đơn.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_SourceInvoice.cs &amp; MstSourceInvoiceController.cs.
/// </summary>
public class MstSourceInvoice : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã nguồn hóa đơn (SourceInvoiceCode).</summary>
    [Required, MaxLength(60)]
    public string SourceInvoiceCode { get; set; } = "";

    /// <summary>Mã mạng hệ thống (NetworkID).</summary>
    [MaxLength(60)]
    public string? NetworkID { get; set; }

    /// <summary>Tên nguồn hóa đơn (SourceInvoiceName).</summary>
    [Required, MaxLength(250)]
    public string SourceInvoiceName { get; set; } = "";

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// 27. Thực thể Mst_Storage — Danh mục kho bãi xe (không dùng FlagActive, có FlagInventoryCost 1/0).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Storage.cs &amp; MstStorageController.cs.
/// </summary>
public class MstStorage : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kho (StorageCode).</summary>
    [Required, MaxLength(60)]
    public string StorageCode { get; set; } = "";

    /// <summary>Tên kho (StorageName).</summary>
    [Required, MaxLength(250)]
    public string StorageName { get; set; } = "";

    /// <summary>Mã tỉnh/thành (ProvinceCode).</summary>
    [Required, MaxLength(60)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Địa chỉ kho (StorageAddress).</summary>
    [MaxLength(400)]
    public string? StorageAddress { get; set; }

    /// <summary>Loại kho (StorageType).</summary>
    [Required, MaxLength(60)]
    public string StorageType { get; set; } = "";

    /// <summary>Cờ tính chi phí lưu kho TCMS 1/0 (FlagInventoryCost).</summary>
    [Required, MaxLength(5)]
    public string FlagInventoryCost { get; set; } = "0";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
