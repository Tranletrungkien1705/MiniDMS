using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Phân quyền nhóm người dùng - tài khoản — port 1:1 MapSGSUController.cs — Map_SG_SU.
/// </summary>
[Authorize]
public class MapSGSUController(IMapSGSUService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MapSGSUSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new MapSGSUSaveGroupReq
        {
            GroupCode = "GRP_SALES_HQ",
            sg_GroupName = "Nhóm Kinh doanh HQ",
            sg_FlagActive = "1",
            Items = [new MapSGSUItemInput { UserCode = "user@minidms.local", su_UserName = "Người dùng mẫu", PartnerCode = "WEBHTC" }]
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MapSGSUSaveGroupReq model)
    {
        model.Items = (model.Items ?? []).Where(i => !string.IsNullOrWhiteSpace(i.UserCode)).ToList();
        try
        {
            var saved = await service.SaveForGroupAsync(model, CurrentUser);
            TempData["Success"] = $"Đã gán {saved.Count} tài khoản vào nhóm '{model.GroupCode}'.";
            return RedirectToAction(nameof(Index), new { GroupCode = model.GroupCode });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Items.Count == 0) model.Items.Add(new MapSGSUItemInput());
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
    public async Task<IActionResult> Delete(int id, string groupCode, string userCode)
    {
        try
        {
            await service.DeleteAsync(groupCode, userCode, CurrentUser);
            TempData["Success"] = $"Đã gỡ tài khoản '{userCode}' khỏi nhóm '{groupCode}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MapSGSUSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Map_SG_SU_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
