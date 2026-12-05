using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Pivot KHSX &amp; Tổng hợp SX — port 1:1 PivotMnfPlanMnfSummaryController.cs — Rpt_MnfPlan_MnfSummary.</summary>
[Authorize]
public class PivotMnfPlanMnfSummaryController(IPivotMnfPlanMnfSummaryService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PivotMnfSummaryFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new PivotMnfSummaryCreateReq { EFFDATE = DateTime.Today.ToString("yyyy-MM-dd"), QTYMNF = 10, QTYPLAN = 10 });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PivotMnfSummaryCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model);
            TempData["Success"] = $"Đã thêm tổng hợp SX '{created.LOTNO}'.";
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
    public async Task<IActionResult> Export([FromQuery] PivotMnfSummaryFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Rpt_MnfPlan_MnfSummary.xlsx");
}
