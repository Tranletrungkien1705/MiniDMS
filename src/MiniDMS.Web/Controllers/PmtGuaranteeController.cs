using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Bảo lãnh ngân hàng / LC — port 1:1 PmtGuaranteeController.cs — Pmt_Guarantee (2023.3.DMS.Sales, 44 actions).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details/Export) và đầy đủ thao tác duyệt/từ chối/hủy chi tiết/gia hạn/tất toán/đính kèm file.
/// </summary>
[Authorize]
public class PmtGuaranteeController(
    IPmtGuaranteeService guaranteeService,
    ICarCarService carCarService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtGuaranteeSearchFilter filter)
    {
        var result = await guaranteeService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await guaranteeService.GetSeqForGuaranteeNoAsync();
        await LoadSelectionListsAsync();
        return View(new PmtGuaranteeCreateReq
        {
            GuaranteeNo = seqNo,
            DealerCode = "VS058",
            BankCode = "MBB",
            BankName = "Ngân hàng TMCP Quân Đội (MBBank)",
            GuaranteeType = PmtGuaranteeConst.GuaranteeType.BL,
            DateOpen = DateTime.Today,
            DateExpired = DateTime.Today.AddDays(60),
            Term = 60,
            TermActual = 60,
            TypeFee = PmtGuaranteeConst.TypeFee.Percent,
            Fee = 1.5m,
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            Details = [new PmtGuaranteeDetailCreateItem()]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtGuaranteeCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await guaranteeService.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo thư bảo lãnh {created.GuaranteeNo} ({created.TotalAmount:N0} ₫).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtGuaranteeDetailCreateItem());
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await guaranteeService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.GuaranteeId = entity.Id;
        ViewBag.GuaranteeNo = entity.GuaranteeNo;
        ViewBag.GuaranteeStatus = entity.GuaranteeStatus;
        ViewBag.DealerCode = entity.DealerCode;
        return View(new PmtGuaranteeUpdateReq
        {
            BankGuaranteeNo = entity.BankGuaranteeNo,
            BankCode = entity.BankCode,
            BankName = entity.BankName,
            GuaranteeType = entity.GuaranteeType,
            DateOpen = entity.DateOpen,
            DateExpired = entity.DateExpired,
            DateEnd = entity.DateEnd,
            DateEnd_Discount = entity.DateEnd_Discount,
            DateRecieveGrtRoot = entity.DateRecieveGrtRoot,
            Term = entity.Term,
            TermActual = entity.TermActual,
            NumberOfDaysDeferredPayment = entity.NumberOfDaysDeferredPayment,
            DiscountPmtDate = entity.DiscountPmtDate,
            DiscountPmtValue = entity.DiscountPmtValue,
            Fee = entity.Fee,
            TypeFee = entity.TypeFee,
            BankCodeMonitor = entity.BankCodeMonitor,
            PMGBankCodeMonitor = entity.PMGBankCodeMonitor,
            FlagisHTC = entity.FlagisHTC,
            AttachFile = entity.AttachFile,
            Remark = entity.Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtGuaranteeUpdateReq model)
    {
        var existing = await guaranteeService.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var updated = await guaranteeService.UpdateHQAsync(existing.GuaranteeNo, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật thư bảo lãnh {updated.GuaranteeNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.GuaranteeId = existing.Id;
            ViewBag.GuaranteeNo = existing.GuaranteeNo;
            ViewBag.GuaranteeStatus = existing.GuaranteeStatus;
            ViewBag.DealerCode = existing.DealerCode;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await guaranteeService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtGuaranteeSearchFilter filter)
    {
        var bytes = await guaranteeService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_Guarantee_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    // ── Các thao tác vòng đời từ màn Details (port 1:1 PmtGuaranteeController.cs) ──

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveHQ(int id, string guaranteeNo, int term, int termActual, string? bankCodeMonitor)
    {
        try
        {
            await guaranteeService.ApproveHQAsync(guaranteeNo, new PmtGuaranteeApproveReq(term, termActual, bankCodeMonitor), CurrentUser);
            TempData["Success"] = $"Đã duyệt thư bảo lãnh {guaranteeNo} (P → A) và cập nhật hiệu lực lên Car_Car.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string guaranteeNo, string remarkReject)
    {
        try
        {
            await guaranteeService.RejectAsync(guaranteeNo, remarkReject, CurrentUser);
            TempData["Success"] = $"Đã từ chối thư bảo lãnh {guaranteeNo} (P → R).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectGrtAHQ(int id, string guaranteeNo, string remarkReject)
    {
        try
        {
            await guaranteeService.RejectGrtAHQAsync(guaranteeNo, remarkReject, CurrentUser);
            TempData["Success"] = $"Đã từ chối bảo lãnh đã duyệt {guaranteeNo} (A → R).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDtlHQ(int id, string guaranteeNo, string carId, string remarkCancel)
    {
        try
        {
            await guaranteeService.CancelDtlHQAsync(guaranteeNo, new PmtGuaranteeCancelDtlReq(carId, remarkCancel), CurrentUser);
            TempData["Success"] = $"Đã hủy chi tiết xe {carId} khỏi bảo lãnh {guaranteeNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdDateExpiredHQ(int id, string guaranteeNo, string carId, DateTime dateExpiredNew)
    {
        try
        {
            await guaranteeService.UpdDateExpiredHQAsync(guaranteeNo, new PmtGuaranteeUpdDateExpiredReq(carId, dateExpiredNew), CurrentUser);
            TempData["Success"] = $"Đã gia hạn ngày hết hạn xe {carId} đến {dateExpiredNew:yyyy-MM-dd}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdDateEndHQ(int id, string guaranteeNo, string carId, DateTime dateEndNew)
    {
        try
        {
            await guaranteeService.UpdDateEndHQAsync(guaranteeNo, new PmtGuaranteeUpdDateEndReq(carId, dateEndNew), CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày tất toán xe {carId} = {dateEndNew:yyyy-MM-dd}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdGuaranteeValueHQ(int id, string guaranteeNo, string carId, decimal guaranteeValueNew)
    {
        try
        {
            await guaranteeService.UpdGuaranteeValueHQAsync(guaranteeNo, new PmtGuaranteeUpdValueReq(carId, guaranteeValueNew), CurrentUser);
            TempData["Success"] = $"Đã cập nhật giá trị bảo lãnh xe {carId} = {guaranteeValueNew:N0} ₫.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdDiscountPmtValueHQ(int id, string guaranteeNo, DateTime discountPmtDate, decimal discountPmtValue)
    {
        try
        {
            await guaranteeService.UpdDiscountPmtValueHQAsync(guaranteeNo, new PmtGuaranteeUpdDiscountReq(discountPmtDate, discountPmtValue), CurrentUser);
            TempData["Success"] = $"Đã cập nhật chiết khấu trả đại lý {discountPmtValue:N0} ₫ ({discountPmtDate:yyyy-MM-dd}).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdDateRecieveGrtRootHQ(int id, string guaranteeNo, DateTime dateRecieveGrtRoot, string? bankGuaranteeNo)
    {
        try
        {
            await guaranteeService.UpdDateRecieveGrtRootHQAsync(guaranteeNo, new PmtGuaranteeUpdRootDateReq(dateRecieveGrtRoot, bankGuaranteeNo), CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngày nhận bản gốc BL = {dateRecieveGrtRoot:yyyy-MM-dd}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdBankCodeMonitorHQ(int id, string guaranteeNo, string bankCodeMonitor)
    {
        try
        {
            await guaranteeService.UpdBankCodeMonitorHQAsync(guaranteeNo, bankCodeMonitor, CurrentUser);
            TempData["Success"] = $"Đã cập nhật ngân hàng giám sát '{bankCodeMonitor}'.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdNumberOfDaysDeferredPaymentHQ(int id, string guaranteeNo, int numberOfDaysDeferredPayment, decimal? fee, string? typeFee)
    {
        try
        {
            await guaranteeService.UpdNumberOfDaysDeferredPaymentHQAsync(guaranteeNo, new PmtGuaranteeUpdDeferredDaysReq(numberOfDaysDeferredPayment, fee, typeFee), CurrentUser);
            TempData["Success"] = $"Đã cập nhật số ngày trả chậm LC = {numberOfDaysDeferredPayment} ngày.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAttachFile(int id, string guaranteeNo, string grtFileName, string? fileUrl, long fileSizeInBytes, string? grtFileRemark)
    {
        try
        {
            await guaranteeService.SaveAttachFileAsync(guaranteeNo, new PmtGuaranteeAttachFileReq(grtFileName, fileUrl, null, fileSizeInBytes, null, grtFileRemark), CurrentUser);
            TempData["Success"] = $"Đã đính kèm file '{grtFileName}'.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    // ── Endpoint JSON mirror ClientGate ──
    [HttpPost]
    public async Task<IActionResult> Search([FromForm] PmtGuaranteeSearchFilter filter)
        => Json(await guaranteeService.SearchAsync(filter));

    [HttpGet]
    public async Task<IActionResult> GetSeqForGuaranteeNo()
        => Json(new { guaranteeNo = await guaranteeService.GetSeqForGuaranteeNoAsync() });

    private async Task LoadSelectionListsAsync()
    {
        var cars = await carCarService.SearchAsync(new CarCarSearchFilter { CancelStatus = "1", PageSize = 200 });
        ViewBag.Cars = cars.Items.Select(x => x.Car).ToList();
    }
}
