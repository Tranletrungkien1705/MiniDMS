using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho bảng Car_VIN — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.BE.cs:266 (Flag), :1680 (CVTypeCB), Const.Main.cs:18190 (CVLoaiThung).
/// </summary>
public static class CarVinConst
{
    public static class Flag
    {
        public const string Active = "1";
        public const string Inactive = "0";
    }

    /// <summary>Trạng thái đóng thùng (Const.Main.BE.cs:1680 — CVTypeCB).</summary>
    public static class TypeCB
    {
        public const string DongThung = "Y";
        public const string ChuaDongThung = "N";
        public const string BinhThuong = "NONE";

        public static readonly string[] All = [BinhThuong, ChuaDongThung, DongThung];
    }

    /// <summary>Danh mục loại thùng hợp lệ (Const.Main.cs:18190 — CVLoaiThung).</summary>
    public static class LoaiThung
    {
        public const string ThungKin = "TKI";
        public const string ThungLanh = "TLA";
        public const string ThungLung = "TLU";
        public const string KhungMuiPhuBat = "KMU";
        public const string ThungKinComposit = "TKC";
        public const string KMU1 = "KMU1";
        public const string TDL = "TDL";
        public const string TKC1 = "TKC1";
        public const string TKI1 = "TKI1";
        public const string TKP = "TKP";
        public const string TLU1 = "TLU1";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [ThungKin] = "Thùng kín (TKI)",
            [ThungLanh] = "Thùng lạnh (TLA)",
            [ThungLung] = "Thùng lửng (TLU)",
            [KhungMuiPhuBat] = "Khung mui phủ bạt (KMU)",
            [ThungKinComposit] = "Thùng kín composit (TKC)",
            [KMU1] = "Thùng khung mui SVI (KMU1)",
            [TDL] = "Thùng đông lạnh SVI (TDL)",
            [TKC1] = "Thùng kín composit SVI (TKC1)",
            [TKI1] = "Thùng kín inox SVI (TKI1)",
            [TKP] = "Thùng kín Panel SVI (TKP)",
            [TLU1] = "Thùng lửng SVI (TLU1)",
        };
    }

    /// <summary>Pháp nhân VIN: "1" = HTC, "2" = HTV/HTCLD (Car_Car.cs:149).</summary>
    public static class FlagIsHtc
    {
        public const string HTC = "1";
        public const string HTV = "2";
    }
}

