using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Pivot KHSX theo tháng (Rpt_MnfPlanSummary_ForMonth).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Rpt_MnfPlanSummary_ForMonth.cs
/// - PivotKHSXController.cs
/// </summary>
public class PivotKHSXItem : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tự động nguồn MMS (AUTOID).</summary>
    [MaxLength(60)]
    public string? AUTOID { get; set; }

    /// <summary>Số kế hoạch sản xuất (MNFPLNO).</summary>
    [Required, MaxLength(60)]
    public string MNFPLNO { get; set; } = "";

    /// <summary>Loại KHSX (MNFPLTYPE).</summary>
    [MaxLength(30)]
    public string? MNFPLTYPE { get; set; }

    /// <summary>Mã xưởng sản xuất (SHOPCCCODE).</summary>
    [Required, MaxLength(40)]
    public string SHOPCCCODE { get; set; } = "";

    /// <summary>Line sản xuất (LINECODE).</summary>
    [MaxLength(40)]
    public string? LINECODE { get; set; }

    /// <summary>Số đơn hàng SX (ORDERNO).</summary>
    [MaxLength(60)]
    public string? ORDERNO { get; set; }

    /// <summary>Mã đặc tả xe (SPECCODE).</summary>
    [Required, MaxLength(60)]
    public string SPECCODE { get; set; } = "";

    /// <summary>Mã Lot sản xuất (LOTNO).</summary>
    [MaxLength(60)]
    public string? LOTNO { get; set; }

    /// <summary>Mã dòng xe (MODELCODE).</summary>
    [Required, MaxLength(50)]
    public string MODELCODE { get; set; } = "";

    /// <summary>Mã màu (COLORCODE).</summary>
    [Required, MaxLength(40)]
    public string COLORCODE { get; set; } = "";

    /// <summary>Loại lịch (CALENDARTYPE).</summary>
    [MaxLength(20)]
    public string? CALENDARTYPE { get; set; }

    /// <summary>Ngày KHSX yyyy-MM-dd (DATE).</summary>
    [Required, MaxLength(20)]
    public string DATE { get; set; } = "";

    /// <summary>Số lượng kế hoạch (QTYPLAN).</summary>
    public int QTYPLAN { get; set; }

    /// <summary>Chỉ số KHSX (MNFPLIDX).</summary>
    public int MNFPLIDX { get; set; }

    /// <summary>Ngày tạo KHSX (CREATEDTIME).</summary>
    [MaxLength(30)]
    public string? CREATEDTIME { get; set; }

    /// <summary>Người tạo (CREATEBY).</summary>
    [MaxLength(100)]
    public string? CREATEBY { get; set; }

    /// <summary>Ngày sửa (LUDTIME).</summary>
    [MaxLength(30)]
    public string? LUDTIME { get; set; }

    /// <summary>Người sửa (LUBY).</summary>
    [MaxLength(100)]
    public string? LUBY { get; set; }

    /// <summary>Ngày duyệt (APPRDTIME).</summary>
    [MaxLength(30)]
    public string? APPRDTIME { get; set; }

    /// <summary>Người duyệt (APPRBY).</summary>
    [MaxLength(100)]
    public string? APPRBY { get; set; }

    /// <summary>Trạng thái KHSX (MNFPLSTATUS).</summary>
    [MaxLength(20)]
    public string? MNFPLSTATUS { get; set; }

    /// <summary>Ghi chú (REMARK).</summary>
    [MaxLength(300)]
    public string? REMARK { get; set; }

    /// <summary>Thời điểm log hệ thống (LOGLUDTIME).</summary>
    [MaxLength(30)]
    public string? LOGLUDTIME { get; set; }

    /// <summary>Người log hệ thống (LOGLUBY).</summary>
    [MaxLength(100)]
    public string? LOGLUBY { get; set; }

    /// <summary>Mã nhà máy (FACTORYCODE).</summary>
    [MaxLength(40)]
    public string? FACTORYCODE { get; set; }

    /// <summary>Mô tả đặc tả xe (MCS_SPECDESCRIPTION).</summary>
    [MaxLength(200)]
    public string? MCS_SPECDESCRIPTION { get; set; }

    /// <summary>Mã màu MCC (MCC_COLORCODE).</summary>
    [MaxLength(40)]
    public string? MCC_COLORCODE { get; set; }

    /// <summary>Mã model MCC (MCC_MODELCODE).</summary>
    [MaxLength(50)]
    public string? MCC_MODELCODE { get; set; }

    /// <summary>Tên màu ngoại thất EN (MCC_COLOREXTNAME).</summary>
    [MaxLength(120)]
    public string? MCC_COLOREXTNAME { get; set; }

    /// <summary>Tên màu ngoại thất VN (MCC_COLOREXTNAMEVN).</summary>
    [MaxLength(120)]
    public string? MCC_COLOREXTNAMEVN { get; set; }

    /// <summary>Tên màu nội thất EN (MCC_COLORINTNAME).</summary>
    [MaxLength(120)]
    public string? MCC_COLORINTNAME { get; set; }

    /// <summary>Tên màu nội thất VN (MCC_COLORINTNAMEVN).</summary>
    [MaxLength(120)]
    public string? MCC_COLORINTNAMEVN { get; set; }

    /// <summary>Chỉ số thứ tự tháng/xưởng/lot dạng x.y (MONHTMNFIDX).</summary>
    [MaxLength(40)]
    public string? MONHTMNFIDX { get; set; }

    /// <summary>Tên màu kết hợp tiếng Việt (VIN_COLOR_VN_COMBINED).</summary>
    [MaxLength(200)]
    public string? VIN_COLOR_VN_COMBINED { get; set; }

    /// <summary>Thứ tự xưởng (SHOPCCCODEIDX).</summary>
    public int SHOPCCCODEIDX { get; set; }

    /// <summary>Thứ tự Lot (LOTIDX).</summary>
    public int LOTIDX { get; set; }

    /// <summary>Mã xưởng ghép (SHOPCCCODECP).</summary>
    [MaxLength(60)]
    public string? SHOPCCCODECP { get; set; }
}

