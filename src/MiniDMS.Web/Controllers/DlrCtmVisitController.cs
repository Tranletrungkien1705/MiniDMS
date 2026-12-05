using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Nhật ký khách hàng ghé thăm đại lý — port 1:1 DlrCtmVisitController.cs — DLR_CtmVisit.
/// </summary>
[Authorize]
public class DlrCtmVisitController(IDlrCtmVisitService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrCtmVisitSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DlrCtmVisitCreateReq
        {
            DealerCode = "VS058",
            CtmVisitCode = $"VISIT-{DateTime.Now:yyMMddHHmm}",
            Gender = DlrCtmVisitConst.Gender.Male,
            VisitDTime = DateTime.Now
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrCtmVisitCreateReq model)
    {
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã ghi nhận lượt khách '{created.CtmVisitCode}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new DlrCtmVisitUpdateReq
        {
            Gender = e.Gender,
            RangeAgeCode = e.RangeAgeCode,
            ModelCode = e.ModelCode,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrCtmVisitUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.DealerCode, e.CtmVisitCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật lượt khách '{e.CtmVisitCode}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string dealerCode, string ctmVisitCode)
    {
        try
        {
            await service.DeleteAsync(dealerCode, ctmVisitCode, CurrentUser);
            TempData["Success"] = $"Đã xóa lượt khách '{ctmVisitCode}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrCtmVisitSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLR_CtmVisit_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
