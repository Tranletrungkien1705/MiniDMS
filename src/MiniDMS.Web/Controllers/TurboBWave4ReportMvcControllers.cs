using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
// MVC Controllers cho 15 Báo cáo Rpt* tiếp theo (#45..#59) — MiniDMS Turbo-B Wave 4
// Port 1:1 từ 2023.3.DMS.Sales (Views/Rpt*/Index.cshtml + ExportCsv)
// ═══════════════════════════════════════════════════════════════════════════

public abstract class TurboBWave4ReportControllerBase : Controller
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

/// <summary>45. BC tổng hợp thị phần bảo lãnh NH — port 1:1 RptPmtGuaranteeBankMarketSum01Controller.cs — Rpt_PmtGuaranteeBankMarketSum_01.</summary>
[Authorize]
public class RptPmtGuaranteeBankMarketSum01Controller(IRptPmtGuaranteeBankMarketSum01Service service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPmtGuaranteeBankMarketSum01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PmtGuaranteeBankMarketSum_01");
}

/// <summary>46. Báo cáo công nợ chi tiết đại lý — port 1:1 RptPmtPaymentDtlByDealerController.cs — Rpt_PmtPaymentDtl_ByDealer.</summary>
[Authorize]
public class RptPmtPaymentDtlByDealerController(IRptPmtPaymentDtlByDealerService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPmtPaymentDtlByDealerSearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.RptYear))
            filter.RptYear = DateTime.Today.Year.ToString();
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPmtPaymentDtlByDealerSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PmtPaymentDtl_ByDealer");
}

/// <summary>47. BC tổng hợp thị phần thanh toán vay NH — port 1:1 RptPmtPaymentLoanBankMarketSum01Controller.cs — Rpt_PmtPaymentLoanBankMarketSum_01.</summary>
[Authorize]
public class RptPmtPaymentLoanBankMarketSum01Controller(IRptPmtPaymentLoanBankMarketSum01Service service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPmtPaymentLoanBankMarketSum01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PmtPaymentLoanBankMarketSum_01");
}

/// <summary>48. HTV Quản lý thông tin HĐNT — port 1:1 RptPrincipleContractController.cs — Rpt_PrincipleContract.</summary>
[Authorize]
public class RptPrincipleContractController(IRptPrincipleContractService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPrincipleContractSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPrincipleContractSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PrincipleContract");
}

/// <summary>49. Báo cáo tình trạng hồ sơ hiệu lực bảo lãnh — port 1:1 RptProfileGuaranteeEffectController.cs — Rpt_ProfileGuaranteeEffect.</summary>
[Authorize]
public class RptProfileGuaranteeEffectController(IRptProfileGuaranteeEffectService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptProfileGuaranteeEffectSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptProfileGuaranteeEffectSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_ProfileGuaranteeEffect");
}

/// <summary>50. Báo cáo theo dõi quota của từng ĐL — port 1:1 RptQuotaForDealerController.cs — Mng_Quota.</summary>
[Authorize]
public class RptQuotaForDealerController(IRptQuotaForDealerService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptQuotaForDealerSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptQuotaForDealerSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Mng_Quota");
}

/// <summary>51. Báo cáo Đề nghị giấy tờ — port 1:1 RptReportCarDocReqController.cs — Rpt_ReportCarDocReq.</summary>
[Authorize]
public class RptReportCarDocReqController(IRptReportCarDocReqService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptReportCarDocReqSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptReportCarDocReqSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_ReportCarDocReq");
}

/// <summary>52. Báo cáo Doanh thu HTC Invoice — port 1:1 RptRevenueHTCInvoiceController.cs — Rpt_Revenue_HTCInvoice.</summary>
[Authorize]
public class RptRevenueHTCInvoiceController(IRptRevenueHTCInvoiceService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptRevenueHTCInvoiceSearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.strnrptYear))
            filter.strnrptYear = DateTime.Today.Year.ToString();
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptRevenueHTCInvoiceSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_Revenue_HTCInvoice");
}

/// <summary>53. Báo cáo tổng hợp theo đại lý — port 1:1 RptSaleBaoCaoTongHopGetController.cs — Rpt_Sale_BaoCaoTongHopGet.</summary>
[Authorize]
public class RptSaleBaoCaoTongHopGetController(IRptSaleBaoCaoTongHopGetService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSaleBaoCaoTongHopGetSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSaleBaoCaoTongHopGetSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_Sale_BaoCaoTongHopGet");
}

/// <summary>54. Báo cáo cân đối BH - ĐH - SX - TK — port 1:1 RptSalesBalanceOrderController.cs — Rpt_SalesBalanceOrder.</summary>
[Authorize]
public class RptSalesBalanceOrderController(IRptSalesBalanceOrderService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSalesBalanceOrderSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSalesBalanceOrderSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_SalesBalanceOrder");
}

/// <summary>55. Báo cáo thống kê xe được kiểm chứng — port 1:1 RptSalesCtmCare01Controller.cs — RptSales_CtmCare_01.</summary>
[Authorize]
public class RptSalesCtmCare01Controller(IRptSalesCtmCare01Service service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSalesCtmCare01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSalesCtmCare01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptSales_CtmCare_01");
}

/// <summary>56. Báo cáo bán hàng - giao xe — port 1:1 RptSalesDelivery01Controller.cs — RptSales_Delivery_01.</summary>
[Authorize]
public class RptSalesDelivery01Controller(IRptSalesDelivery01Service service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSalesDelivery01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSalesDelivery01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptSales_Delivery_01");
}

/// <summary>57. Báo cáo chỉ tiêu kinh doanh kỳ vọng — port 1:1 RptSalesExpectedTargetController.cs — Rpt_SalesExpectedTarget.</summary>
[Authorize]
public class RptSalesExpectedTargetController(IRptSalesExpectedTargetService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSalesExpectedTargetSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSalesExpectedTargetSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_SalesExpectedTarget");
}

/// <summary>58. Báo cáo tình hình kinh doanh theo ĐL và model — port 1:1 RptSalesPeriod01Controller.cs — RptSales_Period_01.</summary>
[Authorize]
public class RptSalesPeriod01Controller(IRptSalesPeriod01Service service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSalesPeriod01SearchFilter filter)
    {
        if (!filter.Year.HasValue) filter.Year = DateTime.Today.Year;
        if (!filter.Month.HasValue && string.Equals(filter.Type, "Month", StringComparison.OrdinalIgnoreCase))
            filter.Month = DateTime.Today.Month;
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSalesPeriod01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptSales_Period_01");
}

/// <summary>59. Báo cáo Sales Report (Xuất kho HTC theo ngày 1..31) — port 1:1 RptSalesReportController.cs — RptStatistic_HTCStockOut02.</summary>
[Authorize]
public class RptSalesReportController(IRptSalesReportService service) : TurboBWave4ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSalesReportSearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.MonthReport))
            filter.MonthReport = DateTime.Today.ToString("yyyy-MM");
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSalesReportSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_HTCStockOut02");
}
