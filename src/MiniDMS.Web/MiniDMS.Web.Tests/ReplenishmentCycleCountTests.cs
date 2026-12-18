using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniDMS.Data;
using Xunit;

namespace MiniDMS.Web.Tests;

[Collection("WebHostEnv")]
public class ReplenishmentCycleCountTests : IClassFixture<PlatformCopilotAndConsentTests.PlatformWebFactory>
{
    private readonly PlatformCopilotAndConsentTests.PlatformWebFactory _factory;

    public ReplenishmentCycleCountTests(PlatformCopilotAndConsentTests.PlatformWebFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> CreateClientForAsync(string email, string password)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var loginRes = await client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email,
            password,
            rememberMe = false
        });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        return client;
    }

    [Fact]
    public async Task Replenishment_ReorderPoint_Calculation_And_Crud_Works()
    {
        using var anon = _factory.CreateClient();
        var unauthRes = await anon.GetAsync("/api/v1/replenishment/suggestions");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthRes.StatusCode);

        using var admin = await CreateClientForAsync("admin@minidms.com", "Admin@123");

        // 1. Seeded suggestions contain below-ROP items with accurate formula
        var sugJson = await admin.GetFromJsonAsync<JsonElement>("/api/v1/replenishment/suggestions");
        var items = sugJson.GetProperty("items").EnumerateArray().ToList();
        Assert.True(items.Count >= 5);

        foreach (var item in items)
        {
            var onHand = item.GetProperty("onHandQty").GetDecimal();
            var onOrder = item.GetProperty("onOrderQty").GetDecimal();
            var reserved = item.GetProperty("reservedQty").GetDecimal();
            var minQty = item.GetProperty("minQty").GetDecimal();
            var maxQty = item.GetProperty("maxQty").GetDecimal();
            var net = item.GetProperty("netAvailableQty").GetDecimal();
            var suggested = item.GetProperty("suggestedOrderQty").GetDecimal();

            Assert.Equal(onHand + onOrder - reserved, net);
            Assert.True(item.GetProperty("isBelowRop").GetBoolean());
            Assert.True(net < minQty);
            Assert.Equal(Math.Max(0m, maxQty - net), suggested);
            Assert.True(item.GetProperty("daysOfSupply").GetDecimal() >= 0m);
        }

        // 2. Create & Update reorder point rule
        var skuCode = $"PT-TEST-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var createRes = await admin.PostAsJsonAsync("/api/v1/reorder-points", new
        {
            skuCode,
            skuName = "Cụm bơm xăng cao áp kiểm thử",
            warehouseId = "KHO-HN-01",
            warehouseName = "Kho Trung tâm Hà Nội",
            onHandQty = 4m,
            onOrderQty = 1m,
            reservedQty = 2m,
            minQty = 10m,
            maxQty = 30m,
            safetyStock = 5m,
            leadTimeDays = 4,
            dailyDemandAvg = 1.0m,
            unitCost = 1_500_000m,
            preferredSupplierId = "SUP-TEST-A",
            preferredSupplierName = "Nhà cung cấp Kiểm thử A",
            abcClass = "A"
        });
        Assert.Equal(HttpStatusCode.OK, createRes.StatusCode);
        var createdItem = (await createRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        var policyId = createdItem.GetProperty("id").GetInt64();
        Assert.Equal(3m, createdItem.GetProperty("netAvailableQty").GetDecimal());
        Assert.Equal(27m, createdItem.GetProperty("suggestedOrderQty").GetDecimal());
        Assert.True(createdItem.GetProperty("isCritical").GetBoolean()); // (4-2)/1 = 2d < 4d leadTime

        var updRes = await admin.PutAsJsonAsync($"/api/v1/reorder-points/{policyId}", new
        {
            skuName = "Cụm bơm xăng cao áp cập nhật",
            warehouseId = "KHO-HN-01",
            warehouseName = "Kho Trung tâm Hà Nội",
            onHandQty = 4m,
            onOrderQty = 1m,
            reservedQty = 2m,
            minQty = 12m,
            maxQty = 35m,
            safetyStock = 6m,
            leadTimeDays = 4,
            dailyDemandAvg = 1.0m,
            unitCost = 1_500_000m,
            preferredSupplierId = "SUP-TEST-A",
            preferredSupplierName = "Nhà cung cấp Kiểm thử A",
            abcClass = "A",
            isActive = true
        });
        Assert.Equal(HttpStatusCode.OK, updRes.StatusCode);
        var updItem = (await updRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        Assert.Equal(32m, updItem.GetProperty("suggestedOrderQty").GetDecimal());
    }

    [Fact]
    public async Task Replenishment_GeneratePo_GroupsBySupplier_And_IncrementsOnOrderQty()
    {
        using var dealer = await CreateClientForAsync("dealer@minidms.com", "Dealer@123");
        using var warehouse = await CreateClientForAsync("warehouse@minidms.com", "Kho@123");

        // Create two below-ROP policies across two distinct suppliers
        var s1 = $"PT-SUP1-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";
        var s2 = $"PT-SUP2-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";
        var s3 = $"PT-SUP3-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";

        var p1Res = await warehouse.PostAsJsonAsync("/api/v1/reorder-points", new
        {
            skuCode = s1,
            skuName = "Phụ tùng NCC Alpha 1",
            warehouseId = "KHO-HN-01",
            warehouseName = "Kho Trung tâm Hà Nội",
            onHandQty = 3m,
            onOrderQty = 0m,
            reservedQty = 1m,
            minQty = 10m,
            maxQty = 25m,
            safetyStock = 4m,
            leadTimeDays = 5,
            dailyDemandAvg = 1m,
            unitCost = 100_000m,
            preferredSupplierId = "SUP-ALPHA",
            preferredSupplierName = "Alpha Auto Parts",
            abcClass = "A"
        });
        var p2Res = await warehouse.PostAsJsonAsync("/api/v1/reorder-points", new
        {
            skuCode = s2,
            skuName = "Phụ tùng NCC Alpha 2",
            warehouseId = "KHO-HN-01",
            warehouseName = "Kho Trung tâm Hà Nội",
            onHandQty = 2m,
            onOrderQty = 0m,
            reservedQty = 0m,
            minQty = 8m,
            maxQty = 20m,
            safetyStock = 3m,
            leadTimeDays = 5,
            dailyDemandAvg = 1m,
            unitCost = 200_000m,
            preferredSupplierId = "SUP-ALPHA",
            preferredSupplierName = "Alpha Auto Parts",
            abcClass = "B"
        });
        var p3Res = await warehouse.PostAsJsonAsync("/api/v1/reorder-points", new
        {
            skuCode = s3,
            skuName = "Phụ tùng NCC Beta 1",
            warehouseId = "KHO-HCM-01",
            warehouseName = "Kho Phân phối TP.HCM",
            onHandQty = 5m,
            onOrderQty = 0m,
            reservedQty = 2m,
            minQty = 12m,
            maxQty = 30m,
            safetyStock = 5m,
            leadTimeDays = 4,
            dailyDemandAvg = 1.5m,
            unitCost = 300_000m,
            preferredSupplierId = "SUP-BETA",
            preferredSupplierName = "Beta Motors Supply",
            abcClass = "A"
        });

        var id1 = (await p1Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item").GetProperty("id").GetInt64();
        var id2 = (await p2Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item").GetProperty("id").GetInt64();
        var id3 = (await p3Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item").GetProperty("id").GetInt64();

        // Dealer role cannot generate PO (403 Forbidden)
        var forbiddenRes = await dealer.PostAsJsonAsync("/api/v1/replenishment/generate-po", new
        {
            suggestionIds = new[] { id1 }
        });
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRes.StatusCode);

        // Generate POs for 3 items -> should create 2 POs (SUP-ALPHA with 2 SKUs, SUP-BETA with 1 SKU)
        var genRes = await warehouse.PostAsJsonAsync("/api/v1/replenishment/generate-po", new
        {
            suggestionIds = new[] { id1, id2, id3 },
            quantities = new Dictionary<long, decimal>
            {
                [id1] = 23m,
                [id2] = 18m,
                [id3] = 27m
            }
        });
        Assert.Equal(HttpStatusCode.OK, genRes.StatusCode);
        var genJson = await genRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, genJson.GetProperty("createdCount").GetInt32());

        var orders = genJson.GetProperty("orders").EnumerateArray().ToList();
        var alphaPo = orders.Single(o => o.GetProperty("preferredSupplierId").GetString() == "SUP-ALPHA");
        var betaPo = orders.Single(o => o.GetProperty("preferredSupplierId").GetString() == "SUP-BETA");

        Assert.Equal(2, alphaPo.GetProperty("totalSkus").GetInt32());
        Assert.Equal(41m, alphaPo.GetProperty("totalQty").GetDecimal());
        Assert.Equal(1, betaPo.GetProperty("totalSkus").GetInt32());
        Assert.Equal(27m, betaPo.GetProperty("totalQty").GetDecimal());

        // Verify OnOrderQty incremented and no longer below ROP
        var ropJson = await warehouse.GetFromJsonAsync<JsonElement>("/api/v1/reorder-points");
        var updated1 = ropJson.GetProperty("items").EnumerateArray().Single(x => x.GetProperty("id").GetInt64() == id1);
        var updated3 = ropJson.GetProperty("items").EnumerateArray().Single(x => x.GetProperty("id").GetInt64() == id3);
        Assert.Equal(23m, updated1.GetProperty("onOrderQty").GetDecimal());
        Assert.False(updated1.GetProperty("isBelowRop").GetBoolean());
        Assert.Equal(27m, updated3.GetProperty("onOrderQty").GetDecimal());
        Assert.False(updated3.GetProperty("isBelowRop").GetBoolean());
    }

    [Fact]
    public async Task CycleCount_BlindMode_SubmitCounts_And_PostVariance_AdjustsStockAndLedger()
    {
        using var warehouse = await CreateClientForAsync("warehouse@minidms.com", "Kho@123");
        using var admin = await CreateClientForAsync("admin@minidms.com", "Admin@123");

        // 1. Create blind cycle count session including seeded SKU PT-LOC-DAU-001 (which exists in Products & ReorderPolicies)
        decimal initialOnHand;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var pol = await db.ReorderPolicies.AsNoTracking().FirstAsync(p => p.SkuCode == "PT-LOC-DAU-001");
            initialOnHand = pol.OnHandQty;
        }

        var createRes = await warehouse.PostAsJsonAsync("/api/v1/cycle-counts/sessions", new
        {
            warehouseId = "KHO-HN-01",
            warehouseName = "Kho Trung tâm Hà Nội",
            abcClass = "A",
            blindMode = true,
            notes = "Kiểm kê mù kiểm thử tích hợp",
            lines = new[]
            {
                new { skuCode = "PT-LOC-DAU-001", skuName = "Lọc dầu động cơ chính hãng", binCode = "A1-01", systemQty = initialOnHand, unitCost = 95_000m },
                new { skuCode = "PT-AC-QUY-003", skuName = "Ắc quy AGM 12V-70Ah", binCode = "A1-04", systemQty = 5m, unitCost = 2_850_000m }
            }
        });
        Assert.Equal(HttpStatusCode.OK, createRes.StatusCode);
        var createdSession = (await createRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        var sessionId = createdSession.GetProperty("id").GetInt64();
        var sessionCode = createdSession.GetProperty("code").GetString()!;

        // Blind mode: systemQty must be null while Open
        Assert.True(createdSession.GetProperty("isSystemQtyHidden").GetBoolean());
        foreach (var ln in createdSession.GetProperty("lines").EnumerateArray())
        {
            Assert.Equal(JsonValueKind.Null, ln.GetProperty("systemQty").ValueKind);
            Assert.True(ln.GetProperty("systemQtyHidden").GetBoolean());
        }

        // 2. Submit counts (+2 on PT-LOC-DAU-001, -1 on PT-AC-QUY-003) -> reveals systemQty & computes variance
        var counted1 = initialOnHand + 2m;
        var counted2 = 4m;
        var submitRes = await warehouse.PostAsJsonAsync($"/api/v1/cycle-counts/{sessionId}/submit-counts", new
        {
            note = "Hoàn tất đếm thực tế",
            counts = new[]
            {
                new { skuCode = "PT-LOC-DAU-001", countedQty = counted1, note = "Thừa 2 cái ở kệ trên" },
                new { skuCode = "PT-AC-QUY-003", countedQty = counted2, note = "Thiếu 1 bình" }
            }
        });
        Assert.Equal(HttpStatusCode.OK, submitRes.StatusCode);
        var submitted = (await submitRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        Assert.Equal("Submitted", submitted.GetProperty("status").GetString());
        Assert.False(submitted.GetProperty("isSystemQtyHidden").GetBoolean());

        var expectedVarianceVal = (2m * 95_000m) + (-1m * 2_850_000m); // -2,660,000
        Assert.Equal(expectedVarianceVal, submitted.GetProperty("varianceValue").GetDecimal());

        var sLines = submitted.GetProperty("lines").EnumerateArray().ToList();
        var sLine1 = sLines.Single(l => l.GetProperty("skuCode").GetString() == "PT-LOC-DAU-001");
        Assert.Equal(initialOnHand, sLine1.GetProperty("systemQty").GetDecimal());
        Assert.Equal(2m, sLine1.GetProperty("varianceQty").GetDecimal());
        Assert.Equal(190_000m, sLine1.GetProperty("varianceAmount").GetDecimal());

        // 3. Warehouse role cannot post-variance (HqApprove policy -> 403)
        var whPostRes = await warehouse.PostAsJsonAsync($"/api/v1/cycle-counts/{sessionId}/post-variance", new { note = "Thử post" });
        Assert.Equal(HttpStatusCode.Forbidden, whPostRes.StatusCode);

        // 4. Admin posts variance -> status Posted, ReorderPolicy.OnHandQty adjusted & StockTransaction created
        var postRes = await admin.PostAsJsonAsync($"/api/v1/cycle-counts/{sessionId}/post-variance", new { note = "Quản lý duyệt điều chỉnh sổ kho" });
        Assert.Equal(HttpStatusCode.OK, postRes.StatusCode);
        var postJson = await postRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Posted", postJson.GetProperty("item").GetProperty("status").GetString());
        Assert.True(postJson.GetProperty("adjustedPoliciesCount").GetInt32() >= 2);
        Assert.True(postJson.GetProperty("ledgerEntriesCreated").GetInt32() >= 1);

        // Verify DB state & audit trail
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var pol1 = await db.ReorderPolicies.AsNoTracking().FirstAsync(p => p.SkuCode == "PT-LOC-DAU-001");
            Assert.Equal(counted1, pol1.OnHandQty);

            var ledgerTx = await db.StockTransactions.AsNoTracking()
                .FirstOrDefaultAsync(t => t.RefNo == sessionCode);
            Assert.NotNull(ledgerTx);
            Assert.Equal(2, ledgerTx!.Quantity);
        }

        var auditJson = await admin.GetFromJsonAsync<JsonElement>($"/api/v1/cycle-counts/{sessionId}/audit");
        var entries = auditJson.GetProperty("entries");
        Assert.True(entries.GetArrayLength() >= 3);
        Assert.Equal("Posted", entries[0].GetProperty("after").GetProperty("status").GetString());
    }
}
