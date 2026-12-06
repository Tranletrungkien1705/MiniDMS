using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// API điều phối màn hình Pivot Dự kiến có Lệnh xuất xe (port 1:1 FrmPivotDuKienCoLXX.cs).
/// </summary>
[ApiController]
[Route("api/v1/pivot-du-kien-co-lxx")]
[Authorize]
[Produces("application/json")]
public class ApiPivotLxxExpectController(IPivotLxxExpectService pivotSvc) : ControllerBase
{
    /// <summary>Truy vấn dữ liệu Pivot tổng hợp và danh sách xe chi tiết dự kiến có Lệnh xuất xe.</summary>
    [HttpGet]
    public async Task<IActionResult> GetPivot([FromQuery] PivotLxxExpectFilterDto filter)
    {
        try
        {
            return Ok(await pivotSvc.GetPivotAsync(filter));
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    /// <summary>Xuất tệp CSV bảng tổng hợp Pivot dự kiến có Lệnh xuất xe.</summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportPivot([FromQuery] PivotLxxExpectFilterDto filter)
    {
        try
        {
            var bytes = await pivotSvc.ExportPivotCsvAsync(filter);
            return File(bytes, "text/csv; charset=utf-8", $"Bao_cao_du_kien_co_LXX_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }

    /// <summary>Xuất tệp CSV chi tiết từng xe dự kiến có Lệnh xuất xe.</summary>
    [HttpGet("export-detail")]
    public async Task<IActionResult> ExportDetail([FromQuery] PivotLxxExpectFilterDto filter)
    {
        try
        {
            var bytes = await pivotSvc.ExportDetailCsvAsync(filter);
            return File(bytes, "text/csv; charset=utf-8", $"Bao_cao_du_kien_co_LXX_chi_tiet_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
