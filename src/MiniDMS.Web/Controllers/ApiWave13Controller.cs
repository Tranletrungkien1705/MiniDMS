using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 13 Turbo-A (12 controller phi-báo-cáo từ 2023.3.DMS.Sales):
/// 1. DlrCtmVisitController (DLR_CtmVisit)
/// 2. DlrCtrPaymentTypeController (DlrCtr_PaymentType)
/// 3. DlrMstDealerContractFormPrintController (Dlr_Mst_DealerContractFormPrint)
/// 4. DLSLogCarSvController (DLS_LogCarSv)
/// 5. HRSalesManOfMonthController (HR_SalesManOfMonth / Dtl)
/// 6. MngReportDataMonthController (Mng_ReportData_Month)
/// 7. StMinInvBalanceController (St_MinInvBalance / Spec / Dealer)
/// 8. StoStorageTransactionController (Sto_StorageTransaction)
/// 9. WOScheduleController (WO_Schedule / Detail / DetailDate)
/// 10. MapSGSOController (Map_SG_SO)
/// 11. MapSGSUController (Map_SG_SU)
/// 12. AutoMapVINStorageRateController (Auto_MapVIN_StorageRate)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave13Controller(
    IDlrCtmVisitService ctmVisitService,
    IDlrCtrPaymentTypeService paymentTypeService,
    IDlrMstDealerContractFormPrintService formPrintService,
    IDLSLogCarSvService logCarSvService,
    IHRSalesManOfMonthService smMonthService,
    IMngReportDataMonthService rptDataMonthService,
    IStMinInvBalanceService minInvService,
    IStoStorageTransactionService storageTxService,
    IWOScheduleService woScheduleService,
    IMapSGSOService mapSgSoService,
    IMapSGSUService mapSgSuService,
    IAutoMapVINStorageRateService storageRateService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. DLR_CtmVisit
    [HttpGet("dlr-ctm-visits")]
    public async Task<IActionResult> SearchDlrCtmVisits([FromQuery] DlrCtmVisitSearchFilter filter)
        => await ExecAsync(async () => Ok(await ctmVisitService.SearchAsync(filter)));

    [HttpGet("dlr-ctm-visits/{dealerCode}/{ctmVisitCode}")]
    public async Task<IActionResult> GetDlrCtmVisit(string dealerCode, string ctmVisitCode)
        => await ExecAsync(async () =>
        {
            var e = await ctmVisitService.GetByKeyAsync(dealerCode, ctmVisitCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DLR_CtmVisit_CheckDB_CtmVisitCodeNotFound", error = $"Không tìm thấy lượt khách '{dealerCode}/{ctmVisitCode}'." });
            return Ok(e);
        });

    [HttpPost("dlr-ctm-visits")]
    public async Task<IActionResult> CreateDlrCtmVisit([FromBody] DlrCtmVisitCreateReq req)
        => await ExecAsync(async () =>
        {
            var c = await ctmVisitService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDlrCtmVisit), new { dealerCode = c.DealerCode, ctmVisitCode = c.CtmVisitCode }, c);
        });

    [HttpPut("dlr-ctm-visits/{dealerCode}/{ctmVisitCode}")]
    public async Task<IActionResult> UpdateDlrCtmVisit(string dealerCode, string ctmVisitCode, [FromBody] DlrCtmVisitUpdateReq req)
        => await ExecAsync(async () => Ok(await ctmVisitService.UpdateAsync(dealerCode, ctmVisitCode, req, CurrentUser)));

    [HttpDelete("dlr-ctm-visits/{dealerCode}/{ctmVisitCode}")]
    public async Task<IActionResult> DeleteDlrCtmVisit(string dealerCode, string ctmVisitCode)
        => await ExecAsync(async () => { await ctmVisitService.DeleteAsync(dealerCode, ctmVisitCode, CurrentUser); return Ok(new { deleted = $"{dealerCode}/{ctmVisitCode}" }); });

    [HttpGet("dlr-ctm-visits/export")]
    public async Task<IActionResult> ExportDlrCtmVisits([FromQuery] DlrCtmVisitSearchFilter filter)
        => File(await ctmVisitService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLR_CtmVisit_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // 2. DlrCtr_PaymentType
    [HttpGet("dlr-ctr-payment-types")]
    public async Task<IActionResult> SearchDlrCtrPaymentTypes([FromQuery] DlrCtrPaymentTypeSearchFilter filter)
        => await ExecAsync(async () => Ok(await paymentTypeService.SearchAsync(filter)));

    [HttpGet("dlr-ctr-payment-types/active")]
    public async Task<IActionResult> GetActiveDlrCtrPaymentTypes()
        => await ExecAsync(async () => Ok(await paymentTypeService.GetAllActiveAsync()));

    [HttpGet("dlr-ctr-payment-types/{dcpType}")]
    public async Task<IActionResult> GetDlrCtrPaymentType(string dcpType)
        => await ExecAsync(async () =>
        {
            var e = await paymentTypeService.GetByCodeAsync(dcpType);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DlrCtr_PaymentType_CheckDB_PaymentTypeNotFound", error = $"Không tìm thấy PTTT '{dcpType}'." });
            return Ok(e);
        });

    [HttpPost("dlr-ctr-payment-types")]
    public async Task<IActionResult> CreateDlrCtrPaymentType([FromBody] DlrCtrPaymentTypeCreateReq req)
        => await ExecAsync(async () =>
        {
            var c = await paymentTypeService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDlrCtrPaymentType), new { dcpType = c.DCPType }, c);
        });

    [HttpPut("dlr-ctr-payment-types/{dcpType}")]
    public async Task<IActionResult> UpdateDlrCtrPaymentType(string dcpType, [FromBody] DlrCtrPaymentTypeUpdateReq req)
        => await ExecAsync(async () => Ok(await paymentTypeService.UpdateAsync(dcpType, req, CurrentUser)));

    [HttpDelete("dlr-ctr-payment-types/{dcpType}")]
    public async Task<IActionResult> DeleteDlrCtrPaymentType(string dcpType)
        => await ExecAsync(async () => { await paymentTypeService.DeleteAsync(dcpType, CurrentUser); return Ok(new { deleted = dcpType }); });

    // 3. Dlr_Mst_DealerContractFormPrint
    [HttpGet("dlr-contract-form-prints")]
    public async Task<IActionResult> SearchFormPrints([FromQuery] DlrMstDealerContractFormPrintSearchFilter filter)
        => await ExecAsync(async () => Ok(await formPrintService.SearchAsync(filter)));

    [HttpGet("dlr-contract-form-prints/{tempPrint}")]
    public async Task<IActionResult> GetFormPrint(string tempPrint)
        => await ExecAsync(async () =>
        {
            var e = await formPrintService.GetByCodeAsync(tempPrint);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_Mst_DealerContractFormPrint_CheckDB_TempPrintNotFound", error = $"Không tìm thấy mẫu in '{tempPrint}'." });
            return Ok(e);
        });

    [HttpPost("dlr-contract-form-prints")]
    public async Task<IActionResult> SaveFormPrint([FromBody] DlrMstDealerContractFormPrintSaveReq req)
        => await ExecAsync(async () => Ok(await formPrintService.SaveAsync(req, CurrentUser)));

    [HttpDelete("dlr-contract-form-prints/{tempPrint}")]
    public async Task<IActionResult> DeleteFormPrint(string tempPrint)
        => await ExecAsync(async () => { await formPrintService.DeleteAsync(tempPrint, CurrentUser); return Ok(new { deleted = tempPrint }); });

    // 4. DLS_LogCarSv
    [HttpGet("dls-log-car-svs")]
    public async Task<IActionResult> SearchDLSLogCarSvs([FromQuery] DLSLogCarSvSearchFilter filter)
        => await ExecAsync(async () => Ok(await logCarSvService.SearchAsync(filter)));

    [HttpGet("dls-log-car-svs/by-vin/{vin}")]
    public async Task<IActionResult> GetDLSLogCarSvByVin(string vin)
        => await ExecAsync(async () =>
        {
            var e = await logCarSvService.GetByVinAsync(vin);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DLS_LogCarSv_Get", error = $"Không tìm thấy log cho VIN '{vin}'." });
            return Ok(e);
        });

    [HttpPost("dls-log-car-svs")]
    public async Task<IActionResult> CreateDLSLogCarSv([FromBody] DLSLogCarSvCreateReq req)
        => await ExecAsync(async () => Ok(await logCarSvService.CreateAsync(req, CurrentUser)));

    // 5. HR_SalesManOfMonth
    [HttpGet("hr-salesman-of-months")]
    public async Task<IActionResult> SearchHRSalesManOfMonths([FromQuery] HRSalesManOfMonthSearchFilter filter)
        => await ExecAsync(async () => Ok(await smMonthService.SearchHQAsync(filter)));

    [HttpGet("hr-salesman-of-months/{dealerCode}/{hrMonth}")]
    public async Task<IActionResult> GetHRSalesManOfMonth(string dealerCode, string hrMonth)
        => await ExecAsync(async () =>
        {
            var e = await smMonthService.GetByKeyAsync(dealerCode, hrMonth);
            if (e == null) return NotFound(new { errorCode = "ErrHTC.HR_SalesManOfMonth_Get_HQ", error = $"Không tìm thấy chốt NVBH '{dealerCode}/{hrMonth}'." });
            return Ok(e);
        });

    [HttpPost("hr-salesman-of-months")]
    public async Task<IActionResult> CreateHRSalesManOfMonth([FromBody] HRSalesManOfMonthCreateReq req)
        => await ExecAsync(async () => Ok(await smMonthService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("hr-salesman-of-months/{dealerCode}/{hrMonth}")]
    public async Task<IActionResult> UpdateHRSalesManOfMonth(string dealerCode, string hrMonth, [FromBody] HRSalesManOfMonthUpdateReq req)
        => await ExecAsync(async () => Ok(await smMonthService.UpdateHQAsync(dealerCode, hrMonth, req, CurrentUser)));

    [HttpDelete("hr-salesman-of-months/{dealerCode}/{hrMonth}")]
    public async Task<IActionResult> DeleteHRSalesManOfMonth(string dealerCode, string hrMonth)
        => await ExecAsync(async () => { await smMonthService.DeleteHQAsync(dealerCode, hrMonth, CurrentUser); return Ok(new { deleted = $"{dealerCode}/{hrMonth}" }); });

    // 6. Mng_ReportData_Month
    [HttpGet("mng-report-data-months")]
    public async Task<IActionResult> SearchMngReportDataMonths([FromQuery] MngReportDataMonthSearchFilter filter)
        => await ExecAsync(async () => Ok(await rptDataMonthService.SearchAsync(filter)));

    [HttpGet("mng-report-data-months/{id:int}")]
    public async Task<IActionResult> GetMngReportDataMonth(int id)
        => await ExecAsync(async () =>
        {
            var e = await rptDataMonthService.GetByIdAsync(id);
            if (e == null) return NotFound(new { errorCode = "ErrHTC.Mng_ReportData_MonthX_Mng_ReportData_MonthNotFound", error = $"Không tìm thấy dữ liệu tháng ID={id}." });
            return Ok(e);
        });

    [HttpPost("mng-report-data-months")]
    public async Task<IActionResult> CreateMngReportDataMonth([FromBody] MngReportDataMonthCreateReq req)
        => await ExecAsync(async () => Ok(await rptDataMonthService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("mng-report-data-months/{id:int}")]
    public async Task<IActionResult> UpdateMngReportDataMonth(int id, [FromBody] MngReportDataMonthUpdateReq req)
        => await ExecAsync(async () => Ok(await rptDataMonthService.UpdateHQAsync(id, req, CurrentUser)));

    [HttpDelete("mng-report-data-months/{id:int}")]
    public async Task<IActionResult> DeleteMngReportDataMonth(int id)
        => await ExecAsync(async () => { await rptDataMonthService.DeleteHQAsync(id, CurrentUser); return Ok(new { deleted = id }); });

    // 7. St_MinInvBalance
    [HttpGet("st-min-inv-balances")]
    public async Task<IActionResult> SearchStMinInvBalances([FromQuery] StMinInvBalanceSearchFilter filter)
        => await ExecAsync(async () => Ok(await minInvService.SearchAsync(filter)));

    [HttpGet("st-min-inv-balances/report")]
    public async Task<IActionResult> ReportStMinInvBalances()
        => await ExecAsync(async () => Ok(await minInvService.GetReportAsync()));

    [HttpGet("st-min-inv-balances/{stMinInvNo}")]
    public async Task<IActionResult> GetStMinInvBalance(string stMinInvNo)
        => await ExecAsync(async () =>
        {
            var e = await minInvService.GetByCodeAsync(stMinInvNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.St_MinInvBalance_CheckDB_NotFound", error = $"Không tìm thấy định mức '{stMinInvNo}'." });
            return Ok(e);
        });

    [HttpPost("st-min-inv-balances")]
    public async Task<IActionResult> CreateStMinInvBalance([FromBody] StMinInvBalanceCreateReq req)
        => await ExecAsync(async () => Ok(await minInvService.CreateAsync(req, CurrentUser)));

    [HttpPut("st-min-inv-balances/{stMinInvNo}")]
    public async Task<IActionResult> UpdateStMinInvBalance(string stMinInvNo, [FromBody] StMinInvBalanceUpdateReq req)
        => await ExecAsync(async () => Ok(await minInvService.UpdateAsync(stMinInvNo, req, CurrentUser)));

    [HttpDelete("st-min-inv-balances/{stMinInvNo}")]
    public async Task<IActionResult> DeleteStMinInvBalance(string stMinInvNo)
        => await ExecAsync(async () => { await minInvService.DeleteAsync(stMinInvNo, CurrentUser); return Ok(new { deleted = stMinInvNo }); });

    // 8. Sto_StorageTransaction
    [HttpGet("sto-storage-transactions")]
    public async Task<IActionResult> SearchStoStorageTransactions([FromQuery] StoStorageTransactionSearchFilter filter)
        => await ExecAsync(async () => Ok(await storageTxService.SearchHQAsync(filter)));

    [HttpGet("sto-storage-transactions/{id:int}")]
    public async Task<IActionResult> GetStoStorageTransaction(int id)
        => await ExecAsync(async () =>
        {
            var e = await storageTxService.GetByIdAsync(id);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Sto_StorageTransaction_UpdateX_StorageCodeNotMatch", error = $"Không tìm thấy giao dịch kho ID={id}." });
            return Ok(e);
        });

    [HttpPost("sto-storage-transactions")]
    public async Task<IActionResult> CreateStoStorageTransaction([FromBody] StoStorageTransactionCreateReq req)
        => await ExecAsync(async () => Ok(await storageTxService.CreateAsync(req, CurrentUser)));

    [HttpPut("sto-storage-transactions/{vin}/{refNo}/out")]
    public async Task<IActionResult> UpdateOutStoStorageTransaction(string vin, string refNo, [FromBody] StoStorageTransactionUpdateOutReq req)
        => await ExecAsync(async () => Ok(await storageTxService.UpdateOutAsync(vin, refNo, req, CurrentUser)));

    // 9. WO_Schedule
    [HttpGet("wo-schedules")]
    public async Task<IActionResult> SearchWOSchedules([FromQuery] WOScheduleSearchFilter filter)
        => await ExecAsync(async () => Ok(await woScheduleService.SearchAsync(filter)));

    [HttpGet("wo-schedules/{createdDate}")]
    public async Task<IActionResult> GetWOSchedule(string createdDate)
        => await ExecAsync(async () =>
        {
            var e = await woScheduleService.GetByDateAsync(createdDate);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.WO_Schedule_CheckDB_NoExist", error = $"Không tìm thấy kế hoạch ngày '{createdDate}'." });
            return Ok(e);
        });

    [HttpPost("wo-schedules")]
    public async Task<IActionResult> CreateWOSchedule([FromBody] WOScheduleCreateReq req)
        => await ExecAsync(async () => Ok(await woScheduleService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("wo-schedules/{createdDate}")]
    public async Task<IActionResult> UpdateWOSchedule(string createdDate, [FromBody] WOScheduleUpdateReq req)
        => await ExecAsync(async () => Ok(await woScheduleService.UpdateHQAsync(createdDate, req, CurrentUser)));

    [HttpDelete("wo-schedules/{createdDate}")]
    public async Task<IActionResult> DeleteWOSchedule(string createdDate)
        => await ExecAsync(async () => { await woScheduleService.DeleteHQAsync(createdDate, CurrentUser); return Ok(new { deleted = createdDate }); });

    // 10. Map_SG_SO
    [HttpGet("map-sg-sos")]
    public async Task<IActionResult> SearchMapSGSOs([FromQuery] MapSGSOSearchFilter filter)
        => await ExecAsync(async () => Ok(await mapSgSoService.SearchAsync(filter)));

    [HttpGet("map-sg-sos/group/{groupCode}")]
    public async Task<IActionResult> GetMapSGSOByGroup(string groupCode)
        => await ExecAsync(async () => Ok(await mapSgSoService.GetByGroupCodeAsync(groupCode)));

    [HttpPost("map-sg-sos/save")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> SaveMapSGSO([FromBody] MapSGSOSaveGroupReq req)
        => await ExecAsync(async () => Ok(await mapSgSoService.SaveForGroupAsync(req, CurrentUser)));

    [HttpDelete("map-sg-sos/{groupCode}/{objectCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> DeleteMapSGSO(string groupCode, string objectCode)
        => await ExecAsync(async () => { await mapSgSoService.DeleteAsync(groupCode, objectCode, CurrentUser); return Ok(new { deleted = $"{groupCode}/{objectCode}" }); });

    // 11. Map_SG_SU
    [HttpGet("map-sg-sus")]
    public async Task<IActionResult> SearchMapSGSUs([FromQuery] MapSGSUSearchFilter filter)
        => await ExecAsync(async () => Ok(await mapSgSuService.SearchAsync(filter)));

    [HttpGet("map-sg-sus/group/{groupCode}")]
    public async Task<IActionResult> GetMapSGSUByGroup(string groupCode)
        => await ExecAsync(async () => Ok(await mapSgSuService.GetByGroupCodeAsync(groupCode)));

    [HttpPost("map-sg-sus/save")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> SaveMapSGSU([FromBody] MapSGSUSaveGroupReq req)
        => await ExecAsync(async () => Ok(await mapSgSuService.SaveForGroupAsync(req, CurrentUser)));

    [HttpDelete("map-sg-sus/{groupCode}/{userCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> DeleteMapSGSU(string groupCode, string userCode)
        => await ExecAsync(async () => { await mapSgSuService.DeleteAsync(groupCode, userCode, CurrentUser); return Ok(new { deleted = $"{groupCode}/{userCode}" }); });

    // 12. Auto_MapVIN_StorageRate
    [HttpGet("auto-mapvin-storage-rates")]
    public async Task<IActionResult> SearchAutoMapVINStorageRates([FromQuery] AutoMapVINStorageRateSearchFilter filter)
        => await ExecAsync(async () => Ok(await storageRateService.SearchAsync(filter)));

    [HttpGet("auto-mapvin-storage-rates/active")]
    public async Task<IActionResult> GetActiveAutoMapVINStorageRates()
        => await ExecAsync(async () => Ok(await storageRateService.GetAllActiveAsync()));

    [HttpGet("auto-mapvin-storage-rates/{storageCode}/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> GetAutoMapVINStorageRate(string storageCode, string modelCode, string specCode, string colorExtCode)
        => await ExecAsync(async () =>
        {
            var e = await storageRateService.GetByKeyAsync(storageCode, modelCode, specCode, colorExtCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Auto_MapVIN_StorageRate_CheckDB_StorageRateNotFound", error = $"Không tìm thấy cấu hình '{storageCode}/{modelCode}/{specCode}/{colorExtCode}'." });
            return Ok(e);
        });

    [HttpPost("auto-mapvin-storage-rates")]
    public async Task<IActionResult> CreateAutoMapVINStorageRate([FromBody] AutoMapVINStorageRateCreateReq req)
        => await ExecAsync(async () => Ok(await storageRateService.CreateAsync(req, CurrentUser)));

    [HttpPut("auto-mapvin-storage-rates/{storageCode}/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> UpdateAutoMapVINStorageRate(string storageCode, string modelCode, string specCode, string colorExtCode, [FromBody] AutoMapVINStorageRateUpdateReq req)
        => await ExecAsync(async () => Ok(await storageRateService.UpdateAsync(storageCode, modelCode, specCode, colorExtCode, req, CurrentUser)));

    [HttpDelete("auto-mapvin-storage-rates/{storageCode}/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> DeleteAutoMapVINStorageRate(string storageCode, string modelCode, string specCode, string colorExtCode)
        => await ExecAsync(async () => { await storageRateService.DeleteAsync(storageCode, modelCode, specCode, colorExtCode, CurrentUser); return Ok(new { deleted = $"{storageCode}/{modelCode}/{specCode}/{colorExtCode}" }); });

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
