using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm DMS40_CT_DealerContract — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:18072 (DlrSignStatus), 18089 (HTCSignStatus), 18105 (DlrCtrStatus).
/// </summary>
public static class CtDealerContractConst
{
    public static class DlrCtrStatus
    {
        public const string NotSign = "NS";     // Chưa ký hoàn tất
        public const string Signed = "S";       // Đã ký hoàn tất
        public const string Adjusted = "AJ";    // Đã có HĐ điều chỉnh
        public const string Cancel = "C";       // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [NotSign] = "Chưa ký (NS)",
            [Signed] = "Đã ký (S)",
            [Adjusted] = "Đã điều chỉnh (AJ)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class SignStatus
    {
        public const string Pending = "P";      // Chờ ký / duyệt
        public const string Approved = "A";     // Đại lý đã ký
        public const string Approved1 = "A1";   // HTC duyệt cấp 1
        public const string Approved2 = "A2";   // HTC duyệt cấp 2
        public const string Cancel = "C";       // Đã hủy
        public const string Rejected = "R";     // Từ chối

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ ký (P)",
            [Approved] = "Đã ký ĐL (A)",
            [Approved1] = "HTC duyệt C1 (A1)",
            [Approved2] = "HTC duyệt C2 (A2)",
            [Cancel] = "Đã hủy (C)",
            [Rejected] = "Từ chối (R)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class DcpType
    {
        public const string Full100 = "100";    // Thanh toán 100% trước giao xe (không bảo lãnh)
        public const string Guarantee = "BL";   // Bảo lãnh ngân hàng
        public const string DepositAndGuarantee = "TTBL"; // Đặt cọc + Bảo lãnh
        public const string Direct = "TTC";     // Trả thẳng cọc

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Full100] = "100 — Thanh toán 100% (không bảo lãnh)",
            [Guarantee] = "BL — Bảo lãnh ngân hàng",
            [DepositAndGuarantee] = "TTBL — Đặt cọc + Bảo lãnh",
            [Direct] = "TTC — Thanh toán trực tiếp"
        };
    }
}

