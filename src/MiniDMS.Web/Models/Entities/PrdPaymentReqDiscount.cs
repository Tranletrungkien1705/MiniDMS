using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho cụm PRD_PaymentReqDiscount — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:19063 (PRDiscountStatus) &amp; SPEC_MiniDMS_Wave3.md §2.2.
/// </summary>
public static class PrdDiscountConst
{
    public static class Status
    {
        public const string Pending = "P";    // Mới tạo / Chờ duyệt
        public const string Approve1 = "A1";  // Đã duyệt cấp 1
        public const string Approve2 = "A2";  // Đã duyệt cấp 2 (Hoàn tất)
        public const string Cancel = "C";     // Từ chối / Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Mới tạo / Chờ duyệt (P)",
            [Approve1] = "Đã duyệt cấp 1 (A1)",
            [Approve2] = "Đã duyệt cấp 2 (A2)",
            [Cancel] = "Từ chối / Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể PRD_PaymentReqDiscount — Đề nghị chiết khấu thanh toán / hỗ trợ bảo hiểm.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:15146-15164 (TblPRD_PaymentReqDiscount — 16 cột)
/// - PRD_PaymentReqDiscount.cs:9-20 (MD_DealerName, AreaRootCode)
/// - PRDPaymentReqDiscountController.cs (25 actions)
/// Tổng: 20 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class PrdPaymentReqDiscount : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Nhóm 1: Định danh phiếu, Chính sách & Đại lý (7 cột) ──

    /// <summary>Số đề nghị chiết khấu / hỗ trợ bảo hiểm — khóa duy nhất trong Org (TblPRD_PaymentReqDiscount.PRDiscountNo :15148).</summary>
    [Required, MaxLength(50)]
    public string PRDiscountNo { get; set; } = "";

    /// <summary>Mã chính sách bán hàng / hỗ trợ bảo hiểm (TblPRD_PaymentReqDiscount.SPSRCode :15149).</summary>
    [Required, MaxLength(60)]
    public string SPSRCode { get; set; } = "";

    /// <summary>Mã đại lý đề nghị (TblPRD_PaymentReqDiscount.DealerCode :15150).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý hiển thị (PRD_PaymentReqDiscount.cs:15 — MD_DealerName).</summary>
    [MaxLength(200)]
    public string? MD_DealerName { get; set; }

    /// <summary>Mã vùng đại lý (TblPRD_PaymentReqDiscount.AreaCode :15151).</summary>
    [MaxLength(50)]
    public string? AreaCode { get; set; }

    /// <summary>Mã khu vực gốc để lọc HQ (PRDPaymentReqDiscountController.SearchHQ — AreaRootCode).</summary>
    [MaxLength(50)]
    public string? AreaRootCode { get; set; }

    /// <summary>Ghi chú đề nghị (TblPRD_PaymentReqDiscount.Remark :15161).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    // ── Nhóm 2: Trạng thái duyệt & Cờ kho (4 cột) ──

    /// <summary>Trạng thái đề nghị: P=Chờ duyệt, A1=Duyệt cấp 1, A2=Duyệt cấp 2, C=Từ chối/Hủy (TblPRD_PaymentReqDiscount.PRDiscountStatus :15152).</summary>
    [Required, MaxLength(10)]
    public string PRDiscountStatus { get; set; } = PrdDiscountConst.Status.Pending;

    /// <summary>Lý do hủy hoặc từ chối đề nghị (SPEC_MiniDMS_Wave3.md §2.2).</summary>
    [MaxLength(500)]
    public string? CancelReason { get; set; }

    /// <summary>Cờ truy vấn dữ liệu kho Data Warehouse 'N'/'Y' (SearchWHHQ / SearchWHDL).</summary>
    [MaxLength(5)]
    public string FlagDataWH { get; set; } = "N";

    // ── Nhóm 3: Dấu vết duyệt 2 cấp, Hủy & Nhật ký (10 cột) ──

