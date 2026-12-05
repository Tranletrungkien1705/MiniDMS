using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Đề nghị thanh toán chiết khấu — port 1:1 ReqPaymentDiscountController.cs — Req_PaymentDiscount.
/// </summary>
[Authorize]
public class ReqPaymentDiscountController(IReqPaymentDiscountService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ReqPaymentDiscountSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new ReqPaymentDiscountCreateReq
        {
            PaymentDiscountNo = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            DiscountPercent = 1.5m,
            DateEndFrom = DateTime.Today.AddDays(-30),
            DateEndTo = DateTime.Today,
            Details = [new ReqPaymentDiscountDtlInput { CarId = "2605C64656BN7I-CKD", GuaranteeNo = "BL-2026-001", BankCode = "TCB" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReqPaymentDiscountCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.SaveAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị chiết khấu {created.PaymentDiscountNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new ReqPaymentDiscountDtlInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.ReqId = e.Id;
        ViewBag.PaymentDiscountNo = e.PaymentDiscountNo;
        return View(new ReqPaymentDiscountUpdateReq
        {
            DealerName = e.DealerName,
            CompanyName = e.CompanyName,
            DiscountPercent = e.DiscountPercent,
            PenaltyPercent = e.PenaltyPercent
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReqPaymentDiscountUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.PaymentDiscountNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật đề nghị {e.PaymentDiscountNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.ReqId = id;
            ViewBag.PaymentDiscountNo = e.PaymentDiscountNo;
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
    public async Task<IActionResult> ApproveHQ(int id, string paymentDiscountNo)
    {
        try { await service.ApproveHQAsync(paymentDiscountNo, CurrentUser); TempData["Success"] = $"HTC đã duyệt {paymentDiscountNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SignDL(int id, string paymentDiscountNo, string fileName)
    {
        try { await service.SignDLAsync(paymentDiscountNo, fileName, CurrentUser); TempData["Success"] = $"Đại lý đã ký {paymentDiscountNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SignHQ(int id, string paymentDiscountNo, string fileName)
    {
        try { await service.SignHQAsync(paymentDiscountNo, fileName, CurrentUser); TempData["Success"] = $"HTC đã ký C2 {paymentDiscountNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string paymentDiscountNo)
    {
        try { await service.RejectHQAsync(paymentDiscountNo, CurrentUser); TempData["Success"] = $"Đã từ chối {paymentDiscountNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(int id, string paymentDiscountNo)
    {
        try { await service.CancelHQAsync(paymentDiscountNo, CurrentUser); TempData["Success"] = $"Đã hủy {paymentDiscountNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string paymentDiscountNo)
    {
        try { await service.DeleteDLAsync(paymentDiscountNo, CurrentUser); TempData["Success"] = $"Đã xóa {paymentDiscountNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] ReqPaymentDiscountSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Req_PaymentDiscount_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
