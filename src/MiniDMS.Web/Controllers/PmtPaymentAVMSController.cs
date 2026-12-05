using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Tổng hợp thanh toán AVM theo kỳ — port 1:1 PmtPaymentAVMSController.cs — Pmt_PaymentAVMS.
/// </summary>
[Authorize]
public class PmtPaymentAVMSController(IPmtPaymentAVMSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentAVMSSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var today = DateTime.Today;
        return View(new PmtPaymentAVMSCreateReq
        {
            PaymentAVMSNo = await service.GetSeqAsync(),
            PmtPeriodStartDTime = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd"),
            PmtPeriodEndDTime = today.ToString("yyyy-MM-dd"),
            VAT = 10m,
            Details = [new PmtPaymentAVMSDtlInput { VIN = "RLH00000000000001", AVMCode = "AVM-01", UnitPrice = 6_500_000m, VAT = 10m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentAVMSCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo tổng hợp thanh toán AVMS '{created.PaymentAVMSNo}'.";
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
    public async Task<IActionResult> Export([FromQuery] PmtPaymentAVMSSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_PaymentAVMS_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
