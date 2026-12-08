using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 5 (4 controller từ 2023.3.DMS.Sales):
/// - OrdSalesOrderRootController (DMS40_Ord_SalesOrderRoot)
/// - CTDealerContractController (DMS40_CT_DealerContract)
/// - StoDlvMinutesController (Sto_DlvMinutes)
/// - ReqRequestInvoiceController (Req_RequestInvoice)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave5Controller(
    IOrdSalesOrderRootService salesOrderService,
    ICtDealerContractService contractService,
    IStoDlvMinutesService dlvMinutesService,
    IReqRequestInvoiceService reqInvoiceService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. DMS40_Ord_SalesOrderRoot — port 1:1 OrdSalesOrderRootController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sales-orders")]
    public async Task<IActionResult> SearchSalesOrders([FromQuery] OrdSalesOrderRootSearchFilter filter)
        => await ExecAsync(async () => Ok(await salesOrderService.SearchAsync(filter)));

    [HttpGet("sales-orders/seq")]
    public async Task<IActionResult> GetSeqForOrdSalesOrderRoot([FromQuery] string soType = "U")
        => await ExecAsync(async () => Ok(new { sorCode = await salesOrderService.GetSeqForOrdSalesOrderRootAsync(soType) }));

    [HttpGet("sales-orders/{sorCode}")]
    public async Task<IActionResult> GetSalesOrder(string sorCode)
        => await ExecAsync(async () =>
        {
            var entity = await salesOrderService.GetBySORCodeAsync(sorCode);
            if (entity == null)
                return NotFound(new { errorCode = "ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", error = $"Không tìm thấy đơn hàng '{sorCode}'." });
            return Ok(entity);
        });

    [HttpPost("sales-orders")]
    public async Task<IActionResult> CreateSalesOrderDL([FromBody] OrdSalesOrderRootCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await salesOrderService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetSalesOrder), new { sorCode = created.SORCode }, created);
        });

    [HttpPut("sales-orders/{sorCode}")]
    public async Task<IActionResult> UpdateSalesOrderDL(string sorCode, [FromBody] OrdSalesOrderRootUpdateReq req)
        => await ExecAsync(async () => Ok(await salesOrderService.UpdateDLAsync(sorCode, req, CurrentUser)));

    [HttpDelete("sales-orders/{sorCode}")]
    public async Task<IActionResult> DeleteSalesOrderDL(string sorCode)
        => await ExecAsync(async () =>
        {
            await salesOrderService.DeleteDLAsync(sorCode, CurrentUser);
            return Ok(new { deleted = sorCode });
        });

    [HttpPost("sales-orders/{sorCode}/check-quota")]
    public async Task<IActionResult> CheckSalesOrderLimits(string sorCode)
        => await ExecAsync(async () => Ok(await salesOrderService.CheckLimitsAsync(sorCode)));

    [HttpPost("sales-orders/{sorCode}/approve1")]
    public async Task<IActionResult> Approve1SalesOrderHQ(string sorCode, [FromBody] OrdSalesOrderRootApproveReq req)
        => await ExecAsync(async () => Ok(await salesOrderService.Approve1HQAsync(sorCode, req, CurrentUser)));

    [HttpPost("sales-orders/{sorCode}/approve2")]
    public async Task<IActionResult> Approve2SalesOrderHQ(string sorCode, [FromBody] OrdSalesOrderRootApproveReq req)
        => await ExecAsync(async () => Ok(await salesOrderService.Approve2HQAsync(sorCode, req, CurrentUser)));

    [HttpPost("sales-orders/{sorCode}/finish")]
    public async Task<IActionResult> FinishSalesOrderHQ(string sorCode)
        => await ExecAsync(async () => Ok(await salesOrderService.FinishHQAsync(sorCode, CurrentUser)));

    [HttpPost("sales-orders/{sorCode}/cancel1")]
    public async Task<IActionResult> Cancel1SalesOrderHQ(string sorCode)
        => await ExecAsync(async () => Ok(await salesOrderService.Cancel1HQAsync(sorCode, CurrentUser)));

    [HttpPost("sales-orders/{sorCode}/cancel2")]
    public async Task<IActionResult> Cancel2SalesOrderHQ(string sorCode)
        => await ExecAsync(async () => Ok(await salesOrderService.Cancel2HQAsync(sorCode, CurrentUser)));

    [HttpGet("sales-orders/export")]
    public async Task<IActionResult> ExportSalesOrders([FromQuery] OrdSalesOrderRootSearchFilter filter)
        => File(await salesOrderService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Ord_SalesOrderRoot_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. DMS40_CT_DealerContract — port 1:1 CTDealerContractController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dealer-contracts")]
    public async Task<IActionResult> SearchContracts([FromQuery] CtDealerContractSearchFilter filter)
        => Ok(await contractService.SearchAsync(filter));

    [HttpGet("dealer-contracts/seq")]
    public async Task<IActionResult> GetSeqContract()
        => Ok(new { dlrCtrNo = await contractService.GetSeqCTDealerContractAsync() });

    [HttpGet("dealer-contracts/{dlrCtrNo}")]
    public async Task<IActionResult> GetContract(string dlrCtrNo)
        => await ExecAsync(async () =>
        {
            var entity = await contractService.GetByDlrCtrNoAsync(dlrCtrNo);
            if (entity == null)
                return NotFound(new { errorCode = "ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", error = $"Không tìm thấy hợp đồng '{dlrCtrNo}'." });
            return Ok(entity);
        });

    [HttpPost("dealer-contracts")]
    public async Task<IActionResult> CreateContractDL([FromBody] CtDealerContractCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await contractService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetContract), new { dlrCtrNo = created.DlrCtrNo }, created);
        });

    [HttpPost("dealer-contracts/adjust")]
    public async Task<IActionResult> CreateContractAdjustHQ([FromBody] CtDealerContractCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await contractService.CreateAdjustHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetContract), new { dlrCtrNo = created.DlrCtrNo }, created);
        });

    [HttpPut("dealer-contracts/{dlrCtrNo}")]
    public async Task<IActionResult> UpdateContractDL(string dlrCtrNo, [FromBody] CtDealerContractUpdateReq req)
        => await ExecAsync(async () => Ok(await contractService.UpdateDLAsync(dlrCtrNo, req, CurrentUser)));

    [HttpPost("dealer-contracts/{dlrCtrNo}/bank")]
    public async Task<IActionResult> UpdateContractBankDL(string dlrCtrNo, [FromBody] CtDealerContractBankReq req)
        => await ExecAsync(async () => Ok(await contractService.UpdateBankCodeDLAsync(dlrCtrNo, req, CurrentUser)));

    [HttpPost("dealer-contracts/{dlrCtrNo}/approve-dl")]
    public async Task<IActionResult> ApproveContractDL(string dlrCtrNo, [FromBody] CtDealerContractApproveFileReq req)
        => await ExecAsync(async () => Ok(await contractService.ApproveDLAsync(dlrCtrNo, req, CurrentUser)));

    [HttpPost("dealer-contracts/{dlrCtrNo}/approve1-hq")]
    public async Task<IActionResult> Approve1ContractHQ(string dlrCtrNo, [FromQuery] string? remark)
        => await ExecAsync(async () => Ok(await contractService.Approve1HQAsync(dlrCtrNo, remark, CurrentUser)));

    [HttpPost("dealer-contracts/{dlrCtrNo}/approve2-hq")]
    public async Task<IActionResult> Approve2ContractHQ(string dlrCtrNo, [FromBody] CtDealerContractApproveFileReq req)
        => await ExecAsync(async () => Ok(await contractService.Approve2HQAsync(dlrCtrNo, req, CurrentUser)));

    [HttpPost("dealer-contracts/{dlrCtrNo}/cancel-dl")]
    public async Task<IActionResult> CancelContractDL(string dlrCtrNo, [FromQuery] string? remark)
        => await ExecAsync(async () => Ok(await contractService.CancelDLAsync(dlrCtrNo, remark, CurrentUser)));

    [HttpPost("dealer-contracts/{dlrCtrNo}/reject-hq")]
    public async Task<IActionResult> RejectContractHQ(string dlrCtrNo, [FromQuery] string? remark)
        => await ExecAsync(async () => Ok(await contractService.RejectHQAsync(dlrCtrNo, remark, CurrentUser)));

    [HttpDelete("dealer-contracts/{dlrCtrNo}")]
    public async Task<IActionResult> DeleteContract(string dlrCtrNo)
        => await ExecAsync(async () =>
        {
            await contractService.DeleteAsync(dlrCtrNo, CurrentUser);
            return Ok(new { deleted = dlrCtrNo });
        });

    [HttpGet("dealer-contracts/export")]
    public async Task<IActionResult> ExportContracts([FromQuery] CtDealerContractSearchFilter filter)
        => File(await contractService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_DealerContract_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. Sto_DlvMinutes — port 1:1 StoDlvMinutesController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlv-minutes")]
    public async Task<IActionResult> SearchDlvMinutes([FromQuery] StoDlvMinutesSearchFilter filter)
        => Ok(await dlvMinutesService.SearchAsync(filter));

    [HttpGet("dlv-minutes/seq")]
    public async Task<IActionResult> GetSeqForDlvMinutes()
        => Ok(new { dlvMnNo = await dlvMinutesService.GetSeqForStoDlvMinutesAsync() });

    [HttpGet("dlv-minutes/{dlvMnNo}")]
    public async Task<IActionResult> GetDlvMinutes(string dlvMnNo)
        => await ExecAsync(async () =>
        {
            var entity = await dlvMinutesService.GetByDlvMnNoAsync(dlvMnNo);
            if (entity == null)
                return NotFound(new { errorCode = "ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_DlvMinutesNotFound", error = $"Không tìm thấy BBGN '{dlvMnNo}'." });
            return Ok(entity);
        });

    [HttpPost("dlv-minutes")]
    public async Task<IActionResult> CreateDlvMinutesHQ([FromBody] StoDlvMinutesCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await dlvMinutesService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDlvMinutes), new { dlvMnNo = created.DlvMnNo }, created);
        });

    [HttpPut("dlv-minutes/{dlvMnNo}")]
    public async Task<IActionResult> UpdateDlvMinutesHQ(string dlvMnNo, [FromBody] StoDlvMinutesUpdateReq req)
        => await ExecAsync(async () => Ok(await dlvMinutesService.UpdateHQAsync(dlvMnNo, req, CurrentUser)));

    [HttpPut("dlv-minutes/{dlvMnNo}/after-approve")]
    public async Task<IActionResult> UpdateDlvMinutesAfterApproveHQ(string dlvMnNo, [FromBody] StoDlvMinutesUpdateReq req)
        => await ExecAsync(async () => Ok(await dlvMinutesService.UpdateAfterApproveHQAsync(dlvMnNo, req, CurrentUser)));

    [HttpPost("dlv-minutes/{dlvMnNo}/approve")]
    public async Task<IActionResult> ApproveDlvMinutesHQ(string dlvMnNo)
        => await ExecAsync(async () => Ok(await dlvMinutesService.ApproveHQAsync(dlvMnNo, CurrentUser)));

    [HttpPost("dlv-minutes/{dlvMnNo}/reject")]
    public async Task<IActionResult> RejectDlvMinutesHQ(string dlvMnNo)
        => await ExecAsync(async () => Ok(await dlvMinutesService.RejectHQAsync(dlvMnNo, CurrentUser)));

    [HttpPost("dlv-minutes/{dlvMnNo}/fee")]
    public async Task<IActionResult> UpdateDlvMinutesFeeHQ(string dlvMnNo, [FromBody] StoDlvMinutesFeeReq req)
        => await ExecAsync(async () => Ok(await dlvMinutesService.UpdateFeeOrFineHQAsync(dlvMnNo, req, CurrentUser)));

    [HttpPost("dlv-minutes/{dlvMnNo}/confirm-dl")]
    public async Task<IActionResult> ConfirmDlvMinutesDL(string dlvMnNo, [FromBody] StoDlvMinutesConfirmReq req)
        => await ExecAsync(async () => Ok(await dlvMinutesService.ConfirmDLAsync(dlvMnNo, req, CurrentUser)));

    [HttpGet("dlv-minutes/export")]
    public async Task<IActionResult> ExportDlvMinutes([FromQuery] StoDlvMinutesSearchFilter filter)
        => File(await dlvMinutesService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_DlvMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. Req_RequestInvoice — port 1:1 ReqRequestInvoiceController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("request-invoices")]
    public async Task<IActionResult> SearchReqInvoices([FromQuery] ReqRequestInvoiceSearchFilter filter)
        => Ok(await reqInvoiceService.SearchAsync(filter));

    [HttpGet("request-invoices/seq")]
    public async Task<IActionResult> GetSeqForReqInvoice([FromQuery] string dealerCode = "VS058")
        => Ok(new { reqInvoiceNo = await reqInvoiceService.GetSeqForReqInvoiceAsync(dealerCode) });

    [HttpGet("request-invoices/{reqInvoiceNo}")]
    public async Task<IActionResult> GetReqInvoice(string reqInvoiceNo)
        => await ExecAsync(async () =>
        {
            var entity = await reqInvoiceService.GetByReqInvoiceNoAsync(reqInvoiceNo);
            if (entity == null)
                return NotFound(new { errorCode = "ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", error = $"Không tìm thấy đề nghị '{reqInvoiceNo}'." });
            return Ok(entity);
        });

    [HttpPost("request-invoices")]
    public async Task<IActionResult> CreateReqInvoiceBase([FromBody] ReqRequestInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await reqInvoiceService.CreateBaseAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetReqInvoice), new { reqInvoiceNo = created.ReqInvoiceNo }, created);
        });

    [HttpPost("request-invoices/adjusted")]
    public async Task<IActionResult> CreateReqInvoiceAdjusted([FromBody] ReqRequestInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await reqInvoiceService.CreateAdjustedAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetReqInvoice), new { reqInvoiceNo = created.ReqInvoiceNo }, created);
        });

    [HttpPost("request-invoices/replaced")]
    public async Task<IActionResult> CreateReqInvoiceReplaced([FromBody] ReqRequestInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await reqInvoiceService.CreateReplacedAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetReqInvoice), new { reqInvoiceNo = created.ReqInvoiceNo }, created);
        });

    [HttpPut("request-invoices/{reqInvoiceNo}")]
    public async Task<IActionResult> UpdateReqInvoice(string reqInvoiceNo, [FromBody] ReqRequestInvoiceUpdateReq req)
        => await ExecAsync(async () => Ok(await reqInvoiceService.UpdateAsync(reqInvoiceNo, req, CurrentUser)));

    [HttpPut("request-invoices/{reqInvoiceNo}/products")]
    public async Task<IActionResult> UpdateReqInvoicePrd(string reqInvoiceNo, [FromBody] List<ReqRequestInvoicePrdInputItem> products)
        => await ExecAsync(async () => Ok(await reqInvoiceService.UpdatePrdAsync(reqInvoiceNo, products, CurrentUser)));

    [HttpDelete("request-invoices/{reqInvoiceNo}")]
    public async Task<IActionResult> DeleteReqInvoice(string reqInvoiceNo)
        => await ExecAsync(async () =>
        {
            await reqInvoiceService.DeleteAsync(reqInvoiceNo, CurrentUser);
            return Ok(new { deleted = reqInvoiceNo });
        });

    [HttpPost("request-invoices/{reqInvoiceNo}/draft")]
    public async Task<IActionResult> AddReqInvoiceDraft(string reqInvoiceNo)
        => await ExecAsync(async () => Ok(await reqInvoiceService.AddInvoiceDraftAsync(reqInvoiceNo, CurrentUser)));

    [HttpDelete("request-invoices/{reqInvoiceNo}/draft")]
    public async Task<IActionResult> DeleteReqInvoiceDraft(string reqInvoiceNo)
        => await ExecAsync(async () => Ok(await reqInvoiceService.DeleteInvoiceDraftAsync(reqInvoiceNo, CurrentUser)));

    [HttpPost("request-invoices/{reqInvoiceNo}/issue")]
    public async Task<IActionResult> AddReqInvoice(string reqInvoiceNo)
        => await ExecAsync(async () => Ok(await reqInvoiceService.AddInvoiceAsync(reqInvoiceNo, CurrentUser)));

    [HttpPost("request-invoices/{reqInvoiceNo}/other")]
    public async Task<IActionResult> UpdReqInvoiceOther(string reqInvoiceNo, [FromBody] ReqRequestInvoiceOtherReq req)
        => await ExecAsync(async () => Ok(await reqInvoiceService.UpdInvoiceOtherAsync(reqInvoiceNo, req, CurrentUser)));

    [HttpPost("request-invoices/{reqInvoiceNo}/sign-tct")]
    public async Task<IActionResult> SignAndSentTCT(string reqInvoiceNo)
        => await ExecAsync(async () => Ok(await reqInvoiceService.SignAndSentTCTAsync(reqInvoiceNo, CurrentUser)));

    [HttpPost("request-invoices/{reqInvoiceNo}/cancel")]
    public async Task<IActionResult> CancelReqInvoice(string reqInvoiceNo, [FromQuery] string? reason)
        => await ExecAsync(async () => Ok(await reqInvoiceService.CancelAsync(reqInvoiceNo, reason, CurrentUser)));

    [HttpGet("request-invoices/{reqInvoiceNo}/check-pdi")]
    public async Task<IActionResult> CheckPDI(string reqInvoiceNo)
        => await ExecAsync(async () => Ok(new { reqInvoiceNo, passed = await reqInvoiceService.CheckPDIAsync(reqInvoiceNo) }));

    [HttpGet("request-invoices/export")]
    public async Task<IActionResult> ExportReqInvoices([FromQuery] ReqRequestInvoiceSearchFilter filter)
        => File(await reqInvoiceService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Req_RequestInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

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
