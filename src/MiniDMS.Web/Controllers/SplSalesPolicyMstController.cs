using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Chính sách bán hàng — port 1:1 SPLSalesPolicyMstController.cs — SPL_SalesPolicyMst (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class SplSalesPolicyMstController(ISplSalesPolicyMstService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] SplSalesPolicySearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new SplSalesPolicyCreateReq
        {
            SPSRCode = seq,
            SPNo = $"QD-{DateTime.Now:MM}/2026/HTV",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddMonths(1),
            SPSRType = SplSalesPolicyConst.PolicyType.Moi,
            FormBusinessSupportCode = "HTBL",
            Details = [new SplSalesPolicyDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT", AmountSupport = 10_000_000m, YearOfManufacture = "2026" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SplSalesPolicyCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        model.DealerDetails = (model.DealerDetails ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode) && !string.IsNullOrWhiteSpace(d.DealerCode)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo chính sách {created.SPSRCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new SplSalesPolicyDetailInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.PolicyId = e.Id;
        ViewBag.SPSRCode = e.SPSRCode;
        return View(new SplSalesPolicyCreateReq
        {
            SPSRCode = e.SPSRCode,
            SPNo = e.SPNo,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            SPSRType = e.SPSRType,
            FormBusinessSupportCode = e.FormBusinessSupportCode,
            SPSRRoot = e.SPSRRoot,
            Remark = e.Remark,
            Details = e.Details.Select(d => new SplSalesPolicyDetailInputItem
            {
                ModelCode = d.ModelCode,
                SpecCode = d.SpecCode,
                SpecDescription = d.SpecDescription,
                AmountSupport = d.AmountSupport,
                YearOfManufacture = d.YearOfManufacture,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SplSalesPolicyCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        try
        {
            await service.UpdateHQAsync(existing.SPSRCode, new SplSalesPolicyUpdateReq
            {
                SPNo = model.SPNo,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                FormBusinessSupportCode = model.FormBusinessSupportCode,
                Remark = model.Remark,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật chính sách {existing.SPSRCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PolicyId = id;
            ViewBag.SPSRCode = existing.SPSRCode;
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
    public async Task<IActionResult> UpdateStatusHQ(int id, string spsrCode, string flagMstValid)
    {
        try
        {
            await service.UpdateStatusHQAsync(spsrCode, flagMstValid, CurrentUser);
            TempData["Success"] = $"Đã cập nhật trạng thái hiệu lực chính sách {spsrCode}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string spsrCode)
    {
        try
        {
            await service.DeleteHQAsync(spsrCode, CurrentUser);
            TempData["Success"] = $"Đã xóa chính sách {spsrCode}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] SplSalesPolicySearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"SPL_SalesPolicyMst_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
