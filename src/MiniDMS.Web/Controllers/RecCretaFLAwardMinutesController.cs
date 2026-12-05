using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Biên bản đối soát trao thưởng Creta FL — port 1:1 RecCretaFLAwardMinutesController.cs — Rec_CretaFLAwardMinutes.
/// </summary>
[Authorize]
public class RecCretaFLAwardMinutesController(IRecCretaFLAwardMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RecCretaFLAwardMinutesSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new RecCretaFLAwardMinutesCreateReq
        {
            CretaFLAwardMinutesNo = await service.GetSeqAsync(),
            DealerCode = "VS058",
            DealerName = "Hyundai Phạm Văn Đồng",
            Details = [new RecCretaFLAwardMinutesDtlInput { RefNo = "REF-CRFL-01", MemberCode = "MB-01", LicensePlate = "30A-12345", PointType = "CRETAFL", PointsBeforeVAT = 1000m, VAT = 10m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecCretaFLAwardMinutesCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên bản Creta FL '{created.CretaFLAwardMinutesNo}'.";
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
        return View(new RecCretaFLAwardMinutesUpdateReq
        {
            DealerName = e.DealerName,
            Details = e.Details.Select(d => new RecCretaFLAwardMinutesDtlInput
            {
                DealerCode = d.DealerCode, TransactionDate = d.TransactionDate, MemberCode = d.MemberCode,
                LicensePlate = d.LicensePlate, PointType = d.PointType, RefNo = d.RefNo,
                PointsBeforeVAT = d.PointsBeforeVAT, VAT = d.VAT, Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecCretaFLAwardMinutesUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.CretaFLAwardMinutesNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.CretaFLAwardMinutesNo}'.";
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
    public async Task<IActionResult> Finish(int id, string no, string fileName = "creta_signed.pdf")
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
    public async Task<IActionResult> Export([FromQuery] RecCretaFLAwardMinutesSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Rec_CretaFLAwardMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
