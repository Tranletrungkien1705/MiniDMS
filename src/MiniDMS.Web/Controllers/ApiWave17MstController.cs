using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 17 Turbo-A (27 controller danh mục Mst* tiếp theo theo alphabet).
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave17MstController(
    IMstCustomerBaseService customerBaseSvc,
    IMstCustomerTypeService customerTypeSvc,
    IMstDealerService dealerSvc,
    IMstDealerInventoryThresholdService thresholdSvc,
    IMstDealerSaleService dealerSaleSvc,
    IMstDealerSalesGroupTypeService salesGroupTypeSvc,
    IMstDealerSalesTypeService salesTypeSvc,
    IMstDealerTypeService dealerTypeSvc,
    IMstDealerZoneService dealerZoneSvc,
    IMstDelayTransportsService delaySvc,
    IMstDepartmentService deptSvc,
    IMstDevicePriceSpecService devPriceSvc,
    IMstDeviceTypeService devTypeSvc,
    IMstDeviceTypeSpecService devTypeSpecSvc,
    IMstDiscountService discountSvc,
    IMstDistrictService districtSvc,
    IMstDOATConditionService doatSvc,
    IMstEmailStaffWarningService emailWarnSvc,
    IMstFormBusinessSupportService formBizSvc,
    IMstInsuranceCompanyService insCompSvc,
    IMstInsuranceFeeService insFeeSvc,
    IMstInsuranceTypeService insTypeSvc,
    IMstInventoryCostService invCostSvc,
    IMstInvoiceIDService invIdSvc,
    IMstInvoiceSetupService invSetupSvc,
    IMstMaintainTaskService mtnTaskSvc,
    IMstMaintainTaskItemService mtnItemSvc) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. MstCustomerBase
    [HttpGet("mst-customer-bases")]
    public async Task<IActionResult> SearchCustomerBase([FromQuery] MstCustomerBaseFilter f) => await ExecAsync(async () => Ok(await customerBaseSvc.SearchAsync(f)));
    [HttpGet("mst-customer-bases/active")]
    public async Task<IActionResult> ActiveCustomerBase() => await ExecAsync(async () => Ok(await customerBaseSvc.GetAllActiveAsync()));
    [HttpGet("mst-customer-bases/{code}")]
    public async Task<IActionResult> GetCustomerBase(string code) => await ExecAsync(async () =>
    {
        var e = await customerBaseSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CustomerBase_CheckDB_CustomerBaseNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-customer-bases")]
    public async Task<IActionResult> CreateCustomerBase([FromBody] MstCustomerBaseCreateReq req) => await ExecAsync(async () => Ok(await customerBaseSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-customer-bases/{code}")]
    public async Task<IActionResult> UpdateCustomerBase(string code, [FromBody] MstCustomerBaseUpdateReq req) => await ExecAsync(async () => Ok(await customerBaseSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-customer-bases/{code}")]
    public async Task<IActionResult> DeleteCustomerBase(string code) => await ExecAsync(async () => { await customerBaseSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 2. MstCustomerType
    [HttpGet("mst-customer-types")]
    public async Task<IActionResult> SearchCustomerType([FromQuery] MstCustomerTypeFilter f) => await ExecAsync(async () => Ok(await customerTypeSvc.SearchAsync(f)));
    [HttpGet("mst-customer-types/active")]
    public async Task<IActionResult> ActiveCustomerType() => await ExecAsync(async () => Ok(await customerTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-customer-types/{code}")]
    public async Task<IActionResult> GetCustomerType(string code) => await ExecAsync(async () =>
    {
        var e = await customerTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_CustomerType_CheckDB_CustomerTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-customer-types")]
    public async Task<IActionResult> CreateCustomerType([FromBody] MstCustomerTypeCreateReq req) => await ExecAsync(async () => Ok(await customerTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-customer-types/{code}")]
    public async Task<IActionResult> UpdateCustomerType(string code, [FromBody] MstCustomerTypeUpdateReq req) => await ExecAsync(async () => Ok(await customerTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-customer-types/{code}")]
    public async Task<IActionResult> DeleteCustomerType(string code) => await ExecAsync(async () => { await customerTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 3. MstDealer
    [HttpGet("mst-dealers")]
    public async Task<IActionResult> SearchDealer([FromQuery] MstDealerFilter f) => await ExecAsync(async () => Ok(await dealerSvc.SearchAsync(f)));
    [HttpGet("mst-dealers/active")]
    public async Task<IActionResult> ActiveDealer() => await ExecAsync(async () => Ok(await dealerSvc.GetAllActiveAsync()));
    [HttpGet("mst-dealers/{code}")]
    public async Task<IActionResult> GetDealer(string code) => await ExecAsync(async () =>
    {
        var e = await dealerSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Dealer_CheckDB_DealerNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-dealers")]
    public async Task<IActionResult> CreateDealer([FromBody] MstDealerCreateReq req) => await ExecAsync(async () => Ok(await dealerSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealers/{code}")]
    public async Task<IActionResult> UpdateDealer(string code, [FromBody] MstDealerUpdateReq req) => await ExecAsync(async () => Ok(await dealerSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-dealers/{code}")]
    public async Task<IActionResult> DeleteDealer(string code) => await ExecAsync(async () => { await dealerSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 4. MstDealerInventoryThreshold
    [HttpGet("mst-dealer-inventory-thresholds")]
    public async Task<IActionResult> SearchThreshold([FromQuery] MstDealerInventoryThresholdFilter f) => await ExecAsync(async () => Ok(await thresholdSvc.SearchAsync(f)));
    [HttpGet("mst-dealer-inventory-thresholds/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> GetThreshold(string dealerCode, string modelCode) => await ExecAsync(async () =>
    {
        var e = await thresholdSvc.GetByCodeAsync(dealerCode, modelCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DealerInventoryThreshold_CheckDB_NotFound", error = $"Không tìm thấy '{dealerCode}/{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mst-dealer-inventory-thresholds")]
    public async Task<IActionResult> CreateThreshold([FromBody] MstDealerInventoryThresholdCreateReq req) => await ExecAsync(async () => Ok(await thresholdSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealer-inventory-thresholds/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> UpdateThreshold(string dealerCode, string modelCode, [FromBody] MstDealerInventoryThresholdUpdateReq req) => await ExecAsync(async () => Ok(await thresholdSvc.UpdateAsync(dealerCode, modelCode, req, CurrentUser)));
    [HttpDelete("mst-dealer-inventory-thresholds/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> DeleteThreshold(string dealerCode, string modelCode) => await ExecAsync(async () => { await thresholdSvc.DeleteAsync(dealerCode, modelCode); return Ok(new { deleted = $"{dealerCode}/{modelCode}" }); });

    // 5. MstDealerSale
    [HttpGet("mst-dealer-sales")]
    public async Task<IActionResult> SearchDealerSale([FromQuery] MstDealerSaleFilter f) => await ExecAsync(async () => Ok(await dealerSaleSvc.SearchAsync(f)));
    [HttpGet("mst-dealer-sales/active")]
    public async Task<IActionResult> ActiveDealerSale() => await ExecAsync(async () => Ok(await dealerSaleSvc.GetAllActiveAsync()));
    [HttpGet("mst-dealer-sales/{dealerCode}/{dealerSaleCode}")]
    public async Task<IActionResult> GetDealerSale(string dealerCode, string dealerSaleCode) => await ExecAsync(async () =>
    {
        var e = await dealerSaleSvc.GetByCodeAsync(dealerCode, dealerSaleCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DealerSale_CheckDB_DealerSaleNotFound", error = $"Không tìm thấy '{dealerCode}/{dealerSaleCode}'." }) : Ok(e);
    });
    [HttpPost("mst-dealer-sales")]
    public async Task<IActionResult> CreateDealerSale([FromBody] MstDealerSaleCreateReq req) => await ExecAsync(async () => Ok(await dealerSaleSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealer-sales/{dealerCode}/{dealerSaleCode}")]
    public async Task<IActionResult> UpdateDealerSale(string dealerCode, string dealerSaleCode, [FromBody] MstDealerSaleUpdateReq req) => await ExecAsync(async () => Ok(await dealerSaleSvc.UpdateAsync(dealerCode, dealerSaleCode, req, CurrentUser)));
    [HttpDelete("mst-dealer-sales/{dealerCode}/{dealerSaleCode}")]
    public async Task<IActionResult> DeleteDealerSale(string dealerCode, string dealerSaleCode) => await ExecAsync(async () => { await dealerSaleSvc.DeleteAsync(dealerCode, dealerSaleCode); return Ok(new { deleted = $"{dealerCode}/{dealerSaleCode}" }); });

    // 6. MstDealerSalesGroupType
    [HttpGet("mst-dealer-sales-group-types")]
    public async Task<IActionResult> SearchSalesGroupType([FromQuery] MstDealerSalesGroupTypeFilter f) => await ExecAsync(async () => Ok(await salesGroupTypeSvc.SearchAsync(f)));
    [HttpGet("mst-dealer-sales-group-types/active")]
    public async Task<IActionResult> ActiveSalesGroupType() => await ExecAsync(async () => Ok(await salesGroupTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-dealer-sales-group-types/{code}")]
    public async Task<IActionResult> GetSalesGroupType(string code) => await ExecAsync(async () =>
    {
        var e = await salesGroupTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DealerSalesGroupType_CheckDB_SalesGroupTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-dealer-sales-group-types")]
    public async Task<IActionResult> CreateSalesGroupType([FromBody] MstDealerSalesGroupTypeCreateReq req) => await ExecAsync(async () => Ok(await salesGroupTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealer-sales-group-types/{code}")]
    public async Task<IActionResult> UpdateSalesGroupType(string code, [FromBody] MstDealerSalesGroupTypeUpdateReq req) => await ExecAsync(async () => Ok(await salesGroupTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-dealer-sales-group-types/{code}")]
    public async Task<IActionResult> DeleteSalesGroupType(string code) => await ExecAsync(async () => { await salesGroupTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 7. MstDealerSalesType
    [HttpGet("mst-dealer-sales-types")]
    public async Task<IActionResult> SearchSalesType([FromQuery] MstDealerSalesTypeFilter f) => await ExecAsync(async () => Ok(await salesTypeSvc.SearchAsync(f)));
    [HttpGet("mst-dealer-sales-types/active")]
    public async Task<IActionResult> ActiveSalesType() => await ExecAsync(async () => Ok(await salesTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-dealer-sales-types/{code}")]
    public async Task<IActionResult> GetSalesType(string code) => await ExecAsync(async () =>
    {
        var e = await salesTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DealerSalesType_CheckDB_SalesTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-dealer-sales-types")]
    public async Task<IActionResult> CreateSalesType([FromBody] MstDealerSalesTypeCreateReq req) => await ExecAsync(async () => Ok(await salesTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealer-sales-types/{code}")]
    public async Task<IActionResult> UpdateSalesType(string code, [FromBody] MstDealerSalesTypeUpdateReq req) => await ExecAsync(async () => Ok(await salesTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-dealer-sales-types/{code}")]
    public async Task<IActionResult> DeleteSalesType(string code) => await ExecAsync(async () => { await salesTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 8. MstDealerType
    [HttpGet("mst-dealer-types")]
    public async Task<IActionResult> SearchDealerType([FromQuery] MstDealerTypeFilter f) => await ExecAsync(async () => Ok(await dealerTypeSvc.SearchAsync(f)));
    [HttpGet("mst-dealer-types/active")]
    public async Task<IActionResult> ActiveDealerType() => await ExecAsync(async () => Ok(await dealerTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-dealer-types/{code}")]
    public async Task<IActionResult> GetDealerType(string code) => await ExecAsync(async () =>
    {
        var e = await dealerTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DealerType_CheckDB_DealerTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-dealer-types")]
    public async Task<IActionResult> CreateDealerType([FromBody] MstDealerTypeCreateReq req) => await ExecAsync(async () => Ok(await dealerTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealer-types/{code}")]
    public async Task<IActionResult> UpdateDealerType(string code, [FromBody] MstDealerTypeUpdateReq req) => await ExecAsync(async () => Ok(await dealerTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-dealer-types/{code}")]
    public async Task<IActionResult> DeleteDealerType(string code) => await ExecAsync(async () => { await dealerTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 9. MstDealerZone
    [HttpGet("mst-dealer-zones")]
    public async Task<IActionResult> SearchDealerZone([FromQuery] MstDealerZoneFilter f) => await ExecAsync(async () => Ok(await dealerZoneSvc.SearchAsync(f)));
    [HttpGet("mst-dealer-zones/{dealerCode}/{zoneCode}")]
    public async Task<IActionResult> GetDealerZone(string dealerCode, string zoneCode) => await ExecAsync(async () =>
    {
        var e = await dealerZoneSvc.GetByCodeAsync(dealerCode, zoneCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DealerZone_CheckDB_DealerZoneNotFound", error = $"Không tìm thấy '{dealerCode}/{zoneCode}'." }) : Ok(e);
    });
    [HttpPost("mst-dealer-zones")]
    public async Task<IActionResult> CreateDealerZone([FromBody] MstDealerZoneCreateReq req) => await ExecAsync(async () => Ok(await dealerZoneSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-dealer-zones/{dealerCode}/{zoneCode}")]
    public async Task<IActionResult> UpdateDealerZone(string dealerCode, string zoneCode, [FromBody] MstDealerZoneUpdateReq req) => await ExecAsync(async () => Ok(await dealerZoneSvc.UpdateAsync(dealerCode, zoneCode, req, CurrentUser)));
    [HttpDelete("mst-dealer-zones/{dealerCode}/{zoneCode}")]
    public async Task<IActionResult> DeleteDealerZone(string dealerCode, string zoneCode) => await ExecAsync(async () => { await dealerZoneSvc.DeleteAsync(dealerCode, zoneCode); return Ok(new { deleted = $"{dealerCode}/{zoneCode}" }); });

    // 10. MstDelayTransports
    [HttpGet("mst-delay-transports")]
    public async Task<IActionResult> SearchDelay([FromQuery] MstDelayTransportsFilter f) => await ExecAsync(async () => Ok(await delaySvc.SearchAsync(f)));
    [HttpGet("mst-delay-transports/active")]
    public async Task<IActionResult> ActiveDelay() => await ExecAsync(async () => Ok(await delaySvc.GetAllActiveAsync()));
    [HttpGet("mst-delay-transports/{storageCode}/{dealerCode}")]
    public async Task<IActionResult> GetDelay(string storageCode, string dealerCode) => await ExecAsync(async () =>
    {
        var e = await delaySvc.GetByCodeAsync(storageCode, dealerCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DelayTransports_CheckDB_DelayTransportsNotFound", error = $"Không tìm thấy '{storageCode}/{dealerCode}'." }) : Ok(e);
    });
    [HttpPost("mst-delay-transports")]
    public async Task<IActionResult> CreateDelay([FromBody] MstDelayTransportsCreateReq req) => await ExecAsync(async () => Ok(await delaySvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-delay-transports/{storageCode}/{dealerCode}")]
    public async Task<IActionResult> UpdateDelay(string storageCode, string dealerCode, [FromBody] MstDelayTransportsUpdateReq req) => await ExecAsync(async () => Ok(await delaySvc.UpdateAsync(storageCode, dealerCode, req, CurrentUser)));
    [HttpDelete("mst-delay-transports/{storageCode}/{dealerCode}")]
    public async Task<IActionResult> DeleteDelay(string storageCode, string dealerCode) => await ExecAsync(async () => { await delaySvc.DeleteAsync(storageCode, dealerCode); return Ok(new { deleted = $"{storageCode}/{dealerCode}" }); });

    // 11. MstDepartment
    [HttpGet("mst-departments")]
    public async Task<IActionResult> SearchDept([FromQuery] MstDepartmentFilter f) => await ExecAsync(async () => Ok(await deptSvc.SearchAsync(f)));
    [HttpGet("mst-departments/active")]
    public async Task<IActionResult> ActiveDept() => await ExecAsync(async () => Ok(await deptSvc.GetAllActiveAsync()));
    [HttpGet("mst-departments/{code}")]
    public async Task<IActionResult> GetDept(string code) => await ExecAsync(async () =>
    {
        var e = await deptSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "BizidNDMSSalesCloud.Mst_Department_CheckDB_DepartmentNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-departments")]
    public async Task<IActionResult> CreateDept([FromBody] MstDepartmentCreateReq req) => await ExecAsync(async () => Ok(await deptSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-departments/{code}")]
    public async Task<IActionResult> UpdateDept(string code, [FromBody] MstDepartmentUpdateReq req) => await ExecAsync(async () => Ok(await deptSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-departments/{code}")]
    public async Task<IActionResult> DeleteDept(string code) => await ExecAsync(async () => { await deptSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 12. MstDevicePriceSpec
    [HttpGet("mst-device-price-specs")]
    public async Task<IActionResult> SearchDevPrice([FromQuery] MstDevicePriceSpecFilter f) => await ExecAsync(async () => Ok(await devPriceSvc.SearchAsync(f)));
    [HttpGet("mst-device-price-specs/all")]
    public async Task<IActionResult> AllDevPrice() => await ExecAsync(async () => Ok(await devPriceSvc.GetAllAsync()));
    [HttpGet("mst-device-price-specs/{deviceTypeCode}/{specCode}/{deviceCode}/{effectiveDate}")]
    public async Task<IActionResult> GetDevPrice(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate) => await ExecAsync(async () =>
    {
        var e = await devPriceSvc.GetByCodeAsync(deviceTypeCode, specCode, deviceCode, effectiveDate);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DevicePrice_Spec_CheckDB_DevicePrice_SpecNotFound", error = $"Không tìm thấy '{deviceTypeCode}/{specCode}/{deviceCode}/{effectiveDate}'." }) : Ok(e);
    });
    [HttpPost("mst-device-price-specs")]
    public async Task<IActionResult> CreateDevPrice([FromBody] MstDevicePriceSpecCreateReq req) => await ExecAsync(async () => Ok(await devPriceSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-device-price-specs/{deviceTypeCode}/{specCode}/{deviceCode}/{effectiveDate}")]
    public async Task<IActionResult> UpdateDevPrice(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate, [FromBody] MstDevicePriceSpecUpdateReq req) => await ExecAsync(async () => Ok(await devPriceSvc.UpdateAsync(deviceTypeCode, specCode, deviceCode, effectiveDate, req, CurrentUser)));
    [HttpDelete("mst-device-price-specs/{deviceTypeCode}/{specCode}/{deviceCode}/{effectiveDate}")]
    public async Task<IActionResult> DeleteDevPrice(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate) => await ExecAsync(async () => { await devPriceSvc.DeleteAsync(deviceTypeCode, specCode, deviceCode, effectiveDate); return Ok(new { deleted = $"{deviceTypeCode}/{specCode}/{deviceCode}/{effectiveDate}" }); });

    // 13. MstDeviceType
    [HttpGet("mst-device-types")]
    public async Task<IActionResult> SearchDevType([FromQuery] MstDeviceTypeFilter f) => await ExecAsync(async () => Ok(await devTypeSvc.SearchAsync(f)));
    [HttpGet("mst-device-types/all")]
    public async Task<IActionResult> AllDevType() => await ExecAsync(async () => Ok(await devTypeSvc.GetAllAsync()));
    [HttpGet("mst-device-types/{code}")]
    public async Task<IActionResult> GetDevType(string code) => await ExecAsync(async () =>
    {
        var e = await devTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DeviceType_CheckDB_DeviceTypeCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-device-types")]
    public async Task<IActionResult> CreateDevType([FromBody] MstDeviceTypeCreateReq req) => await ExecAsync(async () => Ok(await devTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-device-types/{code}")]
    public async Task<IActionResult> UpdateDevType(string code, [FromBody] MstDeviceTypeUpdateReq req) => await ExecAsync(async () => Ok(await devTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-device-types/{code}")]
    public async Task<IActionResult> DeleteDevType(string code) => await ExecAsync(async () => { await devTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 14. MstDeviceTypeSpec
    [HttpGet("mst-device-type-specs")]
    public async Task<IActionResult> SearchDevTypeSpec([FromQuery] MstDeviceTypeSpecFilter f) => await ExecAsync(async () => Ok(await devTypeSpecSvc.SearchAsync(f)));
    [HttpGet("mst-device-type-specs/all")]
    public async Task<IActionResult> AllDevTypeSpec() => await ExecAsync(async () => Ok(await devTypeSpecSvc.GetAllAsync()));
    [HttpGet("mst-device-type-specs/{deviceTypeCode}/{specCode}")]
    public async Task<IActionResult> GetDevTypeSpec(string deviceTypeCode, string specCode) => await ExecAsync(async () =>
    {
        var e = await devTypeSpecSvc.GetByCodeAsync(deviceTypeCode, specCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DeviceType_Spec_CheckDB_DeviceType_SpecNotFound", error = $"Không tìm thấy '{deviceTypeCode}/{specCode}'." }) : Ok(e);
    });
    [HttpPost("mst-device-type-specs")]
    public async Task<IActionResult> CreateDevTypeSpec([FromBody] MstDeviceTypeSpecCreateReq req) => await ExecAsync(async () => Ok(await devTypeSpecSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-device-type-specs/{deviceTypeCode}/{specCode}")]
    public async Task<IActionResult> UpdateDevTypeSpec(string deviceTypeCode, string specCode, [FromBody] MstDeviceTypeSpecUpdateReq req) => await ExecAsync(async () => Ok(await devTypeSpecSvc.UpdateAsync(deviceTypeCode, specCode, req, CurrentUser)));
    [HttpDelete("mst-device-type-specs/{deviceTypeCode}/{specCode}")]
    public async Task<IActionResult> DeleteDevTypeSpec(string deviceTypeCode, string specCode) => await ExecAsync(async () => { await devTypeSpecSvc.DeleteAsync(deviceTypeCode, specCode); return Ok(new { deleted = $"{deviceTypeCode}/{specCode}" }); });

    // 15. MstDiscount
    [HttpGet("mst-discounts")]
    public async Task<IActionResult> SearchDiscount([FromQuery] MstDiscountFilter f) => await ExecAsync(async () => Ok(await discountSvc.SearchAsync(f)));
    [HttpGet("mst-discounts/active")]
    public async Task<IActionResult> ActiveDiscount() => await ExecAsync(async () => Ok(await discountSvc.GetActiveAsync()));
    [HttpGet("mst-discounts/{effectiveDate}")]
    public async Task<IActionResult> GetDiscount(string effectiveDate) => await ExecAsync(async () =>
    {
        var e = await discountSvc.GetByCodeAsync(effectiveDate);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Discount_Get", error = $"Không tìm thấy '{effectiveDate}'." }) : Ok(e);
    });
    [HttpPost("mst-discounts")]
    public async Task<IActionResult> CreateDiscount([FromBody] MstDiscountCreateReq req) => await ExecAsync(async () => Ok(await discountSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-discounts/{effectiveDate}")]
    public async Task<IActionResult> UpdateDiscount(string effectiveDate, [FromBody] MstDiscountUpdateReq req) => await ExecAsync(async () => Ok(await discountSvc.UpdateAsync(effectiveDate, req, CurrentUser)));
    [HttpDelete("mst-discounts/{effectiveDate}")]
    public async Task<IActionResult> DeleteDiscount(string effectiveDate) => await ExecAsync(async () => { await discountSvc.DeleteAsync(effectiveDate); return Ok(new { deleted = effectiveDate }); });

    // 16. MstDistrict
    [HttpGet("mst-districts")]
    public async Task<IActionResult> SearchDistrict([FromQuery] MstDistrictFilter f) => await ExecAsync(async () => Ok(await districtSvc.SearchAsync(f)));
    [HttpGet("mst-districts/active")]
    public async Task<IActionResult> ActiveDistrict() => await ExecAsync(async () => Ok(await districtSvc.GetAllActiveAsync()));
    [HttpGet("mst-districts/by-province/{provinceCode}")]
    public async Task<IActionResult> DistrictByProvince(string provinceCode) => await ExecAsync(async () => Ok(await districtSvc.GetByProvinceCodeAsync(provinceCode)));
    [HttpGet("mst-districts/{districtCode}/{provinceCode}")]
    public async Task<IActionResult> GetDistrict(string districtCode, string provinceCode) => await ExecAsync(async () =>
    {
        var e = await districtSvc.GetByCodeAsync(districtCode, provinceCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_District_CheckDB_DistrictNotFound", error = $"Không tìm thấy '{districtCode}/{provinceCode}'." }) : Ok(e);
    });
    [HttpPost("mst-districts")]
    public async Task<IActionResult> CreateDistrict([FromBody] MstDistrictCreateReq req) => await ExecAsync(async () => Ok(await districtSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-districts/{districtCode}/{provinceCode}")]
    public async Task<IActionResult> UpdateDistrict(string districtCode, string provinceCode, [FromBody] MstDistrictUpdateReq req) => await ExecAsync(async () => Ok(await districtSvc.UpdateAsync(districtCode, provinceCode, req, CurrentUser)));
    [HttpDelete("mst-districts/{districtCode}/{provinceCode}")]
    public async Task<IActionResult> DeleteDistrict(string districtCode, string provinceCode) => await ExecAsync(async () => { await districtSvc.DeleteAsync(districtCode, provinceCode); return Ok(new { deleted = $"{districtCode}/{provinceCode}" }); });

    // 17. MstDOATCondition
    [HttpGet("mst-doat-conditions")]
    public async Task<IActionResult> SearchDoat([FromQuery] MstDOATConditionFilter f) => await ExecAsync(async () => Ok(await doatSvc.SearchAsync(f)));
    [HttpGet("mst-doat-conditions/seq")]
    public async Task<IActionResult> SeqDoat() => await ExecAsync(async () => Ok(new { seq = await doatSvc.GetSeqAsync() }));
    [HttpGet("mst-doat-conditions/{code}")]
    public async Task<IActionResult> GetDoat(string code) => await ExecAsync(async () =>
    {
        var e = await doatSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_DOATCondition_CheckDB_MstDOATConditionNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-doat-conditions")]
    public async Task<IActionResult> CreateDoat([FromBody] MstDOATConditionCreateReq req) => await ExecAsync(async () => Ok(await doatSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-doat-conditions/{code}")]
    public async Task<IActionResult> UpdateDoat(string code, [FromBody] MstDOATConditionUpdateReq req) => await ExecAsync(async () => Ok(await doatSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-doat-conditions/{code}")]
    public async Task<IActionResult> DeleteDoat(string code) => await ExecAsync(async () => { await doatSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 18. MstEmailStaffWarning
    [HttpGet("mst-email-staff-warnings")]
    public async Task<IActionResult> SearchEmailWarn([FromQuery] MstEmailStaffWarningFilter f) => await ExecAsync(async () => Ok(await emailWarnSvc.SearchAsync(f)));
    [HttpGet("mst-email-staff-warnings/{code}")]
    public async Task<IActionResult> GetEmailWarn(string code) => await ExecAsync(async () =>
    {
        var e = await emailWarnSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_EmailStaffWarning_CheckDB_NotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-email-staff-warnings")]
    public async Task<IActionResult> CreateEmailWarn([FromBody] MstEmailStaffWarningCreateReq req) => await ExecAsync(async () => Ok(await emailWarnSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-email-staff-warnings/{code}")]
    public async Task<IActionResult> UpdateEmailWarn(string code, [FromBody] MstEmailStaffWarningUpdateReq req) => await ExecAsync(async () => Ok(await emailWarnSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-email-staff-warnings/{code}")]
    public async Task<IActionResult> DeleteEmailWarn(string code) => await ExecAsync(async () => { await emailWarnSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 19. MstFormBusinessSupport
    [HttpGet("mst-form-business-supports")]
    public async Task<IActionResult> SearchFormBiz([FromQuery] MstFormBusinessSupportFilter f) => await ExecAsync(async () => Ok(await formBizSvc.SearchAsync(f)));
    [HttpGet("mst-form-business-supports/active")]
    public async Task<IActionResult> ActiveFormBiz() => await ExecAsync(async () => Ok(await formBizSvc.GetAllActiveAsync()));
    [HttpGet("mst-form-business-supports/{code}")]
    public async Task<IActionResult> GetFormBiz(string code) => await ExecAsync(async () =>
    {
        var e = await formBizSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_FormBusinessSupport_Get", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-form-business-supports")]
    public async Task<IActionResult> CreateFormBiz([FromBody] MstFormBusinessSupportCreateReq req) => await ExecAsync(async () => Ok(await formBizSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-form-business-supports/{code}")]
    public async Task<IActionResult> UpdateFormBiz(string code, [FromBody] MstFormBusinessSupportUpdateReq req) => await ExecAsync(async () => Ok(await formBizSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-form-business-supports/{code}")]
    public async Task<IActionResult> DeleteFormBiz(string code) => await ExecAsync(async () => { await formBizSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 20. MstInsuranceCompany
    [HttpGet("mst-insurance-companies")]
    public async Task<IActionResult> SearchInsComp([FromQuery] MstInsuranceCompanyFilter f) => await ExecAsync(async () => Ok(await insCompSvc.SearchAsync(f)));
    [HttpGet("mst-insurance-companies/active")]
    public async Task<IActionResult> ActiveInsComp() => await ExecAsync(async () => Ok(await insCompSvc.GetAllActiveAsync()));
    [HttpGet("mst-insurance-companies/{code}")]
    public async Task<IActionResult> GetInsComp(string code) => await ExecAsync(async () =>
    {
        var e = await insCompSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_InsuranceCompany_CheckDB_InsuranceCompanyNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-insurance-companies")]
    public async Task<IActionResult> CreateInsComp([FromBody] MstInsuranceCompanyCreateReq req) => await ExecAsync(async () => Ok(await insCompSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-insurance-companies/{code}")]
    public async Task<IActionResult> UpdateInsComp(string code, [FromBody] MstInsuranceCompanyUpdateReq req) => await ExecAsync(async () => Ok(await insCompSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-insurance-companies/{code}")]
    public async Task<IActionResult> DeleteInsComp(string code) => await ExecAsync(async () => { await insCompSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 21. MstInsuranceFee
    [HttpGet("mst-insurance-fees")]
    public async Task<IActionResult> SearchInsFee([FromQuery] MstInsuranceFeeFilter f) => await ExecAsync(async () => Ok(await insFeeSvc.SearchAsync(f)));
    [HttpGet("mst-insurance-fees/active")]
    public async Task<IActionResult> ActiveInsFee() => await ExecAsync(async () => Ok(await insFeeSvc.GetAllActiveAsync()));
    [HttpGet("mst-insurance-fees/{contractNo}")]
    public async Task<IActionResult> GetInsFee(string contractNo) => await ExecAsync(async () =>
    {
        var e = await insFeeSvc.GetByCodeAsync(contractNo);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_InsuranceFee_CheckDB_InsuranceFeeNotFound", error = $"Không tìm thấy '{contractNo}'." }) : Ok(e);
    });
    [HttpPost("mst-insurance-fees")]
    public async Task<IActionResult> CreateInsFee([FromBody] MstInsuranceFeeCreateReq req) => await ExecAsync(async () => Ok(await insFeeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-insurance-fees/{contractNo}")]
    public async Task<IActionResult> UpdateInsFee(string contractNo, [FromBody] MstInsuranceFeeUpdateReq req) => await ExecAsync(async () => Ok(await insFeeSvc.UpdateAsync(contractNo, req, CurrentUser)));
    [HttpDelete("mst-insurance-fees/{contractNo}")]
    public async Task<IActionResult> DeleteInsFee(string contractNo) => await ExecAsync(async () => { await insFeeSvc.DeleteAsync(contractNo); return Ok(new { deleted = contractNo }); });

    // 22. MstInsuranceType
    [HttpGet("mst-insurance-types")]
    public async Task<IActionResult> SearchInsType([FromQuery] MstInsuranceTypeFilter f) => await ExecAsync(async () => Ok(await insTypeSvc.SearchAsync(f)));
    [HttpGet("mst-insurance-types/active")]
    public async Task<IActionResult> ActiveInsType() => await ExecAsync(async () => Ok(await insTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-insurance-types/{insCompanyCode}/{insTypeCode}/{effectiveDate}")]
    public async Task<IActionResult> GetInsType(string insCompanyCode, string insTypeCode, string effectiveDate) => await ExecAsync(async () =>
    {
        var e = await insTypeSvc.GetByCodeAsync(insCompanyCode, insTypeCode, effectiveDate);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_InsuranceType_CheckDB_InsuranceTypeNotFound", error = $"Không tìm thấy '{insCompanyCode}/{insTypeCode}/{effectiveDate}'." }) : Ok(e);
    });
    [HttpPost("mst-insurance-types")]
    public async Task<IActionResult> CreateInsType([FromBody] MstInsuranceTypeCreateReq req) => await ExecAsync(async () => Ok(await insTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-insurance-types/{insCompanyCode}/{insTypeCode}/{effectiveDate}")]
    public async Task<IActionResult> UpdateInsType(string insCompanyCode, string insTypeCode, string effectiveDate, [FromBody] MstInsuranceTypeUpdateReq req) => await ExecAsync(async () => Ok(await insTypeSvc.UpdateAsync(insCompanyCode, insTypeCode, effectiveDate, req, CurrentUser)));
    [HttpDelete("mst-insurance-types/{insCompanyCode}/{insTypeCode}/{effectiveDate}")]
    public async Task<IActionResult> DeleteInsType(string insCompanyCode, string insTypeCode, string effectiveDate) => await ExecAsync(async () => { await insTypeSvc.DeleteAsync(insCompanyCode, insTypeCode, effectiveDate); return Ok(new { deleted = $"{insCompanyCode}/{insTypeCode}/{effectiveDate}" }); });

    // 23. MstInventoryCost
    [HttpGet("mst-inventory-costs")]
    public async Task<IActionResult> SearchInvCost([FromQuery] MstInventoryCostFilter f) => await ExecAsync(async () => Ok(await invCostSvc.SearchAsync(f)));
    [HttpGet("mst-inventory-costs/active")]
    public async Task<IActionResult> ActiveInvCost() => await ExecAsync(async () => Ok(await invCostSvc.GetAllActiveAsync()));
    [HttpGet("mst-inventory-costs/{costTypeCode}/{storageCode}")]
    public async Task<IActionResult> GetInvCost(string costTypeCode, string storageCode) => await ExecAsync(async () =>
    {
        var e = await invCostSvc.GetByKeyAsync(costTypeCode, storageCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_InventoryCost_CheckDB_StorageGlobalNotFound", error = $"Không tìm thấy '{costTypeCode}/{storageCode}'." }) : Ok(e);
    });
    [HttpPost("mst-inventory-costs")]
    public async Task<IActionResult> CreateInvCost([FromBody] MstInventoryCostCreateReq req) => await ExecAsync(async () => Ok(await invCostSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-inventory-costs/{costTypeCode}/{storageCode}")]
    public async Task<IActionResult> UpdateInvCost(string costTypeCode, string storageCode, [FromBody] MstInventoryCostUpdateReq req) => await ExecAsync(async () => Ok(await invCostSvc.UpdateAsync(costTypeCode, storageCode, req, CurrentUser)));
    [HttpDelete("mst-inventory-costs/{costTypeCode}/{storageCode}")]
    public async Task<IActionResult> DeleteInvCost(string costTypeCode, string storageCode) => await ExecAsync(async () => { await invCostSvc.DeleteAsync(costTypeCode, storageCode); return Ok(new { deleted = $"{costTypeCode}/{storageCode}" }); });

    // 24. MstInvoiceID
    [HttpGet("mst-invoice-ids")]
    public async Task<IActionResult> SearchInvId([FromQuery] MstInvoiceIDFilter f) => await ExecAsync(async () => Ok(await invIdSvc.SearchAsync(f)));
    [HttpGet("mst-invoice-ids/active")]
    public async Task<IActionResult> ActiveInvId([FromQuery] string? invoiceIDType = null) => await ExecAsync(async () => Ok(await invIdSvc.GetAllActiveAsync(invoiceIDType)));
    [HttpGet("mst-invoice-ids/{invoiceIDType}/{invoiceIDCode}")]
    public async Task<IActionResult> GetInvId(string invoiceIDType, string invoiceIDCode) => await ExecAsync(async () =>
    {
        var e = await invIdSvc.GetByCodeAsync(invoiceIDCode, invoiceIDType);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_InvoiceID_CheckDB_InvoiceIDNotFound", error = $"Không tìm thấy '{invoiceIDType}/{invoiceIDCode}'." }) : Ok(e);
    });
    [HttpPost("mst-invoice-ids")]
    public async Task<IActionResult> CreateInvId([FromBody] MstInvoiceIDCreateReq req) => await ExecAsync(async () => Ok(await invIdSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-invoice-ids/{invoiceIDType}/{invoiceIDCode}")]
    public async Task<IActionResult> UpdateInvId(string invoiceIDType, string invoiceIDCode, [FromBody] MstInvoiceIDUpdateReq req) => await ExecAsync(async () => Ok(await invIdSvc.UpdateAsync(invoiceIDCode, invoiceIDType, req, CurrentUser)));
    [HttpDelete("mst-invoice-ids/{invoiceIDType}/{invoiceIDCode}")]
    public async Task<IActionResult> DeleteInvId(string invoiceIDType, string invoiceIDCode) => await ExecAsync(async () => { await invIdSvc.DeleteAsync(invoiceIDCode, invoiceIDType); return Ok(new { deleted = $"{invoiceIDType}/{invoiceIDCode}" }); });

    // 25. MstInvoiceSetup
    [HttpGet("mst-invoice-setups")]
    public async Task<IActionResult> SearchInvSetup([FromQuery] MstInvoiceSetupFilter f) => await ExecAsync(async () => Ok(await invSetupSvc.SearchAsync(f)));
    [HttpGet("mst-invoice-setups/active")]
    public async Task<IActionResult> ActiveInvSetup() => await ExecAsync(async () => Ok(await invSetupSvc.GetAllActiveAsync()));
    [HttpGet("mst-invoice-setups/{modelCode}")]
    public async Task<IActionResult> GetInvSetup(string modelCode) => await ExecAsync(async () =>
    {
        var e = await invSetupSvc.GetByCodeAsync(modelCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_InvoiceSetup_CheckDB_ModelCodeNotFound", error = $"Không tìm thấy '{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mst-invoice-setups")]
    public async Task<IActionResult> CreateInvSetup([FromBody] MstInvoiceSetupCreateReq req) => await ExecAsync(async () => Ok(await invSetupSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-invoice-setups/{modelCode}")]
    public async Task<IActionResult> UpdateInvSetup(string modelCode, [FromBody] MstInvoiceSetupUpdateReq req) => await ExecAsync(async () => Ok(await invSetupSvc.UpdateAsync(modelCode, req, CurrentUser)));
    [HttpDelete("mst-invoice-setups/{modelCode}")]
    public async Task<IActionResult> DeleteInvSetup(string modelCode) => await ExecAsync(async () => { await invSetupSvc.DeleteAsync(modelCode); return Ok(new { deleted = modelCode }); });

    // 26. MstMaintainTask
    [HttpGet("mst-maintain-tasks")]
    public async Task<IActionResult> SearchMtnTask([FromQuery] MstMaintainTaskFilter f) => await ExecAsync(async () => Ok(await mtnTaskSvc.SearchAsync(f)));
    [HttpGet("mst-maintain-tasks/active")]
    public async Task<IActionResult> ActiveMtnTask() => await ExecAsync(async () => Ok(await mtnTaskSvc.GetAllActiveAsync()));
    [HttpGet("mst-maintain-tasks/{code}")]
    public async Task<IActionResult> GetMtnTask(string code) => await ExecAsync(async () =>
    {
        var e = await mtnTaskSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_MaintainTask_CheckDB_MtnTkNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-maintain-tasks")]
    public async Task<IActionResult> CreateMtnTask([FromBody] MstMaintainTaskCreateReq req) => await ExecAsync(async () => Ok(await mtnTaskSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-maintain-tasks/{code}")]
    public async Task<IActionResult> UpdateMtnTask(string code, [FromBody] MstMaintainTaskUpdateReq req) => await ExecAsync(async () => Ok(await mtnTaskSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-maintain-tasks/{code}")]
    public async Task<IActionResult> DeleteMtnTask(string code) => await ExecAsync(async () => { await mtnTaskSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 27. MstMaintainTaskItem
    [HttpGet("mst-maintain-task-items")]
    public async Task<IActionResult> SearchMtnItem([FromQuery] MstMaintainTaskItemFilter f) => await ExecAsync(async () => Ok(await mtnItemSvc.SearchAsync(f)));
    [HttpGet("mst-maintain-task-items/active")]
    public async Task<IActionResult> ActiveMtnItem() => await ExecAsync(async () => Ok(await mtnItemSvc.GetAllActiveAsync()));
    [HttpGet("mst-maintain-task-items/{mtnTkCode}/{mtnTkItemCode}")]
    public async Task<IActionResult> GetMtnItem(string mtnTkCode, string mtnTkItemCode) => await ExecAsync(async () =>
    {
        var e = await mtnItemSvc.GetByCodeAsync(mtnTkCode, mtnTkItemCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_MaintainTaskItem_CheckDB_MaintainTaskItemNotFound", error = $"Không tìm thấy '{mtnTkCode}/{mtnTkItemCode}'." }) : Ok(e);
    });
    [HttpPost("mst-maintain-task-items")]
    public async Task<IActionResult> CreateMtnItem([FromBody] MstMaintainTaskItemCreateReq req) => await ExecAsync(async () => Ok(await mtnItemSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-maintain-task-items/{mtnTkCode}/{mtnTkItemCode}")]
    public async Task<IActionResult> UpdateMtnItem(string mtnTkCode, string mtnTkItemCode, [FromBody] MstMaintainTaskItemUpdateReq req) => await ExecAsync(async () => Ok(await mtnItemSvc.UpdateAsync(mtnTkCode, mtnTkItemCode, req, CurrentUser)));
    [HttpDelete("mst-maintain-task-items/{mtnTkCode}/{mtnTkItemCode}")]
    public async Task<IActionResult> DeleteMtnItem(string mtnTkCode, string mtnTkItemCode) => await ExecAsync(async () => { await mtnItemSvc.DeleteAsync(mtnTkCode, mtnTkItemCode); return Ok(new { deleted = $"{mtnTkCode}/{mtnTkItemCode}" }); });

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
