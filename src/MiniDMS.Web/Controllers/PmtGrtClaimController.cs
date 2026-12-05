using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Công văn đòi thanh toán bảo lãnh — port 1:1 PmtGrtClaimController.cs — Pmt_GrtClaim.
/// </summary>
[Authorize]
public class PmtGrtClaimController(IPmtGrtClaimService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtGrtClaimSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new PmtGrtClaimCreateReq
        {
            GrtClaimNo = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            Details = [new PmtGrtClaimDtlInput { CarId = "2605C64656BN7I-CKD", BankGuaranteeNo = "BL-TCB-2026-002", PMGBankCode = "TCB", BankCodeMonitor = "TCB" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtGrtClaimCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo công văn bảo lãnh {created.GrtClaimNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtGrtClaimDtlInput());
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
    public async Task<IActionResult> Approve(int id, string grtClaimNo, string? fileSigned)
    {
        try { await service.ApproveAndSignHQAsync(grtClaimNo, fileSigned, CurrentUser); TempData["Success"] = $"Đã duyệt/ký CV {grtClaimNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string grtClaimNo)
    {
        try { await service.CancelHQAsync(grtClaimNo, CurrentUser); TempData["Success"] = $"Đã hủy CV {grtClaimNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string grtClaimNo)
    {
        try { await service.RejectHQAsync(grtClaimNo, CurrentUser); TempData["Success"] = $"Đã từ chối CV {grtClaimNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string grtClaimNo)
    {
        try { await service.DeleteHQAsync(grtClaimNo, CurrentUser); TempData["Success"] = $"Đã xóa CV {grtClaimNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtGrtClaimSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_GrtClaim_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
