using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Bảng tính CPTC & CKTT — port 1:1 CalcFnExpPmDcController.cs — DMS40_FnExp_Calc_FnExp_PmDc (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CalcFnExpPmDcController(ICalcFnExpPmDcService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CalcFnExpPmDcSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync("VS058");
        return View(new CalcFnExpPmDcCreateReq
        {
            CaNo = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            TermPrevFrom = DateTime.Today.AddDays(-45),
            TermPrevTo = DateTime.Today.AddDays(-16),
            TermFrom = DateTime.Today.AddDays(-15),
            TermTo = DateTime.Today,
            FnExpPercent = 8.5m,
            PmtDsTCGPercent = 4.2m,
            Details = [new CalcFnExpPmDcDtlInput { CarId = "2605C64655BN7I-CKD", DealerCode = "VS058" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CalcFnExpPmDcCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo bảng tính CPTC/CKTT {created.CaNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CalcFnExpPmDcDtlInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var dto = await service.GetByIdAsync(id);
        if (dto == null) return NotFound();
        return View(dto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDL(int id, string caNo)
    {
        try { await service.ConfirmMultiDLAsync([caNo], CurrentUser); TempData["Success"] = $"ĐL đã xác nhận C1 bảng tính {caNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve1HQ(int id, string caNo)
    {
        try { await service.ApproveMultiHQAsync([caNo], CurrentUser); TempData["Success"] = $"HTC đã duyệt C1 bảng tính {caNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2HQ(int id, string caNo)
    {
        try { await service.Approve2HQAsync(caNo, null, null, CurrentUser); TempData["Success"] = $"HTC đã ký C2 bảng tính {caNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve2DL(int id, string caNo)
    {
        try { await service.Approve2DLAsync(caNo, CurrentUser); TempData["Success"] = $"ĐL đã ký C2 hoàn tất bảng tính {caNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(int id, string caNo)
    {
        try { await service.CancelMultiHQAsync([caNo], CurrentUser); TempData["Success"] = $"HTC đã hủy duyệt bảng tính {caNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHQ(int id, string caNo)
    {
        try
        {
            await service.DeleteHQAsync(caNo, CurrentUser);
            TempData["Success"] = $"Đã xóa bảng tính {caNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CalcFnExpPmDcSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CalcFnExpPmDc_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
