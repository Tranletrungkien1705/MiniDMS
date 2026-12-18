using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

[ApiController]
[Route("api/v1/audit-trail")]
[Authorize]
[Produces("application/json")]
public class ApiAuditTrailController(IAuditTrailService auditService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListAuditTrail(
        [FromQuery] string? entityType = null,
        [FromQuery] string? entityCode = null,
        [FromQuery] string? actor = null,
        [FromQuery] string? action = null,
        [FromQuery] string? q = null,
        [FromQuery] DateTime? fromUtc = null,
        [FromQuery] DateTime? toUtc = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var res = await auditService.ListAsync(
            new AuditListQuery(entityType, entityCode, actor, action, q, fromUtc, toUtc, page, pageSize),
            ct);
        return Ok(res);
    }

    [HttpGet("{entryId:long}/diff")]
    public async Task<IActionResult> GetAuditDiff(long entryId, CancellationToken ct = default)
    {
        var diff = await auditService.GetDiffAsync(entryId, ct);
        if (diff is null)
            return NotFound(new { error = "Không tìm thấy bản ghi nhật ký kiểm toán." });

        return Ok(diff);
    }

    [HttpPost("{entryId:long}/restore-preview")]
    public async Task<IActionResult> PreviewRestore(long entryId, CancellationToken ct = default)
    {
        var preview = await auditService.PreviewRestoreAsync(entryId, ct);
        if (preview is null)
            return NotFound(new { error = "Không tìm thấy bản ghi nhật ký kiểm toán để xem trước khôi phục." });

        return Ok(preview);
    }
}
