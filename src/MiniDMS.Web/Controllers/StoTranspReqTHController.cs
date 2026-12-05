using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Yêu cầu vận tải thu hồi xe — port 1:1 StoTranspReqTHController.cs — Sto_TranspReq (CARRETRIEVE).
/// </summary>
[Authorize]
public class StoTranspReqTHController(IStoTranspReqTHService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoTranspReqTHSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new StoTranspReqTHCreateReq
        {
            TranspReqNo = await service.GetSeqAsync(),
            DealerCode = "VS058",
            FDealerCode = "VS058",
            TransporterCode = "VT-THANG-LONG",
            Details = [new StoTranspReqTHDtlInput { ExpectedStartDate = DateTime.Today, ExpectedEndDate = DateTime.Today.AddDays(3) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoTranspReqTHCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId) || !string.IsNullOrWhiteSpace(d.RefOrdNo)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo YCVT thu hồi {created.TranspReqNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoTranspReqTHDtlInput());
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
        try { await service.ApproveHQAsync(transpReqNo, CurrentUser); TempData["Success"] = $"Đã duyệt YCVT thu hồi {transpReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string transpReqNo)
    {
        try { await service.RejectHQAsync(transpReqNo, CurrentUser); TempData["Success"] = $"Đã từ chối YCVT thu hồi {transpReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string transpReqNo, string vinOrCarId)
    {
        try
        {
            await service.DeleteDtlHQAsync(transpReqNo, vinOrCarId, CurrentUser);
            TempData["Success"] = $"Đã xóa xe {vinOrCarId} khỏi YCVT thu hồi {transpReqNo}.";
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
    public async Task<IActionResult> Export([FromQuery] StoTranspReqTHSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReqTH_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
