using System.Security.Claims;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>Đại lý không xem, không tạo được chứng từ của đại lý khác.</summary>
public class DealerScopeTests
{
    [Fact]
    public async Task DaiLy_ChiThayDuLieuCuaMinh_VaDongDungChung()
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        AppDbContext Open(string? dealer, bool hq) => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options,
            new TenantContext { OrgId = TenantContext.DefaultOrgId, DealerCode = dealer, IsHQ = hq });

        await using (var hq = Open(null, true))
        {
            await hq.Database.EnsureCreatedAsync();
            hq.AddRange(new MngQuota { DealerCode = "DL001", SpecCode = "A" }, new MngQuota { DealerCode = "DL002", SpecCode = "B" }, new MngQuota { DealerCode = "", SpecCode = "C" },
                new MstDealer { DealerCode = "DL001" }, new MstDealer { DealerCode = "DL002" });
            await hq.SaveChangesAsync();
            Assert.Equal(3, await hq.Set<MngQuota>().CountAsync());
        }
        await using (var dealer = Open("DL001", false))
        {
            Assert.Equal(["A", "C"], await dealer.Set<MngQuota>().OrderBy(x => x.SpecCode).Select(x => x.SpecCode).ToListAsync());
            Assert.Equal(2, await dealer.Set<MstDealer>().CountAsync());
            dealer.Add(new MngQuota { DealerCode = "DL002", SpecCode = "D" });
            await dealer.SaveChangesAsync();
        }
        await using (var hq = Open(null, true))
            Assert.Equal("DL001", (await hq.Set<MngQuota>().SingleAsync(x => x.SpecCode == "D")).DealerCode);
        await using (var none = Open(null, false))   // vai Đại lý chưa khai mã đại lý
        {
            Assert.Equal(["C"], await none.Set<MngQuota>().Select(x => x.SpecCode).ToListAsync());
            none.Add(new MngQuota { DealerCode = "DL002", SpecCode = "E" });
            Assert.Equal(403, (await Assert.ThrowsAsync<CarDomainException>(() => none.SaveChangesAsync())).StatusCode);
        }
    }

    [Theory]
    [InlineData("Dealer", "DL001", "0", false)]
    [InlineData("Dealer", null, null, false)]
    [InlineData("Dealer,User", null, "0", false)]
    [InlineData("Dealer", "DL001", "1", true)]
    [InlineData("Admin", "DL001", "0", true)]
    [InlineData("Sales", "DL001", "0", false)]
    [InlineData("Sales", null, "0", true)]
    [InlineData("User", null, null, true)]
    [InlineData("service", null, "1", false)]
    public void SeesAllDealers(string roles, string? dealer, string? flagHq, bool expected) =>
        Assert.Equal(expected, AccessRules.SeesAllDealers(new ClaimsPrincipal(new ClaimsIdentity(roles.Split(',').Select(r => new Claim("role", r)), "Test")), dealer, flagHq));
}
