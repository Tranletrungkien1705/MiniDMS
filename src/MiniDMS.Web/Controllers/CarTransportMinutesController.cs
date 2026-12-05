using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Biên bản bàn giao xe (BBBG) — port 1:1 CarTransportMinutesController.cs — Car_TransportMinutes (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarTransportMinutesController(ICarTransportMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarTransportMinutesSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CarTransportMinutesCreateReq
        {
            TransportMinutesNo = seq,
            DealerCode = "VS058",
            TransportMinutesDate = DateTime.Today,
            Details = [new CarTransportMinutesDtlInput { CarId = "2605C64655BN7I-CKD", GuaranteeNo = "BL-2026-001", BankCode = "TCB" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarTransportMinutesCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo BBBG {created.TransportMinutesNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarTransportMinutesDtlInput());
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
    public async Task<IActionResult> Approve1DL(int id, string transportMinutesNo)
    {
        try { await service.Approve1DLAsync(transportMinutesNo, null, CurrentUser); TempData["Success"] = $"ĐL đã ký duyệt BBBG {transportMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HtcAppr1(int id, string transportMinutesNo)
    {
        try { await service.HTCAppr1HQAsync(transportMinutesNo, CurrentUser); TempData["Success"] = $"HTC đã duyệt C1 BBBG {transportMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string transportMinutesNo)
    {
        try { await service.Approve2HQAsync(transportMinutesNo, null, CurrentUser); TempData["Success"] = $"HTC đã duyệt C2 BBBG {transportMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HtcApprSpecial(int id, string transportMinutesNo)
    {
        try { await service.HTCApprSpecialHQAsync(transportMinutesNo, CurrentUser); TempData["Success"] = $"HTC đã duyệt đặc biệt BBBG {transportMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HtcCancel(int id, string transportMinutesNo)
    {
        try { await service.HTCCancelHQAsync(transportMinutesNo, CurrentUser); TempData["Success"] = $"HTC đã hủy BBBG {transportMinutesNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string transportMinutesNo)
    {
        try { await service.DeleteDLAsync(transportMinutesNo, CurrentUser); TempData["Success"] = $"Đã xóa BBBG {transportMinutesNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarTransportMinutesSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_TransportMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
