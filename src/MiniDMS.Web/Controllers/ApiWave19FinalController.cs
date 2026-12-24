using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 19 FINAL-A (26 controller phi-Rpt* cuối cùng -> 100% non-Rpt* DONE).
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave19FinalController(
    IMstStorageAreaRateService storageAreaRateSvc,
    IMstStorageGlobalService storageGlobalSvc,
    IMstSysConfigInvoiceService sysConfigInvSvc,
    IMstTCGCarPriceService tcgPriceSvc,
    IMstTCGCarSalePriceService tcgSalePriceSvc,
    IMstTrainingService trainingSvc,
    IMstTrainingDtlService trainingDtlSvc,
    IMstTranspFeeService transpFeeSvc,
    IMstTransporterService transporterSvc,
    IMstTransporterCarService transporterCarSvc,
    IMstTransporterDriverService transporterDriverSvc,
    IMstUnitPriceAVNService upAvnSvc,
    IMstUnitPriceGPSService upGpsSvc,
    IMstUPAVMSpecService upAvmSpecSvc,
    IMstVINProductionYearActualService vinYearSvc,
    IMstWarrantyExpiresService warrantySvc,
    IMstWSPriceGroupService wsPriceGroupSvc,
    IMstWSPriceGroupProvinceService wsPriceGroupProvSvc,
    IMstZoneService zoneSvc,
    IMMSMstCarColorService mmsColorSvc,
    IMMSMstCarModelService mmsModelSvc,
    IMMSMstCarSpecService mmsSpecSvc,
    IMMSMstMnfPlOrderTypeService mmsOrdTypeSvc,
    ISysGroupService sysGroupSvc,
    ISysUserService sysUserSvc,
    IZTempMstProvinceService ztempProvSvc,
    IOrdSalesOrderStatusHqService ordStatusHqSvc,
    IMstLoaiThungService mstLoaiThungSvc) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. MstStorageAreaRate
    [HttpGet("mst-storage-area-rates")]
    public async Task<IActionResult> SearchStorageAreaRate([FromQuery] MstStorageAreaRateFilter f) => await ExecAsync(async () => Ok(await storageAreaRateSvc.SearchAsync(f)));
    [HttpGet("mst-storage-area-rates/active")]
    public async Task<IActionResult> ActiveStorageAreaRate() => await ExecAsync(async () => Ok(await storageAreaRateSvc.GetAllActiveAsync()));
    [HttpGet("mst-storage-area-rates/{storageCode}/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> GetStorageAreaRate(string storageCode, string modelCode, string specCode, string colorExtCode) => await ExecAsync(async () =>
    {
        var e = await storageAreaRateSvc.GetByCodeAsync(storageCode, modelCode, specCode, colorExtCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_StorageAreaRate_CheckDB_StorageRateNotFound", error = $"Không tìm thấy '{storageCode}/{modelCode}/{specCode}/{colorExtCode}'." }) : Ok(e);
    });
    [HttpPost("mst-storage-area-rates")]
    public async Task<IActionResult> CreateStorageAreaRate([FromBody] MstStorageAreaRateCreateReq req) => await ExecAsync(async () => Ok(await storageAreaRateSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-storage-area-rates/{storageCode}/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> UpdateStorageAreaRate(string storageCode, string modelCode, string specCode, string colorExtCode, [FromBody] MstStorageAreaRateUpdateReq req) => await ExecAsync(async () => Ok(await storageAreaRateSvc.UpdateAsync(storageCode, modelCode, specCode, colorExtCode, req, CurrentUser)));
    [HttpDelete("mst-storage-area-rates/{storageCode}/{modelCode}/{specCode}/{colorExtCode}")]
    public async Task<IActionResult> DeleteStorageAreaRate(string storageCode, string modelCode, string specCode, string colorExtCode) => await ExecAsync(async () => { await storageAreaRateSvc.DeleteAsync(storageCode, modelCode, specCode, colorExtCode); return Ok(new { deleted = $"{storageCode}/{modelCode}/{specCode}/{colorExtCode}" }); });

    // 2. MstStorageGlobal
    [HttpGet("mst-storage-globals")]
    public async Task<IActionResult> SearchStorageGlobal([FromQuery] MstStorageGlobalFilter f) => await ExecAsync(async () => Ok(await storageGlobalSvc.SearchAsync(f)));
    [HttpGet("mst-storage-globals/active")]
    public async Task<IActionResult> ActiveStorageGlobal() => await ExecAsync(async () => Ok(await storageGlobalSvc.GetAllActiveAsync()));
    [HttpGet("mst-storage-globals/{storageCode}/{modelCode}")]
    public async Task<IActionResult> GetStorageGlobal(string storageCode, string modelCode) => await ExecAsync(async () =>
    {
        var e = await storageGlobalSvc.GetByCodeAsync(storageCode, modelCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_StorageGlobal_CheckDB_StorageGlobalNotFound", error = $"Không tìm thấy '{storageCode}/{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mst-storage-globals")]
    public async Task<IActionResult> CreateStorageGlobal([FromBody] MstStorageGlobalCreateReq req) => await ExecAsync(async () => Ok(await storageGlobalSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-storage-globals/{storageCode}/{modelCode}")]
    public async Task<IActionResult> UpdateStorageGlobal(string storageCode, string modelCode, [FromBody] MstStorageGlobalUpdateReq req) => await ExecAsync(async () => Ok(await storageGlobalSvc.UpdateAsync(storageCode, modelCode, req, CurrentUser)));
    [HttpDelete("mst-storage-globals/{storageCode}/{modelCode}")]
    public async Task<IActionResult> DeleteStorageGlobal(string storageCode, string modelCode) => await ExecAsync(async () => { await storageGlobalSvc.DeleteAsync(storageCode, modelCode); return Ok(new { deleted = $"{storageCode}/{modelCode}" }); });

    // 3. MstSysConfigInvoice
    [HttpGet("mst-sys-config-invoices")]
    public async Task<IActionResult> SearchSysConfigInvoice([FromQuery] MstSysConfigInvoiceFilter f) => await ExecAsync(async () => Ok(await sysConfigInvSvc.SearchAsync(f)));
    [HttpGet("mst-sys-config-invoices/{dealerCode}")]
    public async Task<IActionResult> GetSysConfigInvoice(string dealerCode) => await ExecAsync(async () =>
    {
        var e = await sysConfigInvSvc.GetByDealerCodeAsync(dealerCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_SysConfigInvoice_CheckDB_DealerCodeNotFound", error = $"Không tìm thấy '{dealerCode}'." }) : Ok(e);
    });
    [HttpPost("mst-sys-config-invoices")]
    public async Task<IActionResult> CreateSysConfigInvoice([FromBody] MstSysConfigInvoiceCreateReq req) => await ExecAsync(async () => Ok(await sysConfigInvSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-sys-config-invoices/{dealerCode}")]
    public async Task<IActionResult> UpdateSysConfigInvoice(string dealerCode, [FromBody] MstSysConfigInvoiceUpdateReq req) => await ExecAsync(async () => Ok(await sysConfigInvSvc.UpdateAsync(dealerCode, req, CurrentUser)));
    [HttpDelete("mst-sys-config-invoices/{dealerCode}")]
    public async Task<IActionResult> DeleteSysConfigInvoice(string dealerCode) => await ExecAsync(async () => { await sysConfigInvSvc.DeleteAsync(dealerCode); return Ok(new { deleted = dealerCode }); });

    // 4. MstTCGCarPrice
    [HttpGet("mst-tcg-car-prices")]
    public async Task<IActionResult> SearchTcgCarPrice([FromQuery] MstTCGCarPriceFilter f) => await ExecAsync(async () => Ok(await tcgPriceSvc.SearchAsync(f)));
    [HttpGet("mst-tcg-car-prices/active")]
    public async Task<IActionResult> ActiveTcgCarPrice() => await ExecAsync(async () => Ok(await tcgPriceSvc.GetAllActiveAsync()));
    [HttpGet("mst-tcg-car-prices/{soType}/{specCode}/{effectiveDate}")]
    public async Task<IActionResult> GetTcgCarPrice(string soType, string specCode, string effectiveDate) => await ExecAsync(async () =>
    {
        var e = await tcgPriceSvc.GetByCodeAsync(soType, specCode, effectiveDate);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_TCGCarPrice_CheckDB_CarPriceNotFound", error = $"Không tìm thấy '{soType}/{specCode}/{effectiveDate}'." }) : Ok(e);
    });
    [HttpPost("mst-tcg-car-prices")]
    public async Task<IActionResult> CreateTcgCarPrice([FromBody] MstTCGCarPriceCreateReq req) => await ExecAsync(async () => Ok(await tcgPriceSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-tcg-car-prices/{soType}/{specCode}/{effectiveDate}")]
    public async Task<IActionResult> UpdateTcgCarPrice(string soType, string specCode, string effectiveDate, [FromBody] MstTCGCarPriceUpdateReq req) => await ExecAsync(async () => Ok(await tcgPriceSvc.UpdateAsync(soType, specCode, effectiveDate, req, CurrentUser)));
    [HttpDelete("mst-tcg-car-prices/{soType}/{specCode}/{effectiveDate}")]
    public async Task<IActionResult> DeleteTcgCarPrice(string soType, string specCode, string effectiveDate) => await ExecAsync(async () => { await tcgPriceSvc.DeleteAsync(soType, specCode, effectiveDate); return Ok(new { deleted = $"{soType}/{specCode}/{effectiveDate}" }); });

    // 5. MstTCGCarSalePrice
    [HttpGet("mst-tcg-car-sale-prices")]
    public async Task<IActionResult> SearchTcgCarSalePrice([FromQuery] MstTCGCarSalePriceFilter f) => await ExecAsync(async () => Ok(await tcgSalePriceSvc.SearchAsync(f)));
    [HttpGet("mst-tcg-car-sale-prices/active")]
    public async Task<IActionResult> ActiveTcgCarSalePrice() => await ExecAsync(async () => Ok(await tcgSalePriceSvc.GetAllActiveAsync()));
    [HttpGet("mst-tcg-car-sale-prices/{specCode}")]
    public async Task<IActionResult> GetTcgCarSalePrice(string specCode) => await ExecAsync(async () =>
    {
        var e = await tcgSalePriceSvc.GetByCodeAsync(specCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_TCGCarSalePrice_CheckDB_CarPriceNotFound", error = $"Không tìm thấy '{specCode}'." }) : Ok(e);
    });
    [HttpPost("mst-tcg-car-sale-prices")]
    public async Task<IActionResult> CreateTcgCarSalePrice([FromBody] MstTCGCarSalePriceCreateReq req) => await ExecAsync(async () => Ok(await tcgSalePriceSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-tcg-car-sale-prices/{specCode}")]
    public async Task<IActionResult> UpdateTcgCarSalePrice(string specCode, [FromBody] MstTCGCarSalePriceUpdateReq req) => await ExecAsync(async () => Ok(await tcgSalePriceSvc.UpdateAsync(specCode, req, CurrentUser)));
    [HttpDelete("mst-tcg-car-sale-prices/{specCode}")]
    public async Task<IActionResult> DeleteTcgCarSalePrice(string specCode) => await ExecAsync(async () => { await tcgSalePriceSvc.DeleteAsync(specCode); return Ok(new { deleted = specCode }); });

    // 6. MstTraining
    [HttpGet("mst-trainings")]
    public async Task<IActionResult> SearchTraining([FromQuery] MstTrainingFilter f) => await ExecAsync(async () => Ok(await trainingSvc.SearchAsync(f)));
    [HttpGet("mst-trainings/active")]
    public async Task<IActionResult> ActiveTraining() => await ExecAsync(async () => Ok(await trainingSvc.GetAllActiveAsync()));
    [HttpGet("mst-trainings/{trainingCode}")]
    public async Task<IActionResult> GetTraining(string trainingCode) => await ExecAsync(async () =>
    {
        var e = await trainingSvc.GetByCodeAsync(trainingCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.CommonAppData_MstTrainingNotFound", error = $"Không tìm thấy '{trainingCode}'." }) : Ok(e);
    });
    [HttpPost("mst-trainings")]
    public async Task<IActionResult> CreateTraining([FromBody] MstTrainingCreateReq req) => await ExecAsync(async () => Ok(await trainingSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-trainings/{trainingCode}")]
    public async Task<IActionResult> UpdateTraining(string trainingCode, [FromBody] MstTrainingUpdateReq req) => await ExecAsync(async () => Ok(await trainingSvc.UpdateAsync(trainingCode, req, CurrentUser)));
    [HttpDelete("mst-trainings/{trainingCode}")]
    public async Task<IActionResult> DeleteTraining(string trainingCode) => await ExecAsync(async () => { await trainingSvc.DeleteAsync(trainingCode); return Ok(new { deleted = trainingCode }); });

    // 7. MstTrainingDtl
    [HttpGet("mst-training-dtls")]
    public async Task<IActionResult> SearchTrainingDtl([FromQuery] MstTrainingDtlFilter f) => await ExecAsync(async () => Ok(await trainingDtlSvc.SearchAsync(f)));
    [HttpGet("mst-training-dtls/by-sm/{smHyundaiCode}")]
    public async Task<IActionResult> BySmTrainingDtl(string smHyundaiCode) => await ExecAsync(async () => Ok(await trainingDtlSvc.SearchBySMHyundaiCodeAsync(smHyundaiCode)));
    [HttpGet("mst-training-dtls/{trainingDtlCode}")]
    public async Task<IActionResult> GetTrainingDtl(string trainingDtlCode) => await ExecAsync(async () =>
    {
        var e = await trainingDtlSvc.GetByCodeAsync(trainingDtlCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.CommonAppData_MstTrainingDtlNotFound", error = $"Không tìm thấy '{trainingDtlCode}'." }) : Ok(e);
    });
    [HttpPost("mst-training-dtls")]
    public async Task<IActionResult> CreateTrainingDtl([FromBody] MstTrainingDtlCreateReq req) => await ExecAsync(async () => Ok(await trainingDtlSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-training-dtls/{trainingDtlCode}")]
    public async Task<IActionResult> UpdateTrainingDtl(string trainingDtlCode, [FromBody] MstTrainingDtlUpdateReq req) => await ExecAsync(async () => Ok(await trainingDtlSvc.UpdateAsync(trainingDtlCode, req, CurrentUser)));
    [HttpDelete("mst-training-dtls/{trainingDtlCode}")]
    public async Task<IActionResult> DeleteTrainingDtl(string trainingDtlCode) => await ExecAsync(async () => { await trainingDtlSvc.DeleteAsync(trainingDtlCode); return Ok(new { deleted = trainingDtlCode }); });

    // 8. MstTranspFee
    [HttpGet("mst-transp-fees")]
    public async Task<IActionResult> SearchTranspFee([FromQuery] MstTranspFeeFilter f) => await ExecAsync(async () => Ok(await transpFeeSvc.SearchAsync(f)));
    [HttpGet("mst-transp-fees/versions")]
    public async Task<IActionResult> TranspFeeVersions() => await ExecAsync(async () => Ok(await transpFeeSvc.GetTFVCodesAsync()));
    [HttpGet("mst-transp-fees/{tfvCode}")]
    public async Task<IActionResult> GetTranspFee(string tfvCode) => await ExecAsync(async () =>
    {
        var e = await transpFeeSvc.GetByTFVCodeAsync(tfvCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_TranspFeeVer_CheckDB_TFVCodeNotFound", error = $"Không tìm thấy '{tfvCode}'." }) : Ok(e);
    });
    [HttpPost("mst-transp-fees")]
    public async Task<IActionResult> CreateTranspFee([FromBody] MstTranspFeeCreateReq req) => await ExecAsync(async () => Ok(await transpFeeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-transp-fees/{tfvCode}")]
    public async Task<IActionResult> UpdateTranspFee(string tfvCode, [FromBody] MstTranspFeeUpdateReq req) => await ExecAsync(async () => Ok(await transpFeeSvc.UpdateAsync(tfvCode, req, CurrentUser)));
    [HttpDelete("mst-transp-fees/{tfvCode}")]
    public async Task<IActionResult> DeleteTranspFee(string tfvCode) => await ExecAsync(async () => { await transpFeeSvc.DeleteAsync(tfvCode); return Ok(new { deleted = tfvCode }); });

    // 9. MstTransporter
    [HttpGet("mst-transporters")]
    public async Task<IActionResult> SearchTransporter([FromQuery] MstTransporterFilter f) => await ExecAsync(async () => Ok(await transporterSvc.SearchAsync(f)));
    [HttpGet("mst-transporters/active")]
    public async Task<IActionResult> ActiveTransporter() => await ExecAsync(async () => Ok(await transporterSvc.GetAllActiveAsync()));
    [HttpGet("mst-transporters/{code}")]
    public async Task<IActionResult> GetTransporter(string code) => await ExecAsync(async () =>
    {
        var e = await transporterSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Transporter_CheckDB_TransporterCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-transporters")]
    public async Task<IActionResult> CreateTransporter([FromBody] MstTransporterCreateReq req) => await ExecAsync(async () => Ok(await transporterSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-transporters/{code}")]
    public async Task<IActionResult> UpdateTransporter(string code, [FromBody] MstTransporterUpdateReq req) => await ExecAsync(async () => Ok(await transporterSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-transporters/{code}")]
    public async Task<IActionResult> DeleteTransporter(string code) => await ExecAsync(async () => { await transporterSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 10. MstTransporterCar
    [HttpGet("mst-transporter-cars")]
    public async Task<IActionResult> SearchTransporterCar([FromQuery] MstTransporterCarFilter f) => await ExecAsync(async () => Ok(await transporterCarSvc.SearchAsync(f)));
    [HttpGet("mst-transporter-cars/active")]
    public async Task<IActionResult> ActiveTransporterCar() => await ExecAsync(async () => Ok(await transporterCarSvc.GetAllActiveAsync()));
    [HttpGet("mst-transporter-cars/by-transporter/{transporterCode}")]
    public async Task<IActionResult> ByTransporterCar(string transporterCode) => await ExecAsync(async () => Ok(await transporterCarSvc.GetByTransporterCodeAsync(transporterCode)));
    [HttpGet("mst-transporter-cars/{transporterCode}/{plateNo}")]
    public async Task<IActionResult> GetTransporterCar(string transporterCode, string plateNo) => await ExecAsync(async () =>
    {
        var e = await transporterCarSvc.GetByCodeAsync(transporterCode, plateNo);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_TransporterCar_CheckDB_TransporterCarNotFound", error = $"Không tìm thấy '{transporterCode}/{plateNo}'." }) : Ok(e);
    });
    [HttpPost("mst-transporter-cars")]
    public async Task<IActionResult> CreateTransporterCar([FromBody] MstTransporterCarCreateReq req) => await ExecAsync(async () => Ok(await transporterCarSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-transporter-cars/{transporterCode}/{plateNo}")]
    public async Task<IActionResult> UpdateTransporterCar(string transporterCode, string plateNo, [FromBody] MstTransporterCarUpdateReq req) => await ExecAsync(async () => Ok(await transporterCarSvc.UpdateAsync(transporterCode, plateNo, req, CurrentUser)));
    [HttpDelete("mst-transporter-cars/{transporterCode}/{plateNo}")]
    public async Task<IActionResult> DeleteTransporterCar(string transporterCode, string plateNo) => await ExecAsync(async () => { await transporterCarSvc.DeleteAsync(transporterCode, plateNo); return Ok(new { deleted = $"{transporterCode}/{plateNo}" }); });

    // 11. MstTransporterDriver
    [HttpGet("mst-transporter-drivers")]
    public async Task<IActionResult> SearchTransporterDriver([FromQuery] MstTransporterDriverFilter f) => await ExecAsync(async () => Ok(await transporterDriverSvc.SearchAsync(f)));
    [HttpGet("mst-transporter-drivers/active")]
    public async Task<IActionResult> ActiveTransporterDriver() => await ExecAsync(async () => Ok(await transporterDriverSvc.GetAllActiveAsync()));
    [HttpGet("mst-transporter-drivers/by-transporter/{transporterCode}")]
    public async Task<IActionResult> ByTransporterDriver(string transporterCode) => await ExecAsync(async () => Ok(await transporterDriverSvc.GetByTransporterCodeAsync(transporterCode)));
    [HttpGet("mst-transporter-drivers/{transporterCode}/{driverId}")]
    public async Task<IActionResult> GetTransporterDriver(string transporterCode, string driverId) => await ExecAsync(async () =>
    {
        var e = await transporterDriverSvc.GetByCodeAsync(transporterCode, driverId);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_TransporterDriver_CheckDB_TransporterDriverNotFound", error = $"Không tìm thấy '{transporterCode}/{driverId}'." }) : Ok(e);
    });
    [HttpPost("mst-transporter-drivers")]
    public async Task<IActionResult> CreateTransporterDriver([FromBody] MstTransporterDriverCreateReq req) => await ExecAsync(async () => Ok(await transporterDriverSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-transporter-drivers/{transporterCode}/{driverId}")]
    public async Task<IActionResult> UpdateTransporterDriver(string transporterCode, string driverId, [FromBody] MstTransporterDriverUpdateReq req) => await ExecAsync(async () => Ok(await transporterDriverSvc.UpdateAsync(transporterCode, driverId, req, CurrentUser)));
    [HttpDelete("mst-transporter-drivers/{transporterCode}/{driverId}")]
    public async Task<IActionResult> DeleteTransporterDriver(string transporterCode, string driverId) => await ExecAsync(async () => { await transporterDriverSvc.DeleteAsync(transporterCode, driverId); return Ok(new { deleted = $"{transporterCode}/{driverId}" }); });

    // 12. MstUnitPriceAVN
    [HttpGet("mst-unit-price-avns")]
    public async Task<IActionResult> SearchUnitPriceAvn([FromQuery] MstUnitPriceAVNFilter f) => await ExecAsync(async () => Ok(await upAvnSvc.SearchAsync(f)));
    [HttpGet("mst-unit-price-avns/active")]
    public async Task<IActionResult> ActiveUnitPriceAvn() => await ExecAsync(async () => Ok(await upAvnSvc.GetAllActiveAsync()));
    [HttpGet("mst-unit-price-avns/{avnCode}")]
    public async Task<IActionResult> GetUnitPriceAvn(string avnCode) => await ExecAsync(async () =>
    {
        var e = await upAvnSvc.GetByCodeAsync(avnCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_UnitPriceAVN_CheckDB_AVNNotFound", error = $"Không tìm thấy '{avnCode}'." }) : Ok(e);
    });
    [HttpPost("mst-unit-price-avns")]
    public async Task<IActionResult> CreateUnitPriceAvn([FromBody] MstUnitPriceAVNCreateReq req) => await ExecAsync(async () => Ok(await upAvnSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-unit-price-avns/{avnCode}")]
    public async Task<IActionResult> UpdateUnitPriceAvn(string avnCode, [FromBody] MstUnitPriceAVNUpdateReq req) => await ExecAsync(async () => Ok(await upAvnSvc.UpdateAsync(avnCode, req, CurrentUser)));
    [HttpDelete("mst-unit-price-avns/{avnCode}")]
    public async Task<IActionResult> DeleteUnitPriceAvn(string avnCode) => await ExecAsync(async () => { await upAvnSvc.DeleteAsync(avnCode); return Ok(new { deleted = avnCode }); });

    // 13. MstUnitPriceGPS
    [HttpGet("mst-unit-price-gps")]
    public async Task<IActionResult> SearchUnitPriceGps([FromQuery] MstUnitPriceGPSFilter f) => await ExecAsync(async () => Ok(await upGpsSvc.SearchAsync(f)));
    [HttpGet("mst-unit-price-gps/active")]
    public async Task<IActionResult> ActiveUnitPriceGps() => await ExecAsync(async () => Ok(await upGpsSvc.GetAllActiveAsync()));
    [HttpGet("mst-unit-price-gps/{contractNo}")]
    public async Task<IActionResult> GetUnitPriceGps(string contractNo) => await ExecAsync(async () =>
    {
        var e = await upGpsSvc.GetByCodeAsync(contractNo);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_UnitPriceGPS_CheckDB_UnitPriceGPSNotFound", error = $"Không tìm thấy '{contractNo}'." }) : Ok(e);
    });
    [HttpPost("mst-unit-price-gps")]
    public async Task<IActionResult> CreateUnitPriceGps([FromBody] MstUnitPriceGPSCreateReq req) => await ExecAsync(async () => Ok(await upGpsSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-unit-price-gps/{contractNo}")]
    public async Task<IActionResult> UpdateUnitPriceGps(string contractNo, [FromBody] MstUnitPriceGPSUpdateReq req) => await ExecAsync(async () => Ok(await upGpsSvc.UpdateAsync(contractNo, req, CurrentUser)));
    [HttpDelete("mst-unit-price-gps/{contractNo}")]
    public async Task<IActionResult> DeleteUnitPriceGps(string contractNo) => await ExecAsync(async () => { await upGpsSvc.DeleteAsync(contractNo); return Ok(new { deleted = contractNo }); });

    // 14. MstUPAVMSpec
    [HttpGet("mst-up-avm-specs")]
    public async Task<IActionResult> SearchUpAvmSpec([FromQuery] MstUPAVMSpecFilter f) => await ExecAsync(async () => Ok(await upAvmSpecSvc.SearchAsync(f)));
    [HttpGet("mst-up-avm-specs/active")]
    public async Task<IActionResult> ActiveUpAvmSpec() => await ExecAsync(async () => Ok(await upAvmSpecSvc.GetAllActiveAsync()));
    [HttpGet("mst-up-avm-specs/{avmCode}/{specCode}")]
    public async Task<IActionResult> GetUpAvmSpec(string avmCode, string specCode) => await ExecAsync(async () =>
    {
        var e = await upAvmSpecSvc.GetByCodeAsync(avmCode, specCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_UPAVMSpec_CheckDB_NotFound", error = $"Không tìm thấy '{avmCode}/{specCode}'." }) : Ok(e);
    });
    [HttpPost("mst-up-avm-specs")]
    public async Task<IActionResult> CreateUpAvmSpec([FromBody] MstUPAVMSpecCreateReq req) => await ExecAsync(async () => Ok(await upAvmSpecSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-up-avm-specs/{avmCode}/{specCode}")]
    public async Task<IActionResult> UpdateUpAvmSpec(string avmCode, string specCode, [FromBody] MstUPAVMSpecUpdateReq req) => await ExecAsync(async () => Ok(await upAvmSpecSvc.UpdateAsync(avmCode, specCode, req, CurrentUser)));
    [HttpDelete("mst-up-avm-specs/{avmCode}/{specCode}")]
    public async Task<IActionResult> DeleteUpAvmSpec(string avmCode, string specCode) => await ExecAsync(async () => { await upAvmSpecSvc.DeleteAsync(avmCode, specCode); return Ok(new { deleted = $"{avmCode}/{specCode}" }); });

    // 15. MstVINProductionYearActual
    [HttpGet("mst-vin-production-year-actuals")]
    public async Task<IActionResult> SearchVinProdYear([FromQuery] MstVINProductionYearActualFilter f) => await ExecAsync(async () => Ok(await vinYearSvc.SearchAsync(f)));
    [HttpGet("mst-vin-production-year-actuals/active")]
    public async Task<IActionResult> ActiveVinProdYear() => await ExecAsync(async () => Ok(await vinYearSvc.GetAllActiveAsync()));
    [HttpGet("mst-vin-production-year-actuals/{assemblyStatus}/{vinCharacters}")]
    public async Task<IActionResult> GetVinProdYear(string assemblyStatus, string vinCharacters) => await ExecAsync(async () =>
    {
        var e = await vinYearSvc.GetByCodeAsync(assemblyStatus, vinCharacters);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_VINProductionYear_Actual_CheckDB_VINProductionYearActualNotFound", error = $"Không tìm thấy '{assemblyStatus}/{vinCharacters}'." }) : Ok(e);
    });
    [HttpPost("mst-vin-production-year-actuals")]
    public async Task<IActionResult> CreateVinProdYear([FromBody] MstVINProductionYearActualCreateReq req) => await ExecAsync(async () => Ok(await vinYearSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-vin-production-year-actuals/{assemblyStatus}/{vinCharacters}")]
    public async Task<IActionResult> UpdateVinProdYear(string assemblyStatus, string vinCharacters, [FromBody] MstVINProductionYearActualUpdateReq req) => await ExecAsync(async () => Ok(await vinYearSvc.UpdateAsync(assemblyStatus, vinCharacters, req, CurrentUser)));
    [HttpDelete("mst-vin-production-year-actuals/{assemblyStatus}/{vinCharacters}")]
    public async Task<IActionResult> DeleteVinProdYear(string assemblyStatus, string vinCharacters) => await ExecAsync(async () => { await vinYearSvc.DeleteAsync(assemblyStatus, vinCharacters); return Ok(new { deleted = $"{assemblyStatus}/{vinCharacters}" }); });

    // 16. MstWarrantyExpires
    [HttpGet("mst-warranty-expires")]
    public async Task<IActionResult> SearchWarrantyExpires([FromQuery] MstWarrantyExpiresFilter f) => await ExecAsync(async () => Ok(await warrantySvc.SearchAsync(f)));
    [HttpGet("mst-warranty-expires/active")]
    public async Task<IActionResult> ActiveWarrantyExpires() => await ExecAsync(async () => Ok(await warrantySvc.GetAllActiveAsync()));
    [HttpGet("mst-warranty-expires/{modelCode}")]
    public async Task<IActionResult> GetWarrantyExpires(string modelCode) => await ExecAsync(async () =>
    {
        var e = await warrantySvc.GetByModelCodeAsync(modelCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_WarrantyExpires_CheckDB_ModelCodeNotFound", error = $"Không tìm thấy '{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mst-warranty-expires")]
    public async Task<IActionResult> CreateWarrantyExpires([FromBody] MstWarrantyExpiresCreateReq req) => await ExecAsync(async () => Ok(await warrantySvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-warranty-expires/{modelCode}")]
    public async Task<IActionResult> UpdateWarrantyExpires(string modelCode, [FromBody] MstWarrantyExpiresUpdateReq req) => await ExecAsync(async () => Ok(await warrantySvc.UpdateAsync(modelCode, req, CurrentUser)));
    [HttpDelete("mst-warranty-expires/{modelCode}")]
    public async Task<IActionResult> DeleteWarrantyExpires(string modelCode) => await ExecAsync(async () => { await warrantySvc.DeleteAsync(modelCode); return Ok(new { deleted = modelCode }); });

    // 17. MstWSPriceGroup
    [HttpGet("mst-ws-price-groups")]
    public async Task<IActionResult> SearchWsPriceGroup([FromQuery] MstWSPriceGroupFilter f) => await ExecAsync(async () => Ok(await wsPriceGroupSvc.SearchAsync(f)));
    [HttpGet("mst-ws-price-groups/active")]
    public async Task<IActionResult> ActiveWsPriceGroup() => await ExecAsync(async () => Ok(await wsPriceGroupSvc.GetAllActiveAsync()));
    [HttpGet("mst-ws-price-groups/{code}")]
    public async Task<IActionResult> GetWsPriceGroup(string code) => await ExecAsync(async () =>
    {
        var e = await wsPriceGroupSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_WSPriceGroup_CheckDB_WSPriceGroupCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-ws-price-groups")]
    public async Task<IActionResult> CreateWsPriceGroup([FromBody] MstWSPriceGroupCreateReq req) => await ExecAsync(async () => Ok(await wsPriceGroupSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-ws-price-groups/{code}")]
    public async Task<IActionResult> UpdateWsPriceGroup(string code, [FromBody] MstWSPriceGroupUpdateReq req) => await ExecAsync(async () => Ok(await wsPriceGroupSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-ws-price-groups/{code}")]
    public async Task<IActionResult> DeleteWsPriceGroup(string code) => await ExecAsync(async () => { await wsPriceGroupSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 18. MstWSPriceGroupProvince
    [HttpGet("mst-ws-price-group-provinces")]
    public async Task<IActionResult> SearchWsPriceGroupProv([FromQuery] MstWSPriceGroupProvinceFilter f) => await ExecAsync(async () => Ok(await wsPriceGroupProvSvc.SearchAsync(f)));
    [HttpGet("mst-ws-price-group-provinces/{wsPriceGroupCode}/{provinceCode}")]
    public async Task<IActionResult> GetWsPriceGroupProv(string wsPriceGroupCode, string provinceCode) => await ExecAsync(async () =>
    {
        var e = await wsPriceGroupProvSvc.GetByKeyAsync(wsPriceGroupCode, provinceCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_WSPriceGroupProvince_CheckDB_KeyNotFound", error = $"Không tìm thấy '{wsPriceGroupCode}/{provinceCode}'." }) : Ok(e);
    });
    [HttpPost("mst-ws-price-group-provinces")]
    public async Task<IActionResult> CreateWsPriceGroupProv([FromBody] MstWSPriceGroupProvinceCreateReq req) => await ExecAsync(async () => Ok(await wsPriceGroupProvSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-ws-price-group-provinces/{wsPriceGroupCode}/{provinceCode}")]
    public async Task<IActionResult> UpdateWsPriceGroupProv(string wsPriceGroupCode, string provinceCode, [FromBody] MstWSPriceGroupProvinceUpdateReq req) => await ExecAsync(async () => Ok(await wsPriceGroupProvSvc.UpdateAsync(wsPriceGroupCode, provinceCode, req, CurrentUser)));
    [HttpDelete("mst-ws-price-group-provinces/{wsPriceGroupCode}/{provinceCode}")]
    public async Task<IActionResult> DeleteWsPriceGroupProv(string wsPriceGroupCode, string provinceCode) => await ExecAsync(async () => { await wsPriceGroupProvSvc.DeleteAsync(wsPriceGroupCode, provinceCode); return Ok(new { deleted = $"{wsPriceGroupCode}/{provinceCode}" }); });

    // 19. MstZone
    [HttpGet("mst-zones")]
    public async Task<IActionResult> SearchZone([FromQuery] MstZoneFilter f) => await ExecAsync(async () => Ok(await zoneSvc.SearchAsync(f)));
    [HttpGet("mst-zones/active")]
    public async Task<IActionResult> ActiveZone() => await ExecAsync(async () => Ok(await zoneSvc.GetAllActiveAsync()));
    [HttpGet("mst-zones/{code}")]
    public async Task<IActionResult> GetZone(string code) => await ExecAsync(async () =>
    {
        var e = await zoneSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Zone_CheckDB_ZoneNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-zones")]
    public async Task<IActionResult> CreateZone([FromBody] MstZoneCreateReq req) => await ExecAsync(async () => Ok(await zoneSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-zones/{code}")]
    public async Task<IActionResult> UpdateZone(string code, [FromBody] MstZoneUpdateReq req) => await ExecAsync(async () => Ok(await zoneSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-zones/{code}")]
    public async Task<IActionResult> DeleteZone(string code) => await ExecAsync(async () => { await zoneSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 20. MMSMstCarColor
    [HttpGet("mms-mst-car-colors")]
    public async Task<IActionResult> SearchMmsColor([FromQuery] MMSMstCarColorFilter f) => await ExecAsync(async () => Ok(await mmsColorSvc.SearchAsync(f)));
    [HttpGet("mms-mst-car-colors/active")]
    public async Task<IActionResult> ActiveMmsColor() => await ExecAsync(async () => Ok(await mmsColorSvc.GetAllActiveAsync()));
    [HttpGet("mms-mst-car-colors/{modelCode}/{colorCode}")]
    public async Task<IActionResult> GetMmsColor(string modelCode, string colorCode) => await ExecAsync(async () =>
    {
        var e = await mmsColorSvc.GetByCodeAsync(modelCode, colorCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarColor_CheckDB_CarColorNotFound", error = $"Không tìm thấy '{modelCode}/{colorCode}'." }) : Ok(e);
    });
    [HttpPost("mms-mst-car-colors")]
    public async Task<IActionResult> CreateMmsColor([FromBody] MMSMstCarColorCreateReq req) => await ExecAsync(async () => Ok(await mmsColorSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mms-mst-car-colors/{modelCode}/{colorCode}")]
    public async Task<IActionResult> UpdateMmsColor(string modelCode, string colorCode, [FromBody] MMSMstCarColorUpdateReq req) => await ExecAsync(async () => Ok(await mmsColorSvc.UpdateAsync(modelCode, colorCode, req, CurrentUser)));
    [HttpDelete("mms-mst-car-colors/{modelCode}/{colorCode}")]
    public async Task<IActionResult> DeleteMmsColor(string modelCode, string colorCode) => await ExecAsync(async () => { await mmsColorSvc.DeleteAsync(modelCode, colorCode); return Ok(new { deleted = $"{modelCode}/{colorCode}" }); });

    // 21. MMSMstCarModel
    [HttpGet("mms-mst-car-models")]
    public async Task<IActionResult> SearchMmsModel([FromQuery] MMSMstCarModelFilter f) => await ExecAsync(async () => Ok(await mmsModelSvc.SearchAsync(f)));
    [HttpGet("mms-mst-car-models/active")]
    public async Task<IActionResult> ActiveMmsModel() => await ExecAsync(async () => Ok(await mmsModelSvc.GetAllActiveAsync()));
    [HttpGet("mms-mst-car-models/{modelCode}")]
    public async Task<IActionResult> GetMmsModel(string modelCode) => await ExecAsync(async () =>
    {
        var e = await mmsModelSvc.GetByCodeAsync(modelCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeNotFound", error = $"Không tìm thấy '{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mms-mst-car-models")]
    public async Task<IActionResult> CreateMmsModel([FromBody] MMSMstCarModelCreateReq req) => await ExecAsync(async () => Ok(await mmsModelSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mms-mst-car-models/{modelCode}")]
    public async Task<IActionResult> UpdateMmsModel(string modelCode, [FromBody] MMSMstCarModelUpdateReq req) => await ExecAsync(async () => Ok(await mmsModelSvc.UpdateAsync(modelCode, req, CurrentUser)));
    [HttpDelete("mms-mst-car-models/{modelCode}")]
    public async Task<IActionResult> DeleteMmsModel(string modelCode) => await ExecAsync(async () => { await mmsModelSvc.DeleteAsync(modelCode); return Ok(new { deleted = modelCode }); });

    // 22. MMSMstCarSpec
    [HttpGet("mms-mst-car-specs")]
    public async Task<IActionResult> SearchMmsSpec([FromQuery] MMSMstCarSpecFilter f) => await ExecAsync(async () => Ok(await mmsSpecSvc.SearchAsync(f)));
    [HttpGet("mms-mst-car-specs/active")]
    public async Task<IActionResult> ActiveMmsSpec() => await ExecAsync(async () => Ok(await mmsSpecSvc.GetAllActiveAsync()));
    [HttpGet("mms-mst-car-specs/{specCode}")]
    public async Task<IActionResult> GetMmsSpec(string specCode) => await ExecAsync(async () =>
    {
        var e = await mmsSpecSvc.GetByCodeAsync(specCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeNotFound", error = $"Không tìm thấy '{specCode}'." }) : Ok(e);
    });
    [HttpPost("mms-mst-car-specs")]
    public async Task<IActionResult> CreateMmsSpec([FromBody] MMSMstCarSpecCreateReq req) => await ExecAsync(async () => Ok(await mmsSpecSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mms-mst-car-specs/{specCode}")]
    public async Task<IActionResult> UpdateMmsSpec(string specCode, [FromBody] MMSMstCarSpecUpdateReq req) => await ExecAsync(async () => Ok(await mmsSpecSvc.UpdateAsync(specCode, req, CurrentUser)));
    [HttpDelete("mms-mst-car-specs/{specCode}")]
    public async Task<IActionResult> DeleteMmsSpec(string specCode) => await ExecAsync(async () => { await mmsSpecSvc.DeleteAsync(specCode); return Ok(new { deleted = specCode }); });

    // 23. MMSMstMnfPlOrderType
    [HttpGet("mms-mst-mnf-pl-order-types")]
    public async Task<IActionResult> SearchMmsOrdType([FromQuery] MMSMstMnfPlOrderTypeFilter f) => await ExecAsync(async () => Ok(await mmsOrdTypeSvc.SearchAsync(f)));
    [HttpGet("mms-mst-mnf-pl-order-types/active")]
    public async Task<IActionResult> ActiveMmsOrdType() => await ExecAsync(async () => Ok(await mmsOrdTypeSvc.GetAllActiveAsync()));
    [HttpGet("mms-mst-mnf-pl-order-types/{ordType}")]
    public async Task<IActionResult> GetMmsOrdType(string ordType) => await ExecAsync(async () =>
    {
        var e = await mmsOrdTypeSvc.GetByCodeAsync(ordType);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeNotFound", error = $"Không tìm thấy '{ordType}'." }) : Ok(e);
    });
    [HttpPost("mms-mst-mnf-pl-order-types")]
    public async Task<IActionResult> CreateMmsOrdType([FromBody] MMSMstMnfPlOrderTypeCreateReq req) => await ExecAsync(async () => Ok(await mmsOrdTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mms-mst-mnf-pl-order-types/{ordType}")]
    public async Task<IActionResult> UpdateMmsOrdType(string ordType, [FromBody] MMSMstMnfPlOrderTypeUpdateReq req) => await ExecAsync(async () => Ok(await mmsOrdTypeSvc.UpdateAsync(ordType, req, CurrentUser)));
    [HttpDelete("mms-mst-mnf-pl-order-types/{ordType}")]
    public async Task<IActionResult> DeleteMmsOrdType(string ordType) => await ExecAsync(async () => { await mmsOrdTypeSvc.DeleteAsync(ordType); return Ok(new { deleted = ordType }); });

    // 24. SysGroup
    [HttpGet("sys-groups")]
    public async Task<IActionResult> SearchSysGroup([FromQuery] SysGroupFilter f) => await ExecAsync(async () => Ok(await sysGroupSvc.SearchAsync(f)));
    [HttpGet("sys-groups/active")]
    public async Task<IActionResult> ActiveSysGroup() => await ExecAsync(async () => Ok(await sysGroupSvc.GetAllActiveAsync()));
    [HttpGet("sys-groups/export")]
    public async Task<IActionResult> ExportSysGroup([FromQuery] SysGroupFilter f)
        => File(await sysGroupSvc.ExportAsync(f), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sys_Group_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    [HttpGet("sys-groups/{groupCode}/objects")]
    public async Task<IActionResult> GetSysGroupObjects(string groupCode) => await ExecAsync(async () => Ok(await sysGroupSvc.GetMapSysObjectAsync(groupCode)));
    [HttpPost("sys-groups/{groupCode}/objects")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> SetSysGroupObjects(string groupCode, [FromBody] List<SysGroupAccessInput> accesses) => await ExecAsync(async () => Ok(await sysGroupSvc.SetGroupObjectsAsync(groupCode, accesses, CurrentUser)));
    [HttpGet("sys-groups/{groupCode}/users")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> GetSysGroupUsers(string groupCode) => await ExecAsync(async () => Ok(await sysGroupSvc.GetMapSysUserAsync(groupCode)));
    [HttpPost("sys-groups/{groupCode}/users")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> SetSysGroupUsers(string groupCode, [FromBody] List<SysGroupUserInput> users) => await ExecAsync(async () => Ok(await sysGroupSvc.SetGroupUsersAsync(groupCode, users, CurrentUser)));
    [HttpGet("sys-groups/{groupCode}")]
    public async Task<IActionResult> GetSysGroup(string groupCode) => await ExecAsync(async () =>
    {
        var e = await sysGroupSvc.GetByCodeAsync(groupCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Sys_Group_CheckDB_GroupCodeNotFound", error = $"Không tìm thấy '{groupCode}'." }) : Ok(e);
    });
    [HttpPost("sys-groups")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> CreateSysGroup([FromBody] SysGroupCreateReq req) => await ExecAsync(async () => Ok(await sysGroupSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("sys-groups/{groupCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> UpdateSysGroup(string groupCode, [FromBody] SysGroupUpdateReq req) => await ExecAsync(async () => Ok(await sysGroupSvc.UpdateAsync(groupCode, req, CurrentUser)));
    [HttpDelete("sys-groups/{groupCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> DeleteSysGroup(string groupCode) => await ExecAsync(async () => { await sysGroupSvc.DeleteAsync(groupCode); return Ok(new { deleted = groupCode }); });

    // 25. SysUser (UserPassword & VerificationCode bị [JsonIgnore] tuyệt đối)
    [HttpGet("sys-users")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> SearchSysUser([FromQuery] SysUserFilter f) => await ExecAsync(async () => Ok(await sysUserSvc.SearchAsync(f)));
    [HttpGet("sys-users/active")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> ActiveSysUser() => await ExecAsync(async () => Ok(await sysUserSvc.GetAllActiveAsync()));
    [HttpGet("sys-users/export")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> ExportSysUser([FromQuery] SysUserFilter f)
        => File(await sysUserSvc.ExportAsync(f), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sys_User_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    [HttpGet("sys-users/{userCode}/groups")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> GetSysUserGroups(string userCode) => await ExecAsync(async () => Ok(await sysUserSvc.GetGroupsByUserCodeAsync(userCode)));
    [HttpPut("sys-users/{userCode}/groups")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> SetSysUserGroups(string userCode, [FromBody] List<string> groupCodes) => await ExecAsync(async () => Ok(await sysUserSvc.SetUserGroupsAsync(userCode, groupCodes, CurrentUser)));
    [HttpGet("sys-users/{userCode}/objects")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> GetSysUserObjects(string userCode) => await ExecAsync(async () => Ok(await sysUserSvc.GetObjectsByUserCodeAsync(userCode)));
    [HttpGet("sys-users/{userCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> GetSysUser(string userCode) => await ExecAsync(async () =>
    {
        var e = await sysUserSvc.GetByUserCodeAsync(userCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Sys_User_CheckDB_UserCodeNotFound", error = $"Không tìm thấy '{userCode}'." }) : Ok(e);
    });
    [HttpPost("sys-users")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> CreateSysUser([FromBody] SysUserCreateReq req) => await ExecAsync(async () => Ok(await sysUserSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("sys-users/{userCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> UpdateSysUser(string userCode, [FromBody] SysUserUpdateReq req) => await ExecAsync(async () => Ok(await sysUserSvc.UpdateAsync(userCode, req, CurrentUser)));
    [HttpPost("sys-users/{userCode}/activate")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> ActivateSysUser(string userCode, [FromBody] SysUserActivateReq req, [FromServices] UserManager<ApplicationUser> userMgr, [FromServices] MiniDMS.Data.ITenantContext tenant) => await ExecAsync(async () =>
    {
        // Tài khoản tự đăng ký đang khóa và chưa có vai: duyệt là chọn vai rồi mở khóa.
        var active = (req?.FlagActive ?? "1") == "1";
        var target = await sysUserSvc.GetByUserCodeAsync(userCode);
        var login = target == null ? null : await userMgr.FindByEmailAsync(target.Email ?? target.UserCode);
        if (active && login?.LockoutEnd == DateTimeOffset.MaxValue && login.OrgId == tenant.OrgId)
        {
            var roles = await userMgr.GetRolesAsync(login);
            if (roles.Count == 0 || !string.IsNullOrWhiteSpace(req?.Role))
            {
                var role = MiniDMS.Data.DbSeeder.Roles.FirstOrDefault(r => r == req?.Role?.Trim());
                if (role == null) return BadRequest(new { errorCode = "ErridNDMSSales.Sys_User_Activate_RoleRequired", error = "Hãy chọn vai trò cho tài khoản trước khi duyệt." });
                await userMgr.RemoveFromRolesAsync(login, roles);
                await userMgr.AddToRoleAsync(login, role);
                var hq = !role.StartsWith("Dealer") && role != "Bank_User";
                await sysUserSvc.UpdateAsync(userCode, new SysUserUpdateReq { FlagHQ = hq ? "1" : "0", BizUserType = hq ? "MAIN.HQ" : "DEALER" }, CurrentUser);
            }
            await userMgr.SetLockoutEndDateAsync(login, null);
        }
        return Ok(await sysUserSvc.ActivateAsync(userCode, req?.FlagActive ?? "1", CurrentUser));
    });
    [HttpPost("sys-users/{userCode}/change-password")]
    public async Task<IActionResult> ChangePasswordSysUser(string userCode, [FromBody] SysUserChangePasswordReq req) => await ExecAsync(async () =>
    {
        // không phải quản trị thì chỉ đổi được mật khẩu của chính mình và phải nhập đúng mật khẩu cũ
        var self = string.Equals(User.FindFirst(MiniDMS.Data.TenantContext.UserCodeClaim)?.Value, userCode.Trim(), StringComparison.OrdinalIgnoreCase);
        if (!User.IsInRole("Admin") && !User.IsInRole("admin") && !User.IsInRole("HQ_Admin") && (!self || string.IsNullOrEmpty(req.OldPassword)))
            return StatusCode(403, new { errorCode = "ErridNDMSSales.Sys_User_ChangePassword_Forbidden", error = "Bạn chỉ đổi được mật khẩu của mình và phải nhập mật khẩu cũ. Hãy nhờ quản trị viên đặt lại." });
        await sysUserSvc.UpdateUserPasswordAsync(userCode, req, CurrentUser);
        return Ok(new { updated = userCode });
    });
    [HttpDelete("sys-users/{userCode}")]
    [Authorize(Policy = "HqAdmin")]
    public async Task<IActionResult> DeleteSysUser(string userCode) => await ExecAsync(async () => { await sysUserSvc.DeleteAsync(userCode); return Ok(new { deleted = userCode }); });

    // 26. ZTempMstProvince
    [HttpGet("ztemp-mst-provinces")]
    public async Task<IActionResult> SearchZTempProvince([FromQuery] ZTempMstProvinceFilter f) => await ExecAsync(async () => Ok(await ztempProvSvc.SearchAsync(f)));
    [HttpGet("ztemp-mst-provinces/active")]
    public async Task<IActionResult> ActiveZTempProvince() => await ExecAsync(async () => Ok(await ztempProvSvc.GetAllActiveAsync()));
    [HttpGet("ztemp-mst-provinces/{provinceCode}")]
    public async Task<IActionResult> GetZTempProvince(string provinceCode) => await ExecAsync(async () =>
    {
        var e = await ztempProvSvc.GetByCodeAsync(provinceCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Province_CheckDB_ProvinceNotFound", error = $"Không tìm thấy '{provinceCode}'." }) : Ok(e);
    });
    [HttpPost("ztemp-mst-provinces")]
    public async Task<IActionResult> CreateZTempProvince([FromBody] ZTempMstProvinceCreateReq req) => await ExecAsync(async () => Ok(await ztempProvSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("ztemp-mst-provinces/{provinceCode}")]
    public async Task<IActionResult> UpdateZTempProvince(string provinceCode, [FromBody] ZTempMstProvinceUpdateReq req) => await ExecAsync(async () => Ok(await ztempProvSvc.UpdateAsync(provinceCode, req, CurrentUser)));
    [HttpDelete("ztemp-mst-provinces/{provinceCode}")]
    public async Task<IActionResult> DeleteZTempProvince(string provinceCode) => await ExecAsync(async () => { await ztempProvSvc.DeleteAsync(provinceCode); return Ok(new { deleted = provinceCode }); });

    // 27. OrdSalesOrder.UpdateStatusHQ (FlagPmtDelayDone batch update trên Car_Car)
    [HttpPost("ord-sales-orders/update-status-hq")]
    public async Task<IActionResult> UpdateStatusHQ([FromBody] OrdSalesOrderUpdateStatusHqReq req) => await ExecAsync(async () => Ok(await ordStatusHqSvc.UpdateStatusHQAsync(req, CurrentUser)));

    // 28. MstLoaiThung (Mst_LoaiThung — MstLoaiThungController .cs)
    [HttpGet("mst-loai-thungs")]
    public async Task<IActionResult> SearchMstLoaiThung([FromQuery] MstLoaiThungFilter f) => await ExecAsync(async () => Ok(await mstLoaiThungSvc.SearchAsync(f)));
    [HttpGet("mst-loai-thungs/active")]
    public async Task<IActionResult> ActiveMstLoaiThung() => await ExecAsync(async () => Ok(await mstLoaiThungSvc.GetAllActiveAsync()));
    [HttpGet("mst-loai-thungs/{loaiThung}")]
    public async Task<IActionResult> GetMstLoaiThung(string loaiThung) => await ExecAsync(async () =>
    {
        var e = await mstLoaiThungSvc.GetByCodeAsync(loaiThung);
        return e == null ? NotFound(new { errorCode = "ErrHTC.CommonAppData_LoaiThungNotFound", error = $"Không tìm thấy '{loaiThung}'." }) : Ok(e);
    });
    [HttpPost("mst-loai-thungs")]
    public async Task<IActionResult> CreateMstLoaiThung([FromBody] MstLoaiThungCreateReq req) => await ExecAsync(async () => Ok(await mstLoaiThungSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-loai-thungs/{loaiThung}")]
    public async Task<IActionResult> UpdateMstLoaiThung(string loaiThung, [FromBody] MstLoaiThungUpdateReq req) => await ExecAsync(async () => Ok(await mstLoaiThungSvc.UpdateAsync(loaiThung, req, CurrentUser)));
    [HttpDelete("mst-loai-thungs/{loaiThung}")]
    public async Task<IActionResult> DeleteMstLoaiThung(string loaiThung) => await ExecAsync(async () => { await mstLoaiThungSvc.DeleteAsync(loaiThung); return Ok(new { deleted = loaiThung }); });

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public record SysUserActivateReq(string? FlagActive, string? Role = null);
