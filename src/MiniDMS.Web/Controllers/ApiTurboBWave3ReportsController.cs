using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON + CSV API cho 15 Báo cáo Rpt* tiếp theo (#30..#44) — MiniDMS Turbo-B Wave 3.
/// Cô lập hoàn toàn trong cụm route /api/v1/reports/* để merge additive sạch vào main.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
[Produces("application/json")]
public class ApiTurboBWave3ReportsController(
    IRptMinimumSurvivalRealTimeService minSurvivalSvc,
    IRptNhapXuatTonTrongKyService nxtTrongKySvc,
    IRptNXTQuyenDoiNoService nxtQuyenDoiNoSvc,
    IRptPayment01Service payment01Svc,
    IRptPayment01TCKTService payment01TcktSvc,
    IRptPenaltyPmtDelayService penaltyDelaySvc,
    IRptPivotDlrCtmVisitService ctmVisitSvc,
    IRptPivotDlrTestDriverService testDriverSvc,
    IRptPivotPlanRetailService pivotPlanRetailSvc,
    IRptPivotQLDatHangTraHangService qlDatHangSvc,
    IRptPivotRearrangeCBService rearrangeCbSvc,
    IRptPivotShippingReportService shippingSvc,
    IRptPivotTransPlanService transPlanSvc,
    IRptPivotTransPlanFService transPlanFSvc,
    IRptPlanRetailService planRetailSvc) : ControllerBase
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

    // 30. RptMinimumSurvivalRealTime
    [HttpGet("minimum-survival-realtime")]
    public Task<IActionResult> SearchMinimumSurvival([FromQuery] RptMinimumSurvivalRealTimeSearchFilter filter)
        => ExecAsync(async () => Ok(await minSurvivalSvc.SearchAsync(filter)));

    [HttpGet("minimum-survival-realtime/check-shortage")]
    public Task<IActionResult> CheckShortageMinimumSurvival([FromQuery] string? dealerCodeInput)
        => ExecAsync(async () => Ok(await minSurvivalSvc.CheckShortageAsync(dealerCodeInput)));

    [HttpGet("minimum-survival-realtime/export")]
    public Task<IActionResult> ExportMinimumSurvival([FromQuery] RptMinimumSurvivalRealTimeSearchFilter filter)
        => ExecAsync(async () => CsvFile(await minSurvivalSvc.ExportCsvAsync(filter), "RptMinimumSurvival_RealTime"));

    // 31. RptNhapXuatTonTrongKy
    [HttpGet("nhap-xuat-ton-trong-ky")]
    public Task<IActionResult> SearchNhapXuatTon([FromQuery] RptNhapXuatTonTrongKySearchFilter filter)
        => ExecAsync(async () => Ok(await nxtTrongKySvc.SearchAsync(filter)));

    [HttpGet("nhap-xuat-ton-trong-ky/detail")]
    public Task<IActionResult> SearchDetailNhapXuatTon([FromQuery] RptNhapXuatTonTrongKySearchFilter filter)
        => ExecAsync(async () => Ok(await nxtTrongKySvc.SearchDetailAsync(filter)));

    [HttpGet("nhap-xuat-ton-trong-ky/export")]
    public Task<IActionResult> ExportNhapXuatTon([FromQuery] RptNhapXuatTonTrongKySearchFilter filter)
        => ExecAsync(async () => CsvFile(await nxtTrongKySvc.ExportCsvAsync(filter), "Rpt_NhapXuatTonTrongKy"));

    [HttpGet("nhap-xuat-ton-trong-ky/export-detail")]
    public Task<IActionResult> ExportDetailNhapXuatTon([FromQuery] RptNhapXuatTonTrongKySearchFilter filter)
        => ExecAsync(async () => CsvFile(await nxtTrongKySvc.ExportDetailCsvAsync(filter), "Rpt_NhapXuatTonTrongKy_ChiTiet"));

    // 32. RptNXTQuyenDoiNo
    [HttpGet("nxt-quyen-doi-no")]
    public Task<IActionResult> SearchNxtQuyenDoiNo([FromQuery] RptNXTQuyenDoiNoSearchFilter filter)
        => ExecAsync(async () => Ok(await nxtQuyenDoiNoSvc.SearchAsync(filter)));

    [HttpGet("nxt-quyen-doi-no/detail")]
    public Task<IActionResult> SearchDetailNxtQuyenDoiNo([FromQuery] RptNXTQuyenDoiNoSearchFilter filter)
        => ExecAsync(async () => Ok(await nxtQuyenDoiNoSvc.SearchDetailAsync(filter)));

    [HttpGet("nxt-quyen-doi-no/export")]
    public Task<IActionResult> ExportNxtQuyenDoiNo([FromQuery] RptNXTQuyenDoiNoSearchFilter filter)
        => ExecAsync(async () => CsvFile(await nxtQuyenDoiNoSvc.ExportCsvAsync(filter), "Rpt_NXT_QuyenDoiNo"));

    [HttpGet("nxt-quyen-doi-no/export-detail")]
    public Task<IActionResult> ExportDetailNxtQuyenDoiNo([FromQuery] RptNXTQuyenDoiNoSearchFilter filter)
        => ExecAsync(async () => CsvFile(await nxtQuyenDoiNoSvc.ExportDetailCsvAsync(filter), "Rpt_NXT_QuyenDoiNo_ChiTiet"));

    // 33. RptPayment01
    [HttpGet("payment-01")]
    public Task<IActionResult> SearchPayment01([FromQuery] RptPayment01SearchFilter filter)
        => ExecAsync(async () => Ok(await payment01Svc.SearchAsync(filter)));

    [HttpGet("payment-01/export")]
    public Task<IActionResult> ExportPayment01([FromQuery] RptPayment01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await payment01Svc.ExportCsvAsync(filter), "RptPayment_01"));

    // 34. RptPayment01TCKT
    [HttpGet("payment-01-tckt")]
    public Task<IActionResult> SearchPayment01Tckt([FromQuery] RptPayment01SearchFilter filter)
        => ExecAsync(async () => Ok(await payment01TcktSvc.SearchAsync(filter)));

    [HttpGet("payment-01-tckt/export")]
    public Task<IActionResult> ExportPayment01Tckt([FromQuery] RptPayment01SearchFilter filter)
        => ExecAsync(async () => CsvFile(await payment01TcktSvc.ExportCsvAsync(filter), "RptPayment_01_TCKT"));

    // 35. RptPenaltyPmtDelay
    [HttpGet("penalty-pmt-delay")]
    public Task<IActionResult> SearchPenaltyPmtDelay([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
        => ExecAsync(async () => Ok(await penaltyDelaySvc.SearchAsync(filter)));

    [HttpGet("penalty-pmt-delay/export")]
    public Task<IActionResult> ExportPenaltyPmtDelay([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
        => ExecAsync(async () => CsvFile(await penaltyDelaySvc.ExportCsvAsync(filter), "Rpt_Ord_SalesOrder_CalcPmtDelayPenalty"));

    // 36. RptPivotDlrCtmVisit
    [HttpGet("pivot-dlr-ctm-visit")]
    public Task<IActionResult> SearchPivotDlrCtmVisit([FromQuery] RptPivotDlrCtmVisitSearchFilter filter)
        => ExecAsync(async () => Ok(await ctmVisitSvc.SearchAsync(filter)));

    [HttpGet("pivot-dlr-ctm-visit/export")]
    public Task<IActionResult> ExportPivotDlrCtmVisit([FromQuery] RptPivotDlrCtmVisitSearchFilter filter)
        => ExecAsync(async () => CsvFile(await ctmVisitSvc.ExportCsvAsync(filter), "RptPivot_DlrCtmVisit"));

    // 37. RptPivotDlrTestDriver
    [HttpGet("pivot-dlr-test-driver")]
    public Task<IActionResult> SearchPivotDlrTestDriver([FromQuery] RptPivotDlrTestDriverSearchFilter filter)
        => ExecAsync(async () => Ok(await testDriverSvc.SearchAsync(filter)));

    [HttpGet("pivot-dlr-test-driver/export")]
    public Task<IActionResult> ExportPivotDlrTestDriver([FromQuery] RptPivotDlrTestDriverSearchFilter filter)
        => ExecAsync(async () => CsvFile(await testDriverSvc.ExportCsvAsync(filter), "RptPivot_Dlr_TestDriver"));

    // 38. RptPivotPlanRetail
    [HttpGet("pivot-plan-retail")]
    public Task<IActionResult> SearchPivotPlanRetail([FromQuery] RptPivotPlanRetailSearchFilter filter)
        => ExecAsync(async () => Ok(await pivotPlanRetailSvc.SearchAsync(filter)));

    [HttpGet("pivot-plan-retail/export")]
    public Task<IActionResult> ExportPivotPlanRetail([FromQuery] RptPivotPlanRetailSearchFilter filter)
        => ExecAsync(async () => CsvFile(await pivotPlanRetailSvc.ExportCsvAsync(filter), "Rpt_PivotPlanRetail"));

    // 39. RptPivotQLDatHangTraHang
    [HttpGet("pivot-ql-dat-hang-tra-hang")]
    public Task<IActionResult> SearchPivotQlDatHang([FromQuery] RptPivotQLDatHangTraHangSearchFilter filter)
        => ExecAsync(async () => Ok(await qlDatHangSvc.SearchAsync(filter)));

    [HttpGet("pivot-ql-dat-hang-tra-hang/export")]
    public Task<IActionResult> ExportPivotQlDatHang([FromQuery] RptPivotQLDatHangTraHangSearchFilter filter)
        => ExecAsync(async () => CsvFile(await qlDatHangSvc.ExportCsvAsync(filter), "Rpt_Statistic_MnfPlOrder"));

    // 40. RptPivotRearrangeCB
    [HttpGet("pivot-rearrange-cb")]
    public Task<IActionResult> SearchPivotRearrangeCb([FromQuery] RptPivotRearrangeCBSearchFilter filter)
        => ExecAsync(async () => Ok(await rearrangeCbSvc.SearchAsync(filter)));

    [HttpGet("pivot-rearrange-cb/export")]
    public Task<IActionResult> ExportPivotRearrangeCb([FromQuery] RptPivotRearrangeCBSearchFilter filter)
        => ExecAsync(async () => CsvFile(await rearrangeCbSvc.ExportCsvAsync(filter), "RptPivot_RearrangeCB"));

    // 41. RptPivotShippingReport
    [HttpGet("pivot-shipping-report")]
    public Task<IActionResult> SearchPivotShipping([FromQuery] RptPivotShippingReportSearchFilter filter)
        => ExecAsync(async () => Ok(await shippingSvc.SearchAsync(filter)));

    [HttpGet("pivot-shipping-report/export")]
    public Task<IActionResult> ExportPivotShipping([FromQuery] RptPivotShippingReportSearchFilter filter)
        => ExecAsync(async () => CsvFile(await shippingSvc.ExportCsvAsync(filter), "Car_VIN_ShippingRpt"));

    // 42. RptPivotTransPlan
    [HttpGet("pivot-trans-plan")]
    public Task<IActionResult> SearchPivotTransPlan([FromQuery] RptPivotTransPlanSearchFilter filter)
        => ExecAsync(async () => Ok(await transPlanSvc.SearchAsync(filter)));

    [HttpGet("pivot-trans-plan/export")]
    public Task<IActionResult> ExportPivotTransPlan([FromQuery] RptPivotTransPlanSearchFilter filter)
        => ExecAsync(async () => CsvFile(await transPlanSvc.ExportCsvAsync(filter), "Rpt_PivotTransPlan"));

    // 43. RptPivotTransPlanF
    [HttpGet("pivot-trans-plan-f")]
    public Task<IActionResult> SearchPivotTransPlanF([FromQuery] RptPivotTransPlanSearchFilter filter)
        => ExecAsync(async () => Ok(await transPlanFSvc.SearchAsync(filter)));

    [HttpGet("pivot-trans-plan-f/export")]
    public Task<IActionResult> ExportPivotTransPlanF([FromQuery] RptPivotTransPlanSearchFilter filter)
        => ExecAsync(async () => CsvFile(await transPlanFSvc.ExportCsvAsync(filter), "Rpt_PivotTransPlanF"));

    // 44. RptPlanRetail
    [HttpGet("plan-retail")]
    public Task<IActionResult> SearchPlanRetail([FromQuery] RptPlanRetailSearchFilter filter)
        => ExecAsync(async () => Ok(await planRetailSvc.SearchAsync(filter)));

    [HttpGet("plan-retail/detail")]
    public Task<IActionResult> SearchDetailPlanRetail([FromQuery] RptPlanRetailSearchFilter filter)
        => ExecAsync(async () => Ok(await planRetailSvc.SearchDetailAsync(filter)));

    [HttpGet("plan-retail/export")]
    public Task<IActionResult> ExportPlanRetail([FromQuery] RptPlanRetailSearchFilter filter)
        => ExecAsync(async () => CsvFile(await planRetailSvc.ExportCsvAsync(filter), "Rpt_PlanRetail"));

    [HttpGet("plan-retail/export-detail")]
    public Task<IActionResult> ExportDetailPlanRetail([FromQuery] RptPlanRetailSearchFilter filter)
        => ExecAsync(async () => CsvFile(await planRetailSvc.ExportDetailCsvAsync(filter), "Rpt_PlanRetailDtl"));
}
