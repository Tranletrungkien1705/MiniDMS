using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Kế hoạch đặt hàng sản xuất MMS — port 1:1 MMSMnfPlOrderController.cs — MMS_MnfPl_Order.
/// </summary>
[Authorize]
public class MMSMnfPlOrderController(IMMSMnfPlOrderService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MMSMnfPlOrderSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new MMSMnfPlOrderCreateReq
        {
            OrderNo = await service.GetSeqAsync(),
            OrdCategoryType = "MTO",
            OrdType = MMSMnfPlOrderConst.OrdTypeConst.Monthly,
            OrdMonth = DateTime.Today.ToString("yyyy-MM"),
            Details = [new MMSMnfPlOrderSpecInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6", QtyOrdMonthN0 = 10, QtyMonthN0 = 10 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MMSMnfPlOrderCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo kế hoạch đặt hàng SX {created.OrderNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new MMSMnfPlOrderSpecInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.OrderId = e.Id;
        ViewBag.OrderNo = e.OrderNo;
        return View(new MMSMnfPlOrderUpdateReq
        {
            OrdType = e.OrdType,
            OrdMonth = e.OrdMonth,
            Remark = e.Remark,
            Details = e.Details.Select(d => new MMSMnfPlOrderSpecInput
            {
                ModelCode = d.ModelCode,
                ModelName = d.ModelName,
                SpecCode = d.SpecCode,
                SpecDescription = d.SpecDescription,
                ColorCode = d.ColorCode,
                VIN_Color_Vn_Combined = d.VIN_Color_Vn_Combined,
                QtyOrdMonthN0 = d.QtyOrdMonthN0,
                QtyDeliveryMonthN0 = d.QtyDeliveryMonthN0,
                QtyMonthN0 = d.QtyMonthN0,
                QtyMonthN1 = d.QtyMonthN1,
                QtyMonthN2 = d.QtyMonthN2,
                QtyMonthN3 = d.QtyMonthN3
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MMSMnfPlOrderUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        if (model.Details.Count == 0) model.Details = null;
        try
        {
            await service.UpdateHQAsync(e.OrderNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật kế hoạch SX {e.OrderNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.OrderId = id;
            ViewBag.OrderNo = e.OrderNo;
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
    public async Task<IActionResult> Approve(int id, string orderNo)
    {
        try { await service.ApproveHQAsync(orderNo, CurrentUser); TempData["Success"] = $"Đã duyệt đơn hàng SX {orderNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string orderNo)
    {
        try
        {
            await service.DeleteHQAsync(orderNo, CurrentUser);
            TempData["Success"] = $"Đã xóa đơn hàng SX {orderNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MMSMnfPlOrderSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MMS_MnfPl_Order_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
