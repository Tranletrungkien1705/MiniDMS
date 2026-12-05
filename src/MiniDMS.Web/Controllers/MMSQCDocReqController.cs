using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Đề nghị giao hồ sơ QC — port 1:1 MMSQCDocReqController.cs — MMS_QC_DocReq.
/// </summary>
[Authorize]
public class MMSQCDocReqController(IMMSQCDocReqService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MMSQCDocReqSearchFilter filter)
    {
        try
        {
            ViewBag.Filter = filter;
            return View(await service.SearchHQAsync(filter));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            ViewBag.Filter = filter;
            return View(new PagedResult<MMSQCDocReq>([], 0, filter.PageIndex, filter.PageSize));
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MMSQCDocReqCreateReq
        {
            DocReqNo = $"QC-DOC-{DateTime.Now:yyMMddHHmm}",
            Details = [new MMSQCDocReqDtlInput { DocDeliverTypeCode = MMSQCDocReqConst.DocDeliverType.Normal }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MMSQCDocReqCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị giao HS QC {created.DocReqNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new MMSQCDocReqDtlInput());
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
    public async Task<IActionResult> ApproveDtl(int id, string docReqNo, string vin)
    {
        try { await service.ApproveDtlHQAsync(docReqNo, [vin], CurrentUser); TempData["Success"] = $"Đã duyệt VIN {vin}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDtl(int id, string docReqNo, string vin)
    {
        try { await service.CancelDtlHQAsync(docReqNo, [vin], CurrentUser); TempData["Success"] = $"Đã hủy VIN {vin}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MMSQCDocReqSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MMS_QC_DocReq_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
