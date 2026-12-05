using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Yêu cầu kiểm tra PDI trước giao xe — port 1:1 DlrPDIRequestController.cs — Dlr_PDIRequest.
/// </summary>
[Authorize]
public class DlrPDIRequestController(IDlrPDIRequestService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrPDIRequestSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlrPDIRequestCreateReq
        {
            DlrPDIReqNo = seq,
            DealerCode = "VS058",
            FlagAccessory = CarVinConst.Flag.Inactive,
            Details = [new DlrPDIRequestDtlInput { VIN = "RLUGT41DBST018250", DlrContractNo = "HD-BL-002" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrPDIRequestCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo yêu cầu PDI {created.DlrPDIReqNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new DlrPDIRequestDtlInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.PdiReqId = e.Id;
        ViewBag.DlrPDIReqNo = e.DlrPDIReqNo;
        return View(new DlrPDIRequestUpdateReq
        {
            FlagAccessory = e.FlagAccessory,
            Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrPDIRequestUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateDLAsync(e.DlrPDIReqNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật yêu cầu PDI {e.DlrPDIReqNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PdiReqId = id;
            ViewBag.DlrPDIReqNo = e.DlrPDIReqNo;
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
    public async Task<IActionResult> Approve(int id, string dlrPdiReqNo, string? remark = null)
    {
        try { await service.ApproveDLAsync(dlrPdiReqNo, remark, CurrentUser); TempData["Success"] = $"Đã duyệt yêu cầu PDI {dlrPdiReqNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string dlrPdiReqNo)
    {
        try { await service.DeleteDLAsync(dlrPdiReqNo, CurrentUser); TempData["Success"] = $"Đã xóa yêu cầu PDI {dlrPdiReqNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrPDIRequestSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_PDIRequest_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
