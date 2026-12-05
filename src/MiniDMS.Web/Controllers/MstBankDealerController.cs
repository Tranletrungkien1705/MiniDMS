using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Ngân hàng liên kết đại lý — port 1:1 MstBankDealerController.cs — Mst_BankDealer.</summary>
[Authorize]
public class MstBankDealerController(IMstBankDealerService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstBankDealerFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new MstBankDealerCreateReq { FlagActive = "1", FlagBankGrt = "1", FlagBankPmt = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstBankDealerCreateReq model)
    {
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo liên kết '{created.BankCode}/{created.DealerCode}'.";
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
        return View(new MstBankDealerUpdateReq
        {
            FlagActive = e.FlagActive, FlagBankGrt = e.FlagBankGrt, FlagBankPmt = e.FlagBankPmt,
            BankBranchCode = e.BankBranchCode, BankBranchName = e.BankBranchName,
            CreditContractNo = e.CreditContractNo, CreditContractDate = e.CreditContractDate,
            CreditAmount = e.CreditAmount, Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstBankDealerUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.BankCode, e.DealerCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.BankCode}/{e.DealerCode}'.";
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
    public async Task<IActionResult> Delete(string bankCode, string dealerCode)
    {
        try { await service.DeleteAsync(bankCode, dealerCode); TempData["Success"] = "Đã xóa liên kết."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstBankDealerFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_BankDealer.xlsx");
}
