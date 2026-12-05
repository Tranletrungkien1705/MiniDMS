using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Biên bản đại lý xác nhận trao thưởng TVBH — port 1:1 RecDLConfirmTVBHAwardMinutesController.cs — Rec_DLConfirmTVBHAwardMinutes.
/// </summary>
[Authorize]
public class RecDLConfirmTVBHAwardMinutesController(IRecDLConfirmTVBHAwardMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RecDLConfirmTVBHAwardMinutesSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new RecDLConfirmTVBHCreateReq
        {
            DLConfirmTVBHAwardMinutesNo = await service.GetSeqAsync(),
            DealerCode = "VS058",
            DealerName = "Hyundai Phạm Văn Đồng",
            Details = [new RecDLConfirmTVBHDtlInput { VIN = "RLH00000000000001", OficialDisNumber = "CV-2026-01", SMCode = "SM-001", SMName = "Nguyễn Văn A", SupportCosts = 2_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecDLConfirmTVBHCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên bản '{created.DLConfirmTVBHAwardMinutesNo}'.";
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
        return View(new RecDLConfirmTVBHUpdateReq
        {
            DealerName = e.DealerName,
            Details = e.Details.Select(d => new RecDLConfirmTVBHDtlInput
            {
                VIN = d.VIN, DealerCode = d.DealerCode, OficialDisNumber = d.OficialDisNumber,
                SMCode = d.SMCode, SMName = d.SMName, SupportCosts = d.SupportCosts,
                SMPhoneNo = d.SMPhoneNo, IdentityCardNo = d.IdentityCardNo, Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecDLConfirmTVBHUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.DLConfirmTVBHAwardMinutesNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.DLConfirmTVBHAwardMinutesNo}'.";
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
    public async Task<IActionResult> Finish(int id, string no, string fileName = "dltvbh_signed.pdf")
    {
        try { await service.DLESignDLAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký hoàn thành."; }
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
    public async Task<IActionResult> Export([FromQuery] RecDLConfirmTVBHAwardMinutesSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Rec_DLConfirmTVBHAwardMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
