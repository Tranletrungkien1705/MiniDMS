using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

/// <summary>
/// Seed dữ liệu thực tế cho API.BI.FIS (4 bộ đặc tả TCKT, BHMKT, DICHVU, PTDL+CSKH)
/// và API.ThiOnline (Môn thi, Ngân hàng câu hỏi, Thí sinh đồng bộ Mst_SalesMan, Ca thi, Lượt thi &amp; Log).
/// </summary>
public partial class DbSeeder
{
    private async Task EnsureBiFisAndThiOnlineSchemaAsync()
    {
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();
        try
        {
            var statements = db.Database.IsNpgsql()
                ? BuildPostgresBiFisAndThiOnlineDdl(TenantContext.DefaultOrgId)
                : BuildSqliteBiFisAndThiOnlineDdl();

            foreach (var sql in statements)
            {
                try
                {
                    await using var cmd = conn.CreateCommand();
                    cmd.CommandText = sql;
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] DbSeeder.BiFisAndThiOnline idempotent DDL skipped: {ex.Message}"); }
            }
        }
        finally
        {
            if (shouldClose) await conn.CloseAsync();
        }
    }

    private static string[] BuildSqliteBiFisAndThiOnlineDdl() =>
    [
        """
        CREATE TABLE IF NOT EXISTS "BiFisIndicators" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_BiFisIndicators" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "IndicatorCode" TEXT NOT NULL,
            "DomainCode" TEXT NOT NULL,
            "ReportGroup" TEXT NOT NULL,
            "ReportTitle" TEXT NOT NULL,
            "IndicatorName" TEXT NOT NULL,
            "FactTableName" TEXT NOT NULL,
            "DimensionKeys" TEXT NULL,
            "DataSource" TEXT NOT NULL,
            "SyncFrequency" TEXT NOT NULL,
            "PeriodCode" TEXT NOT NULL,
            "DealerCode" TEXT NOT NULL,
            "ModelCode" TEXT NULL,
            "Unit" TEXT NOT NULL,
            "TargetValue" TEXT NOT NULL DEFAULT 0,
            "ActualValue" TEXT NOT NULL DEFAULT 0,
            "PreviousValue" TEXT NOT NULL DEFAULT 0,
            "VariancePercent" TEXT NOT NULL DEFAULT 0,
            "FulfillmentPercent" TEXT NOT NULL DEFAULT 0,
            "SyncStatus" TEXT NOT NULL DEFAULT 'SYNCED',
            "LastSyncedAt" TEXT NULL,
            "FlagActive" TEXT NOT NULL DEFAULT '1',
            "Remark" TEXT NULL,
            "LogLUDateTime" TEXT NOT NULL,
            "LogLUBy" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_BiFisIndicators_OrgId_IndicatorCode_PeriodCode_DealerCode\" ON \"BiFisIndicators\" (\"OrgId\", \"IndicatorCode\", \"PeriodCode\", \"DealerCode\");",
        """
        CREATE TABLE IF NOT EXISTS "BiFisSyncLogs" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_BiFisSyncLogs" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "BatchCode" TEXT NOT NULL,
            "DomainCode" TEXT NOT NULL,
            "FeedEndpoint" TEXT NOT NULL,
            "RecordCount" INTEGER NOT NULL DEFAULT 0,
            "Status" TEXT NOT NULL,
            "DurationMs" INTEGER NOT NULL DEFAULT 0,
            "SummaryText" TEXT NULL,
            "TriggeredBy" TEXT NULL,
            "SyncedAt" TEXT NOT NULL
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_BiFisSyncLogs_OrgId_SyncedAt\" ON \"BiFisSyncLogs\" (\"OrgId\", \"SyncedAt\");",
        """
        CREATE TABLE IF NOT EXISTS "ThiOnlineSubjects" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiOnlineSubjects" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "SubjectCode" TEXT NOT NULL,
            "SubjectName" TEXT NOT NULL,
            "Category" TEXT NOT NULL,
            "DurationMinutes" INTEGER NOT NULL DEFAULT 30,
            "PassScore" TEXT NOT NULL DEFAULT 80,
            "MaxScore" TEXT NOT NULL DEFAULT 100,
            "CertificateCode" TEXT NULL,
            "Description" TEXT NULL,
            "FlagActive" TEXT NOT NULL DEFAULT '1',
            "CreatedDate" TEXT NOT NULL,
            "CreatedBy" TEXT NULL,
            "LogLUDateTime" TEXT NOT NULL,
            "LogLUBy" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineSubjects_OrgId_SubjectCode\" ON \"ThiOnlineSubjects\" (\"OrgId\", \"SubjectCode\");",
        """
        CREATE TABLE IF NOT EXISTS "ThiOnlineQuestions" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiOnlineQuestions" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "ThiOnlineSubjectId" INTEGER NOT NULL,
            "SubjectCode" TEXT NOT NULL,
            "QuestionCode" TEXT NOT NULL,
            "QuestionText" TEXT NOT NULL,
            "OptionA" TEXT NOT NULL,
            "OptionB" TEXT NOT NULL,
            "OptionC" TEXT NOT NULL,
            "OptionD" TEXT NOT NULL,
            "CorrectOption" TEXT NOT NULL,
            "Points" TEXT NOT NULL DEFAULT 20,
            "Difficulty" TEXT NOT NULL,
            "FlagActive" TEXT NOT NULL DEFAULT '1',
            CONSTRAINT "FK_ThiOnlineQuestions_ThiOnlineSubjects_ThiOnlineSubjectId" FOREIGN KEY ("ThiOnlineSubjectId") REFERENCES "ThiOnlineSubjects" ("Id") ON DELETE CASCADE
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineQuestions_OrgId_QuestionCode\" ON \"ThiOnlineQuestions\" (\"OrgId\", \"QuestionCode\");",
        """
        CREATE TABLE IF NOT EXISTS "ThiOnlineCandidates" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiOnlineCandidates" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "SMCode" TEXT NOT NULL,
            "SMHyundaiCode" TEXT NULL,
            "IdentityCardNo" TEXT NOT NULL,
            "FullName" TEXT NOT NULL,
            "DateOfBirth" TEXT NULL,
            "Gender" TEXT NULL,
            "ProvinceName" TEXT NULL,
            "PhoneNo" TEXT NULL,
            "Email" TEXT NULL,
            "DealerCode" TEXT NOT NULL,
            "DealerName" TEXT NULL,
            "PositionName" TEXT NULL,
            "ListName" TEXT NOT NULL,
            "Status" TEXT NOT NULL DEFAULT '1',
            "LastSyncAction" TEXT NOT NULL,
            "LastSyncResult" TEXT NOT NULL,
            "LastSyncedAt" TEXT NOT NULL,
            "SyncedBy" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineCandidates_OrgId_SMCode\" ON \"ThiOnlineCandidates\" (\"OrgId\", \"SMCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_ThiOnlineCandidates_OrgId_IdentityCardNo\" ON \"ThiOnlineCandidates\" (\"OrgId\", \"IdentityCardNo\");",
        """
        CREATE TABLE IF NOT EXISTS "ThiOnlineExamSessions" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiOnlineExamSessions" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "TestGid" TEXT NOT NULL,
            "SubjectCode" TEXT NOT NULL,
            "SessionName" TEXT NOT NULL,
            "ExamDate" TEXT NOT NULL,
            "ShiftNo" TEXT NOT NULL,
            "RoomCode" TEXT NOT NULL,
            "OwnerApiUser" TEXT NULL,
            "Status" TEXT NOT NULL,
            "CreatedDate" TEXT NOT NULL,
            "CreatedBy" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineExamSessions_OrgId_TestGid\" ON \"ThiOnlineExamSessions\" (\"OrgId\", \"TestGid\");",
        """
        CREATE TABLE IF NOT EXISTS "ThiOnlineAttempts" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiOnlineAttempts" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "TestId" TEXT NOT NULL,
            "TestGid" TEXT NOT NULL,
            "SubjectCode" TEXT NOT NULL,
            "SMCode" TEXT NOT NULL,
            "FullName" TEXT NULL,
            "DealerCode" TEXT NULL,
            "SeatNo" TEXT NULL,
            "ScoreText" TEXT NOT NULL,
            "Pscores" TEXT NOT NULL,
            "NumericScore" TEXT NOT NULL DEFAULT 0,
            "MaxScore" TEXT NOT NULL DEFAULT 100,
            "Status" TEXT NOT NULL,
            "Passed" INTEGER NOT NULL DEFAULT 0,
            "IssuedCertificateNo" TEXT NULL,
            "StartedAt" TEXT NOT NULL,
            "SubmittedAt" TEXT NULL,
            "AnswersJson" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineAttempts_OrgId_TestId\" ON \"ThiOnlineAttempts\" (\"OrgId\", \"TestId\");",
        """
        CREATE TABLE IF NOT EXISTS "ThiOnlineSyncLogs" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiOnlineSyncLogs" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "Operation" TEXT NOT NULL,
            "RuleCode" TEXT NOT NULL,
            "SMCode" TEXT NULL,
            "IdentityCardNo" TEXT NULL,
            "DealerCode" TEXT NULL,
            "ResponseStatus" TEXT NOT NULL,
            "Message" TEXT NULL,
            "PayloadSummary" TEXT NULL,
            "TriggeredBy" TEXT NULL,
            "SyncedAt" TEXT NOT NULL
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_ThiOnlineSyncLogs_OrgId_SyncedAt\" ON \"ThiOnlineSyncLogs\" (\"OrgId\", \"SyncedAt\");"
    ];

