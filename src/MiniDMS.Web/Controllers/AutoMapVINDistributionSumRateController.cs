using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Tỷ lệ phân bổ tổng hợp MapVIN — port 1:1 AutoMapVINDistributionSumRateController.cs — Auto_MapVIN_DistributionSumRate.
/// </summary>
[Authorize]
public class AutoMapVINDistributionSumRateController(IAutoMapVINDistributionSumRateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] AutoMapVINDistributionSumRateSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AutoMapVINDistributionSumRateCreateReq
        {
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ColorExtCode = "PW6",
            MBVal = 50,
            MTVal = 20,
            MNVal = 30,
            FlagActive = "1"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutoMapVINDistributionSumRateCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo tỷ lệ phân bổ tổng hợp '{created.ModelCode}/{created.SpecCode}/{created.ColorExtCode}'.";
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
        return View(new AutoMapVINDistributionSumRateUpdateReq
        {
            ModelName = e.ModelName,
            SpecDescription = e.SpecDescription,
            ColorExtNameVN = e.ColorExtNameVN,
            MBVal = e.MBVal,
            MTVal = e.MTVal,
            MNVal = e.MNVal,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AutoMapVINDistributionSumRateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.ModelCode, e.SpecCode, e.ColorExtCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật tỷ lệ '{e.ModelCode}/{e.SpecCode}/{e.ColorExtCode}'.";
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
    public async Task<IActionResult> Delete(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.DeleteAsync(e.ModelCode, e.SpecCode, e.ColorExtCode, CurrentUser);
            TempData["Success"] = $"Đã xóa '{e.ModelCode}/{e.SpecCode}/{e.ColorExtCode}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] AutoMapVINDistributionSumRateSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Auto_MapVIN_DistributionSumRate_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
