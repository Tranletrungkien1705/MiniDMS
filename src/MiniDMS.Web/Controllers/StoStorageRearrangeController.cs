using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Lệnh điều chuyển kho — port 1:1 StoStorageRearrangeController.cs — Sto_StorageRearrange.
/// </summary>
[Authorize]
public class StoStorageRearrangeController(IStoStorageRearrangeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoStorageRearrangeSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new StoStorageRearrangeCreateReq
        {
            StorageRearrangeNo = seq,
            Details = [new StoStorageRearrangeDtlInput { VIN = "RLUGT41DBST018250", StorageCodeTo = "KHO-MN", ExpectedStartDate = DateTime.Today, ExpectedEndDate = DateTime.Today.AddDays(2) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoStorageRearrangeCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo lệnh điều chuyển {created.StorageRearrangeNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoStorageRearrangeDtlInput());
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
    public async Task<IActionResult> Approve1(int id, string storageRearrangeNo, bool reject = false, string? remark = null)
    {
        try { await service.Approve1HQAsync(storageRearrangeNo, reject, remark, CurrentUser); TempData["Success"] = reject ? $"Đã từ chối {storageRearrangeNo}." : $"Đã duyệt C1 {storageRearrangeNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2(int id, string storageRearrangeNo, bool rejectToPending = false, string? remark = null)
    {
        try { await service.Approve2HQAsync(storageRearrangeNo, rejectToPending, remark, CurrentUser); TempData["Success"] = rejectToPending ? $"Đã trả về P {storageRearrangeNo}." : $"Đã duyệt C2 {storageRearrangeNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoStorageRearrangeSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_StorageRearrange_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
