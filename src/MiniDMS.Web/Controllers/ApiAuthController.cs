using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using VinaCore.Core.Consent;

namespace MiniDMS.Controllers;

/// <summary>
/// API xác thực JSON cho React SPA (dùng ASP.NET Identity cookie auth chuẩn).
/// Không trả 401 ở GET /api/v1/auth/me khi chưa đăng nhập để SPA tải sạch không xả lỗi console.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class ApiAuthController(
    SignInManager<ApplicationUser> signIn,
    UserManager<ApplicationUser> userMgr,
    AppDbContext db,
    VinaConsentStore consentStore) : ControllerBase
{
    public sealed record LoginRequest(string Email, string Password, bool RememberMe = false);
    public sealed record RegisterRequest(
        string CompanyName,
        string Email,
        string Password,
        string? FullName = null,
        string? Phone = null,
        bool ConsentProfileAndLogin = false,
        bool ConsentPreferencesAndAiHistory = false,
        string? PolicyVersion = null);

    [HttpGet("me")]
    [AllowAnonymous]
    public async Task<IActionResult> Me()
    {
        if (User.Identity?.IsAuthenticated != true)
            return Ok(new { authenticated = false, user = (object?)null });

        var user = await userMgr.GetUserAsync(User);
        if (user == null)
        {
            var name = User.Identity?.Name;
            if (!string.IsNullOrWhiteSpace(name))
                user = await userMgr.FindByEmailAsync(name) ?? await userMgr.FindByNameAsync(name);
        }

        if (user == null)
        {
            var fallbackRoles = User.Claims
                .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role)
                .Select(c => c.Value)
                .ToList();
            var fbDealer = User.FindFirst(TenantContext.DealerCodeClaim)?.Value ?? User.FindFirst("dealerCode")?.Value;
            var fbFlag = User.FindFirst(TenantContext.FlagHqClaim)?.Value ?? User.FindFirst("flagHQ")?.Value
                ?? (IsHqRole(fallbackRoles) ? "1" : "0");
            var fbEmail = User.FindFirst("email")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.Identity?.Name ?? "user";
            return Ok(new
            {
                authenticated = true,
                user = new
                {
                    id = "",
                    email = fbEmail,
                    userName = User.Identity?.Name ?? fbEmail,
                    orgId = User.FindFirst(TenantContext.ClaimType)?.Value ?? TenantContext.DefaultOrgId.ToString(),
                    roles = fallbackRoles,
                    dealerCode = fbDealer,
                    bankCode = User.FindFirst("bankCode")?.Value,
                    flagHQ = fbFlag,
                    bizUserType = User.FindFirst("bizUserType")?.Value ?? (fbFlag == "1" ? "MAIN.HQ" : "DEALER")
                }
            });
        }

        return Ok(new
        {
            authenticated = true,
            user = await BuildUserDtoAsync(user)
        });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest? req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { error = "Vui lòng nhập đầy đủ Email và Mật khẩu." });

        var identifier = req.Email.Trim();
        if (Services.LoginThrottle.IsLocked(HttpContext, identifier)) return StatusCode(429, Services.LoginThrottle.LockedBody);
        var user = await userMgr.FindByEmailAsync(identifier) ?? await userMgr.FindByNameAsync(identifier);
        if (user == null)
        {
            Services.LoginThrottle.Fail(HttpContext, identifier);
            return Unauthorized(new { error = "Email hoặc mật khẩu không đúng." });
        }

        if (TenantContext.IsBlockedSamplePassword(req.Password) && await userMgr.CheckPasswordAsync(user, req.Password))
            return Unauthorized(new { error = TenantContext.SamplePasswordLocked });

        if (user.LockoutEnd == DateTimeOffset.MaxValue && await userMgr.CheckPasswordAsync(user, req.Password))
            return StatusCode(403, new { errorCode = "ACCOUNT_PENDING", error = "Tài khoản đang chờ quản trị duyệt hoặc đã bị khóa. Hãy liên hệ quản trị viên." });

        var res = await signIn.PasswordSignInAsync(user, req.Password, isPersistent: req.RememberMe, lockoutOnFailure: false);
        if (!res.Succeeded)
        {
            Services.LoginThrottle.Fail(HttpContext, identifier);
            return Unauthorized(new { error = "Email hoặc mật khẩu không đúng." });
        }
        Services.LoginThrottle.Success(HttpContext, identifier);

        return Ok(new
        {
            ok = true,
            user = await BuildUserDtoAsync(user)
        });
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest? req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.CompanyName) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { error = "Cần nhập tên doanh nghiệp, email và mật khẩu." });

        if (TenantContext.IsBlockedSamplePassword(req.Password))
            return BadRequest(new { error = TenantContext.SamplePasswordRejected });

        var consentCheck = VinaConsentValidator.ValidateRegistration(
            req.ConsentProfileAndLogin,
            req.Email,
            string.IsNullOrWhiteSpace(req.FullName) ? req.CompanyName : req.FullName);
        if (!consentCheck.IsValid)
        {
            return BadRequest(new
            {
                error = consentCheck.Message,
                errorCode = consentCheck.ErrorCode
            });
        }

        var email = req.Email.Trim();
        var emailLower = email.ToLowerInvariant();
        if (await userMgr.FindByEmailAsync(email) is not null
            || await db.SysUsers.IgnoreQueryFilters().AnyAsync(u => u.UserCode.ToLower() == emailLower || (u.Email != null && u.Email.ToLower() == emailLower)))
            return Conflict(new { error = "Email đã được đăng ký." });

        // Người tự đăng ký không chọn được vai hay tổ chức: tài khoản bị khóa, không vai, chờ quản trị duyệt ở màn Người dùng.
        var companyName = req.CompanyName.Trim();
        var fullName = string.IsNullOrWhiteSpace(req.FullName) ? companyName : req.FullName.Trim();
        var user = new ApplicationUser { UserName = email, Email = email, OrgId = TenantContext.DefaultOrgId, LockoutEnabled = true, LockoutEnd = DateTimeOffset.MaxValue };
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            var created = await userMgr.CreateAsync(user, req.Password);
            if (!created.Succeeded)
                return BadRequest(new { error = string.Join("; ", created.Errors.Select(e => e.Description)) });
            db.SysUsers.Add(new SysUser
            {
                OrgId = TenantContext.DefaultOrgId, UserCode = email, UserName = fullName, Email = email, PhoneNo = req.Phone?.Trim(),
                BizUserType = "DEALER", FlagHQ = "0", FlagActive = "0", LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = $"Tự đăng ký: {companyName}"
            });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        var forwarded = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        var clientIp = !string.IsNullOrWhiteSpace(forwarded)
            ? forwarded.Split(',', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim()
            : HttpContext.Connection.RemoteIpAddress?.ToString();

        await consentStore.AcceptAsync(
            new AcceptConsentRequest(
                UserId: user.Id,
                Email: email,
                FullName: fullName,
                Phone: req.Phone,
                Role: "Chờ duyệt",
                SystemCode: "MiniDMS",
                ConsentProfileAndLogin: req.ConsentProfileAndLogin,
                ConsentPreferencesAndAiHistory: req.ConsentPreferencesAndAiHistory,
                PolicyVersion: req.PolicyVersion),
            ipAddress: clientIp,
            userAgent: Request.Headers.UserAgent.ToString(),
            ct: HttpContext.RequestAborted,
            orgId: user.OrgId.ToString());

        return Ok(new
        {
            ok = true,
            pending = true,
            message = "Đã nhận đăng ký. Tài khoản dùng được sau khi quản trị viên duyệt.",
            policyVersion = string.IsNullOrWhiteSpace(req.PolicyVersion) ? VinaConsentPolicy.Default.PolicyVersion : req.PolicyVersion.Trim()
        });
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return Ok(new { ok = true });
    }

    private async Task<object> BuildUserDtoAsync(ApplicationUser user)
    {
        var roles = await userMgr.GetRolesAsync(user);
        var emailLower = (user.Email ?? user.UserName ?? "").Trim().ToLowerInvariant();
        // lúc vừa đăng nhập phiên chưa mang tổ chức của người dùng, nên lọc thẳng theo tổ chức của họ
        var sysUser = await db.SysUsers.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(u => u.OrgId == user.OrgId
                && ((u.Email != null && u.Email.ToLower() == emailLower)
                    || u.UserCode.ToLower() == emailLower));

        return new
        {
            id = user.Id,
            email = user.Email ?? user.UserName ?? "",
            userName = sysUser?.UserName ?? user.UserName ?? user.Email ?? "",
            orgId = user.OrgId,
            roles,
            dealerCode = sysUser?.DealerCode,
            bankCode = sysUser?.BankCode,
            flagHQ = sysUser?.FlagHQ ?? (IsHqRole(roles) ? "1" : "0"),
            bizUserType = sysUser?.BizUserType ?? (IsHqRole(roles) ? "MAIN.HQ" : "DEALER")
        };
    }

    private static readonly string[] HqRoles = ["Admin", "admin", "HQ_Admin", "HQ_Manager", "HQ_Staff"];
    private static bool IsHqRole(IEnumerable<string> roles) => roles.Any(r => HqRoles.Contains(r, StringComparer.OrdinalIgnoreCase));
}
