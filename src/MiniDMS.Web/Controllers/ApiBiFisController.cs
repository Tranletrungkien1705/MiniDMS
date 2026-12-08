using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// API Tích hợp Dữ liệu Kho BI FIS (4 phân hệ đặc tả: TCKT, BHMKT, DICHVU, PTDL_CSKH).
/// </summary>
[ApiController]
[Route("api/v1/bi-fis")]
[Authorize]
[Produces("application/json")]
public class ApiBiFisController(IBiFisService svc) : ControllerBase
{
    private string CurrentUser => User.Identity?.Name ?? "api";

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview()
        => Ok(await svc.GetOverviewAsync());

    [HttpGet("indicators")]
    public async Task<IActionResult> SearchIndicators([FromQuery] BiFisIndicatorFilter filter)
        => Ok(await svc.SearchIndicatorsAsync(filter));

    [HttpGet("indicators/{id:int}")]
    public async Task<IActionResult> GetIndicator(int id)
    {
        var item = await svc.GetIndicatorAsync(id);
        return item == null ? NotFound(new { error = $"Không tìm thấy chỉ tiêu FIS #{id}." }) : Ok(item);
    }

    [HttpPost("indicators")]
    public async Task<IActionResult> CreateIndicator([FromBody] BiFisIndicatorUpsertReq req)
        => await ExecAsync(async () =>
        {
            var created = await svc.CreateIndicatorAsync(req, CurrentUser);
            return CreatedAtAction(nameof(GetIndicator), new { id = created.Id }, created);
        });

    [HttpPut("indicators/{id:int}")]
    public async Task<IActionResult> UpdateIndicator(int id, [FromBody] BiFisIndicatorUpsertReq req)
        => await ExecAsync(async () => Ok(await svc.UpdateIndicatorAsync(id, req, CurrentUser)));

    [HttpDelete("indicators/{id:int}")]
    public async Task<IActionResult> DeleteIndicator(int id)
        => await ExecAsync(async () => { await svc.DeleteIndicatorAsync(id); return Ok(new { deleted = id }); });

    [HttpGet("feeds/{domainCode}")]
    public async Task<IActionResult> GetDomainFeed(string domainCode, [FromQuery] string? dealerCode = null, [FromQuery] string? periodCode = null)
        => Ok(await svc.GetDomainFeedAsync(domainCode, dealerCode, periodCode));

    [HttpPost("sync")]
    public async Task<IActionResult> RunSync([FromBody] BiFisSyncReq? req = null)
        => Ok(await svc.RunSyncAsync(req, CurrentUser));

    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs([FromQuery] int? page = null, [FromQuery] int pageIndex = 0, [FromQuery] int pageSize = 15)
        => Ok(await svc.SearchLogsAsync(page, pageIndex, pageSize));

    [HttpGet("export.xlsx")]
    public async Task<IActionResult> ExportExcel([FromQuery] string? domainCode = null, [FromQuery] string? periodCode = null)
        => File(
            await svc.ExportExcelAsync(domainCode, periodCode),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"MiniDMS_BI_FIS_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("export.pdf")]
    public async Task<IActionResult> ExportPdf([FromQuery] string? domainCode = null, [FromQuery] string? periodCode = null)
        => File(
            await svc.ExportPdfAsync(domainCode, periodCode),
            "application/pdf",
            $"MiniDMS_BI_FIS_{DateTime.Now:yyyyMMdd_HHmm}.pdf");

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
