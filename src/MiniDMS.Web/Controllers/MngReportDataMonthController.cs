using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý dữ liệu báo cáo theo tháng — port 1:1 MngReportDataMonthController.cs — Mng_ReportData_Month.
/// </summary>
[Authorize]
public class MngReportDataMonthController(IMngReportDataMonthService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MngReportDataMonthSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new MngReportDataMonthCreateReq { RptMonth = DateTime.Today.ToString("yyyy-MM") });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MngReportDataMonthCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã lưu dữ liệu tháng '{created.RptMonth}' — {created.RptName}.";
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
        return View(new MngReportDataMonthUpdateReq
        {
            RptName = e.RptName,
            FilePath = e.FilePath,
            FilePathDtl = e.FilePathDtl
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MngReportDataMonthUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(id, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật dữ liệu tháng '{e.RptMonth}'.";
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
        try
        {
            await service.DeleteHQAsync(id, CurrentUser);
            TempData["Success"] = $"Đã xóa bản ghi dữ liệu tháng ID={id}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MngReportDataMonthSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mng_ReportData_Month_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
