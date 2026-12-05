using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Tỷ lệ phân bổ MapVIN theo kho và 3 miền — port 1:1 AutoMapVINStorageRateController.cs — Auto_MapVIN_StorageRate.
/// </summary>
[Authorize]
public class AutoMapVINStorageRateController(IAutoMapVINStorageRateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] AutoMapVINStorageRateSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new AutoMapVINStorageRateCreateReq
        {
            StorageCode = "KHO-NB",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ColorExtCode = "PW6",
            MBVal = 50,
            MTVal = 20,
            MNVal = 30,
            FlagActive = "1"
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutoMapVINStorageRateCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo tỷ lệ MapVIN '{created.StorageCode}/{created.SpecCode}/{created.ColorExtCode}'.";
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
        return View(new AutoMapVINStorageRateUpdateReq
        {
            ModelName = e.ModelName,
            SpecDescription = e.SpecDescription,
            ColorExtNameVN = e.ColorExtNameVN,
            MBTVal = e.MBTVal,
            MBVal = e.MBVal,
            MTVal = e.MTVal,
            MNVal = e.MNVal,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AutoMapVINStorageRateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.StorageCode, e.ModelCode, e.SpecCode, e.ColorExtCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật tỷ lệ '{e.StorageCode}/{e.SpecCode}/{e.ColorExtCode}'.";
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
    public async Task<IActionResult> Delete(int id, string storageCode, string modelCode, string specCode, string colorExtCode)
    {
        try
        {
            await service.DeleteAsync(storageCode, modelCode, specCode, colorExtCode, CurrentUser);
            TempData["Success"] = $"Đã xóa cấu hình '{storageCode}/{modelCode}/{specCode}/{colorExtCode}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] AutoMapVINStorageRateSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Auto_MapVIN_StorageRate_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
