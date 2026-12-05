using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Ghép VIN tự động — port 1:1 AutoMapVINController.cs — Auto_MapVIN (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class AutoMapVinController(IAutoMapVinService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] AutoMapVinSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RunStep(string? atmvNo, string atmvType)
    {
        try
        {
            var res = await service.RunStepAsync(atmvNo, atmvType, CurrentUser);
            TempData["Success"] = $"Đã chạy vòng {res.ATMVType} cho đợt {res.ATMVNo} ({res.DetailsCar.Count} xe cầu).";
            return RedirectToAction(nameof(Details), new { id = res.Id });
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] AutoMapVinSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Auto_MapVIN_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
