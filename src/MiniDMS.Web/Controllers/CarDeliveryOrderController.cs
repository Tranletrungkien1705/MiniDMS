using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Lệnh xuất xe (LXX) — port 1:1 CarDeliveryOrderController.cs — Car_DeliveryOrder (2023.3.DMS.Sales).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details/Print/Export) và luồng duyệt 2 cấp A1 → A2 + xác nhận nhận xe.
/// </summary>
[Authorize]
public class CarDeliveryOrderController(
    ICarDeliveryOrderService deliveryService,
    ICarCarService carCarService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarDeliveryOrderSearchFilter filter)
    {
        var result = await deliveryService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await deliveryService.GetSeqForCarDeliveryOrderAsync();
        await LoadSelectionListsAsync();
        return View(new CarDeliveryOrderCreateReq
        {
            DeliveryOrderNo = seqNo,
            DealerCode = "VS058",
            Details = [new CarDeliveryOrderDetailInputItem()]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarDeliveryOrderCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await deliveryService.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo lệnh xuất xe {created.DeliveryOrderNo} ({created.Details.Count} xe).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarDeliveryOrderDetailInputItem());
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await deliveryService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.DeliveryOrderId = entity.Id;
        ViewBag.DeliveryOrderNo = entity.DeliveryOrderNo;
        ViewBag.DeliveryOrderStatus = entity.DeliveryOrderStatus;
        return View(new CarDeliveryOrderCreateReq
        {
            DeliveryOrderNo = entity.DeliveryOrderNo,
            DealerCode = entity.DealerCode,
            DeliveryAddress = entity.DeliveryAddress,
            TransportCompanyName = entity.TransportCompanyName,
            TransportCompanyPhoneNo = entity.TransportCompanyPhoneNo,
            TransportCompanyFaxNo = entity.TransportCompanyFaxNo,
            md_DealerName = entity.md_DealerName,
            md_DealerPhoneNo = entity.md_DealerPhoneNo,
            md_DealerFaxNo = entity.md_DealerFaxNo,
            Details = entity.Details.Select(d => new CarDeliveryOrderDetailInputItem
            {
                CarId = d.CarId,
                StorageCode = d.StorageCode,
                DeliveryOutDate = d.DeliveryOutDate,
                DeliveryExpectedDate = d.DeliveryExpectedDate,
                DeliveryRemark = d.DeliveryRemark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarDeliveryOrderCreateReq model)
    {
        var existing = await deliveryService.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var upd = new CarDeliveryOrderUpdateReq
            {
                DeliveryAddress = model.DeliveryAddress,
                TransportCompanyName = model.TransportCompanyName,
                TransportCompanyPhoneNo = model.TransportCompanyPhoneNo,
                TransportCompanyFaxNo = model.TransportCompanyFaxNo,
                md_DealerName = model.md_DealerName,
                md_DealerPhoneNo = model.md_DealerPhoneNo,
                md_DealerFaxNo = model.md_DealerFaxNo,
                DeliveryRemark = model.Details?.FirstOrDefault()?.DeliveryRemark
            };
            var updated = await deliveryService.UpdateHQAsync(existing.DeliveryOrderNo, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật lệnh xuất xe {updated.DeliveryOrderNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.DeliveryOrderId = existing.Id;
            ViewBag.DeliveryOrderNo = existing.DeliveryOrderNo;
            ViewBag.DeliveryOrderStatus = existing.DeliveryOrderStatus;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await deliveryService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await deliveryService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarDeliveryOrderSearchFilter filter)
    {
        var bytes = await deliveryService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DeliveryOrder_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    [HttpGet]
    public async Task<IActionResult> ExportForHcare([FromQuery] CarDeliveryOrderSearchFilter filter)
    {
        var bytes = await deliveryService.ExportForHcareExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DeliveryOrder_Hcare_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1ConfirmHQ(int id, string deliveryOrderNo)
    {
        try
        {
            await deliveryService.Approve1ConfirmHQAsync(deliveryOrderNo, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 1 (P → A1) lệnh xuất xe {deliveryOrderNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1RejectHQ(int id, string deliveryOrderNo)
    {
        try
        {
            await deliveryService.Approve1RejectHQAsync(deliveryOrderNo, CurrentUser);
            TempData["Success"] = $"Đã từ chối cấp 1 (P → R) lệnh xuất xe {deliveryOrderNo} và mở khóa ChangeVIN.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2ConfirmHQ(int id, string deliveryOrderNo)
    {
        try
        {
            await deliveryService.Approve2ConfirmHQAsync(deliveryOrderNo, CurrentUser);
            TempData["Success"] = $"Đã duyệt cấp 2 (A1 → A2) lệnh xuất xe {deliveryOrderNo} và cập nhật Car_Car.DeliveryStatus='A'.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2RejectHQ(int id, string deliveryOrderNo)
    {
        try
        {
            await deliveryService.Approve2RejectHQAsync(deliveryOrderNo, CurrentUser);
            TempData["Success"] = $"Đã hoàn duyệt cấp 2 (A1 → P) lệnh xuất xe {deliveryOrderNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDeliveryEnd(int id, string deliveryOrderNo, string carId, DateTime deliveryEndDate, string? confirmRemark)
    {
        try
        {
            await deliveryService.ConfirmDeliveryEndAsync(deliveryOrderNo, new CarDeliveryOrderConfirmEndReq(carId, deliveryEndDate, confirmRemark), CurrentUser);
            TempData["Success"] = $"Đã xác nhận nhận xe {carId} (→ F) trên LXX {deliveryOrderNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDetailHQ(int id, string deliveryOrderNo, string carId)
    {
        try
        {
            await deliveryService.DeleteDetailHQAsync(deliveryOrderNo, carId, CurrentUser);
            TempData["Success"] = $"Đã xóa xe {carId} khỏi LXX {deliveryOrderNo}.";
            var remain = await deliveryService.GetByIdAsync(id);
            if (remain == null) return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadSelectionListsAsync()
    {
        var cars = await carCarService.SearchAsync(new CarCarSearchFilter { CancelStatus = "1", PageIndex = 0, PageSize = 200 });
        ViewBag.Cars = cars.Items;
    }
}
