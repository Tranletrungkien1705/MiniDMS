using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON + CSV API cho 14 Báo cáo Rpt* đầu tiên — MiniDMS Turbo-B Wave 1.
/// Cô lập hoàn toàn trong cụm route /api/v1/reports/* để merge additive sạch vào main.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
[Produces("application/json")]
public class ApiTurboBWave1ReportsController(
    IRptAddressDeliveryActualAndPlanForGPSService gpsSvc,
    IRptBaoCaoMoiService baoCaoMoiSvc,
    IRptBaoCaoXeThieuBBBGService xeThieuBbbgSvc,
    IRptBCSupportDealerSalesService supportDealerSvc,
    IRptBLDenHanThanhToanService blDenHanSvc,
    IRptBusinessPlanSummaryService bplSummarySvc,
    IRptCarAllocationByAreaService carAllocSvc,
    IRptCarColorChangeHistoryService colorHistSvc,
    IRptCarDeliveryOrderExpectService dlvExpectSvc,
    IRptCarDeliveryOutButNotDutyCompleteService dlvOutNotDutySvc,
    IRptCompletedCarMonthlyService completedMonthlySvc,
    IRptDebitReport02NewService debit02Svc,
    IRptDelayguaranteePaymentRealTimeService delayGrtSvc,
    IRptDlrContractService dlrContractSvc) : ControllerBase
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

    // 1. RptAddressDeliveryActualAndPlanForGPS (+ WarningDealRetailForGPS)
    [HttpGet("address-delivery-gps")]
    public Task<IActionResult> SearchAddressDeliveryGps([FromQuery] RptAddressDeliveryActualAndPlanForGPSSearchFilter filter)
        => ExecAsync(async () => Ok(await gpsSvc.SearchAsync(filter)));

    [HttpGet("address-delivery-gps/export")]
    public Task<IActionResult> ExportAddressDeliveryGps([FromQuery] RptAddressDeliveryActualAndPlanForGPSSearchFilter filter)
        => ExecAsync(async () => CsvFile(await gpsSvc.ExportCsvAsync(filter), "Rpt_AddressDeliveryActualAndPlan_ForGPS"));

    [HttpGet("address-delivery-gps/warning-deal-retail")]
    public Task<IActionResult> SearchWarningDealRetail([FromQuery] RptWarningDealRetailForGPSSearchFilter filter)
        => ExecAsync(async () => Ok(await gpsSvc.SearchWarningDealRetailAsync(filter)));

    [HttpGet("address-delivery-gps/warning-deal-retail/export")]
    public Task<IActionResult> ExportWarningDealRetail([FromQuery] RptWarningDealRetailForGPSSearchFilter filter)
        => ExecAsync(async () => CsvFile(await gpsSvc.ExportWarningDealRetailCsvAsync(filter), "Rpt_WarningDealRetail_ForGPS"));

    // 2. RptBaoCaoMoi
    [HttpGet("bao-cao-moi")]
    public Task<IActionResult> SearchBaoCaoMoi([FromQuery] RptBaoCaoMoiSearchFilter filter)
        => ExecAsync(async () => Ok(await baoCaoMoiSvc.SearchAsync(filter)));

    [HttpGet("bao-cao-moi/export")]
    public Task<IActionResult> ExportBaoCaoMoi([FromQuery] RptBaoCaoMoiSearchFilter filter)
        => ExecAsync(async () => CsvFile(await baoCaoMoiSvc.ExportCsvAsync(filter), "Rpt_BaoCaoMoi"));

    // 3. RptBaoCaoXeThieuBBBG
    [HttpGet("xe-thieu-bbbg")]
    public Task<IActionResult> SearchXeThieuBbbg([FromQuery] RptBaoCaoXeThieuBBBGSearchFilter filter)
        => ExecAsync(async () => Ok(await xeThieuBbbgSvc.SearchAsync(filter)));

    [HttpGet("xe-thieu-bbbg/export")]
    public Task<IActionResult> ExportXeThieuBbbg([FromQuery] RptBaoCaoXeThieuBBBGSearchFilter filter)
        => ExecAsync(async () => CsvFile(await xeThieuBbbgSvc.ExportCsvAsync(filter), "Rpt_BaoCaoXeThieuBBBG"));

    [HttpGet("xe-thieu-bbbg/export-detail")]
    public Task<IActionResult> ExportDetailXeThieuBbbg([FromQuery] RptBaoCaoXeThieuBBBGSearchFilter filter)
        => ExecAsync(async () => CsvFile(await xeThieuBbbgSvc.ExportDetailCsvAsync(filter), "Rpt_BaoCaoXeThieuBBBG_Detail"));

    // 4. RptBCSupportDealerSales
    [HttpGet("bc-support-dealer-sales")]
    public Task<IActionResult> SearchSupportDealerSales([FromQuery] RptBCSupportDealerSalesSearchFilter filter)
        => ExecAsync(async () => Ok(await supportDealerSvc.SearchAsync(filter)));

    [HttpGet("bc-support-dealer-sales/export")]
    public Task<IActionResult> ExportSupportDealerSales([FromQuery] RptBCSupportDealerSalesSearchFilter filter)
        => ExecAsync(async () => CsvFile(await supportDealerSvc.ExportCsvAsync(filter), "Rpt_BCSupportDealerSales"));

    // 5. RptBLDenHanThanhToan
    [HttpGet("bl-den-han-thanh-toan")]
    public Task<IActionResult> SearchBlDenHan([FromQuery] RptBLDenHanThanhToanSearchFilter filter)
        => ExecAsync(async () => Ok(await blDenHanSvc.SearchAsync(filter)));

    [HttpGet("bl-den-han-thanh-toan/export")]
    public Task<IActionResult> ExportBlDenHan([FromQuery] RptBLDenHanThanhToanSearchFilter filter)
        => ExecAsync(async () => CsvFile(await blDenHanSvc.ExportCsvAsync(filter), "Rpt_BLDenHanThanhToan"));

    [HttpGet("bl-den-han-thanh-toan/export-detail")]
    public Task<IActionResult> ExportDetailBlDenHan([FromQuery] RptBLDenHanThanhToanSearchFilter filter)
        => ExecAsync(async () => CsvFile(await blDenHanSvc.ExportDetailCsvAsync(filter), "Rpt_BLDenHanThanhToan_ChiTiet"));

    // 6. RptBusinessPlanSummary
    [HttpGet("business-plan-summary")]
    public Task<IActionResult> SearchBusinessPlanSummary([FromQuery] RptBusinessPlanSummarySearchFilter filter)
        => ExecAsync(async () => Ok(await bplSummarySvc.SearchAsync(filter)));

    [HttpGet("business-plan-summary/export")]
    public Task<IActionResult> ExportBusinessPlanSummary([FromQuery] RptBusinessPlanSummarySearchFilter filter)
        => ExecAsync(async () => CsvFile(await bplSummarySvc.ExportCsvAsync(filter), "Rpt_BusinessPlan_Summary"));

    // 7. RptCarAllocationByArea
    [HttpGet("car-allocation-by-area")]
    public Task<IActionResult> SearchCarAllocationByArea([FromQuery] RptCarAllocationByAreaSearchFilter filter)
        => ExecAsync(async () => Ok(await carAllocSvc.SearchAsync(filter)));

    [HttpGet("car-allocation-by-area/export")]
    public Task<IActionResult> ExportCarAllocationByArea([FromQuery] RptCarAllocationByAreaSearchFilter filter)
        => ExecAsync(async () => CsvFile(await carAllocSvc.ExportCsvAsync(filter), "Rpt_CarAllocationByArea"));

    // 8. RptCarColorChangeHistory
    [HttpGet("car-color-change-history")]
    public Task<IActionResult> SearchCarColorChangeHistory([FromQuery] RptCarColorChangeHistorySearchFilter filter)
        => ExecAsync(async () => Ok(await colorHistSvc.SearchAsync(filter)));

    [HttpGet("car-color-change-history/export")]
    public Task<IActionResult> ExportCarColorChangeHistory([FromQuery] RptCarColorChangeHistorySearchFilter filter)
        => ExecAsync(async () => CsvFile(await colorHistSvc.ExportCsvAsync(filter), "Rpt_CarColorChangeHistory"));

    // 9. RptCarDeliveryOrderExpect
    [HttpGet("car-delivery-order-expect")]
    public Task<IActionResult> SearchCarDeliveryOrderExpect([FromQuery] RptCarDeliveryOrderExpectSearchFilter filter)
        => ExecAsync(async () => Ok(await dlvExpectSvc.SearchAsync(filter)));

    [HttpGet("car-delivery-order-expect/export")]
    public Task<IActionResult> ExportCarDeliveryOrderExpect([FromQuery] RptCarDeliveryOrderExpectSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlvExpectSvc.ExportCsvAsync(filter), "Rpt_CarDeliveryOrderExpect"));

    // 10. RptCarDeliveryOutButNotDutyComplete
    [HttpGet("car-delivery-out-not-duty")]
    public Task<IActionResult> SearchCarDeliveryOutNotDuty([FromQuery] RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
        => ExecAsync(async () => Ok(await dlvOutNotDutySvc.SearchAsync(filter)));

    [HttpGet("car-delivery-out-not-duty/export")]
    public Task<IActionResult> ExportCarDeliveryOutNotDuty([FromQuery] RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlvOutNotDutySvc.ExportCsvAsync(filter), "Rpt_CarDeliveryOut_ButNotDutyComplete"));

    [HttpGet("car-delivery-out-not-duty/export-detail")]
    public Task<IActionResult> ExportDetailCarDeliveryOutNotDuty([FromQuery] RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlvOutNotDutySvc.ExportDetailCsvAsync(filter), "Rpt_CarDeliveryOut_ButNotDutyComplete_Detail"));

    // 11. RptCompletedCarMonthly
    [HttpGet("completed-car-monthly")]
    public Task<IActionResult> SearchCompletedCarMonthly([FromQuery] RptCompletedCarMonthlySearchFilter filter)
        => ExecAsync(async () => Ok(await completedMonthlySvc.SearchAsync(filter, requireAtLeastOneFilter: true)));

    [HttpGet("completed-car-monthly/export")]
    public Task<IActionResult> ExportCompletedCarMonthly([FromQuery] RptCompletedCarMonthlySearchFilter filter)
        => ExecAsync(async () => CsvFile(await completedMonthlySvc.ExportCsvAsync(filter, requireAtLeastOneFilter: true), "Rpt_CompletedCarMonthly"));

    [HttpPost("completed-car-monthly/perform")]
    public Task<IActionResult> PerformCompletedCarMonthly([FromQuery] string periodMonth)
        => ExecAsync(async () => Ok(new { periodMonth, count = await completedMonthlySvc.PerformMonthlySnapshotAsync(periodMonth) }));

    // 12. RptDebitReport02New
    [HttpGet("debit-report-02-new")]
    public Task<IActionResult> SearchDebitReport02New([FromQuery] RptDebitReport02NewSearchFilter filter)
        => ExecAsync(async () => Ok(await debit02Svc.SearchAsync(filter)));

    [HttpGet("debit-report-02-new/full")]
    public Task<IActionResult> FullDebitReport02New([FromQuery] RptDebitReport02NewSearchFilter filter)
        => ExecAsync(async () => Ok(await debit02Svc.GetFullExportDataAsync(filter)));

    [HttpGet("debit-report-02-new/export")]
    public Task<IActionResult> ExportDebitReport02New([FromQuery] RptDebitReport02NewSearchFilter filter)
        => ExecAsync(async () => CsvFile(await debit02Svc.ExportCsvAsync(filter), "Rpt_DebitReport02New"));

    // 13. RptDelayguaranteePaymentRealTime
    [HttpGet("delay-guarantee-payment")]
    public Task<IActionResult> SearchDelayGuaranteePayment([FromQuery] RptDelayguaranteePaymentRealTimeSearchFilter filter)
        => ExecAsync(async () => Ok(await delayGrtSvc.SearchAsync(filter)));

    [HttpGet("delay-guarantee-payment/check-delay")]
    public Task<IActionResult> CheckDelayGuaranteePayment([FromQuery] string? dealerCodeInput)
        => ExecAsync(async () => Ok(await delayGrtSvc.CheckDelayAsync(dealerCodeInput)));

    [HttpGet("delay-guarantee-payment/export")]
    public Task<IActionResult> ExportDelayGuaranteePayment([FromQuery] RptDelayguaranteePaymentRealTimeSearchFilter filter)
        => ExecAsync(async () => CsvFile(await delayGrtSvc.ExportCsvAsync(filter), "Rpt_DelayguaranteePayment_RealTime"));

    // 14. RptDlrContract
    [HttpGet("dlr-contract")]
    public Task<IActionResult> SearchDlrContract([FromQuery] RptDlrContractSearchFilter filter)
        => ExecAsync(async () => Ok(await dlrContractSvc.SearchAsync(filter)));

    [HttpGet("dlr-contract/export")]
    public Task<IActionResult> ExportDlrContract([FromQuery] RptDlrContractSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlrContractSvc.ExportCsvAsync(filter), "Rpt_DlrContract"));

    [HttpGet("dlr-contract/export-detail")]
    public Task<IActionResult> ExportDetailDlrContract([FromQuery] RptDlrContractSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlrContractSvc.ExportDetailCsvAsync(filter), "Rpt_DlrContractDtl"));
}
