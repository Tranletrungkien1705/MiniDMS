using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho cụm Pmt_Payment — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.BE.cs:557 (PaymentType), Const.Main.cs:60 (Stage), Payment.cs:30145 (Funds), :30282 (TransferType).
/// </summary>
public static class PmtPaymentConst
{
    public static class PaymentType
    {
        public const string Payment = "PMT";   // Thanh toán thông thường
        public const string Clearing = "PMC";  // Thanh toán bù trừ
        public const string Adjust = "PMA";    // Điều chỉnh giảm thanh toán

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Payment] = "Thanh toán (PMT)",
            [Clearing] = "Bù trừ (PMC)",
            [Adjust] = "Điều chỉnh (PMA)"
        };

        public static bool IsNormal(string? code)
            => string.Equals(code, Payment, StringComparison.OrdinalIgnoreCase)
            || string.Equals(code, Clearing, StringComparison.OrdinalIgnoreCase);

        public static bool IsValid(string? code)
            => IsNormal(code) || string.Equals(code, Adjust, StringComparison.OrdinalIgnoreCase);
    }

    public static class Funds
    {
        public const string Loan = "0";      // Vốn vay ngân hàng
        public const string Self = "1";      // Vốn tự có đại lý
        public const string Deferred = "2";  // Trả chậm
        public const string EPLC = "3";      // EPLC

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Loan] = "0 — Vốn vay",
            [Self] = "1 — Vốn tự có",
            [Deferred] = "2 — Trả chậm",
            [EPLC] = "3 — EPLC"
        };

        public static bool IsValid(string? code)
            => code is Loan or Self or Deferred or EPLC;

        /// <summary>Nguồn tiền cần bắt buộc nhập Ngân hàng cho vay, Lãi suất, Kỳ hạn (Payment.cs:30155).</summary>
        public static bool RequiresLoanInfo(string? code)
            => code is Loan or Deferred;
    }

    public static class TransferType
    {
        public const string InHouse = "INHOUSE";
        public const string Ipbs = "IPBS";
    }

    public static class StatusLabels
    {
        public static readonly Dictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase)
        {
            [CarCarConst.Stage.Pending] = "Chờ duyệt (P)",
            [CarCarConst.Stage.Approved] = "Đã duyệt tiền về (A)",
            [CarCarConst.Stage.Finished] = "Đã xác nhận KT (F)",
            [CarCarConst.Stage.Rejected] = "Từ chối (R)",
            [CarCarConst.Stage.Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Map.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể Pmt_Payment — Quản lý phiếu thanh toán xe phân phối.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:15560-15599 (TblPmt_Payment)
/// - Pmt_Payment.cs:9-47 (36 thuộc tính nguồn) + Spec DiscountValue/PaymentValue/NumberOfDaysDeferredPayment/FlagDataWH
/// - PmtPaymentController.cs (48 actions) & Payment.cs (Pmt_Payment_*)
/// Tổng: 44 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class PmtPayment : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Nhóm 1: Định danh phiếu, Đại lý & Loại thanh toán (9 cột) ──

    /// <summary>Số phiếu thanh toán — khóa nghiệp vụ duy nhất trong Org (TblPmt_Payment.PaymentNo :15562).</summary>
    [Required, MaxLength(50)]
    public string PaymentNo { get; set; } = "";

    /// <summary>Mã đại lý yêu cầu thanh toán (TblPmt_Payment.DealerCode :15563).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đơn vị/đại lý (Pmt_Payment.cs:12 — CompanyName).</summary>
    [MaxLength(200)]
    public string? CompanyName { get; set; }

    /// <summary>Địa chỉ đại lý (Pmt_Payment.cs:13 — CompanyAddress).</summary>
    [MaxLength(300)]
    public string? CompanyAddress { get; set; }

    /// <summary>Loại thanh toán: PMT=Thanh toán, PMC=Bù trừ, PMA=Điều chỉnh (TblPmt_Payment.PaymentType :15564).</summary>
    [Required, MaxLength(20)]
    public string PaymentType { get; set; } = PmtPaymentConst.PaymentType.Payment;

    /// <summary>Tên loại thanh toán hiển thị (Pmt_Payment.cs:15 — PaymentTypeName).</summary>
    [MaxLength(100)]
    public string? PaymentTypeName { get; set; }

    /// <summary>Loại bảo lãnh liên kết: BL/LCTC/LCUP/EPLC/TTC (Pmt_Payment.cs:17 — GuaranteeType).</summary>
    [MaxLength(20)]
    public string? GuaranteeType { get; set; }

    /// <summary>Phân loại thanh toán TTC hay TTBL (Pmt_Payment.cs:46 — PaymentType_TTCORTTBL).</summary>
    [MaxLength(20)]
    public string? PaymentType_TTCORTTBL { get; set; }

    /// <summary>Số Ủy nhiệm chi / Giấy nộp tiền UNC (TblPmt_Payment.BankPaymentNo :15567).</summary>
    [MaxLength(80)]
    public string? BankPaymentNo { get; set; }

    // ── Nhóm 2: Giá trị thanh toán, Chiết khấu & Lãi suất (6 cột) ──

    /// <summary>Tổng giá trị thanh toán trước chiết khấu (TblPmt_Payment.TotalAmount :15569).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    /// <summary>Giá trị chiết khấu thanh toán (SPEC_MiniDMS_Wave2.md — DiscountValue).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountValue { get; set; }

    /// <summary>Giá trị thực tế phải thanh toán = TotalAmount - DiscountValue (SPEC_MiniDMS_Wave2.md — PaymentValue).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PaymentValue { get; set; }

    /// <summary>Lãi suất vay / trả chậm %/năm (TblPmt_Payment.InterestRate :15596).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal? InterestRate { get; set; }

    /// <summary>Kỳ hạn vay / trả chậm tính theo tháng (TblPmt_Payment.LoanPeriod :15595).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? LoanPeriod { get; set; }

    /// <summary>Số ngày được ân hạn / chậm thanh toán (SPEC_MiniDMS_Wave2.md — NumberOfDaysDeferredPayment).</summary>
    public int? NumberOfDaysDeferredPayment { get; set; }

    // ── Nhóm 3: Tài khoản Ngân hàng gửi/nhận & Nguồn tiền (10 cột) ──

    /// <summary>Mã ngân hàng tài khoản gửi (TblPmt_Payment.BankCodeSend :15565).</summary>
    [MaxLength(50)]
    public string? BankCodeSend { get; set; }

    /// <summary>Tên ngân hàng tài khoản gửi (TblPmt_Payment.BankNameSend :15597).</summary>
    [MaxLength(200)]
    public string? BankNameSend { get; set; }

    /// <summary>Số tài khoản ngân hàng gửi (TblPmt_Payment.BankAccountSend :15581).</summary>
    [MaxLength(80)]
    public string? BankAccountSend { get; set; }

    /// <summary>Tỉnh/TP ngân hàng gửi (Pmt_Payment.cs:23 — mp_send_ProvinceName).</summary>
    [MaxLength(100)]
    public string? ProvinceNameSend { get; set; }

    /// <summary>Mã ngân hàng tài khoản nhận (TblPmt_Payment.BankCodeReceive :15566).</summary>
    [MaxLength(50)]
    public string? BankCodeReceive { get; set; }

    /// <summary>Tên ngân hàng tài khoản nhận (TblPmt_Payment.BankNameReceive :15598).</summary>
    [MaxLength(200)]
    public string? BankNameReceive { get; set; }

    /// <summary>Số tài khoản ngân hàng nhận (TblPmt_Payment.BankAccountReceive :15582).</summary>
    [MaxLength(80)]
    public string? BankAccountReceive { get; set; }

    /// <summary>Tỉnh/TP ngân hàng nhận (Pmt_Payment.cs:32 — mp_recei_ProvinceName).</summary>
    [MaxLength(100)]
    public string? ProvinceNameReceive { get; set; }

    /// <summary>Nguồn tiền: 0=Vốn vay, 1=Vốn tự có, 2=Trả chậm, 3=EPLC (TblPmt_Payment.Funds :15583).</summary>
    [MaxLength(10)]
    public string Funds { get; set; } = PmtPaymentConst.Funds.Self;

    /// <summary>Ngân hàng cho vay — bắt buộc khi Funds=0/2 (TblPmt_Payment.BankLending :15584).</summary>
    [MaxLength(100)]
    public string? BankLending { get; set; }

    // ── Nhóm 4: Trạng thái, Chứng từ Kế toán & EBank/TCF (13 cột) ──

    /// <summary>Trạng thái phiếu: P=Chờ duyệt, A=Đã duyệt tiền về, F=Đã xác nhận KT, R=Từ chối, C=Đã hủy (TblPmt_Payment.PaymentStatus :15570).</summary>
    [Required, MaxLength(10)]
    public string PaymentStatus { get; set; } = CarCarConst.Stage.Pending;

    /// <summary>Số chứng từ kế toán / Sổ cái (TblPmt_Payment.AccountingRecordNo :15568).</summary>
    [MaxLength(80)]
    public string? AccountingRecordNo { get; set; }

    /// <summary>Số chứng từ kế toán mới khi cập nhật hàng loạt (Pmt_Payment.cs:43 — NewAccountingRecordNo).</summary>
    [MaxLength(80)]
    public string? NewAccountingRecordNo { get; set; }

    /// <summary>Cờ thanh toán Ebank MBBank '0'/'1' (TblPmt_Payment.PmtBakingStatus :15587).</summary>
    [MaxLength(10)]
    public string PmtBakingStatus { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Loại chuyển tiền: INHOUSE / IPBS (TblPmt_Payment.TransferType :15588).</summary>
    [MaxLength(20)]
    public string? TransferType { get; set; }

    /// <summary>Mã chi tiết lô thanh toán Ebank (TblPmt_Payment.BulkDetailId :15585).</summary>
    [MaxLength(80)]
    public string? BulkDetailId { get; set; }

    /// <summary>Thông tin lô thanh toán Ebank (TblPmt_Payment.BulkInfo :15586).</summary>
    [MaxLength(300)]
    public string? BulkInfo { get; set; }

    /// <summary>Nội dung chuyển tiền đồng bộ TCF (TblPmt_Payment.TCF_RemarkTranfer :15590).</summary>
    [MaxLength(500)]
    public string? TCF_RemarkTranfer { get; set; }

    /// <summary>ID tự động bên TCF (TblPmt_Payment.TCF_AutoId :15591).</summary>
    [MaxLength(80)]
    public string? TCF_AutoId { get; set; }

    /// <summary>Số phiếu nhập BS bên TCF (TblPmt_Payment.TCF_BSInputNo :15592).</summary>
    [MaxLength(80)]
    public string? TCF_BSInputNo { get; set; }

    /// <summary>Mã giao dịch ngân hàng/TCF (TblPmt_Payment.TCF_MaGiaoDich :15593).</summary>
    [MaxLength(100)]
    public string? TCF_MaGiaoDich { get; set; }

    /// <summary>Cờ đồng bộ DMS-TCF '0'/'1' (TblPmt_Payment.FlagDMS_TCF :15594).</summary>
    [MaxLength(10)]
    public string? FlagDMS_TCF { get; set; }

    /// <summary>Trạng thái khớp giao dịch TCF (Pmt_Payment.cs:39 — StatusMapTCF).</summary>
    [MaxLength(50)]
    public string? StatusMapTCF { get; set; }

    // ── Nhóm 5: Ghi chú, Cờ WH & Dấu vết vòng đời (10 cột) ──

    /// <summary>Nội dung thanh toán gợi ý / Diễn giải (TblPmt_Payment.Remark :15578).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Lý do hủy / từ chối phiếu (TblPmt_Payment.RemarkReason :15589).</summary>
    [MaxLength(500)]
    public string? RemarkReason { get; set; }

    /// <summary>Cờ dữ liệu kho Data Warehouse 'N'/'Y' (SPEC_MiniDMS_Wave2.md — FlagDataWH).</summary>
    [MaxLength(5)]
    public string FlagDataWH { get; set; } = "N";

    /// <summary>Ngày tạo phiếu thanh toán (TblPmt_Payment.CreatedDate :15571).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo phiếu thanh toán (TblPmt_Payment.CreatedBy :15572).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt tiền về (TblPmt_Payment.ApprovedDate :15573).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt tiền về (TblPmt_Payment.ApprovedBy :15574).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày tiền về thực tế (TblPmt_Payment.PaymentEndDate :15575).</summary>
    public DateTime? PaymentEndDate { get; set; }

    /// <summary>Ngày xác nhận chứng từ kế toán (TblPmt_Payment.ConfirmDate :15576).</summary>
    public DateTime? ConfirmDate { get; set; }

    /// <summary>Người xác nhận chứng từ kế toán (TblPmt_Payment.ConfirmBy :15577).</summary>
    [MaxLength(100)]
    public string? ConfirmBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblPmt_Payment.LogLUDateTime :15579).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblPmt_Payment.LogLUBy :15580).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PmtPaymentDetail> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết thanh toán theo từng xe — port 1:1 từ TblPmt_PaymentDetail (Const.Main.cs:15600-15611) & Pmt_PaymentDetail (Pmt_Payment.cs:48-76).
/// Liên kết trực tiếp với Car_Car (CarId) và Pmt_Guarantee (GuaranteeNo).
/// </summary>
public class PmtPaymentDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PmtPaymentId { get; set; }
    [JsonIgnore]
    public PmtPayment? Payment { get; set; }

    /// <summary>Số phiếu thanh toán (TblPmt_PaymentDetail.PaymentNo :15602).</summary>
    [Required, MaxLength(50)]
    public string PaymentNo { get; set; } = "";

    /// <summary>Mã xe Car_Car.CarId (TblPmt_PaymentDetail.CarId :15603).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN từ Car_Car/Car_VIN (Pmt_PaymentDetail.VIN :58).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Loại bảo lãnh của dòng xe (Pmt_PaymentDetail.GuaranteeType :52).</summary>
    [MaxLength(20)]
    public string? GuaranteeType { get; set; }

    /// <summary>Số bảo lãnh liên kết Pmt_Guarantee.GuaranteeNo — NULL nếu thanh toán cọc (TblPmt_PaymentDetail.GuaranteeNo :15604).</summary>
    [MaxLength(50)]
    public string? GuaranteeNo { get; set; }

    /// <summary>Số bảo lãnh ngân hàng (Pmt_PaymentDetail.BankGuaranteeNo :65).</summary>
    [MaxLength(80)]
    public string? BankGuaranteeNo { get; set; }

    /// <summary>Mã ngân hàng bảo lãnh (Pmt_PaymentDetail.PMGBankCode :67).</summary>
    [MaxLength(50)]
    public string? PMGBankCode { get; set; }

    /// <summary>Số phụ lục hợp đồng đại lý (TblPmt_PaymentDetail.DlrCtrNo :15608).</summary>
    [MaxLength(80)]
    public string? DlrCtrNo { get; set; }

    /// <summary>Số đơn hàng bán (Pmt_PaymentDetail.SOCode :64).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Mã dòng xe (Pmt_PaymentDetail.ModelCode :57).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã đặc tả xe (Pmt_PaymentDetail.SpecCode :59).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả xe (Pmt_PaymentDetail.SpecDescription :60).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu kế hoạch (Pmt_PaymentDetail.ColorCode :61).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Mã màu thực tế từ Car_VIN (Pmt_PaymentDetail.VINColorCode :62).</summary>
    [MaxLength(40)]
    public string? VINColorCode { get; set; }

    /// <summary>Số tiền thanh toán cho xe này (TblPmt_PaymentDetail.Amount :15605).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    /// <summary>Giá bán thực tế của xe tại thời điểm lập phiếu (Pmt_PaymentDetail.UnitPriceActual :71).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>% thanh toán lần này = Amount / UnitPriceActual * 100 (Pmt_PaymentDetail.PMT_Percent_Current :70).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMT_Percent_Current { get; set; }

    /// <summary>Tổng % thanh toán tích lũy của xe (Pmt_PaymentDetail.PMT_Percent_Accum :68).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMT_Percent_Accum { get; set; }

    /// <summary>Tổng số tiền thanh toán tích lũy của xe (Pmt_PaymentDetail.PMPDAmountTotal :69).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PMPDAmountTotal { get; set; }

    /// <summary>Lãi suất vay áp cho dòng xe (TblPmt_PaymentDetail.InterestRate :15610).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal? InterestRate { get; set; }

    /// <summary>Kỳ hạn vay áp cho dòng xe (TblPmt_PaymentDetail.LoanPeriod :15609).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? LoanPeriod { get; set; }

    /// <summary>Pháp nhân xe: '1'=HTC, '2'=HTV (Pmt_PaymentDetail.FlagisHTC :74).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Cờ xe đã có lệnh xuất xe '1'/'0' (Pmt_PaymentDetail.FlagHasDeliveryOrder :75).</summary>
    [MaxLength(5)]
    public string FlagHasDeliveryOrder { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Thời điểm cập nhật gần nhất (TblPmt_PaymentDetail.LogLUDateTime :15606).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblPmt_PaymentDetail.LogLUBy :15607).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
