using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Đề nghị hủy hợp đồng bán lẻ — port 1:1 DlrContractCancelController.cs — Dlr_ContractCancel.
/// </summary>
[Authorize]
public class DlrContractCancelController(IDlrContractCancelService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrContractCancelSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlrContractCancelCreateReq
        {
            ContractCNo = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            Cars = [new DlrContractCancelCarInput { DlrContractNo = "HD-BL-001", CtrCarId = "CTRCAR-001", CtrCTDNo = "LYDO-01", CtrCType = "RC1", ModelCode = "BN7I-CKD" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrContractCancelCreateReq model)
    {
        model.Cars = (model.Cars ?? []).Where(c => !string.IsNullOrWhiteSpace(c.CtrCarId) || !string.IsNullOrWhiteSpace(c.DlrContractNo)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo ĐN hủy HĐBL {created.ContractCNo} ({created.Cars.Count} xe).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Cars.Count == 0) model.Cars.Add(new DlrContractCancelCarInput());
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
    public async Task<IActionResult> Export([FromQuery] DlrContractCancelSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_ContractCancel_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
