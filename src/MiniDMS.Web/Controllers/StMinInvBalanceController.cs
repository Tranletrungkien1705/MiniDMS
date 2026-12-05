using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Định mức tồn kho tối thiểu đại lý — port 1:1 StMinInvBalanceController.cs — St_MinInvBalance.
/// </summary>
[Authorize]
public class StMinInvBalanceController(IStMinInvBalanceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StMinInvBalanceSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Report()
    {
        return View(await service.GetReportAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new StMinInvBalanceCreateReq
        {
            StMinInvNo = await service.GetSeqAsync(),
            TotalQty = 5,
            FlagAllDealer = "0",
            Specs = [new StMinInvBalanceSpecInput { SpecCode = "BN7I-STD-01", MCS_ModelCode = "BN7I-CKD", MCS_SpecDescription = "Accent 1.5 AT" }],
            Dealers = [new StMinInvBalanceDealerInput { DealerCode = "VS058", MD_DealerName = "Hyundai Đông Đô" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StMinInvBalanceCreateReq model)
    {
        model.Specs = (model.Specs ?? []).Where(s => !string.IsNullOrWhiteSpace(s.SpecCode)).ToList();
        model.Dealers = (model.Dealers ?? []).Where(d => !string.IsNullOrWhiteSpace(d.DealerCode)).ToList();
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo định mức tồn tối thiểu '{created.StMinInvNo}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Specs.Count == 0) model.Specs.Add(new StMinInvBalanceSpecInput());
            if (model.Dealers.Count == 0) model.Dealers.Add(new StMinInvBalanceDealerInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new StMinInvBalanceUpdateReq
        {
            FlagAllDealer = e.FlagAllDealer,
            Remark = e.Remark,
            Dealers = e.Dealers.Select(d => new StMinInvBalanceDealerInput
            {
                DealerCode = d.DealerCode,
                MD_DealerName = d.MD_DealerName
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StMinInvBalanceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.Dealers = (model.Dealers ?? []).Where(d => !string.IsNullOrWhiteSpace(d.DealerCode)).ToList();
        try
        {
            await service.UpdateAsync(e.StMinInvNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật định mức '{e.StMinInvNo}'.";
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
    public async Task<IActionResult> Delete(int id, string stMinInvNo)
    {
        try
        {
            await service.DeleteAsync(stMinInvNo, CurrentUser);
            TempData["Success"] = $"Đã ngừng hoạt động định mức '{stMinInvNo}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StMinInvBalanceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"St_MinInvBalance_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
