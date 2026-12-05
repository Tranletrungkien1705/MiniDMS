using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Danh mục ngân hàng — port 1:1 MstBankController.cs — Mst_Bank.</summary>
[Authorize]
public class MstBankController(IMstBankService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstBankFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new MstBankCreateReq { BankCodeParent = "ALL", FlagActive = "1", FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "0", NumberOfGuaranteeExt = 15 });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstBankCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo ngân hàng '{created.BankCode}'.";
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
        return e == null ? NotFound() : View(e);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstBankUpdateReq
        {
            BankCodeParent = e.BankCodeParent, BankName = e.BankName, FlagPaymentBank = e.FlagPaymentBank,
            FlagMortageBank = e.FlagMortageBank, FlagMonitorBank = e.FlagMonitorBank, FlagActive = e.FlagActive,
            PhoneNo = e.PhoneNo, FaxNo = e.FaxNo, Address = e.Address, PICName = e.PICName, PICEmail = e.PICEmail,
            ProvinceCode = e.ProvinceCode, BenBankCode = e.BenBankCode, BizUserType = e.BizUserType,
            NumberOfGuaranteeExt = e.NumberOfGuaranteeExt, Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstBankUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.BankCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.BankCode}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.Item = e;
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa ngân hàng."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstBankFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Bank.xlsx");
}
