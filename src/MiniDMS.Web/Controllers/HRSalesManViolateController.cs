using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý nhân viên bán hàng vi phạm chế tài — port 1:1 HRSalesManViolateController.cs — HR_SalesManViolate.
/// </summary>
[Authorize]
public class HRSalesManViolateController(IHRSalesManViolateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] HRSalesManViolateSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new HRSalesManViolateCreateReq
        {
            ViolateTypeId = HRSalesManViolateConst.ViolateType.TamThoi,
            ViolateDateStart = DateTime.Today,
            ViolateDateEnd = DateTime.Today.AddMonths(1)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HRSalesManViolateCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã ghi nhận vi phạm lần {created.ViolateNumber} cho NV {created.SMHyundaiCode}.";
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
        return View(new HRSalesManViolateUpdateReq
        {
            ViolateDateStart = e.ViolateDateStart,
            ViolateDateEnd = e.ViolateDateEnd,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HRSalesManViolateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.SMCode, e.ViolateNumber, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật vi phạm {e.SMCode} lần {e.ViolateNumber}.";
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
    public async Task<IActionResult> Export([FromQuery] HRSalesManViolateSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"HR_SalesManViolate_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
