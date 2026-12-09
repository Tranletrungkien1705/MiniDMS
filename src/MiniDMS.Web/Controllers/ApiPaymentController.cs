using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Pmt_Payment & Pmt_Guarantee
/// (port 1:1 PmtPaymentController.cs — Pmt_Payment & PmtGuaranteeController.cs — Pmt_Guarantee).
/// Chống lỗi câm §12: cả POST/PUT lưu đủ cột (partial PUT không wipe) lẫn GET trả đủ cột nghiệp vụ.
/// Mọi lỗi nghiệp vụ trả đúng HTTP status (400/404/409) kèm mã lỗi nguồn ErridNDMSSales.*.
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiPaymentController(IPmtPaymentService paymentService, IPmtGuaranteeService guaranteeService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    // ═══════════════════════════════════════════════════════════════════════
    // Pmt_Payment — port 1:1 PmtPaymentController.cs — Pmt_Payment
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("pmt-payments")]
    public async Task<IActionResult> SearchPayments([FromQuery] PmtPaymentSearchFilter filter)
        => Ok(await paymentService.SearchAsync(filter));

    [HttpGet("pmt-payments/seq")]
    public async Task<IActionResult> GetSeqForPaymentNo([FromQuery] string? paymentType)
        => Ok(new { paymentNo = await paymentService.GetSeqForPaymentNoAsync(paymentType) });

    [HttpGet("pmt-payments/unc-seq")]
    public async Task<IActionResult> GetSeqForUNCNo([FromQuery] string? dealerCode)
        => Ok(new { uncNo = await paymentService.GetSeqForUNCNoAsync(dealerCode) });

    [HttpPost("pmt-payments/unc-content")]
    public IActionResult GetUNCContent([FromBody] UncContentReq req)
        => Ok(new { remark = paymentService.BuildUNCContent(req.DealerCode, req.PaymentType, req.CarIds ?? [], req.GuaranteeNos ?? []) });

    [HttpGet("pmt-payments/{paymentNo}")]
    public async Task<IActionResult> GetPayment(string paymentNo)
    {
        var entity = await paymentService.GetByPaymentNoAsync(paymentNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", error = $"Không tìm thấy phiếu thanh toán '{paymentNo}'." });
        return Ok(entity);
    }

    [HttpGet("pmt-payments/by-accounting/{accountingRecordNo}")]
    public async Task<IActionResult> GetByAccountingRecordNo(string accountingRecordNo)
    {
        var entity = await paymentService.GetByAccountingRecordNoAsync(accountingRecordNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", error = $"Không tìm thấy chứng từ KT '{accountingRecordNo}'." });
        return Ok(entity);
    }

    [HttpPost("pmt-payments")]
    public async Task<IActionResult> CreatePayment([FromBody] PmtPaymentCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await paymentService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPayment), new { paymentNo = created.PaymentNo }, created);
        });

    [HttpPut("pmt-payments/{paymentNo}")]
    public async Task<IActionResult> UpdatePayment(string paymentNo, [FromBody] PmtPaymentUpdateReq req)
        => await ExecAsync(async () => Ok(await paymentService.UpdateDLAsync(paymentNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-payments/{paymentNo}/approve")]
    public async Task<IActionResult> ApprovePayment(string paymentNo, [FromBody] PmtPaymentApproveReq? req)
        => await ExecAsync(async () => Ok(await paymentService.ApproveAHQAsync(paymentNo, req ?? new PmtPaymentApproveReq(null, null, null, null), CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-payments/{paymentNo}/confirm")]
    public async Task<IActionResult> ConfirmPayment(string paymentNo, [FromBody] PmtPaymentConfirmReq req)
        => await ExecAsync(async () => Ok(await paymentService.ConfirmHQAsync(paymentNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-payments/{paymentNo}/undo-confirm")]
    public async Task<IActionResult> UndoConfirmPayment(string paymentNo)
        => await ExecAsync(async () => Ok(await paymentService.UndoConfirmHQAsync(paymentNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-payments/{paymentNo}/reject")]
    public async Task<IActionResult> RejectPayment(string paymentNo, [FromBody] PmtPaymentReasonReq req)
        => await ExecAsync(async () => Ok(await paymentService.RejectAsync(paymentNo, req.RemarkReason, CurrentUser)));

    [HttpPost("pmt-payments/{paymentNo}/cancel")]
    public async Task<IActionResult> CancelPayment(string paymentNo, [FromBody] PmtPaymentReasonReq req)
        => await ExecAsync(async () => Ok(await paymentService.CancelHQAsync(paymentNo, req.RemarkReason, CurrentUser)));

    [HttpPost("pmt-payments/update-accounting-record")]
    public async Task<IActionResult> UpdateAccountingRecord([FromBody] List<PmtPaymentAccountingItem> items)
        => await ExecAsync(async () => Ok(new { updated = await paymentService.UpdateAccountingRecordNoHQAsync(items, CurrentUser) }));

    [HttpPost("pmt-payments/update-interest-rate")]
    public async Task<IActionResult> UpdateInterestRate([FromBody] List<PmtPaymentInterestRateItem> items)
        => await ExecAsync(async () => Ok(new { updated = await paymentService.UpdateInterestRateHQAsync(items, CurrentUser) }));

    [HttpPost("pmt-payments/{paymentNo}/push-bank")]
    public async Task<IActionResult> PushBank(string paymentNo)
        => await ExecAsync(async () => Ok(await paymentService.PushBankDLAsync(paymentNo, CurrentUser)));

    [HttpGet("pmt-payments/export")]
    public async Task<IActionResult> ExportPayments([FromQuery] PmtPaymentSearchFilter filter)
    {
        var bytes = await paymentService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_Payment_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Pmt_Guarantee — port 1:1 PmtGuaranteeController.cs — Pmt_Guarantee
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("pmt-guarantees")]
    public async Task<IActionResult> SearchGuarantees([FromQuery] PmtGuaranteeSearchFilter filter)
        => Ok(await guaranteeService.SearchAsync(filter));

    [HttpGet("pmt-guarantees/seq")]
    public async Task<IActionResult> GetSeqForGuaranteeNo()
        => Ok(new { guaranteeNo = await guaranteeService.GetSeqForGuaranteeNoAsync() });

    [HttpGet("pmt-guarantees/{guaranteeNo}")]
    public async Task<IActionResult> GetGuarantee(string guaranteeNo)
    {
        var entity = await guaranteeService.GetByGuaranteeNoAsync(guaranteeNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", error = $"Không tìm thấy thư bảo lãnh '{guaranteeNo}'." });
        return Ok(entity);
    }

    [HttpPost("pmt-guarantees")]
    public async Task<IActionResult> CreateGuarantee([FromBody] PmtGuaranteeCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await guaranteeService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetGuarantee), new { guaranteeNo = created.GuaranteeNo }, created);
        });

    [HttpPut("pmt-guarantees/{guaranteeNo}")]
    public async Task<IActionResult> UpdateGuarantee(string guaranteeNo, [FromBody] PmtGuaranteeUpdateReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdateHQAsync(guaranteeNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-guarantees/{guaranteeNo}/approve")]
    public async Task<IActionResult> ApproveGuarantee(string guaranteeNo, [FromBody] PmtGuaranteeApproveReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.ApproveHQAsync(guaranteeNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-guarantees/{guaranteeNo}/reject")]
    public async Task<IActionResult> RejectGuarantee(string guaranteeNo, [FromBody] PmtGuaranteeRejectReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.RejectAsync(guaranteeNo, req.RemarkReject, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-guarantees/{guaranteeNo}/reject-a")]
    public async Task<IActionResult> RejectGuaranteeA(string guaranteeNo, [FromBody] PmtGuaranteeRejectReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.RejectGrtAHQAsync(guaranteeNo, req.RemarkReject, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-guarantees/{guaranteeNo}/cancel-detail")]
    public async Task<IActionResult> CancelGuaranteeDetail(string guaranteeNo, [FromBody] PmtGuaranteeCancelDtlReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.CancelDtlHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-date-expired")]
    public async Task<IActionResult> UpdateDateExpired(string guaranteeNo, [FromBody] PmtGuaranteeUpdDateExpiredReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdDateExpiredHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-date-end")]
    public async Task<IActionResult> UpdateDateEnd(string guaranteeNo, [FromBody] PmtGuaranteeUpdDateEndReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdDateEndHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-guarantee-value")]
    public async Task<IActionResult> UpdateGuaranteeValue(string guaranteeNo, [FromBody] PmtGuaranteeUpdValueReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdGuaranteeValueHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-discount")]
    public async Task<IActionResult> UpdateDiscount(string guaranteeNo, [FromBody] PmtGuaranteeUpdDiscountReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdDiscountPmtValueHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-date-receive-root")]
    public async Task<IActionResult> UpdateDateReceiveRoot(string guaranteeNo, [FromBody] PmtGuaranteeUpdRootDateReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdDateRecieveGrtRootHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-bank-monitor")]
    public async Task<IActionResult> UpdateBankMonitor(string guaranteeNo, [FromBody] UpdateBankMonitorReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdBankCodeMonitorHQAsync(guaranteeNo, req.BankCodeMonitor, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/update-deferred-days")]
    public async Task<IActionResult> UpdateDeferredDays(string guaranteeNo, [FromBody] PmtGuaranteeUpdDeferredDaysReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.UpdNumberOfDaysDeferredPaymentHQAsync(guaranteeNo, req, CurrentUser)));

    [HttpPost("pmt-guarantees/{guaranteeNo}/attach-file")]
    public async Task<IActionResult> SaveAttachFile(string guaranteeNo, [FromBody] PmtGuaranteeAttachFileReq req)
        => await ExecAsync(async () => Ok(await guaranteeService.SaveAttachFileAsync(guaranteeNo, req, CurrentUser)));

    [HttpGet("pmt-guarantees/export")]
    public async Task<IActionResult> ExportGuarantees([FromQuery] PmtGuaranteeSearchFilter filter)
    {
        var bytes = await guaranteeService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_Guarantee_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public record UncContentReq(string DealerCode, string PaymentType, List<string>? CarIds, List<string?>? GuaranteeNos);
public record UpdateBankMonitorReq(string BankCodeMonitor);
