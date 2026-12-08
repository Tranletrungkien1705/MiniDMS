using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MiniDMS.Data;
using OfficeOpenXml;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Integration tests for PDF (PdfSharpCore) and Excel (EPPlus) export endpoints in ApiExportPdfController.
/// </summary>
[Collection("WebHostEnv")]
public class ExportPdfAndExcelTests : IClassFixture<ExportPdfAndExcelTests.ExportWebFactory>
{
    private readonly ExportWebFactory _factory;

    static ExportPdfAndExcelTests()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public ExportPdfAndExcelTests(ExportWebFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostTablePdf_Returns200_WithValidPdfMagicBytes_AndCaps50Cols5000Rows()
    {
        using var client = _factory.CreateClient();

        // 8 columns (> 6 cols -> auto Landscape) with Vietnamese diacritics
        var payload = new
        {
            title = "Báo cáo Xe phân phối (Car_Car)",
            subtitle = "Kiểm thử xuất PDF chuẩn A4 tiếng Việt",
            columns = new[] { "Mã xe", "Đại lý", "Dòng xe", "Spec", "Màu", "Số VIN", "Giá bán (₫)", "Trạng thái" },
            rows = new[]
            {
                new[] { "CAR-001", "DL001", "NX4E-CKD", "NX4E-PRE-01", "N9V/BLK", "RLUNX4E2026000001", "859,000,000", "Hoạt động" },
                new[] { "CAR-002", "VS058", "MX5-CKD", "MX5-EXC-01", "A2B/BLK", "RLUMX5E2026000002", "1,069,000,000", "Đã duyệt" }
            }
        };

        var res = await client.PostAsJsonAsync("/api/v1/export/table.pdf", payload);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("application/pdf", res.Content.Headers.ContentType?.MediaType);

        var bytes = await res.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 1000, "Generated PDF should be non-empty.");
        AssertPdfMagicBytes(bytes);

        // Verify cap at 50 columns / 5,000 rows does not fail
        var overColumns = Enumerable.Range(1, 55).Select(i => $"C{i}").ToArray();
        var overRows = Enumerable.Range(1, 5050).Select(r => Enumerable.Range(1, 55).Select(c => $"{r}-{c}").ToArray()).ToArray();
        var cappedRes = await client.PostAsJsonAsync("/api/v1/export/table.pdf", new
        {
            title = "Kiểm tra giới hạn 50 cột 5000 dòng",
            subtitle = "Cap test",
            columns = overColumns,
            rows = overRows
        });
        Assert.Equal(HttpStatusCode.OK, cappedRes.StatusCode);
        AssertPdfMagicBytes(await cappedRes.Content.ReadAsByteArrayAsync());

        // Empty columns -> 400 BadRequest
        var badRes = await client.PostAsJsonAsync("/api/v1/export/table.pdf", new
        {
            title = "Empty",
            columns = Array.Empty<string>(),
            rows = Array.Empty<string[]>()
        });
        Assert.Equal(HttpStatusCode.BadRequest, badRes.StatusCode);
    }

    [Fact]
    public async Task PostTableXlsx_Returns200_WithValidZipMagicBytes_AndStyledEpplusWorkbook()
    {
        using var client = _factory.CreateClient();

        var payload = new
        {
            title = "Bảng kê Giao dịch Bán lẻ",
            sheetName = "GiaoDich_BanLe",
            columns = new[] { "Mã GD", "Đại lý", "Khách hàng", "Loại BH", "Ngày GD" },
            rows = new[]
            {
                new[] { "DEAL-001", "DL001", "Nguyễn Văn An", "P1", "01/12/2026" },
                new[] { "DEAL-002", "DL003", "Trần Thị Bình", "F6", "02/12/2026" }
            }
        };

        var res = await client.PostAsJsonAsync("/api/v1/export/table.xlsx", payload);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", res.Content.Headers.ContentType?.MediaType);

        var bytes = await res.Content.ReadAsByteArrayAsync();
        AssertXlsxMagicBytes(bytes);

        using var ms = new MemoryStream(bytes);
        using var pkg = new ExcelPackage(ms);
        var ws = pkg.Workbook.Worksheets["GiaoDich_BanLe"];
        Assert.NotNull(ws);
        Assert.Equal("Bảng kê Giao dịch Bán lẻ", ws!.Cells[1, 1].Text);
        Assert.Equal("Mã GD", ws.Cells[3, 1].Text);
        Assert.Equal("FF002C5F", ws.Cells[3, 1].Style.Fill.BackgroundColor.Rgb);
        Assert.True(ws.Cells[3, 1].Style.Font.Bold);
        Assert.True(ws.Column(1).Width >= 12);
        Assert.Equal("DEAL-001", ws.Cells[4, 1].Text);
        Assert.Equal("Trần Thị Bình", ws.Cells[5, 3].Text);
    }

