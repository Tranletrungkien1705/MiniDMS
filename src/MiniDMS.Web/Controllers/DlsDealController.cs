using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Giao dịch bán lẻ — port 1:1 DlsDealController.cs — DLS_Deal (2023.3.DMS.Sales, 31 actions).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details/Export) và các thao tác duyệt/hủy/xóa/cập nhật biển số, hóa đơn, file đính kèm, kiểm chứng.
/// </summary>
[Authorize]
public class DlsDealController(
    IDlsDealService dealService,
    ICarCarService carCarService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] DlsDealSearchFilter filter)
    {
        var result = await dealService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await dealService.GetSeqForDlsDealAsync();
        await LoadSelectionListsAsync();
        return View(new DlsDealCreateReq
        {
            DealNo = seqNo,
            DealerCode = "VS058",
            SalesType = DlsDealConst.SalesType.RetailNormal,
            DealDate = DateTime.Today,
            FlagPDIEnabled = true,
            Details = [new DlsDealDetailInputItem()]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DlsDealCreateReq model, string? submitMode)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = string.Equals(submitMode, "HQ", StringComparison.OrdinalIgnoreCase)
                ? await dealService.CreateHQAsync(model, CurrentUser)
                : await dealService.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo giao dịch bán lẻ {created.DealNo} ({created.Details.Count} xe).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new DlsDealDetailInputItem());
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await dealService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.DealId = entity.Id;
        ViewBag.DealNo = entity.DealNo;
        ViewBag.CtmCareFlag = entity.CtmCareFlag;
        var req = new DlsDealCreateReq
        {
            DealNo = entity.DealNo,
            DealerCode = entity.DealerCode,
            DealerName = entity.DealerName,
            AreaNameDealer = entity.AreaNameDealer,
            DealerCodeBuyer = entity.DealerCodeBuyer,
            DealNoUser = entity.DealNoUser,
            DlrContractNo = entity.DlrContractNo,
            SalesType = entity.SalesType,
            DealDate = entity.DealDate,
            SMCode = entity.SMCode,
            DealerSaleCode = entity.DealerSaleCode,
            DealerSaleName = entity.DealerSaleName,
            CustomerCodeBuyer = entity.CustomerCodeBuyer,
            BuyerName = entity.BuyerName,
            BuyerPhone = entity.BuyerPhone,
            BuyerAddress = entity.BuyerAddress,
            BuyerProvince = entity.BuyerProvince,
            CustomerCodeHolder = entity.CustomerCodeHolder,
            HolderName = entity.HolderName,
            HolderPhone = entity.HolderPhone,
            HolderAddress = entity.HolderAddress,
            CustomerCodeDriver = entity.CustomerCodeDriver,
            DriverName = entity.DriverName,
            DriverPhone = entity.DriverPhone,
            DriverAddress = entity.DriverAddress,
            FlagPDIEnabled = entity.FlagPDI != CarVinConst.Flag.Inactive,
            FlagPDI = entity.FlagPDI,
            ReasonNotPDI = entity.ReasonNotPDI,
            BankCode = entity.BankCode,
            BankName = entity.BankName
        };
        return View(req);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DlsDealCreateReq model)
    {
        var existing = await dealService.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var upd = new DlsDealUpdateReq
            {
                DealerCodeBuyer = model.DealerCodeBuyer ?? "",
                DealNoUser = model.DealNoUser ?? "",
                DlrContractNo = model.DlrContractNo ?? "",
                SalesType = model.SalesType,
                DealDate = model.DealDate,
                SMCode = model.SMCode ?? "",
                DealerSaleCode = model.DealerSaleCode ?? "",
                DealerSaleName = model.DealerSaleName ?? "",
                CustomerCodeBuyer = model.CustomerCodeBuyer ?? "",
                BuyerName = model.BuyerName ?? "",
                BuyerPhone = model.BuyerPhone ?? "",
                BuyerAddress = model.BuyerAddress ?? "",
                BuyerProvince = model.BuyerProvince ?? "",
                CustomerCodeHolder = model.CustomerCodeHolder ?? "",
                HolderName = model.HolderName ?? "",
                HolderPhone = model.HolderPhone ?? "",
                HolderAddress = model.HolderAddress ?? "",
                CustomerCodeDriver = model.CustomerCodeDriver ?? "",
                DriverName = model.DriverName ?? "",
                DriverPhone = model.DriverPhone ?? "",
                DriverAddress = model.DriverAddress ?? "",
                FlagPDIEnabled = model.FlagPDIEnabled,
                ReasonNotPDI = model.ReasonNotPDI ?? "",
                BankCode = model.BankCode ?? "",
                BankName = model.BankName ?? ""
            };
            var updated = await dealService.UpdateCustomerCodeDriverAsync(existing.DealNo, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật giao dịch {updated.DealNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.DealId = existing.Id;
            ViewBag.DealNo = existing.DealNo;
            ViewBag.CtmCareFlag = existing.CtmCareFlag;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await dealService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] DlsDealSearchFilter filter)
    {
        var bytes = await dealService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLS_Deal_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    [HttpGet]
    public IActionResult ExportTplUpdateMulti()
        => File(dealService.ExportTplUpdateMulti(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Template_DLS_Deal_UpdateMulti.xlsx");

    [HttpGet]
    public IActionResult ExportTplUpdateMultiPlateNo()
        => File(dealService.ExportTplUpdateMultiPlateNo(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Template_DLS_Deal_UpdateMultiPlateNo.xlsx");

    // ── Thao tác vòng đời & cập nhật từ màn Details ──

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string dealNo, string carId, string flagPdi, string? reasonNotPdi, DateTime? deliveryDate)
    {
        try
        {
            await dealService.ApproveAsync(dealNo, new DlsDealApproveReq(carId, flagPdi, reasonNotPdi, deliveryDate), CurrentUser);
            TempData["Success"] = $"Đã duyệt giao xe {carId} (P → A) trong giao dịch {dealNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string dealNo)
    {
        try
        {
            await dealService.CancelAsync(dealNo, CurrentUser);
            TempData["Success"] = $"Đã hủy giao dịch {dealNo} và hoàn trả trạng thái Car_Car về N.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDL(int id, string dealNo)
    {
        try
        {
            await dealService.DeleteDLAsync(dealNo, CurrentUser);
            TempData["Success"] = $"Đã xóa giao dịch {dealNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAdminHQ(int id, string dealNo)
    {
        try
        {
            await dealService.DeleteAdminHQAsync(dealNo, CurrentUser);
            TempData["Success"] = $"HQ đã xóa giao dịch {dealNo}.";
            return RedirectToAction(nameof(Index));
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDtlDeliveryDateHQ(int id, string dealNo, string carId, DateTime deliveryDate)
    {
        try
        {
            await dealService.UpdateDtlDeliveryDateHQAsync(dealNo, carId, deliveryDate, CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày giao xe {deliveryDate:yyyy-MM-dd} cho xe {carId}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDtlPlateNo(int id, string dealNo, string carId, string plateNo)
    {
        try
        {
            await dealService.UpdateDtlPlateNoAsync(dealNo, new DlsDealUpdPlateNoReq(carId, plateNo), CurrentUser);
            TempData["Success"] = $"Đã cập nhật biển số {plateNo} cho xe {carId}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDtlCusInvoiceNo(int id, string dealNo, string carId, string cusInvoiceNo, DateTime? cusInvoiceDate, string? osHddtCode, string? osHddtLink)
    {
        try
        {
            await dealService.UpdateDtlCusInvoiceNoAsync(dealNo, new DlsDealUpdCusInvoiceReq(carId, cusInvoiceNo, cusInvoiceDate, osHddtCode, osHddtLink), CurrentUser);
            TempData["Success"] = $"Đã cập nhật hóa đơn KH {cusInvoiceNo} cho xe {carId}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDealAttachFile(int id, string dealNo, string fileType, string fileName, string? fileUrl, string? dlsRemark)
    {
        try
        {
            await dealService.UpdateDealAttachFileAsync(dealNo, fileType, [new DlsDealAttachInputItem { FileName = fileName, DlsFileName = fileName, FileUrl = fileUrl, DlsRemark = dlsRemark }], CurrentUser);
            TempData["Success"] = $"Đã cập nhật file đính kèm ({fileType}) cho {dealNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMultiCtmCareInfHQ(int id, string dealNo, string ctmCareFlag, string? ctmCareRemark)
    {
        try
        {
            await dealService.UpdateMultiCtmCareInfHQAsync([new DlsDealMultiCtmCareItem(dealNo, ctmCareFlag, ctmCareRemark)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật trạng thái kiểm chứng CtmCareFlag={ctmCareFlag} cho {dealNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PushCarSvCustomerCarHQ(int id, string dealNo)
    {
        try
        {
            var syncId = await dealService.PushCarSvCustomerCarHQAsync(dealNo, CurrentUser);
            TempData["Success"] = $"Đã đồng bộ thông tin khách hàng/xe sang CarService ({syncId}).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    // ── JSON Endpoints mirror ClientGate ──

    [HttpPost]
    public async Task<IActionResult> Search([FromForm] DlsDealSearchFilter filter)
        => Json(await dealService.SearchAsync(filter));

    [HttpGet]
    public async Task<IActionResult> GetSeqForDlsDeal()
        => Json(new { dealNo = await dealService.GetSeqForDlsDealAsync() });

    private async Task LoadSelectionListsAsync()
    {
        var cars = await carCarService.SearchAsync(new CarCarSearchFilter { CancelStatus = "1", PageSize = 200 });
        ViewBag.Cars = cars.Items.Select(x => x.Car).ToList();
    }
}
