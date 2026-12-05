using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Biên bản hủy hợp đồng đại lý — port 1:1 DlrCtrCancelMinutesController.cs — DMS40_DlrCtr_CancelMinutes.
/// </summary>
[Authorize]
public class DlrCtrCancelMinutesController(IDlrCtrCancelMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrCtrCancelMinutesSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlrCtrCancelMinutesCreateReq
        {
            CancelMinutesNo = seq,
            DlrCtrNo = "HD-VS058-2026-001",
            DealerCode = "VS058"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrCtrCancelMinutesCreateReq model)
    {
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên bản hủy {created.CancelMinutesNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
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
    public async Task<IActionResult> ApproveDL(int id, string cancelMinutesNo, string fileName)
    {
        try { await service.ApproveDLAsync(cancelMinutesNo, fileName, CurrentUser); TempData["Success"] = $"ĐL đã ký BB hủy {cancelMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1HQ(int id, string cancelMinutesNo)
    {
        try { await service.Approve1HQAsync(cancelMinutesNo, CurrentUser); TempData["Success"] = $"HTC đã duyệt C1 BB {cancelMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string cancelMinutesNo, string fileName)
    {
        try { await service.Approve2HQAsync(cancelMinutesNo, fileName, CurrentUser); TempData["Success"] = $"HTC đã ký C2 hoàn tất BB {cancelMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDL(int id, string cancelMinutesNo)
    {
        try { await service.CancelDLAsync(cancelMinutesNo, CurrentUser); TempData["Success"] = $"ĐL đã hủy BB {cancelMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string cancelMinutesNo)
    {
        try { await service.RejectHQAsync(cancelMinutesNo, CurrentUser); TempData["Success"] = $"HTC đã từ chối BB {cancelMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string cancelMinutesNo)
    {
        try { await service.DeleteDLAsync(cancelMinutesNo, CurrentUser); TempData["Success"] = $"Đã xóa BB hủy {cancelMinutesNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrCtrCancelMinutesSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DMS40_DlrCtr_CancelMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