    /// <summary>Ngày tạo đề nghị (TblPRD_PaymentReqDiscount.CreatedDate :15153).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo đề nghị (TblPRD_PaymentReqDiscount.CreatedBy :15154).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt cấp 1 (TblPRD_PaymentReqDiscount.Appr1Date :15155).</summary>
    public DateTime? Appr1Date { get; set; }

    /// <summary>Người duyệt cấp 1 (TblPRD_PaymentReqDiscount.Appr1By :15156).</summary>
    [MaxLength(100)]
    public string? Appr1By { get; set; }

    /// <summary>Ngày duyệt cấp 2 (TblPRD_PaymentReqDiscount.Appr2Date :15157).</summary>
    public DateTime? Appr2Date { get; set; }

    /// <summary>Người duyệt cấp 2 (TblPRD_PaymentReqDiscount.Appr2By :15158).</summary>
    [MaxLength(100)]
    public string? Appr2By { get; set; }

    /// <summary>Ngày hủy / từ chối (TblPRD_PaymentReqDiscount.CancelDate :15159).</summary>
    public DateTime? CancelDate { get; set; }

    /// <summary>Người hủy / từ chối (TblPRD_PaymentReqDiscount.CancelBy :15160).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblPRD_PaymentReqDiscount.LogLUDateTime :15162).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblPRD_PaymentReqDiscount.LogLUBy :15163).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<PrdPaymentReqDiscountDtl> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết đề nghị chiết khấu / hỗ trợ bảo hiểm theo từng VIN — port 1:1 từ:
/// Const.Main.cs:15165-15178 (TblPRD_PaymentReqDiscountDtl) &amp; PRD_PaymentReqDiscount.cs:21-73 (PRD_PaymentReqDiscountDtl — 50 cột).
/// </summary>
public class PrdPaymentReqDiscountDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int PrdPaymentReqDiscountId { get; set; }
    [JsonIgnore]
    public PrdPaymentReqDiscount? Request { get; set; }

    /// <summary>Số đề nghị hỗ trợ liên kết (TblPRD_PaymentReqDiscountDtl.PRDiscountNo :15169).</summary>
    [Required, MaxLength(50)]
    public string PRDiscountNo { get; set; } = "";

    /// <summary>Số khung VIN được hưởng hỗ trợ (TblPRD_PaymentReqDiscountDtl.VIN :15167).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe CarId (TblPRD_PaymentReqDiscountDtl.CarId :15168).</summary>
    [MaxLength(50)]
    public string? CarId { get; set; }

    /// <summary>Số tiền đại lý đề nghị hỗ trợ (TblPRD_PaymentReqDiscountDtl.AmountDealerRequest :15170).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountDealerRequest { get; set; }

    /// <summary>Số tiền HTC duyệt hỗ trợ (TblPRD_PaymentReqDiscountDtl.AmountHTCAppr :15171).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? AmountHTCAppr { get; set; }

    /// <summary>Tên khách hàng theo đăng ký (Taxi / đối tác) (TblPRD_PaymentReqDiscountDtl.CustomerName :15172).</summary>
    [MaxLength(200)]
    public string? CustomerName { get; set; }

    /// <summary>Ngày HTC duyệt đăng ký hỗ trợ (TblPRD_PaymentReqDiscountDtl.HTCApprDate :15173).</summary>
    public DateTime? HTCApprDate { get; set; }

    /// <summary>Số giao dịch bán lẻ liên kết (PRD_PaymentReqDiscountDtl.cs:29 — DealNo).</summary>
    [MaxLength(50)]
    public string? DealNo { get; set; }

    /// <summary>Mã đại lý bán xe (PRD_PaymentReqDiscountDtl.cs:35 — DealerCode).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Mã chính sách hỗ trợ (PRD_PaymentReqDiscountDtl.cs:62 — SPSRCode).</summary>
    [MaxLength(60)]
    public string? SPSRCode { get; set; }

