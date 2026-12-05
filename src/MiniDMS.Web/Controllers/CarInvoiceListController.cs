using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Bảng kê hóa đơn bán xe — port 1:1 CarInvoiceListController.cs — Car_InvoiceList (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarInvoiceListController(ICarInvoiceListService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarInvoiceListSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CarInvoiceListCreateReq
        {
            InvoiceListCode = seq,
            Details = [new CarInvoiceListDetailInput { CarId = "2605C64655BN7I-CKD", InvoiceNo = "HD-2605-002", InvoiceDate = DateTime.Today, InvoiceDealerCode = "VS058" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarInvoiceListCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo bảng kê hóa đơn {created.InvoiceListCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarInvoiceListDetailInput { InvoiceDate = DateTime.Today });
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
    public async Task<IActionResult> Export([FromQuery] CarInvoiceListSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_InvoiceList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet]
    public IActionResult ExportTemplate()
        => File(service.ExportTemplateExcel(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Car_InvoiceList_Template.xlsx");
}
