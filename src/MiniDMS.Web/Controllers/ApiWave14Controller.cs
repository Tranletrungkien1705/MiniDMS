using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 14 Turbo-A (14 controller nghiệp vụ phi-Rpt* từ 2023.3.DMS.Sales):
/// 1. AutoMapVINDistributionSumRateController (Auto_MapVIN_DistributionSumRate)
/// 2. DlrContractDtlHisController (Dlr_ContractDtlHis / Dlr_ContractHis)
/// 3. RQBankingTransactionsController (RQ_BankingTransactions)
/// 4. RecCretaFLAwardMinutesController (Rec_CretaFLAwardMinutes)
/// 5. RecDLConfirmTVBHAwardMinutesController (Rec_DLConfirmTVBHAwardMinutes)
/// 6. RecHTVConfirmTVBHAwardMinutesController (Rec_HTVConfirmTVBHAwardMinutes)
/// 7. RecSaleAwardMinutesController (Rec_SaleAwardMinutes)
/// 8. PmtPaymentAVMController (Pmt_PaymentAVM)
/// 9. PmtPaymentAVMSController (Pmt_PaymentAVMS)
/// 10. PmtPaymentAVNController (Pmt_PaymentAVN)
/// 11. PmtPaymentAVNSController (Pmt_PaymentAVNS)
/// 12. PmtPaymentBDController (Pmt_PaymentBD)
/// 13. PmtPaymentELBController (Pmt_PaymentELB)
/// 14. PmtPaymentELBSController (Pmt_PaymentELBS)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave14Controller(
    IAutoMapVINDistributionSumRateService distSumRateService,
    IDlrContractDtlHisService contractHisService,
    IRQBankingTransactionsService bankingTxService,
    IRecCretaFLAwardMinutesService cretaMinutesService,
    IRecDLConfirmTVBHAwardMinutesService dlConfirmService,
    IRecHTVConfirmTVBHAwardMinutesService htvConfirmService,
    IRecSaleAwardMinutesService saleAwardService,
    IPmtPaymentAVMService avmService,
    IPmtPaymentAVMSService avmsService,
    IPmtPaymentAVNService avnService,
    IPmtPaymentAVNSService avnsService,
    IPmtPaymentBDService bdService,
    IPmtPaymentELBService elbService,
    IPmtPaymentELBSService elbsService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. Auto_MapVIN_DistributionSumRate
    [HttpGet("auto-mapvin-distribution-sum-rates")]
    public async Task<IActionResult> SearchDistSumRates([FromQuery] AutoMapVINDistributionSumRateSearchFilter filter)
        => await ExecAsync(async () => Ok(await distSumRateService.SearchAsync(filter)));

    [HttpGet("auto-mapvin-distribution-sum-rates/active")]
    public async Task<IActionResult> GetActiveDistSumRates()
        => await ExecAsync(async () => Ok(await distSumRateService.GetAllActiveAsync()));

    [HttpGet("auto-mapvin-distribution-sum-rates/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> GetDistSumRate(string modelCode, string specCode, string colorExtCode)
        => await ExecAsync(async () =>
        {
            var e = await distSumRateService.GetByKeyAsync(modelCode, specCode, colorExtCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Auto_MapVIN_DistributionSumRate_CheckDB_DistributionSumRateNotFound", error = $"Không tìm thấy '{modelCode}/{specCode}/{colorExtCode}'." });
            return Ok(e);
        });

    [HttpPost("auto-mapvin-distribution-sum-rates")]
    public async Task<IActionResult> CreateDistSumRate([FromBody] AutoMapVINDistributionSumRateCreateReq req)
        => await ExecAsync(async () => Ok(await distSumRateService.CreateAsync(req, CurrentUser)));

    [HttpPut("auto-mapvin-distribution-sum-rates/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> UpdateDistSumRate(string modelCode, string specCode, string colorExtCode, [FromBody] AutoMapVINDistributionSumRateUpdateReq req)
        => await ExecAsync(async () => Ok(await distSumRateService.UpdateAsync(modelCode, specCode, colorExtCode, req, CurrentUser)));

    [HttpDelete("auto-mapvin-distribution-sum-rates/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> DeleteDistSumRate(string modelCode, string specCode, string colorExtCode)
        => await ExecAsync(async () => { await distSumRateService.DeleteAsync(modelCode, specCode, colorExtCode, CurrentUser); return Ok(new { deleted = $"{modelCode}/{specCode}/{colorExtCode}" }); });

    // 2. Dlr_ContractDtlHis
    [HttpGet("dlr-contract-dtl-his")]
    public async Task<IActionResult> SearchContractHis([FromQuery] DlrContractDtlHisSearchFilter filter)
        => await ExecAsync(async () => Ok(await contractHisService.SearchAsync(filter)));

    [HttpGet("dlr-contract-dtl-his/detail")]
    public async Task<IActionResult> GetContractHisByKey([FromQuery] string versionDTimeCurr, [FromQuery] string dlrContractNo, [FromQuery] string updateBy)
        => await ExecAsync(async () =>
        {
            var list = await contractHisService.GetByKeyAsync(versionDTimeCurr, dlrContractNo, updateBy);
            if (list.Count == 0) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_ContractHis_Get", error = "Không tìm thấy lịch sử hợp đồng." });
            return Ok(list);
        });

    [HttpPost("dlr-contract-dtl-his")]
    public async Task<IActionResult> CreateContractHis([FromBody] DlrContractDtlHisCreateReq req)
        => await ExecAsync(async () => Ok(await contractHisService.CreateSnapshotAsync(req, CurrentUser)));

    // 3. RQ_BankingTransactions
    [HttpGet("rq-banking-transactions")]
    public async Task<IActionResult> SearchBankingTx([FromQuery] RQBankingTransSearchFilter filter)
        => await ExecAsync(async () => Ok(await bankingTxService.SearchAsync(filter)));

    [HttpGet("rq-banking-transactions/seq")]
    public async Task<IActionResult> GetBankingTxSeq()
        => await ExecAsync(async () => Ok(new { seq = await bankingTxService.GetSeqAsync() }));

    [HttpGet("rq-banking-transactions/{no}")]
    public async Task<IActionResult> GetBankingTx(string no)
        => await ExecAsync(async () =>
        {
            var e = await bankingTxService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.RQ_BankingTransactions_CheckDB_BankingTransNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("rq-banking-transactions")]
    public async Task<IActionResult> CreateBankingTx([FromBody] RQBankingTransCreateReq req)
        => await ExecAsync(async () => Ok(await bankingTxService.CreateDLAsync(req, CurrentUser)));

    [HttpPut("rq-banking-transactions/{no}")]
    public async Task<IActionResult> UpdateBankingTx(string no, [FromBody] RQBankingTransUpdateReq req)
        => await ExecAsync(async () => Ok(await bankingTxService.UpdateDLAsync(no, req, CurrentUser)));

    [HttpPost("rq-banking-transactions/{no}/push-bank")]
    public async Task<IActionResult> PushBankTx(string no)
        => await ExecAsync(async () => Ok(await bankingTxService.PushBankDLAsync(no, CurrentUser)));

    [HttpPost("rq-banking-transactions/{no}/cancel")]
    public async Task<IActionResult> CancelBankingTx(string no)
        => await ExecAsync(async () => Ok(await bankingTxService.CancelDLAsync(no, CurrentUser)));

    [HttpDelete("rq-banking-transactions/{no}")]
    public async Task<IActionResult> DeleteBankingTx(string no)
        => await ExecAsync(async () => { await bankingTxService.DeleteDLAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 4. Rec_CretaFLAwardMinutes
    [HttpGet("rec-creta-fl-award-minutes")]
    public async Task<IActionResult> SearchCretaFL([FromQuery] RecCretaFLAwardMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await cretaMinutesService.SearchHQAsync(filter)));

    [HttpGet("rec-creta-fl-award-minutes/{no}")]
    public async Task<IActionResult> GetCretaFL(string no)
        => await ExecAsync(async () =>
        {
            var e = await cretaMinutesService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Rec_CretaFLAwardMinutes_CheckDB_CretaFLAwardMinutesNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("rec-creta-fl-award-minutes")]
    public async Task<IActionResult> CreateCretaFL([FromBody] RecCretaFLAwardMinutesCreateReq req)
        => await ExecAsync(async () => Ok(await cretaMinutesService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("rec-creta-fl-award-minutes/{no}")]
    public async Task<IActionResult> UpdateCretaFL(string no, [FromBody] RecCretaFLAwardMinutesUpdateReq req)
        => await ExecAsync(async () => Ok(await cretaMinutesService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("rec-creta-fl-award-minutes/{no}/approve1")]
    public async Task<IActionResult> Approve1CretaFL(string no)
        => await ExecAsync(async () => Ok(await cretaMinutesService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("rec-creta-fl-award-minutes/{no}/approve2")]
    public async Task<IActionResult> Approve2CretaFL(string no)
        => await ExecAsync(async () => Ok(await cretaMinutesService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("rec-creta-fl-award-minutes/{no}/esign")]
    public async Task<IActionResult> ESignCretaFL(string no, [FromQuery] string fileName = "signed.pdf")
        => await ExecAsync(async () => Ok(await cretaMinutesService.DLESignDLAsync(no, fileName, CurrentUser)));

    [HttpPost("rec-creta-fl-award-minutes/{no}/reject")]
    public async Task<IActionResult> RejectCretaFL(string no)
        => await ExecAsync(async () => Ok(await cretaMinutesService.RejectHQAsync(no, CurrentUser)));

    [HttpPost("rec-creta-fl-award-minutes/{no}/cancel")]
    public async Task<IActionResult> CancelCretaFL(string no)
        => await ExecAsync(async () => Ok(await cretaMinutesService.CancelHQAsync(no, CurrentUser)));

    // 5. Rec_DLConfirmTVBHAwardMinutes
    [HttpGet("rec-dl-confirm-tvbh-award-minutes")]
    public async Task<IActionResult> SearchDLConfirm([FromQuery] RecDLConfirmTVBHAwardMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await dlConfirmService.SearchHQAsync(filter)));

    [HttpGet("rec-dl-confirm-tvbh-award-minutes/{no}")]
    public async Task<IActionResult> GetDLConfirm(string no)
        => await ExecAsync(async () =>
        {
            var e = await dlConfirmService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_CheckDB_DLConfirmTVBHAwardMinutesNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("rec-dl-confirm-tvbh-award-minutes")]
    public async Task<IActionResult> CreateDLConfirm([FromBody] RecDLConfirmTVBHCreateReq req)
        => await ExecAsync(async () => Ok(await dlConfirmService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("rec-dl-confirm-tvbh-award-minutes/{no}")]
    public async Task<IActionResult> UpdateDLConfirm(string no, [FromBody] RecDLConfirmTVBHUpdateReq req)
        => await ExecAsync(async () => Ok(await dlConfirmService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("rec-dl-confirm-tvbh-award-minutes/{no}/approve1")]
    public async Task<IActionResult> Approve1DLConfirm(string no)
        => await ExecAsync(async () => Ok(await dlConfirmService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("rec-dl-confirm-tvbh-award-minutes/{no}/approve2")]
    public async Task<IActionResult> Approve2DLConfirm(string no)
        => await ExecAsync(async () => Ok(await dlConfirmService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("rec-dl-confirm-tvbh-award-minutes/{no}/esign")]
    public async Task<IActionResult> ESignDLConfirm(string no, [FromQuery] string fileName = "signed.pdf")
        => await ExecAsync(async () => Ok(await dlConfirmService.DLESignDLAsync(no, fileName, CurrentUser)));

    [HttpPost("rec-dl-confirm-tvbh-award-minutes/{no}/reject")]
    public async Task<IActionResult> RejectDLConfirm(string no)
        => await ExecAsync(async () => Ok(await dlConfirmService.RejectHQAsync(no, CurrentUser)));

    [HttpPost("rec-dl-confirm-tvbh-award-minutes/{no}/cancel")]
    public async Task<IActionResult> CancelDLConfirm(string no)
        => await ExecAsync(async () => Ok(await dlConfirmService.CancelHQAsync(no, CurrentUser)));

    // 6. Rec_HTVConfirmTVBHAwardMinutes
    [HttpGet("rec-htv-confirm-tvbh-award-minutes")]
    public async Task<IActionResult> SearchHTVConfirm([FromQuery] RecHTVConfirmTVBHAwardMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await htvConfirmService.SearchHQAsync(filter)));

    [HttpGet("rec-htv-confirm-tvbh-award-minutes/{no}")]
    public async Task<IActionResult> GetHTVConfirm(string no)
        => await ExecAsync(async () =>
        {
            var e = await htvConfirmService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_CheckDB_HTVConfirmTVBHAwardMinutesNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("rec-htv-confirm-tvbh-award-minutes")]
    public async Task<IActionResult> CreateHTVConfirm([FromBody] RecHTVConfirmTVBHCreateReq req)
        => await ExecAsync(async () => Ok(await htvConfirmService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("rec-htv-confirm-tvbh-award-minutes/{no}")]
    public async Task<IActionResult> UpdateHTVConfirm(string no, [FromBody] RecHTVConfirmTVBHUpdateReq req)
        => await ExecAsync(async () => Ok(await htvConfirmService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("rec-htv-confirm-tvbh-award-minutes/{no}/approve1")]
    public async Task<IActionResult> Approve1HTVConfirm(string no)
        => await ExecAsync(async () => Ok(await htvConfirmService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("rec-htv-confirm-tvbh-award-minutes/{no}/approve2")]
    public async Task<IActionResult> Approve2HTVConfirm(string no)
        => await ExecAsync(async () => Ok(await htvConfirmService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("rec-htv-confirm-tvbh-award-minutes/{no}/esign")]
    public async Task<IActionResult> ESignHTVConfirm(string no, [FromQuery] string fileName = "signed.pdf")
        => await ExecAsync(async () => Ok(await htvConfirmService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("rec-htv-confirm-tvbh-award-minutes/{no}/reject")]
    public async Task<IActionResult> RejectHTVConfirm(string no)
        => await ExecAsync(async () => Ok(await htvConfirmService.RejectHQAsync(no, CurrentUser)));

    [HttpPost("rec-htv-confirm-tvbh-award-minutes/{no}/cancel")]
    public async Task<IActionResult> CancelHTVConfirm(string no)
        => await ExecAsync(async () => Ok(await htvConfirmService.CancelHQAsync(no, CurrentUser)));

    // 7. Rec_SaleAwardMinutes
    [HttpGet("rec-sale-award-minutes")]
    public async Task<IActionResult> SearchSaleAward([FromQuery] RecSaleAwardMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await saleAwardService.SearchAsync(filter)));

    [HttpGet("rec-sale-award-minutes/{no}")]
    public async Task<IActionResult> GetSaleAward(string no)
        => await ExecAsync(async () =>
        {
            var e = await saleAwardService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Rec_SaleAwardMinutes_CheckDB_SaleAwardMinutesNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("rec-sale-award-minutes")]
    public async Task<IActionResult> CreateSaleAward([FromBody] RecSaleAwardMinutesCreateReq req)
        => await ExecAsync(async () => Ok(await saleAwardService.CreateMultiHQAsync(req, CurrentUser)));

    [HttpPut("rec-sale-award-minutes/{no}")]
    public async Task<IActionResult> UpdateSaleAward(string no, [FromBody] RecSaleAwardMinutesUpdateReq req)
        => await ExecAsync(async () => Ok(await saleAwardService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("rec-sale-award-minutes/{no}/approve1")]
    public async Task<IActionResult> Approve1SaleAward(string no)
        => await ExecAsync(async () => Ok(await saleAwardService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("rec-sale-award-minutes/{no}/approve2")]
    public async Task<IActionResult> Approve2SaleAward(string no)
        => await ExecAsync(async () => Ok(await saleAwardService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("rec-sale-award-minutes/{no}/finish")]
    public async Task<IActionResult> FinishSaleAward(string no, [FromQuery] string fileName = "signed.pdf")
        => await ExecAsync(async () => Ok(await saleAwardService.FinishDLAsync(no, fileName, CurrentUser)));

    [HttpPost("rec-sale-award-minutes/{no}/reject")]
    public async Task<IActionResult> RejectSaleAward(string no)
        => await ExecAsync(async () => Ok(await saleAwardService.RejectHQAsync(no, CurrentUser)));

    [HttpPost("rec-sale-award-minutes/{no}/cancel")]
    public async Task<IActionResult> CancelSaleAward(string no)
        => await ExecAsync(async () => Ok(await saleAwardService.CancelHQAsync(no, CurrentUser)));

    // 8. Pmt_PaymentAVM
    [HttpGet("pmt-payment-avms")]
    public async Task<IActionResult> SearchAVM([FromQuery] PmtPaymentAVMSearchFilter filter)
        => await ExecAsync(async () => Ok(await avmService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-avms/{no}")]
    public async Task<IActionResult> GetAVM(string no)
        => await ExecAsync(async () =>
        {
            var e = await avmService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-avms")]
    public async Task<IActionResult> CreateAVM([FromBody] PmtPaymentAVMCreateReq req)
        => await ExecAsync(async () => Ok(await avmService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-avms/{no}")]
    public async Task<IActionResult> UpdateAVM(string no, [FromBody] PmtPaymentAVMUpdateReq req)
        => await ExecAsync(async () => Ok(await avmService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-avms/{no}/approve1")]
    public async Task<IActionResult> Approve1AVM(string no)
        => await ExecAsync(async () => Ok(await avmService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-avms/{no}/approve2")]
    public async Task<IActionResult> Approve2AVM(string no)
        => await ExecAsync(async () => Ok(await avmService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-avms/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSEsignAVM(string no, [FromQuery] string fileName = "tcms.pdf")
        => await ExecAsync(async () => Ok(await avmService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-avms/{no}/htv-esign")]
    public async Task<IActionResult> HTVEsignAVM(string no, [FromQuery] string fileName = "htv.pdf")
        => await ExecAsync(async () => Ok(await avmService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-avms/{no}/reject")]
    public async Task<IActionResult> RejectAVM(string no)
        => await ExecAsync(async () => Ok(await avmService.RejectHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-avms/{no}")]
    public async Task<IActionResult> DeleteAVM(string no)
        => await ExecAsync(async () => { await avmService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 9. Pmt_PaymentAVMS
    [HttpGet("pmt-payment-avmss")]
    public async Task<IActionResult> SearchAVMS([FromQuery] PmtPaymentAVMSSearchFilter filter)
        => await ExecAsync(async () => Ok(await avmsService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-avmss/{no}")]
    public async Task<IActionResult> GetAVMS(string no)
        => await ExecAsync(async () =>
        {
            var e = await avmsService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentAVMS_CheckDB_PaymentAVMSNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-avmss")]
    public async Task<IActionResult> CreateAVMS([FromBody] PmtPaymentAVMSCreateReq req)
        => await ExecAsync(async () => Ok(await avmsService.CreateHQAsync(req, CurrentUser)));

    // 10. Pmt_PaymentAVN
    [HttpGet("pmt-payment-avns")]
    public async Task<IActionResult> SearchAVN([FromQuery] PmtPaymentAVNSearchFilter filter)
        => await ExecAsync(async () => Ok(await avnService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-avns/{no}")]
    public async Task<IActionResult> GetAVN(string no)
        => await ExecAsync(async () =>
        {
            var e = await avnService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-avns")]
    public async Task<IActionResult> CreateAVN([FromBody] PmtPaymentAVNCreateReq req)
        => await ExecAsync(async () => Ok(await avnService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-avns/{no}")]
    public async Task<IActionResult> UpdateAVN(string no, [FromBody] PmtPaymentAVNUpdateReq req)
        => await ExecAsync(async () => Ok(await avnService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-avns/{no}/approve1")]
    public async Task<IActionResult> Approve1AVN(string no)
        => await ExecAsync(async () => Ok(await avnService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-avns/{no}/approve2")]
    public async Task<IActionResult> Approve2AVN(string no)
        => await ExecAsync(async () => Ok(await avnService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-avns/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSEsignAVN(string no, [FromQuery] string fileName = "tcms.pdf")
        => await ExecAsync(async () => Ok(await avnService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-avns/{no}/htv-esign")]
    public async Task<IActionResult> HTVEsignAVN(string no, [FromQuery] string fileName = "htv.pdf")
        => await ExecAsync(async () => Ok(await avnService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-avns/{no}/reject")]
    public async Task<IActionResult> RejectAVN(string no)
        => await ExecAsync(async () => Ok(await avnService.RejectHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-avns/{no}")]
    public async Task<IActionResult> DeleteAVN(string no)
        => await ExecAsync(async () => { await avnService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 11. Pmt_PaymentAVNS
    [HttpGet("pmt-payment-avnss")]
    public async Task<IActionResult> SearchAVNS([FromQuery] PmtPaymentAVNSSearchFilter filter)
        => await ExecAsync(async () => Ok(await avnsService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-avnss/{no}")]
    public async Task<IActionResult> GetAVNS(string no)
        => await ExecAsync(async () =>
        {
            var e = await avnsService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-avnss")]
    public async Task<IActionResult> CreateAVNS([FromBody] PmtPaymentAVNSCreateReq req)
        => await ExecAsync(async () => Ok(await avnsService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-avnss/{no}")]
    public async Task<IActionResult> UpdateAVNS(string no, [FromBody] PmtPaymentAVNSUpdateReq req)
        => await ExecAsync(async () => Ok(await avnsService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-avnss/{no}/approve1")]
    public async Task<IActionResult> Approve1AVNS(string no)
        => await ExecAsync(async () => Ok(await avnsService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-avnss/{no}/approve2")]
    public async Task<IActionResult> Approve2AVNS(string no)
        => await ExecAsync(async () => Ok(await avnsService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-avnss/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSEsignAVNS(string no, [FromQuery] string fileName = "tcms.pdf")
        => await ExecAsync(async () => Ok(await avnsService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-avnss/{no}/htv-esign")]
    public async Task<IActionResult> HTVEsignAVNS(string no, [FromQuery] string fileName = "htv.pdf")
        => await ExecAsync(async () => Ok(await avnsService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-avnss/{no}/reject")]
    public async Task<IActionResult> RejectAVNS(string no)
        => await ExecAsync(async () => Ok(await avnsService.RejectHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-avnss/{no}")]
    public async Task<IActionResult> DeleteAVNS(string no)
        => await ExecAsync(async () => { await avnsService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 12. Pmt_PaymentBD
    [HttpGet("pmt-payment-bds")]
    public async Task<IActionResult> SearchBD([FromQuery] PmtPaymentBDSearchFilter filter)
        => await ExecAsync(async () => Ok(await bdService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-bds/{no}")]
    public async Task<IActionResult> GetBD(string no)
        => await ExecAsync(async () =>
        {
            var e = await bdService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-bds")]
    public async Task<IActionResult> CreateBD([FromBody] PmtPaymentBDCreateReq req)
        => await ExecAsync(async () => Ok(await bdService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-bds/{no}")]
    public async Task<IActionResult> UpdateBD(string no, [FromBody] PmtPaymentBDUpdateReq req)
        => await ExecAsync(async () => Ok(await bdService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-bds/{no}/approve1")]
    public async Task<IActionResult> Approve1BD(string no)
        => await ExecAsync(async () => Ok(await bdService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-bds/{no}/approve2")]
    public async Task<IActionResult> Approve2BD(string no)
        => await ExecAsync(async () => Ok(await bdService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-bds/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSEsignBD(string no, [FromQuery] string fileName = "tcms.pdf")
        => await ExecAsync(async () => Ok(await bdService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-bds/{no}/htv-esign")]
    public async Task<IActionResult> HTVEsignBD(string no, [FromQuery] string fileName = "htv.pdf")
        => await ExecAsync(async () => Ok(await bdService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-bds/{no}/reject")]
    public async Task<IActionResult> RejectBD(string no)
        => await ExecAsync(async () => Ok(await bdService.RejectHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-bds/{no}")]
    public async Task<IActionResult> DeleteBD(string no)
        => await ExecAsync(async () => { await bdService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 13. Pmt_PaymentELB
    [HttpGet("pmt-payment-elbs")]
    public async Task<IActionResult> SearchELB([FromQuery] PmtPaymentELBSearchFilter filter)
        => await ExecAsync(async () => Ok(await elbService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-elbs/{no}")]
    public async Task<IActionResult> GetELB(string no)
        => await ExecAsync(async () =>
        {
            var e = await elbService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-elbs")]
    public async Task<IActionResult> CreateELB([FromBody] PmtPaymentELBCreateReq req)
        => await ExecAsync(async () => Ok(await elbService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("pmt-payment-elbs/{no}")]
    public async Task<IActionResult> UpdateELB(string no, [FromBody] PmtPaymentELBUpdateReq req)
        => await ExecAsync(async () => Ok(await elbService.UpdateHQAsync(no, req, CurrentUser)));

    [HttpPost("pmt-payment-elbs/{no}/approve1")]
    public async Task<IActionResult> Approve1ELB(string no)
        => await ExecAsync(async () => Ok(await elbService.Approve1HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-elbs/{no}/approve2")]
    public async Task<IActionResult> Approve2ELB(string no)
        => await ExecAsync(async () => Ok(await elbService.Approve2HQAsync(no, CurrentUser)));

    [HttpPost("pmt-payment-elbs/{no}/tcms-esign")]
    public async Task<IActionResult> TCMSEsignELB(string no, [FromQuery] string fileName = "tcms.pdf")
        => await ExecAsync(async () => Ok(await elbService.TCMSESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-elbs/{no}/htv-esign")]
    public async Task<IActionResult> HTVEsignELB(string no, [FromQuery] string fileName = "htv.pdf")
        => await ExecAsync(async () => Ok(await elbService.HTVESignHQAsync(no, fileName, CurrentUser)));

    [HttpPost("pmt-payment-elbs/{no}/reject")]
    public async Task<IActionResult> RejectELB(string no)
        => await ExecAsync(async () => Ok(await elbService.RejectHQAsync(no, CurrentUser)));

    [HttpDelete("pmt-payment-elbs/{no}")]
    public async Task<IActionResult> DeleteELB(string no)
        => await ExecAsync(async () => { await elbService.DeleteHQAsync(no, CurrentUser); return Ok(new { deleted = no }); });

    // 14. Pmt_PaymentELBS
    [HttpGet("pmt-payment-elbss")]
    public async Task<IActionResult> SearchELBS([FromQuery] PmtPaymentELBSSearchFilter filter)
        => await ExecAsync(async () => Ok(await elbsService.SearchHQAsync(filter)));

    [HttpGet("pmt-payment-elbss/{no}")]
    public async Task<IActionResult> GetELBS(string no)
        => await ExecAsync(async () =>
        {
            var e = await elbsService.GetByNoAsync(no);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_PaymentELBS_CheckDB_PaymentELBSNoNotFound", error = $"Không tìm thấy '{no}'." });
            return Ok(e);
        });

    [HttpPost("pmt-payment-elbss")]
    public async Task<IActionResult> CreateELBS([FromBody] PmtPaymentELBSCreateReq req)
        => await ExecAsync(async () => Ok(await elbsService.CreateHQAsync(req, CurrentUser)));

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
