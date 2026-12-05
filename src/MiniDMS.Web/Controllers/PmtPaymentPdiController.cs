using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Thanh toán chi phí PDI &amp; Rửa xe — port 1:1 PmtPaymentPDIController.cs — Pmt_PaymentPDI (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class PmtPaymentPdiController(IPmtPaymentPdiService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentPdiSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        var vins = await service.GetVINForCreateAsync(DateTime.Today.AddDays(-9), DateTime.Today);
        return View(new PmtPaymentPdiCreateReq
        {
            PmtPDINo = seq,
            PmtMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
            PmtPeriodStartDTime = DateTime.Today.AddDays(-9),
            PmtPeriodEndDTime = DateTime.Today,
            VAT = 10m,
            Details = vins.Count > 0 ? vins.Take(2).ToList() : [new PmtPaymentPdiDetailInputItem { VIN = "RLUGT41DBST012694", PDINAmount = 350_000m, PDIXAmount = 450_000m, RXAmount = 150_000m, DealerCode = "VS058" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentPdiCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo bảng kê PDI {created.PmtPDINo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtPaymentPdiDetailInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.PdiId = e.Id;
        ViewBag.PmtPDINo = e.PmtPDINo;
        return View(new PmtPaymentPdiCreateReq
        {
            PmtPDINo = e.PmtPDINo,
            PmtMonth = e.PmtMonth,
            PmtPeriodStartDTime = e.PmtPeriodStartDTime,
            PmtPeriodEndDTime = e.PmtPeriodEndDTime,
            VAT = e.VAT,
            Details = e.Details.Select(d => new PmtPaymentPdiDetailInputItem
            {
                VIN = d.VIN,
                DealerCode = d.DealerCode,
                PDINAmount = d.PDINAmount,
                PDIXAmount = d.PDIXAmount,
                RXAmount = d.RXAmount,
                ModelCode = d.ModelCode,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtPaymentPdiCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            await service.UpdateHQAsync(existing.PmtPDINo, new PmtPaymentPdiUpdateReq
            {
                PmtMonth = model.PmtMonth,
                PmtPeriodStartDTime = model.PmtPeriodStartDTime,
                PmtPeriodEndDTime = model.PmtPeriodEndDTime,
                VAT = model.VAT,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật bảng kê {existing.PmtPDINo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.PdiId = id;
            ViewBag.PmtPDINo = existing.PmtPDINo;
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
    public async Task<IActionResult> Approve1HQ(int id, string pmtPdiNo)
    {
        try { await service.Approve1HQAsync(pmtPdiNo, CurrentUser); TempData["Success"] = $"Đã duyệt C1 {pmtPdiNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string pmtPdiNo)
    {
        try { await service.Approve2HQAsync(pmtPdiNo, CurrentUser); TempData["Success"] = $"Đã duyệt C2 {pmtPdiNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string pmtPdiNo)
    {
        try { await service.RejectHQAsync(pmtPdiNo, CurrentUser); TempData["Success"] = $"Đã từ chối {pmtPdiNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TCMSESignHQ(int id, string pmtPdiNo)
    {
        try
        {
            await service.TCMSESignHQAsync(pmtPdiNo, new PmtPaymentPdiESignReq
            {
                PDIEContractFileName = $"{pmtPdiNo}_PDI_TCMS.pdf",
                RXEContractFileName = $"{pmtPdiNo}_RX_TCMS.pdf"
            }, CurrentUser);
            TempData["Success"] = $"TCMS đã ký số {pmtPdiNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HTVESignHQ(int id, string pmtPdiNo)
    {
        try
        {
            await service.HTVESignHQAsync(pmtPdiNo, new PmtPaymentPdiESignReq
            {
                PDIEContractFileName = $"{pmtPdiNo}_PDI_HTV.pdf",
                RXEContractFileName = $"{pmtPdiNo}_RX_HTV.pdf"
            }, CurrentUser);
            TempData["Success"] = $"HTV đã ký số hoàn tất {pmtPdiNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string pmtPdiNo)
    {
        try
        {
            await service.DeleteHQAsync(pmtPdiNo, CurrentUser);
            TempData["Success"] = $"Đã xóa bảng kê {pmtPdiNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentPdiSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_PaymentPDI_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
