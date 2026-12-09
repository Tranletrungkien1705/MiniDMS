using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON + CSV API cho 15 Báo cáo Rpt* cuối cùng (#75..#89) — MiniDMS Turbo-B Wave 6 FINAL-B.
/// Cô lập hoàn toàn trong cụm route /api/v1/reports/* để chốt 89/89 Rpt* = 100%.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
[Produces("application/json")]
public class ApiTurboBWave6ReportsController(
    IRptStatisticHTCStock01NotMapVinService stock01NotMapVinSvc,
    IRptStatisticHTCStock02Service stock02Svc,
    IRptStatisticHTCStock03Service stock03Svc,
    IRptStatisticHTCStockOut01Service stockOut01Svc,
    IRptStatisticHTCStockOut02Service stockOut02Svc,
    IRptStatisticHTCStockOutOnWayService stockOutOnWaySvc,
    IRptStatisticPIInStockService piInStockSvc,
    IRptStockAndSalesDealerService stockSalesDealerSvc,
    IRptStockInHTCService stockInHtcSvc,
    IRptTheoDoiKiemTraDatHangService theoDoiDatHangSvc,
    IRptTongHopXeDaiLyService tongHopXeDealerSvc,
    IRptTonHoSoNganHangService tonHoSoBankSvc,
    IRptUpdSalesManByDelearService updSalesManSvc,
    IRptWOOrderAndSchedule01Service woOrderScheduleSvc,
    IRptXuatHoSoService xuatHoSoSvc) : ControllerBase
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

    // 75. RptStatisticHTCStock01NotMapVin
    [HttpGet("statistic-htc-stock-01-not-map-vin")]
    public Task<IActionResult> SearchStock01NotMapVin([FromQuery] RptStatisticHTCStock01NotMapVinSearchFilter filter)
        => ExecAsync(async () => Ok(await stock01NotMapVinSvc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-01-not-map-vin/export")]
    public Task<IActionResult> ExportStock01NotMapVin([FromQuery] RptStatisticHTCStock01NotMapVinSearchFilter filter)
        => ExecAsync(async () => CsvFile(await stock01NotMapVinSvc.ExportCsvAsync(filter), "RptStatisticHTCStock01NotMapVin"));

    // 76. RptStatisticHTCStock02
    [HttpGet("statistic-htc-stock-02")]
    public Task<IActionResult> SearchStock02([FromQuery] RptStatisticHTCStock02SearchFilter filter)
        => ExecAsync(async () => Ok(await stock02Svc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-02/summary")]
    public Task<IActionResult> SearchStock02Summary([FromQuery] RptStatisticHTCStock02SearchFilter filter)
        => ExecAsync(async () => Ok(await stock02Svc.SearchSummaryAsync(filter)));

    [HttpGet("statistic-htc-stock-02/export")]
    public Task<IActionResult> ExportStock02([FromQuery] RptStatisticHTCStock02SearchFilter filter)
        => ExecAsync(async () => CsvFile(await stock02Svc.ExportCsvAsync(filter), "RptStatisticHTCStock02"));

    // 77. RptStatisticHTCStock03
    [HttpGet("statistic-htc-stock-03")]
    public Task<IActionResult> SearchStock03([FromQuery] RptStatisticHTCStock03SearchFilter filter)
        => ExecAsync(async () => Ok(await stock03Svc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-03/export")]
    public Task<IActionResult> ExportStock03([FromQuery] RptStatisticHTCStock03SearchFilter filter)
        => ExecAsync(async () => CsvFile(await stock03Svc.ExportCsvAsync(filter), "RptStatisticHTCStock03"));

    // 78. RptStatisticHTCStockOut01
    [HttpGet("statistic-htc-stock-out-01")]
    public Task<IActionResult> SearchStockOut01([FromQuery] RptStatisticHTCStockOut01SearchFilter filter)
        => ExecAsync(async () => Ok(await stockOut01Svc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-out-01/summary")]
    public Task<IActionResult> SearchStockOut01Summary([FromQuery] RptStatisticHTCStockOut01SearchFilter filter)
        => ExecAsync(async () => Ok(await stockOut01Svc.SearchSummaryAsync(filter)));

    [HttpGet("statistic-htc-stock-out-01/export")]
    public Task<IActionResult> ExportStockOut01([FromQuery] RptStatisticHTCStockOut01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await stockOut01Svc.ExportCsvAsync(filter), "RptStatisticHTCStockOut01"));

    // 79. RptStatisticHTCStockOut02
    [HttpGet("statistic-htc-stock-out-02")]
    public Task<IActionResult> SearchStockOut02([FromQuery] RptStatisticHTCStockOut02SearchFilter filter)
        => ExecAsync(async () => Ok(await stockOut02Svc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-out-02/export")]
    public Task<IActionResult> ExportStockOut02([FromQuery] RptStatisticHTCStockOut02SearchFilter filter)
        => ExecAsync(async () => CsvFile(await stockOut02Svc.ExportCsvAsync(filter), "RptStatisticHTCStockOut02"));

    // 80. RptStatisticHTCStockOutOnWay
    [HttpGet("statistic-htc-stock-out-on-way")]
    public Task<IActionResult> SearchStockOutOnWay([FromQuery] RptStatisticHTCStockOutOnWaySearchFilter filter)
        => ExecAsync(async () => Ok(await stockOutOnWaySvc.SearchAsync(filter)));

    [HttpGet("statistic-htc-stock-out-on-way/export")]
    public Task<IActionResult> ExportStockOutOnWay([FromQuery] RptStatisticHTCStockOutOnWaySearchFilter filter)
        => ExecAsync(async () => CsvFile(await stockOutOnWaySvc.ExportCsvAsync(filter), "RptStatisticHTCStockOutOnWay"));

    // 81. RptStatisticPIInStock
    [HttpGet("statistic-pi-in-stock")]
    public Task<IActionResult> SearchPIInStock([FromQuery] RptStatisticPIInStockSearchFilter filter)
        => ExecAsync(async () => Ok(await piInStockSvc.SearchAsync(filter)));

    [HttpGet("statistic-pi-in-stock/detail")]
    public Task<IActionResult> SearchPIInStockDetail([FromQuery] RptStatisticPIInStockSearchFilter filter)
        => ExecAsync(async () => Ok(await piInStockSvc.SearchDetailAsync(filter)));

    [HttpGet("statistic-pi-in-stock/export")]
    public Task<IActionResult> ExportPIInStock([FromQuery] RptStatisticPIInStockSearchFilter filter)
        => ExecAsync(async () => CsvFile(await piInStockSvc.ExportCsvAsync(filter), "RptStatisticPIInStock"));

    // 82. RptStockAndSalesDealer
    [HttpGet("stock-and-sales-dealer")]
    public Task<IActionResult> SearchStockAndSalesDealer([FromQuery] RptStockAndSalesDealerSearchFilter filter)
        => ExecAsync(async () => Ok(await stockSalesDealerSvc.SearchAsync(filter)));

    [HttpGet("stock-and-sales-dealer/export")]
    public Task<IActionResult> ExportStockAndSalesDealer([FromQuery] RptStockAndSalesDealerSearchFilter filter)
        => ExecAsync(async () => CsvFile(await stockSalesDealerSvc.ExportCsvAsync(filter), "RptStockAndSalesDealer"));

    // 83. RptStockInHTC
    [HttpGet("stock-in-htc")]
    public Task<IActionResult> SearchStockInHTC([FromQuery] RptStockInHTCSearchFilter filter)
        => ExecAsync(async () => Ok(await stockInHtcSvc.SearchAsync(filter)));

    [HttpGet("stock-in-htc/export")]
    public Task<IActionResult> ExportStockInHTC([FromQuery] RptStockInHTCSearchFilter filter)
        => ExecAsync(async () => CsvFile(await stockInHtcSvc.ExportCsvAsync(filter), "RptStockInHTC"));

    // 84. RptTheoDoiKiemTraDatHang
    [HttpGet("theo-doi-kiem-tra-dat-hang")]
    public Task<IActionResult> SearchTheoDoiDatHang([FromQuery] RptTheoDoiKiemTraDatHangSearchFilter filter)
        => ExecAsync(async () => Ok(await theoDoiDatHangSvc.SearchAsync(filter)));

    [HttpGet("theo-doi-kiem-tra-dat-hang/plan")]
    public Task<IActionResult> SearchTheoDoiDatHangPlan([FromQuery] RptTheoDoiKiemTraDatHangSearchFilter filter)
        => ExecAsync(async () => Ok(await theoDoiDatHangSvc.SearchPlanAsync(filter)));

    [HttpGet("theo-doi-kiem-tra-dat-hang/export")]
    public Task<IActionResult> ExportTheoDoiDatHang([FromQuery] RptTheoDoiKiemTraDatHangSearchFilter filter)
        => ExecAsync(async () => CsvFile(await theoDoiDatHangSvc.ExportCsvAsync(filter), "RptTheoDoiKiemTraDatHang"));

    // 85. RptTongHopXeDaiLy
    [HttpGet("tong-hop-xe-dai-ly")]
    public Task<IActionResult> SearchTongHopXeDaiLy([FromQuery] RptTongHopXeDaiLySearchFilter filter)
        => ExecAsync(async () => Ok(await tongHopXeDealerSvc.SearchAsync(filter)));

    [HttpGet("tong-hop-xe-dai-ly/detail")]
    public Task<IActionResult> SearchTongHopXeDaiLyDetail([FromQuery] RptTongHopXeDaiLySearchFilter filter)
        => ExecAsync(async () => Ok(await tongHopXeDealerSvc.SearchDetailAsync(filter)));

    [HttpGet("tong-hop-xe-dai-ly/export")]
    public Task<IActionResult> ExportTongHopXeDaiLy([FromQuery] RptTongHopXeDaiLySearchFilter filter)
        => ExecAsync(async () => CsvFile(await tongHopXeDealerSvc.ExportCsvAsync(filter), "RptTongHopXeDaiLy"));

    // 86. RptTonHoSoNganHang
    [HttpGet("ton-ho-so-ngan-hang")]
    public Task<IActionResult> SearchTonHoSoNganHang([FromQuery] RptTonHoSoNganHangSearchFilter filter)
        => ExecAsync(async () => Ok(await tonHoSoBankSvc.SearchAsync(filter)));

    [HttpGet("ton-ho-so-ngan-hang/detail")]
    public Task<IActionResult> SearchTonHoSoNganHangDetail([FromQuery] RptTonHoSoNganHangSearchFilter filter)
        => ExecAsync(async () => Ok(await tonHoSoBankSvc.SearchDetailAsync(filter)));

    [HttpGet("ton-ho-so-ngan-hang/export")]
    public Task<IActionResult> ExportTonHoSoNganHang([FromQuery] RptTonHoSoNganHangSearchFilter filter)
        => ExecAsync(async () => CsvFile(await tonHoSoBankSvc.ExportCsvAsync(filter), "RptTonHoSoNganHang"));

    // 87. RptUpdSalesManByDelear
    [HttpGet("upd-sales-man-by-delear")]
    public Task<IActionResult> SearchUpdSalesMan([FromQuery] RptUpdSalesManByDelearSearchFilter filter)
        => ExecAsync(async () => Ok(await updSalesManSvc.SearchAsync(filter)));

    [HttpGet("upd-sales-man-by-delear/export")]
    public Task<IActionResult> ExportUpdSalesMan([FromQuery] RptUpdSalesManByDelearSearchFilter filter)
        => ExecAsync(async () => CsvFile(await updSalesManSvc.ExportCsvAsync(filter), "RptUpdSalesManByDelear"));

    // 88. RptWOOrderAndSchedule01
    [HttpGet("wo-order-and-schedule-01")]
    public Task<IActionResult> SearchWOOrderAndSchedule01([FromQuery] RptWOOrderAndSchedule01SearchFilter filter)
        => ExecAsync(async () => Ok(await woOrderScheduleSvc.SearchAsync(filter)));

    [HttpGet("wo-order-and-schedule-01/export")]
    public Task<IActionResult> ExportWOOrderAndSchedule01([FromQuery] RptWOOrderAndSchedule01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await woOrderScheduleSvc.ExportCsvAsync(filter), "RptWOOrderAndSchedule01"));

    // 89. RptXuatHoSo
    [HttpGet("xuat-ho-so")]
    public Task<IActionResult> SearchXuatHoSo([FromQuery] RptXuatHoSoSearchFilter filter)
        => ExecAsync(async () => Ok(await xuatHoSoSvc.SearchAsync(filter)));

    [HttpGet("xuat-ho-so/detail")]
    public Task<IActionResult> SearchXuatHoSoDetail([FromQuery] RptXuatHoSoSearchFilter filter)
        => ExecAsync(async () => Ok(await xuatHoSoSvc.SearchDetailAsync(filter)));

    [HttpGet("xuat-ho-so/export")]
    public Task<IActionResult> ExportXuatHoSo([FromQuery] RptXuatHoSoSearchFilter filter)
        => ExecAsync(async () => CsvFile(await xuatHoSoSvc.ExportCsvAsync(filter), "RptXuatHoSo"));
}
