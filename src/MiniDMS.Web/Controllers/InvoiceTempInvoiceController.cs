using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Mẫu hóa đơn điện tử QInvoice theo Đại lý — port 1:1 InvoiceTempInvoiceController.cs — Invoice_TempInvoice.</summary>
[Authorize]
public class InvoiceTempInvoiceController(IInvoiceTempInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] InvoiceTempInvoiceSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new InvoiceTempInvoiceCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvoiceTempInvoiceCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo mẫu hóa đơn '{created.TInvoiceCode}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new InvoiceTempInvoiceUpdateReq
        {
            TInvoiceName = e.TInvoiceName, MST = e.MST, FormNo = e.FormNo, Sign = e.Sign,
            InvoiceCode = e.InvoiceCode, NNTName = e.NNTName, NNTAddress = e.NNTAddress,
            NNTPhone = e.NNTPhone, NNTEmail = e.NNTEmail, NNTAccNo = e.NNTAccNo,
            NNTBankName = e.NNTBankName, FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InvoiceTempInvoiceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(id, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật mẫu '{e.TInvoiceCode}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try { await service.DeleteAsync(id); TempData["Success"] = "Đã xóa mẫu hóa đơn."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] InvoiceTempInvoiceSearchFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Invoice_TempInvoice.xlsx");
}
