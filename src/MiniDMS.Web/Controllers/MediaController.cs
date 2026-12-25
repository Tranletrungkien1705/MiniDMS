using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

[ApiController]
[Route("api/v1/media")]
public class MediaController(AppDbContext db, ITenantContext tenant) : ControllerBase
{
    public class UploadReq { public string? OwnerType { get; set; } public string? OwnerId { get; set; } public string? FileName { get; set; } public string? DataUrl { get; set; } }

    private const int MaxBase64Chars = 7_000_000; // ~5MB nhị phân

    [HttpPost("upload"), Authorize]
    public async Task<IActionResult> Upload([FromBody] UploadReq req)
    {
        var m = System.Text.RegularExpressions.Regex.Match(req.DataUrl ?? "", @"^data:(image/(?:png|jpeg|webp|svg\+xml|gif));base64,([A-Za-z0-9+/=]+)$");
        if (!m.Success) return BadRequest(new { error = "dataUrl phải là ảnh base64 (png/jpeg/webp/svg/gif)." });
        if (m.Groups[2].Length > MaxBase64Chars) return BadRequest(new { error = "Ảnh vượt quá 5MB." });
        var a = new MediaAsset
        {
            Id = Guid.NewGuid().ToString("N"),
            OwnerType = (req.OwnerType ?? "vehicle").Trim(),
            OwnerId = (req.OwnerId ?? "").Trim(),
            ContentType = m.Groups[1].Value,
            Base64Data = m.Groups[2].Value,
            UpdatedAtUtc = DateTime.UtcNow
        };
        db.MediaAssets.Add(a);
        await db.SaveChangesAsync();
        return Ok(new { id = a.Id, url = "/api/v1/media/" + a.Id });
    }

    [HttpGet("{id}"), AllowAnonymous]
    public async Task<IActionResult> Get(string id)
    {
        var a = await db.MediaAssets.FindAsync(id);
        if (a == null) return NotFound();
        Response.Headers.CacheControl = "public,max-age=3600";
        // SVG do user upload: sandbox CSP chặn script khi mở trực tiếp.
        Response.Headers["Content-Security-Policy"] = "default-src 'none'; style-src 'unsafe-inline'; sandbox";
        return File(Convert.FromBase64String(a.Base64Data), a.ContentType);
    }

    [HttpDelete("{id}"), Authorize]
    public async Task<IActionResult> Delete(string id)
    {
        // Bảng ảnh không có cột tổ chức nên không biết ảnh của ai: chỉ tổ chức gốc được xóa.
        if (tenant.OrgId != TenantContext.DefaultOrgId) return StatusCode(StatusCodes.Status403Forbidden, new { error = SessionTenant.HomeMessage });
        var a = await db.MediaAssets.FindAsync(id);
        if (a == null) return NotFound();
        db.MediaAssets.Remove(a);
        await db.SaveChangesAsync();
        return Ok(new { deleted = true, id });
    }
}
