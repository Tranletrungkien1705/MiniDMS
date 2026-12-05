using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Nhật ký dịch vụ xe giao dịch bán lẻ — port 1:1 DLSLogCarSvController.cs — DLS_LogCarSv.
/// </summary>
[Authorize]
public class DLSLogCarSvController(IDLSLogCarSvService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DLSLogCarSvSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new DLSLogCarSvCreateReq { DealerCode = "VS058", FuncCode = "DLS_Deal_Approve_DL", ErrCode = "0" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DLSLogCarSvCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã ghi nhật ký #{created.AutoID} cho VIN {created.VIN}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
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

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DLSLogCarSvSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLS_LogCarSv_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
