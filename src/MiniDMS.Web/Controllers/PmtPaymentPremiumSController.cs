using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Tổng hợp thanh toán dán Tem Premium theo kỳ — port 1:1 PmtPaymentPremiumSController.cs — Pmt_PaymentPremiumS.</summary>
[Authorize]
public class PmtPaymentPremiumSController(IPmtPaymentPremiumSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentPremiumSSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var today = DateTime.Today;
        return View(new PmtPaymentPremiumSCreateReq
        {
            PaymentPremiumSNo = await service.GetSeqAsync(),
            PmtPeriodStartDTime = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd"),
            PmtPeriodEndDTime = today.ToString("yyyy-MM-dd")
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentPremiumSCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tổng hợp kỳ Premium '{created.PaymentPremiumSNo}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        return e == null ? NotFound() : View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string no)
    {
        try { await service.DeleteHQAsync(no); TempData["Success"] = "Đã xóa bảng tổng hợp."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentPremiumSSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Pmt_PaymentPremiumS.xlsx");
}
