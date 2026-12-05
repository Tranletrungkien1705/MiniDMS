using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 12 (8 controller từ 2023.3.DMS.Sales):
/// - StoTranspReqNBController (Sto_TranspReq / STORAGEREARRANGE)
/// - StoTranspReqTHController (Sto_TranspReq / CARRETRIEVE)
/// - SPLSPSupportRetailController (SPL_SPSupportRetail)
/// - HRSalesManViolateController (HR_SalesManViolate)
/// - MngQuotaController (Mng_Quota)
/// - MngDeviceCarController (Mng_Device_Car)
/// - MMSMnfPlOrderController (MMS_MnfPl_Order)
/// - MMSQCDocReqController (MMS_QC_DocReq)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave12Controller(
    IStoTranspReqNBService transpReqNBService,
    IStoTranspReqTHService transpReqTHService,
    ISplSPSupportRetailService supportRetailService,
    IHRSalesManViolateService violateService,
    IMngQuotaService quotaService,
    IMngDeviceCarService deviceCarService,
    IMMSMnfPlOrderService mnfOrderService,
    IMMSQCDocReqService qcDocReqService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. Sto_TranspReqNB — port 1:1 StoTranspReqNBController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-transp-req-nbs")]
    public async Task<IActionResult> SearchStoTranspReqNBs([FromQuery] StoTranspReqNBSearchFilter filter)
        => await ExecAsync(async () => Ok(await transpReqNBService.SearchAsync(filter)));

    [HttpGet("sto-transp-req-nbs/seq")]
    public async Task<IActionResult> GetSeqStoTranspReqNB()
        => await ExecAsync(async () => Ok(new { transpReqNo = await transpReqNBService.GetSeqAsync() }));

    [HttpGet("sto-transp-req-nbs/{transpReqNo}")]
    public async Task<IActionResult> GetStoTranspReqNB(string transpReqNo)
        => await ExecAsync(async () =>
        {
            var e = await transpReqNBService.GetByTranspReqNoAsync(transpReqNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", error = $"Không tìm thấy YCVT nội bộ '{transpReqNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-transp-req-nbs")]
    public async Task<IActionResult> CreateStoTranspReqNB([FromBody] StoTranspReqNBCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await transpReqNBService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetStoTranspReqNB), new { transpReqNo = created.TranspReqNo }, created);
        });

    [HttpPost("sto-transp-req-nbs/{transpReqNo}/approve")]
    public async Task<IActionResult> ApproveStoTranspReqNB(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqNBService.ApproveHQAsync(transpReqNo, CurrentUser)));

    [HttpPost("sto-transp-req-nbs/{transpReqNo}/reject")]
    public async Task<IActionResult> RejectStoTranspReqNB(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqNBService.RejectHQAsync(transpReqNo, CurrentUser)));

    [HttpDelete("sto-transp-req-nbs/{transpReqNo}/details")]
    public async Task<IActionResult> DeleteStoTranspReqNBDtl(string transpReqNo, [FromQuery] string vin)
        => await ExecAsync(async () => { await transpReqNBService.DeleteDtlHQAsync(transpReqNo, vin, CurrentUser); return Ok(new { deleted = vin }); });

    [HttpGet("sto-transp-req-nbs/{transpReqNo}/load-bbgn")]
    public async Task<IActionResult> LoadBBGNStoTranspReqNB(string transpReqNo, [FromQuery] string vin)
        => await ExecAsync(async () => Ok(await transpReqNBService.LoadForBBGNHQAsync(transpReqNo, vin)));

    [HttpGet("sto-transp-req-nbs/export")]
    public async Task<IActionResult> ExportStoTranspReqNBs([FromQuery] StoTranspReqNBSearchFilter filter)
        => File(await transpReqNBService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReqNB_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. Sto_TranspReqTH — port 1:1 StoTranspReqTHController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-transp-req-ths")]
    public async Task<IActionResult> SearchStoTranspReqTHs([FromQuery] StoTranspReqTHSearchFilter filter)
        => await ExecAsync(async () => Ok(await transpReqTHService.SearchAsync(filter)));

    [HttpGet("sto-transp-req-ths/seq")]
    public async Task<IActionResult> GetSeqStoTranspReqTH()
        => await ExecAsync(async () => Ok(new { transpReqNo = await transpReqTHService.GetSeqAsync() }));

    [HttpGet("sto-transp-req-ths/{transpReqNo}")]
    public async Task<IActionResult> GetStoTranspReqTH(string transpReqNo)
        => await ExecAsync(async () =>
        {
            var e = await transpReqTHService.GetByTranspReqNoAsync(transpReqNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", error = $"Không tìm thấy YCVT thu hồi '{transpReqNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-transp-req-ths")]
    public async Task<IActionResult> CreateStoTranspReqTH([FromBody] StoTranspReqTHCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await transpReqTHService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetStoTranspReqTH), new { transpReqNo = created.TranspReqNo }, created);
        });

    [HttpPost("sto-transp-req-ths/{transpReqNo}/approve")]
    public async Task<IActionResult> ApproveStoTranspReqTH(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqTHService.ApproveHQAsync(transpReqNo, CurrentUser)));

    [HttpPost("sto-transp-req-ths/{transpReqNo}/reject")]
    public async Task<IActionResult> RejectStoTranspReqTH(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqTHService.RejectHQAsync(transpReqNo, CurrentUser)));

    [HttpDelete("sto-transp-req-ths/{transpReqNo}/details")]
    public async Task<IActionResult> DeleteStoTranspReqTHDtl(string transpReqNo, [FromQuery] string vinOrCarId)
        => await ExecAsync(async () => { await transpReqTHService.DeleteDtlHQAsync(transpReqNo, vinOrCarId, CurrentUser); return Ok(new { deleted = vinOrCarId }); });

    [HttpGet("sto-transp-req-ths/{transpReqNo}/load-bbgn")]
    public async Task<IActionResult> LoadBBGNStoTranspReqTH(string transpReqNo, [FromQuery] string vin)
        => await ExecAsync(async () => Ok(await transpReqTHService.LoadForBBGNHQAsync(transpReqNo, vin)));

    [HttpGet("sto-transp-req-ths/export")]
    public async Task<IActionResult> ExportStoTranspReqTHs([FromQuery] StoTranspReqTHSearchFilter filter)
        => File(await transpReqTHService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReqTH_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. SPL_SPSupportRetail — port 1:1 SPLSPSupportRetailController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("spl-sp-support-retails")]
    public async Task<IActionResult> SearchSplSupportRetails([FromQuery] SplSPSupportRetailSearchFilter filter)
        => await ExecAsync(async () => Ok(await supportRetailService.SearchHQAsync(filter)));

    [HttpGet("spl-sp-support-retails/{spsrCode}/{vin}")]
    public async Task<IActionResult> GetSplSupportRetail(string spsrCode, string vin)
        => await ExecAsync(async () =>
        {
            var e = await supportRetailService.GetByKeyAsync(spsrCode, vin);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_SPL_SPSupportRetailNotFound", error = $"Không tìm thấy hỗ trợ bán lẻ '{spsrCode}' / '{vin}'." });
            return Ok(e);
        });

    [HttpPost("spl-sp-support-retails")]
    public async Task<IActionResult> CreateSplSupportRetails([FromBody] List<SplSPSupportRetailCreateItem> items)
        => await ExecAsync(async () => Ok(await supportRetailService.CreateHQAsync(items, CurrentUser)));

    [HttpPut("spl-sp-support-retails/multi")]
    public async Task<IActionResult> UpdateMultiSplSupportRetails([FromBody] List<SplSPSupportRetailUpdateItem> items)
        => await ExecAsync(async () => Ok(await supportRetailService.UpdateMultiHQAsync(items, CurrentUser)));

    [HttpDelete("spl-sp-support-retails/{spsrCode}/{vin}")]
    public async Task<IActionResult> DeleteSplSupportRetail(string spsrCode, string vin)
        => await ExecAsync(async () => { await supportRetailService.DeleteMultiHQAsync([(spsrCode, vin)], CurrentUser); return Ok(new { deleted = $"{spsrCode}/{vin}" }); });

    [HttpGet("spl-sp-support-retails/export")]
    public async Task<IActionResult> ExportSplSupportRetails([FromQuery] SplSPSupportRetailSearchFilter filter)
        => File(await supportRetailService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"SPL_SPSupportRetail_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. HR_SalesManViolate — port 1:1 HRSalesManViolateController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("hr-salesman-violates")]
    public async Task<IActionResult> SearchHRSalesManViolates([FromQuery] HRSalesManViolateSearchFilter filter)
        => await ExecAsync(async () => Ok(await violateService.SearchAsync(filter)));

    [HttpGet("hr-salesman-violates/salesman/{smHyundaiCode}")]
    public async Task<IActionResult> LookupSalesManByHyundaiCode(string smHyundaiCode)
        => await ExecAsync(async () => Ok(await violateService.GetSalesManByHyundaiCodeAsync(smHyundaiCode)));

    [HttpGet("hr-salesman-violates/{smCode}/{violateNumber:int}")]
    public async Task<IActionResult> GetHRSalesManViolate(string smCode, int violateNumber)
        => await ExecAsync(async () =>
        {
            var e = await violateService.GetByKeyAsync(smCode, violateNumber);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_HRSalesManViolateNotFound", error = $"Không tìm thấy vi phạm '{smCode}' lần {violateNumber}." });
            return Ok(e);
        });

    [HttpPost("hr-salesman-violates")]
    public async Task<IActionResult> CreateHRSalesManViolate([FromBody] HRSalesManViolateCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await violateService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetHRSalesManViolate), new { smCode = created.SMCode, violateNumber = created.ViolateNumber }, created);
        });

    [HttpPut("hr-salesman-violates/{smCode}/{violateNumber:int}")]
    public async Task<IActionResult> UpdateHRSalesManViolate(string smCode, int violateNumber, [FromBody] HRSalesManViolateUpdateReq req)
        => await ExecAsync(async () => Ok(await violateService.UpdateHQAsync(smCode, violateNumber, req, CurrentUser)));

    [HttpGet("hr-salesman-violates/export")]
    public async Task<IActionResult> ExportHRSalesManViolates([FromQuery] HRSalesManViolateSearchFilter filter)
        => File(await violateService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"HR_SalesManViolate_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. Mng_Quota — port 1:1 MngQuotaController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("mng-quotas")]
    public async Task<IActionResult> SearchMngQuotas([FromQuery] MngQuotaSearchFilter filter)
        => await ExecAsync(async () => Ok(await quotaService.SearchAsync(filter)));

    [HttpGet("mng-quotas/{dealerCode}/{specCode}")]
    public async Task<IActionResult> GetMngQuota(string dealerCode, string specCode)
        => await ExecAsync(async () =>
        {
            var e = await quotaService.GetByKeyAsync(dealerCode, specCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Mng_Quota_CheckDB_DealerCodeNotFound", error = $"Không tìm thấy Quota '{dealerCode}' / '{specCode}'." });
            return Ok(e);
        });

    [HttpPost("mng-quotas")]
    public async Task<IActionResult> CreateMngQuota([FromBody] MngQuotaCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await quotaService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetMngQuota), new { dealerCode = created.DealerCode, specCode = created.SpecCode }, created);
        });

    [HttpPut("mng-quotas/{dealerCode}/{specCode}")]
    public async Task<IActionResult> UpdateMngQuota(string dealerCode, string specCode, [FromBody] MngQuotaUpdateReq req)
        => await ExecAsync(async () => Ok(await quotaService.UpdateAsync(dealerCode, specCode, req, CurrentUser)));

    [HttpDelete("mng-quotas/{dealerCode}/{specCode}")]
    public async Task<IActionResult> DeleteMngQuota(string dealerCode, string specCode)
        => await ExecAsync(async () => { await quotaService.DeleteAsync(dealerCode, specCode, CurrentUser); return Ok(new { deleted = $"{dealerCode}/{specCode}" }); });

    [HttpGet("mng-quotas/export")]
    public async Task<IActionResult> ExportMngQuotas([FromQuery] MngQuotaSearchFilter filter)
        => File(await quotaService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mng_Quota_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. Mng_Device_Car — port 1:1 MngDeviceCarController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("mng-device-cars")]
    public async Task<IActionResult> SearchMngDeviceCars([FromQuery] MngDeviceCarSearchFilter filter)
        => await ExecAsync(async () => Ok(await deviceCarService.SearchHQAsync(filter)));

    [HttpGet("mng-device-cars/{vin}/{deviceTypeCode}/{specCode}")]
    public async Task<IActionResult> GetMngDeviceCar(string vin, string deviceTypeCode, string specCode)
        => await ExecAsync(async () =>
        {
            var e = await deviceCarService.GetByKeyAsync(vin, deviceTypeCode, specCode);
            if (e == null) return NotFound(new { errorCode = "ErrHTC.Mng_Device_Car_CheckDB_Mng_Device_CarNotFound", error = $"Không tìm thấy thiết bị '{deviceTypeCode}' cho VIN '{vin}'." });
            return Ok(e);
        });

    [HttpPost("mng-device-cars")]
    public async Task<IActionResult> CreateMngDeviceCar([FromBody] MngDeviceCarCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await deviceCarService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetMngDeviceCar), new { vin = created.VIN, deviceTypeCode = created.DeviceTypeCode, specCode = created.SpecCode }, created);
        });

    [HttpPut("mng-device-cars/multi")]
    public async Task<IActionResult> UpdateMultiMngDeviceCars([FromBody] List<MngDeviceCarUpdateItem> items)
        => await ExecAsync(async () => Ok(await deviceCarService.UpdateMultiHQAsync(items, CurrentUser)));

    [HttpGet("mng-device-cars/export")]
    public async Task<IActionResult> ExportMngDeviceCars([FromQuery] MngDeviceCarSearchFilter filter)
        => File(await deviceCarService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mng_Device_Car_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 7. MMS_MnfPl_Order — port 1:1 MMSMnfPlOrderController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("mms-mnf-pl-orders")]
    public async Task<IActionResult> SearchMMSMnfPlOrders([FromQuery] MMSMnfPlOrderSearchFilter filter)
        => await ExecAsync(async () => Ok(await mnfOrderService.SearchHQAsync(filter)));

    [HttpGet("mms-mnf-pl-orders/seq")]
    public async Task<IActionResult> GetSeqMMSMnfPlOrder()
        => await ExecAsync(async () => Ok(new { orderNo = await mnfOrderService.GetSeqAsync() }));

    [HttpGet("mms-mnf-pl-orders/{orderNo}")]
    public async Task<IActionResult> GetMMSMnfPlOrder(string orderNo)
        => await ExecAsync(async () =>
        {
            var e = await mnfOrderService.GetByOrderNoAsync(orderNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.MMS_MnfPl_Order_Get_HQ", error = $"Không tìm thấy đơn hàng SX '{orderNo}'." });
            return Ok(e);
        });

    [HttpPost("mms-mnf-pl-orders")]
    public async Task<IActionResult> CreateMMSMnfPlOrder([FromBody] MMSMnfPlOrderCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await mnfOrderService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetMMSMnfPlOrder), new { orderNo = created.OrderNo }, created);
        });

    [HttpPut("mms-mnf-pl-orders/{orderNo}")]
    public async Task<IActionResult> UpdateMMSMnfPlOrder(string orderNo, [FromBody] MMSMnfPlOrderUpdateReq req)
        => await ExecAsync(async () => Ok(await mnfOrderService.UpdateHQAsync(orderNo, req, CurrentUser)));

    [HttpPost("mms-mnf-pl-orders/{orderNo}/approve")]
    public async Task<IActionResult> ApproveMMSMnfPlOrder(string orderNo)
        => await ExecAsync(async () => Ok(await mnfOrderService.ApproveHQAsync(orderNo, CurrentUser)));

    [HttpDelete("mms-mnf-pl-orders/{orderNo}")]
    public async Task<IActionResult> DeleteMMSMnfPlOrder(string orderNo)
        => await ExecAsync(async () => { await mnfOrderService.DeleteHQAsync(orderNo, CurrentUser); return Ok(new { deleted = orderNo }); });

    [HttpGet("mms-mnf-pl-orders/export")]
    public async Task<IActionResult> ExportMMSMnfPlOrders([FromQuery] MMSMnfPlOrderSearchFilter filter)
        => File(await mnfOrderService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MMS_MnfPl_Order_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 8. MMS_QC_DocReq — port 1:1 MMSQCDocReqController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("mms-qc-doc-reqs")]
    public async Task<IActionResult> SearchMMSQCDocReqs([FromQuery] MMSQCDocReqSearchFilter filter)
        => await ExecAsync(async () => Ok(await qcDocReqService.SearchHQAsync(filter)));

    [HttpGet("mms-qc-doc-reqs/{docReqNo}")]
    public async Task<IActionResult> GetMMSQCDocReq(string docReqNo)
        => await ExecAsync(async () =>
        {
            var e = await qcDocReqService.GetByDocReqNoAsync(docReqNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.MMS_QC_DocReq_Get_HQ", error = $"Không tìm thấy đề nghị giao HS QC '{docReqNo}'." });
            return Ok(e);
        });

    [HttpPost("mms-qc-doc-reqs")]
    public async Task<IActionResult> CreateMMSQCDocReq([FromBody] MMSQCDocReqCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await qcDocReqService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetMMSQCDocReq), new { docReqNo = created.DocReqNo }, created);
        });

    [HttpPost("mms-qc-doc-reqs/{docReqNo}/approve")]
    public async Task<IActionResult> ApproveDtlMMSQCDocReq(string docReqNo, [FromBody] Wave12VinsReq req)
        => await ExecAsync(async () => Ok(await qcDocReqService.ApproveDtlHQAsync(docReqNo, req.Vins, CurrentUser)));

    [HttpPost("mms-qc-doc-reqs/{docReqNo}/cancel")]
    public async Task<IActionResult> CancelDtlMMSQCDocReq(string docReqNo, [FromBody] Wave12VinsReq req)
        => await ExecAsync(async () => Ok(await qcDocReqService.CancelDtlHQAsync(docReqNo, req.Vins, CurrentUser)));

    [HttpGet("mms-qc-doc-reqs/export")]
    public async Task<IActionResult> ExportMMSQCDocReqs([FromQuery] MMSQCDocReqSearchFilter filter)
        => File(await qcDocReqService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"MMS_QC_DocReq_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public class Wave12VinsReq { public List<string> Vins { get; set; } = []; }
