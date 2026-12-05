using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Tổng hợp thanh toán AVN theo kỳ — port 1:1 PmtPaymentAVNSController.cs — Pmt_PaymentAVNS.
/// </summary>
[Authorize]
public class PmtPaymentAVNSController(IPmtPaymentAVNSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentAVNSSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var today = DateTime.Today;
        return View(new PmtPaymentAVNSCreateReq
        {
            PaymentAVNSNo = await service.GetSeqAsync(),
            PmtPeriodStartDTime = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd"),
            PmtPeriodEndDTime = today.ToString("yyyy-MM-dd"),
            VAT = 10m,
            Details = [new PmtPaymentAVNSDtlInput { VIN = "RLH00000000000001", AVNCode = "AVN-10", UnitPrice = 8_000_000m, VAT = 10m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentAVNSCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thanh toán AVNS '{created.PaymentAVNSNo}'.";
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
        return View(new PmtPaymentAVNSUpdateReq
        {
            VAT = e.VAT,
            Details = e.Details.Select(d => new PmtPaymentAVNSDtlInput
            {
                VIN = d.VIN, AVNCode = d.AVNCode, AVNName = d.AVNName, AVNSerialNo = d.AVNSerialNo,
                UnitPrice = d.UnitPrice, VAT = d.VAT, PaymentAVNNo = d.PaymentAVNNo, Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtPaymentAVNSUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.PaymentAVNSNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.PaymentAVNSNo}'.";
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
    public async Task<IActionResult> TCMSESign(int id, string no, string fileName = "avns_tcms.pdf")
    {
        try { await service.TCMSESignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký TCMS."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HTVESign(int id, string no, string fileName = "avns_htv.pdf")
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
    public async Task<IActionResult> Export([FromQuery] PmtPaymentAVNSSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_PaymentAVNS_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
