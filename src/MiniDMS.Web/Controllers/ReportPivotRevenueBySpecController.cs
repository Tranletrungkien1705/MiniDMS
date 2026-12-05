using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Pivot doanh thu theo Spec — port 1:1 ReportPivotRevenueBySpecController.cs — Rpt_Revenue_HTCInvoice.</summary>
[Authorize]
public class ReportPivotRevenueBySpecController(IReportPivotRevenueBySpecService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ReportPivotRevenueBySpecFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new ReportPivotRevenueBySpecCreateReq { RptYear = DateTime.Today.Year.ToString(), ASSEMBLYSTATUS = "CKD" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReportPivotRevenueBySpecCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model);
            TempData["Success"] = $"Đã thêm doanh thu Spec '{created.ACTUALSPEC}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try { await service.DeleteAsync(id); TempData["Success"] = "Đã xóa bản ghi."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] ReportPivotRevenueBySpecFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Rpt_Revenue_BySpec.xlsx");
}
