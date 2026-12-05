using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Đề nghị giấy tờ xe — port 1:1 CarDocReqListController.cs — Car_DocReqList (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarDocReqListController(ICarDocReqListService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarDocReqListSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CarDocReqListCreateReq
        {
            DRListCode = seq,
            TypeCRR = CarDocReqListConst.DocReqType.Dealer,
            Details = [new CarDocReqDtlInputItem { CarId = "CAR-2026-002", VIN = "RLUGT41DBST012694", DealerCode = "VS058", BankCode = "TCB", BankName = "Techcombank" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarDocReqListCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN) || !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị giấy tờ {created.DRListCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarDocReqDtlInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.DocReqId = e.Id;
        ViewBag.DRListCode = e.DRListCode;
        return View(new CarDocReqListCreateReq
        {
            DRListCode = e.DRListCode,
            TypeCRR = e.TypeCRR,
            LetterRepresentationNo = e.LetterRepresentationNo,
            LetterRepresentationDate = e.LetterRepresentationDate,
            LoanSupportDay = e.LoanSupportDay,
            Remark = e.Remark,
            Details = e.Details.Select(d => new CarDocReqDtlInputItem
            {
                CarId = d.CarId,
                VIN = d.VIN,
                DealerCode = d.DealerCode,
                BankCode = d.BankCode,
                BankName = d.BankName,
                BankGuaranteeNo = d.BankGuaranteeNo,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarDocReqListCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN) || !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            await service.UpdateHQAsync(existing.DRListCode, new CarDocReqListUpdateReq
            {
                LetterRepresentationNo = model.LetterRepresentationNo,
                LetterRepresentationDate = model.LetterRepresentationDate,
                LoanSupportDay = model.LoanSupportDay,
                Remark = model.Remark,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật đề nghị {existing.DRListCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.DocReqId = id;
            ViewBag.DRListCode = existing.DRListCode;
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
    public async Task<IActionResult> Approve1HQ(int id, string drListCode)
    {
        try { await service.Approve1HQAsync(drListCode, CurrentUser); TempData["Success"] = $"Đã duyệt C1 đề nghị {drListCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2DtlHQ(int id, string drListCode, string vin)
    {
        try { await service.Approve2DtlHQAsync(drListCode, vin, CurrentUser); TempData["Success"] = $"Đã duyệt C2 VIN {vin}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApprBankDtlHQ(int id, string drListCode, string vin)
    {
        try { await service.ApprBankDtlHQAsync(drListCode, vin, CurrentUser); TempData["Success"] = $"NH đã xác nhận VIN {vin}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(int id, string drListCode)
    {
        try { await service.CancelHQAsync(drListCode, CurrentUser); TempData["Success"] = $"Đã hủy đề nghị {drListCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string drListCode)
    {
        try
        {
            await service.DeleteHQAsync(drListCode, CurrentUser);
            TempData["Success"] = $"Đã xóa đề nghị {drListCode}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarDocReqListSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DocReqList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
