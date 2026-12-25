using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    // Giữ REFERENCE tenant (không chốt giá trị ở ctor): AppDbContext có thể bị dựng trong UseAuthentication
    // (Identity validate security-stamp) TRƯỚC khi middleware set OrgId. Đọc _tenant.OrgId lazy → EF
    // re-evaluate query filter lúc chạy query (trong controller, sau middleware) nên luôn đúng tenant.
    private readonly ITenantContext _tenant;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant) : base(options)
        => _tenant = tenant;

    public DbSet<Org> Orgs => Set<Org>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<CarVin> CarVins => Set<CarVin>();
    public DbSet<CarCar> CarCars => Set<CarCar>();
    public DbSet<PmtPayment> PmtPayments => Set<PmtPayment>();
    public DbSet<PmtPaymentDetail> PmtPaymentDetails => Set<PmtPaymentDetail>();
    public DbSet<PmtGuarantee> PmtGuarantees => Set<PmtGuarantee>();
    public DbSet<PmtGuaranteeDetail> PmtGuaranteeDetails => Set<PmtGuaranteeDetail>();
    public DbSet<PmtGuaranteeAttachFile> PmtGuaranteeAttachFiles => Set<PmtGuaranteeAttachFile>();
    public DbSet<DlsDeal> DlsDeals => Set<DlsDeal>();
    public DbSet<DlsDealDetail> DlsDealDetails => Set<DlsDealDetail>();
    public DbSet<DlsDealAttachFile> DlsDealAttachFiles => Set<DlsDealAttachFile>();
    public DbSet<PrdPaymentReqDiscount> PrdPaymentReqDiscounts => Set<PrdPaymentReqDiscount>();
    public DbSet<PrdPaymentReqDiscountDtl> PrdPaymentReqDiscountDetails => Set<PrdPaymentReqDiscountDtl>();
    public DbSet<CarDeliveryOrder> CarDeliveryOrders => Set<CarDeliveryOrder>();
    public DbSet<CarDeliveryOrderDetail> CarDeliveryOrderDetails => Set<CarDeliveryOrderDetail>();
    public DbSet<StoTranspReq> StoTranspReqs => Set<StoTranspReq>();
    public DbSet<StoTranspReqDtl> StoTranspReqDetails => Set<StoTranspReqDtl>();
    public DbSet<OrdSalesOrderRoot> OrdSalesOrderRoots => Set<OrdSalesOrderRoot>();
    public DbSet<OrdSalesOrderRootDetail> OrdSalesOrderRootDetails => Set<OrdSalesOrderRootDetail>();
    public DbSet<CtDealerContract> CtDealerContracts => Set<CtDealerContract>();
    public DbSet<CtDealerContractDetail> CtDealerContractDetails => Set<CtDealerContractDetail>();
    public DbSet<StoDlvMinutes> StoDlvMinutes => Set<StoDlvMinutes>();
    public DbSet<ReqRequestInvoice> ReqRequestInvoices => Set<ReqRequestInvoice>();
    public DbSet<ReqRequestInvoiceDtl> ReqRequestInvoiceDetails => Set<ReqRequestInvoiceDtl>();
    public DbSet<ReqRequestInvoicePrd> ReqRequestInvoiceProducts => Set<ReqRequestInvoicePrd>();
    // Wave 6: 6 cụm mới (Mst_SalesMan, Plan_EstimateOrder, SPL_SalesPolicyMst, Pmt_PaymentPDI, VAT_HTCInvoice, Car_DocReqList)
    public DbSet<MstSalesMan> MstSalesMen => Set<MstSalesMan>();
    public DbSet<MstSalesManCertificate> MstSalesManCertificates => Set<MstSalesManCertificate>();
    public DbSet<PlanEstimateOrder> PlanEstimateOrders => Set<PlanEstimateOrder>();
    public DbSet<PlanEstimateOrderDtl> PlanEstimateOrderDetails => Set<PlanEstimateOrderDtl>();
    public DbSet<SplSalesPolicyMst> SplSalesPolicyMsts => Set<SplSalesPolicyMst>();
    public DbSet<SplSalesPolicyMstDetail> SplSalesPolicyMstDetails => Set<SplSalesPolicyMstDetail>();
    public DbSet<SplSalesPolicyMstDetailDealer> SplSalesPolicyMstDetailDealers => Set<SplSalesPolicyMstDetailDealer>();
    public DbSet<PmtPaymentPdi> PmtPaymentPdis => Set<PmtPaymentPdi>();
    public DbSet<PmtPaymentPdiDetail> PmtPaymentPdiDetails => Set<PmtPaymentPdiDetail>();
    public DbSet<VatHtcInvoice> VatHtcInvoices => Set<VatHtcInvoice>();
    public DbSet<VatHtcInvoiceDetail> VatHtcInvoiceDetails => Set<VatHtcInvoiceDetail>();
    public DbSet<VatHtcInvoiceDeviceDetail> VatHtcInvoiceDeviceDetails => Set<VatHtcInvoiceDeviceDetail>();
    public DbSet<CarDocReqList> CarDocReqLists => Set<CarDocReqList>();
    public DbSet<CarDocReqDtl> CarDocReqDetails => Set<CarDocReqDtl>();
    // Wave 7: 8 cụm mới (Auto_MapVIN, BPL_BusinessPlan, CT_ContractOversea, CT_LC, CT_PackingList, CT_TKHQ, Car_BankBillMinutes, CarCancel trên Car_Car)
    public DbSet<AutoMapVin> AutoMapVins => Set<AutoMapVin>();
    public DbSet<AutoMapVinCarCar> AutoMapVinCarCars => Set<AutoMapVinCarCar>();
    public DbSet<AutoMapVinCarVin> AutoMapVinCarVins => Set<AutoMapVinCarVin>();
    public DbSet<AutoMapVinCarCarHist> AutoMapVinCarCarHists => Set<AutoMapVinCarCarHist>();
    public DbSet<BplBusinessPlan> BplBusinessPlans => Set<BplBusinessPlan>();
    public DbSet<BplBusinessPlanDtl> BplBusinessPlanDetails => Set<BplBusinessPlanDtl>();
    public DbSet<CtContractOversea> CtContractOverseas => Set<CtContractOversea>();
    public DbSet<CtContractOverseaDetail> CtContractOverseaDetails => Set<CtContractOverseaDetail>();
    public DbSet<CtLc> CtLcs => Set<CtLc>();
    public DbSet<CtPackingList> CtPackingLists => Set<CtPackingList>();
    public DbSet<CtTkhq> CtTkhqs => Set<CtTkhq>();
    public DbSet<CarBankBillMinutes> CarBankBillMinutes => Set<CarBankBillMinutes>();
    public DbSet<CarBankBillMinutesDtl> CarBankBillMinutesDetails => Set<CarBankBillMinutesDtl>();
    // Wave 8: 6 cặp bảng mới (DMS40_FnExp_Calc_FnExp_PmDc, Car_DocReqTCGList, Car_InvoiceList, Car_TestCar, Car_TransportMinutes, Config_MapVINCarCarInput)
    public DbSet<Dms40FnExpCalcFnExpPmDc> Dms40FnExpCalcFnExpPmDcs => Set<Dms40FnExpCalcFnExpPmDc>();
    public DbSet<Dms40FnExpCalcFnExpPmDcDtl> Dms40FnExpCalcFnExpPmDcDtls => Set<Dms40FnExpCalcFnExpPmDcDtl>();
    public DbSet<CarDocReqTcgList> CarDocReqTcgLists => Set<CarDocReqTcgList>();
    public DbSet<CarDocReqTcgDtl> CarDocReqTcgDtls => Set<CarDocReqTcgDtl>();
    public DbSet<CarInvoiceList> CarInvoiceLists => Set<CarInvoiceList>();
    public DbSet<CarInvoiceListDetail> CarInvoiceListDetails => Set<CarInvoiceListDetail>();
    public DbSet<CarTestCar> CarTestCars => Set<CarTestCar>();
    public DbSet<CarTestCarDtl> CarTestCarDtls => Set<CarTestCarDtl>();
    public DbSet<CarTransportMinutes> CarTransportMinutes => Set<CarTransportMinutes>();
    public DbSet<CarTransportMinutesDetail> CarTransportMinutesDetails => Set<CarTransportMinutesDetail>();
    public DbSet<ConfigMapVinCarCarInput> ConfigMapVinCarCarInputs => Set<ConfigMapVinCarCarInput>();
    public DbSet<ConfigMapVinCarCarInputDtl> ConfigMapVinCarCarInputDtls => Set<ConfigMapVinCarCarInputDtl>();
    // Wave 9: 8 cụm nghiệp vụ mới (Pmt_GrtClaim, Pmt_GrtClaimExt, Req_PaymentDiscount, Sto_CarRetrieve, Sto_CBReq, Sto_StorageRearrange, Dlr_DriveTest, Dlr_PDIRequest)
    public DbSet<PmtGrtClaim> PmtGrtClaims => Set<PmtGrtClaim>();
    public DbSet<PmtGrtClaimDetail> PmtGrtClaimDetails => Set<PmtGrtClaimDetail>();
    public DbSet<PmtGrtClaimExt> PmtGrtClaimExts => Set<PmtGrtClaimExt>();
    public DbSet<PmtGrtClaimExtDtl> PmtGrtClaimExtDtls => Set<PmtGrtClaimExtDtl>();
    public DbSet<ReqPaymentDiscount> ReqPaymentDiscounts => Set<ReqPaymentDiscount>();
    public DbSet<ReqPaymentDiscountDtl> ReqPaymentDiscountDtls => Set<ReqPaymentDiscountDtl>();
    public DbSet<StoCarRetrieve> StoCarRetrieves => Set<StoCarRetrieve>();
    public DbSet<StoCarRetrieveDetail> StoCarRetrieveDetails => Set<StoCarRetrieveDetail>();
    public DbSet<StoCBReq> StoCBReqs => Set<StoCBReq>();
    public DbSet<StoCBReqDetail> StoCBReqDetails => Set<StoCBReqDetail>();
    public DbSet<StoStorageRearrange> StoStorageRearranges => Set<StoStorageRearrange>();
    public DbSet<StoStorageRearrangeDetail> StoStorageRearrangeDetails => Set<StoStorageRearrangeDetail>();
    public DbSet<DlrDriveTest> DlrDriveTests => Set<DlrDriveTest>();
    public DbSet<DlrPDIRequest> DlrPDIRequests => Set<DlrPDIRequest>();
    public DbSet<DlrPDIRequestDtl> DlrPDIRequestDtls => Set<DlrPDIRequestDtl>();
    // Wave 10: 8 cụm nghiệp vụ mới (Dlr_ContractCancel, DMS40_DlrCtr_CancelMinutes, Dlr_CA, Dlr_StorageLocal, DLS_DealerCustomer, Sto_RearrangeCB, Sto_TranspReqDT [reuse StoTranspReq], Pmt_TransportIns)
    public DbSet<DlrContractCancel> DlrContractCancels => Set<DlrContractCancel>();
    public DbSet<DlrContractCancelCar> DlrContractCancelCars => Set<DlrContractCancelCar>();
    public DbSet<DlrContractCancelDtl> DlrContractCancelDtls => Set<DlrContractCancelDtl>();
    public DbSet<Dms40DlrCtrCancelMinutes> Dms40DlrCtrCancelMinutes => Set<Dms40DlrCtrCancelMinutes>();
    public DbSet<DlrCA> DlrCAs => Set<DlrCA>();
    public DbSet<DlrStorageLocal> DlrStorageLocals => Set<DlrStorageLocal>();
    public DbSet<DlsDealerCustomer> DlsDealerCustomers => Set<DlsDealerCustomer>();
    public DbSet<StoRearrangeCB> StoRearrangeCBs => Set<StoRearrangeCB>();
    public DbSet<StoRearrangeCBDetail> StoRearrangeCBDetails => Set<StoRearrangeCBDetail>();
    public DbSet<PmtTransportIns> PmtTransportIns => Set<PmtTransportIns>();
    public DbSet<PmtTransportInsDetail> PmtTransportInsDetails => Set<PmtTransportInsDetail>();
    // Wave 11: 8 cụm nghiệp vụ mới (Dlr_Contract, DMS40_DlrCtr_CancelBankMD, Ord_PerformanceInvoice, Ord_OrderPlan_HTMV, PDI_VIN, RD_ReqInvoice, RD_ReqRedeem, VAT_TCGInvoice)
    public DbSet<DlrContract> DlrContracts => Set<DlrContract>();
    public DbSet<DlrContractDtl> DlrContractDtls => Set<DlrContractDtl>();
    public DbSet<DlrContractCar> DlrContractCars => Set<DlrContractCar>();
    public DbSet<Dms40DlrCtrCancelBankMD> Dms40DlrCtrCancelBankMDs => Set<Dms40DlrCtrCancelBankMD>();
    public DbSet<OrdPerformanceInvoice> OrdPerformanceInvoices => Set<OrdPerformanceInvoice>();
    public DbSet<OrdPerformanceInvoiceDetail> OrdPerformanceInvoiceDetails => Set<OrdPerformanceInvoiceDetail>();
    public DbSet<OrdOrderPlanHTMV> OrdOrderPlanHTMVs => Set<OrdOrderPlanHTMV>();
    public DbSet<OrdOrderPlanHTMVDetail> OrdOrderPlanHTMVDetails => Set<OrdOrderPlanHTMVDetail>();
    public DbSet<PdiVin> PdiVins => Set<PdiVin>();
    public DbSet<RDReqInvoice> RDReqInvoices => Set<RDReqInvoice>();
    public DbSet<RDReqInvoiceDtl> RDReqInvoiceDtls => Set<RDReqInvoiceDtl>();
    public DbSet<RDReqRedeem> RDReqRedeems => Set<RDReqRedeem>();
    public DbSet<RDReqRedeemDtl> RDReqRedeemDtls => Set<RDReqRedeemDtl>();
    public DbSet<VatTcgInvoice> VatTcgInvoices => Set<VatTcgInvoice>();
    public DbSet<VatTcgInvoiceDetail> VatTcgInvoiceDetails => Set<VatTcgInvoiceDetail>();
    // Wave 12: 8 cụm nghiệp vụ mới (Sto_TranspReqNB & Sto_TranspReqTH [reuse StoTranspReq], SPL_SPSupportRetail, HR_SalesManViolate, Mng_Quota, Mng_Device_Car, MMS_MnfPl_Order, MMS_QC_DocReq)
    public DbSet<SplSPSupportRetail> SplSPSupportRetails => Set<SplSPSupportRetail>();
    public DbSet<HRSalesManViolate> HRSalesManViolates => Set<HRSalesManViolate>();
    public DbSet<MngQuota> MngQuotas => Set<MngQuota>();
    public DbSet<MngDeviceCar> MngDeviceCars => Set<MngDeviceCar>();
    public DbSet<MMSMnfPlOrder> MMSMnfPlOrders => Set<MMSMnfPlOrder>();
    public DbSet<MMSMnfPlOrderSpec> MMSMnfPlOrderSpecs => Set<MMSMnfPlOrderSpec>();
    public DbSet<MMSQCDocReq> MMSQCDocReqs => Set<MMSQCDocReq>();
    public DbSet<MMSQCDocReqDtl> MMSQCDocReqDtls => Set<MMSQCDocReqDtl>();
    // Wave 13 Turbo-A: 12 cụm nghiệp vụ/Master/System phi-báo-cáo
    public DbSet<DlrCtmVisit> DlrCtmVisits => Set<DlrCtmVisit>();
    public DbSet<DlrCtrPaymentType> DlrCtrPaymentTypes => Set<DlrCtrPaymentType>();
    public DbSet<DlrMstDealerContractFormPrint> DlrMstDealerContractFormPrints => Set<DlrMstDealerContractFormPrint>();
    public DbSet<DLSLogCarSv> DLSLogCarSvs => Set<DLSLogCarSv>();
    public DbSet<HRSalesManOfMonth> HRSalesManOfMonths => Set<HRSalesManOfMonth>();
    public DbSet<HRSalesManOfMonthDtl> HRSalesManOfMonthDtls => Set<HRSalesManOfMonthDtl>();
    public DbSet<MngReportDataMonth> MngReportDataMonths => Set<MngReportDataMonth>();
    public DbSet<StMinInvBalance> StMinInvBalances => Set<StMinInvBalance>();
    public DbSet<StMinInvBalanceSpec> StMinInvBalanceSpecs => Set<StMinInvBalanceSpec>();
    public DbSet<StMinInvBalanceDealer> StMinInvBalanceDealers => Set<StMinInvBalanceDealer>();
    public DbSet<StoStorageTransaction> StoStorageTransactions => Set<StoStorageTransaction>();
    public DbSet<WOSchedule> WOSchedules => Set<WOSchedule>();
    public DbSet<WOScheduleDetail> WOScheduleDetails => Set<WOScheduleDetail>();
    public DbSet<WOScheduleDetailDate> WOScheduleDetailDates => Set<WOScheduleDetailDate>();
    public DbSet<MapSGSO> MapSGSOs => Set<MapSGSO>();
    public DbSet<MapSGSU> MapSGSUs => Set<MapSGSU>();
    public DbSet<AutoMapVINStorageRate> AutoMapVINStorageRates => Set<AutoMapVINStorageRate>();

    // Wave 14 Turbo-A: 14 cụm controller nghiệp vụ phi-Rpt*
    public DbSet<AutoMapVINDistributionSumRate> AutoMapVINDistributionSumRates => Set<AutoMapVINDistributionSumRate>();
    public DbSet<DlrContractDtlHis> DlrContractDtlHiss => Set<DlrContractDtlHis>();
    public DbSet<RQBankingTransaction> RQBankingTransactions => Set<RQBankingTransaction>();
    public DbSet<RQBankingTransPmt> RQBankingTransPmts => Set<RQBankingTransPmt>();
    public DbSet<RQBankingTransPmtDtl> RQBankingTransPmtDtls => Set<RQBankingTransPmtDtl>();
    public DbSet<RQBankingTransGrt> RQBankingTransGrts => Set<RQBankingTransGrt>();
    public DbSet<RQBankingTransGrtDtl> RQBankingTransGrtDtls => Set<RQBankingTransGrtDtl>();
    public DbSet<RQBankingTransAttachFile> RQBankingTransAttachFiles => Set<RQBankingTransAttachFile>();
    public DbSet<RecCretaFLAwardMinutes> RecCretaFLAwardMinutess => Set<RecCretaFLAwardMinutes>();
    public DbSet<RecCretaFLAwardMinutesDetail> RecCretaFLAwardMinutesDetails => Set<RecCretaFLAwardMinutesDetail>();
    public DbSet<RecDLConfirmTVBHAwardMinutes> RecDLConfirmTVBHAwardMinutess => Set<RecDLConfirmTVBHAwardMinutes>();
    public DbSet<RecDLConfirmTVBHAwardMinutesDetail> RecDLConfirmTVBHAwardMinutesDetails => Set<RecDLConfirmTVBHAwardMinutesDetail>();
    public DbSet<RecHTVConfirmTVBHAwardMinutes> RecHTVConfirmTVBHAwardMinutess => Set<RecHTVConfirmTVBHAwardMinutes>();
    public DbSet<RecHTVConfirmTVBHAwardMinutesDetail> RecHTVConfirmTVBHAwardMinutesDetails => Set<RecHTVConfirmTVBHAwardMinutesDetail>();
    public DbSet<RecSaleAwardMinutes> RecSaleAwardMinutess => Set<RecSaleAwardMinutes>();
    public DbSet<RecSaleAwardMinutesDtl> RecSaleAwardMinutesDtls => Set<RecSaleAwardMinutesDtl>();
    public DbSet<PmtPaymentAVM> PmtPaymentAVMs => Set<PmtPaymentAVM>();
    public DbSet<PmtPaymentAVMDetail> PmtPaymentAVMDetails => Set<PmtPaymentAVMDetail>();
    public DbSet<PmtPaymentAVMS> PmtPaymentAVMSs => Set<PmtPaymentAVMS>();
    public DbSet<PmtPaymentAVMSDetail> PmtPaymentAVMSDetails => Set<PmtPaymentAVMSDetail>();
    public DbSet<PmtPaymentAVN> PmtPaymentAVNs => Set<PmtPaymentAVN>();
    public DbSet<PmtPaymentAVNDetail> PmtPaymentAVNDetails => Set<PmtPaymentAVNDetail>();
    public DbSet<PmtPaymentAVNS> PmtPaymentAVNSs => Set<PmtPaymentAVNS>();
    public DbSet<PmtPaymentAVNSDetail> PmtPaymentAVNSDetails => Set<PmtPaymentAVNSDetail>();
    public DbSet<PmtPaymentBD> PmtPaymentBDs => Set<PmtPaymentBD>();
    public DbSet<PmtPaymentBDDetail> PmtPaymentBDDetails => Set<PmtPaymentBDDetail>();
    public DbSet<PmtPaymentELB> PmtPaymentELBs => Set<PmtPaymentELB>();
    public DbSet<PmtPaymentELBDetail> PmtPaymentELBDetails => Set<PmtPaymentELBDetail>();
    public DbSet<PmtPaymentELBS> PmtPaymentELBSs => Set<PmtPaymentELBS>();
    public DbSet<PmtPaymentELBSDetail> PmtPaymentELBSDetails => Set<PmtPaymentELBSDetail>();

    // Wave 15 Turbo-A: 11 cụm nghiệp vụ/pivot phi-Rpt* còn lại + 5 cụm Mst* đầu tiên (19 thực thể EF mới)
    public DbSet<ESignFile> ESignFiles => Set<ESignFile>();
    public DbSet<InvoiceTempInvoice> InvoiceTempInvoices => Set<InvoiceTempInvoice>();
    public DbSet<PivotKHSXItem> PivotKHSXItems => Set<PivotKHSXItem>();
    public DbSet<PivotMnfPlanMnfSummaryItem> PivotMnfPlanMnfSummaryItems => Set<PivotMnfPlanMnfSummaryItem>();
    public DbSet<ReportPivotRetailContractItem> ReportPivotRetailContractItems => Set<ReportPivotRetailContractItem>();
    public DbSet<ReportPivotRevenueBySpecItem> ReportPivotRevenueBySpecItems => Set<ReportPivotRevenueBySpecItem>();
    public DbSet<PmtPaymentGPS> PmtPaymentGPSs => Set<PmtPaymentGPS>();
    public DbSet<PmtPaymentGPSDetail> PmtPaymentGPSDetails => Set<PmtPaymentGPSDetail>();
    public DbSet<PmtPaymentPremium> PmtPaymentPremiums => Set<PmtPaymentPremium>();
    public DbSet<PmtPaymentPremiumDetail> PmtPaymentPremiumDetails => Set<PmtPaymentPremiumDetail>();
    public DbSet<PmtPaymentPremiumS> PmtPaymentPremiumSs => Set<PmtPaymentPremiumS>();
    public DbSet<PmtPaymentPremiumSDetail> PmtPaymentPremiumSDetails => Set<PmtPaymentPremiumSDetail>();
    public DbSet<PmtPaymentStorage> PmtPaymentStorages => Set<PmtPaymentStorage>();
    public DbSet<PmtPaymentStorageDetail> PmtPaymentStorageDetails => Set<PmtPaymentStorageDetail>();
    public DbSet<MstArea> MstAreas => Set<MstArea>();
    public DbSet<MstProvince> MstProvinces => Set<MstProvince>();
    public DbSet<MstBank> MstBanks => Set<MstBank>();
    public DbSet<MstBankAccount> MstBankAccounts => Set<MstBankAccount>();
    public DbSet<MstBankDealer> MstBankDealers => Set<MstBankDealer>();

    // Wave 16 Turbo-A: 22 controller danh mục Mst* tiếp theo (23 thực thể EF mới)
    public DbSet<MstAmplitudeApprOrd> MstAmplitudeApprOrds => Set<MstAmplitudeApprOrd>();
    public DbSet<MstATMVNewSpec> MstATMVNewSpecs => Set<MstATMVNewSpec>();
    public DbSet<MstATMVNewSpecDtl> MstATMVNewSpecDtls => Set<MstATMVNewSpecDtl>();
    public DbSet<MstAVM> MstAVMs => Set<MstAVM>();
    public DbSet<MstAVMSpec> MstAVMSpecs => Set<MstAVMSpec>();
    public DbSet<MstAVN> MstAVNs => Set<MstAVN>();
    public DbSet<MstCabinCertificate> MstCabinCertificates => Set<MstCabinCertificate>();
    public DbSet<MstCalendar> MstCalendars => Set<MstCalendar>();
    public DbSet<MstCarAllocationByArea> MstCarAllocationByAreas => Set<MstCarAllocationByArea>();
    public DbSet<MstCarCancelType> MstCarCancelTypes => Set<MstCarCancelType>();
    public DbSet<MstCarColor> MstCarColors => Set<MstCarColor>();
    public DbSet<MstCarDriverTest> MstCarDriverTests => Set<MstCarDriverTest>();
    public DbSet<MstCardType> MstCardTypes => Set<MstCardType>();
    public DbSet<MstCarInvoice> MstCarInvoices => Set<MstCarInvoice>();
    public DbSet<MstCarModel> MstCarModels => Set<MstCarModel>();
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
    public DbSet<MstCarOCN> MstCarOCNs => Set<MstCarOCN>();
    public DbSet<MstCarPrice> MstCarPrices => Set<MstCarPrice>();
    public DbSet<MstCarSpec> MstCarSpecs => Set<MstCarSpec>();
    public DbSet<MstCarStdOpt> MstCarStdOpts => Set<MstCarStdOpt>();
    public DbSet<MstContractUpdateType> MstContractUpdateTypes => Set<MstContractUpdateType>();
    public DbSet<MstCostType> MstCostTypes => Set<MstCostType>();
    public DbSet<MstCtmRangeAge> MstCtmRangeAges => Set<MstCtmRangeAge>();
    public DbSet<MstCtrCancelTypeDtl> MstCtrCancelTypeDtls => Set<MstCtrCancelTypeDtl>();

    // Wave 17 Turbo-A: 27 controller danh mục Mst* tiếp theo (29 thực thể EF mới)
    public DbSet<MstCustomerBase> MstCustomerBases => Set<MstCustomerBase>();
    public DbSet<MstCustomerType> MstCustomerTypes => Set<MstCustomerType>();
    public DbSet<MstDealer> MstDealers => Set<MstDealer>();
    public DbSet<MstDealerInventoryThreshold> MstDealerInventoryThresholds => Set<MstDealerInventoryThreshold>();
    public DbSet<MstDealerSale> MstDealerSales => Set<MstDealerSale>();
    public DbSet<MstDealerSalesGroupType> MstDealerSalesGroupTypes => Set<MstDealerSalesGroupType>();
    public DbSet<MstDealerSalesType> MstDealerSalesTypes => Set<MstDealerSalesType>();
    public DbSet<MstDealerType> MstDealerTypes => Set<MstDealerType>();
    public DbSet<MstDealerZone> MstDealerZones => Set<MstDealerZone>();
    public DbSet<MstDelayTransports> MstDelayTransportss => Set<MstDelayTransports>();
    public DbSet<MstDepartment> MstDepartments => Set<MstDepartment>();
    public DbSet<MstDevicePriceSpec> MstDevicePriceSpecs => Set<MstDevicePriceSpec>();
    public DbSet<MstDeviceType> MstDeviceTypes => Set<MstDeviceType>();
    public DbSet<MstDeviceTypeSpec> MstDeviceTypeSpecs => Set<MstDeviceTypeSpec>();
    public DbSet<MstDiscount> MstDiscounts => Set<MstDiscount>();
    public DbSet<MstDistrict> MstDistricts => Set<MstDistrict>();
    public DbSet<MstDOATCondition> MstDOATConditions => Set<MstDOATCondition>();
    public DbSet<MstDOATConditionDtl> MstDOATConditionDtls => Set<MstDOATConditionDtl>();
    public DbSet<MstEmailStaffWarning> MstEmailStaffWarnings => Set<MstEmailStaffWarning>();
    public DbSet<MstFormBusinessSupport> MstFormBusinessSupports => Set<MstFormBusinessSupport>();
    public DbSet<MstInsuranceCompany> MstInsuranceCompanys => Set<MstInsuranceCompany>();
    public DbSet<MstInsuranceFee> MstInsuranceFees => Set<MstInsuranceFee>();
    public DbSet<MstInsuranceType> MstInsuranceTypes => Set<MstInsuranceType>();
    public DbSet<MstInventoryCost> MstInventoryCosts => Set<MstInventoryCost>();
    public DbSet<MstInventoryCostModel> MstInventoryCostModels => Set<MstInventoryCostModel>();
    public DbSet<MstInvoiceID> MstInvoiceIDs => Set<MstInvoiceID>();
    public DbSet<MstInvoiceSetup> MstInvoiceSetups => Set<MstInvoiceSetup>();
    public DbSet<MstMaintainTask> MstMaintainTasks => Set<MstMaintainTask>();
    public DbSet<MstMaintainTaskItem> MstMaintainTaskItems => Set<MstMaintainTaskItem>();

    // Wave 18 Turbo-A: 27 controller danh mục Mst* tiếp theo (28 thực thể EF mới + tái sử dụng MstSalesManCertificate)
    public DbSet<MstMapVINSupplyDistributionSum> MstMapVINSupplyDistributionSums => Set<MstMapVINSupplyDistributionSum>();
    public DbSet<MstMarriage> MstMarriages => Set<MstMarriage>();
    public DbSet<MstMinInventory> MstMinInventories => Set<MstMinInventory>();
    public DbSet<MstMngRateTonKhoBanHang> MstMngRateTonKhoBanHangs => Set<MstMngRateTonKhoBanHang>();
    public DbSet<MstOrgCKS> MstOrgCKSs => Set<MstOrgCKS>();
    public DbSet<MstParamPDI> MstParamPDIs => Set<MstParamPDI>();
    public DbSet<MstPart> MstParts => Set<MstPart>();
    public DbSet<MstPaymentTerm> MstPaymentTerms => Set<MstPaymentTerm>();
    public DbSet<MstPaymentTermDetail> MstPaymentTermDetails => Set<MstPaymentTermDetail>();
    public DbSet<MstPaymentTermDealer> MstPaymentTermDealers => Set<MstPaymentTermDealer>();
    public DbSet<MstPaymentType> MstPaymentTypes => Set<MstPaymentType>();
    public DbSet<MstPlant> MstPlants => Set<MstPlant>();
    public DbSet<MstPointRegis> MstPointRegiss => Set<MstPointRegis>();
    public DbSet<MstPort> MstPorts => Set<MstPort>();
    public DbSet<MstPortType> MstPortTypes => Set<MstPortType>();
    public DbSet<MstPosition> MstPositions => Set<MstPosition>();
    public DbSet<MstQualification> MstQualifications => Set<MstQualification>();
    public DbSet<MstQuota> MstQuotas => Set<MstQuota>();
    public DbSet<MstRateApprOrderModelMax> MstRateApprOrderModelMaxs => Set<MstRateApprOrderModelMax>();
    public DbSet<MstRegistrationInfo> MstRegistrationInfos => Set<MstRegistrationInfo>();
    public DbSet<MstReqInvoiceType> MstReqInvoiceTypes => Set<MstReqInvoiceType>();
    public DbSet<MstSalesManType> MstSalesManTypes => Set<MstSalesManType>();
    public DbSet<MstSalesManTypeCertificate> MstSalesManTypeCertificates => Set<MstSalesManTypeCertificate>();
    public DbSet<MstSalesOrderType> MstSalesOrderTypes => Set<MstSalesOrderType>();
    public DbSet<MstSalesPolicy> MstSalesPolicys => Set<MstSalesPolicy>();
    public DbSet<MstSettingRunJob> MstSettingRunJobs => Set<MstSettingRunJob>();
    public DbSet<MstSourceInvoice> MstSourceInvoices => Set<MstSourceInvoice>();
    public DbSet<MstStorage> MstStorages => Set<MstStorage>();

    // Wave 19 FINAL-A: 26 controller phi-Rpt* cuối cùng (29 thực thể EF)
    public DbSet<MstStorageAreaRate> MstStorageAreaRates => Set<MstStorageAreaRate>();
    public DbSet<MstStorageGlobal> MstStorageGlobals => Set<MstStorageGlobal>();
    public DbSet<MstSysConfigInvoice> MstSysConfigInvoices => Set<MstSysConfigInvoice>();
    public DbSet<MstTCGCarPrice> MstTCGCarPrices => Set<MstTCGCarPrice>();
    public DbSet<MstTCGCarSalePrice> MstTCGCarSalePrices => Set<MstTCGCarSalePrice>();
    public DbSet<MstTraining> MstTrainings => Set<MstTraining>();
    public DbSet<MstTrainingDtl> MstTrainingDtls => Set<MstTrainingDtl>();
    public DbSet<MstTranspFeeVer> MstTranspFeeVers => Set<MstTranspFeeVer>();
    public DbSet<MstTranspFee> MstTranspFees => Set<MstTranspFee>();
    public DbSet<MstTransporter> MstTransporters => Set<MstTransporter>();
    public DbSet<MstTransporterCar> MstTransporterCars => Set<MstTransporterCar>();
    public DbSet<MstTransporterDriver> MstTransporterDrivers => Set<MstTransporterDriver>();
    public DbSet<MstUnitPriceAVN> MstUnitPriceAVNs => Set<MstUnitPriceAVN>();
    public DbSet<MstUnitPriceGPS> MstUnitPriceGPSs => Set<MstUnitPriceGPS>();
    public DbSet<MstUPAVMSpec> MstUPAVMSpecs => Set<MstUPAVMSpec>();
    public DbSet<MstVINProductionYearActual> MstVINProductionYearActuals => Set<MstVINProductionYearActual>();
    public DbSet<MstWarrantyExpires> MstWarrantyExpiress => Set<MstWarrantyExpires>();
    public DbSet<MstWSPriceGroup> MstWSPriceGroups => Set<MstWSPriceGroup>();
    public DbSet<MstWSPriceGroupProvince> MstWSPriceGroupProvinces => Set<MstWSPriceGroupProvince>();
    public DbSet<MstZone> MstZones => Set<MstZone>();
    public DbSet<MMSMstCarColor> MMSMstCarColors => Set<MMSMstCarColor>();
    public DbSet<MMSMstCarModel> MMSMstCarModels => Set<MMSMstCarModel>();
    public DbSet<MMSMstCarSpec> MMSMstCarSpecs => Set<MMSMstCarSpec>();
    public DbSet<MMSMstMnfPlOrderType> MMSMstMnfPlOrderTypes => Set<MMSMstMnfPlOrderType>();
    public DbSet<SysGroup> SysGroups => Set<SysGroup>();
    public DbSet<SysAccess> SysAccesses => Set<SysAccess>();
    public DbSet<SysUserInGroup> SysUserInGroups => Set<SysUserInGroup>();
    public DbSet<SysUser> SysUsers => Set<SysUser>();
    public DbSet<ZTempMstProvince> ZTempMstProvinces => Set<ZTempMstProvince>();
    public DbSet<MstLoaiThung> MstLoaiThungs => Set<MstLoaiThung>();

    // API.BI.FIS & API.ThiOnline (P0)
    public DbSet<BiFisIndicator> BiFisIndicators => Set<BiFisIndicator>();
    public DbSet<BiFisSyncLog> BiFisSyncLogs => Set<BiFisSyncLog>();
    public DbSet<ThiOnlineSubject> ThiOnlineSubjects => Set<ThiOnlineSubject>();
    public DbSet<ThiOnlineQuestion> ThiOnlineQuestions => Set<ThiOnlineQuestion>();
    public DbSet<ThiOnlineCandidate> ThiOnlineCandidates => Set<ThiOnlineCandidate>();
    public DbSet<ThiOnlineExamSession> ThiOnlineExamSessions => Set<ThiOnlineExamSession>();
    public DbSet<ThiOnlineAttempt> ThiOnlineAttempts => Set<ThiOnlineAttempt>();
    public DbSet<ThiOnlineSyncLog> ThiOnlineSyncLogs => Set<ThiOnlineSyncLog>();

    // ERP Auto-Replenishment & Cycle Count
    public DbSet<ReorderPolicy> ReorderPolicies => Set<ReorderPolicy>();
    public DbSet<ReplenishmentOrderDraft> ReplenishmentOrderDrafts => Set<ReplenishmentOrderDraft>();
    public DbSet<CycleCountSession> CycleCountSessions => Set<CycleCountSession>();
    public DbSet<CycleCountLine> CycleCountLines => Set<CycleCountLine>();
    public DbSet<InventoryAuditLog> InventoryAuditLogs => Set<InventoryAuditLog>();

    // ERP Lot Genealogy, Mock Recall & Unified Field-Level Audit Trail
    public DbSet<LotGenealogyEdge> LotGenealogyEdges => Set<LotGenealogyEdge>();
    public DbSet<RecallCampaign> RecallCampaigns => Set<RecallCampaign>();
    public DbSet<EntityAuditLog> EntityAuditLogs => Set<EntityAuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        if (Database.IsNpgsql()) b.HasDefaultSchema("minidms");
        base.OnModelCreating(b);

        b.Entity<Org>().HasIndex(x => x.ApiKey).IsUnique();
        b.Entity<ProductCategory>().HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        b.Entity<StockTransaction>().HasQueryFilter(x => x.OrgId == _tenant.OrgId);

        b.Entity<Product>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SKU }).IsUnique();   // SKU duy nhất trong 1 tổ chức
            e.Property(x => x.CostPrice).HasPrecision(18, 2);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Order>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrderNo }).IsUnique();
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.PaidAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrderLine>(e =>
        {
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Customer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.Code }).IsUnique();
            e.Property(x => x.DebtBalance).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarVin>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.VIN }).IsUnique();
            e.Property(x => x.TCGUnitPrice).HasPrecision(18, 2);
            e.Property(x => x.TInvoicePrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UnitPriceInit).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.TInvoicePrice).HasPrecision(18, 2);
            e.Property(x => x.DutyCompletePercent).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPayment>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.PaymentStatus });
            e.HasIndex(x => new { x.OrgId, x.AccountingRecordNo });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.DiscountValue).HasPrecision(18, 2);
            e.Property(x => x.PaymentValue).HasPrecision(18, 2);
            e.Property(x => x.InterestRate).HasPrecision(18, 4);
            e.Property(x => x.LoanPeriod).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Payment).HasForeignKey(d => d.PmtPaymentId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo });
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.PMT_Percent_Current).HasPrecision(18, 2);
            e.Property(x => x.PMT_Percent_Accum).HasPrecision(18, 2);
            e.Property(x => x.PMPDAmountTotal).HasPrecision(18, 2);
            e.Property(x => x.InterestRate).HasPrecision(18, 4);
            e.Property(x => x.LoanPeriod).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGuarantee>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.BankCode });
            e.HasIndex(x => new { x.OrgId, x.GuaranteeStatus });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.AllocatedAmount).HasPrecision(18, 2);
            e.Property(x => x.AvailableGuarantee).HasPrecision(18, 2);
            e.Property(x => x.DiscountPmtValue).HasPrecision(18, 2);
            e.Property(x => x.Fee).HasPrecision(18, 4);
            e.HasMany(x => x.Details).WithOne(d => d.Guarantee).HasForeignKey(d => d.PmtGuaranteeId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.AttachFiles).WithOne(f => f.Guarantee).HasForeignKey(f => f.PmtGuaranteeId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGuaranteeDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.GuaranteeValue).HasPrecision(18, 2);
            e.Property(x => x.GuaranteeValueOrg).HasPrecision(18, 2);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 2);
            e.Property(x => x.PMPDAmount_SumForGuarantee).HasPrecision(18, 2);
            e.Property(x => x.PMPDGuaranteeRemain).HasPrecision(18, 2);
            e.Property(x => x.PMPDDiscount_Sum).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGuaranteeAttachFile>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDeal>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DealerCodeBuyer });
            e.HasIndex(x => new { x.OrgId, x.SalesType });
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo });
            e.HasMany(x => x.Details).WithOne(d => d.Deal).HasForeignKey(d => d.DlsDealId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.AttachFiles).WithOne(f => f.Deal).HasForeignKey(f => f.DlsDealId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDealDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.DeliveryStatus });
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDealAttachFile>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealNo, x.DlsFileType });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PrdPaymentReqDiscount>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PRDiscountNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SPSRCode });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.PRDiscountStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Request).HasForeignKey(d => d.PrdPaymentReqDiscountId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PrdPaymentReqDiscountDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PRDiscountNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.AmountDealerRequest).HasPrecision(18, 2);
            e.Property(x => x.AmountHTCAppr).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceInit).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDeliveryOrder>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeliveryOrderNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DeliveryOrderStatus });
            e.HasMany(x => x.Details).WithOne(d => d.DeliveryOrder).HasForeignKey(d => d.CarDeliveryOrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDeliveryOrderDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeliveryOrderNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.DeliveryVIN });
            e.HasIndex(x => new { x.OrgId, x.ConfirmStatus });
            e.Property(x => x.PaymentPercent).HasPrecision(18, 2);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoTranspReq>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TranspReqNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.TransporterCode });
            e.HasIndex(x => new { x.OrgId, x.TranspReqStatus });
            e.HasMany(x => x.Details).WithOne(d => d.TranspReq).HasForeignKey(d => d.StoTranspReqId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoTranspReqDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TranspReqNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.RefOrdNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdSalesOrderRoot>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SORCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.SOType });
            e.HasIndex(x => new { x.OrgId, x.SORStatus });
            e.HasMany(x => x.Details).WithOne(d => d.SalesOrderRoot).HasForeignKey(d => d.OrdSalesOrderRootId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdSalesOrderRootDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SORCode, x.SpecCode, x.ModelCode, x.ColorCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ModelCode });
            e.Property(x => x.UnitPriceInit).HasPrecision(18, 2);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtDealerContract>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrCtrNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DlrCtrStatus });
            e.HasIndex(x => new { x.OrgId, x.BankCodeMD });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.DepositPercent).HasPrecision(18, 2);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 2);
            e.Property(x => x.DutyCompletePercent).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Contract).HasForeignKey(d => d.CtDealerContractId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtDealerContractDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrCtrNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.SOCode });
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.TotalMoney).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoDlvMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlvMnNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.TranspReqNo });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.FDlvMnStatus });
            e.Property(x => x.TFValSys).HasPrecision(18, 2);
            e.Property(x => x.TFValReal).HasPrecision(18, 2);
            e.Property(x => x.TPValSys).HasPrecision(18, 2);
            e.Property(x => x.TPValReal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqRequestInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo });
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceStatus });
            e.HasIndex(x => new { x.OrgId, x.InvoiceStatus });
            e.Property(x => x.TotalTPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalValVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalTPAfterVAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.RequestInvoice).HasForeignKey(d => d.ReqRequestInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Products).WithOne(p => p.RequestInvoice).HasForeignKey(p => p.ReqRequestInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqRequestInvoiceDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceNo, x.CtrCarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.ValVAT).HasPrecision(18, 2);
            e.Property(x => x.UPAfterVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqRequestInvoicePrd>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceNo, x.Idx }).IsUnique();
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.UP).HasPrecision(18, 2);
            e.Property(x => x.TPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.ValVAT).HasPrecision(18, 2);
            e.Property(x => x.TPAfterVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // ── Wave 6 Entities ──────────────────────────────────────────────────
        b.Entity<MstSalesMan>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SMCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SMHyundaiCode });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.IdentityCardNo });
            e.HasIndex(x => new { x.OrgId, x.SMStatus });
            e.HasMany(x => x.Certificates).WithOne(c => c.SalesMan).HasForeignKey(c => c.MstSalesManId).IsRequired(false).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSalesManCertificate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SMCerNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SMCode });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PlanEstimateOrder>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PLEOrdNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.MonthEstimate });
            e.HasIndex(x => new { x.OrgId, x.PLEOrdStatus });
            e.HasMany(x => x.Details).WithOne(d => d.PlanEstimateOrder).HasForeignKey(d => d.PlanEstimateOrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PlanEstimateOrderDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PLEOrdNo, x.ModelCode, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<SplSalesPolicyMst>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SPSRCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SPSRType });
            e.HasIndex(x => new { x.OrgId, x.FlagMstValid });
            e.HasMany(x => x.Details).WithOne(d => d.Policy).HasForeignKey(d => d.SplSalesPolicyMstId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.DealerDetails).WithOne(d => d.Policy).HasForeignKey(d => d.SplSalesPolicyMstId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<SplSalesPolicyMstDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SPSRCode, x.ModelCode, x.SpecCode }).IsUnique();
            e.Property(x => x.AmountSupport).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<SplSalesPolicyMstDetailDealer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SPSRCode, x.ModelCode, x.SpecCode, x.DealerCode }).IsUnique();
            e.Property(x => x.AmountSupport).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentPdi>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PmtPDINo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PmtPDIStatus });
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.PDINTotalAmount).HasPrecision(18, 2);
            e.Property(x => x.PDIXTotalAmount).HasPrecision(18, 2);
            e.Property(x => x.PDITotalAmount).HasPrecision(18, 2);
            e.Property(x => x.RXTotalAmount).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.PaymentPdi).HasForeignKey(d => d.PmtPaymentPdiId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentPdiDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PmtPDINo, x.VIN }).IsUnique();
            e.Property(x => x.PDINAmount).HasPrecision(18, 2);
            e.Property(x => x.PDIXAmount).HasPrecision(18, 2);
            e.Property(x => x.PDIAmount).HasPrecision(18, 2);
            e.Property(x => x.RXAmount).HasPrecision(18, 2);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<VatHtcInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.HTCInvoiceCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.VatHTCStatus });
            e.HasIndex(x => new { x.OrgId, x.HTCInvoiceNo });
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.CongTien_Hang).HasPrecision(18, 2);
            e.Property(x => x.CongTien_ThueGTGT).HasPrecision(18, 2);
            e.Property(x => x.CongTien_TT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Invoice).HasForeignKey(d => d.VatHtcInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.DeviceDetails).WithOne(d => d.Invoice).HasForeignKey(d => d.VatHtcInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<VatHtcInvoiceDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.HTCInvoiceCode, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.HTCUnitPrice).HasPrecision(18, 2);
            e.Property(x => x.HTCVAT).HasPrecision(18, 2);
            e.Property(x => x.DiffPrice).HasPrecision(18, 2);
            e.Property(x => x.DonGia).HasPrecision(18, 2);
            e.Property(x => x.TienThueGTGT).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceNew).HasPrecision(18, 2);
            e.Property(x => x.TInvoicePrice).HasPrecision(18, 2);
            e.Property(x => x.DevicePriceTotal).HasPrecision(18, 2);
            e.Property(x => x.DeviceVATTotal).HasPrecision(18, 2);
            e.Property(x => x.DeviceVATPriceTotal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<VatHtcInvoiceDeviceDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.HTCInvoiceCode, x.VIN, x.DeviceCode }).IsUnique();
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.VATTotal).HasPrecision(18, 2);
            e.Property(x => x.PriceVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDocReqList>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DRListCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DRListStatus });
            e.HasIndex(x => new { x.OrgId, x.TypeCRR });
            e.HasMany(x => x.Details).WithOne(d => d.DocReqList).HasForeignKey(d => d.CarDocReqListId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDocReqDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DRListCode, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.Grt_Percent).HasPrecision(18, 2);
            e.Property(x => x.DutyCompleted_Percent).HasPrecision(18, 2);
            e.Property(x => x.Payment_Percent).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.PMPDAmountTotal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // ── Wave 7: 8 cụm mới ──
        b.Entity<AutoMapVin>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ATMVNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ATMVType });
            e.HasMany(x => x.DetailsCar).WithOne(d => d.AutoMapVin).HasForeignKey(d => d.AutoMapVinId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.DetailsVin).WithOne(d => d.AutoMapVin).HasForeignKey(d => d.AutoMapVinId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.HistoryCar).WithOne(d => d.AutoMapVin).HasForeignKey(d => d.AutoMapVinId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<AutoMapVinCarCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ATMVNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.CMVCCIDT_ValPmtDepositPercentFrom).HasPrecision(18, 2);
            e.Property(x => x.CMVCCIDT_ValPmtDepositPercentTo).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<AutoMapVinCarVin>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ATMVNo, x.VIN }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<AutoMapVinCarCarHist>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ATMVNo, x.RoundID, x.CarID });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<BplBusinessPlan>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.BusinessPlanCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.YearPlan });
            e.HasIndex(x => new { x.OrgId, x.BusinessPlanStatus });
            e.HasMany(x => x.Details).WithOne(d => d.BusinessPlan).HasForeignKey(d => d.BplBusinessPlanId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<BplBusinessPlanDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.BusinessPlanCode, x.ModelCode }).IsUnique();
            e.Property(x => x.Rtl_TotalQtyDeal).HasPrecision(18, 2);
            e.Property(x => x.Rtl_QtyM).HasPrecision(18, 2);
            e.Property(x => x.Ord_QtyM).HasPrecision(18, 2);
            e.Property(x => x.BO_TotalQtyBO).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtContractOversea>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ContractNo }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.ContractOversea).HasForeignKey(d => d.CtContractOverseaId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtContractOverseaDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RefNo, x.LCTemp }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ContractNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtLc>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.LCNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ContractNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtPackingList>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PackingListNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.LCNo });
            e.HasIndex(x => new { x.OrgId, x.PLType });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtTkhq>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeclarationNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.OpenDate });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarBankBillMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.BankBillMnNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.BankCode });
            e.HasMany(x => x.Details).WithOne(d => d.BankBillMinutes).HasForeignKey(d => d.CarBankBillMinutesId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarBankBillMinutesDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.BankBillMnNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.Property(x => x.GuarenteeAmont).HasPrecision(18, 2);
            e.Property(x => x.GuarenteePmtAmount_AF).HasPrecision(18, 2);
            e.Property(x => x.ClaimAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 8 Entities
        b.Entity<Dms40FnExpCalcFnExpPmDc>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CaNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.Property(x => x.FnExpPercent).HasPrecision(18, 4);
            e.Property(x => x.PmtDsTCGPercent).HasPrecision(18, 4);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.Dms40FnExpCalcFnExpPmDcId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Dms40FnExpCalcFnExpPmDcDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CaNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.FnDepositAmount).HasPrecision(18, 2);
            e.Property(x => x.FnGrtAmount).HasPrecision(18, 2);
            e.Property(x => x.FnTotalAmount).HasPrecision(18, 2);
            e.Property(x => x.PDAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDocReqTcgList>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DRTCGListCode }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.CarDocReqTcgListId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDocReqTcgDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DRTCGListCode, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarInvoiceList>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.InvoiceListCode }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.CarInvoiceListId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarInvoiceListDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.InvoiceListCode, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarTestCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TestCarCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.CarTestCarId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarTestCarDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TestCarCode, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarTransportMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransportMinutesNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.CarTransportMinutesId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarTransportMinutesDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransportMinutesNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ConfigMapVinCarCarInput>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CfgATMVIpCode, x.ModelCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ModelCode });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.ConfigMapVinCarCarInputId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ConfigMapVinCarCarInputDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CfgATMVIpCode, x.ModelCode, x.DCPType }).IsUnique();
            e.Property(x => x.ValPmtDepositPercentFrom).HasPrecision(18, 2);
            e.Property(x => x.ValPmtDepositPercentTo).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 9 Entities
        b.Entity<PmtGrtClaim>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GrtClaimNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.SignStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtGrtClaimId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGrtClaimDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GrtClaimNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.GuaranteeValue).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGrtClaimExt>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GrtClaimExtNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.GrtClaimExtStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtGrtClaimExtId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGrtClaimExtDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GrtClaimExtNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.Grt_Percent).HasPrecision(18, 2);
            e.Property(x => x.PGD_GuaranteeValue).HasPrecision(18, 2);
            e.Property(x => x.PMGD_GuaranteeValueOrg).HasPrecision(18, 2);
            e.Property(x => x.CC_UnitPriceActual).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqPaymentDiscount>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentDiscountNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.PmtDctStatus });
            e.Property(x => x.SUMTotalDiscountPrice).HasPrecision(18, 2);
            e.Property(x => x.DiscountPercent).HasPrecision(18, 4);
            e.Property(x => x.PenaltyPercent).HasPrecision(18, 4);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.ReqPaymentDiscountId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqPaymentDiscountDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentDiscountNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.PGD_GuaranteeValue).HasPrecision(18, 2);
            e.Property(x => x.AmountPhase1).HasPrecision(18, 2);
            e.Property(x => x.DiscountPercentPhase1).HasPrecision(18, 4);
            e.Property(x => x.DiscountPricePhase1).HasPrecision(18, 2);
            e.Property(x => x.AmountPhase2).HasPrecision(18, 2);
            e.Property(x => x.DiscountPercentPhase2).HasPrecision(18, 4);
            e.Property(x => x.DiscountPricePhase2).HasPrecision(18, 2);
            e.Property(x => x.AmountPhase3).HasPrecision(18, 2);
            e.Property(x => x.DiscountPercentPhase3).HasPrecision(18, 4);
            e.Property(x => x.DiscountPricePhase3).HasPrecision(18, 2);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.TotalDiscountPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoCarRetrieve>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RetrieveOrderNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.RetrieveStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.StoCarRetrieveId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoCarRetrieveDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RetrieveOrderNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoCBReq>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CBReqNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CBReqStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.StoCBReqId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoCBReqDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CBReqNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.StorageCodeTo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoStorageRearrange>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageRearrangeNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.RearrangeStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.StoStorageRearrangeId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoStorageRearrangeDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageRearrangeNo, x.VIN }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrDriveTest>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DriveTestCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DriverTestStatus });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrPDIRequest>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrPDIReqNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DlrPDIReqStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.DlrPDIRequestId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrPDIRequestDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrPDIReqNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CtrCarId });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 10 Entities
        b.Entity<DlrContractCancel>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ContractCNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.ContractCancelStatus });
            e.HasMany(x => x.Cars).WithOne(c => c.Header).HasForeignKey(c => c.DlrContractCancelId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.DlrContractCancelId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrContractCancelCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ContractCNo, x.CtrCarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrContractCancelDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ContractCNo, x.DlrContractNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Dms40DlrCtrCancelMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CancelMinutesNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DlrCtrNo });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.CancelMinutesStatus });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrCA>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AutoId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrStorageLocal>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageCode, x.DealerCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDealerCustomer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CustomerCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.PhoneNo });
            e.HasIndex(x => new { x.OrgId, x.IDCardNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoRearrangeCB>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StoRearCBNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.RearCBStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.StoRearrangeCBId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoRearrangeCBDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StoRearCBNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CBReqNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtTransportIns>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransportInsNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PmtMonth });
            e.HasIndex(x => new { x.OrgId, x.TransportInsStatus });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalAmountVAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtTransportInsId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtTransportInsDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransportInsNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.TransportCost).HasPrecision(18, 2);
            e.Property(x => x.DelayPenaty).HasPrecision(18, 2);
            e.Property(x => x.PriceCar).HasPrecision(18, 2);
            e.Property(x => x.InsuranceCost).HasPrecision(18, 2);
            e.Property(x => x.TotalPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 11: 8 cụm nghiệp vụ (14 bảng)
        b.Entity<DlrContract>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DlrCtrStatus });
            e.HasIndex(x => new { x.OrgId, x.CustomerCode });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.DlrContractId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Cars).WithOne(c => c.Header).HasForeignKey(c => c.DlrContractId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrContractDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo, x.SpecCode, x.ModelCode, x.ColorCode });
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.TotalPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrContractCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo, x.CtrCarId }).IsUnique();
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.UPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.ValVAT).HasPrecision(18, 2);
            e.Property(x => x.UPAfterVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Dms40DlrCtrCancelBankMD>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CancelBankMDNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DlrCtrNo });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.CancelBankMDStatus });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdPerformanceInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RefNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.OrderMonth });
            e.HasIndex(x => new { x.OrgId, x.ProductionMonth });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.OrdPerformanceInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdPerformanceInvoiceDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RefNo, x.LCTemp, x.SpecCode, x.ModelCode, x.ColorCode });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdOrderPlanHTMV>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrderPlanNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FlagIsMonth });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.OrdOrderPlanHTMVId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdOrderPlanHTMVDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrderPlanNo, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PdiVin>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PDIStorageStatus });
            e.HasIndex(x => new { x.OrgId, x.OrderNoMMSDelivery });
            e.Property(x => x.ColorFee).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RDReqInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqIVNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ReqIVStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.RDReqInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RDReqInvoiceDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqIVNo, x.VIN, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RDReqRedeem>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqDMNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DMReqStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.RDReqRedeemId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RDReqRedeemDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqDMNo, x.VIN, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.MortageBankCode });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<VatTcgInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TCGInvoiceCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VatTCGStatus });
            e.HasIndex(x => new { x.OrgId, x.TCGInvoiceNo });
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.CongTien_Hang).HasPrecision(18, 2);
            e.Property(x => x.CongTien_ThueGTGT).HasPrecision(18, 2);
            e.Property(x => x.CongTien_TT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.VatTcgInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<VatTcgInvoiceDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TCGInvoiceCode, x.VIN }).IsUnique();
            e.Property(x => x.TCGUnitPrice).HasPrecision(18, 2);
            e.Property(x => x.TCGVAT).HasPrecision(18, 2);
            e.Property(x => x.DonGia).HasPrecision(18, 2);
            e.Property(x => x.TienThueGTGT).HasPrecision(18, 2);
            e.Property(x => x.TongTienGTGT).HasPrecision(18, 2);
            e.Property(x => x.VTCGIDT_TInvoicePrice).HasPrecision(18, 2);
            e.Property(x => x.DiffPriceSub).HasPrecision(18, 2);
            e.Property(x => x.DiffPrice).HasPrecision(18, 2);
            e.Property(x => x.THANHTIEN).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<SplSPSupportRetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SPSRCode, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.Property(x => x.AmountHTCAppr).HasPrecision(18, 2);
            e.Property(x => x.AmountSupport).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<HRSalesManViolate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SMCode, x.ViolateNumber }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SMHyundaiCode });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MngQuota>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.SpecCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.Property(x => x.QtyQuota).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MngDeviceCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.VIN, x.DeviceTypeCode, x.SpecCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.InputInvoiceNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MMSMnfPlOrder>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrderNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.OrdMonth, x.OrdType });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.MMSMnfPlOrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MMSMnfPlOrderSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrderNo, x.ModelCode, x.SpecCode, x.ColorCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MMSQCDocReq>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DocReqNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DocReqStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.MMSQCDocReqId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MMSQCDocReqDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DocReqNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DocReqDtlStatus });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 13 Turbo-A: 12 cụm nghiệp vụ/Master/System phi-báo-cáo
        b.Entity<DlrCtmVisit>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.CtmVisitCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VisitDTime });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrCtrPaymentType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DCPType }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrMstDealerContractFormPrint>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TempPrint }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.TempPrintType, x.FlagActive });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DLSLogCarSv>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.DealNo });
            e.HasIndex(x => new { x.OrgId, x.CreatedDateTime });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<HRSalesManOfMonth>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.HRMonth }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.HRSalesManOfMonthId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<HRSalesManOfMonthDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.HRMonth, x.SMCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MngReportDataMonth>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RptMonth, x.RptName });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StMinInvBalance>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StMinInvNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.HasMany(x => x.Specs).WithOne(s => s.Header).HasForeignKey(s => s.StMinInvBalanceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Dealers).WithOne(d => d.Header).HasForeignKey(d => d.StMinInvBalanceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StMinInvBalanceSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StMinInvNo, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StMinInvBalanceDealer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StMinInvNo, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoStorageTransaction>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.VIN, x.RefNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.StorageCode, x.DTimeFrom });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<WOSchedule>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CreatedDate }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.WOScheduleId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.DetailDates).WithOne(d => d.Header).HasForeignKey(d => d.WOScheduleId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<WOScheduleDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CreatedDate, x.WorkOrderNo, x.SpecCode, x.ColorCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<WOScheduleDetailDate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CreatedDate, x.WorkOrderNo, x.SpecCode, x.ColorCode, x.PlanDate }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MapSGSO>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.ObjectCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.BizUserType, x.so_ObjectType });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MapSGSU>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.UserCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PartnerCode });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<AutoMapVINStorageRate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageCode, x.ModelCode, x.SpecCode, x.ColorExtCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.Property(x => x.MBTVal).HasPrecision(18, 2);
            e.Property(x => x.MBVal).HasPrecision(18, 2);
            e.Property(x => x.MTVal).HasPrecision(18, 2);
            e.Property(x => x.MNVal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 14 Turbo-A: 14 cụm controller nghiệp vụ phi-Rpt*
        b.Entity<AutoMapVINDistributionSumRate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.SpecCode, x.ColorExtCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FlagActive });
            e.Property(x => x.MBVal).HasPrecision(18, 2);
            e.Property(x => x.MTVal).HasPrecision(18, 2);
            e.Property(x => x.MNVal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlrContractDtlHis>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo, x.VersionDTimeCurr, x.UpdateBy });
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.CreatedDate });
            e.Property(x => x.Qty).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RQBankingTransaction>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RQ_BankingTransNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.BkTransStatus });
            e.HasMany(x => x.Pmts).WithOne(d => d.Header).HasForeignKey(d => d.RQBankingTransactionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.PmtDtls).WithOne(d => d.Header).HasForeignKey(d => d.RQBankingTransactionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Grts).WithOne(d => d.Header).HasForeignKey(d => d.RQBankingTransactionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.GrtDtls).WithOne(d => d.Header).HasForeignKey(d => d.RQBankingTransactionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.AttachFiles).WithOne(d => d.Header).HasForeignKey(d => d.RQBankingTransactionId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RQBankingTransPmt>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RQ_BankingTransNo });
            e.Property(x => x.TransferAmount).HasPrecision(18, 2);
            e.Property(x => x.InterestRate).HasPrecision(18, 4);
            e.Property(x => x.LoanLimit).HasPrecision(18, 2);
            e.Property(x => x.AmountDisbursed).HasPrecision(18, 2);
            e.Property(x => x.DisbursementAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RQBankingTransPmtDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RQ_BankingTransNo, x.CarId }).IsUnique();
            e.Property(x => x.PMTPercent).HasPrecision(18, 2);
            e.Property(x => x.PMTAmount).HasPrecision(18, 2);
            e.Property(x => x.AmountActual).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RQBankingTransGrt>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RQ_BankingTransNo });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.GrtAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RQBankingTransGrtDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RQ_BankingTransNo, x.CarId }).IsUnique();
            e.Property(x => x.GrtPercent).HasPrecision(18, 2);
            e.Property(x => x.GrtAmount).HasPrecision(18, 2);
            e.Property(x => x.AmountActual).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RQBankingTransAttachFile>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RQ_BankingTransNo, x.FileIndex });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecCretaFLAwardMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CretaFLAwardMinutesNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.CretaFLAwardMinutesStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.RecCretaFLAwardMinutesId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecCretaFLAwardMinutesDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CretaFLAwardMinutesNo, x.RefNo }).IsUnique();
            e.Property(x => x.PointsBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.VATAmount).HasPrecision(18, 2);
            e.Property(x => x.PointsWithVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecDLConfirmTVBHAwardMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DLConfirmTVBHAwardMinutesNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.DLConfirmTVBHAwardMinutesStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.RecDLConfirmTVBHAwardMinutesId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecDLConfirmTVBHAwardMinutesDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DLConfirmTVBHAwardMinutesNo, x.VIN }).IsUnique();
            e.Property(x => x.SupportCosts).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecHTVConfirmTVBHAwardMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.HTVConfirmTVBHAwardMinutesNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.HTVConfirmTVBHAwardMinutesStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.RecHTVConfirmTVBHAwardMinutesId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecHTVConfirmTVBHAwardMinutesDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.HTVConfirmTVBHAwardMinutesNo, x.RefNo }).IsUnique();
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecSaleAwardMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SaleAwardMinutesNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.SaleAwardMinutesStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.RecSaleAwardMinutesId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<RecSaleAwardMinutesDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SaleAwardMinutesNo, x.VIN }).IsUnique();
            e.Property(x => x.AmountAward).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVM>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVMNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PaymentAVMStatus, x.HTVSignStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentAVMId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVMDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVMNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVMS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVMSNo }).IsUnique();
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VATAmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentAVMSId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVMSDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVMSNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVN>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVNNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PaymentAVNStatus, x.HTVSignStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentAVNId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVNDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVNNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVNS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVNSNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PaymentAVNSStatus, x.HTVSignStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VATAmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentAVNSId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentAVNSDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentAVNSNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentBD>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentBDNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PmtMonth, x.PaymentBDStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentBDId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentBDDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentBDNo, x.VIN }).IsUnique();
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.BDAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentELB>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentELBNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PaymentELBStatus, x.HTVSignStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentELBId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentELBDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentELBNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentELBS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentELBSNo }).IsUnique();
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VATAmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentELBSId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentELBSDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentELBSNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 15 Turbo-A
        b.Entity<ESignFile>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.FileName });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<InvoiceTempInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TInvoiceCode, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PivotKHSXItem>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.MNFPLNO, x.DATE });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PivotMnfPlanMnfSummaryItem>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.LOTNO, x.ORDERNO, x.EFFDATE });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReportPivotRetailContractItem>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TypeReport, x.DCDEALERCODE, x.SPECCODE });
            e.Property(x => x.UNITPRICE).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReportPivotRevenueBySpecItem>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RptYear, x.DEALERCODE, x.ACTUALSPEC }).IsUnique();
            e.Property(x => x.TONGDOANHTHU_01).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_02).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_03).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_04).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_05).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_06).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_07).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_08).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_09).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_10).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_11).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU_12).HasPrecision(18, 2);
            e.Property(x => x.TONGDOANHTHU).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentGPS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentGPSNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PaymentGPSStatus, x.HTVSignStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalAmountVAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentGPSId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentGPSDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentGPSNo, x.VIN }).IsUnique();
            e.Property(x => x.PriceGPS).HasPrecision(18, 2);
            e.Property(x => x.AmountGPS).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentPremium>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentPremiumNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PaymentPremiumStatus, x.HTVSignStatus });
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentPremiumId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentPremiumDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentPremiumNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentPremiumS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentPremiumSNo }).IsUnique();
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VATAmountTotal).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentPremiumSId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentPremiumSDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentPremiumSNo, x.VIN }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentStorage>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentStorageNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PmtMonth, x.PaymentStorageStatus });
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.AmountVAT).HasPrecision(18, 2);
            e.Property(x => x.AmountVATTotal).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.PmtPaymentStorageId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentStorageDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentStorageNo, x.VIN }).IsUnique();
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.Property(x => x.AmountBCP).HasPrecision(18, 2);
            e.Property(x => x.AmountLK).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstArea>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AreaCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstProvince>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ProvinceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstBank>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.BankCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstBankAccount>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AccountNo, x.BankCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstBankDealer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.BankCode, x.DealerCode }).IsUnique();
            e.Property(x => x.CreditAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 16 Turbo-A: 22 controller Mst* (23 thực thể)
        b.Entity<MstAmplitudeApprOrd>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.ModelCode }).IsUnique();
            e.Property(x => x.AmplitudeOrdMax).HasPrecision(18, 2);
            e.Property(x => x.AmplitudePlanMax).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstATMVNewSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ATMVNSCode }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.MstATMVNewSpecId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstATMVNewSpecDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ATMVNSCode, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstAVM>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AVMCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstAVMSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AVMCode, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstAVN>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AVNCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCabinCertificate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CabinCertificateNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCalendar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CalendarType, x.Date }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarAllocationByArea>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.SpecCode }).IsUnique();
            e.Property(x => x.MBPercent).HasPrecision(18, 2);
            e.Property(x => x.MTPercent).HasPrecision(18, 2);
            e.Property(x => x.MNPercent).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarCancelType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CarCancelType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarColor>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.ColorCode }).IsUnique();
            e.Property(x => x.ColorFee).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarDriverTest>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DrvTestPlateNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.AmountSupport1).HasPrecision(18, 2);
            e.Property(x => x.AmountSupport2).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCardType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.IDCardType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SpecCode }).IsUnique();
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarModel>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarOCN>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.OCNCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarPrice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SOType, x.SpecCode, x.EffectiveDate, x.ModelCode, x.ColorCode, x.WSPriceGroupCode, x.ProductionYear }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SpecCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ModelCode });
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCarStdOpt>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.StdOptCode, x.GradeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstContractUpdateType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ContractUpdateType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCostType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CostTypeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCtmRangeAge>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RangeAgeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCtrCancelTypeDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CtrCTDNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 17 Turbo-A: 27 controller Mst* (29 thực thể)
        b.Entity<MstCustomerBase>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CustomerBaseCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstCustomerType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CustomerType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealerInventoryThreshold>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.ModelCode }).IsUnique();
            e.Property(x => x.Qty).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealerSale>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.DealerSaleCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealerSalesGroupType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SalesGroupType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealerSalesType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SalesType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealerType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDealerZone>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.ZoneCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDelayTransports>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageCode, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDepartment>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DepartmentCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDevicePriceSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeviceTypeCode, x.SpecCode, x.DeviceCode, x.EffectiveDate }).IsUnique();
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.PriceVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDeviceType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeviceTypeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDeviceTypeSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeviceTypeCode, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDiscount>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.EffectiveDate }).IsUnique();
            e.Property(x => x.DiscountPercent).HasPrecision(18, 4);
            e.Property(x => x.PenaltyPercent).HasPrecision(18, 4);
            e.Property(x => x.FnExpPercent).HasPrecision(18, 4);
            e.Property(x => x.PmtDsTCGPercent).HasPrecision(18, 4);
            e.Property(x => x.PenaltyPercentTCKT).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDistrict>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DistrictCode, x.ProvinceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDOATCondition>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DOATConditionCode }).IsUnique();
            e.Property(x => x.ValFrom).HasPrecision(18, 2);
            e.Property(x => x.ValTo).HasPrecision(18, 2);
            e.Property(x => x.DutyCompleteValFrom).HasPrecision(18, 2);
            e.Property(x => x.DutyCompleteValTo).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.MstDOATConditionId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstDOATConditionDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DOATConditionCode, x.ModelCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstEmailStaffWarning>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.EmailSWCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstFormBusinessSupport>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.FormBusinessSupportCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInsuranceCompany>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.InsCompanyCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInsuranceFee>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.InsuranceContractNo }).IsUnique();
            e.Property(x => x.InsurancePercent).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInsuranceType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.InsCompanyCode, x.InsTypeCode, x.EffectiveDate }).IsUnique();
            e.Property(x => x.Rate).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInventoryCost>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CostTypeCode, x.StorageCode }).IsUnique();
            e.HasMany(x => x.Models).WithOne(m => m.Header).HasForeignKey(m => m.MstInventoryCostId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInventoryCostModel>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CostTypeCode, x.StorageCode, x.ModelCode }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInvoiceID>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.InvoiceIDCode, x.InvoiceIDType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstInvoiceSetup>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstMaintainTask>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.MtnTkCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstMaintainTaskItem>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.MtnTkCode, x.MtnTkItemCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 18 Turbo-A: 27 controller Mst* (28 thực thể mới)
        b.Entity<MstMapVINSupplyDistributionSum>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SPDBSCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstMarriage>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.MarriageCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstMinInventory>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.SpecCode }).IsUnique();
            e.Property(x => x.QtyInv).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstMngRateTonKhoBanHang>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.ModelCode }).IsUnique();
            e.Property(x => x.NguongBH).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstOrgCKS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.OrgCKSNumber }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstParamPDI>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ParamCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPart>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PartCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPaymentTerm>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PMTermNo }).IsUnique();
            e.Property(x => x.DepositPercent).HasPrecision(18, 4);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 4);
            e.Property(x => x.DutyCompletePercent).HasPrecision(18, 4);
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.MstPaymentTermId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Dealers).WithOne(d => d.Header).HasForeignKey(d => d.MstPaymentTermId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPaymentTermDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PMTermNo, x.ModelCode, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPaymentTermDealer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PMTermNo, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPaymentType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPlant>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PlantCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPointRegis>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PointRegisCode, x.DealerCode }).IsUnique();
            e.Property(x => x.Radius).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPort>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PortCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPortType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PortType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstPosition>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PositionCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstQualification>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.QualificationCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstQuota>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.QuotaCode, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstRateApprOrderModelMax>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode, x.ModelCode }).IsUnique();
            e.Property(x => x.RateApprMax).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstRegistrationInfo>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.RegistYear, x.ProvinceCode }).IsUnique();
            e.Property(x => x.Qty).HasPrecision(18, 2);
            e.Property(x => x.RegistPercent).HasPrecision(18, 4);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstReqInvoiceType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSalesManType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DepartmentCode, x.SMType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSalesManTypeCertificate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DepartmentCode, x.SMType, x.CertificateCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSalesOrderType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SOType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSalesPolicy>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SPCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSettingRunJob>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.JobCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstSourceInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SourceInvoiceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<MstStorage>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Wave 19 FINAL-A
        b.Entity<MstStorageAreaRate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageCode, x.ModelCode, x.SpecCode, x.ColorExtCode }).IsUnique();
            e.Property(x => x.MBTVal).HasPrecision(18, 4);
            e.Property(x => x.MBVal).HasPrecision(18, 4);
            e.Property(x => x.MTVal).HasPrecision(18, 4);
            e.Property(x => x.MNVal).HasPrecision(18, 4);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstStorageGlobal>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.StorageCode, x.ModelCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstSysConfigInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTCGCarPrice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SOType, x.SpecCode, x.EffectiveDate }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTCGCarSalePrice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SpecCode }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTraining>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TrainingCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.TrainingUserCode }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Header).HasForeignKey(d => d.MstTrainingId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTrainingDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TrainingDtlCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.TrainingCode, x.SMHyundaiCode, x.OrganizeDate }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTranspFeeVer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TFVCode }).IsUnique();
            e.HasMany(x => x.Details).WithOne(d => d.Version).HasForeignKey(d => d.MstTranspFeeVerId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTranspFee>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TFVCode, x.ProvinceCodeFrom, x.DistrictCodeFrom, x.ProvinceCodeTo, x.DistrictCodeTo, x.TransporterCode, x.ModelCode }).IsUnique();
            e.Property(x => x.ValFee).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTransporter>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransporterCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTransporterCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransporterCode, x.PlateNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstTransporterDriver>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TransporterCode, x.DriverId }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstUnitPriceAVN>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AVNCode }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstUnitPriceGPS>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ContractNo }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstUPAVMSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AVMCode, x.SpecCode }).IsUnique();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstVINProductionYearActual>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.AssemblyStatus, x.VINCharacters }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstWarrantyExpires>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstWSPriceGroup>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.WSPriceGroupCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstWSPriceGroupProvince>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.WSPriceGroupCode, x.ProvinceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstZone>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ZoneCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MMSMstCarColor>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode, x.ColorCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MMSMstCarModel>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ModelCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MMSMstCarSpec>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MMSMstMnfPlOrderType>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrdType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<SysGroup>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GroupCode }).IsUnique();
            e.HasMany(x => x.Accesses).WithOne(d => d.Group).HasForeignKey(d => d.SysGroupId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.UsersInGroup).WithOne(d => d.Group).HasForeignKey(d => d.SysGroupId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<SysAccess>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.ObjectCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<SysUserInGroup>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<SysUser>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ZTempMstProvince>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ProvinceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<MstLoaiThung>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.LoaiThung }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<BiFisIndicator>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.IndicatorCode, x.PeriodCode, x.DealerCode }).IsUnique();
            e.Property(x => x.TargetValue).HasPrecision(18, 2);
            e.Property(x => x.ActualValue).HasPrecision(18, 2);
            e.Property(x => x.PreviousValue).HasPrecision(18, 2);
            e.Property(x => x.VariancePercent).HasPrecision(10, 2);
            e.Property(x => x.FulfillmentPercent).HasPrecision(10, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<BiFisSyncLog>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SyncedAt });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ThiOnlineSubject>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SubjectCode }).IsUnique();
            e.Property(x => x.PassScore).HasPrecision(6, 2);
            e.Property(x => x.MaxScore).HasPrecision(6, 2);
            e.HasMany(x => x.Questions).WithOne(q => q.Subject).HasForeignKey(q => q.ThiOnlineSubjectId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ThiOnlineQuestion>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.QuestionCode }).IsUnique();
            e.Property(x => x.Points).HasPrecision(6, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ThiOnlineCandidate>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SMCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.IdentityCardNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ThiOnlineExamSession>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TestGid }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ThiOnlineAttempt>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TestId }).IsUnique();
            e.Property(x => x.NumericScore).HasPrecision(6, 2);
            e.Property(x => x.MaxScore).HasPrecision(6, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ThiOnlineSyncLog>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SyncedAt });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ReorderPolicy>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SkuCode, x.WarehouseId }).IsUnique();
            e.Property(x => x.OnHandQty).HasPrecision(18, 2);
            e.Property(x => x.OnOrderQty).HasPrecision(18, 2);
            e.Property(x => x.ReservedQty).HasPrecision(18, 2);
            e.Property(x => x.MinQty).HasPrecision(18, 2);
            e.Property(x => x.MaxQty).HasPrecision(18, 2);
            e.Property(x => x.SafetyStock).HasPrecision(18, 2);
            e.Property(x => x.DailyDemandAvg).HasPrecision(18, 2);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<ReplenishmentOrderDraft>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PoCode }).IsUnique();
            e.Property(x => x.TotalQty).HasPrecision(18, 2);
            e.Property(x => x.EstimatedAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<CycleCountSession>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.Code }).IsUnique();
            e.Property(x => x.VarianceValue).HasPrecision(18, 2);
            e.HasMany(x => x.Lines).WithOne(l => l.Session).HasForeignKey(l => l.SessionId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<CycleCountLine>(e =>
        {
            e.HasIndex(x => new { x.SessionId, x.SkuCode });
            e.Property(x => x.SystemQty).HasPrecision(18, 2);
            e.Property(x => x.CountedQty).HasPrecision(18, 2);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Property(x => x.VarianceQty).HasPrecision(18, 2);
            e.Property(x => x.VarianceAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<InventoryAuditLog>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.EntityType, x.EntityId });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<LotGenealogyEdge>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.EdgeCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FromNodeCode });
            e.HasIndex(x => new { x.OrgId, x.ToNodeCode });
            e.HasIndex(x => new { x.OrgId, x.LotCode });
            e.HasIndex(x => new { x.OrgId, x.SerialOrVin });
            e.Property(x => x.Quantity).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<RecallCampaign>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CampaignCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.TargetLotOrSerial });
            e.HasIndex(x => new { x.OrgId, x.Status });
            e.Property(x => x.AffectedQty).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
        b.Entity<EntityAuditLog>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.EntryCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.EntityType, x.EntityId });
            e.HasIndex(x => new { x.OrgId, x.CreatedAtUtc });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        // Hai người cùng duyệt hay ghi sổ một chứng từ thì chỉ một lượt thắng: UPDATE kèm giá trị cũ, lệch thì DbUpdateConcurrencyException (API trả 409).
        foreach (var p in b.Model.GetEntityTypes().SelectMany(e => e.GetProperties()).Where(p => !p.IsPrimaryKey() && (p.Name.EndsWith("Status") || p.Name is "PaidAmount" or "DebtBalance")))
            p.IsConcurrencyToken = true;

        // Bảng có mã đại lý: người của đại lý chỉ thấy dòng của mình và dòng dùng chung (chưa gắn đại lý nào).
        // Danh mục đại lý và tài khoản không lọc: màn chọn đại lý và đăng nhập cần đọc đủ.
        var filter = typeof(AppDbContext).GetMethod(nameof(FilterByDealer), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        foreach (var t in b.Model.GetEntityTypes().Where(IsDealerOwned).Select(e => e.ClrType).ToList())
            filter.MakeGenericMethod(t).Invoke(this, [b]);
    }

    private static bool IsDealerOwned(Microsoft.EntityFrameworkCore.Metadata.IReadOnlyEntityType e) =>
        e.FindProperty("DealerCode")?.ClrType == typeof(string) && typeof(IOrgOwned).IsAssignableFrom(e.ClrType)
        && e.ClrType != typeof(MstDealer) && e.ClrType != typeof(SysUser);

    private void FilterByDealer<T>(ModelBuilder b) where T : class, IOrgOwned =>
        b.Entity<T>().HasQueryFilter(x => x.OrgId == _tenant.OrgId
            && (_tenant.IsHQ || string.IsNullOrEmpty(EF.Property<string?>(x, "DealerCode")) || EF.Property<string?>(x, "DealerCode") == _tenant.DealerCode));

    public override int SaveChanges() { StampOrg(); return base.SaveChanges(); }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { StampOrg(); return base.SaveChangesAsync(ct); }

    /// <summary>Tổ chức luôn lấy từ phiên: không nhận mã tổ chức trong thân yêu cầu khi thêm, không cho đổi tổ chức khi sửa.</summary>
    private void StampOrg()
    {
        foreach (var e in ChangeTracker.Entries<IOrgOwned>())
            if (e.State == EntityState.Added)
            {
                e.Entity.OrgId = _tenant.OrgId;
                // Người của đại lý không tạo được chứng từ đứng tên đại lý khác.
                if (!_tenant.IsHQ && IsDealerOwned(e.Metadata))
                {
                    var dealer = e.Property("DealerCode");
                    if (_tenant.DealerCode != null) dealer.CurrentValue = _tenant.DealerCode;
                    else if (!string.IsNullOrEmpty(dealer.CurrentValue as string))
                        throw new MiniDMS.Services.CarDomainException("DealerCode_NotAssigned", "Tài khoản chưa được gán đại lý. Hãy nhờ quản trị gán mã đại lý trước khi lập chứng từ.", 403);
                }
            }
            else if (e.State == EntityState.Modified && e.Property(x => x.OrgId) is { IsModified: true } org)
            {
                org.CurrentValue = org.OriginalValue;
                org.IsModified = false;
            }
    }
}
