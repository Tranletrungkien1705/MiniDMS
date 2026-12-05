using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Thanh toán chi phí lưu kho — port 1:1 PmtPaymentStorageController.cs — Pmt_PaymentStorage.</summary>
[Authorize]
public class PmtPaymentStorageController(IPmtPaymentStorageService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentStorageSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchHQAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var today = DateTime.Today;
        return View(new PmtPaymentStorageCreateReq
        {
            PaymentStorageNo = await service.GetSeqAsync(),
            PmtMonth = today.ToString("yyyy-MM"),
            PmtPeriodStartDTime = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd"),
            PmtPeriodEndDTime = today.ToString("yyyy-MM-dd"),
            VAT = 10m,
            Details = [new PmtPaymentStorageDtlInput { VIN = "RLH00000000000001", StorageCode = "KHO-NB", DateCount = 15, AmountBCP = 200_000m, AmountLK = 600_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentStorageCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thanh toán lưu kho '{created.PaymentStorageNo}'.";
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
        return View(new PmtPaymentStorageUpdateReq
        {
            VAT = e.VAT,
            FileInvPath = e.FileInvPath,
            Details = e.Details.Select(d => new PmtPaymentStorageDtlInput
            {
                VIN = d.VIN, RefNo = d.RefNo, StorageCode = d.StorageCode, DateCount = d.DateCount,
                AmountBCP = d.AmountBCP, AmountLK = d.AmountLK, Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtPaymentStorageUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.PaymentStorageNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.PaymentStorageNo}'.";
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
    public async Task<IActionResult> TCMSESign(int id, string no, string fileName = "stg_tcms.pdf")
    {
        try { await service.TCMSESignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký TCMS."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HTVESign(int id, string no, string fileName = "stg_htv.pdf")
    {
        try { await service.HTVESignHQAsync(no, fileName, CurrentUser); TempData["Success"] = "Đã ký HTV hoàn thành."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string no)
    {
        try { await service.RejectHQAsync(no, CurrentUser); TempData["Success"] = "Đã từ chối chứng từ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string no)
    {
        try { await service.DeleteHQAsync(no); TempData["Success"] = "Đã xóa chứng từ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentStorageSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Pmt_PaymentStorage.xlsx");
}
