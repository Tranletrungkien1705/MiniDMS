namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// DTOs & Search Filters cho 15 Báo cáo Rpt* (#60..#74) — MiniDMS Turbo-B Wave 5
// Port 1:1 từ 2023.3.DMS.Sales (idn.DMSSales.Common\Models\DMSSales)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave5Errors
{
    // 100% hằng số đối chiếu từng ký tự từ 12.Dev.Common\idn.DMSSales.Constants\Error.*.cs
    public const string RptSellCustomerDealer_ForSale_Mst_InvalidTDateFrom = "ErridNDMSSales.RptSellCustomerDealer_ForSale_Mst_InvalidTDateFrom";
    public const string RptSellCustomerDealer_ForSale_Mst_InvalidTDateTo = "ErridNDMSSales.RptSellCustomerDealer_ForSale_Mst_InvalidTDateTo";
    public const string RptSellCustomerDealer_ForSale_Mst_Get = "ErridNDMSSales.RptSellCustomerDealer_ForSale_Mst_Get";
    public const string RptShare_HTCStock03_InvalidInput = "ErridNDMSSales.RptShare_HTCStock03_InvalidInput";
    public const string RptShare_HTCStock03_Get = "ErridNDMSSales.RptShare_HTCStock03_Get";
    public const string Rpt_SMCertificate_Get = "ErridNDMSSales.Rpt_SMCertificate_Get";
    public const string Rpt_SPL_SPSupportRetail_InvalidDateInput = "ErridNDMSSales.Rpt_SPL_SPSupportRetail_InvalidDateInput";
    public const string Rpt_SPL_SPSupportRetail = "ErridNDMSSales.Rpt_SPL_SPSupportRetail";
    public const string RptStatistic_DealerStock_21_InvalidInput = "ErridNDMSSales.RptStatistic_DealerStock_21_InvalidInput";
    public const string RptStatistic_DealerStock_21_MstX_InvalidInput = "ErridNDMSSales.RptStatistic_DealerStock_21_MstX_InvalidInput";
    public const string RptStatistic_DealerStock_21X_InvalidInput = "ErridNDMSSales.RptStatistic_DealerStock_21X_InvalidInput";
    public const string RptStatistic_DealerStock_21_Mst = "ErridNDMSSales.RptStatistic_DealerStock_21_Mst";
    public const string RptStatistic_DealerStock_ForSale_Mst_InvalidTDateFrom = "ErridNDMSSales.RptStatistic_DealerStock_ForSale_Mst_InvalidTDateFrom";
    public const string RptStatistic_DealerStock_ForSale_Mst_InvalidTDateTo = "ErridNDMSSales.RptStatistic_DealerStock_ForSale_Mst_InvalidTDateTo";
    public const string RptStatistic_DealerStock_ForSale_Mst_InvalidInput = "ErridNDMSSales.RptStatistic_DealerStock_ForSale_Mst_InvalidInput";
    public const string RptStatistic_DealerStock_ForSale_Mst_Get = "ErridNDMSSales.RptStatistic_DealerStock_ForSale_Mst_Get";
    public const string Rpt_Statistic_DMS40CarDeliveryOrder_HQ = "ErridNDMSSales.Rpt_Statistic_DMS40CarDeliveryOrder_HQ";
    public const string RptStatistic_GrpDealer01_InvalidGroupByList = "ErridNDMSSales.RptStatistic_GrpDealer01_InvalidGroupByList";
    public const string RptStatistic_GrpDealer01_HQ = "ErridNDMSSales.RptStatistic_GrpDealer01_HQ";
    public const string RptStatistic_GrpDealer02 = "ErridNDMSSales.RptStatistic_GrpDealer02";
    public const string RptStatistic_GrpDealer03 = "ErridNDMSSales.RptStatistic_GrpDealer03";
    public const string RptStatistic_GrpDealerInStock02_InvalidInput = "ErridNDMSSales.RptStatistic_GrpDealerInStock02_InvalidInput";
    public const string RptStatistic_GrpDealerInStock02_HQ = "ErridNDMSSales.RptStatistic_GrpDealerInStock02_HQ";
    public const string RptStatistic_HTCBackOrder_Dealer_01_InvalidGroupByList = "ErridNDMSSales.RptStatistic_HTCBackOrder_Dealer_01_InvalidGroupByList";
    public const string RptStatistic_HTCBackOrder_Dealer_01_Get = "ErridNDMSSales.RptStatistic_HTCBackOrder_Dealer_01_Get";
    public const string RptStatistic_HTCBackOrder_SpecCode_01_InvalidInput = "ErridNDMSSales.RptStatistic_HTCBackOrder_SpecCode_01_InvalidInput";
    public const string RptStatistic_HTCBackOrder_SpecCode_01_Get = "ErridNDMSSales.RptStatistic_HTCBackOrder_SpecCode_01_Get";
    public const string RptStatistic_HTC_CarDocReq = "ErridNDMSSales.RptStatistic_HTC_CarDocReq";
    public const string RptStatistic_HTCStock01_InvalidInput = "ErridNDMSSales.RptStatistic_HTCStock01_InvalidInput";
    public const string RptStatistic_HTCStock01_Get = "ErridNDMSSales.RptStatistic_HTCStock01_Get";
}

