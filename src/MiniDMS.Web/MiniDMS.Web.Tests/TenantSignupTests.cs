using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>Người tự đăng ký không có vai, không có phiên cho tới khi quản trị duyệt; hai doanh nghiệp không thấy dữ liệu của nhau.</summary>
[Collection("WebHostEnv")]
public class TenantSignupTests
{
    private const string Mark = "DAU-RIENG-77", Stranger = "nguoi.la@ngoai.vn", Password = "Mat-khau-la-9";

    private static object Form(string email) => new { companyName = "Công ty Người Lạ", email, password = Password, fullName = "Người Lạ", role = "SuperAdmin", orgId = Guid.NewGuid(), consentProfileAndLogin = true };

    [Fact]
    public async Task DangKyMoi_KhongVai_KhongPhien_ChoDuyet_RoiMoiVaoDuocVoiVaiQuanTriChon()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory();
        using var stranger = factory.CreateClient();
        var register = await stranger.PostAsJsonAsync("/api/v1/auth/register", Form(Stranger));
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);
        Assert.False(register.Headers.Contains("Set-Cookie"));
        Assert.Equal(HttpStatusCode.Unauthorized, (await stranger.GetAsync("/api/v1/dashboard")).StatusCode);
        using (var scope = factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = (await users.FindByEmailAsync(Stranger))!;
            Assert.Empty(await users.GetRolesAsync(user));
            Assert.Equal(TenantContext.DefaultOrgId, user.OrgId);
            Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<AppDbContext>().Orgs.CountAsync());
            var sys = await scope.ServiceProvider.GetRequiredService<AppDbContext>().SysUsers.SingleAsync(u => u.UserCode == Stranger);
            Assert.Equal(("0", "0", "0"), (sys.FlagActive, sys.FlagSysAdmin, sys.FlagHQ));
        }
        var login = new { email = Stranger, password = Password };
        var pending = await stranger.PostAsJsonAsync("/api/v1/auth/login", login);
        Assert.Equal(HttpStatusCode.Forbidden, pending.StatusCode);
        Assert.Contains("ACCOUNT_PENDING", await pending.Content.ReadAsStringAsync());

        using var sales = await SignInAsync(factory, "sales@minidms.com", "Sales@123");
        var activate = $"/api/v1/sys-users/{Stranger}/activate";
        Assert.Equal(HttpStatusCode.Forbidden, (await sales.PostAsJsonAsync(activate, new { flagActive = "1", role = "Admin" })).StatusCode);
        foreach (var path in new[] { "sys-users", "sys-users/active", "sys-users/export", $"sys-users/{Stranger}", "sys-groups/GRP_ADMIN_HQ/users" })
            Assert.Equal(HttpStatusCode.Forbidden, (await sales.GetAsync("/api/v1/" + path)).StatusCode);

        using var admin = await SignInAsync(factory, "admin@minidms.com", "Admin@123");
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync(activate, new { flagActive = "1" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync(activate, new { flagActive = "1", role = "service" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.PostAsJsonAsync("/api/v1/auth/login", login)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync(activate, new { flagActive = "1", role = "Dealer" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await stranger.PostAsJsonAsync("/api/v1/auth/login", login)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await stranger.GetAsync("/api/v1/dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.GetAsync("/api/v1/sys-users")).StatusCode);
    }

    [Fact]
    public async Task DoanhNghiepKhac_KhongThayDuLieuCuaNhau()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory();
        using var owner = await SignInAsync(factory, "admin@minidms.com", "Admin@123");
        var marked = await MarkDefaultOrgAsync(factory);
        Assert.True(marked > 50, $"chỉ đánh dấu được {marked} bảng");
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var org = new Org { Name = "Công ty Người Lạ", ApiKey = "dms_thu" };
            db.Orgs.Add(org);
            await db.SaveChangesAsync();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser { UserName = Stranger, Email = Stranger, OrgId = org.Id };
            Assert.True((await users.CreateAsync(user, Password)).Succeeded);
            await users.AddToRoleAsync(user, "Admin");
        }
        using var stranger = await SignInAsync(factory, Stranger, Password);

        var paths = factory.Services.GetServices<EndpointDataSource>().SelectMany(d => d.Endpoints).OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods.Contains("GET") == true)
            .Select(e => "/" + e.RoutePattern.RawText!.TrimStart('/')).Where(p => p.StartsWith("/api/") && !p.Contains('{') && !p.Contains("export") && !p.Contains("stream")).Distinct().ToList();
        var leaks = new List<string>();
        var seenByOwner = 0;
        foreach (var path in paths)
        {
            if ((await ReadAsync(stranger, path)).Contains(Mark)) leaks.Add(path);
            if ((await ReadAsync(owner, path)).Contains(Mark)) seenByOwner++;
        }
        Assert.True(seenByOwner > 50, $"chủ dữ liệu chỉ thấy dấu ở {seenByOwner}/{paths.Count} đường, bài thử không đủ nghĩa");
        Assert.True(leaks.Count == 0, "Doanh nghiệp mới thấy dữ liệu nơi khác: " + string.Join(", ", leaks));
    }

    [Fact]
    public async Task PhienMiniSso_ToChucKhac_KhongThayVaKhongGhiDuocDuLieuGoc()
    {
        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64));
        using var spa = new SpaAuthAndPureReactTests.SpaWebFactory();
        using var factory = spa.WithWebHostBuilder(b => b.ConfigureServices(s => s.PostConfigure<Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions>("Bearer", o =>
        {
            o.ConfigurationManager = null;
            o.Configuration = new();
            o.TokenValidationParameters = new() { ValidateIssuer = false, ValidateAudience = false, IssuerSigningKey = key, NameClaimType = "name", RoleClaimType = "role" };
        })));
        HttpClient SignIn(string tenant)
        {
            var http = factory.CreateClient();
            http.DefaultRequestHeaders.Authorization = new("Bearer", new Microsoft.IdentityModel.JsonWebTokens.JsonWebTokenHandler().CreateToken(new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Claims = new Dictionary<string, object> { ["sub"] = "zz", ["name"] = "zz", ["role"] = "Admin", ["tenant"] = tenant },
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new(key, "HS256")
            }));
            return http;
        }
        using var owner = SignIn("VinaCore");
        using var other = SignIn("DongDo");
        Assert.True(await MarkDefaultOrgAsync(factory) > 50);
        var paths = factory.Services.GetServices<EndpointDataSource>().SelectMany(d => d.Endpoints).OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods.Contains("GET") == true)
            .Select(e => "/" + e.RoutePattern.RawText!.TrimStart('/')).Where(p => p.StartsWith("/api/") && !p.Contains('{') && !p.Contains("export") && !p.Contains("stream")).Distinct().ToList();
        var leaks = new List<string>();
        var seenByOwner = 0;
        foreach (var path in paths)
        {
            if ((await ReadAsync(other, path)).Contains(Mark)) leaks.Add(path);
            if ((await ReadAsync(owner, path)).Contains(Mark)) seenByOwner++;
        }
        Assert.True(seenByOwner > 50, $"chủ dữ liệu chỉ thấy dấu ở {seenByOwner}/{paths.Count} đường");
        Assert.True(leaks.Count == 0, "Tổ chức khác thấy dữ liệu gốc: " + string.Join(", ", leaks));

        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/api/v1/approval-matrix/rules")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await other.GetAsync("/api/v1/approval-matrix/rules")).StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var asset = new MediaAsset { Id = Guid.NewGuid().ToString("N"), OwnerType = "zz" };
        db.MediaAssets.Add(asset);
        await db.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await other.DeleteAsync("/api/v1/media/" + asset.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await owner.DeleteAsync("/api/v1/media/" + asset.Id)).StatusCode);
    }

    [Fact]
    public async Task DangKyTrungNguoiDungDaCo_BiTuChoi_KhongGhiDe()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory();
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.SysUsers.Add(new() { OrgId = TenantContext.DefaultOrgId, UserCode = Stranger, UserName = "Người cũ", Email = Stranger, DealerCode = "DL-CUA-NGUOI-KHAC", FlagHQ = "1", FlagActive = "1" });
        await db.SaveChangesAsync();
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/v1/auth/register", Form(Stranger.ToUpperInvariant()))).StatusCode);
        Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().FindByEmailAsync(Stranger));
        var kept = await db.SysUsers.AsNoTracking().SingleAsync(u => u.UserCode == Stranger);
        Assert.Equal(("Người cũ", "1"), (kept.UserName, kept.FlagActive));
    }

    [Theory]
    [InlineData("role=service", true)]
    [InlineData("role=VaiLa", true)]
    [InlineData("", true)]
    [InlineData("role=Admin;tenant=CHUA-GAN", true)]
    [InlineData("role=User", false)]
    [InlineData("role=admin", false)]
    public void VaiLaVaNguoiChuaGan_LaBenNgoai(string claims, bool external) =>
        Assert.Equal(external, MiniDMS.Services.AccessRules.IsExternal(new(new System.Security.Claims.ClaimsIdentity(
            claims.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Split('=')).Select(p => new System.Security.Claims.Claim(p[0], p[1])), "Test"))));

    // Trợ lý không phải controller nhưng vẫn đọc và soạn dữ liệu theo vai.
    [Fact]
    public async Task VaiLaVaNguoiChuaGan_KhongDungDuocTroLy()
    {
        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64));
        using var spa = new SpaAuthAndPureReactTests.SpaWebFactory();
        using var factory = spa.WithWebHostBuilder(b => b.ConfigureServices(s => s.PostConfigure<Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions>("Bearer", o =>
        {
            o.ConfigurationManager = null;
            o.Configuration = new();
            o.TokenValidationParameters = new() { ValidateIssuer = false, ValidateAudience = false, IssuerSigningKey = key, NameClaimType = "name", RoleClaimType = "role" };
        })));
        using var http = factory.CreateClient();
        foreach (var (role, tenant, blocked) in new[] { ("Admin", "CHUA-GAN", true), ("service", "ACME", true), ("Admin", "VinaCore", false) })
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/copilot/chat") { Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json") };
            req.Headers.Authorization = new("Bearer", new Microsoft.IdentityModel.JsonWebTokens.JsonWebTokenHandler().CreateToken(new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
            {
                Claims = new Dictionary<string, object> { ["sub"] = "gate", ["name"] = "gate", ["role"] = role, ["tenant"] = tenant },
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new(key, "HS256")
            }));
            var res = await http.SendAsync(req);
            Assert.NotEqual(HttpStatusCode.Unauthorized, res.StatusCode);
            Assert.Equal(blocked, res.StatusCode == HttpStatusCode.Forbidden);
        }
    }

    [Fact]
    public async Task VaiThap_KhongDoiDuocMatKhauNguoiKhac()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory();
        async Task<string> Passwords()
        {
            using var scope = factory.Services.CreateScope();
            return string.Join("|", await scope.ServiceProvider.GetRequiredService<AppDbContext>().SysUsers.IgnoreQueryFilters().OrderBy(u => u.Id).Select(u => u.UserCode + "=" + u.UserPassword).ToListAsync());
        }
        var before = await Passwords();
        var target = before.Split('|')[0].Split('=')[0];
        using var guest = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PostAsJsonAsync($"/api/v1/sys-users/{target}/change-password", new { newPassword = "Mat-khau-moi-1" })).StatusCode);
        using var sales = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await sales.PostAsJsonAsync("/api/v1/auth/login", new { email = "sales@minidms.com", password = "Sales@123" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await sales.PostAsJsonAsync($"/api/v1/sys-users/{target}/change-password", new { newPassword = "Mat-khau-moi-1" })).StatusCode);
        Assert.Equal(before, await Passwords());
    }

    [Fact]
    public async Task NhapSaiNhieuLan_ChiChanDungDiaChiDo()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory();
        async Task<HttpStatusCode> Login(string ip, string password)
        {
            using var c = factory.CreateClient();
            c.DefaultRequestHeaders.Add("CF-Connecting-IP", ip);
            return (await c.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@minidms.com", password })).StatusCode;
        }
        for (var i = 0; i < 5; i++) Assert.Equal(HttpStatusCode.Unauthorized, await Login("203.0.113.7", "sai-" + i));
        Assert.Equal(HttpStatusCode.TooManyRequests, await Login("203.0.113.7", "Admin@123"));
        Assert.Equal(HttpStatusCode.OK, await Login("203.0.113.8", "Admin@123"));
    }

    private static async Task<HttpClient> SignInAsync(SpaAuthAndPureReactTests.SpaWebFactory factory, string email, string password)
    {
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password })).StatusCode);
        return client;
    }

    private static async Task<string> ReadAsync(HttpClient client, string path)
    {
        using var res = await client.GetAsync(path);
        return await res.Content.ReadAsStringAsync();
    }

    /// <summary>Ghi dấu vào một cột tên hoặc ghi chú ở mọi bảng có dữ liệu của tổ chức mặc định.</summary>
    private static async Task<int> MarkDefaultOrgAsync(Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var marked = 0;
        foreach (var e in db.Model.GetEntityTypes().Where(e => e.FindProperty("OrgId") is not null && e.GetTableName() is not null))
        {
            var column = e.GetProperties().Where(p => p.ClrType == typeof(string) && !p.IsKey() && !p.GetContainingIndexes().Any(i => i.IsUnique))
                .OrderByDescending(p => p.Name.EndsWith("Name")).ThenByDescending(p => p.Name.Contains("Remark") || p.Name.Contains("Note")).FirstOrDefault();
            if (column is null || !(column.Name.EndsWith("Name") || column.Name.Contains("Remark") || column.Name.Contains("Note"))) continue;
#pragma warning disable EF1002 // tên bảng và cột lấy từ mô hình, không phải dữ liệu người dùng
            if (await db.Database.ExecuteSqlRawAsync($"UPDATE \"{e.GetTableName()}\" SET \"{column.GetColumnName()}\" = '{Mark}' WHERE \"{e.FindProperty("OrgId")!.GetColumnName()}\" = {{0}}", TenantContext.DefaultOrgId) > 0) marked++;
#pragma warning restore EF1002
        }
        return marked;
    }
}
