using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Cấu hình đầu vào CẦU MapVIN tự động — port 1:1 ConfigMapVINCarCarInputController.cs — Config_MapVINCarCarInput (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class ConfigMapVinCarCarInputController(IConfigMapVinCarCarInputService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ConfigMapVinCarCarInputSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seq = await service.GetSeqAsync();
        return View(new ConfigMapVinCarCarInputCreateReq
        {
            CfgATMVIpCode = seq,
            ModelCode = "BN7I-CKD",
            EffDateStart = DateTime.Today,
            Details =
            [
                new ConfigMapVinCarCarInputDtlInput
                {
                    DCPType = "DEPOSIT",
                    DCPTypeName = "Thanh toán đặt cọc + Bảo lãnh",
                    ValPmtDepositPercentFrom = 20,
                    ValPmtDepositPercentTo = 100,
                    FlagIsExistGuarantee = CarVinConst.Flag.Active
                }
            ]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ConfigMapVinCarCarInputCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.DCPType)).ToList();
        try
        {
            var created = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo cấu hình MapVIN {created.CfgATMVIpCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new ConfigMapVinCarCarInputDtlInput());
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
    public async Task<IActionResult> Deactivate(int id, string cfgAtmvIpCode, string modelCode)
    {
        try
        {
            await service.UpdateAsync([new ConfigMapVinCarCarInputUpdateItem { CfgATMVIpCode = cfgAtmvIpCode, ModelCode = modelCode, FlagActive = CarVinConst.Flag.Inactive }], CurrentUser);
            TempData["Success"] = $"Đã ngừng hiệu lực cấu hình {cfgAtmvIpCode}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] ConfigMapVinCarCarInputSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Config_MapVINCarCarInput_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
