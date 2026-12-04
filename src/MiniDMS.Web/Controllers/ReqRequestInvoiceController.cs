using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Đề nghị xuất hóa đơn — port 1:1 ReqRequestInvoiceController.cs — Req_RequestInvoice (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class ReqRequestInvoiceController(IReqRequestInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ReqRequestInvoiceSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create(string reqInvoiceType = "BASE")
    {
        var seqNo = await service.GetSeqForReqInvoiceAsync("VS058");
        return View(new ReqRequestInvoiceCreateReq
        {
            ReqInvoiceNo = seqNo,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương (VS058)",
            ReqInvoiceType = reqInvoiceType,
            ReqInvoiceExportType = ReqRequestInvoiceConst.ExportType.Before,
            DlrContractNo = "HD-VS058-2026-001",
            CustomerCode = "KH-BL-001",
            CustomerName = "Nguyễn Văn Hùng",
            TInvoiceCode = "1C26TYY",
            FlagPDI = "1",
            Details = [new ReqRequestInvoiceDtlInputItem { VAT = 10m, UPAfterVAT = 515_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReqRequestInvoiceCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CtrCarId) || !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        model.Products = (model.Products ?? []).Where(p => !string.IsNullOrWhiteSpace(p.ProductCode)).ToList();
        try
        {
            var created = model.ReqInvoiceType switch
            {
                ReqRequestInvoiceConst.InvoiceType.Adjusted => await service.CreateAdjustedAsync(model, CurrentUser),
                ReqRequestInvoiceConst.InvoiceType.Replaced => await service.CreateReplacedAsync(model, CurrentUser),
                _ => await service.CreateBaseAsync(model, CurrentUser)
            };
            TempData["Success"] = $"Đã tạo đề nghị xuất hóa đơn {created.ReqInvoiceNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new ReqRequestInvoiceDtlInputItem { VAT = 10m });
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.ReqInvoiceId = entity.Id;
        ViewBag.ReqInvoiceNo = entity.ReqInvoiceNo;
        ViewBag.ReqInvoiceStatus = entity.ReqInvoiceStatus;
        return View(new ReqRequestInvoiceCreateReq
        {
            ReqInvoiceNo = entity.ReqInvoiceNo,
            DealerCode = entity.DealerCode,
            DealerName = entity.DealerName,
            ReqInvoiceType = entity.ReqInvoiceType,
            ReqInvoiceExportType = entity.ReqInvoiceExportType,
            ReqInvoiceBaseNo = entity.ReqInvoiceBaseNo,
            DlrContractNo = entity.DlrContractNo,
            CustomerCode = entity.CustomerCode,
            CustomerName = entity.CustomerName,
            CustomerAddress = entity.CustomerAddress,
            CustomerEmail = entity.CustomerEmail,
            CustomerPhone = entity.CustomerPhone,
            MST = entity.MST,
            TInvoiceCode = entity.TInvoiceCode,
            FlagPDI = entity.FlagPDI,
            ReasonNotPDI = entity.ReasonNotPDI,
            Remark = entity.Remark,
            Details = entity.Details.Select(d => new ReqRequestInvoiceDtlInputItem
            {
                CtrCarId = d.CtrCarId,
                VIN = d.VIN,
                VAT = d.VAT,
                UPAfterVAT = d.UPAfterVAT,
                ModelCode = d.ModelCode,
                SpecCode = d.SpecCode,
                ColorCode = d.ColorCode
            }).ToList(),
            Products = entity.Products.Select(p => new ReqRequestInvoicePrdInputItem
            {
                Idx = p.Idx,
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                Unit = p.Unit,
                Qty = p.Qty,
                VAT = p.VAT,
                UP = p.UP,
                FlagIsProduct = p.FlagIsProduct,
                FlagIsDiscount = p.FlagIsDiscount
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReqRequestInvoiceCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CtrCarId) || !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        model.Products = (model.Products ?? []).Where(p => !string.IsNullOrWhiteSpace(p.ProductCode)).ToList();
        try
        {
            var updated = await service.UpdateAsync(existing.ReqInvoiceNo, new ReqRequestInvoiceUpdateReq
            {
                CustomerName = model.CustomerName,
                CustomerAddress = model.CustomerAddress,
                CustomerEmail = model.CustomerEmail,
                CustomerPhone = model.CustomerPhone,
                MST = model.MST,
                TInvoiceCode = model.TInvoiceCode,
                FlagPDI = model.FlagPDI,
                ReasonNotPDI = model.ReasonNotPDI,
                Remark = model.Remark,
                Details = model.Details,
                Products = model.Products
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật đề nghị {updated.ReqInvoiceNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.ReqInvoiceId = existing.Id;
            ViewBag.ReqInvoiceNo = existing.ReqInvoiceNo;
            ViewBag.ReqInvoiceStatus = existing.ReqInvoiceStatus;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] ReqRequestInvoiceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Req_RequestInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet]
    public IActionResult ExportTplPrd()
        => File(service.ExportTplPrdExcel(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Template_RequestInvoice_Prd.xlsx");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInvoiceDraft(int id, string reqInvoiceNo)
    {
        try
        {
            await service.AddInvoiceDraftAsync(reqInvoiceNo, CurrentUser);
            TempData["Success"] = $"Đã tạo hóa đơn nháp QInvoice cho {reqInvoiceNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInvoiceDraft(int id, string reqInvoiceNo)
    {
        try
        {
            await service.DeleteInvoiceDraftAsync(reqInvoiceNo, CurrentUser);
            TempData["Success"] = $"Đã xóa hóa đơn nháp cho {reqInvoiceNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInvoice(int id, string reqInvoiceNo)
    {
        try
        {
            await service.AddInvoiceAsync(reqInvoiceNo, CurrentUser);
            TempData["Success"] = $"Đã phát hành cấp số hóa đơn cho {reqInvoiceNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SignAndSentTCT(int id, string reqInvoiceNo)
    {
        try
        {
            await service.SignAndSentTCTAsync(reqInvoiceNo, CurrentUser);
            TempData["Success"] = $"Đã ký số và gửi cơ quan thuế cho {reqInvoiceNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string reqInvoiceNo, string? reason)
    {
        try
        {
            await service.CancelAsync(reqInvoiceNo, reason, CurrentUser);
            TempData["Success"] = $"Đã hủy đề nghị {reqInvoiceNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }
}
