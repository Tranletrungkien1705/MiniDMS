using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Hợp đồng bán lẻ đại lý — port 1:1 DlrContractController.cs — Dlr_Contract.
/// </summary>
[Authorize]
public class DlrContractController(IDlrContractService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlrContractSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new DlrContractCreateReq
        {
            DlrContractNo = seq,
            DlrContractNoUser = $"HDBL-{seq}",
            DealerCode = "VS058",
            FullName = "Khách hàng bán lẻ",
            PhoneNo = "0909123456",
            PmtType = "TM",
            ContractDate = DateTime.Today,
            Cars = [new DlrContractCarInput { SpecCode = "BN7I-STD-01", ModelCode = "BN7I-CKD", ColorCode = "PW6", VAT = 10m, UPAfterVAT = 529_000_000m, DlvExpectedDate = DateTime.Today.AddDays(7) }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlrContractCreateReq model)
    {
        model.Cars = (model.Cars ?? []).Where(c => !string.IsNullOrWhiteSpace(c.SpecCode)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo hợp đồng bán lẻ {created.DlrContractNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Cars.Count == 0) model.Cars.Add(new DlrContractCarInput());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.ContractId = e.Id;
        ViewBag.DlrContractNo = e.DlrContractNo;
        return View(new DlrContractUpdateReq
        {
            DlrContractNoUser = e.DlrContractNoUser,
            FullName = e.FullName,
            PhoneNo = e.PhoneNo,
            Address = e.Address,
            SMCode = e.SMCode,
            PmtType = e.PmtType,
            BankCode = e.BankCode,
            ContractDate = e.ContractDate,
            DealerSaleCode = e.DealerSaleCode,
            FlagDealFinish = e.FlagDealFinish,
            Remark = e.Remark,
            Cars = e.Cars.Select(c => new DlrContractCarInput
            {
                CtrCarId = c.CtrCarId,
                ModelCode = c.ModelCode,
                SpecCode = c.SpecCode,
                ColorCode = c.ColorCode,
                ModelName = c.ModelName,
                SpecDescription = c.SpecDescription,
                VAT = c.VAT,
                UPAfterVAT = c.UPAfterVAT,
                DlvExpectedDate = c.DlvExpectedDate
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlrContractUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        if (model.Cars != null)
            model.Cars = model.Cars.Where(c => !string.IsNullOrWhiteSpace(c.SpecCode)).ToList();
        try
        {
            await service.UpdateDLAsync(e.DlrContractNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật hợp đồng {e.DlrContractNo}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.ContractId = id;
            ViewBag.DlrContractNo = e.DlrContractNo;
            if (model.Cars == null || model.Cars.Count == 0)
                model.Cars = [new DlrContractCarInput()];
            return View(model);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTerms(int id, string dlrContractNo, DlrContractTermsReq terms)
    {
        try { await service.UpdateTermsAsync(dlrContractNo, terms, CurrentUser); TempData["Success"] = $"Đã cập nhật điều khoản in {dlrContractNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string dlrContractNo)
    {
        try { await service.ApproveAsync(dlrContractNo, CurrentUser); TempData["Success"] = $"Đã duyệt hợp đồng {dlrContractNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string dlrContractNo)
    {
        try { await service.CancelAsync(dlrContractNo, CurrentUser); TempData["Success"] = $"Đã hủy hợp đồng {dlrContractNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string dlrContractNo)
    {
        try { await service.DeleteDLAsync(dlrContractNo, CurrentUser); TempData["Success"] = $"Đã xóa hợp đồng {dlrContractNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlrContractSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_Contract_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
