using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Đơn đặt hàng xe gốc — port 1:1 OrdSalesOrderRootController.cs — DMS40_Ord_SalesOrderRoot (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class OrdSalesOrderRootController(IOrdSalesOrderRootService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] OrdSalesOrderRootSearchFilter filter)
    {
        try
        {
            var result = await service.SearchAsync(filter);
            ViewBag.Filter = filter;
            return View(result);
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Filter = filter;
            return View(new PagedResult<OrdSalesOrderRoot>([], 0, 0, 50));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(string soType = "U")
    {
        var seqNo = await service.GetSeqForOrdSalesOrderRootAsync(soType);
        return View(new OrdSalesOrderRootCreateReq
        {
            SORCode = seqNo,
            SOType = soType.Equals("P", StringComparison.OrdinalIgnoreCase) ? "P" : "U",
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương (VS058)",
            SPCode = "CSC",
            MonthOrder = DateTime.Now.ToString("yyyy-MM"),
            OrderDate = DateTime.Today,
            Details = [new OrdSalesOrderRootDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", UnitPriceInit = 515_000_000m, RequestedQuantity = 1 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrdSalesOrderRootCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SpecCode) || !string.IsNullOrWhiteSpace(d.ModelCode)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đơn đặt hàng {created.SORCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new OrdSalesOrderRootDetailInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.OrderId = entity.Id;
        ViewBag.SORCode = entity.SORCode;
        ViewBag.SORStatus = entity.SORStatus;
        return View(new OrdSalesOrderRootCreateReq
        {
            SORCode = entity.SORCode,
            SOType = entity.SOType,
            DealerCode = entity.DealerCode,
            SPCode = entity.SPCode,
            MonthOrder = entity.MonthOrder,
            OrderDate = entity.OrderDate,
            AreaCode = entity.AreaCode,
            AreaName = entity.AreaName,
            HTCStaffInCharge = entity.HTCStaffInCharge,
            DealerName = entity.DealerName,
            ContactName = entity.ContactName,
            CompanyName = entity.CompanyName,
            PhoneNo = entity.PhoneNo,
            TaxCode = entity.TaxCode,
            CompanyAddress = entity.CompanyAddress,
            Details = entity.Details.Select(d => new OrdSalesOrderRootDetailInputItem
            {
                SpecCode = d.SpecCode,
                ModelCode = d.ModelCode,
                ColorCode = d.ColorCode,
                ModelName = d.ModelName,
                SpecDescription = d.SpecDescription,
                Color_Int_Ext_VN = d.Color_Int_Ext_VN,
                QuotaCode = d.QuotaCode,
                UnitPriceInit = d.UnitPriceInit,
                RequestedQuantity = d.RequestedQuantity,
                QtyMonthCalculationN1 = d.QtyMonthCalculationN1,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrdSalesOrderRootCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SpecCode) || !string.IsNullOrWhiteSpace(d.ModelCode)).ToList();
        try
        {
            var upd = new OrdSalesOrderRootUpdateReq
            {
                SPCode = model.SPCode,
                MonthOrder = model.MonthOrder,
                AreaCode = model.AreaCode,
                AreaName = model.AreaName,
                HTCStaffInCharge = model.HTCStaffInCharge,
                DealerName = model.DealerName,
                ContactName = model.ContactName,
                CompanyName = model.CompanyName,
                PhoneNo = model.PhoneNo,
                TaxCode = model.TaxCode,
                CompanyAddress = model.CompanyAddress,
                Details = model.Details
            };
            var updated = await service.UpdateDLAsync(existing.SORCode, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật đơn hàng {updated.SORCode}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.OrderId = existing.Id;
            ViewBag.SORCode = existing.SORCode;
            ViewBag.SORStatus = existing.SORStatus;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] OrdSalesOrderRootSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Ord_SalesOrderRoot_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1HQ(int id, string sorCode, OrdSalesOrderRootApproveReq req)
    {
        try
        {
            await service.Approve1HQAsync(sorCode, req, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 1 đơn hàng {sorCode} (P → A).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> FinishHQ(int id, string sorCode)
    {
        try
        {
            await service.FinishHQAsync(sorCode, CurrentUser);
            TempData["Success"] = $"Đã kết thúc đơn hàng {sorCode} (A → F).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel1HQ(int id, string sorCode)
    {
        try
        {
            await service.Cancel1HQAsync(sorCode, CurrentUser);
            TempData["Success"] = $"Đã hủy đơn hàng {sorCode} (P → C).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string sorCode)
    {
        try
        {
            await service.DeleteDLAsync(sorCode, CurrentUser);
            TempData["Success"] = $"Đã xóa đơn hàng {sorCode}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }
}
