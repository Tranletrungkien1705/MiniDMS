using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Canonical Integration APIs cho 2 phân hệ tích hợp gốc 2023.3.DMS.Sales:
/// - API.BI.FIS (/api/v1/integrations/bi-fis/*)
/// - API.ThiOnline (/api/v1/integrations/thi-online/*)
/// </summary>
[ApiController]
[Route("api/v1/integrations")]
[Authorize]
[Produces("application/json")]
public class ApiIntegrationsController(IBiFisService biFisSvc, IThiOnlineService thiOnlineSvc) : ControllerBase
{
    private string CurrentUser =>
        User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
        ?? User.FindFirst("email")?.Value
        ?? User.Identity?.Name
        ?? "api";

    // ═══════════════════════════════════════════════════════════════════════
    // 1. API.BI.FIS (/api/v1/integrations/bi-fis/*)
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("bi-fis/sales-summary")]
    public async Task<IActionResult> GetBiFisSalesSummary(
        [FromQuery] string? dealerCode = null,
        [FromQuery] string? modelCode = null,
        [FromQuery] string? periodCode = null)
        => Ok(await biFisSvc.GetSalesSummaryAsync(dealerCode, modelCode, periodCode));

    [HttpGet("bi-fis/inventory-aging")]
    public async Task<IActionResult> GetBiFisInventoryAging(
        [FromQuery] string? dealerCode = null,
        [FromQuery] string? bankCode = null)
        => Ok(await biFisSvc.GetInventoryAgingAsync(dealerCode, bankCode));

    [HttpGet("bi-fis/dealer-kpi")]
    public async Task<IActionResult> GetBiFisDealerKpi(
        [FromQuery] string? dealerCode = null,
        [FromQuery] string? periodCode = null)
        => Ok(await biFisSvc.GetDealerKpiAsync(dealerCode, periodCode));

    [HttpPost("bi-fis/sync")]
    public async Task<IActionResult> SyncBiFis([FromBody] BiFisSyncReq? req = null)
        => Ok(await biFisSvc.RunSyncAsync(req, CurrentUser));

    // ═══════════════════════════════════════════════════════════════════════
    // 2. API.ThiOnline (/api/v1/integrations/thi-online/*)
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("thi-online/exams")]
    public async Task<IActionResult> GetThiOnlineExams(
        [FromQuery] string? category = null,
        [FromQuery] string? keyword = null)
        => Ok(await thiOnlineSvc.GetIntegrationExamsAsync(category, keyword));

    [HttpGet("thi-online/results")]
    public async Task<IActionResult> GetThiOnlineResults(
        [FromQuery] string? dealerCode = null,
        [FromQuery] string? subjectCode = null,
        [FromQuery] string? smCode = null,
        [FromQuery] bool? passed = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
        => Ok(await thiOnlineSvc.GetIntegrationResultsAsync(dealerCode, subjectCode, smCode, passed, page, pageSize));

    [HttpPost("thi-online/submit")]
    public async Task<IActionResult> SubmitThiOnline([FromBody] IntegrationSubmitExamReq req)
    {
        try
        {
            return Ok(await thiOnlineSvc.SubmitIntegrationExamAsync(req, CurrentUser));
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
