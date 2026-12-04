using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Yêu cầu Vận tải (YCVT) xe phía HQ — port 1:1 StoTranspReqController.cs — Sto_TranspReq (2023.3.DMS.Sales).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details/Print/Export/ExportTemplateCarHQ) và duyệt/hủy/xóa chi tiết.
/// </summary>
[Authorize]
public class StoTranspReqController(
    IStoTranspReqService transpReqService,
    ICarDeliveryOrderService deliveryService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoTranspReqSearchFilter filter)
    {
        var result = await transpReqService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await transpReqService.GetSeqForStoTranspReqAsync();
        await LoadSelectionListsAsync();
        return View(new StoTranspReqCreateReq
        {
            TranspReqNo = seqNo,
            DealerCode = "VS058",
            TransporterCode = "TCTRANS",
            TransporterName = "Công ty CP Vận tải Thành Công",
            TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
            FDealerCode = "HTCVN",
            Details = [new StoTranspReqDtlInputItem()]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoTranspReqCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN) || !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await transpReqService.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo YCVT {created.TranspReqNo} ({created.Details.Count} xe).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoTranspReqDtlInputItem());
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await transpReqService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.TranspReqId = entity.Id;
        ViewBag.TranspReqNo = entity.TranspReqNo;
        ViewBag.TranspReqStatus = entity.TranspReqStatus;
        return View(new StoTranspReqCreateReq
        {
            TranspReqNo = entity.TranspReqNo,
            DealerCode = entity.DealerCode,
            TransporterCode = entity.TransporterCode,
            TransporterName = entity.TransporterName,
            TransportContractNo = entity.TransportContractNo,
            TranspReqType = entity.TranspReqType,
            FDealerCode = entity.FDealerCode,
            Remark = entity.Remark,
            Details = entity.Details.Select(d => new StoTranspReqDtlInputItem
            {
                VIN = d.VIN,
                CarId = d.CarId ?? "",
                RefOrdNo = d.RefOrdNo,
                TStorageCode = d.TStorageCode,
                FProvinceCode = d.FProvinceCode,
                TProvinceCode = d.TProvinceCode
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StoTranspReqCreateReq model)
    {
        var existing = await transpReqService.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var upd = new StoTranspReqUpdateReq
            {
                TransporterCode = model.TransporterCode,
                TransporterName = model.TransporterName,
                TransportContractNo = model.TransportContractNo,
                FDealerCode = model.FDealerCode,
                Remark = model.Remark
            };
            var updated = await transpReqService.UpdateHQAsync(existing.TranspReqNo, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật YCVT {updated.TranspReqNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.TranspReqId = existing.Id;
            ViewBag.TranspReqNo = existing.TranspReqNo;
            ViewBag.TranspReqStatus = existing.TranspReqStatus;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await transpReqService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await transpReqService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoTranspReqSearchFilter filter)
    {
        var bytes = await transpReqService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReq_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    [HttpGet]
    public IActionResult ExportTemplateCarHQ()
        => File(transpReqService.ExportTemplateCarHQ(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Template_StoTranspReq_Car.xlsx");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveHQ(int id, string transpReqNo)
    {
        try
        {
            await transpReqService.ApproveHQAsync(transpReqNo, CurrentUser);
            TempData["Success"] = $"Đã phê duyệt YCVT {transpReqNo} (P → A).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string transpReqNo)
    {
        try
        {
            await transpReqService.RejectHQAsync(transpReqNo, CurrentUser);
            TempData["Success"] = $"Đã hủy duyệt YCVT {transpReqNo} (→ R).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtlHQ(int id, string transpReqNo, string vin)
    {
        try
        {
            await transpReqService.DeleteDtlHQAsync(transpReqNo, vin, CurrentUser);
            TempData["Success"] = $"Đã xóa VIN {vin} khỏi YCVT {transpReqNo}.";
            var remain = await transpReqService.GetByIdAsync(id);
            if (remain == null) return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadSelectionListsAsync()
    {
        var orders = await deliveryService.SearchAsync(new CarDeliveryOrderSearchFilter { PageIndex = 0, PageSize = 100 });
        ViewBag.DeliveryOrderDetails = orders.Items
            .Where(o => o.DeliveryOrderStatus is "A" or "A2" or "F")
            .SelectMany(o => o.Details)
            .ToList();
    }
}
