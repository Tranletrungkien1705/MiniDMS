using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Wave 7 (8 controller từ 2023.3.DMS.Sales):
/// - AutoMapVINController (Auto_MapVIN)
/// - BPLBusinessPlanController (BPL_BusinessPlan)
/// - CTContractOverseaController (CT_ContractOversea)
/// - CTLCController (CT_LC)
/// - CTPackingListController (CT_PackingList)
/// - CTTKHQController (CT_TKHQ)
/// - CarBankBillMinutesController (Car_BankBillMinutes)
/// - CarCancelController (Car_Car Cancel Mng)
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiWave7Controller(
    IAutoMapVinService autoMapVinService,
    IBplBusinessPlanService bplService,
    ICtContractOverseaService contractOverseaService,
    ICtLcService lcService,
    ICtPackingListService packingListService,
    ICtTkhqService tkhqService,
    ICarBankBillMinutesService bankBillService,
    ICarCancelService carCancelService) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. Auto_MapVIN — port 1:1 AutoMapVINController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("auto-mapvin")]
    public async Task<IActionResult> SearchAutoMapVin([FromQuery] AutoMapVinSearchFilter filter)
        => await ExecAsync(async () => Ok(await autoMapVinService.SearchAsync(filter)));

    [HttpGet("auto-mapvin/seq")]
    public async Task<IActionResult> GetSeqAutoMapVin()
        => await ExecAsync(async () => Ok(new { atmvNo = await autoMapVinService.GetSeqAsync() }));

    [HttpGet("auto-mapvin/{atmvNo}")]
    public async Task<IActionResult> GetAutoMapVin(string atmvNo)
        => await ExecAsync(async () =>
        {
            var e = await autoMapVinService.GetByATMVNoAsync(atmvNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.AutoMapVINExportMapVINDetail_Input_Auto_MapVINNotFound", error = $"Không tìm thấy đợt MapVIN '{atmvNo}'." });
            return Ok(e);
        });

    [HttpPost("auto-mapvin/run")]
    public async Task<IActionResult> RunAutoMapVin([FromBody] AutoMapVinCreateReq req)
        => await ExecAsync(async () => Ok(await autoMapVinService.RunStepAsync(req.ATMVNo, req.ATMVType, CurrentUser, req)));

    [HttpPost("auto-mapvin/{atmvNo}/quota-main")]
    public async Task<IActionResult> QuotaMainCalcHQ(string atmvNo)
        => await ExecAsync(async () => Ok(await autoMapVinService.RunStepAsync(atmvNo, AutoMapVinConst.AtmvType.SupplyDistributionSum, CurrentUser)));

    [HttpPost("auto-mapvin/{atmvNo}/quota-remain1")]
    public async Task<IActionResult> QuotaRemain1CalcHQ(string atmvNo)
        => await ExecAsync(async () => Ok(await autoMapVinService.RunStepAsync(atmvNo, AutoMapVinConst.AtmvType.SupplyRemain1Sum, CurrentUser)));

    [HttpPost("auto-mapvin/{atmvNo}/quota-remain2")]
    public async Task<IActionResult> QuotaRemain2CalcHQ(string atmvNo)
        => await ExecAsync(async () => Ok(await autoMapVinService.RunStepAsync(atmvNo, AutoMapVinConst.AtmvType.SupplyRemain2Sum, CurrentUser)));

    [HttpPost("auto-mapvin/{atmvNo}/song-first")]
    public async Task<IActionResult> MapVinSongFirstHQ(string atmvNo)
        => await ExecAsync(async () => Ok(await autoMapVinService.RunStepAsync(atmvNo, AutoMapVinConst.AtmvType.SONGFirst, CurrentUser)));

    [HttpPost("auto-mapvin/{atmvNo}/map")]
    public async Task<IActionResult> MapVinHQ(string atmvNo, [FromQuery] string atmvType = AutoMapVinConst.AtmvType.Normal)
        => await ExecAsync(async () => Ok(await autoMapVinService.RunStepAsync(atmvNo, atmvType, CurrentUser)));

    [HttpGet("auto-mapvin/export")]
    public async Task<IActionResult> ExportAutoMapVin([FromQuery] AutoMapVinSearchFilter filter)
        => File(await autoMapVinService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Auto_MapVIN_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 2. BPL_BusinessPlan — port 1:1 BPLBusinessPlanController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("business-plans")]
    public async Task<IActionResult> SearchBusinessPlans([FromQuery] BplBusinessPlanSearchFilter filter)
        => await ExecAsync(async () => Ok(await bplService.SearchAsync(filter)));

    [HttpGet("business-plans/seq")]
    public async Task<IActionResult> GetSeqBusinessPlan()
        => await ExecAsync(async () => Ok(new { businessPlanCode = await bplService.GetSeqAsync() }));

    [HttpGet("business-plans/calc")]
    public async Task<IActionResult> CalcBusinessPlan([FromQuery] string dealerCode = "VS058", [FromQuery] string yearPlan = "")
        => await ExecAsync(async () => Ok(await bplService.CalcBusinessPlanDLAsync(dealerCode, string.IsNullOrWhiteSpace(yearPlan) ? DateTime.Today.Year.ToString() : yearPlan)));

    [HttpGet("business-plans/{businessPlanCode}")]
    public async Task<IActionResult> GetBusinessPlan(string businessPlanCode)
        => await ExecAsync(async () =>
        {
            var e = await bplService.GetByCodeAsync(businessPlanCode);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_BusinessPlanCodeNotFound", error = $"Không tìm thấy kế hoạch '{businessPlanCode}'." });
            return Ok(e);
        });

    [HttpPost("business-plans")]
    public async Task<IActionResult> CreateBusinessPlan([FromBody] BplBusinessPlanCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await bplService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetBusinessPlan), new { businessPlanCode = created.BusinessPlanCode }, created);
        });

    [HttpPut("business-plans/{businessPlanCode}")]
    public async Task<IActionResult> UpdateBusinessPlan(string businessPlanCode, [FromBody] BplBusinessPlanUpdateReq req)
        => await ExecAsync(async () => Ok(await bplService.UpdateDLAsync(businessPlanCode, req, CurrentUser)));

    [HttpPost("business-plans/{businessPlanCode}/approve1")]
    public async Task<IActionResult> Approve1BusinessPlan(string businessPlanCode, [FromQuery] int timesPlan = 1)
        => await ExecAsync(async () => Ok(await bplService.Approve1HQAsync(businessPlanCode, timesPlan, CurrentUser)));

    [HttpPost("business-plans/{businessPlanCode}/approve2")]
    public async Task<IActionResult> Approve2BusinessPlan(string businessPlanCode)
        => await ExecAsync(async () => Ok(await bplService.Approve2HQAsync(businessPlanCode, CurrentUser)));

    [HttpPost("business-plans/{businessPlanCode}/unapprove")]
    public async Task<IActionResult> UnApproveBusinessPlan(string businessPlanCode)
        => await ExecAsync(async () => Ok(await bplService.UnApproveHQAsync(businessPlanCode, CurrentUser)));

    [HttpDelete("business-plans/{businessPlanCode}")]
    public async Task<IActionResult> DeleteBusinessPlan(string businessPlanCode)
        => await ExecAsync(async () =>
        {
            await bplService.DeleteDLAsync(businessPlanCode, CurrentUser);
            return Ok(new { deleted = businessPlanCode });
        });

    [HttpGet("business-plans/export")]
    public async Task<IActionResult> ExportBusinessPlans([FromQuery] BplBusinessPlanSearchFilter filter)
        => File(await bplService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BPL_BusinessPlan_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 3. CT_ContractOversea — port 1:1 CTContractOverseaController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("contracts-oversea")]
    public async Task<IActionResult> SearchContractsOversea([FromQuery] CtContractOverseaSearchFilter filter)
        => await ExecAsync(async () => Ok(await contractOverseaService.SearchAsync(filter)));

    [HttpGet("contracts-oversea/all")]
    public async Task<IActionResult> SearchAllContractsOversea()
        => await ExecAsync(async () => Ok(await contractOverseaService.SearchAllAsync()));

    [HttpGet("contracts-oversea/{contractNo}")]
    public async Task<IActionResult> GetContractOversea(string contractNo)
        => await ExecAsync(async () =>
        {
            var e = await contractOverseaService.GetByContractNoAsync(contractNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_ContractCTOverseaNotFound", error = $"Không tìm thấy hợp đồng ngoại '{contractNo}'." });
            return Ok(e);
        });

    [HttpPost("contracts-oversea")]
    public async Task<IActionResult> CreateContractOversea([FromBody] CtContractOverseaCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await contractOverseaService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetContractOversea), new { contractNo = created.ContractNo }, created);
        });

    [HttpDelete("contracts-oversea/{contractNo}")]
    public async Task<IActionResult> DeleteContractOversea(string contractNo)
        => await ExecAsync(async () =>
        {
            await contractOverseaService.DeleteHQAsync(contractNo, CurrentUser);
            return Ok(new { deleted = contractNo });
        });

    [HttpGet("contracts-oversea/export")]
    public async Task<IActionResult> ExportContractsOversea([FromQuery] CtContractOverseaSearchFilter filter)
        => File(await contractOverseaService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_ContractOversea_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 4. CT_LC — port 1:1 CTLCController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("lcs")]
    public async Task<IActionResult> SearchLcs([FromQuery] CtLcSearchFilter filter)
        => await ExecAsync(async () => Ok(await lcService.SearchAsync(filter)));

    [HttpGet("lcs/all")]
    public async Task<IActionResult> SearchAllLcs()
        => await ExecAsync(async () => Ok(await lcService.SearchAllAsync()));

    [HttpGet("lcs/{lcNo}")]
    public async Task<IActionResult> GetLc(string lcNo)
        => await ExecAsync(async () =>
        {
            var e = await lcService.GetByLCNoAsync(lcNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_ContractLCNotFound", error = $"Không tìm thấy LC '{lcNo}'." });
            return Ok(e);
        });

    [HttpPost("lcs")]
    public async Task<IActionResult> CreateLc([FromBody] CtLcCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await lcService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetLc), new { lcNo = created.LCNo }, created);
        });

    [HttpDelete("lcs/{lcNo}")]
    public async Task<IActionResult> DeleteLc(string lcNo)
        => await ExecAsync(async () =>
        {
            await lcService.DeleteHQAsync(lcNo, CurrentUser);
            return Ok(new { deleted = lcNo });
        });

    [HttpGet("lcs/export")]
    public async Task<IActionResult> ExportLcs([FromQuery] CtLcSearchFilter filter)
        => File(await lcService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_LC_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 5. CT_PackingList — port 1:1 CTPackingListController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("packing-lists")]
    public async Task<IActionResult> SearchPackingLists([FromQuery] CtPackingListSearchFilter filter)
        => await ExecAsync(async () => Ok(await packingListService.SearchAsync(filter)));

    [HttpGet("packing-lists/seq")]
    public async Task<IActionResult> GetSeqPackingList()
        => await ExecAsync(async () => Ok(new { packingListNo = await packingListService.GetSeqAsync() }));

    [HttpGet("packing-lists/{packingListNo}")]
    public async Task<IActionResult> GetPackingList(string packingListNo)
        => await ExecAsync(async () =>
        {
            var e = await packingListService.GetByPackingListNoAsync(packingListNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CT_PackingList_Get_HQ", error = $"Không tìm thấy Packing List '{packingListNo}'." });
            return Ok(e);
        });

    [HttpPost("packing-lists")]
    public async Task<IActionResult> CreatePackingList([FromBody] CtPackingListCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await packingListService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetPackingList), new { packingListNo = created.PackingList.PackingListNo }, created);
        });

    [HttpPost("packing-lists/auto")]
    public async Task<IActionResult> CreateAutoPackingList([FromBody] CtPackingListCreateReq req)
        => await ExecAsync(async () => Ok(await packingListService.CreateAutoHQAsync(req, CurrentUser)));

    [HttpPost("packing-lists/{packingListNo}/ship-date")]
    public async Task<IActionResult> UpdateShipDate(string packingListNo, [FromBody] PackingListShipDateReq req)
        => await ExecAsync(async () => Ok(await packingListService.UpdateShipDateHQAsync(packingListNo, req.ShippingDateStart, req.ShippingDateEnd, CurrentUser)));

    [HttpPost("packing-lists/{packingListNo}/ship-date-expect")]
    public async Task<IActionResult> UpdateShipDateExpect(string packingListNo, [FromBody] PackingListShipDateExpectReq req)
        => await ExecAsync(async () => Ok(await packingListService.UpdateShipDateExpectHQAsync(packingListNo, req.ShippingDateEndExpected, CurrentUser)));

    [HttpPost("packing-lists/vin-status")]
    public async Task<IActionResult> UpdateVinStatus([FromBody] PackingListVinStatusReq req)
        => await ExecAsync(async () => Ok(await packingListService.UpdateVINStatusHQAsync(req.VIN, req.FlagRepair, req.RepairRemark, CurrentUser)));

    [HttpDelete("packing-lists/{packingListNo}")]
    public async Task<IActionResult> DeletePackingList(string packingListNo)
        => await ExecAsync(async () =>
        {
            await packingListService.DeleteHQAsync(packingListNo, CurrentUser);
            return Ok(new { deleted = packingListNo });
        });

    [HttpGet("packing-lists/export")]
    public async Task<IActionResult> ExportPackingLists([FromQuery] CtPackingListSearchFilter filter)
        => File(await packingListService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_PackingList_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 6. CT_TKHQ — port 1:1 CTTKHQController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("tkhqs")]
    public async Task<IActionResult> SearchTkhqs([FromQuery] CtTkhqSearchFilter filter)
        => await ExecAsync(async () => Ok(await tkhqService.SearchAsync(filter)));

    [HttpGet("tkhqs/{declarationNo}")]
    public async Task<IActionResult> GetTkhq(string declarationNo)
        => await ExecAsync(async () =>
        {
            var e = await tkhqService.GetByDeclarationNoAsync(declarationNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_ContractTKHQNotFound", error = $"Không tìm thấy tờ khai '{declarationNo}'." });
            return Ok(e);
        });

    [HttpPost("tkhqs")]
    public async Task<IActionResult> CreateTkhq([FromBody] CtTkhqCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await tkhqService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetTkhq), new { declarationNo = created.Tkhq.DeclarationNo }, created);
        });

    [HttpPost("tkhqs/tax-payment-date")]
    public async Task<IActionResult> UpdateTaxPaymentDate([FromBody] List<CtTkhqTaxPaymentItem> items)
        => await ExecAsync(async () => Ok(await tkhqService.UpdateTaxPaymentDateHQAsync(items, CurrentUser)));

    [HttpDelete("tkhqs/{declarationNo}")]
    public async Task<IActionResult> DeleteTkhq(string declarationNo)
        => await ExecAsync(async () =>
        {
            await tkhqService.DeleteHQAsync(declarationNo, CurrentUser);
            return Ok(new { deleted = declarationNo });
        });

    [HttpGet("tkhqs/export")]
    public async Task<IActionResult> ExportTkhqs([FromQuery] CtTkhqSearchFilter filter)
        => File(await tkhqService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CT_TKHQ_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 7. Car_BankBillMinutes — port 1:1 CarBankBillMinutesController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("bank-bill-minutes")]
    public async Task<IActionResult> SearchBankBillMinutes([FromQuery] CarBankBillMinutesSearchFilter filter)
        => await ExecAsync(async () => Ok(await bankBillService.SearchAsync(filter)));

    [HttpGet("bank-bill-minutes/seq")]
    public async Task<IActionResult> GetSeqBankBillMinutes()
        => await ExecAsync(async () => Ok(new { bankBillMnNo = await bankBillService.GetSeqAsync() }));

    [HttpGet("bank-bill-minutes/{bankBillMnNo}")]
    public async Task<IActionResult> GetBankBillMinutes(string bankBillMnNo)
        => await ExecAsync(async () =>
        {
            var e = await bankBillService.GetByBankBillMnNoAsync(bankBillMnNo);
            if (e == null) return NotFound(new { errorCode = "ErridNDMSSales.Car_BankBillMinutes_CheckDB_BankBillMinutesNotFound", error = $"Không tìm thấy biên bản '{bankBillMnNo}'." });
            return Ok(e);
        });

    [HttpPost("bank-bill-minutes")]
    public async Task<IActionResult> CreateBankBillMinutes([FromBody] CarBankBillMinutesCreateReq req)
        => await ExecAsync(async () =>
        {
            var created = await bankBillService.CreateHQAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetBankBillMinutes), new { bankBillMnNo = created.BankBillMnNo }, created);
        });

    [HttpPut("bank-bill-minutes/{bankBillMnNo}")]
    public async Task<IActionResult> UpdateBankBillMinutes(string bankBillMnNo, [FromBody] CarBankBillMinutesUpdateReq req)
        => await ExecAsync(async () => Ok(await bankBillService.UpdateHQAsync(bankBillMnNo, req, CurrentUser)));

    [HttpPost("bank-bill-minutes/{bankBillMnNo}/print")]
    public async Task<IActionResult> PrintBankBillMinutes(string bankBillMnNo)
        => await ExecAsync(async () => Ok(await bankBillService.PrintHQAsync(bankBillMnNo, CurrentUser)));

    [HttpPost("bank-bill-minutes/print-merge")]
    public async Task<IActionResult> PrintMergeBankBillMinutes([FromBody] List<string> bankBillMnNos)
        => await ExecAsync(async () => Ok(await bankBillService.PrintMergeHQAsync(bankBillMnNos, CurrentUser)));

    [HttpDelete("bank-bill-minutes/{bankBillMnNo}")]
    public async Task<IActionResult> DeleteBankBillMinutes(string bankBillMnNo)
        => await ExecAsync(async () =>
        {
            await bankBillService.DeleteHQAsync(bankBillMnNo, CurrentUser);
            return Ok(new { deleted = bankBillMnNo });
        });

    [HttpGet("bank-bill-minutes/export")]
    public async Task<IActionResult> ExportBankBillMinutes([FromQuery] CarBankBillMinutesSearchFilter filter)
        => File(await bankBillService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Car_BankBillMinutes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // 8. CarCancel — port 1:1 CarCancelController.cs
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-cancels")]
    public async Task<IActionResult> SearchCarCancels([FromQuery] CarCancelSearchFilter filter)
        => await ExecAsync(async () => Ok(await carCancelService.SearchAsync(filter)));

    [HttpPost("car-cancels")]
    public async Task<IActionResult> CancelCar([FromBody] CarCancelCreateReq req)
        => await ExecAsync(async () => Ok(await carCancelService.CancelHQAsync(req, CurrentUser)));

    [HttpPut("car-cancels/{carId}/flags")]
    public async Task<IActionResult> UpdateCarFlags(string carId, [FromBody] CarCancelUpdateFlagReq req)
        => await ExecAsync(async () => Ok(await carCancelService.UpdateFlagHQAsync(carId, req, CurrentUser)));

    [HttpPost("car-cancels/active-batch")]
    public async Task<IActionResult> ActiveBatch([FromBody] List<string> carIds)
        => await ExecAsync(async () => Ok(await carCancelService.ActiveBatchHQAsync(carIds, CurrentUser)));

    [HttpPost("car-cancels/cancel-batch")]
    public async Task<IActionResult> CancelBatch([FromBody] List<CarCancelCreateReq> items)
        => await ExecAsync(async () => Ok(await carCancelService.CancelBatchHQAsync(items, CurrentUser)));

    [HttpGet("car-cancels/export")]
    public async Task<IActionResult> ExportCarCancels([FromQuery] CarCancelSearchFilter filter)
        => File(await carCancelService.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CarCancel_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public class PackingListShipDateReq
{
    public DateTime ShippingDateStart { get; set; }
    public DateTime ShippingDateEnd { get; set; }
}

public class PackingListShipDateExpectReq
{
    public DateTime ShippingDateEndExpected { get; set; }
}

public class PackingListVinStatusReq
{
    public string VIN { get; set; } = "";
    public string FlagRepair { get; set; } = "0";
    public string? RepairRemark { get; set; }
}
