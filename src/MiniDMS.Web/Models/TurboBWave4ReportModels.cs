namespace MiniDMS.Services;

// ═══════════════════════════════════════════════════════════════════════════
// DTOs & Search Filters cho 15 Báo cáo Rpt* tiếp theo (#45..#59) — MiniDMS Turbo-B Wave 4
// Port 1:1 từ 2023.3.DMS.Sales (idn.DMSSales.Common\Models\DMSSales)
// ═══════════════════════════════════════════════════════════════════════════

public static class TurboBWave4Errors
{
    // 100% hằng số đối chiếu từng ký tự từ 12.Dev.Common\idn.DMSSales.Constants\Error.*.cs
    public const string Rpt_PmtGuaranteeBankMarketSum_01_InvalidInput = "ErridNDMSSales.Rpt_PmtGuaranteeBankMarketSum_01_InvalidInput";
    public const string Rpt_PmtPaymentDtl_ByDealer_HQ = "ErridNDMSSales.Rpt_PmtPaymentDtl_ByDealer_HQ";
    public const string Rpt_PmtPaymentDtl_ByDealer_Get = "ErridNDMSSales.Rpt_PmtPaymentDtl_ByDealer_Get";
    public const string Rpt_PmtPaymentLoanBankMarketSum_01_InvalidInput = "ErridNDMSSales.Rpt_PmtPaymentLoanBankMarketSum_01_InvalidInput";
    public const string Rpt_PrincipleContract_Get = "ErridNDMSSales.Rpt_PrincipleContract_Get";
    public const string Rpt_ProfileGuaranteeEffect_InvalidApprovedDateFrom = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidApprovedDateFrom";
    public const string Rpt_ProfileGuaranteeEffect_InvalidApprovedDateTo = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidApprovedDateTo";
    public const string Rpt_ProfileGuaranteeEffect_InvalidMortageEndDateFrom = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidMortageEndDateFrom";
    public const string Rpt_ProfileGuaranteeEffect_InvalidMortageEndDateTo = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidMortageEndDateTo";
    public const string Rpt_ProfileGuaranteeEffect_InvalidDateStartFrom = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidDateStartFrom";
    public const string Rpt_ProfileGuaranteeEffect_InvalidDateStartTo = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidDateStartTo";
    public const string Rpt_ProfileGuaranteeEffect_InvalidDateEndFrom = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidDateEndFrom";
    public const string Rpt_ProfileGuaranteeEffect_InvalidDateEndTo = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidDateEndTo";
    public const string Rpt_ProfileGuaranteeEffect_InvalidPaymentEndDateTo = "ErridNDMSSales.Rpt_ProfileGuaranteeEffect_InvalidPaymentEndDateTo";
    public const string Mng_Quota_Get = "ErridNDMSSales.Mng_Quota_Get";
    public const string Rpt_ReportCarDocReq_InvalidInput_CVMortageEndDate = "ErridNDMSSales.Rpt_ReportCarDocReq_InvalidInput_CVMortageEndDate";
    public const string RptStatistic_DealerStock_21_InvalidInput = "ErridNDMSSales.RptStatistic_DealerStock_21_InvalidInput";
    public const string Rpt_Revenue_HTCInvoice_Get = "ErridNDMSSales.Rpt_Revenue_HTCInvoice_Get";
    public const string Rpt_Sale_BaoCaoTongHopGet_InvalidInput = "ErridNDMSSales.Rpt_Sale_BaoCaoTongHopGet_InvalidInput";
    public const string Rpt_SalesBalanceOrder_Get = "ErridNDMSSales.Rpt_SalesBalanceOrder_Get";
    public const string RptSales_CtmCare_01_InvalidDeliveryDateFrom = "ErridNDMSSales.RptSales_CtmCare_01_InvalidDeliveryDateFrom";
    public const string RptSales_CtmCare_01_InvalidDeliveryDateTo = "ErridNDMSSales.RptSales_CtmCare_01_InvalidDeliveryDateTo";
    public const string RptSales_CtmCare_01_InvalidCreateDealDateFrom = "ErridNDMSSales.RptSales_CtmCare_01_InvalidCreateDealDateFrom";
    public const string RptSales_CtmCare_01_InvalidCreateDealDateTo = "ErridNDMSSales.RptSales_CtmCare_01_InvalidCreateDealDateTo";
    public const string RptSales_CtmCare_01_InvalidCtmCareUpdDateFrom = "ErridNDMSSales.RptSales_CtmCare_01_InvalidCtmCareUpdDateFrom";
    public const string RptSales_CtmCare_01_InvalidCtmCareUpdDateTo = "ErridNDMSSales.RptSales_CtmCare_01_InvalidCtmCareUpdDateTo";
    public const string RptSales_Delivery_01_InvalidGroupByList = "ErridNDMSSales.RptSales_Delivery_01_InvalidGroupByList";
    public const string RptSales_Delivery_01_Get = "ErridNDMSSales.RptSales_Delivery_01_Get";
    public const string Rpt_SalesExpectedTarget_Get = "ErridNDMSSales.Rpt_SalesExpectedTarget_Get";
    public const string RptSales_Period_01_GroupByModeCode = "ErridNDMSSales.RptSales_Period_01_GroupByModeCode";
    public const string RptSales_Period_01_Get = "ErridNDMSSales.RptSales_Period_01_Get";
    public const string RptStatistic_HTCStockOut02X_InvalidGroupByList = "ErridNDMSSales.RptStatistic_HTCStockOut02X_InvalidGroupByList";
    public const string RptStatistic_HTCStockOut02_Get = "ErridNDMSSales.RptStatistic_HTCStockOut02_Get";
}

