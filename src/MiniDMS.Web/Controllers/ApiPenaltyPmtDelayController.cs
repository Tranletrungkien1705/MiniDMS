using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// API điều phối màn hình Báo cáo tính phạt chậm thanh toán (port 1:1 FrmRptPenaltyPmtDelay.cs).
/// Cung cấp đầy đủ dữ liệu Master (theo Đơn hàng) và Detail (theo từng xe Rpt_Car_Car_CalcDateTTC).
/// </summary>
[ApiController]
[Route("api/v1/penalty-pmt-delay")]
[Authorize]
[Produces("application/json")]
public class ApiPenaltyPmtDelayController(
    IRptPenaltyPmtDelayService masterSvc,
    IPenaltyPmtDelayDetailService detailSvc) : ControllerBase
{
    /// <summary>Truy vấn bảng tổng hợp phạt chậm thanh toán theo Đơn hàng.</summary>
    [HttpGet]
    public async Task<IActionResult> SearchMaster([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
    {
        try
        {
            return Ok(await masterSvc.SearchAsync(filter));
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    /// <summary>Truy vấn chi tiết từng xe phát sinh phạt chậm thanh toán (Rpt_Car_Car_CalcDateTTC).</summary>
    [HttpGet("detail")]
    public async Task<IActionResult> SearchDetail([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
    {
        try
        {
            return Ok(await detailSvc.SearchDetailAsync(filter));
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    /// <summary>Xuất CSV bảng tổng hợp phạt chậm thanh toán.</summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportMaster([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
    {
        try
        {
            var bytes = await masterSvc.ExportCsvAsync(filter);
            return File(bytes, "text/csv; charset=utf-8", $"Bao_cao_tinh_phat_thanh_toan_cham_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    /// <summary>Xuất CSV chi tiết từng xe phạt chậm thanh toán.</summary>
    [HttpGet("export-detail")]
    public async Task<IActionResult> ExportDetail([FromQuery] RptPenaltyPmtDelaySearchFilter filter)
    {
        try
        {
            var bytes = await detailSvc.ExportDetailCsvAsync(filter);
            return File(bytes, "text/csv; charset=utf-8", $"Bao_cao_tinh_phat_ttc_chi_tiet_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
