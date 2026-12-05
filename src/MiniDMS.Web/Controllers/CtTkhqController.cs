using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Tờ khai hải quan — port 1:1 CTTKHQController.cs — CT_TKHQ (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CtTkhqController(ICtTkhqService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CtTkhqSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
        => View(new CtTkhqCreateReq
        {
            DeclarationNo = $"TK-{DateTime.Now:yyMMdd}-01",
            PortCode = "HP",
            OpenDate = DateTime.Today,
            Vins = ["RLUGT41DBST012694"]
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CtTkhqCreateReq model, string? vinsText)
    {
        if (!string.IsNullOrWhiteSpace(vinsText))
            model.Vins = vinsText.Split([',', ';', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        model.Vins = (model.Vins ?? []).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo tờ khai {created.Tkhq.DeclarationNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Tkhq.Id });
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
        var dto = await service.GetByIdAsync(id);
        if (dto == null) return NotFound();
        return View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTaxPaymentDateHQ(int id, string declarationNo, DateTime? taxPaymentDate)
    {
        try
        {
            await service.UpdateTaxPaymentDateHQAsync([new CtTkhqTaxPaymentItem { DeclarationNo = declarationNo, TaxPaymentDate = taxPaymentDate }], CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày nộp thuế tờ khai {declarationNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string declarationNo)
    {
        try
        {
            await service.DeleteHQAsync(declarationNo, CurrentUser);
            TempData["Success"] = $"Đã xóa tờ khai {declarationNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CtTkhqSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_TKHQ_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