    /// <summary>Mã dòng xe ModelCode (PRD_PaymentReqDiscountDtl.cs:33).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã đặc tả SpecCode (PRD_PaymentReqDiscountDtl.cs:71).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả xe (PRD_PaymentReqDiscountDtl.cs:31 — SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Đặc tả thực tế (PRD_PaymentReqDiscountDtl.cs:49 — ActualSpec).</summary>
    [MaxLength(120)]
    public string? ActualSpec { get; set; }

    /// <summary>Mã màu thực tế (PRD_PaymentReqDiscountDtl.cs:52 — ColorCode).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu tiếng Việt (PRD_PaymentReqDiscountDtl.cs:53 — ColorName).</summary>
    [MaxLength(120)]
    public string? ColorName { get; set; }

    /// <summary>Tháng / năm sản xuất (PRD_PaymentReqDiscountDtl.cs:48 — ProductionMonth).</summary>
    [MaxLength(20)]
    public string? ProductionMonth { get; set; }

    /// <summary>Số đơn hàng SO (PRD_PaymentReqDiscountDtl.cs:50 — SOCode).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Ngày xác nhận đơn hàng (PRD_PaymentReqDiscountDtl.cs:51 — ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Hợp đồng bán lẻ (PRD_PaymentReqDiscountDtl.cs:39 — DlrContractNo).</summary>
    [MaxLength(80)]
    public string? DlrContractNo { get; set; }

    /// <summary>Biển số xe (PRD_PaymentReqDiscountDtl.cs:37 — PlateNo).</summary>
    [MaxLength(30)]
    public string? PlateNo { get; set; }

    /// <summary>Tên nhân viên bán hàng (PRD_PaymentReqDiscountDtl.cs:38 — SMName).</summary>
    [MaxLength(120)]
    public string? SMName { get; set; }

    /// <summary>Số hóa đơn xuất cho KH (PRD_PaymentReqDiscountDtl.cs:40 — CusInvoiceNo).</summary>
    [MaxLength(60)]
    public string? CusInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn xuất cho KH (PRD_PaymentReqDiscountDtl.cs:41 — CusInvoiceDate).</summary>
    public DateTime? CusInvoiceDate { get; set; }

    /// <summary>Ngày xuất kho (PRD_PaymentReqDiscountDtl.cs:32 — DeliveryOutDate).</summary>
    public DateTime? DeliveryOutDate { get; set; }

    /// <summary>Ngày nhận xe (PRD_PaymentReqDiscountDtl.cs:34 — DeliveryEndDate).</summary>
    public DateTime? DeliveryEndDate { get; set; }

    /// <summary>Ngày bán lẻ (PRD_PaymentReqDiscountDtl.cs:36 — DeliveryDate).</summary>
    public DateTime? DeliveryDate { get; set; }

    /// <summary>Ngày hoàn thành nghĩa vụ giao xe (PRD_PaymentReqDiscountDtl.cs:42 — DutyCompletedDate).</summary>
    public DateTime? DutyCompletedDate { get; set; }

    /// <summary>Ngày thanh toán >= 100% giá trị xe TTC/TTBL (PRD_PaymentReqDiscountDtl.cs:43).</summary>
    public DateTime? DutyCompletedDateTTC_TTBL { get; set; }

    /// <summary>Ngày hoàn thành thanh toán cọc TTC (PRD_PaymentReqDiscountDtl.cs:44 — CocOnly_CompletedDate).</summary>
    public DateTime? CocOnly_CompletedDate { get; set; }

    /// <summary>Ngày TT tối thiểu 30% CBU hoặc 15% CKD (PRD_PaymentReqDiscountDtl.cs:45).</summary>
    public DateTime? Cmp1_PaymentEndDate_CBU30_CKD15 { get; set; }

    /// <summary>Giá bán đầu (PRD_PaymentReqDiscountDtl.cs:46 — UnitPriceInit).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? UnitPriceInit { get; set; }

