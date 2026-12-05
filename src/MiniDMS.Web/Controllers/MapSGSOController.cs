using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Phân quyền nhóm người dùng - đối tượng — port 1:1 MapSGSOController.cs — Map_SG_SO.
/// </summary>
[Authorize]
public class MapSGSOController(IMapSGSOService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MapSGSOSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create()
        => View(new MapSGSOSaveGroupReq
        {
            GroupCode = "GRP_SALES_HQ",
            sg_GroupName = "Nhóm Kinh doanh HQ",
            Items = [new MapSGSOItemInput { ObjectCode = "MENU_NEW", so_ObjectName = "Chức năng mới", so_ObjectType = "MENU", BizUserType = "MAIN.HQ", so_FlagActive = "1" }]
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MapSGSOSaveGroupReq model)
    {
        model.Items = (model.Items ?? []).Where(i => !string.IsNullOrWhiteSpace(i.ObjectCode)).ToList();
        try
        {
            var saved = await service.SaveForGroupAsync(model, CurrentUser);
            TempData["Success"] = $"Đã lưu {saved.Count} phân quyền cho nhóm '{model.GroupCode}'.";
            return RedirectToAction(nameof(Index), new { GroupCode = model.GroupCode });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Items.Count == 0) model.Items.Add(new MapSGSOItemInput());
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
    public async Task<IActionResult> Delete(int id, string groupCode, string objectCode)
    {
        try
        {
            await service.DeleteAsync(groupCode, objectCode, CurrentUser);
            TempData["Success"] = $"Đã xóa phân quyền '{groupCode}/{objectCode}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MapSGSOSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Map_SG_SO_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
