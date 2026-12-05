using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Thanh toán phí quản lý GPS — port 1:1 PmtPaymentGPSController.cs — Pmt_PaymentGPS.</summary>
[Authorize]
public class PmtPaymentGPSController(IPmtPaymentGPSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentGPSSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new PmtPaymentGPSCreateReq
        {
            PaymentGPSNo = await service.GetSeqAsync(),
            PmtMonth = DateTime.Today.ToString("yyyy-MM"),
            VAT = 10m,
            Details = [new PmtPaymentGPSDtlInput { VIN = "RLH00000000000001", GPSID = "GPS-88001", PlanCostGPSDate = 30, PriceGPS = 50_000m, DeductDate = 0 }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentGPSCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thanh toán GPS '{created.PaymentGPSNo}'.";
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

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new PmtPaymentGPSUpdateReq
        {
            PmtMonth = e.PmtMonthView ?? e.PmtMonth,
            VAT = e.VAT,
            Details = e.Details.Select(d => new PmtPaymentGPSDtlInput
            {
                VIN = d.VIN, GPSID = d.GPSID, PlanCostGPSDate = d.PlanCostGPSDate,
                PriceGPS = d.PriceGPS, DeductDate = d.DeductDate, ContractGPS = d.ContractGPS
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtPaymentGPSUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.PaymentGPSNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.PaymentGPSNo}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
            return View(model);
        }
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
    public async Task<IActionResult> TCMSESign(int id, string no, string fileName = "gps_tcms.pdf")
    {
        try { await service.TCMSApproveAndSignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký TCMS."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HTVESign(int id, string no, string fileName = "gps_htv.pdf")
    {
        try { await service.HTVApproveAndSignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký HTV hoàn tất."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string no)
    {
        try { await service.CancelHQAsync(no, CurrentUser); TempData["Success"] = "Đã hủy chứng từ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string no)
    {
        try { await service.DeleteHQAsync(no, CurrentUser); TempData["Success"] = "Đã xóa chứng từ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentGPSSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Pmt_PaymentGPS.xlsx");
}