// ── 60. RptSellCustomerDealerForSaleMst — Báo cáo bán lẻ ĐL ─────────────────

public class RptSellCustomerDealerForSaleMstSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptSellCustomerDealer_ForSale_MstDto
{
    public string CARID { get; set; } = "";
    public string? CVMODELCODE { get; set; }
    public string? NEXTDLSDDEALERCODEOWNER { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? COLOR_VN_COMBINED { get; set; }
    public string? DLSDDEALERCODEOWNER { get; set; }
    public string? DEALERNAME { get; set; }
    public string? DLSDDEALERCODESOURCE { get; set; }
    public string? NEXTDLSDDLSDDEALNO { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string MYSTATUS { get; set; } = "SELLCUSTOMER";
    public string? VIN { get; set; }
    public int TT_CARID { get; set; } = 1;
    public DateTime? CVCUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? DUTYCOMPLETEDDATE { get; set; }
    public DateTime? TOTALCOMPLETEDDATE { get; set; }
    public DateTime? CMP1_PAYMENTENDDATE_CBU30_CKD15 { get; set; }
    public DateTime? COCONLY_COMPLETEDDATE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CVCOLORCODE1 { get; set; }
    public string? CVMODELCODE1 { get; set; }
    public string? DLSDPRONVINCENAMEBUYER { get; set; }
    public string? DLSDDEALERNAMEOWNER { get; set; }
    public string? PRODUCTIONMONTH { get; set; }
    public string? PRODUCTIONYEAR { get; set; }
    public string? SOCODE { get; set; }
    public DateTime? OSODAPPROVEDDATE { get; set; }
    public string? SALESTYPENAMEVN { get; set; }
    public string? NEXTDLSDDDELIVERYMONTH { get; set; }
    public decimal? DCD_UNITPRICE { get; set; }
    public string? AREACODECUS { get; set; }
    public string? AREANAMECUS { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public DateTime? CODATE { get; set; }
    public string? COYEAR { get; set; }
    public string? SMCODE { get; set; }
    public string? SMNAME { get; set; }
    public DateTime? DDDDELIVERYDATE { get; set; }
    public DateTime? DD2DEALDATE { get; set; }
    public DateTime? DCCREATEDDATE { get; set; }
}

// ── 61. RptShareHTCStock03 — Thông tin kế hoạch giao xe (chia sẻ 2 tuần) ─────

public class RptShareHTCStock03SearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? DeliveryRangeType { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptShare_HTCStock03Dto
{
    public string CARID { get; set; } = "";
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? VIN { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? TYPECB { get; set; }
    public string? LOAITHUNG { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? PRODUCTIONYEARACTUAL { get; set; }
    public string? LOAITHUNGTEXT { get; set; }
    public string? DEALERCODE { get; set; }
    public string? FLAGDIRECT { get; set; }
    public string? CVSPECDESCRIPTION { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVCOLOREXTTYPE { get; set; }
    public string? CVCOLOREXTCODE { get; set; }
    public string? CVCOLOREXTNAME { get; set; }
    public string? CVCOLOREXTNAMEVN { get; set; }
    public string? CVCOLORINTCODE { get; set; }
    public string? CVCOLORINTNAME { get; set; }
    public string? CVCOLORINTNAMEVN { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? SOCODE { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public DateTime? REFDATE { get; set; }
    public string DELIVERYRANGETYPE { get; set; } = "";
    public decimal DEPOSITAMOUNTTOTAL { get; set; }
    public decimal DUTYCOMPLETEDPERCENT { get; set; }
    public decimal DUTYCOMPLETEDPERCENT_AF { get; set; }
    public decimal GRT_PERCENT { get; set; }
    public decimal PAYMENT_DEPOSIT_PERCENT { get; set; }
    public int DUTYDAYS { get; set; }
    public string? FLAGAUTOLXX { get; set; }
    public decimal TOTAL { get; set; } = 1m;
    public decimal TOTAL1 { get; set; } = 1m;
    public string? COUPLE_COLOR_CODE { get; set; }
}

// ── 62. RptSMCertificate — Báo cáo chứng chỉ TVBH / nhân viên đại lý ────────

public class RptSMCertificateSearchFilter
{
    public string? DealerCode { get; set; }
    public string? HRMonth { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_SMCertificateDto
{
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? HRMonth { get; set; }
    public string SMType { get; set; } = "";
    public int TotalQtySM { get; set; }
    public int TotalQtySMOtherNone { get; set; }
    public int Rate { get; set; }
}

// ── 63. RptSPLSPSupportRetail — Báo cáo Chính sách hỗ trợ bán lẻ ─────────────

public class RptSPLSPSupportRetailSearchFilter
{
    public string? DealerCodeConditionList { get; set; }
    public string? SPSRCodeConditionList { get; set; }
    public DateTime? TDate_From { get; set; }
    public DateTime? TDate_To { get; set; }
    public DateTime? HTCDatePayment_From { get; set; }
    public DateTime? HTCDatePayment_To { get; set; }
    public string? SPNo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_SPL_SPSupportRetailDto
{
    public string DealerCode { get; set; } = "";
    public decimal TOTAL { get; set; } = 1m;
    public string SPSRCode { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDesc { get; set; }
    public decimal AmountSupport { get; set; }
    public string? SPNo { get; set; }
    public string VIN { get; set; } = "";
    public DateTime? DateSupport { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public DateTime? Approved_Date { get; set; }
    public string? Remark { get; set; }
    public string? FormBusinessSupportName { get; set; }
    public string? SPSRType { get; set; }
    public string? AreaName { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? PRDiscountNo { get; set; }
    public DateTime? DealDate { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? Appr2Date { get; set; }
    public string? ProductionMonth { get; set; }
    public string? SMName { get; set; }
    public DateTime? HTCDatePayment { get; set; }
}

// ── 64. RptStatisticDealerStock21 — Tổng hợp trạng thái xe tại ĐL ────────────

public class RptStatisticDealerStock21SearchFilter
{
    public DateTime? Date_From { get; set; }
    public DateTime? Date_To { get; set; }
    public string? ZoneCode { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_DealerStock_21_MstDto
{
    public string CarID { get; set; } = "";
    public string? CVMODELCODE { get; set; }
    public string? NEXTDLSDDEALERCODEOWNER { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? COLOR_VN_COMBINED { get; set; }
    public string? DLSDDEALERCODEOWNER { get; set; }
    public string? DLSDDEALERCODESOURCE { get; set; }
    public string? NEXTDLSDDLSDDEALNO { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string MyStatus { get; set; } = "";
    public string STATUSVALUE { get; set; } = "";
    public string? VIN { get; set; }
    public int TT_CARID { get; set; } = 1;
    public DateTime? CVCUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? DUTYCOMPLETEDDATE { get; set; }
    public DateTime? TOTALCOMPLETEDDATE { get; set; }
    public DateTime? CMP1_PAYMENTENDDATE_CBU30_CKD15 { get; set; }
    public DateTime? COCONLY_COMPLETEDDATE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? ZoneCode { get; set; }
    public string? ZoneName { get; set; }
    public string? CTRCARID { get; set; }
    public string? OS_HDDT_INVOICECODE { get; set; }
    public string? OS_HDDT_INVOICELINK { get; set; }
}

public class RptStatistic_DealerStock_21DetailDto : RptStatistic_DealerStock_21_MstDto
{
    public string? DEALNO { get; set; }
    public string? PLATENO { get; set; }
    public DateTime? DELIVERYDATE { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public string? DEALERCODEFIRSTOWNER { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public string? DLSDSALESTYPE { get; set; }
    public DateTime? DLSDDEALDATE { get; set; }
    public string? DLSDFLAGINITDEAL { get; set; }
    public string? DCDLRCONTRACTNO { get; set; }
    public string? DSMSMCODE { get; set; }
    public string? DSMSMNAME { get; set; }
    public DateTime? NEXTDLSDDDELIVERYDATE { get; set; }
    public decimal? CMP1_AMOUNTACCUM_CBU30_CKD15 { get; set; }
    public decimal PMPDAMOUNTTOTAL { get; set; }
}

// ── 65. RptStatisticDealerStockForSaleMst — Phân tích bán hàng & tồn kho ĐL ──

public class RptStatisticDealerStockForSaleMstSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? ZoneCode { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_DealerStock_ForSale_MstDto
{
    public string CARID { get; set; } = "";
    public string? CVMODELCODE { get; set; }
    public string? NEXTDLSDDEALERCODEOWNER { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? COLOR_VN_COMBINED { get; set; }
    public string? DLSDDEALERCODEOWNER { get; set; }
    public string? DEALERNAME { get; set; }
    public string? DLSDDEALERCODESOURCE { get; set; }
    public string? NEXTDLSDDLSDDEALNO { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string MYSTATUS { get; set; } = "";
    public string STATUSVALUE { get; set; } = "";
    public string? VIN { get; set; }
    public int TT_CARID { get; set; } = 1;
    public DateTime? CVCUSTOMSCLEARANCEDATE { get; set; }
    public DateTime? DUTYCOMPLETEDDATE { get; set; }
    public DateTime? TOTALCOMPLETEDDATE { get; set; }
    public DateTime? CMP1_PAYMENTENDDATE_CBU30_CKD15 { get; set; }
    public DateTime? COCONLY_COMPLETEDDATE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? DLSDPRONVINCENAMEBUYER { get; set; }
    public string? DLSDDEALERNAMEOWNER { get; set; }
    public string? PRODUCTIONMONTH { get; set; }
    public string? PRODUCTIONYEAR { get; set; }
    public string? SOCODE { get; set; }
    public DateTime? OSODAPPROVEDDATE { get; set; }
    public string? SALESTYPENAMEVN { get; set; }
    public string? NEXTDLSDDDELIVERYMONTH { get; set; }
    public decimal? DCD_UNITPRICE { get; set; }
    public string? AREACODECUS { get; set; }
    public string? AREANAMECUS { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public DateTime? CODATE { get; set; }
    public string? COYEAR { get; set; }
    public string? SMCODE { get; set; }
    public string? SMNAME { get; set; }
    public string? SMHYUNDAICODE { get; set; }
    public string? DDDDELIVERYDATE { get; set; }
    public DateTime? DD2DEALDATE { get; set; }
    public DateTime? DCCREATEDDATE { get; set; }
    public string? DISTRICTNAME { get; set; }
    public decimal? PRICENEW { get; set; }
    public decimal? UNITPRICEACTUAL { get; set; }
    public decimal? RATEPRICE { get; set; }
    public string? FLAGTESTCAR { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
}

// ── 66. RptStatisticDMS40CarDeliveryOrder — Xe đủ ĐK tạo LXX đang ĐC nội bộ ───

public class RptStatisticDMS40CarDeliveryOrderSearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? Vin { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_Statistic_DMS40CarDeliveryOrderDto
{
    public int Index { get; set; }
    public string CarId { get; set; } = "";
    public string? SOCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? DealerCode { get; set; }
    public decimal UnitPriceInit { get; set; }
    public decimal UnitPriceActual { get; set; }
    public string? PaymentStatus { get; set; }
    public string? DeliveryStatus { get; set; }
    public string? FlagActive { get; set; }
    public string? VIN { get; set; }
    public string? DlrCtrNo { get; set; }
    public string? FlagisHTC { get; set; }
    public string? cv_VIN { get; set; }
    public string? mcm_ModelName { get; set; }
    public string? mcs_SpecDescription { get; set; }
    public string? mcc_ColorName { get; set; }
    public DateTime? CQStartDate { get; set; }
    public DateTime? TaxPaymentDate { get; set; }
    public decimal DutyCompletedAmount_AF { get; set; }
    public decimal PMPDAmountTotal { get; set; }
    public DateTime? CarDueDate { get; set; }
    public string? ssr_StorageRearrangeNo { get; set; }
    public DateTime? ssr_CreatedDate { get; set; }
    public DateTime? sdm_DlvStartDate { get; set; }
    public double PMT_PERCENT { get; set; }
    public double DUTYCOMPLETEPERCENT_AF { get; set; }
}

// ── 67. RptStatisticGrpDealer01 — Bán hàng và tồn kho ĐL nội bộ ─────────────

public class RptStatisticGrpDealer01SearchFilter
{
    public string? GroupByList { get; set; }
    public string? ZoneCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_GrpDealer01Dto
{
    public string MDDEALERCODE { get; set; } = "";
    public string? MDDEALERNAME { get; set; }
    public string? DEALERCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public int TT_DATE { get; set; }
    public int TT_MONTH { get; set; }
    public int TT_YEAR { get; set; }
    public int TT_STOCK { get; set; }
}

// ── 68. RptStatisticGrpDealer02 — Thống kê nhóm ĐL - Doanh số ───────────────

public class RptStatisticGrpDealer02SearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_GrpDealer02Dto
{
    public string MDDEALERCODE { get; set; } = "";
    public string? MDDEALERNAME { get; set; }
    public string? CARID { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? VIN { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? CVSPECDESCRIPTION { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? SOCODE { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public DateTime? DELIVERYOUTDATE { get; set; }
    public DateTime? DELIVERYENDDATE { get; set; }
    public string? DLSDDDEALNO { get; set; }
    public DateTime? DLSDDDELIVERYDATE { get; set; }
    public string? DLSDDDELIVERYSTATUS { get; set; }
    public int TT_CARID { get; set; }
}

// ── 69. RptStatisticGrpDealer03 — Tồn kho chi tiết ĐL nội bộ ─────────────────

public class RptStatisticGrpDealer03SearchFilter
{
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_GrpDealer03Dto : RptStatistic_GrpDealer02Dto
{
}

// ── 70. RptStatisticGrpDealerInStock02 — Thống kê tồn kho nhóm ĐL (02) ────────

public class RptStatisticGrpDealerInStock02SearchFilter
{
    public string? DealerCode { get; set; }
    public string? StatusChung { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_GrpDealerInStock02Dto
{
    public string CCDealerCode { get; set; } = "";
    public string? CCDealerName { get; set; }
    public string CarId { get; set; } = "";
    public DateTime? OSODApprovedDate { get; set; }
    public string? OSODApprovedMonth { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ModelName { get; set; }
    public string? CVColorExtCode { get; set; }
    public string? CVColorExtNameVN { get; set; }
    public string? CVColorIntCode { get; set; }
    public string? CVColorIntNameVN { get; set; }
    public decimal UnitPriceActual { get; set; }
    public DateTime? CDODDeliveryOutDate { get; set; }
    public DateTime? CDODDeliveryEndDate { get; set; }
    public string STATUSCHUNG { get; set; } = "";
    public string? CVProdtMonth { get; set; }
    public string? CVProdtYear { get; set; }
    public string? DutyCompletedPercent_Range { get; set; }
    public string? OSOSOCode { get; set; }
    public string? MCSSpecDescription { get; set; }
    public string? DutyDaysDeliveryEndDate_Range { get; set; }
    public string? DELIVERYRANGETYPE { get; set; }
    public decimal PMGDGuaranteeValue { get; set; }
    public decimal PMPDAMOUNTTOTAL_DEPOSIT { get; set; }
    public decimal TOTAL { get; set; } = 1m;
    public string? AreaCodeDealer { get; set; }
    public string? AreaNameDealer { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public DateTime? CVCODate { get; set; }
    public string? COYear { get; set; }
    public string? dosor_OrderMonth { get; set; }
    public string? CCFlagMapVIN { get; set; }
}

// ── 71 & 72. RptStatisticHTCBackOrderDealer01 & SpecCode01 ───────────────────

public class RptStatisticHTCBackOrderDealer01SearchFilter
{
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatisticHTCBackOrderSpecCode01SearchFilter
{
    public string? SpecCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCBackOrder_Dealer_01Dto
{
    public string CCDealerCode { get; set; } = "";
    public string? CCDealerName { get; set; }
    public int DutyCompletedPercent_000 { get; set; }
    public int DutyCompletedPercent_099 { get; set; }
    public int DutyCompletedPercent_100 { get; set; }
    public int DutyCompletedPercent_099X { get; set; }
    public int DutyCompletedPercent_100X { get; set; }
    public int DutyCompletedPercent_100_00_15 { get; set; }
    public int DutyCompletedPercent_100_16_30 { get; set; }
    public int DutyCompletedPercent_100_31_45 { get; set; }
    public int DutyCompletedPercent_100_46_60 { get; set; }
    public int DutyCompletedPercent_100_61_zz { get; set; }
    public int DutyCompletedPercent_099_00_15 { get; set; }
    public int DutyCompletedPercent_099_16_30 { get; set; }
    public int DutyCompletedPercent_099_31_45 { get; set; }
    public int DutyCompletedPercent_099_46_60 { get; set; }
    public int DutyCompletedPercent_099_61_zz { get; set; }
}

public class RptStatistic_HTCBackOrder_SpecCode_01Dto
{
    public string MCSSpecCode { get; set; } = "";
    public string? MCSSpecDescription { get; set; }
    public int DutyCompletedPercent_000 { get; set; }
    public int DutyCompletedPercent_099 { get; set; }
    public int DutyCompletedPercent_100 { get; set; }
    public int DutyCompletedPercent_099X { get; set; }
    public int DutyCompletedPercent_100X { get; set; }
    public int DutyCompletedPercent_100_00_15 { get; set; }
    public int DutyCompletedPercent_100_16_30 { get; set; }
    public int DutyCompletedPercent_100_31_45 { get; set; }
    public int DutyCompletedPercent_100_46_60 { get; set; }
    public int DutyCompletedPercent_100_61_zz { get; set; }
    public int DutyCompletedPercent_099_00_15 { get; set; }
    public int DutyCompletedPercent_099_16_30 { get; set; }
    public int DutyCompletedPercent_099_31_45 { get; set; }
    public int DutyCompletedPercent_099_46_60 { get; set; }
    public int DutyCompletedPercent_099_61_zz { get; set; }
}

public class RptStatistic_HTCBackOrderDetailDto
{
    public string CarId { get; set; } = "";
    public string? SOCode { get; set; }
    public string? CCDealerCode { get; set; }
    public string? CCDealerName { get; set; }
    public string? ModelCode { get; set; }
    public string? MCSSpecCode { get; set; }
    public string? MCSSpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? VIN { get; set; }
    public decimal UnitPriceActual { get; set; }
    public decimal PMPDAmountTotal { get; set; }
    public decimal PMGDGuaranteeValue { get; set; }
    public string? PMGDGuaranteeNo { get; set; }
    public string? PMGBankGuaranteeNo { get; set; }
    public string? PMGBankCode { get; set; }
    public DateTime? OSODApprovedDate { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public DateTime? CVCQStartDate { get; set; }
    public DateTime? CVCQExpectedDate { get; set; }
    public DateTime? RefDate { get; set; }
    public string DeliveryRangeType { get; set; } = "";
    public int DutyDays { get; set; }
    public decimal DutyCompletedPercent { get; set; }
    public string DutyCompletedPercent_Range { get; set; } = "";
    public string DutyDays_Range { get; set; } = "";
    public decimal TOTAL { get; set; } = 1m;
}

// ── 73. RptStatisticHTCCarDocReq — Thống kê Đề nghị giấy tờ xe HTC ───────────

public class RptStatisticHTCCarDocReqSearchFilter
{
    public string? DealerCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTC_CarDocReqDto
{
    public string CCDealerCode { get; set; } = "";
    public string? CCDealerName { get; set; }
    public string? MCSSpecCode { get; set; }
    public string? MCSSpecDescription { get; set; }
    public string DRListCode { get; set; } = "";
    public string? DeclarationNo { get; set; }
    public string? PMGBankGuaranteeNo { get; set; }
    public string CCCarId { get; set; } = "";
    public string CVVIN { get; set; } = "";
    public DateTime? MortageEndDate { get; set; }
    public string? DRDtlStatus { get; set; }
    public decimal DutyCompletedPercent { get; set; }
    public int DutyDays { get; set; }
    public DateTime? OSODApprovedDate { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public string DeliveryRangeType { get; set; } = "";
    public string DutyDays_Range { get; set; } = "";
    public DateTime? RefDate { get; set; }
    public string DutyCompletedPercent_Range { get; set; } = "";
    public decimal Total { get; set; } = 1m;
    public string? SoCode { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public int DutyCompletedPercent_000 { get; set; }
    public int DutyCompletedPercent_099 { get; set; }
    public int DutyCompletedPercent_100 { get; set; }
    public int DutyCompletedPercent_099X { get; set; }
    public int DutyCompletedPercent_100X { get; set; }
    public int DutyCompletedPercent_100_00_15 { get; set; }
    public int DutyCompletedPercent_100_16_30 { get; set; }
    public int DutyCompletedPercent_100_31_45 { get; set; }
    public int DutyCompletedPercent_100_46_60 { get; set; }
    public int DutyCompletedPercent_100_61_zz { get; set; }
    public int DutyCompletedPercent_099_00_15 { get; set; }
    public int DutyCompletedPercent_099_16_30 { get; set; }
    public int DutyCompletedPercent_099_31_45 { get; set; }
    public int DutyCompletedPercent_099_46_60 { get; set; }
    public int DutyCompletedPercent_099_61_zz { get; set; }
}

// ── 74. RptStatisticHTCStock01 — Tồn kho HTC theo tuổi tồn ──────────────────

public class RptStatisticHTCStock01SearchFilter
{
    public DateTime? TDate { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStock01Dto
{
    public string? CVMODELCODE { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVSPECDESCRIPTION { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public int TOTAL_ALL { get; set; }
    public int TOTAL_MAPVINNOTLXX { get; set; }
    public int TOTAL_LXXNOTXKHO { get; set; }
    public int TOTAL_NOTMAPVIN { get; set; }
    public int TOTAL_MAPVINNOTLXX_0_14 { get; set; }
    public int TOTAL_LXXNOTXKHO_0_14 { get; set; }
    public int TOTAL_NOTMAPVIN_0_14 { get; set; }
    public int TOTAL_MAPVINNOTLXX_15_30 { get; set; }
    public int TOTAL_LXXNOTXKHO_15_30 { get; set; }
    public int TOTAL_NOTMAPVIN_15_30 { get; set; }
    public int TOTAL_MAPVINNOTLXX_31_90 { get; set; }
    public int TOTAL_LXXNOTXKHO_31_90 { get; set; }
    public int TOTAL_NOTMAPVIN_31_90 { get; set; }
    public int TOTAL_MAPVINNOTLXX_91_180 { get; set; }
    public int TOTAL_LXXNOTXKHO_91_180 { get; set; }
    public int TOTAL_NOTMAPVIN_91_180 { get; set; }
    public int TOTAL_MAPVINNOTLXX_181_360 { get; set; }
    public int TOTAL_LXXNOTXKHO_181_360 { get; set; }
    public int TOTAL_NOTMAPVIN_181_360 { get; set; }
    public int TOTAL_MAPVINNOTLXX_361_365000 { get; set; }
    public int TOTAL_LXXNOTXKHO_361_365000 { get; set; }
    public int TOTAL_NOTMAPVIN_361_365000 { get; set; }
}

public class RptStatistic_HTCStock01DetailDto
{
    public string VIN { get; set; } = "";
    public string? CARID { get; set; }
    public string? DEALERCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVMODELNAME { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVSPECDESCRIPTION { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? STORAGECODECURRENT { get; set; }
    public DateTime? STOREDATE { get; set; }
    public string? SOCODE { get; set; }
    public string? DECLARATIONNO { get; set; }
    public string? GUARANTEENO { get; set; }
    public string? BANKCODE { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public DateTime? DELIVERYOUTDATE { get; set; }
    public int? MYDAYS { get; set; }
    public int TOTAL_ALL { get; set; } = 1;
    public int TOTAL_MAPVINNOTLXX { get; set; }
    public int TOTAL_LXXNOTXKHO { get; set; }
    public int TOTAL_NOTMAPVIN { get; set; }
}
