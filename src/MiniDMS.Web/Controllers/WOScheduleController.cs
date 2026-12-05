using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Kế hoạch sản xuất Work Order — port 1:1 WOScheduleController.cs — WO_Schedule.
/// </summary>
[Authorize]
public class WOScheduleController(IWOScheduleService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] WOScheduleSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new WOScheduleCreateReq
        {
            CreatedDate = DateTime.Today.ToString("yyyy-MM-dd"),
            Details =
            [
                new WOScheduleDetailInput
                {
                    WorkOrderNo = $"WO-{DateTime.Today:yyyyMMdd}-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "PW6/BLK",
                    QtyOrder = 50,
                    QtyProduct = 20,
                    QtyRemain = 30,
                    QtyCFOrder = 50,
                    PlanDates = [new WOSchedulePlanDateInput { PlanDate = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"), QtyPlan = 20 }]
                }
            ]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WOScheduleCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.WorkOrderNo) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        foreach (var d in model.Details)
        {
            if (d.PlanDates == null || d.PlanDates.Count == 0)
                d.PlanDates = [new WOSchedulePlanDateInput { PlanDate = model.CreatedDate, QtyPlan = d.QtyOrder }];
        }
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo kế hoạch WO ngày '{created.CreatedDate}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new WOScheduleDetailInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new WOScheduleUpdateReq
        {
            FilePath = e.FilePath,
            Remark = e.Remark,
            Details = e.Details.Select(d => new WOScheduleDetailInput
            {
                WorkOrderNo = d.WorkOrderNo,
                ModelCode = d.ModelCode,
                SpecCode = d.SpecCode,
                ColorCode = d.ColorCode,
                QtyOrder = d.QtyOrder,
                QtyProduct = d.QtyProduct,
                QtyRemain = d.QtyRemain,
                QtyCurrProduct = d.QtyCurrProduct,
                QtyCurrEstimate = d.QtyCurrEstimate,
                QtyCurrTotal = d.QtyCurrTotal,
                QtyCFOrder = d.QtyCFOrder,
                QtyRemainOrder = d.QtyRemainOrder,
                PlanDates = e.DetailDates
                    .Where(pd => pd.WorkOrderNo == d.WorkOrderNo && pd.SpecCode == d.SpecCode && pd.ColorCode == d.ColorCode)
                    .Select(pd => new WOSchedulePlanDateInput { PlanDate = pd.PlanDate, QtyPlan = pd.QtyPlan })
                    .ToList()
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WOScheduleUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.WorkOrderNo) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            await service.UpdateHQAsync(e.CreatedDate, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật kế hoạch WO ngày '{e.CreatedDate}'.";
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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string createdDate)
    {
        try
        {
            await service.DeleteHQAsync(createdDate, CurrentUser);
            TempData["Success"] = $"Đã xóa kế hoạch WO ngày '{createdDate}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] WOScheduleSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"WO_Schedule_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
