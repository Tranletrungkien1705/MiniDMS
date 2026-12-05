using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý hồ sơ lái thử xe — port 1:1 DlrDriveTestController.cs — Dlr_DriveTest.
/// </summary>
[Authorize]
public class DlrDriveTestController(IDlrDriveTestService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrDriveTestSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlrDriveTestCreateReq
        {
            DriveTestCode = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            ModelCode = "BN7I-CKD",
            DriveDTime = DateTime.Today,
            CustomerCode = "KH-VS058-002",
            DriverLicenseNo = "GPLX-790999888",
            FlagActive = CarVinConst.Flag.Active
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrDriveTestCreateReq model)
    {
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo hồ sơ lái thử {created.DriveTestCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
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
        ViewBag.DriveTestId = e.Id;
        ViewBag.DriveTestCode = e.DriveTestCode;
        return View(new DlrDriveTestUpdateReq
        {
            DriverTestGroup = e.DriverTestGroup,
            DriverTestType = e.DriverTestType,
            ModelCode = e.ModelCode,
            ModelName = e.ModelName,
            DrvTestPlateNo = e.DrvTestPlateNo,
            DriveDTime = e.DriveDTime,
            FullName = e.FullName,
            PhoneNo = e.PhoneNo,
            Email = e.Email,
            DriverLicenseNo = e.DriverLicenseNo,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrDriveTestUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateHQAsync(e.DriveTestCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật hồ sơ {e.DriveTestCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.DriveTestId = id;
            ViewBag.DriveTestCode = e.DriveTestCode;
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
    public async Task<IActionResult> Approve(int id, string driveTestCode, bool reject = false)
    {
        try { await service.ApproveHQAsync(driveTestCode, reject, CurrentUser); TempData["Success"] = reject ? $"Đã từ chối {driveTestCode}." : $"Đã duyệt {driveTestCode}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string driveTestCode)
    {
        try { await service.DeleteHQAsync(driveTestCode, CurrentUser); TempData["Success"] = $"Đã xóa {driveTestCode}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrDriveTestSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_DriveTest_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
