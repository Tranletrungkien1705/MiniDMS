using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 11 (8 controller từ 2023.3.DMS.Sales):
/// - DlrContractController (Dlr_Contract)
/// - DlrCtrCancelBankMDController (DMS40_DlrCtr_CancelBankMD)
/// - OrdPerformanceInvoiceController (Ord_PerformanceInvoice)
/// - OrdOrderPlanHTMVController (Ord_OrderPlan_HTMV)
/// - PDIVINController (PDI_VIN)
/// - RDReqInvoiceController (RD_ReqInvoice)
/// - RDReqRedeemController (RD_ReqRedeem)
/// - VATTCGInvoiceController (VAT_TCGInvoice)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave11Controller(
    IDlrContractService dlrContractService,
    IDlrCtrCancelBankMDService cancelBankMDService,
    IOrdPerformanceInvoiceService piService,
    IOrdOrderPlanHTMVService orderPlanService,
    IPdiVinService pdiVinService,
    IRDReqInvoiceService rdReqInvoiceService,
    IRDReqRedeemService rdReqRedeemService,
    IVatTcgInvoiceService vatTcgService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. Dlr_Contract — port 1:1 DlrContractController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-contracts")]
    public async Task<IActionResult> SearchDlrContracts([FromQuery] DlrContractSearchFilter filter)
        => await ExecAsync(async () => Ok(await dlrContractService.SearchAsync(filter)));

    [HttpGet("dlr-contracts/seq")]
    public async Task<IActionResult> GetSeqDlrContract()
        => await ExecAsync(async () => Ok(new { dlrContractNo = await dlrContractService.GetSeqAsync() }));

    [HttpGet("dlr-contracts/{dlrContractNo}")]
    public async Task<IActionResult> GetDlrContract(string dlrContractNo)
        => await ExecAsync(async () =>
        {
            var e = await dlrContractService.GetByNoAsync(dlrContractNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_Contract_CheckDB_ContractNotFound", error = $"Không tìm thấy hợp đồng '{dlrContractNo}'." });
            return Ok(e);
        });

    [HttpPost("dlr-contracts")]
    public async Task<IActionResult> CreateDlrContract([FromBody] DlrContractCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await dlrContractService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDlrContract), new { dlrContractNo = created.DlrContractNo }, created);
        });

    [HttpPut("dlr-contracts/{dlrContractNo}")]
    public async Task<IActionResult> UpdateDlrContract(string dlrContractNo, [FromBody] DlrContractUpdateReq req)
        => await ExecAsync(async () => Ok(await dlrContractService.UpdateDLAsync(dlrContractNo, req, CurrentUser)));

    [HttpPut("dlr-contracts/{dlrContractNo}/terms")]
    public async Task<IActionResult> UpdateDlrContractTerms(string dlrContractNo, [FromBody] DlrContractTermsReq req)
        => await ExecAsync(async () => Ok(await dlrContractService.UpdateTermsAsync(dlrContractNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-contracts/{dlrContractNo}/approve")]
    public async Task<IActionResult> ApproveDlrContract(string dlrContractNo)
        => await ExecAsync(async () => Ok(await dlrContractService.ApproveAsync(dlrContractNo, CurrentUser)));

    [HttpPost("dlr-contracts/{dlrContractNo}/cancel")]
    public async Task<IActionResult> CancelDlrContract(string dlrContractNo)
        => await ExecAsync(async () => Ok(await dlrContractService.CancelAsync(dlrContractNo, CurrentUser)));

    [HttpDelete("dlr-contracts/{dlrContractNo}")]
    public async Task<IActionResult> DeleteDlrContract(string dlrContractNo)
        => await ExecAsync(async () => { await dlrContractService.DeleteDLAsync(dlrContractNo, CurrentUser); return Ok(new { deleted = dlrContractNo }); });

    [HttpGet("dlr-contracts/export")]
    public async Task<IActionResult> ExportDlrContracts([FromQuery] DlrContractSearchFilter filter)
        => File(await dlrContractService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_Contract_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. DMS40_DlrCtr_CancelBankMD — port 1:1 DlrCtrCancelBankMDController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-ctr-cancel-bank-mds")]
    public async Task<IActionResult> SearchCancelBankMDs([FromQuery] DlrCtrCancelBankMDSearchFilter filter)
        => await ExecAsync(async () => Ok(await cancelBankMDService.SearchAsync(filter)));

    [HttpGet("dlr-ctr-cancel-bank-mds/seq")]
    public async Task<IActionResult> GetSeqCancelBankMD()
        => await ExecAsync(async () => Ok(new { cancelBankMDNo = await cancelBankMDService.GetSeqAsync() }));

    [HttpGet("dlr-ctr-cancel-bank-mds/{cancelBankMDNo}")]
    public async Task<IActionResult> GetCancelBankMD(string cancelBankMDNo)
        => await ExecAsync(async () =>
        {
            var e = await cancelBankMDService.GetByNoAsync(cancelBankMDNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", error = $"Không tìm thấy '{cancelBankMDNo}'." });
            return Ok(e);
        });

    [HttpPost("dlr-ctr-cancel-bank-mds")]
    public async Task<IActionResult> CreateCancelBankMD([FromBody] DlrCtrCancelBankMDCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await cancelBankMDService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCancelBankMD), new { cancelBankMDNo = created.CancelBankMDNo }, created);
        });

    [HttpPost("dlr-ctr-cancel-bank-mds/{cancelBankMDNo}/bank-approve")]
    public async Task<IActionResult> BankApproveCancelBankMD(string cancelBankMDNo, [FromBody] Wave11RemarkReq? req)
        => await ExecAsync(async () => Ok(await cancelBankMDService.BankApproveAsync(cancelBankMDNo, req?.Remark, CurrentUser)));

    [HttpPost("dlr-ctr-cancel-bank-mds/{cancelBankMDNo}/bank-reject")]
    public async Task<IActionResult> BankRejectCancelBankMD(string cancelBankMDNo, [FromBody] Wave11RemarkReq? req)
        => await ExecAsync(async () => Ok(await cancelBankMDService.BankRejectAsync(cancelBankMDNo, req?.Remark, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-ctr-cancel-bank-mds/{cancelBankMDNo}/approve")]
    public async Task<IActionResult> ApproveCancelBankMD(string cancelBankMDNo, [FromBody] Wave11RemarkReq? req)
        => await ExecAsync(async () => Ok(await cancelBankMDService.ApproveHQAsync(cancelBankMDNo, req?.Remark, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-ctr-cancel-bank-mds/{cancelBankMDNo}/reject")]
    public async Task<IActionResult> RejectCancelBankMD(string cancelBankMDNo, [FromBody] Wave11RemarkReq? req)
        => await ExecAsync(async () => Ok(await cancelBankMDService.RejectHQAsync(cancelBankMDNo, req?.Remark, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpDelete("dlr-ctr-cancel-bank-mds/{cancelBankMDNo}")]
    public async Task<IActionResult> DeleteCancelBankMD(string cancelBankMDNo)
        => await ExecAsync(async () => { await cancelBankMDService.DeleteDLAsync(cancelBankMDNo, CurrentUser); return Ok(new { deleted = cancelBankMDNo }); });

    [HttpGet("dlr-ctr-cancel-bank-mds/export")]
    public async Task<IActionResult> ExportCancelBankMDs([FromQuery] DlrCtrCancelBankMDSearchFilter filter)
        => File(await cancelBankMDService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DMS40_DlrCtr_CancelBankMD_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. Ord_PerformanceInvoice — port 1:1 OrdPerformanceInvoiceController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("ord-performance-invoices")]
    public async Task<IActionResult> SearchPIs([FromQuery] OrdPerformanceInvoiceSearchFilter filter)
        => await ExecAsync(async () => Ok(await piService.SearchAsync(filter)));

    [HttpGet("ord-performance-invoices/{refNo}")]
    public async Task<IActionResult> GetPI(string refNo)
        => await ExecAsync(async () =>
        {
            var e = await piService.GetByRefNoAsync(refNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Ord_PerformanceInvoice_CheckDB_RefNoNotFound", error = $"Không tìm thấy PI '{refNo}'." });
            return Ok(e);
        });

    [HttpPost("ord-performance-invoices")]
    public async Task<IActionResult> CreatePI([FromBody] OrdPerformanceInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await piService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPI), new { refNo = created.RefNo }, created);
        });

    [HttpPut("ord-performance-invoices/{refNo}")]
    public async Task<IActionResult> UpdatePI(string refNo, [FromBody] OrdPerformanceInvoiceUpdateReq req)
        => await ExecAsync(async () => Ok(await piService.UpdateHQAsync(refNo, req, CurrentUser)));

    [HttpDelete("ord-performance-invoices/{refNo}/details")]
    public async Task<IActionResult> DeletePIDtl(string refNo, [FromQuery] string workOrderNo, [FromQuery] string specCode, [FromQuery] string colorCode)
        => await ExecAsync(async () => { await piService.DeleteDtlHQAsync(refNo, workOrderNo, specCode, colorCode, CurrentUser); return Ok(new { deleted = true }); });

    [HttpDelete("ord-performance-invoices/{refNo}")]
    public async Task<IActionResult> DeletePI(string refNo)
        => await ExecAsync(async () => { await piService.DeleteHQAsync(refNo, CurrentUser); return Ok(new { deleted = refNo }); });

    [HttpGet("ord-performance-invoices/export")]
    public async Task<IActionResult> ExportPIs([FromQuery] OrdPerformanceInvoiceSearchFilter filter)
        => File(await piService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Ord_PerformanceInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. Ord_OrderPlan_HTMV — port 1:1 OrdOrderPlanHTMVController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("ord-order-plan-htmvs")]
    public async Task<IActionResult> SearchOrderPlans([FromQuery] OrdOrderPlanHTMVSearchFilter filter)
        => await ExecAsync(async () => Ok(await orderPlanService.SearchAsync(filter)));

    [HttpGet("ord-order-plan-htmvs/{orderPlanNo}")]
    public async Task<IActionResult> GetOrderPlan(string orderPlanNo)
        => await ExecAsync(async () =>
        {
            var e = await orderPlanService.GetByCodeAsync(orderPlanNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_OrderPlanNoNotFound", error = $"Không tìm thấy kế hoạch '{orderPlanNo}'." });
            return Ok(e);
        });

    [HttpPost("ord-order-plan-htmvs")]
    public async Task<IActionResult> CreateOrderPlan([FromBody] OrdOrderPlanHTMVCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await orderPlanService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetOrderPlan), new { orderPlanNo = created.OrderPlanNo }, created);
        });

    [HttpPut("ord-order-plan-htmvs/{orderPlanNo}")]
    public async Task<IActionResult> UpdateOrderPlan(string orderPlanNo, [FromBody] OrdOrderPlanHTMVUpdateReq req)
        => await ExecAsync(async () => Ok(await orderPlanService.UpdateHQAsync(orderPlanNo, req, CurrentUser)));

    [HttpDelete("ord-order-plan-htmvs/{orderPlanNo}")]
    public async Task<IActionResult> DeleteOrderPlan(string orderPlanNo)
        => await ExecAsync(async () => { await orderPlanService.DeleteHQAsync(orderPlanNo, CurrentUser); return Ok(new { deleted = orderPlanNo }); });

    [HttpGet("ord-order-plan-htmvs/export")]
    public async Task<IActionResult> ExportOrderPlans([FromQuery] OrdOrderPlanHTMVSearchFilter filter)
        => File(await orderPlanService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Ord_OrderPlan_HTMV_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. PDI_VIN — port 1:1 PDIVINController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("pdi-vins")]
    public async Task<IActionResult> SearchPdiVins([FromQuery] PdiVinSearchFilter filter)
        => await ExecAsync(async () => Ok(await pdiVinService.SearchAsync(filter)));

    [HttpGet("pdi-vins/{vin}")]
    public async Task<IActionResult> GetPdiVin(string vin)
        => await ExecAsync(async () =>
        {
            var e = await pdiVinService.GetByVinAsync(vin);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.PDI_VIN_CheckDB_VINNotFound", error = $"Không tìm thấy PDI_VIN '{vin}'." });
            return Ok(e);
        });

    [HttpPost("pdi-vins")]
    public async Task<IActionResult> CreatePdiVin([FromBody] PdiVinCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await pdiVinService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPdiVin), new { vin = created.VIN }, created);
        });

    [HttpPut("pdi-vins/{vin}")]
    public async Task<IActionResult> UpdatePdiVin(string vin, [FromBody] PdiVinUpdateReq req)
        => await ExecAsync(async () => Ok(await pdiVinService.UpdateHQAsync(vin, req, CurrentUser)));

    [HttpPost("pdi-vins/{vin}/status")]
    public async Task<IActionResult> UpdateStatusPdiVin(string vin, [FromBody] Wave11StatusReq req)
        => await ExecAsync(async () => Ok(await pdiVinService.UpdateStatusHQAsync(vin, req.Status, req.Remark, CurrentUser)));

    [HttpDelete("pdi-vins/{vin}")]
    public async Task<IActionResult> DeletePdiVin(string vin)
        => await ExecAsync(async () => { await pdiVinService.DeleteHQAsync(vin, CurrentUser); return Ok(new { deleted = vin }); });

    [HttpGet("pdi-vins/export")]
    public async Task<IActionResult> ExportPdiVins([FromQuery] PdiVinSearchFilter filter)
        => File(await pdiVinService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PDI_VIN_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. RD_ReqInvoice — port 1:1 RDReqInvoiceController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("rd-req-invoices")]
    public async Task<IActionResult> SearchRDReqInvoices([FromQuery] RDReqInvoiceSearchFilter filter)
        => await ExecAsync(async () => Ok(await rdReqInvoiceService.SearchAsync(filter)));

    [HttpGet("rd-req-invoices/seq")]
    public async Task<IActionResult> GetSeqRDReqInvoice()
        => await ExecAsync(async () => Ok(new { reqIVNo = await rdReqInvoiceService.GetSeqAsync() }));

    [HttpGet("rd-req-invoices/{reqIvNo}")]
    public async Task<IActionResult> GetRDReqInvoice(string reqIvNo)
        => await ExecAsync(async () =>
        {
            var e = await rdReqInvoiceService.GetByNoAsync(reqIvNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.RD_ReqInvoice_Create_NotExistRD_ReqInvoiceDtl", error = $"Không tìm thấy '{reqIvNo}'." });
            return Ok(e);
        });

    [HttpPost("rd-req-invoices")]
    public async Task<IActionResult> CreateRDReqInvoice([FromBody] RDReqInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await rdReqInvoiceService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetRDReqInvoice), new { reqIvNo = created.ReqIVNo }, created);
        });

    [Authorize(Policy = "HqApprove")]
    [HttpPost("rd-req-invoices/{reqIvNo}/approve")]
    public async Task<IActionResult> ApproveRDReqInvoice(string reqIvNo, [FromQuery] string? vin = null)
        => await ExecAsync(async () => Ok(await rdReqInvoiceService.ApproveDtlHQAsync(reqIvNo, vin, CurrentUser)));

    [HttpDelete("rd-req-invoices/{reqIvNo}/details")]
    public async Task<IActionResult> DeleteRDReqInvoiceDtl(string reqIvNo, [FromQuery] string vin, [FromQuery] string carId)
        => await ExecAsync(async () => Ok(await rdReqInvoiceService.DeleteDtlHQAsync(reqIvNo, vin, carId, CurrentUser)));

    [HttpDelete("rd-req-invoices/{reqIvNo}")]
    public async Task<IActionResult> DeleteRDReqInvoice(string reqIvNo)
        => await ExecAsync(async () => { await rdReqInvoiceService.DeleteHQAsync(reqIvNo, CurrentUser); return Ok(new { deleted = reqIvNo }); });

    [HttpGet("rd-req-invoices/export")]
    public async Task<IActionResult> ExportRDReqInvoices([FromQuery] RDReqInvoiceSearchFilter filter)
        => File(await rdReqInvoiceService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"RD_ReqInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 7. RD_ReqRedeem — port 1:1 RDReqRedeemController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("rd-req-redeems")]
    public async Task<IActionResult> SearchRDReqRedeems([FromQuery] RDReqRedeemSearchFilter filter)
        => await ExecAsync(async () => Ok(await rdReqRedeemService.SearchAsync(filter)));

    [HttpGet("rd-req-redeems/seq")]
    public async Task<IActionResult> GetSeqRDReqRedeem()
        => await ExecAsync(async () => Ok(new { reqDMNo = await rdReqRedeemService.GetSeqAsync() }));

    [HttpGet("rd-req-redeems/{reqDmNo}")]
    public async Task<IActionResult> GetRDReqRedeem(string reqDmNo)
        => await ExecAsync(async () =>
        {
            var e = await rdReqRedeemService.GetByNoAsync(reqDmNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.RD_ReqRedeem_Create_NotExistRD_ReqRedeemDtl", error = $"Không tìm thấy '{reqDmNo}'." });
            return Ok(e);
        });

    [HttpPost("rd-req-redeems")]
    public async Task<IActionResult> CreateRDReqRedeem([FromBody] RDReqRedeemCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await rdReqRedeemService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetRDReqRedeem), new { reqDmNo = created.ReqDMNo }, created);
        });

    [Authorize(Policy = "HqApprove")]
    [HttpPost("rd-req-redeems/{reqDmNo}/approve")]
    public async Task<IActionResult> ApproveRDReqRedeem(string reqDmNo, [FromQuery] string? vin = null)
        => await ExecAsync(async () => Ok(await rdReqRedeemService.ApproveDtlHQAsync(reqDmNo, vin, CurrentUser)));

    [HttpDelete("rd-req-redeems/{reqDmNo}/details")]
    public async Task<IActionResult> DeleteRDReqRedeemDtl(string reqDmNo, [FromQuery] string vin, [FromQuery] string carId)
        => await ExecAsync(async () => Ok(await rdReqRedeemService.DeleteDtlHQAsync(reqDmNo, vin, carId, CurrentUser)));

    [HttpDelete("rd-req-redeems/{reqDmNo}")]
    public async Task<IActionResult> DeleteRDReqRedeem(string reqDmNo)
        => await ExecAsync(async () => { await rdReqRedeemService.DeleteHQAsync(reqDmNo, CurrentUser); return Ok(new { deleted = reqDmNo }); });

    [HttpGet("rd-req-redeems/export")]
    public async Task<IActionResult> ExportRDReqRedeems([FromQuery] RDReqRedeemSearchFilter filter)
        => File(await rdReqRedeemService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"RD_ReqRedeem_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 8. VAT_TCGInvoice — port 1:1 VATTCGInvoiceController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("vat-tcg-invoices")]
    public async Task<IActionResult> SearchVatTcgInvoices([FromQuery] VatTcgInvoiceSearchFilter filter)
        => await ExecAsync(async () => Ok(await vatTcgService.SearchAsync(filter)));

    [HttpGet("vat-tcg-invoices/seq")]
    public async Task<IActionResult> GetSeqVatTcgInvoice()
        => await ExecAsync(async () => Ok(new { tcgInvoiceCode = await vatTcgService.GetSeqAsync() }));

    [HttpGet("vat-tcg-invoices/{code}")]
    public async Task<IActionResult> GetVatTcgInvoice(string code)
        => await ExecAsync(async () =>
        {
            var e = await vatTcgService.GetByCodeAsync(code);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", error = $"Không tìm thấy hóa đơn '{code}'." });
            return Ok(e);
        });

    [HttpPost("vat-tcg-invoices")]
    public async Task<IActionResult> CreateVatTcgInvoice([FromBody] VatTcgInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await vatTcgService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetVatTcgInvoice), new { code = created.TCGInvoiceCode }, created);
        });

    [Authorize(Policy = "HqApprove")]
    [HttpPost("vat-tcg-invoices/{code}/issue")]
    public async Task<IActionResult> IssueVatTcgInvoice(string code, [FromBody] VatTcgIssueReq? req)
        => await ExecAsync(async () => Ok(await vatTcgService.IssueHQAsync(code, req, CurrentUser)));

    [HttpPost("vat-tcg-invoices/{code}/retrieve")]
    public async Task<IActionResult> RetrieveVatTcgInvoice(string code, [FromBody] Wave11RemarkReq? req)
        => await ExecAsync(async () => Ok(await vatTcgService.RetrieveHQAsync(code, req?.Remark, CurrentUser)));

    [HttpDelete("vat-tcg-invoices/{code}/details")]
    public async Task<IActionResult> DeleteVatTcgInvoiceDtl(string code, [FromQuery] string vin)
        => await ExecAsync(async () => Ok(await vatTcgService.DeleteDetailHQAsync(code, vin, CurrentUser)));

    [HttpDelete("vat-tcg-invoices/{code}")]
    public async Task<IActionResult> DeleteVatTcgInvoice(string code)
        => await ExecAsync(async () => { await vatTcgService.DeleteHQAsync(code, CurrentUser); return Ok(new { deleted = code }); });

    [HttpGet("vat-tcg-invoices/export")]
    public async Task<IActionResult> ExportVatTcgInvoices([FromQuery] VatTcgInvoiceSearchFilter filter)
        => File(await vatTcgService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"VAT_TCGInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public class Wave11RemarkReq { public string? Remark { get; set; } }
public class Wave11StatusReq { public string Status { get; set; } = ""; public string? Remark { get; set; } }
