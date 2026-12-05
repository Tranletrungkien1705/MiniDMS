using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Lệnh thu hồi xe — port 1:1 StoCarRetrieveController.cs — Sto_CarRetrieve.
/// </summary>
[Authorize]
public class StoCarRetrieveController(IStoCarRetrieveService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoCarRetrieveSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new StoCarRetrieveCreateReq
        {
            RetrieveOrderNo = seq,
            DealerCode = "VS058",
            md_DealerName = "Hyundai Bình Dương",
            Details = [new StoCarRetrieveDtlInput { CarId = "2605C64656BN7I-CKD", StorageCode = "KHO-NB", ExpectedStartDate = DateTime.Today, ExpectedEndDate = DateTime.Today.AddDays(3) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoCarRetrieveCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo lệnh thu hồi {created.RetrieveOrderNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new StoCarRetrieveDtlInput());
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
    public async Task<IActionResult> Approve(int id, string retrieveOrderNo, bool reject = false)
    {
        try { await service.ApproveHQAsync(retrieveOrderNo, reject, CurrentUser); TempData["Success"] = reject ? $"Đã từ chối {retrieveOrderNo}." : $"Đã duyệt {retrieveOrderNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDetail(int id, string retrieveOrderNo, string carId)
    {
        try
        {
            await service.DeleteDtlHQAsync(retrieveOrderNo, carId, CurrentUser);
            TempData["Success"] = $"Đã xóa chi tiết xe {carId}.";
            var remain = await service.GetByIdAsync(id);
            return remain == null ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] StoCarRetrieveSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_CarRetrieve_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
