using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>Người gọi tự khai mã tổ chức trong thân yêu cầu thì bản ghi vẫn phải nằm ở tổ chức của phiên.</summary>
public class OrgStampTests
{
    [Fact]
    public async Task OrgId_FromBody_IsIgnored_OnAddAndUpdate()
    {
        using var conn = new SqliteConnection("DataSource=:memory:"); conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        AppDbContext New() => new(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        var other = Guid.NewGuid();
        await using (var db = New())
        {
            await db.Database.EnsureCreatedAsync();
            db.Add(new Customer { OrgId = other, Code = "X", Name = "X" });
            await db.SaveChangesAsync();
        }
        int id;
        await using (var db = New())
        {
            var row = await db.Set<Customer>().SingleAsync(); // bộ lọc tổ chức vẫn thấy: đã về đúng phiên
            id = row.Id;
            row.OrgId = other;
            await db.SaveChangesAsync();
        }
        await using (var db = New())
        {
            Assert.Equal(TenantContext.DefaultOrgId, (await db.Set<Customer>().AsNoTracking().SingleAsync()).OrgId);
            db.Update(new Customer { Id = id, OrgId = other, Code = "X", Name = "X" }); // đối tượng rời lấy thẳng từ thân yêu cầu
            await db.SaveChangesAsync();
        }
        await using (var db = New())
            Assert.Equal(TenantContext.DefaultOrgId, (await db.Set<Customer>().SingleAsync()).OrgId);
    }

    [Fact]
    public async Task HaiNguoiCungXacNhanDon_ChiMotLuotThang()
    {
        using var conn = new SqliteConnection("DataSource=:memory:"); conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        AppDbContext New() => new(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        await using var a = New(); await a.Database.EnsureCreatedAsync();
        a.Add(new Order { OrderNo = "D1", Customer = new Customer { Code = "K", Name = "K" } });
        await a.SaveChangesAsync();
        await using var b = New();
        var first = await a.Orders.SingleAsync(); var second = await b.Orders.SingleAsync();
        first.Status = OrderStatus.Confirmed; await a.SaveChangesAsync();
        second.Status = OrderStatus.Cancelled;
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => b.SaveChangesAsync());
    }
}
