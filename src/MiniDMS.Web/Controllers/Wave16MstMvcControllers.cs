using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// =====================================================================
// Wave 16 Turbo-A: 22 MVC Controllers danh mục Mst*
// =====================================================================

/// <summary>1. Biên độ duyệt ĐH &amp; KH — port 1:1 MstAmplitudeApprOrdController.cs — Mst_AmplitudeApprOrd.</summary>
[Authorize]
public class MstAmplitudeApprOrdController(IMstAmplitudeApprOrdService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstAmplitudeApprOrdFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstAmplitudeApprOrdCreateReq { AmplitudeOrdMax = 10, AmplitudePlanMax = 20 });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstAmplitudeApprOrdCreateReq model)
    {
        try
        {
            var c = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo biên độ '{c.DealerCode}/{c.ModelCode}'.";
            return RedirectToAction(nameof(Details), new { id = c.Id });
        }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstAmplitudeApprOrdUpdateReq
        {
            AmplitudeOrdMax = e.AmplitudeOrdMax, AmplitudePlanMax = e.AmplitudePlanMax,
            md_DealerName = e.md_DealerName, mcm_ModelName = e.mcm_ModelName
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstAmplitudeApprOrdUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.DealerCode, e.ModelCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.DealerCode}/{e.ModelCode}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string dealerCode, string modelCode)
    {
        try { await service.DeleteAsync(dealerCode, modelCode); TempData["Success"] = "Đã xóa biên độ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstAmplitudeApprOrdFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_AmplitudeApprOrd.xlsx");
}

