using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Kế hoạch đặt hàng HTMV — port 1:1 OrdOrderPlanHTMVController.cs — Ord_OrderPlan_HTMV.
/// </summary>
[Authorize]
public class OrdOrderPlanHTMVController(IOrdOrderPlanHTMVService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] OrdOrderPlanHTMVSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new OrdOrderPlanHTMVCreateReq
        {
            OrderPlanNo = $"OP-HTMV-{DateTime.Now:yyMMddHHmm}",
            PeriodDate = DateTime.Today,
            FlagIsMonth = CarVinConst.Flag.Active,
            Details = [new OrdOrderPlanHTMVDetailInput { SpecCode = "BN7I-STD-01", ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", QtySalesOrderPlan = 10, QtySalesOrder = 10, QtyHTMVApp = 10 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdOrderPlanHTMVCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo kế hoạch đặt hàng HTMV {created.OrderPlanNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new OrdOrderPlanHTMVDetailInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.PlanId = e.Id;
        ViewBag.OrderPlanNo = e.OrderPlanNo;
        return View(new OrdOrderPlanHTMVUpdateReq
        {
            PeriodDate = e.PeriodDate,
            FlagIsMonth = e.FlagIsMonth,
            Details = e.Details.Select(d => new OrdOrderPlanHTMVDetailInput
            {
                SpecCode = d.SpecCode,
                ModelCode = d.ModelCode,
                ModelName = d.ModelName,
                SpecDescription = d.SpecDescription,
                QtyBOApp = d.QtyBOApp,
                QtySalesOrderP = d.QtySalesOrderP,
                QtyStock = d.QtyStock,
                QtyBOHTMV = d.QtyBOHTMV,
                QtyStockDealer = d.QtyStockDealer,
                QtySalesOrderPlan = d.QtySalesOrderPlan,
                QtySalesOrder = d.QtySalesOrder,
                QtyHTMVApp = d.QtyHTMVApp
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdOrderPlanHTMVUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        if (model.Details != null)
            model.Details = model.Details.Where(d => !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            await service.UpdateHQAsync(e.OrderPlanNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật kế hoạch {e.OrderPlanNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PlanId = id;
            ViewBag.OrderPlanNo = e.OrderPlanNo;
            if (model.Details == null || model.Details.Count == 0) model.Details = [new OrdOrderPlanHTMVDetailInput()];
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
    public async Task<IActionResult> Delete(int id, string orderPlanNo)
    {
        try { await service.DeleteHQAsync(orderPlanNo, CurrentUser); TempData["Success"] = $"Đã xóa kế hoạch {orderPlanNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] OrdOrderPlanHTMVSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Ord_OrderPlan_HTMV_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
