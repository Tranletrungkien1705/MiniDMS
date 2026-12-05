using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Kế hoạch đặt hàng dự kiến — port 1:1 PlanEstimateOrderController.cs — Plan_EstimateOrder (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class PlanEstimateOrderController(IPlanEstimateOrderService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PlanEstimateOrderSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new PlanEstimateOrderCreateReq
        {
            PLEOrdNo = seq,
            DealerCode = "VS058",
            MonthEstimate = DateTime.Today.ToString("yyyy-MM"),
            BusinessPlanCode = "BPL-2026-VS058",
            Details = [new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", MCS_SpecDescription = "Accent 1.5 AT", QtyInStock = 2, QtyEOrdN1 = 10, QtyESellCusN0 = 8, QtyESellCusN1 = 10 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PlanEstimateOrderCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo kế hoạch {created.PLEOrdNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PlanEstimateOrderDetailInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.OrderId = e.Id;
        ViewBag.PLEOrdNo = e.PLEOrdNo;
        ViewBag.PLEOrdStatus = e.PLEOrdStatus;
        return View(new PlanEstimateOrderCreateReq
        {
            PLEOrdNo = e.PLEOrdNo,
            DealerCode = e.DealerCode,
            MonthEstimate = e.MonthEstimate,
            BusinessPlanCode = e.BusinessPlanCode,
            Remark = e.Remark,
            Details = e.Details.Select(d => new PlanEstimateOrderDetailInputItem
            {
                ModelCode = d.ModelCode,
                SpecCode = d.SpecCode,
                MCS_SpecDescription = d.MCS_SpecDescription,
                QtySellCustomer = d.QtySellCustomer,
                QtyInStock = d.QtyInStock,
                QtyOnWay = d.QtyOnWay,
                QtyEOrdN1 = d.QtyEOrdN1,
                QtyESellCusN0 = d.QtyESellCusN0,
                QtyESellCusN1 = d.QtyESellCusN1,
                QtyESellCusN2 = d.QtyESellCusN2,
                QtyESellCusN3 = d.QtyESellCusN3
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PlanEstimateOrderCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            await service.UpdateDLAsync(existing.PLEOrdNo, new PlanEstimateOrderUpdateReq
            {
                MonthEstimate = model.MonthEstimate,
                BusinessPlanCode = model.BusinessPlanCode,
                Remark = model.Remark,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật kế hoạch {existing.PLEOrdNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.OrderId = id;
            ViewBag.PLEOrdNo = existing.PLEOrdNo;
            ViewBag.PLEOrdStatus = existing.PLEOrdStatus;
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
    public async Task<IActionResult> Approve1HQ(int id, string pleOrdNo)
    {
        try
        {
            await service.Approve1HQAsync(pleOrdNo, null, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 1 kế hoạch {pleOrdNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string pleOrdNo)
    {
        try
        {
            await service.Approve2HQAsync(pleOrdNo, null, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 2 kế hoạch {pleOrdNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(int id, string pleOrdNo)
    {
        try
        {
            await service.CancelHQAsync(pleOrdNo, null, CurrentUser);
            TempData["Success"] = $"Đã hủy kế hoạch {pleOrdNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string pleOrdNo)
    {
        try
        {
            await service.DeleteDLAsync(pleOrdNo, CurrentUser);
            TempData["Success"] = $"Đã xóa kế hoạch {pleOrdNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PlanEstimateOrderSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Plan_EstimateOrder_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
