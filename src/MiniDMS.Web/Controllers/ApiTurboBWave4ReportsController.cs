using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON + CSV API cho 15 Báo cáo Rpt* tiếp theo (#45..#59) — MiniDMS Turbo-B Wave 4.
/// Cô lập hoàn toàn trong cụm route /api/v1/reports/* để merge additive sạch vào main.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
[Produces("application/json")]
public class ApiTurboBWave4ReportsController(
    IRptPmtGuaranteeBankMarketSum01Service grtMarketSvc,
    IRptPmtPaymentDtlByDealerService pmtDtlDealerSvc,
    IRptPmtPaymentLoanBankMarketSum01Service loanMarketSvc,
    IRptPrincipleContractService principleCtrSvc,
    IRptProfileGuaranteeEffectService profileGrtSvc,
    IRptQuotaForDealerService quotaSvc,
    IRptReportCarDocReqService docReqRptSvc,
    IRptRevenueHTCInvoiceService revHtcInvSvc,
    IRptSaleBaoCaoTongHopGetService bcthSvc,
    IRptSalesBalanceOrderService sboSvc,
    IRptSalesCtmCare01Service ctmCareSvc,
    IRptSalesDelivery01Service dlv01Svc,
    IRptSalesExpectedTargetService expTargetSvc,
    IRptSalesPeriod01Service period01Svc,
    IRptSalesReportService salesRptSvc) : ControllerBase
{
    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    private IActionResult CsvFile(byte[] bytes, string prefix)
    {
        var f = ReportFileFormatter.Convert(bytes, prefix, Request.Query["format"].ToString());
        return File(f.Content, f.Mime, f.FileName);
    }

    // 45. RptPmtGuaranteeBankMarketSum01
    [HttpGet("pmt-guarantee-bank-market-sum-01")]
    public Task<IActionResult> SearchPmtGuaranteeMarket([FromQuery] RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => Ok(await grtMarketSvc.SearchAsync(filter)));

    [HttpGet("pmt-guarantee-bank-market-sum-01/detail")]
    public Task<IActionResult> SearchDetailPmtGuaranteeMarket([FromQuery] RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => Ok(await grtMarketSvc.SearchDetailAsync(filter)));

    [HttpGet("pmt-guarantee-bank-market-sum-01/export")]
    public Task<IActionResult> ExportPmtGuaranteeMarket([FromQuery] RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await grtMarketSvc.ExportCsvAsync(filter), "Rpt_PmtGuaranteeBankMarketSum_01"));

    [HttpGet("pmt-guarantee-bank-market-sum-01/export-detail")]
    public Task<IActionResult> ExportDetailPmtGuaranteeMarket([FromQuery] RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await grtMarketSvc.ExportDetailCsvAsync(filter), "Rpt_PmtGuaranteeBankMarketSum_01_Detail"));

    // 46. RptPmtPaymentDtlByDealer
    [HttpGet("pmt-payment-dtl-by-dealer")]
    public Task<IActionResult> SearchPmtPaymentDtlByDealer([FromQuery] RptPmtPaymentDtlByDealerSearchFilter filter)
        => ExecAsync(async () => Ok(await pmtDtlDealerSvc.SearchAsync(filter)));

    [HttpGet("pmt-payment-dtl-by-dealer/export")]
    public Task<IActionResult> ExportPmtPaymentDtlByDealer([FromQuery] RptPmtPaymentDtlByDealerSearchFilter filter)
        => ExecAsync(async () => CsvFile(await pmtDtlDealerSvc.ExportCsvAsync(filter), "Rpt_PmtPaymentDtl_ByDealer"));

    // 47. RptPmtPaymentLoanBankMarketSum01
    [HttpGet("pmt-payment-loan-bank-market-sum-01")]
    public Task<IActionResult> SearchPmtPaymentLoanMarket([FromQuery] RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => Ok(await loanMarketSvc.SearchAsync(filter)));

    [HttpGet("pmt-payment-loan-bank-market-sum-01/detail")]
    public Task<IActionResult> SearchDetailPmtPaymentLoanMarket([FromQuery] RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => Ok(await loanMarketSvc.SearchDetailAsync(filter)));

    [HttpGet("pmt-payment-loan-bank-market-sum-01/export")]
    public Task<IActionResult> ExportPmtPaymentLoanMarket([FromQuery] RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await loanMarketSvc.ExportCsvAsync(filter), "Rpt_PmtPaymentLoanBankMarketSum_01"));

    [HttpGet("pmt-payment-loan-bank-market-sum-01/export-detail")]
    public Task<IActionResult> ExportDetailPmtPaymentLoanMarket([FromQuery] RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await loanMarketSvc.ExportDetailCsvAsync(filter), "Rpt_PmtPaymentLoanBankMarketSum_01_Detail"));

    // 48. RptPrincipleContract
    [HttpGet("principle-contract")]
    public Task<IActionResult> SearchPrincipleContract([FromQuery] RptPrincipleContractSearchFilter filter)
        => ExecAsync(async () => Ok(await principleCtrSvc.SearchAsync(filter)));

    [HttpGet("principle-contract/export")]
    public Task<IActionResult> ExportPrincipleContract([FromQuery] RptPrincipleContractSearchFilter filter)
        => ExecAsync(async () => CsvFile(await principleCtrSvc.ExportCsvAsync(filter), "Rpt_PrincipleContract"));

    // 49. RptProfileGuaranteeEffect
    [HttpGet("profile-guarantee-effect")]
    public Task<IActionResult> SearchProfileGuaranteeEffect([FromQuery] RptProfileGuaranteeEffectSearchFilter filter)
        => ExecAsync(async () => Ok(await profileGrtSvc.SearchAsync(filter)));

    [HttpGet("profile-guarantee-effect/export")]
    public Task<IActionResult> ExportProfileGuaranteeEffect([FromQuery] RptProfileGuaranteeEffectSearchFilter filter)
        => ExecAsync(async () => CsvFile(await profileGrtSvc.ExportCsvAsync(filter), "Rpt_ProfileGuaranteeEffect"));

    // 50. RptQuotaForDealer
    [HttpGet("quota-for-dealer")]
    public Task<IActionResult> SearchQuotaForDealer([FromQuery] RptQuotaForDealerSearchFilter filter)
        => ExecAsync(async () => Ok(await quotaSvc.SearchAsync(filter)));

    [HttpGet("quota-for-dealer/export")]
    public Task<IActionResult> ExportQuotaForDealer([FromQuery] RptQuotaForDealerSearchFilter filter)
        => ExecAsync(async () => CsvFile(await quotaSvc.ExportCsvAsync(filter), "Mng_Quota"));

    // 51. RptReportCarDocReq
    [HttpGet("report-car-doc-req")]
    public Task<IActionResult> SearchReportCarDocReq([FromQuery] RptReportCarDocReqSearchFilter filter)
        => ExecAsync(async () => Ok(await docReqRptSvc.SearchAsync(filter)));

    [HttpGet("report-car-doc-req/export")]
    public Task<IActionResult> ExportReportCarDocReq([FromQuery] RptReportCarDocReqSearchFilter filter)
        => ExecAsync(async () => CsvFile(await docReqRptSvc.ExportCsvAsync(filter), "Rpt_ReportCarDocReq"));

    // 52. RptRevenueHTCInvoice
    [HttpGet("revenue-htc-invoice")]
    public Task<IActionResult> SearchRevenueHtcInvoice([FromQuery] RptRevenueHTCInvoiceSearchFilter filter)
        => ExecAsync(async () => Ok(await revHtcInvSvc.SearchAsync(filter)));

    [HttpGet("revenue-htc-invoice/export")]
    public Task<IActionResult> ExportRevenueHtcInvoice([FromQuery] RptRevenueHTCInvoiceSearchFilter filter)
        => ExecAsync(async () => CsvFile(await revHtcInvSvc.ExportCsvAsync(filter), "Rpt_Revenue_HTCInvoice"));

    // 53. RptSaleBaoCaoTongHopGet
    [HttpGet("sale-bao-cao-tong-hop")]
    public Task<IActionResult> SearchSaleBcth([FromQuery] RptSaleBaoCaoTongHopGetSearchFilter filter)
        => ExecAsync(async () => Ok(await bcthSvc.SearchAsync(filter)));

    [HttpGet("sale-bao-cao-tong-hop/export")]
    public Task<IActionResult> ExportSaleBcth([FromQuery] RptSaleBaoCaoTongHopGetSearchFilter filter)
        => ExecAsync(async () => CsvFile(await bcthSvc.ExportCsvAsync(filter), "Rpt_Sale_BaoCaoTongHopGet"));

    // 54. RptSalesBalanceOrder
    [HttpGet("sales-balance-order")]
    public Task<IActionResult> SearchSalesBalanceOrder([FromQuery] RptSalesBalanceOrderSearchFilter filter)
        => ExecAsync(async () => Ok(await sboSvc.SearchAsync(filter)));

    [HttpGet("sales-balance-order/detail")]
    public Task<IActionResult> SearchDetailSalesBalanceOrder([FromQuery] RptSalesBalanceOrderSearchFilter filter)
        => ExecAsync(async () => Ok(await sboSvc.SearchDetailAsync(filter)));

    [HttpGet("sales-balance-order/export")]
    public Task<IActionResult> ExportSalesBalanceOrder([FromQuery] RptSalesBalanceOrderSearchFilter filter)
        => ExecAsync(async () => CsvFile(await sboSvc.ExportCsvAsync(filter), "Rpt_SalesBalanceOrder"));

    [HttpGet("sales-balance-order/export-detail")]
    public Task<IActionResult> ExportDetailSalesBalanceOrder([FromQuery] RptSalesBalanceOrderSearchFilter filter)
        => ExecAsync(async () => CsvFile(await sboSvc.ExportDetailCsvAsync(filter), "Rpt_SalesBalanceOrderDtl"));

    // 55. RptSalesCtmCare01
    [HttpGet("sales-ctm-care-01")]
    public Task<IActionResult> SearchSalesCtmCare01([FromQuery] RptSalesCtmCare01SearchFilter filter)
        => ExecAsync(async () => Ok(await ctmCareSvc.SearchAsync(filter)));

    [HttpGet("sales-ctm-care-01/export")]
    public Task<IActionResult> ExportSalesCtmCare01([FromQuery] RptSalesCtmCare01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await ctmCareSvc.ExportCsvAsync(filter), "RptSales_CtmCare_01"));

    // 56. RptSalesDelivery01
    [HttpGet("sales-delivery-01")]
    public Task<IActionResult> SearchSalesDelivery01([FromQuery] RptSalesDelivery01SearchFilter filter)
        => ExecAsync(async () => Ok(await dlv01Svc.SearchAsync(filter)));

    [HttpGet("sales-delivery-01/detail")]
    public Task<IActionResult> SearchDetailSalesDelivery01([FromQuery] RptSalesDelivery01SearchFilter filter)
        => ExecAsync(async () => Ok(await dlv01Svc.SearchDetailAsync(filter)));

    [HttpGet("sales-delivery-01/export")]
    public Task<IActionResult> ExportSalesDelivery01([FromQuery] RptSalesDelivery01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlv01Svc.ExportCsvAsync(filter), "RptSales_Delivery_01"));

    [HttpGet("sales-delivery-01/export-detail")]
    public Task<IActionResult> ExportDetailSalesDelivery01([FromQuery] RptSalesDelivery01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlv01Svc.ExportDetailCsvAsync(filter), "RptSales_Delivery_01_Detail"));

    // 57. RptSalesExpectedTarget
    [HttpGet("sales-expected-target")]
    public Task<IActionResult> SearchSalesExpectedTarget([FromQuery] RptSalesExpectedTargetSearchFilter filter)
        => ExecAsync(async () => Ok(await expTargetSvc.SearchAsync(filter)));

    [HttpGet("sales-expected-target/detail")]
    public Task<IActionResult> SearchDetailSalesExpectedTarget([FromQuery] RptSalesExpectedTargetSearchFilter filter)
        => ExecAsync(async () => Ok(await expTargetSvc.SearchDetailAsync(filter)));

    [HttpGet("sales-expected-target/export")]
    public Task<IActionResult> ExportSalesExpectedTarget([FromQuery] RptSalesExpectedTargetSearchFilter filter)
        => ExecAsync(async () => CsvFile(await expTargetSvc.ExportCsvAsync(filter), "Rpt_SalesExpectedTarget"));

    // 58. RptSalesPeriod01
    [HttpGet("sales-period-01")]
    public Task<IActionResult> SearchSalesPeriod01([FromQuery] RptSalesPeriod01SearchFilter filter)
        => ExecAsync(async () => Ok(await period01Svc.SearchAsync(filter)));

    [HttpGet("sales-period-01/detail")]
    public Task<IActionResult> SearchDetailSalesPeriod01([FromQuery] RptSalesPeriod01SearchFilter filter)
        => ExecAsync(async () => Ok(await period01Svc.SearchDetailAsync(filter)));

    [HttpGet("sales-period-01/export")]
    public Task<IActionResult> ExportSalesPeriod01([FromQuery] RptSalesPeriod01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await period01Svc.ExportCsvAsync(filter), "RptSales_Period_01"));

    [HttpGet("sales-period-01/export-detail")]
    public Task<IActionResult> ExportDetailSalesPeriod01([FromQuery] RptSalesPeriod01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await period01Svc.ExportDetailCsvAsync(filter), "RptSales_Period_01_Detail"));

    // 59. RptSalesReport
    [HttpGet("sales-report")]
    public Task<IActionResult> SearchSalesReport([FromQuery] RptSalesReportSearchFilter filter)
        => ExecAsync(async () => Ok(await salesRptSvc.SearchAsync(filter)));

    [HttpGet("sales-report/detail")]
    public Task<IActionResult> SearchDetailSalesReport([FromQuery] RptSalesReportSearchFilter filter)
        => ExecAsync(async () => Ok(await salesRptSvc.SearchDetailAsync(filter)));

    [HttpGet("sales-report/export")]
    public Task<IActionResult> ExportSalesReport([FromQuery] RptSalesReportSearchFilter filter)
        => ExecAsync(async () => CsvFile(await salesRptSvc.ExportCsvAsync(filter), "RptStatistic_HTCStockOut02"));

    [HttpGet("sales-report/export-detail")]
    public Task<IActionResult> ExportDetailSalesReport([FromQuery] RptSalesReportSearchFilter filter)
        => ExecAsync(async () => CsvFile(await salesRptSvc.ExportDetailCsvAsync(filter), "RptStatistic_HTCStockOut02_Detail"));
}
