using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Đề nghị giao hồ sơ RD — port 1:1 RDReqInvoiceController.cs — RD_ReqInvoice.
/// </summary>
[Authorize]
public class RDReqInvoiceController(IRDReqInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RDReqInvoiceSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new RDReqInvoiceCreateReq
        {
            ReqIVNo = seq,
            Details = [new RDReqInvoiceDtlInput { VIN = "RLUGT41DBST018249", CarId = "2605C64655BN7I-CKD", DealerCode = "VS058", TypeRDReqIv = RDReqInvoiceConst.TypeReq.Dealer, MortageBankCode = "HTC.HO" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RDReqInvoiceCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo ĐN giao hồ sơ {created.ReqIVNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new RDReqInvoiceDtlInput());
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
    public async Task<IActionResult> Approve(int id, string reqIvNo, string? vin = null)
    {
        try { await service.ApproveDtlHQAsync(reqIvNo, vin, CurrentUser); TempData["Success"] = $"Đã duyệt ĐN giao hồ sơ {reqIvNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string reqIvNo, string vin, string carId)
    {
        try { await service.DeleteDtlHQAsync(reqIvNo, vin, carId, CurrentUser); TempData["Success"] = $"Đã xóa xe {vin} khỏi ĐN {reqIvNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string reqIvNo)
    {
        try { await service.DeleteHQAsync(reqIvNo, CurrentUser); TempData["Success"] = $"Đã xóa ĐN giao hồ sơ {reqIvNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] RDReqInvoiceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"RD_ReqInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
