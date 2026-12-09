using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

/// <summary>Ngữ cảnh tenant của request. Middleware set OrgId (từ claim "OrgId" của user), DbContext lọc.</summary>
public interface ITenantContext
{
    Guid OrgId { get; set; }
    /// <summary>Mã đại lý của user (null với user HQ).</summary>
    string? DealerCode { get; set; }
    /// <summary>true = user HQ (xem toàn bộ đại lý). Mặc định true để không phá unit test không set dealer.</summary>
    bool IsHQ { get; set; }
    string? UserCode { get; set; }
}

public sealed class TenantContext : ITenantContext
{
    /// <summary>Org mặc định (user/dữ liệu seed). Cố định để ổn định qua các lần khởi động.</summary>
    public static readonly Guid DefaultOrgId = new("44444444-4444-4444-4444-444444444444");
    public const string DefaultApiKey = "demo-minidms";
    public const string ClaimType = "OrgId";

    public const string DealerCodeClaim = "DealerCode";
    public const string FlagHqClaim = "FlagHQ";
    public const string UserCodeClaim = "UserCode";

    public Guid OrgId { get; set; } = DefaultOrgId;
    public string? DealerCode { get; set; }
    public bool IsHQ { get; set; } = true;
    public string? UserCode { get; set; }
}

/// <summary>Gắn claim "OrgId" vào principal khi đăng nhập → cookie mang OrgId, khỏi truy DB mỗi request.</summary>
public sealed class OrgClaimsPrincipalFactory(
    UserManager<ApplicationUser> userMgr,
    RoleManager<IdentityRole> roleMgr,
    Microsoft.Extensions.Options.IOptions<IdentityOptions> options,
    AppDbContext db)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userMgr, roleMgr, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var id = await base.GenerateClaimsAsync(user);
        id.AddClaim(new Claim(TenantContext.ClaimType, user.OrgId.ToString()));

        var key = (user.Email ?? user.UserName ?? "").Trim().ToLowerInvariant();
        if (key.Length > 0)
        {
            var sys = await db.SysUsers.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(u => (u.Email != null && u.Email.ToLower() == key) || u.UserCode.ToLower() == key);
            if (sys != null)
            {
                if (!string.IsNullOrWhiteSpace(sys.DealerCode))
                    id.AddClaim(new Claim(TenantContext.DealerCodeClaim, sys.DealerCode));
                id.AddClaim(new Claim(TenantContext.FlagHqClaim, sys.FlagHQ ?? "0"));
                id.AddClaim(new Claim(TenantContext.UserCodeClaim, sys.UserCode));
            }
        }
        return id;
    }
}
