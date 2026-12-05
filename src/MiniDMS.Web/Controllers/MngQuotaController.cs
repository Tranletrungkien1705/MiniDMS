using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý hạn mức Quota đặt xe đại lý — port 1:1 MngQuotaController.cs — Mng_Quota.
/// </summary>
[Authorize]
public class MngQuotaController(IMngQuotaService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MngQuotaSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MngQuotaCreateReq { FlagActive = "1", QtyQuota = 10 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MngQuotaCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo Quota {created.DealerCode}/{created.SpecCode}.";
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
        return View(new MngQuotaUpdateReq
        {
            QtyQuota = e.QtyQuota,
            FlagActive = e.FlagActive,
            md_DealerName = e.md_DealerName,
            mcm_ModelCode = e.mcm_ModelCode,
            mcm_ModelName = e.mcm_ModelName,
            mcs_SpecDescription = e.mcs_SpecDescription
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MngQuotaUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.DealerCode, e.SpecCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật Quota {e.DealerCode}/{e.SpecCode}.";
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
    public async Task<IActionResult> Delete(int id, string dealerCode, string specCode)
    {
        try
        {
            await service.DeleteAsync(dealerCode, specCode, CurrentUser);
            TempData["Success"] = $"Đã xóa Quota {dealerCode}/{specCode}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MngQuotaSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mng_Quota_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
