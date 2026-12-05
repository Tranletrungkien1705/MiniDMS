namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// DTOs & Search Filters cho 14 Báo cáo Rpt* — MiniDMS Turbo-B Wave 1
// Port 1:1 từ 2023.3.DMS.Sales (idn.DMSSales.Common\Models)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave1Errors
{
    // 100% hằng số đối chiếu từ 12.Dev.Common\idn.DMSSales.Constants\Error.*.cs
    public const string RptAddressDelivery_InvalidFrom = "ErridNDMSSales.Rpt_AddressDeliveryActualAndPlan_ForGPS_InvalidDlvEndDateFrom";
    public const string RptAddressDelivery_InvalidTo = "ErridNDMSSales.Rpt_AddressDeliveryActualAndPlan_ForGPS_InvalidDlvEndDateTo";
    public const string RptWarningDealRetail_InvalidFrom = "ErridNDMSSales.Rpt_WarningDealRetail_ForGPS_InvalidUnMapDateTimeFrom";
    public const string RptWarningDealRetail_InvalidTo = "ErridNDMSSales.Rpt_WarningDealRetail_ForGPS_InvalidUnMapDateTimeTo";
    public const string RptBaoCaoMoi_InvalidFrom = "ErridNDMSSales.Rpt_BaoCaoMoi_Mst_InvalidTDateFrom";
    public const string RptBaoCaoMoi_InvalidTo = "ErridNDMSSales.Rpt_BaoCaoMoi_Mst_InvalidTDateTo";
    public const string RptBaoCaoXeThieuBBBG_Get = "ErridNDMSSales.Rpt_BaoCaoXeThieuBBBG_Get";
    public const string RptBCSupportDealerSales_InvalidSupportType = "ErridNDMSSales.Rpt_BCSupportDealerSales_InvalidSupportType";
    public const string RptSupportDealHistory_Get = "ErridNDMSSales.Rpt_SupportDealHistory_Get";
    public const string RptBLDenHanThanhToan_InvalidDate = "ErridNDMSSales.Rpt_BLDenHanThanhToan_InvalidDateInput";
    public const string RptBLDenHanThanhToan_InvalidDate02 = "ErridNDMSSales.Rpt_BLDenHanThanhToan_InvalidDateInput02";
    public const string RptBusinessPlanSummary_InvalidYear = "ErridNDMSSales.Rpt_BusinessPlan_SummaryX_InvalidYearPlan";
    public const string RptBusinessPlanSummary_InvalidStatus = "ErridNDMSSales.Rpt_BusinessPlan_SummaryX_InvalidBusinessPlanStatus";
    public const string RptCarAllocationByArea_ReportMonthNull = "Rpt_CarAllocationByArea_ReportMonthIsNotNull";
    public const string RptCarAllocationByArea_Get = "ErridNDMSSales.Rpt_CarAllocationByArea_Get";
    public const string RptCarColorChangeHistory_Get = "ErridNDMSSales.Rpt_CarColorChangeHistory_Get";
    public const string RptCarDeliveryOrderExpect_Get = "ErridNDMSSales.Rpt_CarDeliveryOrderExpect_Get";
    public const string RptCarDeliveryOutNotDuty_InvalidGroup = "ErridNDMSSales.RptCarDeliveryOut_ButNotDutyComplete_InvalidGroupByList";
    public const string RptCarDeliveryOutNotDuty_Get = "ErridNDMSSales.RptCarDeliveryOut_ButNotDutyComplete_Get";
    public const string RptCompletedCarMonthly_InputEmpty = "ErridNDMSSales.Rpt_CompletedCarMonthly_Search_InputNullOrEmpty";
    public const string RptCompletedCarMonthly_Get = "ErridNDMSSales.Rpt_CompletedCarMonthly_Get";
    public const string RptDebitReport02New_InvalidInput = "ErridNDMSSales.RptDebitReport02New_InvalidInput";
    public const string RptDelayGuarantee_InvalidStdCode = "Erridn.DMSSales.CmSys_InvalidStdCode";
    public const string RptDlrContract_InvalidCreateDate = "ErridNDMSSales.RptPivot_DlrContractGet_InvalidInputCreateDate";
    public const string RptDlrContract_InvalidDeliveryDate = "ErridNDMSSales.RptPivot_DlrContractGet_InvalidInputDeliveryDate";
    public const string RptDlrContract_InvalidBeginDate = "ErridNDMSSales.RptPivot_DlrContractGet_InvalidInputBeginDate";
}

// ── 1. RptAddressDeliveryActualAndPlanForGPS ─────────────────────────────────

