using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public partial class DbSeeder
{
    private static readonly JsonSerializerOptions ReplenishJsonOpts = new(JsonSerializerDefaults.Web);

    private async Task EnsureReplenishmentAndCycleCountSchemaAsync()
    {
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();
        try
        {
            var statements = db.Database.IsNpgsql()
                ? BuildPostgresReplenishmentDdl(TenantContext.DefaultOrgId)
                : BuildSqliteReplenishmentDdl();

            foreach (var sql in statements)
            {
                try
                {
                    await using var cmd = conn.CreateCommand();
                    cmd.CommandText = sql;
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[MiniDMS] DbSeeder.ReplenishmentCycleCount DDL skipped: {ex.Message}");
                }
            }
        }
        finally
        {
            if (shouldClose) await conn.CloseAsync();
        }
    }

    private static string[] BuildSqliteReplenishmentDdl() =>
    [
        """
        CREATE TABLE IF NOT EXISTS "ReorderPolicies" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ReorderPolicies" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "SkuCode" TEXT NOT NULL,
            "SkuName" TEXT NOT NULL,
            "WarehouseId" TEXT NOT NULL,
            "WarehouseName" TEXT NOT NULL,
            "OnHandQty" TEXT NOT NULL DEFAULT 0,
            "OnOrderQty" TEXT NOT NULL DEFAULT 0,
            "ReservedQty" TEXT NOT NULL DEFAULT 0,
            "MinQty" TEXT NOT NULL DEFAULT 0,
            "MaxQty" TEXT NOT NULL DEFAULT 0,
            "SafetyStock" TEXT NOT NULL DEFAULT 0,
            "LeadTimeDays" INTEGER NOT NULL DEFAULT 7,
            "DailyDemandAvg" TEXT NOT NULL DEFAULT 1,
            "UnitCost" TEXT NOT NULL DEFAULT 0,
            "PreferredSupplierId" TEXT NOT NULL,
            "PreferredSupplierName" TEXT NOT NULL,
            "AbcClass" TEXT NOT NULL DEFAULT 'B',
            "IsActive" INTEGER NOT NULL DEFAULT 1,
            "UpdatedAtUtc" TEXT NOT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ReorderPolicies_OrgId_SkuCode_WarehouseId\" ON \"ReorderPolicies\" (\"OrgId\", \"SkuCode\", \"WarehouseId\");",
        """
        CREATE TABLE IF NOT EXISTS "ReplenishmentOrderDrafts" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_ReplenishmentOrderDrafts" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "PoCode" TEXT NOT NULL,
            "PreferredSupplierId" TEXT NOT NULL,
            "PreferredSupplierName" TEXT NOT NULL,
            "WarehouseId" TEXT NOT NULL,
            "WarehouseName" TEXT NOT NULL,
            "Status" TEXT NOT NULL DEFAULT 'Draft',
            "TotalSkus" INTEGER NOT NULL DEFAULT 0,
            "TotalQty" TEXT NOT NULL DEFAULT 0,
            "EstimatedAmount" TEXT NOT NULL DEFAULT 0,
            "LinesJson" TEXT NOT NULL DEFAULT '[]',
            "Note" TEXT NULL,
            "CreatedBy" TEXT NOT NULL DEFAULT '',
            "CreatedAtUtc" TEXT NOT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ReplenishmentOrderDrafts_OrgId_PoCode\" ON \"ReplenishmentOrderDrafts\" (\"OrgId\", \"PoCode\");",
        """
        CREATE TABLE IF NOT EXISTS "CycleCountSessions" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_CycleCountSessions" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "Code" TEXT NOT NULL,
            "AbcClass" TEXT NOT NULL DEFAULT 'A',
            "WarehouseId" TEXT NOT NULL,
            "WarehouseName" TEXT NOT NULL,
            "BlindMode" INTEGER NOT NULL DEFAULT 1,
            "VarianceValue" TEXT NOT NULL DEFAULT 0,
            "Status" TEXT NOT NULL DEFAULT 'Open',
            "CreatedBy" TEXT NOT NULL DEFAULT '',
            "PostedBy" TEXT NULL,
            "Notes" TEXT NULL,
            "CreatedAtUtc" TEXT NOT NULL,
            "PostedAtUtc" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_CycleCountSessions_OrgId_Code\" ON \"CycleCountSessions\" (\"OrgId\", \"Code\");",
        """
        CREATE TABLE IF NOT EXISTS "CycleCountLines" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_CycleCountLines" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "SessionId" INTEGER NOT NULL,
            "SkuCode" TEXT NOT NULL,
            "SkuName" TEXT NOT NULL,
            "BinCode" TEXT NOT NULL,
            "SystemQty" TEXT NOT NULL DEFAULT 0,
            "CountedQty" TEXT NULL,
            "UnitCost" TEXT NOT NULL DEFAULT 0,
            "VarianceQty" TEXT NOT NULL DEFAULT 0,
            "VarianceAmount" TEXT NOT NULL DEFAULT 0,
            "Note" TEXT NULL,
            CONSTRAINT "FK_CycleCountLines_CycleCountSessions_SessionId" FOREIGN KEY ("SessionId") REFERENCES "CycleCountSessions" ("Id") ON DELETE CASCADE
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_CycleCountLines_SessionId_SkuCode\" ON \"CycleCountLines\" (\"SessionId\", \"SkuCode\");",
        """
        CREATE TABLE IF NOT EXISTS "InventoryAuditLogs" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_InventoryAuditLogs" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "EntityType" TEXT NOT NULL,
            "EntityId" INTEGER NOT NULL,
            "EntityCode" TEXT NOT NULL,
            "Action" TEXT NOT NULL,
            "Actor" TEXT NOT NULL,
            "ActorRole" TEXT NOT NULL DEFAULT '',
            "Note" TEXT NOT NULL DEFAULT '',
            "BeforeJson" TEXT NOT NULL DEFAULT '{}',
            "AfterJson" TEXT NOT NULL DEFAULT '{}',
            "CreatedAtUtc" TEXT NOT NULL
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_InventoryAuditLogs_OrgId_EntityType_EntityId\" ON \"InventoryAuditLogs\" (\"OrgId\", \"EntityType\", \"EntityId\");"
    ];

    private static string[] BuildPostgresReplenishmentDdl(Guid defaultOrgId) =>
    [
        "CREATE SCHEMA IF NOT EXISTS minidms;",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ReorderPolicies" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "SkuCode" varchar(80) NOT NULL,
            "SkuName" varchar(250) NOT NULL,
            "WarehouseId" varchar(60) NOT NULL,
            "WarehouseName" varchar(200) NOT NULL,
            "OnHandQty" numeric(18,2) NOT NULL DEFAULT 0,
            "OnOrderQty" numeric(18,2) NOT NULL DEFAULT 0,
            "ReservedQty" numeric(18,2) NOT NULL DEFAULT 0,
            "MinQty" numeric(18,2) NOT NULL DEFAULT 0,
            "MaxQty" numeric(18,2) NOT NULL DEFAULT 0,
            "SafetyStock" numeric(18,2) NOT NULL DEFAULT 0,
            "LeadTimeDays" integer NOT NULL DEFAULT 7,
            "DailyDemandAvg" numeric(18,2) NOT NULL DEFAULT 1,
            "UnitCost" numeric(18,2) NOT NULL DEFAULT 0,
            "PreferredSupplierId" varchar(80) NOT NULL,
            "PreferredSupplierName" varchar(200) NOT NULL,
            "AbcClass" varchar(10) NOT NULL DEFAULT 'B',
            "IsActive" boolean NOT NULL DEFAULT true,
            "UpdatedAtUtc" timestamp NOT NULL DEFAULT now()
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ReorderPolicies_OrgId_SkuCode_WarehouseId\" ON minidms.\"ReorderPolicies\" (\"OrgId\", \"SkuCode\", \"WarehouseId\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."ReplenishmentOrderDrafts" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "PoCode" varchar(80) NOT NULL,
            "PreferredSupplierId" varchar(80) NOT NULL,
            "PreferredSupplierName" varchar(200) NOT NULL,
            "WarehouseId" varchar(60) NOT NULL,
            "WarehouseName" varchar(200) NOT NULL,
            "Status" varchar(30) NOT NULL DEFAULT 'Draft',
            "TotalSkus" integer NOT NULL DEFAULT 0,
            "TotalQty" numeric(18,2) NOT NULL DEFAULT 0,
            "EstimatedAmount" numeric(18,2) NOT NULL DEFAULT 0,
            "LinesJson" text NOT NULL DEFAULT '[]',
            "Note" varchar(500),
            "CreatedBy" varchar(120) NOT NULL DEFAULT '',
            "CreatedAtUtc" timestamp NOT NULL DEFAULT now()
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ReplenishmentOrderDrafts_OrgId_PoCode\" ON minidms.\"ReplenishmentOrderDrafts\" (\"OrgId\", \"PoCode\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."CycleCountSessions" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "Code" varchar(80) NOT NULL,
            "AbcClass" varchar(10) NOT NULL DEFAULT 'A',
            "WarehouseId" varchar(60) NOT NULL,
            "WarehouseName" varchar(200) NOT NULL,
            "BlindMode" boolean NOT NULL DEFAULT true,
            "VarianceValue" numeric(18,2) NOT NULL DEFAULT 0,
            "Status" varchar(30) NOT NULL DEFAULT 'Open',
            "CreatedBy" varchar(120) NOT NULL DEFAULT '',
            "PostedBy" varchar(120),
            "Notes" varchar(500),
            "CreatedAtUtc" timestamp NOT NULL DEFAULT now(),
            "PostedAtUtc" timestamp
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_CycleCountSessions_OrgId_Code\" ON minidms.\"CycleCountSessions\" (\"OrgId\", \"Code\");",
        $"""
        CREATE TABLE IF NOT EXISTS minidms."CycleCountLines" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{defaultOrgId}',
            "SessionId" bigint NOT NULL REFERENCES minidms."CycleCountSessions" ("Id") ON DELETE CASCADE,
            "SkuCode" varchar(80) NOT NULL,
            "SkuName" varchar(250) NOT NULL,
            "BinCode" varchar(40) NOT NULL,
            "SystemQty" numeric(18,2) NOT NULL DEFAULT 0,
            "CountedQty" numeric(18,2),
            "UnitCost" numeric(18,2) NOT NULL DEFAULT 0,
            "VarianceQty" numeric(18,2) NOT NULL DEFAULT 0,
            "VarianceAmount" numeric(18,2) NOT NULL DEFAULT 0,
            "Note" varchar(400)
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_CycleCountLines_SessionId_SkuCode\" ON minidms.\"CycleCountLines\" (\"SessionId\", \"SkuCode\");",
        $$"""
        CREATE TABLE IF NOT EXISTS minidms."InventoryAuditLogs" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '{{defaultOrgId}}',
            "EntityType" varchar(60) NOT NULL,
            "EntityId" bigint NOT NULL,
            "EntityCode" varchar(80) NOT NULL,
            "Action" varchar(120) NOT NULL,
            "Actor" varchar(120) NOT NULL,
            "ActorRole" varchar(80) NOT NULL DEFAULT '',
            "Note" varchar(500) NOT NULL DEFAULT '',
            "BeforeJson" text NOT NULL DEFAULT '{}',
            "AfterJson" text NOT NULL DEFAULT '{}',
            "CreatedAtUtc" timestamp NOT NULL DEFAULT now()
        );
        """,
        "CREATE INDEX IF NOT EXISTS \"IX_InventoryAuditLogs_OrgId_EntityType_EntityId\" ON minidms.\"InventoryAuditLogs\" (\"OrgId\", \"EntityType\", \"EntityId\");"
    ];

    private async Task SeedReplenishmentAndCycleCountAsync()
    {
        if (DemoSeedDisabled) return;

        var now = DateTime.UtcNow;
        if (!await db.ReorderPolicies.IgnoreQueryFilters().AnyAsync(x => x.OrgId == TenantContext.DefaultOrgId))
        {
            var policies = new List<ReorderPolicy>
            {
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-LOC-DAU-001",
                    SkuName = "Lọc dầu động cơ chính hãng Hyundai/Kia",
                    WarehouseId = "KHO-HN-01",
                    WarehouseName = "Kho Trung tâm Hà Nội",
                    OnHandQty = 6m,
                    OnOrderQty = 0m,
                    ReservedQty = 2m,
                    MinQty = 15m,
                    MaxQty = 60m,
                    SafetyStock = 8m,
                    LeadTimeDays = 5,
                    DailyDemandAvg = 2.5m,
                    UnitCost = 95_000m,
                    PreferredSupplierId = "SUP-HTMV",
                    PreferredSupplierName = "HTMV Spare Parts Logistics",
                    AbcClass = "A",
                    IsActive = true,
                    UpdatedAtUtc = now.AddHours(-6)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-MA-PHANH-002",
                    SkuName = "Má phanh trước Tucson / SantaFe (Bộ)",
                    WarehouseId = "KHO-HN-01",
                    WarehouseName = "Kho Trung tâm Hà Nội",
                    OnHandQty = 8m,
                    OnOrderQty = 4m,
                    ReservedQty = 3m,
                    MinQty = 20m,
                    MaxQty = 80m,
                    SafetyStock = 10m,
                    LeadTimeDays = 7,
                    DailyDemandAvg = 2.0m,
                    UnitCost = 1_450_000m,
                    PreferredSupplierId = "SUP-BOSCH",
                    PreferredSupplierName = "Bosch Automotive Việt Nam",
                    AbcClass = "A",
                    IsActive = true,
                    UpdatedAtUtc = now.AddHours(-5)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-AC-QUY-003",
                    SkuName = "Ắc quy AGM 12V-70Ah Start-Stop",
                    WarehouseId = "KHO-HN-01",
                    WarehouseName = "Kho Trung tâm Hà Nội",
                    OnHandQty = 5m,
                    OnOrderQty = 0m,
                    ReservedQty = 1m,
                    MinQty = 12m,
                    MaxQty = 40m,
                    SafetyStock = 6m,
                    LeadTimeDays = 4,
                    DailyDemandAvg = 1.5m,
                    UnitCost = 2_850_000m,
                    PreferredSupplierId = "SUP-BOSCH",
                    PreferredSupplierName = "Bosch Automotive Việt Nam",
                    AbcClass = "A",
                    IsActive = true,
                    UpdatedAtUtc = now.AddHours(-4)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-DAU-NHOT-004",
                    SkuName = "Dầu nhớt tổng hợp 5W-30 (Can 4L)",
                    WarehouseId = "KHO-HN-01",
                    WarehouseName = "Kho Trung tâm Hà Nội",
                    OnHandQty = 18m,
                    OnOrderQty = 0m,
                    ReservedQty = 6m,
                    MinQty = 30m,
                    MaxQty = 120m,
                    SafetyStock = 15m,
                    LeadTimeDays = 3,
                    DailyDemandAvg = 4.0m,
                    UnitCost = 620_000m,
                    PreferredSupplierId = "SUP-HTMV",
                    PreferredSupplierName = "HTMV Spare Parts Logistics",
                    AbcClass = "A",
                    IsActive = true,
                    UpdatedAtUtc = now.AddHours(-3)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-BUGI-005",
                    SkuName = "Bugi Iridium tiêu chuẩn Euro 5 (Bộ 4)",
                    WarehouseId = "KHO-HCM-01",
                    WarehouseName = "Kho Phân phối TP.HCM",
                    OnHandQty = 10m,
                    OnOrderQty = 5m,
                    ReservedQty = 3m,
                    MinQty = 25m,
                    MaxQty = 90m,
                    SafetyStock = 12m,
                    LeadTimeDays = 6,
                    DailyDemandAvg = 2.2m,
                    UnitCost = 840_000m,
                    PreferredSupplierId = "SUP-DENSO",
                    PreferredSupplierName = "Denso Parts & Thermal VN",
                    AbcClass = "B",
                    IsActive = true,
                    UpdatedAtUtc = now.AddHours(-2)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-LOC-GIO-006",
                    SkuName = "Lọc gió điều hòa than hoạt tính",
                    WarehouseId = "KHO-HCM-01",
                    WarehouseName = "Kho Phân phối TP.HCM",
                    OnHandQty = 14m,
                    OnOrderQty = 0m,
                    ReservedQty = 2m,
                    MinQty = 28m,
                    MaxQty = 100m,
                    SafetyStock = 10m,
                    LeadTimeDays = 5,
                    DailyDemandAvg = 3.0m,
                    UnitCost = 240_000m,
                    PreferredSupplierId = "SUP-DENSO",
                    PreferredSupplierName = "Denso Parts & Thermal VN",
                    AbcClass = "B",
                    IsActive = true,
                    UpdatedAtUtc = now.AddHours(-2)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-GAT-MUA-007",
                    SkuName = "Cần gạt mưa AeroTwin 26\"/16\" (Cặp)",
                    WarehouseId = "KHO-HN-01",
                    WarehouseName = "Kho Trung tâm Hà Nội",
                    OnHandQty = 45m,
                    OnOrderQty = 0m,
                    ReservedQty = 5m,
                    MinQty = 20m,
                    MaxQty = 80m,
                    SafetyStock = 10m,
                    LeadTimeDays = 4,
                    DailyDemandAvg = 2.0m,
                    UnitCost = 480_000m,
                    PreferredSupplierId = "SUP-BOSCH",
                    PreferredSupplierName = "Bosch Automotive Việt Nam",
                    AbcClass = "B",
                    IsActive = true,
                    UpdatedAtUtc = now.AddDays(-1)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-NUOC-MAT-008",
                    SkuName = "Nước làm mát động cơ LLC (Can 5L)",
                    WarehouseId = "KHO-HCM-01",
                    WarehouseName = "Kho Phân phối TP.HCM",
                    OnHandQty = 52m,
                    OnOrderQty = 0m,
                    ReservedQty = 4m,
                    MinQty = 25m,
                    MaxQty = 90m,
                    SafetyStock = 12m,
                    LeadTimeDays = 3,
                    DailyDemandAvg = 2.5m,
                    UnitCost = 310_000m,
                    PreferredSupplierId = "SUP-HTMV",
                    PreferredSupplierName = "HTMV Spare Parts Logistics",
                    AbcClass = "C",
                    IsActive = true,
                    UpdatedAtUtc = now.AddDays(-1)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PK-THAM-SAN-001",
                    SkuName = "Thảm lót sàn TPE đúc khuôn 3D",
                    WarehouseId = "KHO-HN-01",
                    WarehouseName = "Kho Trung tâm Hà Nội",
                    OnHandQty = 36m,
                    OnOrderQty = 0m,
                    ReservedQty = 2m,
                    MinQty = 15m,
                    MaxQty = 60m,
                    SafetyStock = 8m,
                    LeadTimeDays = 5,
                    DailyDemandAvg = 1.5m,
                    UnitCost = 1_150_000m,
                    PreferredSupplierId = "SUP-HTMV",
                    PreferredSupplierName = "HTMV Spare Parts Logistics",
                    AbcClass = "C",
                    IsActive = true,
                    UpdatedAtUtc = now.AddDays(-2)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SkuCode = "PT-CAM-BIEN-010",
                    SkuName = "Cảm biến áp suất lốp TPMS chính hãng",
                    WarehouseId = "KHO-HCM-01",
                    WarehouseName = "Kho Phân phối TP.HCM",
                    OnHandQty = 28m,
                    OnOrderQty = 10m,
                    ReservedQty = 4m,
                    MinQty = 18m,
                    MaxQty = 60m,
                    SafetyStock = 8m,
                    LeadTimeDays = 7,
                    DailyDemandAvg = 1.2m,
                    UnitCost = 920_000m,
                    PreferredSupplierId = "SUP-DENSO",
                    PreferredSupplierName = "Denso Parts & Thermal VN",
                    AbcClass = "A",
                    IsActive = true,
                    UpdatedAtUtc = now.AddDays(-2)
                }
            };

            db.ReorderPolicies.AddRange(policies);
            await db.SaveChangesAsync();
        }

        if (!await db.CycleCountSessions.IgnoreQueryFilters().AnyAsync(x => x.OrgId == TenantContext.DefaultOrgId))
        {
            var activeSession = new CycleCountSession
            {
                OrgId = TenantContext.DefaultOrgId,
                Code = "CC-2026-1201",
                AbcClass = "A",
                WarehouseId = "KHO-HN-01",
                WarehouseName = "Kho Trung tâm Hà Nội",
                BlindMode = true,
                VarianceValue = 0m,
                Status = "Open",
                CreatedBy = "warehouse@minidms.com",
                Notes = "Kiểm kê chu kỳ định kỳ nhóm A (chế độ mù Blind Mode) tại Kho Trung tâm Hà Nội.",
                CreatedAtUtc = now.AddHours(-3),
                Lines =
                [
                    new CycleCountLine
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        SkuCode = "PT-LOC-DAU-001",
                        SkuName = "Lọc dầu động cơ chính hãng Hyundai/Kia",
                        BinCode = "A1-01",
                        SystemQty = 6m,
                        CountedQty = null,
                        UnitCost = 95_000m,
                        VarianceQty = 0m,
                        VarianceAmount = 0m
                    },
                    new CycleCountLine
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        SkuCode = "PT-MA-PHANH-002",
                        SkuName = "Má phanh trước Tucson / SantaFe (Bộ)",
                        BinCode = "A1-02",
                        SystemQty = 8m,
                        CountedQty = null,
                        UnitCost = 1_450_000m,
                        VarianceQty = 0m,
                        VarianceAmount = 0m
                    },
                    new CycleCountLine
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        SkuCode = "PT-AC-QUY-003",
                        SkuName = "Ắc quy AGM 12V-70Ah Start-Stop",
                        BinCode = "A1-04",
                        SystemQty = 5m,
                        CountedQty = null,
                        UnitCost = 2_850_000m,
                        VarianceQty = 0m,
                        VarianceAmount = 0m
                    },
                    new CycleCountLine
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        SkuCode = "PT-DAU-NHOT-004",
                        SkuName = "Dầu nhớt tổng hợp 5W-30 (Can 4L)",
                        BinCode = "A2-01",
                        SystemQty = 18m,
                        CountedQty = null,
                        UnitCost = 620_000m,
                        VarianceQty = 0m,
                        VarianceAmount = 0m
                    }
                ]
            };

            var postedSession = new CycleCountSession
            {
                OrgId = TenantContext.DefaultOrgId,
                Code = "CC-2026-1128",
                AbcClass = "B",
                WarehouseId = "KHO-HCM-01",
                WarehouseName = "Kho Phân phối TP.HCM",
                BlindMode = false,
                VarianceValue = -1_080_000m,
                Status = "Posted",
                CreatedBy = "warehouse@minidms.com",
                PostedBy = "admin@minidms.com",
                Notes = "Kiểm kê nhóm B tháng 11 — đã hạch toán điều chỉnh tồn kho.",
                CreatedAtUtc = now.AddDays(-3),
                PostedAtUtc = now.AddDays(-2),
                Lines =
                [
                    new CycleCountLine
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        SkuCode = "PT-BUGI-005",
                        SkuName = "Bugi Iridium tiêu chuẩn Euro 5 (Bộ 4)",
                        BinCode = "B1-03",
                        SystemQty = 11m,
                        CountedQty = 10m,
                        UnitCost = 840_000m,
                        VarianceQty = -1m,
                        VarianceAmount = -840_000m,
                        Note = "Thiếu 1 bộ tại kệ B1-03"
                    },
                    new CycleCountLine
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        SkuCode = "PT-LOC-GIO-006",
                        SkuName = "Lọc gió điều hòa than hoạt tính",
                        BinCode = "B1-07",
                        SystemQty = 15m,
                        CountedQty = 14m,
                        UnitCost = 240_000m,
                        VarianceQty = -1m,
                        VarianceAmount = -240_000m,
                        Note = "Hỏng bao bì 1 hộp"
                    }
                ]
            };

            db.CycleCountSessions.AddRange(activeSession, postedSession);
            await db.SaveChangesAsync();

            db.InventoryAuditLogs.AddRange(
                new InventoryAuditLog
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EntityType = "CycleCountSession",
                    EntityId = activeSession.Id,
                    EntityCode = activeSession.Code,
                    Action = "Khởi tạo phiên kiểm kê mù (Blind)",
                    Actor = "warehouse@minidms.com",
                    ActorRole = "Warehouse",
                    Note = "Khóa hiển thị tồn hệ thống cho 4 SKU nhóm A tại Kho Trung tâm Hà Nội.",
                    BeforeJson = JsonSerializer.Serialize(new { status = "Draft", lineCount = 0 }, ReplenishJsonOpts),
                    AfterJson = JsonSerializer.Serialize(new { status = "Open", blindMode = true, abcClass = "A", lineCount = 4 }, ReplenishJsonOpts),
                    CreatedAtUtc = now.AddHours(-3)
                },
                new InventoryAuditLog
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EntityType = "CycleCountSession",
                    EntityId = postedSession.Id,
                    EntityCode = postedSession.Code,
                    Action = "Ghi nhận số lượng kiểm đếm",
                    Actor = "warehouse@minidms.com",
                    ActorRole = "Warehouse",
                    Note = "Hoàn tất kiểm đếm thực tế 2 SKU nhóm B.",
                    BeforeJson = JsonSerializer.Serialize(new { status = "Open", varianceValue = 0m, countedLines = 0 }, ReplenishJsonOpts),
                    AfterJson = JsonSerializer.Serialize(new { status = "Submitted", varianceValue = -1_080_000m, countedLines = 2 }, ReplenishJsonOpts),
                    CreatedAtUtc = now.AddDays(-2).AddHours(-2)
                },
                new InventoryAuditLog
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EntityType = "CycleCountSession",
                    EntityId = postedSession.Id,
                    EntityCode = postedSession.Code,
                    Action = "Hạch toán chênh lệch vào sổ kho",
                    Actor = "admin@minidms.com",
                    ActorRole = "Admin",
                    Note = "Duyệt đối soát và điều chỉnh tồn kho thực tế.",
                    BeforeJson = JsonSerializer.Serialize(new { status = "Submitted", varianceValue = -1_080_000m, postedAtUtc = (string?)null }, ReplenishJsonOpts),
                    AfterJson = JsonSerializer.Serialize(new { status = "Posted", varianceValue = -1_080_000m, postedAtUtc = now.AddDays(-2).ToString("O") }, ReplenishJsonOpts),
                    CreatedAtUtc = now.AddDays(-2)
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
