namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// DTOs & Search Filters cho 15 Báo cáo Rpt* cuối cùng (#75..#89) — MiniDMS Turbo-B Wave 6 FINAL-B
// Port 1:1 từ 2023.3.DMS.Sales (idn.DMSSales.Common\Models\DMSSales)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave6Errors
{
    // 100% hằng số đối chiếu từng ký tự từ 12.Dev.Common\idn.DMSSales.Constants\Error.*.cs
    public const string RptStatistic_HTCStock01_NotMapVin_Get = "ErridNDMSSales.RptStatistic_HTCStock01_NotMapVin_Get";
    public const string RptStatistic_HTCStock02 = "ErridNDMSSales.RptStatistic_HTCStock02";
    public const string RptStatistic_HTCStock03_HQ = "ErridNDMSSales.RptStatistic_HTCStock03_HQ";

    public const string RptStatistic_HTCStockOut01_Get = "ErridNDMSSales.RptStatistic_HTCStockOut01_Get";
    public const string RptStatistic_HTCStockOut01_InvalidOSOApprovedDate2From = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidOSOApprovedDate2From";
    public const string RptStatistic_HTCStockOut01_InvalidOSOApprovedDate2To = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidOSOApprovedDate2To";
    public const string RptStatistic_HTCStockOut01_InvalidCDODeliveryOutDateFrom = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidCDODeliveryOutDateFrom";
    public const string RptStatistic_HTCStockOut01_InvalidCDODeliveryOutDateTo = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidCDODeliveryOutDateTo";
    public const string RptStatistic_HTCStockOut01_InvalidOSOApprovedDateFrom = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidOSOApprovedDateFrom";
    public const string RptStatistic_HTCStockOut01_InvalidOSOApprovedDateTo = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidOSOApprovedDateTo";
    public const string RptStatistic_HTCStockOut01_InvalidCDOApprovedDate2From = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidCDOApprovedDate2From";
    public const string RptStatistic_HTCStockOut01_InvalidCDOApprovedDate2To = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidCDOApprovedDate2To";
    public const string RptStatistic_HTCStockOut01_InvalidCDOCreatedDateFrom = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidCDOCreatedDateFrom";
    public const string RptStatistic_HTCStockOut01_InvalidCDOCreatedDateTo = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidCDOCreatedDateTo";
    public const string RptStatistic_HTCStockOut01_InvalidHTCInvoiceDateFrom = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidHTCInvoiceDateFrom";
    public const string RptStatistic_HTCStockOut01_InvalidHTCInvoiceDateTo = "ErridNDMSSales.RptStatistic_HTCStockOut01_InvalidHTCInvoiceDateTo";

    public const string RptStatistic_HTCStockOut02_Get = "ErridNDMSSales.RptStatistic_HTCStockOut02_Get";
    public const string RptStatistic_HTCStockOut02X_InvalidGroupByList = "ErridNDMSSales.RptStatistic_HTCStockOut02X_InvalidGroupByList";
    public const string RptStatistic_HTCStockOutOnWay_Get = "ErridNDMSSales.RptStatistic_HTCStockOutOnWay_Get";
    public const string RptStatisticPIInStock_Search_DateToNullOrEmpty = "ErridNDMSSales.RptStatisticPIInStock_Search_DateToNullOrEmpty";
    public const string RptStatistic_PIInStock_Get = "ErridNDMSSales.RptStatistic_PIInStock_Get";
    public const string Rpt_StockAndSalesDealer_Get = "ErridNDMSSales.Rpt_StockAndSalesDealer_Get";
    public const string RptStockInHTC_Get = "ErridNDMSSales.RptStockInHTC_Get";
    public const string Rpt_TheoDoiKiemTraDatHang_InvalidYearPlan = "ErridNDMSSales.Rpt_TheoDoiKiemTraDatHang_InvalidYearPlan";
    public const string Rpt_TheoDoiKiemTraDatHang_Get = "ErridNDMSSales.Rpt_TheoDoiKiemTraDatHang_Get";
    public const string Rpt_SummaryCarAtDealer_Get = "ErridNDMSSales.Rpt_SummaryCarAtDealer_Get";
    public const string Rpt_TonHoSoNganHang_Get = "ErridNDMSSales.Rpt_TonHoSoNganHang_Get";
    public const string Rpt_UpdSalesManByDealer_HQ = "ErridNDMSSales.Rpt_UpdSalesManByDealer_HQ";
    public const string RptWO_OrderAndSchedule_01 = "ErridNDMSSales.RptWO_OrderAndSchedule_01";
    public const string RptWO_OrderAndSchedule_01_InvalidGroupByList = "ErridNDMSSales.RptWO_OrderAndSchedule_01_InvalidGroupByList";
    public const string Rpt_XuatHoSo = "ErridNDMSSales.Rpt_XuatHoSo";
    public const string Rpt_XuatHoSo_InvalidDateInput = "ErridNDMSSales.Rpt_XuatHoSo_InvalidDateInput";
}

