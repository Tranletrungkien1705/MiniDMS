using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Sto_DlvMinutes — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:60 (Stage), Const.Main.cs:18324 (TranspReqType), Storage.cs.
/// </summary>
public static class StoDlvMinutesConst
{
    public static class Status
    {
        public const string Pending = "P";      // Chờ duyệt / chờ xác nhận
        public const string Approved = "A";     // Đã duyệt / đã xác nhận
        public const string Rejected = "R";     // Từ chối / hủy duyệt
        public const string Cancel = "C";       // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ xử lý (P)",
            [Approved] = "Đã xác nhận (A)",
            [Rejected] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể Sto_DlvMinutes — Biên bản giao nhận xe (BBGN).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:17567-17693 (TblSto_DlvMinutes)
/// - Sto_DlvMinutes.cs (toàn bộ cột nghiệp vụ giao/nhận, kiểm tra kỹ thuật nơi giao &amp; nơi nhận, cước phí/phạt, GPS)
/// - StoDlvMinutesController.cs &amp; Storage.cs
/// </summary>
public class StoDlvMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số Biên bản giao nhận xe — khóa nghiệp vụ duy nhất trong Org (DlvMnNo).</summary>
    [Required, MaxLength(50)]
    public string DlvMnNo { get; set; } = "";

    /// <summary>Mã đại lý chuyển đến (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Đơn vị/đại lý chuyển từ, mặc định HTCVN (FDealerCode).</summary>
    [MaxLength(50)]
    public string? FDealerCode { get; set; }

    /// <summary>Số khung VIN (VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe CarId (CarId).</summary>
    [MaxLength(50)]
    public string? CarId { get; set; }

    /// <summary>Loại YCVT: CARTRANSPORT / STORAGEREARRANGE / CARRETRIEVE / STORAGEREARRCB (TranspReqType).</summary>
    [Required, MaxLength(30)]
    public string TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarTransport;

    /// <summary>Số Lệnh xuất xe tham chiếu (RefOrdNo).</summary>
    [Required, MaxLength(50)]
    public string RefOrdNo { get; set; } = "";

    /// <summary>Số Yêu cầu Vận tải tham chiếu (TranspReqNo).</summary>
    [Required, MaxLength(50)]
    public string TranspReqNo { get; set; } = "";

    /// <summary>Mã đơn vị vận tải (TransporterCode).</summary>
    [Required, MaxLength(50)]
    public string TransporterCode { get; set; } = "";

    /// <summary>Tên đơn vị vận tải cache (TransporterName).</summary>
    [MaxLength(200)]
    public string? TransporterName { get; set; }

    /// <summary>Địa chỉ ĐVVT cache (mtr_Address).</summary>
    [MaxLength(300)]
    public string? mtr_Address { get; set; }

    /// <summary>SĐT ĐVVT cache (mtr_PhoneNo).</summary>
    [MaxLength(50)]
    public string? mtr_PhoneNo { get; set; }

    /// <summary>Fax ĐVVT cache (mtr_FaxNo).</summary>
    [MaxLength(50)]
    public string? mtr_FaxNo { get; set; }

    /// <summary>Biển số xe chuyên chở tại nơi giao (PlateNo).</summary>
    [Required, MaxLength(50)]
    public string PlateNo { get; set; } = "";

    /// <summary>Số CCCD lái xe tại nơi giao (DriverId).</summary>
    [Required, MaxLength(50)]
    public string DriverId { get; set; } = "";

    /// <summary>Tên lái xe (DriverName).</summary>
    [MaxLength(150)]
    public string? DriverName { get; set; }

    /// <summary>Họ tên đầy đủ lái xe (DriverFullName).</summary>
    [MaxLength(150)]
    public string? DriverFullName { get; set; }

    /// <summary>Biển số xe nơi nhận (TPlateNo).</summary>
    [MaxLength(50)]
    public string? TPlateNo { get; set; }

    /// <summary>Số CCCD lái xe nơi nhận (TDriverId).</summary>
    [MaxLength(50)]
    public string? TDriverId { get; set; }

    /// <summary>Tên lái xe nơi nhận (TDriverName).</summary>
    [MaxLength(150)]
    public string? TDriverName { get; set; }

