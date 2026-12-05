namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// DTOs & Search Filters cho 15 Báo cáo Rpt* tiếp theo — MiniDMS Turbo-B Wave 2
// Port 1:1 từ 2023.3.DMS.Sales (idn.DMSSales.Common\Models\DMSSales)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave2Errors
{
    // 100% hằng số đối chiếu từng ký tự từ 12.Dev.Common\idn.DMSSales.Constants\Error.*.cs
    public const string RptDlrContractInstock_InvalidCreateDate = "ErridNDMSSales.RptPivot_DlrContractGet_InvalidInputCreateDate";
    public const string RptDlrContractInstock_InvalidBeginDate = "ErridNDMSSales.RptPivot_DlrContractGet_InvalidInputBeginDate";
    public const string RptDlrContractInstock_BeginAfterCreate = "ErridNDMSSales.RptPivot_DlrContractGet_BeginDateAfterCreateDateFrom";
    public const string RptDLSDealDetailLoanBank_InvalidInput = "ErridNDMSSales.Rpt_DLSDealDetailLoanEUBankMarketSum_01_InvalidInput";
    public const string RptDLSDealLoanBank_InvalidInput = "ErridNDMSSales.Rpt_DLSDealLoanEUBankMarketSum_01_InvalidInput";
    public const string RptDMS40OrdSalesOrderRoot_Error = "ErridNDMSSales.Rpt_DMS40_Ord_SalesOrderRoot";
    public const string RptDuBaoDatHang5THTMV_Get = "ErridNDMSSales.Rpt_DuBaoDatHang5THTMV_Get";
    public const string RptDuBaoDatHang5THTMV_UpdateMulti = "ErridNDMSSales.Rpt_DuBaoDatHang5THTMV_UpdateMulti";
    public const string RptDuKienDongTienTT_InvalidDate = "ErridNDMSSales.Rpt_DuKienDongTienTT_InvalidDateInput";
    public const string RptDuKienDongTienTT_InvalidDate02 = "ErridNDMSSales.Rpt_DuKienDongTienTT_InvalidDateInput02";
    public const string RptEstimateDeliveryPlan_DateFromNull = "ErridNDMSSales.DMS40_Rpt_EstimateDeliveryPlan_DateFromIsNotNull";
    public const string RptEstimateDeliveryPlan_InvalidDateFrom = "ErrHTC.DMS40_Rpt_EstimateDeliveryPlan_InvalidDateFrom";
    public const string RptEstimateDeliveryPlan_InvalidDateTo = "ErrHTC.DMS40_Rpt_EstimateDeliveryPlan_InvalidDateTo";
    public const string RptGoiYDatHang_Error = "ErridNDMSSales.Rpt_GoiYDatHang";
    public const string RptGuaranteeDebit01_InvalidGroupBy = "ErridNDMSSales.RptGuarantee_Debit_01_InvalidGroupByList";
    public const string RptGuaranteeDebit01_Get = "ErridNDMSSales.RptGuarantee_Debit_01_Get";
    public const string RptHMCReportV2_InvalidInput = "ErridNDMSSales.RptHMCReport_V2_InvalidInput";
    public const string RptHRSalesMan_TypeDealer = "ErridNDMSSales.Rpt_HRSalesMan_TypeDealer";
    public const string RptHRSalesMan_TypeArea = "ErridNDMSSales.Rpt_HRSalesMan_TypeArea";
    public const string RptMapVIN_Get = "ErridNDMSSales.Rpt_MapVIN_Get";
    public const string RptMaster_InvalidInput = "ErridNDMSSales.RptMaster_InvalidInput";
    public const string RptMasterData_Error = "Rpt_MasterData"; // Biz Report.3.cs:904
    public const string RptMatchInvDealerAndContract_Get = "ErridNDMSSales.Rpt_MatchInvDealerAndContract_Get";
}

// ── 15. RptDlrContractInstock — Thống kê tuổi tồn HĐ bán lẻ (43 cột) ─────

