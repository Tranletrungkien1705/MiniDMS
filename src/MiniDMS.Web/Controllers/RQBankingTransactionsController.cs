using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Yêu cầu giao dịch ngân hàng — port 1:1 RQBankingTransactionsController.cs — RQ_BankingTransactions.
/// </summary>
[Authorize]
public class RQBankingTransactionsController(IRQBankingTransactionsService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RQBankingTransSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new RQBankingTransCreateReq
        {
            RQ_BankingTransNo = await service.GetSeqAsync(),
            DealerCode = "VS058",
            MD_DealerName = "Hyundai Phạm Văn Đồng",
            BankCode = "VCB",
            MB_BankName = "Vietcombank",
            Pmts = [new RQBankingTransPmtInput { PaymentType = "CK", DisbursementType = "THANG", TransferAmount = 500_000_000m, LoanPeriod = 6, InterestRate = 8.5m, ReceivingUnit = "HTC" }],
            PmtDtls = [new RQBankingTransPmtDtlInput { CarId = "CAR-DEMO-01", VIN = "RLH00000000000001", ModelCode = "BN7I-CKD", PMTPercent = 100m, PMTAmount = 500_000_000m, AmountActual = 500_000_000m }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RQBankingTransCreateReq model)
    {
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo đề nghị giao dịch NH '{created.RQ_BankingTransNo}'.";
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
        ViewBag.Item = e;
        return View(new RQBankingTransUpdateReq
        {
            BankCode = e.BankCode,
            MB_BankName = e.MB_BankName,
            BizResNumber = e.BizResNumber,
            Remark = e.Remark,
            RefBankCode = e.RefBankCode,
            BankRemark = e.BankRemark,
            PmtDtls = e.PmtDtls.Select(d => new RQBankingTransPmtDtlInput
            {
                CarId = d.CarId, DlrCtrNo = d.DlrCtrNo, PMTPercent = d.PMTPercent, PMTAmount = d.PMTAmount,
                AmountActual = d.AmountActual, ModelCode = d.ModelCode, SpecDescription = d.SpecDescription, VIN = d.VIN
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RQBankingTransUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateDLAsync(e.RQ_BankingTransNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.RQ_BankingTransNo}'.";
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
    public async Task<IActionResult> PushBank(int id, string no)
    {
        try { await service.PushBankDLAsync(no, CurrentUser); TempData["Success"] = $"Đã gửi ngân hàng '{no}'."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string no)
    {
        try { await service.CancelDLAsync(no, CurrentUser); TempData["Success"] = $"Đã hủy '{no}'."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string no)
    {
        try { await service.DeleteDLAsync(no, CurrentUser); TempData["Success"] = $"Đã xóa '{no}'."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] RQBankingTransSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"RQ_BankingTransactions_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
