using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Thanh toán bảo hiểm vận chuyển — port 1:1 PmtTransportInsController.cs — Pmt_TransportIns.
/// </summary>
[Authorize]
public class PmtTransportInsController(IPmtTransportInsService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtTransportInsSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new PmtTransportInsCreateReq
        {
            TransportInsNo = seq,
            PmtMonth = DateTime.Now.ToString("yyyy-MM"),
            PmtMonthView = DateTime.Now.ToString("MM/yyyy"),
            Details = [new PmtTransportInsDtlInput { VIN = "RLUGT41DBST018249", TransportCost = 2_500_000m, InsuranceCost = 1_000_000m, PriceCar = 515_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtTransportInsCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo chứng từ BHVC {created.TransportInsNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtTransportInsDtlInput());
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
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.InsId = e.Id;
        ViewBag.TransportInsNo = e.TransportInsNo;
        return View(new PmtTransportInsUpdateReq
        {
            PmtMonth = e.PmtMonth,
            PmtMonthView = e.PmtMonthView,
            VAT = e.VAT,
            Remark = e.Remark,
            FilePath = e.FilePath,
            Details = e.Details.Select(d => new PmtTransportInsDtlInput
            {
                VIN = d.VIN,
                DlvMnNo = d.DlvMnNo,
                CarId = d.CarId,
                TransportCost = d.TransportCost,
                InsuranceCost = d.InsuranceCost,
                DelayPenaty = d.DelayPenaty,
                PriceCar = d.PriceCar,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtTransportInsUpdateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        if (model.Details != null)
        {
            model.Details = model.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
            if (model.Details.Count == 0) model.Details = null;
        }
        try
        {
            var updated = await service.UpdateHQAsync(existing.TransportInsNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật chứng từ {updated.TransportInsNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.InsId = existing.Id;
            ViewBag.TransportInsNo = existing.TransportInsNo;
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1(int id, string transportInsNo)
    {
        try { await service.Approve1HQAsync(transportInsNo, CurrentUser); TempData["Success"] = $"Đã duyệt C1 {transportInsNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2(int id, string transportInsNo)
    {
        try { await service.Approve2HQAsync(transportInsNo, CurrentUser); TempData["Success"] = $"Đã duyệt C2 {transportInsNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TCMSSign(int id, string transportInsNo, string? filePath)
    {
        try { await service.TCMSApproveAndSignHQAsync(transportInsNo, filePath, CurrentUser); TempData["Success"] = $"TCMS đã ký {transportInsNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HTVSign(int id, string transportInsNo, string? filePath)
    {
        try { await service.HTVApproveAndSignHQAsync(transportInsNo, filePath, CurrentUser); TempData["Success"] = $"HTV đã ký hoàn tất {transportInsNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string transportInsNo)
    {
        try { await service.CancelHQAsync(transportInsNo, CurrentUser); TempData["Success"] = $"Đã hủy {transportInsNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string transportInsNo)
    {
        try { await service.DeleteHQAsync(transportInsNo); TempData["Success"] = $"Đã xóa {transportInsNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtTransportInsSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_TransportIns_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