// ── 45. RptPmtGuaranteeBankMarketSum01 — Tổng hợp thị phần bảo lãnh ngân hàng ──

public class RptPmtGuaranteeBankMarketSum01SearchFilter
{
    public DateTime? OpenDateFrom { get; set; }
    public DateTime? OpenDateTo { get; set; }
    public string? Dealer { get; set; }
    public string? Bank { get; set; }
    public string? GuaranteeType { get; set; }
    public string? FlagHTC { get; set; }
    public string? GrtPaidStatus { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PmtGuaranteeBankMarketSum_01Dto
{
    public string BANKCODEPARENT { get; set; } = "";
    public string? BANKNAME { get; set; }
    public string MONTHOPEN { get; set; } = "";
    public decimal TOTALAMOUNT { get; set; }
    public decimal MARKETPERCENT { get; set; }
    public decimal FEEAVG { get; set; }
}

public class Rpt_PmtGuaranteeBankMarketSum_01DetailDto
{
    public string GUARANTEE_NO { get; set; } = "";
    public string? BANKGUARANTEENO { get; set; }
    public string? BANKCODE { get; set; }
    public string? BANKCODEPARENT { get; set; }
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? GUARANTEETYPE { get; set; }
    public string? GUARANTEESTATUS { get; set; }
    public DateTime DATEOPEN { get; set; }
    public DateTime? DATEEND { get; set; }
    public string MONTHOPEN { get; set; } = "";
    public decimal TOTALAMOUNT { get; set; }
    public decimal FEE { get; set; }
    public decimal TOTALAMOUNTFEE { get; set; }
    public string? FLAGISHTC { get; set; }
}

// ── 46. RptPmtPaymentDtlByDealer — Công nợ chi tiết đại lý ───────────────────

public class RptPmtPaymentDtlByDealerSearchFilter
{
    public string? DealerCodeInput { get; set; }
    public string? RptYear { get; set; }
    public DateTime? RptDateStart { get; set; }
    public DateTime? RptDateEnd { get; set; }
    public string? FlagIsHTC { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PmtPaymentDtl_ByDealerDto
{
    public string cc_DealerCode { get; set; } = "";
    public string CARID { get; set; } = "";
    public string? MCS_SPECDESCRIPTION { get; set; }
    public string? OSOD_SOCODE { get; set; }
    public DateTime? PERIODBEGIN_OSOD_APPROVEDDATE { get; set; }
    public DateTime? PERIODBEGIN_CDOD_DELIVERYOUTDATE { get; set; }
    public DateTime? PERIODBEGIN_VHI_HTCINVOICEDATE { get; set; }
    public DateTime? PERIODBEGIN_CV_MORTAGEENDDATE { get; set; }
    public decimal UnitPriceActual { get; set; }
    public decimal GiaCCDK { get; set; }
    public decimal GiaCCPS { get; set; }
    public decimal GiaCCCK { get; set; }
    public decimal TOTALAMONTBEGINBEFOREDATEAPPR { get; set; }
    public decimal TOTALAMONTBEGINAFTERDATEAPPR { get; set; }
    public decimal PERIODBEGIN_NOPMT { get; set; }
    public DateTime? PERIODIN_APPROVEDDATE { get; set; }
    public DateTime? PERIODIN_CDOD_DELIVERYOUTDATE { get; set; }
    public DateTime? PERIODIN_VHI_HTCINVOICEDATE { get; set; }
    public DateTime? PERIODIN_CV_MORTAGEENDDATE { get; set; }
    public decimal TOTALAMOUNTIN { get; set; }
    public DateTime? PERIODEND_OSOD_APPROVEDDATE { get; set; }
    public DateTime? PERIODEND_CDOD_DELIVERYOUTDATE { get; set; }
    public DateTime? PERIODEND_VHI_HTCINVOICEDATE { get; set; }
    public DateTime? PERIODEND_CV_MORTAGEENDDATE { get; set; }
    public decimal PERIODEND_TOTALAMONTGUARANTEE { get; set; }
    public decimal PERIODEND_TOTALPMTCOC { get; set; }
    public decimal PERIODEND_TOTALPMTCOC_VTC { get; set; }
    public decimal PERIODEND_TOTALPMTCOC_VV { get; set; }
    public decimal PERIODEND_TOTALNOPMTCOC { get; set; }
    public DateTime? DEPOSITDUTYENDDATE { get; set; }
    public decimal PERIODEND_NODATESTARTGUARANTEEVALUE_NOHTCINVOICEDATE { get; set; }
    public decimal PERIODEND_NODATESTARTGUARANTEEVALUE_HTCINVOICEDATE { get; set; }
    public decimal PERIODEND_GUARANTEEVALUE { get; set; }
    public DateTime? DATESTART { get; set; }
    public DateTime? DATEEXPIRED { get; set; }
    public decimal PERIODEND_GUARANTEEVALUETCG { get; set; }
    public DateTime? LOANSUPPORTDATEEND { get; set; }
}

// ── 47. RptPmtPaymentLoanBankMarketSum01 — Tổng hợp thị phần thanh toán vay NH ─

public class RptPmtPaymentLoanBankMarketSum01SearchFilter
{
    public DateTime? MoneyIncomeFrom { get; set; }
    public DateTime? MoneyIncomeTo { get; set; }
    public string? Dealer { get; set; }
    public string? Bank { get; set; }
    public string? FlagHTC { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PmtPaymentLoanBankMarketSum_01Dto
{
    public string BANKCODEPARENT { get; set; } = "";
    public string? BANKNAME { get; set; }
    public string PAYMENTENDMONTH { get; set; } = "";
    public decimal TOTALAMOUNT { get; set; }
    public decimal MARKETPERCENT { get; set; }
    public decimal INTERESTRATEAVG { get; set; }
}

public class Rpt_PmtPaymentLoanBankMarketSum_01DetailDto
{
    public string PAYMENTNO { get; set; } = "";
    public string? BANKLENDING { get; set; }
    public string? BANKCODEPARENT { get; set; }
    public string? DEALERCODE { get; set; }
    public DateTime? PAYMENTENDDATE { get; set; }
    public string PAYMENTENDMONTH { get; set; } = "";
    public decimal TOTALAMOUNT { get; set; }
    public decimal INTERESTRATE { get; set; }
    public string? PAYMENTSTATUS { get; set; }
    public string? BANKCODERECEIVE { get; set; }
    public string? BANKNAMERECEIVE { get; set; }
    public string? BANKCODESEND { get; set; }
    public string? BANKNAMESEND { get; set; }
    public string? FUNDS { get; set; }
}

// ── 48. RptPrincipleContract — Quản lý thông tin HĐNT ────────────────────────

public class RptPrincipleContractSearchFilter
{
    public string? PrincipleContractNo { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? PrincipleContractDateFrom { get; set; }
    public DateTime? PrincipleContractDateTo { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public string? NPPSignStatus { get; set; }
    public string? DealerSignStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_PrincipleContractDto
{
    public int MyIdxSeq { get; set; }
    public string PrincipleContractNo { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public DateTime? PrincipleContractDate { get; set; }
    public DateTime? PrincipleContractExpectedDate { get; set; }
    public string? BankInfo { get; set; }
    public string? Representative { get; set; }
    public string? JobTitle { get; set; }
    public DateTime CreateDTime { get; set; }
    public string? CreateBy { get; set; }
    public string? DealerSignStatus { get; set; }
    public DateTime? DealerSignDTime { get; set; }
    public string? DealerSignBy { get; set; }
    public string? NPPSignStatus { get; set; }
    public DateTime? NPPSignDTime { get; set; }
    public string? NPPSignBy { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
    public string? FileUrl { get; set; }
    public string FlagActive { get; set; } = "1";
    public DateTime LogLUDateTime { get; set; }
    public string? LogLUBy { get; set; }
}

// ── 49. RptProfileGuaranteeEffect — Hồ sơ hiệu lực bảo lãnh (42 cột) ─────────

public class RptProfileGuaranteeEffectSearchFilter
{
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    public string? StatusMortageEnd { get; set; }
    public string? TypeReport { get; set; }
    public DateTime? MortageEndDateFrom { get; set; }
    public DateTime? MortageEndDateTo { get; set; }
    public DateTime? DateStartFrom { get; set; }
    public DateTime? DateStartTo { get; set; }
    public DateTime? DateEndFrom { get; set; }
    public DateTime? DateEndTo { get; set; }
    public string? DocumentsStatus { get; set; }
    public string? GrtBankCode { get; set; }
    public DateTime? PaymentEndDateTo { get; set; }
    public string? VIN { get; set; }
    public string? CarId { get; set; }
    public string? DealerCodeInput { get; set; }
    public string? DlrCtrNo { get; set; }
    public string? SOCode { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_ProfileGuaranteeEffectDto
{
    public string cc_CarId { get; set; } = "";
    public string? cv_VIN { get; set; }
    public string? cv_EngineNo { get; set; }
    public string? cv_CONo { get; set; }
    public DateTime? osod_ApprovedDate { get; set; }
    public string? mcs_SpecDescription { get; set; }
    public decimal cc_UnitPriceActual { get; set; }
    public decimal pgd_GuaranteeValue { get; set; }
    public DateTime? pgd_DateStart { get; set; }
    public DateTime? pgd_DateEnd { get; set; }
    public decimal GuarenteePmtAmount_AF { get; set; }
    public decimal GuaranteeValue_Remain { get; set; }
    public string? pg_BankGuaranteeNo { get; set; }
    public string? pg_GuaranteeType { get; set; }
    public string? pg_BankCode { get; set; }
    public string? pg_BankCodeMonitor { get; set; }
    public DateTime? pg_DateOpen { get; set; }
    public DateTime? pg_DateExpired { get; set; }
    public int? pg_TermActual { get; set; }
    public string? ct_lrCtrNo { get; set; }
    public string? cc_SOCode { get; set; }
    public DateTime? cdod_DeliveryOutDate { get; set; }
    public DateTime? sdm_DlvEndDate { get; set; }
    public string? ctm_TransportMinutesNo { get; set; }
    public DateTime? ctm_HTCAppr2DateTime { get; set; }
    public string? vhtci_HTCInvoiceCode { get; set; }
    public string? vtcgi_TCGInvoiceCode { get; set; }
    public string? cv_InvoiceNoFactory { get; set; }
    public string? cv_InvoiceFactorySearch { get; set; }
    public string? md_DealerCode { get; set; }
    public string? md_DealerName { get; set; }
    public string? TextReport { get; set; }
    public DateTime? cv_MortageEndDate { get; set; }
    public string? cv_MortageBankCode { get; set; }
    public string? vattcg_TCGInvoiceCode { get; set; }
    public DateTime? vattcg_TCGInvoiceDate { get; set; }
    public string? vattcg_TCGInvoiceNo { get; set; }
    public string? vattcg_OS_HDDT_InvoiceCode { get; set; }
    public string? vathtc_HTCInvoiceCode { get; set; }
    public DateTime? vathtc_HTCInvoiceDate { get; set; }
    public string? vathtc_HTCInvoiceNo { get; set; }
    public string? vathtc_OS_HDDT_InvoiceCode { get; set; }
}

// ── 50. RptQuotaForDealer — Theo dõi Quota từng đại lý (Mng_Quota) ───────────

public class RptQuotaForDealerSearchFilter
{
    public string? DealerCode { get; set; }
    public string? SpecCode { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_QuotaForDealerDto
{
    public string DealerCode { get; set; } = "";
    public string? md_DealerName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? mcm_ModelCode { get; set; }
    public string? mcm_ModelName { get; set; }
    public string? mcs_SpecDescription { get; set; }
    public decimal QtyQuota { get; set; }
    public string FlagActive { get; set; } = "1";
    public string? UpdateBy { get; set; }
    public DateTime? UpdateDTime { get; set; }
    public DateTime LogLUDateTime { get; set; }
    public string? LogLUBy { get; set; }
}

// ── 51. RptReportCarDocReq — Báo cáo đề nghị giấy tờ ─────────────────────────

public class RptReportCarDocReqSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? Status { get; set; }
    public string? VinNo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_ReportCarDocReqDto
{
    public int INDEX { get; set; }
    public string VIN { get; set; } = "";
    public string? MODELCODE { get; set; }
    public string? ENGINENO { get; set; }
    public DateTime? MORTAGEENDDATE { get; set; }
    public string? BILLNO { get; set; }
    public string? STATUSMORTAGEEND { get; set; }
    public DateTime? DRFULLDOCDATE { get; set; }
    public DateTime? DREXPECTEDDATE { get; set; }
    public DateTime? REDEEMDATE { get; set; }
    public string? TYPECB { get; set; }
    public string? LOAITHUNG { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? LOCATION { get; set; }
    public DateTime? INSPECTIONDATE { get; set; }
    public string? DECLARATIONNO { get; set; }
    public DateTime? DOCDELIVERYREQDATE { get; set; }
    public decimal? TCGUNITPRICE { get; set; }
    public DateTime? TAXPAYMENTDATE { get; set; }
    public string? FGFORMNO { get; set; }
    public DateTime? ISSUEDDATE { get; set; }
    public string? QCNO { get; set; }
    public string? CLEARANCEFORMNO { get; set; }
    public DateTime? CLEARANCEFORMDATE { get; set; }
    public string? CABINCERTIFICATENO { get; set; }
    public string? CABINCONO { get; set; }
    public string? CABININVOICENO { get; set; }
    public DateTime? CABININVOICEDATE { get; set; }
    public DateTime? CABINCERTIFICATEDATE { get; set; }
    public decimal? TINVOICEPRICE { get; set; }
    public string? FLAGSELLOSHTC { get; set; }
    public string? FLAGINVOICEADJ { get; set; }
    public string? HANDOVERBANKCODE { get; set; }
    public string? INVOICEFACTORYSEARCH { get; set; }
    public string? FLAGISHTC { get; set; }
    public string? INVOICENOTRANSFERRED { get; set; }
    public DateTime? INVOICETRANSFERREDDATE { get; set; }
    public string? INVOICETRANSFERREDSEARCH { get; set; }
    public string? BATTERYNO { get; set; }
    public string? FLAGDOCREQ { get; set; }
    public string? AVNCODE { get; set; }
    public DateTime? AVNDATE { get; set; }
    public DateTime? AVNDATEIMPORT { get; set; }
    public string? INVOICESPECNAME { get; set; }
    public string? PRODUCTIONYEARACTUAL { get; set; }
    public string? VINYEAR { get; set; }
    public string? CDRLDRLISTCODE { get; set; }
    public DateTime? CDRLCREATEDDATE { get; set; }
    public DateTime? PGDDATESTART { get; set; }
    public string? PGDGUARANTEENO { get; set; }
    public string? CDRDDRDTLSTATUS { get; set; }
    public string? MBBANKNAME { get; set; }
    public string? MCSSPECDESCRIPTION { get; set; }
}

// ── 52. RptRevenueHTCInvoice — Doanh thu hóa đơn HTC theo 12 tháng ───────────

public class RptRevenueHTCInvoiceSearchFilter
{
    public string? strnrptYear { get; set; }
    public string? TypeReport { get; set; } = "0"; // 0=Theo Đại lý, 1=Theo Spec
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_Revenue_HTCInvoiceDto
{
    public string? DEALERCODE { get; set; }
    public string? DEALERNAME { get; set; }
    public string? COMPANYNAME { get; set; }
    public string? MODELCODE { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? ASSEMBLYSTATUS { get; set; }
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
    public int SOLUONG { get; set; }
    public decimal TONGDOANHTHU { get; set; }
}

// ── 53. RptSaleBaoCaoTongHopGet — Báo cáo tổng hợp theo đại lý ───────────────

public class RptSaleBaoCaoTongHopGetSearchFilter
{
    public DateTime? TDateReport { get; set; }
    public string? ZoneCode { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_Sale_BaoCaoTongHopGetDto
{
    public int Index { get; set; }
    public string DealerCode { get; set; } = "";
    public string AreaPrefix { get; set; } = "";
    public string ZoneCode { get; set; } = "";
    public string ZoneName { get; set; } = "";
    public int Sale_DoanhSoBanHang { get; set; }
    public int Sale_BanLe { get; set; }
    public int Sale_BanXeTaxi { get; set; }
    public int Sale_BanNgang { get; set; }
    public int Sale_DoanhSoTTC { get; set; }
    public int Sale_XeBanTaiTinh { get; set; }
    public int Sale_TVBH { get; set; }
    public int Sale_TonKho { get; set; }
    public int Sale_XeChuaGiaoTrongHD { get; set; }
    public int Sale_BOTon { get; set; }
    public int Sale_NhapKhoHTC { get; set; }
    public int Sale_MuaNgang { get; set; }
    public int Sale_TonKhoNamTruoc { get; set; }
    public int Sale_DoanhSoBanHangNamTruoc { get; set; }
    public int Sale_DoanhSoBanHangThangTruoc { get; set; }
    public int Sale_TonKho6Thang { get; set; }
    public int Sale_PhatSinhTrongKy { get; set; }
    public int CarSv_LuotXeDV { get; set; }
    public int CarSv_LuotXeHyundai { get; set; }
    public decimal CarSv_DoanhThuDV { get; set; }
    public decimal CarSv_DoanhThuHyundai { get; set; }
    public int CarSv_LuotXeHyundaiTaiTinh { get; set; }
    public int HCC_TongKN { get; set; }
    public int HCC_KNXuLy { get; set; }
    public int HCC_KNBanHang { get; set; }
    public int HCC_KNDichVu { get; set; }
    public int HCC_KNHTC { get; set; }
}

// ── 54. RptSalesBalanceOrder — Cân đối BH - ĐH - SX - TK ────────────────────

public class RptSalesBalanceOrderSearchFilter
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? ReportType { get; set; }
    public string? SBONo { get; set; }
    public string? ModelCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_SalesBalanceOrderDto
{
    public int Index { get; set; }
    public string SBONo { get; set; } = "";
    public string PeriodDate { get; set; } = "";
    public string FlagIsMonth { get; set; } = "1";
    public DateTime CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public int QtyBalanceHTC { get; set; }
    public int QtyBalanceHTMV { get; set; }
    public int QtyBalanceDL { get; set; }
    public int QtyBalanceHTC_HTMV_DL { get; set; }
    public int QtyOrderApprove { get; set; }
    public int QtySoldInPeriod { get; set; }
}

public class Rpt_SalesBalanceOrderDtlDto
{
    public string SBONo { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public int QtyBlance_HTC { get; set; }
    public int QtyBlance_HTMV { get; set; }
    public int QtyBalance_DL { get; set; }
    public int TonCuoiChuaGiao { get; set; }
    public int PHATSINHTRONGKY { get; set; }
    public int PHATSINHCUNGKY { get; set; }
    public decimal Avg_Sales12M { get; set; }
    public int Sum_Sales12M { get; set; }
    public int Qty_BOBalance { get; set; }
    public int Total_SpecOrder { get; set; }
    public int QTYPLAN_Now { get; set; }
    public int QTYPLAN_Next { get; set; }
    public int QtyLXX_HTC { get; set; }
    public int Total_QtyMN { get; set; }
    public int Total_QtyMAG { get; set; }
    public int QtySold { get; set; }
    public decimal QtySalesTarget { get; set; }
    public decimal QtyTargetWholesale { get; set; }
    public int QtyBalanceHTC_HTMV { get; set; }
    public int QtyBalanceHTC_HTMV_DL { get; set; }
    public decimal TotalBalance_Avg_Sales12M { get; set; }
    public int TotalPG { get; set; }
    public decimal TotalPG_Avg_Sales12M { get; set; }
    public decimal Contract_Growth { get; set; }
    public decimal Sales_Growth { get; set; }
    public decimal ProGress_Contract { get; set; }
    public decimal ProGress_Sales { get; set; }
    public int Sold_BalanceContract { get; set; }
    public decimal Total_BalanceDL { get; set; }
    public decimal Total_BalanceHTC { get; set; }
    public decimal Total_BalanceALL { get; set; }
    public int BalanceAfterExceptedOrder { get; set; }
    public int BalanceExcepted { get; set; }
    public int BalanceHTCNext { get; set; }
    public int Total_SX { get; set; }
    public decimal BalanceRate { get; set; }
    public decimal SalesRate_11M { get; set; }
    public decimal SalesRate_1M { get; set; }
    public decimal SalesRate { get; set; }
    public decimal PlanRate { get; set; }
}

// ── 55. RptSalesCtmCare01 — Thống kê xe được kiểm chứng ──────────────────────

public class RptSalesCtmCare01SearchFilter
{
    public DateTime? DeliveryDateFrom { get; set; }
    public DateTime? DeliveryDateTo { get; set; }
    public DateTime? CreateDealDateFrom { get; set; }
    public DateTime? CreateDealDateTo { get; set; }
    public DateTime? CtmCareUpdDateFrom { get; set; }
    public DateTime? CtmCareUpdDateTo { get; set; }
    public string? ZoneCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptSales_CtmCare_01Dto
{
    public string DEALNO { get; set; } = "";
    public string CARID { get; set; } = "";
    public string? OS_HDDT_INVOICECODE { get; set; }
    public string? OS_HDDT_INVOICELINK { get; set; }
    public string? DEALNOPREVIOUS { get; set; }
    public string? PLATENO { get; set; }
    public DateTime? DELIVERYDATE { get; set; }
    public string? DELIVERYSTATUS { get; set; }
    public DateTime? CONFIRMDATE { get; set; }
    public string? CONFIRMBY { get; set; }
    public string? FLAGCURRENT { get; set; }
    public string? CUSINVOICENO { get; set; }
    public DateTime? CUSINVOICEDATE { get; set; }
    public DateTime? WARRANTYEXPIRESDATE { get; set; }
    public DateTime? CUSCONFIRMEDWARRANTYDATE { get; set; }
    public int? SBHONLINECARID { get; set; }
    public decimal PRICE { get; set; }
    public int? WARRANTYKM { get; set; }
    public decimal TT_CARID { get; set; }
    public string? DLSD_DEALERCODE { get; set; }
    public string? DLSD_SALESTYPE { get; set; }
    public DateTime DLSD_DEALDATE { get; set; }
    public DateTime DLSD_CREATEDDATE { get; set; }
    public string? DLSD_FLAGINITDEAL { get; set; }
    public string? DLSD_CTMCAREFLAG { get; set; }
    public DateTime? DLSD_CTMCAREUPDDATE { get; set; }
    public string? CC_DEALERCODE { get; set; }
    public string? CV_VIN { get; set; }
    public string? CV_SPECCODE { get; set; }
    public string? CV_MODELCODE { get; set; }
    public string? CV_COLORCODE { get; set; }
    public string? CV_ENGINENO { get; set; }
    public string? CV_KEYNO { get; set; }
    public string? ACTUALSPEC { get; set; }
    public string? SERIALNO { get; set; }
    public string? DLSDC_DRIVER_PROVINCECODE { get; set; }
    public string? AREANAMECUS { get; set; }
    public string? AREANAMEDEALER { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public decimal CC_UNITPRICEACTUAL { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? AC_SPECDESCRIPTION { get; set; }
    public string? PROVINCENAME { get; set; }
    public string? ZONECODE { get; set; }
    public string? ZONENAME { get; set; }
    public string? CTRCARID { get; set; }
}

// ── 56. RptSalesDelivery01 — Báo cáo bán hàng - giao xe ──────────────────────

public class RptSalesDelivery01SearchFilter
{
    public string? TypeRpt { get; set; } = "Model"; // Model | Dealer
    public string? Area { get; set; }
    public string? Dealer { get; set; }
    public DateTime? TDate { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptSales_Delivery_01Dto
{
    public string? CCDEALERCODE { get; set; }
    public string? CCDEALERNAME { get; set; }
    public string? MPVAreaCode { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public int Z_CAR_DLV_INMONTH { get; set; }
    public int Z_CAR_DLV_INYEAR { get; set; }
    public int Z_CAR_DEALERINSTOCK { get; set; }
    public int Z_CAR_BO_MAPVIN { get; set; }
    public int Z_CAR_BO_FREEN2 { get; set; }
    public int Z_CAR_BO_FREEN1 { get; set; }
    public int Z_CAR_BO_FREEN { get; set; }
    public int Z_CAR_BO { get; set; }
    public int Z_CAR_DLSINSTOCKANDBO { get; set; }
    public int FIELD_DP_DELIVERED_AND_MAPPED { get; set; }
    public int FIELD_DP_YTD_AND_BO { get; set; }
}

public class RptSales_Delivery_01DetailDto
{
    public string CARID { get; set; } = "";
    public string? CCDEALERCODE { get; set; }
    public string? CCSOCODE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? CCCOLORCODE { get; set; }
    public string? VIN { get; set; }
    public DateTime CCCREATEDDATE { get; set; }
    public string? OSOORDERMONTH { get; set; }
    public DateTime? CDODDELIVERYOUTDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public int Z_CAR_DLV_INMONTH { get; set; }
    public int Z_CAR_DLV_INYEAR { get; set; }
    public int Z_CAR_DEALERINSTOCK { get; set; }
    public int Z_CAR_BO_MAPVIN { get; set; }
    public int Z_CAR_BO_FREEN2 { get; set; }
    public int Z_CAR_BO_FREEN1 { get; set; }
    public int Z_CAR_BO_FREEN { get; set; }
}

// ── 57. RptSalesExpectedTarget — Báo cáo chỉ tiêu kinh doanh kỳ vọng ─────────

public class RptSalesExpectedTargetSearchFilter
{
    public string? rptSaleExpTgNo { get; set; }
    public string? yearRpt { get; set; }
    public DateTime? createDateFrom { get; set; }
    public DateTime? createDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class Rpt_SalesExpectedTargetDto
{
    public int STT { get; set; }
    public DateTime CreateDTime { get; set; }
    public string RptSaleExpTgNo { get; set; } = "";
    public string YearRpt { get; set; } = "";
    public decimal TotalSaleAmount { get; set; }
    public string? CreateBy { get; set; }
    public string? DealerCode { get; set; }
    public string? BusinessPlanStatus { get; set; }
}

public class Rpt_SalesExpectedTargetDtlDto
{
    public string RptSaleExpTgNo { get; set; } = "";
    public string AreaRootCode { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public decimal CTDLDangKy_YN { get; set; }
    public decimal TongSLXeDLBanRa_YM1 { get; set; }
    public decimal DeXuatCTKV { get; set; }
}

// ── 58. RptSalesPeriod01 — Tình hình kinh doanh theo đại lý và model ─────────

public class RptSalesPeriod01SearchFilter
{
    public string? ReportType { get; set; } = "Dealer"; // Dealer | Model
    public string? Type { get; set; } = "Month";        // Year | Quarter | Month
    public int? Year { get; set; }
    public int? Quarter { get; set; }
    public int? Month { get; set; }
    public string? Dealer { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptSales_Period_01Dto
{
    public string? MDDEALERCODE { get; set; }
    public string? MDDEALERNAME { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public int Z_CAR_DEALERINSTOCK_FROM { get; set; }
    public int Z_CAR_BO_FROM { get; set; }
    public int Z_CAR_CANCEL { get; set; }
    public int Z_CAR_RECEIVED { get; set; }
    public int Z_CAR_SOLD { get; set; }
    public int Z_CAR_DEALERINSTOCK_TO { get; set; }
    public int Z_CAR_BO_TO { get; set; }
    public int Z_CAR_ORDER_REQUEST { get; set; }
    public int Z_CAR_ORDER_APPROVE { get; set; }
}

public class RptSales_Period_01DetailDto
{
    public string CARID { get; set; } = "";
    public string? CCDEALERCODE { get; set; }
    public string? CCSOCODE { get; set; }
    public string? CCSPECCODE { get; set; }
    public string? CCMODELCODE { get; set; }
    public string? VIN { get; set; }
    public DateTime CCCREATEDDATE { get; set; }
    public DateTime? CDODDELIVERYENDDATE { get; set; }
    public DateTime? DLSDDDELIVERYDATE { get; set; }
    public int Z_CAR_DEALERINSTOCK_FROM { get; set; }
    public int Z_CAR_BO_FROM { get; set; }
    public int Z_CAR_CANCEL { get; set; }
    public int Z_CAR_RECEIVED { get; set; }
    public int Z_CAR_SOLD { get; set; }
    public int Z_CAR_DEALERINSTOCK_TO { get; set; }
    public int Z_CAR_BO_TO { get; set; }
}

// ── 59. RptSalesReport — Sales Report (Xuất kho HTC theo ngày 1..31 + Rank) ──

public class RptSalesReportSearchFilter
{
    public string? ReportType { get; set; } = "Dealer"; // Dealer | Model
    public string? MonthReport { get; set; }
    public string? LstDealerCode { get; set; }
    public string? LstModelCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RptStatistic_HTCStockOut02Dto
{
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? CCModelCode { get; set; }
    public int LEVEL { get; set; }
    public int TOTAL { get; set; }
    public int Day01 { get; set; }
    public int Day02 { get; set; }
    public int Day03 { get; set; }
    public int Day04 { get; set; }
    public int Day05 { get; set; }
    public int Day06 { get; set; }
    public int Day07 { get; set; }
    public int Day08 { get; set; }
    public int Day09 { get; set; }
    public int Day10 { get; set; }
    public int Day11 { get; set; }
    public int Day12 { get; set; }
    public int Day13 { get; set; }
    public int Day14 { get; set; }
    public int Day15 { get; set; }
    public int Day16 { get; set; }
    public int Day17 { get; set; }
    public int Day18 { get; set; }
    public int Day19 { get; set; }
    public int Day20 { get; set; }
    public int Day21 { get; set; }
    public int Day22 { get; set; }
    public int Day23 { get; set; }
    public int Day24 { get; set; }
    public int Day25 { get; set; }
    public int Day26 { get; set; }
    public int Day27 { get; set; }
    public int Day28 { get; set; }
    public int Day29 { get; set; }
    public int Day30 { get; set; }
    public int Day31 { get; set; }
}

public class RptStatistic_HTCStockOut02DetailDto
{
    public string CarId { get; set; } = "";
    public string? VIN { get; set; }
    public string? DealerCode { get; set; }
    public string? CCModelCode { get; set; }
    public string? CCSpecCode { get; set; }
    public string? CCColorCode { get; set; }
    public string? EngineNo { get; set; }
    public string? DeliveryOrderNo { get; set; }
    public DateTime? DeliveryOutDate { get; set; }
    public int DeliveryDay { get; set; }
    public decimal UnitPriceActual { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? BankCode { get; set; }
}
