using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Yêu cầu vận tải nội bộ — port 1:1 StoTranspReqNBController.cs — Sto_TranspReq (STORAGEREARRANGE).
/// </summary>
[Authorize]
public class StoTranspReqNBController(IStoTranspReqNBService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoTranspReqNBSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new StoTranspReqNBCreateReq
        {
            TranspReqNo = await service.GetSeqAsync(),
            DealerCode = "HTCVN",
            FDealerCode = "HTCVN",
            TransporterCode = "VT-THANG-LONG",
            Details = [new StoTranspReqNBDtlInput { ExpectedStartDate = DateTime.Today, ExpectedEndDate = DateTime.Today.AddDays(2) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoTranspReqNBCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN) || !string.IsNullOrWhiteSpace(d.RefOrdNo)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo YCVT nội bộ {created.TranspReqNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoTranspReqNBDtlInput());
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
    public async Task<IActionResult> Approve(int id, string transpReqNo)
    {
        try { await service.ApproveHQAsync(transpReqNo, CurrentUser); TempData["Success"] = $"Đã duyệt YCVT nội bộ {transpReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string transpReqNo)
    {
        try { await service.RejectHQAsync(transpReqNo, CurrentUser); TempData["Success"] = $"Đã từ chối YCVT nội bộ {transpReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string transpReqNo, string vin)
    {
        try
        {
            await service.DeleteDtlHQAsync(transpReqNo, vin, CurrentUser);
            TempData["Success"] = $"Đã xóa VIN {vin} khỏi YCVT nội bộ {transpReqNo}.";
            var remain = await service.GetByTranspReqNoAsync(transpReqNo);
            return remain == null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoTranspReqNBSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReqNB_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
