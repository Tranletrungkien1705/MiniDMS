using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm DMS40_Ord_SalesOrderRoot — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:17999 (SalesOrderType), Const.Main.cs:18367 (SORStatus).
/// </summary>
public static class OrdSalesOrderRootConst
{
    public static class SOType
    {
        public const string Plan = "P";     // Đơn hàng kế hoạch (bắt buộc SPCode = CSC)
        public const string UnPlan = "U";   // Đơn hàng ngoài kế hoạch

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Plan] = "Kế hoạch (P)",
            [UnPlan] = "Ngoài kế hoạch (U)"
        };

        public static string Get(string? type)
            => type != null && Labels.TryGetValue(type, out var label) ? label : (type ?? "");
    }

    public static class Status
    {
        public const string Pending = "P";      // Chờ duyệt
        public const string Approved = "A";     // Đã duyệt
        public const string Finished = "F";     // Kết thúc
        public const string Cancel = "C";       // Đã hủy
        public const string Rejected = "R";     // Từ chối

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Finished] = "Kết thúc (F)",
            [Cancel] = "Đã hủy (C)",
            [Rejected] = "Từ chối (R)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể DMS40_Ord_SalesOrderRoot — Đơn đặt hàng xe gốc của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:17502-17522 (TblDMS40_Ord_SalesOrderRoot)
/// - DMS40_Ord_SalesOrderRoot.cs &amp; DMS40_Ord_SalesOrderRootRT.cs
/// - OrdSalesOrderRootController.cs &amp; DMS40.0.30.Order.cs
/// </summary>
public class OrdSalesOrderRoot : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đơn hàng gốc — khóa nghiệp vụ duy nhất trong Org (SORCode).</summary>
    [Required, MaxLength(50)]
    public string SORCode { get; set; } = "";

    /// <summary>Loại đơn hàng: P=Kế hoạch, U=Ngoài kế hoạch (SOType).</summary>
    [Required, MaxLength(10)]
    public string SOType { get; set; } = OrdSalesOrderRootConst.SOType.UnPlan;

    /// <summary>Tên loại đơn hàng cache từ Mst_SalesOrderType (SOTypeName).</summary>
    [MaxLength(100)]
    public string? SOTypeName { get; set; }

    /// <summary>Mã đại lý đặt hàng (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Chính sách đơn hàng — đơn P bắt buộc CSC (SPCode).</summary>
    [Required, MaxLength(50)]
    public string SPCode { get; set; } = "CSC";

    /// <summary>Tháng đơn hàng dạng yyyy-MM (MonthOrder).</summary>
    [MaxLength(10)]
    public string? MonthOrder { get; set; }

    /// <summary>Tháng đặt hàng (OrderMonth).</summary>
    [MaxLength(10)]
    public string? OrderMonth { get; set; }

    /// <summary>Tháng sản xuất — +1 tháng nếu Plan (ProductionMonth).</summary>
    [MaxLength(10)]
    public string? ProductionMonth { get; set; }

    /// <summary>Tháng dự kiến giao xe — +2 tháng nếu Plan (ExpectedMonth).</summary>
    [MaxLength(10)]
    public string? ExpectedMonth { get; set; }

    /// <summary>Tháng dự kiến có hàng hiển thị (ExpectTime).</summary>
    [MaxLength(20)]
    public string? ExpectTime { get; set; }

    /// <summary>Ngày đặt hàng (OrderDate).</summary>
    public DateTime? OrderDate { get; set; }

    /// <summary>Trạng thái đơn hàng: P=Chờ duyệt, A=Đã duyệt, F=Kết thúc, C=Hủy (SORStatus).</summary>
    [Required, MaxLength(10)]
    public string SORStatus { get; set; } = OrdSalesOrderRootConst.Status.Pending;

    /// <summary>Mã khu vực đại lý (AreaCode).</summary>
    [MaxLength(50)]
    public string? AreaCode { get; set; }

    /// <summary>Tên khu vực đại lý phục vụ xuất Excel (AreaName).</summary>
    [MaxLength(150)]
    public string? AreaName { get; set; }

    /// <summary>Nhân viên HTC phụ trách (HTCStaffInCharge).</summary>
    [MaxLength(150)]
    public string? HTCStaffInCharge { get; set; }

    /// <summary>Tên đại lý cache (DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Người liên hệ đại lý (ContactName).</summary>
    [MaxLength(150)]
    public string? ContactName { get; set; }

    /// <summary>Tên công ty đại lý (CompanyName).</summary>
    [MaxLength(250)]
    public string? CompanyName { get; set; }

    /// <summary>Điện thoại đại lý (PhoneNo).</summary>
    [MaxLength(50)]
    public string? PhoneNo { get; set; }

    /// <summary>Số Fax đại lý (FaxNo).</summary>
    [MaxLength(50)]
    public string? FaxNo { get; set; }

    /// <summary>Mã số thuế đại lý (TaxCode).</summary>
    [MaxLength(50)]
    public string? TaxCode { get; set; }

    /// <summary>Địa chỉ công ty đại lý (CompanyAddress).</summary>
    [MaxLength(350)]
    public string? CompanyAddress { get; set; }

    /// <summary>Thời điểm tạo đơn (CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.Now;

    /// <summary>Người tạo đơn (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất trên chứng từ (LUDTime).</summary>
    public DateTime LUDTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất trên chứng từ (LUBy).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm HTC duyệt đơn (ApprDTime).</summary>
    public DateTime? ApprDTime { get; set; }

    /// <summary>Người duyệt đơn (ApprBy).</summary>
    [MaxLength(100)]
    public string? ApprBy { get; set; }

    /// <summary>Thời điểm kết thúc đơn (FinishDTime).</summary>
    public DateTime? FinishDTime { get; set; }

    /// <summary>Người kết thúc đơn (FinishBy).</summary>
    [MaxLength(100)]
    public string? FinishBy { get; set; }

    /// <summary>Thời điểm hủy đơn (CancelDTime).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy đơn (CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Thời điểm log cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người log cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<OrdSalesOrderRootDetail> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết Đơn đặt hàng xe gốc (DMS40_Ord_SalesOrderRootDetail).
