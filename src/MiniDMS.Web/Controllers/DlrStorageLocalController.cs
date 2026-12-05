using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý kho nội bộ đại lý — port 1:1 DlrStorageLocalController.cs — Dlr_StorageLocal.
/// </summary>
[Authorize]
public class DlrStorageLocalController(IDlrStorageLocalService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrStorageLocalSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new DlrStorageLocalCreateReq { DealerCode = "VS058", FlagActive = CarVinConst.Flag.Active });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrStorageLocalCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã thêm kho {created.StorageCode} ({created.DealerCode}).";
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
        ViewBag.LocalId = e.Id;
        ViewBag.StorageCode = e.StorageCode;
        ViewBag.DealerCode = e.DealerCode;
        return View(new DlrStorageLocalUpdateReq
        {
            StorageName = e.StorageName,
            DealerName = e.DealerName,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrStorageLocalUpdateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var updated = await service.UpdateAsync(existing.StorageCode, existing.DealerCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật kho {updated.StorageCode}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.LocalId = existing.Id;
            ViewBag.StorageCode = existing.StorageCode;
            ViewBag.DealerCode = existing.DealerCode;
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string storageCode, string dealerCode)
    {
        try { await service.DeleteAsync(storageCode, dealerCode); TempData["Success"] = $"Đã xóa kho {storageCode}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrStorageLocalSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_StorageLocal_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
