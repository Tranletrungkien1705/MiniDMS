using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using OfficeOpenXml;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Kiểm thử tích hợp HTTP đầu cuối cho toàn bộ các điểm gap đã đóng của MiniDMS:
/// 1. API.BI.FIS (/api/v1/integrations/bi-fis/{sales-summary, inventory-aging, dealer-kpi, sync})
/// 2. API.ThiOnline (/api/v1/integrations/thi-online/{exams, results, submit})
/// 3. MstSalesMan CRUD (/api/v1/salesmen)
/// 4. 6 Mẫu in &amp; Biểu mẫu chính thức (/api/v1/templates/*) — XLSX + A4 PDF + OpenXML DOCX + VietinBank Floorplan VIN
/// </summary>
[Collection("WebHostEnv")]
public class GapClosureIntegrationsAndTemplatesTests(ExportPdfAndExcelTests.ExportWebFactory factory)
    : IClassFixture<ExportPdfAndExcelTests.ExportWebFactory>
{
    static GapClosureIntegrationsAndTemplatesTests()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    [Fact]
    public async Task Integrations_BiFis_AllFourEndpoints_WorkEndToEnd()
    {
        using var client = factory.CreateClient();

        var sales = await client.GetFromJsonAsync<JsonElement>("/api/v1/integrations/bi-fis/sales-summary");
        Assert.True(sales.TryGetProperty("periodCode", out _));
        Assert.True(sales.TryGetProperty("totalWholesaleUnits", out _));
        Assert.True(sales.TryGetProperty("items", out var salesItems));
        Assert.Equal(JsonValueKind.Array, salesItems.ValueKind);

        var aging = await client.GetFromJsonAsync<JsonElement>("/api/v1/integrations/bi-fis/inventory-aging");
        Assert.True(aging.TryGetProperty("totalVins", out _));
        Assert.True(aging.TryGetProperty("buckets", out var buckets));
        Assert.Equal(4, buckets.GetArrayLength());

        var kpi = await client.GetFromJsonAsync<JsonElement>("/api/v1/integrations/bi-fis/dealer-kpi");
        Assert.True(kpi.TryGetProperty("totalDealers", out var td));
        Assert.True(td.GetInt32() >= 1);
        Assert.True(kpi.GetProperty("items").GetArrayLength() >= 1);

        var syncResp = await client.PostAsJsonAsync("/api/v1/integrations/bi-fis/sync", new { domainCode = "ALL" });
        Assert.Equal(HttpStatusCode.OK, syncResp.StatusCode);
        var syncJson = await syncResp.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("SUCCESS", syncJson.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Integrations_ThiOnline_Exams_Results_And_AutoGradeSubmit()
    {
        using var client = factory.CreateClient();

        var exams = await client.GetFromJsonAsync<JsonElement>("/api/v1/integrations/thi-online/exams");
        Assert.True(exams.GetProperty("totalExams").GetInt32() >= 1);
        var examArr = exams.GetProperty("items");
        JsonElement chosenExam = default;
        foreach (var ex in examArr.EnumerateArray())
        {
            if (ex.GetProperty("questionCount").GetInt32() > 0)
            {
                chosenExam = ex;
                break;
            }
        }
        Assert.Equal(JsonValueKind.Object, chosenExam.ValueKind);
        var subjectCode = chosenExam.GetProperty("subjectCode").GetString()!;

        // Fetch full questions with correct answers from seeded subject to submit a passing exam
        var questions = await client.GetFromJsonAsync<JsonElement>($"/api/v1/thi-online/subjects/{Uri.EscapeDataString(subjectCode)}/questions");
        Assert.True(questions.GetArrayLength() > 0);

        // Find an active salesman
        var smList = await client.GetFromJsonAsync<JsonElement>("/api/v1/salesmen?pageSize=5");
        var smItems = smList.GetProperty("items");
        Assert.True(smItems.GetArrayLength() > 0);
        var smCode = smItems[0].GetProperty("smCode").GetString()!;

        var answers = new List<object>();
        foreach (var q in questions.EnumerateArray())
        {
            answers.Add(new
            {
                questionId = q.GetProperty("id").GetInt32(),
                selectedOption = q.GetProperty("correctOption").GetString() ?? "A"
            });
        }

        var submitResp = await client.PostAsJsonAsync("/api/v1/integrations/thi-online/submit", new
        {
            subjectCode,
            smCode,
            answers
        });
        Assert.Equal(HttpStatusCode.OK, submitResp.StatusCode);
        var submitJson = await submitResp.Content.ReadFromJsonAsync<JsonElement>();
        var attempt = submitJson.GetProperty("attempt");
        Assert.True(attempt.GetProperty("passed").GetBoolean());
        Assert.Equal("PASSED", attempt.GetProperty("status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(attempt.GetProperty("issuedCertificateNo").GetString()));

        var results = await client.GetFromJsonAsync<JsonElement>($"/api/v1/integrations/thi-online/results?subjectCode={Uri.EscapeDataString(subjectCode)}&smCode={Uri.EscapeDataString(smCode)}");
        Assert.True(results.GetProperty("totalCount").GetInt32() >= 1);
        Assert.True(results.GetProperty("passedCount").GetInt32() >= 1);
        Assert.True(results.GetProperty("certificatesIssued").GetInt32() >= 1);
    }

    [Fact]
    public async Task OfficialSixTemplates_ReturnValidXlsx_Pdf_And_OpenXmlDocx()
    {
        using var client = factory.CreateClient();

        // 1. MauInHeThong.xlsx
        var mauXlsx = await client.GetByteArrayAsync("/api/v1/templates/mau-in-he-thong.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(mauXlsx, 0, 2));

        // 2. VietinBank Floorplan Loan Schedule (.xlsx with VIN, số khế ước, lãi suất, hạn mức!)
        var vtbXlsx = await client.GetByteArrayAsync("/api/v1/templates/bang-ke-von-vay-vietinbank.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(vtbXlsx, 0, 2));
        using (var ms = new MemoryStream(vtbXlsx))
        using (var pkg = new ExcelPackage(ms))
        {
            Assert.True(pkg.Workbook.Worksheets.Count >= 3);
            var fpSheet = pkg.Workbook.Worksheets["Bảng kê Floorplan VIN"];
            Assert.NotNull(fpSheet);
            var headers = Enumerable.Range(1, 13).Select(c => fpSheet!.Cells[3, c].Text).ToList();
            Assert.Contains(headers, h => h.Contains("VIN", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(headers, h => h.Contains("khế ước", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(headers, h => h.Contains("Lãi suất", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(headers, h => h.Contains("Hạn mức", StringComparison.OrdinalIgnoreCase));
            Assert.False(string.IsNullOrWhiteSpace(fpSheet!.Cells[4, 2].Text));
        }

        // 3. Thỏa thuận hủy bỏ PLHĐ (/pdf + /docx)
        var plhdPdf = await client.GetByteArrayAsync("/api/v1/templates/thoa-thuan-huy-plhd/pdf");
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(plhdPdf, 0, 5));

        var plhdDocx = await client.GetByteArrayAsync("/api/v1/templates/thoa-thuan-huy-plhd/docx");
        Assert.Equal("PK", Encoding.ASCII.GetString(plhdDocx, 0, 2));
        using (var ms = new MemoryStream(plhdDocx))
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
        {
            var entry = zip.GetEntry("word/document.xml");
            Assert.NotNull(entry);
            using var sr = new StreamReader(entry!.Open(), Encoding.UTF8);
            var xml = await sr.ReadToEndAsync();
            Assert.Contains("THỎA THUẬN HỦY PHỤ LỤC HỢP ĐỒNG", xml);
        }

        // 4. Bao_cao_Pivot_HD_Ban_le.xlsx
        var pivotXlsx = await client.GetByteArrayAsync("/api/v1/templates/pivot-hd-ban-le.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(pivotXlsx, 0, 2));

        // 5. Rpt_HR_SalesMan_Of_Month.xlsx
        var hrXlsx = await client.GetByteArrayAsync("/api/v1/templates/hr-salesman-of-month.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(hrXlsx, 0, 2));

        // 6. Thong_tin_KH_giao_xe.xlsx
        var khXlsx = await client.GetByteArrayAsync("/api/v1/templates/thong-tin-kh-giao-xe.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(khXlsx, 0, 2));
    }

    [Fact]
    public async Task SalesMen_CrudLifecycle_WorksEndToEnd()
    {
        using var client = factory.CreateClient();
        var uniqueIdCard = "001099" + Random.Shared.Next(100000, 999999);

        var createResp = await client.PostAsJsonAsync("/api/v1/salesmen", new
        {
            dealerCode = "VS058",
            smName = "Nguyễn Văn Kiểm Thử",
            identityCardNo = uniqueIdCard,
            smType = "TVBH",
            smPhoneNo = "0909123456",
            smEmail = $"test.{uniqueIdCard}@dealer.vn"
        });
        Assert.True(createResp.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK);
        var created = await createResp.Content.ReadFromJsonAsync<JsonElement>();
        var smCode = created.GetProperty("smCode").GetString()!;
        Assert.False(string.IsNullOrWhiteSpace(smCode));

        var getResp = await client.GetFromJsonAsync<JsonElement>($"/api/v1/salesmen/{Uri.EscapeDataString(smCode)}");
        Assert.Equal("Nguyễn Văn Kiểm Thử", getResp.GetProperty("smName").GetString());

        var updResp = await client.PutAsJsonAsync($"/api/v1/salesmen/{Uri.EscapeDataString(smCode)}", new
        {
            dealerCode = "VS058",
            smName = "Nguyễn Văn Kiểm Thử Cập Nhật",
            identityCardNo = uniqueIdCard,
            smType = "TVBH",
            smPhoneNo = "0909654321",
            smEmail = $"test.{uniqueIdCard}@dealer.vn"
        });
        Assert.Equal(HttpStatusCode.OK, updResp.StatusCode);

        var delResp = await client.DeleteAsync($"/api/v1/salesmen/{Uri.EscapeDataString(smCode)}");
        Assert.Equal(HttpStatusCode.OK, delResp.StatusCode);
    }
}
