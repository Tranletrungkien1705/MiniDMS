using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MiniDMS.Web.Tests;

[Collection("WebHostEnv")]
public class PlatformCopilotAndConsentTests : IClassFixture<PlatformCopilotAndConsentTests.PlatformWebFactory>
{
    private readonly PlatformWebFactory _factory;

    public PlatformCopilotAndConsentTests(PlatformWebFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Consent_Policy_Returns_2026_1_And_ND13_2023()
    {
        using var client = _factory.CreateClient();
        var res = await client.GetAsync("/api/v1/consent/policy");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("2026.1", json.GetProperty("policyVersion").GetString());
        Assert.Contains("13/2023", json.GetProperty("decree").GetString());
    }

    [Fact]
    public async Task Register_Rejects_Missing_Tier1_Consent_400_And_Accepts_With_Consent_200()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var email = $"consent_{Guid.NewGuid():N}@minidms.com";

        // 1. Missing Tier-1 consent -> 400 BadRequest
        var badRes = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            companyName = "Hyundai Test Dealer 3S",
            email,
            password = "User@1234",
            fullName = "Nguyễn Văn Kiểm Thử",
            phone = "0901234567",
            consentProfileAndLogin = false,
            consentPreferencesAndAiHistory = true
        });
        Assert.Equal(HttpStatusCode.BadRequest, badRes.StatusCode);
        var badJson = await badRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("CONSENT_TIER1_REQUIRED", badJson.GetProperty("errorCode").GetString());

        // 2. With Tier-1 + Tier-2 consent -> 200 OK & immutable ledger recorded
        var okRes = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            companyName = "Hyundai Test Dealer 3S",
            email,
            password = "User@1234",
            fullName = "Nguyễn Văn Kiểm Thử",
            phone = "0901234567",
            consentProfileAndLogin = true,
            consentPreferencesAndAiHistory = true,
            policyVersion = "2026.1"
        });
        Assert.Equal(HttpStatusCode.OK, okRes.StatusCode);
        var okJson = await okRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(okJson.GetProperty("ok").GetBoolean());
        Assert.Equal("2026.1", okJson.GetProperty("policyVersion").GetString());

        // Quản trị duyệt rồi người đăng ký mới đăng nhập được
        using (var admin = _factory.CreateClient())
        {
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@minidms.com", password = "Admin@123" })).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync($"/api/v1/sys-users/{email}/activate", new { flagActive = "1", role = "Dealer" })).StatusCode);
        }
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = "User@1234" })).StatusCode);

        // 3. Verify consent status & export
        var meRes = await client.GetFromJsonAsync<JsonElement>("/api/v1/consent/me");
        Assert.True(meRes.GetProperty("hasAcceptedTier1").GetBoolean());
        Assert.True(meRes.GetProperty("hasAcceptedTier2").GetBoolean());
        Assert.False(meRes.GetProperty("isRevoked").GetBoolean());

        var exportRes = await client.GetFromJsonAsync<JsonElement>("/api/v1/consent/export");
        Assert.True(exportRes.GetProperty("history").GetArrayLength() >= 1);

        // 4. Revoke Tier-2 only keeps Tier-1 active
        var revokeRes = await client.PostAsJsonAsync("/api/v1/consent/revoke", new { revokeTier2Only = true });
        Assert.Equal(HttpStatusCode.OK, revokeRes.StatusCode);
        var meAfter = await client.GetFromJsonAsync<JsonElement>("/api/v1/consent/me");
        Assert.True(meAfter.GetProperty("hasAcceptedTier1").GetBoolean());
        Assert.False(meAfter.GetProperty("hasAcceptedTier2").GetBoolean());
    }

    [Fact]
    public async Task Copilot_Unauthenticated_Guest_Is_Blocked_By_Rbac()
    {
        using var client = _factory.CreateClient();
        var meta = await client.GetFromJsonAsync<JsonElement>("/api/v1/copilot/meta");
        Assert.Equal("DmsDealerCopilot", meta.GetProperty("persona").GetProperty("botName").GetString());
        Assert.Equal(0, meta.GetProperty("allowedTools").GetArrayLength());

        var chatRes = await client.PostAsJsonAsync("/api/v1/copilot/chat", new
        {
            message = "Kiểm tra hạn mức tín dụng và bảo lãnh DL001"
        });
        Assert.True(chatRes.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden,
            $"Expected 401/403 for unauthenticated guest, got {chatRes.StatusCode}");
        var chatJson = await chatRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(chatJson.GetProperty("blockedByRbac").GetBoolean());
    }

    [Fact]
    public async Task Copilot_Rbac_Enforces_Dealer_Sales_Finance_Admin_Permissions()
    {
        // Sales: allowed search_vin_and_car_stock, blocked check_dealer_credit_and_guarantee
        using (var salesClient = await CreateLoggedInClientAsync("sales@minidms.com", "Sales@123"))
        {
            var stockRes = await salesClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Tìm số VIN và tồn kho xe Tucson"
            });
            Assert.Equal(HttpStatusCode.OK, stockRes.StatusCode);
            var stockJson = await stockRes.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("search_vin_and_car_stock", stockJson.GetProperty("toolExecuted").GetString());
            Assert.True(stockJson.GetProperty("table").GetProperty("rows").GetArrayLength() >= 1);

            var creditBlocked = await salesClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Kiểm tra hạn mức tín dụng và bảo lãnh DL001"
            });
            Assert.Equal(HttpStatusCode.Forbidden, creditBlocked.StatusCode);
            var creditBlockedJson = await creditBlocked.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(creditBlockedJson.GetProperty("blockedByRbac").GetBoolean());
        }

        // Dealer: allowed check_dealer_credit_and_guarantee, blocked get_bi_fis_and_thionline_summary
        using (var dealerClient = await CreateLoggedInClientAsync("dealer@minidms.com", "Dealer@123"))
        {
            var creditRes = await dealerClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Kiểm tra hạn mức tín dụng và bảo lãnh DL001"
            });
            Assert.Equal(HttpStatusCode.OK, creditRes.StatusCode);
            var creditJson = await creditRes.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("check_dealer_credit_and_guarantee", creditJson.GetProperty("toolExecuted").GetString());
            Assert.Contains("DL001", creditJson.GetProperty("reply").GetString());

            var biBlocked = await dealerClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Tổng hợp KPI BI FIS và ThiOnline"
            });
            Assert.Equal(HttpStatusCode.Forbidden, biBlocked.StatusCode);
        }

        // Finance: allowed get_bi_fis_and_thionline_summary, blocked create_dealer_sor_draft
        using (var financeClient = await CreateLoggedInClientAsync("finance@minidms.com", "Finance@123"))
        {
            var biRes = await financeClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Tổng hợp KPI BI FIS và ThiOnline"
            });
            Assert.Equal(HttpStatusCode.OK, biRes.StatusCode);
            var biJson = await biRes.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("get_bi_fis_and_thionline_summary", biJson.GetProperty("toolExecuted").GetString());
            Assert.True(biJson.GetProperty("table").GetProperty("rows").GetArrayLength() >= 4);

            var sorBlocked = await financeClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Tạo nháp đơn SOR 2 xe Tucson cho đại lý DL001"
            });
            Assert.Equal(HttpStatusCode.Forbidden, sorBlocked.StatusCode);
        }

        // Admin: allowed all 5 tools + check_delivery_order_status
        using (var adminClient = await CreateLoggedInClientAsync("admin@minidms.com", "Admin@123"))
        {
            var meta = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/copilot/meta");
            Assert.Equal(5, meta.GetProperty("allowedTools").GetArrayLength());

            var doRes = await adminClient.PostAsJsonAsync("/api/v1/copilot/chat", new
            {
                message = "Kiểm tra trạng thái lệnh xuất xe LXX"
            });
            Assert.Equal(HttpStatusCode.OK, doRes.StatusCode);
            var doJson = await doRes.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("check_delivery_order_status", doJson.GetProperty("toolExecuted").GetString());
        }
    }

    [Fact]
    public async Task Copilot_Create_Sor_Draft_Requires_Confirm_Card_And_Writes_Real_Db_With_Audit()
    {
        using var dealerClient = await CreateLoggedInClientAsync("dealer@minidms.com", "Dealer@123");
        using var adminClient = await CreateLoggedInClientAsync("admin@minidms.com", "Admin@123");

        // Count existing SORs before chat
        var beforeOrders = await dealerClient.GetFromJsonAsync<JsonElement>("/api/v1/sales-orders?PageSize=50");
        var totalBefore = beforeOrders.GetProperty("totalCount").GetInt32();

        // 1. Mutating request produces Confirm Card (PendingAction) without mutating DB yet
        var chatRes = await dealerClient.PostAsJsonAsync("/api/v1/copilot/chat", new
        {
            message = "Tạo nháp đơn SOR 2 xe Tucson cho đại lý DL001"
        });
        Assert.Equal(HttpStatusCode.OK, chatRes.StatusCode);
        var chatJson = await chatRes.Content.ReadFromJsonAsync<JsonElement>();
        var pending = chatJson.GetProperty("pendingAction");
        var actionId = pending.GetProperty("actionId").GetString()!;
        Assert.Equal("create_dealer_sor_draft", pending.GetProperty("toolName").GetString());
        Assert.Equal("Pending", pending.GetProperty("status").GetString());

        var afterPromptOrders = await dealerClient.GetFromJsonAsync<JsonElement>("/api/v1/sales-orders?PageSize=50");
        Assert.Equal(totalBefore, afterPromptOrders.GetProperty("totalCount").GetInt32());

        // 2. Owner mismatch: Admin cannot confirm Dealer's pending action
        var wrongConfirm = await adminClient.PostAsync($"/api/v1/copilot/confirm/{Uri.EscapeDataString(actionId)}", null);
        Assert.Equal(HttpStatusCode.Forbidden, wrongConfirm.StatusCode);

        // 3. Cancel test on separate pending action does not write DB
        var cancelPrompt = await dealerClient.PostAsJsonAsync("/api/v1/copilot/chat", new
        {
            message = "Tạo nháp đơn SOR 1 xe Accent cho đại lý VS058"
        });
        var cancelJson = await cancelPrompt.Content.ReadFromJsonAsync<JsonElement>();
        var cancelActionId = cancelJson.GetProperty("pendingAction").GetProperty("actionId").GetString()!;
        var cancelRes = await dealerClient.PostAsync($"/api/v1/copilot/cancel/{Uri.EscapeDataString(cancelActionId)}", null);
        Assert.Equal(HttpStatusCode.OK, cancelRes.StatusCode);

        // 4. Dealer confirms first action -> real Ord_SalesOrderRoot created with SORStatus = P
        var confirmRes = await dealerClient.PostAsync($"/api/v1/copilot/confirm/{Uri.EscapeDataString(actionId)}", null);
        Assert.Equal(HttpStatusCode.OK, confirmRes.StatusCode);
        var confirmJson = await confirmRes.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("create_dealer_sor_draft", confirmJson.GetProperty("toolExecuted").GetString());
        var sorCode = confirmJson.GetProperty("entityCode").GetString()!;
        Assert.False(string.IsNullOrWhiteSpace(sorCode));

        var createdOrder = await dealerClient.GetFromJsonAsync<JsonElement>($"/api/v1/sales-orders/{Uri.EscapeDataString(sorCode)}");
        Assert.Equal("DL001", createdOrder.GetProperty("dealerCode").GetString());
        Assert.Equal("P", createdOrder.GetProperty("sorStatus").GetString());
        Assert.Equal(2, createdOrder.GetProperty("details")[0].GetProperty("requestedQuantity").GetInt32());

        // 5. Verify Audit log contains PendingConfirmation, CancelledByUser, ConfirmedAndExecuted
        var auditEntries = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/copilot/audit?limit=30");
        var outcomes = auditEntries.EnumerateArray().Select(e => e.GetProperty("outcome").GetString()).ToList();
        Assert.Contains("PendingConfirmation", outcomes);
        Assert.Contains("CancelledByUser", outcomes);
        Assert.Contains("ConfirmedAndExecuted", outcomes);
    }

    private async Task<HttpClient> CreateLoggedInClientAsync(string email, string password)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
        var loginRes = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password, rememberMe = false });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
        return client;
    }

    public sealed class PlatformWebFactory : WebApplicationFactory<Program>
    {
        private readonly string _tempDbPath = Path.Combine(Path.GetTempPath(), $"minidms_platform_{Guid.NewGuid():N}.db");
        private string? _prevConn;
        private string? _prevEnv;

        public PlatformWebFactory()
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
