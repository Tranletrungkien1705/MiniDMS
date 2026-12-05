using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Khách hàng đại lý — port 1:1 DLSDealerCustomerController.cs — DLS_DealerCustomer.
/// </summary>
[Authorize]
public class DlsDealerCustomerController(IDlsDealerCustomerService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlsDealerCustomerSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlsDealerCustomerCreateReq
        {
            CustomerCode = seq,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương",
            Gender = DlsDealerCustomerConst.Genders.Male,
            ProvinceCode = "74",
            DistrictCode = "718",
            CustomerBaseCode = "WALKIN",
            CustomerType = DlsDealerCustomerConst.CustomerTypes.Individual
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlsDealerCustomerCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo khách hàng {created.CustomerCode} ({created.FullName}).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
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
        ViewBag.CustomerId = e.Id;
        ViewBag.CustomerCode = e.CustomerCode;
        return View(new DlsDealerCustomerUpdateReq
        {
            FullName = e.FullName,
            FullNameEN = e.FullNameEN,
            Gender = e.Gender,
            Address = e.Address,
            PhoneNo = e.PhoneNo,
            TaxCode = e.TaxCode,
            ProvinceCode = e.ProvinceCode,
            ProvinceName = e.ProvinceName,
            DistrictCode = e.DistrictCode,
            DistrictName = e.DistrictName,
            CustomerBaseCode = e.CustomerBaseCode,
            Email = e.Email,
            IDCardType = e.IDCardType,
            IDCardNo = e.IDCardNo,
            DriverLicenseNo = e.DriverLicenseNo,
            CustomerType = e.CustomerType,
            FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlsDealerCustomerUpdateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var updated = await service.UpdateAsync(existing.CustomerCode, model, CurrentUser, isAdmin: false);
            TempData["Success"] = $"Đã cập nhật khách hàng {updated.CustomerCode}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.CustomerId = existing.Id;
            ViewBag.CustomerCode = existing.CustomerCode;
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string customerCode)
    {
        try { await service.DeleteAsync(customerCode); TempData["Success"] = $"Đã xóa khách hàng {customerCode}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlsDealerCustomerSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLS_DealerCustomer_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
