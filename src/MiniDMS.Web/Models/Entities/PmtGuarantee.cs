using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho cụm Pmt_Guarantee — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:17937 (GrtTypeFee), :17942 (GuaranteeType), Const.Main.BE.cs:106-129 (HTCConst).
/// </summary>
public static class PmtGuaranteeConst
{
    public const int MinLengthCode = 5;
    public const int WarningPeriod = 3; // ngày cảnh báo trước hết hạn (Const.Main.BE.cs:108)
    public const decimal MaxFeePercent = 3.0m; // phí % phải > 0 và <= 3 (Payment.cs:3645)
    public const long MaxTotalAttachSizeBytes = 20L * 1024 * 1024; // 20 MB

    public static class GuaranteeType
    {
        public const string BL = "BL";     // Bảo lãnh
        public const string LCTC = "LCTC"; // LC trả chậm
        public const string LCUP = "LCUP"; // LC Upas
        public const string EPLC = "EPLC"; // EPLC

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [BL] = "Bảo lãnh (BL)",
            [LCTC] = "LC trả chậm (LCTC)",
            [LCUP] = "LC Upas (LCUP)",
            [EPLC] = "EPLC (EPLC)"
        };

        public static bool IsValid(string? code)
            => code != null && Labels.ContainsKey(code);

