using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Danh sách đề nghị giấy tờ TCG — port 1:1 CarDocReqTCGListController.cs — Car_DocReqTCGList (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarDocReqTcgListController(ICarDocReqTcgListService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarDocReqTcgSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CarDocReqTcgCreateReq
        {
            DRTCGListCode = seq,
            Details = [new CarDocReqTcgDtlInput { VIN = "RLUGT41DBST012693", CarId = "2605C64655BN7I-CKD", DealerCode = "VS058" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarDocReqTcgCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị giấy tờ TCG {created.DRTCGListCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarDocReqTcgDtlInput());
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
    public async Task<IActionResult> Approve2Dtl(int id, string drTcgListCode, string vin)
    {
        try { await service.Approve2DtlHQAsync(drTcgListCode, vin, CurrentUser); TempData["Success"] = $"Đã duyệt C2 VIN {vin}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string drTcgListCode, string vin)
    {
        try { await service.DeleteDtlDLAsync([new CarDocReqTcgDtlKey { DRTCGListCode = drTcgListCode, VIN = vin }], CurrentUser); TempData["Success"] = $"Đã xóa chi tiết VIN {vin}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarDocReqTcgSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DocReqTCGList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
