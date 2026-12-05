using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Chốt danh sách nhân viên bán hàng theo tháng — port 1:1 HRSalesManOfMonthController.cs — HR_SalesManOfMonth.
/// </summary>
[Authorize]
public class HRSalesManOfMonthController(IHRSalesManOfMonthService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] HRSalesManOfMonthSearchFilter filter)
    {
        ViewBag.Filter = filter;
        try
        {
            return View(await service.SearchHQAsync(filter));
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(new PagedResult<MiniDMS.Models.Entities.HRSalesManOfMonth>([], 0, 0, 50));
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new HRSalesManOfMonthCreateReq
        {
            DealerCode = "VS058",
            HRMonth = DateTime.Today.ToString("yyyy-MM"),
            Details = [new HRSalesManOfMonthDtlInput { SMCode = "SM-NEW-01", SMName = "Nhân viên mẫu", SMFlagActive = "1" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HRSalesManOfMonthCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SMCode)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã chốt NVBH tháng '{created.HRMonth}' cho '{created.DealerCode}'.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new HRSalesManOfMonthDtlInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new HRSalesManOfMonthUpdateReq
        {
            Details = e.Details.Select(d => new HRSalesManOfMonthDtlInput
            {
                SMCode = d.SMCode,
                SMHyundaiCode = d.SMHyundaiCode,
                SMName = d.SMName,
                SMGender = d.SMGender,
                SMDateOfBirth = d.SMDateOfBirth,
                IdentityCardNo = d.IdentityCardNo,
                SMPhoneNo = d.SMPhoneNo,
                SMEmail = d.SMEmail,
                SMAddress = d.SMAddress,
                DepartmentCode = d.DepartmentCode,
                DepartmentName = d.DepartmentName,
                SMPosition = d.SMPosition,
                SMPositionCode = d.SMPositionCode,
                SMType = d.SMType,
                SMTypeName = d.SMTypeName,
                CertificateCode = d.CertificateCode,
                EffEndCertificate = d.EffEndCertificate,
                SMFlagActive = d.SMFlagActive,
                DaysOfService = d.DaysOfService,
                DealerSaleCode = d.DealerSaleCode,
                DealerSaleName = d.DealerSaleName,
                Remark = d.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HRSalesManOfMonthUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SMCode)).ToList();
        try
        {
            await service.UpdateHQAsync(e.DealerCode, e.HRMonth, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật chốt NVBH '{e.DealerCode}' ({e.HRMonth}).";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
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
    public async Task<IActionResult> Delete(int id, string dealerCode, string hrMonth)
    {
        try
        {
            await service.DeleteHQAsync(dealerCode, hrMonth, CurrentUser);
            TempData["Success"] = $"Đã xóa chốt NVBH '{dealerCode}' ({hrMonth}).";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] HRSalesManOfMonthSearchFilter filter)
        => File(await service.ExportHQAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"HR_SalesManOfMonth_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
