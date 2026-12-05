using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Danh mục phương thức thanh toán hợp đồng — port 1:1 DlrCtrPaymentTypeController.cs — DlrCtr_PaymentType.
/// </summary>
[Authorize]
public class DlrCtrPaymentTypeController(IDlrCtrPaymentTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrCtrPaymentTypeSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new DlrCtrPaymentTypeCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrCtrPaymentTypeCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã thêm PTTT '{created.DCPType}'.";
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
        return View(new DlrCtrPaymentTypeUpdateReq
        {
            DCPTypeName = e.DCPTypeName,
            FlagActive = e.FlagActive,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrCtrPaymentTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.DCPType, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật PTTT '{e.DCPType}'.";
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
    public async Task<IActionResult> Delete(int id, string dcpType)
    {
        try
        {
            await service.DeleteAsync(dcpType, CurrentUser);
            TempData["Success"] = $"Đã xóa PTTT '{dcpType}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrCtrPaymentTypeSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DlrCtr_PaymentType_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
