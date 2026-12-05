using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
// MVC Controllers cho 14 Báo cáo Rpt* đầu tiên — MiniDMS Turbo-B Wave 1
// Port 1:1 từ 2023.3.DMS.Sales (Views/Rpt*/Index.cshtml + ExportCsv)
// ═══════════════════════════════════════════════════════════════════════════

public abstract class TurboBWave1ReportControllerBase : Controller
{
    protected async Task<IActionResult> RunViewAsync<T>(Func<Task<PagedResult<T>>> fn, object filter, int pageSize = 50)
    {
        ViewBag.Filter = filter;
        try
        {
            return View(await fn());
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            return View(new PagedResult<T>([], 0, 0, pageSize));
        }
    }

    protected async Task<IActionResult> RunCsvAsync(Func<Task<byte[]>> fn, string filePrefix)
    {
        try
        {
            var bytes = await fn();
            return File(bytes, "text/csv; charset=utf-8", $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

/// <summary>1. Báo cáo KH-TT địa điểm ĐL nhận xe — port 1:1 RptAddressDeliveryActualAndPlanForGPSController.cs — Rpt_AddressDeliveryActualAndPlan.</summary>
[Authorize]
public class RptAddressDeliveryActualAndPlanForGPSController(IRptAddressDeliveryActualAndPlanForGPSService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptAddressDeliveryActualAndPlanForGPSSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptAddressDeliveryActualAndPlanForGPSSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_AddressDeliveryActualAndPlan_ForGPS");
}

/// <summary>2. Báo cáo tổng hợp tình trạng xe chưa bán của Đại lý — port 1:1 RptBaoCaoMoiController.cs — Rpt_BaoCaoMoi.</summary>
[Authorize]
public class RptBaoCaoMoiController(IRptBaoCaoMoiService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptBaoCaoMoiSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptBaoCaoMoiSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_BaoCaoMoi");
}

/// <summary>3. Báo cáo xe thiếu Biên bản bàn giao — port 1:1 RptBaoCaoXeThieuBBBGController.cs — Rpt_BaoCaoXeThieuBBBG.</summary>
[Authorize]
public class RptBaoCaoXeThieuBBBGController(IRptBaoCaoXeThieuBBBGService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptBaoCaoXeThieuBBBGSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptBaoCaoXeThieuBBBGSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_BaoCaoXeThieuBBBG");
}

/// <summary>4. Báo cáo hỗ trợ bán hàng/deal đại lý — port 1:1 RptBCSupportDealerSalesController.cs — DLS_Upd / DLS_DealerCustomer_Upd.</summary>
[Authorize]
public class RptBCSupportDealerSalesController(IRptBCSupportDealerSalesService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RptBCSupportDealerSalesSearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            return View(await service.SearchAsync(filter));
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            return View(new RptBCSupportDealerSalesResult { SupportType = filter.indexCmbSupportType });
        }
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptBCSupportDealerSalesSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_BCSupportDealerSales");
}

/// <summary>5. Báo cáo bảo lãnh đến hạn / quá hạn thanh toán — port 1:1 RptBLDenHanThanhToanController.cs — Rpt_BLDenHanThanhToan.</summary>
[Authorize]
public class RptBLDenHanThanhToanController(IRptBLDenHanThanhToanService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptBLDenHanThanhToanSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptBLDenHanThanhToanSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_BLDenHanThanhToan");
}

/// <summary>6. Báo cáo tổng hợp kế hoạch kinh doanh — port 1:1 RptBusinessPlanSummaryController.cs — Rpt_BusinessPlan_Summary.</summary>
[Authorize]
public class RptBusinessPlanSummaryController(IRptBusinessPlanSummaryService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptBusinessPlanSummarySearchFilter filter)
    {
        filter.YearPlan ??= DateTime.Today.Year.ToString();
        filter.BusinessPlanStatus ??= "A";
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptBusinessPlanSummarySearchFilter filter)
    {
        filter.YearPlan ??= DateTime.Today.Year.ToString();
        filter.BusinessPlanStatus ??= "A";
        return RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_BusinessPlan_Summary");
    }
}

/// <summary>7. Báo cáo phân bổ xe theo khu vực — port 1:1 RptCarAllocationByAreaController.cs — Rpt_CarAllocationByArea.</summary>
[Authorize]
public class RptCarAllocationByAreaController(IRptCarAllocationByAreaService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptCarAllocationByAreaSearchFilter filter)
    {
        filter.ReportMonth ??= DateTime.Today.ToString("yyyy-MM");
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptCarAllocationByAreaSearchFilter filter)
    {
        filter.ReportMonth ??= DateTime.Today.ToString("yyyy-MM");
        return RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_CarAllocationByArea");
    }
}

/// <summary>8. Báo cáo lịch sử đổi màu xe — port 1:1 RptCarColorChangeHistoryController.cs — Rpt_CarColorChangeHistory.</summary>
[Authorize]
public class RptCarColorChangeHistoryController(IRptCarColorChangeHistoryService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptCarColorChangeHistorySearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptCarColorChangeHistorySearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_CarColorChangeHistory");
}

/// <summary>9. Báo cáo xe dự kiến có Lệnh xuất xe — port 1:1 RptCarDeliveryOrderExpectController.cs — Rpt_CarDeliveryOrderExpect.</summary>
[Authorize]
public class RptCarDeliveryOrderExpectController(IRptCarDeliveryOrderExpectService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptCarDeliveryOrderExpectSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptCarDeliveryOrderExpectSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_CarDeliveryOrderExpect");
}

/// <summary>10. Báo cáo xe đã xuất kho chưa hoàn thành nghĩa vụ TT — port 1:1 RptCarDeliveryOutButNotDutyCompleteController.cs — RptCarDeliveryOut_ButNotDutyComplete.</summary>
[Authorize]
public class RptCarDeliveryOutButNotDutyCompleteController(IRptCarDeliveryOutButNotDutyCompleteService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptCarDeliveryOutButNotDutyCompleteSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_CarDeliveryOut_ButNotDutyComplete");
}

/// <summary>11. Báo cáo tổng hợp xe hoàn thành nghĩa vụ theo tháng — port 1:1 RptCompletedCarMonthlyController.cs — Rpt_CompletedCarMonthly.</summary>
[Authorize]
public class RptCompletedCarMonthlyController(IRptCompletedCarMonthlyService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptCompletedCarMonthlySearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.PeriodMonth) && string.IsNullOrWhiteSpace(filter.DealerCode))
            filter.PeriodMonth = DateTime.Today.ToString("yyyy-MM");
        return RunViewAsync(() => service.SearchAsync(filter, requireAtLeastOneFilter: false), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptCompletedCarMonthlySearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter, requireAtLeastOneFilter: true), "Rpt_CompletedCarMonthly");
}

/// <summary>12. Báo cáo công nợ đại lý 02 — port 1:1 RptDebitReport02NewController.cs — RptDebitReport.</summary>
[Authorize]
public class RptDebitReport02NewController(IRptDebitReport02NewService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDebitReport02NewSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDebitReport02NewSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DebitReport02New");
}

/// <summary>13. Báo cáo xe chậm thanh toán cọc/bảo lãnh — port 1:1 RptDelayguaranteePaymentRealTimeController.cs — RptDelayguaranteePayment_RealTime.</summary>
[Authorize]
public class RptDelayguaranteePaymentRealTimeController(IRptDelayguaranteePaymentRealTimeService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDelayguaranteePaymentRealTimeSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDelayguaranteePaymentRealTimeSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DelayguaranteePayment_RealTime");
}

/// <summary>14. Báo cáo thống kê hợp đồng bán lẻ — port 1:1 RptDlrContractController.cs — Rpt_DlrContract.</summary>
[Authorize]
public class RptDlrContractController(IRptDlrContractService service) : TurboBWave1ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDlrContractSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDlrContractSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DlrContract");
}
