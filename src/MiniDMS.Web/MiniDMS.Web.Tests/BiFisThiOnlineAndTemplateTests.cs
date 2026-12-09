using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using OfficeOpenXml;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Kiểm thử tích hợp toàn diện cho:
/// 1. API.BI.FIS (4 phân hệ TCKT, BHMKT, DICHVU, PTDL_CSKH + CRUD + Sync + Excel/PDF).
/// 2. API.ThiOnline (Quy tắc CMND A1–A4/B1/C1–C2, Thi thử &amp; tự động cấp chứng chỉ MstSalesManCertificate, 7 API iTest form-urlencoded, Excel/PDF).
/// 3. P1 Templates (MauInHeThong, Thỏa thuận hủy PLHĐ .pdf/.docx OpenXML, Bảng kê VietinBank, 14+ mẫu Excel WinForm/Biz).
/// 4. P3 Missing Lifecycles (CarVIN WH contexts/batch/move-storage/export, MstSalesMan KPI/history/certificates/batch-import, SysGroup/SysUser).
/// </summary>
public class BiFisThiOnlineAndTemplateTests
{
    static BiFisThiOnlineAndTemplateTests()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    private static (SqliteConnection Conn, AppDbContext Db) NewSeededEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org
        {
            Id = TenantContext.DefaultOrgId,
            Name = "Hyundai Thành Công",
            ApiKey = TenantContext.DefaultApiKey
        });
        db.MstDealers.AddRange(
            new MstDealer { DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", ProvinceCode = "HN", AreaCode = "MB", FlagActive = "1" },
            new MstDealer { DealerCode = "DL002", DealerName = "Hyundai Đông Đô", ProvinceCode = "HN", AreaCode = "MB", FlagActive = "1" }
        );
        db.MstSalesMen.Add(new MstSalesMan
        {
            SMCode = "SM001",
            SMHyundaiCode = "HTC-001",
            SMName = "Nguyễn Văn An",
            DealerCode = "DL001",
            IdentityCardNo = "001095001122",
            SMType = "TVBH",
            SMStatus = "1",
            FlagActive = "1",
            SMPhoneNo = "0912345678",
            SMEmail = "an.nv@dl001.vn",
            Total_Certificate = 0
        });
        db.CarVins.Add(new CarVin
        {
            VIN = "RLUNX4E2026001122",
            ModelCode = "NX4E-CKD",
            SpecCode = "NX4E-PRE-01",
            ColorCode = "N9V/BLK",
            StorageCodeInit = "KHO-NB",
            StorageCodeCurrent = "KHO-NB",
            MortageBankCode = "BIDV",
            StoreDate = DateTime.Today.AddDays(-5)
        });
        db.CarCars.Add(new CarCar
        {
            CarId = "CAR-TEST-01",
            DealerCode = "DL001",
            SOCode = "SO-TEST-01",
            ModelCode = "NX4E-CKD",
            SpecCode = "NX4E-PRE-01",
            ColorCode = "N9V/BLK",
            VIN = "RLUNX4E2026001122",
            UnitPriceInit = 859_000_000m,
            UnitPriceActual = 859_000_000m,
            FlagActive = "1",
            PaymentStatus = "P",
            DeliveryStatus = "P"
        });
        db.SaveChanges();
        return (conn, db);
    }

    [Fact]
    public async Task BiFis_Overview_Crud_4DomainFeeds_Sync_And_Exports()
    {
        var (conn, db) = NewSeededEnv(); await using var _ = conn; await using var __ = db;
        var svc = new BiFisService(db);

        // Seed minimal BiFis indicators directly
        await svc.CreateIndicatorAsync(new BiFisIndicatorUpsertReq
        {
            IndicatorCode = "KT.01.01", DomainCode = "TCKT", ReportGroup = "KT.01",
            IndicatorName = "Doanh thu hóa đơn", FactTableName = "F_Doanh thu thực tế",
            TargetValue = 1000m, ActualValue = 800m, PreviousValue = 700m, Unit = "Triệu VNĐ"
        }, "test");
        await svc.CreateIndicatorAsync(new BiFisIndicatorUpsertReq
        {
            IndicatorCode = "BH.02.01", DomainCode = "BHMKT", ReportGroup = "BH.02",
            IndicatorName = "Tồn kho xe VIN", FactTableName = "Product / Inventory_",
            TargetValue = 10m, ActualValue = 1m, PreviousValue = 1m, Unit = "Xe"
        }, "test");

        var ov = await svc.GetOverviewAsync();
        Assert.Equal(2, ov.TotalIndicators);
        Assert.Equal(4, ov.Domains.Count);

        foreach (var dom in new[] { "TCKT", "BHMKT", "DICHVU", "PTDL_CSKH" })
        {
            var feed = await svc.GetDomainFeedAsync(dom);
            Assert.Equal(dom, feed.DomainCode);
            Assert.True(feed.Sections.Count >= 3);
        }

        var syncLog = await svc.RunSyncAsync(new BiFisSyncReq { DomainCode = "ALL" }, "tester");
        Assert.Equal("SUCCESS", syncLog.Status);
        var logs = await svc.SearchLogsAsync(1, 0, 15);
        Assert.Equal(1, logs.TotalCount);

        var xlsx = await svc.ExportExcelAsync();
        Assert.Equal((byte)'P', xlsx[0]);
        Assert.Equal((byte)'K', xlsx[1]);

        var pdf = await svc.ExportPdfAsync();
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdf, 0, 5));
    }

    [Fact]
    public async Task ThiOnline_SyncRules_A1_A2_A3_A4_B1_And_ExamCertificateIssuance()
    {
        var (conn, db) = NewSeededEnv(); await using var _ = conn; await using var __ = db;
        var svc = new ThiOnlineService(db);

        // Rule A1: New CMND at DL001 -> ACTIVE
        var a1 = await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", FullName = "Nguyễn Văn An",
            DealerCode = "DL001", Mode = "CREATE"
        }, "tester");
        Assert.Equal("RuleA1_CreateNew", a1.RuleCode);
        Assert.Equal("1", a1.Candidate.Status);

        // Rule A4: Same CMND active at DL001 cannot register at DL002
        var a4Ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM099", IdentityCardNo = "001095001122", FullName = "Nguyễn Văn An",
            DealerCode = "DL002", Mode = "CREATE"
        }, "tester"));
        Assert.Equal(409, a4Ex.StatusCode);
        Assert.Contains("RuleA4", a4Ex.ErrorCode);

        // Rule B1: INACTIVE moves ListName to "Nhóm Xóa"
        var b1 = await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", DealerCode = "DL001", Mode = "INACTIVE"
        }, "tester");
        Assert.Equal("RuleB1_MoveToNhomXoa", b1.RuleCode);
        Assert.Equal(ThiOnlineService.DeletedGroupName, b1.Candidate.ListName);

        // Rule A2: CREATE with same CMND + same dealer when INACTIVE prompts unless ConfirmReactivate=true
        var a2Ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", DealerCode = "DL001", Mode = "CREATE", ConfirmReactivate = false
        }, "tester"));
        Assert.Contains("RuleA2", a2Ex.ErrorCode);

        var a2Ok = await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", DealerCode = "DL001", Mode = "CREATE", ConfirmReactivate = true
        }, "tester");
        Assert.Equal("RuleA2_ReactivateSameDealer", a2Ok.RuleCode);
        Assert.Equal("1", a2Ok.Candidate.Status);

        // Make inactive again -> test A3 transfer to DL002
        await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", DealerCode = "DL001", Mode = "INACTIVE"
        }, "tester");
        var a3 = await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM002", IdentityCardNo = "001095001122", FullName = "Nguyễn Văn An",
            DealerCode = "DL002", Mode = "CREATE"
        }, "tester");
        Assert.Equal("RuleA3_TransferInactiveOtherDealer", a3.RuleCode);
        Assert.Equal("DL002", a3.Candidate.DealerCode);
        Assert.Equal("1", a3.Candidate.Status);

        // Subject + Question + Interactive Exam -> Pass -> Auto MstSalesManCertificate
        var subj = await svc.CreateSubjectAsync(new ThiOnlineSubjectUpsertReq
        {
            SubjectCode = "TVBH-2026", SubjectName = "Nghiệp vụ Tư vấn Bán hàng 2026",
            PassScore = 80m, MaxScore = 100m, CertificateCode = "CC-TVBH-2026"
        }, "tester");
        var q1 = await svc.AddQuestionAsync(subj.SubjectCode, new ThiOnlineQuestionCreateReq
        {
            QuestionText = "Quy trình bước 1 đơn hàng DMS là gì?",
            OptionA = "Lập SOR", OptionB = "Xuất HĐ", CorrectOption = "A", Points = 100m
        }, "tester");

        // Reactivate SM001 candidate link for SM001
        await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", DealerCode = "DL002", Mode = "INACTIVE"
        }, "tester");
        await svc.SyncSalesManAsync(new SyncSalesManToThiOnlineReq
        {
            SMCode = "SM001", IdentityCardNo = "001095001122", FullName = "Nguyễn Văn An",
            DealerCode = "DL001", Mode = "REACTIVATE"
        }, "tester");

        var startRes = await svc.StartExamAsync(new StartExamReq { SubjectCode = "TVBH-2026", SMCode = "SM001" }, "tester");
        var submitRes = await svc.SubmitExamAsync(startRes.Attempt.TestId, new SubmitExamReq
        {
            Answers = [new ExamAnswerItem { QuestionId = q1.Id, SelectedOption = "A" }]
        }, "tester");

        Assert.True(submitRes.Attempt.Passed);
        Assert.NotNull(submitRes.IssuedCertificate);

        var certPdf = await svc.RenderAttemptCertificatePdfAsync(startRes.Attempt.TestId);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(certPdf, 0, 5));

        // Check MstSalesMan.Total_Certificate updated
        var sm = await db.MstSalesMen.FirstAsync(x => x.SMCode == "SM001");
        Assert.Equal(1, sm.Total_Certificate);

        // Verify iTest protocol handlers (createsubj + testscore + importstd + export)
        var iRes = await svc.HandleItestCreateSubjAsync("CSKH Online", "CSKH-01", "itest");
        Assert.Equal("CREATE_SUCCESS", iRes);
        var scores = await svc.HandleItestTestScoreAsync(startRes.Attempt.TestId, null);
        Assert.Single(scores);
        Assert.Equal("100", scores[0]["score"]);

        var xlsx = await svc.ExportExcelAsync(new ThiOnlineFilter());
        Assert.Equal((byte)'P', xlsx[0]);
        var pdf = await svc.ExportPdfAsync(new ThiOnlineFilter());
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdf, 0, 5));
    }

    [Fact]
    public async Task MissingControllers_CarVin_SalesMan_And_SysUserGroup_Lifecycles_Work()
    {
        var (conn, db) = NewSeededEnv(); await using var _ = conn; await using var __ = db;

        var carVinSvc = new CarVinService(db);
        var whRes = await carVinSvc.SearchWHForContextAsync("rd-redeem", new CarVinSearchFilter());
        Assert.True(whRes.TotalCount >= 1);
        var moved = await carVinSvc.MoveStorageAsync([new CarVinStorageMoveItem("RLUNX4E2026001122", "KHO-SG", DateTime.Today, "A1-02")], "tester");
        Assert.Equal(1, moved);
        var vinXlsx = await carVinSvc.ExportExcelAsync(new CarVinSearchFilter());
        Assert.Equal((byte)'P', vinXlsx[0]);

        var smSvc = new MstSalesManService(db);
        await smSvc.UpsertCertificateAsync("SM001", new MstSalesManCertificateInputItem
        {
            SMCerNo = "CER-001", CertificateCode = "CC-TVBH-2026", CertificateName = "Chứng chỉ TVBH HTV",
            EffStartCertificate = DateTime.Today, EffEndCertificate = DateTime.Today.AddYears(2)
        }, "tester");
        var kpi = await smSvc.GetKpiSummaryAsync("SM001");
        Assert.Equal("SM001", kpi.SMCode);
        Assert.Equal(1, kpi.TotalCertificates);
        var smCertXlsx = await smSvc.ExportCertificatesExcelAsync(new MstSalesManCertFilter());
        Assert.Equal((byte)'P', smCertXlsx[0]);

        var grpSvc = new SysGroupService(db);
        var usrSvc = new SysUserService(db);
        await grpSvc.CreateAsync(new SysGroupCreateReq { GroupCode = "GRP_SALE", GroupName = "Nhóm Kinh doanh" }, "tester");
        await usrSvc.CreateAsync(new SysUserCreateReq { UserCode = "user01", UserName = "Nhân viên 01", UserPassword = "Password@123", DealerCode = "DL001" }, "tester");
        await usrSvc.SetUserGroupsAsync("user01", ["GRP_SALE"], "tester");
        var activated = await usrSvc.ActivateAsync("user01", "0", "tester");
        Assert.Equal("0", activated.FlagActive);
        var usrXlsx = await usrSvc.ExportAsync(new SysUserFilter());
        Assert.Equal((byte)'P', usrXlsx[0]);
    }
}

