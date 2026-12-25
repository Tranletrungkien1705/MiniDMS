namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// DTOs & Search Filters cho 15 Báo cáo Rpt* tiếp theo (#30..#44) — MiniDMS Turbo-B Wave 3
// Port 1:1 từ 2023.3.DMS.Sales (idn.DMSSales.Common\Models\DMSSales)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave3Errors
{
    // 100% hằng số đối chiếu từng ký tự từ 12.Dev.Common\idn.DMSSales.Constants\Error.*.cs & Biz
    public const string RptMinimumSurvival_RealTime_Get = "RptMinimumSurvival_RealTime_Get"; // Biz Report.3.cs:4957
    public const string RptStatistic_DealerStock_21_InvalidInput = "ErridNDMSSales.RptStatistic_DealerStock_21_InvalidInput"; // Biz Report.3.cs:4879
    public const string Rpt_NhapXuatTonTrongKy_InvalidDateInput = "ErridNDMSSales.Rpt_NhapXuatTonTrongKy_InvalidDateInput";
    public const string Rpt_NhapXuatTonTrongKy_InvalidTDateFrom = "ErridNDMSSales.Rpt_NhapXuatTonTrongKy_InvalidTDateFrom";
    public const string Rpt_NhapXuatTonTrongKy_InvalidTDateTo = "ErridNDMSSales.Rpt_NhapXuatTonTrongKy_InvalidTDateTo";
    public const string Rpt_NXT_QuyenDoiNo_InvalidDateInput = "ErridNDMSSales.Rpt_NXT_QuyenDoiNo_InvalidDateInput";
    public const string Rpt_NXT_QuyenDoiNo_InvalidDateInput02 = "ErridNDMSSales.Rpt_NXT_QuyenDoiNo_InvalidDateInput02";
    public const string RptPayment_01_Mst = "ErridNDMSSales.RptPayment_01_Mst";
    public const string RptPayment_01 = "ErridNDMSSales.RptPayment_01";
    public const string RptPayment_01_TCKT_Mst = "ErridNDMSSales.RptPayment_01_TCKT_Mst";
    public const string RptPayment_01_TCKT = "ErridNDMSSales.RptPayment_01_TCKT";
    public const string Rpt_PenaltyPmtDelay_Get = "ErridNDMSSales.Rpt_PenaltyPmtDelay_Get";
    public const string RptPivot_DlrCtmVisit_InvalidInput = "ErridNDMSSales.RptPivot_DlrCtmVisit_InvalidInput";
    public const string RptPivot_DlrCtmVisit_InvalidVisitDateFrom = "ErridNDMSSales.RptPivot_DlrCtmVisit_InvalidVisitDateFrom";
    public const string RptPivot_DlrCtmVisit_InvalidVisitDateTo = "ErridNDMSSales.RptPivot_DlrCtmVisit_InvalidVisitDateTo";
    public const string RptPivot_Dlr_TestDriver_InvalidInput = "ErridNDMSSales.RptPivot_Dlr_TestDriver_InvalidInput";
    public const string RptPivot_Dlr_TestDriver_InvalidDriverDateFrom = "ErridNDMSSales.RptPivot_Dlr_TestDriver_InvalidDriverDateFrom";
    public const string RptPivot_Dlr_TestDriver_InvalidDriverDateTo = "ErridNDMSSales.RptPivot_Dlr_TestDriver_InvalidDriverDateTo";
    public const string Rpt_PlanRetail_Get_ForPivot = "ErridNDMSSales.Rpt_PlanRetail_Get_ForPivot";
    public const string Rpt_Statistic_MnfPlOrder = "ErridNDMSSales.Rpt_Statistic_MnfPlOrder";
    public const string RptPivot_RearrangeCB = "ErridNDMSSales.RptPivot_RearrangeCB";
    public const string RptPivot_RearrangeCB_InvalidTDate = "ErridNDMSSales.RptPivot_RearrangeCB_InvalidTDate";
    public const string Car_VIN_Get_ProfileForRpt = "ErridNDMSSales.Car_VIN_Get_ProfileForRpt";
    public const string Rpt_PivotTransPlan = "ErridNDMSSales.Rpt_PivotTransPlan";
    public const string Rpt_PivotTransPlan_Search_ExpectedDateFromNullOrEmpty = "ErridNDMSSales.Rpt_PivotTransPlan_Search_ExpectedDateFromNullOrEmpty";
    public const string Rpt_PivotTransPlanF = "ErridNDMSSales.Rpt_PivotTransPlanF";
    public const string Rpt_PlanRetail_Get = "ErridNDMSSales.Rpt_PlanRetail_Get";
}

