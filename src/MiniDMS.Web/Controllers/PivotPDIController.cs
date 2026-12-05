using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Pivot PDI VIN — port 1:1 PivotPDIController.cs — PDI_VIN.</summary>
[Authorize]
public class PivotPDIController(IPivotPDIService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PivotPDIFilter filter)
    {
        ViewBag.Filter = filter;
        ViewBag.Summary = await service.SummaryAsync(filter);
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PivotPDIFilter filter)
        => File(await service.ExportDetailAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PDI_VIN_Pivot.xlsx");
}
