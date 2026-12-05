using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Thư tín dụng LC — port 1:1 CTLCController.cs — CT_LC (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CtLcController(ICtLcService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CtLcSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
        => View(new CtLcCreateReq
        {
            LCNo = $"LC-{DateTime.Now:yyMMdd}-01",
            ContractNo = "HDN-2026-001",
            BankName = "Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)"
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CtLcCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo LC {created.LCNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(string lcNo)
    {
        try
        {
            await service.DeleteHQAsync(lcNo, CurrentUser);
            TempData["Success"] = $"Đã xóa LC {lcNo}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CtLcSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_LC_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
