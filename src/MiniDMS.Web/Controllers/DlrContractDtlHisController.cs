using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Lịch sử chi tiết hợp đồng bán lẻ — port 1:1 DlrContractDtlHisController.cs — Dlr_ContractDtlHis.
/// </summary>
[Authorize]
public class DlrContractDtlHisController(IDlrContractDtlHisService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrContractDtlHisSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var items = await service.GetByIdAsync(id);
        if (items.Count == 0) return NotFound();
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrContractDtlHisSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_ContractDtlHis_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
