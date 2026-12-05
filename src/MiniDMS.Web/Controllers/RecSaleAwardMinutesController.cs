using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Biên bản trao thưởng bán hàng — port 1:1 RecSaleAwardMinutesController.cs — Rec_SaleAwardMinutes.
/// </summary>
[Authorize]
public class RecSaleAwardMinutesController(IRecSaleAwardMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RecSaleAwardMinutesSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new RecSaleAwardMinutesCreateReq
        {
            SaleAwardMinutesNo = await service.GetSeqAsync(),
            DealerCode = "VS058",
            DealerName = "Hyundai Phạm Văn Đồng",
            Details = [new RecSaleAwardMinutesDtlInput { VIN = "RLH00000000000001", DocumentNo = "CV-THUONG-01", AmountAward = 5_000_000m, ModelCode = "BN7I-CKD" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecSaleAwardMinutesCreateReq model)
    {
        try
        {
            var created = await service.CreateMultiHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên bản '{created.SaleAwardMinutesNo}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new RecSaleAwardMinutesUpdateReq
        {
            DealerName = e.DealerName,
            Details = e.Details.Select(d => new RecSaleAwardMinutesDtlInput
            {
                VIN = d.VIN, DocumentNo = d.DocumentNo, AmountAward = d.AmountAward, Remark = d.Remark,
                CarId = d.CarId, ModelCode = d.ModelCode, ModelName = d.ModelName, SpecCode = d.SpecCode,
                SpecDescription = d.SpecDescription, VINYear = d.VINYear, DeliveryDate = d.DeliveryDate
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecSaleAwardMinutesUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.SaleAwardMinutesNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.SaleAwardMinutesNo}'.";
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
    public async Task<IActionResult> Approve1(int id, string no)
    {
        try { await service.Approve1HQAsync(no, CurrentUser); TempData["Success"] = "Đã duyệt A1."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2(int id, string no)
    {
        try { await service.Approve2HQAsync(no, CurrentUser); TempData["Success"] = "Đã duyệt A2."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Finish(int id, string no, string fileName = "saleaward_signed.pdf")
    {
        try { await service.FinishDLAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký hoàn thành."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string no)
    {
        try { await service.RejectHQAsync(no, CurrentUser); TempData["Success"] = "Đã từ chối."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string no)
    {
        try { await service.CancelHQAsync(no, CurrentUser); TempData["Success"] = "Đã hủy."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] RecSaleAwardMinutesSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Rec_SaleAwardMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
