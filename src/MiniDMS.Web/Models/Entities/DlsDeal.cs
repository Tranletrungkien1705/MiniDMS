using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho cụm DLS_Deal — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.BE.cs:735 (DeliveryStatus), DlsDealController.cs (DealType, SalesType, AttachFileType).
/// </summary>
public static class DlsDealConst
{
    public static class DeliveryStatus
    {
        public const string Pending = "P";     // Chờ duyệt / Chưa giao
        public const string Approved = "A";    // Đã duyệt / Đã giao
        public const string Cancel = "C";      // Đã hủy
        public const string Finish = "FINISH"; // Hoàn tất

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt / Chưa giao (P)",
            [Approved] = "Đã duyệt / Đã giao (A)",
            [Finish] = "Hoàn tất (FINISH)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class DealType
    {
        public const string All = "0";              // Tất cả
        public const string DealToDealer = "1";     // Bán ngang (có DealerCodeBuyer)
        public const string DealToCustomer = "2";   // Bán khách hàng cuối (DealerCodeBuyer rỗng)

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [All] = "0 — Tất cả",
            [DealToDealer] = "1 — Bán ngang đại lý",
            [DealToCustomer] = "2 — Bán khách hàng cuối"
        };
    }

    public static class SalesType
    {
        public const string RetailNormal = "P1";    // Bán lẻ thông thường
        public const string TestDrive = "D3";       // Xe lái thử
        public const string Fleet = "F6";           // Bán lô / dự án (Fleet)
        public const string SellToDealer = "F7";    // Bán ngang cho đại lý khác

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [RetailNormal] = "P1 — Bán lẻ thông thường",
            [TestDrive] = "D3 — Xe lái thử",
            [Fleet] = "F6 — Bán lô / Fleet",
            [SellToDealer] = "F7 — Bán ngang đại lý"
        };
    }

    public static class AttachFileType
    {
        public const string Bill = "BILL";
        public const string Insurance = "INSURRANCE";
    }
}

