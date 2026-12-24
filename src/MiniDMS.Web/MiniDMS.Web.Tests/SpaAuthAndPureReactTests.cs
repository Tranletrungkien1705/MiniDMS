using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Kiểm thử E2E kiến trúc 100% React SPA + JSON Cookie Auth (/api/v1/auth/*) + BI Endpoints.
/// </summary>
[Collection("WebHostEnv")]
public class SpaAuthAndPureReactTests : IClassFixture<SpaAuthAndPureReactTests.SpaWebFactory>
{
    private readonly SpaWebFactory _factory;

    public SpaAuthAndPureReactTests(SpaWebFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Root_ServesReactSpaDirectly_WithoutRedirectToRazorLogin()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var res = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("text/html", res.Content.Headers.ContentType?.MediaType);
        var html = await res.Content.ReadAsStringAsync();
        Assert.Contains("id=\"root\"", html);
        Assert.DoesNotContain("/Account/Login", html);
    }

    [Fact]
    public async Task AuthMe_Unauthenticated_Returns200False_Then_LoginCookie_UnlocksApiAndBi()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });

        // 1. Unauthenticated /api/v1/auth/me -> 200 { authenticated: false } (zero console 401 on SPA boot)
        var meAnon = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/me");
        Assert.False(meAnon.GetProperty("authenticated").GetBoolean());

        // 2. Unauthenticated business API -> 401 Unauthorized (NOT 302 Razor redirect)
        var dashAnon = await client.GetAsync("/api/v1/dashboard");
        Assert.Equal(HttpStatusCode.Unauthorized, dashAnon.StatusCode);

        // 3. Invalid password -> 401
        var badLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@minidms.com", password = "WrongPassword!" });
        Assert.Equal(HttpStatusCode.Unauthorized, badLogin.StatusCode);

        // 4. Valid seeded admin login -> 200 OK + Identity cookie
        var goodLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@minidms.com", password = "Admin@123", rememberMe = true });
        Assert.Equal(HttpStatusCode.OK, goodLogin.StatusCode);
        var loginJson = await goodLogin.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(loginJson.GetProperty("ok").GetBoolean());
        Assert.Equal("admin@minidms.com", loginJson.GetProperty("user").GetProperty("email").GetString());

        // 5. Authenticated /api/v1/auth/me & BI endpoints
        var meAuth = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/me");
        Assert.True(meAuth.GetProperty("authenticated").GetBoolean());
        Assert.Equal("admin@minidms.com", meAuth.GetProperty("user").GetProperty("email").GetString());

        var biCredit = await client.GetFromJsonAsync<JsonElement>("/api/v1/bi/credit-guarantee-utilization");
        Assert.True(biCredit.GetProperty("totalCreditLimit").GetDecimal() > 0m);
        Assert.True(biCredit.GetProperty("items").GetArrayLength() >= 1);

        var biFunnel = await client.GetFromJsonAsync<JsonElement>("/api/v1/bi/workflow-funnel");
        Assert.Equal(6, biFunnel.GetProperty("stages").GetArrayLength());

        var xlsxRes = await client.GetAsync("/api/v1/bi/credit-guarantee-utilization/export.xlsx");
        Assert.Equal(HttpStatusCode.OK, xlsxRes.StatusCode);
        var xlsxBytes = await xlsxRes.Content.ReadAsByteArrayAsync();
        Assert.True(xlsxBytes.Length > 1000);
        Assert.Equal((byte)'P', xlsxBytes[0]);
        Assert.Equal((byte)'K', xlsxBytes[1]);

        var pdfRes = await client.GetAsync("/api/v1/bi/credit-guarantee-utilization/export.pdf");
        Assert.Equal(HttpStatusCode.OK, pdfRes.StatusCode);
        var pdfBytes = await pdfRes.Content.ReadAsByteArrayAsync();
        Assert.True(pdfBytes.Length > 1000);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdfBytes, 0, 5));

        // 6. Logout clears cookie
        var logoutRes = await client.PostAsync("/api/v1/auth/logout", null);
        Assert.Equal(HttpStatusCode.OK, logoutRes.StatusCode);

        var meAfter = await client.GetFromJsonAsync<JsonElement>("/api/v1/auth/me");
        Assert.False(meAfter.GetProperty("authenticated").GetBoolean());

        var dashAfter = await client.GetAsync("/api/v1/dashboard");
        Assert.Equal(HttpStatusCode.Unauthorized, dashAfter.StatusCode);
    }

    [Fact]
    public async Task GlobalAdminAccounts_FromEnvironmentOnly_AndIdempotent()
    {
        const string email = "quan.tri@congty.vn";
        using var scope = _factory.Services.CreateScope();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
        Assert.Equal(["admin@minidms.com"], (await userMgr.GetUsersInRoleAsync("Admin")).Select(u => u.Email!)); // không có quản trị viết cứng

        Environment.SetEnvironmentVariable("VINA_GLOBAL_ADMIN_EMAILS", email);
        try
        {
            await seeder.SeedAsync();
            Assert.Null(await userMgr.FindByEmailAsync(email)); // thiếu mật khẩu thì không tạo
            Environment.SetEnvironmentVariable("SEED_ADMIN_PASSWORD", "Mat-khau-moi-truong-1");
            await seeder.SeedAsync();
            var user = (await userMgr.FindByEmailAsync(email))!;
            Assert.True(await userMgr.IsInRoleAsync(user, "Admin"));
            await userMgr.RemoveFromRoleAsync(user, "Admin");
            var hash = user.PasswordHash;
            Environment.SetEnvironmentVariable("SEED_ADMIN_PASSWORD", "Mat-khau-moi-truong-2");
            await seeder.SeedAsync();
            Assert.False(await userMgr.IsInRoleAsync(user, "Admin"));
            Assert.Equal(hash, (await db.Users.AsNoTracking().SingleAsync(u => u.Email == email)).PasswordHash);
            Assert.Equal(1, await db.SysUsers.CountAsync(u => u.UserCode == email));
        }
        finally
        {
            Environment.SetEnvironmentVariable("VINA_GLOBAL_ADMIN_EMAILS", null);
            Environment.SetEnvironmentVariable("SEED_ADMIN_PASSWORD", null);
        }
    }

    public sealed class SpaWebFactory : WebApplicationFactory<Program>
    {
        private readonly string _tempDbPath = Path.Combine(Path.GetTempPath(), $"minidms_spa_auth_{Guid.NewGuid():N}.db");
        private string? _prevConn;
        private string? _prevEnv;

        public SpaWebFactory()
        {
            _prevConn = Environment.GetEnvironmentVariable("CONNECTION_STRING");
            _prevEnv = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            Environment.SetEnvironmentVariable("CONNECTION_STRING", $"Data Source={_tempDbPath}");
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            Environment.SetEnvironmentVariable("CONNECTION_STRING", _prevConn);
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", _prevEnv);
            foreach (var suffix in new[] { "", "-wal", "-shm" })
            {
                var p = _tempDbPath + suffix;
                if (File.Exists(p))
                {
                    try { File.Delete(p); } catch { }
                }
            }
        }
    }
}
