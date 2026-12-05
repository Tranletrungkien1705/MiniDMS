using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Thanh toán thiết bị AVN theo ngày — port 1:1 PmtPaymentAVNController.cs — Pmt_PaymentAVN.
/// </summary>
[Authorize]
public class PmtPaymentAVNController(IPmtPaymentAVNService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentAVNSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new PmtPaymentAVNCreateReq
        {
            PaymentAVNNo = await service.GetSeqAsync(),
            VAT = 10m,
            Details = [new PmtPaymentAVNDtlInput { VIN = "RLH00000000000001", AVNCode = "AVN-10", AVNName = "Màn hình AVN 10 inch", AVNSerialNo = "SN-AVN-01", UnitPrice = 8_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentAVNCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thanh toán AVN '{created.PaymentAVNNo}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new PmtPaymentAVNUpdateReq
        {
            VAT = e.VAT,
            FileInvName = e.FileInvName,
            FileInvPath = e.FileInvPath,
            Details = e.Details.Select(d => new PmtPaymentAVNDtlInput
            {
                VIN = d.VIN, ModelCode = d.ModelCode, SpecCode = d.SpecCode, AVNDate = d.AVNDate,
                AVNSerialNo = d.AVNSerialNo, AVNScreenSerialNo = d.AVNScreenSerialNo,
                AVNCode = d.AVNCode, AVNName = d.AVNName, UnitPrice = d.UnitPrice, Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtPaymentAVNUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.PaymentAVNNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.PaymentAVNNo}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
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
    public async Task<IActionResult> Approve1(int id, string no)
    {
        try { await service.Approve1HQAsync(no, CurrentUser); TempData["Success"] = "Đã duyệt A1."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2(int id, string no)
    {
        try { await service.Approve2HQAsync(no, CurrentUser); TempData["Success"] = "Đã duyệt A2."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TCMSESign(int id, string no, string fileName = "avn_tcms.pdf")
    {
        try { await service.TCMSESignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký TCMS."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HTVESign(int id, string no, string fileName = "avn_htv.pdf")
    {
        try { await service.HTVESignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký HTV hoàn thành."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string no)
    {
        try { await service.RejectHQAsync(no, CurrentUser); TempData["Success"] = "Đã từ chối."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string no)
    {
        try { await service.DeleteHQAsync(no, CurrentUser); TempData["Success"] = "Đã xóa."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentAVNSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_PaymentAVN_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
