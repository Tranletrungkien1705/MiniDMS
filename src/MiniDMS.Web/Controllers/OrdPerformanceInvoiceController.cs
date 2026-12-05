using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Performance Invoice (PI) — port 1:1 OrdPerformanceInvoiceController.cs — Ord_PerformanceInvoice.
/// </summary>
[Authorize]
public class OrdPerformanceInvoiceController(IOrdPerformanceInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] OrdPerformanceInvoiceSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        var ym = DateTime.Now.ToString("yyyy-MM");
        return View(new OrdPerformanceInvoiceCreateReq
        {
            RefNo = $"PI-{DateTime.Now:yyMMddHHmm}",
            OrderMonth = ym,
            ProductionMonth = ym,
            FlagAutoPL = CarVinConst.Flag.Inactive,
            Details = [new OrdPIDetailInput { LCTemp = "LC-2026-01", SpecCode = "BN7I-STD-01", ModelCode = "BN7I-CKD", ColorCode = "PW6", WorkOrderNo = "WO-001", PortCode = "HPH", PlantCode = "HTMV", Quantity = 5 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdPerformanceInvoiceCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.WorkOrderNo)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo PI {created.RefNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new OrdPIDetailInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.PiId = e.Id;
        ViewBag.RefNo = e.RefNo;
        return View(new OrdPerformanceInvoiceUpdateReq
        {
            OrderMonth = e.OrderMonth,
            ProductionMonth = e.ProductionMonth,
            ExpectedMonth = e.ExpectedMonth,
            FlagAutoPL = e.FlagAutoPL,
            Details = e.Details.Select(d => new OrdPIDetailInput
            {
                LCTemp = d.LCTemp,
                SpecCode = d.SpecCode,
                ModelCode = d.ModelCode,
                ColorCode = d.ColorCode,
                WorkOrderNo = d.WorkOrderNo,
                PortCode = d.PortCode,
                PlantCode = d.PlantCode,
                Quantity = d.Quantity,
                ContractNo = d.ContractNo
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdPerformanceInvoiceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        if (model.Details != null)
            model.Details = model.Details.Where(d => !string.IsNullOrWhiteSpace(d.WorkOrderNo)).ToList();
        try
        {
            await service.UpdateHQAsync(e.RefNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật PI {e.RefNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PiId = id;
            ViewBag.RefNo = e.RefNo;
            if (model.Details == null || model.Details.Count == 0) model.Details = [new OrdPIDetailInput()];
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string refNo, string workOrderNo, string specCode, string colorCode)
    {
        try { await service.DeleteDtlHQAsync(refNo, workOrderNo, specCode, colorCode, CurrentUser); TempData["Success"] = $"Đã xóa chi tiết {workOrderNo}/{specCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string refNo)
    {
        try { await service.DeleteHQAsync(refNo, CurrentUser); TempData["Success"] = $"Đã xóa PI {refNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] OrdPerformanceInvoiceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Ord_PerformanceInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