    /// <summary>Ngày giao xe / xuất kho (DlvStartDate).</summary>
    public DateTime DlvStartDate { get; set; } = DateTime.Today;

    /// <summary>Ngày dự kiến đến theo cước phí (ExpectedDlvEndDate).</summary>
    public DateTime? ExpectedDlvEndDate { get; set; }

    /// <summary>Ngày dự kiến đến theo lịch sử cước (MTFHExpectedDlvEndDate).</summary>
    public DateTime? MTFHExpectedDlvEndDate { get; set; }

    /// <summary>Ngày đến thực tế nơi nhận (DlvEndDate).</summary>
    public DateTime? DlvEndDate { get; set; }

    /// <summary>Trạng thái BBGN nơi giao: P / A / R (FDlvMnStatus).</summary>
    [Required, MaxLength(10)]
    public string FDlvMnStatus { get; set; } = StoDlvMinutesConst.Status.Pending;

    /// <summary>Trạng thái BBGN nơi nhận: "" / P / A (TDlvMnStatus).</summary>
    [MaxLength(10)]
    public string? TDlvMnStatus { get; set; }

    /// <summary>Kho xuất giao đi (FStorageCode).</summary>
    [Required, MaxLength(50)]
    public string FStorageCode { get; set; } = "";

    /// <summary>Kho nhận đích (TStorageCode).</summary>
    [Required, MaxLength(50)]
    public string TStorageCode { get; set; } = "OTHER";

    /// <summary>Mã tỉnh giao (FProvinceCode).</summary>
    [MaxLength(50)]
    public string? FProvinceCode { get; set; }

    /// <summary>Mã huyện giao (FDistrictCode).</summary>
    [MaxLength(50)]
    public string? FDistrictCode { get; set; }

    /// <summary>Mã tỉnh nhận (TProvinceCode).</summary>
    [MaxLength(50)]
    public string? TProvinceCode { get; set; }

    /// <summary>Mã huyện nhận (TDistrictCode).</summary>
    [MaxLength(50)]
    public string? TDistrictCode { get; set; }

    /// <summary>Tên tỉnh giao (ProvinceNameFrom).</summary>
    [MaxLength(150)]
    public string? ProvinceNameFrom { get; set; }

    /// <summary>Tên huyện giao (DistrictNameFrom).</summary>
    [MaxLength(150)]
    public string? DistrictNameFrom { get; set; }

    /// <summary>Tên tỉnh nhận (ProvinceNameTo).</summary>
    [MaxLength(150)]
    public string? ProvinceNameTo { get; set; }

    /// <summary>Tên huyện nhận (DistrictNameTo).</summary>
    [MaxLength(150)]
    public string? DistrictNameTo { get; set; }

    /// <summary>Địa chỉ giao (FAddress).</summary>
    [MaxLength(350)]
    public string? FAddress { get; set; }

    /// <summary>Địa chỉ nhận (TAddress).</summary>
    [MaxLength(350)]
    public string? TAddress { get; set; }

    /// <summary>Địa chỉ giao theo LXX (CDODeliveryAddress).</summary>
    [MaxLength(350)]
    public string? CDODeliveryAddress { get; set; }

    /// <summary>Tên đại lý cache (DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Địa chỉ công ty đại lý cache (CompanyAddress).</summary>
    [MaxLength(350)]
    public string? CompanyAddress { get; set; }

    /// <summary>Tên kho cache (StorageName).</summary>
    [MaxLength(200)]
    public string? StorageName { get; set; }

    /// <summary>Địa chỉ kho cache (StorageAddress).</summary>
    [MaxLength(350)]
    public string? StorageAddress { get; set; }

    // ── Thông tin xe cache từ Car_VIN / Mst_Spec ──
    [MaxLength(80)] public string? ModelCode { get; set; }
    [MaxLength(80)] public string? SpecCode { get; set; }
    [MaxLength(250)] public string? SpecDescription { get; set; }
    [MaxLength(250)] public string? AC_SpecDescription { get; set; }
    [MaxLength(80)] public string? CVActualSpec { get; set; }
    [MaxLength(80)] public string? EngineNo { get; set; }
    [MaxLength(80)] public string? SerialNo { get; set; }
    [MaxLength(80)] public string? CVSerialNo { get; set; }
    [MaxLength(50)] public string? ColorCode { get; set; }
    [MaxLength(150)] public string? mcc_ColorName { get; set; }
    [MaxLength(50)] public string? CVLoaiThung { get; set; }
    [MaxLength(50)] public string? SCDLoaiThung { get; set; }

