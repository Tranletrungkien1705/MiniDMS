using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 10 (8 controller từ 2023.3.DMS.Sales):
/// - DlrContractCancelController (Dlr_ContractCancel)
/// - DlrCtrCancelMinutesController (DMS40_DlrCtr_CancelMinutes)
/// - DlrCAController (Dlr_CA)
/// - DlrStorageLocalController (Dlr_StorageLocal)
/// - DLSDealerCustomerController (DLS_DealerCustomer)
/// - StoRearrangeCBController (Sto_RearrangeCB)
/// - StoTranspReqDTController (Sto_TranspReq_DongThung)
/// - PmtTransportInsController (Pmt_TransportIns)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave10Controller(
    IDlrContractCancelService contractCancelService,
    IDlrCtrCancelMinutesService cancelMinutesService,
    IDlrCAService dlrCAService,
    IDlrStorageLocalService storageLocalService,
    IDlsDealerCustomerService dealerCustomerService,
    IStoRearrangeCBService rearrangeCBService,
    IStoTranspReqDTService transpReqDTService,
    IPmtTransportInsService transportInsService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    private static readonly string[] HqRoleNames = ["Admin", "admin", "HQ_Admin", "HQ_Manager", "HQ_Staff", "Finance", "Accounting"];
    private bool IsHqAdminUser => HqRoleNames.Any(User.IsInRole);

    // ═══════════════════════════════════════════════════════════════════════
    // 1. Dlr_ContractCancel — port 1:1 DlrContractCancelController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-contract-cancels")]
    public async Task<IActionResult> SearchContractCancels([FromQuery] DlrContractCancelSearchFilter filter)
        => await ExecAsync(async () => Ok(await contractCancelService.SearchAsync(filter)));

    [HttpGet("dlr-contract-cancels/seq")]
    public async Task<IActionResult> GetSeqContractCancel()
        => await ExecAsync(async () => Ok(new { contractCNo = await contractCancelService.GetSeqAsync() }));

    [HttpGet("dlr-contract-cancels/{contractCNo}")]
    public async Task<IActionResult> GetContractCancel(string contractCNo)
        => await ExecAsync(async () =>
        {
            var e = await contractCancelService.GetByContractCNoAsync(contractCNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_ContractCancel_CheckDB_ContractCNoNotFound", error = $"Không tìm thấy đề nghị hủy '{contractCNo}'." });
            return Ok(e);
        });

    [HttpPost("dlr-contract-cancels")]
    public async Task<IActionResult> CreateContractCancel([FromBody] DlrContractCancelCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await contractCancelService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetContractCancel), new { contractCNo = created.ContractCNo }, created);
        });

    [HttpGet("dlr-contract-cancels/export")]
    public async Task<IActionResult> ExportContractCancels([FromQuery] DlrContractCancelSearchFilter filter)
        => File(await contractCancelService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_ContractCancel_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. DMS40_DlrCtr_CancelMinutes — port 1:1 DlrCtrCancelMinutesController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-ctr-cancel-minutes")]
    public async Task<IActionResult> SearchCancelMinutes([FromQuery] DlrCtrCancelMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await cancelMinutesService.SearchAsync(filter)));

    [HttpGet("dlr-ctr-cancel-minutes/seq")]
    public async Task<IActionResult> GetSeqCancelMinutes()
        => await ExecAsync(async () => Ok(new { cancelMinutesNo = await cancelMinutesService.GetSeqAsync() }));

    [HttpGet("dlr-ctr-cancel-minutes/{cancelMinutesNo}")]
    public async Task<IActionResult> GetCancelMinutes(string cancelMinutesNo)
        => await ExecAsync(async () =>
        {
            var e = await cancelMinutesService.GetByNoAsync(cancelMinutesNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", error = $"Không tìm thấy biên bản hủy '{cancelMinutesNo}'." });
            return Ok(e);
        });

    [HttpPost("dlr-ctr-cancel-minutes")]
    public async Task<IActionResult> CreateCancelMinutes([FromBody] DlrCtrCancelMinutesCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await cancelMinutesService.CreateDLAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetCancelMinutes), new { cancelMinutesNo = created.CancelMinutesNo }, created);
        });

    [HttpPost("dlr-ctr-cancel-minutes/{cancelMinutesNo}/approve-dl")]
    public async Task<IActionResult> ApproveDLCancelMinutes(string cancelMinutesNo, [FromBody] Wave10FileReq req)
        => await ExecAsync(async () => Ok(await cancelMinutesService.ApproveDLAsync(cancelMinutesNo, req?.FileName ?? "", CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-ctr-cancel-minutes/{cancelMinutesNo}/approve1-hq")]
    public async Task<IActionResult> Approve1HQCancelMinutes(string cancelMinutesNo)
        => await ExecAsync(async () => Ok(await cancelMinutesService.Approve1HQAsync(cancelMinutesNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-ctr-cancel-minutes/{cancelMinutesNo}/approve2-hq")]
    public async Task<IActionResult> Approve2HQCancelMinutes(string cancelMinutesNo, [FromBody] Wave10FileReq req)
        => await ExecAsync(async () => Ok(await cancelMinutesService.Approve2HQAsync(cancelMinutesNo, req?.FileName ?? "", CurrentUser)));

    [HttpPost("dlr-ctr-cancel-minutes/{cancelMinutesNo}/cancel-dl")]
    public async Task<IActionResult> CancelDLCancelMinutes(string cancelMinutesNo)
        => await ExecAsync(async () => Ok(await cancelMinutesService.CancelDLAsync(cancelMinutesNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("dlr-ctr-cancel-minutes/{cancelMinutesNo}/reject-hq")]
    public async Task<IActionResult> RejectHQCancelMinutes(string cancelMinutesNo)
        => await ExecAsync(async () => Ok(await cancelMinutesService.RejectHQAsync(cancelMinutesNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpDelete("dlr-ctr-cancel-minutes/{cancelMinutesNo}")]
    public async Task<IActionResult> DeleteCancelMinutes(string cancelMinutesNo)
        => await ExecAsync(async () => { await cancelMinutesService.DeleteDLAsync(cancelMinutesNo, CurrentUser); return Ok(new { deleted = cancelMinutesNo }); });

    [HttpGet("dlr-ctr-cancel-minutes/export")]
    public async Task<IActionResult> ExportCancelMinutes([FromQuery] DlrCtrCancelMinutesSearchFilter filter)
        => File(await cancelMinutesService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DMS40_DlrCtr_CancelMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. Dlr_CA — port 1:1 DlrCAController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-cas")]
    public async Task<IActionResult> SearchDlrCAs([FromQuery] DlrCASearchFilter filter)
        => await ExecAsync(async () => Ok(await dlrCAService.SearchAsync(filter)));

    [HttpGet("dlr-cas/active")]
    public async Task<IActionResult> GetAllActiveDlrCAs()
        => await ExecAsync(async () => Ok(await dlrCAService.GetAllActiveAsync()));

    [HttpGet("dlr-cas/{autoId}")]
    public async Task<IActionResult> GetDlrCA(string autoId)
        => await ExecAsync(async () =>
        {
            var e = await dlrCAService.GetByAutoIdAsync(autoId);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_CA_CheckDB_AutoIdNotFound", error = $"Không tìm thấy CA '{autoId}'." });
            return Ok(e);
        });

    [HttpPost("dlr-cas/check-esign")]
    public async Task<IActionResult> CheckESign([FromBody] DlrCACheckESignReq req)
        => await ExecAsync(async () => Ok(await dlrCAService.CheckESignAsync(req)));

    [HttpPost("dlr-cas")]
    public async Task<IActionResult> CreateDlrCA([FromBody] DlrCACreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await dlrCAService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDlrCA), new { autoId = created.AutoId }, created);
        });

    [HttpPut("dlr-cas/{autoId}")]
    public async Task<IActionResult> UpdateDlrCA(string autoId, [FromBody] DlrCAUpdateReq req)
        => await ExecAsync(async () => Ok(await dlrCAService.UpdateAsync(autoId, req, CurrentUser)));

    [HttpDelete("dlr-cas/{autoId}")]
    public async Task<IActionResult> DeleteDlrCA(string autoId)
        => await ExecAsync(async () => { await dlrCAService.DeleteAsync(autoId); return Ok(new { deleted = autoId }); });

    [HttpPost("dlr-cas/delete-multiple")]
    public async Task<IActionResult> DeleteMultipleDlrCAs([FromBody] List<string> autoIds)
        => await ExecAsync(async () => Ok(new { deletedCount = await dlrCAService.DeleteMultipleAsync(autoIds) }));

    [HttpGet("dlr-cas/export")]
    public async Task<IActionResult> ExportDlrCAs([FromQuery] DlrCASearchFilter filter)
        => File(await dlrCAService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_CA_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. Dlr_StorageLocal — port 1:1 DlrStorageLocalController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dlr-storage-locals")]
    public async Task<IActionResult> SearchStorageLocals([FromQuery] DlrStorageLocalSearchFilter filter)
        => await ExecAsync(async () => Ok(await storageLocalService.SearchAsync(filter)));

    [HttpGet("dlr-storage-locals/active")]
    public async Task<IActionResult> GetAllActiveStorageLocals([FromQuery] string? dealerCode)
        => await ExecAsync(async () => Ok(await storageLocalService.GetAllActiveAsync(dealerCode)));

    [HttpGet("dlr-storage-locals/{storageCode}/{dealerCode}")]
    public async Task<IActionResult> GetStorageLocal(string storageCode, string dealerCode)
        => await ExecAsync(async () =>
        {
            var e = await storageLocalService.GetByKeyAsync(storageCode, dealerCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Dlr_StorageLocal_CheckDB_StorageGlobalNotFound", error = $"Không tìm thấy kho '{storageCode}' của đại lý '{dealerCode}'." });
            return Ok(e);
        });

    [HttpPost("dlr-storage-locals")]
    public async Task<IActionResult> CreateStorageLocal([FromBody] DlrStorageLocalCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await storageLocalService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetStorageLocal), new { storageCode = created.StorageCode, dealerCode = created.DealerCode }, created);
        });

    [HttpPut("dlr-storage-locals/{storageCode}/{dealerCode}")]
    public async Task<IActionResult> UpdateStorageLocal(string storageCode, string dealerCode, [FromBody] DlrStorageLocalUpdateReq req)
        => await ExecAsync(async () => Ok(await storageLocalService.UpdateAsync(storageCode, dealerCode, req, CurrentUser)));

    [HttpDelete("dlr-storage-locals/{storageCode}/{dealerCode}")]
    public async Task<IActionResult> DeleteStorageLocal(string storageCode, string dealerCode)
        => await ExecAsync(async () => { await storageLocalService.DeleteAsync(storageCode, dealerCode); return Ok(new { deleted = $"{storageCode}/{dealerCode}" }); });

    [HttpPost("dlr-storage-locals/delete-multiple")]
    public async Task<IActionResult> DeleteMultipleStorageLocals([FromBody] List<DlrStorageLocalKey> keys)
        => await ExecAsync(async () => Ok(new { deletedCount = await storageLocalService.DeleteMultipleAsync(keys) }));

    [HttpGet("dlr-storage-locals/export")]
    public async Task<IActionResult> ExportStorageLocals([FromQuery] DlrStorageLocalSearchFilter filter)
        => File(await storageLocalService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Dlr_StorageLocal_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. DLS_DealerCustomer — port 1:1 DLSDealerCustomerController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("dls-dealer-customers")]
    public async Task<IActionResult> SearchDealerCustomers([FromQuery] DlsDealerCustomerSearchFilter filter)
        => await ExecAsync(async () => Ok(await dealerCustomerService.SearchAsync(filter)));

    [HttpGet("dls-dealer-customers/search-os")]
    public async Task<IActionResult> SearchOSDealerCustomers([FromQuery] string dealerCode, [FromQuery] string? phoneNo, [FromQuery] string? idCardNo)
        => await ExecAsync(async () => Ok(await dealerCustomerService.SearchOSAsync(dealerCode, phoneNo, idCardNo)));

    [HttpGet("dls-dealer-customers/seq")]
    public async Task<IActionResult> GetSeqDealerCustomer()
        => await ExecAsync(async () => Ok(new { customerCode = await dealerCustomerService.GetSeqAsync() }));

    [HttpGet("dls-dealer-customers/by-dealer/{dealerCode}")]
    public async Task<IActionResult> GetAllByDealerCode(string dealerCode)
        => await ExecAsync(async () => Ok(await dealerCustomerService.GetAllByDealerCodeAsync(dealerCode)));

    [HttpGet("dls-dealer-customers/{customerCode}")]
    public async Task<IActionResult> GetDealerCustomer(string customerCode)
        => await ExecAsync(async () =>
        {
            var e = await dealerCustomerService.GetByCustomerCodeAsync(customerCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.DLS_DealerCustomer_CheckDB_CustomerCodeNotFound", error = $"Không tìm thấy khách hàng '{customerCode}'." });
            return Ok(e);
        });

    [HttpPost("dls-dealer-customers")]
    public async Task<IActionResult> CreateDealerCustomer([FromBody] DlsDealerCustomerCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await dealerCustomerService.CreateAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetDealerCustomer), new { customerCode = created.CustomerCode }, created);
        });

    [HttpPut("dls-dealer-customers/{customerCode}")]
    public async Task<IActionResult> UpdateDealerCustomer(string customerCode, [FromBody] DlsDealerCustomerUpdateReq req)
        => await ExecAsync(async () => Ok(await dealerCustomerService.UpdateAsync(customerCode, req, CurrentUser, isAdmin: false)));

    [HttpPut("dls-dealer-customers/{customerCode}/admin")]
    public async Task<IActionResult> UpdateAdminDealerCustomer(string customerCode, [FromBody] DlsDealerCustomerUpdateReq req)
        => await ExecAsync(async () => Ok(await dealerCustomerService.UpdateAsync(customerCode, req, CurrentUser, isAdmin: IsHqAdminUser)));

    [HttpDelete("dls-dealer-customers/{customerCode}")]
    public async Task<IActionResult> DeleteDealerCustomer(string customerCode)
        => await ExecAsync(async () => { await dealerCustomerService.DeleteAsync(customerCode); return Ok(new { deleted = customerCode }); });

    [HttpGet("dls-dealer-customers/export")]
    public async Task<IActionResult> ExportDealerCustomers([FromQuery] DlsDealerCustomerSearchFilter filter)
        => File(await dealerCustomerService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DLS_DealerCustomer_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. Sto_RearrangeCB — port 1:1 StoRearrangeCBController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-rearrange-cbs")]
    public async Task<IActionResult> SearchStoRearrangeCBs([FromQuery] StoRearrangeCBSearchFilter filter)
        => await ExecAsync(async () => Ok(await rearrangeCBService.SearchAsync(filter)));

    [HttpGet("sto-rearrange-cbs/seq")]
    public async Task<IActionResult> GetSeqStoRearrangeCB()
        => await ExecAsync(async () => Ok(new { stoRearCBNo = await rearrangeCBService.GetSeqAsync() }));

    [HttpGet("sto-rearrange-cbs/{stoRearCBNo}")]
    public async Task<IActionResult> GetStoRearrangeCB(string stoRearCBNo)
        => await ExecAsync(async () =>
        {
            var e = await rearrangeCBService.GetByNoAsync(stoRearCBNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_StorageStoRearCBNotFound", error = $"Không tìm thấy lệnh ĐC đóng thùng '{stoRearCBNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-rearrange-cbs")]
    public async Task<IActionResult> CreateStoRearrangeCB([FromBody] StoRearrangeCBCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await rearrangeCBService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetStoRearrangeCB), new { stoRearCBNo = created.StoRearCBNo }, created);
        });

    [HttpPut("sto-rearrange-cbs/{stoRearCBNo}/detail")]
    public async Task<IActionResult> DetailUpdateStoRearrangeCB(string stoRearCBNo, [FromBody] StoRearrangeCBDetailUpdateReq req)
        => await ExecAsync(async () => Ok(await rearrangeCBService.DetailUpdateHQAsync(stoRearCBNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-rearrange-cbs/{stoRearCBNo}/approve")]
    public async Task<IActionResult> ApproveStoRearrangeCB(string stoRearCBNo)
        => await ExecAsync(async () => Ok(await rearrangeCBService.ApproveHQAsync(stoRearCBNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-rearrange-cbs/{stoRearCBNo}/reject")]
    public async Task<IActionResult> RejectStoRearrangeCB(string stoRearCBNo, [FromBody] Wave10RemarkReq? req = null)
        => await ExecAsync(async () => Ok(await rearrangeCBService.RejectHQAsync(stoRearCBNo, req?.Remark, CurrentUser)));

    [HttpGet("sto-rearrange-cbs/export")]
    public async Task<IActionResult> ExportStoRearrangeCBs([FromQuery] StoRearrangeCBSearchFilter filter)
        => File(await rearrangeCBService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_RearrangeCB_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 7. Sto_TranspReq (Đóng thùng) — port 1:1 StoTranspReqDTController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("sto-transp-req-dts")]
    public async Task<IActionResult> SearchStoTranspReqDTs([FromQuery] StoTranspReqDTSearchFilter filter)
        => await ExecAsync(async () => Ok(await transpReqDTService.SearchAsync(filter)));

    [HttpGet("sto-transp-req-dts/seq")]
    public async Task<IActionResult> GetSeqStoTranspReqDT()
        => await ExecAsync(async () => Ok(new { transpReqNo = await transpReqDTService.GetSeqAsync() }));

    [HttpGet("sto-transp-req-dts/{transpReqNo}")]
    public async Task<IActionResult> GetStoTranspReqDT(string transpReqNo)
        => await ExecAsync(async () =>
        {
            var e = await transpReqDTService.GetByTranspReqNoAsync(transpReqNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", error = $"Không tìm thấy YCVT đóng thùng '{transpReqNo}'." });
            return Ok(e);
        });

    [HttpPost("sto-transp-req-dts")]
    public async Task<IActionResult> CreateStoTranspReqDT([FromBody] StoTranspReqDTCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await transpReqDTService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetStoTranspReqDT), new { transpReqNo = created.TranspReqNo }, created);
        });

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-transp-req-dts/{transpReqNo}/approve")]
    public async Task<IActionResult> ApproveStoTranspReqDT(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqDTService.ApproveHQAsync(transpReqNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("sto-transp-req-dts/{transpReqNo}/reject")]
    public async Task<IActionResult> RejectStoTranspReqDT(string transpReqNo)
        => await ExecAsync(async () => Ok(await transpReqDTService.RejectHQAsync(transpReqNo, CurrentUser)));

    [HttpDelete("sto-transp-req-dts/{transpReqNo}/details/{vin}")]
    public async Task<IActionResult> DeleteDtlStoTranspReqDT(string transpReqNo, string vin)
        => await ExecAsync(async () => { await transpReqDTService.DeleteDtlHQAsync(transpReqNo, vin, CurrentUser); return Ok(new { deletedVin = vin }); });

    [HttpGet("sto-transp-req-dts/{transpReqNo}/load-bbgn")]
    public async Task<IActionResult> LoadForBBGN(string transpReqNo, [FromQuery] string vin)
        => await ExecAsync(async () => Ok(await transpReqDTService.LoadForBBGNHQAsync(transpReqNo, vin)));

    [HttpGet("sto-transp-req-dts/export")]
    public async Task<IActionResult> ExportStoTranspReqDTs([FromQuery] StoTranspReqDTSearchFilter filter)
        => File(await transpReqDTService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_TranspReqDT_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 8. Pmt_TransportIns — port 1:1 PmtTransportInsController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("pmt-transport-ins")]
    public async Task<IActionResult> SearchPmtTransportIns([FromQuery] PmtTransportInsSearchFilter filter)
        => await ExecAsync(async () => Ok(await transportInsService.SearchAsync(filter)));

    [HttpGet("pmt-transport-ins/seq")]
    public async Task<IActionResult> GetSeqPmtTransportIns()
        => await ExecAsync(async () => Ok(new { transportInsNo = await transportInsService.GetSeqAsync() }));

    [HttpGet("pmt-transport-ins/{transportInsNo}")]
    public async Task<IActionResult> GetPmtTransportIns(string transportInsNo)
        => await ExecAsync(async () =>
        {
            var e = await transportInsService.GetByNoAsync(transportInsNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", error = $"Không tìm thấy chứng từ '{transportInsNo}'." });
            return Ok(e);
        });

    [HttpPost("pmt-transport-ins")]
    public async Task<IActionResult> CreatePmtTransportIns([FromBody] PmtTransportInsCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await transportInsService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPmtTransportIns), new { transportInsNo = created.TransportInsNo }, created);
        });

    [HttpPut("pmt-transport-ins/{transportInsNo}")]
    public async Task<IActionResult> UpdatePmtTransportIns(string transportInsNo, [FromBody] PmtTransportInsUpdateReq req)
        => await ExecAsync(async () => Ok(await transportInsService.UpdateHQAsync(transportInsNo, req, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-transport-ins/{transportInsNo}/approve1")]
    public async Task<IActionResult> Approve1PmtTransportIns(string transportInsNo)
        => await ExecAsync(async () => Ok(await transportInsService.Approve1HQAsync(transportInsNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-transport-ins/{transportInsNo}/approve2")]
    public async Task<IActionResult> Approve2PmtTransportIns(string transportInsNo)
        => await ExecAsync(async () => Ok(await transportInsService.Approve2HQAsync(transportInsNo, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-transport-ins/{transportInsNo}/tcms-sign")]
    public async Task<IActionResult> TCMSSignPmtTransportIns(string transportInsNo, [FromBody] Wave10FileReq? req = null)
        => await ExecAsync(async () => Ok(await transportInsService.TCMSApproveAndSignHQAsync(transportInsNo, req?.FileName, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("pmt-transport-ins/{transportInsNo}/htv-sign")]
    public async Task<IActionResult> HTVSignPmtTransportIns(string transportInsNo, [FromBody] Wave10FileReq? req = null)
        => await ExecAsync(async () => Ok(await transportInsService.HTVApproveAndSignHQAsync(transportInsNo, req?.FileName, CurrentUser)));

    [HttpPost("pmt-transport-ins/{transportInsNo}/cancel")]
    public async Task<IActionResult> CancelPmtTransportIns(string transportInsNo)
        => await ExecAsync(async () => Ok(await transportInsService.CancelHQAsync(transportInsNo, CurrentUser)));

    [HttpDelete("pmt-transport-ins/{transportInsNo}")]
    public async Task<IActionResult> DeletePmtTransportIns(string transportInsNo)
        => await ExecAsync(async () => { await transportInsService.DeleteHQAsync(transportInsNo); return Ok(new { deleted = transportInsNo }); });

    [HttpGet("pmt-transport-ins/export")]
    public async Task<IActionResult> ExportPmtTransportIns([FromQuery] PmtTransportInsSearchFilter filter)
        => File(await transportInsService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pmt_TransportIns_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public class Wave10FileReq
{
    public string? FileName { get; set; }
}

public class Wave10RemarkReq
{
    public string? Remark { get; set; }
}