/// <summary>
/// Thực thể DLS_Deal — Quản lý giao dịch bán lẻ / bán ngang đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:14564-14589 (TblDLS_Deal — 23 cột DB)
/// - DLS_Deal.cs:9-72 (model mở rộng thông tin khách hàng Buyer/Holder/Driver, ngân hàng, hóa đơn)
/// - DlsDealController.cs (31 actions)
/// Tổng: 58 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class DlsDeal : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Nhóm 1: Định danh giao dịch, Đại lý & Hợp đồng bán lẻ (13 cột) ──

    /// <summary>Mã giao dịch bán lẻ — khóa nghiệp vụ duy nhất trong Org (TblDLS_Deal.DealNo :14566).</summary>
    [Required, MaxLength(50)]
    public string DealNo { get; set; } = "";

    /// <summary>Mã đại lý thực hiện bán (TblDLS_Deal.DealerCode :14567).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý hiển thị (DLS_Deal.cs:24 — DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Vùng đại lý (DLS_Deal.cs:23 — AreaNameDealer).</summary>
    [MaxLength(100)]
    public string? AreaNameDealer { get; set; }

    /// <summary>Đại lý mua trong giao dịch bán ngang F7 (TblDLS_Deal.DealerCodeBuyer :14568).</summary>
    [MaxLength(50)]
    public string? DealerCodeBuyer { get; set; }

    /// <summary>Số hợp đồng bán lẻ do người dùng nhập (TblDLS_Deal.DealNoUser :14569).</summary>
    [MaxLength(80)]
    public string? DealNoUser { get; set; }

    /// <summary>Số hợp đồng bán lẻ hệ thống liên kết Dlr_Contract (TblDLS_Deal.DlrContractNo :14584).</summary>
    [MaxLength(80)]
    public string? DlrContractNo { get; set; }

    /// <summary>Kiểu bán lẻ: P1=Thường, D3=Lái thử, F6=Fleet, F7=Bán ngang (TblDLS_Deal.SalesType :14570).</summary>
    [Required, MaxLength(20)]
    public string SalesType { get; set; } = DlsDealConst.SalesType.RetailNormal;

    /// <summary>Ngày giao dịch bán lẻ (TblDLS_Deal.DealDate :14571).</summary>
    public DateTime DealDate { get; set; } = DateTime.Today;

    /// <summary>Mã nhân viên bán hàng (DLS_Deal.cs:26 — SMCode).</summary>
    [MaxLength(50)]
    public string? SMCode { get; set; }

    /// <summary>Mã điểm bán hàng của đại lý (DLS_Deal.cs:68 — DealerSaleCode).</summary>
    [MaxLength(50)]
    public string? DealerSaleCode { get; set; }

    /// <summary>Tên điểm bán hàng (DLS_Deal.cs:69 — DealerSaleName).</summary>
    [MaxLength(200)]
    public string? DealerSaleName { get; set; }

    /// <summary>Số đề nghị xuất hóa đơn sinh giao dịch nếu có (DLS_Deal.cs:70 — ReqInvoiceNo).</summary>
    [MaxLength(60)]
    public string? ReqInvoiceNo { get; set; }

    /// <summary>Loại xuất hóa đơn của đề nghị (DLS_Deal.cs:71 — ReqInvoiceExportType).</summary>
    [MaxLength(30)]
    public string? ReqInvoiceExportType { get; set; }

    // ── Nhóm 2: Khách hàng Sở hữu (Buyer), Giao dịch (Holder) & Quản lý xe (Driver) (24 cột) ──

    /// <summary>Mã khách hàng chủ sở hữu xe (TblDLS_Deal.CustomerCodeBuyer :14572).</summary>
    [MaxLength(50)]
    public string? CustomerCodeBuyer { get; set; }

    /// <summary>Tên khách hàng sở hữu (DLS_Deal.cs:28 — BuyerName).</summary>
    [MaxLength(200)]
    public string? BuyerName { get; set; }

    /// <summary>Số điện thoại khách hàng sở hữu (DLS_Deal.cs:48 — Buyer_Phone).</summary>
    [MaxLength(40)]
    public string? BuyerPhone { get; set; }

    /// <summary>Địa chỉ khách hàng sở hữu (DLS_Deal.cs:49 — Buyer_Address).</summary>
    [MaxLength(300)]
    public string? BuyerAddress { get; set; }

    /// <summary>Tỉnh/TP khách hàng sở hữu (DLS_Deal.cs:50 — Buyer_Province).</summary>
    [MaxLength(100)]
    public string? BuyerProvince { get; set; }

    /// <summary>Quận/Huyện khách hàng sở hữu (DLS_Deal.cs:29 — md_Buyer_DistrictName).</summary>
    [MaxLength(100)]
    public string? BuyerDistrictName { get; set; }

    /// <summary>Vùng khách hàng sở hữu (DLS_Deal.cs:30 — AreaNameCus).</summary>
    [MaxLength(100)]
    public string? AreaNameCus { get; set; }

    /// <summary>Giới tính khách hàng sở hữu (DLS_Deal.cs:51 — Buyer_Gender).</summary>
    [MaxLength(20)]
    public string? BuyerGender { get; set; }

    /// <summary>Ngày sinh/Thành lập khách hàng sở hữu (DLS_Deal.cs:31 — BuyerDOB).</summary>
    [MaxLength(30)]
    public string? BuyerDOB { get; set; }

    /// <summary>Mã khách hàng người giao dịch (TblDLS_Deal.CustomerCodeHolder :14573).</summary>
    [MaxLength(50)]
    public string? CustomerCodeHolder { get; set; }

    /// <summary>Tên người giao dịch (DLS_Deal.cs:32 — HolderName).</summary>
    [MaxLength(200)]
    public string? HolderName { get; set; }

    /// <summary>SĐT người giao dịch (DLS_Deal.cs:33 — HolderPhone).</summary>
    [MaxLength(40)]
    public string? HolderPhone { get; set; }

    /// <summary>Địa chỉ người giao dịch (DLS_Deal.cs:34 — HolderAddress).</summary>
    [MaxLength(300)]
    public string? HolderAddress { get; set; }

    /// <summary>Tỉnh/TP người giao dịch (DLS_Deal.cs:35 — HolderProvince).</summary>
    [MaxLength(100)]
    public string? HolderProvince { get; set; }

    /// <summary>Quận/Huyện người giao dịch (DLS_Deal.cs:36 — md_Holder_DistrictName).</summary>
    [MaxLength(100)]
    public string? HolderDistrictName { get; set; }

    /// <summary>Giới tính người giao dịch (DLS_Deal.cs:37 — HolderGender).</summary>
    [MaxLength(20)]
    public string? HolderGender { get; set; }

    /// <summary>Năm sinh người giao dịch (DLS_Deal.cs:38 — HolderDOB).</summary>
    [MaxLength(30)]
    public string? HolderDOB { get; set; }

    /// <summary>Mã khách hàng quản lý/lái xe (TblDLS_Deal.CustomerCodeDriver :14574).</summary>
    [MaxLength(50)]
    public string? CustomerCodeDriver { get; set; }

    /// <summary>Tên người quản lý xe (DLS_Deal.cs:39 — DriverName).</summary>
    [MaxLength(200)]
    public string? DriverName { get; set; }

    /// <summary>SĐT người quản lý xe (DLS_Deal.cs:60 — Driver_Phone).</summary>
    [MaxLength(40)]
    public string? DriverPhone { get; set; }

    /// <summary>Địa chỉ người quản lý xe (DLS_Deal.cs:61 — Driver_Address).</summary>
    [MaxLength(300)]
    public string? DriverAddress { get; set; }

    /// <summary>Tỉnh/TP người quản lý xe (DLS_Deal.cs:62 — Driver_Province).</summary>
    [MaxLength(100)]
    public string? DriverProvince { get; set; }

    /// <summary>Quận/Huyện người quản lý xe (DLS_Deal.cs:40 — md_Driver_DistrictName).</summary>
    [MaxLength(100)]
    public string? DriverDistrictName { get; set; }

    /// <summary>Giới tính người quản lý xe (DLS_Deal.cs:41 — DriverGender).</summary>
    [MaxLength(20)]
    public string? DriverGender { get; set; }

    /// <summary>Năm sinh người quản lý xe (DLS_Deal.cs:42 — DriverDOB).</summary>
    [MaxLength(30)]
    public string? DriverDOB { get; set; }

    // ── Nhóm 3: PDI, Thanh toán trả góp, Kiểm chứng & Cờ hệ thống (11 cột) ──

    /// <summary>Cờ thực hiện PDI trước giao xe: '1'=Có PDI, '0'=Không qua PDI (TblDLS_Deal.FlagPDI :14585).</summary>
    [MaxLength(5)]
    public string FlagPDI { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Lý do không thực hiện PDI — bắt buộc khi FlagPDI='0' (TblDLS_Deal.ReasonNotPDI :14586).</summary>
    [MaxLength(300)]
    public string? ReasonNotPDI { get; set; }

    /// <summary>Mã ngân hàng trả góp — rỗng nếu trả thẳng (TblDLS_Deal.BankCode :14588).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Tên ngân hàng trả góp (DLS_Deal.cs:46 — BankName).</summary>
    [MaxLength(200)]
    public string? BankName { get; set; }

    /// <summary>Loại thanh toán: Trả thẳng / Trả góp (DLS_Deal.cs:45 — PmtType).</summary>
    [MaxLength(50)]
    public string? PmtType { get; set; }

    /// <summary>Cờ giao dịch khởi tạo dữ liệu '0'/'1' (TblDLS_Deal.FlagInitDeal :14577).</summary>
    [MaxLength(5)]
    public string FlagInitDeal { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Cờ kiểm chứng sau bán hàng '0'=Chưa kiểm chứng, '1'=Đã kiểm chứng (khóa sửa biển số) (TblDLS_Deal.CtmCareFlag :14578).</summary>
    [MaxLength(5)]
    public string CtmCareFlag { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Ngày cập nhật kiểm chứng (TblDLS_Deal.CtmCareUpdDate :14579).</summary>
    public DateTime? CtmCareUpdDate { get; set; }

    /// <summary>Người cập nhật kiểm chứng (TblDLS_Deal.CtmCareUpdBy :14580).</summary>
    [MaxLength(100)]
    public string? CtmCareUpdBy { get; set; }

    /// <summary>Ghi chú kiểm chứng sau bán (TblDLS_Deal.CtmCareRemark :14581).</summary>
    [MaxLength(500)]
    public string? CtmCareRemark { get; set; }

    /// <summary>ID đối tác đồng bộ Sổ bảo hành điện tử SBHOnline (TblDLS_Deal.SBHOnlinePartnerId :14587).</summary>
    public int? SBHOnlinePartnerId { get; set; }

    /// <summary>Cờ nguồn dữ liệu kho Data Warehouse 'N'/'Y' (DlsDealController.Search FlagDataWH).</summary>
    [MaxLength(5)]
    public string FlagDataWH { get; set; } = "N";

    // ── Nhóm 4: Dấu vết duyệt & cập nhật (6 cột) ──

    /// <summary>Ngày duyệt giao xe gần nhất (DLS_Deal.cs:66 — ApproveDTime).</summary>
    public DateTime? ApproveDTime { get; set; }

    /// <summary>Người duyệt giao xe gần nhất (DLS_Deal.cs:67 — ApproveBy).</summary>
    [MaxLength(100)]
    public string? ApproveBy { get; set; }

    /// <summary>Ngày tạo giao dịch (TblDLS_Deal.CreatedDate :14575).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo giao dịch (TblDLS_Deal.CreatedBy :14576).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblDLS_Deal.LogLUDateTime :14582).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblDLS_Deal.LogLUBy :14583).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<DlsDealDetail> Details { get; set; } = [];
    public List<DlsDealAttachFile> AttachFiles { get; set; } = [];
}

/// <summary>
/// Chi tiết xe trong giao dịch bán lẻ — port 1:1 từ TblDLS_DealDetail (Const.Main.cs:14590-14612) &amp; DLS_DealDetail (DLS_Deal.cs:74-111).
/// </summary>
public class DlsDealDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int DlsDealId { get; set; }
    [JsonIgnore]
    public DlsDeal? Deal { get; set; }

    /// <summary>Mã giao dịch (TblDLS_DealDetail.DealNo :14592).</summary>
    [Required, MaxLength(50)]
    public string DealNo { get; set; } = "";

    /// <summary>Mã xe CarId trong Car_Car (TblDLS_DealDetail.CarId :14593).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Mã xe trong hợp đồng bán lẻ Dlr_ContractCar (TblDLS_DealDetail.CtrCarId :14611).</summary>
    [Required, MaxLength(60)]
    public string CtrCarId { get; set; } = "";

    /// <summary>Mã giao dịch trước đó nếu xe bán lại/điều chỉnh (TblDLS_DealDetail.DealNoPrevious :14594).</summary>
    [MaxLength(50)]
    public string? DealNoPrevious { get; set; }

    /// <summary>Số khung VIN thực tế của xe (DLS_DealDetail.cs:98).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mã dòng xe ModelCode (DLS_DealDetail.cs:90).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Tên dòng xe (DLS_DealDetail.cs:91).</summary>
    [MaxLength(120)]
    public string? ModelName { get; set; }

    /// <summary>Mã đặc tả xe kế hoạch (DLS_DealDetail.cs:92).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả xe (DLS_DealDetail.cs:93).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã đặc tả thực tế của VIN (DLS_DealDetail.cs:108).</summary>
    [MaxLength(60)]
    public string? ActualSpec { get; set; }

    /// <summary>Mã màu xe (DLS_DealDetail.cs:95).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu tiếng Việt (DLS_DealDetail.cs:96 — Color_VN_Combined).</summary>
    [MaxLength(120)]
    public string? ColorNameVN { get; set; }

    /// <summary>Biển số xe đăng ký (TblDLS_DealDetail.PlateNo :14595).</summary>
    [MaxLength(30)]
    public string? PlateNo { get; set; }

    /// <summary>Giá bán giao dịch cho khách hàng (TblDLS_DealDetail.Price :14609).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    /// <summary>Đơn giá xe từ Car_Car (DLS_DealDetail.cs:103 — UnitPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    /// <summary>Ngày giao xe thực tế (TblDLS_DealDetail.DeliveryDate :14596).</summary>
    public DateTime? DeliveryDate { get; set; }

    /// <summary>Trạng thái giao xe: P=Chờ duyệt, A=Đã duyệt/đã giao, C=Đã hủy, FINISH=Hoàn tất (TblDLS_DealDetail.DeliveryStatus :14597).</summary>
    [Required, MaxLength(15)]
    public string DeliveryStatus { get; set; } = DlsDealConst.DeliveryStatus.Pending;

    /// <summary>Ngày xác nhận duyệt giao xe (TblDLS_DealDetail.ConfirmDate :14598).</summary>
    public DateTime? ConfirmDate { get; set; }

    /// <summary>Người xác nhận duyệt giao xe (TblDLS_DealDetail.ConfirmBy :14599).</summary>
    [MaxLength(100)]
    public string? ConfirmBy { get; set; }

    /// <summary>Cờ giao dịch hiện hành của xe '1'=Hiện hành, '0'=Đã có deal sau đè lên (TblDLS_DealDetail.FlagCurrent :14600).</summary>
    [MaxLength(5)]
    public string FlagCurrent { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Số hóa đơn xuất cho khách hàng (TblDLS_DealDetail.CusInvoiceNo :14601).</summary>
    [MaxLength(60)]
    public string? CusInvoiceNo { get; set; }

    /// <summary>Ngày hóa đơn xuất cho khách hàng (TblDLS_DealDetail.CusInvoiceDate :14602).</summary>
    public DateTime? CusInvoiceDate { get; set; }

    /// <summary>Mã tra cứu hóa đơn điện tử khách hàng (DLS_DealDetail.cs:81 — OS_HDDT_InvoiceCode).</summary>
    [MaxLength(80)]
    public string? OS_HDDT_InvoiceCode { get; set; }

    /// <summary>Đường dẫn tra cứu hóa đơn điện tử (DLS_DealDetail.cs:82 — OS_HDDT_InvoiceLink).</summary>
    [MaxLength(300)]
    public string? OS_HDDT_InvoiceLink { get; set; }

    /// <summary>Ngày bắt đầu bảo hành = Ngày hóa đơn / giao xe (TblDLS_DealDetail.WarrantyDate :14605).</summary>
    public DateTime? WarrantyDate { get; set; }

    /// <summary>Ngày hết hạn bảo hành (TblDLS_DealDetail.WarrantyExpiresDate :14606).</summary>
    public DateTime? WarrantyExpiresDate { get; set; }

    /// <summary>Ngày khách hàng xác nhận bảo hành điện tử (TblDLS_DealDetail.CusConfirmedWarrantyDate :14607).</summary>
    public DateTime? CusConfirmedWarrantyDate { get; set; }

    /// <summary>Số km giới hạn bảo hành (TblDLS_DealDetail.WarrantyKM :14610).</summary>
    public int? WarrantyKM { get; set; }

    /// <summary>ID xe trên hệ thống SBHOnline (TblDLS_DealDetail.SBHOnlineCarId :14608).</summary>
    public int? SBHOnlineCarId { get; set; }

    /// <summary>Năm xuất xưởng CO (DLS_DealDetail.cs:104 — COYear).</summary>
    [MaxLength(10)]
    public string? COYear { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblDLS_DealDetail.LogLUDateTime :14603).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblDLS_DealDetail.LogLUBy :14604).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// File đính kèm của giao dịch bán lẻ (BILL / INSURRANCE) — port 1:1 từ DLS_DealAttachFile (DLS_Deal.cs:113-163).
/// </summary>
public class DlsDealAttachFile : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int DlsDealId { get; set; }
    [JsonIgnore]
    public DlsDeal? Deal { get; set; }

    /// <summary>Mã giao dịch liên kết (DLS_DealAttachFile.DealNo :120).</summary>
    [Required, MaxLength(50)]
    public string DealNo { get; set; } = "";

    /// <summary>Số thứ tự file đính kèm (DLS_DealAttachFile.FileIndex :121).</summary>
    public int FileIndex { get; set; }

    /// <summary>Tên file gốc tạm tải lên (DLS_DealAttachFile.FileName :117).</summary>
    [MaxLength(200)]
    public string? FileName { get; set; }

    /// <summary>Tên file lưu trữ FileCenter (DLS_DealAttachFile.DlsFileName :123).</summary>
    [MaxLength(200)]
    public string? DlsFileName { get; set; }

    /// <summary>URL file trên FileCenter (DLS_DealAttachFile.FileUrl :124).</summary>
    [MaxLength(400)]
    public string? FileUrl { get; set; }

    /// <summary>Loại file đính kèm: BILL (hóa đơn) hoặc INSURRANCE (chứng từ/sổ bảo hiểm) (:125).</summary>
    [Required, MaxLength(30)]
    public string DlsFileType { get; set; } = DlsDealConst.AttachFileType.Bill;

    /// <summary>Ghi chú file đính kèm (:126).</summary>
    [MaxLength(200)]
    public string? DlsRemark { get; set; }

    /// <summary>Thời điểm cập nhật (:127).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật (:128).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
