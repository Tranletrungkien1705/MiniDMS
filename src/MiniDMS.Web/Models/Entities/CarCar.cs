using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho bảng Car_Car — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:60 (Stage), :18446 (CarCarTypeStatus), :19253 (CarCancelType), Const.Main.BE.cs:1687 (CarAssemblyStatus).
/// </summary>
public static class CarCarConst
{
    public static class Stage
    {
        public const string Null = "N";
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Finished = "F";
        public const string Rejected = "R";
        public const string Cancel = "C";
        public const string Decline = "D";
    }

    public static class CancelType
    {
        public const string NONE = "NONE";
        public const string CN = "CN"; // Cancel Normal
        public const string ED = "ED"; // Error of Dealer
        public const string EH = "EH"; // Error of HTC

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [NONE] = "Không hủy (NONE)",
            [CN] = "Hủy thường (CN)",
            [ED] = "Lỗi đại lý (ED)",
            [EH] = "Lỗi HTC (EH)",
        };
    }

    public static class TypeStatus
    {
        public const string TTC = "TTC";
        public const string CPTC = "CPTC";
    }

    public static class AssemblyStatus
    {
        public const string CBU = "CBU";
        public const string CKD = "CKD";
        public const string DKD = "DKD";
    }
}

/// <summary>
/// Thực thể Car_Car — Quản lý xe phân phối (CarID).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:17407-17447 (TblCar_Car)
/// - Car_Car.cs:16-158 + Biz MapVIN.cs / Car.1.cs / Master.Car.1.cs (dt_Car_Car + cc.*)
/// - CarCarController.cs (53 actions)
/// Tổng: 56 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class CarCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Nhóm 1: Định danh xe, Đại lý & Đơn hàng (13 cột) ──

    /// <summary>Mã xe CarId — khóa nghiệp vụ duy nhất trong Org (TblCar_Car.CarId :17409).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Mã đại lý phân phối (TblCar_Car.DealerCode :17410).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Số hợp đồng / phụ lục hợp đồng đại lý (TblCar_Car.DlrCtrNo :17411).</summary>
    [MaxLength(80)]
    public string? DlrCtrNo { get; set; }

    /// <summary>Cờ hợp đồng điện tử DMS 4.0 '1'/'0' (Car_Car.cs:22).</summary>
    [MaxLength(5)]
    public string FlagDealerContractDMS40 { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Số đơn hàng bán Ord_SalesOrder.SOCode (TblCar_Car.SoCode :17420).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Mã kế hoạch bán hàng SPCode (Biz cc.SPCode).</summary>
    [MaxLength(60)]
    public string? SPCode { get; set; }

    /// <summary>Lệnh sản xuất tạm thời (Car.1.cs:2039 — WorkOrderNoTemp).</summary>
    [MaxLength(60)]
    public string? WorkOrderNoTemp { get; set; }

    /// <summary>Ngày tạo mã xe (TblCar_Car.CreatedDate :17439).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo mã xe (Biz cc.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày xác nhận đơn hàng (TblCar_Car.ApprovedDate :17426).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Ngày hết hạn thanh toán đặt cọc (TblCar_Car.DepositDutyEndDate :17427).</summary>
    public DateTime? DepositDutyEndDate { get; set; }

    /// <summary>Ngày hết hạn phát hành bảo lãnh (TblCar_Car.GrtEndDate :17428).</summary>
    public DateTime? GrtEndDate { get; set; }

    /// <summary>Tháng đơn hàng yyyy-MM (Car_Car.cs:139 — OrderMonth / MonthOrder).</summary>
    [MaxLength(20)]
    public string? OrderMonth { get; set; }

    // ── Nhóm 2: Model, Đặc tả, Màu kế hoạch & Lắp ráp (6 cột) ──

    /// <summary>Mã dòng xe (TblCar_Car.ModelCode :17416).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã đặc tả gốc RootSpec (Car_Car.cs:142).</summary>
    [MaxLength(60)]
    public string? RootSpec { get; set; }

    /// <summary>Mã đặc tả xe hiện tại (TblCar_Car.SpecCode :17423).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả đặc tả xe (TblCar_Car.SpecDescription :17424).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu kế hoạch (TblCar_Car.ColorCode :17446).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Trạng thái lắp ráp CBU / CKD / DKD (Biz cc.AssemblyStatus).</summary>
    [MaxLength(10)]
    public string? AssemblyStatus { get; set; }

    // ── Nhóm 3: Ghép VIN — MapVIN / UnmapVIN (11 cột) ──

    /// <summary>Số VIN đã ghép vào mã xe (TblCar_Car.VIN :17412). NULL nếu chưa map VIN.</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Ngày ghép VIN (TblCar_Car.MapVINDate :17444).</summary>
    public DateTime? MapVINDate { get; set; }

    /// <summary>Người thực hiện ghép VIN (Biz cc.MapVINBy).</summary>
    [MaxLength(100)]
    public string? MapVINBy { get; set; }

    /// <summary>Thứ tự ưu tiên ghép VIN (Biz MapVIN.cs:3879 — MapVINRanking).</summary>
    public int? MapVINRanking { get; set; }

    /// <summary>Kho lấy xe tại thời điểm Map VIN (MapVIN.cs:1644 — MapVINStorage).</summary>
    [MaxLength(50)]
    public string? MapVINStorage { get; set; }

    /// <summary>Hình thức ghép VIN MANUAL / AUTO (Biz dt_Car_Car.MapVINType).</summary>
    [MaxLength(30)]
    public string? MapVINType { get; set; }

    /// <summary>Mã vùng gốc khi Map VIN (Biz dt_Car_Car.MapByAreaRootCode).</summary>
    [MaxLength(50)]
    public string? MapByAreaRootCode { get; set; }

    /// <summary>Cờ cho phép ghép/đổi VIN '1'/'0' (TblCar_Car.FlagAllowChangeVIN :17417).</summary>
    [MaxLength(5)]
    public string FlagAllowChangeVIN { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Cờ CarID đã/được Map VIN '1'/'0' (Car_Car.cs:148 — FlagMapVIN).</summary>
    [MaxLength(5)]
    public string FlagMapVIN { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Số đợt ghép VIN tự động (Biz dt_Car_Car.ATMVNo).</summary>
    [MaxLength(60)]
    public string? ATMVNo { get; set; }

    /// <summary>Loại đợt ghép VIN tự động (Biz dt_Car_Car.ATMVType).</summary>
    [MaxLength(30)]
    public string? ATMVType { get; set; }

    // ── Nhóm 4: Giá, Thanh toán, Nghĩa vụ & Trạng thái CPTC/TTC (12 cột) ──

    /// <summary>Giá bán khởi tạo ban đầu (Car_Car.cs:72 — UnitPriceInit).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceInit { get; set; }

    /// <summary>Giá bán thực tế cuối cùng (TblCar_Car.UnitPriceActual :17430).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>Giá hóa đơn TInvoice (Biz cc.TInvoicePrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? TInvoicePrice { get; set; }

    /// <summary>Trạng thái thanh toán: P=Pending, A=Approved, F=Finished (Biz cc.PaymentStatus).</summary>
    [MaxLength(10)]
    public string PaymentStatus { get; set; } = CarCarConst.Stage.Pending;

    /// <summary>% hoàn thành nghĩa vụ thanh toán/giao xe 0..100 (Car_Car.cs:59 — DutyCompletePercent).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DutyCompletePercent { get; set; }

    /// <summary>Ngày hoàn thành nghĩa vụ 100% (Biz cc.TotalCompletedDate).</summary>
    public DateTime? TotalCompletedDate { get; set; }

    /// <summary>Trạng thái tính chi phí tài chính CPTC '1'/'0' (Car.1.cs:1170 — CPTCStatus).</summary>
    [MaxLength(5)]
    public string CPTCStatus { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Trạng thái tính thanh toán chậm TTC '1'/'0' (Car.1.cs:1134 — TTCStatus).</summary>
    [MaxLength(5)]
    public string TTCStatus { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Cờ hoàn tất phạt chậm thanh toán '1'/'0' (TblCar_Car.FlagPmtDelayDone :17437).</summary>
    [MaxLength(5)]
    public string FlagPmtDelayDone { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Kỳ hạn thực tế (ngày) (Biz cc.TermActual).</summary>
    public int? TermActual { get; set; }

    /// <summary>Ngày bắt đầu hiệu lực (Biz cc.DateStart).</summary>
    public DateTime? DateStart { get; set; }

    /// <summary>Ngày kết thúc hiệu lực (Biz cc.DateEnd).</summary>
    public DateTime? DateEnd { get; set; }

    // ── Nhóm 5: Giao xe, Hủy xe & Cờ nghiệp vụ (12 cột) ──

    /// <summary>Trạng thái giao xe: N=Chưa xuất, P=Đang xử lý, A=Đã duyệt LXX, F=Đã giao (TblCar_Car.DeliveryStatus :17445).</summary>
    [MaxLength(10)]
    public string DeliveryStatus { get; set; } = CarCarConst.Stage.Null;

    /// <summary>Cờ xe được LXX tự động '1'/'0' (Car_Car.cs:151 — FlagCarDeliveryOrder).</summary>
    [MaxLength(5)]
    public string FlagCarDeliveryOrder { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Cờ trạng thái kích hoạt '1'=Hoạt động, '0'=Đã hủy (TblCar_Car.FlagActive :17418).</summary>
    [MaxLength(5)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Cờ CarID sắp hủy '1'/'0' (TblCar_Car.FlagEarlyCancel :17419).</summary>
    [MaxLength(5)]
    public string FlagEarlyCancel { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Cờ điều chỉnh hóa đơn '1'/'0' (Biz cc.FlagInvoiceAdj).</summary>
    [MaxLength(5)]
    public string FlagInvoiceAdj { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Pháp nhân CarID: '1'=HTC, '2'=HTV/HTCLD (TblCar_Car.FlagisHTC :17440).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Cờ xe lái thử '1'/'0' (TblCar_Car.FlagTestCar :17441).</summary>
    [MaxLength(5)]
    public string FlagTestCar { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Loại hủy xe: NONE / CN / ED / EH (TblCar_Car.CarCancelType :17414).</summary>
    [MaxLength(10)]
    public string CarCancelType { get; set; } = CarCarConst.CancelType.NONE;

    /// <summary>Ngày hủy xe (TblCar_Car.CarCancelDate :17415).</summary>
    public DateTime? CarCancelDate { get; set; }

    /// <summary>Người hủy xe (Car.1.cs:3459 — CarCancelBy).</summary>
    [MaxLength(100)]
    public string? CarCancelBy { get; set; }

    /// <summary>Ghi chú hủy xe (TblCar_Car.CarCancelRemark :17429).</summary>
    [MaxLength(500)]
    public string? CarCancelRemark { get; set; }

    /// <summary>Ghi chú chung.</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    // ── Nhóm 6: Dấu vết cập nhật (2 cột) ──

    /// <summary>Thời điểm cập nhật gần nhất (Biz cc.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (Biz cc.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