// ── 75. RptStatisticHTCStock01NotMapVin — Xe tồn chưa MapVIN ────────────────

public class RptStatisticHTCStock01NotMapVinSearchFilter
{
    public DateTime? TDate { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? StorageCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStock01NotMapVinDto
{
    public string VIN { get; set; } = "";
    public string? CARID { get; set; }
    public string? VINLISTNO { get; set; }
    public string? PACKINGLISTNO { get; set; }
    public string? PRODUCTIONMONTH { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? ENGINENO { get; set; }
    public string? KEYNO { get; set; }
    public string? STORAGECODEINIT { get; set; }
    public string? STORAGECODECURRENT { get; set; }
    public DateTime? STOREDATE { get; set; }
    public string? FLAGREPAIR { get; set; }
    public string? REPAIRREMARK { get; set; }
    public DateTime? CQEXPECTEDDATE { get; set; }
    public DateTime? CQSTARTDATE { get; set; }
    public DateTime? CQENDDATE { get; set; }
    public DateTime? CUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? CODATE { get; set; }
    public string? DOCUMENTSSTATUS { get; set; }
    public string? TYPECB { get; set; }
    public string? LOAITHUNG { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? PRODUCTIONYEARACTUAL { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? ISHTC { get; set; }
    public string? CVSPECDESCRIPTION { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? DECLARATIONNO { get; set; }
    public string? PORTCODE { get; set; }
    public DateTime? SHIPPINGDATESTART { get; set; }
    public DateTime? SHIPPINGDATEEND { get; set; }
    public string? LCNO { get; set; }
    public int? MYDAYS { get; set; }
    public int TOTAL { get; set; } = 1;
}

// ── 76. RptStatisticHTCStock02 — Báo cáo xe tồn chưa MapVIN (PDI + VIN) ────

public class RptStatisticHTCStock02SearchFilter
{
    public DateTime? TDate { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? Range_Date { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStock02Dto
{
    public string VIN { get; set; } = "";
    public string? CARID { get; set; }
    public string? PACKINGLISTNO { get; set; }
    public string? PRODUCTIONMONTH { get; set; }
    public string? PRODUCTION_YEAR { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? ENGINENO { get; set; }
    public string? KEYNO { get; set; }
    public string? STORAGECODECURRENT { get; set; }
    public DateTime? STOREDATE { get; set; }
    public string? FLAGREPAIR { get; set; }
    public string? REPAIRREMARK { get; set; }
    public DateTime? CQEXPECTEDDATE { get; set; }
    public DateTime? CQSTARTDATE { get; set; }
    public DateTime? CQENDDATE { get; set; }
    public DateTime? CUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? CODATE { get; set; }
    public string? COYEAR { get; set; }
    public string? DOCUMENTSSTATUS { get; set; }
    public string? TYPECB { get; set; }
    public string? LOAITHUNG { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? CVSPECDESCRIPTION { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? CVCOLOREXTNAMEVN { get; set; }
    public string? CVCOLORINTNAMEVN { get; set; }
    public string? LCNO { get; set; }
    public string? DECLARATIONNO { get; set; }
    public string? PORTCODE { get; set; }
    public DateTime? CTPL_SHIPPINGDATESTART { get; set; }
    public DateTime? CTPL_SHIPPINGDATEEND { get; set; }
    public DateTime? CV_STOREDATE { get; set; }
    public DateTime? CV_CQSTARTDATE { get; set; }
    public DateTime? CV_CQENDDATE { get; set; }
    public DateTime? CTT_TAXPAYMENTDATE { get; set; }
    public DateTime? CV_CUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? CV_CODATE { get; set; }
    public string? CV_REPAIRREMARK { get; set; }
    public DateTime? CV_DRFULLDOCDATE { get; set; }
    public string? CV_PRODUCTIONYEARACTUAL { get; set; }
    public int TOTAL { get; set; } = 1;
    public int? MYDAYS { get; set; }
    public string? RANGE_DATE { get; set; }
    public decimal UNITPRICE { get; set; }
    public decimal TOTALPRICE { get; set; }
}

public class RptMaster_TonKhoHTCDto
{
    public string? CVModelCode { get; set; }
    public string? CVActualSpec { get; set; }
    public string? CVColorCode { get; set; }
    public string? ModelName { get; set; }
    public string? AC_SpecDescription { get; set; }
    public string? ColorName { get; set; }
    public string? Range_Date { get; set; }
    public decimal TotalPrice { get; set; }
    public int TOTAL { get; set; }
}

// ── 77. RptStatisticHTCStock03 — Thống kê tồn kho HTC theo tuần giao xe ─────

public class RptStatisticHTCStock03SearchFilter
{
    public DateTime? TDate { get; set; }
    public string? ZoneCode { get; set; }
    public string? DeliveryRangeType { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStock03Dto
{
    public string VIN { get; set; } = "";
    public string? CARID { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? STORAGECODECURRENT { get; set; }
    public DateTime? STOREDATE { get; set; }
    public DateTime? CQEXPECTEDDATE { get; set; }
    public DateTime? CQSTARTDATE { get; set; }
    public DateTime? CQENDDATE { get; set; }
    public DateTime? CUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? CODATE { get; set; }
    public string? DOCUMENTSSTATUS { get; set; }
    public string? SOCODE { get; set; }
    public string? GUARANTEENO { get; set; }
    public string? BANKCODE { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public DateTime? DELIVERYOUTDATE { get; set; }
    public DateTime? REFDATE { get; set; }
    public string DELIVERYRANGETYPE { get; set; } = "";
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public decimal TOTAL { get; set; } = 1m;
}

// ── 78. RptStatisticHTCStockOut01 — Báo cáo LXX, xuất kho ───────────────────

public class RptStatisticHTCStockOut01SearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? SOCode { get; set; }
    public DateTime? OSOApprovedDate2From { get; set; }
    public DateTime? OSOApprovedDate2To { get; set; }
    public DateTime? CDODeliveryOutDateFrom { get; set; }
    public DateTime? CDODeliveryOutDateTo { get; set; }
    public DateTime? OSOApprovedDateFrom { get; set; }
    public DateTime? OSOApprovedDateTo { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? CDOApprovedDate2From { get; set; }
    public DateTime? CDOApprovedDate2To { get; set; }
    public DateTime? CDOCreatedDateFrom { get; set; }
    public DateTime? CDOCreatedDateTo { get; set; }
    public DateTime? HTCInvoiceDateFrom { get; set; }
    public DateTime? HTCInvoiceDateTo { get; set; }
    public string? ZoneCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStockOut01_DetailDto
{
    public string CARID { get; set; } = "";
    public string? VIN { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? ENGINENO { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? SOCODE { get; set; }
    public DateTime? OSO_APPROVEDDATE2 { get; set; }
    public DateTime? OSOD_APPROVEDDATE { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public DateTime? CDO_APPROVEDDATE2 { get; set; }
    public DateTime? CDOD_DELIVERYOUTDATE { get; set; }
    public string? CDOD_DELIVERYOUTMONTH { get; set; }
    public string? HTCINVOICECODE { get; set; }
    public DateTime? HTCINVOICEDATE { get; set; }
    public string? HTCINVOICEDATEMONTH { get; set; }
    public string? PRODUCTIONYEAR { get; set; }
    public string? COYEAR { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public string? AREACODE { get; set; }
    public string? GUARANTEENO { get; set; }
    public string? BANKCODE { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public int TOTAL { get; set; } = 1;
}

public class RptStatistic_HTCStockOut01SummaryDto
{
    public string? CVModelCode { get; set; }
    public string? CVSpecCode { get; set; }
    public string? CVSpecDescription { get; set; }
    public string? ActualSpec { get; set; }
    public string? AC_SpecDescription { get; set; }
    public int Total { get; set; }
}

// ── 79. RptStatisticHTCStockOut02 — Báo cáo bán hàng xuất kho theo ngày ────

public class RptStatisticHTCStockOut02SearchFilter
{
    public string? ReportType { get; set; } = "Dealer"; // Dealer | Model
    public string? MonthReport { get; set; }
    public string? LstDealerCode { get; set; }
    public string? LstModelCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

// ── 80. RptStatisticHTCStockOutOnWay — Báo cáo xe trên đường ────────────────

public class RptStatisticHTCStockOutOnWaySearchFilter
{
    public DateTime? TDate { get; set; }
    public string? DealerCode { get; set; }
    public string? TransporterCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStockOutOnWayDto
{
    public string CARID { get; set; } = "";
    public string? DEALERCODE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public string? CCSOCODE { get; set; }
    public string? VIN { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? CVENGINENO { get; set; }
    public string? CVKEYNO { get; set; }
    public string? TYPECB { get; set; }
    public string? LOAITHUNG { get; set; }
    public string? LOAITHUNGTEXT { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public string? CDODSTORAGECODE { get; set; }
    public string? CDODDELIVERYVIN { get; set; }
    public DateTime? CDODDELIVERYSTARTDATE { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public DateTime? CDODDELIVERYEXPECTEDDATE { get; set; }
    public DateTime? CDODTRANSPORTMINUTESEXPECTEDDATE { get; set; }
    public string? TRANSPORTREQNO { get; set; }
    public string? CTRTRANSPORTERCODE { get; set; }
    public string? TRANSPORTERNAME { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? COLOR_VN_COMBINED { get; set; }
    public decimal TOTAL { get; set; } = 1m;
}

// ── 81. RptStatisticPIInStock — Báo cáo Tồn PI ──────────────────────────────

public class RptStatisticPIInStockSearchFilter
{
    public string? ProductMonthFrom { get; set; }
    public string? ProductMonthTo { get; set; }
    public DateTime? DateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_PIInStockDto
{
    public string? CCOCONTRACTNO { get; set; }
    public string? WWOWORKORDERNO { get; set; }
    public string? MODELCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? COLORCODE { get; set; }
    public int SOLUONGPI { get; set; }
    public int SOLUONGDALENTAU { get; set; }
    public int SOLUONGDATOICANG { get; set; }
    public int SOLUONGTONPI { get; set; }
    public string? COLOR_VN_COMBINED { get; set; }
    public string? COLOR_EN_COMBINED { get; set; }
}

public class RptStatistic_PIInStockDetailDto
{
    public string LoaiDuLieu { get; set; } = ""; // PI | DaLenTau | DaToiCang
    public string? CCOCONTRACTNO { get; set; }
    public string? WWOWORKORDERNO { get; set; }
    public string? VIN { get; set; }
    public string? PACKINGLISTNO { get; set; }
    public string? PRODUCTIONMONTH { get; set; }
    public string? MODELCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? COLORCODE { get; set; }
    public int QUANTITY { get; set; }
    public DateTime? SHIPPINGDATESTART { get; set; }
    public DateTime? SHIPPINGDATEEND { get; set; }
}

// ── 82. RptStockAndSalesDealer — So sánh tồn kho và bán hàng đại lý ─────────

public class RptStockAndSalesDealerSearchFilter
{
    public string? Status { get; set; }
    public int? QtyMonth { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_StockAndSalesDealerDto
{
    public string DEALERCODE { get; set; } = "";
    public string? DEALERNAME { get; set; }
    public string MODELCODE { get; set; } = "";
    public string? MODELNAME { get; set; }
    public int QTYTONKHO { get; set; }
    public int QTYSALETOTAL { get; set; }
    public decimal QTYSALEAVG { get; set; }
    public decimal TILE { get; set; }
    public int QTYMONTHCALC { get; set; }
}

// ── 83. RptStockInHTC — Báo cáo tồn kho HTC (theo Model/Màu/Spec) ───────────

public class RptStockInHTCSearchFilter
{
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? SpecCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStockInHTCDto
{
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? COLOR_VN_COMBINED { get; set; }
    public int TOTAL { get; set; }
}

// ── 84. RptTheoDoiKiemTraDatHang — Theo dõi kiểm tra đặt hàng ───────────────

public class RptTheoDoiKiemTraDatHangSearchFilter
{
    public string? YearPlan { get; set; }
    public string? DealerCodeInput { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_TheoDoiKiemTraDatHangDto
{
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public int QtyEOrdN1_Old { get; set; }
    public int OrdN1 { get; set; }
    public int EstN1 { get; set; }
    public int OrdN2 { get; set; }
    public int EstN2 { get; set; }
    public int OrdN3 { get; set; }
    public int EstN3 { get; set; }
    public int OrdN4 { get; set; }
    public int EstN4 { get; set; }
    public int OrdN5 { get; set; }
    public int EstN5 { get; set; }
    public int OrdN6 { get; set; }
    public int EstN6 { get; set; }
    public int OrdN7 { get; set; }
    public int EstN7 { get; set; }
    public int OrdN8 { get; set; }
    public int EstN8 { get; set; }
    public int OrdN9 { get; set; }
    public int EstN9 { get; set; }
    public int OrdN10 { get; set; }
    public int EstN10 { get; set; }
    public int OrdN11 { get; set; }
    public int EstN11 { get; set; }
    public int OrdN12 { get; set; }
    public int EstN12 { get; set; }
    public string DBKtraDH_KHDH_SpecN1 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN2 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN3 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN4 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN5 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN6 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN7 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN8 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN9 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN10 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN11 { get; set; } = "0.0%";
    public string DBKtraDH_KHDH_SpecN12 { get; set; } = "0.0%";
    public int TotalOrd => OrdN1 + OrdN2 + OrdN3 + OrdN4 + OrdN5 + OrdN6 + OrdN7 + OrdN8 + OrdN9 + OrdN10 + OrdN11 + OrdN12;
    public int TotalEst => EstN1 + EstN2 + EstN3 + EstN4 + EstN5 + EstN6 + EstN7 + EstN8 + EstN9 + EstN10 + EstN11 + EstN12;
}

public class Rpt_TheoDoiKiemTraDatHangPlanDto
{
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public decimal Ord_QtyM1 { get; set; }
    public decimal Ord_QtyM2 { get; set; }
    public decimal Ord_QtyM3 { get; set; }
    public decimal Ord_QtyM4 { get; set; }
    public decimal Ord_QtyM5 { get; set; }
    public decimal Ord_QtyM6 { get; set; }
    public decimal Ord_QtyM7 { get; set; }
    public decimal Ord_QtyM8 { get; set; }
    public decimal Ord_QtyM9 { get; set; }
    public decimal Ord_QtyM10 { get; set; }
    public decimal Ord_QtyM11 { get; set; }
    public decimal Ord_QtyM12 { get; set; }
    public decimal Ord_QtyYear { get; set; }
    public decimal Ord_Rate { get; set; }
}

// ── 85. RptTongHopXeDaiLy — Báo cáo tổng hợp tình trạng xe đại lý ──────────

public class RptTongHopXeDaiLySearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? AreaCode { get; set; }
    public string? ZoneCode { get; set; }
    public string? StatusChung { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_SummaryCarAtDealerDto
{
    public string? CCDEALERCODE { get; set; }
    public string? CCDEALERNAME { get; set; }
    public string? MODELCODE { get; set; }
    public string? MCM_MODELNAME { get; set; }
    public string? CV_ACTUALSPEC { get; set; }
    public string? MCS_SPECDESCRIPTION { get; set; }
    public string? COLORCODECOMBINE { get; set; }
    public string? COLORNAMECOMBINE { get; set; }
    public string STATUSCODE { get; set; } = "";
    public string STATUSCHUNG { get; set; } = "";
    public int QTY { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public string? AREACODE { get; set; }
}

public class Rpt_SummaryCarAtDealerDetailDto
{
    public string CARID { get; set; } = "";
    public string? CCDEALERCODE { get; set; }
    public string? CCDEALERNAME { get; set; }
    public string? OSOSOCODE { get; set; }
    public DateTime? OSODAPPROVEDDATE { get; set; }
    public string? MODELCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? CVVIN { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public decimal PMGDGUARANTEEVALUE { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public string STATUSCODE { get; set; } = "";
    public string STATUSCHUNG { get; set; } = "";
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public int TOTAL { get; set; } = 1;
}

// ── 86. RptTonHoSoNganHang — Báo cáo tồn hồ sơ ở Ngân hàng ──────────────────

public class RptTonHoSoNganHangSearchFilter
{
    public DateTime? TDate_To { get; set; }
    public string? MortageBankCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_TonHoSoNganHangDto
{
    public string MortageBankCode { get; set; } = "Blank";
    public string BankName { get; set; } = "Blank";
    public int SLTuoiHoSo { get; set; }
    public decimal GTTuoiHoSo { get; set; }
    public int SLTuoiHoSo_0_90 { get; set; }
    public decimal GTTuoiHoSo_0_90 { get; set; }
    public int SLTuoiHoSo_91_180 { get; set; }
    public decimal GTTuoiHoSo_91_180 { get; set; }
    public int SLTuoiHoSo_181_270 { get; set; }
    public decimal GTTuoiHoSo_181_270 { get; set; }
    public int SLTuoiHoSo_271_360 { get; set; }
    public decimal GTTuoiHoSo_271_360 { get; set; }
    public int SLTuoiHoSo_360 { get; set; }
    public decimal GTTuoiHoSo_360 { get; set; }
}

public class Rpt_TonHoSoNganHang_ChiTietDto
{
    public string VIN { get; set; } = "";
    public string? EngineNo { get; set; }
    public string? ActualSpec { get; set; }
    public string? AC_SpecDescription { get; set; }
    public string? CQNo { get; set; }
    public string? CONo { get; set; }
    public DateTime? CODate { get; set; }
    public string? DeclarationNo { get; set; }
    public string? DealerContractNo { get; set; }
    public string? LCNo { get; set; }
    public DateTime? DRFullDocDate { get; set; }
    public string? DocumentsStatus { get; set; }
    public string? SpecCode { get; set; }
    public int? TuoiHoSo { get; set; }
    public string MortageBankCode { get; set; } = "Blank";
    public string BankName { get; set; } = "Blank";
    public int TuoiTonHS { get; set; }
    public DateTime? MortageStartDate { get; set; }
    public string? InvoiceNoFactory { get; set; }
    public string? HTCInvoiceNo { get; set; }
    public string? TCGInvoiceNo { get; set; }
    public decimal UnitPrice { get; set; }
    public int SLTuoiHoSo_0_90 { get; set; }
    public int SLTuoiHoSo_91_180 { get; set; }
    public int SLTuoiHoSo_181_270 { get; set; }
    public int SLTuoiHoSo_271_360 { get; set; }
    public int SLTuoiHoSo_360 { get; set; }
    public decimal GTTuoiHoSo_0_90 { get; set; }
    public decimal GTTuoiHoSo_91_180 { get; set; }
    public decimal GTTuoiHoSo_181_270 { get; set; }
    public decimal GTTuoiHoSo_271_360 { get; set; }
    public decimal GTTuoiHoSo_360 { get; set; }
}

// ── 87. RptUpdSalesManByDelear — Báo cáo theo dõi cập nhật nhân viên ──────────

public class RptUpdSalesManByDelearSearchFilter
{
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_UpdSalesManByDealerDto
{
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? SMCode { get; set; }
    public DateTime? LastestUpdDateTime { get; set; }
}

// ── 88. RptWOOrderAndSchedule01 — Tổng hợp tình trạng hàng hóa (WO & Schedule) ─

public class RptWOOrderAndSchedule01SearchFilter
{
    public string? SOType { get; set; }
    public string? IsSpecCode { get; set; }
    public string? IsColorCode { get; set; }
    public string? IsColorExtName { get; set; }
    public string? IsColorIntName { get; set; }
    public string? FlagDataWH { get; set; }
    public string? CheckC0 { get; set; }
    public string? CheckC1 { get; set; }
    public string? CheckC100 { get; set; }
    public string? CheckChuaXN { get; set; }
    public string? CheckXeTonKho { get; set; }
    public string? CheckXeOCang { get; set; }
    public string? CheckXeDangShip { get; set; }
    public string? CheckXeSXXong { get; set; }
    public string? CheckXeCoLSX { get; set; }
    public string? CheckXeChuaCoLSX { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptWO_OrderAndSchedule_01Dto
{
    public string? MCS_MODELCODE { get; set; }
    public string? MCS_SPECCODE { get; set; }
    public string MCS_SPECDESCRIPTION { get; set; } = "";
    public string? MCC_COLORCODE { get; set; }
    public string? MCC_COLOREXTNAMEVN { get; set; }
    public string? MCC_COLORINTNAMEVN { get; set; }
    public int PMPD_DUTYCOMPLETED_C0 { get; set; }
    public int PMPD_DUTYCOMPLETED_C1 { get; set; }
    public int PMPD_DUTYCOMPLETED_C100 { get; set; }
    public int PMPD_DUTYCOMPLETED_CA { get; set; }
    public int OSOD_REQUESTEDQTY { get; set; }
    public int CVINSTOCK_QTY { get; set; }
    public int CVATPORT_QTY { get; set; }
    public int CVONSHIP_QTY { get; set; }
    public int WOSCHD_QTYORDER { get; set; }
    public int WOSCHD_QTYPRODUCT { get; set; }
    public int WOSCHD_QTYVIN { get; set; }
    public int WOSCHD_QTYFRAMING { get; set; }
    public int WOSCHD_QTYREMAIN { get; set; }
    public int WOSCHD_QTYPLAN { get; set; }
    public int WOSCHD_QTYREMAINORDER { get; set; }
    public int TOTAL1 { get; set; }
    public int TOTAL2 { get; set; }
    public int CHENHLECH { get; set; }
}

// ── 89. RptXuatHoSo — Báo cáo Xuất hồ sơ ─────────────────────────────────────

public class RptXuatHoSoSearchFilter
{
    public DateTime? TDate_From { get; set; }
    public DateTime? TDate_To { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_XuatHoSoDto
{
    public string TypeReport { get; set; } = "";
    public string TextReport { get; set; } = "";
    public int SoLuong { get; set; }
    public decimal GiaTri { get; set; }
}

public class Rpt_XuatHoSo_ChiTietDto
{
    public string VIN { get; set; } = "";
    public string TypeReport { get; set; } = "";
    public string TextReport { get; set; } = "";
    public string? DRListCode { get; set; }
    public string? DRDtlStatus { get; set; }
    public string? EngineNo { get; set; }
    public string? CQNo { get; set; }
    public string? AC_SpecDescription { get; set; }
    public string? CONo { get; set; }
    public string? DeclarationNo { get; set; }
    public string? DealerContractNo { get; set; }
    public string? LCNo { get; set; }
    public DateTime? DRFullDocDate { get; set; }
    public string? DocumentsStatus { get; set; }
    public string? SpecCode { get; set; }
    public string? ActualSpec { get; set; }
    public decimal UnitPrice { get; set; }
    public string? MortageBankCode { get; set; }
    public DateTime? MortageStartDate { get; set; }
    public string? DealerCode { get; set; }
    public decimal UnitPriceActual { get; set; }
    public DateTime? MortageEndDate { get; set; }
    public string? InvoiceNoFactory { get; set; }
    public string? TCGInvoiceNo { get; set; }
    public string? HTCInvoiceNo { get; set; }
}
