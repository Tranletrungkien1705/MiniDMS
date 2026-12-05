using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Hóa đơn VAT HTC — port 1:1 VATHTCInvoiceController.cs — VAT_HTCInvoice (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class VatHtcInvoiceController(IVatHtcInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] VatHtcInvoiceSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new VatHtcInvoiceCreateReq
        {
            HTCInvoiceCode = seq,
            DealerCode = "VS058",
            InvoiceIDType = "HTC",
            InvoiceIDCode = "1C26THT",
            TInvoiceCode = "01GTKT0/001",
            VAT = 10m,
            SourceInvoiceCode = VatHtcInvoiceConst.SourceCode.InvoiceRoot,
            InvoiceAdjType = VatHtcInvoiceConst.AdjType.Normal,
            FlagisHTC = VatHtcInvoiceConst.FlagHtc.HTC,
            Buyer_Company = "Công ty TNHH Hyundai Bình Dương",
            Buyer_Tax = "3700123456",
            Details = [new VatHtcInvoiceDetailInputItem { VIN = "RLUGT41DBST012694", HTCUnitPrice = 515_000_000m, HTCVAT = 10m, ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VatHtcInvoiceCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo hóa đơn VAT HTC {created.HTCInvoiceCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new VatHtcInvoiceDetailInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.InvoiceId = e.Id;
        ViewBag.HTCInvoiceCode = e.HTCInvoiceCode;
        return View(new VatHtcInvoiceCreateReq
        {
            HTCInvoiceCode = e.HTCInvoiceCode,
            DealerCode = e.DealerCode,
            InvoiceIDType = e.InvoiceIDType,
            InvoiceIDCode = e.InvoiceIDCode,
            TInvoiceCode = e.TInvoiceCode,
            VAT = e.VAT,
            BankCode = e.BankCode,
            BankName = e.BankName,
            SourceInvoiceCode = e.SourceInvoiceCode,
            InvoiceAdjType = e.InvoiceAdjType,
            RefNo = e.RefNo,
            FlagisHTC = e.FlagisHTC,
            FlagNotCheckDocReq = e.FlagNotCheckDocReq,
            Buyer_Name = e.Buyer_Name,
            Buyer_Company = e.Buyer_Company,
            Buyer_Address = e.Buyer_Address,
            Buyer_AccountNo = e.Buyer_AccountNo,
            Buyer_Payment = e.Buyer_Payment,
            Buyer_Tax = e.Buyer_Tax,
            Details = e.Details.Select(d => new VatHtcInvoiceDetailInputItem
            {
                VIN = d.VIN,
                BankCode = d.BankCode,
                HTCUnitPrice = d.HTCUnitPrice,
                HTCVAT = d.HTCVAT,
                DiffPrice = d.DiffPrice,
                ModelCode = d.ModelCode,
                SpecCode = d.SpecCode
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VatHtcInvoiceCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            await service.UpdateHQAsync(existing.HTCInvoiceCode, new VatHtcInvoiceUpdateReq
            {
                InvoiceIDCode = model.InvoiceIDCode,
                TInvoiceCode = model.TInvoiceCode,
                VAT = model.VAT,
                BankCode = model.BankCode,
                BankName = model.BankName,
                Buyer_Name = model.Buyer_Name,
                Buyer_Company = model.Buyer_Company,
                Buyer_Address = model.Buyer_Address,
                Buyer_AccountNo = model.Buyer_AccountNo,
                Buyer_Payment = model.Buyer_Payment,
                Buyer_Tax = model.Buyer_Tax,
                FlagNotCheckDocReq = model.FlagNotCheckDocReq,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật hóa đơn {existing.HTCInvoiceCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.InvoiceId = id;
            ViewBag.HTCInvoiceCode = existing.HTCInvoiceCode;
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
    public async Task<IActionResult> IssueHQ(int id, string htcInvoiceCode, string? htcInvoiceNo)
    {
        try
        {
            await service.IssueHQAsync(htcInvoiceCode, new VatHtcInvoiceIssueReq { HTCInvoiceNo = htcInvoiceNo }, CurrentUser);
            TempData["Success"] = $"Đã phát hành hóa đơn {htcInvoiceCode}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RetrieveHQ(int id, string htcInvoiceCode, string? reason)
    {
        try
        {
            await service.RetrieveHQAsync(htcInvoiceCode, reason, CurrentUser);
            TempData["Success"] = $"Đã thu hồi/hủy hóa đơn {htcInvoiceCode}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string htcInvoiceCode)
    {
        try
        {
            await service.DeleteHQAsync(htcInvoiceCode, CurrentUser);
            TempData["Success"] = $"Đã xóa hóa đơn {htcInvoiceCode}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] VatHtcInvoiceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"VAT_HTCInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
