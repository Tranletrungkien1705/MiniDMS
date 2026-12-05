using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý VIN nhập kho PDI / ghép PL — port 1:1 PDIVINController.cs — PDI_VIN.
/// </summary>
[Authorize]
public class PDIVINController(IPdiVinService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PdiVinSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PdiVinCreateReq
        {
            VIN = $"RLUGT41DBST{DateTime.Now:HHmmss}",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ColorCode = "PW6",
            VINYear = "2026"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PdiVinCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo PDI_VIN {created.VIN}.";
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
        ViewBag.PdiId = e.Id;
        ViewBag.VIN = e.VIN;
        return View(new PdiVinUpdateReq
        {
            EngineNo = e.EngineNo,
            KeyNo = e.KeyNo,
            AVNSerialNo = e.AVNSerialNo,
            BatteryNo = e.BatteryNo,
            AVNCode = e.AVNCode,
            VINYear = e.VINYear,
            OrderNoMMSDelivery = e.OrderNoMMSDelivery,
            FlagActive = e.FlagActive,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PdiVinUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.VIN, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật PDI_VIN {e.VIN}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PdiId = id;
            ViewBag.VIN = e.VIN;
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
    public async Task<IActionResult> UpdateStatus(int id, string vin, string status, string? remark = null)
    {
        try { await service.UpdateStatusHQAsync(vin, status, remark, CurrentUser); TempData["Success"] = $"Đã chuyển trạng thái PDI_VIN {vin} -> {status}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string vin)
    {
        try { await service.DeleteHQAsync(vin, CurrentUser); TempData["Success"] = $"Đã xóa PDI_VIN {vin}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PdiVinSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PDI_VIN_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
