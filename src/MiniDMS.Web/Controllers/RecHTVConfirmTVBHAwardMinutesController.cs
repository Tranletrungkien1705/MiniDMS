using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Biên bản HTV xác nhận trao thưởng TVBH — port 1:1 RecHTVConfirmTVBHAwardMinutesController.cs — Rec_HTVConfirmTVBHAwardMinutes.
/// </summary>
[Authorize]
public class RecHTVConfirmTVBHAwardMinutesController(IRecHTVConfirmTVBHAwardMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RecHTVConfirmTVBHAwardMinutesSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new RecHTVConfirmTVBHCreateReq
        {
            HTVConfirmTVBHAwardMinutesNo = await service.GetSeqAsync(),
            Details = [new RecHTVConfirmTVBHDtlInput { DealerCode = "VS058", DealerName = "Hyundai Phạm Văn Đồng", RefNo = "CV-TVBH-01", TotalAmount = 10_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecHTVConfirmTVBHCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên bản HTV '{created.HTVConfirmTVBHAwardMinutesNo}'.";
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
        return View(new RecHTVConfirmTVBHUpdateReq
        {
            FileName = e.FileName,
            Details = e.Details.Select(d => new RecHTVConfirmTVBHDtlInput
            {
                DealerCode = d.DealerCode, DealerName = d.DealerName, RefNo = d.RefNo, TotalAmount = d.TotalAmount, Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecHTVConfirmTVBHUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.HTVConfirmTVBHAwardMinutesNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.HTVConfirmTVBHAwardMinutesNo}'.";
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
    public async Task<IActionResult> Finish(int id, string no, string fileName = "htvtvbh_signed.pdf")
    {
        try { await service.HTVESignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký HTV hoàn thành."; }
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
    public async Task<IActionResult> Export([FromQuery] RecHTVConfirmTVBHAwardMinutesSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Rec_HTVConfirmTVBHAwardMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