    private static string[] BuildPostgresBiFisAndThiOnlineDdl(Guid defaultOrgId) =>
    [
        "CREATE SCHEMA IF NOT EXISTS minidms;",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."BiFisIndicators" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "IndicatorCode" varchar(40) NOT NULL,
            "DomainCode" varchar(20) NOT NULL,
            "ReportGroup" varchar(20) NOT NULL,
            "ReportTitle" varchar(200) NOT NULL,
            "IndicatorName" varchar(250) NOT NULL,
            "FactTableName" varchar(120) NOT NULL,
            "DimensionKeys" varchar(250),
            "DataSource" varchar(80) NOT NULL DEFAULT 'DMS',
            "SyncFrequency" varchar(30) NOT NULL DEFAULT 'Daily',
            "PeriodCode" varchar(20) NOT NULL,
            "DealerCode" varchar(50) NOT NULL,
            "ModelCode" varchar(50),
            "Unit" varchar(30) NOT NULL DEFAULT 'Xe',
            "TargetValue" numeric(18,2) NOT NULL DEFAULT 0,
            "ActualValue" numeric(18,2) NOT NULL DEFAULT 0,
            "PreviousValue" numeric(18,2) NOT NULL DEFAULT 0,
            "VariancePercent" numeric(10,2) NOT NULL DEFAULT 0,
            "FulfillmentPercent" numeric(10,2) NOT NULL DEFAULT 0,
            "SyncStatus" varchar(20) NOT NULL DEFAULT 'SYNCED',
            "LastSyncedAt" timestamp,
            "FlagActive" varchar(5) NOT NULL DEFAULT '1',
            "Remark" varchar(500),
            "LogLUDateTime" timestamp NOT NULL DEFAULT now(),
            "LogLUBy" varchar(100)
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_BiFisIndicators_OrgId_IndicatorCode_PeriodCode_DealerCode\" ON minidms.\"BiFisIndicators\" (\"OrgId\", \"IndicatorCode\", \"PeriodCode\", \"DealerCode\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."BiFisSyncLogs" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "BatchCode" varchar(60) NOT NULL,
            "DomainCode" varchar(20) NOT NULL,
            "FeedEndpoint" varchar(150) NOT NULL,
            "RecordCount" integer NOT NULL DEFAULT 0,
            "Status" varchar(20) NOT NULL,
            "DurationMs" integer NOT NULL DEFAULT 0,
            "SummaryText" varchar(1000),
            "TriggeredBy" varchar(100),
            "SyncedAt" timestamp NOT NULL DEFAULT now()
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_BiFisSyncLogs_OrgId_SyncedAt\" ON minidms.\"BiFisSyncLogs\" (\"OrgId\", \"SyncedAt\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ThiOnlineSubjects" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "SubjectCode" varchar(50) NOT NULL,
            "SubjectName" varchar(100) NOT NULL,
            "Category" varchar(60) NOT NULL DEFAULT 'TVBH',
            "DurationMinutes" integer NOT NULL DEFAULT 30,
            "PassScore" numeric(6,2) NOT NULL DEFAULT 80,
            "MaxScore" numeric(6,2) NOT NULL DEFAULT 100,
            "CertificateCode" varchar(50),
            "Description" varchar(500),
            "FlagActive" varchar(5) NOT NULL DEFAULT '1',
            "CreatedDate" timestamp NOT NULL DEFAULT now(),
            "CreatedBy" varchar(100),
            "LogLUDateTime" timestamp NOT NULL DEFAULT now(),
            "LogLUBy" varchar(100)
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineSubjects_OrgId_SubjectCode\" ON minidms.\"ThiOnlineSubjects\" (\"OrgId\", \"SubjectCode\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ThiOnlineQuestions" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "ThiOnlineSubjectId" integer NOT NULL REFERENCES minidms."ThiOnlineSubjects"("Id") ON DELETE CASCADE,
            "SubjectCode" varchar(50) NOT NULL,
            "QuestionCode" varchar(40) NOT NULL,
            "QuestionText" varchar(600) NOT NULL,
            "OptionA" varchar(300) NOT NULL,
            "OptionB" varchar(300) NOT NULL,
            "OptionC" varchar(300) NOT NULL,
            "OptionD" varchar(300) NOT NULL,
            "CorrectOption" varchar(5) NOT NULL,
            "Points" numeric(6,2) NOT NULL DEFAULT 20,
            "Difficulty" varchar(30) NOT NULL DEFAULT 'Cơ bản',
            "FlagActive" varchar(5) NOT NULL DEFAULT '1'
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineQuestions_OrgId_QuestionCode\" ON minidms.\"ThiOnlineQuestions\" (\"OrgId\", \"QuestionCode\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ThiOnlineCandidates" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "SMCode" varchar(50) NOT NULL,
            "SMHyundaiCode" varchar(50),
            "IdentityCardNo" varchar(50) NOT NULL,
            "FullName" varchar(150) NOT NULL,
            "DateOfBirth" varchar(30),
            "Gender" varchar(20),
            "ProvinceName" varchar(150),
            "PhoneNo" varchar(50),
            "Email" varchar(150),
            "DealerCode" varchar(50) NOT NULL,
            "DealerName" varchar(200),
            "PositionName" varchar(120),
            "ListName" varchar(200) NOT NULL,
            "Status" varchar(5) NOT NULL DEFAULT '1',
            "LastSyncAction" varchar(40) NOT NULL DEFAULT 'importstd',
            "LastSyncResult" varchar(80) NOT NULL DEFAULT 'SUCCESS',
            "LastSyncedAt" timestamp NOT NULL DEFAULT now(),
            "SyncedBy" varchar(100)
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineCandidates_OrgId_SMCode\" ON minidms.\"ThiOnlineCandidates\" (\"OrgId\", \"SMCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_ThiOnlineCandidates_OrgId_IdentityCardNo\" ON minidms.\"ThiOnlineCandidates\" (\"OrgId\", \"IdentityCardNo\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ThiOnlineExamSessions" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "TestGid" varchar(16) NOT NULL,
            "SubjectCode" varchar(50) NOT NULL,
            "SessionName" varchar(200) NOT NULL,
            "ExamDate" varchar(30) NOT NULL,
            "ShiftNo" varchar(20) NOT NULL DEFAULT '1',
            "RoomCode" varchar(40) NOT NULL DEFAULT 'P-CSKH-01',
            "OwnerApiUser" varchar(100),
            "Status" varchar(20) NOT NULL DEFAULT 'OPEN',
            "CreatedDate" timestamp NOT NULL DEFAULT now(),
            "CreatedBy" varchar(100)
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineExamSessions_OrgId_TestGid\" ON minidms.\"ThiOnlineExamSessions\" (\"OrgId\", \"TestGid\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ThiOnlineAttempts" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "TestId" varchar(16) NOT NULL,
            "TestGid" varchar(16) NOT NULL,
            "SubjectCode" varchar(50) NOT NULL,
            "SMCode" varchar(50) NOT NULL,
            "FullName" varchar(150),
            "DealerCode" varchar(50),
            "SeatNo" varchar(20),
            "ScoreText" varchar(20) NOT NULL DEFAULT '-',
            "Pscores" varchar(100) NOT NULL DEFAULT '-',
            "NumericScore" numeric(6,2) NOT NULL DEFAULT 0,
            "MaxScore" numeric(6,2) NOT NULL DEFAULT 100,
            "Status" varchar(20) NOT NULL DEFAULT 'IN_PROGRESS',
            "Passed" boolean NOT NULL DEFAULT false,
            "IssuedCertificateNo" varchar(60),
            "StartedAt" timestamp NOT NULL DEFAULT now(),
            "SubmittedAt" timestamp,
            "AnswersJson" text
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ThiOnlineAttempts_OrgId_TestId\" ON minidms.\"ThiOnlineAttempts\" (\"OrgId\", \"TestId\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ThiOnlineSyncLogs" (
            "Id" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "Operation" varchar(60) NOT NULL,
            "RuleCode" varchar(40) NOT NULL DEFAULT '',
            "SMCode" varchar(50),
            "IdentityCardNo" varchar(50),
            "DealerCode" varchar(50),
            "ResponseStatus" varchar(20) NOT NULL DEFAULT 'SUCCESS',
            "Message" varchar(500),
            "PayloadSummary" varchar(1000),
            "TriggeredBy" varchar(100),
            "SyncedAt" timestamp NOT NULL DEFAULT now()
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_ThiOnlineSyncLogs_OrgId_SyncedAt\" ON minidms.\"ThiOnlineSyncLogs\" (\"OrgId\", \"SyncedAt\");"
    ];

    private async Task SeedBiFisAndThiOnlineAsync()
    {
        var now = DateTime.UtcNow;
        var period = DateTime.Today.ToString("yyyy-MM");

        if (!await db.BiFisIndicators.AnyAsync())
        {
            var rawRev = (await db.VatHtcInvoices.AsNoTracking().Select(x => x.CongTien_TT).ToListAsync()).Sum();
            if (rawRev == 0m)
                rawRev = (await db.PmtPayments.AsNoTracking().Select(x => x.PaymentValue).ToListAsync()).Sum();
            var activeCars = await db.CarCars.AsNoTracking().CountAsync(c => c.FlagActive == "1");
            var activeVins = await db.CarVins.AsNoTracking().CountAsync();
            var retailDeals = await db.DlsDeals.AsNoTracking().CountAsync();
            var activeDealers = await db.MstDealers.AsNoTracking().CountAsync(x => x.FlagActive == "1");
            var activeSm = await db.MstSalesMen.AsNoTracking().CountAsync(x => x.FlagActive == "1");
            var driveTests = await db.DlrDriveTests.AsNoTracking().CountAsync();
            var pdiReqs = await db.DlrPDIRequests.AsNoTracking().CountAsync();

            var list = new List<BiFisIndicator>
            {
                // TCKT (KT.01 - KT.03)
                new() { IndicatorCode = "KT.01.01", DomainCode = "TCKT", ReportGroup = "KT.01", ReportTitle = "Báo cáo doanh thu", IndicatorName = "Doanh thu thực tế ghi nhận theo hóa đơn", FactTableName = "F_Doanh thu thực tế", DimensionKeys = "Thời gian, Model, Spec, Đại lý, Loại DT", DataSource = "3A, DMS", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Triệu VNĐ", TargetValue = 150000m, ActualValue = Math.Max(48500m, Math.Round(rawRev / 1_000_000m, 2)), PreviousValue = 42100m },
                new() { IndicatorCode = "KT.01.02", DomainCode = "TCKT", ReportGroup = "KT.01", ReportTitle = "Báo cáo doanh thu", IndicatorName = "Doanh thu đã đủ điều kiện ghi nhận chưa xuất HĐ", FactTableName = "F_Doanh thu kế hoạch", DimensionKeys = "Thời gian, Model, Đại lý", DataSource = "DMS + Excel", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Triệu VNĐ", TargetValue = 12000m, ActualValue = 9850m, PreviousValue = 10400m },
                new() { IndicatorCode = "KT.02.01", DomainCode = "TCKT", ReportGroup = "KT.02", ReportTitle = "Báo cáo ngân sách & chi phí hoạt động", IndicatorName = "Tỷ lệ chi phí hoạt động / doanh thu", FactTableName = "F_Chi phí / F_Ngân sách", DimensionKeys = "Thời gian, Bộ phận, Khoản mục", DataSource = "3A, DMS", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "%", TargetValue = 8.5m, ActualValue = 7.8m, PreviousValue = 8.1m },
                new() { IndicatorCode = "KT.03.01", DomainCode = "TCKT", ReportGroup = "KT.03", ReportTitle = "Dòng tiền, tiền vay, tỷ giá", IndicatorName = "Tổng hạn mức HĐ tín dụng & bảo lãnh đại lý", FactTableName = "F_HDTD / F_Nhận nợ", DimensionKeys = "Thời gian, Ngân hàng, Đại lý", DataSource = "TCF, DMS", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Triệu VNĐ", TargetValue = 160000m, ActualValue = 143000m, PreviousValue = 135000m },

                // BHMKT (BH.01 - BH.06, MKT.01 - MKT.06)
                new() { IndicatorCode = "BH.01.01", DomainCode = "BHMKT", ReportGroup = "BH.01", ReportTitle = "Báo cáo thị phần xe du lịch", IndicatorName = "Thị phần xe du lịch Hyundai toàn quốc", FactTableName = "D_Model / Đăng kiểm", DimensionKeys = "Thời gian, Model, Khu vực", DataSource = "DMS + Đăng kiểm", SyncFrequency = "Monthly", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "%", TargetValue = 18.5m, ActualValue = 17.9m, PreviousValue = 17.2m },
                new() { IndicatorCode = "BH.02.01", DomainCode = "BHMKT", ReportGroup = "BH.02", ReportTitle = "Báo cáo tồn kho & tuổi tồn kho", IndicatorName = "Số lượng xe VIN tồn kho toàn mạng lưới", FactTableName = "Product / Inventory_", DimensionKeys = "Thời gian, Model, Spec, Màu, Kho", DataSource = "DMS-BH", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Xe", TargetValue = 25m, ActualValue = Math.Max(18, activeVins), PreviousValue = 16m },
                new() { IndicatorCode = "BH.03.01", DomainCode = "BHMKT", ReportGroup = "BH.03", ReportTitle = "Báo cáo số lượng đặt hàng", IndicatorName = "Số lượng đơn hàng SOR đại lý đã duyệt", FactTableName = "F_Order", DimensionKeys = "Thời gian, Model, Spec, Đại lý", DataSource = "DMS-BH", SyncFrequency = "12 hours", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Xe", TargetValue = 40m, ActualValue = Math.Max(20, activeCars), PreviousValue = 18m },
                new() { IndicatorCode = "BH.04.01", DomainCode = "BHMKT", ReportGroup = "BH.04", ReportTitle = "Tỷ lệ hoàn thành doanh số bán buôn", IndicatorName = "Sản lượng bán buôn HTC giao đại lý (F_WholeSale)", FactTableName = "F_WholeSale_Transactions / KPI_Wholesale", DimensionKeys = "Thời gian, Model, Đại lý", DataSource = "DMS-BH", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Xe", TargetValue = 30m, ActualValue = Math.Max(15, activeCars), PreviousValue = 12m },
                new() { IndicatorCode = "BH.05.01", DomainCode = "BHMKT", ReportGroup = "BH.05", ReportTitle = "Tỷ lệ hoàn thành doanh số bán lẻ", IndicatorName = "Giao dịch bán lẻ & hợp đồng bàn giao KH", FactTableName = "F_Transactions / KPI_Retail / Contract", DimensionKeys = "Thời gian, Model, Spec, Màu, Đại lý", DataSource = "DMS-BH", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Xe", TargetValue = 20m, ActualValue = Math.Max(8, retailDeals), PreviousValue = 6m },
                new() { IndicatorCode = "MKT.02.01", DomainCode = "BHMKT", ReportGroup = "MKT.02", ReportTitle = "Báo cáo khách hàng lái thử xe", IndicatorName = "Số lượt khách hàng trải nghiệm lái thử", FactTableName = "TestDriver", DimensionKeys = "Thời gian, Model, Đại lý, Khu vực", DataSource = "DMS-BH", SyncFrequency = "12 hours", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Lượt", TargetValue = 25m, ActualValue = Math.Max(14, driveTests), PreviousValue = 11m },

                // DICHVU (DV.01 - DV.18)
                new() { IndicatorCode = "DV.01.01", DomainCode = "DICHVU", ReportGroup = "DV.01", ReportTitle = "Báo cáo số lượt xe dịch vụ", IndicatorName = "Số lượt kiểm tra dịch vụ & PDI tại đại lý", FactTableName = "F_Service_Transactions / KPI_Service", DimensionKeys = "Thời gian, Model, Spec, Khu vực, Đại lý", DataSource = "DMS-DV", SyncFrequency = "Monthly", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Lượt", TargetValue = 30m, ActualValue = Math.Max(22, pdiReqs), PreviousValue = 19m },
                new() { IndicatorCode = "DV.03.01", DomainCode = "DICHVU", ReportGroup = "DV.03", ReportTitle = "Doanh số phụ tùng & dầu nhớt", IndicatorName = "Doanh số cung ứng phụ tùng & thiết bị AVN/AVM", FactTableName = "F_Accessory_Transactions / D_Product", DimensionKeys = "Thời gian, Loại phụ tùng, Đại lý", DataSource = "DMS-DV", SyncFrequency = "12 hours", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Triệu VNĐ", TargetValue = 3500m, ActualValue = 3120m, PreviousValue = 2890m },
                new() { IndicatorCode = "DV.08.01", DomainCode = "DICHVU", ReportGroup = "DV.08", ReportTitle = "Hồ sơ bảo hành xử lý / từ chối", IndicatorName = "Tỷ lệ hồ sơ bảo hành giải quyết đúng hạn", FactTableName = "Application / Accessory Error", DimensionKeys = "Thời gian, Mã lỗi, Đại lý", DataSource = "DMS-DV", SyncFrequency = "12 hours", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "%", TargetValue = 95m, ActualValue = 94.2m, PreviousValue = 92.8m },
                new() { IndicatorCode = "DV.18.01", DomainCode = "DICHVU", ReportGroup = "DV.18", ReportTitle = "Báo cáo số xe kiểm tra PDI", IndicatorName = "Tỷ lệ xe hoàn tất kiểm tra PDI trước giao", FactTableName = "F_Sales_Transactions / Pdi_Vin", DimensionKeys = "Thời gian, VIN, Đại lý", DataSource = "DMS-BH", SyncFrequency = "12 hours", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "%", TargetValue = 100m, ActualValue = 97.5m, PreviousValue = 96.0m },

                // PTDL_CSKH (PTDL.01 - PTDL.09, CSKH.01 - CSKH.10)
                new() { IndicatorCode = "PTDL.05.01", DomainCode = "PTDL_CSKH", ReportGroup = "PTDL.05", ReportTitle = "Báo cáo số lượng đại lý mạng lưới", IndicatorName = "Số đại lý 3S/1S đạt chuẩn đang hoạt động", FactTableName = "D_Agency / D_Province", DimensionKeys = "Khu vực, Tỉnh thành, Phân loại 1S/3S", DataSource = "DMS", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Đại lý", TargetValue = 10m, ActualValue = Math.Max(6, activeDealers), PreviousValue = 5m },
                new() { IndicatorCode = "PTDL.06.01", DomainCode = "PTDL_CSKH", ReportGroup = "PTDL.06", ReportTitle = "Nhân sự & Chứng chỉ TVBH", IndicatorName = "Nhân sự TVBH đang hoạt động có chứng chỉ", FactTableName = "D_Employee / Mst_SalesManCertificate", DimensionKeys = "Thời gian, Đại lý, Chức danh", DataSource = "DMS + ThiOnline", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Nhân sự", TargetValue = 12m, ActualValue = Math.Max(6, activeSm), PreviousValue = 5m },
                new() { IndicatorCode = "CSKH.01.01", DomainCode = "PTDL_CSKH", ReportGroup = "CSKH.01", ReportTitle = "Báo cáo xử lý khiếu nại khách hàng", IndicatorName = "Tỷ lệ khiếu nại đã xử lý đóng hồ sơ đúng hạn", FactTableName = "F_Complain_Transactions / D_Reason", DimensionKeys = "Thời gian, Đại lý, Cấp nguyên nhân", DataSource = "HCC", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "%", TargetValue = 95m, ActualValue = 93.5m, PreviousValue = 91.0m },
                new() { IndicatorCode = "CSKH.04.01", DomainCode = "PTDL_CSKH", ReportGroup = "CSKH.04", ReportTitle = "Chỉ số hài lòng bán hàng (SSI)", IndicatorName = "Điểm chỉ số hài lòng bán hàng toàn mạng lưới (SSI)", FactTableName = "F_SSI", DimensionKeys = "Tháng/Năm, Đại lý, Khu vực", DataSource = "Hyundai Me / HCC", SyncFrequency = "Monthly", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Điểm", TargetValue = 850m, ActualValue = 838m, PreviousValue = 824m },
                new() { IndicatorCode = "CSKH.05.01", DomainCode = "PTDL_CSKH", ReportGroup = "CSKH.05", ReportTitle = "Chỉ số hài lòng dịch vụ (CSI)", IndicatorName = "Điểm chỉ số hài lòng dịch vụ sau bán hàng (CSI)", FactTableName = "F_CSI", DimensionKeys = "Tháng/Năm, Đại lý, Khu vực", DataSource = "Hyundai Me / HCC", SyncFrequency = "Monthly", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "Điểm", TargetValue = 860m, ActualValue = 852m, PreviousValue = 841m },
                new() { IndicatorCode = "CSKH.09.01", DomainCode = "PTDL_CSKH", ReportGroup = "CSKH.09", ReportTitle = "Kiểm chứng giao xe bán lẻ", IndicatorName = "Tỷ lệ khách hàng hoàn tất kiểm chứng bán lẻ", FactTableName = "F_Check_Transaction", DimensionKeys = "Thời gian, Đại lý, Khu vực", DataSource = "HCC + DMS", SyncFrequency = "Daily", PeriodCode = period, DealerCode = "ALL", ModelCode = "ALL", Unit = "%", TargetValue = 98m, ActualValue = 94.6m, PreviousValue = 92.5m }
            };

            foreach (var item in list)
            {
                item.VariancePercent = item.PreviousValue != 0m
                    ? Math.Round((item.ActualValue - item.PreviousValue) * 100m / Math.Abs(item.PreviousValue), 2)
                    : 100m;
                item.FulfillmentPercent = item.TargetValue > 0m
                    ? Math.Round(item.ActualValue * 100m / item.TargetValue, 2)
                    : 100m;
                item.SyncStatus = item.FulfillmentPercent < 60m ? "WARNING" : "SYNCED";
                item.LastSyncedAt = now;
                item.FlagActive = "1";
                item.LogLUDateTime = now;
                item.LogLUBy = "seed";
            }

            db.BiFisIndicators.AddRange(list);
            db.BiFisSyncLogs.Add(new BiFisSyncLog
            {
                BatchCode = $"FIS-INIT-{now:yyyyMMdd}",
                DomainCode = "ALL",
                FeedEndpoint = "/api/v1/bi-fis/sync",
                RecordCount = list.Count,
                Status = "SUCCESS",
                DurationMs = 42,
                SummaryText = $"Khởi tạo {list.Count} chỉ tiêu BI FIS từ 4 đặc tả cấu trúc dữ liệu (TCKT, BHMKT, DICHVU, PTDL_CSKH).",
                TriggeredBy = "seed",
                SyncedAt = now
            });
            await db.SaveChangesAsync();
        }

        if (!await db.ThiOnlineSubjects.AnyAsync())
        {
            var s1 = new ThiOnlineSubject
            {
                SubjectCode = "TVBH-2026",
                SubjectName = "Chuẩn Quy trình Bán hàng & Chăm sóc Khách hàng TVBH",
                Category = "TVBH",
                DurationMinutes = 30,
                PassScore = 80m,
                MaxScore = 100m,
                CertificateCode = "CC-TVBH-2026",
                Description = "Đánh giá quy trình tiếp đón showroom, lái thử xe, giao xe chuẩn 5 bước và khảo sát SSI.",
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Questions =
                [
                    new() { SubjectCode = "TVBH-2026", QuestionCode = "TVBH-Q01", QuestionText = "Khi tiếp nhận khách hàng mới tại Showroom, bước đầu tiên trong quy trình bán hàng chuẩn Hyundai là gì?", OptionA = "Chào đón, tìm hiểu nhu cầu và tư vấn giải pháp phù hợp", OptionB = "Báo giá giảm giá ngay lập tức", OptionC = "Yêu cầu khách đặt cọc trước khi xem xe", OptionD = "Bàn giao chìa khóa lái thử ngay", CorrectOption = "A", Points = 20m, Difficulty = "Cơ bản" },
                    new() { SubjectCode = "TVBH-2026", QuestionCode = "TVBH-Q02", QuestionText = "Tài liệu bắt buộc cần kiểm tra trước khi khách hàng thực hiện lái thử xe (Test Drive) là gì?", OptionA = "Sổ hộ khẩu", OptionB = "Giấy phép lái xe hợp lệ và ký cam kết lái thử", OptionC = "Hóa đơn VAT mua xe", OptionD = "Giấy chứng nhận bảo lãnh ngân hàng", CorrectOption = "B", Points = 20m, Difficulty = "Cơ bản" },
                    new() { SubjectCode = "TVBH-2026", QuestionCode = "TVBH-Q03", QuestionText = "Khi nhân viên TVBH nghỉ việc trên DMS (FlagActive = 0), hệ thống ThiOnline tự động chuyển thí sinh về nhóm nào?", OptionA = "Xóa vĩnh viễn lịch sử thi", OptionB = "Giữ nguyên nhóm đại lý", OptionC = "Nhóm Xóa", OptionD = "Nhóm Admin HQ", CorrectOption = "C", Points = 20m, Difficulty = "Trung bình" },
                    new() { SubjectCode = "TVBH-2026", QuestionCode = "TVBH-Q04", QuestionText = "Nếu số CMND/CCCD của nhân viên đang hoạt động (Active) tại đại lý B thì đại lý A tạo mới sẽ gặp kết quả gì?", OptionA = "Tạo song song cả 2 đại lý", OptionB = "Hệ thống chặn và yêu cầu InActive ở đại lý B trước", OptionC = "Tự động xóa đại lý B", OptionD = "Đổi sang số CMND tạm", CorrectOption = "B", Points = 20m, Difficulty = "Nâng cao" },
                    new() { SubjectCode = "TVBH-2026", QuestionCode = "TVBH-Q05", QuestionText = "Khảo sát chỉ số hài lòng bán hàng khách hàng mua xe mới được viết tắt là gì?", OptionA = "CSI", OptionB = "SSI", OptionC = "PDI", OptionD = "TKHQ", CorrectOption = "B", Points = 20m, Difficulty = "Cơ bản" }
                ]
            };

            var s2 = new ThiOnlineSubject
            {
                SubjectCode = "CSKH-2026",
                SubjectName = "Nghiệp vụ Chăm sóc Khách hàng & Xử lý Khiếu nại (HCC)",
                Category = "CSKH",
                DurationMinutes = 25,
                PassScore = 75m,
                MaxScore = 100m,
                CertificateCode = "CC-CSKH-2026",
                Description = "Sát hạch nghiệp vụ phản hồi cuộc gọi, xử lý khiếu nại cấp 1/2 và kích hoạt thành viên Hyundai Membership.",
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Questions =
                [
                    new() { SubjectCode = "CSKH-2026", QuestionCode = "CSKH-Q01", QuestionText = "Trong đặc tả CSKH.01, trường dữ liệu RAgencyId biểu thị thông tin gì?", OptionA = "Mã đại lý tiếp nhận khiếu nại", OptionB = "Mã đại lý giải quyết khiếu nại", OptionC = "Mã lý do cấp 2", OptionD = "Mã khách hàng", CorrectOption = "A", Points = 25m, Difficulty = "Trung bình" },
                    new() { SubjectCode = "CSKH-2026", QuestionCode = "CSKH-Q02", QuestionText = "Thời điểm nào cần gọi kiểm chứng bán lẻ (CSKH.09) đối với giao dịch xe mới?", OptionA = "Trước khi sản xuất xe", OptionB = "Ngay sau khi đại lý giao xe và ghi nhận Deal bán lẻ", OptionC = "Sau 2 năm hết bảo hành", OptionD = "Khi nhập khẩu cảng", CorrectOption = "B", Points = 25m, Difficulty = "Cơ bản" },
                    new() { SubjectCode = "CSKH-2026", QuestionCode = "CSKH-Q03", QuestionText = "Các hạng thẻ hội viên chuẩn trong F_Member_Transactions gồm những hạng nào?", OptionA = "Đồng, Chì", OptionB = "Bạc, Vàng, Bạch kim", OptionC = "Cơ bản, Nâng cao", OptionD = "VIP 1, VIP 2", CorrectOption = "B", Points = 25m, Difficulty = "Cơ bản" },
                    new() { SubjectCode = "CSKH-2026", QuestionCode = "CSKH-Q04", QuestionText = "Khiếu nại dịch vụ cần gắn đủ tối thiểu bao nhiêu cấp mã nguyên nhân (D_Reason)?", OptionA = "1 cấp", OptionB = "2 cấp (ReasonL1 & ReasonL2)", OptionC = "4 cấp", OptionD = "Không cần phân loại", CorrectOption = "B", Points = 25m, Difficulty = "Trung bình" }
                ]
            };

            var s3 = new ThiOnlineSubject
            {
                SubjectCode = "DMS-OPS",
                SubjectName = "Vận hành Chuỗi nghiệp vụ DMS Sales (SOR -> BL -> LXX -> VAT)",
                Category = "Quy trình DMS",
                DurationMinutes = 30,
                PassScore = 80m,
                MaxScore = 100m,
                CertificateCode = "CC-DMS-2026",
                Description = "Kiểm tra nắm vững luồng liên thông từ Đặt hàng đại lý, MapVIN, Bảo lãnh 3 bên đến Xuất hóa đơn.",
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Questions =
                [
                    new() { SubjectCode = "DMS-OPS", QuestionCode = "DMS-Q01", QuestionText = "Khi duyệt hoàn tất Đơn hàng đại lý (SOR -> FinishHQ), hệ thống tự động sinh dữ liệu nào?", OptionA = "Car_Car kèm hạn thanh toán cọc và bảo lãnh", OptionB = "Hủy bảo lãnh ngân hàng", OptionC = "Xóa số VIN", OptionD = "Chuyển sang Nhóm Xóa", CorrectOption = "A", Points = 25m, Difficulty = "Cơ bản" },
                    new() { SubjectCode = "DMS-OPS", QuestionCode = "DMS-Q02", QuestionText = "Quy trình Hủy bảo lãnh ngân hàng 3 bên (Dms40_DlrCtr_CancelBankMD) đi qua những bước nào?", OptionA = "P -> Finish ngay lập tức", OptionB = "P -> BankApprove (A) -> ApproveHQ (F)", OptionC = "A -> P -> C", OptionD = "Không cần ngân hàng xác nhận", CorrectOption = "B", Points = 25m, Difficulty = "Trung bình" },
                    new() { SubjectCode = "DMS-OPS", QuestionCode = "DMS-Q03", QuestionText = "Điều kiện tối thiểu để xác nhận giao dịch bán lẻ (Dls_Deal) cho xe là gì?", OptionA = "Xe đã được MapVIN và xuất kho giao", OptionB = "Xe chưa sản xuất", OptionC = "Chưa có hợp đồng", OptionD = "Chưa có khách hàng", CorrectOption = "A", Points = 25m, Difficulty = "Cơ bản" },
                    new() { SubjectCode = "DMS-OPS", QuestionCode = "DMS-Q04", QuestionText = "API /api/testscore của cổng tích hợp ThiOnline trả về ký tự nào khi thí sinh chưa nộp bài?", OptionA = "0", OptionB = "NULL", OptionC = "-", OptionD = "N/A", CorrectOption = "C", Points = 25m, Difficulty = "Nâng cao" }
                ]
            };

            db.ThiOnlineSubjects.AddRange(s1, s2, s3);
            await db.SaveChangesAsync();

            // Đồng bộ thí sinh từ MstSalesMen đang seed sẵn
            var sms = await db.MstSalesMen.AsNoTracking().OrderBy(x => x.SMCode).ToListAsync();
            var cands = sms.Select(sm => new ThiOnlineCandidate
            {
                SMCode = sm.SMCode,
                SMHyundaiCode = sm.SMHyundaiCode,
                IdentityCardNo = sm.IdentityCardNo,
                FullName = sm.SMName,
                DateOfBirth = sm.SMDateOfBirth?.ToString("dd/MM/yyyy") ?? "15/05/1995",
                Gender = sm.SMGender == "0" ? "Nữ" : "Nam",
                ProvinceName = sm.ProvinceName ?? "Hà Nội",
                PhoneNo = sm.SMPhoneNo,
                Email = sm.SMEmail,
                DealerCode = sm.DealerCode,
                DealerName = sm.DealerName ?? sm.DealerCode,
                PositionName = sm.SMTypeName ?? sm.SMType,
                ListName = sm.FlagActive == "1" ? (sm.DealerName ?? sm.DealerCode) : "Nhóm Xóa",
                Status = sm.FlagActive,
                LastSyncAction = sm.FlagActive == "1" ? "importstd" : "chliststd",
                LastSyncResult = "SEED_SYNC_OK",
                LastSyncedAt = now,
                SyncedBy = "seed"
            }).ToList();

            if (!cands.Any(x => x.Status == "0"))
            {
                cands.Add(new ThiOnlineCandidate
                {
                    SMCode = "SM-OLD-999",
                    SMHyundaiCode = "HTC-TVBH-999",
                    IdentityCardNo = "001095009999",
                    FullName = "Nguyễn Văn Nghỉ Việc (Mẫu B1)",
                    DateOfBirth = "10/08/1994",
                    Gender = "Nam",
                    ProvinceName = "Hà Nội",
                    PhoneNo = "0909999888",
                    Email = "nghiviec.mau@dealer.vn",
                    DealerCode = "DL001",
                    DealerName = "Hyundai Giải Phóng",
                    PositionName = "Tư vấn bán hàng",
                    ListName = "Nhóm Xóa",
                    Status = "0",
                    LastSyncAction = "chliststd",
                    LastSyncResult = "RULE_B1_NHOM_XOA",
                    LastSyncedAt = now,
                    SyncedBy = "seed"
                });
            }
            db.ThiOnlineCandidates.AddRange(cands);

            db.ThiOnlineExamSessions.AddRange(
                new ThiOnlineExamSession
                {
                    TestGid = "TVBH-2026-12",
                    SubjectCode = "TVBH-2026",
                    SessionName = "Đợt sát hạch Chuẩn TVBH Tháng 12/2026",
                    ExamDate = DateTime.Today.ToString("dd/MM/yyyy"),
                    ShiftNo = "1",
                    RoomCode = "P-CSKH-01",
                    OwnerApiUser = "admin@minidms.com",
                    Status = "OPEN",
                    CreatedDate = now,
                    CreatedBy = "seed"
                },
                new ThiOnlineExamSession
                {
                    TestGid = "CSKH-2026-12",
                    SubjectCode = "CSKH-2026",
                    SessionName = "Đợt sát hạch CSKH & Xử lý khiếu nại Q4/2026",
                    ExamDate = DateTime.Today.ToString("dd/MM/yyyy"),
                    ShiftNo = "2",
                    RoomCode = "P-CSKH-02",
                    OwnerApiUser = "admin@minidms.com",
                    Status = "OPEN",
                    CreatedDate = now,
                    CreatedBy = "seed"
                });

            var firstCand = cands.FirstOrDefault(c => c.Status == "1");
            if (firstCand != null)
            {
                db.ThiOnlineAttempts.Add(new ThiOnlineAttempt
                {
                    TestId = "TID-SEED-001",
                    TestGid = "TVBH-2026-12",
                    SubjectCode = "TVBH-2026",
                    SMCode = firstCand.SMCode,
                    FullName = firstCand.FullName,
                    DealerCode = firstCand.DealerCode,
                    SeatNo = "01",
                    ScoreText = "100",
                    Pscores = "5/5,100/100",
                    NumericScore = 100m,
                    MaxScore = 100m,
                    Status = "PASSED",
                    Passed = true,
                    IssuedCertificateNo = "CERT-OL-TVBH-2026-01",
                    StartedAt = now.AddMinutes(-20),
                    SubmittedAt = now.AddMinutes(-5)
                });
            }

            db.ThiOnlineSyncLogs.AddRange(
                new ThiOnlineSyncLog
                {
                    Operation = "/api/createsubj",
                    RuleCode = "iTest_CreateSubj",
                    ResponseStatus = "CREATE_SUCCESS",
                    Message = "Khởi tạo 3 môn thi chuẩn (TVBH-2026, CSKH-2026, DMS-OPS) kèm 13 câu hỏi trắc nghiệm.",
                    TriggeredBy = "seed",
                    SyncedAt = now
                },
                new ThiOnlineSyncLog
                {
                    Operation = "/api/chliststd",
                    RuleCode = "RuleB1_MoveToNhomXoa",
                    SMCode = "SM-OLD-999",
                    IdentityCardNo = "001095009999",
                    DealerCode = "DL001",
                    ResponseStatus = "SUCCESS",
                    Message = "Mẫu Luật B1: Nhân sự nghỉ việc được chuyển tự động về nhóm 'Nhóm Xóa'.",
                    TriggeredBy = "seed",
                    SyncedAt = now
                });

            await db.SaveChangesAsync();
        }
    }
}
