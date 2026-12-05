using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// =====================================================================
// Wave 18 Turbo-A: 27 MVC Controllers danh mục Mst*
// =====================================================================

/// <summary>1. Tổng hợp cung ứng phân phối VIN — port 1:1 MstMapVINSupplyDistributionSumController.cs — Mst_MapVINSupplyDistributionSum.</summary>
[Authorize]
public class MstMapVINSupplyDistributionSumController(IMstMapVINSupplyDistributionSumService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstMapVINSupplyDistributionSumFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstMapVINSupplyDistributionSumCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstMapVINSupplyDistributionSumCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SPDBSCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstMapVINSupplyDistributionSumUpdateReq { SPDBSName = e.SPDBSName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstMapVINSupplyDistributionSumUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SPDBSCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstMapVINSupplyDistributionSumFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_MapVINSupplyDistributionSum.xlsx");
}

/// <summary>2. Tình trạng hôn nhân — port 1:1 MstMarriageController.cs — Mst_Marriage.</summary>
[Authorize]
public class MstMarriageController(IMstMarriageService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstMarriageFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstMarriageCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstMarriageCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.MarriageCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstMarriageUpdateReq { Description = e.Description, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstMarriageUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.MarriageCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstMarriageFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Marriage.xlsx");
}

/// <summary>3. Tồn kho tối thiểu — port 1:1 MstMinInventoryController.cs — Mst_MinInventory.</summary>
[Authorize]
public class MstMinInventoryController(IMstMinInventoryService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstMinInventoryFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstMinInventoryCreateReq { FlagActive = "1", QtyInv = 5 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstMinInventoryCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ModelCode}/{c.SpecCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstMinInventoryUpdateReq { ModelName = e.ModelName, SpecDescription = e.SpecDescription, QtyInv = e.QtyInv, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstMinInventoryUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ModelCode, e.SpecCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode, string specCode)
    {
        try { await service.DeleteAsync(modelCode, specCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstMinInventoryFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_MinInventory.xlsx");
}

/// <summary>4. Tỷ lệ ngưỡng tồn kho bán hàng — port 1:1 MstMngRateTonKhoBanHangController.cs — Mst_MngRateTonKhoBanHang.</summary>
[Authorize]
public class MstMngRateTonKhoBanHangController(IMstMngRateTonKhoBanHangService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstMngRateTonKhoBanHangFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstMngRateTonKhoBanHangCreateReq { NguongBH = 10 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstMngRateTonKhoBanHangCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DealerCode}/{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstMngRateTonKhoBanHangUpdateReq { NguongBH = e.NguongBH, Remark = e.Remark, md_DealerName = e.md_DealerName, mcm_ModelName = e.mcm_ModelName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstMngRateTonKhoBanHangUpdateReq model)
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
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstMngRateTonKhoBanHangFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_MngRateTonKhoBanHang.xlsx");
}

/// <summary>5. Chữ ký số tổ chức — port 1:1 MstOrgCKSController.cs — Mst_OrgCKS.</summary>
[Authorize]
public class MstOrgCKSController(IMstOrgCKSService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstOrgCKSFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstOrgCKSCreateReq { FlagActive = "0" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstOrgCKSCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo CTS '{c.OrgCKSNumber}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstOrgCKSUpdateReq { OrgCKSOrg = e.OrgCKSOrg, EffDTimeStart = e.EffDTimeStart, EffDTimeEnd = e.EffDTimeEnd, Subject = e.Subject, MST = e.MST, NNTFullName = e.NNTFullName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstOrgCKSUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DealerCode, e.OrgCKSNumber, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.ApproveAsync(e.DealerCode, e.OrgCKSNumber, CurrentUser); TempData["Success"] = "Đã phê duyệt CTS."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.CancelAsync(e.DealerCode, e.OrgCKSNumber, CurrentUser); TempData["Success"] = "Đã hủy kích hoạt CTS."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string dealerCode, string orgCKSNumber)
    {
        try { await service.DeleteAsync(dealerCode, orgCKSNumber); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstOrgCKSFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_OrgCKS.xlsx");
}

/// <summary>6. Tham số hệ thống PDI — port 1:1 MstParamPDIController.cs — Mst_ParamPDI.</summary>
[Authorize]
public class MstParamPDIController(IMstParamPDIService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstParamPDIFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstParamPDICreateReq { ParamValue = "0" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstParamPDICreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ParamCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstParamPDIUpdateReq { ParamValue = e.ParamValue });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstParamPDIUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ParamCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstParamPDIFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_ParamPDI.xlsx");
}

/// <summary>7. Vật tư phụ tùng — port 1:1 MstPartController.cs — Mst_Part.</summary>
[Authorize]
public class MstPartController(IMstPartService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPartFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPartCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPartCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PartCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPartUpdateReq { PartName = e.PartName, PartNameFS = e.PartNameFS, PartDesc = e.PartDesc, PartUnitCodeStd = e.PartUnitCodeStd, PartUnitCodeDefault = e.PartUnitCodeDefault, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPartUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PartCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPartFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Part.xlsx");
}

/// <summary>8. Điều khoản thanh toán — port 1:1 MstPaymentTermController.cs — Mst_PaymentTerm.</summary>
[Authorize]
public class MstPaymentTermController(IMstPaymentTermService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPaymentTermFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet]
    public async Task<IActionResult> Create() => View(new MstPaymentTermCreateReq
    {
        PMTermNo = await service.GetSeqForPMTermNoAsync(),
        EffectiveDateFrom = DateTime.UtcNow.ToString("yyyy-MM-dd"),
        EffectiveDateTo = DateTime.UtcNow.AddMonths(6).ToString("yyyy-MM-dd"),
        DepositPercent = 10, GuaranteePercent = 90, GuaranteeDays = 30, DepositDutyEndDays = 7, GuaranteeEndDays = 45, DepositDealDateDays = 5, DutyCompletePercent = 100
    });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPaymentTermCreateReq model, string? detailsCsv, string? dealersCsv)
    {
        if (!string.IsNullOrWhiteSpace(detailsCsv))
            model.Details = ParseDetailsCsv(detailsCsv);
        if (!string.IsNullOrWhiteSpace(dealersCsv))
            model.Dealers = dealersCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(d => new MstPaymentTermDealerInput { DealerCode = d }).ToList();
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PMTermNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPaymentTermUpdateReq
        {
            EffectiveDateFrom = e.EffectiveDateFrom, EffectiveDateTo = e.EffectiveDateTo,
            DepositPercent = e.DepositPercent, GuaranteePercent = e.GuaranteePercent, GuaranteeDays = e.GuaranteeDays,
            DepositDutyEndDays = e.DepositDutyEndDays, GuaranteeEndDays = e.GuaranteeEndDays,
            DepositDealDateDays = e.DepositDealDateDays, DutyCompletePercent = e.DutyCompletePercent,
            Details = e.Details.Select(d => new MstPaymentTermDetailInput { ModelCode = d.ModelCode, SpecCode = d.SpecCode, FlagDepositPmt = d.FlagDepositPmt }).ToList(),
            Dealers = e.Dealers.Select(d => new MstPaymentTermDealerInput { DealerCode = d.DealerCode }).ToList()
        });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPaymentTermUpdateReq model, string? detailsCsv, string? dealersCsv)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        if (detailsCsv is not null) model.Details = ParseDetailsCsv(detailsCsv);
        if (dealersCsv is not null)
            model.Dealers = dealersCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(d => new MstPaymentTermDealerInput { DealerCode = d }).ToList();
        try { await service.UpdateAsync(e.PMTermNo, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPaymentTermFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_PaymentTerm.xlsx");
    private static List<MstPaymentTermDetailInput> ParseDetailsCsv(string csv)
        => csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => p.Split(':'))
            .Where(a => a.Length >= 2)
            .Select(a => new MstPaymentTermDetailInput { ModelCode = a[0].Trim(), SpecCode = a[1].Trim(), FlagDepositPmt = a.Length >= 3 ? a[2].Trim() : "1" })
            .ToList();
}

/// <summary>9. Hình thức thanh toán — port 1:1 MstPaymentTypeController.cs — Mst_PaymentType.</summary>
[Authorize]
public class MstPaymentTypeController(IMstPaymentTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPaymentTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPaymentTypeCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPaymentTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PaymentType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPaymentTypeUpdateReq { PaymentTypeName = e.PaymentTypeName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPaymentTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PaymentType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPaymentTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_PaymentType.xlsx");
}

/// <summary>10. Nhà máy sản xuất — port 1:1 MstPlantController.cs — Mst_Plant.</summary>
[Authorize]
public class MstPlantController(IMstPlantService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPlantFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPlantCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPlantCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PlantCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPlantUpdateReq { PlantName = e.PlantName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPlantUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PlantCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPlantFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Plant.xlsx");
}

/// <summary>11. Điểm giao nhận xe đăng ký — port 1:1 MstPointRegisController.cs — Mst_PointRegis.</summary>
[Authorize]
public class MstPointRegisController(IMstPointRegisService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPointRegisFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPointRegisCreateReq { FlagActive = "1", Radius = 200 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPointRegisCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PointRegisCode}/{c.DealerCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPointRegisUpdateReq { PointRegisName = e.PointRegisName, MapLongitude = e.MapLongitude, MapLatitude = e.MapLatitude, Radius = e.Radius, Remark = e.Remark, FlagActive = e.FlagActive, md_DealerName = e.md_DealerName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPointRegisUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PointRegisCode, e.DealerCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string pointRegisCode, string dealerCode)
    {
        try { await service.DeleteAsync(pointRegisCode, dealerCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPointRegisFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_PointRegis.xlsx");
}

/// <summary>12. Cảng biển — port 1:1 MstPortController.cs — Mst_Port.</summary>
[Authorize]
public class MstPortController(IMstPortService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPortFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPortCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPortCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PortCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPortUpdateReq { PortName = e.PortName, ProvinceCode = e.ProvinceCode, PortAddress = e.PortAddress, PortType = e.PortType });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPortUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PortCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPortFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Port.xlsx");
}

/// <summary>13. Loại cảng — port 1:1 MstPortTypeController.cs — Mst_PortType.</summary>
[Authorize]
public class MstPortTypeController(IMstPortTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPortTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPortTypeCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPortTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PortType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPortTypeUpdateReq { PortTypeName = e.PortTypeName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPortTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PortType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPortTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_PortType.xlsx");
}

/// <summary>14. Chức vụ — port 1:1 MstPositionController.cs — Mst_Position.</summary>
[Authorize]
public class MstPositionController(IMstPositionService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstPositionFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstPositionCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstPositionCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.PositionCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstPositionUpdateReq { PositionDesc = e.PositionDesc, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstPositionUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.PositionCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstPositionFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Position.xlsx");
}

/// <summary>15. Trình độ chuyên môn — port 1:1 MstQualificationController.cs — Mst_Qualification.</summary>
[Authorize]
public class MstQualificationController(IMstQualificationService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstQualificationFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstQualificationCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstQualificationCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.QualificationCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstQualificationUpdateReq { QualificationName = e.QualificationName, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstQualificationUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.QualificationCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstQualificationFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Qualification.xlsx");
}

/// <summary>16. Chương trình Quota nâng cấp ĐH — port 1:1 MstQuotaController.cs — Mst_Quota.</summary>
[Authorize]
public class MstQuotaController(IMstQuotaService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstQuotaFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstQuotaCreateReq { FlagActive = "1", QtyCondition = 1, QtyPromotion = 1, SOApprDateFrom = DateTime.UtcNow.ToString("yyyy-MM-dd"), SOApprDateTo = DateTime.UtcNow.AddMonths(3).ToString("yyyy-MM-dd") });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstQuotaCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.QuotaCode}/{c.DealerCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstQuotaUpdateReq { QuotaName = e.QuotaName, QtyPromotion = e.QtyPromotion, SOApprDateTo = e.SOApprDateTo, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstQuotaUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.QuotaCode, e.DealerCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string quotaCode, string dealerCode)
    {
        try { await service.DeleteAsync(quotaCode, dealerCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstQuotaFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Quota.xlsx");
}

/// <summary>17. Tỷ lệ duyệt ĐH tối đa — port 1:1 MstRateApprOrderModelMaxController.cs — Mst_RateApprOrderModelMax.</summary>
[Authorize]
public class MstRateApprOrderModelMaxController(IMstRateApprOrderModelMaxService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstRateApprOrderModelMaxFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstRateApprOrderModelMaxCreateReq { RateApprMax = 100 });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstRateApprOrderModelMaxCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DealerCode}/{c.ModelCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstRateApprOrderModelMaxUpdateReq { RateApprMax = e.RateApprMax, md_DealerName = e.md_DealerName, mcm_ModelName = e.mcm_ModelName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstRateApprOrderModelMaxUpdateReq model)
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
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstRateApprOrderModelMaxFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_RateApprOrderModelMax.xlsx");
}

/// <summary>18. Thông tin đăng ký xe — port 1:1 MstRegistrationInfoController.cs — Mst_RegistrationInfo.</summary>
[Authorize]
public class MstRegistrationInfoController(IMstRegistrationInfoService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstRegistrationInfoFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstRegistrationInfoCreateReq { RegistYear = DateTime.UtcNow.Year.ToString(), FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstRegistrationInfoCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.RegistYear}/{c.ProvinceCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstRegistrationInfoUpdateReq { ProvinceName = e.ProvinceName, Qty = e.Qty, RegistPercent = e.RegistPercent, TotalAmount = e.TotalAmount, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstRegistrationInfoUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.RegistYear, e.ProvinceCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string registYear, string provinceCode)
    {
        try { await service.DeleteAsync(registYear, provinceCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstRegistrationInfoFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_RegistrationInfo.xlsx");
}

/// <summary>19. Loại ĐN xuất hóa đơn — port 1:1 MstReqInvoiceTypeController.cs — Mst_ReqInvoiceType.</summary>
[Authorize]
public class MstReqInvoiceTypeController(IMstReqInvoiceTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstReqInvoiceTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstReqInvoiceTypeCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstReqInvoiceTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.ReqInvoiceType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstReqInvoiceTypeUpdateReq { ReqInvoiceTypeName = e.ReqInvoiceTypeName, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstReqInvoiceTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.ReqInvoiceType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstReqInvoiceTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_ReqInvoiceType.xlsx");
}

/// <summary>20. Chứng chỉ NVBH — port 1:1 MstSalesManCertificateController.cs — Mst_SalesManCertificate.</summary>
[Authorize]
public class MstSalesManCertificateController(IMstSalesManCertificateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSalesManCertificateFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSalesManCertificateCreateReq { EffStartCertificate = DateTime.UtcNow.Date, EffEndCertificate = DateTime.UtcNow.Date.AddYears(1) });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSalesManCertificateCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SMCerNo}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSalesManCertificateUpdateReq { SMCode = e.SMCode, SMHyundaiCode = e.SMHyundaiCode, SMName = e.SMName, DepartmentCode = e.DepartmentCode, SMType = e.SMType, DealerCode = e.DealerCode, CertificateCode = e.CertificateCode, CertificateName = e.CertificateName, EffStartCertificate = e.EffStartCertificate, EffEndCertificate = e.EffEndCertificate, Remark = e.Remark });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSalesManCertificateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SMCerNo, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSalesManCertificateFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SalesManCertificate.xlsx");
}

/// <summary>21. Loại nhân viên bán hàng — port 1:1 MstSalesManTypeController.cs — Mst_SalesManType.</summary>
[Authorize]
public class MstSalesManTypeController(IMstSalesManTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSalesManTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSalesManTypeCreateReq { FlagActive = "1", FlagEmail = "0" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSalesManTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.DepartmentCode}/{c.SMType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSalesManTypeUpdateReq { SMTypeName = e.SMTypeName, FlagEmail = e.FlagEmail, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSalesManTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DepartmentCode, e.SMType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string departmentCode, string smType)
    {
        try { await service.DeleteAsync(departmentCode, smType); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSalesManTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SalesManType.xlsx");
}

/// <summary>22. Chứng chỉ theo loại NVBH — port 1:1 MstSalesManTypeCertificateController.cs — Mst_SalesManTypeCertificate.</summary>
[Authorize]
public class MstSalesManTypeCertificateController(IMstSalesManTypeCertificateService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSalesManTypeCertificateFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSalesManTypeCertificateCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSalesManTypeCertificateCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.CertificateCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSalesManTypeCertificateUpdateReq { CertificateName = e.CertificateName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSalesManTypeCertificateUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.DepartmentCode, e.SMType, e.CertificateCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string departmentCode, string smType, string certificateCode)
    {
        try { await service.DeleteAsync(departmentCode, smType, certificateCode); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSalesManTypeCertificateFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SalesManTypeCertificate.xlsx");
}

/// <summary>23. Loại đơn đặt hàng — port 1:1 MstSalesOrderTypeController.cs — Mst_SalesOrderType.</summary>
[Authorize]
public class MstSalesOrderTypeController(IMstSalesOrderTypeService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSalesOrderTypeFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSalesOrderTypeCreateReq());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSalesOrderTypeCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SOType}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSalesOrderTypeUpdateReq { SOTypeName = e.SOTypeName });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSalesOrderTypeUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SOType, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSalesOrderTypeFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SalesOrderType.xlsx");
}

/// <summary>24. Chính sách bán hàng — port 1:1 MstSalesPolicyController.cs — Mst_SalesPolicy.</summary>
[Authorize]
public class MstSalesPolicyController(IMstSalesPolicyService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSalesPolicyFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSalesPolicyCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSalesPolicyCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SPCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSalesPolicyUpdateReq { SPName = e.SPName, FlagActive = e.FlagActive, SOP_P01 = e.SOP_P01, SOP_P02 = e.SOP_P02, SOP_P03 = e.SOP_P03, SOP_P11 = e.SOP_P11, SOP_P12 = e.SOP_P12, SOP_P13 = e.SOP_P13, SOU_P01 = e.SOU_P01, SOU_P02 = e.SOU_P02, SOU_P03 = e.SOU_P03, SOU_P11 = e.SOU_P11, SOU_P12 = e.SOU_P12, SOU_P13 = e.SOU_P13 });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSalesPolicyUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SPCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSalesPolicyFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SalesPolicy.xlsx");
}

/// <summary>25. Cấu hình chạy Job — port 1:1 MstSettingRunJobController.cs — Mst_SettingRunJob.</summary>
[Authorize]
public class MstSettingRunJobController(IMstSettingRunJobService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSettingRunJobFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSettingRunJobCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSettingRunJobCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.JobCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSettingRunJobUpdateReq { JobName = e.JobName, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSettingRunJobUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.JobCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSettingRunJobFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SettingRunJob.xlsx");
}

/// <summary>26. Nguồn hóa đơn — port 1:1 MstSourceInvoiceController.cs — Mst_SourceInvoice.</summary>
[Authorize]
public class MstSourceInvoiceController(IMstSourceInvoiceService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstSourceInvoiceFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstSourceInvoiceCreateReq { FlagActive = "1" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSourceInvoiceCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.SourceInvoiceCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstSourceInvoiceUpdateReq { NetworkID = e.NetworkID, SourceInvoiceName = e.SourceInvoiceName, Remark = e.Remark, FlagActive = e.FlagActive });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSourceInvoiceUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.SourceInvoiceCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstSourceInvoiceFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_SourceInvoice.xlsx");
}

/// <summary>27. Kho bãi xe — port 1:1 MstStorageController.cs — Mst_Storage.</summary>
[Authorize]
public class MstStorageController(IMstStorageService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";
    [HttpGet] public async Task<IActionResult> Index([FromQuery] MstStorageFilter filter) { ViewBag.Filter = filter; return View(await service.SearchAsync(filter)); }
    [HttpGet] public IActionResult Create() => View(new MstStorageCreateReq { FlagInventoryCost = "0" });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstStorageCreateReq model)
    {
        try { var c = await service.CreateAsync(model, CurrentUser); TempData["Success"] = $"Đã tạo '{c.StorageCode}'."; return RedirectToAction(nameof(Details), new { id = c.Id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); return View(model); }
    }
    [HttpGet] public async Task<IActionResult> Details(int id) { var e = await service.GetByIdAsync(id); return e == null ? NotFound() : View(e); }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        ViewBag.Item = e;
        return View(new MstStorageUpdateReq { StorageName = e.StorageName, ProvinceCode = e.ProvinceCode, StorageAddress = e.StorageAddress, StorageType = e.StorageType, FlagInventoryCost = e.FlagInventoryCost });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstStorageUpdateReq model)
    {
        var e = await service.GetByIdAsync(id); if (e == null) return NotFound();
        try { await service.UpdateAsync(e.StorageCode, model, CurrentUser); TempData["Success"] = "Đã cập nhật."; return RedirectToAction(nameof(Details), new { id }); }
        catch (CarDomainException ex) { ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}"); ViewBag.Item = e; return View(model); }
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try { await service.DeleteAsync(code); TempData["Success"] = "Đã xóa."; }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Export([FromQuery] MstStorageFilter filter) => File(await service.ExportAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Mst_Storage.xlsx");
}