    // ── Kiểm tra ngoại thất nơi giao (1.1 - 1.10) ──
    [MaxLength(5)] public string FStatus_OS_Chassis { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Paint { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Glass { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Wipers { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Mirrors { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_LightSystem { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Antenna { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Logo { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_Moulding { get; set; } = "1";
    [MaxLength(5)] public string FStatus_OS_CementDust { get; set; } = "1";

    // ── Kiểm tra nội thất nơi giao (2.1 - 2.14) ──
    [MaxLength(5)] public string FStatus_IS_InstrumentPanel { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_Switchs { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_Sunvisor { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_CigarLighter { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_Mirror { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_RadioCD { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_AirCondition { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_Seats { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_RoofLamps { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_RoofMat { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_FloorPanel { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_TrimPanel { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_KeyAndRemote { get; set; } = "1";
    [MaxLength(5)] public string FStatus_IS_Filter { get; set; } = "1";

    // ── Kiểm tra phụ tùng nơi giao (3.1 - 3.4) ──
    [MaxLength(5)] public string FStatus_SP_SpareWheel { get; set; } = "1";
    [MaxLength(5)] public string FStatus_SP_WheelCover { get; set; } = "1";
    [MaxLength(5)] public string FStatus_SP_ToolBag { get; set; } = "1";
    [MaxLength(5)] public string FStatus_SP_KeyEnvelope { get; set; } = "1";

    /// <summary>Số KM nơi giao (FStatus_IA_Km).</summary>
    [MaxLength(30)] public string? FStatus_IA_Km { get; set; } = "0";

    // ── Kiểm tra hồ sơ giấy tờ nơi giao (6.1 - 6.2 &amp; mặc định 0) ──
    [MaxLength(5)] public string FStatus_DA_OriginalCertificate { get; set; } = "0";
    [MaxLength(5)] public string FStatus_DA_UserManual { get; set; } = "1";
    [MaxLength(5)] public string FStatus_DA_CDGuaranty { get; set; } = "0";
    [MaxLength(5)] public string FStatus_DA_GuarantyBooklet { get; set; } = "1";
    [MaxLength(5)] public string FStatus_DA_OriginalInvoice { get; set; } = "0";
    [MaxLength(5)] public string FStatus_DA_StampedInvoice { get; set; } = "0";

    /// <summary>Trạng thái thiết bị GPS nơi giao 2.15 (FGPSDvStatus).</summary>
    [MaxLength(10)] public string FGPSDvStatus { get; set; } = "1";

    /// <summary>Ghi chú hư hỏng tại nơi giao (FRemark).</summary>
    [MaxLength(500)] public string? FRemark { get; set; }

    /// <summary>Ghi chú mục khác tại nơi giao (FStatus_IA_Remark).</summary>
    [MaxLength(500)] public string? FStatus_IA_Remark { get; set; }

    // ── Kiểm tra ngoại thất nơi nhận (1.1 - 1.10) ──
    [MaxLength(5)] public string? TStatus_OS_Chassis { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Paint { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Glass { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Wipers { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Mirrors { get; set; }
    [MaxLength(5)] public string? TStatus_OS_LightSystem { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Antenna { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Logo { get; set; }
    [MaxLength(5)] public string? TStatus_OS_Moulding { get; set; }
    [MaxLength(5)] public string? TStatus_OS_CementDust { get; set; }

    // ── Kiểm tra nội thất nơi nhận (2.1 - 2.14) ──
    [MaxLength(5)] public string? TStatus_IS_InstrumentPanel { get; set; }
    [MaxLength(5)] public string? TStatus_IS_Switchs { get; set; }
    [MaxLength(5)] public string? TStatus_IS_Sunvisor { get; set; }
    [MaxLength(5)] public string? TStatus_IS_CigarLighter { get; set; }
    [MaxLength(5)] public string? TStatus_IS_Mirror { get; set; }
    [MaxLength(5)] public string? TStatus_IS_RadioCD { get; set; }
    [MaxLength(5)] public string? TStatus_IS_AirCondition { get; set; }
    [MaxLength(5)] public string? TStatus_IS_Seats { get; set; }
    [MaxLength(5)] public string? TStatus_IS_RoofLamps { get; set; }
    [MaxLength(5)] public string? TStatus_IS_RoofMat { get; set; }
    [MaxLength(5)] public string? TStatus_IS_FloorPanel { get; set; }
    [MaxLength(5)] public string? TStatus_IS_TrimPanel { get; set; }
    [MaxLength(5)] public string? TStatus_IS_KeyAndRemote { get; set; }
    [MaxLength(5)] public string? TStatus_IS_Filter { get; set; }

    // ── Kiểm tra phụ tùng nơi nhận (3.1 - 3.4) ──
    [MaxLength(5)] public string? TStatus_SP_SpareWheel { get; set; }
    [MaxLength(5)] public string? TStatus_SP_WheelCover { get; set; }
    [MaxLength(5)] public string? TStatus_SP_ToolBag { get; set; }
    [MaxLength(5)] public string? TStatus_SP_KeyEnvelope { get; set; }

    /// <summary>Số KM nơi nhận (TStatus_IA_Km).</summary>
    [MaxLength(30)] public string? TStatus_IA_Km { get; set; }

    // ── Kiểm tra hồ sơ giấy tờ nơi nhận ──
    [MaxLength(5)] public string? TStatus_DA_OriginalCertificate { get; set; }
    [MaxLength(5)] public string? TStatus_DA_UserManual { get; set; }
    [MaxLength(5)] public string? TStatus_DA_CDGuaranty { get; set; }
    [MaxLength(5)] public string? TStatus_DA_GuarantyBooklet { get; set; }
    [MaxLength(5)] public string? TStatus_DA_OriginalInvoice { get; set; }
    [MaxLength(5)] public string? TStatus_DA_StampedInvoice { get; set; }

    /// <summary>Trạng thái thiết bị GPS nơi nhận 2.15 (TGPSDvStatus).</summary>
    [MaxLength(10)] public string? TGPSDvStatus { get; set; }

    /// <summary>Ghi chú hư hỏng tại nơi nhận (TRemark).</summary>
    [MaxLength(500)] public string? TRemark { get; set; }

    /// <summary>Ghi chú mục khác tại nơi nhận (TStatus_IA_Remark).</summary>
    [MaxLength(500)] public string? TStatus_IA_Remark { get; set; }

    /// <summary>Số thiết bị GPS đối soát Veloca (GPSDvNo).</summary>
    [MaxLength(80)] public string? GPSDvNo { get; set; }

    /// <summary>Địa chỉ GPS ghi nhận (GPSDvAddress).</summary>
    [MaxLength(350)] public string? GPSDvAddress { get; set; }

    /// <summary>Phản hồi GPS (GPSDvResponse).</summary>
    [MaxLength(350)] public string? GPSDvResponse { get; set; }

    // ── Cước phí &amp; Phạt vận chuyển ──
    [MaxLength(50)] public string? TFVCode { get; set; }
    [MaxLength(50)] public string? TPVCode { get; set; }
    public decimal? TFValSys { get; set; }
    public decimal? TFValReal { get; set; }
    public decimal? TPValSys { get; set; }
    public decimal? TPValReal { get; set; }
    [MaxLength(500)] public string? TFRemark { get; set; }
    public DateTime? TFInputDate { get; set; }
    [MaxLength(100)] public string? TFInputBy { get; set; }

    // ── Audit tạo / duyệt / xác nhận / hiệu chỉnh ──
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    [MaxLength(100)] public string? CreatedBy { get; set; }
    public DateTime? FApprovedDate { get; set; }
    [MaxLength(100)] public string? FApprovedBy { get; set; }
    public DateTime? TApprovedDate { get; set; }
    [MaxLength(100)] public string? TApprovedBy { get; set; }
    public DateTime? CorrectDate { get; set; }
    [MaxLength(100)] public string? CorrectBy { get; set; }
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;
    [MaxLength(100)] public string? LogLUBy { get; set; }
}
