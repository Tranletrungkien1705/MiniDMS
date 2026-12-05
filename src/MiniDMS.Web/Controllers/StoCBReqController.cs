using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Yêu cầu đóng thùng — port 1:1 StoCBReqController.cs — Sto_CBReq.
/// </summary>
[Authorize]
public class StoCBReqController(IStoCBReqService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoCBReqSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new StoCBReqCreateReq
        {
            CBReqNo = seq,
            Details = [new StoCBReqDtlInput { VIN = "RLUGT41DBST018250", StorageCodeTo = "KHO-DT", LoaiThung = "THUNG-KIN" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoCBReqCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo yêu cầu đóng thùng {created.CBReqNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoCBReqDtlInput());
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
    public async Task<IActionResult> Approve(int id, string cbReqNo, bool reject = false, string? remark = null)
    {
        try { await service.ApproveHQAsync(cbReqNo, reject, remark, CurrentUser); TempData["Success"] = reject ? $"Đã từ chối {cbReqNo}." : $"Đã duyệt {cbReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoCBReqSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_CBReq_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
