using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public class DbSeeder(
    UserManager<ApplicationUser> userMgr,
    RoleManager<IdentityRole> roleMgr,
    AppDbContext db)
{
    public static readonly string[] Roles = ["Admin", "Warehouse", "Sales", "Accounting"];

    public async Task SeedAsync()
    {
        await db.Database.EnsureCreatedAsync(); // [local run] tao schema tu model (khong can migration)
        await MigrateSqliteAutoAsync();         // bay #28: EnsureCreated la NO-OP tren DB cu -> tao bang/cot thieu idempotent
        await MigratePostgresAsync();           // DB cloud cu: them Orgs + cot OrgId + bang moi neu thieu

        // Org mặc định (dữ liệu + user seed)
        if (!await db.Orgs.AnyAsync(o => o.Id == TenantContext.DefaultOrgId))
        {
            db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Demo DMS", ApiKey = TenantContext.DefaultApiKey });
            await db.SaveChangesAsync();
        }

        // Roles
        foreach (var role in Roles)
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new IdentityRole(role));

        // Demo users
        await EnsureUser("admin@minidms.com",      "Admin@123",  "Admin");
        await EnsureUser("warehouse@minidms.com",  "Kho@123",    "Warehouse");
        await EnsureUser("sales@minidms.com",      "Sales@123",  "Sales");
        await EnsureUser("accounting@minidms.com", "Acc@123",    "Accounting");

        // Seed categories & products if empty
        if (!db.ProductCategories.Any())
        {
            var cats = new[] {
                new ProductCategory { Name = "Áo", Code = "AO" },
                new ProductCategory { Name = "Quần", Code = "QUAN" },
                new ProductCategory { Name = "Phụ kiện", Code = "PK" },
            };
            db.ProductCategories.AddRange(cats);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { SKU = "AO-001", Name = "Áo sơ mi trắng basic", CategoryId = cats[0].Id, CostPrice = 120000, SalePrice = 250000 },
                new Product { SKU = "AO-002", Name = "Áo polo nam",          CategoryId = cats[0].Id, CostPrice = 150000, SalePrice = 320000 },
                new Product { SKU = "QUAN-001", Name = "Quần jeans slim",    CategoryId = cats[1].Id, CostPrice = 200000, SalePrice = 450000 },
                new Product { SKU = "PK-001",   Name = "Thắt lưng da",       CategoryId = cats[2].Id, CostPrice = 80000,  SalePrice = 180000 }
            );
            await db.SaveChangesAsync();
        }

        // Seed khách hàng demo
        if (!db.Customers.Any())
        {
            db.Customers.AddRange(
                new Customer { Code = "KH001", Name = "Cửa hàng Minh Anh",   Phone = "0901234567", Address = "12 Lê Lợi, Q.1, TP.HCM" },
                new Customer { Code = "KH002", Name = "Shop thời trang Hà",   Phone = "0912345678", Address = "45 Nguyễn Huệ, Q.1, TP.HCM" },
                new Customer { Code = "KH003", Name = "Đại lý Phương Nam",    Phone = "0923456789", Address = "88 CMT8, Q.3, TP.HCM" }
            );
            await db.SaveChangesAsync();
        }

        // Nhập tồn kho đầu kỳ để tạo/xác nhận đơn hàng được (xác nhận sẽ trừ kho)
        if (!db.StockTransactions.Any())
        {
            foreach (var p in db.Products.ToList())
                db.StockTransactions.Add(new StockTransaction
                {
                    ProductId = p.Id, Type = TransactionType.In, Quantity = 100,
                    Note = "Tồn đầu kỳ", RefNo = "INIT", CreatedBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Car_VIN (port 1:1 CarVINController.cs — Car_VIN)
        if (!await db.CarVins.AnyAsync())
        {
            var today = DateTime.Today;
            db.CarVins.AddRange(
                new CarVin
                {
                    VIN = "RLUGT41DBST012693",
                    VINListNo = "VL-2026-001",
                    PackingListNo = "PL-2026-001",
                    ProductionMonth = "2026-05",
                    WorkOrderNo = "WO-2026-101",
                    SpecCode = "BN7I-STD-01",
                    ActualSpec = "BN7I-STD-01",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "W3H/BLK",
                    EngineNo = "G4FLST123456",
                    KeyNo = "K90123",
                    ProductionYearActual = "2026",
                    VINYear = "2026",
                    StorageCodeInit = "KHO-NB",
                    StorageCodeCurrent = "KHO-NB",
                    StoreDate = today.AddDays(-20),
                    CQStartDate = today.AddDays(-15),
                    CQEndDate = today.AddDays(-12),
                    CustomsClearanceDate = today.AddDays(-10),
                    CODate = today.AddDays(-8),
                    TaxPaymentDate = today.AddDays(-15),
                    DeclarationNo = "TK-2026-10001",
                    DocumentsStatus = "F",
                    TypeCB = CarVinConst.TypeCB.BinhThuong,
                    TCGUnitPrice = 495_000_000m,
                    TInvoicePrice = 510_000_000m,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    FlagSellOSHTC = CarVinConst.Flag.Inactive,
                    MortageBankCode = "TCB",
                    LogLUBy = "seed"
                },
                new CarVin
                {
                    VIN = "RLUGT41DBST012694",
                    VINListNo = "VL-2026-001",
                    PackingListNo = "PL-2026-001",
                    ProductionMonth = "2026-05",
                    WorkOrderNo = "WO-2026-102",
                    SpecCode = "BN7I-STD-01",
                    ActualSpec = "BN7I-STD-01",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "R2P/BLK",
                    EngineNo = "G4FLST123457",
                    KeyNo = "K90124",
                    ProductionYearActual = "2026",
                    VINYear = "2026",
                    StorageCodeInit = "KHO-NB",
                    StorageCodeCurrent = "KHO-NB",
                    StoreDate = today.AddDays(-14),
                    CQStartDate = today.AddDays(-10),
                    CQEndDate = today.AddDays(-8),
                    DeclarationNo = "TK-2026-10002",
                    DocumentsStatus = "P",
                    TypeCB = CarVinConst.TypeCB.BinhThuong,
                    TCGUnitPrice = 495_000_000m,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    LogLUBy = "seed"
                },
                new CarVin
                {
                    VIN = "RLUHD65DBST099001",
                    VINListNo = "VL-2026-002",
                    PackingListNo = "PL-2026-002",
                    ProductionMonth = "2026-06",
                    WorkOrderNo = "WO-2026-201",
                    SpecCode = "MIGHTY-EX8-SATXI",
                    ModelCode = "EX8-CKD",
                    ColorCode = "W01/GRY",
                    EngineNo = "D4CCST888001",
                    KeyNo = "K88001",
                    ProductionYearActual = "2026",
                    VINYear = "2026",
                    StorageCodeInit = "KHO-NB",
                    StorageCodeCurrent = "DT-SVI",
                    StoreDate = today.AddDays(-10),
                    DocumentsStatus = "P",
                    TypeCB = CarVinConst.TypeCB.ChuaDongThung,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTV,
                    LogLUBy = "seed"
                },
                new CarVin
                {
                    VIN = "RLUHD65DBST099002",
                    VINListNo = "VL-2026-002",
                    PackingListNo = "PL-2026-002",
                    ProductionMonth = "2026-06",
                    WorkOrderNo = "WO-2026-202",
                    SpecCode = "MIGHTY-EX8-SATXI",
                    ActualSpec = "MIGHTY-EX8-TKI",
                    ModelCode = "EX8-CKD",
                    ColorCode = "W01/GRY",
                    EngineNo = "D4CCST888002",
                    KeyNo = "K88002",
                    ProductionYearActual = "2026",
                    VINYear = "2026",
                    StorageCodeInit = "KHO-NB",
                    StorageCodeCurrent = "KHO-NB",
                    StoreDate = today.AddDays(-18),
                    CQStartDate = today.AddDays(-12),
                    CQEndDate = today.AddDays(-9),
                    CustomsClearanceDate = today.AddDays(-7),
                    CODate = today.AddDays(-5),
                    TaxPaymentDate = today.AddDays(-12),
                    DocumentsStatus = "F",
                    TypeCB = CarVinConst.TypeCB.DongThung,
                    LoaiThung = CarVinConst.LoaiThung.ThungKin,
                    SerialNo = "CB-TKI-2026-0002",
                    InspectionDate = today.AddDays(-6),
                    TCGUnitPrice = 710_000_000m,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTV,
                    LogLUBy = "seed"
                },
                new CarVin
                {
                    VIN = "KMHJ3815BSU500101",
                    VINListNo = "VL-2026-003",
                    PackingListNo = "PL-2026-CBU-01",
                    ProductionMonth = "2026-05",
                    WorkOrderNo = "WO-CBU-001",
                    SpecCode = "PALISADE-CBU-01",
                    ActualSpec = "PALISADE-CBU-01",
                    ModelCode = "LX2-CBU",
                    ColorCode = "ABT/BRN",
                    EngineNo = "D4HB500101",
                    KeyNo = "K500101",
                    ProductionYearActual = "2026",
                    VINYear = "2026",
                    StorageCodeInit = "KHO-HP",
                    StorageCodeCurrent = "KHO-HP",
                    StoreDate = today.AddDays(-5),
                    DeclarationNo = "TK-CBU-2026-501",
                    DocumentsStatus = "P",
                    TypeCB = CarVinConst.TypeCB.BinhThuong,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    LogLUBy = "seed"
                }
            );
            await db.SaveChangesAsync();
        }

        // Seed mẫu Car_Car (port 1:1 CarCarController.cs — Car_Car)
        if (!await db.CarCars.AnyAsync())
        {
            var today = DateTime.Today;
            db.CarCars.AddRange(
                new CarCar
                {
                    CarId = "2605C64655BN7I-CKD",
                    DealerCode = "VS058",
                    DlrCtrNo = "HD-VS058-2026-001",
                    FlagDealerContractDMS40 = CarVinConst.Flag.Active,
                    SOCode = "SO-202605-001",
                    OrderMonth = "2026-05",
                    ModelCode = "BN7I-CKD",
                    RootSpec = "BN7I-STD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                    ColorCode = "W3H/BLK",
                    AssemblyStatus = CarCarConst.AssemblyStatus.CKD,
                    VIN = "RLUGT41DBST012693",
                    MapVINDate = today.AddDays(-9),
                    MapVINBy = "seed",
                    MapVINStorage = "KHO-NB",
                    MapVINType = "MANUAL",
                    FlagAllowChangeVIN = CarVinConst.Flag.Active,
                    FlagMapVIN = CarVinConst.Flag.Active,
                    UnitPriceInit = 520_000_000m,
                    UnitPriceActual = 515_000_000m,
                    PaymentStatus = CarCarConst.Stage.Approved,
                    DutyCompletePercent = 100m,
                    DeliveryStatus = CarCarConst.Stage.Pending,
                    CPTCStatus = CarVinConst.Flag.Active,
                    TTCStatus = CarVinConst.Flag.Inactive,
                    FlagActive = CarVinConst.Flag.Active,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    CreatedDate = today.AddDays(-25),
                    ApprovedDate = today.AddDays(-24),
                    CreatedBy = "seed",
                    LogLUBy = "seed"
                },
                new CarCar
                {
                    CarId = "2605C64656BN7I-CKD",
                    DealerCode = "VS058",
                    DlrCtrNo = "HD-VS058-2026-002",
                    SOCode = "SO-202605-002",
                    OrderMonth = "2026-05",
                    ModelCode = "BN7I-CKD",
                    RootSpec = "BN7I-STD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                    ColorCode = "R2P/BLK",
                    AssemblyStatus = CarCarConst.AssemblyStatus.CKD,
                    FlagAllowChangeVIN = CarVinConst.Flag.Active,
                    FlagMapVIN = CarVinConst.Flag.Inactive,
                    MapVINRanking = 10,
                    UnitPriceInit = 520_000_000m,
                    UnitPriceActual = 520_000_000m,
                    PaymentStatus = CarCarConst.Stage.Pending,
                    DutyCompletePercent = 20m,
                    DeliveryStatus = CarCarConst.Stage.Null,
                    CPTCStatus = CarVinConst.Flag.Inactive,
                    TTCStatus = CarVinConst.Flag.Inactive,
                    FlagActive = CarVinConst.Flag.Active,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    CreatedDate = today.AddDays(-12),
                    ApprovedDate = today.AddDays(-11),
                    DepositDutyEndDate = today.AddDays(3),
                    CreatedBy = "seed",
                    LogLUBy = "seed"
                },
                new CarCar
                {
                    CarId = "2606C70001LX2-CBU",
                    DealerCode = "DL001",
                    SOCode = "SO-202606-005",
                    OrderMonth = "2026-06",
                    ModelCode = "LX2-CBU",
                    RootSpec = "PALISADE-CBU",
                    SpecCode = "PALISADE-CBU-01",
                    SpecDescription = "Palisade 2.2D Exclusive 7 chỗ",
                    ColorCode = "ABT/BRN",
                    AssemblyStatus = CarCarConst.AssemblyStatus.CBU,
                    FlagAllowChangeVIN = CarVinConst.Flag.Active,
                    FlagMapVIN = CarVinConst.Flag.Inactive,
                    MapVINRanking = 5,
                    UnitPriceInit = 1_469_000_000m,
                    UnitPriceActual = 1_469_000_000m,
                    PaymentStatus = CarCarConst.Stage.Pending,
                    DutyCompletePercent = 0m,
                    DeliveryStatus = CarCarConst.Stage.Null,
                    FlagActive = CarVinConst.Flag.Active,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    CreatedDate = today.AddDays(-7),
                    ApprovedDate = today.AddDays(-6),
                    CreatedBy = "seed",
                    LogLUBy = "seed"
                },
                new CarCar
                {
                    CarId = "2604C50009EX8-CKD",
                    DealerCode = "DL002",
                    SOCode = "SO-202604-009",
                    OrderMonth = "2026-04",
                    ModelCode = "EX8-CKD",
                    RootSpec = "MIGHTY-EX8",
                    SpecCode = "MIGHTY-EX8-SATXI",
                    SpecDescription = "New Mighty EX8 GTL Sát-xi",
                    ColorCode = "W01/GRY",
                    AssemblyStatus = CarCarConst.AssemblyStatus.CKD,
                    FlagAllowChangeVIN = CarVinConst.Flag.Inactive,
                    FlagMapVIN = CarVinConst.Flag.Inactive,
                    UnitPriceInit = 740_000_000m,
                    UnitPriceActual = 740_000_000m,
                    PaymentStatus = CarCarConst.Stage.Pending,
                    DutyCompletePercent = 0m,
                    DeliveryStatus = CarCarConst.Stage.Null,
                    FlagActive = CarVinConst.Flag.Inactive,
                    CarCancelType = CarCarConst.CancelType.ED,
                    CarCancelDate = today.AddDays(-4),
                    CarCancelBy = "seed",
                    CarCancelRemark = "Đại lý đề nghị hủy đơn tháng 04",
                    FlagisHTC = CarVinConst.FlagIsHtc.HTV,
                    CreatedDate = today.AddDays(-40),
                    CreatedBy = "seed",
                    LogLUBy = "seed"
                },
                new CarCar
                {
                    CarId = "2606C80002BN7I-TEST",
                    DealerCode = "DL001",
                    SOCode = "SO-202606-099",
                    OrderMonth = "2026-06",
                    ModelCode = "BN7I-CKD",
                    RootSpec = "BN7I-STD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT — Xe lái thử",
                    ColorCode = "W3H/BLK",
                    AssemblyStatus = CarCarConst.AssemblyStatus.CKD,
                    FlagAllowChangeVIN = CarVinConst.Flag.Active,
                    FlagMapVIN = CarVinConst.Flag.Inactive,
                    FlagTestCar = CarVinConst.Flag.Active,
                    UnitPriceInit = 520_000_000m,
                    UnitPriceActual = 480_000_000m,
                    PaymentStatus = CarCarConst.Stage.Pending,
                    DutyCompletePercent = 0m,
                    DeliveryStatus = CarCarConst.Stage.Null,
                    FlagActive = CarVinConst.Flag.Active,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    CreatedDate = today.AddDays(-3),
                    CreatedBy = "seed",
                    LogLUBy = "seed"
                }
            );
            await db.SaveChangesAsync();
        }
    }

    private async Task EnsureUser(string email, string password, string role)
    {
        var user = await userMgr.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, OrgId = TenantContext.DefaultOrgId };
            await userMgr.CreateAsync(user, password);
        }
        if (!await userMgr.IsInRoleAsync(user, role))
            await userMgr.AddToRoleAsync(user, role);
    }

    /// <summary>
    /// Bẫy #28: EnsureCreatedAsync() là NO-OP khi file SQLite cũ đã tồn tại.
    /// Sinh DDL từ chính EF model (GenerateCreateScript), đổi CREATE TABLE/INDEX sang IF NOT EXISTS,
    /// đồng thời kiểm tra PRAGMA table_info để bổ sung ALTER TABLE ... ADD COLUMN idempotent nếu thiếu cột.
    /// </summary>
    private async Task MigrateSqliteAutoAsync()
    {
        if (!db.Database.IsSqlite()) return;

        var script = db.Database.GenerateCreateScript();
        var statements = script.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var raw in statements)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            var stmt = Regex.Replace(raw, @"^CREATE\s+TABLE\s+", "CREATE TABLE IF NOT EXISTS ", RegexOptions.IgnoreCase);
            stmt = Regex.Replace(stmt, @"^CREATE\s+UNIQUE\s+INDEX\s+", "CREATE UNIQUE INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
            stmt = Regex.Replace(stmt, @"^CREATE\s+INDEX\s+", "CREATE INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
            try { await db.Database.ExecuteSqlRawAsync(stmt); } catch { }
        }

        // Bổ sung cột còn thiếu cho bảng đã tồn tại (idempotent qua PRAGMA table_info)
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();
        try
        {
            foreach (var entityType in new[] { db.Model.FindEntityType(typeof(CarVin)), db.Model.FindEntityType(typeof(CarCar)) })
            {
                if (entityType == null) continue;
                var tableName = entityType.GetTableName();
                if (string.IsNullOrEmpty(tableName)) continue;

                var existingCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $"PRAGMA table_info(\"{tableName}\")";
                    using var rdr = await cmd.ExecuteReaderAsync();
                    while (await rdr.ReadAsync())
                        existingCols.Add(rdr.GetString(1));
                }

                if (existingCols.Count == 0) continue;
                foreach (var prop in entityType.GetProperties())
                {
                    var colName = prop.GetColumnName();
                    if (string.IsNullOrEmpty(colName) || existingCols.Contains(colName)) continue;
                    var colType = prop.GetColumnType();
                    var defaultClause = prop.IsNullable ? "" : (colType.Contains("INT", StringComparison.OrdinalIgnoreCase) || colType.Contains("REAL", StringComparison.OrdinalIgnoreCase) || colType.Contains("NUM", StringComparison.OrdinalIgnoreCase) ? " NOT NULL DEFAULT 0" : " NOT NULL DEFAULT ''");
                    try
                    {
                        await db.Database.ExecuteSqlRawAsync($"ALTER TABLE \"{tableName}\" ADD COLUMN \"{colName}\" {colType}{defaultClause}");
                    }
                    catch { }
                }
            }
        }
        finally
        {
            if (shouldClose) await conn.CloseAsync();
        }
    }

    /// <summary>DB Postgres cloud cũ: tạo Orgs + thêm cột OrgId (bảng nghiệp vụ + AspNetUsers) nếu thiếu. Idempotent.</summary>
    private async Task MigratePostgresAsync()
    {
        if (!db.Database.IsNpgsql()) return;
        var def = TenantContext.DefaultOrgId;
        var tables = new[] { "ProductCategories", "Products", "StockTransactions", "Customers", "Orders", "OrderLines", "CarVins", "CarCars" };
        var sql = new List<string>
        {
            "CREATE TABLE IF NOT EXISTS minidms.\"Orgs\" (\"Id\" uuid PRIMARY KEY, \"Name\" text NOT NULL DEFAULT '', \"ApiKey\" text NOT NULL DEFAULT '', \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Orgs_ApiKey\" ON minidms.\"Orgs\" (\"ApiKey\")",
            $"ALTER TABLE minidms.\"AspNetUsers\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'",
        };
        foreach (var t in tables)
            sql.Add($"ALTER TABLE minidms.\"{t}\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'");
        foreach (var s in sql)
            try { await db.Database.ExecuteSqlRawAsync(s); } catch { }
    }
}