        public static bool IsDeferredLc(string? code)
            => string.Equals(code, LCUP, StringComparison.OrdinalIgnoreCase)
            || string.Equals(code, LCTC, StringComparison.OrdinalIgnoreCase)
            || string.Equals(code, EPLC, StringComparison.OrdinalIgnoreCase);
    }

    public static class TypeFee
    {
        public const string Percent = "PERCENT"; // %/Năm (ngày hiệu lực)
        public const string Amount = "AMOUNT";   // Giá trị cố định

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Percent] = "%/Năm (PERCENT)",
            [Amount] = "Số tiền cố định (AMOUNT)"
        };
    }

    public static class StatusLabels
    {
        public static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
        {
            [CarCarConst.Stage.Pending] = "Chờ duyệt (P)",
            [CarCarConst.Stage.Approved] = "Đã duyệt (A)",
            [CarCarConst.Stage.Finished] = "Tất toán (F)",
            [CarCarConst.Stage.Rejected] = "Từ chối (R)",
            [CarCarConst.Stage.Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Map.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể Pmt_Guarantee — Quản lý thư bảo lãnh ngân hàng / LC cho xe phân phối.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16025-16055 (TblPmt_Guarantee)
/// - Pmt_Guarantee.cs:9-38 (27 thuộc tính nguồn) + Spec AvailableGuarantee/AllocatedAmount/AttachFile/FlagDataWH
/// - PmtGuaranteeController.cs (44 actions) & Payment.cs (Pmt_Guarantee_*)
/// Tổng: 34 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class PmtGuarantee : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Nhóm 1: Định danh thư bảo lãnh, Đại lý & Ngân hàng (9 cột) ──

    /// <summary>Số bảo lãnh hệ thống — khóa nghiệp vụ duy nhất trong Org (TblPmt_Guarantee.GuaranteeNo :16027).</summary>
    [Required, MaxLength(50)]
    public string GuaranteeNo { get; set; } = "";

    /// <summary>Số thư bảo lãnh do ngân hàng phát hành (TblPmt_Guarantee.BankGuaranteeNo :16030).</summary>
    [Required, MaxLength(80)]
    public string BankGuaranteeNo { get; set; } = "";

    /// <summary>Mã đại lý được cấp bảo lãnh (TblPmt_Guarantee.DealerCode :16028).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã ngân hàng phát hành bảo lãnh (TblPmt_Guarantee.BankCode :16029).</summary>
    [Required, MaxLength(50)]
    public string BankCode { get; set; } = "";

    /// <summary>Tên ngân hàng phát hành bảo lãnh (Pmt_Guarantee.cs:36 — BankName).</summary>
    [MaxLength(200)]
    public string? BankName { get; set; }

    /// <summary>Loại bảo lãnh / LC: BL, LCTC, LCUP, EPLC (TblPmt_Guarantee.GuaranteeType :16050).</summary>
    [Required, MaxLength(20)]
    public string GuaranteeType { get; set; } = PmtGuaranteeConst.GuaranteeType.BL;

    /// <summary>Mã ngân hàng giám sát (TblPmt_Guarantee.BankCodeMonitor :16048).</summary>
    [MaxLength(50)]
    public string? BankCodeMonitor { get; set; }

    /// <summary>Tên ngân hàng giám sát hiển thị (Pmt_Guarantee.cs:28 — PMGBankCodeMonitor).</summary>
    [MaxLength(200)]
    public string? PMGBankCodeMonitor { get; set; }

    /// <summary>Pháp nhân: '1'=HTC, '2'=HTV (Pmt_Guarantee.cs:34 — FlagisHTC).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    // ── Nhóm 2: Hiệu lực, Kỳ hạn & Trả chậm (9 cột) ──

    /// <summary>Ngày mở / bắt đầu bảo lãnh (TblPmt_Guarantee.DateOpen :16031).</summary>
    public DateTime DateOpen { get; set; } = DateTime.Today;

    /// <summary>Ngày hết hạn bảo lãnh (TblPmt_Guarantee.DateExpired :16033).</summary>
    public DateTime DateExpired { get; set; } = DateTime.Today.AddDays(30);

    /// <summary>Ngày tất toán thực tế của bảo lãnh (TblPmt_Guarantee.DateEnd :16032).</summary>
    public DateTime? DateEnd { get; set; }

    /// <summary>Ngày chốt chiết khấu bảo lãnh (TblPmt_Guarantee.DateEnd_Discount :16049).</summary>
    public DateTime? DateEnd_Discount { get; set; }

    /// <summary>Ngày nhận bản gốc thư bảo lãnh / LC (TblPmt_Guarantee.DateRecieveGrtRoot :16052).</summary>
    public DateTime? DateRecieveGrtRoot { get; set; }

    /// <summary>Kỳ hạn chiết khấu (ngày, tối thiểu 3 ngày) (TblPmt_Guarantee.Term :16034).</summary>
    public int Term { get; set; } = 30;

    /// <summary>Kỳ hạn thực tế (ngày, tối thiểu 3 ngày) (TblPmt_Guarantee.TermActual :16035).</summary>
    public int TermActual { get; set; } = 30;

    /// <summary>Kỳ hạn cảnh báo = TermActual - WarningPeriod(3) (TblPmt_Guarantee.TermWarning :16036).</summary>
    public int TermWarning { get; set; } = 27;

    /// <summary>Số ngày trả chậm LC (Pmt_Guarantee.cs:35 — NumberOfDaysDeferredPayment).</summary>
    public int NumberOfDaysDeferredPayment { get; set; }

    // ── Nhóm 3: Giá trị bảo lãnh, Khả dụng, Phí & Chiết khấu (7 cột) ──

    /// <summary>Tổng giá trị bảo lãnh = Sum(Details.GuaranteeValue) (TblPmt_Guarantee.TotalAmount :16037).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    /// <summary>Giá trị bảo lãnh đã phân bổ / đã thanh toán xác nhận F (SPEC_MiniDMS_Wave2.md — AllocatedAmount).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal AllocatedAmount { get; set; }

    /// <summary>Giá trị bảo lãnh khả dụng = TotalAmount - AllocatedAmount (SPEC_MiniDMS_Wave2.md — AvailableGuarantee).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal AvailableGuarantee { get; set; }

    /// <summary>Ngày trả chiết khấu thực tế cho đại lý (TblPmt_Guarantee.DiscountPmtDate :16038).</summary>
    public DateTime? DiscountPmtDate { get; set; }

    /// <summary>Giá trị chiết khấu bảo lãnh thực trả đại lý (TblPmt_Guarantee.DiscountPmtValue :16039).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? DiscountPmtValue { get; set; }

    /// <summary>Phí phát hành BL/LC: >0 và <=3 nếu PERCENT, >=0 nếu AMOUNT (TblPmt_Guarantee.Fee :16054).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal? Fee { get; set; }

    /// <summary>Loại phí phát hành: PERCENT / AMOUNT (TblPmt_Guarantee.TypeFee :16053).</summary>
    [MaxLength(20)]
    public string? TypeFee { get; set; }

    // ── Nhóm 4: Trạng thái, Đính kèm, Ghi chú & Dấu vết (11 cột) ──

    /// <summary>Trạng thái bảo lãnh: P=Chờ duyệt, A=Đã duyệt, F=Tất toán, R=Từ chối, C=Đã hủy (TblPmt_Guarantee.GuaranteeStatus :16040).</summary>
    [Required, MaxLength(10)]
    public string GuaranteeStatus { get; set; } = CarCarConst.Stage.Pending;

    /// <summary>Đường dẫn / tên file đính kèm chính (SPEC_MiniDMS_Wave2.md — AttachFile).</summary>
    [MaxLength(500)]
    public string? AttachFile { get; set; }

    /// <summary>Ghi chú thư bảo lãnh (TblPmt_Guarantee.Remark :16045).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Lý do từ chối bảo lãnh (TblPmt_Guarantee.RemarkReject :16051).</summary>
    [MaxLength(500)]
    public string? RemarkReject { get; set; }

    /// <summary>Cờ dữ liệu kho Data Warehouse 'N'/'Y' (SPEC_MiniDMS_Wave2.md — FlagDataWH).</summary>
    [MaxLength(5)]
    public string FlagDataWH { get; set; } = "N";

    /// <summary>Ngày tạo bảo lãnh (TblPmt_Guarantee.CreatedDate :16041).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo bảo lãnh (TblPmt_Guarantee.CreatedBy :16042).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày xác nhận/duyệt bảo lãnh (TblPmt_Guarantee.ApprovedDate :16043).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người xác nhận/duyệt bảo lãnh (TblPmt_Guarantee.ApprovedBy :16044).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblPmt_Guarantee.LogLUDateTime :16046).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblPmt_Guarantee.LogLUBy :16047).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtGuaranteeDetail> Details { get; set; } = [];
    public List<PmtGuaranteeAttachFile> AttachFiles { get; set; } = [];
}

/// <summary>
/// Chi tiết bảo lãnh theo từng xe — port 1:1 từ TblPmt_GuaranteeDetail (Const.Main.cs:16056-16075) & Pmt_GuaranteeDetail (Pmt_Guarantee.cs:39-80).
/// Liên kết trực tiếp với Car_Car (CarId) và Car_VIN (VIN).
/// </summary>
public class PmtGuaranteeDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtGuaranteeId { get; set; }
    [JsonIgnore]
    public PmtGuarantee? Guarantee { get; set; }

    /// <summary>Số bảo lãnh (TblPmt_GuaranteeDetail.GuaranteeNo :16058).</summary>
    [Required, MaxLength(50)]
    public string GuaranteeNo { get; set; } = "";

    /// <summary>Mã xe Car_Car.CarId (TblPmt_GuaranteeDetail.CarId :16059).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN từ Car_Car/Car_VIN (Pmt_GuaranteeDetail.VIN :47).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mã model xe (Pmt_GuaranteeDetail.ModelCode :42).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã đặc tả xe (Pmt_GuaranteeDetail.SpecCode :49).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả xe (Pmt_GuaranteeDetail.SpecDescription :50).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu kế hoạch (Pmt_GuaranteeDetail.ColorCode :43).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Mã màu thực tế từ Car_VIN (Pmt_GuaranteeDetail.VINColorCode :44).</summary>
    [MaxLength(40)]
    public string? VINColorCode { get; set; }

    /// <summary>Số đơn hàng bán (Pmt_GuaranteeDetail.SOCode :48).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Số phụ lục hợp đồng đại lý (Pmt_GuaranteeDetail.DlrCtrNo :70).</summary>
    [MaxLength(80)]
    public string? DlrCtrNo { get; set; }

    /// <summary>Cờ hợp đồng điện tử DMS 4.0 '1'/'0' (Pmt_GuaranteeDetail.FlagDealerContractDMS40 :71).</summary>
    [MaxLength(5)]
    public string FlagDealerContractDMS40 { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Giá bán thực tế của xe (Pmt_GuaranteeDetail.UnitPriceActual :51).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>Giá trị bảo lãnh hiện hành cho xe (TblPmt_GuaranteeDetail.GuaranteeValue :16060).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal GuaranteeValue { get; set; }

    /// <summary>Giá trị bảo lãnh gốc ban đầu (TblPmt_GuaranteeDetail.GuaranteeValueOrg :16061).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal GuaranteeValueOrg { get; set; }

    /// <summary>Tỷ lệ % bảo lãnh = GuaranteeValue / UnitPriceActual * 100 (Pmt_GuaranteeDetail.GuaranteePercent :57).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal GuaranteePercent { get; set; }

    /// <summary>Tổng tiền đã thanh toán (F) liên quan tới bảo lãnh của xe (Pmt_GuaranteeDetail.PMPDAmount_SumForGuarantee :63).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMPDAmount_SumForGuarantee { get; set; }

    /// <summary>Số tiền bảo lãnh chưa thanh toán còn lại (Pmt_GuaranteeDetail.PMPDGuaranteeRemain :60).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMPDGuaranteeRemain { get; set; }

    /// <summary>Tổng giá trị chiết khấu của dòng xe (Pmt_GuaranteeDetail.PMPDDiscount_Sum :62).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMPDDiscount_Sum { get; set; }

    /// <summary>Ngày bắt đầu hiệu lực bảo lãnh xe (TblPmt_GuaranteeDetail.DateStart :16062).</summary>
    public DateTime? DateStart { get; set; }

    /// <summary>Ngày tất toán / kết thúc bảo lãnh xe (TblPmt_GuaranteeDetail.DateEnd :16063).</summary>
    public DateTime? DateEnd { get; set; }

    /// <summary>Ngày cảnh báo = DateExpired - 3 ngày (TblPmt_GuaranteeDetail.DateWarning :16064).</summary>
    public DateTime? DateWarning { get; set; }

    /// <summary>Ngày hết hạn bảo lãnh của xe (TblPmt_GuaranteeDetail.DateExpired :16065).</summary>
    public DateTime DateExpired { get; set; } = DateTime.Today.AddDays(30);

    /// <summary>Thời điểm cập nhật ngày bắt đầu hiệu lực (TblPmt_GuaranteeDetail.DateStartUpdateDTime :16072).</summary>
    public DateTime? DateStartUpdateDTime { get; set; }

    /// <summary>Cờ cảnh báo sắp hết hạn bảo lãnh '1'/'0' (Pmt_GuaranteeDetail.PMGDFlagWarning :61).</summary>
    [MaxLength(5)]
    public string PMGDFlagWarning { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Cờ chiết khấu chi tiết '1'=Có CK, '0'=KCK/CKTT (TblPmt_GuaranteeDetail.FlagDtlDiscount :16066).</summary>
    [MaxLength(5)]
    public string FlagDtlDiscount { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Cờ gia hạn bảo lãnh '1'/'0' (Pmt_GuaranteeDetail.FlagGrtExt :77).</summary>
    [MaxLength(5)]
    public string FlagGrtExt { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Pháp nhân: '1'=HTC, '2'=HTV (Pmt_GuaranteeDetail.FlagisHTC :75).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Trạng thái chi tiết BL: P/A/F/R/C (TblPmt_GuaranteeDetail.GuaranteeDetailStatus :16067).</summary>
    [Required, MaxLength(10)]
    public string GuaranteeDetailStatus { get; set; } = CarCarConst.Stage.Pending;

    /// <summary>Số ngày trả chậm LC của xe (TblPmt_GuaranteeDetail.NumberOfDaysDeferredPayment :16070).</summary>
    public int NumberOfDaysDeferredPayment { get; set; }

    /// <summary>Số hóa đơn HTC xuất đại lý (Pmt_GuaranteeDetail.HTCInvoiceNo :67).</summary>
    [MaxLength(60)]
    public string? HTCInvoiceNo { get; set; }

    /// <summary>Số hóa đơn TCG (Pmt_GuaranteeDetail.TCGInvoiceNo :68).</summary>
    [MaxLength(60)]
    public string? TCGInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn HTC xuất đại lý (Pmt_GuaranteeDetail.VHHTCInvoiceDate :69).</summary>
    public DateTime? VHHTCInvoiceDate { get; set; }

    /// <summary>Số biên bản bàn giao xe (Pmt_GuaranteeDetail.TransportMinutesNo :65).</summary>
    [MaxLength(60)]
    public string? TransportMinutesNo { get; set; }

    /// <summary>Ngày biên bản bàn giao xe (Pmt_GuaranteeDetail.TransportMinutesDate :64).</summary>
    public DateTime? TransportMinutesDate { get; set; }

    /// <summary>Thời điểm hủy chi tiết bảo lãnh (TblPmt_GuaranteeDetail.CancelDTime :16073).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy chi tiết bảo lãnh (TblPmt_GuaranteeDetail.CancelBy :16074).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Lý do hủy chi tiết bảo lãnh (TblPmt_GuaranteeDetail.RemarkCancel :16071).</summary>
    [MaxLength(500)]
    public string? RemarkCancel { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblPmt_GuaranteeDetail.LogLUDateTime :16068).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblPmt_GuaranteeDetail.LogLUBy :16069).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// File đính kèm thư bảo lãnh — port 1:1 từ Pmt_GuaranteeAttachFile (Pmt_Guarantee.cs:81-93).
/// </summary>
public class PmtGuaranteeAttachFile : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtGuaranteeId { get; set; }
    [JsonIgnore]
    public PmtGuarantee? Guarantee { get; set; }

    [Required, MaxLength(50)]
    public string GuaranteeNo { get; set; } = "";

    public int FileIndex { get; set; }

    [MaxLength(300)]
    public string? GrtFilePath { get; set; }

    [Required, MaxLength(200)]
    public string GrtFileName { get; set; } = "";

    [MaxLength(500)]
    public string? FileUrl { get; set; }

    [MaxLength(300)]
    public string? GrtFileRemark { get; set; }

    public long FileSizeInBytes { get; set; }

    [MaxLength(50)]
    public string? FileType { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
