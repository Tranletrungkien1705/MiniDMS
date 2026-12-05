using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Danh mục tài khoản ngân hàng — port 1:1 MstBankAccountController.cs — Mst_BankAccount.</summary>
[Authorize]
public class MstBankAccountController(IMstBankAccountService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstBankAccountFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new MstBankAccountCreateReq { FlagActive = "1", FlagAccGrtClaim = "0" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstBankAccountCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo tài khoản '{created.AccountNo}'.";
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
        return View(new MstBankAccountUpdateReq
        {
            DealerCode = e.DealerCode, AccountName = e.AccountName, FlagAccGrtClaim = e.FlagAccGrtClaim,
            FlagActive = e.FlagActive, AccountNoHTC = e.AccountNoHTC
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstBankAccountUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.AccountNo, e.BankCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.AccountNo}'.";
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
    public async Task<IActionResult> Delete(string accountNo, string bankCode)
    {
        try { await service.DeleteAsync(accountNo, bankCode); TempData["Success"] = "Đã xóa tài khoản."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstBankAccountFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_BankAccount.xlsx");
}
