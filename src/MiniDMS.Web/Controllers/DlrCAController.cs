using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý chứng thư số CA đại lý — port 1:1 DlrCAController.cs — Dlr_CA.
/// </summary>
[Authorize]
public class DlrCAController(IDlrCAService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrCASearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new DlrCACreateReq { DealerCode = "VS058", FlagActive = CarVinConst.Flag.Active });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrCACreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã thêm chứng thư số {created.AutoId}.";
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
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.CAId = e.Id;
        ViewBag.AutoId = e.AutoId;
        return View(new DlrCAUpdateReq
        {
            DealerCode = e.DealerCode,
            CAIssuer = e.CAIssuer,
            CASubject = e.CASubject,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrCAUpdateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var updated = await service.UpdateAsync(existing.AutoId, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật chứng thư {updated.AutoId}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.CAId = existing.Id;
            ViewBag.AutoId = existing.AutoId;
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string autoId)
    {
        try { await service.DeleteAsync(autoId); TempData["Success"] = $"Đã xóa chứng thư {autoId}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrCASearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_CA_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
