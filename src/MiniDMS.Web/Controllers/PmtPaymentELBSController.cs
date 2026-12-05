using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Tổng hợp thanh toán Tem năng lượng (ELBS) theo kỳ — port 1:1 PmtPaymentELBSController.cs — Pmt_PaymentELBS.
/// </summary>
[Authorize]
public class PmtPaymentELBSController(IPmtPaymentELBSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentELBSSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var today = DateTime.Today;
        return View(new PmtPaymentELBSCreateReq
        {
            PaymentELBSNo = await service.GetSeqAsync(),
            PmtPeriodStartDTime = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd"),
            PmtPeriodEndDTime = today.ToString("yyyy-MM-dd"),
            VAT = 10m,
            Details = [new PmtPaymentELBSDtlInput { VIN = "RLH00000000000001", AVMCode = "ELB-01", UnitPrice = 250_000m, VAT = 10m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentELBSCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo tổng hợp thanh toán ELBS '{created.PaymentELBSNo}'.";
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
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentELBSSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_PaymentELBS_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
