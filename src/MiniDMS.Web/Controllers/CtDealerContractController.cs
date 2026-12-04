using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Hợp đồng đại lý — port 1:1 CTDealerContractController.cs — CT_DealerContract (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CtDealerContractController(ICtDealerContractService service, ICarCarService carService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CtDealerContractSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await service.GetSeqCTDealerContractAsync();
        await LoadCarsAsync();
        return View(new CtDealerContractCreateReq
        {
            DlrCtrNo = seqNo,
            DealerCode = "VS058",
            DCPType = CtDealerContractConst.DcpType.DepositAndGuarantee,
            ContractDate = DateTime.Today,
            Details = [new CtDealerContractDetailInputItem { OriginNo = "TK-2026-NEW", ProductionYear = "2026", UnitPrice = 515_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CtDealerContractCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo hợp đồng {created.DlrCtrNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CtDealerContractDetailInputItem());
            await LoadCarsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.ContractId = entity.Id;
        ViewBag.DlrCtrNo = entity.DlrCtrNo;
        ViewBag.DlrCtrStatus = entity.DlrCtrStatus;
        await LoadCarsAsync();
        return View(new CtDealerContractCreateReq
        {
            DlrCtrNo = entity.DlrCtrNo,
            DealerCode = entity.DealerCode,
            DCPType = entity.DCPType,
            ContractDate = entity.ContractDate,
            Remark = entity.Remark,
            Details = entity.Details.Select(d => new CtDealerContractDetailInputItem
            {
                CarId = d.CarId,
                OriginNo = d.OriginNo,
                ProductionYear = d.ProductionYear,
                SOCode = d.SOCode,
                ModelCode = d.ModelCode,
                SpecCode = d.SpecCode,
                ColorCode = d.ColorCode,
                UnitPrice = d.UnitPrice,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CtDealerContractCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var updated = await service.UpdateDLAsync(existing.DlrCtrNo, new CtDealerContractUpdateReq
            {
                DCPType = model.DCPType,
                ContractDate = model.ContractDate,
                Remark = model.Remark,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật hợp đồng {updated.DlrCtrNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.ContractId = existing.Id;
            ViewBag.DlrCtrNo = existing.DlrCtrNo;
            ViewBag.DlrCtrStatus = existing.DlrCtrStatus;
            await LoadCarsAsync();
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
    public async Task<IActionResult> Export([FromQuery] CtDealerContractSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_DealerContract_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDL(int id, string dlrCtrNo, string fileName, string? remark)
    {
        try
        {
            await service.ApproveDLAsync(dlrCtrNo, new CtDealerContractApproveFileReq(fileName, remark), CurrentUser);
            TempData["Success"] = $"Đại lý đã ký hợp đồng {dlrCtrNo} (P → A).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1HQ(int id, string dlrCtrNo, string? remark)
    {
        try
        {
            await service.Approve1HQAsync(dlrCtrNo, remark, CurrentUser);
            TempData["Success"] = $"HTC đã duyệt cấp 1 hợp đồng {dlrCtrNo} (P → A1).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string dlrCtrNo, string fileName, string? remark)
    {
        try
        {
            await service.Approve2HQAsync(dlrCtrNo, new CtDealerContractApproveFileReq(fileName, remark), CurrentUser);
            TempData["Success"] = $"HTC đã duyệt cấp 2 hợp đồng {dlrCtrNo} (A1 → A2 / S).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateBankCodeDL(int id, string dlrCtrNo, string bankCodeMD, string? bankNameMD)
    {
        try
        {
            await service.UpdateBankCodeDLAsync(dlrCtrNo, new CtDealerContractBankReq(bankCodeMD, bankNameMD), CurrentUser);
            TempData["Success"] = $"Đã gán ngân hàng bảo lãnh {bankCodeMD} cho {dlrCtrNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDL(int id, string dlrCtrNo, string? remark)
    {
        try
        {
            await service.CancelDLAsync(dlrCtrNo, remark, CurrentUser);
            TempData["Success"] = $"Đã hủy hợp đồng {dlrCtrNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string dlrCtrNo, string? remark)
    {
        try
        {
            await service.RejectHQAsync(dlrCtrNo, remark, CurrentUser);
            TempData["Success"] = $"Đã từ chối hợp đồng {dlrCtrNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadCarsAsync()
    {
        var cars = await carService.SearchAsync(new CarCarSearchFilter { PageIndex = 0, PageSize = 100 });
        ViewBag.Cars = cars.Items;
    }
}
