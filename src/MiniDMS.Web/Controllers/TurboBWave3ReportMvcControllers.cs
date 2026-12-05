using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
// MVC Controllers cho 15 Báo cáo Rpt* tiếp theo (#30..#44) — MiniDMS Turbo-B Wave 3
// Port 1:1 từ 2023.3.DMS.Sales (Views/Rpt*/Index.cshtml + ExportCsv)
// ═══════════════════════════════════════════════════════════════════════════

public abstract class TurboBWave3ReportControllerBase : Controller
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

/// <summary>30. Báo cáo chênh lệch tồn kho tối thiểu — port 1:1 RptMinimumSurvivalRealTimeController.cs — RptMinimumSurvival_RealTime.</summary>
[Authorize]
public class RptMinimumSurvivalRealTimeController(IRptMinimumSurvivalRealTimeService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptMinimumSurvivalRealTimeSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptMinimumSurvivalRealTimeSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptMinimumSurvival_RealTime");
}

/// <summary>31. Báo cáo Nhập xuất tồn hồ sơ thế chấp — port 1:1 RptNhapXuatTonTrongKyController.cs — Rpt_NhapXuatTonTrongKy.</summary>
[Authorize]
public class RptNhapXuatTonTrongKyController(IRptNhapXuatTonTrongKyService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptNhapXuatTonTrongKySearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptNhapXuatTonTrongKySearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_NhapXuatTonTrongKy");
}

/// <summary>32. Báo cáo Nhập xuất tồn quyền đòi nợ — port 1:1 RptNXTQuyenDoiNoController.cs — Rpt_NXT_QuyenDoiNo.</summary>
[Authorize]
public class RptNXTQuyenDoiNoController(IRptNXTQuyenDoiNoService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptNXTQuyenDoiNoSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptNXTQuyenDoiNoSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_NXT_QuyenDoiNo");
}

/// <summary>33. Báo cáo Data thanh toán chậm (TTCK/TCKT) — port 1:1 RptPayment01Controller.cs — RptPayment_01.</summary>
[Authorize]
public class RptPayment01Controller(IRptPayment01Service service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPayment01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPayment01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptPayment_01");
}

/// <summary>34. Báo cáo Data thanh toán chậm TCKT — port 1:1 RptPayment01TCKTController.cs — RptPayment_01_TCKT.</summary>
[Authorize]
public class RptPayment01TCKTController(IRptPayment01TCKTService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPayment01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPayment01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptPayment_01_TCKT");
}

/// <summary>35. Báo cáo tính phạt thanh toán chậm — port 1:1 RptPenaltyPmtDelayController.cs — Rpt_Ord_SalesOrder_CalcPmtDelayPenalty.</summary>
[Authorize]
public class RptPenaltyPmtDelayController(IRptPenaltyPmtDelayService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_Ord_SalesOrder_CalcPmtDelayPenalty");
}

/// <summary>36. Báo cáo pivot khách thăm showroom — port 1:1 RptPivotDlrCtmVisitController.cs — RptPivot_DlrCtmVisit.</summary>
[Authorize]
public class RptPivotDlrCtmVisitController(IRptPivotDlrCtmVisitService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotDlrCtmVisitSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotDlrCtmVisitSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptPivot_DlrCtmVisit");
}

/// <summary>37. Báo cáo pivot khách lái thử xe — port 1:1 RptPivotDlrTestDriverController.cs — RptPivot_Dlr_TestDriver.</summary>
[Authorize]
public class RptPivotDlrTestDriverController(IRptPivotDlrTestDriverService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotDlrTestDriverSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotDlrTestDriverSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptPivot_Dlr_TestDriver");
}

/// <summary>38. Báo cáo pivot dự kiến bán lẻ — port 1:1 RptPivotPlanRetailController.cs — Rpt_PivotPlanRetail.</summary>
[Authorize]
public class RptPivotPlanRetailController(IRptPivotPlanRetailService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotPlanRetailSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotPlanRetailSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PivotPlanRetail");
}

/// <summary>39. Báo cáo pivot QL đặt hàng / trả hàng — port 1:1 RptPivotQLDatHangTraHangController.cs — Rpt_Statistic_MnfPlOrder.</summary>
[Authorize]
public class RptPivotQLDatHangTraHangController(IRptPivotQLDatHangTraHangService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotQLDatHangTraHangSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotQLDatHangTraHangSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_Statistic_MnfPlOrder");
}

/// <summary>40. Báo cáo pivot điều chuyển đóng thùng — port 1:1 RptPivotRearrangeCBController.cs — RptPivot_RearrangeCB.</summary>
[Authorize]
public class RptPivotRearrangeCBController(IRptPivotRearrangeCBService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotRearrangeCBSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotRearrangeCBSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptPivot_RearrangeCB");
}

/// <summary>41. Báo cáo pivot thống kê shipping — port 1:1 RptPivotShippingReportController.cs — Car_VIN_ShippingRpt.</summary>
[Authorize]
public class RptPivotShippingReportController(IRptPivotShippingReportService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotShippingReportSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotShippingReportSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Car_VIN_ShippingRpt");
}

/// <summary>42. Báo cáo pivot kế hoạch vận chuyển — port 1:1 RptPivotTransPlanController.cs — Rpt_PivotTransPlan.</summary>
[Authorize]
public class RptPivotTransPlanController(IRptPivotTransPlanService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotTransPlanSearchFilter filter)
    {
        filter.ExpectedDateFrom ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotTransPlanSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PivotTransPlan");
}

/// <summary>43. Báo cáo pivot kế hoạch vận chuyển (hoàn thành) — port 1:1 RptPivotTransPlanFController.cs — Rpt_PivotTransPlan.</summary>
[Authorize]
public class RptPivotTransPlanFController(IRptPivotTransPlanFService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPivotTransPlanSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPivotTransPlanSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PivotTransPlanF");
}

/// <summary>44. Quản lý dự kiến bán lẻ — port 1:1 RptPlanRetailController.cs — Rpt_PlanRetail.</summary>
[Authorize]
public class RptPlanRetailController(IRptPlanRetailService service) : TurboBWave3ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptPlanRetailSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptPlanRetailSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_PlanRetail");
}