    [Fact]
    public async Task GetDmsSummaryPdf_Returns200_WithValidPdfMagicBytes()
    {
        using var client = _factory.CreateClient();

        var res = await client.GetAsync("/api/v1/export/dms-summary.pdf");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("application/pdf", res.Content.Headers.ContentType?.MediaType);

        var bytes = await res.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 2000, "Summary PDF should contain rich seeded DMS sections.");
        AssertPdfMagicBytes(bytes);
    }

    [Fact]
    public async Task GetDmsSummaryXlsx_Returns200_WithMultiSheetEpplusWorkbook()
    {
        using var client = _factory.CreateClient();

        var res = await client.GetAsync("/api/v1/export/dms-summary.xlsx");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", res.Content.Headers.ContentType?.MediaType);

        var bytes = await res.Content.ReadAsByteArrayAsync();
        AssertXlsxMagicBytes(bytes);

        using var ms = new MemoryStream(bytes);
        using var pkg = new ExcelPackage(ms);

        Assert.NotNull(pkg.Workbook.Worksheets["Dealers"]);
        Assert.NotNull(pkg.Workbook.Worksheets["Cars_VIN"]);
        Assert.NotNull(pkg.Workbook.Worksheets["Deals_Contracts"]);
        Assert.NotNull(pkg.Workbook.Worksheets["Payments"]);

        var wsDealers = pkg.Workbook.Worksheets["Dealers"]!;
        Assert.Equal("Mã ĐL", wsDealers.Cells[3, 1].Text);
        Assert.Equal("FF002C5F", wsDealers.Cells[3, 1].Style.Fill.BackgroundColor.Rgb);
        Assert.True(wsDealers.Dimension!.End.Row >= 4, "Dealers sheet should contain seeded dealer rows.");
    }

    [Fact]
    public async Task ExportEndpoints_RejectUnauthenticatedRequests()
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Anonymous", "1");

        var res = await client.GetAsync("/api/v1/export/dms-summary.pdf");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    private static void AssertPdfMagicBytes(byte[] bytes)
    {
        Assert.True(bytes.Length >= 5, "PDF byte array too short.");
        var header = Encoding.ASCII.GetString(bytes, 0, 5);
        Assert.Equal("%PDF-", header);
    }

    private static void AssertXlsxMagicBytes(byte[] bytes)
    {
        Assert.True(bytes.Length >= 4, "XLSX byte array too short.");
        Assert.Equal((byte)'P', bytes[0]);
        Assert.Equal((byte)'K', bytes[1]);
        Assert.Equal(0x03, bytes[2]);
        Assert.Equal(0x04, bytes[3]);
    }

    public sealed class ExportWebFactory : WebApplicationFactory<Program>
    {
        private readonly string _tempDbPath = Path.Combine(Path.GetTempPath(), $"minidms_export_test_{Guid.NewGuid():N}.db");
        private string? _prevConn;
        private string? _prevEnv;

        public ExportWebFactory()
        {
            _prevConn = Environment.GetEnvironmentVariable("CONNECTION_STRING");
            _prevEnv = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            Environment.SetEnvironmentVariable("CONNECTION_STRING", $"Data Source={_tempDbPath}");
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "TestAuth";
                    options.DefaultChallengeScheme = "TestAuth";
                    options.DefaultScheme = "TestAuth";
                }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestAuth", _ => { });
            });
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
                    try { File.Delete(p); } catch { /* ignore SQLite file lock on shutdown */ }
                }
            }
        }
    }

    private sealed class TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Request.Headers.TryGetValue("X-Test-Anonymous", out var anon) && anon == "1")
                return Task.FromResult(AuthenticateResult.NoResult());

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "export-tester"),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(TenantContext.ClaimType, TenantContext.DefaultOrgId.ToString())
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var principal = new ClaimsPrincipal(identity);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, "TestAuth")));
        }
    }
}
