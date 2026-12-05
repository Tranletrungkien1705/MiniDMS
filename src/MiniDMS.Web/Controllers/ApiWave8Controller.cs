using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 8 (8 controller từ 2023.3.DMS.Sales):
/// - CalcFnExpPmDcController (DMS40_FnExp_Calc_FnExp_PmDc)
/// - CarDocReqTCGListController (Car_DocReqTCGList)
/// - CarInvoiceListController (Car_InvoiceList)
/// - CarTestCarController (Car_TestCar)
/// - CarTransportMinutesController (Car_TransportMinutes)
/// - CarUpdPriceController (Car_Car UpdPrice)
/// - CarVINProfileController (Car_VIN Profile)
/// - ConfigMapVINCarCarInputController (Config_MapVINCarCarInput)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave8Controller(
    ICalcFnExpPmDcService calcFnExpService,
    ICarDocReqTcgListService docReqTcgService,
    ICarInvoiceListService invoiceListService,
    ICarTestCarService testCarService,
    ICarTransportMinutesService transportMinutesService,
    ICarUpdPriceService updPriceService,
    ICarVinProfileService vinProfileService,
    IConfigMapVinCarCarInputService configMapVinService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. DMS40_FnExp_Calc_FnExp_PmDc — port 1:1 CalcFnExpPmDcController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("calc-fn-exp-pm-dc")]
    public async Task<IActionResult> SearchCalcFnExp([FromQuery] CalcFnExpPmDcSearchFilter filter)
        => await ExecAsync(async () => Ok(await calcFnExpService.SearchAsync(filter)));

    [HttpGet("calc-fn-exp-pm-dc/seq")]
    public async Task<IActionResult> GetSeqCalcFnExp([FromQuery] string dealerCode = "VS058")
        => await ExecAsync(async () => Ok(new { caNo = await calcFnExpService.GetSeqAsync(dealerCode) }));

    [HttpGet("calc-fn-exp-pm-dc/{caNo}")]
    public async Task<IActionResult> GetCalcFnExp(string caNo)
        => await ExecAsync(async () =>
        {
            var e = await calcFnExpService.GetByCaNoAsync(caNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", error = $"Không tìm thấy bảng tính '{caNo}'." });
            return Ok(e);
        });

    [HttpPost("calc-fn-exp-pm-dc")]
    public async Task<IActionResult> CreateCalcFnExp([FromBody] CalcFnExpPmDcCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await calcFnExpService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCalcFnExp), new { caNo = created.CaNo }, created);
        });

    [HttpPost("calc-fn-exp-pm-dc/confirm-multi-dl")]
    public async Task<IActionResult> ConfirmMultiCalcFnExpDL([FromBody] List<string> caNos)
        => await ExecAsync(async () => Ok(await calcFnExpService.ConfirmMultiDLAsync(caNos, CurrentUser)));

    [HttpPost("calc-fn-exp-pm-dc/approve-multi-hq")]
    public async Task<IActionResult> ApproveMultiCalcFnExpHQ([FromBody] List<string> caNos)
        => await ExecAsync(async () => Ok(await calcFnExpService.ApproveMultiHQAsync(caNos, CurrentUser)));

    [HttpPost("calc-fn-exp-pm-dc/{caNo}/approve2-hq")]
    public async Task<IActionResult> Approve2CalcFnExpHQ(string caNo, [FromBody] CalcFnExpApprove2Req? req)
        => await ExecAsync(async () => Ok(await calcFnExpService.Approve2HQAsync(caNo, req?.FilePathFnExp, req?.FilePathPmtDC, CurrentUser)));

    [HttpPost("calc-fn-exp-pm-dc/{caNo}/approve2-dl")]
    public async Task<IActionResult> Approve2CalcFnExpDL(string caNo)
        => await ExecAsync(async () => Ok(await calcFnExpService.Approve2DLAsync(caNo, CurrentUser)));

    [HttpPost("calc-fn-exp-pm-dc/cancel-multi-hq")]
    public async Task<IActionResult> CancelMultiCalcFnExpHQ([FromBody] List<string> caNos)
        => await ExecAsync(async () => Ok(await calcFnExpService.CancelMultiHQAsync(caNos, CurrentUser)));

    [HttpDelete("calc-fn-exp-pm-dc/{caNo}")]
    public async Task<IActionResult> DeleteCalcFnExp(string caNo)
        => await ExecAsync(async () =>
        {
            await calcFnExpService.DeleteHQAsync(caNo, CurrentUser);
            return Ok(new { deleted = caNo });
        });

    [HttpGet("calc-fn-exp-pm-dc/export")]
    public async Task<IActionResult> ExportCalcFnExp([FromQuery] CalcFnExpPmDcSearchFilter filter)
        => File(await calcFnExpService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CalcFnExpPmDc_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. Car_DocReqTCGList — port 1:1 CarDocReqTCGListController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-doc-req-tcg")]
    public async Task<IActionResult> SearchCarDocReqTcg([FromQuery] CarDocReqTcgSearchFilter filter)
        => await ExecAsync(async () => Ok(await docReqTcgService.SearchAsync(filter)));

    [HttpGet("car-doc-req-tcg/seq")]
    public async Task<IActionResult> GetSeqCarDocReqTcg()
        => await ExecAsync(async () => Ok(new { drTcgListCode = await docReqTcgService.GetSeqAsync() }));

    [HttpGet("car-doc-req-tcg/{drTcgListCode}")]
    public async Task<IActionResult> GetCarDocReqTcg(string drTcgListCode)
        => await ExecAsync(async () =>
        {
            var e = await docReqTcgService.GetByCodeAsync(drTcgListCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Car_DocReqTCGList_CheckDB_DocReqNotFound", error = $"Không tìm thấy đề nghị '{drTcgListCode}'." });
            return Ok(e);
        });

    [HttpPost("car-doc-req-tcg")]
    public async Task<IActionResult> CreateCarDocReqTcg([FromBody] CarDocReqTcgCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await docReqTcgService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCarDocReqTcg), new { drTcgListCode = created.DRTCGListCode }, created);
        });

    [HttpPost("car-doc-req-tcg/{drTcgListCode}/details/{vin}/approve2")]
    public async Task<IActionResult> Approve2CarDocReqTcgDtl(string drTcgListCode, string vin)
        => await ExecAsync(async () => Ok(await docReqTcgService.Approve2DtlHQAsync(drTcgListCode, vin, CurrentUser)));

    [HttpPost("car-doc-req-tcg/delete-dtl")]
    public async Task<IActionResult> DeleteCarDocReqTcgDtl([FromBody] List<CarDocReqTcgDtlKey> items)
        => await ExecAsync(async () =>
        {
            await docReqTcgService.DeleteDtlDLAsync(items, CurrentUser);
            return Ok(new { deleted = items.Count });
        });

    [HttpGet("car-doc-req-tcg/export")]
    public async Task<IActionResult> ExportCarDocReqTcg([FromQuery] CarDocReqTcgSearchFilter filter)
        => File(await docReqTcgService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_DocReqTCGList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. Car_InvoiceList — port 1:1 CarInvoiceListController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-invoice-lists")]
    public async Task<IActionResult> SearchCarInvoiceLists([FromQuery] CarInvoiceListSearchFilter filter)
        => await ExecAsync(async () => Ok(await invoiceListService.SearchAsync(filter)));

    [HttpGet("car-invoice-lists/seq")]
    public async Task<IActionResult> GetSeqCarInvoiceList()
        => await ExecAsync(async () => Ok(new { invoiceListCode = await invoiceListService.GetSeqAsync() }));

    [HttpGet("car-invoice-lists/{invoiceListCode}")]
    public async Task<IActionResult> GetCarInvoiceList(string invoiceListCode)
        => await ExecAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(invoiceListCode))
                return BadRequest(new { errorCode = "ErridNDMSSales.CarInvoiceListGetHQByInvoiceListCode_InvoiceListCodeNullOrEmpty", error = "InvoiceListCode không được trống." });
            var e = await invoiceListService.GetByCodeAsync(invoiceListCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Car_InvoiceList_Get_HQ", error = $"Không tìm thấy bảng kê '{invoiceListCode}'." });
            return Ok(e);
        });

    [HttpPost("car-invoice-lists")]
    public async Task<IActionResult> CreateCarInvoiceList([FromBody] CarInvoiceListCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await invoiceListService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCarInvoiceList), new { invoiceListCode = created.InvoiceListCode }, created);
        });

    [HttpGet("car-invoice-lists/export")]
    public async Task<IActionResult> ExportCarInvoiceLists([FromQuery] CarInvoiceListSearchFilter filter)
        => File(await invoiceListService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_InvoiceList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("car-invoice-lists/template")]
    public IActionResult ExportTplCarInvoiceList()
        => File(invoiceListService.ExportTemplateExcel(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Car_InvoiceList_Template.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. Car_TestCar — port 1:1 CarTestCarController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-test-cars")]
    public async Task<IActionResult> SearchCarTestCars([FromQuery] CarTestCarSearchFilter filter)
        => await ExecAsync(async () => Ok(await testCarService.SearchAsync(filter)));

    [HttpGet("car-test-cars/seq")]
    public async Task<IActionResult> GetSeqCarTestCar()
        => await ExecAsync(async () => Ok(new { testCarCode = await testCarService.GetSeqAsync() }));

    [HttpGet("car-test-cars/{testCarCode}")]
    public async Task<IActionResult> GetCarTestCar(string testCarCode)
        => await ExecAsync(async () =>
        {
            var e = await testCarService.GetByCodeAsync(testCarCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", error = $"Không tìm thấy đề nghị xe lái thử '{testCarCode}'." });
            return Ok(e);
        });

    [HttpPost("car-test-cars")]
    public async Task<IActionResult> CreateCarTestCar([FromBody] CarTestCarCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await testCarService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCarTestCar), new { testCarCode = created.TestCarCode }, created);
        });

    [HttpPut("car-test-cars/{testCarCode}")]
    public async Task<IActionResult> UpdateCarTestCar(string testCarCode, [FromBody] CarTestCarUpdateReq req)
        => await ExecAsync(async () => Ok(await testCarService.UpdateDLAsync(testCarCode, req, CurrentUser)));

    [HttpDelete("car-test-cars/{testCarCode}")]
    public async Task<IActionResult> DeleteCarTestCar(string testCarCode)
        => await ExecAsync(async () =>
        {
            await testCarService.DeleteDLAsync(testCarCode, CurrentUser);
            return Ok(new { deleted = testCarCode });
        });

    [HttpPost("car-test-cars/{testCarCode}/approve-a")]
    public async Task<IActionResult> ApproveACarTestCar(string testCarCode)
        => await ExecAsync(async () => Ok(await testCarService.ApproveAHQAsync(testCarCode, CurrentUser)));

    [HttpPost("car-test-cars/{testCarCode}/approve-f")]
    public async Task<IActionResult> ApproveFCarTestCar(string testCarCode)
        => await ExecAsync(async () => Ok(await testCarService.ApproveFHQAsync(testCarCode, CurrentUser)));

    [HttpPost("car-test-cars/{testCarCode}/reject")]
    public async Task<IActionResult> RejectCarTestCar(string testCarCode)
        => await ExecAsync(async () => Ok(await testCarService.RejectHQAsync(testCarCode, CurrentUser)));

    [HttpPost("car-test-cars/{testCarCode}/reject-dtl")]
    public async Task<IActionResult> RejectDtlCarTestCar(string testCarCode, [FromBody] List<string> carIds)
        => await ExecAsync(async () => Ok(await testCarService.RejectDtlHQAsync(testCarCode, carIds, CurrentUser)));

    [HttpPost("car-test-cars/{testCarCode}/cancel-dtl")]
    public async Task<IActionResult> CancelDtlCarTestCar(string testCarCode, [FromBody] List<string> carIds)
        => await ExecAsync(async () => Ok(await testCarService.CancelDtlHQAsync(testCarCode, carIds, CurrentUser)));

    [HttpGet("car-test-cars/export")]
    public async Task<IActionResult> ExportCarTestCars([FromQuery] CarTestCarSearchFilter filter)
        => File(await testCarService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_TestCar_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. Car_TransportMinutes — port 1:1 CarTransportMinutesController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-transport-minutes")]
    public async Task<IActionResult> SearchCarTransportMinutes([FromQuery] CarTransportMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await transportMinutesService.SearchAsync(filter)));

    [HttpGet("car-transport-minutes/seq")]
    public async Task<IActionResult> GetSeqCarTransportMinutes()
        => await ExecAsync(async () => Ok(new { transportMinutesNo = await transportMinutesService.GetSeqAsync() }));

    [HttpGet("car-transport-minutes/{transportMinutesNo}")]
    public async Task<IActionResult> GetCarTransportMinutes(string transportMinutesNo)
        => await ExecAsync(async () =>
        {
            var e = await transportMinutesService.GetByNoAsync(transportMinutesNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", error = $"Không tìm thấy BBBG '{transportMinutesNo}'." });
            return Ok(e);
        });

    [HttpPost("car-transport-minutes")]
    public async Task<IActionResult> CreateCarTransportMinutes([FromBody] CarTransportMinutesCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await transportMinutesService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCarTransportMinutes), new { transportMinutesNo = created.TransportMinutesNo }, created);
        });

    [HttpPost("car-transport-minutes/{transportMinutesNo}/approve1-dl")]
    public async Task<IActionResult> Approve1DlTransportMinutes(string transportMinutesNo, [FromBody] TransportMinutesFileReq? req)
        => await ExecAsync(async () => Ok(await transportMinutesService.Approve1DLAsync(transportMinutesNo, req?.FilePath, CurrentUser)));

    [HttpPost("car-transport-minutes/{transportMinutesNo}/htc-appr1")]
    public async Task<IActionResult> HtcAppr1TransportMinutes(string transportMinutesNo)
        => await ExecAsync(async () => Ok(await transportMinutesService.HTCAppr1HQAsync(transportMinutesNo, CurrentUser)));

    [HttpPost("car-transport-minutes/{transportMinutesNo}/approve2-hq")]
    public async Task<IActionResult> Approve2HqTransportMinutes(string transportMinutesNo, [FromBody] TransportMinutesFileReq? req)
        => await ExecAsync(async () => Ok(await transportMinutesService.Approve2HQAsync(transportMinutesNo, req?.FilePath, CurrentUser)));

    [HttpPost("car-transport-minutes/{transportMinutesNo}/htc-appr-special")]
    public async Task<IActionResult> HtcApprSpecialTransportMinutes(string transportMinutesNo)
        => await ExecAsync(async () => Ok(await transportMinutesService.HTCApprSpecialHQAsync(transportMinutesNo, CurrentUser)));

    [HttpPost("car-transport-minutes/{transportMinutesNo}/htc-cancel")]
    public async Task<IActionResult> HtcCancelTransportMinutes(string transportMinutesNo)
        => await ExecAsync(async () => Ok(await transportMinutesService.HTCCancelHQAsync(transportMinutesNo, CurrentUser)));

    [HttpDelete("car-transport-minutes/{transportMinutesNo}")]
    public async Task<IActionResult> DeleteCarTransportMinutes(string transportMinutesNo)
        => await ExecAsync(async () =>
        {
            await transportMinutesService.DeleteDLAsync(transportMinutesNo, CurrentUser);
            return Ok(new { deleted = transportMinutesNo });
        });

    [HttpGet("car-transport-minutes/export")]
    public async Task<IActionResult> ExportCarTransportMinutes([FromQuery] CarTransportMinutesSearchFilter filter)
        => File(await transportMinutesService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_TransportMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. CarUpdPrice — port 1:1 CarUpdPriceController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-upd-price")]
    public async Task<IActionResult> SearchCarUpdPrice([FromQuery] CarUpdPriceSearchFilter filter)
        => await ExecAsync(async () => Ok(await updPriceService.SearchAsync(filter)));

    [HttpPost("car-upd-price")]
    public async Task<IActionResult> UpdateCarPriceHQ([FromBody] CarUpdPriceReq req)
        => await ExecAsync(async () => Ok(await updPriceService.UpdatePriceHQAsync(req, isUserFromSales: false, CurrentUser)));

    [HttpPost("car-upd-price/by-sales")]
    public async Task<IActionResult> UpdateCarPriceHQBySales([FromBody] CarUpdPriceReq req)
        => await ExecAsync(async () => Ok(await updPriceService.UpdatePriceHQAsync(req, isUserFromSales: true, CurrentUser)));

    [HttpPost("car-upd-price/import-batch")]
    public async Task<IActionResult> ImportBatchCarPriceHQ([FromBody] List<CarUpdPriceReq> items)
        => await ExecAsync(async () => Ok(await updPriceService.ImportBatchHQAsync(items, CurrentUser)));

    [HttpGet("car-upd-price/export")]
    public async Task<IActionResult> ExportCarUpdPrice([FromQuery] CarUpdPriceSearchFilter filter)
        => File(await updPriceService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CarUpdPrice_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("car-upd-price/template")]
    public IActionResult ExportTplCarUpdPrice()
        => File(updPriceService.ExportTemplateExcel(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "CarUpdPrice_Template.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 7. CarVINProfile — port 1:1 CarVINProfileController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-vin-profiles")]
    public async Task<IActionResult> SearchCarVinProfiles([FromQuery] CarVinProfileSearchFilter filter)
        => await ExecAsync(async () => Ok(await vinProfileService.SearchAsync(filter)));

    [HttpGet("car-vin-profiles/{vin}")]
    public async Task<IActionResult> GetCarVinProfile(string vin)
        => await ExecAsync(async () =>
        {
            var e = await vinProfileService.GetByVinAsync(vin);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_CarVINNotFound", error = $"Không tìm thấy VIN '{vin}'." });
            return Ok(e);
        });

    [HttpPost("car-vin-profiles/update-cabin")]
    public async Task<IActionResult> UpdateMultiCabinHQ([FromBody] List<CarVinProfileCabinItem> items)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdateMultiCabinHQAsync(items, CurrentUser)));

    [HttpPost("car-vin-profiles/upd-bill-no")]
    public async Task<IActionResult> UpdBillNoHQ([FromBody] CarVinProfileBillNoReq req)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdBillNoHQAsync(req, CurrentUser)));

    [HttpPost("car-vin-profiles/upd-inv-factory")]
    public async Task<IActionResult> UpdMultiInvFactoryHQ([FromBody] List<CarVinProfileInvFactoryItem> items)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdMultiInvFactoryHQAsync(items, CurrentUser)));

    [HttpPost("car-vin-profiles/upd-inv-transferred")]
    public async Task<IActionResult> UpdMultiInvTransferredHQ([FromBody] List<CarVinProfileInvTransferredItem> items)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdMultiInvTransferredHQAsync(items, CurrentUser)));

    [HttpPost("car-vin-profiles/upd-profile")]
    public async Task<IActionResult> UpdMultiProfileHQ([FromBody] List<CarVinProfileUpdateItem> items)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdMultiProfileHQAsync(items, CurrentUser)));

    [HttpPost("car-vin-profiles/update-date-start")]
    public async Task<IActionResult> UpdateDateStartHQ([FromBody] CarVinProfileDateStartReq req)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdateDateStartHQAsync(req, CurrentUser)));

    [HttpPost("car-vin-profiles/upd-flag-doc-req")]
    public async Task<IActionResult> UpdMultiFlagDocReqHQ([FromBody] List<CarVinProfileFlagDocReqItem> items)
        => await ExecAsync(async () => Ok(await vinProfileService.UpdMultiFlagDocReqHQAsync(items, CurrentUser)));

    [HttpGet("car-vin-profiles/export")]
    public async Task<IActionResult> ExportCarVinProfiles([FromQuery] CarVinProfileSearchFilter filter)
        => File(await vinProfileService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_VINProfile_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 8. Config_MapVINCarCarInput — port 1:1 ConfigMapVINCarCarInputController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("config-mapvin-car-input")]
    public async Task<IActionResult> SearchConfigMapVin([FromQuery] ConfigMapVinCarCarInputSearchFilter filter)
        => await ExecAsync(async () => Ok(await configMapVinService.SearchAsync(filter)));

    [HttpGet("config-mapvin-car-input/seq")]
    public async Task<IActionResult> GetSeqConfigMapVin()
        => await ExecAsync(async () => Ok(new { cfgATMVIpCode = await configMapVinService.GetSeqAsync() }));

    [HttpGet("config-mapvin-car-input/{cfgAtmvIpCode}/{modelCode}")]
    public async Task<IActionResult> GetConfigMapVin(string cfgAtmvIpCode, string modelCode)
        => await ExecAsync(async () =>
        {
            var e = await configMapVinService.GetByKeyAsync(cfgAtmvIpCode, modelCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Config_MapVINCarCarInput_CheckDB_CfgATMVIpCodeNotFound", error = $"Không tìm thấy cấu hình '{cfgAtmvIpCode} / {modelCode}'." });
            return Ok(e);
        });

    [HttpPost("config-mapvin-car-input")]
    public async Task<IActionResult> CreateConfigMapVin([FromBody] ConfigMapVinCarCarInputCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await configMapVinService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetConfigMapVin), new { cfgAtmvIpCode = created.CfgATMVIpCode, modelCode = created.ModelCode }, created);
        });

    [HttpPut("config-mapvin-car-input")]
    public async Task<IActionResult> UpdateConfigMapVin([FromBody] List<ConfigMapVinCarCarInputUpdateItem> items)
        => await ExecAsync(async () => Ok(await configMapVinService.UpdateAsync(items, CurrentUser)));

    [HttpGet("config-mapvin-car-input/export")]
    public async Task<IActionResult> ExportConfigMapVin([FromQuery] ConfigMapVinCarCarInputSearchFilter filter)
        => File(await configMapVinService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Config_MapVINCarCarInput_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public class CalcFnExpApprove2Req
{
    public string? FilePathFnExp { get; set; }
    public string? FilePathPmtDC { get; set; }
}

public class TransportMinutesFileReq
{
    public string? FilePath { get; set; }
}
