using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// MVC Controller cho màn hình Pivot Dự kiến có Lệnh xuất xe (port 1:1 FrmPivotDuKienCoLXX.cs — Car_DeliveryOrderExpect).
/// </summary>
[Authorize]
public class PivotDuKienCoLXXController(IPivotLxxExpectService pivotSvc) : Controller
{
    [HttpGet("/PivotDuKienCoLXX")]
    [HttpGet("/FrmPivotDuKienCoLXX")]
    public async Task<IActionResult> Index([FromQuery] PivotLxxExpectFilterDto filter)
    {
        ViewBag.Filter = filter;
        try
        {
            var result = await pivotSvc.GetPivotAsync(filter);
            return View(result);
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            return View(new PivotLxxExpectResultDto());
        }
    }
}
