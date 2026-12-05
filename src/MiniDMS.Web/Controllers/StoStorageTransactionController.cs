using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Lịch sử giao dịch kho theo VIN — port 1:1 StoStorageTransactionController.cs — Sto_StorageTransaction.
/// </summary>
[Authorize]
public class StoStorageTransactionController(IStoStorageTransactionService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoStorageTransactionSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new StoStorageTransactionCreateReq
        {
            RefType = StoStorageTransactionConst.RefTypeConst.In,
            StorageCode = "KHO-NB",
            DTimeFrom = DateTime.Now
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoStorageTransactionCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo giao dịch kho '{created.VIN}' / '{created.RefNo}'.";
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
        return View(new StoStorageTransactionUpdateOutReq
        {
            StorageCodeTo = e.StorageCodeTo ?? "",
            RefNoTo = e.RefNoTo ?? "",
            DTimeTo = e.DTimeTo ?? DateTime.Now,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StoStorageTransactionUpdateOutReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateOutAsync(e.VIN, e.RefNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật xuất kho cho VIN '{e.VIN}'.";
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

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoStorageTransactionSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_StorageTransaction_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
