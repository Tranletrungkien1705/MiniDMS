using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Mẫu in hợp đồng bán lẻ đại lý — port 1:1 DlrMstDealerContractFormPrintController.cs — Dlr_Mst_DealerContractFormPrint.
/// </summary>
[Authorize]
public class DlrMstDealerContractFormPrintController(IDlrMstDealerContractFormPrintService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrMstDealerContractFormPrintSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DlrMstDealerContractFormPrintSaveReq
        {
            TempPrint = $"TPL-{DateTime.Now:yyMMddHHmm}",
            TempPrintType = DlrMstDealerContractFormPrintConst.TempPrintTypeConst.DlrContract,
            FlagActive = "1"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrMstDealerContractFormPrintSaveReq model)
    {
        try
        {
            var saved = await service.SaveAsync(model, CurrentUser);
            TempData["Success"] = $"Đã lưu mẫu in '{saved.TempPrint}'.";
            return RedirectToAction(nameof(Details), new { id = saved.Id });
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
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new DlrMstDealerContractFormPrintSaveReq
        {
            TempPrint = e.TempPrint,
            DealerCode = e.DealerCode,
            TempPrintType = e.TempPrintType,
            TempPrintName = e.TempPrintName,
            TempPrintBody = e.TempPrintBody,
            Remark = e.Remark,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrMstDealerContractFormPrintSaveReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.TempPrint = e.TempPrint;
        try
        {
            await service.SaveAsync(model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật mẫu in '{e.TempPrint}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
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
    public async Task<IActionResult> Delete(int id, string tempPrint)
    {
        try
        {
            await service.DeleteAsync(tempPrint, CurrentUser);
            TempData["Success"] = $"Đã xóa mẫu in '{tempPrint}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrMstDealerContractFormPrintSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_Mst_DealerContractFormPrint_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
