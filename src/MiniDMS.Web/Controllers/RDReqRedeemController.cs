using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Đề nghị giải chấp hồ sơ RD — port 1:1 RDReqRedeemController.cs — RD_ReqRedeem.
/// </summary>
[Authorize]
public class RDReqRedeemController(IRDReqRedeemService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RDReqRedeemSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new RDReqRedeemCreateReq
        {
            ReqDMNo = seq,
            Details = [new RDReqRedeemDtlInput { VIN = "RLUGT41DBST018249", CarId = "2605C64655BN7I-CKD", TypeDMReq = RDReqRedeemConst.TypeDMReq.Direct, MortageBankCode = "TCB", DealerCode = "VS058" }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RDReqRedeemCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo ĐN giải chấp {created.ReqDMNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new RDReqRedeemDtlInput());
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
    public async Task<IActionResult> Approve(int id, string reqDmNo, string? vin = null)
    {
        try { await service.ApproveDtlHQAsync(reqDmNo, vin, CurrentUser); TempData["Success"] = $"Đã duyệt ĐN giải chấp {reqDmNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id, string reqDmNo, string vin, string carId)
    {
        try { await service.DeleteDtlHQAsync(reqDmNo, vin, carId, CurrentUser); TempData["Success"] = $"Đã xóa xe {vin} khỏi ĐN {reqDmNo}."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string reqDmNo)
    {
        try { await service.DeleteHQAsync(reqDmNo, CurrentUser); TempData["Success"] = $"Đã xóa ĐN giải chấp {reqDmNo}."; return RedirectToAction(nameof(Index)); }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; return RedirectToAction(nameof(Details), new { id }); }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] RDReqRedeemSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"RD_ReqRedeem_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
