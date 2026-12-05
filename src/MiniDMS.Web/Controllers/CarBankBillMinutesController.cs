using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Biên bản bàn giao hối phiếu ngân hàng — port 1:1 CarBankBillMinutesController.cs — Car_BankBillMinutes (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarBankBillMinutesController(ICarBankBillMinutesService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarBankBillMinutesSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CarBankBillMinutesCreateReq
        {
            BankBillMnNo = seq,
            BankBillDate = DateTime.Today,
            Details = [new CarBankBillMinutesDtlInputItem { VIN = "RLUGT41DBST012693" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarBankBillMinutesCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên bản hối phiếu {created.BankBillMnNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarBankBillMinutesDtlInputItem());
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
    public async Task<IActionResult> PrintHQ(int id, string bankBillMnNo)
    {
        try
        {
            await service.PrintHQAsync(bankBillMnNo, CurrentUser);
            TempData["Success"] = $"Đã ghi nhận ngày in biên bản {bankBillMnNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string bankBillMnNo)
    {
        try
        {
            await service.DeleteHQAsync(bankBillMnNo, CurrentUser);
            TempData["Success"] = $"Đã xóa biên bản {bankBillMnNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarBankBillMinutesSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_BankBillMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
