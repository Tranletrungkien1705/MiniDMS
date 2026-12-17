using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MiniDMS.Web.Tests;

[Collection("WebHostEnv")]
public class ApprovalMatrixTests : IClassFixture<PlatformCopilotAndConsentTests.PlatformWebFactory>
{
    private readonly PlatformCopilotAndConsentTests.PlatformWebFactory _factory;

    public ApprovalMatrixTests(PlatformCopilotAndConsentTests.PlatformWebFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> CreateAdminClientAsync()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var loginRes = await client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "admin@minidms.com",
            password = "Admin@123",
            rememberMe = false
        });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        return client;
    }

    [Fact]
    public async Task ApprovalMatrix_Rules_Requests_Decide_BatchApprove_And_AuditDiff_WorkEndToEnd()
    {
        using var client = await CreateAdminClientAsync();

        // 1. Seeded rules exist (LXX, Discount <50tr, 50-200tr, >200tr, Bank Guarantee)
        var rulesRes = await client.GetFromJsonAsync<JsonElement>("/api/v1/approval-matrix/rules");
        Assert.True(rulesRes.GetProperty("total").GetInt32() >= 5);

        // 2. Create & Update a rule with delegation
        var createRuleRes = await client.PostAsJsonAsync("/api/v1/approval-matrix/rules", new
        {
            ruleCode = "DMS-TEST-RULE",
            docType = "LXX",
            name = "Quy tắc kiểm thử LXX đặc biệt",
            minAmount = 100000000m,
            maxAmount = 500000000m,
            slaHours = 10,
            escalateToRole = "Tổng Giám đốc",
            delegateFrom = "Trần Quốc Bảo",
            delegateTo = "Lê Hoàng Phúc",
            delegateUntilUtc = DateTime.UtcNow.AddDays(3).ToString("O"),
            delegateReason = "Nghỉ phép kiểm thử",
            isActive = true,
            steps = new[]
            {
                new { level = 1, role = "Trưởng phòng KD", approverName = "Nguyễn Minh Quân", slaHours = 6 },
                new { level = 2, role = "Giám đốc Đại lý", approverName = "Trần Quốc Bảo", slaHours = 10 }
            }
        });
        Assert.Equal(HttpStatusCode.OK, createRuleRes.StatusCode);
        var createdRuleId = (await createRuleRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item").GetProperty("id").GetInt64();

        var updRuleRes = await client.PutAsJsonAsync($"/api/v1/approval-matrix/rules/{createdRuleId}", new
        {
            ruleCode = "DMS-TEST-RULE",
            docType = "LXX",
            name = "Quy tắc kiểm thử LXX cập nhật",
            minAmount = 100000000m,
            maxAmount = 600000000m,
            slaHours = 8,
            escalateToRole = "Chủ tịch HĐQT",
            delegateFrom = "Trần Quốc Bảo",
            delegateTo = "Phó GĐ Đại lý",
            delegateUntilUtc = DateTime.UtcNow.AddDays(5).ToString("O"),
            delegateReason = "Công tác",
            isActive = true,
            steps = new[]
            {
                new { level = 1, role = "Trưởng phòng KD", approverName = "Nguyễn Minh Quân", slaHours = 4 },
                new { level = 2, role = "Giám đốc Đại lý", approverName = "Trần Quốc Bảo", slaHours = 8 }
            }
        });
        Assert.Equal(HttpStatusCode.OK, updRuleRes.StatusCode);
        var updRuleJson = await updRuleRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Quy tắc kiểm thử LXX cập nhật", updRuleJson.GetProperty("item").GetProperty("name").GetString());
        Assert.True(updRuleJson.GetProperty("item").GetProperty("delegationActive").GetBoolean());

        // 3. Create multi-step request (>50tr DISCOUNT -> 2 levels) and walk step 1 -> step 2 -> approve
        var createReqRes = await client.PostAsJsonAsync("/api/v1/approval-matrix/requests", new
        {
            docType = "DISCOUNT",
            docNo = "HD-TEST-900",
            title = "Chiết khấu vượt khung 120tr kiểm thử",
            summary = "Kiểm thử luồng duyệt đa cấp",
            amount = 120_000_000m,
            requesterName = "Hoàng Anh Tuấn",
            requesterDept = "Kinh doanh"
        });
        Assert.Equal(HttpStatusCode.OK, createReqRes.StatusCode);
        var createdReq = (await createReqRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        var reqId = createdReq.GetProperty("id").GetInt64();
        Assert.Equal(1, createdReq.GetProperty("currentLevel").GetInt32());
        Assert.Equal(2, createdReq.GetProperty("totalLevels").GetInt32());

        // Step 1 approve -> advances to Level 2
        var step1Res = await client.PostAsJsonAsync($"/api/v1/approval-matrix/requests/{reqId}/decide", new
        {
            action = "approve",
            comment = "Đồng ý bước 1"
        });
        Assert.Equal(HttpStatusCode.OK, step1Res.StatusCode);
        var step1Item = (await step1Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        Assert.Equal(2, step1Item.GetProperty("currentLevel").GetInt32());
        Assert.Equal("Pending", step1Item.GetProperty("status").GetString());

        // Step 2 approve -> Approved
        var step2Res = await client.PostAsJsonAsync($"/api/v1/approval-matrix/requests/{reqId}/decide", new
        {
            action = "approve",
            comment = "Phê duyệt cuối cùng"
        });
        Assert.Equal(HttpStatusCode.OK, step2Res.StatusCode);
        var step2Item = (await step2Res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("item");
        Assert.Equal("Approved", step2Item.GetProperty("status").GetString());

        // 4. Verify Audit Diff entries contain before/after snapshots
        var auditJson = await client.GetFromJsonAsync<JsonElement>($"/api/v1/approval-matrix/requests/{reqId}/audit");
        var entries = auditJson.GetProperty("entries");
        Assert.True(entries.GetArrayLength() >= 3);
        Assert.Equal("Pending", entries[0].GetProperty("before").GetProperty("status").GetString());
        Assert.Equal("Approved", entries[0].GetProperty("after").GetProperty("status").GetString());

        // 5. Batch approve remaining pending requests atomically
        var pendingList = await client.GetFromJsonAsync<JsonElement>("/api/v1/approval-matrix/requests?status=Pending");
        var batchIds = pendingList.GetProperty("items").EnumerateArray().Take(2).Select(x => x.GetProperty("id").GetInt64()).ToList();
        Assert.NotEmpty(batchIds);

        var batchRes = await client.PostAsJsonAsync("/api/v1/approval-matrix/requests/batch-approve", new
        {
            ids = batchIds,
            comment = "Duyệt hàng loạt kiểm thử"
        });
        Assert.Equal(HttpStatusCode.OK, batchRes.StatusCode);
        var batchJson = await batchRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(batchIds.Count, batchJson.GetProperty("approvedCount").GetInt32());
    }
}