/// <summary>
/// Thực thể Pivot KHSX &amp; Tổng hợp sản xuất (Rpt_MnfPlan_MnfSummary).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Rpt_MnfPlan_MnfSummary.cs
/// - PivotMnfPlanMnfSummaryController.cs
/// </summary>
public class PivotMnfPlanMnfSummaryItem : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Lot sản xuất (LOTNO).</summary>
    [Required, MaxLength(60)]
    public string LOTNO { get; set; } = "";

    /// <summary>Mã xưởng (SHOPCCCODE).</summary>
    [Required, MaxLength(40)]
    public string SHOPCCCODE { get; set; } = "";

    /// <summary>Số đơn hàng SX (ORDERNO).</summary>
    [Required, MaxLength(60)]
    public string ORDERNO { get; set; } = "";

    /// <summary>Mã đặc tả xe (SPECCODE).</summary>
    [Required, MaxLength(60)]
    public string SPECCODE { get; set; } = "";

    /// <summary>Mô tả đặc tả xe (SPECDESCRIPTION).</summary>
    [MaxLength(200)]
    public string? SPECDESCRIPTION { get; set; }

    /// <summary>Mã model (MODELCODE).</summary>
    [Required, MaxLength(50)]
    public string MODELCODE { get; set; } = "";

    /// <summary>Tên model (MODELNAME).</summary>
    [MaxLength(150)]
    public string? MODELNAME { get; set; }

    /// <summary>Mã màu (COLORCODE).</summary>
    [Required, MaxLength(40)]
    public string COLORCODE { get; set; } = "";

    /// <summary>Tên màu tiếng Việt (COLORNAMEVN).</summary>
    [MaxLength(120)]
    public string? COLORNAMEVN { get; set; }

    /// <summary>Ngày hiệu lực yyyy-MM-dd (EFFDATE).</summary>
    [Required, MaxLength(20)]
    public string EFFDATE { get; set; } = "";

    /// <summary>Số lượng sản xuất thực tế (QTYMNF).</summary>
    public int QTYMNF { get; set; }

    /// <summary>Số lượng kế hoạch (QTYPLAN).</summary>
    public int QTYPLAN { get; set; }

    /// <summary>Chênh lệch / kết quả (QTYRESULT).</summary>
    public int QTYRESULT { get; set; }
}

