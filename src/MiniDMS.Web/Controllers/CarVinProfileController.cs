using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Hồ sơ VIN — port 1:1 CarVINProfileController.cs — Car_VIN (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarVinProfileController(ICarVinProfileService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarVinProfileSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string vin)
    {
        var e = await service.GetByVinAsync(vin);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdProfile(CarVinProfileUpdateItem item)
    {
        try
        {
            await service.UpdMultiProfileHQAsync([item], CurrentUser);
            TempData["Success"] = $"Đã cập nhật hồ sơ VIN {item.VIN}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Edit), new { vin = item.VIN });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdBillNo(CarVinProfileBillNoReq req)
    {
        try
        {
            await service.UpdBillNoHQAsync(req, CurrentUser);
            TempData["Success"] = $"Đã cập nhật BillNo/Giao HS cho VIN {req.VIN}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Edit), new { vin = req.VIN });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdInvFactory(CarVinProfileInvFactoryItem item)
    {
        try
        {
            await service.UpdMultiInvFactoryHQAsync([item], CurrentUser);
            TempData["Success"] = $"Đã cập nhật HĐ nhà máy cho VIN {item.VIN}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Edit), new { vin = item.VIN });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdCabin(CarVinProfileCabinItem item)
    {
        try
        {
            await service.UpdateMultiCabinHQAsync([item], CurrentUser);
            TempData["Success"] = $"Đã cập nhật hồ sơ Cabin cho VIN {item.VIN}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Edit), new { vin = item.VIN });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdInvTransferred(CarVinProfileInvTransferredItem item)
    {
        try
        {
            await service.UpdMultiInvTransferredHQAsync([item], CurrentUser);
            TempData["Success"] = $"Đã cập nhật HĐ chuyển giao cho VIN {item.VIN}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Edit), new { vin = item.VIN });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDateStart(CarVinProfileDateStartReq req, string vin)
    {
        try
        {
            await service.UpdateDateStartHQAsync(req, CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày hiệu lực bảo lãnh {req.GuaranteeNo} / {req.CarId}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Edit), new { vin });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdFlagDocReq(string vin, string flagDocReq = CarVinConst.Flag.Inactive)
    {
        try
        {
            await service.UpdMultiFlagDocReqHQAsync([new CarVinProfileFlagDocReqItem { VIN = vin, FlagDocReq = flagDocReq }], CurrentUser);
            TempData["Success"] = $"Đã cập nhật FlagDocReq={flagDocReq} cho VIN {vin}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index), new { VIN = vin });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarVinProfileSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_VINProfile_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