/// <summary>
/// Thực thể DMS40_CT_DealerContract — Hợp đồng mua bán xe giữa HTC và Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:16762-16804 (TblDMS40_CT_DealerContract)
/// - DMS40_CT_DealerContract.cs (29 cột nghiệp vụ)
/// - CTDealerContractController.cs &amp; DMS40.0.34.Contract.cs
/// </summary>
public class CtDealerContract : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số hợp đồng đại lý — khóa nghiệp vụ duy nhất trong Org (DlrCtrNo).</summary>
    [Required, MaxLength(60)]
    public string DlrCtrNo { get; set; } = "";

    /// <summary>Số hợp đồng gốc nếu là hợp đồng điều chỉnh (DlrCtrNoParent).</summary>
    [MaxLength(60)]
    public string? DlrCtrNoParent { get; set; }

    /// <summary>Phương thức thanh toán: 100 / BL / TTBL / TTC (DCPType).</summary>
    [Required, MaxLength(30)]
    public string DCPType { get; set; } = CtDealerContractConst.DcpType.DepositAndGuarantee;

    /// <summary>Mã đại lý ký hợp đồng (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã ngân hàng bảo lãnh (BankCodeMD).</summary>
    [MaxLength(50)]
    public string? BankCodeMD { get; set; }

    /// <summary>Tên ngân hàng bảo lãnh join hiển thị phục vụ bỏ gắn ngân hàng (BankNameMD).</summary>
    [MaxLength(200)]
    public string? BankNameMD { get; set; }

    /// <summary>Số biên bản hủy hợp đồng nếu có (CancelMinutesNo).</summary>
    [MaxLength(60)]
    public string? CancelMinutesNo { get; set; }

    /// <summary>Ngày hợp đồng (ContractDate).</summary>
    public DateTime? ContractDate { get; set; }

    /// <summary>Tổng giá trị hợp đồng (TotalAmount).</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Đường dẫn file hợp đồng đã ký số (FilePath).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Tên file hợp đồng PDF đã ký (FileName).</summary>
    [MaxLength(250)]
    public string? FileName { get; set; }

    /// <summary>URL tải file hợp đồng (FileUrl).</summary>
    [MaxLength(500)]
    public string? FileUrl { get; set; }

    /// <summary>Cờ hợp đồng điều chỉnh: 0=HĐ gốc, 1=HĐ điều chỉnh (FlagDlrCtrAdjust).</summary>
    [Required, MaxLength(5)]
    public string FlagDlrCtrAdjust { get; set; } = "0";

    /// <summary>Trạng thái ký Bên B (Đại lý): P / A / C (DlrSignStatus).</summary>
    [Required, MaxLength(10)]
    public string DlrSignStatus { get; set; } = CtDealerContractConst.SignStatus.Pending;

    /// <summary>Trạng thái ký Bên A (HTC): P / A1 / A2 / R / C (HTCSignStatus).</summary>
    [Required, MaxLength(10)]
    public string HTCSignStatus { get; set; } = CtDealerContractConst.SignStatus.Pending;

    /// <summary>Trạng thái hợp đồng tổng hợp: NS / S / AJ / C (DlrCtrStatus).</summary>
    [Required, MaxLength(10)]
    public string DlrCtrStatus { get; set; } = CtDealerContractConst.DlrCtrStatus.NotSign;

    /// <summary>% đặt cọc snapshot từ Mst_PaymentTerm (DepositPercent).</summary>
    public decimal DepositPercent { get; set; }

    /// <summary>% bảo lãnh snapshot từ Mst_PaymentTerm (GuaranteePercent).</summary>
    public decimal GuaranteePercent { get; set; }

    /// <summary>Thời hạn TTBL tính theo ngày (GuaranteeDays).</summary>
    public int GuaranteeDays { get; set; }

    /// <summary>Thời hạn thanh toán cọc tính theo ngày (DepositDutyEndDays).</summary>
    public int DepositDutyEndDays { get; set; }

    /// <summary>Thời hạn phát hành bảo lãnh tính theo ngày (GuaranteeEndDays).</summary>
    public int GuaranteeEndDays { get; set; }

    /// <summary>% hoàn thành điều kiện giao xe (DutyCompletePercent).</summary>
    public decimal DutyCompletePercent { get; set; }

    /// <summary>Ghi chú hợp đồng (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm tạo (CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.Now;

    /// <summary>Người tạo (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất trên HĐ (LUDTime).</summary>
    public DateTime LUDTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất trên HĐ (LUBy).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm đại lý ký HĐ (DlrApprDTime).</summary>
    public DateTime? DlrApprDTime { get; set; }

    /// <summary>Người đại lý ký HĐ (DlrApprBy).</summary>
    [MaxLength(100)]
    public string? DlrApprBy { get; set; }

    /// <summary>Thời điểm HTC duyệt cấp 1 (HTCAppr1DTime).</summary>
    public DateTime? HTCAppr1DTime { get; set; }

    /// <summary>Người HTC duyệt cấp 1 (HTCAppr1By).</summary>
    [MaxLength(100)]
    public string? HTCAppr1By { get; set; }

    /// <summary>Thời điểm HTC duyệt cấp 2 / ký phát hành (HTCAppr2DTime).</summary>
    public DateTime? HTCAppr2DTime { get; set; }

    /// <summary>Người HTC duyệt cấp 2 (HTCAppr2By).</summary>
    [MaxLength(100)]
    public string? HTCAppr2By { get; set; }

    /// <summary>Thời điểm từ chối (RejectDTime).</summary>
    public DateTime? RejectDTime { get; set; }

    /// <summary>Người từ chối (RejectBy).</summary>
    [MaxLength(100)]
    public string? RejectBy { get; set; }

    /// <summary>Thời điểm hủy HĐ (CancelDTime).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy HĐ (CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Thời điểm log cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người log cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CtDealerContractDetail> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết xe trong Hợp đồng đại lý (DMS40_CT_DealerContractDetail).
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16806-16833 &amp; DMS40_CT_DealerContractDetail.cs.
/// </summary>
public class CtDealerContractDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int CtDealerContractId { get; set; }

    [JsonIgnore]
    public CtDealerContract? Contract { get; set; }

    /// <summary>Số hợp đồng tham chiếu master (DlrCtrNo).</summary>
    [Required, MaxLength(60)]
    public string DlrCtrNo { get; set; } = "";

    /// <summary>Mã xe CarId trong hợp đồng (CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số đơn hàng liên kết (SOCode).</summary>
    [MaxLength(50)]
    public string? SOCode { get; set; }

    /// <summary>Loại đơn hàng nguồn (OSOSOType).</summary>
    [MaxLength(20)]
    public string? OSOSOType { get; set; }

    /// <summary>Thời gian duyệt đơn hàng nguồn (OSODApprovedDate).</summary>
    public DateTime? OSODApprovedDate { get; set; }

    /// <summary>Mã model xe (ModelCode).</summary>
    [MaxLength(80)]
    public string? ModelCode { get; set; }

    /// <summary>Tên model xe (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [MaxLength(80)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả xe (SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu xe (ColorCode).</summary>
    [MaxLength(50)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu nội ngoại thất tiếng Việt (Color_Int_Ext_VN).</summary>
    [MaxLength(150)]
    public string? Color_Int_Ext_VN { get; set; }

    /// <summary>Tên màu nội ngoại thất tiếng Anh (Color_Int_Ext_EN).</summary>
    [MaxLength(150)]
    public string? Color_Int_Ext_EN { get; set; }

    /// <summary>Số xuất xứ / Tờ khai nguồn gốc (OriginNo).</summary>
    [Required, MaxLength(100)]
    public string OriginNo { get; set; } = "";

    /// <summary>Năm sản xuất (ProductionYear).</summary>
    [MaxLength(10)]
    public string? ProductionYear { get; set; }

    /// <summary>Đơn giá trên hợp đồng (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Đơn giá thực tế (UnitPriceActual).</summary>
    public decimal UnitPriceActual { get; set; }

    /// <summary>Trạng thái lắp ráp CKD/CBU (AssemblyStatus).</summary>
    [MaxLength(20)]
    public string? AssemblyStatus { get; set; }

    /// <summary>Số chỗ ngồi (NumberOfSeats).</summary>
    [MaxLength(20)]
    public string? NumberOfSeats { get; set; }

    /// <summary>Số ghế (SeatNumber).</summary>
    [MaxLength(20)]
    public string? SeatNumber { get; set; }

    /// <summary>Nguồn gốc xuất xứ (Source).</summary>
    [MaxLength(100)]
    public string? Source { get; set; }

    /// <summary>Số lượng xe (Quantity, mặc định 1 theo từng CarId).</summary>
    public int Quantity { get; set; } = 1;

    /// <summary>Thành tiền chi tiết (TotalMoney).</summary>
    public decimal TotalMoney { get; set; }

    /// <summary>Trạng thái dòng chi tiết HĐ (DlrCtrStatusDtl).</summary>
    [Required, MaxLength(10)]
    public string DlrCtrStatusDtl { get; set; } = CtDealerContractConst.DlrCtrStatus.NotSign;

    /// <summary>Ghi chú chi tiết (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
