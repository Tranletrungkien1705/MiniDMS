using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Lệnh điều chuyển kho đóng thùng — port 1:1 StoRearrangeCBController.cs — Sto_RearrangeCB.
/// </summary>
[Authorize]
public class StoRearrangeCBController(IStoRearrangeCBService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoRearrangeCBSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new StoRearrangeCBCreateReq
        {
            StoRearCBNo = seq,
            Details = [new StoRearrangeCBDtlInput { VIN = "RLUGT41DBST018249", CBReqNo = "2605CB00001", StorageCodeFrom = "KHO-NB", StorageCodeTo = "KHO-DT", ExpectedStartDate = DateTime.Today, ExpectedEndDate = DateTime.Today.AddDays(2) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoRearrangeCBCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo lệnh ĐC đóng thùng {created.StoRearCBNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoRearrangeCBDtlInput());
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
    public async Task<IActionResult> DetailUpdate(int id, string stoRearCBNo, StoRearrangeCBDetailUpdateReq model)
    {
        try { await service.DetailUpdateHQAsync(stoRearCBNo, model, CurrentUser); TempData["Success"] = $"Đã cập nhật chi tiết VIN {model.VIN}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string stoRearCBNo)
    {
        try { await service.ApproveHQAsync(stoRearCBNo, CurrentUser); TempData["Success"] = $"Đã duyệt lệnh {stoRearCBNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string stoRearCBNo, string? remark)
    {
        try { await service.RejectHQAsync(stoRearCBNo, remark, CurrentUser); TempData["Success"] = $"Đã từ chối/hủy duyệt {stoRearCBNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoRearrangeCBSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_RearrangeCB_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
