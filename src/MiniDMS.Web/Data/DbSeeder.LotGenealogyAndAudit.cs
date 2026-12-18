using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public partial class DbSeeder
{
    private static readonly JsonSerializerOptions TraceAuditJsonOpts = new(JsonSerializerDefaults.Web);

    private async Task EnsureLotGenealogyAndAuditSchemaAsync()
    {
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();
        try
        {
            var statements = db.Database.IsNpgsql()
                ? BuildPostgresLotGenealogyAndAuditDdl()
                : BuildSqliteLotGenealogyAndAuditDdl();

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
                    Console.Error.WriteLine($"[MiniDMS] DbSeeder.LotGenealogyAndAudit DDL skipped: {ex.Message}");
                }
            }
        }
        finally
        {
            if (shouldClose) await conn.CloseAsync();
        }
    }

    private static string[] BuildSqliteLotGenealogyAndAuditDdl() =>
    [
        """
        CREATE TABLE IF NOT EXISTS "LotGenealogyEdges" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_LotGenealogyEdges" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "EdgeCode" TEXT NOT NULL,
            "FromNodeCode" TEXT NOT NULL,
            "FromNodeName" TEXT NOT NULL,
            "FromNodeType" TEXT NOT NULL,
            "ToNodeCode" TEXT NOT NULL,
            "ToNodeName" TEXT NOT NULL,
            "ToNodeType" TEXT NOT NULL,
            "RelationType" TEXT NOT NULL,
            "LotCode" TEXT NOT NULL,
            "SerialOrVin" TEXT NULL,
            "SkuOrModelCode" TEXT NOT NULL DEFAULT '',
            "SkuOrModelName" TEXT NOT NULL DEFAULT '',
            "LocationCode" TEXT NOT NULL DEFAULT '',
            "LocationName" TEXT NOT NULL DEFAULT '',
            "Quantity" TEXT NOT NULL DEFAULT 1,
            "Unit" TEXT NOT NULL DEFAULT 'Cái',
            "DocumentCode" TEXT NOT NULL DEFAULT '',
            "IsQuarantined" INTEGER NOT NULL DEFAULT 0,
            "QuarantineCampaignId" INTEGER NULL,
            "QuarantinedAtUtc" TEXT NULL,
            "MovedAtUtc" TEXT NOT NULL,
            "MetadataJson" TEXT NOT NULL DEFAULT '{}'
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_EdgeCode\" ON \"LotGenealogyEdges\" (\"OrgId\", \"EdgeCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_FromNodeCode\" ON \"LotGenealogyEdges\" (\"OrgId\", \"FromNodeCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_ToNodeCode\" ON \"LotGenealogyEdges\" (\"OrgId\", \"ToNodeCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_LotCode\" ON \"LotGenealogyEdges\" (\"OrgId\", \"LotCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_SerialOrVin\" ON \"LotGenealogyEdges\" (\"OrgId\", \"SerialOrVin\");",
        """
        CREATE TABLE IF NOT EXISTS "RecallCampaigns" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_RecallCampaigns" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "CampaignCode" TEXT NOT NULL,
            "Title" TEXT NOT NULL,
            "TargetLotOrSerial" TEXT NOT NULL,
            "RootLotCode" TEXT NOT NULL,
            "Severity" TEXT NOT NULL DEFAULT 'High',
            "Status" TEXT NOT NULL DEFAULT 'Simulated',
            "Reason" TEXT NOT NULL DEFAULT '',
            "AffectedNodesCount" INTEGER NOT NULL DEFAULT 0,
            "AffectedEdgesCount" INTEGER NOT NULL DEFAULT 0,
            "AffectedQty" TEXT NOT NULL DEFAULT 0,
            "AffectedDealersCount" INTEGER NOT NULL DEFAULT 0,
            "AffectedConsumersCount" INTEGER NOT NULL DEFAULT 0,
            "QuarantinedEdgesCount" INTEGER NOT NULL DEFAULT 0,
            "BlastRadiusJson" TEXT NOT NULL DEFAULT '{}',
            "AffectedNodeCodesJson" TEXT NOT NULL DEFAULT '[]',
            "SimulatedBy" TEXT NOT NULL DEFAULT '',
            "QuarantinedBy" TEXT NULL,
            "QuarantineNote" TEXT NULL,
            "SimulatedAtUtc" TEXT NOT NULL,
            "QuarantinedAtUtc" TEXT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RecallCampaigns_OrgId_CampaignCode\" ON \"RecallCampaigns\" (\"OrgId\", \"CampaignCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_RecallCampaigns_OrgId_TargetLotOrSerial\" ON \"RecallCampaigns\" (\"OrgId\", \"TargetLotOrSerial\");",
        """
        CREATE TABLE IF NOT EXISTS "EntityAuditLogs" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_EntityAuditLogs" PRIMARY KEY AUTOINCREMENT,
            "OrgId" TEXT NOT NULL,
            "EntryCode" TEXT NOT NULL,
            "EntityType" TEXT NOT NULL,
            "EntityId" TEXT NOT NULL,
            "EntityCode" TEXT NOT NULL,
            "EntityTitle" TEXT NOT NULL DEFAULT '',
            "Action" TEXT NOT NULL,
            "Actor" TEXT NOT NULL,
            "ActorRole" TEXT NOT NULL DEFAULT '',
            "SourceModule" TEXT NOT NULL DEFAULT '',
            "Note" TEXT NOT NULL DEFAULT '',
            "BeforeJson" TEXT NOT NULL DEFAULT '{}',
            "AfterJson" TEXT NOT NULL DEFAULT '{}',
            "FieldChangesJson" TEXT NOT NULL DEFAULT '[]',
            "ChangedFieldsCount" INTEGER NOT NULL DEFAULT 0,
            "Restorable" INTEGER NOT NULL DEFAULT 1,
            "CreatedAtUtc" TEXT NOT NULL
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_EntityAuditLogs_OrgId_EntryCode\" ON \"EntityAuditLogs\" (\"OrgId\", \"EntryCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_EntityAuditLogs_OrgId_EntityType_EntityId\" ON \"EntityAuditLogs\" (\"OrgId\", \"EntityType\", \"EntityId\");",
        "CREATE INDEX IF NOT EXISTS \"IX_EntityAuditLogs_OrgId_CreatedAtUtc\" ON \"EntityAuditLogs\" (\"OrgId\", \"CreatedAtUtc\");"
    ];

    private static string[] BuildPostgresLotGenealogyAndAuditDdl() =>
    [
        "CREATE SCHEMA IF NOT EXISTS minidms;",
        """
        CREATE TABLE IF NOT EXISTS minidms."LotGenealogyEdges" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '44444444-4444-4444-4444-444444444444',
            "EdgeCode" varchar(80) NOT NULL,
            "FromNodeCode" varchar(100) NOT NULL,
            "FromNodeName" varchar(220) NOT NULL,
            "FromNodeType" varchar(40) NOT NULL DEFAULT 'HQ_BATCH',
            "ToNodeCode" varchar(100) NOT NULL,
            "ToNodeName" varchar(220) NOT NULL,
            "ToNodeType" varchar(40) NOT NULL DEFAULT 'WAREHOUSE_LOT',
            "RelationType" varchar(60) NOT NULL DEFAULT 'TRANSFERRED',
            "LotCode" varchar(100) NOT NULL,
            "SerialOrVin" varchar(100),
            "SkuOrModelCode" varchar(80) NOT NULL DEFAULT '',
            "SkuOrModelName" varchar(220) NOT NULL DEFAULT '',
            "LocationCode" varchar(80) NOT NULL DEFAULT '',
            "LocationName" varchar(200) NOT NULL DEFAULT '',
            "Quantity" numeric(18,2) NOT NULL DEFAULT 1,
            "Unit" varchar(30) NOT NULL DEFAULT 'Cái',
            "DocumentCode" varchar(100) NOT NULL DEFAULT '',
            "IsQuarantined" boolean NOT NULL DEFAULT false,
            "QuarantineCampaignId" bigint,
            "QuarantinedAtUtc" timestamp,
            "MovedAtUtc" timestamp NOT NULL DEFAULT now(),
            "MetadataJson" text NOT NULL DEFAULT '{}'
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_EdgeCode\" ON minidms.\"LotGenealogyEdges\" (\"OrgId\", \"EdgeCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_FromNodeCode\" ON minidms.\"LotGenealogyEdges\" (\"OrgId\", \"FromNodeCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_ToNodeCode\" ON minidms.\"LotGenealogyEdges\" (\"OrgId\", \"ToNodeCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_LotCode\" ON minidms.\"LotGenealogyEdges\" (\"OrgId\", \"LotCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_LotGenealogyEdges_OrgId_SerialOrVin\" ON minidms.\"LotGenealogyEdges\" (\"OrgId\", \"SerialOrVin\");",
        """
        CREATE TABLE IF NOT EXISTS minidms."RecallCampaigns" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '44444444-4444-4444-4444-444444444444',
            "CampaignCode" varchar(80) NOT NULL,
            "Title" varchar(240) NOT NULL,
            "TargetLotOrSerial" varchar(100) NOT NULL,
            "RootLotCode" varchar(100) NOT NULL,
            "Severity" varchar(30) NOT NULL DEFAULT 'High',
            "Status" varchar(30) NOT NULL DEFAULT 'Simulated',
            "Reason" varchar(500) NOT NULL DEFAULT '',
            "AffectedNodesCount" integer NOT NULL DEFAULT 0,
            "AffectedEdgesCount" integer NOT NULL DEFAULT 0,
            "AffectedQty" numeric(18,2) NOT NULL DEFAULT 0,
            "AffectedDealersCount" integer NOT NULL DEFAULT 0,
            "AffectedConsumersCount" integer NOT NULL DEFAULT 0,
            "QuarantinedEdgesCount" integer NOT NULL DEFAULT 0,
            "BlastRadiusJson" text NOT NULL DEFAULT '{}',
            "AffectedNodeCodesJson" text NOT NULL DEFAULT '[]',
            "SimulatedBy" varchar(120) NOT NULL DEFAULT '',
            "QuarantinedBy" varchar(120),
            "QuarantineNote" varchar(500),
            "SimulatedAtUtc" timestamp NOT NULL DEFAULT now(),
            "QuarantinedAtUtc" timestamp
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RecallCampaigns_OrgId_CampaignCode\" ON minidms.\"RecallCampaigns\" (\"OrgId\", \"CampaignCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_RecallCampaigns_OrgId_TargetLotOrSerial\" ON minidms.\"RecallCampaigns\" (\"OrgId\", \"TargetLotOrSerial\");",
        """
        CREATE TABLE IF NOT EXISTS minidms."EntityAuditLogs" (
            "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
            "OrgId" uuid NOT NULL DEFAULT '44444444-4444-4444-4444-444444444444',
            "EntryCode" varchar(80) NOT NULL,
            "EntityType" varchar(80) NOT NULL,
            "EntityId" varchar(100) NOT NULL,
            "EntityCode" varchar(100) NOT NULL,
            "EntityTitle" varchar(240) NOT NULL DEFAULT '',
            "Action" varchar(80) NOT NULL,
            "Actor" varchar(120) NOT NULL,
            "ActorRole" varchar(100) NOT NULL DEFAULT '',
            "SourceModule" varchar(80) NOT NULL DEFAULT '',
            "Note" varchar(500) NOT NULL DEFAULT '',
            "BeforeJson" text NOT NULL DEFAULT '{}',
            "AfterJson" text NOT NULL DEFAULT '{}',
            "FieldChangesJson" text NOT NULL DEFAULT '[]',
            "ChangedFieldsCount" integer NOT NULL DEFAULT 0,
            "Restorable" boolean NOT NULL DEFAULT true,
            "CreatedAtUtc" timestamp NOT NULL DEFAULT now()
        );
        """,
        "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_EntityAuditLogs_OrgId_EntryCode\" ON minidms.\"EntityAuditLogs\" (\"OrgId\", \"EntryCode\");",
        "CREATE INDEX IF NOT EXISTS \"IX_EntityAuditLogs_OrgId_EntityType_EntityId\" ON minidms.\"EntityAuditLogs\" (\"OrgId\", \"EntityType\", \"EntityId\");",
        "CREATE INDEX IF NOT EXISTS \"IX_EntityAuditLogs_OrgId_CreatedAtUtc\" ON minidms.\"EntityAuditLogs\" (\"OrgId\", \"CreatedAtUtc\");"
    ];

    private async Task SeedLotGenealogyAndAuditAsync()
    {
        if (DemoSeedDisabled) return;

        var now = DateTime.UtcNow;

        if (!await db.RecallCampaigns.IgnoreQueryFilters().AnyAsync(x => x.OrgId == TenantContext.DefaultOrgId))
        {
            var c1 = new RecallCampaign
            {
                OrgId = TenantContext.DefaultOrgId,
                CampaignCode = "RCL-2026-0001",
                Title = "Kiểm tra lô Má phanh trước Tucson / Santa Fe",
                TargetLotOrSerial = "LOT-HQ-2026-BRAKE-09",
                RootLotCode = "LOT-HQ-2026-BRAKE-09",
                Severity = "High",
                Status = "Simulated",
                Reason = "Cảnh báo kiểm tra độ dày lớp ma sát từ nhà máy cung ứng lô 09/2026.",
                AffectedNodesCount = 7,
                AffectedEdgesCount = 6,
                AffectedQty = 120m,
                AffectedDealersCount = 2,
                AffectedConsumersCount = 1,
                QuarantinedEdgesCount = 0,
                BlastRadiusJson = JsonSerializer.Serialize(new
                {
                    totalNodes = 7,
                    totalEdges = 6,
                    affectedQty = 120m,
                    hqBatchesCount = 1,
                    warehouseLotsCount = 1,
                    distributorDeliveriesCount = 1,
                    dealerInventoriesCount = 2,
                    retailConsumersCount = 1,
                    quarantinedNodesCount = 0,
                    quarantinedEdgesCount = 0,
                    affectedDealers = new[] { "DL001 · Xưởng Dịch vụ Hyundai Giải Phóng", "DL002 · Xưởng Dịch vụ Hyundai Cầu Diễn" },
                    affectedConsumers = new[] { "CONS-SRV-HN-9901 · Vũ Đình Khang (RO-2026-441)" },
                    affectedWarehouses = new[] { "KHO-HN-01 · Kho Trung tâm Hà Nội" }
                }, TraceAuditJsonOpts),
                AffectedNodeCodesJson = JsonSerializer.Serialize(new[]
                {
                    "HQ-BATCH-BRK26-09",
                    "WH-LOT-HN-BRK09",
                    "DIST-DLV-MB-BRK09",
                    "DLR-INV-DL001-BRK09",
                    "DLR-INV-DL002-BRK09",
                    "CONS-SRV-HN-9901"
                }, TraceAuditJsonOpts),
                SimulatedBy = "warehouse@minidms.com",
                SimulatedAtUtc = now.AddHours(-6)
            };

            var c2 = new RecallCampaign
            {
                OrgId = TenantContext.DefaultOrgId,
                CampaignCode = "RCL-2026-0002",
                Title = "Cách ly khẩn cấp lô cảm biến ABS Santa Fe 2.2D",
                TargetLotOrSerial = "LOT-HQ-2026-STF-03",
                RootLotCode = "LOT-HQ-2026-STF-03",
                Severity = "Critical",
                Status = "Quarantined",
                Reason = "Phát hiện sai số hiệu chuẩn cảm biến ABS trong lô xuất xưởng STF-03.",
                AffectedNodesCount = 5,
                AffectedEdgesCount = 4,
                AffectedQty = 6m,
                AffectedDealersCount = 1,
                AffectedConsumersCount = 1,
                QuarantinedEdgesCount = 4,
                BlastRadiusJson = JsonSerializer.Serialize(new
                {
                    totalNodes = 5,
                    totalEdges = 4,
                    affectedQty = 6m,
                    hqBatchesCount = 1,
                    warehouseLotsCount = 1,
                    distributorDeliveriesCount = 1,
                    dealerInventoriesCount = 1,
                    retailConsumersCount = 1,
                    quarantinedNodesCount = 5,
                    quarantinedEdgesCount = 4,
                    affectedDealers = new[] { "DL003 · Đại lý Hyundai Gia Định" },
                    affectedConsumers = new[] { "CONS-CUS-HCM-8901 · Đỗ Minh Trí" },
                    affectedWarehouses = new[] { "KHO-HCM-01 · Kho Phân phối TP.HCM" }
                }, TraceAuditJsonOpts),
                AffectedNodeCodesJson = JsonSerializer.Serialize(new[]
                {
                    "HQ-BATCH-STF26-03",
                    "WH-LOT-HCM-STF03",
                    "DIST-DLV-MN-STF03",
                    "DLR-INV-DL003-STF03",
                    "CONS-CUS-HCM-8901"
                }, TraceAuditJsonOpts),
                SimulatedBy = "admin@minidms.com",
                QuarantinedBy = "admin@minidms.com",
                QuarantineNote = "Đã khóa toàn bộ 4 tuyến phân phối và chặn xuất bán lô STF-03.",
                SimulatedAtUtc = now.AddDays(-1).AddHours(-2),
                QuarantinedAtUtc = now.AddDays(-1)
            };

            db.RecallCampaigns.AddRange(c1, c2);
            await db.SaveChangesAsync();
        }

        if (!await db.LotGenealogyEdges.IgnoreQueryFilters().AnyAsync(x => x.OrgId == TenantContext.DefaultOrgId))
        {
            var stfCampaignId = await db.RecallCampaigns.IgnoreQueryFilters()
                .Where(c => c.OrgId == TenantContext.DefaultOrgId && c.CampaignCode == "RCL-2026-0002")
                .Select(c => (long?)c.Id)
                .FirstOrDefaultAsync();

            var edges = new List<LotGenealogyEdge>
            {
                // Chain 1: LOT-HQ-2026-TUC-01 (5-tier HQ Batch -> Warehouse Lot -> Distributor Delivery -> Dealer Inventory -> Retail Consumer)
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-01",
                    FromNodeCode = "HQ-BATCH-TUC26-01",
                    FromNodeName = "Lô Nhà máy Tucson 2.0L #01",
                    FromNodeType = "HQ_BATCH",
                    ToNodeCode = "WH-LOT-HN-2601",
                    ToNodeName = "Lô Kho Trung tâm Hà Nội #2601",
                    ToNodeType = "WAREHOUSE_LOT",
                    RelationType = "MANUFACTURED_TO_WAREHOUSE",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001001",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "KHO-HN-01",
                    LocationName = "Kho Trung tâm Hà Nội",
                    Quantity = 7m,
                    Unit = "Xe",
                    DocumentCode = "LXX-2026-0101",
                    MovedAtUtc = now.AddDays(-14)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-02",
                    FromNodeCode = "HQ-BATCH-TUC26-01",
                    FromNodeName = "Lô Nhà máy Tucson 2.0L #01",
                    FromNodeType = "HQ_BATCH",
                    ToNodeCode = "WH-LOT-HCM-2602",
                    ToNodeName = "Lô Kho Phân phối TP.HCM #2602",
                    ToNodeType = "WAREHOUSE_LOT",
                    RelationType = "MANUFACTURED_TO_WAREHOUSE",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001005",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "KHO-HCM-01",
                    LocationName = "Kho Phân phối TP.HCM",
                    Quantity = 5m,
                    Unit = "Xe",
                    DocumentCode = "LXX-2026-0102",
                    MovedAtUtc = now.AddDays(-13)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-03",
                    FromNodeCode = "WH-LOT-HN-2601",
                    FromNodeName = "Lô Kho Trung tâm Hà Nội #2601",
                    FromNodeType = "WAREHOUSE_LOT",
                    ToNodeCode = "DIST-DLV-MB-2601",
                    ToNodeName = "Chuyến Điều phối Miền Bắc #MB-041",
                    ToNodeType = "DISTRIBUTOR_DELIVERY",
                    RelationType = "DISPATCHED_TO_DISTRIBUTOR",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001001",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "HUB-MB-01",
                    LocationName = "Trung tâm Điều phối Vận tải Miền Bắc",
                    Quantity = 4m,
                    Unit = "Xe",
                    DocumentCode = "TR-NB-2026-041",
                    MovedAtUtc = now.AddDays(-11)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-04",
                    FromNodeCode = "WH-LOT-HCM-2602",
                    FromNodeName = "Lô Kho Phân phối TP.HCM #2602",
                    FromNodeType = "WAREHOUSE_LOT",
                    ToNodeCode = "DIST-DLV-MN-2602",
                    ToNodeName = "Chuyến Điều phối Miền Nam #MN-042",
                    ToNodeType = "DISTRIBUTOR_DELIVERY",
                    RelationType = "DISPATCHED_TO_DISTRIBUTOR",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001005",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "HUB-MN-01",
                    LocationName = "Trung tâm Điều phối Vận tải Miền Nam",
                    Quantity = 5m,
                    Unit = "Xe",
                    DocumentCode = "TR-NB-2026-042",
                    MovedAtUtc = now.AddDays(-10)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-05",
                    FromNodeCode = "DIST-DLV-MB-2601",
                    FromNodeName = "Chuyến Điều phối Miền Bắc #MB-041",
                    FromNodeType = "DISTRIBUTOR_DELIVERY",
                    ToNodeCode = "DLR-INV-DL001-01",
                    ToNodeName = "Tồn kho Đại lý Hyundai Giải Phóng",
                    ToNodeType = "DEALER_INVENTORY",
                    RelationType = "ALLOCATED_TO_DEALER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001001",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "DL001",
                    LocationName = "Đại lý Hyundai Giải Phóng",
                    Quantity = 2m,
                    Unit = "Xe",
                    DocumentCode = "DO-2026-301",
                    MovedAtUtc = now.AddDays(-8)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-06",
                    FromNodeCode = "DIST-DLV-MB-2601",
                    FromNodeName = "Chuyến Điều phối Miền Bắc #MB-041",
                    FromNodeType = "DISTRIBUTOR_DELIVERY",
                    ToNodeCode = "DLR-INV-DL002-01",
                    ToNodeName = "Tồn kho Đại lý Hyundai Cầu Diễn",
                    ToNodeType = "DEALER_INVENTORY",
                    RelationType = "ALLOCATED_TO_DEALER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001003",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "DL002",
                    LocationName = "Đại lý Hyundai Cầu Diễn",
                    Quantity = 2m,
                    Unit = "Xe",
                    DocumentCode = "DO-2026-302",
                    MovedAtUtc = now.AddDays(-8)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-07",
                    FromNodeCode = "DIST-DLV-MN-2602",
                    FromNodeName = "Chuyến Điều phối Miền Nam #MN-042",
                    FromNodeType = "DISTRIBUTOR_DELIVERY",
                    ToNodeCode = "DLR-INV-DL003-01",
                    ToNodeName = "Tồn kho Đại lý Hyundai Gia Định",
                    ToNodeType = "DEALER_INVENTORY",
                    RelationType = "ALLOCATED_TO_DEALER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001005",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "DL003",
                    LocationName = "Đại lý Hyundai Gia Định",
                    Quantity = 3m,
                    Unit = "Xe",
                    DocumentCode = "DO-2026-305",
                    MovedAtUtc = now.AddDays(-7)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-08",
                    FromNodeCode = "DLR-INV-DL001-01",
                    FromNodeName = "Tồn kho Đại lý Hyundai Giải Phóng",
                    FromNodeType = "DEALER_INVENTORY",
                    ToNodeCode = "CONS-CUS-HN-8801",
                    ToNodeName = "Nguyễn Hoàng Minh (HN)",
                    ToNodeType = "RETAIL_CONSUMER",
                    RelationType = "DELIVERED_TO_CONSUMER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001001",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "CUS-HN-8801",
                    LocationName = "Hà Nội · Bàn giao bán lẻ",
                    Quantity = 1m,
                    Unit = "Xe",
                    DocumentCode = "DEAL-2026-901",
                    MovedAtUtc = now.AddDays(-5)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-09",
                    FromNodeCode = "DLR-INV-DL001-01",
                    FromNodeName = "Tồn kho Đại lý Hyundai Giải Phóng",
                    FromNodeType = "DEALER_INVENTORY",
                    ToNodeCode = "CONS-CUS-HN-8802",
                    ToNodeName = "Trần Thị Thu Hà (HN)",
                    ToNodeType = "RETAIL_CONSUMER",
                    RelationType = "DELIVERED_TO_CONSUMER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001002",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "CUS-HN-8802",
                    LocationName = "Hà Nội · Bàn giao bán lẻ",
                    Quantity = 1m,
                    Unit = "Xe",
                    DocumentCode = "DEAL-2026-902",
                    MovedAtUtc = now.AddDays(-4)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-10",
                    FromNodeCode = "DLR-INV-DL002-01",
                    FromNodeName = "Tồn kho Đại lý Hyundai Cầu Diễn",
                    FromNodeType = "DEALER_INVENTORY",
                    ToNodeCode = "CONS-CUS-HN-8803",
                    ToNodeName = "Phạm Văn Dũng (HN)",
                    ToNodeType = "RETAIL_CONSUMER",
                    RelationType = "DELIVERED_TO_CONSUMER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001003",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "CUS-HN-8803",
                    LocationName = "Hà Nội · Bàn giao bán lẻ",
                    Quantity = 1m,
                    Unit = "Xe",
                    DocumentCode = "DEAL-2026-903",
                    MovedAtUtc = now.AddDays(-3)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-TUC-11",
                    FromNodeCode = "DLR-INV-DL003-01",
                    FromNodeName = "Tồn kho Đại lý Hyundai Gia Định",
                    FromNodeType = "DEALER_INVENTORY",
                    ToNodeCode = "CONS-CUS-HCM-8804",
                    ToNodeName = "Lê Quốc Bảo (TP.HCM)",
                    ToNodeType = "RETAIL_CONSUMER",
                    RelationType = "DELIVERED_TO_CONSUMER",
                    LotCode = "LOT-HQ-2026-TUC-01",
                    SerialOrVin = "RLMH81BA8SN001005",
                    SkuOrModelCode = "XE-TUCSON-001",
                    SkuOrModelName = "Xe Tucson 2.0 Xăng Đặc biệt",
                    LocationCode = "CUS-HCM-8804",
                    LocationName = "TP.HCM · Bàn giao bán lẻ",
                    Quantity = 1m,
                    Unit = "Xe",
                    DocumentCode = "DEAL-2026-908",
                    MovedAtUtc = now.AddDays(-2)
                },

                // Chain 2: LOT-HQ-2026-BRAKE-09 (Spare Parts 5-tier)
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-BRK-01",
                    FromNodeCode = "HQ-BATCH-BRK26-09",
                    FromNodeName = "Lô Nhà máy Má phanh trước #09",
                    FromNodeType = "HQ_BATCH",
                    ToNodeCode = "WH-LOT-HN-BRK09",
                    ToNodeName = "Lô Kho Phụ tùng Hà Nội #BRK09",
                    ToNodeType = "WAREHOUSE_LOT",
                    RelationType = "MANUFACTURED_TO_WAREHOUSE",
                    LotCode = "LOT-HQ-2026-BRAKE-09",
                    SerialOrVin = "SN-BRK-2609-01",
                    SkuOrModelCode = "PT-MA-PHANH-002",
                    SkuOrModelName = "Má phanh trước Tucson / SantaFe (Bộ)",
                    LocationCode = "KHO-HN-01",
                    LocationName = "Kho Trung tâm Hà Nội",
                    Quantity = 80m,
                    Unit = "Bộ",
                    DocumentCode = "GRN-PT-2026-091",
                    MovedAtUtc = now.AddDays(-9)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-BRK-02",
                    FromNodeCode = "WH-LOT-HN-BRK09",
                    FromNodeName = "Lô Kho Phụ tùng Hà Nội #BRK09",
                    FromNodeType = "WAREHOUSE_LOT",
                    ToNodeCode = "DIST-DLV-MB-BRK09",
                    ToNodeName = "Tuyến Điều phối Phụ tùng Miền Bắc #09",
                    ToNodeType = "DISTRIBUTOR_DELIVERY",
                    RelationType = "DISPATCHED_TO_DISTRIBUTOR",
                    LotCode = "LOT-HQ-2026-BRAKE-09",
                    SerialOrVin = "SN-BRK-2609-01",
                    SkuOrModelCode = "PT-MA-PHANH-002",
                    SkuOrModelName = "Má phanh trước Tucson / SantaFe (Bộ)",
                    LocationCode = "HUB-MB-01",
                    LocationName = "Trung tâm Điều phối Phụ tùng Miền Bắc",
                    Quantity = 50m,
                    Unit = "Bộ",
                    DocumentCode = "TR-PT-2026-018",
                    MovedAtUtc = now.AddDays(-7)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-BRK-03",
                    FromNodeCode = "DIST-DLV-MB-BRK09",
                    FromNodeName = "Tuyến Điều phối Phụ tùng Miền Bắc #09",
                    FromNodeType = "DISTRIBUTOR_DELIVERY",
                    ToNodeCode = "DLR-INV-DL001-BRK09",
                    ToNodeName = "Kho Xưởng Dịch vụ DL001",
                    ToNodeType = "DEALER_INVENTORY",
                    RelationType = "ALLOCATED_TO_DEALER",
                    LotCode = "LOT-HQ-2026-BRAKE-09",
                    SerialOrVin = "SN-BRK-2609-01",
                    SkuOrModelCode = "PT-MA-PHANH-002",
                    SkuOrModelName = "Má phanh trước Tucson / SantaFe (Bộ)",
                    LocationCode = "DL001",
                    LocationName = "Xưởng Dịch vụ Hyundai Giải Phóng",
                    Quantity = 30m,
                    Unit = "Bộ",
                    DocumentCode = "DO-PT-2026-112",
                    MovedAtUtc = now.AddDays(-5)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-BRK-04",
                    FromNodeCode = "DIST-DLV-MB-BRK09",
                    FromNodeName = "Tuyến Điều phối Phụ tùng Miền Bắc #09",
                    FromNodeType = "DISTRIBUTOR_DELIVERY",
                    ToNodeCode = "DLR-INV-DL002-BRK09",
                    ToNodeName = "Kho Xưởng Dịch vụ DL002",
                    ToNodeType = "DEALER_INVENTORY",
                    RelationType = "ALLOCATED_TO_DEALER",
                    LotCode = "LOT-HQ-2026-BRAKE-09",
                    SerialOrVin = "SN-BRK-2609-02",
                    SkuOrModelCode = "PT-MA-PHANH-002",
                    SkuOrModelName = "Má phanh trước Tucson / SantaFe (Bộ)",
                    LocationCode = "DL002",
                    LocationName = "Xưởng Dịch vụ Hyundai Cầu Diễn",
                    Quantity = 20m,
                    Unit = "Bộ",
                    DocumentCode = "DO-PT-2026-115",
                    MovedAtUtc = now.AddDays(-4)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-BRK-05",
                    FromNodeCode = "DLR-INV-DL001-BRK09",
                    FromNodeName = "Kho Xưởng Dịch vụ DL001",
                    FromNodeType = "DEALER_INVENTORY",
                    ToNodeCode = "CONS-SRV-HN-9901",
                    ToNodeName = "Vũ Đình Khang · Thay bảo dưỡng (RO-2026-441)",
                    ToNodeType = "RETAIL_CONSUMER",
                    RelationType = "DELIVERED_TO_CONSUMER",
                    LotCode = "LOT-HQ-2026-BRAKE-09",
                    SerialOrVin = "SN-BRK-2609-01",
                    SkuOrModelCode = "PT-MA-PHANH-002",
                    SkuOrModelName = "Má phanh trước Tucson / SantaFe (Bộ)",
                    LocationCode = "CUS-SRV-9901",
                    LocationName = "Khách hàng dịch vụ Hà Nội",
                    Quantity = 2m,
                    Unit = "Bộ",
                    DocumentCode = "RO-2026-441",
                    MovedAtUtc = now.AddDays(-2)
                },

                // Chain 3: LOT-HQ-2026-STF-03 (Quarantined)
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-STF-01",
                    FromNodeCode = "HQ-BATCH-STF26-03",
                    FromNodeName = "Lô Nhà máy Santa Fe 2.2D #03",
                    FromNodeType = "HQ_BATCH",
                    ToNodeCode = "WH-LOT-HCM-STF03",
                    ToNodeName = "Lô Kho TP.HCM #STF03",
                    ToNodeType = "WAREHOUSE_LOT",
                    RelationType = "MANUFACTURED_TO_WAREHOUSE",
                    LotCode = "LOT-HQ-2026-STF-03",
                    SerialOrVin = "KMHSW81UBSU003001",
                    SkuOrModelCode = "XE-SANTAFE-001",
                    SkuOrModelName = "Xe Santa Fe 2.2 Dầu Cao cấp",
                    LocationCode = "KHO-HCM-01",
                    LocationName = "Kho Phân phối TP.HCM",
                    Quantity = 6m,
                    Unit = "Xe",
                    DocumentCode = "LXX-2026-0210",
                    IsQuarantined = true,
                    QuarantineCampaignId = stfCampaignId,
                    QuarantinedAtUtc = now.AddDays(-1),
                    MovedAtUtc = now.AddDays(-12)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-STF-02",
                    FromNodeCode = "WH-LOT-HCM-STF03",
                    FromNodeName = "Lô Kho TP.HCM #STF03",
                    FromNodeType = "WAREHOUSE_LOT",
                    ToNodeCode = "DIST-DLV-MN-STF03",
                    ToNodeName = "Chuyến Điều phối Miền Nam #MN-088",
                    ToNodeType = "DISTRIBUTOR_DELIVERY",
                    RelationType = "DISPATCHED_TO_DISTRIBUTOR",
                    LotCode = "LOT-HQ-2026-STF-03",
                    SerialOrVin = "KMHSW81UBSU003001",
                    SkuOrModelCode = "XE-SANTAFE-001",
                    SkuOrModelName = "Xe Santa Fe 2.2 Dầu Cao cấp",
                    LocationCode = "HUB-MN-01",
                    LocationName = "Trung tâm Điều phối Vận tải Miền Nam",
                    Quantity = 4m,
                    Unit = "Xe",
                    DocumentCode = "TR-NB-2026-088",
                    IsQuarantined = true,
                    QuarantineCampaignId = stfCampaignId,
                    QuarantinedAtUtc = now.AddDays(-1),
                    MovedAtUtc = now.AddDays(-9)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-STF-03",
                    FromNodeCode = "DIST-DLV-MN-STF03",
                    FromNodeName = "Chuyến Điều phối Miền Nam #MN-088",
                    FromNodeType = "DISTRIBUTOR_DELIVERY",
                    ToNodeCode = "DLR-INV-DL003-STF03",
                    ToNodeName = "Tồn kho Đại lý Hyundai Gia Định",
                    ToNodeType = "DEALER_INVENTORY",
                    RelationType = "ALLOCATED_TO_DEALER",
                    LotCode = "LOT-HQ-2026-STF-03",
                    SerialOrVin = "KMHSW81UBSU003001",
                    SkuOrModelCode = "XE-SANTAFE-001",
                    SkuOrModelName = "Xe Santa Fe 2.2 Dầu Cao cấp",
                    LocationCode = "DL003",
                    LocationName = "Đại lý Hyundai Gia Định",
                    Quantity = 2m,
                    Unit = "Xe",
                    DocumentCode = "DO-2026-409",
                    IsQuarantined = true,
                    QuarantineCampaignId = stfCampaignId,
                    QuarantinedAtUtc = now.AddDays(-1),
                    MovedAtUtc = now.AddDays(-6)
                },
                new()
                {
                    OrgId = TenantContext.DefaultOrgId,
                    EdgeCode = "EDGE-STF-04",
                    FromNodeCode = "DLR-INV-DL003-STF03",
                    FromNodeName = "Tồn kho Đại lý Hyundai Gia Định",
                    FromNodeType = "DEALER_INVENTORY",
                    ToNodeCode = "CONS-CUS-HCM-8901",
                    ToNodeName = "Đỗ Minh Trí (TP.HCM)",
                    ToNodeType = "RETAIL_CONSUMER",
                    RelationType = "DELIVERED_TO_CONSUMER",
                    LotCode = "LOT-HQ-2026-STF-03",
                    SerialOrVin = "KMHSW81UBSU003001",
                    SkuOrModelCode = "XE-SANTAFE-001",
                    SkuOrModelName = "Xe Santa Fe 2.2 Dầu Cao cấp",
                    LocationCode = "CUS-HCM-8901",
                    LocationName = "TP.HCM · Bàn giao bán lẻ",
                    Quantity = 1m,
                    Unit = "Xe",
                    DocumentCode = "DEAL-2026-955",
                    IsQuarantined = true,
                    QuarantineCampaignId = stfCampaignId,
                    QuarantinedAtUtc = now.AddDays(-1),
                    MovedAtUtc = now.AddDays(-3)
                }
            };

            db.LotGenealogyEdges.AddRange(edges);
            await db.SaveChangesAsync();
        }

        if (!await db.EntityAuditLogs.IgnoreQueryFilters().AnyAsync(x => x.OrgId == TenantContext.DefaultOrgId))
        {
            var seeds = new List<EntityAuditLog>
            {
                BuildSeedAudit(
                    "AUD-2026-0001",
                    "OrdSalesOrderRoot",
                    "SOR-2026-0001",
                    "SOR-2026-0001",
                    "Đơn đặt hàng Đại lý Hyundai Giải Phóng (DL001)",
                    "Approve",
                    "sales@minidms.com",
                    "Sales",
                    "SalesOrder",
                    "Phê duyệt Cấp 1 sau khi đối chiếu hạn mức tín dụng và Quota tháng.",
                    new { sorStatus = "P", approvedQtyTotal = 0, requestedQtyTotal = 5, dealerCode = "DL001", unitPriceActual = 859000000m },
                    new { sorStatus = "A1", approvedQtyTotal = 4, requestedQtyTotal = 5, dealerCode = "DL001", unitPriceActual = 859000000m },
                    true,
                    now.AddDays(-4)),
                BuildSeedAudit(
                    "AUD-2026-0002",
                    "OrdSalesOrderRoot",
                    "SOR-2026-0001",
                    "SOR-2026-0001",
                    "Đơn đặt hàng Đại lý Hyundai Giải Phóng (DL001)",
                    "Update",
                    "admin@minidms.com",
                    "Admin",
                    "SalesOrder",
                    "Điều chỉnh số lượng duyệt cấp 2 & cập nhật đơn giá ưu đãi lô Q4.",
                    new { sorStatus = "A1", approvedQtyTotal = 4, requestedQtyTotal = 5, dealerCode = "DL001", unitPriceActual = 859000000m },
                    new { sorStatus = "A2", approvedQtyTotal = 5, requestedQtyTotal = 5, dealerCode = "DL001", unitPriceActual = 845000000m },
                    true,
                    now.AddDays(-3).AddHours(-4)),
                BuildSeedAudit(
                    "AUD-2026-0003",
                    "CarVin",
                    "RLMH81BA8SN001001",
                    "RLMH81BA8SN001001",
                    "Số khung Tucson 2.0L Đặc biệt · Lô TUC-01",
                    "Update",
                    "warehouse@minidms.com",
                    "Warehouse",
                    "VehicleVin",
                    "Ghép số khung vào xe CAR-2026-0101 và chuyển kho xuất giao DL001.",
                    new { vinStatus = "IN_STOCK", storageCode = "KHO-HN-01", dealerCode = "", carStatus = "N" },
                    new { vinStatus = "MAPPED", storageCode = "KHO-HN-01", dealerCode = "DL001", carStatus = "A" },
                    true,
                    now.AddDays(-2).AddHours(-8)),
                BuildSeedAudit(
                    "AUD-2026-0004",
                    "DlrContract",
                    "CTR-DL001-2026-08",
                    "CTR-DL001-2026-08",
                    "Hợp đồng phân phối Đại lý DL001 · 2026",
                    "Update",
                    "finance@minidms.com",
                    "Finance",
                    "DealerContract",
                    "Bổ sung phụ lục điều chỉnh tổng giá trị hợp đồng và hạn mức bảo lãnh.",
                    new { status = "P", totalAmount = 3436000000m, dealerCode = "DL001", note = "Hợp đồng khung đợt 1" },
                    new { status = "A", totalAmount = 4225000000m, dealerCode = "DL001", note = "Phê duyệt phụ lục mở rộng 5 xe Tucson" },
                    true,
                    now.AddDays(-2)),
                BuildSeedAudit(
                    "AUD-2026-0005",
                    "ReorderPolicy",
                    "PT-MA-PHANH-002@KHO-HN-01",
                    "PT-MA-PHANH-002",
                    "Quy tắc ROP · Má phanh trước Tucson/SantaFe",
                    "Update",
                    "warehouse@minidms.com",
                    "Warehouse",
                    "Replenishment",
                    "Tăng ngưỡng đặt hàng lại (MinQty) và tồn an toàn trước cao điểm cuối năm.",
                    new { minQty = 12m, maxQty = 40m, safetyStock = 5m, onHandQty = 8m },
                    new { minQty = 18m, maxQty = 55m, safetyStock = 8m, onHandQty = 8m },
                    true,
                    now.AddDays(-1).AddHours(-10)),
                BuildSeedAudit(
                    "AUD-2026-0006",
                    "RecallCampaign",
                    "RCL-2026-0002",
                    "RCL-2026-0002",
                    "Cách ly khẩn cấp lô cảm biến ABS Santa Fe 2.2D",
                    "Quarantine",
                    "admin@minidms.com",
                    "Admin",
                    "RecallSimulation",
                    "Kích hoạt khóa cách ly 1-click toàn bộ 4 tuyến phân phối lô LOT-HQ-2026-STF-03.",
                    new { status = "Simulated", quarantinedEdgesCount = 0, affectedQty = 6m, severity = "Critical" },
                    new { status = "Quarantined", quarantinedEdgesCount = 4, affectedQty = 6m, severity = "Critical", quarantinedBy = "admin@minidms.com" },
                    true,
                    now.AddDays(-1)),
                BuildSeedAudit(
                    "AUD-2026-0007",
                    "CycleCountSession",
                    "CC-2026-1128",
                    "CC-2026-1128",
                    "Phiên kiểm kê chu kỳ nhóm B · KHO-HCM-01",
                    "Post",
                    "admin@minidms.com",
                    "Admin",
                    "CycleCount",
                    "Duyệt đối soát chênh lệch và ghi sổ điều chỉnh tồn kho thực tế.",
                    new { status = "Submitted", varianceValue = -1080000m, postedBy = (string?)null },
                    new { status = "Posted", varianceValue = -1080000m, postedBy = "admin@minidms.com" },
                    false,
                    now.AddHours(-12)),
                BuildSeedAudit(
                    "AUD-2026-0008",
                    "CarDeliveryOrder",
                    "LXX-2026-0101",
                    "LXX-2026-0101",
                    "Lệnh xuất xe Kho Trung tâm Hà Nội -> DL001",
                    "StatusChange",
                    "warehouse@minidms.com",
                    "Warehouse",
                    "DeliveryOrder",
                    "Xác nhận xuất kho vận chuyển bàn giao xe Tucson lô TUC-01.",
                    new { status = "Approved", warehouseId = "KHO-HN-01", dealerCode = "DL001", remark = "Chờ xe lồng" },
                    new { status = "Dispatched", warehouseId = "KHO-HN-01", dealerCode = "DL001", remark = "Đã bàn giao đơn vị vận tải TR-NB-2026-041" },
                    true,
                    now.AddHours(-3))
            };

            db.EntityAuditLogs.AddRange(seeds);
            await db.SaveChangesAsync();
        }
    }

    private static EntityAuditLog BuildSeedAudit(
        string entryCode,
        string entityType,
        string entityId,
        string entityCode,
        string entityTitle,
        string action,
        string actor,
        string actorRole,
        string sourceModule,
        string note,
        object beforeObj,
        object afterObj,
        bool restorable,
        DateTime createdAtUtc)
    {
        var beforeJson = JsonSerializer.Serialize(beforeObj, TraceAuditJsonOpts);
        var afterJson = JsonSerializer.Serialize(afterObj, TraceAuditJsonOpts);

        var beforeMap = ToScalarMap(beforeJson);
        var afterMap = ToScalarMap(afterJson);
        var keys = beforeMap.Keys.Concat(afterMap.Keys).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(k => k).ToList();

        var diffs = new List<object>();
        var changedCount = 0;
        foreach (var k in keys)
        {
            beforeMap.TryGetValue(k, out var bv);
            afterMap.TryGetValue(k, out var av);
            var bRaw = JsonSerializer.Serialize(bv, TraceAuditJsonOpts);
            var aRaw = JsonSerializer.Serialize(av, TraceAuditJsonOpts);
            var status = bRaw == aRaw
                ? "unchanged"
                : (bv is null || (bv is string bs && string.IsNullOrWhiteSpace(bs))) ? "added"
                : (av is null || (av is string asStr && string.IsNullOrWhiteSpace(asStr))) ? "removed"
                : "changed";
            if (status != "unchanged") changedCount++;
            diffs.Add(new
            {
                field = k,
                label = k,
                oldValue = bv?.ToString(),
                newValue = av?.ToString(),
                status
            });
        }

        return new EntityAuditLog
        {
            OrgId = TenantContext.DefaultOrgId,
            EntryCode = entryCode,
            EntityType = entityType,
            EntityId = entityId,
            EntityCode = entityCode,
            EntityTitle = entityTitle,
            Action = action,
            Actor = actor,
            ActorRole = actorRole,
            SourceModule = sourceModule,
            Note = note,
            BeforeJson = beforeJson,
            AfterJson = afterJson,
            FieldChangesJson = JsonSerializer.Serialize(diffs, TraceAuditJsonOpts),
            ChangedFieldsCount = changedCount,
            Restorable = restorable,
            CreatedAtUtc = createdAtUtc
        };
    }

    private static Dictionary<string, object?> ToScalarMap(string json)
    {
        var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) return dict;
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            dict[p.Name] = p.Value.ValueKind switch
            {
                JsonValueKind.String => p.Value.GetString(),
                JsonValueKind.Number => p.Value.TryGetInt64(out var l) ? l : p.Value.GetDecimal(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                _ => p.Value.GetRawText()
            };
        }
        return dict;
    }
}
