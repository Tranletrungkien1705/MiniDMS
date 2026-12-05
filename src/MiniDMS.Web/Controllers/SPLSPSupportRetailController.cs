using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Hỗ trợ bán lẻ theo chính sách bán hàng — port 1:1 SPLSPSupportRetailController.cs — SPL_SPSupportRetail.
/// </summary>
[Authorize]
public class SPLSPSupportRetailController(ISplSPSupportRetailService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] SplSPSupportRetailSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new SplSPSupportRetailCreateItem
        {
            DateSupport = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
            AmountSupport = 10_000_000m,
            AmountHTCAppr = 10_000_000m
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SplSPSupportRetailCreateItem model)
    {
        try
        {
            var created = await service.CreateHQAsync([model], CurrentUser);
            TempData["Success"] = $"Đã tạo hỗ trợ bán lẻ cho VIN {created[0].VIN}.";
            return RedirectToAction(nameof(Details), new { id = created[0].Id });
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
        ViewBag.ItemId = e.Id;
        ViewBag.SPSRCode = e.SPSRCode;
        ViewBag.VIN = e.VIN;
        return View(new SplSPSupportRetailUpdateItem
        {
            SPSRCode = e.SPSRCode,
            VIN = e.VIN,
            Status = "E",
            AmountSupport = e.AmountSupport,
            AmountHTCAppr = e.AmountHTCAppr,
            DateSupport = e.DateSupport,
            HTCDatePayment = e.HTCDatePayment,
            PRDiscountNo = e.PRDiscountNo,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SplSPSupportRetailUpdateItem model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.SPSRCode = e.SPSRCode;
        model.VIN = e.VIN;
        model.Status = "E";
        try
        {
            await service.UpdateMultiHQAsync([model], CurrentUser);
            TempData["Success"] = $"Đã cập nhật hỗ trợ bán lẻ {e.SPSRCode}/{e.VIN}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.ItemId = id;
            ViewBag.SPSRCode = e.SPSRCode;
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
    public async Task<IActionResult> Delete(int id, string spsrCode, string vin)
    {
        try
        {
            await service.DeleteMultiHQAsync([(spsrCode, vin)], CurrentUser);
            TempData["Success"] = $"Đã xóa hỗ trợ bán lẻ {spsrCode}/{vin}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] SplSPSupportRetailSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"SPL_SPSupportRetail_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
