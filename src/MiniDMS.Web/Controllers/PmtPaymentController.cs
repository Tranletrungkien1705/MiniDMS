using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Thanh toán xe — port 1:1 PmtPaymentController.cs — Pmt_Payment (2023.3.DMS.Sales, 48 actions).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details/Print/Export) và đầy đủ thao tác duyệt/xác nhận/hủy/đẩy MBBank.
/// </summary>
[Authorize]
public class PmtPaymentController(
    IPmtPaymentService paymentService,
    IPmtGuaranteeService guaranteeService,
    ICarCarService carCarService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PmtPaymentSearchFilter filter)
    {
        var result = await paymentService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await paymentService.GetSeqForPaymentNoAsync(PmtPaymentConst.PaymentType.Payment);
        var uncNo = await paymentService.GetSeqForUNCNoAsync("VS058");
        await LoadSelectionListsAsync();
        return View(new PmtPaymentCreateReq
        {
            PaymentNo = seqNo,
            BankPaymentNo = uncNo,
            DealerCode = "VS058",
            PaymentType = PmtPaymentConst.PaymentType.Payment,
            Funds = PmtPaymentConst.Funds.Self,
            BankCodeSend = "MBB",
            BankCodeReceive = "MBB",
            BankAccountReceive = "999888777666",
            Details = [new PmtPaymentDetailCreateItem()]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PmtPaymentCreateReq model)
    {
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var created = await paymentService.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo phiếu thanh toán {created.PaymentNo} ({created.PaymentValue:N0} ₫).";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtPaymentDetailCreateItem());
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await paymentService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        await LoadSelectionListsAsync();
        ViewBag.PaymentId = entity.Id;
        ViewBag.PaymentNo = entity.PaymentNo;
        ViewBag.PaymentStatus = entity.PaymentStatus;
        var req = new PmtPaymentCreateReq
        {
            PaymentNo = entity.PaymentNo,
            DealerCode = entity.DealerCode,
            CompanyName = entity.CompanyName,
            CompanyAddress = entity.CompanyAddress,
            PaymentType = entity.PaymentType,
            GuaranteeType = entity.GuaranteeType,
            PaymentType_TTCORTTBL = entity.PaymentType_TTCORTTBL,
            BankPaymentNo = entity.BankPaymentNo,
            TotalAmount = entity.TotalAmount,
            DiscountValue = entity.DiscountValue,
            BankCodeSend = entity.BankCodeSend,
            BankNameSend = entity.BankNameSend,
            BankAccountSend = entity.BankAccountSend,
            BankCodeReceive = entity.BankCodeReceive,
            BankNameReceive = entity.BankNameReceive,
            BankAccountReceive = entity.BankAccountReceive ?? "",
            Funds = entity.Funds,
            BankLending = entity.BankLending,
            InterestRate = entity.InterestRate,
            LoanPeriod = entity.LoanPeriod,
            NumberOfDaysDeferredPayment = entity.NumberOfDaysDeferredPayment,
            Remark = entity.Remark,
            Details = entity.Details.Select(d => new PmtPaymentDetailCreateItem
            {
                CarId = d.CarId,
                GuaranteeNo = d.GuaranteeNo,
                GuaranteeType = d.GuaranteeType,
                DlrCtrNo = d.DlrCtrNo,
                Amount = d.Amount
            }).ToList()
        };
        if (req.Details.Count == 0) req.Details.Add(new PmtPaymentDetailCreateItem());
        return View(req);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PmtPaymentCreateReq model)
    {
        var existing = await paymentService.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Details = (model.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        try
        {
            var upd = new PmtPaymentUpdateReq
            {
                PaymentType = model.PaymentType,
                GuaranteeType = model.GuaranteeType,
                PaymentType_TTCORTTBL = model.PaymentType_TTCORTTBL,
                BankPaymentNo = model.BankPaymentNo,
                TotalAmount = model.TotalAmount,
                DiscountValue = model.DiscountValue,
                BankCodeSend = model.BankCodeSend,
                BankNameSend = model.BankNameSend,
                BankAccountSend = model.BankAccountSend,
                BankCodeReceive = model.BankCodeReceive,
                BankNameReceive = model.BankNameReceive,
                BankAccountReceive = model.BankAccountReceive,
                Funds = model.Funds,
                BankLending = model.BankLending,
                InterestRate = model.InterestRate,
                LoanPeriod = model.LoanPeriod,
                NumberOfDaysDeferredPayment = model.NumberOfDaysDeferredPayment,
                CompanyName = model.CompanyName,
                CompanyAddress = model.CompanyAddress,
                Remark = model.Remark,
                Details = model.Details
            };
            var updated = await paymentService.UpdateDLAsync(existing.PaymentNo, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật phiếu thanh toán {updated.PaymentNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Details.Count == 0) model.Details.Add(new PmtPaymentDetailCreateItem());
            ViewBag.PaymentId = existing.Id;
            ViewBag.PaymentNo = existing.PaymentNo;
            ViewBag.PaymentStatus = existing.PaymentStatus;
            await LoadSelectionListsAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await paymentService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await paymentService.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] PmtPaymentSearchFilter filter)
    {
        var bytes = await paymentService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_Payment_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    // ── Các thao tác vòng đời từ màn Details (port 1:1 PmtPaymentController.cs) ──

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveAHQ(int id, string paymentNo, string? accountingRecordNo, DateTime? paymentEndDate, string? tcfRemark)
    {
        try
        {
            await paymentService.ApproveAHQAsync(paymentNo, new PmtPaymentApproveReq(accountingRecordNo, paymentEndDate, tcfRemark, null), CurrentUser);
            TempData["Success"] = $"Đã duyệt tiền về (P → A) cho phiếu {paymentNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmHQ(int id, string paymentNo, string accountingRecordNo, DateTime? paymentEndDate)
    {
        try
        {
            await paymentService.ConfirmHQAsync(paymentNo, new PmtPaymentConfirmReq(accountingRecordNo, paymentEndDate), CurrentUser);
            TempData["Success"] = $"Đã xác nhận chứng từ kế toán {accountingRecordNo} (A → F) và đồng bộ trạng thái Car_Car / Pmt_Guarantee.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UndoConfirmHQ(int id, string paymentNo)
    {
        try
        {
            await paymentService.UndoConfirmHQAsync(paymentNo, CurrentUser);
            TempData["Success"] = $"Đã hủy xác nhận (F → A) cho phiếu {paymentNo} và tính lại Car_Car / Pmt_Guarantee.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string paymentNo, string remarkReason)
    {
        try
        {
            await paymentService.RejectAsync(paymentNo, remarkReason, CurrentUser);
            TempData["Success"] = $"Đã từ chối phiếu thanh toán {paymentNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelHQ(int id, string paymentNo, string remarkReason)
    {
        try
        {
            await paymentService.CancelHQAsync(paymentNo, remarkReason, CurrentUser);
            TempData["Success"] = $"Đã hủy phiếu thanh toán {paymentNo} (A → C).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAccountingRecordNoHQ(int id, string paymentNo, string accountingRecordNo)
    {
        try
        {
            await paymentService.UpdateAccountingRecordNoHQAsync([new PmtPaymentAccountingItem(paymentNo, accountingRecordNo)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật số chứng từ KT mới '{accountingRecordNo}' cho {paymentNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateInterestRateHQ(int id, string paymentNo, decimal interestRate, decimal loanPeriod)
    {
        try
        {
            await paymentService.UpdateInterestRateHQAsync([new PmtPaymentInterestRateItem(paymentNo, interestRate, loanPeriod)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật lãi suất {interestRate}% / kỳ hạn {loanPeriod} tháng cho {paymentNo} và toàn bộ chi tiết xe.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PushBankDL(int id, string paymentNo)
    {
        try
        {
            var updated = await paymentService.PushBankDLAsync(paymentNo, CurrentUser);
            TempData["Success"] = $"Đã đẩy lệnh thanh toán {paymentNo} sang EBank MBBank (Mã GD: {updated.TCF_MaGiaoDich}).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    // ── Endpoint JSON mirror ClientGate ──
    [HttpPost]
    public async Task<IActionResult> Search([FromForm] PmtPaymentSearchFilter filter)
        => Json(await paymentService.SearchAsync(filter));

    [HttpGet]
    public async Task<IActionResult> GetSeqForPaymentNo(string? paymentType)
        => Json(new { paymentNo = await paymentService.GetSeqForPaymentNoAsync(paymentType) });

    [HttpGet]
    public async Task<IActionResult> GetSeqForUNCNo(string? dealerCode)
        => Json(new { uncNo = await paymentService.GetSeqForUNCNoAsync(dealerCode) });

    private async Task LoadSelectionListsAsync()
    {
        var cars = await carCarService.SearchAsync(new CarCarSearchFilter { CancelStatus = "1", PageSize = 200 });
        ViewBag.Cars = cars.Items.Select(x => x.Car).ToList();
        var grts = await guaranteeService.SearchAsync(new PmtGuaranteeSearchFilter { GuaranteeStatus = "A", PageSize = 200 });
        ViewBag.ApprovedGuarantees = grts.Items;
    }
}
