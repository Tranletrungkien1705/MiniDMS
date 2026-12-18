using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiLotGenealogyRecallController(ILotGenealogyService genealogyService) : ControllerBase
{
    private string CurrentActor =>
        User.FindFirst("email")?.Value
        ?? User.FindFirst("name")?.Value
        ?? User.Identity?.Name
        ?? "system";

    private string CurrentActorRole
    {
        get
        {
            var roles = User.FindAll(ClaimTypes.Role)
                .Concat(User.FindAll("role"))
                .Select(c => c.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            return roles.Count > 0 ? string.Join(", ", roles) : "User";
        }
    }

    [HttpGet("trace/genealogy")]
    public async Task<IActionResult> GetOverview([FromQuery] string? q = null, CancellationToken ct = default)
    {
        var overview = await genealogyService.GetOverviewAsync(q, ct);
        return Ok(overview);
    }

    [HttpGet("trace/genealogy/{lotOrSerial}")]
    public async Task<IActionResult> TraceGenealogy(string lotOrSerial, CancellationToken ct = default)
    {
        var decoded = Uri.UnescapeDataString(lotOrSerial ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(decoded))
            return BadRequest(new { error = "Cần nhập mã lô hoặc số VIN/Serial để truy vết." });

        var trace = await genealogyService.TraceGenealogyAsync(decoded, ct);
        if (trace is null)
            return NotFound(new { error = $"Không tìm thấy dữ liệu phả hệ cho mã '{decoded}'." });

        return Ok(trace);
    }

    [HttpGet("recalls")]
    public async Task<IActionResult> ListRecalls(CancellationToken ct = default)
    {
        var items = await genealogyService.ListCampaignsAsync(ct);
        return Ok(new
        {
            items,
            total = items.Count,
            summary = new
            {
                totalCampaigns = items.Count,
                simulatedCount = items.Count(x => x.Status == "Simulated"),
                quarantinedCount = items.Count(x => x.Status == "Quarantined"),
                totalAffectedQty = items.Sum(x => x.AffectedQty),
                totalQuarantinedEdges = items.Sum(x => x.QuarantinedEdgesCount)
            }
        });
    }

    [HttpPost("recalls/simulate")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> SimulateRecall([FromBody] SimulateRecallRequest req, CancellationToken ct = default)
    {
        var (campaign, trace, err) = await genealogyService.SimulateRecallAsync(req, CurrentActor, CurrentActorRole, ct);
        if (err is not null)
            return BadRequest(new { error = err });

        return Ok(new
        {
            ok = true,
            campaign,
            trace
        });
    }

    [HttpPost("recalls/{id:long}/quarantine")]
    [Authorize(Policy = "HqOps")]
    public async Task<IActionResult> QuarantineRecall(long id, [FromBody] QuarantineRecallRequest? req = null, CancellationToken ct = default)
    {
        var (campaign, trace, err) = await genealogyService.QuarantineCampaignAsync(id, req, CurrentActor, CurrentActorRole, ct);
        if (err is not null)
            return NotFound(new { error = err });

        return Ok(new
        {
            ok = true,
            campaign,
            trace
        });
    }
}
