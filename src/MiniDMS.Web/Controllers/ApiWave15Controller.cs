using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 15 Turbo-A (11 controller nghiệp vụ/pivot phi-Rpt* còn lại + 5 controller Mst* đầu tiên):
/// 1. ESignController (ESignFile)
/// 2. InvoiceTempInvoiceController (Invoice_TempInvoice)
/// 3. PivotKHSXController (Rpt_MnfPlanSummary_ForMonth)
/// 4. PivotMnfPlanMnfSummaryController (Rpt_MnfPlan_MnfSummary)
/// 5. PivotPDIController (PDI_VIN)
/// 6. ReportPivotRetailContractController (Rpt_DlrContract)
/// 7. ReportPivotRevenueBySpecController (Rpt_Revenue_HTCInvoice)
/// 8. PmtPaymentGPSController (Pmt_PaymentGPS)
/// 9. PmtPaymentPremiumController (Pmt_PaymentPremium)
/// 10. PmtPaymentPremiumSController (Pmt_PaymentPremiumS)
/// 11. PmtPaymentStorageController (Pmt_PaymentStorage)
/// 12. MstAreaController (Mst_Area)
/// 13. MstProvinceController (Mst_Province)
/// 14. MstBankController (Mst_Bank)
/// 15. MstBankAccountController (Mst_BankAccount)
/// 16. MstBankDealerController (Mst_BankDealer)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave15Controller(
    IESignService eSignService,
    IInvoiceTempInvoiceService invoiceTempService,
    IPivotKHSXService pivotKhsxService,
    IPivotMnfPlanMnfSummaryService pivotMnfSummaryService,
    IPivotPDIService pivotPdiService,
    IReportPivotRetailContractService pivotRetailService,
    IReportPivotRevenueBySpecService pivotRevenueService,
    IPmtPaymentGPSService gpsService,
    IPmtPaymentPremiumService premiumService,
    IPmtPaymentPremiumSService premiumSService,
    IPmtPaymentStorageService storageService,
    IMstAreaService areaService,
    IMstProvinceService provinceService,
    IMstBankService bankService,
    IMstBankAccountService bankAccountService,
    IMstBankDealerService bankDealerService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. ESign
    [HttpGet("e-sign")]
    public async Task<IActionResult> SearchESign([FromQuery] ESignSearchFilter filter)
        => await ExecAsync(async () => Ok(await eSignService.SearchAsync(filter)));

    [HttpGet("e-sign/{id:int}")]
    public async Task<IActionResult> GetESign(int id)
        => await ExecAsync(async () =>
        {
            var e = await eSignService.GetByIdAsync(id);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.ESign_WriteLogX", error = $"Không tìm thấy #{id}." });
            return Ok(e);
        });

    [HttpPost("e-sign/upload")]
    public async Task<IActionResult> UploadESign([FromBody] ESignUploadReq req)
        => await ExecAsync(async () => Ok(await eSignService.UploadFileAsync(req, CurrentUser)));

    [HttpDelete("e-sign/{id:int}")]
    public async Task<IActionResult> DeleteESign(int id)
        => await ExecAsync(async () => { await eSignService.DeleteAsync(id); return Ok(new { deleted = id }); });

    // 2. InvoiceTempInvoice
    [HttpGet("invoice-temp-invoices")]
    public async Task<IActionResult> SearchInvoiceTemp([FromQuery] InvoiceTempInvoiceSearchFilter filter)
        => await ExecAsync(async () => Ok(await invoiceTempService.SearchAsync(filter)));

    [HttpGet("invoice-temp-invoices/by-dealer")]
    public async Task<IActionResult> GetInvoiceTempByDealer([FromQuery] string dealerCode)
        => await ExecAsync(async () => Ok(await invoiceTempService.GetByDealerCodeAsync(dealerCode)));

    [HttpGet("invoice-temp-invoices/{id:int}")]
    public async Task<IActionResult> GetInvoiceTemp(int id)
        => await ExecAsync(async () =>
        {
            var e = await invoiceTempService.GetByIdAsync(id);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.OSQInvoice_Invoice_TempInvoice_Get", error = $"Không tìm thấy #{id}." });
            return Ok(e);
        });

    [HttpPost("invoice-temp-invoices")]
    public async Task<IActionResult> CreateInvoiceTemp([FromBody] InvoiceTempInvoiceCreateReq req)
        => await ExecAsync(async () => Ok(await invoiceTempService.CreateAsync(req, CurrentUser)));

    [HttpPut("invoice-temp-invoices/{id:int}")]
    public async Task<IActionResult> UpdateInvoiceTemp(int id, [FromBody] InvoiceTempInvoiceUpdateReq req)
        => await ExecAsync(async () => Ok(await invoiceTempService.UpdateAsync(id, req, CurrentUser)));

    [HttpDelete("invoice-temp-invoices/{id:int}")]
    public async Task<IActionResult> DeleteInvoiceTemp(int id)
        => await ExecAsync(async () => { await invoiceTempService.DeleteAsync(id); return Ok(new { deleted = id }); });

    // 3. PivotKHSX
    [HttpGet("pivot-khsx")]
    public async Task<IActionResult> SearchPivotKhsx([FromQuery] PivotKHSXFilter filter, [FromQuery] bool requireMonth = false)
        => await ExecAsync(async () => Ok(await pivotKhsxService.SearchAsync(filter, requireMonth)));

    [HttpPost("pivot-khsx")]
    public async Task<IActionResult> CreatePivotKhsx([FromBody] PivotKHSXCreateReq req)
        => await ExecAsync(async () => Ok(await pivotKhsxService.CreateAsync(req, CurrentUser)));

    [HttpDelete("pivot-khsx/{id:int}")]
    public async Task<IActionResult> DeletePivotKhsx(int id)
        => await ExecAsync(async () => { await pivotKhsxService.DeleteAsync(id); return Ok(new { deleted = id }); });

    // 4. PivotMnfPlanMnfSummary
    [HttpGet("pivot-mnf-summary")]
    public async Task<IActionResult> SearchPivotMnfSummary([FromQuery] PivotMnfSummaryFilter filter)
        => await ExecAsync(async () => Ok(await pivotMnfSummaryService.SearchAsync(filter)));

    [HttpPost("pivot-mnf-summary")]
    public async Task<IActionResult> CreatePivotMnfSummary([FromBody] PivotMnfSummaryCreateReq req)
        => await ExecAsync(async () => Ok(await pivotMnfSummaryService.CreateAsync(req)));

    [HttpDelete("pivot-mnf-summary/{id:int}")]
    public async Task<IActionResult> DeletePivotMnfSummary(int id)
        => await ExecAsync(async () => { await pivotMnfSummaryService.DeleteAsync(id); return Ok(new { deleted = id }); });

    // 5. PivotPDI
    [HttpGet("pivot-pdi")]
    public async Task<IActionResult> SearchPivotPdi([FromQuery] PivotPDIFilter filter)
        => await ExecAsync(async () => Ok(await pivotPdiService.SearchAsync(filter)));

    [HttpGet("pivot-pdi/summary")]
    public async Task<IActionResult> SummaryPivotPdi([FromQuery] PivotPDIFilter filter)
        => await ExecAsync(async () => Ok(await pivotPdiService.SummaryAsync(filter)));

    // 6. ReportPivotRetailContract
    [HttpGet("report-pivot-retail-contracts")]
    public async Task<IActionResult> SearchPivotRetail([FromQuery] ReportPivotRetailContractFilter filter)
        => await ExecAsync(async () => Ok(await pivotRetailService.SearchAsync(filter)));

    [HttpPost("report-pivot-retail-contracts")]
    public async Task<IActionResult> CreatePivotRetail([FromBody] ReportPivotRetailContractCreateReq req)
        => await ExecAsync(async () => Ok(await pivotRetailService.CreateAsync(req)));

    [HttpDelete("report-pivot-retail-contracts/{id:int}")]
    public async Task<IActionResult> DeletePivotRetail(int id)
        => await ExecAsync(async () => { await pivotRetailService.DeleteAsync(id); return Ok(new { deleted = id }); });

    // 7. ReportPivotRevenueBySpec
    [HttpGet("report-pivot-revenue-by-spec")]
    public async Task<IActionResult> SearchPivotRevenue([FromQuery] ReportPivotRevenueBySpecFilter filter)
        => await ExecAsync(async () => Ok(await pivotRevenueService.SearchAsync(filter)));

    [HttpPost("report-pivot-revenue-by-spec")]
    public async Task<IActionResult> CreatePivotRevenue([FromBody] ReportPivotRevenueBySpecCreateReq req)
        => await ExecAsync(async () => Ok(await pivotRevenueService.CreateAsync(req)));

    [HttpDelete("report-pivot-revenue-by-spec/{id:int}")]
    public async Task<IActionResult> DeletePivotRevenue(int id)
        => await ExecAsync(async () => { await pivotRevenueService.DeleteAsync(id); return Ok(new { deleted = id }); });

    // 8. PmtPaymentGPS
    [HttpGet("pmt-payment-gps")]
    public async Task<IActionResult> SearchGPS([FromQuery] PmtPaymentGPSSearchFilter filter)
        => await ExecAsync(async () => Ok(await gpsService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-gps/seq")]
    public async Task<IActionResult> GetGPSSeq()
        => await ExecAsync(async () => Ok(new { seq = await gpsService.GetSeqAsync() }));

    [HttpGet("pmt-payment-gps/{no}")]
    public async Task<IActionResult> GetGPS(string no)
        => await ExecAsync(async () =>
        {
            var e = await gpsService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-gps")]
    public async Task<IActionResult> CreateGPS([FromBody] PmtPaymentGPSCreateReq req)
        => await ExecAsync(async () => Ok(await gpsService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-gps/{no}")]
    public async Task<IActionResult> UpdateGPS(string no, [FromBody] PmtPaymentGPSUpdateReq req)
        => await ExecAsync(async () => Ok(await gpsService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-gps/{no}/approve1")]
    public async Task<IActionResult> Approve1GPS(string no)
        => await ExecAsync(async () => Ok(await gpsService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-gps/{no}/approve2")]
    public async Task<IActionResult> Approve2GPS(string no)
        => await ExecAsync(async () => Ok(await gpsService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-gps/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSESignGPS(string no, [FromQuery] string fileName = "gps_tcms.pdf")
        => await ExecAsync(async () => Ok(await gpsService.TCMSApproveAndSignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-gps/{no}/htv-esign")]
    public async Task<IActionResult> HTVESignGPS(string no, [FromQuery] string fileName = "gps_htv.pdf")
        => await ExecAsync(async () => Ok(await gpsService.HTVApproveAndSignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-gps/{no}/cancel")]
    public async Task<IActionResult> CancelGPS(string no)
        => await ExecAsync(async () => Ok(await gpsService.CancelHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-gps/{no}")]
    public async Task<IActionResult> DeleteGPS(string no)
        => await ExecAsync(async () => { await gpsService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 9. PmtPaymentPremium
    [HttpGet("pmt-payment-premiums")]
    public async Task<IActionResult> SearchPremium([FromQuery] PmtPaymentPremiumSearchFilter filter)
        => await ExecAsync(async () => Ok(await premiumService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-premiums/seq")]
    public async Task<IActionResult> GetPremiumSeq()
        => await ExecAsync(async () => Ok(new { seq = await premiumService.GetSeqAsync() }));

    [HttpGet("pmt-payment-premiums/{no}")]
    public async Task<IActionResult> GetPremium(string no)
        => await ExecAsync(async () =>
        {
            var e = await premiumService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-premiums")]
    public async Task<IActionResult> CreatePremium([FromBody] PmtPaymentPremiumCreateReq req)
        => await ExecAsync(async () => Ok(await premiumService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-premiums/{no}")]
    public async Task<IActionResult> UpdatePremium(string no, [FromBody] PmtPaymentPremiumUpdateReq req)
        => await ExecAsync(async () => Ok(await premiumService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-premiums/{no}/approve1")]
    public async Task<IActionResult> Approve1Premium(string no)
        => await ExecAsync(async () => Ok(await premiumService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-premiums/{no}/approve2")]
    public async Task<IActionResult> Approve2Premium(string no)
        => await ExecAsync(async () => Ok(await premiumService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-premiums/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSESignPremium(string no, [FromQuery] string fileName = "prem_tcms.pdf")
        => await ExecAsync(async () => Ok(await premiumService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-premiums/{no}/htv-esign")]
    public async Task<IActionResult> HTVESignPremium(string no, [FromQuery] string fileName = "prem_htv.pdf")
        => await ExecAsync(async () => Ok(await premiumService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-premiums/{no}/reject")]
    public async Task<IActionResult> RejectPremium(string no)
        => await ExecAsync(async () => Ok(await premiumService.RejectHQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-premiums/{no}/cancel")]
    public async Task<IActionResult> CancelPremium(string no)
        => await ExecAsync(async () => Ok(await premiumService.CancelHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-premiums/{no}")]
    public async Task<IActionResult> DeletePremium(string no)
        => await ExecAsync(async () => { await premiumService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 10. PmtPaymentPremiumS
    [HttpGet("pmt-payment-premium-s")]
    public async Task<IActionResult> SearchPremiumS([FromQuery] PmtPaymentPremiumSSearchFilter filter)
        => await ExecAsync(async () => Ok(await premiumSService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-premium-s/{no}")]
    public async Task<IActionResult> GetPremiumS(string no)
        => await ExecAsync(async () =>
        {
            var e = await premiumSService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentPremiumS_CheckDB_PaymentPremiumSNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-premium-s")]
    public async Task<IActionResult> CreatePremiumS([FromBody] PmtPaymentPremiumSCreateReq req)
        => await ExecAsync(async () => Ok(await premiumSService.CreateHQAsync(req, CurrentUser)));

    [HttpDelete("pmt-payment-premium-s/{no}")]
    public async Task<IActionResult> DeletePremiumS(string no)
        => await ExecAsync(async () => { await premiumSService.DeleteHQAsync(no); return Ok(new { deleted = no }); });

    // 11. PmtPaymentStorage
    [HttpGet("pmt-payment-storages")]
    public async Task<IActionResult> SearchStorage([FromQuery] PmtPaymentStorageSearchFilter filter)
        => await ExecAsync(async () => Ok(await storageService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-storages/seq")]
    public async Task<IActionResult> GetStorageSeq()
        => await ExecAsync(async () => Ok(new { seq = await storageService.GetSeqAsync() }));

    [HttpGet("pmt-payment-storages/{no}")]
    public async Task<IActionResult> GetStorage(string no)
        => await ExecAsync(async () =>
        {
            var e = await storageService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-storages")]
    public async Task<IActionResult> CreateStorage([FromBody] PmtPaymentStorageCreateReq req)
        => await ExecAsync(async () => Ok(await storageService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-storages/{no}")]
    public async Task<IActionResult> UpdateStorage(string no, [FromBody] PmtPaymentStorageUpdateReq req)
        => await ExecAsync(async () => Ok(await storageService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-storages/{no}/approve1")]
    public async Task<IActionResult> Approve1Storage(string no)
        => await ExecAsync(async () => Ok(await storageService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-storages/{no}/approve2")]
    public async Task<IActionResult> Approve2Storage(string no)
        => await ExecAsync(async () => Ok(await storageService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-storages/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSESignStorage(string no, [FromQuery] string fileName = "stg_tcms.pdf")
        => await ExecAsync(async () => Ok(await storageService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-storages/{no}/htv-esign")]
    public async Task<IActionResult> HTVESignStorage(string no, [FromQuery] string fileName = "stg_htv.pdf")
        => await ExecAsync(async () => Ok(await storageService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-storages/{no}/reject")]
    public async Task<IActionResult> RejectStorage(string no)
        => await ExecAsync(async () => Ok(await storageService.RejectHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-storages/{no}")]
    public async Task<IActionResult> DeleteStorage(string no)
        => await ExecAsync(async () => { await storageService.DeleteHQAsync(no); return Ok(new { deleted = no }); });

    // 12. MstArea
    [HttpGet("mst-areas")]
    public async Task<IActionResult> SearchAreas([FromQuery] MstAreaFilter filter)
        => await ExecAsync(async () => Ok(await areaService.SearchAsync(filter)));

    [HttpGet("mst-areas/active")]
    public async Task<IActionResult> GetActiveAreas()
        => await ExecAsync(async () => Ok(await areaService.GetAllActiveAsync()));

    [HttpGet("mst-areas/{code}")]
    public async Task<IActionResult> GetArea(string code)
        => await ExecAsync(async () =>
        {
            var e = await areaService.GetByCodeAsync(code);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Mst_Area_CheckDB_AreaNotFound", error = $"Không tìm thấy '{code}'." });
            return Ok(e);
        });

    [HttpPost("mst-areas")]
    public async Task<IActionResult> CreateArea([FromBody] MstAreaCreateReq req)
        => await ExecAsync(async () => Ok(await areaService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-areas/{code}")]
    public async Task<IActionResult> UpdateArea(string code, [FromBody] MstAreaUpdateReq req)
        => await ExecAsync(async () => Ok(await areaService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-areas/{code}")]
    public async Task<IActionResult> DeleteArea(string code)
        => await ExecAsync(async () => { await areaService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 13. MstProvince
    [HttpGet("mst-provinces")]
    public async Task<IActionResult> SearchProvinces([FromQuery] MstProvinceFilter filter)
        => await ExecAsync(async () => Ok(await provinceService.SearchAsync(filter)));

    [HttpGet("mst-provinces/active")]
    public async Task<IActionResult> GetActiveProvinces()
        => await ExecAsync(async () => Ok(await provinceService.GetAllActiveAsync()));

    [HttpGet("mst-provinces/{code}")]
    public async Task<IActionResult> GetProvince(string code)
        => await ExecAsync(async () =>
        {
            var e = await provinceService.GetByCodeAsync(code);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Mst_Province_CheckDB_ProvinceNotFound", error = $"Không tìm thấy '{code}'." });
            return Ok(e);
        });

    [HttpPost("mst-provinces")]
    public async Task<IActionResult> CreateProvince([FromBody] MstProvinceCreateReq req)
        => await ExecAsync(async () => Ok(await provinceService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-provinces/{code}")]
    public async Task<IActionResult> UpdateProvince(string code, [FromBody] MstProvinceUpdateReq req)
        => await ExecAsync(async () => Ok(await provinceService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-provinces/{code}")]
    public async Task<IActionResult> DeleteProvince(string code)
        => await ExecAsync(async () => { await provinceService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 14. MstBank
    [HttpGet("mst-banks")]
    public async Task<IActionResult> SearchBanks([FromQuery] MstBankFilter filter)
        => await ExecAsync(async () => Ok(await bankService.SearchAsync(filter)));

    [HttpGet("mst-banks/active")]
    public async Task<IActionResult> GetActiveBanks()
        => await ExecAsync(async () => Ok(await bankService.GetAllActiveAsync()));

    [HttpGet("mst-banks/{code}")]
    public async Task<IActionResult> GetBank(string code)
        => await ExecAsync(async () =>
        {
            var e = await bankService.GetByCodeAsync(code);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Mst_Bank_CheckDB_BankNotFound", error = $"Không tìm thấy '{code}'." });
            return Ok(e);
        });

    [HttpPost("mst-banks")]
    public async Task<IActionResult> CreateBank([FromBody] MstBankCreateReq req)
        => await ExecAsync(async () => Ok(await bankService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-banks/{code}")]
    public async Task<IActionResult> UpdateBank(string code, [FromBody] MstBankUpdateReq req)
        => await ExecAsync(async () => Ok(await bankService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-banks/{code}")]
    public async Task<IActionResult> DeleteBank(string code)
        => await ExecAsync(async () => { await bankService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 15. MstBankAccount
    [HttpGet("mst-bank-accounts")]
    public async Task<IActionResult> SearchBankAccounts([FromQuery] MstBankAccountFilter filter)
        => await ExecAsync(async () => Ok(await bankAccountService.SearchAsync(filter)));

    [HttpGet("mst-bank-accounts/active")]
    public async Task<IActionResult> GetActiveBankAccounts([FromQuery] string? dealerCode = null)
        => await ExecAsync(async () => Ok(await bankAccountService.GetActiveByDealerAsync(dealerCode)));

    [HttpPost("mst-bank-accounts")]
    public async Task<IActionResult> CreateBankAccount([FromBody] MstBankAccountCreateReq req)
        => await ExecAsync(async () => Ok(await bankAccountService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-bank-accounts/{accountNo}/{bankCode}")]
    public async Task<IActionResult> UpdateBankAccount(string accountNo, string bankCode, [FromBody] MstBankAccountUpdateReq req)
        => await ExecAsync(async () => Ok(await bankAccountService.UpdateAsync(accountNo, bankCode, req, CurrentUser)));

    [HttpDelete("mst-bank-accounts/{accountNo}/{bankCode}")]
    public async Task<IActionResult> DeleteBankAccount(string accountNo, string bankCode)
        => await ExecAsync(async () => { await bankAccountService.DeleteAsync(accountNo, bankCode); return Ok(new { deleted = $"{accountNo}/{bankCode}" }); });

    // 16. MstBankDealer
    [HttpGet("mst-bank-dealers")]
    public async Task<IActionResult> SearchBankDealers([FromQuery] MstBankDealerFilter filter)
        => await ExecAsync(async () => Ok(await bankDealerService.SearchAsync(filter)));

    [HttpGet("mst-bank-dealers/active")]
    public async Task<IActionResult> GetActiveBankDealers([FromQuery] string dealerCode, [FromQuery] bool? forGrt = null, [FromQuery] bool? forPmt = null)
        => await ExecAsync(async () => Ok(await bankDealerService.GetActiveByDealerAsync(dealerCode, forGrt, forPmt)));

    [HttpPost("mst-bank-dealers")]
    public async Task<IActionResult> CreateBankDealer([FromBody] MstBankDealerCreateReq req)
        => await ExecAsync(async () => Ok(await bankDealerService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-bank-dealers/{bankCode}/{dealerCode}")]
    public async Task<IActionResult> UpdateBankDealer(string bankCode, string dealerCode, [FromBody] MstBankDealerUpdateReq req)
        => await ExecAsync(async () => Ok(await bankDealerService.UpdateAsync(bankCode, dealerCode, req, CurrentUser)));

    [HttpDelete("mst-bank-dealers/{bankCode}/{dealerCode}")]
    public async Task<IActionResult> DeleteBankDealer(string bankCode, string dealerCode)
        => await ExecAsync(async () => { await bankDealerService.DeleteAsync(bankCode, dealerCode); return Ok(new { deleted = $"{bankCode}/{dealerCode}" }); });

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
