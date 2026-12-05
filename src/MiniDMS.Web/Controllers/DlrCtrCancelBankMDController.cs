using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Hủy hợp đồng ngân hàng miễn/mở bảo lãnh MĐ — port 1:1 DlrCtrCancelBankMDController.cs — DMS40_DlrCtr_CancelBankMD.
/// </summary>
[Authorize]
public class DlrCtrCancelBankMDController(IDlrCtrCancelBankMDService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrCtrCancelBankMDSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlrCtrCancelBankMDCreateReq
        {
            CancelBankMDNo = seq,
            DealerCode = "VS058",
            DlrCtrNo = "HD-VS058-2026-001",
            BankCodeMD = "TCB",
            MBBankName = "Techcombank"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrCtrCancelBankMDCreateReq model)
    {
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo yêu cầu hủy NHBL {created.CancelBankMDNo}.";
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
    public async Task<IActionResult> Approve(int id, string cancelBankMDNo, string? remarkBank = null)
    {
        try { await service.ApproveHQAsync(cancelBankMDNo, remarkBank, CurrentUser); TempData["Success"] = $"Đã duyệt hoàn thành {cancelBankMDNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string cancelBankMDNo, string? remarkBank = null)
    {
        try { await service.RejectHQAsync(cancelBankMDNo, remarkBank, CurrentUser); TempData["Success"] = $"Đã từ chối {cancelBankMDNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string cancelBankMDNo)
    {
        try { await service.DeleteDLAsync(cancelBankMDNo, CurrentUser); TempData["Success"] = $"Đã xóa {cancelBankMDNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrCtrCancelBankMDSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DMS40_DlrCtr_CancelBankMD_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