// ── 30. RptMinimumSurvivalRealTime — Chênh lệch tồn kho tối thiểu (9 cột) ─────

public class RptMinimumSurvivalRealTimeSearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public bool OnlyShortage { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptMinimumSurvival_RealTimeDto
{
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public int QtyMinCar { get; set; }
    public int QtyCar { get; set; }
    public int QtyRemain { get; set; }
}

public class RptMinimumSurvivalShortageDto
{
    public bool HasShortage { get; set; }
    public int ShortageCount { get; set; }
    public string Message { get; set; } = "";
    public List<RptMinimumSurvival_RealTimeDto> Items { get; set; } = [];
}

// ── 31. RptNhapXuatTonTrongKy — Nhập xuất tồn hồ sơ thế chấp (9 + 30 cột) ─────

public class RptNhapXuatTonTrongKySearchFilter
{
    public DateTime? TDate_From { get; set; }
    public DateTime? TDate_To { get; set; }
    public string? MortageBankCode { get; set; }
    public string? VIN { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_NhapXuatTonTrongKyDto
{
    public string? MortageBankCode { get; set; }
    public int SoLuongDauKy { get; set; }
    public int SoLuongTang { get; set; }
    public int SoLuongGiam { get; set; }
    public int SoLuongCuoiKy { get; set; }
    public decimal GiaTriDauKy { get; set; }
    public decimal GiaTriTang { get; set; }
    public decimal GiaTriGiam { get; set; }
    public decimal GiaTriCuoiKy { get; set; }
}

public class Rpt_NhapXuatTonTrongKy_ChiTietDto
{
    public string? VIN { get; set; }
    public int DauKy { get; set; }
    public int Tang { get; set; }
    public int Giam { get; set; }
    public int CuoiKy { get; set; }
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
    public string? DRDtlStatus { get; set; }
    public decimal GiaTriDauKy { get; set; }
    public decimal GiaTriTang { get; set; }
    public decimal GiaTriGiam { get; set; }
    public decimal GiaTriCuoiKy { get; set; }
}

// ── 32. RptNXTQuyenDoiNo — NXT Quyền đòi nợ (9 + 28 cột) ─────────────────────

public class RptNXTQuyenDoiNoSearchFilter
{
    public DateTime? TDate_From { get; set; }
    public DateTime? TDate_To { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? VIN { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_NXT_QuyenDoiNoDto
{
    public string? BankCodeMonitor { get; set; }
    public decimal GiaTriDauKy { get; set; }
    public decimal GiaTriTangKy { get; set; }
    public decimal GiaTriGiamKy { get; set; }
    public decimal GiaTriCuoiKy { get; set; }
    public int SLDauKy { get; set; }
    public int SLTangKy { get; set; }
    public int SLGiamKy { get; set; }
    public int SLCuoiKy { get; set; }
}

public class Rpt_NXT_QuyenDoiNo_ChiTietDto
{
    public string? CARID { get; set; }
    public string? VIN { get; set; }
    public int SLDAUKY { get; set; }
    public decimal GIATRIDAUKY { get; set; }
    public int SLTANGKY { get; set; }
    public decimal GIATRITANGKY { get; set; }
    public int SLGIAMKY { get; set; }
    public decimal GIATRIGIAMKY { get; set; }
    public int SLCUOIKY { get; set; }
    public decimal GIATRICUOIKY { get; set; }
    public string? ENGINENO { get; set; }
    public string? CQNO { get; set; }
    public string? CONO { get; set; }
    public string? TRANSPORTMINUTESNO { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? GUARANTEENO { get; set; }
    public string? BANKCODE { get; set; }
    public string? BANKCODEMONITOR { get; set; }
    public DateTime? DATEOPEN { get; set; }
    public DateTime? DATEEXPIRED { get; set; }
    public DateTime? DATESTART { get; set; }
    public DateTime? DATEEND { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public decimal GUARANTEEPERCENT { get; set; }
    public decimal GUARANTEEVALUE { get; set; }
    public string? DRLISTCODE { get; set; }
    public string? TYPECRR { get; set; }
}

// ── 33 & 34. RptPayment01 & RptPayment01TCKT — Data thanh toán chậm (71 cột) ─

public class RptPayment01SearchFilter
{
    public string? GrtNo { get; set; }
    public string? VIN { get; set; }
    public DateTime? DateOpenFrom { get; set; }
    public DateTime? DateOpenTo { get; set; }
    public string? SoCode { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? OSODAppDateFrom { get; set; }
    public DateTime? OSODAppDateTo { get; set; }
    public string? Status { get; set; }
    public DateTime? DealDateFrom { get; set; }
    public DateTime? DealDateTo { get; set; }
    public DateTime? PMGDateEndFrom { get; set; }
    public DateTime? PMGDateEndTo { get; set; }
    public string? DealerCode { get; set; }
    public string? CPTCStatus { get; set; }
    public string? FlagEarlyCancel { get; set; }
    public string? FlagisHTC { get; set; }
    public string? ZoneCode { get; set; }
    public DateTime? PMGDCancelDTimeFrom { get; set; }
    public DateTime? PMGDCancelDTimeTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptPayment_01Dto
{
    public string? CARID { get; set; }
    public DateTime? OSO_APPROVEDDATE2 { get; set; }
    public DateTime? CARCANCELDATE { get; set; }
    public string? PMG_BANKCODE { get; set; }
    public DateTime? DUTYCOMPLETEDDATE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DLRCTRNO { get; set; }
    public string? FLAGDEALERCONTRACTDMS40 { get; set; }
    public DateTime? OSOD_DEPOSITDUTYENDDATE { get; set; }
    public string? PMG_BANKGUARANTEENO { get; set; }
    public DateTime? PMG_DATEOPEN { get; set; }
    public decimal PMGD_GUARANTEEVALUE { get; set; }
    public DateTime? DEBTPOLICY_PAYMENTENDDATE { get; set; }
    public DateTime? PMGD_DATESTART { get; set; }
    public DateTime? TOTALCOMPLETEDDATE { get; set; }
    public DateTime? PM1_PAYMENTENDDATE { get; set; }
    public DateTime? PM2_PAYMENTENDDATE { get; set; }
    public DateTime? PM3_PAYMENTENDDATE { get; set; }
    public decimal PMGD_GUARANTEEPERCENT { get; set; }
    public string? SOCODE { get; set; }
    public int PMG_TERMACTUAL { get; set; }
    public int PM1_DISCOUNTDAYS { get; set; }
    public int PM2_DISCOUNTDAYS { get; set; }
    public int PM3_DISCOUNTDAYS { get; set; }
    public decimal PM1_PMTDTLAMOUNT { get; set; }
    public decimal PM2_PMTDTLAMOUNT { get; set; }
    public decimal PM3_PMTDTLAMOUNT { get; set; }
    public decimal GUARANTEEDISCOUNT { get; set; }
    public string? SPECCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public decimal GUARANTEECOMPLETEDAMOUNT { get; set; }
    public decimal TOTALCOMPLETEDAMOUNT { get; set; }
    public decimal PM1_DISCOUNTPERCENT { get; set; }
    public decimal PM2_DISCOUNTPERCENT { get; set; }
    public decimal PM3_DISCOUNTPERCENT { get; set; }
    public decimal PM1_PENALTYPERCENT { get; set; }
    public decimal PM2_PENALTYPERCENT { get; set; }
    public decimal PM3_PENALTYPERCENT { get; set; }
    public decimal UNITPRICEACTUAL { get; set; }
    public string? VIN { get; set; }
    public DateTime? PMGD_DATEEXPIRED { get; set; }
    public decimal PM1_DISCOUNTVALUE { get; set; }
    public decimal PM2_DISCOUNTVALUE { get; set; }
    public decimal PM3_DISCOUNTVALUE { get; set; }
    public DateTime? COCONLY_COMPLETEDDATE { get; set; }
    public DateTime? PMG_APPROVEDDATE { get; set; }
    public decimal CMP1_AMOUNTACCUM_CBU30_CKD15 { get; set; }
    public DateTime? CMP1_PAYMENTENDDATE_CBU30_CKD15 { get; set; }
    public DateTime? PMGD_DATEEND { get; set; }
    public string? CPTCSTATUS { get; set; }
    public string? OSO_FLAGPMTDELAYDONE { get; set; }
    public DateTime? OSOD_GRTENDDATE { get; set; }
    public DateTime? CMP1_60_PAYMENTENDDATE { get; set; }
    public DateTime? CDOAPPROVEDDATE2 { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public string? MYCOLORCODE { get; set; }
    public string? MYMODELCODE { get; set; }
    public string? MYSPECCODE { get; set; }
    public DateTime? OSOD_APPROVEDDATE { get; set; }
    public string? MD_DEALERNAME { get; set; }
    public decimal DISCOUNTVALUE { get; set; }
    /// <summary>D = giá trị bảo lãnh * kỳ hạn * % chiết khấu hôm nay / 360 (mẫu TCKT).</summary>
    public decimal? DISCOUNTVALUE_D { get; set; }
    /// <summary>Lý do có đợt chưa tính được chiết khấu/phạt (mẫu TCKT).</summary>
    public string? DISCOUNTWARNING { get; set; }
    /// <summary>Tỉ lệ phải thu theo chính sách, 0..1 (mẫu TCKT).</summary>
    public decimal? DEBTPOLICY_RATIO { get; set; }
    /// <summary>Lượng phải thu theo chính sách (mẫu TCKT).</summary>
    public decimal? DEBTPOLICY_VALUE { get; set; }
    public string? FLAGEARLYCANCEL { get; set; }
    public DateTime? PM1_CREATEDDATE { get; set; }
    public DateTime? PM2_CREATEDDATE { get; set; }
    public DateTime? PM3_CREATEDDATE { get; set; }
    public decimal PM1_TOTALAMOUNT { get; set; }
    public decimal PM2_TOTALAMOUNT { get; set; }
    public decimal PM3_TOTALAMOUNT { get; set; }
    public string? ZoneCode { get; set; }
    public string? ZoneName { get; set; }
}

// ── 35. RptPenaltyPmtDelay — Tính phạt thanh toán chậm (16 cột) ─────────────

public class RptPenaltyPmtDelaySearchFilter
{
    public DateTime? ApprovedDate2From { get; set; }
    public DateTime? ApprovedDate2To { get; set; }
    public DateTime? PaymentEndDateTo { get; set; }
    public string? TTCStatus { get; set; }
    public string? SOCode { get; set; }
    public string? DealerCodeInput { get; set; }
    public string? FlagisHTC { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_Ord_SalesOrder_CalcPmtDelayPenaltyDto
{
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? SOCODE { get; set; }
    public DateTime? OSO_APPROVEDDATE2 { get; set; }
    public int TOTALAPPROVEDQUANTITY { get; set; }
    public decimal TOTALUNITPRICEACTUAL { get; set; }
    public int MAX_QTYDATEDELAYPMTCOC { get; set; }
    public int MAX_QTYDATEDELAYOPENGRM { get; set; }
    public int MAX_QTYDATEDELAYPMTGRM { get; set; }
    public int MAX_QTYDATEDELAY60PMT { get; set; }
    public int MAX_QTYDATEDELAY100PMT { get; set; }
    public int MAX_QTYDELAY40PMTREMAIN { get; set; }
    public int TOTALDATEPENALTY { get; set; }
    public decimal MDC_PENALTYPERCENT { get; set; }
    public decimal AMOUNTPENALTYTTC { get; set; }
    public decimal PENALIZEACTUAL { get; set; }
}

// ── 36. RptPivotDlrCtmVisit — Pivot khách thăm showroom (16 cột) ────────────

public class RptPivotDlrCtmVisitSearchFilter
{
    public DateTime? VisitDateFrom { get; set; }
    public DateTime? VisitDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptPivot_DlrCtmVisitDto
{
    public string? CTMVISITCODE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? MODELCODE { get; set; }
    public string? GENDER { get; set; }
    public string? RANGEAGECODE { get; set; }
    public string? FLAGACTIVE { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? CREATEDBY { get; set; }
    public DateTime? VISITDTIME { get; set; }
    public DateTime? LOGLUDATETIME { get; set; }
    public string? LOGLUBY { get; set; }
    public string? DEALERNAME { get; set; }
    public string? MODELNAME { get; set; }
    public string? RANGEAGENAME { get; set; }
    public decimal TOTAL { get; set; }
    public string? GENDERNAME { get; set; }
}

// ── 37. RptPivotDlrTestDriver — Pivot khách lái thử xe (32 cột) ─────────────

public class RptPivotDlrTestDriverSearchFilter
{
    public DateTime? DriverDateFrom { get; set; }
    public DateTime? DriverDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? DriverTestStatus { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptPivot_Dlr_TestDriverDto
{
    public string? DRIVETESTCODE { get; set; }
    public string? CUSTOMERCODE { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DRIVERLICENSENO { get; set; }
    public string? MODELCODE { get; set; }
    public string? GENDER { get; set; }
    public string? RANGEAGECODE { get; set; }
    public string? FLAGACTIVE { get; set; }
    public DateTime? CREATEDDATE { get; set; }
    public string? CREATEDBY { get; set; }
    public DateTime? DRIVEDTIME { get; set; }
    public DateTime? APPROVEDDATE { get; set; }
    public string? APPROVEDBY { get; set; }
    public string? DRIVERTESTSTATUS { get; set; }
    public DateTime? LOGLUDATETIME { get; set; }
    public string? LOGLUBY { get; set; }
    public string? DRVTESTPLATENO { get; set; }
    public string? DRIVERTESTTYPE { get; set; }
    public string? DRIVERTESTGROUP { get; set; }
    public string? DEALERNAME { get; set; }
    public string? MODELNAME { get; set; }
    public string? RANGEAGENAME { get; set; }
    public string? DDCFULLNAME { get; set; }
    public string? DDCFULLNAMEEN { get; set; }
    public string? DDCADDRESS { get; set; }
    public string? DDCPHONENO { get; set; }
    public string? DDCTAXCODE { get; set; }
    public string? DDCEMAIL { get; set; }
    public string? DDCIDCARDNO { get; set; }
    public string? DDCIDCARDTYPE { get; set; }
    public decimal TOTAL { get; set; }
    public string? GENDERNAME { get; set; }
}

// ── 38. RptPivotPlanRetail — Pivot dự kiến bán lẻ (36 cột) ──────────────────

public class RptPivotPlanRetailSearchFilter
{
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? PlanMonth { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PivotPlanRetailDto
{
    public string? DealerCode { get; set; }
    public string? MD_DealerName { get; set; }
    public string? PlanMonth { get; set; }
    public int PlanTimes { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? AreaCode { get; set; }
    public string? PRStatus { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public decimal QtyInv { get; set; }
    public decimal QtyDelivery { get; set; }
    public decimal QtyBODelivery { get; set; }
    public decimal QtyAvailDealer { get; set; }
    public decimal QtyCtrSignTarget { get; set; }
    public decimal QtyNewSignInMonth { get; set; }
    public decimal QtyNewSignInDay { get; set; }
    public decimal QtyNewSignPerTarget { get; set; }
    public decimal QtyCtrInv { get; set; }
    public decimal QtyCtrMatchCarInv { get; set; }
    public decimal QtyCtrNoMatchCar { get; set; }
    public decimal QtyCarNotMatchCtrInv { get; set; }
    public decimal QtyPlan1st { get; set; }
    public decimal QtyPlan2nd { get; set; }
    public decimal QtyPlan3rd { get; set; }
    public decimal QtyPlan4th { get; set; }
    public decimal QtyPlan5th { get; set; }
    public decimal QtyPlan6th { get; set; }
    public decimal QtyRetailed { get; set; }
    public decimal QtyAvgRetailDay { get; set; }
    public decimal QtyRetailedPerPlan { get; set; }
    public decimal QtyRetailAndCtr { get; set; }
    public decimal QtyRetailAndCtrPerPlan { get; set; }
    public decimal QtyPlanInvMonth { get; set; }
    public decimal TOTAL { get; set; }
}

// ── 39. RptPivotQLDatHangTraHang — Pivot QL đặt hàng / trả hàng (17 cột) ────

public class RptPivotQLDatHangTraHangSearchFilter
{
    public string? OrderNo { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public DateTime? ApprDTimeFrom { get; set; }
    public DateTime? ApprDTimeTo { get; set; }
    public string? ModelCode { get; set; }
    public string? OrderStatusQtyReturn { get; set; }
    public string? OrdMonth { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_Statistic_MnfPlOrderDto
{
    public string? ORDERNO { get; set; }
    public string? MODELCODE { get; set; }
    public string? COLORCODE { get; set; }
    public string? SPECCODE { get; set; }
    public int QTYORDMONTHN0 { get; set; }
    public int QTYAPPRMONTHN0 { get; set; }
    public DateTime? CREATEDTIME { get; set; }
    public DateTime? APPRDTIME { get; set; }
    public string? ORDMONTH { get; set; }
    public string? APPRMONTH { get; set; }
    public string? MODELNAME { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? COLORNAME { get; set; }
    public string? OCNCODE { get; set; }
    public int QTYVINPL { get; set; }
    public int QTYREMAIN { get; set; }
    public string? TTDonHang { get; set; }
}

// ── 40. RptPivotRearrangeCB — Pivot điều chuyển đóng thùng (11 cột) ──────────

public class RptPivotRearrangeCBSearchFilter
{
    public DateTime? TDate { get; set; }
    public string? StorageCodeTo { get; set; }
    public string? StoRearCBNo { get; set; }
    public string? VIN { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptPivot_RearrangeCBDto
{
    public string? Range_Date { get; set; }
    public decimal TOTAL { get; set; }
    public string? ttVIN { get; set; }
    public string? StoRearCBNo { get; set; }
    public string? StorageCodeTo { get; set; }
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorIntNameVN { get; set; }
    public string? ColorExtNameVN { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? SCDLoaiThung { get; set; }
}

// ── 41. RptPivotShippingReport — Pivot thống kê Shipping (45 cột) ────────────

public class RptPivotShippingReportSearchFilter
{
    public string? VIN { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? PackingListNo { get; set; }
    public string? ContractNo { get; set; }
    public string? DeclarationNo { get; set; }
    public string? CarId { get; set; }
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? StorageCodeCurrent { get; set; }
    public DateTime? ShippingDateStartFrom { get; set; }
    public DateTime? ShippingDateStartTo { get; set; }
    public DateTime? ShippingDateEndFrom { get; set; }
    public DateTime? ShippingDateEndTo { get; set; }
    public DateTime? CQStartDateFrom { get; set; }
    public DateTime? CQStartDateTo { get; set; }
    public DateTime? CTPLCreatedDateFrom { get; set; }
    public DateTime? CTPLCreatedDateTo { get; set; }
    public DateTime? CODateFrom { get; set; }
    public DateTime? CODateTo { get; set; }
    public string? FlagConfirmTkng { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Car_VIN_ShippingRptDto
{
    public string? VIN { get; set; }
    public string? EngineNo { get; set; }
    public string? ModelCode { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? SpecCode { get; set; }
    public string? ColorCode { get; set; }
    public string? ProductionMonth { get; set; }
    public string? VINYear { get; set; }
    public string? StorageCodeCurrent { get; set; }
    public string? StorageCodeInit { get; set; }
    public DateTime? StoreDate { get; set; }
    public DateTime? StoreDateExpected { get; set; }
    public DateTime? CQStartDate { get; set; }
    public DateTime? CQEndDate { get; set; }
    public DateTime? CQExpectedDate { get; set; }
    public DateTime? CQEndDateExpected { get; set; }
    public DateTime? CustomsClearanceDate { get; set; }
    public DateTime? CCDateExpected { get; set; }
    public DateTime? CODate { get; set; }
    public DateTime? CODateExpected { get; set; }
    public string? Remark { get; set; }
    public DateTime? DocDeliveryReqDate { get; set; }
    public string? CTPLPackingListNo { get; set; }
    public string? CTPLDeclarationNo { get; set; }
    public string? CTPLPortCode { get; set; }
    public DateTime? CTPLShippingDateStart { get; set; }
    public DateTime? CTPLShippingDateEnd { get; set; }
    public DateTime? CTPLShippingDateEndExpected { get; set; }
    public DateTime? CTDOpenDate { get; set; }
    public DateTime? CTTTaxPaymentDate { get; set; }
    public string? ContractNo { get; set; }
    public string? BankName { get; set; }
    public string? CCCarId { get; set; }
    public string? CCDealerCode { get; set; }
    public decimal CCUnitPriceActual { get; set; }
    public string? CCFlagEarlyCancel { get; set; }
    public string? FlagIsOnWay { get; set; }
    public string? src_RearCBStatus { get; set; }
    public decimal TOTAL { get; set; }
    public string? COYear { get; set; }
    public string? Color_Ext_Code { get; set; }
    public string? Color_Ext_Name_Vn { get; set; }
    public string? Color_Int_Code { get; set; }
    public string? Color_Int_Name { get; set; }
    public string? Spec_Desc { get; set; }
    public string? AC_Spec_Desc { get; set; }
}

// ── 42 & 43. RptPivotTransPlan & RptPivotTransPlanF — Pivot KH vận chuyển (18 cột)

public class RptPivotTransPlanSearchFilter
{
    public DateTime? ExpectedDateFrom { get; set; }
    public DateTime? ExpectedDateTo { get; set; }
    public DateTime? SDMDlvStartDateFrom { get; set; }
    public DateTime? SDMDlvStartDateTo { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PivotTransPlanDto
{
    public string? VIN { get; set; }
    public string? MODELCODE { get; set; }
    public DateTime? NGAYCHUNGCHUNG { get; set; }
    public string? MCMMODELNAME { get; set; }
    public string? MDDEALERNAME { get; set; }
    public string? MDDEALERCODE { get; set; }
    public string? STORAGECODE { get; set; }
    public string? TRANSPORTERCODE { get; set; }
    public string? TRANSPORTERNAME { get; set; }
    public string? TENTINHGIAO { get; set; }
    public string? TENTINHNHAN { get; set; }
    public string? TENHUYENGIAO { get; set; }
    public string? TENHUYENNHAN { get; set; }
    public string? TINHGIAO_HUYENGIAO { get; set; }
    public string? TINHNHAN_HUYENNHAN { get; set; }
    public string? FLAG_CHUNGCHUNG { get; set; }
    public decimal TOTAL { get; set; }
    public DateTime? NGAYVT { get; set; }
}

// ── 44. RptPlanRetail — Quản lý dự kiến bán lẻ (19 + 31 cột) ─────────────────

public class RptPlanRetailSearchFilter
{
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public DateTime? ApproveDateFrom { get; set; }
    public DateTime? ApproveDateTo { get; set; }
    public DateTime? CreateDateFrom { get; set; }
    public DateTime? CreateDateTo { get; set; }
    public string? PRStatus { get; set; }
    public string? PlanMonth { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public int? PlanTimes { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PlanRetailDto
{
    public long MyIdxSeq { get; set; }
    public string? DealerCode { get; set; }
    public string? md_DealerName { get; set; }
    public string? PlanMonth { get; set; }
    public int PlanTimes { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? AreaCode { get; set; }
    public string? Remark { get; set; }
    public string? PRStatus { get; set; }
    public DateTime? CreateDTime { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? ApproveDTime { get; set; }
    public string? ApproveBy { get; set; }
    public DateTime? CancelDTime { get; set; }
    public string? CancelBy { get; set; }
    public DateTime? UpdateDTime { get; set; }
    public string? UpdateBy { get; set; }
    public DateTime? UnapproveDTime { get; set; }
    public string? UnapproveBy { get; set; }
}

public class Rpt_PlanRetailDtlDto
{
    public long MyIdxSeq { get; set; }
    public string? DealerCode { get; set; }
    public string? PlanMonth { get; set; }
    public int PlanTimes { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public decimal QtyInv { get; set; }
    public decimal QtyDelivery { get; set; }
    public decimal QtyBODelivery { get; set; }
    public decimal QtyAvailDealer { get; set; }
    public decimal QtyCtrSignTarget { get; set; }
    public decimal QtyNewSignInMonth { get; set; }
    public decimal QtyNewSignInDay { get; set; }
    public decimal QtyNewSignPerTarget { get; set; }
    public decimal QtyCtrInv { get; set; }
    public decimal QtyCtrMatchCarInv { get; set; }
    public decimal QtyCtrNoMatchCar { get; set; }
    public decimal QtyCarNotMatchCtrInv { get; set; }
    public decimal QtyPlan1st { get; set; }
    public decimal QtyPlan2nd { get; set; }
    public decimal QtyPlan3rd { get; set; }
    public decimal QtyPlan4th { get; set; }
    public decimal QtyPlan5th { get; set; }
    public decimal QtyPlan6th { get; set; }
    public decimal QtyRetailed { get; set; }
    public decimal QtyAvgRetailDay { get; set; }
    public decimal QtyRetailedPerPlan { get; set; }
    public decimal QtyRetailAndCtr { get; set; }
    public decimal QtyRetailAndCtrPerPlan { get; set; }
    public decimal QtyPlanInvMonth { get; set; }
}
