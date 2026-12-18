using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 3: DLS_Deal (31 actions) &amp; PRD_PaymentReqDiscount (25 actions).
/// Chống lỗi câm §12: cả POST/PUT lưu đủ cột (partial PUT không wipe) lẫn GET trả đủ cột nghiệp vụ.
/// Mọi lỗi nghiệp vụ trả đúng HTTP status (400/404/409) kèm mã lỗi nguồn ErridNDMSSales.*.
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiDealDiscountController(
    IDlsDealService dealService,
    IPrdPaymentReqDiscountService discountService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    // ═══════════════════════════════════════════════════════════════════════
    // DLS_Deal — port 1:1 DlsDealController.cs — DLS_Deal
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dls-deals")]
    public async Task<IActionResult> SearchDeals([FromQuery] DlsDealSearchFilter filter)
        => Ok(await dealService.SearchAsync(filter));

    [HttpGet("dls-deals/seq")]
    public async Task<IActionResult> GetSeqForDlsDeal()
        => Ok(new { dealNo = await dealService.GetSeqForDlsDealAsync() });

    [HttpGet("dls-deals/sync-search")]
    public async Task<IActionResult> SearchForSyncCustomerCar([FromQuery] string? dealNo, [FromQuery] string? carId, [FromQuery] string? vin, [FromQuery] int pageIndex = 0, [FromQuery] int pageSize = 50)
        => Ok(await dealService.SearchForSyncCustomerCarAsync(dealNo, carId, vin, pageIndex, pageSize));

    [HttpGet("dls-deals/{dealNo}")]
    public async Task<IActionResult> GetDeal(string dealNo)
    {
        var entity = await dealService.GetByDealNoAsync(dealNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", error = $"Không tìm thấy giao dịch '{dealNo}'." });
        return Ok(entity);
    }

    [HttpPost("dls-deals")]
    public async Task<IActionResult> CreateDealDL([FromBody] DlsDealCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await dealService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDeal), new { dealNo = created.DealNo }, created);
        });

    [HttpPost("dls-deals/hq")]
    public async Task<IActionResult> CreateDealHQ([FromBody] DlsDealCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await dealService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDeal), new { dealNo = created.DealNo }, created);
        });

    [HttpPut("dls-deals/{dealNo}")]
    public async Task<IActionResult> UpdateDealCustomer(string dealNo, [FromBody] DlsDealUpdateReq req)
        => await ExecAsync(async () => Ok(await dealService.UpdateCustomerCodeDriverAsync(dealNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dls-deals/{dealNo}/approve")]
    public async Task<IActionResult> ApproveDeal(string dealNo, [FromBody] DlsDealApproveReq req)
        => await ExecAsync(async () => Ok(await dealService.ApproveAsync(dealNo, req, CurrentUser)));

    [HttpPost("dls-deals/{dealNo}/cancel")]
    public async Task<IActionResult> CancelDeal(string dealNo)
        => await ExecAsync(async () => Ok(await dealService.CancelAsync(dealNo, CurrentUser)));

    [HttpDelete("dls-deals/{dealNo}")]
    public async Task<IActionResult> DeleteDealDL(string dealNo)
        => await ExecAsync(async () => { await dealService.DeleteDLAsync(dealNo, CurrentUser); return Ok(new { deleted = dealNo }); });

    [Authorize(Policy = "HqAdmin")]
    [HttpDelete("dls-deals/{dealNo}/admin")]
    public async Task<IActionResult> DeleteDealAdminHQ(string dealNo)
        => await ExecAsync(async () => { await dealService.DeleteAdminHQAsync(dealNo, CurrentUser); return Ok(new { deleted = dealNo }); });

    [HttpPost("dls-deals/{dealNo}/delivery-date")]
    public async Task<IActionResult> UpdateDtlDeliveryDateHQ(string dealNo, [FromBody] DealDeliveryDateReq req)
        => await ExecAsync(async () => Ok(await dealService.UpdateDtlDeliveryDateHQAsync(dealNo, req.CarId, req.DeliveryDate, CurrentUser)));

    [HttpPost("dls-deals/upd-delivery-date")]
    public async Task<IActionResult> UpdDeliveryDate([FromBody] List<DlsDealUpdDeliveryDateItem> items)
        => await ExecAsync(async () => Ok(new { updated = await dealService.UpdDeliveryDateAsync(items, CurrentUser) }));

    [HttpPost("dls-deals/{dealNo}/plate-no")]
    public async Task<IActionResult> UpdateDtlPlateNo(string dealNo, [FromBody] DlsDealUpdPlateNoReq req)
        => await ExecAsync(async () => Ok(await dealService.UpdateDtlPlateNoAsync(dealNo, req, CurrentUser)));

    [HttpPost("dls-deals/{dealNo}/cus-invoice")]
    public async Task<IActionResult> UpdateDtlCusInvoiceNo(string dealNo, [FromBody] DlsDealUpdCusInvoiceReq req)
        => await ExecAsync(async () => Ok(await dealService.UpdateDtlCusInvoiceNoAsync(dealNo, req, CurrentUser)));

    [HttpPost("dls-deals/{dealNo}/attach-bill")]
    public async Task<IActionResult> UpdateDealAttachFileBill(string dealNo, [FromBody] List<DlsDealAttachInputItem> files)
        => await ExecAsync(async () => Ok(await dealService.UpdateDealAttachFileAsync(dealNo, DlsDealConst.AttachFileType.Bill, files, CurrentUser)));

    [HttpPost("dls-deals/{dealNo}/attach-insurrance")]
    public async Task<IActionResult> UpdateDealAttachFileInsurrance(string dealNo, [FromBody] List<DlsDealAttachInputItem> files)
        => await ExecAsync(async () => Ok(await dealService.UpdateDealAttachFileAsync(dealNo, DlsDealConst.AttachFileType.Insurance, files, CurrentUser)));

    [HttpPost("dls-deals/update-multi-customer")]
    public async Task<IActionResult> UpdateMultiCustomer([FromBody] List<DlsDealMultiCustomerItem> items)
        => await ExecAsync(async () => Ok(new { updated = await dealService.UpdateMultiCustomerCodeAsync(items, CurrentUser) }));

    [HttpPost("dls-deals/update-multi-plateno")]
    public async Task<IActionResult> UpdateMultiPlateNo([FromBody] List<DlsDealMultiPlateNoItem> items)
        => await ExecAsync(async () => Ok(new { updated = await dealService.UpdateMultiPlateNoAsync(items, CurrentUser) }));

    [HttpPost("dls-deals/update-multi-salestype")]
    public async Task<IActionResult> UpdateMultiSalesType([FromBody] List<DlsDealMultiSalesTypeItem> items)
        => await ExecAsync(async () => Ok(new { updated = await dealService.UpdateMultiSalesTypeAsync(items, CurrentUser) }));

    [HttpPost("dls-deals/update-multi-dealdate")]
    public async Task<IActionResult> UpdateMultiDealDate([FromBody] List<DlsDealMultiDealDateItem> items)
        => await ExecAsync(async () => Ok(new { updated = await dealService.UpdateDtlMultiDealDateAsync(items, CurrentUser) }));

    [HttpPost("dls-deals/update-multi-ctmcare")]
    public async Task<IActionResult> UpdateMultiCtmCare([FromBody] List<DlsDealMultiCtmCareItem> items)
        => await ExecAsync(async () => Ok(new { updated = await dealService.UpdateMultiCtmCareInfHQAsync(items, CurrentUser) }));

    [HttpPost("dls-deals/{dealNo}/push-carsv")]
    public async Task<IActionResult> PushCarSv(string dealNo)
        => await ExecAsync(async () => Ok(new { syncId = await dealService.PushCarSvCustomerCarHQAsync(dealNo, CurrentUser) }));

    [HttpGet("dls-deals/export")]
    public async Task<IActionResult> ExportDeals([FromQuery] DlsDealSearchFilter filter)
    {
        var bytes = await dealService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLS_Deal_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    // ═══════════════════════════════════════════════════════════════════════
    // PRD_PaymentReqDiscount — port 1:1 PRDPaymentReqDiscountController.cs — PRD_PaymentReqDiscount
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("prd-discounts")]
    public async Task<IActionResult> SearchDiscounts([FromQuery] PrdPaymentReqDiscountSearchFilter filter)
        => Ok(await discountService.SearchAsync(filter));

    [HttpGet("prd-discounts/seq")]
    public async Task<IActionResult> GetSeqForPRDiscount()
        => Ok(new { prDiscountNo = await discountService.GetSeqForPRDiscountAsync() });

    [HttpGet("prd-discounts/{prDiscountNo}")]
    public async Task<IActionResult> GetDiscount(string prDiscountNo)
    {
        var entity = await discountService.GetByPRDiscountNoAsync(prDiscountNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", error = $"Không tìm thấy đề nghị '{prDiscountNo}'." });
        return Ok(entity);
    }

    [HttpPost("prd-discounts")]
    public async Task<IActionResult> CreateDiscount([FromBody] PrdDiscountCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await discountService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDiscount), new { prDiscountNo = created.PRDiscountNo }, created);
        });

    [HttpPut("prd-discounts/{prDiscountNo}")]
    public async Task<IActionResult> UpdateDiscount(string prDiscountNo, [FromBody] PrdDiscountUpdateReq req)
        => await ExecAsync(async () => Ok(await discountService.UpdateDLAsync(prDiscountNo, req, CurrentUser)));

    [HttpPost("prd-discounts/update-dtl-hq")]
    public async Task<IActionResult> UpdateDtlHQ([FromBody] List<PrdDiscountApproveAmountItem> items)
        => await ExecAsync(async () => Ok(new { updated = await discountService.UpdateDtlHQAsync(items, CurrentUser) }));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("prd-discounts/{prDiscountNo}/approve1")]
    public async Task<IActionResult> Approve1HQ(string prDiscountNo)
        => await ExecAsync(async () => Ok(await discountService.Approve1HQAsync(prDiscountNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("prd-discounts/{prDiscountNo}/approve2")]
    public async Task<IActionResult> Approve2HQ(string prDiscountNo)
        => await ExecAsync(async () => Ok(await discountService.Approve2HQAsync(prDiscountNo, CurrentUser)));

    [HttpPost("prd-discounts/{prDiscountNo}/cancel")]
    public async Task<IActionResult> CancelHQ(string prDiscountNo, [FromBody] PrdDiscountCancelReq? req)
        => await ExecAsync(async () => Ok(await discountService.CancelHQAsync(prDiscountNo, req, CurrentUser)));

    [HttpDelete("prd-discounts/{prDiscountNo}")]
    public async Task<IActionResult> DeleteDiscountDL(string prDiscountNo)
        => await ExecAsync(async () => { await discountService.DeleteDLAsync(prDiscountNo, CurrentUser); return Ok(new { deleted = prDiscountNo }); });

    [HttpGet("prd-discounts/export")]
    public async Task<IActionResult> ExportDiscounts([FromQuery] PrdPaymentReqDiscountSearchFilter filter)
    {
        var bytes = await discountService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PRD_PaymentReqDiscount_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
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

public record DealDeliveryDateReq(string CarId, DateTime DeliveryDate);
