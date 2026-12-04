using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Đề nghị chiết khấu thanh toán / hỗ trợ bảo hiểm — port 1:1 PRDPaymentReqDiscountController.cs — PRD_PaymentReqDiscount (25 actions).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details/Print/Export) và đầy đủ luồng duyệt 2 cấp (P → A1 → A2 / Cancel / Reject).
/// </summary>
[Authorize]
public class PrdPaymentReqDiscountController(
    IPrdPaymentReqDiscountService discountService,
    ICarVinService carVinService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PrdPaymentReqDiscountSearchFilter filter)
    {
        var result = await discountService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await discountService.GetSeqForPRDiscountAsync();
        await LoadSelectionListsAsync();
        return View(new PrdDiscountCreateReq
        {
            PRDiscountNo = seqNo,
            DealerCode = "VS058",
            SPSRCode = "CSBH-TAXI-2026",
            AreaCode = "MN",
            AreaRootCode = "MN",
            Details = [new PrdDiscountDetailInputItem()]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrdDiscountCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await discountService.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị hỗ trợ BH {created.PRDiscountNo} ({created.Details.Count} xe).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PrdDiscountDetailInputItem());
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await discountService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        await LoadSelectionListsAsync();
        ViewBag.PrdId = entity.Id;
        ViewBag.PRDiscountNo = entity.PRDiscountNo;
        ViewBag.PRDiscountStatus = entity.PRDiscountStatus;
        var req = new PrdDiscountCreateReq
        {
            PRDiscountNo = entity.PRDiscountNo,
            SPSRCode = entity.SPSRCode,
            DealerCode = entity.DealerCode,
            MD_DealerName = entity.MD_DealerName,
            AreaCode = entity.AreaCode,
            AreaRootCode = entity.AreaRootCode,
            Remark = entity.Remark,
            Details = entity.Details.Select(d => new PrdDiscountDetailInputItem
            {
                VIN = d.VIN,
                CarId = d.CarId,
                AmountDealerRequest = d.AmountDealerRequest,
                AmountHTCAppr = d.AmountHTCAppr,
                CustomerName = d.CustomerName,
                HTCApprDate = d.HTCApprDate,
                Remark = d.Remark
            }).ToList()
        };
        if (req.Details.Count == 0) req.Details.Add(new PrdDiscountDetailInputItem());
        return View(req);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PrdDiscountCreateReq model)
    {
        var existing = await discountService.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var upd = new PrdDiscountUpdateReq
            {
                SPSRCode = model.SPSRCode,
                DealerCode = model.DealerCode,
                MD_DealerName = model.MD_DealerName ?? "",
                AreaCode = model.AreaCode ?? "",
                AreaRootCode = model.AreaRootCode ?? "",
                Remark = model.Remark ?? "",
                Details = model.Details
            };
            var updated = await discountService.UpdateDLAsync(existing.PRDiscountNo, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật đề nghị {updated.PRDiscountNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PrdDiscountDetailInputItem());
            ViewBag.PrdId = existing.Id;
            ViewBag.PRDiscountNo = existing.PRDiscountNo;
            ViewBag.PRDiscountStatus = existing.PRDiscountStatus;
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await discountService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await discountService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PrdPaymentReqDiscountSearchFilter filter)
    {
        var bytes = await discountService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PRD_PaymentReqDiscount_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    [HttpGet]
    public IActionResult ExportTplAmountHQ()
        => File(discountService.ExportTplAmountHQ(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Template_PRD_AmountHTCAppr.xlsx");

    // ── Thao tác duyệt 2 cấp & vòng đời từ màn Details ──

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1HQ(int id, string prDiscountNo)
    {
        try
        {
            await discountService.Approve1HQAsync(prDiscountNo, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 1 (P → A1) cho đề nghị {prDiscountNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string prDiscountNo)
    {
        try
        {
            await discountService.Approve2HQAsync(prDiscountNo, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 2 (A1 → A2) hoàn tất cho đề nghị {prDiscountNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDtlHQ(int id, string prDiscountNo, string vin, decimal amountHtcAppr)
    {
        try
        {
            await discountService.UpdateDtlHQAsync([new PrdDiscountApproveAmountItem(prDiscountNo, vin, amountHtcAppr)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật số tiền HTC duyệt {amountHtcAppr:N0} ₫ cho VIN {vin}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(int id, string prDiscountNo, string? cancelReason, bool isReject = false)
    {
        try
        {
            await discountService.CancelHQAsync(prDiscountNo, new PrdDiscountCancelReq(cancelReason, isReject), CurrentUser);
            TempData["Success"] = isReject
                ? $"Đã từ chối / hủy đề nghị {prDiscountNo} (→ C)."
                : $"Đã hủy duyệt cấp 1 đề nghị {prDiscountNo} (A1 → P).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string prDiscountNo)
    {
        try
        {
            await discountService.DeleteDLAsync(prDiscountNo, CurrentUser);
            TempData["Success"] = $"Đã xóa đề nghị {prDiscountNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    // ── JSON Endpoints mirror ClientGate ──

    [HttpPost]
    public async Task<IActionResult> SearchHQ([FromForm] PrdPaymentReqDiscountSearchFilter filter)
        => Json(await discountService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchDL([FromForm] PrdPaymentReqDiscountSearchFilter filter)
        => Json(await discountService.SearchAsync(filter));

    [HttpGet]
    public async Task<IActionResult> GetSeqForPRDiscount()
        => Json(new { prDiscountNo = await discountService.GetSeqForPRDiscountAsync() });

    private async Task LoadSelectionListsAsync()
    {
        var vins = await carVinService.SearchAsync(new CarVinSearchFilter { PageSize = 200 });
        ViewBag.Vins = vins.Items;
    }
}
