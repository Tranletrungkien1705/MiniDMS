using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 16 Turbo-A (22 controller danh mục Mst* tiếp theo theo alphabet).
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave16MstController(
    IMstAmplitudeApprOrdService ampService,
    IMstATMVNewSpecService atmvNewSpecService,
    IMstAVMService avmService,
    IMstAVMSpecService avmSpecService,
    IMstAVNService avnService,
    IMstCabinCertificateService cabinService,
    IMstCalendarService calendarService,
    IMstCarAllocationByAreaService allocService,
    IMstCarCancelTypeService cancelTypeService,
    IMstCarColorService colorService,
    IMstCarDriverTestService drvTestService,
    IMstCardTypeService cardTypeService,
    IMstCarInvoiceService carInvoiceService,
    IMstCarModelService carModelService,
    IMstCarOCNService carOcnService,
    IMstCarPriceService carPriceService,
    IMstCarSpecService carSpecService,
    IMstCarStdOptService carStdOptService,
    IMstContractUpdateTypeService ctrUpdTypeService,
    IMstCostTypeService costTypeService,
    IMstCtmRangeAgeService rangeAgeService,
    IMstCtrCancelTypeDtlService ctrCancelDtlService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. MstAmplitudeApprOrd
    [HttpGet("mst-amplitude-appr-ords")]
    public async Task<IActionResult> SearchAmp([FromQuery] MstAmplitudeApprOrdFilter f)
        => await ExecAsync(async () => Ok(await ampService.SearchAsync(f)));

    [HttpGet("mst-amplitude-appr-ords/active")]
    public async Task<IActionResult> GetActiveAmp()
        => await ExecAsync(async () => Ok(await ampService.GetAllActiveAsync()));

    [HttpGet("mst-amplitude-appr-ords/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> GetAmp(string dealerCode, string modelCode)
        => await ExecAsync(async () =>
        {
            var e = await ampService.GetByCodeAsync(dealerCode, modelCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_AmplitudeApprOrd_CheckDB_DealerCodeNotFound", error = $"Không tìm thấy '{dealerCode}/{modelCode}'." }) : Ok(e);
        });

    [HttpPost("mst-amplitude-appr-ords")]
    public async Task<IActionResult> CreateAmp([FromBody] MstAmplitudeApprOrdCreateReq req)
        => await ExecAsync(async () => Ok(await ampService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-amplitude-appr-ords/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> UpdateAmp(string dealerCode, string modelCode, [FromBody] MstAmplitudeApprOrdUpdateReq req)
        => await ExecAsync(async () => Ok(await ampService.UpdateAsync(dealerCode, modelCode, req, CurrentUser)));

    [HttpDelete("mst-amplitude-appr-ords/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> DeleteAmp(string dealerCode, string modelCode)
        => await ExecAsync(async () => { await ampService.DeleteAsync(dealerCode, modelCode); return Ok(new { deleted = $"{dealerCode}/{modelCode}" }); });

    // 2. MstATMVNewSpec
    [HttpGet("mst-atmv-new-specs")]
    public async Task<IActionResult> SearchAtmvNewSpec([FromQuery] MstATMVNewSpecFilter f)
        => await ExecAsync(async () => Ok(await atmvNewSpecService.SearchAsync(f)));

    [HttpGet("mst-atmv-new-specs/seq")]
    public async Task<IActionResult> GetAtmvNewSpecSeq()
        => await ExecAsync(async () => Ok(new { seq = await atmvNewSpecService.GetSeqAsync() }));

    [HttpGet("mst-atmv-new-specs/{code}")]
    public async Task<IActionResult> GetAtmvNewSpec(string code)
        => await ExecAsync(async () =>
        {
            var e = await atmvNewSpecService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_ATMV_NewSpec_CheckDB_ATMVNewSpecNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-atmv-new-specs")]
    public async Task<IActionResult> CreateAtmvNewSpec([FromBody] MstATMVNewSpecCreateReq req)
        => await ExecAsync(async () => Ok(await atmvNewSpecService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-atmv-new-specs/{code}")]
    public async Task<IActionResult> UpdateAtmvNewSpec(string code, [FromBody] MstATMVNewSpecUpdateReq req)
        => await ExecAsync(async () => Ok(await atmvNewSpecService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-atmv-new-specs/{code}")]
    public async Task<IActionResult> DeleteAtmvNewSpec(string code)
        => await ExecAsync(async () => { await atmvNewSpecService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 3. MstAVM
    [HttpGet("mst-avms")]
    public async Task<IActionResult> SearchAvm([FromQuery] MstAVMFilter f)
        => await ExecAsync(async () => Ok(await avmService.SearchAsync(f)));

    [HttpGet("mst-avms/active")]
    public async Task<IActionResult> GetActiveAvm()
        => await ExecAsync(async () => Ok(await avmService.GetAllActiveAsync()));

    [HttpGet("mst-avms/{code}")]
    public async Task<IActionResult> GetAvm(string code)
        => await ExecAsync(async () =>
        {
            var e = await avmService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_AVM_CheckDB_AVMCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-avms")]
    public async Task<IActionResult> CreateAvm([FromBody] MstAVMCreateReq req)
        => await ExecAsync(async () => Ok(await avmService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-avms/{code}")]
    public async Task<IActionResult> UpdateAvm(string code, [FromBody] MstAVMUpdateReq req)
        => await ExecAsync(async () => Ok(await avmService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-avms/{code}")]
    public async Task<IActionResult> DeleteAvm(string code)
        => await ExecAsync(async () => { await avmService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 4. MstAVMSpec
    [HttpGet("mst-avm-specs")]
    public async Task<IActionResult> SearchAvmSpec([FromQuery] MstAVMSpecFilter f)
        => await ExecAsync(async () => Ok(await avmSpecService.SearchAsync(f)));

    [HttpGet("mst-avm-specs/active")]
    public async Task<IActionResult> GetActiveAvmSpec()
        => await ExecAsync(async () => Ok(await avmSpecService.GetAllActiveAsync()));

    [HttpGet("mst-avm-specs/{avmCode}/{specCode}")]
    public async Task<IActionResult> GetAvmSpec(string avmCode, string specCode)
        => await ExecAsync(async () =>
        {
            var e = await avmSpecService.GetByKeyAsync(avmCode, specCode);
            return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_AVMSpec_CheckDB_NotFound", error = $"Không tìm thấy '{avmCode}/{specCode}'." }) : Ok(e);
        });

    [HttpPost("mst-avm-specs")]
    public async Task<IActionResult> CreateAvmSpec([FromBody] MstAVMSpecCreateReq req)
        => await ExecAsync(async () => Ok(await avmSpecService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-avm-specs/{avmCode}/{specCode}")]
    public async Task<IActionResult> UpdateAvmSpec(string avmCode, string specCode, [FromBody] MstAVMSpecUpdateReq req)
        => await ExecAsync(async () => Ok(await avmSpecService.UpdateAsync(avmCode, specCode, req, CurrentUser)));

    [HttpDelete("mst-avm-specs/{avmCode}/{specCode}")]
    public async Task<IActionResult> DeleteAvmSpec(string avmCode, string specCode)
        => await ExecAsync(async () => { await avmSpecService.DeleteAsync(avmCode, specCode); return Ok(new { deleted = $"{avmCode}/{specCode}" }); });

    // 5. MstAVN
    [HttpGet("mst-avns")]
    public async Task<IActionResult> SearchAvn([FromQuery] MstAVNFilter f)
        => await ExecAsync(async () => Ok(await avnService.SearchAsync(f)));

    [HttpGet("mst-avns/active")]
    public async Task<IActionResult> GetActiveAvn()
        => await ExecAsync(async () => Ok(await avnService.GetAllActiveAsync()));

    [HttpGet("mst-avns/{code}")]
    public async Task<IActionResult> GetAvn(string code)
        => await ExecAsync(async () =>
        {
            var e = await avnService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_AVN_CheckDB_AVNCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-avns")]
    public async Task<IActionResult> CreateAvn([FromBody] MstAVNCreateReq req)
        => await ExecAsync(async () => Ok(await avnService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-avns/{code}")]
    public async Task<IActionResult> UpdateAvn(string code, [FromBody] MstAVNUpdateReq req)
        => await ExecAsync(async () => Ok(await avnService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-avns/{code}")]
    public async Task<IActionResult> DeleteAvn(string code)
        => await ExecAsync(async () => { await avnService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 6. MstCabinCertificate
    [HttpGet("mst-cabin-certificates")]
    public async Task<IActionResult> SearchCabin([FromQuery] MstCabinCertificateFilter f)
        => await ExecAsync(async () => Ok(await cabinService.SearchAsync(f)));

    [HttpGet("mst-cabin-certificates/active")]
    public async Task<IActionResult> GetActiveCabin()
        => await ExecAsync(async () => Ok(await cabinService.GetAllActiveAsync()));

    [HttpGet("mst-cabin-certificates/{no}")]
    public async Task<IActionResult> GetCabin(string no)
        => await ExecAsync(async () =>
        {
            var e = await cabinService.GetByNoAsync(no);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CabinCertificate_CheckDB_CabinCertificateNoNotFound", error = $"Không tìm thấy '{no}'." }) : Ok(e);
        });

    [HttpPost("mst-cabin-certificates")]
    public async Task<IActionResult> CreateCabin([FromBody] MstCabinCertificateCreateReq req)
        => await ExecAsync(async () => Ok(await cabinService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-cabin-certificates/{no}")]
    public async Task<IActionResult> UpdateCabin(string no, [FromBody] MstCabinCertificateUpdateReq req)
        => await ExecAsync(async () => Ok(await cabinService.UpdateAsync(no, req, CurrentUser)));

    [HttpDelete("mst-cabin-certificates/{no}")]
    public async Task<IActionResult> DeleteCabin(string no)
        => await ExecAsync(async () => { await cabinService.DeleteAsync(no); return Ok(new { deleted = no }); });

    // 7. MstCalendar
    [HttpGet("mst-calendars")]
    public async Task<IActionResult> SearchCalendar([FromQuery] MstCalendarFilter f)
        => await ExecAsync(async () => Ok(await calendarService.SearchAsync(f)));

    [HttpGet("mst-calendars/{calendarType}/{date}")]
    public async Task<IActionResult> GetCalendar(string calendarType, string date)
        => await ExecAsync(async () =>
        {
            var e = await calendarService.GetByKeyAsync(calendarType, date);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Calendar_CheckDB_CalendarNotFound", error = $"Không tìm thấy '{calendarType}/{date}'." }) : Ok(e);
        });

    [HttpPost("mst-calendars")]
    public async Task<IActionResult> CreateCalendar([FromBody] MstCalendarCreateReq req)
        => await ExecAsync(async () => Ok(await calendarService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-calendars/{calendarType}/{date}")]
    public async Task<IActionResult> UpdateCalendar(string calendarType, string date, [FromBody] MstCalendarUpdateReq req)
        => await ExecAsync(async () => Ok(await calendarService.UpdateAsync(calendarType, date, req, CurrentUser)));

    [HttpDelete("mst-calendars/{calendarType}/{date}")]
    public async Task<IActionResult> DeleteCalendar(string calendarType, string date)
        => await ExecAsync(async () => { await calendarService.DeleteAsync(calendarType, date); return Ok(new { deleted = $"{calendarType}/{date}" }); });

    // 8. MstCarAllocationByArea
    [HttpGet("mst-car-allocations")]
    public async Task<IActionResult> SearchAlloc([FromQuery] MstCarAllocationByAreaFilter f)
        => await ExecAsync(async () => Ok(await allocService.SearchAsync(f)));

    [HttpGet("mst-car-allocations/active")]
    public async Task<IActionResult> GetActiveAlloc()
        => await ExecAsync(async () => Ok(await allocService.GetAllActiveAsync()));

    [HttpGet("mst-car-allocations/{modelCode}/{specCode}")]
    public async Task<IActionResult> GetAlloc(string modelCode, string specCode)
        => await ExecAsync(async () =>
        {
            var e = await allocService.GetByCodeAsync(modelCode, specCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarAllocationByArea_CheckDB_CarAllocationByAreaNotFound", error = $"Không tìm thấy '{modelCode}/{specCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-allocations")]
    public async Task<IActionResult> CreateAlloc([FromBody] MstCarAllocationByAreaCreateReq req)
        => await ExecAsync(async () => Ok(await allocService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-allocations/{modelCode}/{specCode}")]
    public async Task<IActionResult> UpdateAlloc(string modelCode, string specCode, [FromBody] MstCarAllocationByAreaUpdateReq req)
        => await ExecAsync(async () => Ok(await allocService.UpdateAsync(modelCode, specCode, req, CurrentUser)));

    [HttpDelete("mst-car-allocations/{modelCode}/{specCode}")]
    public async Task<IActionResult> DeleteAlloc(string modelCode, string specCode)
        => await ExecAsync(async () => { await allocService.DeleteAsync(modelCode, specCode); return Ok(new { deleted = $"{modelCode}/{specCode}" }); });

    // 9. MstCarCancelType
    [HttpGet("mst-car-cancel-types")]
    public async Task<IActionResult> SearchCancelType([FromQuery] MstCarCancelTypeFilter f)
        => await ExecAsync(async () => Ok(await cancelTypeService.SearchAsync(f)));

    [HttpGet("mst-car-cancel-types/active")]
    public async Task<IActionResult> GetActiveCancelType()
        => await ExecAsync(async () => Ok(await cancelTypeService.GetAllActiveAsync()));

    [HttpGet("mst-car-cancel-types/{code}")]
    public async Task<IActionResult> GetCancelType(string code)
        => await ExecAsync(async () =>
        {
            var e = await cancelTypeService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarCancelType_CheckDB_CarCancelTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-car-cancel-types")]
    public async Task<IActionResult> CreateCancelType([FromBody] MstCarCancelTypeCreateReq req)
        => await ExecAsync(async () => Ok(await cancelTypeService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-cancel-types/{code}")]
    public async Task<IActionResult> UpdateCancelType(string code, [FromBody] MstCarCancelTypeUpdateReq req)
        => await ExecAsync(async () => Ok(await cancelTypeService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-car-cancel-types/{code}")]
    public async Task<IActionResult> DeleteCancelType(string code)
        => await ExecAsync(async () => { await cancelTypeService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 10. MstCarColor
    [HttpGet("mst-car-colors")]
    public async Task<IActionResult> SearchCarColor([FromQuery] MstCarColorFilter f)
        => await ExecAsync(async () => Ok(await colorService.SearchAsync(f)));

    [HttpGet("mst-car-colors/active")]
    public async Task<IActionResult> GetActiveCarColor()
        => await ExecAsync(async () => Ok(await colorService.GetAllActiveAsync()));

    [HttpGet("mst-car-colors/{modelCode}/{colorCode}")]
    public async Task<IActionResult> GetCarColor(string modelCode, string colorCode)
        => await ExecAsync(async () =>
        {
            var e = await colorService.GetByCodeAsync(modelCode, colorCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarColor_CheckDB_CarColorNotFound", error = $"Không tìm thấy '{modelCode}/{colorCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-colors")]
    public async Task<IActionResult> CreateCarColor([FromBody] MstCarColorCreateReq req)
        => await ExecAsync(async () => Ok(await colorService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-colors/{modelCode}/{colorCode}")]
    public async Task<IActionResult> UpdateCarColor(string modelCode, string colorCode, [FromBody] MstCarColorUpdateReq req)
        => await ExecAsync(async () => Ok(await colorService.UpdateAsync(modelCode, colorCode, req, CurrentUser)));

    [HttpDelete("mst-car-colors/{modelCode}/{colorCode}")]
    public async Task<IActionResult> DeleteCarColor(string modelCode, string colorCode)
        => await ExecAsync(async () => { await colorService.DeleteAsync(modelCode, colorCode); return Ok(new { deleted = $"{modelCode}/{colorCode}" }); });

    // 11. MstCarDriverTest
    [HttpGet("mst-car-driver-tests")]
    public async Task<IActionResult> SearchDrvTest([FromQuery] MstCarDriverTestFilter f)
        => await ExecAsync(async () => Ok(await drvTestService.SearchAsync(f)));

    [HttpGet("mst-car-driver-tests/active")]
    public async Task<IActionResult> GetActiveDrvTest()
        => await ExecAsync(async () => Ok(await drvTestService.GetAllActiveAsync()));

    [HttpGet("mst-car-driver-tests/{plateNo}")]
    public async Task<IActionResult> GetDrvTest(string plateNo)
        => await ExecAsync(async () =>
        {
            var e = await drvTestService.GetByPlateAsync(plateNo);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarDriverTest_Update_PlateNoNotFound", error = $"Không tìm thấy '{plateNo}'." }) : Ok(e);
        });

    [HttpPost("mst-car-driver-tests")]
    public async Task<IActionResult> CreateDrvTest([FromBody] MstCarDriverTestCreateReq req)
        => await ExecAsync(async () => Ok(await drvTestService.CreateHQAsync(req, CurrentUser)));

    [HttpPut("mst-car-driver-tests/{plateNo}")]
    public async Task<IActionResult> UpdateDrvTest(string plateNo, [FromBody] MstCarDriverTestUpdateReq req)
        => await ExecAsync(async () => Ok(await drvTestService.UpdateHQAsync(plateNo, req, CurrentUser)));

    [HttpPost("mst-car-driver-tests/{plateNo}/accountant")]
    public async Task<IActionResult> UpdateDrvTestAccountant(string plateNo, [FromQuery] string? dateSupport1, [FromQuery] string? dateSupport2)
        => await ExecAsync(async () => Ok(await drvTestService.UpdateByAccountantHQAsync(plateNo, dateSupport1, dateSupport2, CurrentUser)));

    [HttpPost("mst-car-driver-tests/{plateNo}/marketing")]
    public async Task<IActionResult> UpdateDrvTestMarketing(string plateNo, [FromQuery] decimal? price, [FromQuery] decimal? amountSupport1, [FromQuery] decimal? amountSupport2, [FromQuery] string? claimNoSupport)
        => await ExecAsync(async () => Ok(await drvTestService.UpdateByMarketingHQAsync(plateNo, price, amountSupport1, amountSupport2, claimNoSupport, CurrentUser)));

    [HttpDelete("mst-car-driver-tests/{plateNo}")]
    public async Task<IActionResult> DeleteDrvTest(string plateNo)
        => await ExecAsync(async () => { await drvTestService.DeleteAsync(plateNo); return Ok(new { deleted = plateNo }); });

    // 12. MstCardType
    [HttpGet("mst-card-types")]
    public async Task<IActionResult> SearchCardType([FromQuery] MstCardTypeFilter f)
        => await ExecAsync(async () => Ok(await cardTypeService.SearchAsync(f)));

    [HttpGet("mst-card-types/active")]
    public async Task<IActionResult> GetActiveCardType()
        => await ExecAsync(async () => Ok(await cardTypeService.GetAllActiveAsync()));

    [HttpGet("mst-card-types/{code}")]
    public async Task<IActionResult> GetCardType(string code)
        => await ExecAsync(async () =>
        {
            var e = await cardTypeService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CardType_CheckDB_CardTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-card-types")]
    public async Task<IActionResult> CreateCardType([FromBody] MstCardTypeCreateReq req)
        => await ExecAsync(async () => Ok(await cardTypeService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-card-types/{code}")]
    public async Task<IActionResult> UpdateCardType(string code, [FromBody] MstCardTypeUpdateReq req)
        => await ExecAsync(async () => Ok(await cardTypeService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-card-types/{code}")]
    public async Task<IActionResult> DeleteCardType(string code)
        => await ExecAsync(async () => { await cardTypeService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 13. MstCarInvoice
    [HttpGet("mst-car-invoices")]
    public async Task<IActionResult> SearchCarInvoice([FromQuery] MstCarInvoiceFilter f)
        => await ExecAsync(async () => Ok(await carInvoiceService.SearchAsync(f)));

    [HttpGet("mst-car-invoices/active")]
    public async Task<IActionResult> GetActiveCarInvoice()
        => await ExecAsync(async () => Ok(await carInvoiceService.GetAllActiveAsync()));

    [HttpGet("mst-car-invoices/{specCode}")]
    public async Task<IActionResult> GetCarInvoice(string specCode)
        => await ExecAsync(async () =>
        {
            var e = await carInvoiceService.GetByCodeAsync(specCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarInvoice_CheckDB_CarInvoiceNotFound", error = $"Không tìm thấy '{specCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-invoices")]
    public async Task<IActionResult> CreateCarInvoice([FromBody] MstCarInvoiceCreateReq req)
        => await ExecAsync(async () => Ok(await carInvoiceService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-invoices/{specCode}")]
    public async Task<IActionResult> UpdateCarInvoice(string specCode, [FromBody] MstCarInvoiceUpdateReq req)
        => await ExecAsync(async () => Ok(await carInvoiceService.UpdateAsync(specCode, req, CurrentUser)));

    [HttpDelete("mst-car-invoices/{specCode}")]
    public async Task<IActionResult> DeleteCarInvoice(string specCode)
        => await ExecAsync(async () => { await carInvoiceService.DeleteAsync(specCode); return Ok(new { deleted = specCode }); });

    // 14. MstCarModel
    [HttpGet("mst-car-models")]
    public async Task<IActionResult> SearchCarModel([FromQuery] MstCarModelFilter f)
        => await ExecAsync(async () => Ok(await carModelService.SearchAsync(f)));

    [HttpGet("mst-car-models/active")]
    public async Task<IActionResult> GetActiveCarModel()
        => await ExecAsync(async () => Ok(await carModelService.GetAllActiveAsync()));

    [HttpGet("mst-car-models/{modelCode}")]
    public async Task<IActionResult> GetCarModel(string modelCode)
        => await ExecAsync(async () =>
        {
            var e = await carModelService.GetByCodeAsync(modelCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeNotFound", error = $"Không tìm thấy '{modelCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-models")]
    public async Task<IActionResult> CreateCarModel([FromBody] MstCarModelCreateReq req)
        => await ExecAsync(async () => Ok(await carModelService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-models/{modelCode}")]
    public async Task<IActionResult> UpdateCarModel(string modelCode, [FromBody] MstCarModelUpdateReq req)
        => await ExecAsync(async () => Ok(await carModelService.UpdateAsync(modelCode, req, CurrentUser)));

    [HttpDelete("mst-car-models/{modelCode}")]
    public async Task<IActionResult> DeleteCarModel(string modelCode)
        => await ExecAsync(async () => { await carModelService.DeleteAsync(modelCode); return Ok(new { deleted = modelCode }); });

    // 15. MstCarOCN
    [HttpGet("mst-car-ocns")]
    public async Task<IActionResult> SearchCarOcn([FromQuery] MstCarOCNFilter f)
        => await ExecAsync(async () => Ok(await carOcnService.SearchAsync(f)));

    [HttpGet("mst-car-ocns/active")]
    public async Task<IActionResult> GetActiveCarOcn()
        => await ExecAsync(async () => Ok(await carOcnService.GetAllActiveAsync()));

    [HttpGet("mst-car-ocns/{modelCode}/{ocnCode}")]
    public async Task<IActionResult> GetCarOcn(string modelCode, string ocnCode)
        => await ExecAsync(async () =>
        {
            var e = await carOcnService.GetByCodeAsync(modelCode, ocnCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarOCN_CheckDB_CarOCNNotFound", error = $"Không tìm thấy '{modelCode}/{ocnCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-ocns")]
    public async Task<IActionResult> CreateCarOcn([FromBody] MstCarOCNCreateReq req)
        => await ExecAsync(async () => Ok(await carOcnService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-ocns/{modelCode}/{ocnCode}")]
    public async Task<IActionResult> UpdateCarOcn(string modelCode, string ocnCode, [FromBody] MstCarOCNUpdateReq req)
        => await ExecAsync(async () => Ok(await carOcnService.UpdateAsync(modelCode, ocnCode, req, CurrentUser)));

    [HttpDelete("mst-car-ocns/{modelCode}/{ocnCode}")]
    public async Task<IActionResult> DeleteCarOcn(string modelCode, string ocnCode)
        => await ExecAsync(async () => { await carOcnService.DeleteAsync(modelCode, ocnCode); return Ok(new { deleted = $"{modelCode}/{ocnCode}" }); });

    // 16. MstCarPrice
    [HttpGet("mst-car-prices")]
    public async Task<IActionResult> SearchCarPrice([FromQuery] MstCarPriceFilter f)
        => await ExecAsync(async () => Ok(await carPriceService.SearchAsync(f)));

    [HttpGet("mst-car-prices/active")]
    public async Task<IActionResult> GetActiveCarPrice()
        => await ExecAsync(async () => Ok(await carPriceService.GetAllActiveAsync()));

    [HttpGet("mst-car-prices/{id:int}")]
    public async Task<IActionResult> GetCarPrice(int id)
        => await ExecAsync(async () =>
        {
            var e = await carPriceService.GetByIdAsync(id);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarPrice_CheckDB_CarPriceNotFound", error = $"Không tìm thấy bảng giá #{id}." }) : Ok(e);
        });

    [HttpPost("mst-car-prices")]
    public async Task<IActionResult> CreateCarPrice([FromBody] MstCarPriceCreateReq req)
        => await ExecAsync(async () => Ok(await carPriceService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-prices/{id:int}")]
    public async Task<IActionResult> UpdateCarPrice(int id, [FromBody] MstCarPriceUpdateReq req)
        => await ExecAsync(async () => Ok(await carPriceService.UpdateByIdAsync(id, req, CurrentUser)));

    [HttpDelete("mst-car-prices/{id:int}")]
    public async Task<IActionResult> DeleteCarPrice(int id)
        => await ExecAsync(async () => { await carPriceService.DeleteByIdAsync(id); return Ok(new { deleted = id }); });

    // 17. MstCarSpec
    [HttpGet("mst-car-specs")]
    public async Task<IActionResult> SearchCarSpec([FromQuery] MstCarSpecFilter f)
        => await ExecAsync(async () => Ok(await carSpecService.SearchAsync(f)));

    [HttpGet("mst-car-specs/active")]
    public async Task<IActionResult> GetActiveCarSpec()
        => await ExecAsync(async () => Ok(await carSpecService.GetAllActiveAsync()));

    [HttpGet("mst-car-specs/{specCode}")]
    public async Task<IActionResult> GetCarSpec(string specCode)
        => await ExecAsync(async () =>
        {
            var e = await carSpecService.GetByCodeAsync(specCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeNotFound", error = $"Không tìm thấy '{specCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-specs")]
    public async Task<IActionResult> CreateCarSpec([FromBody] MstCarSpecCreateReq req)
        => await ExecAsync(async () => Ok(await carSpecService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-specs/{specCode}")]
    public async Task<IActionResult> UpdateCarSpec(string specCode, [FromBody] MstCarSpecUpdateReq req)
        => await ExecAsync(async () => Ok(await carSpecService.UpdateAsync(specCode, req, CurrentUser)));

    [HttpDelete("mst-car-specs/{specCode}")]
    public async Task<IActionResult> DeleteCarSpec(string specCode)
        => await ExecAsync(async () => { await carSpecService.DeleteAsync(specCode); return Ok(new { deleted = specCode }); });

    // 18. MstCarStdOpt
    [HttpGet("mst-car-std-opts")]
    public async Task<IActionResult> SearchCarStdOpt([FromQuery] MstCarStdOptFilter f)
        => await ExecAsync(async () => Ok(await carStdOptService.SearchAsync(f)));

    [HttpGet("mst-car-std-opts/active")]
    public async Task<IActionResult> GetActiveCarStdOpt()
        => await ExecAsync(async () => Ok(await carStdOptService.GetAllActiveAsync()));

    [HttpGet("mst-car-std-opts/{modelCode}/{stdOptCode}/{gradeCode}")]
    public async Task<IActionResult> GetCarStdOpt(string modelCode, string stdOptCode, string gradeCode)
        => await ExecAsync(async () =>
        {
            var e = await carStdOptService.GetByCodeAsync(modelCode, stdOptCode, gradeCode);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarStdOpt_CheckDB_CarStdOptNotFound", error = $"Không tìm thấy '{modelCode}/{stdOptCode}/{gradeCode}'." }) : Ok(e);
        });

    [HttpPost("mst-car-std-opts")]
    public async Task<IActionResult> CreateCarStdOpt([FromBody] MstCarStdOptCreateReq req)
        => await ExecAsync(async () => Ok(await carStdOptService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-car-std-opts/{modelCode}/{stdOptCode}/{gradeCode}")]
    public async Task<IActionResult> UpdateCarStdOpt(string modelCode, string stdOptCode, string gradeCode, [FromBody] MstCarStdOptUpdateReq req)
        => await ExecAsync(async () => Ok(await carStdOptService.UpdateAsync(modelCode, stdOptCode, gradeCode, req, CurrentUser)));

    [HttpDelete("mst-car-std-opts/{modelCode}/{stdOptCode}/{gradeCode}")]
    public async Task<IActionResult> DeleteCarStdOpt(string modelCode, string stdOptCode, string gradeCode)
        => await ExecAsync(async () => { await carStdOptService.DeleteAsync(modelCode, stdOptCode, gradeCode); return Ok(new { deleted = $"{modelCode}/{stdOptCode}/{gradeCode}" }); });

    // 19. MstContractUpdateType
    [HttpGet("mst-contract-update-types")]
    public async Task<IActionResult> SearchCtrUpdType([FromQuery] MstContractUpdateTypeFilter f)
        => await ExecAsync(async () => Ok(await ctrUpdTypeService.SearchAsync(f)));

    [HttpGet("mst-contract-update-types/active")]
    public async Task<IActionResult> GetActiveCtrUpdType()
        => await ExecAsync(async () => Ok(await ctrUpdTypeService.GetAllActiveAsync()));

    [HttpGet("mst-contract-update-types/{code}")]
    public async Task<IActionResult> GetCtrUpdType(string code)
        => await ExecAsync(async () =>
        {
            var e = await ctrUpdTypeService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_ContractUpdateType_CheckDB_ContractUpdateTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-contract-update-types")]
    public async Task<IActionResult> CreateCtrUpdType([FromBody] MstContractUpdateTypeCreateReq req)
        => await ExecAsync(async () => Ok(await ctrUpdTypeService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-contract-update-types/{code}")]
    public async Task<IActionResult> UpdateCtrUpdType(string code, [FromBody] MstContractUpdateTypeUpdateReq req)
        => await ExecAsync(async () => Ok(await ctrUpdTypeService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-contract-update-types/{code}")]
    public async Task<IActionResult> DeleteCtrUpdType(string code)
        => await ExecAsync(async () => { await ctrUpdTypeService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 20. MstCostType
    [HttpGet("mst-cost-types")]
    public async Task<IActionResult> SearchCostType([FromQuery] MstCostTypeFilter f)
        => await ExecAsync(async () => Ok(await costTypeService.SearchAsync(f)));

    [HttpGet("mst-cost-types/active")]
    public async Task<IActionResult> GetActiveCostType()
        => await ExecAsync(async () => Ok(await costTypeService.GetAllActiveAsync()));

    [HttpGet("mst-cost-types/{code}")]
    public async Task<IActionResult> GetCostType(string code)
        => await ExecAsync(async () =>
        {
            var e = await costTypeService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CostType_CheckDB_CostTypeCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-cost-types")]
    public async Task<IActionResult> CreateCostType([FromBody] MstCostTypeCreateReq req)
        => await ExecAsync(async () => Ok(await costTypeService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-cost-types/{code}")]
    public async Task<IActionResult> UpdateCostType(string code, [FromBody] MstCostTypeUpdateReq req)
        => await ExecAsync(async () => Ok(await costTypeService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-cost-types/{code}")]
    public async Task<IActionResult> DeleteCostType(string code)
        => await ExecAsync(async () => { await costTypeService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 21. MstCtmRangeAge
    [HttpGet("mst-ctm-range-ages")]
    public async Task<IActionResult> SearchRangeAge([FromQuery] MstCtmRangeAgeFilter f)
        => await ExecAsync(async () => Ok(await rangeAgeService.SearchAsync(f)));

    [HttpGet("mst-ctm-range-ages/active")]
    public async Task<IActionResult> GetActiveRangeAge()
        => await ExecAsync(async () => Ok(await rangeAgeService.GetAllActiveAsync()));

    [HttpGet("mst-ctm-range-ages/{code}")]
    public async Task<IActionResult> GetRangeAge(string code)
        => await ExecAsync(async () =>
        {
            var e = await rangeAgeService.GetByCodeAsync(code);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CtmRangeAge_Get", error = $"Không tìm thấy '{code}'." }) : Ok(e);
        });

    [HttpPost("mst-ctm-range-ages")]
    public async Task<IActionResult> CreateRangeAge([FromBody] MstCtmRangeAgeCreateReq req)
        => await ExecAsync(async () => Ok(await rangeAgeService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-ctm-range-ages/{code}")]
    public async Task<IActionResult> UpdateRangeAge(string code, [FromBody] MstCtmRangeAgeUpdateReq req)
        => await ExecAsync(async () => Ok(await rangeAgeService.UpdateAsync(code, req, CurrentUser)));

    [HttpDelete("mst-ctm-range-ages/{code}")]
    public async Task<IActionResult> DeleteRangeAge(string code)
        => await ExecAsync(async () => { await rangeAgeService.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 22. MstCtrCancelTypeDtl
    [HttpGet("mst-ctr-cancel-type-dtls")]
    public async Task<IActionResult> SearchCtrCancelDtl([FromQuery] MstCtrCancelTypeDtlFilter f)
        => await ExecAsync(async () => Ok(await ctrCancelDtlService.SearchAsync(f)));

    [HttpGet("mst-ctr-cancel-type-dtls/active")]
    public async Task<IActionResult> GetActiveCtrCancelDtl()
        => await ExecAsync(async () => Ok(await ctrCancelDtlService.GetAllActiveAsync()));

    [HttpGet("mst-ctr-cancel-type-dtls/{no}")]
    public async Task<IActionResult> GetCtrCancelDtl(string no)
        => await ExecAsync(async () =>
        {
            var e = await ctrCancelDtlService.GetByNoAsync(no);
            return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CtrCancelTypeDtl_CheckDB_CtrCancelTypeDtlNotFound", error = $"Không tìm thấy '{no}'." }) : Ok(e);
        });

    [HttpPost("mst-ctr-cancel-type-dtls")]
    public async Task<IActionResult> CreateCtrCancelDtl([FromBody] MstCtrCancelTypeDtlCreateReq req)
        => await ExecAsync(async () => Ok(await ctrCancelDtlService.CreateAsync(req, CurrentUser)));

    [HttpPut("mst-ctr-cancel-type-dtls/{no}")]
    public async Task<IActionResult> UpdateCtrCancelDtl(string no, [FromBody] MstCtrCancelTypeDtlUpdateReq req)
        => await ExecAsync(async () => Ok(await ctrCancelDtlService.UpdateAsync(no, req, CurrentUser)));

    [HttpDelete("mst-ctr-cancel-type-dtls/{no}")]
    public async Task<IActionResult> DeleteCtrCancelDtl(string no)
        => await ExecAsync(async () => { await ctrCancelDtlService.DeleteAsync(no); return Ok(new { deleted = no }); });

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
