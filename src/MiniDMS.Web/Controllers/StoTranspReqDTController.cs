using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Yêu cầu vận tải đóng thùng — port 1:1 StoTranspReqDTController.cs — Sto_TranspReq (STORAGEREARRCB).
/// </summary>
[Authorize]
public class StoTranspReqDTController(IStoTranspReqDTService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoTranspReqDTSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new StoTranspReqDTCreateReq
        {
            TranspReqNo = seq,
            DealerCode = "HTCVN",
            TransporterCode = "TCTRANS",
            TransporterName = "Công ty CP Vận tải Thành Công",
            Details = [new StoTranspReqDTDtlInput { VIN = "RLUGT41DBST018249", RefOrdNo = "2606DCB00001", StorageCodeFrom = "KHO-NB", StorageCodeTo = "KHO-DT" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoTranspReqDTCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo YCVT đóng thùng {created.TranspReqNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoTranspReqDTDtlInput());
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
        try { await service.ApproveHQAsync(transpReqNo, CurrentUser); TempData["Success"] = $"Đã duyệt YCVT ĐT {transpReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string transpReqNo)
    {
        try { await service.RejectHQAsync(transpReqNo, CurrentUser); TempData["Success"] = $"Đã từ chối YCVT ĐT {transpReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string transpReqNo, string vin)
    {
        try
        {
            await service.DeleteDtlHQAsync(transpReqNo, vin, CurrentUser);
            TempData["Success"] = $"Đã xóa chi tiết VIN {vin}.";
            var remain = await service.GetByIdAsync(id);
            return remain == null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoTranspReqDTSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReqDT_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
