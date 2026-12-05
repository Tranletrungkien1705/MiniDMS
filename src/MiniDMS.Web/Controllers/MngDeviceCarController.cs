using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý thiết bị gắn theo xe — port 1:1 MngDeviceCarController.cs — Mng_Device_Car.
/// </summary>
[Authorize]
public class MngDeviceCarController(IMngDeviceCarService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MngDeviceCarSearchFilter filter)
    {
        try
        {
            ViewBag.Filter = filter;
            return View(await service.SearchHQAsync(filter));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Filter = filter;
            return View(new PagedResult<MiniDMS.Models.Entities.MngDeviceCar>([], 0, filter.PageIndex, filter.PageSize));
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MngDeviceCarCreateReq { DeviceTypeCode = "AVN-GEN5", InputInvoiceDate = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MngDeviceCarCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thiết bị {created.DeviceTypeCode} cho VIN {created.VIN}.";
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
        return View(new MngDeviceCarUpdateItem
        {
            VIN = e.VIN,
            DeviceTypeCode = e.DeviceTypeCode,
            SpecCode = e.SpecCode,
            InputInvoiceNo = e.InputInvoiceNo,
            InputInvoiceDate = e.InputInvoiceDate
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MngDeviceCarUpdateItem model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.VIN = e.VIN;
        model.DeviceTypeCode = e.DeviceTypeCode;
        model.SpecCode = e.SpecCode;
        try
        {
            await service.UpdateMultiHQAsync([model], CurrentUser);
            TempData["Success"] = $"Đã cập nhật hóa đơn thiết bị VIN {e.VIN}.";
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
    public async Task<IActionResult> Export([FromQuery] MngDeviceCarSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mng_Device_Car_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
