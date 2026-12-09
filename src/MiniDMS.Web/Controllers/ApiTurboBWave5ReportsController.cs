using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON + CSV API cho 15 Báo cáo Rpt* (#60..#74) — MiniDMS Turbo-B Wave 5.
/// Cô lập hoàn toàn trong cụm route /api/v1/reports/* để merge additive sạch vào main.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
[Produces("application/json")]
public class ApiTurboBWave5ReportsController(
    IRptSellCustomerDealerForSaleMstService sellCustomerSvc,
    IRptShareHTCStock03Service shareStock03Svc,
    IRptSMCertificateService smCertSvc,
    IRptSPLSPSupportRetailService spSupportSvc,
    IRptStatisticDealerStock21Service dlrStock21Svc,
    IRptStatisticDealerStockForSaleMstService dlrStockForSaleSvc,
    IRptStatisticDMS40CarDeliveryOrderService dms40CdoSvc,
    IRptStatisticGrpDealer01Service grpDlr01Svc,
    IRptStatisticGrpDealer02Service grpDlr02Svc,
    IRptStatisticGrpDealer03Service grpDlr03Svc,
    IRptStatisticGrpDealerInStock02Service grpDlrStock02Svc,
    IRptStatisticHTCBackOrderDealer01Service backOrdDealerSvc,
    IRptStatisticHTCBackOrderSpecCode01Service backOrdSpecSvc,
    IRptStatisticHTCCarDocReqService carDocReqSvc,
    IRptStatisticHTCStock01Service htcStock01Svc) : ControllerBase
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

    // 60. RptSellCustomerDealerForSaleMst
    [HttpGet("sell-customer-dealer-for-sale-mst")]
    public Task<IActionResult> SearchSellCustomerDealer([FromQuery] RptSellCustomerDealerForSaleMstSearchFilter filter)
        => ExecAsync(async () => Ok(await sellCustomerSvc.SearchAsync(filter)));

    [HttpGet("sell-customer-dealer-for-sale-mst/export")]
    public Task<IActionResult> ExportSellCustomerDealer([FromQuery] RptSellCustomerDealerForSaleMstSearchFilter filter)
        => ExecAsync(async () => CsvFile(await sellCustomerSvc.ExportCsvAsync(filter), "RptSellCustomerDealer_ForSale_Mst"));

    // 61. RptShareHTCStock03
    [HttpGet("share-htc-stock-03")]
    public Task<IActionResult> SearchShareHTCStock03([FromQuery] RptShareHTCStock03SearchFilter filter)
        => ExecAsync(async () => Ok(await shareStock03Svc.SearchAsync(filter)));

    [HttpGet("share-htc-stock-03/export")]
    public Task<IActionResult> ExportShareHTCStock03([FromQuery] RptShareHTCStock03SearchFilter filter)
        => ExecAsync(async () => CsvFile(await shareStock03Svc.ExportCsvAsync(filter), "RptShare_HTCStock03"));

    // 62. RptSMCertificate
    [HttpGet("sm-certificate")]
    public Task<IActionResult> SearchSMCertificate([FromQuery] RptSMCertificateSearchFilter filter)
        => ExecAsync(async () => Ok(await smCertSvc.SearchAsync(filter)));

    [HttpGet("sm-certificate/export")]
    public Task<IActionResult> ExportSMCertificate([FromQuery] RptSMCertificateSearchFilter filter)
        => ExecAsync(async () => CsvFile(await smCertSvc.ExportCsvAsync(filter), "Rpt_SMCertificate"));

    // 63. RptSPLSPSupportRetail
    [HttpGet("spl-sp-support-retail")]
    public Task<IActionResult> SearchSPLSPSupportRetail([FromQuery] RptSPLSPSupportRetailSearchFilter filter)
        => ExecAsync(async () => Ok(await spSupportSvc.SearchAsync(filter)));

    [HttpGet("spl-sp-support-retail/export")]
    public Task<IActionResult> ExportSPLSPSupportRetail([FromQuery] RptSPLSPSupportRetailSearchFilter filter)
        => ExecAsync(async () => CsvFile(await spSupportSvc.ExportCsvAsync(filter), "Rpt_SPL_SPSupportRetail"));

    // 64. RptStatisticDealerStock21
    [HttpGet("statistic-dealer-stock-21")]
    public Task<IActionResult> SearchStatisticDealerStock21([FromQuery] RptStatisticDealerStock21SearchFilter filter)
        => ExecAsync(async () => Ok(await dlrStock21Svc.SearchAsync(filter)));

    [HttpGet("statistic-dealer-stock-21/detail")]
    public Task<IActionResult> SearchDetailStatisticDealerStock21([FromQuery] RptStatisticDealerStock21SearchFilter filter)
        => ExecAsync(async () => Ok(await dlrStock21Svc.SearchDetailAsync(filter)));

    [HttpGet("statistic-dealer-stock-21/export")]
    public Task<IActionResult> ExportStatisticDealerStock21([FromQuery] RptStatisticDealerStock21SearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlrStock21Svc.ExportCsvAsync(filter), "RptStatistic_DealerStock_21"));

    [HttpGet("statistic-dealer-stock-21/export-detail")]
    public Task<IActionResult> ExportDetailStatisticDealerStock21([FromQuery] RptStatisticDealerStock21SearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlrStock21Svc.ExportDetailCsvAsync(filter), "RptStatistic_DealerStock_21_Detail"));

    // 65. RptStatisticDealerStockForSaleMst
    [HttpGet("statistic-dealer-stock-for-sale-mst")]
    public Task<IActionResult> SearchStatisticDealerStockForSale([FromQuery] RptStatisticDealerStockForSaleMstSearchFilter filter)
        => ExecAsync(async () => Ok(await dlrStockForSaleSvc.SearchAsync(filter)));

    [HttpGet("statistic-dealer-stock-for-sale-mst/export")]
    public Task<IActionResult> ExportStatisticDealerStockForSale([FromQuery] RptStatisticDealerStockForSaleMstSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlrStockForSaleSvc.ExportCsvAsync(filter), "RptStatistic_DealerStock_ForSale_Mst"));

    // 66. RptStatisticDMS40CarDeliveryOrder
    [HttpGet("statistic-dms40-car-delivery-order")]
    public Task<IActionResult> SearchStatisticDMS40Cdo([FromQuery] RptStatisticDMS40CarDeliveryOrderSearchFilter filter)
        => ExecAsync(async () => Ok(await dms40CdoSvc.SearchAsync(filter)));

    [HttpGet("statistic-dms40-car-delivery-order/export")]
    public Task<IActionResult> ExportStatisticDMS40Cdo([FromQuery] RptStatisticDMS40CarDeliveryOrderSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dms40CdoSvc.ExportCsvAsync(filter), "Rpt_Statistic_DMS40CarDeliveryOrder"));

    // 67. RptStatisticGrpDealer01
    [HttpGet("statistic-grp-dealer-01")]
    public Task<IActionResult> SearchStatisticGrpDealer01([FromQuery] RptStatisticGrpDealer01SearchFilter filter)
        => ExecAsync(async () => Ok(await grpDlr01Svc.SearchAsync(filter)));

    [HttpGet("statistic-grp-dealer-01/export")]
    public Task<IActionResult> ExportStatisticGrpDealer01([FromQuery] RptStatisticGrpDealer01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await grpDlr01Svc.ExportCsvAsync(filter), "RptStatistic_GrpDealer01"));

    // 68. RptStatisticGrpDealer02
    [HttpGet("statistic-grp-dealer-02")]
    public Task<IActionResult> SearchStatisticGrpDealer02([FromQuery] RptStatisticGrpDealer02SearchFilter filter)
        => ExecAsync(async () => Ok(await grpDlr02Svc.SearchAsync(filter)));

    [HttpGet("statistic-grp-dealer-02/export")]
    public Task<IActionResult> ExportStatisticGrpDealer02([FromQuery] RptStatisticGrpDealer02SearchFilter filter)
        => ExecAsync(async () => CsvFile(await grpDlr02Svc.ExportCsvAsync(filter), "RptStatistic_GrpDealer02"));

    // 69. RptStatisticGrpDealer03
    [HttpGet("statistic-grp-dealer-03")]
    public Task<IActionResult> SearchStatisticGrpDealer03([FromQuery] RptStatisticGrpDealer03SearchFilter filter)
        => ExecAsync(async () => Ok(await grpDlr03Svc.SearchAsync(filter)));

    [HttpGet("statistic-grp-dealer-03/export")]
    public Task<IActionResult> ExportStatisticGrpDealer03([FromQuery] RptStatisticGrpDealer03SearchFilter filter)
        => ExecAsync(async () => CsvFile(await grpDlr03Svc.ExportCsvAsync(filter), "RptStatistic_GrpDealer03"));

    // 70. RptStatisticGrpDealerInStock02
    [HttpGet("statistic-grp-dealer-instock-02")]
    public Task<IActionResult> SearchStatisticGrpDealerInStock02([FromQuery] RptStatisticGrpDealerInStock02SearchFilter filter)
        => ExecAsync(async () => Ok(await grpDlrStock02Svc.SearchAsync(filter)));

    [HttpGet("statistic-grp-dealer-instock-02/export")]
    public Task<IActionResult> ExportStatisticGrpDealerInStock02([FromQuery] RptStatisticGrpDealerInStock02SearchFilter filter)
        => ExecAsync(async () => CsvFile(await grpDlrStock02Svc.ExportCsvAsync(filter), "RptStatistic_GrpDealerInStock02"));

    // 71. RptStatisticHTCBackOrderDealer01
    [HttpGet("statistic-htc-backorder-dealer-01")]
    public Task<IActionResult> SearchStatisticHTCBackOrderDealer01([FromQuery] RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => ExecAsync(async () => Ok(await backOrdDealerSvc.SearchAsync(filter)));

    [HttpGet("statistic-htc-backorder-dealer-01/detail")]
    public Task<IActionResult> SearchDetailStatisticHTCBackOrderDealer01([FromQuery] RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => ExecAsync(async () => Ok(await backOrdDealerSvc.SearchDetailAsync(filter)));

    [HttpGet("statistic-htc-backorder-dealer-01/export")]
    public Task<IActionResult> ExportStatisticHTCBackOrderDealer01([FromQuery] RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await backOrdDealerSvc.ExportCsvAsync(filter), "RptStatistic_HTCBackOrder_Dealer_01"));

    [HttpGet("statistic-htc-backorder-dealer-01/export-detail")]
    public Task<IActionResult> ExportDetailStatisticHTCBackOrderDealer01([FromQuery] RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await backOrdDealerSvc.ExportDetailCsvAsync(filter), "RptStatistic_HTCBackOrder_Dealer_01_Detail"));

    // 72. RptStatisticHTCBackOrderSpecCode01
    [HttpGet("statistic-htc-backorder-speccode-01")]
    public Task<IActionResult> SearchStatisticHTCBackOrderSpecCode01([FromQuery] RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => ExecAsync(async () => Ok(await backOrdSpecSvc.SearchAsync(filter)));

    [HttpGet("statistic-htc-backorder-speccode-01/detail")]
    public Task<IActionResult> SearchDetailStatisticHTCBackOrderSpecCode01([FromQuery] RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => ExecAsync(async () => Ok(await backOrdSpecSvc.SearchDetailAsync(filter)));

    [HttpGet("statistic-htc-backorder-speccode-01/export")]
    public Task<IActionResult> ExportStatisticHTCBackOrderSpecCode01([FromQuery] RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await backOrdSpecSvc.ExportCsvAsync(filter), "RptStatistic_HTCBackOrder_SpecCode_01"));

    [HttpGet("statistic-htc-backorder-speccode-01/export-detail")]
    public Task<IActionResult> ExportDetailStatisticHTCBackOrderSpecCode01([FromQuery] RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await backOrdSpecSvc.ExportDetailCsvAsync(filter), "RptStatistic_HTCBackOrder_SpecCode_01_Detail"));

    // 73. RptStatisticHTCCarDocReq
    [HttpGet("statistic-htc-car-doc-req")]
    public Task<IActionResult> SearchStatisticHTCCarDocReq([FromQuery] RptStatisticHTCCarDocReqSearchFilter filter)
        => ExecAsync(async () => Ok(await carDocReqSvc.SearchAsync(filter)));

    [HttpGet("statistic-htc-car-doc-req/export")]
    public Task<IActionResult> ExportStatisticHTCCarDocReq([FromQuery] RptStatisticHTCCarDocReqSearchFilter filter)
        => ExecAsync(async () => CsvFile(await carDocReqSvc.ExportCsvAsync(filter), "RptStatistic_HTC_CarDocReq"));

    // 74. RptStatisticHTCStock01
    [HttpGet("statistic-htc-stock-01")]
    public Task<IActionResult> SearchStatisticHTCStock01([FromQuery] RptStatisticHTCStock01SearchFilter filter)
        => ExecAsync(async () => Ok(await htcStock01Svc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-01/detail")]
    public Task<IActionResult> SearchDetailStatisticHTCStock01([FromQuery] RptStatisticHTCStock01SearchFilter filter)
        => ExecAsync(async () => Ok(await htcStock01Svc.SearchDetailAsync(filter)));

    [HttpGet("statistic-htc-stock-01/export")]
    public Task<IActionResult> ExportStatisticHTCStock01([FromQuery] RptStatisticHTCStock01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await htcStock01Svc.ExportCsvAsync(filter), "RptStatistic_HTCStock01"));

    [HttpGet("statistic-htc-stock-01/export-detail")]
    public Task<IActionResult> ExportDetailStatisticHTCStock01([FromQuery] RptStatisticHTCStock01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await htcStock01Svc.ExportDetailCsvAsync(filter), "RptStatistic_HTCStock01_Detail"));
}