    /// <summary>Giá bán thực tế cuối cùng (PRD_PaymentReqDiscountDtl.cs:47 — UnitPriceActual).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? UnitPriceActual { get; set; }

    /// <summary>Tổng giá trị thanh toán (PRD_PaymentReqDiscountDtl.cs:57 — AmountTotal).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? AmountTotal { get; set; }

    /// <summary>Tên khách hàng mua xe (PRD_PaymentReqDiscountDtl.cs:54 — FullName).</summary>
    [MaxLength(200)]
    public string? FullName { get; set; }

    /// <summary>Tỉnh/TP khách hàng mua xe (PRD_PaymentReqDiscountDtl.cs:55 — ProvinceName).</summary>
    [MaxLength(100)]
    public string? ProvinceName { get; set; }

    /// <summary>Kiểu bán lẻ (PRD_PaymentReqDiscountDtl.cs:72 — SalesType).</summary>
    [MaxLength(20)]
    public string? SalesType { get; set; }

    /// <summary>Tên loại bán hàng (PRD_PaymentReqDiscountDtl.cs:56 — SalesTypeName).</summary>
    [MaxLength(120)]
    public string? SalesTypeName { get; set; }

    /// <summary>Khu vực theo Đại lý (PRD_PaymentReqDiscountDtl.cs:58 — AreaNameDealer).</summary>
    [MaxLength(100)]
    public string? AreaNameDealer { get; set; }

    /// <summary>Khu vực theo Khách hàng (PRD_PaymentReqDiscountDtl.cs:59 — AreaName).</summary>
    [MaxLength(100)]
    public string? AreaName { get; set; }

    /// <summary>Đại lý nguồn (PRD_PaymentReqDiscountDtl.cs:61 — DLSDDealerCode).</summary>
    [MaxLength(50)]
    public string? DLSDDealerCode { get; set; }

    /// <summary>Ghi chú hỗ trợ chi tiết (PRD_PaymentReqDiscountDtl.cs:63 — Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Số tờ trình (PRD_PaymentReqDiscountDtl.cs:64 — LetterRepresentationNo).</summary>
    [MaxLength(80)]
    public string? LetterRepresentationNo { get; set; }

    /// <summary>Ngày kết thúc hỗ trợ vay vốn (PRD_PaymentReqDiscountDtl.cs:65 — LoanSupportDateEnd).</summary>
    public DateTime? LoanSupportDateEnd { get; set; }

    /// <summary>Ngày kết thúc bảo lãnh (PRD_PaymentReqDiscountDtl.cs:66 — DateEnd).</summary>
    public DateTime? DateEnd { get; set; }

    /// <summary>Ngày HTC giao hồ sơ thế chấp (PRD_PaymentReqDiscountDtl.cs:67 — MortageEndDate).</summary>
    public DateTime? MortageEndDate { get; set; }

    /// <summary>Số hóa đơn HTC (PRD_PaymentReqDiscountDtl.cs:68 — HTCInvoiceNo).</summary>
    [MaxLength(60)]
    public string? HTCInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn HTC (PRD_PaymentReqDiscountDtl.cs:69 — HTCInvoiceDate).</summary>
    public DateTime? HTCInvoiceDate { get; set; }

    /// <summary>Pháp nhân HTC/HTV '1'/'2' (PRD_PaymentReqDiscountDtl.cs:70 — FlagisHTC).</summary>
    [MaxLength(5)]
    public string? FlagisHTC { get; set; }

    /// <summary>Ngày tạo chi tiết (TblPRD_PaymentReqDiscountDtl.CreatedDate :15174).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo chi tiết (TblPRD_PaymentReqDiscountDtl.CreatedBy :15175).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblPRD_PaymentReqDiscountDtl.LogLUDateTime :15176).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblPRD_PaymentReqDiscountDtl.LogLUBy :15177).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