public class RptAddressDeliveryActualAndPlanForGPSSearchFilter
{
    public string? VIN { get; set; }
    public string? DealerCodeInput { get; set; }
    public DateTime? DlvEndDateFrom { get; set; }
    public DateTime? DlvEndDateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptWarningDealRetailForGPSSearchFilter
{
    public string? VIN { get; set; }
    public DateTime? UnMapDateTimeFrom { get; set; }
    public DateTime? UnMapDateTimeTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_AddressDeliveryActualAndPlanDto
{
    public string? DlvMnNo { get; set; }
    public string? TranspReqNo { get; set; }
    public string? GPSDvNo { get; set; }
    public string? GPSDvAddress { get; set; }
    public string? GPSDvResponse { get; set; }
    public string? TDistrictCode { get; set; }
    public string? CarId { get; set; }
    public string? ModelCode { get; set; }
    public string? VIN { get; set; }
    public string? ActualSpec { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? TProvinceCode { get; set; }
    public DateTime? DlvEndDate { get; set; }
    public DateTime? DlvEndDateTime { get; set; }
    public string? MP_ProvinceName { get; set; }
    public string? md_DistrictName { get; set; }
    public string? md_DealerCode { get; set; }
    public string? md_DealerName { get; set; }
}

public class Rpt_WarningDealRetailDto
{
    public int AutoId { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorExtName { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? md_DealerCode { get; set; }
    public string? md_DealerName { get; set; }
    public string? SpecDescription { get; set; }
    public string? DealNo { get; set; }
    public DateTime? DeliveryDate_Calc { get; set; }
    public DateTime? UnMapDateTime { get; set; }
    public DateTime? DeliveryDate_BanNgang { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public DateTime? DlvEndDate { get; set; }
    public DateTime? DealerReciveDate { get; set; }
    public decimal TotalHourCalc { get; set; }
}

// ── 2. RptBaoCaoMoi ──────────────────────────────────────────────────────────

public class RptBaoCaoMoiSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? VIN { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_BaoCaoMoiDto
{
    public string? CCDEALERCODE { get; set; }
    public string? CCDEALERNAME { get; set; }
    public string? CARID { get; set; }
    public string? CCFLAGMAPVIN { get; set; }
    public string? OSOSOCODE { get; set; }
    public DateTime? OSODAPPROVEDDATE { get; set; }
    public string? OSODAPPROVEDMONTH { get; set; }
    public string? MODELCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? CVCOLOREXTCODE { get; set; }
    public string? CVCOLOREXTNAMEVN { get; set; }
    public string? CVCOLORINTCODE { get; set; }
    public string? CVCOLORINTNAMEVN { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public decimal PMGDGUARANTEEVALUE { get; set; }
    public int DUTYDAYSDELIVERYENDDATE { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public string? STATUSCHUNG { get; set; }
    public string? CVPRODUCTIONMONTH { get; set; }
    public string? CVDOCUMENTSSTATUS { get; set; }
    public DateTime? DEPOSITDUTYENDDATE { get; set; }
    public string? CVVIN { get; set; }
    public DateTime? CVSTOREDATE { get; set; }
    public DateTime? CVCODATE { get; set; }
    public string? CVPRODTMONTH { get; set; }
    public string? CVPRODTYEAR { get; set; }
    public string? MYSTT_SELL { get; set; }
    public string? DLSDDDEALNOPREVIOUS { get; set; }
    public DateTime? DLSDDDELIVERYDATE { get; set; }
    public string? DLSDDDELIVERYSTATUS { get; set; }
    public string? DLSDDFLAGCURRENT { get; set; }
    public string? DLSDDEALERCODEOWNER { get; set; }
    public string? DLSDDEALERCODESOURCE { get; set; }
    public string? DEALERCODEFIRSTOWNER { get; set; }
    public string? DELIVERYRANGETYPE { get; set; }
    public decimal PMPDAMOUNTTOTAL_DEPOSIT { get; set; }
    public string? DUTYCOMPLETEDPERCENT_RANGE { get; set; }
    public string? MCSSPECDESCRIPTION { get; set; }
    public string? DUTYDAYSDELIVERYENDDATE_RANGE { get; set; }
    public int TOTAL { get; set; } = 1;
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public string? COYEAR { get; set; }
    public string? DOSOR_ORDERMONTH { get; set; }
    public string? PRODUCTIONYEARACTUAL { get; set; }
    public DateTime? CUSTOMSCLEARANCEDATE { get; set; }
    public string? FLAGTESTCAR { get; set; }
    public string? TRANSDELIVERYRANGETYPE { get; set; }
    public string? TrangThaiBackOrderText { get; set; }
    public decimal GRT_PERCENT { get; set; }
    public decimal PAYMENT_DEPOSIT_PERCENT { get; set; }
    public decimal DUTYCOMPLETEDPERCENT { get; set; }
    public int DUTYDAYS { get; set; }
    public string? FLAGAUTOLXX { get; set; }
}

// ── 3. RptBaoCaoXeThieuBBBG ──────────────────────────────────────────────────

public class RptBaoCaoXeThieuBBBGSearchFilter
{
    public DateTime? ReportFrom { get; set; }
    public DateTime? ReportTo { get; set; }
    public string? DealerCode { get; set; }
    public string? VIN { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_BaoCaoXeThieuBBBGDto
{
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public int TONGSOVIN { get; set; }
    public int SOVINCHAMTRONGDINHMUC { get; set; }
    public int TONGSONGAYCHAMTHEODAILY { get; set; }
    public int DAYS_RANGEBBBG_1_2 { get; set; }
    public int DAYS_RANGEBBBG_3_6 { get; set; }
    public int DAYS_RANGEBBBG_7_10 { get; set; }
    public int DAYS_RANGEBBBG_11_15 { get; set; }
    public int DAYS_RANGEBBBG_15 { get; set; }
    public int TONGCHAMBBBG { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
}

public class Rpt_BaoCaoXeThieuBBBG_DetailDto
{
    public string? VIN { get; set; }
    public string? TRANSPREQTYPE { get; set; }
    public string? DLVMNNO { get; set; }
    public int EXPECTEDDAYS { get; set; }
    public DateTime? EXPECTEDDLVENDDATE { get; set; }
    public string? XNBBBGDK_OLD { get; set; }
    public string? XNBBBGDK_OLD01 { get; set; }
    public string? XNBBBGDK_OLD02 { get; set; }
    public string? XNBBBGDK_OLD03 { get; set; }
    public string? XNBBBGDK { get; set; }
    public string? TTCHAMBBBG { get; set; }
    public int SONGAYCHAMBBBG { get; set; }
    public string? DAYS_RANGEBBBG { get; set; }
    public string? TRONGDINHMUC { get; set; }
    public int DAYS_RANGEBBBG_1_2 { get; set; }
    public int DAYS_RANGEBBBG_3_6 { get; set; }
    public int DAYS_RANGEBBBG_7_10 { get; set; }
    public int DAYS_RANGEBBBG_11_15 { get; set; }
    public int DAYS_RANGEBBBG_15 { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? SPECCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? SOCODE { get; set; }
    public string? CARID { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public DateTime? DELIVERYOUTDATE { get; set; }
    public DateTime? DELIVERYEXPECTEDDATE { get; set; }
    public DateTime? DELIVERYENDDATE { get; set; }
    public string? STORAGECODE { get; set; }
    public string? DELIVERYREMARK { get; set; }
    public string? CONFIRMSTATUS { get; set; }
    public string? DELIVERYORDERNO { get; set; }
    public string? TRANSPORTERCODE { get; set; }
    public string? TPROVINCECODE { get; set; }
    public DateTime? DLVSTARTDATE { get; set; }
    public DateTime? DLVENDDATE { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public decimal PAYMENT_DEPOSIT_PERCENT { get; set; }
    public DateTime? DATERPT { get; set; }
}

// ── 4. RptBCSupportDealerSales ───────────────────────────────────────────────

public class RptBCSupportDealerSalesSearchFilter
{
    public DateTime? DateUpdFrom { get; set; }
    public DateTime? DateUpdTo { get; set; }
    public string? DealNo { get; set; }
    public string? CtmCode { get; set; }
    public int indexCmbSupportType { get; set; } = 0; // 0..7
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DLS_UpdDto
{
    public string? DealNo { get; set; }
    public DateTime? UpdDTime { get; set; }
    public string? UpdBy { get; set; }
    public DateTime? DealDateOld { get; set; }
    public DateTime? DealDate { get; set; }
    public string? SalesTypeOld { get; set; }
    public string? SalesType { get; set; }
    public string? CustomerCodeBuyerOld { get; set; }
    public string? CustomerCodeBuyer { get; set; }
    public string? CustomerCodeHolderOld { get; set; }
    public string? CustomerCodeHolder { get; set; }
    public string? CustomerCodeDriverOld { get; set; }
    public string? CustomerCodeDriver { get; set; }
    public string? CtmCareFlagOld { get; set; }
    public string? CtmCareFlag { get; set; }
    public DateTime? CtmCareUpdDateOld { get; set; }
    public DateTime? CtmCareUpdDate { get; set; }
    public string? CtmCareUpdByOld { get; set; }
    public string? CtmCareUpdBy { get; set; }
    public string? FlagDel { get; set; }
    public DateTime? LogLUDateTime { get; set; }
    public string? LogLUBy { get; set; }
    public string? Buyer_Name { get; set; }
    public string? Holder_Name { get; set; }
    public string? Driver_Name { get; set; }
    public string? Buyer_NameOld { get; set; }
    public string? Holder_NameOld { get; set; }
    public string? Driver_NameOld { get; set; }
    public string? DlsFileName { get; set; }
    public string? DlsFileNameOLD { get; set; }
    public string? CarId { get; set; }
    public string? PlateNo { get; set; }
    public string? PlateNoOld { get; set; }
}

public class DLS_DealerCustomer_UpdDto
{
    public string? CustomerCode { get; set; }
    public DateTime? UpdDTime { get; set; }
    public string? UpdBy { get; set; }
    public string? DealerCode { get; set; }
    public string? FullName { get; set; }
    public string? FullNameEN { get; set; }
    public string? Address { get; set; }
    public string? PhoneNo { get; set; }
    public string? TaxCode { get; set; }
    public string? ProvinceCode { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LogLUDateTime { get; set; }
    public string? LogLUBy { get; set; }
    public string? IDCardType { get; set; }
    public string? IDCardNo { get; set; }
    public string? Email { get; set; }
    public string? CustomerBaseCode { get; set; }
    public string? Gender { get; set; }
    public string? DateOfBirth { get; set; }
    public string? RangeAgeCode { get; set; }
    public string? DriverLicenseNo { get; set; }
    public string? DistrictCode { get; set; }
    public string? RepresentName { get; set; }
    public string? Position { get; set; }
    public string? CusAccountBank { get; set; }
    public string? FullNameOld { get; set; }
    public string? FullNameENOld { get; set; }
    public string? AddressOld { get; set; }
    public string? GenderOld { get; set; }
    public string? PhoneNoOld { get; set; }
    public string? TaxCodeOld { get; set; }
    public string? ProvinceCodeOld { get; set; }
    public string? CustomerBaseCodeOld { get; set; }
    public string? DateOfBirthOld { get; set; }
    public string? EmailOld { get; set; }
    public string? IDCardTypeOld { get; set; }
    public string? IDCardNoOld { get; set; }
    public string? DistrictCodeOld { get; set; }
    public string? RepresentNameOld { get; set; }
    public string? PositionOld { get; set; }
    public string? CusAccountBankOld { get; set; }
}

public class RptBCSupportDealerSalesResult
{
    public PagedResult<DLS_UpdDto> Deals { get; set; } = new([], 0, 0, 50);
    public PagedResult<DLS_DealerCustomer_UpdDto> Customers { get; set; } = new([], 0, 0, 50);
    public int SupportType { get; set; }
}

// ── 5. RptBLDenHanThanhToan ──────────────────────────────────────────────────

public class RptBLDenHanThanhToanSearchFilter
{
    public DateTime? TDate_From { get; set; }
    public DateTime? TDate_To { get; set; }
    public int ReportType { get; set; } = 0; // 0: Đến hạn, 1: Quá hạn đã thanh toán
    public string? BankCode { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_BLDenHanThanhToanDto
{
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public int NgayCham_0 { get; set; }
    public int NgayCham_1_2 { get; set; }
    public int NgayCham_3_6 { get; set; }
    public int NgayCham_6 { get; set; }
    public int CountCarId { get; set; }
    public decimal GuaranteeValueNoPayment { get; set; }
    public decimal SumAmountTotal_TTC { get; set; }
}

public class Rpt_BLDenHanThanhToan_ChiTietDto
{
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? VIN { get; set; }
    public string? ENGINENO { get; set; }
    public string? CQNO { get; set; }
    public string? CONO { get; set; }
    public string? TRANSPORTMINUTESNO { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? GUARANTEENO { get; set; }
    public DateTime? DATEOPEN { get; set; }
    public DateTime? DATEEXPIRED { get; set; }
    public string? BANKCODE { get; set; }
    public string? BANKNAME { get; set; }
    public string? BANKCODEMONITOR { get; set; }
    public DateTime? DATESTART { get; set; }
    public DateTime? DATEEND { get; set; }
    public DateTime? PAYMENTENDDATEMAX_100PT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public decimal PERCENTGUARANTEE { get; set; }
    public decimal GUARANTEEVALUE { get; set; }
    public decimal GUARANTEEVALUENOPAYMENT { get; set; }
    public decimal PMPPERCENTACCUM { get; set; }
    public int NGAYCHAM { get; set; }
    public decimal AMOUNTTOTAL_TTC { get; set; }
    public string? CARID { get; set; }
}

// ── 6. RptBusinessPlanSummary ────────────────────────────────────────────────

public class RptBusinessPlanSummarySearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? BusinessPlanStatus { get; set; }
    public string? Version { get; set; }
    public string? YearPlan { get; set; }
    public int? TimesPlan { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_BusinessPlan_SummaryDto
{
    public string? PlanType { get; set; }
    public string? mcm_ModelCode { get; set; }
    public string? mcm_ModelName { get; set; }
    public string? AreaCodeDealer { get; set; }
    public string? AreaNameDealer { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? BusinessPlanStatus { get; set; }
    public string? md_DealerCode { get; set; }
    public string? md_DealerName { get; set; }
    public string? ModelCode { get; set; }
    public string? MonthPlan { get; set; }
    public decimal QtyMonth { get; set; }
}

// ── 7. RptCarAllocationByArea ────────────────────────────────────────────────

public class RptCarAllocationByAreaSearchFilter
{
    public string? ReportMonth { get; set; } // yyyy-MM or yyyy-MM-01
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_CarAllocationByAreaDto
{
    public string? RPTDATE { get; set; }
    public string? MODELCODE { get; set; }
    public string? MODELNAME { get; set; }
    public string? SPECCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public int SLMAPVINAREAMB { get; set; }
    public int SLMAPVINAREAMT { get; set; }
    public int SLMAPVINAREAMN { get; set; }
    public int SLXEPHANBOMB { get; set; }
    public int SLXEPHANBOMT { get; set; }
    public int SLXEPHANBOMN { get; set; }
    public int SLXECONTHIEUMB { get; set; }
    public int SLXECONTHIEUMT { get; set; }
    public int SLXECONTHIEUMN { get; set; }
    public int SLMAPVIN { get; set; }
    public int SLTONKHOHT { get; set; }
    public int SLTONG { get; set; }
}

// ── 8. RptCarColorChangeHistory ──────────────────────────────────────────────

public class RptCarColorChangeHistorySearchFilter
{
    public DateTime? ChangeDateFrom { get; set; }
    public DateTime? ChangeDateTo { get; set; }
    public string? CarID { get; set; }
    public string? SOCode { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_CarColorChangeHistoryDto
{
    public string? CARID { get; set; }
    public string? SOCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? SPECCODE { get; set; }
    public DateTime? CHANGEDATE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? OLDCOLORCODE { get; set; }
    public string? CHANGEBY { get; set; }
    public string? NEWCOLORCODE { get; set; }
    public DateTime? LOGLUDATETIME { get; set; }
    public string? LOGLUBY { get; set; }
    public string? NEWCOLORNAME { get; set; }
    public string? OLDCOLORNAME { get; set; }
    public string? MODELNAME { get; set; }
    public string? STDOPTDESCRIPTION { get; set; }
    public string? GRADECODE { get; set; }
    public string? GRADEDESCRIPTION { get; set; }
    public string? STDOPTCODE { get; set; }
    public string? OCNCODE { get; set; }
    public string? OCNDESCRIPTION { get; set; }
    public string? SPECDESCRIPTION { get; set; }
}

// ── 9. RptCarDeliveryOrderExpect ─────────────────────────────────────────────

public class RptCarDeliveryOrderExpectSearchFilter
{
    public string? FlagTTCoc { get; set; } // "1" | "0"
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? VIN { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_CarDeliveryOrderExpectDto
{
    public string? CARID { get; set; }
    public string? SOCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? WORKORDERNOTEMP { get; set; }
    public decimal UNITPRICEINIT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? PAYMENTSTATUS { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public int? MAPVINRANKING { get; set; }
    public string? FLAGALLOWCHANGEVIN { get; set; }
    public string? FLAGACTIVE { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? CREATEDBY { get; set; }
    public string? VIN { get; set; }
    public DateTime? MAPVINDATE { get; set; }
    public string? MAPVINBY { get; set; }
    public string? CARCANCELTYPE { get; set; }
    public string? CARCANCELREMARK { get; set; }
    public DateTime? CARCANCELDATE { get; set; }
    public string? CARCANCELBY { get; set; }
    public string? SELLSTATUS { get; set; }
    public DateTime? SELLDATE { get; set; }
    public string? SELLBY { get; set; }
    public DateTime? LOGLUDATETIME { get; set; }
    public string? LOGLUBY { get; set; }
    public string? TTCSTATUS { get; set; }
    public string? CPTCSTATUS { get; set; }
    public string? MAPVINTYPE { get; set; }
    public string? MAPVINSTORAGE { get; set; }
    public string? FLAGDEALERCONTRACTDMS40 { get; set; }
    public string? DLRCTRNO { get; set; }
    public string? FLAGTESTCAR { get; set; }
    public string? ATMVTYPE { get; set; }
    public string? ATMVNO { get; set; }
    public string? ROOTSPEC { get; set; }
    public decimal? TINVOICEPRICE { get; set; }
    public string? FLAGINVOICEADJ { get; set; }
    public string? COLORCODEROOT { get; set; }
    public string? FLAGMAPVIN { get; set; }
    public string? FLAGEARLYCANCEL { get; set; }
    public string? FLAGISHTC { get; set; }
    public string? MAPBYAREAROOTCODE { get; set; }
    public string? FLAGCARDELIVERYORDER { get; set; }
    public string? CTDCDDEALERCONTRACTNOUSER { get; set; }
    public string? OSOSOCODE { get; set; }
    public DateTime? OSODAPPROVEDDATE { get; set; }
    public DateTime? OSODDEPOSITDUTYENDDATE { get; set; }
    public string? MCSSPECCODE { get; set; }
    public string? MCSSPECDESCRIPTION { get; set; }
    public string? MCCCOLORCODE { get; set; }
    public string? MCCCOLOREXTCODE { get; set; }
    public string? MCCCOLOREXTNAME { get; set; }
    public string? MCCCOLOREXTNAMEVN { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVACTUALSPEC { get; set; }
    public string? CVVIN { get; set; }
    public string? CVCOLORCODE { get; set; }
    public string? CVSTORAGECODECURRENT { get; set; }
    public DateTime? CVSTOREDATE { get; set; }
    public DateTime? CVCQSTARTDATE { get; set; }
    public DateTime? CVCQEXPECTEDDATE { get; set; }
    public DateTime? CVCQENDDATE { get; set; }
    public DateTime? CVCODATE { get; set; }
    public string? CVDOCUMENTSSTATUS { get; set; }
    public DateTime? CVDOCDELIVERYREQDATE { get; set; }
    public DateTime? CVTAXPAYMENTDATE { get; set; }
    public DateTime? CVMORTAGEENDDATE { get; set; }
    public string? PMGBANKGUARANTEENO { get; set; }
    public string? PMGBANKCODE { get; set; }
    public string? PMGGUARANTEESTATUS { get; set; }
    public DateTime? PMGDATEOPEN { get; set; }
    public string? PMGDGUARANTEENO { get; set; }
    public decimal PMGDGUARANTEEVALUE { get; set; }
    public decimal PMGDGUARANTEEVALUEORG { get; set; }
    public string? PMGDGUARANTEEDETAILSTATUS { get; set; }
    public DateTime? PMGDDATESTART { get; set; }
    public DateTime? PMGDDATEEND { get; set; }
    public string? CTPLPORTCODE { get; set; }
    public DateTime? CTPLSHIPPINGDATESTART { get; set; }
    public DateTime? CTPLSHIPPINGDATEEND { get; set; }
    public DateTime? CTPLSHIPPINGDATEENDEXPECTED { get; set; }
    public DateTime? CTPLCREATEDDATE { get; set; }
    public string? CTPLCREATEDBY { get; set; }
    public string? CDODSTORAGECODE { get; set; }
    public DateTime? CDODDELIVERYSTARTDATE { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE1 { get; set; }
    public string? MDDEALERCODE { get; set; }
    public string? MDDEALERNAME { get; set; }
    public DateTime? CDOEXPECTEDDATEDF { get; set; }
    public DateTime? CDOEXPECTEDDATEPM { get; set; }
    public decimal PMPDAMOUNTTOTAL { get; set; }
    public DateTime? DUTYCOMPLETEDDATE { get; set; }
    public string? CILDINVOICENO { get; set; }
    public DateTime? DUTYCOMPLETEDDATETTC_TTBL { get; set; }
    public DateTime? OSODDEPOSITDUTYENDDATE1 { get; set; }
    public DateTime? OSODREQUESTEDDATE { get; set; }
    public DateTime? OSODAPPROVEDDATE1 { get; set; }
    public string? CDODSTORAGECODE1 { get; set; }
    public DateTime? CDODDELIVERYSTARTDATE1 { get; set; }
    public DateTime? CDODDELIVERYOUTDATE1 { get; set; }
    public DateTime? CDODDELIVERYENDDATE2 { get; set; }
    public decimal PMPDAMOUNTTOTAL_GUARANTEE { get; set; }
    public decimal PAYMENT_DEPOSIT_PERCENT { get; set; }
    public decimal GRT_PERCENT { get; set; }
    public decimal DUTYCOMPLETED_PERCENT { get; set; }
    public decimal DUTYCOMPLETED_PERCENT_AF { get; set; }
    public decimal GRT_PAYMENT_LEFT { get; set; }
}

// ── 10. RptCarDeliveryOutButNotDutyComplete ──────────────────────────────────

public class RptCarDeliveryOutButNotDutyCompleteSearchFilter
{
    public string ReportType { get; set; } = "Spec"; // "Spec" | "Dealer"
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? SpecCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptCarDeliveryOut_ButNotDutyComplete_SummaryDto
{
    public string? GroupKey { get; set; }
    public string? SPECCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public int SUM1_15 { get; set; }
    public int SUM16_30 { get; set; }
    public int SUM31_60 { get; set; }
    public int SUM61_180 { get; set; }
    public int SUM181_360 { get; set; }
    public int SUM361 { get; set; }
    public int TOTALCAR { get; set; }
}

public class RptCarDeliveryOut_ButNotDutyComplete_DetailDto
{
    public string? CARID { get; set; }
    public string? SOCODE { get; set; }
    public string? SPECCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? WORKORDERNOTEMP { get; set; }
    public decimal UNITPRICEINIT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? PAYMENTSTATUS { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public int? MAPVINRANKING { get; set; }
    public string? FLAGALLOWCHANGEVIN { get; set; }
    public string? FLAGACTIVE { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? CREATEDBY { get; set; }
    public string? VIN { get; set; }
    public DateTime? MAPVINDATE { get; set; }
    public string? MAPVINBY { get; set; }
    public string? CARCANCELTYPE { get; set; }
    public string? CARCANCELREMARK { get; set; }
    public DateTime? CARCANCELDATE { get; set; }
    public string? CARCANCELBY { get; set; }
    public string? SELLSTATUS { get; set; }
    public DateTime? SELLDATE { get; set; }
    public string? SELLBY { get; set; }
    public DateTime? LOGLUDATETIME { get; set; }
    public string? LOGLUBY { get; set; }
    public string? TTCSTATUS { get; set; }
    public string? CPTCSTATUS { get; set; }
    public string? MAPVINTYPE { get; set; }
    public string? MAPVINSTORAGE { get; set; }
    public string? FLAGDEALERCONTRACTDMS40 { get; set; }
    public string? DLRCTRNO { get; set; }
    public string? FLAGTESTCAR { get; set; }
    public string? ATMVTYPE { get; set; }
    public string? ATMVNO { get; set; }
    public string? ROOTSPEC { get; set; }
    public decimal? TINVOICEPRICE { get; set; }
    public string? FLAGINVOICEADJ { get; set; }
    public string? COLORCODEROOT { get; set; }
    public string? FLAGMAPVIN { get; set; }
    public string? FLAGEARLYCANCEL { get; set; }
    public string? FLAGISHTC { get; set; }
    public string? MAPBYAREAROOTCODE { get; set; }
    public string? FLAGCARDELIVERYORDER { get; set; }
    public string? CVSPECCODE { get; set; }
    public string? CVMODELCODE { get; set; }
    public string? CVCOLORCODE { get; set; }
    public decimal DUTYCOMPLETEDAMOUNT { get; set; }
    public decimal DUTYCOMPLETEDPERCENT { get; set; }
    public string? MCSSPECCODE { get; set; }
    public string? MCSSPECDESCRIPTION { get; set; }
    public string? CCDEALERCODE { get; set; }
    public string? CCDEALERNAME { get; set; }
    public DateTime? DELIVERYOUTDATE { get; set; }
    public int TYPE1_15 { get; set; }
    public int TYPE16_30 { get; set; }
    public int TYPE31_60 { get; set; }
    public int TYPE61_180 { get; set; }
    public int TYPE181_360 { get; set; }
    public int TYPE361 { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public DateTime? GrtEndDate { get; set; }
    public string? FlagPmtDelayDone { get; set; }
}

// ── 11. RptCompletedCarMonthly ───────────────────────────────────────────────

public class RptCompletedCarMonthlySearchFilter
{
    public string? PeriodMonth { get; set; } // yyyy-MM or yyyy-MM-01
    public string? DealerCode { get; set; }
    public string? VIN { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_CompletedCarMonthlyDto
{
    public string? PeriodMonth { get; set; }
    public string? DealerCode { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? SOCode { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime? CompletedPmtDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public DateTime? CarCancelDate { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public DateTime? GrtEndDate { get; set; }
    public DateTime? GuaranteeEndDate { get; set; }
    public DateTime? PaymentEndDateTTC { get; set; }
    public DateTime? DateOpen { get; set; }
    public DateTime? PaymentEndDateTTBL { get; set; }
    public decimal UnitPriceActual { get; set; }
    public DateTime? LogLUDateTime { get; set; }
    public string? LogLUBy { get; set; }
}

// ── 12. RptDebitReport02New ──────────────────────────────────────────────────

public class RptDebitReport02NewSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public DateTime? PaymentDateFrom { get; set; }
    public DateTime? PaymentDateTo { get; set; }
    public string? Dealer { get; set; }
    public string? DealerType { get; set; }
    public string? FlagIsHTC { get; set; }
    public string? ZoneCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptDebitReportDto
{
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public int RIT_QUANTITY { get; set; }
    public decimal RIT_TOTAL { get; set; }
    public decimal RIT_TOTALRECEIVED { get; set; }
    public decimal RIT_REMAIN_GUARANTEE { get; set; }
    public decimal RIT_REMAIN_NONEGUARANTEE { get; set; }
    public int RDT_QUANTITY { get; set; }
    public decimal RDT_TOTAL { get; set; }
    public decimal RDT_TOTALRECEIVED { get; set; }
    public decimal RDT_DEALERDEBT_POLICY_REMAIN { get; set; }
    public decimal RDT_REMAIN { get; set; }
    public int ROT_QUANTITY { get; set; }
    public decimal ROT_TOTAL { get; set; }
    public decimal ROT_TOTALRECEIVED { get; set; }
    public decimal ROT_DEALERDEBT_POLICY_REMAIN { get; set; }
}

public class RptDebitReport_RptInvoiceDto
{
    public string? CARID { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERCODEINIT { get; set; }
    public decimal UNITPRICEINIT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public string? VIN { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? SOCODE { get; set; }
    public decimal TOTALRECEIVED { get; set; }
    public string? FLAGGUARANTEE { get; set; }
    public DateTime? INVOICEDATE { get; set; }
    public DateTime? DUTYCOMPLETEDDATETTC_TTBL { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public int DATEEXPIREDREMAIN { get; set; }
    public DateTime? MORTAGEENDDATE { get; set; }
    public DateTime? APPROVEDDATE { get; set; }
    public DateTime? DEPOSITDUTYENDDATE { get; set; }
    public DateTime? DATESTART { get; set; }
    public DateTime? DATEEND { get; set; }
    public DateTime? LOANSUPPORTDATEEND { get; set; }
    public decimal CONPHAITHU { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? AC_STDOPTDESCRIPTION { get; set; }
    public string? AC_STDOPTCODE { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
}

public class RptDebitReport_RptDlvDto
{
    public string? CARID { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERCODEINIT { get; set; }
    public decimal UNITPRICEINIT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public string? VIN { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public decimal TOTALRECEIVED { get; set; }
    public string? SOCODE { get; set; }
    public string? SOTYPE { get; set; }
    public string? ASSEMBLYSTATUS { get; set; }
    public decimal DEALERDEBT_POLICY { get; set; }
    public decimal DEALERDEBT_POLICY_REMAIN { get; set; }
    public DateTime? DUTYCOMPLETEDDATETTC_TTBL { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public string? FLAGGUARANTEE { get; set; }
    public int DATEEXPIREDREMAIN { get; set; }
    public DateTime? MORTAGEENDDATE { get; set; }
    public DateTime? APPROVEDDATE { get; set; }
    public DateTime? DEPOSITDUTYENDDATE { get; set; }
    public DateTime? DATESTART { get; set; }
    public DateTime? DATEEND { get; set; }
    public decimal CONPHAITHU { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? AC_STDOPTDESCRIPTION { get; set; }
    public string? AC_STDOPTCODE { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
}

public class RptDebitReport_RptOrdDto
{
    public string? CARID { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERCODEINIT { get; set; }
    public decimal UNITPRICEINIT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public string? VIN { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public decimal TOTALRECEIVED { get; set; }
    public string? SOCODE { get; set; }
    public string? SOTYPE { get; set; }
    public string? ASSEMBLYSTATUS { get; set; }
    public decimal DEALERDEBT_POLICY { get; set; }
    public decimal DEALERDEBT_POLICY_REMAIN { get; set; }
    public int DATEEXPIREDREMAIN { get; set; }
    public DateTime? MORTAGEENDDATE { get; set; }
    public DateTime? APPROVEDDATE { get; set; }
    public DateTime? DEPOSITDUTYENDDATE { get; set; }
    public DateTime? DATESTART { get; set; }
    public DateTime? DATEEND { get; set; }
    public DateTime? DUTYCOMPLETEDDATETTC_TTBL { get; set; }
    public decimal CONPHAITHU { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? AC_STDOPTDESCRIPTION { get; set; }
    public string? AC_GRADECODE { get; set; }
    public string? AC_GRADEDESCRIPTION { get; set; }
    public string? AC_STDOPTCODE { get; set; }
    public string? AC_OCNCODE { get; set; }
    public string? AC_OCNDESCRIPTION { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
}

public class RptDebitReport02NewExportResult
{
    public List<RptDebitReportDto> Summary { get; set; } = [];
    public List<RptDebitReport_RptInvoiceDto> Invoices { get; set; } = [];
    public List<RptDebitReport_RptDlvDto> Deliveries { get; set; } = [];
    public List<RptDebitReport_RptOrdDto> Orders { get; set; } = [];
}

// ── 13. RptDelayguaranteePaymentRealTime ─────────────────────────────────────

public class RptDelayguaranteePaymentRealTimeSearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? ModelCode { get; set; }
    public string? VIN { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptDelayguaranteePayment_RealTimeDto
{
    public string? PERIODMONTH { get; set; }
    public string? CARID { get; set; }
    public string? AREACODE { get; set; }
    public string? AREANAME { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? OSOSOCODE { get; set; }
    public string? OSODAPPROVEDMONTH { get; set; }
    public DateTime? OSODAPPROVEDDATE { get; set; }
    public string? MODELCODE { get; set; }
    public string? MODELNAME { get; set; }
    public string? SPECCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? CVCOLOREXTCODE { get; set; }
    public string? CVCOLOREXTNAMEVN { get; set; }
    public string? CVCOLORINTCODE { get; set; }
    public string? CVCOLORINTNAMEVN { get; set; }
    public string? VIN { get; set; }
    public string? PRODUCTIONMONTH { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public decimal PMGDGUARANTEEVALUE { get; set; }
    public decimal PMPDAMOUNTTOTAL_DEPOSIT { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public string? STATUS { get; set; }
    public DateTime? STOREDATE { get; set; }
    public string? DUTYCOMPLETEDPERCENT_RANGE { get; set; }
    public string? TRANSDELIVERYRANGETYPE { get; set; }
    public DateTime? DEPOSITDUTYENDDATE { get; set; }
    public decimal GRT_PERCENT { get; set; }
    public decimal PAYMENT_DEPOSIT_PERCENT { get; set; }
    public int TOTAL { get; set; } = 1;
}

// ── 14. RptDlrContract ───────────────────────────────────────────────────────

public class RptDlrContractSearchFilter
{
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? DeliveryDateFrom { get; set; }
    public DateTime? DeliveryDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
    public string? ZoneCode { get; set; }
    public string? ModelCode { get; set; }
    public string? GroupBy { get; set; }
    public DateTime? DateBegin { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_DlrContractDto
{
    public string? DCDEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? SPECCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? COLOREXTCODE { get; set; }
    public string? COLOREXTNAME { get; set; }
    public string? COLOREXTNAMEVN { get; set; }
    public string? DLRCONTRACTNO { get; set; }
    public int TONDAUCHUAGIAO { get; set; }
    public int PHATSINHTRONGKY { get; set; }
    public int GIAOXETRONGKY { get; set; }
    public int SOLUONGHUY { get; set; }
    public int SOLUONGHUYRC { get; set; }
    public int SOLUONGHUYPS { get; set; }
    public int TONCUOICHUAGIAO { get; set; }
    public string? AREACODEDEALER { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public string? SMNAME { get; set; }
    public string? DDLCFULLNAME { get; set; }
    public string? DDLCADDRESS { get; set; }
    public string? BANKCODE { get; set; }
    public string? BANKNAME { get; set; }
    public string? SALESTYPENAMEVN { get; set; }
    public string? MPPROVINCENAME { get; set; }
    public string? MDTDISTRICTNAME { get; set; }
    public decimal UNITPRICE { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public string? COLTUAN { get; set; }
    public string? COLTHANG { get; set; }
    public int COLTONCUOICHUAGIAO { get; set; }
    public int COLPHATSINHTRONGKY { get; set; }
}