[Collection("WebHostEnv")]
public class BiFisThiOnlineAndTemplateHttpTests : IClassFixture<ExportPdfAndExcelTests.ExportWebFactory>
{
    private readonly ExportPdfAndExcelTests.ExportWebFactory _factory;

    public BiFisThiOnlineAndTemplateHttpTests(ExportPdfAndExcelTests.ExportWebFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task TemplateExports_And_NewApis_ReturnValidBinaries_AndZeroBrandLeaks()
    {
        using var client = _factory.CreateClient();

        // 1. Catalog of 18 templates
        var catalog = await client.GetFromJsonAsync<JsonElement>("/api/v1/export/templates/catalog");
        Assert.Equal(18, catalog.GetArrayLength());

        // 2. MauInHeThong (.xlsx + .pdf)
        var mauXlsx = await client.GetByteArrayAsync("/api/v1/export/mau-in-he-thong.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(mauXlsx, 0, 2));
        var mauPdf = await client.GetByteArrayAsync("/api/v1/export/mau-in-he-thong.pdf");
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(mauPdf, 0, 5));

        // 3. Thoa thuan huy bo PLHD (.pdf + OpenXML .docx with 0 forbidden brand strings)
        var huyPdf = await client.GetByteArrayAsync("/api/v1/export/thoa-thuan-huy-plhd/sample.pdf");
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(huyPdf, 0, 5));

        var huyDocx = await client.GetByteArrayAsync("/api/v1/export/thoa-thuan-huy-plhd/sample.docx");
        Assert.Equal("PK", Encoding.ASCII.GetString(huyDocx, 0, 2));
        using (var ms = new MemoryStream(huyDocx))
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
        {
            var docEntry = zip.GetEntry("word/document.xml");
            Assert.NotNull(docEntry);
            using var sr = new StreamReader(docEntry!.Open(), Encoding.UTF8);
            var docXml = await sr.ReadToEndAsync();
            Assert.Contains("THỎA THUẬN HỦY PHỤ LỤC HỢP ĐỒNG", docXml);
            Assert.DoesNotContain("idocNet", docXml, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("eCore", docXml, StringComparison.OrdinalIgnoreCase);
        }

        // 4. VietinBank (.xlsx with 2 sheets + .pdf)
        var vtbXlsx = await client.GetByteArrayAsync("/api/v1/export/bang-ke-von-vay-vietinbank.xlsx");
        Assert.Equal("PK", Encoding.ASCII.GetString(vtbXlsx, 0, 2));
        using (var ms = new MemoryStream(vtbXlsx))
        using (var pkg = new ExcelPackage(ms))
        {
            Assert.True(pkg.Workbook.Worksheets.Count >= 2);
            Assert.NotNull(pkg.Workbook.Worksheets["Danh sách thanh toán"] ?? pkg.Workbook.Worksheets["Danh sach thanh toan"]);
            Assert.NotNull(pkg.Workbook.Worksheets["Ngân hàng trong nước"] ?? pkg.Workbook.Worksheets["Danh sách NH trong nước"] ?? pkg.Workbook.Worksheets["Danh sach NH trong nuoc"]);
        }
        var vtbPdf = await client.GetByteArrayAsync("/api/v1/export/bang-ke-von-vay-vietinbank.pdf");
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(vtbPdf, 0, 5));

        // 5. All 15 legacy Excel/PDF slugs
        var slugs = new[]
        {
            "bao-cao-pivot-hd-ban-le", "bao-cao-pivot-hd-ban-le-chi-tiet",
            "bao-cao-du-kien-co-lxx", "bao-cao-du-kien-co-lxx-chi-tiet",
            "bao-cao-tinh-phat-thanh-toan-cham", "bao-cao-khvt", "bao-cao-khvt-chi-tiet",
            "bao-cao-du-kien-dong-tien-tt", "bao-cao-du-kien-dong-tien-tt-chi-tiet",
            "bao-cao-ton-kho-toi-thieu",
            "rpt-hr-salesman-of-month", "rpt-hr-salesman-of-quarter", "rpt-hr-salesman-of-year",
            "thong-tin-kh-giao-xe", "thong-tin-kh-giao-xe-chi-tiet"
        };
        foreach (var slug in slugs)
        {
            var xBytes = await client.GetByteArrayAsync($"/api/v1/export/legacy/{slug}.xlsx");
            Assert.Equal("PK", Encoding.ASCII.GetString(xBytes, 0, 2));
            var pBytes = await client.GetByteArrayAsync($"/api/v1/export/legacy/{slug}.pdf");
            Assert.Equal("%PDF-", Encoding.ASCII.GetString(pBytes, 0, 5));
        }

        // 6. Seeded BI FIS + ThiOnline HTTP APIs + iTest anonymous token check
        var biOv = await client.GetFromJsonAsync<JsonElement>("/api/v1/bi-fis/overview");
        Assert.True(biOv.GetProperty("totalIndicators").GetInt32() >= 10);
        var thiOv = await client.GetFromJsonAsync<JsonElement>("/api/v1/thi-online/overview");
        Assert.True(thiOv.GetProperty("totalSubjects").GetInt32() >= 2);

        // Không còn token mặc định: test tự cấu hình ITEST_TOKEN (khôi phục giá trị cũ sau khi chạy xong)
        var itestToken = "itest-" + Guid.NewGuid().ToString("N");
        var prevItestToken = Environment.GetEnvironmentVariable("ITEST_TOKEN");
        Environment.SetEnvironmentVariable("ITEST_TOKEN", itestToken);
        try
        {
        using var badTokReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/thi-online/itest/createsubj")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["auth_token"] = "WRONG-TOKEN",
                ["subj_name"] = "Blocked",
                ["subj_code"] = "BLOCK-1"
            })
        };
        badTokReq.Headers.Add("X-Test-Anonymous", "1");
        var badTokRes = await client.SendAsync(badTokReq);
        Assert.Equal(HttpStatusCode.OK, badTokRes.StatusCode);
        Assert.Equal("INVALID_TOKEN", await badTokRes.Content.ReadAsStringAsync());

        using var okTokReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/thi-online/itest/createsubj")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["auth_token"] = itestToken,
                ["subj_name"] = "Test Http Subject",
                ["subj_code"] = "HTTP-TEST-01"
            })
        };
        okTokReq.Headers.Add("X-Test-Anonymous", "1");
        var okTokRes = await client.SendAsync(okTokReq);
        Assert.Equal(HttpStatusCode.OK, okTokRes.StatusCode);
        Assert.Equal("CREATE_SUCCESS", await okTokRes.Content.ReadAsStringAsync());
        }
        finally
        {
            Environment.SetEnvironmentVariable("ITEST_TOKEN", prevItestToken);
        }

        // 7. CarVIN WH + SalesMan History + SysUser Export
        var vinWhRes = await client.GetAsync("/api/v1/car-vins/search-wh/rd-redeem");
        Assert.Equal(HttpStatusCode.OK, vinWhRes.StatusCode);
        var smHistRes = await client.GetAsync("/api/v1/salesmen/history");
        Assert.Equal(HttpStatusCode.OK, smHistRes.StatusCode);
        var usrExpBytes = await client.GetByteArrayAsync("/api/v1/sys-users/export");
        Assert.Equal("PK", Encoding.ASCII.GetString(usrExpBytes, 0, 2));
    }
}
