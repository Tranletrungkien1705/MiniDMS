using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Packing List — port 1:1 CTPackingListController.cs — CT_PackingList (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CtPackingListController(ICtPackingListService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CtPackingListSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CtPackingListCreateReq
        {
            PackingListNo = seq,
            LCNo = "LC-2026-001",
            PortCode = "HP",
            PLType = CtPackingListConst.PLType.HMC,
            ShippingDateStart = DateTime.Today,
            ShippingDateEndExpected = DateTime.Today.AddDays(5),
            Vins = [new CtPackingListVinInputItem { VIN = "KMHCT41DBST900001", WorkOrderNo = "WO-2026-901", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", EngineNo = "G4FL900001" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CtPackingListCreateReq model)
    {
        model.Vins = (model.Vins ?? []).Where(v => !string.IsNullOrWhiteSpace(v.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo Packing List {created.PackingList.PackingListNo}.";
            return RedirectToAction(nameof(Details), new { id = created.PackingList.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Vins.Count == 0) model.Vins.Add(new CtPackingListVinInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var dto = await service.GetByIdAsync(id);
        if (dto == null) return NotFound();
        return View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateShipDateHQ(int id, string packingListNo, DateTime shippingDateStart, DateTime shippingDateEnd)
    {
        try
        {
            await service.UpdateShipDateHQAsync(packingListNo, shippingDateStart, shippingDateEnd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày tàu cho PL {packingListNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateShipDateExpectHQ(int id, string packingListNo, DateTime shippingDateEndExpected)
    {
        try
        {
            await service.UpdateShipDateExpectHQAsync(packingListNo, shippingDateEndExpected, CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày dự kiến đến cảng cho PL {packingListNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string packingListNo)
    {
        try
        {
            await service.DeleteHQAsync(packingListNo, CurrentUser);
            TempData["Success"] = $"Đã xóa Packing List {packingListNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CtPackingListSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_PackingList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
