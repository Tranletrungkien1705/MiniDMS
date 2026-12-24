using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>Mật khẩu mẫu có chữ rõ trong mã nguồn chỉ dùng để demo ngoài Production; khởi động lại không cấp lại quyền đã gỡ.</summary>
[Collection("WebHostEnv")]
public class SamplePasswordTests
{
    private const string Sales = "sales@minidms.com", Password = "Sales@123";

    [Fact]
    public async Task MatKhauMau_ChiDungDuocNgoaiProduction()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory(); // môi trường Testing, có tài khoản demo
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(client, Password)).StatusCode);

        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production"); // factory trả lại giá trị cũ khi dọn
        using var locked = await LoginAsync(client, Password);
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
        Assert.Contains("Mật khẩu mặc định đã bị khóa", await ErrorAsync(locked));
        using var wrong = await LoginAsync(client, "Kho@123"); // mật khẩu mẫu của tài khoản khác: không khớp thì chỉ báo sai
        Assert.Equal("Email hoặc mật khẩu không đúng.", await ErrorAsync(wrong));

        using var scope = factory.Services.CreateScope();
        var users = new SysUserService(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        await Assert.ThrowsAsync<CarDomainException>(() => users.CreateAsync(new SysUserCreateReq { UserCode = "moi@test.local", UserName = "Mới", UserPassword = Password }, "test"));
    }

    [Fact]
    public async Task KhoiDongLai_GiuMatKhauVaiVaTrangThaiKhoa()
    {
        using var factory = new SpaAuthAndPureReactTests.SpaWebFactory();
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        foreach (var u in await users.Users.ToListAsync())
        {
            await users.RemoveFromRolesAsync(u, await users.GetRolesAsync(u));
            u.PasswordHash = users.PasswordHasher.HashPassword(u, "Mat-khau-da-doi-1");
            u.LockoutEnd = DateTimeOffset.UtcNow.AddYears(1);
            await users.UpdateAsync(u);
        }
        await db.SysUsers.IgnoreQueryFilters().ExecuteUpdateAsync(s => s.SetProperty(x => x.FlagActive, "0").SetProperty(x => x.FlagSysAdmin, "0").SetProperty(x => x.UserPassword, "da-doi"));
        await db.SysUserInGroups.IgnoreQueryFilters().ExecuteDeleteAsync();
        db.ChangeTracker.Clear();
        var before = await SnapshotAsync(db);

        await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync();
        db.ChangeTracker.Clear();
        Assert.Equal(before, await SnapshotAsync(db));
    }

    private static async Task<string> SnapshotAsync(AppDbContext db) => string.Join("\n",
        (await db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync()).Select(u => $"{u.Email}|{u.PasswordHash}|{u.LockoutEnd}")
        .Append($"vai {await db.UserRoles.CountAsync()}, nhóm {await db.SysUserInGroups.IgnoreQueryFilters().CountAsync()}")
        .Concat((await db.SysUsers.IgnoreQueryFilters().AsNoTracking().OrderBy(u => u.UserCode).ToListAsync()).Select(u => $"{u.UserCode}|{u.UserPassword}|{u.FlagActive}|{u.FlagSysAdmin}")));

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string password) =>
        client.PostAsJsonAsync("/api/v1/auth/login", new { email = Sales, password });

    private static async Task<string?> ErrorAsync(HttpResponseMessage res) =>
        (await res.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("error").GetString();
}