/// <summary>2. Thiết lập Map VIN Spec mới — port 1:1 MstATMVNewSpecController.cs — Mst_ATMV_NewSpec.</summary>
[Authorize]
public class MstATMVNewSpecController(IMstATMVNewSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstATMVNewSpecFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public async Task<IActionResult> Create()
        => View(new MstATMVNewSpecCreateReq
        {
            ATMVNSCode = await service.GetSeqAsync(), FlagActive = "1",
            Details = [new MstATMVNewSpecDtlInput { QtyMap = 10 }]
        });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstATMVNewSpecCreateReq model)
    {
        try
        {
            var c = await service.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thiết lập '{c.ATMVNSCode}'.";
            return RedirectToAction(nameof(Details), new { id = c.Id });
        }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstATMVNewSpecUpdateReq { FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstATMVNewSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try
        {
            await service.UpdateAsync(e.ATMVNSCode, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật '{e.ATMVNSCode}'.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa thiết lập."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstATMVNewSpecFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_ATMV_NewSpec.xlsx");
}

/// <summary>3. Danh mục Camera AVM — port 1:1 MstAVMController.cs — Mst_AVM.</summary>
[Authorize]
public class MstAVMController(IMstAVMService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstAVMFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstAVMCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstAVMCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo AVM '{c.AVMCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstAVMUpdateReq { AVMName = e.AVMName, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstAVMUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.AVMCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.AVMCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa AVM."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstAVMFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_AVM.xlsx");
}

/// <summary>4. Ánh xạ AVM theo Spec — port 1:1 MstAVMSpecController.cs — Mst_AVMSpec.</summary>
[Authorize]
public class MstAVMSpecController(IMstAVMSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstAVMSpecFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstAVMSpecCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstAVMSpecCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo ánh xạ '{c.AVMCode}/{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstAVMSpecUpdateReq { SpecDescription = e.SpecDescription, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstAVMSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.AVMCode, e.SpecCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.AVMCode}/{e.SpecCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string avmCode, string specCode)
    {
        try { await service.DeleteAsync(avmCode, specCode); TempData["Success"] = "Đã xóa ánh xạ AVM-Spec."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstAVMSpecFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_AVMSpec.xlsx");
}

/// <summary>5. Danh mục màn hình AVN — port 1:1 MstAVNController.cs — Mst_AVN.</summary>
[Authorize]
public class MstAVNController(IMstAVNService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstAVNFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstAVNCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstAVNCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo AVN '{c.AVNCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstAVNUpdateReq { AVNName = e.AVNName, AVNCodeUser = e.AVNCodeUser, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstAVNUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.AVNCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.AVNCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa AVN."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstAVNFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_AVN.xlsx");
}

/// <summary>6. Giấy chứng nhận thùng/cabin — port 1:1 MstCabinCertificateController.cs — Mst_CabinCertificate.</summary>
[Authorize]
public class MstCabinCertificateController(IMstCabinCertificateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCabinCertificateFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCabinCertificateCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCabinCertificateCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo GCN '{c.CabinCertificateNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCabinCertificateUpdateReq { CarType = e.CarType, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCabinCertificateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CabinCertificateNo, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.CabinCertificateNo}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string no)
    {
        try { await service.DeleteAsync(no); TempData["Success"] = "Đã xóa GCN."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCabinCertificateFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CabinCertificate.xlsx");
}

/// <summary>7. Lịch ngày làm việc / nghỉ — port 1:1 MstCalendarController.cs — Mst_Calendar.</summary>
[Authorize]
public class MstCalendarController(IMstCalendarService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCalendarFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCalendarCreateReq { CalendarType = "WORKINGDAY", Date = DateTime.Today.ToString("yyyy-MM-dd"), StatusValue = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCalendarCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo lịch '{c.CalendarType}/{c.Date}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCalendarUpdateReq { StatusValue = e.StatusValue });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCalendarUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CalendarType, e.Date, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.Date}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string calendarType, string date)
    {
        try { await service.DeleteAsync(calendarType, date); TempData["Success"] = "Đã xóa lịch."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCalendarFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Calendar.xlsx");
}

/// <summary>8. Phân bổ xe theo khu vực — port 1:1 MstCarAllocationByAreaController.cs — Mst_CarAllocationByArea.</summary>
[Authorize]
public class MstCarAllocationByAreaController(IMstCarAllocationByAreaService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarAllocationByAreaFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarAllocationByAreaCreateReq { MBPercent = 40, MTPercent = 20, MNPercent = 40, FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarAllocationByAreaCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo phân bổ '{c.ModelCode}/{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarAllocationByAreaUpdateReq
        {
            ModelName = e.ModelName, SpecDescription = e.SpecDescription,
            MBPercent = e.MBPercent, MTPercent = e.MTPercent, MNPercent = e.MNPercent, FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarAllocationByAreaUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, e.SpecCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.ModelCode}/{e.SpecCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode, string specCode)
    {
        try { await service.DeleteAsync(modelCode, specCode); TempData["Success"] = "Đã xóa phân bổ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarAllocationByAreaFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarAllocationByArea.xlsx");
}

/// <summary>9. Loại hủy xe — port 1:1 MstCarCancelTypeController.cs — Mst_CarCancelType.</summary>
[Authorize]
public class MstCarCancelTypeController(IMstCarCancelTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarCancelTypeFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarCancelTypeCreateReq());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarCancelTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo loại hủy '{c.CarCancelType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarCancelTypeUpdateReq { CarCancelTypeName = e.CarCancelTypeName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarCancelTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CarCancelType, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.CarCancelType}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa loại hủy xe."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarCancelTypeFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarCancelType.xlsx");
}

/// <summary>10. Danh mục màu xe — port 1:1 MstCarColorController.cs — Mst_CarColor.</summary>
[Authorize]
public class MstCarColorController(IMstCarColorService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarColorFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarColorCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarColorCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo màu '{c.ModelCode}/{c.ColorCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarColorUpdateReq
        {
            SpecCode = e.SpecCode, ColorExtType = e.ColorExtType, ColorExtCode = e.ColorExtCode,
            ColorExtName = e.ColorExtName, ColorExtNameVN = e.ColorExtNameVN,
            ColorIntCode = e.ColorIntCode, ColorIntName = e.ColorIntName, ColorIntNameVN = e.ColorIntNameVN,
            ColorFee = e.ColorFee, FlagActive = e.FlagActive, Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarColorUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, e.ColorCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.ModelCode}/{e.ColorCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode, string colorCode)
    {
        try { await service.DeleteAsync(modelCode, colorCode); TempData["Success"] = "Đã xóa màu xe."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarColorFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarColor.xlsx");
}

/// <summary>11. Danh mục xe lái thử — port 1:1 MstCarDriverTestController.cs — Mst_CarDriverTest.</summary>
[Authorize]
public class MstCarDriverTestController(IMstCarDriverTestService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarDriverTestFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarDriverTestCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarDriverTestCreateReq model)
    {
        try { var c = await service.CreateHQAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo xe lái thử '{c.DrvTestPlateNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarDriverTestUpdateReq
        {
            SpecCode = e.SpecCode, ModelCode = e.ModelCode, ColorCode = e.ColorCode, DealerCode = e.DealerCode,
            DrvTestVIN = e.DrvTestVIN, Remark = e.Remark, DrvTestEngineNo = e.DrvTestEngineNo, Price = e.Price,
            AmountSupport1 = e.AmountSupport1, DateSupport1 = e.DateSupport1,
            AmountSupport2 = e.AmountSupport2, DateSupport2 = e.DateSupport2,
            ClaimNoSupport = e.ClaimNoSupport, CarDrvTestGPS = e.CarDrvTestGPS, FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarDriverTestUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateHQAsync(e.DrvTestPlateNo, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.DrvTestPlateNo}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateByAccountantHQ(int id, string? dateSupport1, string? dateSupport2)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateByAccountantHQAsync(e.DrvTestPlateNo, dateSupport1, dateSupport2, CurrentUser); TempData["Success"] = "Kế toán HQ đã cập nhật ngày hỗ trợ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateByMarketingHQ(int id, decimal? price, decimal? amountSupport1, decimal? amountSupport2, string? claimNoSupport)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateByMarketingHQAsync(e.DrvTestPlateNo, price, amountSupport1, amountSupport2, claimNoSupport, CurrentUser); TempData["Success"] = "Marketing HQ đã cập nhật thông tin hỗ trợ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string plateNo)
    {
        try { await service.DeleteAsync(plateNo); TempData["Success"] = "Đã xóa xe lái thử."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarDriverTestFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarDriverTest.xlsx");
}

/// <summary>12. Danh mục loại giấy tờ — port 1:1 MstCardTypeController.cs — Mst_CardType.</summary>
[Authorize]
public class MstCardTypeController(IMstCardTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCardTypeFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCardTypeCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCardTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo loại giấy tờ '{c.IDCardType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCardTypeUpdateReq { IDCardTypeName = e.IDCardTypeName, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCardTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.IDCardType, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.IDCardType}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa loại giấy tờ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCardTypeFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CardType.xlsx");
}

/// <summary>13. Cấu hình hóa đơn theo Spec — port 1:1 MstCarInvoiceController.cs — Mst_CarInvoice.</summary>
[Authorize]
public class MstCarInvoiceController(IMstCarInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarInvoiceFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarInvoiceCreateReq { NumberOfSeats = 5, VAT = 10m });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarInvoiceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo cấu hình HĐ '{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarInvoiceUpdateReq { VehiclesType = e.VehiclesType, NumberOfSeats = e.NumberOfSeats, CarType = e.CarType, VAT = e.VAT });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarInvoiceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SpecCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.SpecCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specCode)
    {
        try { await service.DeleteAsync(specCode); TempData["Success"] = "Đã xóa cấu hình HĐ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarInvoiceFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarInvoice.xlsx");
}

/// <summary>14. Danh mục dòng xe Model — port 1:1 MstCarModelController.cs — Mst_CarModel.</summary>
[Authorize]
public class MstCarModelController(IMstCarModelService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarModelFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarModelCreateReq { QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarModelCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo model '{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarModelUpdateReq
        {
            ModelProductionCode = e.ModelProductionCode, ModelName = e.ModelName, SegmentType = e.SegmentType,
            QuotaDate = e.QuotaDate, FlagBusinessPlan = e.FlagBusinessPlan, FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarModelUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.ModelCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode)
    {
        try { await service.DeleteAsync(modelCode); TempData["Success"] = "Đã xóa model."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarModelFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarModel.xlsx");
}

/// <summary>15. Danh mục OCN theo Model — port 1:1 MstCarOCNController.cs — Mst_CarOCN.</summary>
[Authorize]
public class MstCarOCNController(IMstCarOCNService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarOCNFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarOCNCreateReq());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarOCNCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo OCN '{c.ModelCode}/{c.OCNCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarOCNUpdateReq { OCNDescription = e.OCNDescription });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarOCNUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, e.OCNCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.ModelCode}/{e.OCNCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode, string ocnCode)
    {
        try { await service.DeleteAsync(modelCode, ocnCode); TempData["Success"] = "Đã xóa OCN."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarOCNFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarOCN.xlsx");
}

/// <summary>16. Bảng giá bán buôn xe — port 1:1 MstCarPriceController.cs — Mst_CarPrice.</summary>
[Authorize]
public class MstCarPriceController(IMstCarPriceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarPriceFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarPriceCreateReq { SOType = "NORM", WSPriceGroupCode = "ALL", EffectiveDate = DateTime.Today.ToString("yyyy-MM-dd"), ProductionYear = DateTime.Today.Year });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarPriceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo giá xe '{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarPriceUpdateReq { UnitPrice = e.UnitPrice, SpecDescription = e.SpecDescription, WSPriceGroupName = e.WSPriceGroupName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarPriceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateByIdAsync(id, model, CurrentUser); TempData["Success"] = "Đã cập nhật giá xe."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try { await service.DeleteByIdAsync(id); TempData["Success"] = "Đã xóa bảng giá."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarPriceFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarPrice.xlsx");
}

/// <summary>17. Đặc tả kỹ thuật xe — port 1:1 MstCarSpecController.cs — Mst_CarSpec.</summary>
[Authorize]
public class MstCarSpecController(IMstCarSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarSpecFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarSpecCreateReq { AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", FlagDepositPmt = "0", FlagActive = "1", NumberOfSeats = 5 });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarSpecCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo Spec '{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarSpecUpdateReq
        {
            SpecDescription = e.SpecDescription, StdOptCode = e.StdOptCode, OCNCode = e.OCNCode, OCNDescription = e.OCNDescription,
            GradeCode = e.GradeCode, AssemblyStatus = e.AssemblyStatus, FlagAmbulance = e.FlagAmbulance,
            FlagInvoiceFactory = e.FlagInvoiceFactory, NumberOfSeats = e.NumberOfSeats, QuotaDate = e.QuotaDate,
            FlagActive = e.FlagActive, UnitPrice = e.UnitPrice, FlagDepositPmt = e.FlagDepositPmt,
            OriginNo = e.OriginNo, OriginName = e.OriginName, Remark = e.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SpecCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.SpecCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specCode)
    {
        try { await service.DeleteAsync(specCode); TempData["Success"] = "Đã xóa Spec."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarSpecFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarSpec.xlsx");
}

/// <summary>18. Standard Option &amp; Grade — port 1:1 MstCarStdOptController.cs — Mst_CarStdOpt.</summary>
[Authorize]
public class MstCarStdOptController(IMstCarStdOptService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCarStdOptFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCarStdOptCreateReq());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCarStdOptCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo StdOpt '{c.ModelCode}/{c.StdOptCode}/{c.GradeCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCarStdOptUpdateReq { StdOptDescription = e.StdOptDescription, GradeDescription = e.GradeDescription });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCarStdOptUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, e.StdOptCode, e.GradeCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.StdOptCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode, string stdOptCode, string gradeCode)
    {
        try { await service.DeleteAsync(modelCode, stdOptCode, gradeCode); TempData["Success"] = "Đã xóa StdOpt."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCarStdOptFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CarStdOpt.xlsx");
}

/// <summary>19. Loại điều chỉnh hợp đồng — port 1:1 MstContractUpdateTypeController.cs — Mst_ContractUpdateType.</summary>
[Authorize]
public class MstContractUpdateTypeController(IMstContractUpdateTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstContractUpdateTypeFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstContractUpdateTypeCreateReq());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstContractUpdateTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo loại ĐC '{c.ContractUpdateType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstContractUpdateTypeUpdateReq { ContractUpdateTypeName = e.ContractUpdateTypeName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstContractUpdateTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ContractUpdateType, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.ContractUpdateType}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa loại điều chỉnh HĐ."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstContractUpdateTypeFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_ContractUpdateType.xlsx");
}

/// <summary>20. Danh mục loại chi phí — port 1:1 MstCostTypeController.cs — Mst_CostType.</summary>
[Authorize]
public class MstCostTypeController(IMstCostTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCostTypeFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCostTypeCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCostTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo loại CP '{c.CostTypeCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCostTypeUpdateReq { CostTypeName = e.CostTypeName, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCostTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CostTypeCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.CostTypeCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa loại chi phí."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCostTypeFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CostType.xlsx");
}

/// <summary>21. Khoảng độ tuổi khách hàng — port 1:1 MstCtmRangeAgeController.cs — Mst_CtmRangeAge.</summary>
[Authorize]
public class MstCtmRangeAgeController(IMstCtmRangeAgeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCtmRangeAgeFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCtmRangeAgeCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCtmRangeAgeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo khoảng tuổi '{c.RangeAgeCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCtmRangeAgeUpdateReq { RangeAgeName = e.RangeAgeName, FlagActive = e.FlagActive });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCtmRangeAgeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.RangeAgeCode, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.RangeAgeCode}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa khoảng tuổi."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCtmRangeAgeFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CtmRangeAge.xlsx");
}

/// <summary>22. Chi tiết lý do hủy HĐBL — port 1:1 MstCtrCancelTypeDtlController.cs — Mst_CtrCancelTypeDtl.</summary>
[Authorize]
public class MstCtrCancelTypeDtlController(IMstCtrCancelTypeDtlService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstCtrCancelTypeDtlFilter filter)
    { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }

    [HttpGet]
    public IActionResult Create() => View(new MstCtrCancelTypeDtlCreateReq { FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCtrCancelTypeDtlCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo lý do '{c.CtrCTDNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCtrCancelTypeDtlUpdateReq
        {
            CtrCTDName = e.CtrCTDName, CtrCType = e.CtrCType, mcct_CtrCTypeName = e.mcct_CtrCTypeName, FlagActive = e.FlagActive
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCtrCancelTypeDtlUpdateReq model)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CtrCTDNo, model, CurrentUser); TempData["Success"] = $"Đã cập nhật '{e.CtrCTDNo}'."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string no)
    {
        try { await service.DeleteAsync(no); TempData["Success"] = "Đã xóa lý do hủy."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstCtrCancelTypeDtlFilter filter)
        => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CtrCancelTypeDtl.xlsx");
}