public class RptDlrContractInstockSearchFilter
{
    public string? MDDealerCodeConditionList { get; set; }
    public string? MAAreaCodeConditonList { get; set; }
    public string? ZoneCode { get; set; }
    public string? DateBegin { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? ModelCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DlrContractInstockDto
{
    public string? DCDEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public DateTime? DCCREATEDDATE { get; set; }
    public string? DLRCONTRACTNO { get; set; }
    public int TONDAUCHUAGIAO { get; set; }
    public int PHATSINHTRONGKY { get; set; }
    public int GIAOXETRONGKY { get; set; }
    public int SOLUONGHUY { get; set; }
    public int TONCUOICHUAGIAO { get; set; }
    public int RANGEDATE { get; set; }
    public string? RD_INSTOCK { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? CUSTOMERCODE { get; set; }
    public string? FULLNAME { get; set; }
    public string? DDC_SOHUU_CUSTOMERCODE { get; set; }
    public string? DDC_SOHUU_FULLNAME { get; set; }
    public string? MP_PROVINCECODE { get; set; }
    public string? M_PROVINCENAME { get; set; }
    public string? MD_DISTRICTCODE { get; set; }
    public string? MD_DISTRICTNAME { get; set; }
    public string? DLRCONTRACTNOUSER { get; set; }
    public string? ADDRESS { get; set; }
    public string? SMCODE { get; set; }
    public string? SMNAME { get; set; }
    public string? SALESTYPE { get; set; }
    public string? SALESTYPENAMEVN { get; set; }
    public string? BANKCODE { get; set; }
    public string? BANKNAME { get; set; }
    public DateTime? DLVEXPECTEDDATE { get; set; }
    public decimal UNITPRICE { get; set; }
    public decimal TOTALPRICE { get; set; }
    public string? AREACODECUS { get; set; }
    public string? AREANAMECUS { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public string? COLOREXTNAMEVN { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
}

// ── 16. RptDLSDealDetailLoanEUBankMarketSum01 — Chi tiết vay NH KH bán lẻ (33 cột)

public class RptDLSDealDetailLoanEUBankMarketSum01SearchFilter
{
    public DateTime? DeliveryFrom { get; set; }
    public DateTime? DeliveryTo { get; set; }
    public string? Dealer { get; set; }
    public string? BankCode { get; set; }
    public string? ModelCode { get; set; }
    public string? VIN { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DLSDealDetailLoanEUBankMarketSum01Dto
{
    public string? CARID { get; set; }
    public string? DEALNO { get; set; }
    public string? BANKCODE { get; set; }
    public DateTime? DEALDATE { get; set; }
    public string? DEALMONTH { get; set; }
    public DateTime? DELIVERYDATE { get; set; }
    public string? DELIVERYMONTH { get; set; }
    public string? SALESTYPE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? PROVINCECODE { get; set; }
    public string? PROVINCENAME { get; set; }
    public string? MODELCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? COYEAR { get; set; }
    public string? VIN { get; set; }
    public string? MP_BUYER_PROVINCECODE { get; set; }
    public string? MP_BUYER_PROVINCENAME { get; set; }
    public string? MD_BUYER_DISTRICTCODE { get; set; }
    public string? MD_BUYER_DISTRICTNAME { get; set; }
    public string? DLSDC_BUYER_DATEOFBIRTH { get; set; }
    public string? DLSDC_DRIVER_DATEOFBIRTH { get; set; }
    public string? MP_DRIVER_PROVINCECODE { get; set; }
    public string? MP_DRIVER_PROVINCENAME { get; set; }
    public string? MD_DRIVER_DISTRICTCODE { get; set; }
    public string? MD_DRIVER_DISTRICTNAME { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? BANKNAME { get; set; }
    public decimal UNITPRICE { get; set; }
    public decimal UNITPERCENT { get; set; }
    public int CARQTY { get; set; }
    public string? PAYMENTMETHOD { get; set; }
}

// ── 17. RptDLSDealLoanEUBankMarketSum01 — Tổng hợp thị phần NH vay KH (6 cột)

public class RptDLSDealLoanEUBankMarketSum01SearchFilter
{
    public DateTime? DealDateFrom { get; set; }
    public DateTime? DealDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DLSDealLoanEUBankMarketSum01Dto
{
    public string? BankCode { get; set; }
    public string? DealMonth { get; set; }
    public string? BankName { get; set; }
    public int Qty { get; set; }
    public int QtyAll { get; set; }
    public decimal BankPercent { get; set; }
}

// ── 18. RptDMS40OrdSalesOrderRoot — Báo cáo đơn hàng tổng đại lý DMS40 (31 cột)

public class RptDMS40OrdSalesOrderRootSearchFilter
{
    public string? SORCode { get; set; }
    public string? SOType { get; set; }
    public string? DealerCode { get; set; }
    public string? SORStatus { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? LUDTimeFrom { get; set; }
    public DateTime? LUDTimeTo { get; set; }
    public string? MonthOrderFrom { get; set; }
    public string? MonthOrderTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DMS40_Ord_SalesOrderRootDto
{
    public string? DealerCode { get; set; }
    public string? SORCode { get; set; }
    public string? SOType { get; set; }
    public string? SPCode { get; set; }
    public string? SOCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public DateTime? LUDTime { get; set; }
    public int RequestedQuantity { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public int ApprovedQuantity { get; set; }
    public int CancelQuantityTotal { get; set; }
    public int UnApprovedQuantityTotal { get; set; }
    public decimal UnitPriceInit { get; set; }
    public decimal TotalAmount { get; set; }
    public string? SORStatus { get; set; }
    public string? mcm_ModelCode { get; set; }
    public string? mcm_ModelName { get; set; }
    public string? mcs_SpecCode { get; set; }
    public string? mcs_SpecDescription { get; set; }
    public string? mcs_OCNCode { get; set; }
    public string? mcc_ColorCode { get; set; }
    public string? mcc_ColorName { get; set; }
    public string? AreaCodeDealer { get; set; }
    public string? AreaNameDealer { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? dosor_MonthOrder { get; set; }
    public int TongSLDat { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? ColorIntNameVN { get; set; }
}

// ── 19. RptDuBaoDatHang5THTMV — Dự báo đặt hàng 5 tháng HTMV (25 cột) ──────

public class RptDuBaoDatHang5THTMVSearchFilter
{
    public string? RptDBDH5TCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? FlagIsMonth { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DuBaoDatHang5THTMVDetailDto
{
    public string? RptDBDH5TCode { get; set; }
    public string? FlagIsMonth { get; set; }
    public string? MonthOrWeek { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? Status { get; set; }
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public decimal QtySellCusMonth12 { get; set; }
    public decimal QtySellCusMonth6 { get; set; }
    public decimal QtySellCusMonth3 { get; set; }
    public decimal QtySellCusMonth1 { get; set; }
    public decimal QtyChoose { get; set; }
    public int QtyStorageDealer { get; set; }
    public int QtyBODealer { get; set; }
    public int QtyStorageHTV { get; set; }
    public int QtyBOHTMV { get; set; }
    public int TotalStorage { get; set; }
    public int QtyPlanMonthN { get; set; }
    public int QtyPlanMonthN1 { get; set; }
    public int QtyPlanMonthN2 { get; set; }
    public int QtyPlanMonthN3 { get; set; }
    public int QtyPlanMonthN4 { get; set; }
    public string? SpecDescription { get; set; }
    public string? ModelName { get; set; }
    public decimal QtyTBBHMonthN { get; set; }
    public decimal QtyTBBHMonthN1 { get; set; }
    public decimal QtyTBBHMonthN2 { get; set; }
    public decimal QtyTBBHMonthN3 { get; set; }
    public decimal QtyTBBHMonthN4 { get; set; }
}

// ── 20. RptDuKienDongTienTT — Dự kiến dòng tiền thanh toán BL (8 + 22 cột) ──

public class RptDuKienDongTienTTSearchFilter
{
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public DateTime? TDateFrom { get; set; }
    public DateTime? TDateTo { get; set; }
    public string? VIN { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DuKienDongTienTTDto
{
    public string? BankCode { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? BankName_BL { get; set; }
    public string? BankName_GS { get; set; }
    public int CountCarId { get; set; }
    public decimal GuaranteeValue { get; set; }
    public decimal AmountCarid { get; set; }
    public decimal GuaranteeValueNoPayment { get; set; }
}

public class Rpt_DuKienDongTienTT_ChiTietDto
{
    public string? CarId { get; set; }
    public decimal PMPPercentAccum { get; set; }
    public string? VIN { get; set; }
    public string? BankCode { get; set; }
    public string? BankCodeMonitor { get; set; }
    public decimal UnitPriceActual { get; set; }
    public string? SpecCode { get; set; }
    public string? EngineNo { get; set; }
    public string? CQNo { get; set; }
    public string? CONo { get; set; }
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? GuaranteeNo { get; set; }
    public DateTime? DateOpen { get; set; }
    public DateTime? DateExpired { get; set; }
    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public decimal PMPPercentGrt { get; set; }
    public decimal GuaranteeValue { get; set; }
    public decimal GuaranteeValueNoPayment { get; set; }
    public string? TransportMinutesNo { get; set; }
    public string? AC_SpecDescription { get; set; }
}

// ── 21. RptEstimateDeliveryPlan — Kế hoạch dự kiến giao xe map VIN (21 cột) ─

public class RptEstimateDeliveryPlanSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? ZoneCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SOCode { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DMS40_Rpt_EstimateDeliveryPlanDto
{
    public string? DEALERCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLOREXTCODE { get; set; }
    public DateTime? DATE { get; set; }
    public DateTime? APPROVEDDATE { get; set; }
    public string? APPROVEDMONTH { get; set; }
    public string? SOCODE { get; set; }
    public int QTYCANMAPVIN { get; set; }
    public int QTYCAN { get; set; }
    public int QTYMAP { get; set; }
    public int QTYNOTMAP { get; set; }
    public string? MODELNAME { get; set; }
    public string? DEALERNAME { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? COLOREXTNAMEVN { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
}

// ── 22. RptGoiYDatHang — Báo cáo gợi ý đặt hàng đại lý (40 cột) ─────────────

public class RptGoiYDatHangSearchFilter
{
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? ModelCode { get; set; }
    public decimal? MonthsStockTarget { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_GoiYDatHangDto
{
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? ModelCode { get; set; }
    public string? Spec { get; set; }
    public string? ColorExtCode { get; set; }
    public string? ColorExtNameVN { get; set; }
    public decimal Rtl_QtyMN { get; set; }
    public decimal Rtl_QtyMN1 { get; set; }
    public decimal Rtl_QtyMN2 { get; set; }
    public decimal QtyTotal_HTC { get; set; }
    public decimal Qty_HDBL { get; set; }
    public decimal Qty_TKBODauKy { get; set; }
    public decimal Qty_AvgSale { get; set; }
    public decimal Qty_TKBO { get; set; }
    public decimal Qty_TKBOCuoiKy { get; set; }
    public decimal Qty_GoiYDatHang { get; set; }
    public decimal T1_PreYear { get; set; }
    public decimal T2_PreYear { get; set; }
    public decimal T3_PreYear { get; set; }
    public decimal T4_PreYear { get; set; }
    public decimal T5_PreYear { get; set; }
    public decimal T6_PreYear { get; set; }
    public decimal T7_PreYear { get; set; }
    public decimal T8_PreYear { get; set; }
    public decimal T9_PreYear { get; set; }
    public decimal T10_PreYear { get; set; }
    public decimal T11_PreYear { get; set; }
    public decimal T12_PreYear { get; set; }
    public decimal T1 { get; set; }
    public decimal T2 { get; set; }
    public decimal T3 { get; set; }
    public decimal T4 { get; set; }
    public decimal T5 { get; set; }
    public decimal T6 { get; set; }
    public decimal T7 { get; set; }
    public decimal T8 { get; set; }
    public decimal T9 { get; set; }
    public decimal T10 { get; set; }
    public decimal T11 { get; set; }
    public decimal T12 { get; set; }
}

// ── 23. RptGuaranteeDebit01 — Công nợ bảo lãnh (40 + 17 cột) ─────────────────

public class RptGuaranteeDebit01SearchFilter
{
    public string? GuaranteeNo { get; set; }
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public DateTime? DateOpenFrom { get; set; }
    public DateTime? DateOpenTo { get; set; }
    public DateTime? DateEndFrom { get; set; }
    public DateTime? DateEndTo { get; set; }
    public string? GuaranteeStatus { get; set; }
    public DateTime? SpecialPMGDStartDateTo { get; set; }
    public DateTime? SpecialPMPPaymentDateEndTo { get; set; }
    public string? ZoneCode { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptGuarantee_Debit_01Dto
{
    public string? GUARANTEENO { get; set; }
    public string? DEALERCODE { get; set; }
    public string? BANKCODE { get; set; }
    public string? BANKGUARANTEENO { get; set; }
    public DateTime? DATEOPEN { get; set; }
    public DateTime? DATEEND { get; set; }
    public DateTime? DATEEXPIRED { get; set; }
    public int TERM { get; set; }
    public int TERMACTUAL { get; set; }
    public int TERMWARNING { get; set; }
    public decimal TOTALAMOUNT { get; set; }
    public DateTime? DISCOUNTPMTDATE { get; set; }
    public decimal DISCOUNTPMTVALUE { get; set; }
    public string? GUARANTEESTATUS { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? CREATEDBY { get; set; }
    public DateTime? APPROVEDDATE { get; set; }
    public string? APPROVEDBY { get; set; }
    public string? REMARK { get; set; }
    public DateTime? LOGLUDATETIME { get; set; }
    public string? LOGLUBY { get; set; }
    public string? BANKCODEMONITOR { get; set; }
    public DateTime? DATEEND_DISCOUNT { get; set; }
    public string? GUARANTEETYPE { get; set; }
    public string? REMARKREJECT { get; set; }
    public DateTime? DATERECIEVEGRTROOT { get; set; }
    public string? TYPEFEE { get; set; }
    public decimal FEE { get; set; }
    public int TT_ALLCOUNT { get; set; }
    public decimal TT_ALLVALUE { get; set; }
    public int TT_ACTCOUNT { get; set; }
    public decimal TT_ACTVALUE { get; set; }
    public int TT_EFFCOUNT { get; set; }
    public decimal TT_EFFVALUE { get; set; }
    public decimal TT_EFFRECEIVED { get; set; }
    public decimal TT_DISCOUNTVALUE { get; set; }
    public decimal TT_EFFREMAIN { get; set; }
    public string? BANKNAME { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
}

public class RptGuarantee_Debit_01_DetailCarDto
{
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? DealerCode { get; set; }
    public string? ZoneCode { get; set; }
    public string? ZoneName { get; set; }
    public string? PMGDGuaranteeNo { get; set; }
    public decimal PMGDGuaranteeValue { get; set; }
    public decimal PMGDGuaranteeValueOrg { get; set; }
    public DateTime? PMGDDateStart { get; set; }
    public DateTime? PMGDDateEnd { get; set; }
    public string? PMGDGuaranteeDetailStatus { get; set; }
    public DateTime? PMGDateOpen { get; set; }
    public DateTime? PMGDateEnd { get; set; }
    public string? PMPDPaymentNo { get; set; }
    public decimal PMPDAmount { get; set; }
    public DateTime? PMPPaymentEndDate { get; set; }
    public string? PMPPaymentStatus { get; set; }
}

// ── 24. RptHMCReportV2 — Báo cáo gửi HMC V2 CKD/CBU (16 cột + phân loại) ──────

public class RptHMCReportV2SearchFilter
{
    public string? DealerCode { get; set; }
    public DateTime? RptDateFrom { get; set; }
    public DateTime? RptDateTo { get; set; }
    public string? AssemblyStatus { get; set; }
    public string? VIN { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptHMCReport_V2Dto
{
    public string? SEQUENCE { get; set; }
    public string? DISTRIBUTORCODE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? TRANSACTIONDATE { get; set; }
    public string? VIN { get; set; }
    public string? F { get; set; }
    public string? G { get; set; }
    public string? H { get; set; }
    public string? I { get; set; }
    public string? J { get; set; }
    public string? K { get; set; }
    public string? L { get; set; }
    public string? M { get; set; }
    public string? N { get; set; }
    public string? O { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? AssemblyStatus { get; set; }
    public string? DeliveryType { get; set; }
}

// ── 25. RptHRSalesMan — Báo cáo nhân sự bán hàng ĐL/Vùng (9 cột) ──────────────

public class RptHRSalesManSearchFilter
{
    public string? DealerCode { get; set; }
    public string? SMType { get; set; }
    public string? AreaCode { get; set; }
    public string? ReportMode { get; set; } = "Dealer"; // Dealer | Area
    public string? HRMonthFrom { get; set; }
    public string? HRMonthTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_HRSalesManDto
{
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? AREACODE { get; set; }
    public string? HRMONTH { get; set; }
    public int QUY { get; set; }
    public int YEAR { get; set; }
    public string? SMTYPE { get; set; }
    public int TOTALQTYSMWORKING { get; set; }
    public int TOTALQTYSMNOWORKING { get; set; }
}

// ── 26. RptMapVIN — Báo cáo tình trạng Map VIN (24 cột) ─────────────────────

public class RptMapVINSearchFilter
{
    public DateTime? MapVINDateFrom { get; set; }
    public DateTime? MapVINDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? SOCode { get; set; }
    public string? MapVINStorage { get; set; }
    public string? MapVINType { get; set; }
    public string? VIN { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_MapVINDto
{
    public string? CARID { get; set; }
    public string? DEALERCODE { get; set; }
    public string? MD_DEALERCODE { get; set; }
    public string? MD_DEALERNAME { get; set; }
    public string? MCS_SPECCODE { get; set; }
    public string? MCS_SPECDESCRIPTION { get; set; }
    public string? MCC_COLORCODE { get; set; }
    public string? MCC_COLORNAME { get; set; }
    public string? CV_VIN { get; set; }
    public string? CV_SPECCODE { get; set; }
    public string? CV_SPECDESCRIPTION { get; set; }
    public string? CV_COLORCODE { get; set; }
    public string? CV_COLORNAME { get; set; }
    public DateTime? MAPVINDATE { get; set; }
    public string? MAPVINBY { get; set; }
    public string? MAPVINSTORAGE { get; set; }
    public DateTime? OSO_CREATEDDATE { get; set; }
    public DateTime? OSO_APPROVEDDATE2 { get; set; }
    public string? OSO_SOTYPE { get; set; }
    public string? OSO_SOCODE { get; set; }
    public string? CV_PRODUCTIONMONTH { get; set; }
    public DateTime? STOREDATE { get; set; }
    public DateTime? COCONLY_COMPLETEDDATE { get; set; }
    public DateTime? OSOD_APPROVEDDATE { get; set; }
}

// ── 27. RptMaster — Báo cáo tổng hợp Master 8 nhánh 12 tháng (20 cột) ────────

public class RptMasterSearchFilter
{
    public DateTime? TDateFrom { get; set; }
    public DateTime? TDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ReportSection { get; set; } = "BanLe"; // BanLe|BanBuonHTC|NhapHang|Shipping|TonKhoHTC|TonKhoDaiLy|DatHang|SanXuat
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptMasterDto
{
    public string? Section { get; set; }
    public int INDEX { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? MODELNAME { get; set; }
    public string? CVACTUALSPEC { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? COLORNAME { get; set; }
    public int Month_1 { get; set; }
    public int Month_2 { get; set; }
    public int Month_3 { get; set; }
    public int Month_4 { get; set; }
    public int Month_5 { get; set; }
    public int Month_6 { get; set; }
    public int Month_7 { get; set; }
    public int Month_8 { get; set; }
    public int Month_9 { get; set; }
    public int Month_10 { get; set; }
    public int Month_11 { get; set; }
    public int Month_12 { get; set; }
    public int Total { get; set; }
}

// ── 28. RptMasterData — Báo cáo dữ liệu tổng hợp theo đại lý & tháng (13 cột) ─

public class RptMasterDataSearchFilter
{
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
    public string? ZoneCode { get; set; }
    public string? RptType { get; set; }
    public string? ModelCode { get; set; }
    public string? RptMonthFrom { get; set; }
    public string? RptMonthTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_MasterDataDto
{
    public string? RptType { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ColorExtCode { get; set; }
    public string? RptMonth { get; set; }
    public decimal Qty { get; set; }
    public string? DealerName { get; set; }
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? ZoneCode { get; set; }
    public string? ZoneName { get; set; }
}

// ── 29. RptMatchInvDealerAndContract — Khớp tồn kho ĐL & tồn HĐ bán lẻ (28 cột)

public class RptMatchInvDealerAndContractSearchFilter
{
    public string? AreaCode { get; set; }
    public string? DealerCode { get; set; }
    public string? ZoneCode { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? InStockFlag { get; set; }
    public string? OnWayFlag { get; set; }
    public string? BuyDealerFlag { get; set; }
    public string? BOChuaXuatKhoFlag { get; set; }
    public string? BODangMapVINFlag { get; set; }
    public string? Stock0014Flag { get; set; }
    public string? Stock1530Flag { get; set; }
    public string? Stock3160Flag { get; set; }
    public string? Stock6190Flag { get; set; }
    public string? StockGrt90Flag { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_MatchInvDealerAndContractDto
{
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string? ZoneCode { get; set; }
    public string? ZoneName { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public int InStock { get; set; }
    public int OnWay { get; set; }
    public int BuyDealer { get; set; }
    public int BOChuaXuatKho { get; set; }
    public int BODangMapVIN { get; set; }
    public int Stock0014 { get; set; }
    public int Stock1530 { get; set; }
    public int Stock3160 { get; set; }
    public int Stock6190 { get; set; }
    public int StockGrt90 { get; set; }
    public int QtyMatchDlCtr { get; set; }
    public int QtyCarDealer { get; set; }
    public int QtyCarContract { get; set; }
    public int QtyPlanMap { get; set; }
    public int QtyAvailMap { get; set; }
    public int QtyPlanDelivery { get; set; }
    public int QtyMatchByMonth { get; set; }
}
