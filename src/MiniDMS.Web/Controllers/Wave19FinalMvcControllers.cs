using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// =====================================================================
// Wave 19 FINAL-A: 26 MVC Controllers phi-Rpt* cuối cùng
// =====================================================================

/// <summary>1. Tỷ lệ cầu map kho theo vùng miền — port 1:1 MstStorageAreaRateController.cs — Mst_StorageAreaRate.</summary>
[Authorize]
public class MstStorageAreaRateController(IMstStorageAreaRateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstStorageAreaRateFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstStorageAreaRateCreateReq { MBVal = 40, MTVal = 30, MNVal = 30 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstStorageAreaRateCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.StorageCode}/{c.ModelCode}/{c.SpecCode}/{c.ColorExtCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstStorageAreaRateUpdateReq { ModelName = e.ModelName, SpecDescription = e.SpecDescription, ColorExtNameVN = e.ColorExtNameVN, MBTVal = e.MBTVal, MBVal = e.MBVal, MTVal = e.MTVal, MNVal = e.MNVal });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstStorageAreaRateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.StorageCode, e.ModelCode, e.SpecCode, e.ColorExtCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string storageCode, string modelCode, string specCode, string colorExtCode)
    {
        try { await service.DeleteAsync(storageCode, modelCode, specCode, colorExtCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstStorageAreaRateFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_StorageAreaRate.xlsx");
}

/// <summary>2. Kho toàn cầu theo Model — port 1:1 MstStorageGlobalController.cs — Mst_StorageGlobal.</summary>
[Authorize]
public class MstStorageGlobalController(IMstStorageGlobalService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstStorageGlobalFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstStorageGlobalCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstStorageGlobalCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.StorageCode}/{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstStorageGlobalUpdateReq { StorageName = e.StorageName, ModelName = e.ModelName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstStorageGlobalUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.StorageCode, e.ModelCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string storageCode, string modelCode)
    {
        try { await service.DeleteAsync(storageCode, modelCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstStorageGlobalFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_StorageGlobal.xlsx");
}

/// <summary>3. Cấu hình hóa đơn điện tử QInvoice — port 1:1 MstSysConfigInvoiceController.cs — Mst_SysConfigInvoice.</summary>
[Authorize]
public class MstSysConfigInvoiceController(IMstSysConfigInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSysConfigInvoiceFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSysConfigInvoiceCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSysConfigInvoiceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DealerCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSysConfigInvoiceUpdateReq { DealerName = e.DealerName, MST = e.MST, UserCodeInvoice = e.UserCodeInvoice, OrgIDInvoice = e.OrgIDInvoice, NetworkIDInvoice = e.NetworkIDInvoice, TInvoiceCode = e.TInvoiceCode, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSysConfigInvoiceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string dealerCode)
    {
        try { await service.DeleteAsync(dealerCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSysConfigInvoiceFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SysConfigInvoice.xlsx");
}

/// <summary>4. Giá xe TCG — port 1:1 MstTCGCarPriceController.cs — Mst_TCGCarPrice.</summary>
[Authorize]
public class MstTCGCarPriceController(IMstTCGCarPriceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTCGCarPriceFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTCGCarPriceCreateReq { EffectiveDate = DateTime.UtcNow.ToString("yyyy-MM-dd") });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTCGCarPriceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SOType}/{c.SpecCode}/{c.EffectiveDate}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTCGCarPriceUpdateReq { SpecDescription = e.SpecDescription, UnitPrice = e.UnitPrice });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTCGCarPriceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SOType, e.SpecCode, e.EffectiveDate, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string soType, string specCode, string effectiveDate)
    {
        try { await service.DeleteAsync(soType, specCode, effectiveDate); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTCGCarPriceFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_TCGCarPrice.xlsx");
}

/// <summary>5. Giá bán xe TCG — port 1:1 MstTCGCarSalePriceController.cs — Mst_TCGCarSalePrice.</summary>
[Authorize]
public class MstTCGCarSalePriceController(IMstTCGCarSalePriceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTCGCarSalePriceFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTCGCarSalePriceCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTCGCarSalePriceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTCGCarSalePriceUpdateReq { SpecDescription = e.SpecDescription, UnitPrice = e.UnitPrice, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTCGCarSalePriceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SpecCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specCode)
    {
        try { await service.DeleteAsync(specCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTCGCarSalePriceFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_TCGCarSalePrice.xlsx");
}

/// <summary>6. Khóa đào tạo — port 1:1 MstTrainingController.cs — Mst_Training.</summary>
[Authorize]
public class MstTrainingController(IMstTrainingService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTrainingFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTrainingCreateReq { FlagActive = "1", Trainer = "NOIBO" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTrainingCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.TrainingCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTrainingUpdateReq { TrainingUserCode = e.TrainingUserCode, TrainingName = e.TrainingName, TrainingDepartment = e.TrainingDepartment, DealerCode = e.DealerCode, DealerName = e.DealerName, Trainer = e.Trainer, TrainerName = e.TrainerName, Description = e.Description, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTrainingUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.TrainingCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string trainingCode)
    {
        try { await service.DeleteAsync(trainingCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTrainingFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Training.xlsx");
}

/// <summary>7. Chi tiết đào tạo nhân sự — port 1:1 MstTrainingDtlController.cs — Mst_TrainingDtl.</summary>
[Authorize]
public class MstTrainingDtlController(IMstTrainingDtlService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTrainingDtlFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTrainingDtlCreateReq { OrganizeDate = DateTime.UtcNow.ToString("yyyy-MM-dd"), FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTrainingDtlCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.TrainingDtlCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTrainingDtlUpdateReq { TrainingCode = e.TrainingCode, SMHyundaiCode = e.SMHyundaiCode, OrganizeDate = e.OrganizeDate, Place = e.Place, FormalityTraining = e.FormalityTraining, ResultIn = e.ResultIn, ResultOut = e.ResultOut, MS_SMName = e.MS_SMName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTrainingDtlUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.TrainingDtlCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string trainingDtlCode)
    {
        try { await service.DeleteAsync(trainingDtlCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTrainingDtlFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_TrainingDtl.xlsx");
}

/// <summary>8. Cước phí vận chuyển — port 1:1 MstTranspFeeController.cs — Mst_TranspFee.</summary>
[Authorize]
public class MstTranspFeeController(IMstTranspFeeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTranspFeeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTranspFeeCreateReq { CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd"), FlagActive = "1", ExpectedDays = 2 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTranspFeeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.TFVCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetVerByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetVerByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTranspFeeUpdateReq
        {
            FlagActive = e.FlagActive,
            Details = e.Details.Select(d => new MstTranspFeeItemInput
            {
                ProvinceCodeFrom = d.ProvinceCodeFrom,
                DistrictCodeFrom = d.DistrictCodeFrom,
                ProvinceCodeTo = d.ProvinceCodeTo,
                DistrictCodeTo = d.DistrictCodeTo,
                TransporterCode = d.TransporterCode,
                ModelCode = d.ModelCode,
                ValFee = d.ValFee,
                ExpectedDays = d.ExpectedDays,
                ProvinceNameFrom = d.ProvinceNameFrom,
                ProvinceNameTo = d.ProvinceNameTo,
                DistrictNameFrom = d.DistrictNameFrom,
                DistrictNameTo = d.DistrictNameTo,
                TransporterName = d.TransporterName,
                ModelName = d.ModelName
            }).ToList()
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTranspFeeUpdateReq model, string? submitAction = null)
    {
        var e = await service.GetVerByIdAsync(id); if (e == null) return NotFound();
        model.Details ??= [];
        if (submitAction == "addRow")
        {
            ModelState.Clear();
            model.Details.Add(new MstTranspFeeItemInput { ExpectedDays = 2 });
            ViewBag.Item = e;
            return View(model);
        }
        if (!string.IsNullOrWhiteSpace(submitAction) && submitAction.StartsWith("remove:", StringComparison.Ordinal)
            && int.TryParse(submitAction.AsSpan(7), out var rmIdx) && rmIdx >= 0 && rmIdx < model.Details.Count)
        {
            ModelState.Clear();
            model.Details.RemoveAt(rmIdx);
            ViewBag.Item = e;
            return View(model);
        }
        try { await service.UpdateAsync(e.TFVCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string tfvCode)
    {
        try { await service.DeleteAsync(tfvCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTranspFeeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_TranspFee.xlsx");
}

/// <summary>9. Đơn vị vận tải — port 1:1 MstTransporterController.cs — Mst_Transporter.</summary>
[Authorize]
public class MstTransporterController(IMstTransporterService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTransporterFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTransporterCreateReq { FlagActive = "1", BizUserType = "VT.HO" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTransporterCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.TransporterCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTransporterUpdateReq { TransporterName = e.TransporterName, TransportContractNo = e.TransportContractNo, Address = e.Address, PhoneNo = e.PhoneNo, DirectorFullName = e.DirectorFullName, Remark = e.Remark, BizUserType = e.BizUserType, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTransporterUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.TransporterCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTransporterFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Transporter.xlsx");
}

/// <summary>10. Xe chuyên chở ĐVVT — port 1:1 MstTransporterCarController.cs — Mst_TransporterCar.</summary>
[Authorize]
public class MstTransporterCarController(IMstTransporterCarService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTransporterCarFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTransporterCarCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTransporterCarCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.TransporterCode}/{c.PlateNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTransporterCarUpdateReq { FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTransporterCarUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.TransporterCode, e.PlateNo, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string transporterCode, string plateNo)
    {
        try { await service.DeleteAsync(transporterCode, plateNo); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTransporterCarFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_TransporterCar.xlsx");
}

/// <summary>11. Tài xế ĐVVT — port 1:1 MstTransporterDriverController.cs — Mst_TransporterDriver.</summary>
[Authorize]
public class MstTransporterDriverController(IMstTransporterDriverService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstTransporterDriverFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstTransporterDriverCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTransporterDriverCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.TransporterCode}/{c.DriverId}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstTransporterDriverUpdateReq { DriverFullName = e.DriverFullName, DriverLicenseNo = e.DriverLicenseNo, DriverPhoneNo = e.DriverPhoneNo, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstTransporterDriverUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.TransporterCode, e.DriverId, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string transporterCode, string driverId)
    {
        try { await service.DeleteAsync(transporterCode, driverId); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstTransporterDriverFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_TransporterDriver.xlsx");
}

/// <summary>12. Đơn giá đầu AVN — port 1:1 MstUnitPriceAVNController.cs — Mst_UnitPriceAVN.</summary>
[Authorize]
public class MstUnitPriceAVNController(IMstUnitPriceAVNService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstUnitPriceAVNFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstUnitPriceAVNCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstUnitPriceAVNCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.AVNCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstUnitPriceAVNUpdateReq { AVNCodeUser = e.AVNCodeUser, AVNName = e.AVNName, UnitPrice = e.UnitPrice, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstUnitPriceAVNUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.AVNCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string avnCode)
    {
        try { await service.DeleteAsync(avnCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstUnitPriceAVNFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_UnitPriceAVN.xlsx");
}

/// <summary>13. Đơn giá thiết bị GPS — port 1:1 MstUnitPriceGPSController.cs — Mst_UnitPriceGPS.</summary>
[Authorize]
public class MstUnitPriceGPSController(IMstUnitPriceGPSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstUnitPriceGPSFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstUnitPriceGPSCreateReq { EffStartDate = DateTime.UtcNow.ToString("yyyy-MM-dd"), FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstUnitPriceGPSCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ContractNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstUnitPriceGPSUpdateReq { UnitPrice = e.UnitPrice, EffStartDate = e.EffStartDate, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstUnitPriceGPSUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ContractNo, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string contractNo)
    {
        try { await service.DeleteAsync(contractNo); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstUnitPriceGPSFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_UnitPriceGPS.xlsx");
}

/// <summary>14. Đơn giá AVM theo Spec — port 1:1 MstUPAVMSpecController.cs — Mst_UPAVMSpec.</summary>
[Authorize]
public class MstUPAVMSpecController(IMstUPAVMSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstUPAVMSpecFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstUPAVMSpecCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstUPAVMSpecCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.AVMCode}/{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstUPAVMSpecUpdateReq { SpecDescription = e.SpecDescription, UnitPrice = e.UnitPrice, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstUPAVMSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.AVMCode, e.SpecCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string avmCode, string specCode)
    {
        try { await service.DeleteAsync(avmCode, specCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstUPAVMSpecFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_UPAVMSpec.xlsx");
}

/// <summary>15. Năm SX thực tế theo ký tự VIN — port 1:1 MstVINProductionYearActualController.cs — Mst_VINProductionYear_Actual.</summary>
[Authorize]
public class MstVINProductionYearActualController(IMstVINProductionYearActualService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstVINProductionYearActualFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstVINProductionYearActualCreateReq { FlagActive = "1", ProductionYear = DateTime.UtcNow.Year.ToString() });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstVINProductionYearActualCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.AssemblyStatus}/{c.VINCharacters}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstVINProductionYearActualUpdateReq { ProductionYear = e.ProductionYear, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstVINProductionYearActualUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.AssemblyStatus, e.VINCharacters, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string assemblyStatus, string vinCharacters)
    {
        try { await service.DeleteAsync(assemblyStatus, vinCharacters); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstVINProductionYearActualFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_VINProductionYear_Actual.xlsx");
}

/// <summary>16. Thời hạn bảo hành theo Model — port 1:1 MstWarrantyExpiresController.cs — Mst_WarrantyExpires.</summary>
[Authorize]
public class MstWarrantyExpiresController(IMstWarrantyExpiresService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstWarrantyExpiresFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstWarrantyExpiresCreateReq { WarrantyExpires = 60, WarrantyKM = 100000, FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstWarrantyExpiresCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstWarrantyExpiresUpdateReq { WarrantyExpires = e.WarrantyExpires, WarrantyKM = e.WarrantyKM, mcm_ModelName = e.mcm_ModelName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstWarrantyExpiresUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode)
    {
        try { await service.DeleteAsync(modelCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstWarrantyExpiresFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_WarrantyExpires.xlsx");
}

/// <summary>17. Nhóm giá bán buôn/sỉ — port 1:1 MstWSPriceGroupController.cs — Mst_WSPriceGroup.</summary>
[Authorize]
public class MstWSPriceGroupController(IMstWSPriceGroupService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstWSPriceGroupFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstWSPriceGroupCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstWSPriceGroupCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.WSPriceGroupCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstWSPriceGroupUpdateReq { WSPriceGroupName = e.WSPriceGroupName, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstWSPriceGroupUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.WSPriceGroupCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstWSPriceGroupFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_WSPriceGroup.xlsx");
}

/// <summary>18. Nhóm giá bán sỉ theo Tỉnh/TP — port 1:1 MstWSPriceGroupProvinceController.cs — Mst_WSPriceGroupProvince.</summary>
[Authorize]
public class MstWSPriceGroupProvinceController(IMstWSPriceGroupProvinceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstWSPriceGroupProvinceFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstWSPriceGroupProvinceCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstWSPriceGroupProvinceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.WSPriceGroupCode}/{c.ProvinceCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstWSPriceGroupProvinceUpdateReq { WSPriceGroupName = e.WSPriceGroupName, ProvinceName = e.ProvinceName, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstWSPriceGroupProvinceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.WSPriceGroupCode, e.ProvinceCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string wsPriceGroupCode, string provinceCode)
    {
        try { await service.DeleteAsync(wsPriceGroupCode, provinceCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstWSPriceGroupProvinceFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_WSPriceGroupProvince.xlsx");
}

/// <summary>19. Phân vùng thị trường HTV — port 1:1 MstZoneController.cs — Mst_Zone.</summary>
[Authorize]
public class MstZoneController(IMstZoneService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstZoneFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstZoneCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstZoneCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ZoneCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstZoneUpdateReq { ZoneName = e.ZoneName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstZoneUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ZoneCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstZoneFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Zone.xlsx");
}

/// <summary>20. Màu xe MMS — port 1:1 MMSMstCarColorController.cs — MMS_MstCarColor.</summary>
[Authorize]
public class MMSMstCarColorController(IMMSMstCarColorService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MMSMstCarColorFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MMSMstCarColorCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MMSMstCarColorCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ModelCode}/{c.ColorCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MMSMstCarColorUpdateReq { Color_VN_Combined = e.Color_VN_Combined, Color_EN_Combined = e.Color_EN_Combined, ColorExtNameVN = e.ColorExtNameVN, ColorIntNameVN = e.ColorIntNameVN, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MMSMstCarColorUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, e.ColorCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode, string colorCode)
    {
        try { await service.DeleteAsync(modelCode, colorCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MMSMstCarColorFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MMS_MstCarColor.xlsx");
}

/// <summary>21. Model xe MMS — port 1:1 MMSMstCarModelController.cs — MMS_MstCarModel.</summary>
[Authorize]
public class MMSMstCarModelController(IMMSMstCarModelService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MMSMstCarModelFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MMSMstCarModelCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MMSMstCarModelCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MMSMstCarModelUpdateReq { ModelProductionCode = e.ModelProductionCode, ModelType = e.ModelType, ModelName = e.ModelName, SegmentType = e.SegmentType, FlagUseSteelXLR = e.FlagUseSteelXLR, FlagUseElectric = e.FlagUseElectric, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MMSMstCarModelUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode)
    {
        try { await service.DeleteAsync(modelCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MMSMstCarModelFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MMS_MstCarModel.xlsx");
}

/// <summary>22. Spec xe MMS — port 1:1 MMSMstCarSpecController.cs — MMS_MstCarSpec.</summary>
[Authorize]
public class MMSMstCarSpecController(IMMSMstCarSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MMSMstCarSpecFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MMSMstCarSpecCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MMSMstCarSpecCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MMSMstCarSpecUpdateReq { SpecDescription = e.SpecDescription, ModelCode = e.ModelCode, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MMSMstCarSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SpecCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specCode)
    {
        try { await service.DeleteAsync(specCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MMSMstCarSpecFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MMS_MstCarSpec.xlsx");
}

/// <summary>23. Loại đơn hàng KHSX MMS — port 1:1 MMSMstMnfPlOrderTypeController.cs — MMS_MstMnfPlOrderType.</summary>
[Authorize]
public class MMSMstMnfPlOrderTypeController(IMMSMstMnfPlOrderTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MMSMstMnfPlOrderTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MMSMstMnfPlOrderTypeCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MMSMstMnfPlOrderTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.OrdType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MMSMstMnfPlOrderTypeUpdateReq { OrdTypeName = e.OrdTypeName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MMSMstMnfPlOrderTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.OrdType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string ordType)
    {
        try { await service.DeleteAsync(ordType); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MMSMstMnfPlOrderTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MMS_MstMnfPlOrderType.xlsx");
}

/// <summary>24. Nhóm quyền người dùng — port 1:1 SysGroupController.cs — Sys_Group.</summary>
[Authorize]
public class SysGroupController(ISysGroupService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] SysGroupFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() { ViewBag.ObjectCodes = ""; ViewBag.UserCodes = ""; return View(new SysGroupCreateReq { FlagActive = "1", BizUserType = "MAIN.HQ", PartnerCode = "WEBHTC" }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SysGroupCreateReq model, string? objectCodes = null, string? userCodes = null)
    {
        if (!string.IsNullOrWhiteSpace(objectCodes))
            model.Accesses = ParseCodeList(objectCodes).Select(c => new SysGroupAccessInput { ObjectCode = c }).ToList();
        if (!string.IsNullOrWhiteSpace(userCodes))
            model.UsersInGroup = ParseCodeList(userCodes).Select(c => new SysGroupUserInput { UserCode = c }).ToList();
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo nhóm '{c.GroupCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.ObjectCodes = objectCodes; ViewBag.UserCodes = userCodes; return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        ViewBag.ObjectCodes = string.Join(", ", e.Accesses.Select(x => x.ObjectCode));
        ViewBag.UserCodes = string.Join(", ", e.UsersInGroup.Select(x => x.UserCode));
        return View(new SysGroupUpdateReq { GroupName = e.GroupName, MST = e.MST, PartnerCode = e.PartnerCode, BizUserType = e.BizUserType, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SysGroupUpdateReq model, string? objectCodes = null, string? userCodes = null)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        if (objectCodes is not null || (Request?.HasFormContentType == true && Request.Form.ContainsKey("ObjectCodes")))
            model.Accesses = ParseCodeList(objectCodes ?? "").Select(c => new SysGroupAccessInput { ObjectCode = c }).ToList();
        if (userCodes is not null || (Request?.HasFormContentType == true && Request.Form.ContainsKey("UserCodes")))
            model.UsersInGroup = ParseCodeList(userCodes ?? "").Select(c => new SysGroupUserInput { UserCode = c }).ToList();
        try { await service.UpdateAsync(e.GroupCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; ViewBag.ObjectCodes = objectCodes; ViewBag.UserCodes = userCodes; return View(model); }
    }
    private static List<string> ParseCodeList(string raw)
        => raw.Split([',', ';', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
              .Where(x => !string.IsNullOrWhiteSpace(x))
              .Distinct(StringComparer.OrdinalIgnoreCase)
              .ToList();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string groupCode)
    {
        try { await service.DeleteAsync(groupCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] SysGroupFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Sys_Group.xlsx");
}

/// <summary>25. Người dùng hệ thống — port 1:1 SysUserController.cs — Sys_User.</summary>
[Authorize]
public class SysUserController(ISysUserService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] SysUserFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new SysUserCreateReq { FlagActive = "1", BizUserType = "MAIN.HQ", Language = "vi", TimeZone = "7" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SysUserCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo tài khoản '{c.UserCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Groups = await service.GetGroupsByUserCodeAsync(e.UserCode);
        return View(e);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new SysUserUpdateReq
        {
            UserName = e.UserName, Email = e.Email, DealerCode = e.DealerCode,
            BankCode = e.BankCode, TransporterCode = e.TransporterCode, InsCompanyCode = e.InsCompanyCode,
            Language = e.Language, PhoneNo = e.PhoneNo, TimeZone = e.TimeZone,
            BizUserType = e.BizUserType, DepartmentCode = e.DepartmentCode, Position = e.Position,
            MST = e.MST, NetworkID = e.NetworkID, PartnerCode = e.PartnerCode, FlagHQ = e.FlagHQ, ZoneCode = e.ZoneCode,
            FlagSysAdmin = e.FlagSysAdmin, FlagSysViewer = e.FlagSysViewer, FlagDLAdmin = e.FlagDLAdmin, FlagNNTAdmin = e.FlagNNTAdmin, FlagActive = e.FlagActive
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SysUserUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.UserCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(int id, SysUserChangePasswordReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateUserPasswordAsync(e.UserCode, model, CurrentUser); TempData["Success"] = "Đã đổi mật khẩu thành công."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string userCode)
    {
        try { await service.DeleteAsync(userCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] SysUserFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Sys_User.xlsx");
}

/// <summary>26. Tỉnh/Thành phố (ZTemp) — port 1:1 ZTempMstProvinceController.cs — ZTemp_MstProvince.</summary>
[Authorize]
public class ZTempMstProvinceController(IZTempMstProvinceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] ZTempMstProvinceFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new ZTempMstProvinceCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ZTempMstProvinceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ProvinceCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new ZTempMstProvinceUpdateReq { AreaCode = e.AreaCode, ProvinceName = e.ProvinceName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ZTempMstProvinceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ProvinceCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string provinceCode)
    {
        try { await service.DeleteAsync(provinceCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] ZTempMstProvinceFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ZTemp_MstProvince.xlsx");
}

/// <summary>27. Loại thùng xe — port 1:1 MstLoaiThungController.cs — Mst_LoaiThung.</summary>
[Authorize]
public class MstLoaiThungController(IMstLoaiThungService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstLoaiThungFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstLoaiThungCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstLoaiThungCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.LoaiThung}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstLoaiThungUpdateReq { TenLoaiThung = e.TenLoaiThung, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstLoaiThungUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.LoaiThung, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string loaiThung)
    {
        try { await service.DeleteAsync(loaiThung); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstLoaiThungFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_LoaiThung.xlsx");
}
