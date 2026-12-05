using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Pivot thống kê HĐ bán lẻ — port 1:1 ReportPivotRetailContractController.cs — Rpt_DlrContract.</summary>
[Authorize]
public class ReportPivotRetailContractController(IReportPivotRetailContractService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ReportPivotRetailContractFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new ReportPivotRetailContractCreateReq { TypeReport = "THANG", CREATEDDATE = DateTime.Today.ToString("yyyy-MM-dd") });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReportPivotRetailContractCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model);
            TempData["Success"] = $"Đã thêm pivot HĐ '{created.DCDEALERCODE}'.";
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
    public async Task<IActionResult> Export([FromQuery] ReportPivotRetailContractFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Rpt_DlrContract_Pivot.xlsx");
}
