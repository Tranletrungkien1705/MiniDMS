using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Hợp đồng ngoại — port 1:1 CTContractOverseaController.cs — CT_ContractOversea (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CtContractOverseaController(ICtContractOverseaService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CtContractOverseaSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
        => View(new CtContractOverseaCreateReq
        {
            ContractNo = $"HDN-{DateTime.Now:yyMMdd}-01",
            Details = [new CtContractOverseaDetailInputItem { RefNo = "PI-2026-002", LCTemp = "LCT-2026-002", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", Quantity = 5, PortCode = "HP", PlantCode = "HTMV" }]
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CtContractOverseaCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.RefNo) || !string.IsNullOrWhiteSpace(d.LCTemp)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo hợp đồng ngoại {created.ContractNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CtContractOverseaDetailInputItem());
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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string contractNo)
    {
        try
        {
            await service.DeleteHQAsync(contractNo, CurrentUser);
            TempData["Success"] = $"Đã xóa hợp đồng ngoại {contractNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CtContractOverseaSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_ContractOversea_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
