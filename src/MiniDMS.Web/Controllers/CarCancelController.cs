using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Hủy xe — port 1:1 CarCancelController.cs — Car_Car (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarCancelController(ICarCancelService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarCancelSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(CarCancelCreateReq req)
    {
        try
        {
            var car = await service.CancelHQAsync(req, CurrentUser);
            TempData["Success"] = $"Đã hủy xe {car.CarId} ({car.CarCancelType}).";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateFlagHQ(string carId, CarCancelUpdateFlagReq req)
    {
        try
        {
            var car = await service.UpdateFlagHQAsync(carId, req, CurrentUser);
            TempData["Success"] = $"Đã cập nhật cờ xe {car.CarId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Index), new { FlagActive = "ALL", CarId = carId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ActiveHQ(string carId)
    {
        try
        {
            await service.ActiveBatchHQAsync([carId], CurrentUser);
            TempData["Success"] = $"Đã phục hồi xe {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Index), new { FlagActive = "ALL", CarId = carId });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarCancelSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CarCancel_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
