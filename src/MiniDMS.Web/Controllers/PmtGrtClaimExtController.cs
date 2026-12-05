using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Công văn gia hạn bảo lãnh — port 1:1 PmtGrtClaimExtController.cs — Pmt_GrtClaimExt.
/// </summary>
[Authorize]
public class PmtGrtClaimExtController(IPmtGrtClaimExtService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtGrtClaimExtSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new PmtGrtClaimExtCreateReq
        {
            GrtClaimExtNo = seq,
            DealerCode = "VS058",
            MD_DealerName = "Hyundai Bình Dương",
            NumberOfGuaranteeExt = 30,
            Details = [new PmtGrtClaimExtDtlInput { CarId = "2605C64656BN7I-CKD", GuaranteeNo = "BL-2026-001", GrtBankCode = "TCB" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtGrtClaimExtCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.SaveHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo công văn gia hạn {created.GrtClaimExtNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtGrtClaimExtDtlInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.ClaimExtId = e.Id;
        ViewBag.GrtClaimExtNo = e.GrtClaimExtNo;
        return View(new PmtGrtClaimExtUpdateReq
        {
            MD_DealerName = e.MD_DealerName,
            NumberOfGuaranteeExt = e.NumberOfGuaranteeExt,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtGrtClaimExtUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.GrtClaimExtNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật công văn gia hạn {e.GrtClaimExtNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.ClaimExtId = id;
            ViewBag.GrtClaimExtNo = e.GrtClaimExtNo;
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
    public async Task<IActionResult> Approve(int id, string grtClaimExtNo, string? fileSigned)
    {
        try { await service.ApproveHQAsync(grtClaimExtNo, fileSigned, CurrentUser); TempData["Success"] = $"Đã duyệt/ký gia hạn {grtClaimExtNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string grtClaimExtNo)
    {
        try { await service.CancelHQAsync(grtClaimExtNo, CurrentUser); TempData["Success"] = $"Đã hủy công văn gia hạn {grtClaimExtNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string grtClaimExtNo)
    {
        try { await service.DeleteHQAsync(grtClaimExtNo, CurrentUser); TempData["Success"] = $"Đã xóa công văn gia hạn {grtClaimExtNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtGrtClaimExtSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_GrtClaimExt_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
