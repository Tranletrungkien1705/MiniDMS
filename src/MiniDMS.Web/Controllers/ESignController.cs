using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>Quản lý tệp ký số PDF — port 1:1 ESignController.cs — ESignFile.</summary>
[Authorize]
public class ESignController(IESignService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ESignSearchFilter filter)
    {
        ViewBag.Filter = filter;
        return View(await service.SearchAsync(filter));
    }

    [HttpGet]
    public IActionResult Create() => View(new ESignUploadReq { FileName = "document-signed.pdf", FileSizeBytes = 65536, BusinessCode = "PmtPaymentStorage", SignStep = "TCMS" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ESignUploadReq model)
    {
        try
        {
            var created = await service.UploadFileAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tải lên tệp ký số '{created.FileName}'.";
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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try { await service.DeleteAsync(id); TempData["Success"] = "Đã xóa tệp ký số."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
}
