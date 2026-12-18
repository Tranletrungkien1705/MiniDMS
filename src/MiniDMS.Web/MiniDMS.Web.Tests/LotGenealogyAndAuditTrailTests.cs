using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MiniDMS.Web.Tests;

[Collection("WebHostEnv")]
public class LotGenealogyAndAuditTrailTests : IClassFixture<PlatformCopilotAndConsentTests.PlatformWebFactory>
{
    private readonly PlatformCopilotAndConsentTests.PlatformWebFactory _factory;

    public LotGenealogyAndAuditTrailTests(PlatformCopilotAndConsentTests.PlatformWebFactory factory)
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
    public async Task Genealogy_Trace_Forward_And_Backward_Bfs_Works()
    {
        using var anon = _factory.CreateClient();
        var unauthRes = await anon.GetAsync("/api/v1/trace/genealogy/LOT-HQ-2026-TUC-01");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthRes.StatusCode);

        using var admin = await CreateClientForAsync("admin@minidms.com", "Admin@123");

        // Trace starting from a mid-chain Dealer Inventory node -> must walk backward to HQ_BATCH and forward to RETAIL_CONSUMER
        var traceRes = await admin.GetAsync("/api/v1/trace/genealogy/DLR-INV-DL001-01");
        Assert.Equal(HttpStatusCode.OK, traceRes.StatusCode);

        var json = await traceRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("LOT-HQ-2026-TUC-01", json.GetProperty("rootLotCode").GetString());

        var nodes = json.GetProperty("nodes").EnumerateArray().ToList();
        var nodeCodes = nodes.Select(n => n.GetProperty("nodeCode").GetString()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Upstream nodes (backward BFS)
        Assert.Contains("HQ-BATCH-TUC26-01", nodeCodes);
        Assert.Contains("WH-LOT-HN-2601", nodeCodes);
        Assert.Contains("DIST-DLV-MB-2601", nodeCodes);

        // Origin & downstream nodes (forward BFS)
        Assert.Contains("DLR-INV-DL001-01", nodeCodes);
        Assert.Contains("CONS-CUS-HN-8801", nodeCodes);
        Assert.Contains("CONS-CUS-HN-8802", nodeCodes);

        var hqNode = nodes.Single(n => n.GetProperty("nodeCode").GetString() == "HQ-BATCH-TUC26-01");
        Assert.Equal("upstream", hqNode.GetProperty("direction").GetString());
        Assert.True(hqNode.GetProperty("hops").GetInt32() < 0);

        var consumerNode = nodes.Single(n => n.GetProperty("nodeCode").GetString() == "CONS-CUS-HN-8801");
        Assert.Equal("downstream", consumerNode.GetProperty("direction").GetString());
        Assert.True(consumerNode.GetProperty("hops").GetInt32() > 0);

        // Trace by VIN serial directly
        var vinRes = await admin.GetAsync("/api/v1/trace/genealogy/RLMH81BA8SN001001");
        Assert.Equal(HttpStatusCode.OK, vinRes.StatusCode);
        var vinJson = await vinRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(vinJson.GetProperty("blastRadius").GetProperty("totalNodes").GetInt32() >= 4);
    }

    [Fact]
    public async Task MockRecall_Simulate_And_Quarantine_Updates_Edges_And_Writes_AuditLog()
    {
        using var dealer = await CreateClientForAsync("dealer@minidms.com", "Dealer@123");
        using var warehouse = await CreateClientForAsync("warehouse@minidms.com", "Kho@123");

        // Dealer role is blocked by HqOps policy on recall simulation
        var forbiddenRes = await dealer.PostAsJsonAsync("/api/v1/recalls/simulate", new
        {
            targetLotOrSerial = "LOT-HQ-2026-BRAKE-09",
            severity = "High"
        });
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRes.StatusCode);

        // Warehouse simulates recall on LOT-HQ-2026-BRAKE-09
        var simRes = await warehouse.PostAsJsonAsync("/api/v1/recalls/simulate", new
        {
            targetLotOrSerial = "LOT-HQ-2026-BRAKE-09",
            title = "Kiểm thử mô phỏng thu hồi má phanh BRK-09",
            severity = "Critical",
            reason = "Kiểm tra độ dày lớp ma sát lô 09"
        });
        Assert.Equal(HttpStatusCode.OK, simRes.StatusCode);
        var simJson = await simRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(simJson.GetProperty("ok").GetBoolean());

        var campaign = simJson.GetProperty("campaign");
        var campaignId = campaign.GetProperty("id").GetInt64();
        var campaignCode = campaign.GetProperty("campaignCode").GetString();
        Assert.Equal("Simulated", campaign.GetProperty("status").GetString());
        Assert.Equal("Critical", campaign.GetProperty("severity").GetString());
        Assert.True(campaign.GetProperty("affectedNodesCount").GetInt32() >= 5);
        Assert.True(campaign.GetProperty("affectedDealersCount").GetInt32() >= 2);
        Assert.True(campaign.GetProperty("affectedConsumersCount").GetInt32() >= 1);