/// Port 1:1 từ 2023.3.DMS.Sales: DMS40_Ord_SalesOrderRootDetail.cs &amp; DMS40_Ord_SalesOrderRootDetailRT.cs.
/// </summary>
public class OrdSalesOrderRootDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int OrdSalesOrderRootId { get; set; }

    [JsonIgnore]
    public OrdSalesOrderRoot? SalesOrderRoot { get; set; }

    /// <summary>Số đơn hàng gốc tham chiếu master (SORCode).</summary>
    [Required, MaxLength(50)]
    public string SORCode { get; set; } = "";

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [Required, MaxLength(80)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã dòng xe Model (ModelCode).</summary>
    [Required, MaxLength(80)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã màu xe (ColorCode).</summary>
    [Required, MaxLength(50)]
    public string ColorCode { get; set; } = "";

    /// <summary>Tên Model (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mô tả đặc tả xe (SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mô tả OCN (OCNDescription).</summary>
    [MaxLength(200)]
    public string? OCNDescription { get; set; }

    /// <summary>Tên màu nội ngoại thất tiếng Việt (Color_Int_Ext_VN).</summary>
    [MaxLength(150)]
    public string? Color_Int_Ext_VN { get; set; }

    /// <summary>Tên màu nội ngoại thất tiếng Anh (Color_Int_Ext_EN).</summary>
    [MaxLength(150)]
    public string? Color_Int_Ext_EN { get; set; }

    /// <summary>Mã Quota phân bổ (QuotaCode).</summary>
    [MaxLength(50)]
    public string? QuotaCode { get; set; }

    /// <summary>Đơn giá niêm yết ban đầu (UnitPriceInit).</summary>
    public decimal UnitPriceInit { get; set; }

    /// <summary>Đơn giá áp dụng (UnitPrice).</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Số lượng đại lý đặt hàng (RequestedQuantity).</summary>
    public int RequestedQuantity { get; set; }

    /// <summary>Số lượng tính cho tháng N+1, mặc định 0 (QtyMonthCalculationN1).</summary>
    public int QtyMonthCalculationN1 { get; set; }

    /// <summary>Số lượng duyệt cấp 1 (Approved1Quantity).</summary>
    public int Approved1Quantity { get; set; }

    /// <summary>Ngày duyệt cấp 1 (Approved1Date).</summary>
    public DateTime? Approved1Date { get; set; }

    /// <summary>Tổng SL đã duyệt cấp 1 (Approved1QuantityTotal).</summary>
    public int Approved1QuantityTotal { get; set; }

    /// <summary>Số lượng duyệt cấp 2 (Approved2Quantity).</summary>
    public int Approved2Quantity { get; set; }

    /// <summary>Ngày duyệt cấp 2 (Approved2Date).</summary>
    public DateTime? Approved2Date { get; set; }

    /// <summary>Tổng SL đã duyệt cấp 2 (Approved2QuantityTotal).</summary>
    public int Approved2QuantityTotal { get; set; }

    /// <summary>Tổng SL chưa duyệt / không duyệt (UnApprovedQuantityTotal).</summary>
    public int UnApprovedQuantityTotal { get; set; }

    /// <summary>Tổng SL đã hủy (CancelQuantityTotal).</summary>
    public int CancelQuantityTotal { get; set; }

    /// <summary>Số lượng còn lại chưa xác nhận (QtyRemain).</summary>
    public int QtyRemain { get; set; }

    /// <summary>Trạng thái chi tiết dòng đơn hàng: P, A, F, C (SORStatusDtl).</summary>
    [Required, MaxLength(10)]
    public string SORStatusDtl { get; set; } = OrdSalesOrderRootConst.Status.Pending;

    /// <summary>Tổng thành tiền = UnitPriceInit * RequestedQuantity (TotalAmount).</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Model ưu đãi MapVIN (ModelPromotion).</summary>
    [MaxLength(80)]
    public string? ModelPromotion { get; set; }

    /// <summary>Spec ưu đãi MapVIN (SpecPromotion).</summary>
    [MaxLength(80)]
    public string? SpecPromotion { get; set; }

    /// <summary>Ghi chú dòng chi tiết (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật hệ thống (LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
