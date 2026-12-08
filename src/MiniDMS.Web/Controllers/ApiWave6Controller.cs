using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 6 (6 controller từ 2023.3.DMS.Sales):
/// - MstSalesManController (Mst_SalesMan)
/// - PlanEstimateOrderController (Plan_EstimateOrder)
/// - SPLSalesPolicyMstController (SPL_SalesPolicyMst)
/// - PmtPaymentPDIController (Pmt_PaymentPDI)
/// - VATHTCInvoiceController (VAT_HTCInvoice)
/// - CarDocReqListController (Car_DocReqList)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave6Controller(
    IMstSalesManService salesManService,
    IPlanEstimateOrderService planEstimateService,
    ISplSalesPolicyMstService salesPolicyService,
    IPmtPaymentPdiService pmtPdiService,
    IVatHtcInvoiceService htcInvoiceService,
    ICarDocReqListService docReqService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. Mst_SalesMan — port 1:1 MstSalesManController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("salesmen")]
    public async Task<IActionResult> SearchSalesMen([FromQuery] MstSalesManSearchFilter filter)
        => await ExecAsync(async () => Ok(await salesManService.SearchAsync(filter)));

    [HttpGet("salesmen/seq")]
    public async Task<IActionResult> GetSeqSalesMan([FromQuery] string dealerCode = "VS058")
        => await ExecAsync(async () =>
        {
            var (smCode, smHyundaiCode) = await salesManService.GetSeqAsync(dealerCode);
            return Ok(new { smCode, smHyundaiCode });
        });

    [HttpGet("salesmen/tvbh-active")]
    public async Task<IActionResult> GetTVBHActive([FromQuery] string? dealerCode)
        => await ExecAsync(async () => Ok(await salesManService.GetTVBHActiveAsync(dealerCode)));

    [HttpGet("salesmen/by-idcard/{identityCardNo}")]
    public async Task<IActionResult> GetSalesManByIdCard(string identityCardNo)
        => await ExecAsync(async () => Ok(await salesManService.GetByIdentityCardNoAsync(identityCardNo)));

    [HttpGet("salesmen/{smCode}")]
    public async Task<IActionResult> GetSalesMan(string smCode)
        => await ExecAsync(async () =>
        {
            var e = await salesManService.GetBySMCodeAsync(smCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_MstSalesManNotFound", error = $"Không tìm thấy nhân viên '{smCode}'." });
            return Ok(e);
        });

    [HttpPost("salesmen")]
    public async Task<IActionResult> CreateSalesMan([FromBody] MstSalesManCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await salesManService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetSalesMan), new { smCode = created.SMCode }, created);
        });

    [HttpPut("salesmen/{smCode}")]
    public async Task<IActionResult> UpdateSalesMan(string smCode, [FromBody] MstSalesManUpdateReq req)
        => await ExecAsync(async () => Ok(await salesManService.UpdateDLAsync(smCode, req, CurrentUser)));

    [HttpPost("salesmen/{smCode}/status")]
    public async Task<IActionResult> UpdateSalesManStatus(string smCode, [FromBody] MstSalesManStatusReq req)
        => await ExecAsync(async () => Ok(await salesManService.UpdateStatusDLAsync(smCode, req, CurrentUser)));

    [HttpDelete("salesmen/{smCode}")]
    public async Task<IActionResult> DeleteSalesMan(string smCode)
        => await ExecAsync(async () =>
        {
            await salesManService.DeleteAsync(smCode, CurrentUser);
            return Ok(new { deleted = smCode });
        });

    [HttpGet("salesmen/export")]
    public async Task<IActionResult> ExportSalesMen([FromQuery] MstSalesManSearchFilter filter)
        => File(await salesManService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mst_SalesMan_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("salesmen/tvbh-gvdt-active")]
    public async Task<IActionResult> GetTVBHGVDTNBActive([FromQuery] string? dealerCode)
        => await ExecAsync(async () => Ok(await salesManService.GetTVBHGVDTNBActiveAsync(dealerCode)));

    [HttpGet("salesmen/certificates")]
    public async Task<IActionResult> SearchSalesManCertificates([FromQuery] MstSalesManCertFilter filter)
        => await ExecAsync(async () => Ok(await salesManService.SearchCertificatesAsync(filter)));

    [HttpPost("salesmen/{smCode}/certificates")]
    public async Task<IActionResult> UpsertSalesManCertificate(string smCode, [FromBody] MstSalesManCertificateInputItem item)
        => await ExecAsync(async () => Ok(await salesManService.UpsertCertificateAsync(smCode, item, CurrentUser)));

    [HttpDelete("salesmen/certificates/{smCerNo}")]
    public async Task<IActionResult> DeleteSalesManCertificate(string smCerNo)
        => await ExecAsync(async () => { await salesManService.DeleteCertificateAsync(smCerNo); return Ok(new { deleted = smCerNo }); });

    [HttpGet("salesmen/history")]
    public async Task<IActionResult> SearchSalesManHistory([FromQuery] MstSalesManSearchFilter filter)
        => await ExecAsync(async () => Ok(await salesManService.SearchHistoryAsync(filter)));

    [HttpGet("salesmen/{smCode}/kpi")]
    public async Task<IActionResult> GetSalesManKpi(string smCode)
        => await ExecAsync(async () => Ok(await salesManService.GetKpiSummaryAsync(smCode)));

    [HttpPost("salesmen/batch-import")]
    public async Task<IActionResult> BatchImportSalesMen([FromBody] MstSalesManBatchImportReq req)
        => await ExecAsync(async () =>
        {
            var (created, updated) = await salesManService.BatchImportAsync(req, CurrentUser);
            return Ok(new { created, updated });
        });

    [HttpGet("salesmen/export-certificates")]
    public async Task<IActionResult> ExportSalesManCertificates([FromQuery] MstSalesManCertFilter filter)
        => File(await salesManService.ExportCertificatesExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mst_SalesMan_Certificates_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("salesmen/export-history")]
    public async Task<IActionResult> ExportSalesManHistory([FromQuery] MstSalesManSearchFilter filter)
        => File(await salesManService.ExportHistoryExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mst_SalesMan_History_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("salesmen/export-template")]
    public async Task<IActionResult> ExportSalesManTemplate()
        => File(await salesManService.ExportTemplateExcelAsync(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MauImport_Mst_SalesMan.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. Plan_EstimateOrder — port 1:1 PlanEstimateOrderController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("plan-estimate-orders")]
    public async Task<IActionResult> SearchPlanEstimateOrders([FromQuery] PlanEstimateOrderSearchFilter filter)
        => await ExecAsync(async () => Ok(await planEstimateService.SearchAsync(filter)));

    [HttpGet("plan-estimate-orders/seq")]
    public async Task<IActionResult> GetSeqPlanEstimate()
        => await ExecAsync(async () => Ok(new { pleOrdNo = await planEstimateService.GetSeqAsync() }));

    [HttpGet("plan-estimate-orders/calc")]
    public async Task<IActionResult> CalcPlanEstimate([FromQuery] string dealerCode = "VS058", [FromQuery] string monthEstimate = "")
        => await ExecAsync(async () => Ok(await planEstimateService.CalcDLAsync(dealerCode, string.IsNullOrWhiteSpace(monthEstimate) ? DateTime.Today.ToString("yyyy-MM") : monthEstimate)));

    [HttpGet("plan-estimate-orders/{pleOrdNo}")]
    public async Task<IActionResult> GetPlanEstimateOrder(string pleOrdNo)
        => await ExecAsync(async () =>
        {
            var e = await planEstimateService.GetByPLEOrdNoAsync(pleOrdNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoNotFound", error = $"Không tìm thấy kế hoạch '{pleOrdNo}'." });
            return Ok(e);
        });

    [HttpPost("plan-estimate-orders")]
    public async Task<IActionResult> CreatePlanEstimate([FromBody] PlanEstimateOrderCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await planEstimateService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPlanEstimateOrder), new { pleOrdNo = created.PLEOrdNo }, created);
        });

    [HttpPut("plan-estimate-orders/{pleOrdNo}")]
    public async Task<IActionResult> UpdatePlanEstimate(string pleOrdNo, [FromBody] PlanEstimateOrderUpdateReq req)
        => await ExecAsync(async () => Ok(await planEstimateService.UpdateDLAsync(pleOrdNo, req, CurrentUser)));

    [HttpPost("plan-estimate-orders/{pleOrdNo}/approve1")]
    public async Task<IActionResult> Approve1PlanEstimate(string pleOrdNo, [FromBody] RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await planEstimateService.Approve1HQAsync(pleOrdNo, req?.Remark, CurrentUser)));

    [HttpPost("plan-estimate-orders/{pleOrdNo}/approve2")]
    public async Task<IActionResult> Approve2PlanEstimate(string pleOrdNo, [FromBody] RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await planEstimateService.Approve2HQAsync(pleOrdNo, req?.Remark, CurrentUser)));

    [HttpPost("plan-estimate-orders/{pleOrdNo}/cancel")]
    public async Task<IActionResult> CancelPlanEstimate(string pleOrdNo, [FromBody] RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await planEstimateService.CancelHQAsync(pleOrdNo, req?.Remark, CurrentUser)));

    [HttpDelete("plan-estimate-orders/{pleOrdNo}")]
    public async Task<IActionResult> DeletePlanEstimate(string pleOrdNo)
        => await ExecAsync(async () =>
        {
            await planEstimateService.DeleteDLAsync(pleOrdNo, CurrentUser);
            return Ok(new { deleted = pleOrdNo });
        });

    [HttpGet("plan-estimate-orders/export")]
    public async Task<IActionResult> ExportPlanEstimateOrders([FromQuery] PlanEstimateOrderSearchFilter filter)
        => File(await planEstimateService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Plan_EstimateOrder_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. SPL_SalesPolicyMst — port 1:1 SPLSalesPolicyMstController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sales-policies")]
    public async Task<IActionResult> SearchSalesPolicies([FromQuery] SplSalesPolicySearchFilter filter)
        => await ExecAsync(async () => Ok(await salesPolicyService.SearchAsync(filter)));

    [HttpGet("sales-policies/seq")]
    public async Task<IActionResult> GetSeqSalesPolicy()
        => await ExecAsync(async () => Ok(new { spsrCode = await salesPolicyService.GetSeqAsync() }));

    [HttpGet("sales-policies/by-dealer/{dealerCode}")]
    public async Task<IActionResult> GetSalesPoliciesByDealer(string dealerCode)
        => await ExecAsync(async () => Ok(await salesPolicyService.GetByDealerCodeAsync(dealerCode)));

    [HttpGet("sales-policies/{spsrCode}")]
    public async Task<IActionResult> GetSalesPolicy(string spsrCode)
        => await ExecAsync(async () =>
        {
            var e = await salesPolicyService.GetBySPSRCodeAsync(spsrCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_SPLSalesPolicyMstNotFound", error = $"Không tìm thấy chính sách '{spsrCode}'." });
            return Ok(e);
        });

    [HttpPost("sales-policies")]
    public async Task<IActionResult> CreateSalesPolicy([FromBody] SplSalesPolicyCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await salesPolicyService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetSalesPolicy), new { spsrCode = created.SPSRCode }, created);
        });

    [HttpPut("sales-policies/{spsrCode}")]
    public async Task<IActionResult> UpdateSalesPolicy(string spsrCode, [FromBody] SplSalesPolicyUpdateReq req)
        => await ExecAsync(async () => Ok(await salesPolicyService.UpdateHQAsync(spsrCode, req, CurrentUser)));

    [HttpPost("sales-policies/{spsrCode}/status")]
    public async Task<IActionResult> UpdateSalesPolicyStatus(string spsrCode, [FromBody] PolicyStatusReq req)
        => await ExecAsync(async () => Ok(await salesPolicyService.UpdateStatusHQAsync(spsrCode, req.FlagMstValid, CurrentUser)));

    [HttpDelete("sales-policies/{spsrCode}")]
    public async Task<IActionResult> DeleteSalesPolicy(string spsrCode)
        => await ExecAsync(async () =>
        {
            await salesPolicyService.DeleteHQAsync(spsrCode, CurrentUser);
            return Ok(new { deleted = spsrCode });
        });

    [HttpDelete("sales-policies/{spsrCode}/details/{modelCode}/{specCode}")]
    public async Task<IActionResult> DeleteSalesPolicyDetail(string spsrCode, string modelCode, string specCode)
        => await ExecAsync(async () =>
        {
            await salesPolicyService.DeleteDtlHQAsync(spsrCode, modelCode, specCode, CurrentUser);
            return Ok(new { deleted = $"{spsrCode}/{modelCode}/{specCode}" });
        });

    [HttpGet("sales-policies/export")]
    public async Task<IActionResult> ExportSalesPolicies([FromQuery] SplSalesPolicySearchFilter filter)
        => File(await salesPolicyService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"SPL_SalesPolicyMst_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. Pmt_PaymentPDI — port 1:1 PmtPaymentPDIController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("payment-pdis")]
    public async Task<IActionResult> SearchPaymentPdis([FromQuery] PmtPaymentPdiSearchFilter filter)
        => await ExecAsync(async () => Ok(await pmtPdiService.SearchAsync(filter)));

    [HttpGet("payment-pdis/seq")]
    public async Task<IActionResult> GetSeqPaymentPdi()
        => await ExecAsync(async () => Ok(new { pmtPdiNo = await pmtPdiService.GetSeqAsync() }));

    [HttpGet("payment-pdis/vins-for-create")]
    public async Task<IActionResult> GetVinsForPdi([FromQuery] DateTime? start, [FromQuery] DateTime? end)
        => await ExecAsync(async () => Ok(await pmtPdiService.GetVINForCreateAsync(start ?? DateTime.Today.AddDays(-7), end ?? DateTime.Today)));

    [HttpGet("payment-pdis/{pmtPdiNo}")]
    public async Task<IActionResult> GetPaymentPdi(string pmtPdiNo)
        => await ExecAsync(async () =>
        {
            var e = await pmtPdiService.GetByNoAsync(pmtPdiNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", error = $"Không tìm thấy phiếu PDI '{pmtPdiNo}'." });
            return Ok(e);
        });

    [HttpPost("payment-pdis")]
    public async Task<IActionResult> CreatePaymentPdi([FromBody] PmtPaymentPdiCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await pmtPdiService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPaymentPdi), new { pmtPdiNo = created.PmtPDINo }, created);
        });

    [HttpPut("payment-pdis/{pmtPdiNo}")]
    public async Task<IActionResult> UpdatePaymentPdi(string pmtPdiNo, [FromBody] PmtPaymentPdiUpdateReq req)
        => await ExecAsync(async () => Ok(await pmtPdiService.UpdateHQAsync(pmtPdiNo, req, CurrentUser)));

    [HttpPost("payment-pdis/{pmtPdiNo}/approve1")]
    public async Task<IActionResult> Approve1PaymentPdi(string pmtPdiNo)
        => await ExecAsync(async () => Ok(await pmtPdiService.Approve1HQAsync(pmtPdiNo, CurrentUser)));

    [HttpPost("payment-pdis/{pmtPdiNo}/approve2")]
    public async Task<IActionResult> Approve2PaymentPdi(string pmtPdiNo)
        => await ExecAsync(async () => Ok(await pmtPdiService.Approve2HQAsync(pmtPdiNo, CurrentUser)));

    [HttpPost("payment-pdis/{pmtPdiNo}/reject")]
    public async Task<IActionResult> RejectPaymentPdi(string pmtPdiNo)
        => await ExecAsync(async () => Ok(await pmtPdiService.RejectHQAsync(pmtPdiNo, CurrentUser)));

    [HttpPost("payment-pdis/{pmtPdiNo}/tcms-esign")]
    public async Task<IActionResult> TcsmESignPaymentPdi(string pmtPdiNo, [FromBody] PmtPaymentPdiESignReq req)
        => await ExecAsync(async () => Ok(await pmtPdiService.TCMSESignHQAsync(pmtPdiNo, req, CurrentUser)));

    [HttpPost("payment-pdis/{pmtPdiNo}/htv-esign")]
    public async Task<IActionResult> HtvESignPaymentPdi(string pmtPdiNo, [FromBody] PmtPaymentPdiESignReq req)
        => await ExecAsync(async () => Ok(await pmtPdiService.HTVESignHQAsync(pmtPdiNo, req, CurrentUser)));

    [HttpPost("payment-pdis/{pmtPdiNo}/upload-invoice")]
    public async Task<IActionResult> UploadInvoicePaymentPdi(string pmtPdiNo, [FromBody] PdiUploadInvoiceReq req)
        => await ExecAsync(async () => Ok(await pmtPdiService.UploadFileInvoiceAsync(pmtPdiNo, req.Kind ?? "PDI", req.FilePath ?? "", CurrentUser)));

    [HttpDelete("payment-pdis/{pmtPdiNo}")]
    public async Task<IActionResult> DeletePaymentPdi(string pmtPdiNo)
        => await ExecAsync(async () =>
        {
            await pmtPdiService.DeleteHQAsync(pmtPdiNo, CurrentUser);
            return Ok(new { deleted = pmtPdiNo });
        });

    [HttpGet("payment-pdis/export")]
    public async Task<IActionResult> ExportPaymentPdis([FromQuery] PmtPaymentPdiSearchFilter filter)
        => File(await pmtPdiService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_PaymentPDI_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. VAT_HTCInvoice — port 1:1 VATHTCInvoiceController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("vat-htc-invoices")]
    public async Task<IActionResult> SearchVatHtcInvoices([FromQuery] VatHtcInvoiceSearchFilter filter)
        => await ExecAsync(async () => Ok(await htcInvoiceService.SearchAsync(filter)));

    [HttpGet("vat-htc-invoices/seq")]
    public async Task<IActionResult> GetSeqVatHtcInvoice()
        => await ExecAsync(async () => Ok(new { htcInvoiceCode = await htcInvoiceService.GetSeqAsync() }));

    [HttpGet("vat-htc-invoices/{htcInvoiceCode}")]
    public async Task<IActionResult> GetVatHtcInvoice(string htcInvoiceCode)
        => await ExecAsync(async () =>
        {
            var e = await htcInvoiceService.GetByCodeAsync(htcInvoiceCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_VAT_HTCInvoiceNotFound", error = $"Không tìm thấy hóa đơn '{htcInvoiceCode}'." });
            return Ok(e);
        });

    [HttpPost("vat-htc-invoices")]
    public async Task<IActionResult> CreateVatHtcInvoice([FromBody] VatHtcInvoiceCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await htcInvoiceService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetVatHtcInvoice), new { htcInvoiceCode = created.HTCInvoiceCode }, created);
        });

    [HttpPut("vat-htc-invoices/{htcInvoiceCode}")]
    public async Task<IActionResult> UpdateVatHtcInvoice(string htcInvoiceCode, [FromBody] VatHtcInvoiceUpdateReq req)
        => await ExecAsync(async () => Ok(await htcInvoiceService.UpdateHQAsync(htcInvoiceCode, req, CurrentUser)));

    [HttpPost("vat-htc-invoices/{htcInvoiceCode}/issue")]
    public async Task<IActionResult> IssueVatHtcInvoice(string htcInvoiceCode, [FromBody] VatHtcInvoiceIssueReq? req = null)
        => await ExecAsync(async () => Ok(await htcInvoiceService.IssueHQAsync(htcInvoiceCode, req ?? new VatHtcInvoiceIssueReq(), CurrentUser)));

    [HttpPost("vat-htc-invoices/{htcInvoiceCode}/retrieve")]
    public async Task<IActionResult> RetrieveVatHtcInvoice(string htcInvoiceCode, [FromBody] RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await htcInvoiceService.RetrieveHQAsync(htcInvoiceCode, req?.Remark, CurrentUser)));

    [HttpDelete("vat-htc-invoices/{htcInvoiceCode}")]
    public async Task<IActionResult> DeleteVatHtcInvoice(string htcInvoiceCode)
        => await ExecAsync(async () =>
        {
            await htcInvoiceService.DeleteHQAsync(htcInvoiceCode, CurrentUser);
            return Ok(new { deleted = htcInvoiceCode });
        });

    [HttpGet("vat-htc-invoices/export")]
    public async Task<IActionResult> ExportVatHtcInvoices([FromQuery] VatHtcInvoiceSearchFilter filter)
        => File(await htcInvoiceService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"VAT_HTCInvoice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. Car_DocReqList — port 1:1 CarDocReqListController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("doc-req-lists")]
    public async Task<IActionResult> SearchDocReqLists([FromQuery] CarDocReqListSearchFilter filter)
        => await ExecAsync(async () => Ok(await docReqService.SearchAsync(filter)));

    [HttpGet("doc-req-lists/seq")]
    public async Task<IActionResult> GetSeqDocReqList()
        => await ExecAsync(async () => Ok(new { drListCode = await docReqService.GetSeqAsync() }));

    [HttpGet("doc-req-lists/{drListCode}")]
    public async Task<IActionResult> GetDocReqList(string drListCode)
        => await ExecAsync(async () =>
        {
            var e = await docReqService.GetByDRListCodeAsync(drListCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", error = $"Không tìm thấy đề nghị '{drListCode}'." });
            return Ok(e);
        });

    [HttpPost("doc-req-lists")]
    public async Task<IActionResult> CreateDocReqList([FromBody] CarDocReqListCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await docReqService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDocReqList), new { drListCode = created.DRListCode }, created);
        });

    [HttpPut("doc-req-lists/{drListCode}")]
    public async Task<IActionResult> UpdateDocReqList(string drListCode, [FromBody] CarDocReqListUpdateReq req)
        => await ExecAsync(async () => Ok(await docReqService.UpdateHQAsync(drListCode, req, CurrentUser)));

    [HttpPost("doc-req-lists/{drListCode}/approve1")]
    public async Task<IActionResult> Approve1DocReqList(string drListCode)
        => await ExecAsync(async () => Ok(await docReqService.Approve1HQAsync(drListCode, CurrentUser)));

    [HttpPost("doc-req-lists/{drListCode}/approve2-dtl/{vin}")]
    public async Task<IActionResult> Approve2DocReqDtl(string drListCode, string vin)
        => await ExecAsync(async () => Ok(await docReqService.Approve2DtlHQAsync(drListCode, vin, CurrentUser)));

    [HttpPost("doc-req-lists/{drListCode}/appr-bank/{vin}")]
    public async Task<IActionResult> ApprBankDocReqDtl(string drListCode, string vin)
        => await ExecAsync(async () => Ok(await docReqService.ApprBankDtlHQAsync(drListCode, vin, CurrentUser)));

    [HttpPost("doc-req-lists/{drListCode}/cancel")]
    public async Task<IActionResult> CancelDocReqList(string drListCode)
        => await ExecAsync(async () => Ok(await docReqService.CancelHQAsync(drListCode, CurrentUser)));

    [HttpPost("doc-req-lists/{drListCode}/cancel-dtl/{vin}")]
    public async Task<IActionResult> CancelDocReqDtl(string drListCode, string vin)
        => await ExecAsync(async () => Ok(await docReqService.CancelDtlHQAsync(drListCode, vin, CurrentUser)));

    [HttpDelete("doc-req-lists/{drListCode}")]
    public async Task<IActionResult> DeleteDocReqList(string drListCode)
        => await ExecAsync(async () =>
        {
            await docReqService.DeleteHQAsync(drListCode, CurrentUser);
            return Ok(new { deleted = drListCode });
        });

    [HttpGet("doc-req-lists/export")]
    public async Task<IActionResult> ExportDocReqLists([FromQuery] CarDocReqListSearchFilter filter)
        => File(await docReqService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DocReqList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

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

    public record RemarkReq(string? Remark);
    public record PolicyStatusReq(string FlagMstValid);
    public record PdiUploadInvoiceReq(string? Kind, string? FilePath);
}