        // 1-Click Quarantine Hold
        var qRes = await warehouse.PostAsJsonAsync($"/api/v1/recalls/{campaignId}/quarantine", new
        {
            note = "Khóa cách ly kiểm thử toàn bộ lô BRK-09"
        });
        Assert.Equal(HttpStatusCode.OK, qRes.StatusCode);
        var qJson = await qRes.Content.ReadFromJsonAsync<JsonElement>();
        var qCamp = qJson.GetProperty("campaign");
        Assert.Equal("Quarantined", qCamp.GetProperty("status").GetString());
        Assert.True(qCamp.GetProperty("quarantinedEdgesCount").GetInt32() >= 5);

        // Subsequent trace reflects IsQuarantined = true
        var traceAfter = await warehouse.GetFromJsonAsync<JsonElement>("/api/v1/trace/genealogy/LOT-HQ-2026-BRAKE-09");
        var edges = traceAfter.GetProperty("edges").EnumerateArray().ToList();
        Assert.All(edges, e => Assert.True(e.GetProperty("isQuarantined").GetBoolean()));

        // Audit trail captured QuarantineHold event
        var auditList = await warehouse.GetFromJsonAsync<JsonElement>($"/api/v1/audit-trail?entityType=RecallCampaign&q={Uri.EscapeDataString(campaignCode!)}");
        var auditItems = auditList.GetProperty("items").EnumerateArray().ToList();
        Assert.Contains(auditItems, a => a.GetProperty("action").GetString() == "QuarantineHold");
    }

    [Fact]
    public async Task AuditTrail_List_FieldDiff_And_DryRun_RestorePreview_Works()
    {
        using var anon = _factory.CreateClient();
        var unauthRes = await anon.GetAsync("/api/v1/audit-trail");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthRes.StatusCode);

        using var admin = await CreateClientForAsync("admin@minidms.com", "Admin@123");

        // 1. List audit trail filtered by OrdSalesOrderRoot
        var listRes = await admin.GetAsync("/api/v1/audit-trail?entityType=OrdSalesOrderRoot&page=1&pageSize=20");
        Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);
        var listJson = await listRes.Content.ReadFromJsonAsync<JsonElement>();
        var items = listJson.GetProperty("items").EnumerateArray().ToList();
        Assert.True(items.Count >= 2);

        var olderEntry = items.Single(x => x.GetProperty("entryCode").GetString() == "AUD-2026-0001");
        var olderId = olderEntry.GetProperty("id").GetInt64();

        // 2. Get field-level diff for AUD-2026-0001
        var diffRes = await admin.GetAsync($"/api/v1/audit-trail/{olderId}/diff");
        Assert.Equal(HttpStatusCode.OK, diffRes.StatusCode);
        var diffJson = await diffRes.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("AUD-2026-0001", diffJson.GetProperty("entryCode").GetString());
        Assert.True(diffJson.GetProperty("changedFieldsCount").GetInt32() >= 2);

        var changes = diffJson.GetProperty("fieldChanges").EnumerateArray().ToList();
        var sorStatusChange = changes.Single(c => c.GetProperty("field").GetString() == "sorStatus");
        Assert.Equal("P", sorStatusChange.GetProperty("oldValue").GetString());
        Assert.Equal("A1", sorStatusChange.GetProperty("newValue").GetString());
        Assert.Equal("changed", sorStatusChange.GetProperty("status").GetString());

        // 3. Dry-Run Restore Preview on AUD-2026-0001 (should warn about newer AUD-2026-0002 & compute revert diffs without mutating DB)
        var previewRes = await admin.PostAsync($"/api/v1/audit-trail/{olderId}/restore-preview", null);
        Assert.Equal(HttpStatusCode.OK, previewRes.StatusCode);
        var previewJson = await previewRes.Content.ReadFromJsonAsync<JsonElement>();

        Assert.True(previewJson.GetProperty("isDryRun").GetBoolean());
        Assert.True(previewJson.GetProperty("newerEntriesCount").GetInt32() >= 1);
        Assert.True(previewJson.GetProperty("warnings").GetArrayLength() >= 1);

        var revertChanges = previewJson.GetProperty("revertChanges").EnumerateArray().ToList();
        var revertStatus = revertChanges.Single(c => c.GetProperty("field").GetString() == "sorStatus");
        Assert.Equal("A2", revertStatus.GetProperty("oldValue").GetString());
        Assert.Equal("P", revertStatus.GetProperty("newValue").GetString());
    }
}