/// <summary>
/// Thực thể Pivot thống kê &amp; diễn biến hợp đồng bán lẻ (Rpt_DlrContract).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Rpt_DlrContract.cs
/// - ReportPivotRetailContractController.cs
/// </summary>
public class ReportPivotRetailContractItem : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Loại tổng hợp: TUAN hoặc THANG (TypeReport).</summary>
    [Required, MaxLength(20)]
    public string TypeReport { get; set; } = "THANG";

    /// <summary>Mã đại lý (DCDEALERCODE).</summary>
    [Required, MaxLength(60)]
    public string DCDEALERCODE { get; set; } = "";

    /// <summary>Tên đại lý (DEALERNAME).</summary>
    [MaxLength(200)]
    public string? DEALERNAME { get; set; }

    /// <summary>Đặc tả xe (SPECCODE).</summary>
    [Required, MaxLength(60)]
    public string SPECCODE { get; set; } = "";

    /// <summary>Mã model (MODELCODE).</summary>
    [Required, MaxLength(50)]
    public string MODELCODE { get; set; } = "";

    /// <summary>Mã màu (COLORCODE).</summary>
    [MaxLength(40)]
    public string? COLORCODE { get; set; }

    /// <summary>Mô tả xe (SPECDESCRIPTION).</summary>
    [MaxLength(200)]
    public string? SPECDESCRIPTION { get; set; }

    /// <summary>Mã màu ngoại thất (COLOREXTCODE).</summary>
    [MaxLength(30)]
    public string? COLOREXTCODE { get; set; }

    /// <summary>Tên màu ngoại thất EN (COLOREXTNAME).</summary>
    [MaxLength(120)]
    public string? COLOREXTNAME { get; set; }

    /// <summary>Tên màu ngoại thất VN (COLOREXTNAMEVN).</summary>
    [MaxLength(120)]
    public string? COLOREXTNAMEVN { get; set; }

    /// <summary>Số hợp đồng đại lý (DLRCONTRACTNO).</summary>
    [MaxLength(60)]
    public string? DLRCONTRACTNO { get; set; }

    /// <summary>Tồn đầu chưa giao (TONDAUCHUAGIAO).</summary>
    public int TONDAUCHUAGIAO { get; set; }

    /// <summary>Phát sinh trong kỳ (PHATSINHTRONGKY).</summary>
    public int PHATSINHTRONGKY { get; set; }

    /// <summary>Giao xe trong kỳ (GIAOXETRONGKY).</summary>
    public int GIAOXETRONGKY { get; set; }

    /// <summary>Tổng số lượng hủy (SOLUONGHUY).</summary>
    public int SOLUONGHUY { get; set; }

    /// <summary>Số lượng hủy rút cọc (SOLUONGHUYRC).</summary>
    public int SOLUONGHUYRC { get; set; }

    /// <summary>Số lượng hủy phát sinh (SOLUONGHUYPS).</summary>
    public int SOLUONGHUYPS { get; set; }

    /// <summary>Tồn cuối chưa giao (TONCUOICHUAGIAO).</summary>
    public int TONCUOICHUAGIAO { get; set; }

    /// <summary>Mã vùng đại lý (AREACODEDEALER).</summary>
    [MaxLength(40)]
    public string? AREACODEDEALER { get; set; }

    /// <summary>Tên vùng đại lý (AREANAMEDEALER).</summary>
    [MaxLength(150)]
    public string? AREANAMEDEALER { get; set; }

    /// <summary>Nhân viên HTC phụ trách (HTCSTAFFINCHARGE).</summary>
    [MaxLength(120)]
    public string? HTCSTAFFINCHARGE { get; set; }

    /// <summary>Tên TVBH (SMNAME).</summary>
    [MaxLength(120)]
    public string? SMNAME { get; set; }

    /// <summary>Họ tên khách hàng (DDLCFULLNAME).</summary>
    [MaxLength(180)]
    public string? DDLCFULLNAME { get; set; }

    /// <summary>Địa chỉ khách hàng (DDLCADDRESS).</summary>
    [MaxLength(300)]
    public string? DDLCADDRESS { get; set; }

    /// <summary>Mã ngân hàng trả góp (BANKCODE).</summary>
    [MaxLength(40)]
    public string? BANKCODE { get; set; }

    /// <summary>Tên ngân hàng trả góp (BANKNAME).</summary>
    [MaxLength(150)]
    public string? BANKNAME { get; set; }

    /// <summary>Loại bán hàng (SALESTYPENAMEVN).</summary>
    [MaxLength(120)]
    public string? SALESTYPENAMEVN { get; set; }

    /// <summary>Tỉnh/Thành phố (MPPROVINCENAME).</summary>
    [MaxLength(120)]
    public string? MPPROVINCENAME { get; set; }

    /// <summary>Quận/Huyện (MDTDISTRICTNAME).</summary>
    [MaxLength(120)]
    public string? MDTDISTRICTNAME { get; set; }

    /// <summary>Đơn giá bán (UNITPRICE).</summary>
    public decimal UNITPRICE { get; set; }

    /// <summary>Ngày tạo yyyy-MM-dd (CREATEDDATE).</summary>
    [MaxLength(20)]
    public string? CREATEDDATE { get; set; }

    /// <summary>Mã phân vùng HTV (ZONECODE).</summary>
    [MaxLength(40)]
    public string? ZONECODE { get; set; }

    /// <summary>Tên phân vùng HTV (ZONENAME).</summary>
    [MaxLength(150)]
    public string? ZONENAME { get; set; }

    /// <summary>Cột tuần (COLTUAN).</summary>
    [MaxLength(30)]
    public string? COLTUAN { get; set; }

    /// <summary>Cột tháng (COLTHANG).</summary>
    [MaxLength(30)]
    public string? COLTHANG { get; set; }

    /// <summary>Cột tồn cuối chưa giao (COLTONCUOICHUAGIAO).</summary>
    public int COLTONCUOICHUAGIAO { get; set; }

    /// <summary>Cột phát sinh trong kỳ (COLPHATSINHTRONGKY).</summary>
    public int COLPHATSINHTRONGKY { get; set; }
}

