using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
// MVC Controllers cho 15 Báo cáo Rpt* cuối cùng (#75..#89) — MiniDMS Turbo-B Wave 6 FINAL-B
// Mỗi controller có 2 action: Index (trả Razor View phân trang) + ExportCsv
// ═══════════════════════════════════════════════════════════════════════════

public abstract class TurboBWave6ReportControllerBase : Controller
{
    protected async Task<IActionResult> RunViewAsync<TFilter, TRow>(
        TFilter filter,
        Func<TFilter, Task<PagedResult<TRow>>> searchFn)
    {
        ViewBag.Filter = filter;
        try
        {
            var res = await searchFn(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            return View(new PagedResult<TRow>(new List<TRow>(), 0, 0, 50));
        }
    }

    protected async Task<IActionResult> RunCsvAsync<TFilter>(
        TFilter filter,
        string prefix,
        Func<TFilter, Task<byte[]>> exportFn)
    {
        try
        {
            var bytes = await exportFn(filter);
            return File(bytes, "text/csv; charset=utf-8", $"{prefix}_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

// 75. RptStatisticHTCStock01NotMapVin
[Authorize]
public class RptStatisticHTCStock01NotMapVinController(IRptStatisticHTCStock01NotMapVinService svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCStock01NotMapVinSearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStock01NotMapVinSearchFilter filter)
        => RunCsvAsync(filter, "RptStatisticHTCStock01NotMapVin", svc.ExportCsvAsync);
}

// 76. RptStatisticHTCStock02
[Authorize]
public class RptStatisticHTCStock02Controller(IRptStatisticHTCStock02Service svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptStatisticHTCStock02SearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Summary = await svc.SearchSummaryAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Summary = new PagedResult<RptMaster_TonKhoHTCDto>(new List<RptMaster_TonKhoHTCDto>(), 0, 0, 50);
            return View(new PagedResult<RptStatistic_HTCStock02Dto>(new List<RptStatistic_HTCStock02Dto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStock02SearchFilter filter)
        => RunCsvAsync(filter, "RptStatisticHTCStock02", svc.ExportCsvAsync);
}

// 77. RptStatisticHTCStock03
[Authorize]
public class RptStatisticHTCStock03Controller(IRptStatisticHTCStock03Service svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCStock03SearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStock03SearchFilter filter)
        => RunCsvAsync(filter, "RptStatisticHTCStock03", svc.ExportCsvAsync);
}

// 78. RptStatisticHTCStockOut01
[Authorize]
public class RptStatisticHTCStockOut01Controller(IRptStatisticHTCStockOut01Service svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptStatisticHTCStockOut01SearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Summary = await svc.SearchSummaryAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Summary = new PagedResult<RptStatistic_HTCStockOut01SummaryDto>(new List<RptStatistic_HTCStockOut01SummaryDto>(), 0, 0, 50);
            return View(new PagedResult<RptStatistic_HTCStockOut01_DetailDto>(new List<RptStatistic_HTCStockOut01_DetailDto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStockOut01SearchFilter filter)
        => RunCsvAsync(filter, "RptStatisticHTCStockOut01", svc.ExportCsvAsync);
}

// 79. RptStatisticHTCStockOut02
[Authorize]
public class RptStatisticHTCStockOut02Controller(IRptStatisticHTCStockOut02Service svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCStockOut02SearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStockOut02SearchFilter filter)
        => RunCsvAsync(filter, "RptStatisticHTCStockOut02", svc.ExportCsvAsync);
}

// 80. RptStatisticHTCStockOutOnWay
[Authorize]
public class RptStatisticHTCStockOutOnWayController(IRptStatisticHTCStockOutOnWayService svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptStatisticHTCStockOutOnWaySearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticHTCStockOutOnWaySearchFilter filter)
        => RunCsvAsync(filter, "RptStatisticHTCStockOutOnWay", svc.ExportCsvAsync);
}

// 81. RptStatisticPIInStock — mặc định DateTo = DateTime.Today trên MVC để link sidebar trả 200
[Authorize]
public class RptStatisticPIInStockController(IRptStatisticPIInStockService svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptStatisticPIInStockSearchFilter filter)
    {
        filter.DateTo ??= DateTime.Today;
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Details = await svc.SearchDetailAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Details = new PagedResult<RptStatistic_PIInStockDetailDto>(new List<RptStatistic_PIInStockDetailDto>(), 0, 0, 50);
            return View(new PagedResult<RptStatistic_PIInStockDto>(new List<RptStatistic_PIInStockDto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptStatisticPIInStockSearchFilter filter)
    {
        filter.DateTo ??= DateTime.Today;
        return RunCsvAsync(filter, "RptStatisticPIInStock", svc.ExportCsvAsync);
    }
}

// 82. RptStockAndSalesDealer
[Authorize]
public class RptStockAndSalesDealerController(IRptStockAndSalesDealerService svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptStockAndSalesDealerSearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptStockAndSalesDealerSearchFilter filter)
        => RunCsvAsync(filter, "RptStockAndSalesDealer", svc.ExportCsvAsync);
}

// 83. RptStockInHTC
[Authorize]
public class RptStockInHTCController(IRptStockInHTCService svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptStockInHTCSearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptStockInHTCSearchFilter filter)
        => RunCsvAsync(filter, "RptStockInHTC", svc.ExportCsvAsync);
}

// 84. RptTheoDoiKiemTraDatHang — mặc định YearPlan = năm hiện tại trên MVC để link sidebar trả 200
[Authorize]
public class RptTheoDoiKiemTraDatHangController(IRptTheoDoiKiemTraDatHangService svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptTheoDoiKiemTraDatHangSearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.YearPlan))
            filter.YearPlan = DateTime.Today.Year.ToString();
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Plan = await svc.SearchPlanAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Plan = new List<Rpt_TheoDoiKiemTraDatHangPlanDto>();
            return View(new PagedResult<Rpt_TheoDoiKiemTraDatHangDto>(new List<Rpt_TheoDoiKiemTraDatHangDto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptTheoDoiKiemTraDatHangSearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.YearPlan))
            filter.YearPlan = DateTime.Today.Year.ToString();
        return RunCsvAsync(filter, "RptTheoDoiKiemTraDatHang", svc.ExportCsvAsync);
    }
}

