using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 18 Turbo-A (27 controller danh mục Mst* tiếp theo theo alphabet).
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave18MstController(
    IMstMapVINSupplyDistributionSumService mapVinSumSvc,
    IMstMarriageService marriageSvc,
    IMstMinInventoryService minInvSvc,
    IMstMngRateTonKhoBanHangService rateTkSvc,
    IMstOrgCKSService orgCksSvc,
    IMstParamPDIService paramPdiSvc,
    IMstPartService partSvc,
    IMstPaymentTermService pmTermSvc,
    IMstPaymentTypeService pmTypeSvc,
    IMstPlantService plantSvc,
    IMstPointRegisService pointRegisSvc,
    IMstPortService portSvc,
    IMstPortTypeService portTypeSvc,
    IMstPositionService positionSvc,
    IMstQualificationService qualSvc,
    IMstQuotaService quotaSvc,
    IMstRateApprOrderModelMaxService rateApprSvc,
    IMstRegistrationInfoService regInfoSvc,
    IMstReqInvoiceTypeService reqInvTypeSvc,
    IMstSalesManCertificateService smCertSvc,
    IMstSalesManTypeService smTypeSvc,
    IMstSalesManTypeCertificateService smTypeCertSvc,
    IMstSalesOrderTypeService soTypeSvc,
    IMstSalesPolicyService spSvc,
    IMstSettingRunJobService jobSvc,
    IMstSourceInvoiceService srcInvSvc,
    IMstStorageService storageSvc) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // 1. MstMapVINSupplyDistributionSum
    [HttpGet("mst-map-vin-supply-distribution-sums")]
    public async Task<IActionResult> SearchMapVinSum([FromQuery] MstMapVINSupplyDistributionSumFilter f) => await ExecAsync(async () => Ok(await mapVinSumSvc.SearchAsync(f)));
    [HttpGet("mst-map-vin-supply-distribution-sums/active")]
    public async Task<IActionResult> ActiveMapVinSum() => await ExecAsync(async () => Ok(await mapVinSumSvc.GetAllActiveAsync()));
    [HttpGet("mst-map-vin-supply-distribution-sums/{code}")]
    public async Task<IActionResult> GetMapVinSum(string code) => await ExecAsync(async () =>
    {
        var e = await mapVinSumSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_CheckDB_NotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-map-vin-supply-distribution-sums")]
    public async Task<IActionResult> CreateMapVinSum([FromBody] MstMapVINSupplyDistributionSumCreateReq req) => await ExecAsync(async () => Ok(await mapVinSumSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-map-vin-supply-distribution-sums/{code}")]
    public async Task<IActionResult> UpdateMapVinSum(string code, [FromBody] MstMapVINSupplyDistributionSumUpdateReq req) => await ExecAsync(async () => Ok(await mapVinSumSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-map-vin-supply-distribution-sums/{code}")]
    public async Task<IActionResult> DeleteMapVinSum(string code) => await ExecAsync(async () => { await mapVinSumSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 2. MstMarriage
    [HttpGet("mst-marriages")]
    public async Task<IActionResult> SearchMarriage([FromQuery] MstMarriageFilter f) => await ExecAsync(async () => Ok(await marriageSvc.SearchAsync(f)));
    [HttpGet("mst-marriages/active")]
    public async Task<IActionResult> ActiveMarriage() => await ExecAsync(async () => Ok(await marriageSvc.GetAllActiveAsync()));
    [HttpGet("mst-marriages/{code}")]
    public async Task<IActionResult> GetMarriage(string code) => await ExecAsync(async () =>
    {
        var e = await marriageSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Marriage_Get", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-marriages")]
    public async Task<IActionResult> CreateMarriage([FromBody] MstMarriageCreateReq req) => await ExecAsync(async () => Ok(await marriageSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-marriages/{code}")]
    public async Task<IActionResult> UpdateMarriage(string code, [FromBody] MstMarriageUpdateReq req) => await ExecAsync(async () => Ok(await marriageSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-marriages/{code}")]
    public async Task<IActionResult> DeleteMarriage(string code) => await ExecAsync(async () => { await marriageSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 3. MstMinInventory
    [HttpGet("mst-min-inventories")]
    public async Task<IActionResult> SearchMinInv([FromQuery] MstMinInventoryFilter f) => await ExecAsync(async () => Ok(await minInvSvc.SearchAsync(f)));
    [HttpGet("mst-min-inventories/active")]
    public async Task<IActionResult> ActiveMinInv() => await ExecAsync(async () => Ok(await minInvSvc.GetAllActiveAsync()));
    [HttpGet("mst-min-inventories/{modelCode}/{specCode}")]
    public async Task<IActionResult> GetMinInv(string modelCode, string specCode) => await ExecAsync(async () =>
    {
        var e = await minInvSvc.GetByCodeAsync(modelCode, specCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_MinInventory_CheckDB_MinInventoryNotFound", error = $"Không tìm thấy '{modelCode}/{specCode}'." }) : Ok(e);
    });
    [HttpPost("mst-min-inventories")]
    public async Task<IActionResult> CreateMinInv([FromBody] MstMinInventoryCreateReq req) => await ExecAsync(async () => Ok(await minInvSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-min-inventories/{modelCode}/{specCode}")]
    public async Task<IActionResult> UpdateMinInv(string modelCode, string specCode, [FromBody] MstMinInventoryUpdateReq req) => await ExecAsync(async () => Ok(await minInvSvc.UpdateAsync(modelCode, specCode, req, CurrentUser)));
    [HttpDelete("mst-min-inventories/{modelCode}/{specCode}")]
    public async Task<IActionResult> DeleteMinInv(string modelCode, string specCode) => await ExecAsync(async () => { await minInvSvc.DeleteAsync(modelCode, specCode); return Ok(new { deleted = $"{modelCode}/{specCode}" }); });

    // 4. MstMngRateTonKhoBanHang
    [HttpGet("mst-mng-rate-ton-kho-ban-hangs")]
    public async Task<IActionResult> SearchRateTk([FromQuery] MstMngRateTonKhoBanHangFilter f) => await ExecAsync(async () => Ok(await rateTkSvc.SearchAsync(f)));
    [HttpGet("mst-mng-rate-ton-kho-ban-hangs/active")]
    public async Task<IActionResult> ActiveRateTk() => await ExecAsync(async () => Ok(await rateTkSvc.GetAllActiveAsync()));
    [HttpGet("mst-mng-rate-ton-kho-ban-hangs/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> GetRateTk(string dealerCode, string modelCode) => await ExecAsync(async () =>
    {
        var e = await rateTkSvc.GetByCodeAsync(dealerCode, modelCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_MngRateTonKhoBanHang_CheckDB_DealerCodeNotFound", error = $"Không tìm thấy '{dealerCode}/{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mst-mng-rate-ton-kho-ban-hangs")]
    public async Task<IActionResult> CreateRateTk([FromBody] MstMngRateTonKhoBanHangCreateReq req) => await ExecAsync(async () => Ok(await rateTkSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-mng-rate-ton-kho-ban-hangs/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> UpdateRateTk(string dealerCode, string modelCode, [FromBody] MstMngRateTonKhoBanHangUpdateReq req) => await ExecAsync(async () => Ok(await rateTkSvc.UpdateAsync(dealerCode, modelCode, req, CurrentUser)));
    [HttpDelete("mst-mng-rate-ton-kho-ban-hangs/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> DeleteRateTk(string dealerCode, string modelCode) => await ExecAsync(async () => { await rateTkSvc.DeleteAsync(dealerCode, modelCode); return Ok(new { deleted = $"{dealerCode}/{modelCode}" }); });

    // 5. MstOrgCKS
    [HttpGet("mst-org-cks")]
    public async Task<IActionResult> SearchOrgCks([FromQuery] MstOrgCKSFilter f) => await ExecAsync(async () => Ok(await orgCksSvc.SearchAsync(f)));
    [HttpGet("mst-org-cks/{dealerCode}/{orgCKSNumber}")]
    public async Task<IActionResult> GetOrgCks(string dealerCode, string orgCKSNumber) => await ExecAsync(async () =>
    {
        var e = await orgCksSvc.GetByCodeAsync(dealerCode, orgCKSNumber);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_OrgCKS_CheckDB_OrgCKSNumberNotFound", error = $"Không tìm thấy '{dealerCode}/{orgCKSNumber}'." }) : Ok(e);
    });
    [HttpPost("mst-org-cks")]
    public async Task<IActionResult> CreateOrgCks([FromBody] MstOrgCKSCreateReq req) => await ExecAsync(async () => Ok(await orgCksSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-org-cks/{dealerCode}/{orgCKSNumber}")]
    public async Task<IActionResult> UpdateOrgCks(string dealerCode, string orgCKSNumber, [FromBody] MstOrgCKSUpdateReq req) => await ExecAsync(async () => Ok(await orgCksSvc.UpdateAsync(dealerCode, orgCKSNumber, req, CurrentUser)));
    [HttpPost("mst-org-cks/{dealerCode}/{orgCKSNumber}/approve")]
    public async Task<IActionResult> ApproveOrgCks(string dealerCode, string orgCKSNumber) => await ExecAsync(async () => Ok(await orgCksSvc.ApproveAsync(dealerCode, orgCKSNumber, CurrentUser)));
    [HttpPost("mst-org-cks/{dealerCode}/{orgCKSNumber}/cancel")]
    public async Task<IActionResult> CancelOrgCks(string dealerCode, string orgCKSNumber) => await ExecAsync(async () => Ok(await orgCksSvc.CancelAsync(dealerCode, orgCKSNumber, CurrentUser)));
    [HttpDelete("mst-org-cks/{dealerCode}/{orgCKSNumber}")]
    public async Task<IActionResult> DeleteOrgCks(string dealerCode, string orgCKSNumber) => await ExecAsync(async () => { await orgCksSvc.DeleteAsync(dealerCode, orgCKSNumber); return Ok(new { deleted = $"{dealerCode}/{orgCKSNumber}" }); });

    // 6. MstParamPDI
    [HttpGet("mst-param-pdis")]
    public async Task<IActionResult> SearchParamPdi([FromQuery] MstParamPDIFilter f) => await ExecAsync(async () => Ok(await paramPdiSvc.SearchAsync(f)));
    [HttpGet("mst-param-pdis/active")]
    public async Task<IActionResult> ActiveParamPdi() => await ExecAsync(async () => Ok(await paramPdiSvc.GetAllActiveAsync()));
    [HttpGet("mst-param-pdis/{code}")]
    public async Task<IActionResult> GetParamPdi(string code) => await ExecAsync(async () =>
    {
        var e = await paramPdiSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_ParamPDI_ParamCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-param-pdis")]
    public async Task<IActionResult> CreateParamPdi([FromBody] MstParamPDICreateReq req) => await ExecAsync(async () => Ok(await paramPdiSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-param-pdis/{code}")]
    public async Task<IActionResult> UpdateParamPdi(string code, [FromBody] MstParamPDIUpdateReq req) => await ExecAsync(async () => Ok(await paramPdiSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpPost("mst-param-pdis/save")]
    public async Task<IActionResult> SaveParamPdi([FromQuery] string paramValue) => await ExecAsync(async () => Ok(await paramPdiSvc.SaveParamValueAsync(paramValue, CurrentUser)));
    [HttpDelete("mst-param-pdis/{code}")]
    public async Task<IActionResult> DeleteParamPdi(string code) => await ExecAsync(async () => { await paramPdiSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 7. MstPart
    [HttpGet("mst-parts")]
    public async Task<IActionResult> SearchPart([FromQuery] MstPartFilter f) => await ExecAsync(async () => Ok(await partSvc.SearchAsync(f)));
    [HttpGet("mst-parts/active")]
    public async Task<IActionResult> ActivePart() => await ExecAsync(async () => Ok(await partSvc.GetAllActiveAsync()));
    [HttpGet("mst-parts/{code}")]
    public async Task<IActionResult> GetPart(string code) => await ExecAsync(async () =>
    {
        var e = await partSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Part_CheckDB_PartNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-parts")]
    public async Task<IActionResult> CreatePart([FromBody] MstPartCreateReq req) => await ExecAsync(async () => Ok(await partSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-parts/{code}")]
    public async Task<IActionResult> UpdatePart(string code, [FromBody] MstPartUpdateReq req) => await ExecAsync(async () => Ok(await partSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-parts/{code}")]
    public async Task<IActionResult> DeletePart(string code) => await ExecAsync(async () => { await partSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 8. MstPaymentTerm
    [HttpGet("mst-payment-terms")]
    public async Task<IActionResult> SearchPmTerm([FromQuery] MstPaymentTermFilter f) => await ExecAsync(async () => Ok(await pmTermSvc.SearchAsync(f)));
    [HttpGet("mst-payment-terms/seq")]
    public async Task<IActionResult> SeqPmTerm() => await ExecAsync(async () => Ok(new { pmTermNo = await pmTermSvc.GetSeqForPMTermNoAsync() }));
    [HttpGet("mst-payment-terms/{pmTermNo}")]
    public async Task<IActionResult> GetPmTerm(string pmTermNo) => await ExecAsync(async () =>
    {
        var e = await pmTermSvc.GetByCodeAsync(pmTermNo);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_PaymentTerm_CheckDB_NotFound", error = $"Không tìm thấy '{pmTermNo}'." }) : Ok(e);
    });
    [HttpPost("mst-payment-terms")]
    public async Task<IActionResult> CreatePmTerm([FromBody] MstPaymentTermCreateReq req) => await ExecAsync(async () => Ok(await pmTermSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-payment-terms/{pmTermNo}")]
    public async Task<IActionResult> UpdatePmTerm(string pmTermNo, [FromBody] MstPaymentTermUpdateReq req) => await ExecAsync(async () => Ok(await pmTermSvc.UpdateAsync(pmTermNo, req, CurrentUser)));
    [HttpDelete("mst-payment-terms/{pmTermNo}")]
    public async Task<IActionResult> DeletePmTerm(string pmTermNo) => await ExecAsync(async () => { await pmTermSvc.DeleteAsync(pmTermNo); return Ok(new { deleted = pmTermNo }); });

    // 9. MstPaymentType
    [HttpGet("mst-payment-types")]
    public async Task<IActionResult> SearchPmType([FromQuery] MstPaymentTypeFilter f) => await ExecAsync(async () => Ok(await pmTypeSvc.SearchAsync(f)));
    [HttpGet("mst-payment-types/active")]
    public async Task<IActionResult> ActivePmType() => await ExecAsync(async () => Ok(await pmTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-payment-types/{code}")]
    public async Task<IActionResult> GetPmType(string code) => await ExecAsync(async () =>
    {
        var e = await pmTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_PaymentType_CheckDB_PaymentTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-payment-types")]
    public async Task<IActionResult> CreatePmType([FromBody] MstPaymentTypeCreateReq req) => await ExecAsync(async () => Ok(await pmTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-payment-types/{code}")]
    public async Task<IActionResult> UpdatePmType(string code, [FromBody] MstPaymentTypeUpdateReq req) => await ExecAsync(async () => Ok(await pmTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-payment-types/{code}")]
    public async Task<IActionResult> DeletePmType(string code) => await ExecAsync(async () => { await pmTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 10. MstPlant
    [HttpGet("mst-plants")]
    public async Task<IActionResult> SearchPlant([FromQuery] MstPlantFilter f) => await ExecAsync(async () => Ok(await plantSvc.SearchAsync(f)));
    [HttpGet("mst-plants/active")]
    public async Task<IActionResult> ActivePlant() => await ExecAsync(async () => Ok(await plantSvc.GetAllActiveAsync()));
    [HttpGet("mst-plants/{code}")]
    public async Task<IActionResult> GetPlant(string code) => await ExecAsync(async () =>
    {
        var e = await plantSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Plant_CheckDB_PlantCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-plants")]
    public async Task<IActionResult> CreatePlant([FromBody] MstPlantCreateReq req) => await ExecAsync(async () => Ok(await plantSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-plants/{code}")]
    public async Task<IActionResult> UpdatePlant(string code, [FromBody] MstPlantUpdateReq req) => await ExecAsync(async () => Ok(await plantSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-plants/{code}")]
    public async Task<IActionResult> DeletePlant(string code) => await ExecAsync(async () => { await plantSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 11. MstPointRegis
    [HttpGet("mst-point-regis")]
    public async Task<IActionResult> SearchPointRegis([FromQuery] MstPointRegisFilter f) => await ExecAsync(async () => Ok(await pointRegisSvc.SearchAsync(f)));
    [HttpGet("mst-point-regis/active")]
    public async Task<IActionResult> ActivePointRegis() => await ExecAsync(async () => Ok(await pointRegisSvc.GetAllActiveAsync()));
    [HttpGet("mst-point-regis/{pointRegisCode}/{dealerCode}")]
    public async Task<IActionResult> GetPointRegis(string pointRegisCode, string dealerCode) => await ExecAsync(async () =>
    {
        var e = await pointRegisSvc.GetByCodeAsync(pointRegisCode, dealerCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_PointRegis_CheckDB_PointRegisCodeNotFound", error = $"Không tìm thấy '{pointRegisCode}/{dealerCode}'." }) : Ok(e);
    });
    [HttpPost("mst-point-regis")]
    public async Task<IActionResult> CreatePointRegis([FromBody] MstPointRegisCreateReq req) => await ExecAsync(async () => Ok(await pointRegisSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-point-regis/{pointRegisCode}/{dealerCode}")]
    public async Task<IActionResult> UpdatePointRegis(string pointRegisCode, string dealerCode, [FromBody] MstPointRegisUpdateReq req) => await ExecAsync(async () => Ok(await pointRegisSvc.UpdateAsync(pointRegisCode, dealerCode, req, CurrentUser)));
    [HttpDelete("mst-point-regis/{pointRegisCode}/{dealerCode}")]
    public async Task<IActionResult> DeletePointRegis(string pointRegisCode, string dealerCode) => await ExecAsync(async () => { await pointRegisSvc.DeleteAsync(pointRegisCode, dealerCode); return Ok(new { deleted = $"{pointRegisCode}/{dealerCode}" }); });

    // 12. MstPort
    [HttpGet("mst-ports")]
    public async Task<IActionResult> SearchPort([FromQuery] MstPortFilter f) => await ExecAsync(async () => Ok(await portSvc.SearchAsync(f)));
    [HttpGet("mst-ports/active")]
    public async Task<IActionResult> ActivePort() => await ExecAsync(async () => Ok(await portSvc.GetAllActiveAsync()));
    [HttpGet("mst-ports/{code}")]
    public async Task<IActionResult> GetPort(string code) => await ExecAsync(async () =>
    {
        var e = await portSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Port_CheckDB_PortNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-ports")]
    public async Task<IActionResult> CreatePort([FromBody] MstPortCreateReq req) => await ExecAsync(async () => Ok(await portSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-ports/{code}")]
    public async Task<IActionResult> UpdatePort(string code, [FromBody] MstPortUpdateReq req) => await ExecAsync(async () => Ok(await portSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-ports/{code}")]
    public async Task<IActionResult> DeletePort(string code) => await ExecAsync(async () => { await portSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 13. MstPortType
    [HttpGet("mst-port-types")]
    public async Task<IActionResult> SearchPortType([FromQuery] MstPortTypeFilter f) => await ExecAsync(async () => Ok(await portTypeSvc.SearchAsync(f)));
    [HttpGet("mst-port-types/active")]
    public async Task<IActionResult> ActivePortType() => await ExecAsync(async () => Ok(await portTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-port-types/{code}")]
    public async Task<IActionResult> GetPortType(string code) => await ExecAsync(async () =>
    {
        var e = await portTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_PortType_CheckDB_PortTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-port-types")]
    public async Task<IActionResult> CreatePortType([FromBody] MstPortTypeCreateReq req) => await ExecAsync(async () => Ok(await portTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-port-types/{code}")]
    public async Task<IActionResult> UpdatePortType(string code, [FromBody] MstPortTypeUpdateReq req) => await ExecAsync(async () => Ok(await portTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-port-types/{code}")]
    public async Task<IActionResult> DeletePortType(string code) => await ExecAsync(async () => { await portTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 14. MstPosition
    [HttpGet("mst-positions")]
    public async Task<IActionResult> SearchPosition([FromQuery] MstPositionFilter f) => await ExecAsync(async () => Ok(await positionSvc.SearchAsync(f)));
    [HttpGet("mst-positions/active")]
    public async Task<IActionResult> ActivePosition() => await ExecAsync(async () => Ok(await positionSvc.GetAllActiveAsync()));
    [HttpGet("mst-positions/{code}")]
    public async Task<IActionResult> GetPosition(string code) => await ExecAsync(async () =>
    {
        var e = await positionSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErrHTC.CommonAppData_MstPositionNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-positions")]
    public async Task<IActionResult> CreatePosition([FromBody] MstPositionCreateReq req) => await ExecAsync(async () => Ok(await positionSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-positions/{code}")]
    public async Task<IActionResult> UpdatePosition(string code, [FromBody] MstPositionUpdateReq req) => await ExecAsync(async () => Ok(await positionSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-positions/{code}")]
    public async Task<IActionResult> DeletePosition(string code) => await ExecAsync(async () => { await positionSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 15. MstQualification
    [HttpGet("mst-qualifications")]
    public async Task<IActionResult> SearchQualification([FromQuery] MstQualificationFilter f) => await ExecAsync(async () => Ok(await qualSvc.SearchAsync(f)));
    [HttpGet("mst-qualifications/active")]
    public async Task<IActionResult> ActiveQualification() => await ExecAsync(async () => Ok(await qualSvc.GetAllActiveAsync()));
    [HttpGet("mst-qualifications/{code}")]
    public async Task<IActionResult> GetQualification(string code) => await ExecAsync(async () =>
    {
        var e = await qualSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_Qualification_QualificationNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-qualifications")]
    public async Task<IActionResult> CreateQualification([FromBody] MstQualificationCreateReq req) => await ExecAsync(async () => Ok(await qualSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-qualifications/{code}")]
    public async Task<IActionResult> UpdateQualification(string code, [FromBody] MstQualificationUpdateReq req) => await ExecAsync(async () => Ok(await qualSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-qualifications/{code}")]
    public async Task<IActionResult> DeleteQualification(string code) => await ExecAsync(async () => { await qualSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 16. MstQuota
    [HttpGet("mst-quotas")]
    public async Task<IActionResult> SearchQuota([FromQuery] MstQuotaFilter f) => await ExecAsync(async () => Ok(await quotaSvc.SearchAsync(f)));
    [HttpGet("mst-quotas/active")]
    public async Task<IActionResult> ActiveQuota() => await ExecAsync(async () => Ok(await quotaSvc.GetAllActiveAsync()));
    [HttpGet("mst-quotas/upgrade-order")]
    public async Task<IActionResult> UpgradeOrderQuota([FromQuery] string dealerCode = "", [FromQuery] string modelCode = "", [FromQuery] string specCode = "") => await ExecAsync(async () => Ok(await quotaSvc.GetForUpgradeOrderAsync(dealerCode, modelCode, specCode)));
    [HttpGet("mst-quotas/{quotaCode}/{dealerCode}")]
    public async Task<IActionResult> GetQuota(string quotaCode, string dealerCode) => await ExecAsync(async () =>
    {
        var e = await quotaSvc.GetByCodeAsync(quotaCode, dealerCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Quota_CheckDB_QuotaCodeNotFound", error = $"Không tìm thấy '{quotaCode}/{dealerCode}'." }) : Ok(e);
    });
    [HttpPost("mst-quotas")]
    public async Task<IActionResult> CreateQuota([FromBody] MstQuotaCreateReq req) => await ExecAsync(async () => Ok(await quotaSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-quotas/{quotaCode}/{dealerCode}")]
    public async Task<IActionResult> UpdateQuota(string quotaCode, string dealerCode, [FromBody] MstQuotaUpdateReq req) => await ExecAsync(async () => Ok(await quotaSvc.UpdateAsync(quotaCode, dealerCode, req, CurrentUser)));
    [HttpDelete("mst-quotas/{quotaCode}/{dealerCode}")]
    public async Task<IActionResult> DeleteQuota(string quotaCode, string dealerCode) => await ExecAsync(async () => { await quotaSvc.DeleteAsync(quotaCode, dealerCode); return Ok(new { deleted = $"{quotaCode}/{dealerCode}" }); });

    // 17. MstRateApprOrderModelMax
    [HttpGet("mst-rate-appr-order-model-maxes")]
    public async Task<IActionResult> SearchRateAppr([FromQuery] MstRateApprOrderModelMaxFilter f) => await ExecAsync(async () => Ok(await rateApprSvc.SearchAsync(f)));
    [HttpGet("mst-rate-appr-order-model-maxes/active")]
    public async Task<IActionResult> ActiveRateAppr() => await ExecAsync(async () => Ok(await rateApprSvc.GetAllActiveAsync()));
    [HttpGet("mst-rate-appr-order-model-maxes/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> GetRateAppr(string dealerCode, string modelCode) => await ExecAsync(async () =>
    {
        var e = await rateApprSvc.GetByCodeAsync(dealerCode, modelCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_RateApprOrderModelMax_CheckDB_DealerCodeNotFound", error = $"Không tìm thấy '{dealerCode}/{modelCode}'." }) : Ok(e);
    });
    [HttpPost("mst-rate-appr-order-model-maxes")]
    public async Task<IActionResult> CreateRateAppr([FromBody] MstRateApprOrderModelMaxCreateReq req) => await ExecAsync(async () => Ok(await rateApprSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-rate-appr-order-model-maxes/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> UpdateRateAppr(string dealerCode, string modelCode, [FromBody] MstRateApprOrderModelMaxUpdateReq req) => await ExecAsync(async () => Ok(await rateApprSvc.UpdateAsync(dealerCode, modelCode, req, CurrentUser)));
    [HttpDelete("mst-rate-appr-order-model-maxes/{dealerCode}/{modelCode}")]
    public async Task<IActionResult> DeleteRateAppr(string dealerCode, string modelCode) => await ExecAsync(async () => { await rateApprSvc.DeleteAsync(dealerCode, modelCode); return Ok(new { deleted = $"{dealerCode}/{modelCode}" }); });

    // 18. MstRegistrationInfo
    [HttpGet("mst-registration-infos")]
    public async Task<IActionResult> SearchRegInfo([FromQuery] MstRegistrationInfoFilter f) => await ExecAsync(async () => Ok(await regInfoSvc.SearchAsync(f)));
    [HttpGet("mst-registration-infos/active")]
    public async Task<IActionResult> ActiveRegInfo() => await ExecAsync(async () => Ok(await regInfoSvc.GetAllActiveAsync()));
    [HttpGet("mst-registration-infos/{registYear}/{provinceCode}")]
    public async Task<IActionResult> GetRegInfo(string registYear, string provinceCode) => await ExecAsync(async () =>
    {
        var e = await regInfoSvc.GetByCodeAsync(registYear, provinceCode);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_RegistrationInfo_CheckDB_RegistrationInfoNotFound", error = $"Không tìm thấy '{registYear}/{provinceCode}'." }) : Ok(e);
    });
    [HttpPost("mst-registration-infos")]
    public async Task<IActionResult> CreateRegInfo([FromBody] MstRegistrationInfoCreateReq req) => await ExecAsync(async () => Ok(await regInfoSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-registration-infos/{registYear}/{provinceCode}")]
    public async Task<IActionResult> UpdateRegInfo(string registYear, string provinceCode, [FromBody] MstRegistrationInfoUpdateReq req) => await ExecAsync(async () => Ok(await regInfoSvc.UpdateAsync(registYear, provinceCode, req, CurrentUser)));
    [HttpDelete("mst-registration-infos/{registYear}/{provinceCode}")]
    public async Task<IActionResult> DeleteRegInfo(string registYear, string provinceCode) => await ExecAsync(async () => { await regInfoSvc.DeleteAsync(registYear, provinceCode); return Ok(new { deleted = $"{registYear}/{provinceCode}" }); });

    // 19. MstReqInvoiceType
    [HttpGet("mst-req-invoice-types")]
    public async Task<IActionResult> SearchReqInvType([FromQuery] MstReqInvoiceTypeFilter f) => await ExecAsync(async () => Ok(await reqInvTypeSvc.SearchAsync(f)));
    [HttpGet("mst-req-invoice-types/active")]
    public async Task<IActionResult> ActiveReqInvType() => await ExecAsync(async () => Ok(await reqInvTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-req-invoice-types/{code}")]
    public async Task<IActionResult> GetReqInvType(string code) => await ExecAsync(async () =>
    {
        var e = await reqInvTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_ReqInvoiceType_CheckDB_ReqInvoiceTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-req-invoice-types")]
    public async Task<IActionResult> CreateReqInvType([FromBody] MstReqInvoiceTypeCreateReq req) => await ExecAsync(async () => Ok(await reqInvTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-req-invoice-types/{code}")]
    public async Task<IActionResult> UpdateReqInvType(string code, [FromBody] MstReqInvoiceTypeUpdateReq req) => await ExecAsync(async () => Ok(await reqInvTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-req-invoice-types/{code}")]
    public async Task<IActionResult> DeleteReqInvType(string code) => await ExecAsync(async () => { await reqInvTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 20. MstSalesManCertificate
    [HttpGet("mst-salesman-certificates")]
    public async Task<IActionResult> SearchSmCert([FromQuery] MstSalesManCertificateFilter f) => await ExecAsync(async () => Ok(await smCertSvc.SearchAsync(f)));
    [HttpGet("mst-salesman-certificates/{smCerNo}")]
    public async Task<IActionResult> GetSmCert(string smCerNo) => await ExecAsync(async () =>
    {
        var e = await smCertSvc.GetByCodeAsync(smCerNo);
        return e == null ? NotFound(new { errorCode = "ErrHTC.CommonAppData_MstSalesManCertificateNotFound", error = $"Không tìm thấy '{smCerNo}'." }) : Ok(e);
    });
    [HttpPost("mst-salesman-certificates")]
    public async Task<IActionResult> CreateSmCert([FromBody] MstSalesManCertificateCreateReq req) => await ExecAsync(async () => Ok(await smCertSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-salesman-certificates/{smCerNo}")]
    public async Task<IActionResult> UpdateSmCert(string smCerNo, [FromBody] MstSalesManCertificateUpdateReq req) => await ExecAsync(async () => Ok(await smCertSvc.UpdateAsync(smCerNo, req, CurrentUser)));
    [HttpDelete("mst-salesman-certificates/{smCerNo}")]
    public async Task<IActionResult> DeleteSmCert(string smCerNo) => await ExecAsync(async () => { await smCertSvc.DeleteAsync(smCerNo); return Ok(new { deleted = smCerNo }); });

    // 21. MstSalesManType
    [HttpGet("mst-salesman-types")]
    public async Task<IActionResult> SearchSmType([FromQuery] MstSalesManTypeFilter f) => await ExecAsync(async () => Ok(await smTypeSvc.SearchAsync(f)));
    [HttpGet("mst-salesman-types/active")]
    public async Task<IActionResult> ActiveSmType() => await ExecAsync(async () => Ok(await smTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-salesman-types/{departmentCode}/{smType}")]
    public async Task<IActionResult> GetSmType(string departmentCode, string smType) => await ExecAsync(async () =>
    {
        var e = await smTypeSvc.GetByCodeAsync(departmentCode, smType);
        return e == null ? NotFound(new { errorCode = "ErrHTC.CommonAppData_MstSalesManTypeNotFound", error = $"Không tìm thấy '{departmentCode}/{smType}'." }) : Ok(e);
    });
    [HttpPost("mst-salesman-types")]
    public async Task<IActionResult> CreateSmType([FromBody] MstSalesManTypeCreateReq req) => await ExecAsync(async () => Ok(await smTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-salesman-types/{departmentCode}/{smType}")]
    public async Task<IActionResult> UpdateSmType(string departmentCode, string smType, [FromBody] MstSalesManTypeUpdateReq req) => await ExecAsync(async () => Ok(await smTypeSvc.UpdateAsync(departmentCode, smType, req, CurrentUser)));
    [HttpDelete("mst-salesman-types/{departmentCode}/{smType}")]
    public async Task<IActionResult> DeleteSmType(string departmentCode, string smType) => await ExecAsync(async () => { await smTypeSvc.DeleteAsync(departmentCode, smType); return Ok(new { deleted = $"{departmentCode}/{smType}" }); });

    // 22. MstSalesManTypeCertificate
    [HttpGet("mst-salesman-type-certificates")]
    public async Task<IActionResult> SearchSmTypeCert([FromQuery] MstSalesManTypeCertificateFilter f) => await ExecAsync(async () => Ok(await smTypeCertSvc.SearchAsync(f)));
    [HttpGet("mst-salesman-type-certificates/active")]
    public async Task<IActionResult> ActiveSmTypeCert() => await ExecAsync(async () => Ok(await smTypeCertSvc.GetAllActiveAsync()));
    [HttpGet("mst-salesman-type-certificates/by-type/{departmentCode}/{smType}")]
    public async Task<IActionResult> ActiveSmTypeCertByType(string departmentCode, string smType) => await ExecAsync(async () => Ok(await smTypeCertSvc.GetActiveByDepartmentCodeSMTypeAsync(departmentCode, smType)));
    [HttpGet("mst-salesman-type-certificates/{departmentCode}/{smType}/{certificateCode}")]
    public async Task<IActionResult> GetSmTypeCert(string departmentCode, string smType, string certificateCode) => await ExecAsync(async () =>
    {
        var e = await smTypeCertSvc.GetByCodeAsync(departmentCode, smType, certificateCode);
        return e == null ? NotFound(new { errorCode = "ErrHTC.MstSalesManCertificateImportHQ_MstSalesManTypeCertificateNotExist", error = $"Không tìm thấy '{departmentCode}/{smType}/{certificateCode}'." }) : Ok(e);
    });
    [HttpPost("mst-salesman-type-certificates")]
    public async Task<IActionResult> CreateSmTypeCert([FromBody] MstSalesManTypeCertificateCreateReq req) => await ExecAsync(async () => Ok(await smTypeCertSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-salesman-type-certificates/{departmentCode}/{smType}/{certificateCode}")]
    public async Task<IActionResult> UpdateSmTypeCert(string departmentCode, string smType, string certificateCode, [FromBody] MstSalesManTypeCertificateUpdateReq req) => await ExecAsync(async () => Ok(await smTypeCertSvc.UpdateAsync(departmentCode, smType, certificateCode, req, CurrentUser)));
    [HttpDelete("mst-salesman-type-certificates/{departmentCode}/{smType}/{certificateCode}")]
    public async Task<IActionResult> DeleteSmTypeCert(string departmentCode, string smType, string certificateCode) => await ExecAsync(async () => { await smTypeCertSvc.DeleteAsync(departmentCode, smType, certificateCode); return Ok(new { deleted = $"{departmentCode}/{smType}/{certificateCode}" }); });

    // 23. MstSalesOrderType
    [HttpGet("mst-sales-order-types")]
    public async Task<IActionResult> SearchSoType([FromQuery] MstSalesOrderTypeFilter f) => await ExecAsync(async () => Ok(await soTypeSvc.SearchAsync(f)));
    [HttpGet("mst-sales-order-types/active")]
    public async Task<IActionResult> ActiveSoType() => await ExecAsync(async () => Ok(await soTypeSvc.GetAllActiveAsync()));
    [HttpGet("mst-sales-order-types/{code}")]
    public async Task<IActionResult> GetSoType(string code) => await ExecAsync(async () =>
    {
        var e = await soTypeSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-sales-order-types")]
    public async Task<IActionResult> CreateSoType([FromBody] MstSalesOrderTypeCreateReq req) => await ExecAsync(async () => Ok(await soTypeSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-sales-order-types/{code}")]
    public async Task<IActionResult> UpdateSoType(string code, [FromBody] MstSalesOrderTypeUpdateReq req) => await ExecAsync(async () => Ok(await soTypeSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-sales-order-types/{code}")]
    public async Task<IActionResult> DeleteSoType(string code) => await ExecAsync(async () => { await soTypeSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 24. MstSalesPolicy
    [HttpGet("mst-sales-policies")]
    public async Task<IActionResult> SearchSalesPolicy([FromQuery] MstSalesPolicyFilter f) => await ExecAsync(async () => Ok(await spSvc.SearchAsync(f)));
    [HttpGet("mst-sales-policies/active")]
    public async Task<IActionResult> ActiveSalesPolicy() => await ExecAsync(async () => Ok(await spSvc.GetAllActiveAsync()));
    [HttpGet("mst-sales-policies/sp-codes")]
    public async Task<IActionResult> ListSpCodes() => await ExecAsync(async () => Ok(await spSvc.GetListSPCodeAsync()));
    [HttpGet("mst-sales-policies/{code}")]
    public async Task<IActionResult> GetSalesPolicy(string code) => await ExecAsync(async () =>
    {
        var e = await spSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_SalesPolicy_CheckDB_SPCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-sales-policies")]
    public async Task<IActionResult> CreateSalesPolicy([FromBody] MstSalesPolicyCreateReq req) => await ExecAsync(async () => Ok(await spSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-sales-policies/{code}")]
    public async Task<IActionResult> UpdateSalesPolicy(string code, [FromBody] MstSalesPolicyUpdateReq req) => await ExecAsync(async () => Ok(await spSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-sales-policies/{code}")]
    public async Task<IActionResult> DeleteSalesPolicy(string code) => await ExecAsync(async () => { await spSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 25. MstSettingRunJob
    [HttpGet("mst-setting-run-jobs")]
    public async Task<IActionResult> SearchJob([FromQuery] MstSettingRunJobFilter f) => await ExecAsync(async () => Ok(await jobSvc.SearchAsync(f)));
    [HttpGet("mst-setting-run-jobs/all")]
    public async Task<IActionResult> AllJobs() => await ExecAsync(async () => Ok(await jobSvc.GetAllAsync()));
    [HttpGet("mst-setting-run-jobs/{code}")]
    public async Task<IActionResult> GetJob(string code) => await ExecAsync(async () =>
    {
        var e = await jobSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErrHTC.Mst_SettingRunJob_CheckDB_JobCodeNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-setting-run-jobs")]
    public async Task<IActionResult> CreateJob([FromBody] MstSettingRunJobCreateReq req) => await ExecAsync(async () => Ok(await jobSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-setting-run-jobs/{code}")]
    public async Task<IActionResult> UpdateJob(string code, [FromBody] MstSettingRunJobUpdateReq req) => await ExecAsync(async () => Ok(await jobSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpPost("mst-setting-run-jobs/save")]
    public async Task<IActionResult> SaveJobFlag([FromQuery] string flagActive) => await ExecAsync(async () => Ok(await jobSvc.SaveFlagAsync(flagActive, CurrentUser)));
    [HttpDelete("mst-setting-run-jobs/{code}")]
    public async Task<IActionResult> DeleteJob(string code) => await ExecAsync(async () => { await jobSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 26. MstSourceInvoice
    [HttpGet("mst-source-invoices")]
    public async Task<IActionResult> SearchSourceInv([FromQuery] MstSourceInvoiceFilter f) => await ExecAsync(async () => Ok(await srcInvSvc.SearchAsync(f)));
    [HttpGet("mst-source-invoices/active")]
    public async Task<IActionResult> ActiveSourceInv() => await ExecAsync(async () => Ok(await srcInvSvc.GetAllActiveAsync()));
    [HttpGet("mst-source-invoices/{code}")]
    public async Task<IActionResult> GetSourceInv(string code) => await ExecAsync(async () =>
    {
        var e = await srcInvSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_SourceInvoice_CheckDB_SourceInvoiceNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-source-invoices")]
    public async Task<IActionResult> CreateSourceInv([FromBody] MstSourceInvoiceCreateReq req) => await ExecAsync(async () => Ok(await srcInvSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-source-invoices/{code}")]
    public async Task<IActionResult> UpdateSourceInv(string code, [FromBody] MstSourceInvoiceUpdateReq req) => await ExecAsync(async () => Ok(await srcInvSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-source-invoices/{code}")]
    public async Task<IActionResult> DeleteSourceInv(string code) => await ExecAsync(async () => { await srcInvSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    // 27. MstStorage
    [HttpGet("mst-storages")]
    public async Task<IActionResult> SearchStorage([FromQuery] MstStorageFilter f) => await ExecAsync(async () => Ok(await storageSvc.SearchAsync(f)));
    [HttpGet("mst-storages/active")]
    public async Task<IActionResult> ActiveStorage() => await ExecAsync(async () => Ok(await storageSvc.GetAllActiveAsync()));
    [HttpGet("mst-storages/by-type/{storageType}")]
    public async Task<IActionResult> ByTypeStorage(string storageType) => await ExecAsync(async () => Ok(await storageSvc.GetByStorageTypeAsync(storageType)));
    [HttpGet("mst-storages/{code}")]
    public async Task<IActionResult> GetStorage(string code) => await ExecAsync(async () =>
    {
        var e = await storageSvc.GetByCodeAsync(code);
        return e == null ? NotFound(new { errorCode = "ErridNDMSSales.Mst_Storage_CheckDB_StorageNotFound", error = $"Không tìm thấy '{code}'." }) : Ok(e);
    });
    [HttpPost("mst-storages")]
    public async Task<IActionResult> CreateStorage([FromBody] MstStorageCreateReq req) => await ExecAsync(async () => Ok(await storageSvc.CreateAsync(req, CurrentUser)));
    [HttpPut("mst-storages/{code}")]
    public async Task<IActionResult> UpdateStorage(string code, [FromBody] MstStorageUpdateReq req) => await ExecAsync(async () => Ok(await storageSvc.UpdateAsync(code, req, CurrentUser)));
    [HttpDelete("mst-storages/{code}")]
    public async Task<IActionResult> DeleteStorage(string code) => await ExecAsync(async () => { await storageSvc.DeleteAsync(code); return Ok(new { deleted = code }); });

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
