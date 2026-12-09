using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON + CSV API cho 15 Báo cáo Rpt* tiếp theo — MiniDMS Turbo-B Wave 2.
/// Cô lập hoàn toàn trong cụm route /api/v1/reports/* để merge additive sạch vào main.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
[Produces("application/json")]
public class ApiTurboBWave2ReportsController(
    IRptDlrContractInstockService dlrContractInstockSvc,
    IRptDLSDealDetailLoanEUBankMarketSum01Service dealDetailLoanSvc,
    IRptDLSDealLoanEUBankMarketSum01Service dealLoanSumSvc,
    IRptDMS40OrdSalesOrderRootService dms40SoRootSvc,
    IRptDuBaoDatHang5THTMVService duBao5TSvc,
    IRptDuKienDongTienTTService duKienDongTienSvc,
    IRptEstimateDeliveryPlanService estimateDlvSvc,
    IRptGoiYDatHangService goiYDatHangSvc,
    IRptGuaranteeDebit01Service guaranteeDebitSvc,
    IRptHMCReportV2Service hmcReportV2Svc,
    IRptHRSalesManService hrSalesManSvc,
    IRptMapVINService mapVinSvc,
    IRptMasterService masterSvc,
    IRptMasterDataService masterDataSvc,
    IRptMatchInvDealerAndContractService matchInvSvc) : ControllerBase
{
    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    private IActionResult CsvFile(byte[] bytes, string prefix)
    {
        var f = ReportFileFormatter.Convert(bytes, prefix, Request.Query["format"].ToString());
        return File(f.Content, f.Mime, f.FileName);
    }

    // 15. RptDlrContractInstock
    [HttpGet("dlr-contract-instock")]
    public Task<IActionResult> SearchDlrContractInstock([FromQuery] RptDlrContractInstockSearchFilter filter)
        => ExecAsync(async () => Ok(await dlrContractInstockSvc.SearchAsync(filter)));

    [HttpGet("dlr-contract-instock/export")]
    public Task<IActionResult> ExportDlrContractInstock([FromQuery] RptDlrContractInstockSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dlrContractInstockSvc.ExportCsvAsync(filter), "Rpt_DlrContractInstock"));

    // 16. RptDLSDealDetailLoanEUBankMarketSum01
    [HttpGet("dls-deal-detail-loan-bank")]
    public Task<IActionResult> SearchDlsDealDetailLoanBank([FromQuery] RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => Ok(await dealDetailLoanSvc.SearchAsync(filter)));

    [HttpGet("dls-deal-detail-loan-bank/export")]
    public Task<IActionResult> ExportDlsDealDetailLoanBank([FromQuery] RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await dealDetailLoanSvc.ExportCsvAsync(filter), "Rpt_DLSDealDetailLoanEUBankMarketSum_01"));

    // 17. RptDLSDealLoanEUBankMarketSum01
    [HttpGet("dls-deal-loan-bank-sum")]
    public Task<IActionResult> SearchDlsDealLoanBankSum([FromQuery] RptDLSDealLoanEUBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => Ok(await dealLoanSumSvc.SearchAsync(filter)));

    [HttpGet("dls-deal-loan-bank-sum/export")]
    public Task<IActionResult> ExportDlsDealLoanBankSum([FromQuery] RptDLSDealLoanEUBankMarketSum01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await dealLoanSumSvc.ExportCsvAsync(filter), "Rpt_DLSDealLoanEUBankMarketSum_01"));

    // 18. RptDMS40OrdSalesOrderRoot
    [HttpGet("dms40-ord-sales-order-root")]
    public Task<IActionResult> SearchDms40SalesOrderRoot([FromQuery] RptDMS40OrdSalesOrderRootSearchFilter filter)
        => ExecAsync(async () => Ok(await dms40SoRootSvc.SearchAsync(filter)));

    [HttpGet("dms40-ord-sales-order-root/export")]
    public Task<IActionResult> ExportDms40SalesOrderRoot([FromQuery] RptDMS40OrdSalesOrderRootSearchFilter filter)
        => ExecAsync(async () => CsvFile(await dms40SoRootSvc.ExportCsvAsync(filter), "Rpt_DMS40_Ord_SalesOrderRoot"));

    // 19. RptDuBaoDatHang5THTMV
    [HttpGet("du-bao-dat-hang-5t-htmv")]
    public Task<IActionResult> SearchDuBaoDatHang5T([FromQuery] RptDuBaoDatHang5THTMVSearchFilter filter)
        => ExecAsync(async () => Ok(await duBao5TSvc.SearchAsync(filter)));

    [HttpGet("du-bao-dat-hang-5t-htmv/export")]
    public Task<IActionResult> ExportDuBaoDatHang5T([FromQuery] RptDuBaoDatHang5THTMVSearchFilter filter)
        => ExecAsync(async () => CsvFile(await duBao5TSvc.ExportCsvAsync(filter), "Rpt_DuBaoDatHang5THTMV"));

    // 20. RptDuKienDongTienTT
    [HttpGet("du-kien-dong-tien-tt")]
    public Task<IActionResult> SearchDuKienDongTien([FromQuery] RptDuKienDongTienTTSearchFilter filter)
        => ExecAsync(async () => Ok(await duKienDongTienSvc.SearchAsync(filter)));

    [HttpGet("du-kien-dong-tien-tt/detail")]
    public Task<IActionResult> SearchDetailDuKienDongTien([FromQuery] RptDuKienDongTienTTSearchFilter filter)
        => ExecAsync(async () => Ok(await duKienDongTienSvc.SearchDetailAsync(filter)));

    [HttpGet("du-kien-dong-tien-tt/export")]
    public Task<IActionResult> ExportDuKienDongTien([FromQuery] RptDuKienDongTienTTSearchFilter filter)
        => ExecAsync(async () => CsvFile(await duKienDongTienSvc.ExportCsvAsync(filter), "Rpt_DuKienDongTienTT"));

    [HttpGet("du-kien-dong-tien-tt/export-detail")]
    public Task<IActionResult> ExportDetailDuKienDongTien([FromQuery] RptDuKienDongTienTTSearchFilter filter)
        => ExecAsync(async () => CsvFile(await duKienDongTienSvc.ExportDetailCsvAsync(filter), "Rpt_DuKienDongTienTT_ChiTiet"));

    // 21. RptEstimateDeliveryPlan
    [HttpGet("estimate-delivery-plan")]
    public Task<IActionResult> SearchEstimateDeliveryPlan([FromQuery] RptEstimateDeliveryPlanSearchFilter filter)
        => ExecAsync(async () => Ok(await estimateDlvSvc.SearchAsync(filter)));

    [HttpGet("estimate-delivery-plan/export")]
    public Task<IActionResult> ExportEstimateDeliveryPlan([FromQuery] RptEstimateDeliveryPlanSearchFilter filter)
        => ExecAsync(async () => CsvFile(await estimateDlvSvc.ExportCsvAsync(filter), "DMS40_Rpt_EstimateDeliveryPlan"));

    // 22. RptGoiYDatHang
    [HttpGet("goi-y-dat-hang")]
    public Task<IActionResult> SearchGoiYDatHang([FromQuery] RptGoiYDatHangSearchFilter filter)
        => ExecAsync(async () => Ok(await goiYDatHangSvc.SearchAsync(filter)));

    [HttpGet("goi-y-dat-hang/export")]
    public Task<IActionResult> ExportGoiYDatHang([FromQuery] RptGoiYDatHangSearchFilter filter)
        => ExecAsync(async () => CsvFile(await goiYDatHangSvc.ExportCsvAsync(filter), "Rpt_GoiYDatHang"));

    // 23. RptGuaranteeDebit01
    [HttpGet("guarantee-debit-01")]
    public Task<IActionResult> SearchGuaranteeDebit01([FromQuery] RptGuaranteeDebit01SearchFilter filter)
        => ExecAsync(async () => Ok(await guaranteeDebitSvc.SearchAsync(filter)));

    [HttpGet("guarantee-debit-01/detail")]
    public Task<IActionResult> SearchDetailGuaranteeDebit01([FromQuery] RptGuaranteeDebit01SearchFilter filter)
        => ExecAsync(async () => Ok(await guaranteeDebitSvc.SearchDetailAsync(filter)));

    [HttpGet("guarantee-debit-01/export")]
    public Task<IActionResult> ExportGuaranteeDebit01([FromQuery] RptGuaranteeDebit01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await guaranteeDebitSvc.ExportCsvAsync(filter), "RptGuarantee_Debit_01"));

    [HttpGet("guarantee-debit-01/export-detail")]
    public Task<IActionResult> ExportDetailGuaranteeDebit01([FromQuery] RptGuaranteeDebit01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await guaranteeDebitSvc.ExportDetailCsvAsync(filter), "RptGuarantee_Debit_01_DetailCar"));

    // 24. RptHMCReportV2
    [HttpGet("hmc-report-v2")]
    public Task<IActionResult> SearchHmcReportV2([FromQuery] RptHMCReportV2SearchFilter filter)
        => ExecAsync(async () => Ok(await hmcReportV2Svc.SearchAsync(filter)));

    [HttpGet("hmc-report-v2/export")]
    public Task<IActionResult> ExportHmcReportV2([FromQuery] RptHMCReportV2SearchFilter filter)
        => ExecAsync(async () => CsvFile(await hmcReportV2Svc.ExportCsvAsync(filter), "RptHMCReport_V2"));

    // 25. RptHRSalesMan
    [HttpGet("hr-salesman")]
    public Task<IActionResult> SearchHrSalesMan([FromQuery] RptHRSalesManSearchFilter filter)
        => ExecAsync(async () => Ok(await hrSalesManSvc.SearchAsync(filter)));

    [HttpGet("hr-salesman/export")]
    public Task<IActionResult> ExportHrSalesMan([FromQuery] RptHRSalesManSearchFilter filter)
        => ExecAsync(async () => CsvFile(await hrSalesManSvc.ExportCsvAsync(filter), "Rpt_HRSalesMan"));

    // 26. RptMapVIN
    [HttpGet("map-vin")]
    public Task<IActionResult> SearchMapVin([FromQuery] RptMapVINSearchFilter filter)
        => ExecAsync(async () => Ok(await mapVinSvc.SearchAsync(filter)));

    [HttpGet("map-vin/export")]
    public Task<IActionResult> ExportMapVin([FromQuery] RptMapVINSearchFilter filter)
        => ExecAsync(async () => CsvFile(await mapVinSvc.ExportCsvAsync(filter), "Rpt_MapVIN"));

    // 27. RptMaster
    [HttpGet("master")]
    public Task<IActionResult> SearchMaster([FromQuery] RptMasterSearchFilter filter)
        => ExecAsync(async () => Ok(await masterSvc.SearchAsync(filter)));

    [HttpGet("master/export")]
    public Task<IActionResult> ExportMaster([FromQuery] RptMasterSearchFilter filter)
        => ExecAsync(async () => CsvFile(await masterSvc.ExportCsvAsync(filter), "RptMaster"));

    // 28. RptMasterData
    [HttpGet("master-data")]
    public Task<IActionResult> SearchMasterData([FromQuery] RptMasterDataSearchFilter filter)
        => ExecAsync(async () => Ok(await masterDataSvc.SearchAsync(filter)));

    [HttpGet("master-data/export")]
    public Task<IActionResult> ExportMasterData([FromQuery] RptMasterDataSearchFilter filter)
        => ExecAsync(async () => CsvFile(await masterDataSvc.ExportCsvAsync(filter), "Rpt_MasterData"));

    // 29. RptMatchInvDealerAndContract
    [HttpGet("match-inv-dealer-contract")]
    public Task<IActionResult> SearchMatchInvDealerContract([FromQuery] RptMatchInvDealerAndContractSearchFilter filter)
        => ExecAsync(async () => Ok(await matchInvSvc.SearchAsync(filter)));

    [HttpGet("match-inv-dealer-contract/export")]
    public Task<IActionResult> ExportMatchInvDealerContract([FromQuery] RptMatchInvDealerAndContractSearchFilter filter)
        => ExecAsync(async () => CsvFile(await matchInvSvc.ExportCsvAsync(filter), "Rpt_MatchInvDealerAndContract"));
}
