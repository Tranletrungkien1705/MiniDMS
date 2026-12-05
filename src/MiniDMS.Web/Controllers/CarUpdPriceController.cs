using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Cập nhật giá xe thực tế — port 1:1 CarUpdPriceController.cs — Car_Car (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarUpdPriceController(ICarUpdPriceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarUpdPriceSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePriceHQ(CarUpdPriceReq req, bool bySales = false)
    {
        try
        {
            var car = await service.UpdatePriceHQAsync(req, bySales, CurrentUser);
            TempData["Success"] = $"Đã cập nhật giá xe {car.CarId} -> {car.UnitPriceActual:N0} đ.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Index), new { CarId = req.CarId });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarUpdPriceSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CarUpdPrice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet]
    public IActionResult ExportTemplate()
        => File(service.ExportTemplateExcel(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CarUpdPrice_Template.xlsx");
}
