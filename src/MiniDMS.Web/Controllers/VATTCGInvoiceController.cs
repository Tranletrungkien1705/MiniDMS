using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Hóa đơn VAT TCG — port 1:1 VATTCGInvoiceController.cs — VAT_TCGInvoice.
/// </summary>
[Authorize]
public class VATTCGInvoiceController(IVatTcgInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] VatTcgInvoiceSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new VatTcgInvoiceCreateReq
        {
            TCGInvoiceCode = seq,
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            InvoiceIDCode = "1C26THT",
            InvoiceIDType = VatTcgInvoiceConst.InvoiceIdType.TCG,
            SourceInvoiceCode = VatTcgInvoiceConst.SourceCode.InvoiceRoot,
            InvoiceAdjType = VatTcgInvoiceConst.AdjType.Normal,
            VAT = 10m,
            MuaHang_DonVi = "Hyundai Bình Dương",
            Details = [new VatTcgInvoiceDtlInput { VIN = "RLUGT41DBST018250", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", TCGUnitPrice = 470_000_000m, TCGVAT = 10m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VatTcgInvoiceCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo hóa đơn VAT TCG {created.TCGInvoiceCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new VatTcgInvoiceDtlInput());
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
    public async Task<IActionResult> Issue(int id, string code, string? tcgInvoiceNo = null)
    {
        try { await service.IssueHQAsync(code, new VatTcgIssueReq { TCGInvoiceNo = tcgInvoiceNo }, CurrentUser); TempData["Success"] = $"Đã phát hành hóa đơn {code}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Retrieve(int id, string code, string? reason = null)
    {
        try { await service.RetrieveHQAsync(code, reason, CurrentUser); TempData["Success"] = $"Đã thu hồi hóa đơn {code}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string code, string vin)
    {
        try { await service.DeleteDetailHQAsync(code, vin, CurrentUser); TempData["Success"] = $"Đã xóa VIN {vin} khỏi hóa đơn {code}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string code)
    {
        try { await service.DeleteHQAsync(code, CurrentUser); TempData["Success"] = $"Đã xóa hóa đơn {code}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] VatTcgInvoiceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"VAT_TCGInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
