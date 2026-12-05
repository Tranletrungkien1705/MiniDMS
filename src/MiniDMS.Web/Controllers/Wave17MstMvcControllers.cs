using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// =====================================================================
// Wave 17 Turbo-A: 27 MVC Controllers danh mục Mst*
// =====================================================================

/// <summary>1. Nhóm khách hàng cơ sở — port 1:1 MstCustomerBaseController.cs — Mst_CustomerBase.</summary>
[Authorize]
public class MstCustomerBaseController(IMstCustomerBaseService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstCustomerBaseFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstCustomerBaseCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCustomerBaseCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.CustomerBaseCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCustomerBaseUpdateReq { CustomerBaseName = e.CustomerBaseName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCustomerBaseUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CustomerBaseCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstCustomerBaseFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CustomerBase.xlsx");
}

/// <summary>2. Loại khách hàng — port 1:1 MstCustomerTypeController.cs — Mst_CustomerType.</summary>
[Authorize]
public class MstCustomerTypeController(IMstCustomerTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstCustomerTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstCustomerTypeCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCustomerTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.CustomerType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstCustomerTypeUpdateReq { CustomerTypeName = e.CustomerTypeName, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCustomerTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.CustomerType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstCustomerTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_CustomerType.xlsx");
}

/// <summary>3. Đại lý Hyundai — port 1:1 MstDealerController.cs — Mst_Dealer.</summary>
[Authorize]
public class MstDealerController(IMstDealerService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerCreateReq { FlagActive = "1", FlagDirect = "0", FlagTCG = "0", FlagAutoLXX = "0", FlagAutoMapVIN = "0", FlagAutoSOAppr = "0" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo đại lý '{c.DealerCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerUpdateReq
        {
            DealerType = e.DealerType, ProvinceCode = e.ProvinceCode, AreaCode = e.AreaCode, AreaName = e.AreaName,
            AreaRootCode = e.AreaRootCode, AreaRootName = e.AreaRootName, BUCode = e.BUCode, BUPattern = e.BUPattern,
            DealerName = e.DealerName, FlagDirect = e.FlagDirect, FlagActive = e.FlagActive, DealerScale = e.DealerScale,
            DealerPhoneNo = e.DealerPhoneNo, DealerFaxNo = e.DealerFaxNo, CompanyName = e.CompanyName, CompanyAddress = e.CompanyAddress,
            ShowroomAddress = e.ShowroomAddress, GarageAddress = e.GarageAddress, GaragePhoneNo = e.GaragePhoneNo, GarageFaxNo = e.GarageFaxNo,
            DirectorName = e.DirectorName, DirectorPhoneNo = e.DirectorPhoneNo, DirectorEmail = e.DirectorEmail,
            SalesManagerName = e.SalesManagerName, SalesManagerPhoneNo = e.SalesManagerPhoneNo, SalesManagerEmail = e.SalesManagerEmail,
            GarageManagerName = e.GarageManagerName, GarageManagerPhoneNo = e.GarageManagerPhoneNo, GarageManagerEmail = e.GarageManagerEmail,
            TaxCode = e.TaxCode, ContactName = e.ContactName, Signer = e.Signer, SignerPosition = e.SignerPosition,
            CtrNoSigner = e.CtrNoSigner, CtrNoSignerPosition = e.CtrNoSignerPosition, HTCSTAFFINCHARGE = e.HTCSTAFFINCHARGE, Remark = e.Remark,
            DealerAddress01 = e.DealerAddress01, DealerAddress02 = e.DealerAddress02, DealerAddress03 = e.DealerAddress03,
            DealerAddress04 = e.DealerAddress04, DealerAddress05 = e.DealerAddress05,
            FlagTCG = e.FlagTCG, FlagAutoLXX = e.FlagAutoLXX, FlagAutoMapVIN = e.FlagAutoMapVIN, FlagAutoSOAppr = e.FlagAutoSOAppr
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Dealer.xlsx");
}

/// <summary>4. Ngưỡng tồn kho ĐL — port 1:1 MstDealerInventoryThresholdController.cs — Mst_DealerInventoryThreshold.</summary>
[Authorize]
public class MstDealerInventoryThresholdController(IMstDealerInventoryThresholdService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerInventoryThresholdFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerInventoryThresholdCreateReq { FlagActive = "1", Qty = 5 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerInventoryThresholdCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo ngưỡng '{c.DealerCode}/{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerInventoryThresholdUpdateReq { Qty = e.Qty, FlagActive = e.FlagActive, MD_DealerName = e.MD_DealerName, MCM_ModelName = e.MCM_ModelName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerInventoryThresholdUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerCode, e.ModelCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string dealerCode, string modelCode)
    {
        try { await service.DeleteAsync(dealerCode, modelCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerInventoryThresholdFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DealerInventoryThreshold.xlsx");
}

/// <summary>5. Điểm bán hàng ĐL — port 1:1 MstDealerSaleController.cs — Mst_DealerSale.</summary>
[Authorize]
public class MstDealerSaleController(IMstDealerSaleService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerSaleFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerSaleCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerSaleCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DealerCode}/{c.DealerSaleCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerSaleUpdateReq { DealerName = e.DealerName, DealerSaleName = e.DealerSaleName, DealerSaleAddress = e.DealerSaleAddress, ProvinceCode = e.ProvinceCode, ProvinceName = e.ProvinceName, DistrictCode = e.DistrictCode, DistrictName = e.DistrictName, DealerScale = e.DealerScale, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerSaleUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerCode, e.DealerSaleCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string dealerCode, string dealerSaleCode)
    {
        try { await service.DeleteAsync(dealerCode, dealerSaleCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerSaleFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DealerSale.xlsx");
}

/// <summary>6. Nhóm loại hình bán hàng ĐL — port 1:1 MstDealerSalesGroupTypeController.cs — Mst_DealerSalesGroupType.</summary>
[Authorize]
public class MstDealerSalesGroupTypeController(IMstDealerSalesGroupTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerSalesGroupTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerSalesGroupTypeCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerSalesGroupTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SalesGroupType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerSalesGroupTypeUpdateReq { SalesGroupTypeName = e.SalesGroupTypeName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerSalesGroupTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SalesGroupType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerSalesGroupTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DealerSalesGroupType.xlsx");
}

/// <summary>7. Loại hình bán hàng ĐL — port 1:1 MstDealerSalesTypeController.cs — Mst_DealerSalesType.</summary>
[Authorize]
public class MstDealerSalesTypeController(IMstDealerSalesTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerSalesTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerSalesTypeCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerSalesTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SalesType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerSalesTypeUpdateReq { SalesGroupType = e.SalesGroupType, SalesTypeName = e.SalesTypeName, SalesTypeNameVN = e.SalesTypeNameVN, SalesTypeDescription = e.SalesTypeDescription, SalesTypeDescriptionVN = e.SalesTypeDescriptionVN, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerSalesTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SalesType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerSalesTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DealerSalesType.xlsx");
}

/// <summary>8. Loại đại lý — port 1:1 MstDealerTypeController.cs — Mst_DealerType.</summary>
[Authorize]
public class MstDealerTypeController(IMstDealerTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerTypeCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DealerType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerTypeUpdateReq { DealerTypeName = e.DealerTypeName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DealerType.xlsx");
}

/// <summary>9. Phân vùng đại lý — port 1:1 MstDealerZoneController.cs — Mst_DealerZone.</summary>
[Authorize]
public class MstDealerZoneController(IMstDealerZoneService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDealerZoneFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDealerZoneCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDealerZoneCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DealerCode}/{c.ZoneCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDealerZoneUpdateReq { Remark = e.Remark, FlagActive = e.FlagActive, MD_DealerName = e.MD_DealerName, MZ_ZoneName = e.MZ_ZoneName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDealerZoneUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerCode, e.ZoneCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string dealerCode, string zoneCode)
    {
        try { await service.DeleteAsync(dealerCode, zoneCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDealerZoneFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DealerZone.xlsx");
}

/// <summary>10. Trễ vận chuyển — port 1:1 MstDelayTransportsController.cs — Mst_DelayTransports.</summary>
[Authorize]
public class MstDelayTransportsController(IMstDelayTransportsService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDelayTransportsFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDelayTransportsCreateReq { FlagActive = "1", DelayTransport = 2 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDelayTransportsCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.StorageCode}/{c.DealerCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDelayTransportsUpdateReq { StorageName = e.StorageName, DealerName = e.DealerName, DelayTransport = e.DelayTransport, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDelayTransportsUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.StorageCode, e.DealerCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string storageCode, string dealerCode)
    {
        try { await service.DeleteAsync(storageCode, dealerCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDelayTransportsFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DelayTransports.xlsx");
}

/// <summary>11. Phòng ban — port 1:1 MstDepartmentController.cs — Mst_Department.</summary>
[Authorize]
public class MstDepartmentController(IMstDepartmentService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDepartmentFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDepartmentCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDepartmentCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DepartmentCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDepartmentUpdateReq { DepartmentName = e.DepartmentName, DepartmentDesc = e.DepartmentDesc, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDepartmentUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DepartmentCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDepartmentFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Department.xlsx");
}

/// <summary>12. Đơn giá thiết bị theo Spec — port 1:1 MstDevicePriceSpecController.cs — Mst_DevicePrice_Spec.</summary>
[Authorize]
public class MstDevicePriceSpecController(IMstDevicePriceSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDevicePriceSpecFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDevicePriceSpecCreateReq { FlagActive = "1", EffectiveDate = DateTime.UtcNow.ToString("yyyy-MM-dd"), VAT = 8 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDevicePriceSpecCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DeviceCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDevicePriceSpecUpdateReq { DeviceName = e.DeviceName, Price = e.Price, VAT = e.VAT, PriceVAT = e.PriceVAT, SpecDescription = e.SpecDescription, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDevicePriceSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DeviceTypeCode, e.SpecCode, e.DeviceCode, e.EffectiveDate, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate)
    {
        try { await service.DeleteAsync(deviceTypeCode, specCode, deviceCode, effectiveDate); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDevicePriceSpecFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DevicePrice_Spec.xlsx");
}

/// <summary>13. Loại thiết bị — port 1:1 MstDeviceTypeController.cs — Mst_DeviceType.</summary>
[Authorize]
public class MstDeviceTypeController(IMstDeviceTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDeviceTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDeviceTypeCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDeviceTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DeviceTypeCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDeviceTypeUpdateReq { DeviceTypeName = e.DeviceTypeName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDeviceTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DeviceTypeCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDeviceTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DeviceType.xlsx");
}

/// <summary>14. Thiết bị theo Spec — port 1:1 MstDeviceTypeSpecController.cs — Mst_DeviceType_Spec.</summary>
[Authorize]
public class MstDeviceTypeSpecController(IMstDeviceTypeSpecService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDeviceTypeSpecFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDeviceTypeSpecCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDeviceTypeSpecCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DeviceTypeCode}/{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDeviceTypeSpecUpdateReq { DeviceTypeName = e.DeviceTypeName, SpecDescription = e.SpecDescription, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDeviceTypeSpecUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DeviceTypeCode, e.SpecCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string deviceTypeCode, string specCode)
    {
        try { await service.DeleteAsync(deviceTypeCode, specCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDeviceTypeSpecFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DeviceType_Spec.xlsx");
}

/// <summary>15. Tỷ lệ chiết khấu &amp; phạt — port 1:1 MstDiscountController.cs — Mst_Discount.</summary>
[Authorize]
public class MstDiscountController(IMstDiscountService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDiscountFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDiscountCreateReq { EffectiveDate = DateTime.UtcNow.ToString("yyyy-MM-dd") });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDiscountCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.EffectiveDate}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDiscountUpdateReq { EffectiveDateEnd = e.EffectiveDateEnd, DiscountPercent = e.DiscountPercent, PenaltyPercent = e.PenaltyPercent, FnExpPercent = e.FnExpPercent, PmtDsTCGPercent = e.PmtDsTCGPercent, PenaltyPercentTCKT = e.PenaltyPercentTCKT });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDiscountUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.EffectiveDate, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string effectiveDate)
    {
        try { await service.DeleteAsync(effectiveDate); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDiscountFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Discount.xlsx");
}

/// <summary>16. Quận / Huyện — port 1:1 MstDistrictController.cs — Mst_District.</summary>
[Authorize]
public class MstDistrictController(IMstDistrictService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDistrictFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstDistrictCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDistrictCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DistrictCode}/{c.ProvinceCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDistrictUpdateReq { DistrictName = e.DistrictName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDistrictUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DistrictCode, e.ProvinceCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string districtCode, string provinceCode)
    {
        try { await service.DeleteAsync(districtCode, provinceCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDistrictFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_District.xlsx");
}

/// <summary>17. Điều kiện tạo LXX tự động — port 1:1 MstDOATConditionController.cs — Mst_DOATCondition.</summary>
[Authorize]
public class MstDOATConditionController(IMstDOATConditionService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstDOATConditionFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet]
    public async Task<IActionResult> Create() => View(new MstDOATConditionCreateReq
    {
        DOATConditionCode = await service.GetSeqAsync(),
        EffDateStart = DateTime.UtcNow.ToString("yyyy-MM-dd"),
        EffDateEnd = DateTime.UtcNow.AddMonths(3).ToString("yyyy-MM-dd"),
        FlagActive = "1"
    });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstDOATConditionCreateReq model, string? modelCodesCsv)
    {
        if (!string.IsNullOrWhiteSpace(modelCodesCsv))
            model.ModelCodes = modelCodesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DOATConditionCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstDOATConditionUpdateReq
        {
            EffDateStart = e.EffDateStart, EffDateEnd = e.EffDateEnd,
            FlagCQEndDate = e.FlagCQEndDate, FlagTaxPaymentDate = e.FlagTaxPaymentDate,
            FlagPtmCoc = e.FlagPtmCoc, FlagModel = e.FlagModel, ValFrom = e.ValFrom, ValTo = e.ValTo,
            FlagDutyComplete = e.FlagDutyComplete, DutyCompleteValFrom = e.DutyCompleteValFrom, DutyCompleteValTo = e.DutyCompleteValTo,
            FlagActive = e.FlagActive, ModelCodes = e.Details.Select(d => d.ModelCode).ToList()
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstDOATConditionUpdateReq model, string? modelCodesCsv)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        if (modelCodesCsv is not null)
            model.ModelCodes = modelCodesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        try { await service.UpdateAsync(e.DOATConditionCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstDOATConditionFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_DOATCondition.xlsx");
}

/// <summary>18. Email cảnh báo nhân viên — port 1:1 MstEmailStaffWarningController.cs — Mst_EmailStaffWarning.</summary>
[Authorize]
public class MstEmailStaffWarningController(IMstEmailStaffWarningService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstEmailStaffWarningFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstEmailStaffWarningCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstEmailStaffWarningCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.EmailSWCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstEmailStaffWarningUpdateReq { EmailSWValue = e.EmailSWValue, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstEmailStaffWarningUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.EmailSWCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstEmailStaffWarningFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_EmailStaffWarning.xlsx");
}

/// <summary>19. Hình thức hỗ trợ kinh doanh — port 1:1 MstFormBusinessSupportController.cs — Mst_FormBusinessSupport.</summary>
[Authorize]
public class MstFormBusinessSupportController(IMstFormBusinessSupportService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstFormBusinessSupportFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstFormBusinessSupportCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstFormBusinessSupportCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.FormBusinessSupportCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstFormBusinessSupportUpdateReq { FormBusinessSupportName = e.FormBusinessSupportName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstFormBusinessSupportUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.FormBusinessSupportCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstFormBusinessSupportFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_FormBusinessSupport.xlsx");
}

/// <summary>20. Công ty bảo hiểm — port 1:1 MstInsuranceCompanyController.cs — Mst_InsuranceCompany.</summary>
[Authorize]
public class MstInsuranceCompanyController(IMstInsuranceCompanyService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstInsuranceCompanyFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstInsuranceCompanyCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInsuranceCompanyCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.InsCompanyCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstInsuranceCompanyUpdateReq { InsCompanyName = e.InsCompanyName, FlagActive = e.FlagActive, Remark = e.Remark, BizUserType = e.BizUserType });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstInsuranceCompanyUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.InsCompanyCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstInsuranceCompanyFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_InsuranceCompany.xlsx");
}

/// <summary>21. Phí bảo hiểm vận chuyển — port 1:1 MstInsuranceFeeController.cs — Mst_InsuranceFee.</summary>
[Authorize]
public class MstInsuranceFeeController(IMstInsuranceFeeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstInsuranceFeeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstInsuranceFeeCreateReq { FlagActive = "1", EffStartDate = DateTime.UtcNow.ToString("yyyy-MM-dd") });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInsuranceFeeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.InsuranceContractNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstInsuranceFeeUpdateReq { InsurancePercent = e.InsurancePercent, EffStartDate = e.EffStartDate, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstInsuranceFeeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.InsuranceContractNo, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string contractNo)
    {
        try { await service.DeleteAsync(contractNo); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstInsuranceFeeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_InsuranceFee.xlsx");
}

/// <summary>22. Loại hình bảo hiểm — port 1:1 MstInsuranceTypeController.cs — Mst_InsuranceType.</summary>
[Authorize]
public class MstInsuranceTypeController(IMstInsuranceTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstInsuranceTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstInsuranceTypeCreateReq { FlagActive = "1", EffectiveDate = DateTime.UtcNow.ToString("yyyy-MM-dd") });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInsuranceTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.InsCompanyCode}/{c.InsTypeCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstInsuranceTypeUpdateReq { InsTypeName = e.InsTypeName, Rate = e.Rate, FlagActive = e.FlagActive, Remark = e.Remark });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstInsuranceTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.InsCompanyCode, e.InsTypeCode, e.EffectiveDate, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string insCompanyCode, string insTypeCode, string effectiveDate)
    {
        try { await service.DeleteAsync(insCompanyCode, insTypeCode, effectiveDate); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstInsuranceTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_InsuranceType.xlsx");
}

/// <summary>23. Chi phí lưu kho theo Model — port 1:1 MstInventoryCostController.cs — Mst_InventoryCost.</summary>
[Authorize]
public class MstInventoryCostController(IMstInventoryCostService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstInventoryCostFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstInventoryCostCreateReq { FlagActive = "1", Models = [new MstInventoryCostModelInput()] });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInventoryCostCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.CostTypeCode}/{c.StorageCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstInventoryCostUpdateReq
        {
            CostTypeName = e.CostTypeName,
            StorageName = e.StorageName,
            FlagActive = e.FlagActive,
            Models = e.Models.Select(m => new MstInventoryCostModelInput
            {
                ModelCode = m.ModelCode,
                ModelName = m.ModelName,
                UnitPrice = m.UnitPrice,
                Remark = m.Remark
            }).ToList()
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstInventoryCostUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        if (model.Models != null)
            model.Models = model.Models.Where(m => !string.IsNullOrWhiteSpace(m.ModelCode)).ToList();
        try { await service.UpdateAsync(e.CostTypeCode, e.StorageCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string costTypeCode, string storageCode)
    {
        try { await service.DeleteAsync(costTypeCode, storageCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstInventoryCostFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_InventoryCost.xlsx");
}

/// <summary>24. Ký hiệu hóa đơn (HTC / TCG) — port 1:1 MstInvoiceIDController.cs — Mst_InvoiceID.</summary>
[Authorize]
public class MstInvoiceIDController(IMstInvoiceIDService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstInvoiceIDFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstInvoiceIDCreateReq { InvoiceIDType = "HTC", FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInvoiceIDCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.InvoiceIDType}/{c.InvoiceIDCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstInvoiceIDUpdateReq { FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstInvoiceIDUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.InvoiceIDCode, e.InvoiceIDType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string invoiceIDCode, string invoiceIDType)
    {
        try { await service.DeleteAsync(invoiceIDCode, invoiceIDType); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstInvoiceIDFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_InvoiceID.xlsx");
}

/// <summary>25. Thiết lập xuất hóa đơn theo Model — port 1:1 MstInvoiceSetupController.cs — Mst_InvoiceSetup.</summary>
[Authorize]
public class MstInvoiceSetupController(IMstInvoiceSetupService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstInvoiceSetupFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstInvoiceSetupCreateReq { FlagInvoiceHTMV = "1", FlagInvoiceTCG = "0" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInvoiceSetupCreateReq model)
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
        return View(new MstInvoiceSetupUpdateReq { ModelName = e.ModelName, FlagInvoiceHTMV = e.FlagInvoiceHTMV, FlagInvoiceTCG = e.FlagInvoiceTCG });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstInvoiceSetupUpdateReq model)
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
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstInvoiceSetupFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_InvoiceSetup.xlsx");
}

/// <summary>26. Công việc bảo dưỡng — port 1:1 MstMaintainTaskController.cs — Mst_MaintainTask.</summary>
[Authorize]
public class MstMaintainTaskController(IMstMaintainTaskService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstMaintainTaskFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstMaintainTaskCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstMaintainTaskCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.MtnTkCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstMaintainTaskUpdateReq { MtnTkName = e.MtnTkName, MtnTkType = e.MtnTkType, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstMaintainTaskUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.MtnTkCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstMaintainTaskFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_MaintainTask.xlsx");
}

/// <summary>27. Hạng mục bảo dưỡng — port 1:1 MstMaintainTaskItemController.cs — Mst_MaintainTaskItem.</summary>
[Authorize]
public class MstMaintainTaskItemController(IMstMaintainTaskItemService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstMaintainTaskItemFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstMaintainTaskItemCreateReq { FlagActive = "1", ViewIdx = 1 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstMaintainTaskItemCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.MtnTkCode}/{c.MtnTkItemCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstMaintainTaskItemUpdateReq { MtnTkItemName = e.MtnTkItemName, ViewIdx = e.ViewIdx, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstMaintainTaskItemUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.MtnTkCode, e.MtnTkItemCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string mtnTkCode, string mtnTkItemCode)
    {
        try { await service.DeleteAsync(mtnTkCode, mtnTkItemCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstMaintainTaskItemFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_MaintainTaskItem.xlsx");
}
