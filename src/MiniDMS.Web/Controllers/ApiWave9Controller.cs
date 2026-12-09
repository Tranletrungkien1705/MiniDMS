using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 9 (8 controller từ 2023.3.DMS.Sales):
/// - PmtGrtClaimController (Pmt_GrtClaim)
/// - PmtGrtClaimExtController (Pmt_GrtClaimExt)
/// - ReqPaymentDiscountController (Req_PaymentDiscount)
/// - StoCarRetrieveController (Sto_CarRetrieve)
/// - StoCBReqController (Sto_CBReq)
/// - StoStorageRearrangeController (Sto_StorageRearrange)
/// - DlrDriveTestController (Dlr_DriveTest)
/// - DlrPDIRequestController (Dlr_PDIRequest)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave9Controller(
    IPmtGrtClaimService grtClaimService,
    IPmtGrtClaimExtService grtClaimExtService,
    IReqPaymentDiscountService reqDiscountService,
    IStoCarRetrieveService carRetrieveService,
    IStoCBReqService cbReqService,
    IStoStorageRearrangeService rearrangeService,
    IDlrDriveTestService driveTestService,
    IDlrPDIRequestService pdiRequestService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. Pmt_GrtClaim — port 1:1 PmtGrtClaimController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("pmt-grt-claims")]
    public async Task<IActionResult> SearchGrtClaims([FromQuery] PmtGrtClaimSearchFilter filter)
        => await ExecAsync(async () => Ok(await grtClaimService.SearchAsync(filter)));

    [HttpGet("pmt-grt-claims/seq")]
    public async Task<IActionResult> GetSeqGrtClaim()
        => await ExecAsync(async () => Ok(new { grtClaimNo = await grtClaimService.GetSeqAsync() }));

    [HttpGet("pmt-grt-claims/{grtClaimNo}")]
    public async Task<IActionResult> GetGrtClaim(string grtClaimNo)
        => await ExecAsync(async () =>
        {
            var e = await grtClaimService.GetByNoAsync(grtClaimNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoNotFound", error = $"Không tìm thấy công văn '{grtClaimNo}'." });
            return Ok(e);
        });

    [HttpPost("pmt-grt-claims")]
    public async Task<IActionResult> CreateGrtClaim([FromBody] PmtGrtClaimCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await grtClaimService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetGrtClaim), new { grtClaimNo = created.GrtClaimNo }, created);
        });

    [HttpPut("pmt-grt-claims/{grtClaimNo}")]
    public async Task<IActionResult> UpdateGrtClaim(string grtClaimNo, [FromBody] PmtGrtClaimUpdateReq req)
        => await ExecAsync(async () => Ok(await grtClaimService.UpdateHQAsync(grtClaimNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-grt-claims/{grtClaimNo}/approve")]
    public async Task<IActionResult> ApproveGrtClaim(string grtClaimNo, [FromBody] Wave9FileReq? req)
        => await ExecAsync(async () => Ok(await grtClaimService.ApproveAndSignHQAsync(grtClaimNo, req?.FileName, CurrentUser)));

    [HttpPost("pmt-grt-claims/{grtClaimNo}/cancel")]
    public async Task<IActionResult> CancelGrtClaim(string grtClaimNo)
        => await ExecAsync(async () => Ok(await grtClaimService.CancelHQAsync(grtClaimNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-grt-claims/{grtClaimNo}/reject")]
    public async Task<IActionResult> RejectGrtClaim(string grtClaimNo)
        => await ExecAsync(async () => Ok(await grtClaimService.RejectHQAsync(grtClaimNo, CurrentUser)));

    [HttpDelete("pmt-grt-claims/{grtClaimNo}")]
    public async Task<IActionResult> DeleteGrtClaim(string grtClaimNo)
        => await ExecAsync(async () => { await grtClaimService.DeleteHQAsync(grtClaimNo, CurrentUser); return Ok(new { deleted = grtClaimNo }); });

    [HttpGet("pmt-grt-claims/export")]
    public async Task<IActionResult> ExportGrtClaims([FromQuery] PmtGrtClaimSearchFilter filter)
        => File(await grtClaimService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_GrtClaim_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. Pmt_GrtClaimExt — port 1:1 PmtGrtClaimExtController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("pmt-grt-claim-exts")]
    public async Task<IActionResult> SearchGrtClaimExts([FromQuery] PmtGrtClaimExtSearchFilter filter)
        => await ExecAsync(async () => Ok(await grtClaimExtService.SearchAsync(filter)));

    [HttpGet("pmt-grt-claim-exts/seq")]
    public async Task<IActionResult> GetSeqGrtClaimExt()
        => await ExecAsync(async () => Ok(new { grtClaimExtNo = await grtClaimExtService.GetSeqAsync() }));

    [HttpGet("pmt-grt-claim-exts/{grtClaimExtNo}")]
    public async Task<IActionResult> GetGrtClaimExt(string grtClaimExtNo)
        => await ExecAsync(async () =>
        {
            var e = await grtClaimExtService.GetByNoAsync(grtClaimExtNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_GrtClaimExtNoNotFound", error = $"Không tìm thấy công văn gia hạn '{grtClaimExtNo}'." });
            return Ok(e);
        });

    [HttpPost("pmt-grt-claim-exts")]
    public async Task<IActionResult> CreateGrtClaimExt([FromBody] PmtGrtClaimExtCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await grtClaimExtService.SaveHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetGrtClaimExt), new { grtClaimExtNo = created.GrtClaimExtNo }, created);
        });

    [HttpPut("pmt-grt-claim-exts/{grtClaimExtNo}")]
    public async Task<IActionResult> UpdateGrtClaimExt(string grtClaimExtNo, [FromBody] PmtGrtClaimExtUpdateReq req)
        => await ExecAsync(async () => Ok(await grtClaimExtService.UpdateHQAsync(grtClaimExtNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-grt-claim-exts/{grtClaimExtNo}/approve")]
    public async Task<IActionResult> ApproveGrtClaimExt(string grtClaimExtNo, [FromBody] Wave9FileReq? req)
        => await ExecAsync(async () => Ok(await grtClaimExtService.ApproveHQAsync(grtClaimExtNo, req?.FileName, CurrentUser)));

    [HttpPost("pmt-grt-claim-exts/{grtClaimExtNo}/cancel")]
    public async Task<IActionResult> CancelGrtClaimExt(string grtClaimExtNo)
        => await ExecAsync(async () => Ok(await grtClaimExtService.CancelHQAsync(grtClaimExtNo, CurrentUser)));

    [HttpDelete("pmt-grt-claim-exts/{grtClaimExtNo}")]
    public async Task<IActionResult> DeleteGrtClaimExt(string grtClaimExtNo)
        => await ExecAsync(async () => { await grtClaimExtService.DeleteHQAsync(grtClaimExtNo, CurrentUser); return Ok(new { deleted = grtClaimExtNo }); });

    [HttpGet("pmt-grt-claim-exts/export")]
    public async Task<IActionResult> ExportGrtClaimExts([FromQuery] PmtGrtClaimExtSearchFilter filter)
        => File(await grtClaimExtService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_GrtClaimExt_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. Req_PaymentDiscount — port 1:1 ReqPaymentDiscountController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("req-payment-discounts")]
    public async Task<IActionResult> SearchReqPaymentDiscounts([FromQuery] ReqPaymentDiscountSearchFilter filter)
        => await ExecAsync(async () => Ok(await reqDiscountService.SearchAsync(filter)));

    [HttpGet("req-payment-discounts/seq")]
    public async Task<IActionResult> GetSeqReqPaymentDiscount()
        => await ExecAsync(async () => Ok(new { paymentDiscountNo = await reqDiscountService.GetSeqAsync() }));

    [HttpGet("req-payment-discounts/{paymentDiscountNo}")]
    public async Task<IActionResult> GetReqPaymentDiscount(string paymentDiscountNo)
        => await ExecAsync(async () =>
        {
            var e = await reqDiscountService.GetByNoAsync(paymentDiscountNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", error = $"Không tìm thấy đề nghị '{paymentDiscountNo}'." });
            return Ok(e);
        });

    [HttpPost("req-payment-discounts")]
    public async Task<IActionResult> CreateReqPaymentDiscount([FromBody] ReqPaymentDiscountCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await reqDiscountService.SaveAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetReqPaymentDiscount), new { paymentDiscountNo = created.PaymentDiscountNo }, created);
        });

    [HttpPut("req-payment-discounts/{paymentDiscountNo}")]
    public async Task<IActionResult> UpdateReqPaymentDiscount(string paymentDiscountNo, [FromBody] ReqPaymentDiscountUpdateReq req)
        => await ExecAsync(async () => Ok(await reqDiscountService.UpdateAsync(paymentDiscountNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("req-payment-discounts/{paymentDiscountNo}/approve-hq")]
    public async Task<IActionResult> ApproveReqPaymentDiscountHQ(string paymentDiscountNo)
        => await ExecAsync(async () => Ok(await reqDiscountService.ApproveHQAsync(paymentDiscountNo, CurrentUser)));

    [HttpPost("req-payment-discounts/{paymentDiscountNo}/sign-dl")]
    public async Task<IActionResult> SignReqPaymentDiscountDL(string paymentDiscountNo, [FromBody] Wave9FileReq? req)
        => await ExecAsync(async () => Ok(await reqDiscountService.SignDLAsync(paymentDiscountNo, req?.FileName ?? "", CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("req-payment-discounts/{paymentDiscountNo}/sign-hq")]
    public async Task<IActionResult> SignReqPaymentDiscountHQ(string paymentDiscountNo, [FromBody] Wave9FileReq? req)
        => await ExecAsync(async () => Ok(await reqDiscountService.SignHQAsync(paymentDiscountNo, req?.FileName ?? "", CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("req-payment-discounts/{paymentDiscountNo}/reject-hq")]
    public async Task<IActionResult> RejectReqPaymentDiscountHQ(string paymentDiscountNo)
        => await ExecAsync(async () => Ok(await reqDiscountService.RejectHQAsync(paymentDiscountNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("req-payment-discounts/{paymentDiscountNo}/cancel-hq")]
    public async Task<IActionResult> CancelReqPaymentDiscountHQ(string paymentDiscountNo)
        => await ExecAsync(async () => Ok(await reqDiscountService.CancelHQAsync(paymentDiscountNo, CurrentUser)));

    [HttpDelete("req-payment-discounts/{paymentDiscountNo}")]
    public async Task<IActionResult> DeleteReqPaymentDiscountDL(string paymentDiscountNo)
        => await ExecAsync(async () => { await reqDiscountService.DeleteDLAsync(paymentDiscountNo, CurrentUser); return Ok(new { deleted = paymentDiscountNo }); });

    [HttpGet("req-payment-discounts/export")]
    public async Task<IActionResult> ExportReqPaymentDiscounts([FromQuery] ReqPaymentDiscountSearchFilter filter)
        => File(await reqDiscountService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Req_PaymentDiscount_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. Sto_CarRetrieve — port 1:1 StoCarRetrieveController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-car-retrieves")]
    public async Task<IActionResult> SearchCarRetrieves([FromQuery] StoCarRetrieveSearchFilter filter)
        => await ExecAsync(async () => Ok(await carRetrieveService.SearchAsync(filter)));

    [HttpGet("sto-car-retrieves/seq")]
    public async Task<IActionResult> GetSeqCarRetrieve()
        => await ExecAsync(async () => Ok(new { retrieveOrderNo = await carRetrieveService.GetSeqAsync() }));

    [HttpGet("sto-car-retrieves/{retrieveOrderNo}")]
    public async Task<IActionResult> GetCarRetrieve(string retrieveOrderNo)
        => await ExecAsync(async () =>
        {
            var e = await carRetrieveService.GetByNoAsync(retrieveOrderNo);
            if (e == null) return NotFound(new { errorCode = "ErrHTC.CommonAppData_StorageStorageRetrieveNotFound", error = $"Không tìm thấy lệnh thu hồi '{retrieveOrderNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-car-retrieves")]
    public async Task<IActionResult> CreateCarRetrieve([FromBody] StoCarRetrieveCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await carRetrieveService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCarRetrieve), new { retrieveOrderNo = created.RetrieveOrderNo }, created);
        });

    [HttpPut("sto-car-retrieves/{retrieveOrderNo}")]
    public async Task<IActionResult> UpdateCarRetrieve(string retrieveOrderNo, [FromBody] StoCarRetrieveUpdateReq req)
        => await ExecAsync(async () => Ok(await carRetrieveService.UpdateHQAsync(retrieveOrderNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-car-retrieves/{retrieveOrderNo}/approve")]
    public async Task<IActionResult> ApproveCarRetrieve(string retrieveOrderNo, [FromQuery] bool reject = false)
        => await ExecAsync(async () => Ok(await carRetrieveService.ApproveHQAsync(retrieveOrderNo, reject, CurrentUser)));

    [HttpDelete("sto-car-retrieves/{retrieveOrderNo}/details/{carId}")]
    public async Task<IActionResult> DeleteCarRetrieveDetail(string retrieveOrderNo, string carId)
        => await ExecAsync(async () => { await carRetrieveService.DeleteDtlHQAsync(retrieveOrderNo, carId, CurrentUser); return Ok(new { deleted = carId }); });

    [HttpGet("sto-car-retrieves/export")]
    public async Task<IActionResult> ExportCarRetrieves([FromQuery] StoCarRetrieveSearchFilter filter)
        => File(await carRetrieveService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_CarRetrieve_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. Sto_CBReq — port 1:1 StoCBReqController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-cb-reqs")]
    public async Task<IActionResult> SearchCBReqs([FromQuery] StoCBReqSearchFilter filter)
        => await ExecAsync(async () => Ok(await cbReqService.SearchAsync(filter)));

    [HttpGet("sto-cb-reqs/seq")]
    public async Task<IActionResult> GetSeqCBReq()
        => await ExecAsync(async () => Ok(new { cbReqNo = await cbReqService.GetSeqAsync() }));

    [HttpGet("sto-cb-reqs/{cbReqNo}")]
    public async Task<IActionResult> GetCBReq(string cbReqNo)
        => await ExecAsync(async () =>
        {
            var e = await cbReqService.GetByNoAsync(cbReqNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_CBReqNoNotFound", error = $"Không tìm thấy yêu cầu đóng thùng '{cbReqNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-cb-reqs")]
    public async Task<IActionResult> CreateCBReq([FromBody] StoCBReqCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await cbReqService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCBReq), new { cbReqNo = created.CBReqNo }, created);
        });

    [HttpPut("sto-cb-reqs/{cbReqNo}")]
    public async Task<IActionResult> UpdateCBReq(string cbReqNo, [FromBody] StoCBReqUpdateReq req)
        => await ExecAsync(async () => Ok(await cbReqService.UpdateDetailHQAsync(cbReqNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-cb-reqs/{cbReqNo}/approve")]
    public async Task<IActionResult> ApproveCBReq(string cbReqNo, [FromQuery] bool reject = false, [FromBody] Wave9RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await cbReqService.ApproveHQAsync(cbReqNo, reject, req?.Remark, CurrentUser)));

    [HttpGet("sto-cb-reqs/export")]
    public async Task<IActionResult> ExportCBReqs([FromQuery] StoCBReqSearchFilter filter)
        => File(await cbReqService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_CBReq_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. Sto_StorageRearrange — port 1:1 StoStorageRearrangeController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-storage-rearranges")]
    public async Task<IActionResult> SearchStorageRearranges([FromQuery] StoStorageRearrangeSearchFilter filter)
        => await ExecAsync(async () => Ok(await rearrangeService.SearchAsync(filter)));

    [HttpGet("sto-storage-rearranges/seq")]
    public async Task<IActionResult> GetSeqStorageRearrange()
        => await ExecAsync(async () => Ok(new { storageRearrangeNo = await rearrangeService.GetSeqAsync() }));

    [HttpGet("sto-storage-rearranges/{storageRearrangeNo}")]
    public async Task<IActionResult> GetStorageRearrange(string storageRearrangeNo)
        => await ExecAsync(async () =>
        {
            var e = await rearrangeService.GetByNoAsync(storageRearrangeNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_StorageStorageRearrangeNotFound", error = $"Không tìm thấy lệnh điều chuyển '{storageRearrangeNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-storage-rearranges")]
    public async Task<IActionResult> CreateStorageRearrange([FromBody] StoStorageRearrangeCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await rearrangeService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetStorageRearrange), new { storageRearrangeNo = created.StorageRearrangeNo }, created);
        });

    [HttpPut("sto-storage-rearranges/{storageRearrangeNo}")]
    public async Task<IActionResult> UpdateStorageRearrange(string storageRearrangeNo, [FromBody] StoStorageRearrangeUpdateReq req)
        => await ExecAsync(async () => Ok(await rearrangeService.DetailUpdateHQAsync(storageRearrangeNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-storage-rearranges/{storageRearrangeNo}/approve1")]
    public async Task<IActionResult> Approve1StorageRearrange(string storageRearrangeNo, [FromQuery] bool reject = false, [FromBody] Wave9RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await rearrangeService.Approve1HQAsync(storageRearrangeNo, reject, req?.Remark, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-storage-rearranges/{storageRearrangeNo}/approve2")]
    public async Task<IActionResult> Approve2StorageRearrange(string storageRearrangeNo, [FromQuery] bool rejectToPending = false, [FromBody] Wave9RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await rearrangeService.Approve2HQAsync(storageRearrangeNo, rejectToPending, req?.Remark, CurrentUser)));

    [HttpGet("sto-storage-rearranges/export")]
    public async Task<IActionResult> ExportStorageRearranges([FromQuery] StoStorageRearrangeSearchFilter filter)
        => File(await rearrangeService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_StorageRearrange_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 7. Dlr_DriveTest — port 1:1 DlrDriveTestController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-drive-tests")]
    public async Task<IActionResult> SearchDriveTests([FromQuery] DlrDriveTestSearchFilter filter)
        => await ExecAsync(async () => Ok(await driveTestService.SearchAsync(filter)));

    [HttpGet("dlr-drive-tests/seq")]
    public async Task<IActionResult> GetSeqDriveTest()
        => await ExecAsync(async () => Ok(new { driveTestCode = await driveTestService.GetSeqAsync() }));

    [HttpGet("dlr-drive-tests/{driveTestCode}")]
    public async Task<IActionResult> GetDriveTest(string driveTestCode)
        => await ExecAsync(async () =>
        {
            var e = await driveTestService.GetByCodeAsync(driveTestCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_DriveTest_CheckDB_DriveTestCodeNotFound", error = $"Không tìm thấy hồ sơ lái thử '{driveTestCode}'." });
            return Ok(e);
        });

    [HttpPost("dlr-drive-tests")]
    public async Task<IActionResult> CreateDriveTest([FromBody] DlrDriveTestCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await driveTestService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDriveTest), new { driveTestCode = created.DriveTestCode }, created);
        });

    [HttpPut("dlr-drive-tests/{driveTestCode}")]
    public async Task<IActionResult> UpdateDriveTest(string driveTestCode, [FromBody] DlrDriveTestUpdateReq req)
        => await ExecAsync(async () => Ok(await driveTestService.UpdateHQAsync(driveTestCode, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-drive-tests/{driveTestCode}/approve")]
    public async Task<IActionResult> ApproveDriveTest(string driveTestCode, [FromQuery] bool reject = false)
        => await ExecAsync(async () => Ok(await driveTestService.ApproveHQAsync(driveTestCode, reject, CurrentUser)));

    [HttpDelete("dlr-drive-tests/{driveTestCode}")]
    public async Task<IActionResult> DeleteDriveTest(string driveTestCode)
        => await ExecAsync(async () => { await driveTestService.DeleteHQAsync(driveTestCode, CurrentUser); return Ok(new { deleted = driveTestCode }); });

    [HttpGet("dlr-drive-tests/export")]
    public async Task<IActionResult> ExportDriveTests([FromQuery] DlrDriveTestSearchFilter filter)
        => File(await driveTestService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_DriveTest_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 8. Dlr_PDIRequest — port 1:1 DlrPDIRequestController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-pdi-requests")]
    public async Task<IActionResult> SearchPDIRequests([FromQuery] DlrPDIRequestSearchFilter filter)
        => await ExecAsync(async () => Ok(await pdiRequestService.SearchAsync(filter)));

    [HttpGet("dlr-pdi-requests/seq")]
    public async Task<IActionResult> GetSeqPDIRequest()
        => await ExecAsync(async () => Ok(new { dlrPdiReqNo = await pdiRequestService.GetSeqAsync() }));

    [HttpGet("dlr-pdi-requests/{dlrPdiReqNo}")]
    public async Task<IActionResult> GetPDIRequest(string dlrPdiReqNo)
        => await ExecAsync(async () =>
        {
            var e = await pdiRequestService.GetByNoAsync(dlrPdiReqNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoNotFound", error = $"Không tìm thấy yêu cầu PDI '{dlrPdiReqNo}'." });
            return Ok(e);
        });

    [HttpPost("dlr-pdi-requests")]
    public async Task<IActionResult> CreatePDIRequest([FromBody] DlrPDIRequestCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await pdiRequestService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPDIRequest), new { dlrPdiReqNo = created.DlrPDIReqNo }, created);
        });

    [HttpPut("dlr-pdi-requests/{dlrPdiReqNo}")]
    public async Task<IActionResult> UpdatePDIRequest(string dlrPdiReqNo, [FromBody] DlrPDIRequestUpdateReq req)
        => await ExecAsync(async () => Ok(await pdiRequestService.UpdateDLAsync(dlrPdiReqNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-pdi-requests/{dlrPdiReqNo}/approve")]
    public async Task<IActionResult> ApprovePDIRequest(string dlrPdiReqNo, [FromBody] Wave9RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await pdiRequestService.ApproveDLAsync(dlrPdiReqNo, req?.Remark, CurrentUser)));

    [HttpDelete("dlr-pdi-requests/{dlrPdiReqNo}")]
    public async Task<IActionResult> DeletePDIRequest(string dlrPdiReqNo)
        => await ExecAsync(async () => { await pdiRequestService.DeleteDLAsync(dlrPdiReqNo, CurrentUser); return Ok(new { deleted = dlrPdiReqNo }); });

    [HttpGet("dlr-pdi-requests/export")]
    public async Task<IActionResult> ExportPDIRequests([FromQuery] DlrPDIRequestSearchFilter filter)
        => File(await pdiRequestService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_PDIRequest_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public class Wave9FileReq
{
    public string? FileName { get; set; }
}

public class Wave9RemarkReq
{
    public string? Remark { get; set; }
}
