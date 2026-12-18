using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 4: Car_DeliveryOrder &amp; Sto_TranspReq (2023.3.DMS.Sales).
/// Chống lỗi câm §12: cả POST/PUT lưu đủ cột (partial PUT không wipe) lẫn GET trả đủ cột nghiệp vụ.
/// Mọi lỗi nghiệp vụ trả đúng HTTP status (400/404/409) kèm mã lỗi nguồn ErridNDMSSales.*.
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiDeliveryTransportController(
    ICarDeliveryOrderService deliveryService,
    IStoTranspReqService transpReqService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    // ═══════════════════════════════════════════════════════════════════════
    // Car_DeliveryOrder — port 1:1 CarDeliveryOrderController.cs — Car_DeliveryOrder
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("delivery-orders")]
    public async Task<IActionResult> SearchDeliveryOrders([FromQuery] CarDeliveryOrderSearchFilter filter)
        => Ok(await deliveryService.SearchAsync(filter));

    [HttpGet("delivery-orders/seq")]
    public async Task<IActionResult> GetSeqForCarDeliveryOrder()
        => Ok(new { deliveryOrderNo = await deliveryService.GetSeqForCarDeliveryOrderAsync() });

    [HttpGet("delivery-orders/{deliveryOrderNo}")]
    public async Task<IActionResult> GetDeliveryOrder(string deliveryOrderNo)
    {
        var entity = await deliveryService.GetByDeliveryOrderNoAsync(deliveryOrderNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", error = $"Không tìm thấy lệnh xuất xe '{deliveryOrderNo}'." });
        return Ok(entity);
    }

    [HttpPost("delivery-orders")]
    public async Task<IActionResult> CreateDeliveryOrderHQ([FromBody] CarDeliveryOrderCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await deliveryService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDeliveryOrder), new { deliveryOrderNo = created.DeliveryOrderNo }, created);
        });

    [HttpPut("delivery-orders/{deliveryOrderNo}")]
    public async Task<IActionResult> UpdateDeliveryOrderHQ(string deliveryOrderNo, [FromBody] CarDeliveryOrderUpdateReq req)
        => await ExecAsync(async () => Ok(await deliveryService.UpdateHQAsync(deliveryOrderNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/approve1")]
    public async Task<IActionResult> Approve1ConfirmHQ(string deliveryOrderNo)
        => await ExecAsync(async () => Ok(await deliveryService.Approve1ConfirmHQAsync(deliveryOrderNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/approve1-reject")]
    public async Task<IActionResult> Approve1RejectHQ(string deliveryOrderNo)
        => await ExecAsync(async () => Ok(await deliveryService.Approve1RejectHQAsync(deliveryOrderNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/approve2")]
    public async Task<IActionResult> Approve2ConfirmHQ(string deliveryOrderNo)
        => await ExecAsync(async () => Ok(await deliveryService.Approve2ConfirmHQAsync(deliveryOrderNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/approve2-reject")]
    public async Task<IActionResult> Approve2RejectHQ(string deliveryOrderNo)
        => await ExecAsync(async () => Ok(await deliveryService.Approve2RejectHQAsync(deliveryOrderNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/confirm-end")]
    public async Task<IActionResult> ConfirmDeliveryEnd(string deliveryOrderNo, [FromBody] CarDeliveryOrderConfirmEndReq req)
        => await ExecAsync(async () => Ok(await deliveryService.ConfirmDeliveryEndAsync(deliveryOrderNo, req, CurrentUser)));

    [Authorize(Policy = "HqOps")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/details/{detailId:int}/confirm")]
    public async Task<IActionResult> ConfirmDeliveryDetail(string deliveryOrderNo, int detailId, [FromBody] CarDeliveryOrderDetailConfirmReq? req = null)
        => await ExecAsync(async () => Ok(await deliveryService.ConfirmDeliveryDetailAsync(deliveryOrderNo, detailId, req, CurrentUser)));

    [HttpGet("delivery-orders/{deliveryOrderNo}/pdf")]
    public async Task<IActionResult> GetDeliveryOrderPdf(string deliveryOrderNo)
        => await ExecAsync(async () =>
        {
            var bytes = await deliveryService.GeneratePdfAsync(deliveryOrderNo);
            var safeNo = deliveryOrderNo.Trim();
            Response.Headers.ContentDisposition = $"inline; filename=\"LenhXuatXe_{safeNo}.pdf\"";
            return File(bytes, "application/pdf");
        });

    [Authorize(Policy = "HqApprove")]
    [HttpPost("delivery-orders/{deliveryOrderNo}/cancel")]
    public async Task<IActionResult> CancelDeliveryOrderHQ(string deliveryOrderNo)
        => await ExecAsync(async () => Ok(await deliveryService.CancelHQAsync(deliveryOrderNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpDelete("delivery-orders/{deliveryOrderNo}")]
    public async Task<IActionResult> DeleteDeliveryOrderHQ(string deliveryOrderNo)
        => await ExecAsync(async () =>
        {
            await deliveryService.DeleteHQAsync(deliveryOrderNo, CurrentUser);
            return Ok(new { deleted = deliveryOrderNo });
        });

    [Authorize(Policy = "HqApprove")]
    [HttpDelete("delivery-orders/{deliveryOrderNo}/details/{carId}")]
    public async Task<IActionResult> DeleteDeliveryOrderDetailHQ(string deliveryOrderNo, string carId)
        => await ExecAsync(async () =>
        {
            await deliveryService.DeleteDetailHQAsync(deliveryOrderNo, carId, CurrentUser);
            return Ok(new { deleted = carId, deliveryOrderNo });
        });

    [HttpGet("delivery-orders/export")]
    public async Task<IActionResult> ExportDeliveryOrders([FromQuery] CarDeliveryOrderSearchFilter filter)
    {
        var bytes = await deliveryService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DeliveryOrder_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Sto_TranspReq — port 1:1 StoTranspReqController.cs — Sto_TranspReq
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("transp-reqs")]
    public async Task<IActionResult> SearchTranspReqs([FromQuery] StoTranspReqSearchFilter filter)
        => Ok(await transpReqService.SearchAsync(filter));

    [HttpGet("transp-reqs/seq")]
    public async Task<IActionResult> GetSeqForStoTranspReq()
        => Ok(new { transpReqNo = await transpReqService.GetSeqForStoTranspReqAsync() });

    [HttpGet("transp-reqs/{transpReqNo}")]
    public async Task<IActionResult> GetTranspReq(string transpReqNo)
    {
        if (string.IsNullOrWhiteSpace(transpReqNo))
            return BadRequest(new { errorCode = "ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_InvalidTranspReqNo", error = "Số YCVT không được để trống." });
        var entity = await transpReqService.GetByTranspReqNoAsync(transpReqNo);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", error = $"Không tìm thấy YCVT '{transpReqNo}'." });
        return Ok(entity);
    }

    [HttpPost("transp-reqs")]
    public async Task<IActionResult> CreateTranspReqHQ([FromBody] StoTranspReqCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await transpReqService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetTranspReq), new { transpReqNo = created.TranspReqNo }, created);
        });

    [HttpPut("transp-reqs/{transpReqNo}")]
    public async Task<IActionResult> UpdateTranspReqHQ(string transpReqNo, [FromBody] StoTranspReqUpdateReq req)
        => await ExecAsync(async () => Ok(await transpReqService.UpdateHQAsync(transpReqNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("transp-reqs/{transpReqNo}/approve")]
    public async Task<IActionResult> ApproveTranspReqHQ(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqService.ApproveHQAsync(transpReqNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("transp-reqs/{transpReqNo}/reject")]
    public async Task<IActionResult> RejectTranspReqHQ(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqService.RejectHQAsync(transpReqNo, CurrentUser)));

    [HttpDelete("transp-reqs/{transpReqNo}/details/{vin}")]
    public async Task<IActionResult> DeleteTranspReqDtlHQ(string transpReqNo, string vin)
        => await ExecAsync(async () =>
        {
            await transpReqService.DeleteDtlHQAsync(transpReqNo, vin, CurrentUser);
            return Ok(new { deleted = vin, transpReqNo });
        });

    [HttpGet("transp-reqs/{transpReqNo}/load-bbgn")]
    public async Task<IActionResult> LoadForBBGNHQ(string transpReqNo, [FromQuery] string vin)
        => await ExecAsync(async () => Ok(await transpReqService.LoadForBBGNHQAsync(transpReqNo, vin)));

    [HttpGet("transp-reqs/export")]
    public async Task<IActionResult> ExportTranspReqs([FromQuery] StoTranspReqSearchFilter filter)
    {
        var bytes = await transpReqService.ExportExcelAsync(filter);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReq_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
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
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}