/// <summary>
/// Thực thể Pivot doanh thu theo Spec 12 tháng (Rpt_Revenue_HTCInvoice).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/Rpt_Revenue_HTCInvoice.cs
/// - ReportPivotRevenueBySpecController.cs
/// </summary>
public class ReportPivotRevenueBySpecItem : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Năm báo cáo (RptYear).</summary>
    [Required, MaxLength(10)]
    public string RptYear { get; set; } = "";

    /// <summary>Mã đại lý (DEALERCODE).</summary>
    [Required, MaxLength(60)]
    public string DEALERCODE { get; set; } = "";

    /// <summary>Tên đại lý (DEALERNAME).</summary>
    [MaxLength(200)]
    public string? DEALERNAME { get; set; }

    /// <summary>Tên công ty (COMPANYNAME).</summary>
    [MaxLength(200)]
    public string? COMPANYNAME { get; set; }

    public int SOLUONG_01 { get; set; }
    public decimal TONGDOANHTHU_01 { get; set; }
    public int SOLUONG_02 { get; set; }
    public decimal TONGDOANHTHU_02 { get; set; }
    public int SOLUONG_03 { get; set; }
    public decimal TONGDOANHTHU_03 { get; set; }
    public int SOLUONG_04 { get; set; }
    public decimal TONGDOANHTHU_04 { get; set; }
    public int SOLUONG_05 { get; set; }
    public decimal TONGDOANHTHU_05 { get; set; }
    public int SOLUONG_06 { get; set; }
    public decimal TONGDOANHTHU_06 { get; set; }
    public int SOLUONG_07 { get; set; }
    public decimal TONGDOANHTHU_07 { get; set; }
    public int SOLUONG_08 { get; set; }
    public decimal TONGDOANHTHU_08 { get; set; }
    public int SOLUONG_09 { get; set; }
    public decimal TONGDOANHTHU_09 { get; set; }
    public int SOLUONG_10 { get; set; }
    public decimal TONGDOANHTHU_10 { get; set; }
    public int SOLUONG_11 { get; set; }
    public decimal TONGDOANHTHU_11 { get; set; }
    public int SOLUONG_12 { get; set; }
    public decimal TONGDOANHTHU_12 { get; set; }

    /// <summary>Tổng số lượng cả năm (SOLUONG).</summary>
    public int SOLUONG { get; set; }

    /// <summary>Tổng doanh thu cả năm (TONGDOANHTHU).</summary>
    public decimal TONGDOANHTHU { get; set; }

    /// <summary>Mã dòng xe (MODELCODE).</summary>
    [Required, MaxLength(50)]
    public string MODELCODE { get; set; } = "";

    /// <summary>Đặc tả thực tế (ACTUALSPEC).</summary>
    [Required, MaxLength(60)]
    public string ACTUALSPEC { get; set; } = "";

    /// <summary>Mô tả đặc tả thực tế (SPECDESCRIPTION).</summary>
    [MaxLength(200)]
    public string? SPECDESCRIPTION { get; set; }

    /// <summary>Loại lắp ráp CKD/CBU (ASSEMBLYSTATUS).</summary>
    [MaxLength(30)]
    public string? ASSEMBLYSTATUS { get; set; }
}
