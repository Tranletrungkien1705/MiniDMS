using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
// MVC Controllers cho 15 Báo cáo Rpt* (#60..#74) — MiniDMS Turbo-B Wave 5
// Port 1:1 từ 2023.3.DMS.Sales (Views/Rpt*/Index.cshtml + ExportCsv)
// ═══════════════════════════════════════════════════════════════════════════

public abstract class TurboBWave5ReportControllerBase : Controller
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

/// <summary>60. Báo cáo bán lẻ ĐL — port 1:1 RptSellCustomerDealerForSaleMstController.cs — RptSellCustomerDealer_ForSale_Mst.</summary>
[Authorize]
public class RptSellCustomerDealerForSaleMstController(IRptSellCustomerDealerForSaleMstService service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSellCustomerDealerForSaleMstSearchFilter filter)
    {
        filter.DateFrom ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.DateTo ??= DateTime.Today;
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSellCustomerDealerForSaleMstSearchFilter filter)
    {
        filter.DateFrom ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.DateTo ??= DateTime.Today;
        return RunCsvAsync(() => service.ExportCsvAsync(filter), "RptSellCustomerDealer_ForSale_Mst");
    }
}

/// <summary>61. Thông tin kế hoạch giao xe — port 1:1 RptShareHTCStock03Controller.cs — RptShare_HTCStock03.</summary>
[Authorize]
public class RptShareHTCStock03Controller(IRptShareHTCStock03Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptShareHTCStock03SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptShareHTCStock03SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptShare_HTCStock03");
}

/// <summary>62. Báo cáo chứng chỉ TVBH — port 1:1 RptSMCertificateController.cs — Rpt_SMCertificate.</summary>
[Authorize]
public class RptSMCertificateController(IRptSMCertificateService service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSMCertificateSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSMCertificateSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_SMCertificate");
}

/// <summary>63. Báo cáo CS hỗ trợ bán lẻ — port 1:1 RptSPLSPSupportRetailController.cs — Rpt_SPL_SPSupportRetail.</summary>
[Authorize]
public class RptSPLSPSupportRetailController(IRptSPLSPSupportRetailService service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptSPLSPSupportRetailSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptSPLSPSupportRetailSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_SPL_SPSupportRetail");
}

/// <summary>64. Tổng hợp trạng thái xe tại ĐL — port 1:1 RptStatisticDealerStock21Controller.cs — RptStatistic_DealerStock_21.</summary>
[Authorize]
public class RptStatisticDealerStock21Controller(IRptStatisticDealerStock21Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticDealerStock21SearchFilter filter)
    {
        filter.Date_From ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.Date_To ??= DateTime.Today;
        return RunViewAsync(() => service.SearchDetailAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticDealerStock21SearchFilter filter)
    {
        filter.Date_From ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.Date_To ??= DateTime.Today;
        return RunCsvAsync(() => service.ExportDetailCsvAsync(filter), "RptStatistic_DealerStock_21");
    }
}

/// <summary>65. Phân tích bán hàng & tồn kho ĐL — port 1:1 RptStatisticDealerStockForSaleMstController.cs — RptStatistic_DealerStock_ForSale_Mst.</summary>
[Authorize]
public class RptStatisticDealerStockForSaleMstController(IRptStatisticDealerStockForSaleMstService service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticDealerStockForSaleMstSearchFilter filter)
    {
        filter.DateFrom ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.DateTo ??= DateTime.Today;
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticDealerStockForSaleMstSearchFilter filter)
    {
        filter.DateFrom ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        filter.DateTo ??= DateTime.Today;
        return RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_DealerStock_ForSale_Mst");
    }
}

/// <summary>66. Xe đủ ĐK tạo LXX đang ĐC nội bộ — port 1:1 RptStatisticDMS40CarDeliveryOrderController.cs — Rpt_Statistic_DMS40CarDeliveryOrder.</summary>
[Authorize]
public class RptStatisticDMS40CarDeliveryOrderController(IRptStatisticDMS40CarDeliveryOrderService service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticDMS40CarDeliveryOrderSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticDMS40CarDeliveryOrderSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_Statistic_DMS40CarDeliveryOrder");
}

/// <summary>67. Bán hàng & tồn kho ĐL nội bộ — port 1:1 RptStatisticGrpDealer01Controller.cs — RptStatistic_GrpDealer01.</summary>
[Authorize]
public class RptStatisticGrpDealer01Controller(IRptStatisticGrpDealer01Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticGrpDealer01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticGrpDealer01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_GrpDealer01");
}

/// <summary>68. Thống kê nhóm ĐL - Doanh số — port 1:1 RptStatisticGrpDealer02Controller.cs — RptStatistic_GrpDealer02.</summary>
[Authorize]
public class RptStatisticGrpDealer02Controller(IRptStatisticGrpDealer02Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticGrpDealer02SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticGrpDealer02SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_GrpDealer02");
}

/// <summary>69. Tồn kho chi tiết ĐL nội bộ — port 1:1 RptStatisticGrpDealer03Controller.cs — RptStatistic_GrpDealer03.</summary>
[Authorize]
public class RptStatisticGrpDealer03Controller(IRptStatisticGrpDealer03Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticGrpDealer03SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticGrpDealer03SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_GrpDealer03");
}

/// <summary>70. Thống kê tồn kho nhóm ĐL (02) — port 1:1 RptStatisticGrpDealerInStock02Controller.cs — RptStatistic_GrpDealerInStock02.</summary>
[Authorize]
public class RptStatisticGrpDealerInStock02Controller(IRptStatisticGrpDealerInStock02Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticGrpDealerInStock02SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticGrpDealerInStock02SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_GrpDealerInStock02");
}

/// <summary>71. Đơn hàng tồn đọng theo Đại lý — port 1:1 RptStatisticHTCBackOrderDealer01Controller.cs — RptStatistic_HTCBackOrder_Dealer_01.</summary>
[Authorize]
public class RptStatisticHTCBackOrderDealer01Controller(IRptStatisticHTCBackOrderDealer01Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCBackOrderDealer01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_HTCBackOrder_Dealer_01");
}

/// <summary>72. Đơn hàng tồn đọng theo Spec — port 1:1 RptStatisticHTCBackOrderSpecCode01Controller.cs — RptStatistic_HTCBackOrder_SpecCode_01.</summary>
[Authorize]
public class RptStatisticHTCBackOrderSpecCode01Controller(IRptStatisticHTCBackOrderSpecCode01Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCBackOrderSpecCode01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_HTCBackOrder_SpecCode_01");
}

/// <summary>73. Thống kê Đề nghị giấy tờ xe HTC — port 1:1 RptStatisticHTCCarDocReqController.cs — RptStatistic_HTC_CarDocReq.</summary>
[Authorize]
public class RptStatisticHTCCarDocReqController(IRptStatisticHTCCarDocReqService service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCCarDocReqSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCCarDocReqSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_HTC_CarDocReq");
}

/// <summary>74. Tồn kho HTC theo tuổi tồn — port 1:1 RptStatisticHTCStock01Controller.cs — RptStatistic_HTCStock01.</summary>
[Authorize]
public class RptStatisticHTCStock01Controller(IRptStatisticHTCStock01Service service) : TurboBWave5ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCStock01SearchFilter filter)
    {
        filter.TDate ??= DateTime.Today;
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStock01SearchFilter filter)
    {
        filter.TDate ??= DateTime.Today;
        return RunCsvAsync(() => service.ExportCsvAsync(filter), "RptStatistic_HTCStock01");
    }
}
