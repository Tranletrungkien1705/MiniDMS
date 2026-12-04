using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý VIN xe — port 1:1 CarVINController.cs — Car_VIN (2023.3.DMS.Sales, 61 actions).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details + 5 thao tác mutation) và nhóm POST Search mirror nguồn.
/// </summary>
[Authorize]
public class CarVinController(ICarVinService carVinService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarVinSearchFilter filter)
    {
        var result = await carVinService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CarVin
        {
            TypeCB = CarVinConst.TypeCB.BinhThuong,
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            FlagRepair = CarVinConst.Flag.Inactive,
            FlagSellOSHTC = CarVinConst.Flag.Inactive,
            FlagInvoiceAdj = CarVinConst.Flag.Inactive,
            FlagDocReq = CarVinConst.Flag.Inactive,
            DocumentsStatus = "P"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarVin model)
    {
        try
        {
            var created = await carVinService.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo VIN {created.VIN}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await carVinService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarVin model)
    {
        try
        {
            var updated = await carVinService.UpdateFullAsync(id, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật VIN {updated.VIN}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            model.Id = id;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await carVinService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    // ── 5 Mutation nghiệp vụ từ màn Details (port 1:1 CarVINController.cs → Biz LIVE) ──

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateActualSpec(int id, string vin, string actualSpec, string? serialNo, string? avnCode, DateTime? avnDate, string? avnScreenSerialNo)
    {
        try
        {
            await carVinService.UpdateActualSpecAsync(new CarVinUpdateActualSpecReq(vin, actualSpec, serialNo, avnCode, avnDate, avnScreenSerialNo), CurrentUser);
            TempData["Success"] = $"Đã cập nhật ActualSpec/AVN cho VIN {vin}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTypeCB(int id, string vin, string loaiThung, string actualSpec, string? serialNo, string inspectionDate)
    {
        try
        {
            await carVinService.UpdateTypeCBAsync(new CarVinUpdateTypeCBReq(vin, loaiThung, actualSpec, serialNo, inspectionDate), CurrentUser);
            TempData["Success"] = $"Đã hoàn tất đóng thùng (TypeCB='Y') cho VIN {vin}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateXnkPrice(int id, string vin, decimal? tcgUnitPrice, string? flagSellOsHtc)
    {
        try
        {
            await carVinService.UpdateXnkUnitPriceAsync([new CarVinUpdateXnkPriceItem(vin, tcgUnitPrice, flagSellOsHtc)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật giá TCG cho VIN {vin}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDocDeliveryReqDate(int id, string vin, DateTime? docDeliveryReqDate)
    {
        try
        {
            await carVinService.UpdateDocDeliveryReqDateAsync([new CarVinUpdateDocReqDateItem(vin, docDeliveryReqDate)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày yêu cầu giao hồ sơ cho VIN {vin}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateXnkInfo(int id, string vin, DateTime? storeDate, DateTime? cqStartDate, DateTime? cqEndDate, DateTime? customsClearanceDate, DateTime? coDate, string? remark, string? storageCodeInit, DateTime? cqExpectedDate, string? coNo)
    {
        try
        {
            await carVinService.UpdateXnkInfoAsync([new CarVinUpdateXnkInfoItem(vin, storeDate, cqStartDate, cqEndDate, customsClearanceDate, coDate, remark, storageCodeInit, cqExpectedDate, coNo)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật thông tin XNK cho VIN {vin}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await carVinService.DeleteAsync(id);
            TempData["Success"] = "Đã xóa bản ghi VIN.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    // ── Nhóm endpoint POST-only mirror quy ước ClientGate CarVINController.cs ──

    [HttpPost]
    public async Task<IActionResult> SearchHQForXNK([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHHQForXNK([FromForm] CarVinSearchFilter filter)
    {
        filter.FlagDataWH = CarVinConst.Flag.Active;
        return Json(await carVinService.SearchAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> SearchAvailVinForMapVinHQ([FromForm] CarVinSearchFilter filter)
    {
        filter.FlagAvailableForMap = CarVinConst.Flag.Active;
        return Json(await carVinService.SearchAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> SearchForUpdTypeCBHQ([FromForm] CarVinSearchFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.TypeCB)) filter.TypeCB = CarVinConst.TypeCB.ChuaDongThung;
        return Json(await carVinService.SearchAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> SearchWHForStoCBReqHQ([FromForm] CarVinSearchFilter filter)
    {
        if (string.Equals(filter.TypeCB, "1", StringComparison.OrdinalIgnoreCase)) filter.TypeCB = CarVinConst.TypeCB.ChuaDongThung;
        else if (string.Equals(filter.TypeCB, "0", StringComparison.OrdinalIgnoreCase)) filter.TypeCB = null;
        return Json(await carVinService.SearchAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> SearchWHForStoRearrangeHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForStoRearrangeCBHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForTKHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForRDReqRedeemHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForRDReqInvoiceHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForTCGInvoiceHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForHTCInvoiceHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchForPmtAVN([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchForPmtTransportInsHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForYCVTDTHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForYCVTNBHQ([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForPRDPaymentReqDiscountDL([FromForm] CarVinSearchFilter filter)
        => Json(await carVinService.SearchAsync(filter));
}
