using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Kế hoạch kinh doanh năm — port 1:1 BPLBusinessPlanController.cs — BPL_BusinessPlan (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class BplBusinessPlanController(IBplBusinessPlanService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] BplBusinessPlanSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new BplBusinessPlanCreateReq
        {
            BusinessPlanCode = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            YearPlan = DateTime.Today.Year.ToString(),
            Details = [new BplBusinessPlanDtlInputItem { ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", Ord_QtyM1 = 10, Ord_QtyM2 = 10, Ord_QtyM3 = 10 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BplBusinessPlanCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo kế hoạch kinh doanh {created.BusinessPlanCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new BplBusinessPlanDtlInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.PlanId = e.Id;
        ViewBag.BusinessPlanCode = e.BusinessPlanCode;
        return View(new BplBusinessPlanCreateReq
        {
            BusinessPlanCode = e.BusinessPlanCode,
            DealerCode = e.DealerCode,
            DealerName = e.DealerName,
            YearPlan = e.YearPlan,
            AreaNameDealer = e.AreaNameDealer,
            HTCStaffInCharge = e.HTCStaffInCharge,
            Details = e.Details.Select(d => new BplBusinessPlanDtlInputItem
            {
                ModelCode = d.ModelCode,
                ModelName = d.ModelName,
                Rtl_TotalQtyDeal = d.Rtl_TotalQtyDeal,
                Ord_QtyM1 = d.Ord_QtyM1, Ord_QtyM2 = d.Ord_QtyM2, Ord_QtyM3 = d.Ord_QtyM3,
                Ord_QtyM4 = d.Ord_QtyM4, Ord_QtyM5 = d.Ord_QtyM5, Ord_QtyM6 = d.Ord_QtyM6,
                Ord_QtyM7 = d.Ord_QtyM7, Ord_QtyM8 = d.Ord_QtyM8, Ord_QtyM9 = d.Ord_QtyM9,
                Ord_QtyM10 = d.Ord_QtyM10, Ord_QtyM11 = d.Ord_QtyM11, Ord_QtyM12 = d.Ord_QtyM12,
                BO_TotalQtyBO = d.BO_TotalQtyBO
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BplBusinessPlanCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode)).ToList();
        try
        {
            await service.UpdateDLAsync(existing.BusinessPlanCode, new BplBusinessPlanUpdateReq
            {
                DealerName = model.DealerName,
                AreaNameDealer = model.AreaNameDealer,
                HTCStaffInCharge = model.HTCStaffInCharge,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật kế hoạch {existing.BusinessPlanCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PlanId = id;
            ViewBag.BusinessPlanCode = existing.BusinessPlanCode;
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
    public async Task<IActionResult> Approve1HQ(int id, string businessPlanCode, int timesPlan = 1)
    {
        try { await service.Approve1HQAsync(businessPlanCode, timesPlan, CurrentUser); TempData["Success"] = $"Đã duyệt C1 kế hoạch {businessPlanCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string businessPlanCode)
    {
        try { await service.Approve2HQAsync(businessPlanCode, CurrentUser); TempData["Success"] = $"Đã duyệt C2 kế hoạch {businessPlanCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UnApproveHQ(int id, string businessPlanCode)
    {
        try { await service.UnApproveHQAsync(businessPlanCode, CurrentUser); TempData["Success"] = $"Đã hủy duyệt kế hoạch {businessPlanCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string businessPlanCode)
    {
        try
        {
            await service.DeleteDLAsync(businessPlanCode, CurrentUser);
            TempData["Success"] = $"Đã xóa kế hoạch {businessPlanCode}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] BplBusinessPlanSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BPL_BusinessPlan_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