/// <summary>
/// Thực thể Car_VIN — Quản lý số VIN xe.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:1015-1097 (TblCar_VIN — 82 cột vật lý)
/// - Car.1.cs:12308 (AVNScreenSerialNo), StorageFG.Maintain.cs (InStorageDate, StorageCodeTo)
/// - CarVINController.cs (61 actions)
/// Tổng: 84 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class CarVin : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Nhóm 1: Định danh, Lô nhập, Sản xuất (16 cột) ──

    /// <summary>Số khung VIN — khóa nghiệp vụ duy nhất trong Org (TblCar_VIN.VIN :1017).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Số bảng kê VIN (TblCar_VIN.VINListNo :1018).</summary>
    [MaxLength(60)]
    public string? VINListNo { get; set; }

    /// <summary>Số Packing List (TblCar_VIN.PackingListNo :1019).</summary>
    [MaxLength(60)]
    public string? PackingListNo { get; set; }

    /// <summary>Tháng sản xuất yyyy-MM (TblCar_VIN.ProductionMonth :1020).</summary>
    [MaxLength(20)]
    public string? ProductionMonth { get; set; }

    /// <summary>Số lệnh sản xuất (TblCar_VIN.WorkOrderNo :1021).</summary>
    [MaxLength(60)]
    public string? WorkOrderNo { get; set; }

    /// <summary>Mã đặc tả xe kế hoạch (TblCar_VIN.SpecCode :1022).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mã dòng xe ModelCode (TblCar_VIN.ModelCode :1023).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã màu thực tế của VIN (TblCar_VIN.ColorCode :1024).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Số đơn hàng HMC (TblCar_VIN.HMCOrderNo :1025).</summary>
    [MaxLength(60)]
    public string? HMCOrderNo { get; set; }

    /// <summary>Số đơn hàng đơn vị HMC (TblCar_VIN.HMCUnitOrderNo :1026).</summary>
    [MaxLength(60)]
    public string? HMCUnitOrderNo { get; set; }

    /// <summary>Số máy động cơ (TblCar_VIN.EngineNo :1027).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Số chìa khóa (TblCar_VIN.KeyNo :1028).</summary>
    [MaxLength(60)]
    public string? KeyNo { get; set; }

    /// <summary>Số serial ắc quy/pin EV (TblCar_VIN.BatteryNo :1089).</summary>
    [MaxLength(80)]
    public string? BatteryNo { get; set; }

    /// <summary>Năm sản xuất thực tế (TblCar_VIN.ProductionYearActual :1095).</summary>
    [MaxLength(10)]
    public string? ProductionYearActual { get; set; }

    /// <summary>Đời xe theo VIN (TblCar_VIN.VINYear :1096).</summary>
    [MaxLength(10)]
    public string? VINYear { get; set; }

    /// <summary>Tên đặc tả in hóa đơn (TblCar_VIN.InvoiceSpecName :1094).</summary>
    [MaxLength(200)]
    public string? InvoiceSpecName { get; set; }

    // ── Nhóm 2: Kho bãi, Vị trí & Sửa chữa (9 cột) ──

    /// <summary>Mã kho khởi tạo (TblCar_VIN.StorageCodeInit :1029).</summary>
    [MaxLength(50)]
    public string? StorageCodeInit { get; set; }

    /// <summary>Mã kho hiện tại (TblCar_VIN.StorageCodeCurrent :1030).</summary>
    [MaxLength(50)]
    public string? StorageCodeCurrent { get; set; }

    /// <summary>Mã kho đích điều chuyển (Biz Car_VIN.StorageCodeTo).</summary>
    [MaxLength(50)]
    public string? StorageCodeTo { get; set; }

    /// <summary>Ngày nhập kho (TblCar_VIN.StoreDate :1031).</summary>
    public DateTime? StoreDate { get; set; }

    /// <summary>Ngày dự kiến nhập kho (TblCar_VIN.StoreDateExpected :1048).</summary>
    public DateTime? StoreDateExpected { get; set; }

    /// <summary>Ngày vào bãi/kho chi tiết (Biz InStorageDate).</summary>
    public DateTime? InStorageDate { get; set; }

    /// <summary>Vị trí đỗ trong kho (TblCar_VIN.Location :1064).</summary>
    [MaxLength(80)]
    public string? Location { get; set; }

    /// <summary>Cờ xe cần sửa chữa '1'/'0' (TblCar_VIN.FlagRepair :1032).</summary>
    [MaxLength(5)]
    public string FlagRepair { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Ghi chú sửa chữa (TblCar_VIN.RepairRemark :1033).</summary>
    [MaxLength(500)]
    public string? RepairRemark { get; set; }

    // ── Nhóm 3: Đóng thùng (CB) & Phụ kiện/AVN (9 cột) ──

    /// <summary>Trạng thái đóng thùng: NONE=Bình thường, N=Chưa đóng thùng, Y=Đã đóng thùng (TblCar_VIN.TypeCB :1060).</summary>
    [MaxLength(10)]
    public string TypeCB { get; set; } = CarVinConst.TypeCB.BinhThuong;

    /// <summary>Mã loại thùng (TKI/TLA/TLU/KMU/TKC/...) (TblCar_VIN.LoaiThung :1061).</summary>
    [MaxLength(30)]
    public string? LoaiThung { get; set; }

    /// <summary>Mã đặc tả thực tế sau lắp phụ kiện/đóng thùng (TblCar_VIN.ActualSpec :1062).</summary>
    [MaxLength(60)]
    public string? ActualSpec { get; set; }

    /// <summary>Số serial thiết bị/thùng (TblCar_VIN.SerialNo :1063).</summary>
    [MaxLength(80)]
    public string? SerialNo { get; set; }

    /// <summary>Ngày nghiệm thu đóng thùng yyyy-MM-dd (TblCar_VIN.InspectionDate :1065).</summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>Mã màn hình AVN (TblCar_VIN.AVNCode :1091).</summary>
    [MaxLength(60)]
    public string? AVNCode { get; set; }

    /// <summary>Ngày lắp AVN (TblCar_VIN.AVNDate :1092).</summary>
    public DateTime? AVNDate { get; set; }

    /// <summary>Ngày giờ import dữ liệu AVN (TblCar_VIN.AVNDateImport :1093).</summary>
    public DateTime? AVNDateImport { get; set; }

    /// <summary>Số serial màn hình AVN — duy nhất toàn hệ thống nếu nhập (Car.1.cs:12308).</summary>
    [MaxLength(80)]
    public string? AVNScreenSerialNo { get; set; }

    // ── Nhóm 4: Hải quan, Đăng kiểm CQ, Tờ khai nguồn gốc CO, Thuế & Hồ sơ (22 cột) ──

    /// <summary>Số giấy chứng nhận chất lượng CQ (TblCar_VIN.CQNo :1034).</summary>
    [MaxLength(80)]
    public string? CQNo { get; set; }

    /// <summary>Ngày dự kiến kiểm tra chất lượng (TblCar_VIN.CQExpectedDate :1035).</summary>
    public DateTime? CQExpectedDate { get; set; }

    /// <summary>Ngày bắt đầu kiểm tra chất lượng (TblCar_VIN.CQStartDate :1036).</summary>
    public DateTime? CQStartDate { get; set; }

    /// <summary>Ngày cấp giấy chứng nhận chất lượng CQ (TblCar_VIN.CQEndDate :1037).</summary>
    public DateTime? CQEndDate { get; set; }

    /// <summary>Ngày dự kiến cấp CQ (TblCar_VIN.CQEndDateExpected :1049).</summary>
    public DateTime? CQEndDateExpected { get; set; }

    /// <summary>Ngày thông quan hải quan (TblCar_VIN.CustomsClearanceDate :1038).</summary>
    public DateTime? CustomsClearanceDate { get; set; }

    /// <summary>Ngày dự kiến thông quan (TblCar_VIN.CCDateExpected :1050).</summary>
    public DateTime? CCDateExpected { get; set; }

    /// <summary>Số giấy chứng nhận xuất xứ / tờ khai nguồn gốc CO (TblCar_VIN.CONo :1039).</summary>
    [MaxLength(80)]
    public string? CONo { get; set; }

    /// <summary>Ngày cấp CO / xác nhận tờ khai nguồn gốc (TblCar_VIN.CODate :1040).</summary>
    public DateTime? CODate { get; set; }

    /// <summary>Ngày dự kiến cấp CO (TblCar_VIN.CODateExpected :1051).</summary>
    public DateTime? CODateExpected { get; set; }

    /// <summary>Tình trạng giấy tờ hồ sơ xe (TblCar_VIN.DocumentsStatus :1041).</summary>
    [MaxLength(30)]
    public string? DocumentsStatus { get; set; }

    /// <summary>Số tờ khai hải quan TKHQ (TblCar_VIN.DeclarationNo :1066).</summary>
    [MaxLength(80)]
    public string? DeclarationNo { get; set; }

    /// <summary>Ngày yêu cầu giao hồ sơ (TblCar_VIN.DocDeliveryReqDate :1067).</summary>
    public DateTime? DocDeliveryReqDate { get; set; }

    /// <summary>Ngày nộp thuế nhập khẩu/TTĐB (TblCar_VIN.TaxPaymentDate :1069).</summary>
    public DateTime? TaxPaymentDate { get; set; }

    /// <summary>Số phiếu xuất xưởng FG (TblCar_VIN.FGFormNo :1070).</summary>
    [MaxLength(80)]
    public string? FGFormNo { get; set; }

    /// <summary>Ngày phát hành phiếu xuất xưởng (TblCar_VIN.IssuedDate :1071).</summary>
    public DateTime? IssuedDate { get; set; }

    /// <summary>Số phiếu kiểm tra QC (TblCar_VIN.QCNo :1072).</summary>
    [MaxLength(80)]
    public string? QCNo { get; set; }

    /// <summary>Số giấy thông quan (TblCar_VIN.ClearanceFormNo :1073).</summary>
    [MaxLength(80)]
    public string? ClearanceFormNo { get; set; }

    /// <summary>Ngày giấy thông quan (TblCar_VIN.ClearanceFormDate :1074).</summary>
    public DateTime? ClearanceFormDate { get; set; }

    /// <summary>Cờ yêu cầu giao hồ sơ '1'/'0' (TblCar_VIN.FlagDocReq :1090).</summary>
    [MaxLength(5)]
    public string FlagDocReq { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Ngày dự kiến đủ hồ sơ (TblCar_VIN.DRExpectedDate :1057).</summary>
    public DateTime? DRExpectedDate { get; set; }

    /// <summary>Ngày đủ hồ sơ (TblCar_VIN.DRFullDocDate :1058).</summary>
    public DateTime? DRFullDocDate { get; set; }

    // ── Nhóm 5: Thế chấp, Giải chấp & Vận đơn (8 cột) ──

    /// <summary>Mã ngân hàng thế chấp (TblCar_VIN.MortageBankCode :1043).</summary>
    [MaxLength(50)]
    public string? MortageBankCode { get; set; }

    /// <summary>Ngày bắt đầu thế chấp (TblCar_VIN.MortageStartDate :1044).</summary>
    public DateTime? MortageStartDate { get; set; }

    /// <summary>Ngày giải chấp / giao hồ sơ thế chấp (TblCar_VIN.MortageEndDate :1045).</summary>
    public DateTime? MortageEndDate { get; set; }

    /// <summary>Trạng thái giải chấp hồ sơ (TblCar_VIN.StatusMortageEnd :1055).</summary>
    [MaxLength(30)]
    public string? StatusMortageEnd { get; set; }

    /// <summary>Thời điểm cập nhật trạng thái giải chấp (TblCar_VIN.LogDateTimeStatusMortageEnd :1056).</summary>
    public DateTime? LogDateTimeStatusMortageEnd { get; set; }

    /// <summary>Ngày đề nghị giải chấp (TblCar_VIN.RedeemDate :1059).</summary>
    public DateTime? RedeemDate { get; set; }

    /// <summary>Mã ngân hàng bàn giao hồ sơ (TblCar_VIN.HandOverBankCode :1083).</summary>
    [MaxLength(50)]
    public string? HandOverBankCode { get; set; }

    /// <summary>Số vận đơn Bill of Lading (TblCar_VIN.BillNo :1052).</summary>
    [MaxLength(80)]
    public string? BillNo { get; set; }

    // ── Nhóm 6: Hóa đơn nhà máy, Chuyển nhượng, Giá TCG & Cabin (16 cột) ──

    /// <summary>Số hóa đơn nhà máy (TblCar_VIN.InvoiceNoFactory :1053).</summary>
    [MaxLength(80)]
    public string? InvoiceNoFactory { get; set; }

    /// <summary>Ngày hóa đơn nhà máy (TblCar_VIN.InvoiceFactoryDate :1054).</summary>
    public DateTime? InvoiceFactoryDate { get; set; }

    /// <summary>Mã tra cứu hóa đơn nhà máy (TblCar_VIN.InvoiceFactorySearch :1084).</summary>
    [MaxLength(120)]
    public string? InvoiceFactorySearch { get; set; }

    /// <summary>Số hóa đơn chuyển nhượng (TblCar_VIN.InvoiceNoTransferred :1086).</summary>
    [MaxLength(80)]
    public string? InvoiceNoTransferred { get; set; }

    /// <summary>Ngày hóa đơn chuyển nhượng (TblCar_VIN.InvoiceTransferredDate :1087).</summary>
    public DateTime? InvoiceTransferredDate { get; set; }

    /// <summary>Mã tra cứu hóa đơn chuyển nhượng (TblCar_VIN.InvoiceTransferredSearch :1088).</summary>
    [MaxLength(120)]
    public string? InvoiceTransferredSearch { get; set; }

    /// <summary>Giá xe TCG (TblCar_VIN.TCGUnitPrice :1068).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? TCGUnitPrice { get; set; }

    /// <summary>Giá hóa đơn TInvoice (TblCar_VIN.TInvoicePrice :1080).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? TInvoicePrice { get; set; }

    /// <summary>Cờ bán ngoài HTC '1'/'0' (TblCar_VIN.FlagSellOSHTC :1081).</summary>
    [MaxLength(5)]
    public string FlagSellOSHTC { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Cờ điều chỉnh hóa đơn '1'/'0' (TblCar_VIN.FlagInvoiceAdj :1082).</summary>
    [MaxLength(5)]
    public string FlagInvoiceAdj { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Pháp nhân VIN: '1'=HTC, '2'=HTV/HTCLD (TblCar_VIN.FlagisHTC :1085).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Số giấy chứng nhận cabin (TblCar_VIN.CabinCertificateNo :1075).</summary>
    [MaxLength(80)]
    public string? CabinCertificateNo { get; set; }

    /// <summary>Ngày giấy chứng nhận cabin (TblCar_VIN.CabinCertificateDate :1079).</summary>
    public DateTime? CabinCertificateDate { get; set; }

    /// <summary>Số CO cabin (TblCar_VIN.CabinCONo :1076).</summary>
    [MaxLength(80)]
    public string? CabinCONo { get; set; }

    /// <summary>Số hóa đơn cabin (TblCar_VIN.CabinInvoiceNo :1077).</summary>
    [MaxLength(80)]
    public string? CabinInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn cabin (TblCar_VIN.CabinInvoiceDate :1078).</summary>
    public DateTime? CabinInvoiceDate { get; set; }

    // ── Nhóm 7: Khác & Dấu vết cập nhật (4 cột) ──

    /// <summary>Ngày hiệu lực vận chuyển/bảo hiểm PPTD (TblCar_VIN.PPTD_DateStart :1097).</summary>
    public DateTime? PPTD_DateStart { get; set; }

    /// <summary>Ghi chú chung (TblCar_VIN.Remark :1042).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblCar_VIN.LogLUDateTime :1046).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblCar_VIN.LogLUBy :1047).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
