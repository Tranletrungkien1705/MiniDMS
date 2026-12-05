using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Xe lái thử — port 1:1 CarTestCarController.cs — Car_TestCar (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class CarTestCarController(ICarTestCarService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarTestCarSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new CarTestCarCreateReq
        {
            TestCarCode = seq,
            DealerCode = "VS058",
            MD_DealerName = "Hyundai Bình Dương",
            Details = [new CarTestCarDtlInput { CarId = "2605C64656BN7I-CKD", EffDateStart = DateTime.Today, EffDateEnd = DateTime.Today.AddDays(90) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarTestCarCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị xe lái thử {created.TestCarCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new CarTestCarDtlInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.TestCarId = e.Id;
        ViewBag.TestCarCode = e.TestCarCode;
        return View(new CarTestCarCreateReq
        {
            TestCarCode = e.TestCarCode,
            DealerCode = e.DealerCode,
            MD_DealerName = e.MD_DealerName,
            Remark = e.Remark,
            Details = e.Details.Select(d => new CarTestCarDtlInput { CarId = d.CarId, EffDateStart = d.EffDateStart, EffDateEnd = d.EffDateEnd }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarTestCarCreateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            await service.UpdateDLAsync(e.TestCarCode, new CarTestCarUpdateReq
            {
                DealerCode = model.DealerCode,
                MD_DealerName = model.MD_DealerName,
                Remark = model.Remark,
                Details = model.Details
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật đề nghị {e.TestCarCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.TestCarId = id;
            ViewBag.TestCarCode = e.TestCarCode;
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
    public async Task<IActionResult> ApproveA(int id, string testCarCode)
    {
        try { await service.ApproveAHQAsync(testCarCode, CurrentUser); TempData["Success"] = $"Đã duyệt A đề nghị {testCarCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveF(int id, string testCarCode)
    {
        try { await service.ApproveFHQAsync(testCarCode, CurrentUser); TempData["Success"] = $"Đã hoàn thành F đề nghị {testCarCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string testCarCode)
    {
        try { await service.RejectHQAsync(testCarCode, CurrentUser); TempData["Success"] = $"Đã từ chối đề nghị {testCarCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectDtl(int id, string testCarCode, string carId)
    {
        try { await service.RejectDtlHQAsync(testCarCode, [carId], CurrentUser); TempData["Success"] = $"Đã từ chối chi tiết xe {carId}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDtl(int id, string testCarCode, string carId)
    {
        try { await service.CancelDtlHQAsync(testCarCode, [carId], CurrentUser); TempData["Success"] = $"Đã hủy xe lái thử {carId}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string testCarCode)
    {
        try { await service.DeleteDLAsync(testCarCode, CurrentUser); TempData["Success"] = $"Đã xóa đề nghị {testCarCode}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] CarTestCarSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_TestCar_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