// 85. RptTongHopXeDaiLy
[Authorize]
public class RptTongHopXeDaiLyController(IRptTongHopXeDaiLyService svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptTongHopXeDaiLySearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Details = await svc.SearchDetailAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Details = new PagedResult<Rpt_SummaryCarAtDealerDetailDto>(new List<Rpt_SummaryCarAtDealerDetailDto>(), 0, 0, 50);
            return View(new PagedResult<Rpt_SummaryCarAtDealerDto>(new List<Rpt_SummaryCarAtDealerDto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptTongHopXeDaiLySearchFilter filter)
        => RunCsvAsync(filter, "RptTongHopXeDaiLy", svc.ExportCsvAsync);
}

// 86. RptTonHoSoNganHang
[Authorize]
public class RptTonHoSoNganHangController(IRptTonHoSoNganHangService svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptTonHoSoNganHangSearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Details = await svc.SearchDetailAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Details = new PagedResult<Rpt_TonHoSoNganHang_ChiTietDto>(new List<Rpt_TonHoSoNganHang_ChiTietDto>(), 0, 0, 50);
            return View(new PagedResult<Rpt_TonHoSoNganHangDto>(new List<Rpt_TonHoSoNganHangDto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptTonHoSoNganHangSearchFilter filter)
        => RunCsvAsync(filter, "RptTonHoSoNganHang", svc.ExportCsvAsync);
}

// 87. RptUpdSalesManByDelear (giữ nguyên chính tả legacy "Delear")
[Authorize]
public class RptUpdSalesManByDelearController(IRptUpdSalesManByDelearService svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptUpdSalesManByDelearSearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptUpdSalesManByDelearSearchFilter filter)
        => RunCsvAsync(filter, "RptUpdSalesManByDelear", svc.ExportCsvAsync);
}

// 88. RptWOOrderAndSchedule01
[Authorize]
public class RptWOOrderAndSchedule01Controller(IRptWOOrderAndSchedule01Service svc) : TurboBWave6ReportControllerBase
{
    public Task<IActionResult> Index([FromQuery] RptWOOrderAndSchedule01SearchFilter filter)
        => RunViewAsync(filter, svc.SearchAsync);

    public Task<IActionResult> ExportCsv([FromQuery] RptWOOrderAndSchedule01SearchFilter filter)
        => RunCsvAsync(filter, "RptWOOrderAndSchedule01", svc.ExportCsvAsync);
}

// 89. RptXuatHoSo
[Authorize]
public class RptXuatHoSoController(IRptXuatHoSoService svc) : TurboBWave6ReportControllerBase
{
    public async Task<IActionResult> Index([FromQuery] RptXuatHoSoSearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            ViewBag.Details = await svc.SearchDetailAsync(filter);
            var res = await svc.SearchAsync(filter);
            return View(res);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Details = new PagedResult<Rpt_XuatHoSo_ChiTietDto>(new List<Rpt_XuatHoSo_ChiTietDto>(), 0, 0, 50);
            return View(new PagedResult<Rpt_XuatHoSoDto>(new List<Rpt_XuatHoSoDto>(), 0, 0, 50));
        }
    }

    public Task<IActionResult> ExportCsv([FromQuery] RptXuatHoSoSearchFilter filter)
        => RunCsvAsync(filter, "RptXuatHoSo", svc.ExportCsvAsync);
}
