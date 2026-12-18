using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public partial class DbSeeder(
    UserManager<ApplicationUser> userMgr,
    RoleManager<IdentityRole> roleMgr,
    AppDbContext db)
{
    public static readonly string[] Roles = ["Admin", "Warehouse", "Sales", "Accounting", "Dealer", "Finance",
        "HQ_Admin", "HQ_Manager", "HQ_Staff", "Dealer_Manager", "Dealer_Staff", "Bank_User"];

    /// <summary>true khi DISABLE_DEMO_SEED=true và môi trường Production → không seed user/dữ liệu demo.</summary>
    private static bool DemoSeedDisabled =>
        string.Equals(Environment.GetEnvironmentVariable("DISABLE_DEMO_SEED"), "true", StringComparison.OrdinalIgnoreCase)
        && string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"), "Production", StringComparison.OrdinalIgnoreCase);

    public async Task SeedAsync()
    {
        await db.Database.EnsureCreatedAsync(); // [local run] tao schema tu model (khong can migration)
        await VinaCore.Data.VinaEfSchemaHealer.EnsureSchemaAsync(db); // tự động đồng bộ mọi bảng/cột còn thiếu trên Neon Postgres & SQLite
        await MigrateSqliteAutoAsync();         // bay #28: EnsureCreated la NO-OP tren DB cu -> tao bang/cot thieu idempotent
        await MigratePostgresAsync();           // DB cloud cu: them Orgs + cot OrgId + bang moi neu thieu
        await EnsureBiFisAndThiOnlineSchemaAsync();
        await EnsureReplenishmentAndCycleCountSchemaAsync();
        await EnsureLotGenealogyAndAuditSchemaAsync();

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
        var demoOff = DemoSeedDisabled;
        if (!demoOff)
        {
            await EnsureUser("admin@minidms.com",      "Admin@123",   "Admin");
            await EnsureUser("warehouse@minidms.com",  "Kho@123",     "Warehouse");
            await EnsureUser("sales@minidms.com",      "Sales@123",   "Sales");
            await EnsureUser("accounting@minidms.com", "Acc@123",     "Accounting");
            await EnsureUser("dealer@minidms.com",     "Dealer@123",  "Dealer");
            await EnsureUser("finance@minidms.com",    "Finance@123", "Finance");
        }
        await EnsureGlobalAdminIdentityUsersAsync();

        // Seed danh mục & phụ tùng/xe ô tô DMS mẫu nếu rỗng
        if (!demoOff && !db.ProductCategories.Any())
        {
            var cats = new[] {
                new ProductCategory { Name = "Xe ô tô", Code = "XE" },
                new ProductCategory { Name = "Phụ tùng", Code = "PT" },
                new ProductCategory { Name = "Phụ kiện xe", Code = "PK" },
            };
            db.ProductCategories.AddRange(cats);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { SKU = "XE-TUCSON-001", Name = "Xe Tucson 2.0 Xăng Đặc biệt", CategoryId = cats[0].Id, CostPrice = 780000000, SalePrice = 859000000 },
                new Product { SKU = "XE-SANTAFE-001", Name = "Xe Santa Fe 2.2 Dầu Cao cấp", CategoryId = cats[0].Id, CostPrice = 1130000000, SalePrice = 1245000000 },
                new Product { SKU = "PT-LOC-DAU-001", Name = "Lọc dầu động cơ chính hãng", CategoryId = cats[1].Id, CostPrice = 90000, SalePrice = 150000 },
                new Product { SKU = "PK-THAM-SAN-001", Name = "Thảm lót sàn xe", CategoryId = cats[2].Id, CostPrice = 600000, SalePrice = 950000 }
            );
            await db.SaveChangesAsync();
        }

        // Seed khách hàng demo
        if (!demoOff && !db.Customers.Any())
        {
            db.Customers.AddRange(
                new Customer { Code = "KH001", Name = "Đại lý Ô tô Minh Anh",   Phone = "0901234567", Address = "12 Lê Lợi, Q.1, TP.HCM" },
                new Customer { Code = "KH002", Name = "Showroom Hyundai Hà",   Phone = "0912345678", Address = "45 Nguyễn Huệ, Q.1, TP.HCM" },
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

        // Seed đơn hàng demo để Dashboard (/api/v1/dashboard) có số liệu doanh thu & đơn chờ xử lý ngay từ đầu
        if (!await db.Orders.AnyAsync())
        {
            var custs = await db.Customers.OrderBy(c => c.Id).Take(3).ToListAsync();
            var prods = await db.Products.OrderBy(p => p.Id).Take(3).ToListAsync();
            if (custs.Count > 0 && prods.Count > 0)
            {
                var now = DateTime.Today;
                var o1Total = prods[0].SalePrice * 4;
                var o2Total = (prods.Count > 1 ? prods[1].SalePrice : prods[0].SalePrice) * 3;
                var o3Total = (prods.Count > 2 ? prods[2].SalePrice : prods[0].SalePrice) * 5;
                db.Orders.AddRange(
                    new Order
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        OrderNo = "ORD-SEED-001",
                        CustomerId = custs[0].Id,
                        OrderDate = now.AddHours(9),
                        Status = OrderStatus.Delivered,
                        PaymentStatus = PaymentStatus.Paid,
                        TotalAmount = o1Total,
                        PaidAmount = o1Total,
                        Note = "Đơn bán giao ngay mẫu",
                        CreatedBy = "seed",
                        Lines = [new OrderLine { OrgId = TenantContext.DefaultOrgId, ProductId = prods[0].Id, Quantity = 4, UnitPrice = prods[0].SalePrice }]
                    },
                    new Order
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        OrderNo = "ORD-SEED-002",
                        CustomerId = custs[Math.Min(1, custs.Count - 1)].Id,
                        OrderDate = now.AddHours(10),
                        Status = OrderStatus.Confirmed,
                        PaymentStatus = PaymentStatus.PartialPaid,
                        TotalAmount = o2Total,
                        PaidAmount = o2Total / 2m,
                        Note = "Đơn xác nhận chờ giao mẫu",
                        CreatedBy = "seed",
                        Lines = [new OrderLine { OrgId = TenantContext.DefaultOrgId, ProductId = prods[Math.Min(1, prods.Count - 1)].Id, Quantity = 3, UnitPrice = prods[Math.Min(1, prods.Count - 1)].SalePrice }]
                    },
                    new Order
                    {
                        OrgId = TenantContext.DefaultOrgId,
                        OrderNo = "ORD-SEED-003",
                        CustomerId = custs[Math.Min(2, custs.Count - 1)].Id,
                        OrderDate = now.AddMonths(-1),
                        Status = OrderStatus.Delivered,
                        PaymentStatus = PaymentStatus.Paid,
                        TotalAmount = o3Total,
                        PaidAmount = o3Total,
                        Note = "Đơn tháng trước mẫu",
                        CreatedBy = "seed",
                        Lines = [new OrderLine { OrgId = TenantContext.DefaultOrgId, ProductId = prods[Math.Min(2, prods.Count - 1)].Id, Quantity = 5, UnitPrice = prods[Math.Min(2, prods.Count - 1)].SalePrice }]
                    }
                );
                await db.SaveChangesAsync();
            }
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

        // Seed mẫu Pmt_Guarantee & Pmt_Payment (port 1:1 2023.3.DMS.Sales Wave 2)
        if (!await db.PmtGuarantees.AnyAsync())
        {
            var today = DateTime.Today;
            var g1 = new PmtGuarantee
            {
                GuaranteeNo = "2605GRT37567",
                BankGuaranteeNo = "MB-BL-2026-00581",
                DealerCode = "VS058",
                BankCode = "MBB",
                BankName = "Ngân hàng TMCP Quân Đội (MBBank)",
                GuaranteeType = PmtGuaranteeConst.GuaranteeType.BL,
                BankCodeMonitor = "MBB-GS",
                PMGBankCodeMonitor = "MBBank Trung tâm Giám sát",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                DateOpen = today.AddDays(-15),
                DateExpired = today.AddDays(45),
                Term = 60,
                TermActual = 60,
                TermWarning = 57,
                NumberOfDaysDeferredPayment = 0,
                TotalAmount = 416_000_000m,
                AllocatedAmount = 0m,
                AvailableGuarantee = 416_000_000m,
                Fee = 1.5m,
                TypeFee = PmtGuaranteeConst.TypeFee.Percent,
                GuaranteeStatus = CarCarConst.Stage.Approved,
                Remark = "Bảo lãnh thanh toán 80% xe Accent 2605C64656BN7I-CKD",
                CreatedDate = today.AddDays(-15),
                CreatedBy = "seed",
                ApprovedDate = today.AddDays(-14),
                ApprovedBy = "admin@minidms.vn",
                LogLUBy = "seed",
                Details =
                [
                    new PmtGuaranteeDetail
                    {
                        GuaranteeNo = "2605GRT37567",
                        CarId = "2605C64656BN7I-CKD",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ColorCode = "R2P/BLK",
                        SOCode = "SO-202605-002",
                        DlrCtrNo = "HD-VS058-2026-002",
                        UnitPriceActual = 520_000_000m,
                        GuaranteeValue = 416_000_000m,
                        GuaranteeValueOrg = 416_000_000m,
                        GuaranteePercent = 80m,
                        PMPDAmount_SumForGuarantee = 0m,
                        PMPDGuaranteeRemain = 416_000_000m,
                        DateStart = today.AddDays(-14),
                        DateExpired = today.AddDays(45),
                        DateWarning = today.AddDays(42),
                        FlagDtlDiscount = CarVinConst.Flag.Active,
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        GuaranteeDetailStatus = CarCarConst.Stage.Approved,
                        LogLUBy = "seed"
                    }
                ]
            };
            var g2 = new PmtGuarantee
            {
                GuaranteeNo = "2606GRT40001",
                BankGuaranteeNo = "VCB-LC-2026-00912",
                DealerCode = "DL001",
                BankCode = "VCB",
                BankName = "Vietcombank Chi nhánh Hà Nội",
                GuaranteeType = PmtGuaranteeConst.GuaranteeType.LCTC,
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                DateOpen = today.AddDays(-5),
                DateExpired = today.AddDays(85),
                Term = 90,
                TermActual = 90,
                TermWarning = 87,
                NumberOfDaysDeferredPayment = 45,
                TotalAmount = 1_175_200_000m,
                AllocatedAmount = 0m,
                AvailableGuarantee = 1_175_200_000m,
                Fee = 1.8m,
                TypeFee = PmtGuaranteeConst.TypeFee.Percent,
                GuaranteeStatus = CarCarConst.Stage.Pending,
                Remark = "LC trả chậm 45 ngày xe Palisade 2606C70001LX2-CBU (chờ HQ duyệt)",
                CreatedDate = today.AddDays(-5),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new PmtGuaranteeDetail
                    {
                        GuaranteeNo = "2606GRT40001",
                        CarId = "2606C70001LX2-CBU",
                        ModelCode = "LX2-CBU",
                        SpecCode = "PALISADE-CBU-01",
                        SpecDescription = "Palisade 2.2D Exclusive 7 chỗ",
                        ColorCode = "ABT/BRN",
                        SOCode = "SO-202606-005",
                        UnitPriceActual = 1_469_000_000m,
                        GuaranteeValue = 1_175_200_000m,
                        GuaranteeValueOrg = 1_175_200_000m,
                        GuaranteePercent = 80m,
                        PMPDAmount_SumForGuarantee = 0m,
                        PMPDGuaranteeRemain = 1_175_200_000m,
                        DateExpired = today.AddDays(85),
                        DateWarning = today.AddDays(82),
                        NumberOfDaysDeferredPayment = 45,
                        FlagDtlDiscount = CarVinConst.Flag.Active,
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        GuaranteeDetailStatus = CarCarConst.Stage.Pending,
                        LogLUBy = "seed"
                    }
                ]
            };
            db.PmtGuarantees.AddRange(g1, g2);
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPayments.AnyAsync())
        {
            var today = DateTime.Today;
            var p1 = new PmtPayment
            {
                PaymentNo = "2605PMT00001",
                DealerCode = "VS058",
                CompanyName = "Hyundai Bình Dương (VS058)",
                PaymentType = PmtPaymentConst.PaymentType.Payment,
                PaymentTypeName = PmtPaymentConst.PaymentType.Labels[PmtPaymentConst.PaymentType.Payment],
                PaymentType_TTCORTTBL = "TTC",
                BankPaymentNo = "UNC260500001",
                TotalAmount = 104_000_000m,
                DiscountValue = 0m,
                PaymentValue = 104_000_000m,
                BankCodeSend = "MBB",
                BankNameSend = "MBBank",
                BankAccountSend = "0123456789001",
                BankCodeReceive = "MBB",
                BankNameReceive = "MBBank HTC",
                BankAccountReceive = "999888777666",
                Funds = PmtPaymentConst.Funds.Self,
                TransferType = PmtPaymentConst.TransferType.InHouse,
                PaymentStatus = CarCarConst.Stage.Finished,
                AccountingRecordNo = "PT-2026-00501",
                Remark = "Thanh toán đặt cọc 20% xe 2605C64656BN7I-CKD",
                CreatedDate = today.AddDays(-11),
                CreatedBy = "seed",
                ApprovedDate = today.AddDays(-10),
                ApprovedBy = "admin@minidms.vn",
                PaymentEndDate = today.AddDays(-10),
                ConfirmDate = today.AddDays(-10),
                ConfirmBy = "admin@minidms.vn",
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "2605PMT00001",
                        CarId = "2605C64656BN7I-CKD",
                        DlrCtrNo = "HD-VS058-2026-002",
                        SOCode = "SO-202605-002",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ColorCode = "R2P/BLK",
                        Amount = 104_000_000m,
                        UnitPriceActual = 520_000_000m,
                        PMT_Percent_Current = 20m,
                        PMT_Percent_Accum = 20m,
                        PMPDAmountTotal = 104_000_000m,
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        LogLUBy = "seed"
                    }
                ]
            };
            var p2 = new PmtPayment
            {
                PaymentNo = "2606PMT00002",
                DealerCode = "DL001",
                CompanyName = "Hyundai Đông Đô (DL001)",
                PaymentType = PmtPaymentConst.PaymentType.Payment,
                PaymentTypeName = PmtPaymentConst.PaymentType.Labels[PmtPaymentConst.PaymentType.Payment],
                PaymentType_TTCORTTBL = "TTC",
                BankPaymentNo = "UNC260600002",
                TotalAmount = 293_800_000m,
                DiscountValue = 0m,
                PaymentValue = 293_800_000m,
                BankCodeSend = "VCB",
                BankNameSend = "Vietcombank",
                BankAccountSend = "001100223344",
                BankCodeReceive = "MBB",
                BankNameReceive = "MBBank HTC",
                BankAccountReceive = "999888777666",
                Funds = PmtPaymentConst.Funds.Loan,
                BankLending = "VCB",
                InterestRate = 7.5m,
                LoanPeriod = 6m,
                TransferType = PmtPaymentConst.TransferType.Ipbs,
                PaymentStatus = CarCarConst.Stage.Pending,
                Remark = "Thanh toán đặt cọc 20% xe Palisade 2606C70001LX2-CBU (chờ duyệt)",
                CreatedDate = today.AddDays(-2),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "2606PMT00002",
                        CarId = "2606C70001LX2-CBU",
                        SOCode = "SO-202606-005",
                        ModelCode = "LX2-CBU",
                        SpecCode = "PALISADE-CBU-01",
                        SpecDescription = "Palisade 2.2D Exclusive 7 chỗ",
                        ColorCode = "ABT/BRN",
                        Amount = 293_800_000m,
                        UnitPriceActual = 1_469_000_000m,
                        PMT_Percent_Current = 20m,
                        PMT_Percent_Accum = 20m,
                        PMPDAmountTotal = 293_800_000m,
                        InterestRate = 7.5m,
                        LoanPeriod = 6m,
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        LogLUBy = "seed"
                    }
                ]
            };
            db.PmtPayments.AddRange(p1, p2);
            await db.SaveChangesAsync();
        }

        // Seed mẫu DLS_Deal & PRD_PaymentReqDiscount (port 1:1 2023.3.DMS.Sales Wave 3)
        if (!await db.DlsDeals.AnyAsync())
        {
            var today = DateTime.Today;
            var d1 = new DlsDeal
            {
                DealNo = "2605DEAL00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương (VS058)",
                AreaNameDealer = "Miền Nam",
                DealNoUser = "HDBL-VS058-001",
                DlrContractNo = "HD-VS058-2026-001",
                SalesType = DlsDealConst.SalesType.RetailNormal,
                DealDate = today.AddDays(-8),
                SMCode = "TVBH01",
                DealerSaleCode = "VS058-SR01",
                DealerSaleName = "Showroom Bình Dương",
                CustomerCodeBuyer = "CTM2605001",
                BuyerName = "Nguyễn Văn Hùng",
                BuyerPhone = "0903111222",
                BuyerAddress = "120 Đại lộ Bình Dương, Thủ Dầu Một",
                BuyerProvince = "Bình Dương",
                BuyerDistrictName = "Thủ Dầu Một",
                AreaNameCus = "Miền Nam",
                BuyerGender = "Nam",
                BuyerDOB = "1988-04-12",
                CustomerCodeHolder = "CTM2605001",
                HolderName = "Nguyễn Văn Hùng",
                HolderPhone = "0903111222",
                CustomerCodeDriver = "CTM2605001",
                DriverName = "Nguyễn Văn Hùng",
                FlagPDI = CarVinConst.Flag.Active,
                PmtType = "Trả thẳng",
                CtmCareFlag = CarVinConst.Flag.Inactive,
                CreatedDate = today.AddDays(-8),
                CreatedBy = "seed",
                ApproveDTime = today.AddDays(-7),
                ApproveBy = "admin@minidms.com",
                LogLUBy = "seed",
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = "2605DEAL00001",
                        CarId = "2605C64655BN7I-CKD",
                        CtrCarId = "CTR-2605-001",
                        VIN = "RLUGT41DBST012693",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent 1.5 AT",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ActualSpec = "BN7I-STD-01",
                        ColorCode = "W3H/BLK",
                        ColorNameVN = "Trắng / Đen",
                        PlateNo = "61A-888.68",
                        Price = 515_000_000m,
                        UnitPrice = 515_000_000m,
                        DeliveryDate = today.AddDays(-7),
                        DeliveryStatus = DlsDealConst.DeliveryStatus.Approved,
                        ConfirmDate = today.AddDays(-7),
                        ConfirmBy = "admin@minidms.com",
                        FlagCurrent = CarVinConst.Flag.Active,
                        CusInvoiceNo = "HDKH-2026-001",
                        CusInvoiceDate = today.AddDays(-7),
                        OS_HDDT_InvoiceCode = "QINV-202605-001",
                        WarrantyDate = today.AddDays(-7),
                        WarrantyExpiresDate = today.AddDays(-7).AddYears(3),
                        WarrantyKM = 100000,
                        COYear = "2026",
                        LogLUBy = "seed"
                    }
                ],
                AttachFiles =
                [
                    new DlsDealAttachFile
                    {
                        DealNo = "2605DEAL00001",
                        FileIndex = 1,
                        FileName = "hoadon_2605DEAL00001.pdf",
                        DlsFileName = "BILL_2605DEAL00001.pdf",
                        FileUrl = "/files/BILL_2605DEAL00001.pdf",
                        DlsFileType = DlsDealConst.AttachFileType.Bill,
                        DlsRemark = "Hóa đơn GTGT xuất cho khách hàng",
                        LogLUBy = "seed"
                    }
                ]
            };
            db.DlsDeals.Add(d1);
            await db.SaveChangesAsync();
        }

        if (!await db.PrdPaymentReqDiscounts.AnyAsync())
        {
            var today = DateTime.Today;
            var r1 = new PrdPaymentReqDiscount
            {
                PRDiscountNo = "2605PRD00001",
                SPSRCode = "CSBH-TAXI-2026",
                DealerCode = "VS058",
                MD_DealerName = "Hyundai Bình Dương (VS058)",
                AreaCode = "MN",
                AreaRootCode = "MN",
                PRDiscountStatus = PrdDiscountConst.Status.Approve2,
                Remark = "Đề nghị hỗ trợ bảo hiểm & chiết khấu xe Accent giao tháng 05",
                CreatedDate = today.AddDays(-6),
                CreatedBy = "seed",
                Appr1Date = today.AddDays(-5),
                Appr1By = "admin@minidms.com",
                Appr2Date = today.AddDays(-4),
                Appr2By = "admin@minidms.com",
                LogLUBy = "seed",
                Details =
                [
                    new PrdPaymentReqDiscountDtl
                    {
                        PRDiscountNo = "2605PRD00001",
                        VIN = "RLUGT41DBST012693",
                        CarId = "2605C64655BN7I-CKD",
                        AmountDealerRequest = 10_000_000m,
                        AmountHTCAppr = 10_000_000m,
                        CustomerName = "Nguyễn Văn Hùng",
                        HTCApprDate = today.AddDays(-4),
                        DealNo = "2605DEAL00001",
                        DealerCode = "VS058",
                        SPSRCode = "CSBH-TAXI-2026",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ActualSpec = "BN7I-STD-01",
                        ColorCode = "W3H/BLK",
                        ColorName = "Trắng / Đen",
                        ProductionMonth = "2026-05",
                        SOCode = "SO-202605-001",
                        DlrContractNo = "HD-VS058-2026-001",
                        PlateNo = "61A-888.68",
                        CusInvoiceNo = "HDKH-2026-001",
                        CusInvoiceDate = today.AddDays(-7),
                        DeliveryDate = today.AddDays(-7),
                        UnitPriceInit = 520_000_000m,
                        UnitPriceActual = 515_000_000m,
                        AmountTotal = 515_000_000m,
                        FullName = "Nguyễn Văn Hùng",
                        ProvinceName = "Bình Dương",
                        SalesType = DlsDealConst.SalesType.RetailNormal,
                        SalesTypeName = "Bán lẻ thông thường",
                        AreaNameDealer = "Miền Nam",
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        CreatedBy = "seed",
                        LogLUBy = "seed"
                    }
                ]
            };
            var r2 = new PrdPaymentReqDiscount
            {
                PRDiscountNo = "2606PRD00002",
                SPSRCode = "CSBH-THUNG-2026",
                DealerCode = "DL002",
                MD_DealerName = "Hyundai Miền Trung (DL002)",
                AreaCode = "MT",
                AreaRootCode = "MT",
                PRDiscountStatus = PrdDiscountConst.Status.Pending,
                Remark = "Đề nghị hỗ trợ xe Mighty EX8 đóng thùng (chờ HQ duyệt cấp 1)",
                CreatedDate = today.AddDays(-2),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new PrdPaymentReqDiscountDtl
                    {
                        PRDiscountNo = "2606PRD00002",
                        VIN = "RLUHD65DBST099002",
                        CarId = "2604C50009EX8-CKD",
                        AmountDealerRequest = 15_000_000m,
                        CustomerName = "Công ty Vận tải Miền Trung",
                        DealerCode = "DL002",
                        SPSRCode = "CSBH-THUNG-2026",
                        ModelCode = "EX8-CKD",
                        SpecCode = "MIGHTY-EX8-SATXI",
                        SpecDescription = "New Mighty EX8 GTL Thùng kín",
                        ActualSpec = "MIGHTY-EX8-TKI",
                        ColorCode = "W01/GRY",
                        ProductionMonth = "2026-06",
                        UnitPriceInit = 740_000_000m,
                        UnitPriceActual = 740_000_000m,
                        AreaNameDealer = "Miền Trung",
                        FlagisHTC = CarVinConst.FlagIsHtc.HTV,
                        CreatedBy = "seed",
                        LogLUBy = "seed"
                    }
                ]
            };
            db.PrdPaymentReqDiscounts.AddRange(r1, r2);
            await db.SaveChangesAsync();
        }

        // Seed mẫu Car_DeliveryOrder (port 1:1 CarDeliveryOrderController.cs — Car_DeliveryOrder)
        if (!await db.CarDeliveryOrders.AnyAsync())
        {
            var today = DateTime.Today;
            var lxx1 = new CarDeliveryOrder
            {
                MyIdxSeq = 1,
                DeliveryOrderNo = "2605LXX00001",
                DealerCode = "VS058",
                md_DealerName = "Đại lý Bình Dương 3S (VS058)",
                md_DealerPhoneNo = "0274-3888-999",
                md_DealerFaxNo = "0274-3888-990",
                DeliveryAddress = "Số 48B Đại lộ Bình Dương, Thuận An, Bình Dương",
                TransportCompanyName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                TransportCompanyPhoneNo = "024-3999-8888",
                TransportCompanyFaxNo = "024-3999-8889",
                DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved2,
                CreatedDate = today.AddDays(-8).AddHours(9).AddMinutes(15),
                CreatedBy = "dieuphoi@vinacore.vn",
                ApprovedDate1 = today.AddDays(-8).AddHours(11).AddMinutes(20),
                ApprovedBy1 = "truongphong@vinacore.vn",
                ApprovedDate2 = today.AddDays(-7).AddHours(14).AddMinutes(40),
                ApprovedBy2 = "giamdoc@vinacore.vn",
                LogLUDateTime = today.AddDays(-7).AddHours(14).AddMinutes(40),
                LogLUBy = "giamdoc@vinacore.vn",
                Details =
                [
                    new CarDeliveryOrderDetail
                    {
                        MyIdxSeq = 1,
                        DeliveryOrderNo = "2605LXX00001",
                        CarId = "2605C64655BN7I-CKD",
                        StorageCode = "KHO-NB",
                        CVStorageCodeCurrent = "KHO-NB",
                        CVLocation = "Khu A · Ô 12",
                        DeliveryVIN = "RLUGT41DBST012693",
                        DeliveryOutDate = today.AddDays(-6),
                        DeliveryExpectedDate = today.AddDays(-5),
                        DeliveryRemark = "Xuất xe Accent từ KHO-NB cho Đại lý VS058 bằng xe lồng chuyên dụng",
                        ConfirmStatus = CarDeliveryOrderConst.Status.Approved,
                        ModelCode = "BN7I-CKD",
                        ColorCode = "W3H/BLK",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ActualSpec = "BN7I-STD-01",
                        AC_SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        VINColorCode = "W3H/BLK",
                        VIN_Color_VN_Combined = "Trắng / Đen",
                        CVEngineNo = "G4FLST123456",
                        PaymentPercent = 100m,
                        GuaranteePercent = 0m,
                        BankCode = "VCB",
                        PMGBankGuaranteeNo = "BL-VCB-2026-0001",
                        OSOSOCode = "SO-202605-001",
                        UnitPriceActual = 515_000_000m,
                        cdo_ApprovedDate2 = today.AddDays(-7).AddHours(14).AddMinutes(40),
                        LogLUDateTime = today.AddDays(-7).AddHours(14).AddMinutes(40),
                        LogLUBy = "giamdoc@vinacore.vn"
                    }
                ]
            };
            db.CarDeliveryOrders.Add(lxx1);
            await db.SaveChangesAsync();
        }

        // Seed mẫu Sto_TranspReq (port 1:1 StoTranspReqController.cs — Sto_TranspReq)
        if (!await db.StoTranspReqs.AnyAsync())
        {
            var today = DateTime.Today;
            var ycvt1 = new StoTranspReq
            {
                TranspReqNo = "2605YCVT00001",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                TransportContractNo = "HDVT-2026-01",
                MTSTransportContractNo = "HDVT-2026-01",
                TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
                TranspReqStatus = StoTranspReqConst.Status.Approved,
                ApprovedDate = today.AddDays(-6),
                ApprovedBy = "admin@minidms.com",
                FDealerCode = "HTCVN",
                Remark = "Yêu cầu vận tải xe Accent từ KHO-NB đến Đại lý VS058",
                CreatedDate = today.AddDays(-6),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new StoTranspReqDtl
                    {
                        TranspReqNo = "2605YCVT00001",
                        TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
                        RefOrdNo = "2605LXX00001",
                        VIN = "RLUGT41DBST012693",
                        CarId = "2605C64655BN7I-CKD",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        AC_SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        CVEngineNo = "G4FLST123456",
                        CVColorCode = "W3H/BLK",
                        CCDealerCode = "VS058",
                        CDODStorageCode = "KHO-NB",
                        TranspReqDtlStatus = StoTranspReqConst.Status.Approved,
                        CVSpecCode = "BN7I-STD-01",
                        CVModelCode = "BN7I-CKD",
                        TStorageCode = "OTHER",
                        FProvinceCode = "NBI",
                        TProvinceCode = "BDG",
                        LogLUBy = "seed"
                    }
                ]
            };
            db.StoTranspReqs.Add(ycvt1);
            await db.SaveChangesAsync();
        }

        // Seed mẫu DMS40_Ord_SalesOrderRoot (port 1:1 OrdSalesOrderRootController.cs — DMS40_Ord_SalesOrderRoot)
        if (!await db.OrdSalesOrderRoots.AnyAsync())
        {
            var today = DateTime.Today;
            var so1 = new OrdSalesOrderRoot
            {
                SORCode = "2605SOP00001",
                SOType = OrdSalesOrderRootConst.SOType.Plan,
                SOTypeName = "Đơn hàng kế hoạch",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương (VS058)",
                CompanyName = "Công ty CP Ô tô Hyundai Bình Dương",
                ContactName = "Trần Minh Tuấn",
                PhoneNo = "0274-3888999",
                TaxCode = "3702123456",
                CompanyAddress = "Số 48B Đại lộ Bình Dương, Thuận An, Bình Dương",
                AreaCode = "MN",
                AreaName = "Miền Nam",
                HTCStaffInCharge = "Nguyễn Lan Anh",
                SPCode = "CSC",
                MonthOrder = "2026-05",
                OrderMonth = "2026-05",
                ProductionMonth = "2026-06",
                ExpectedMonth = "2026-07",
                ExpectTime = "2026-07",
                OrderDate = today.AddDays(-15),
                SORStatus = OrdSalesOrderRootConst.Status.Approved,
                CreateDTime = today.AddDays(-15),
                CreateBy = "seed",
                ApprDTime = today.AddDays(-14),
                ApprBy = "admin@minidms.com",
                LogLUBy = "seed",
                Details =
                [
                    new OrdSalesOrderRootDetail
                    {
                        SORCode = "2605SOP00001",
                        SpecCode = "BN7I-STD-01",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent 1.5 AT",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        OCNDescription = "STD-01",
                        ColorCode = "W3H/BLK",
                        Color_Int_Ext_VN = "Trắng / Đen",
                        Color_Int_Ext_EN = "White / Black",
                        QuotaCode = "QT-2026-05",
                        UnitPriceInit = 515_000_000m,
                        UnitPrice = 515_000_000m,
                        RequestedQuantity = 5,
                        Approved1Quantity = 5,
                        Approved1Date = today.AddDays(-14),
                        Approved1QuantityTotal = 5,
                        QtyRemain = 0,
                        TotalAmount = 2_575_000_000m,
                        Remark = "Đơn hàng kế hoạch tháng 05/2026",
                        LogLUBy = "seed"
                    }
                ]
            };
            db.OrdSalesOrderRoots.Add(so1);
            await db.SaveChangesAsync();
        }

        // Seed mẫu DMS40_CT_DealerContract (port 1:1 CTDealerContractController.cs — CT_DealerContract)
        if (!await db.CtDealerContracts.AnyAsync())
        {
            var today = DateTime.Today;
            var ctr1 = new CtDealerContract
            {
                DlrCtrNo = "HD-VS058-2026-001",
                DCPType = CtDealerContractConst.DcpType.DepositAndGuarantee,
                DealerCode = "VS058",
                BankCodeMD = "TCB",
                BankNameMD = "Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)",
                ContractDate = today.AddDays(-12),
                TotalAmount = 515_000_000m,
                FileName = "HD_VS058_2026_001_20260515_101500.pdf",
                FilePath = "/files/contracts/HD_VS058_2026_001_20260515_101500.pdf",
                FileUrl = "/files/contracts/HD_VS058_2026_001_20260515_101500.pdf",
                FlagDlrCtrAdjust = "0",
                DlrSignStatus = CtDealerContractConst.SignStatus.Approved,
                HTCSignStatus = CtDealerContractConst.SignStatus.Approved2,
                DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Signed,
                DepositPercent = 20m,
                GuaranteePercent = 80m,
                GuaranteeDays = 30,
                DepositDutyEndDays = 7,
                GuaranteeEndDays = 15,
                DutyCompletePercent = 100m,
                Remark = "Hợp đồng mua bán xe Accent tháng 05/2026",
                CreateDTime = today.AddDays(-12),
                CreateBy = "seed",
                DlrApprDTime = today.AddDays(-11),
                DlrApprBy = "sales@minidms.com",
                HTCAppr1DTime = today.AddDays(-11),
                HTCAppr1By = "admin@minidms.com",
                HTCAppr2DTime = today.AddDays(-10),
                HTCAppr2By = "admin@minidms.com",
                LogLUBy = "seed",
                Details =
                [
                    new CtDealerContractDetail
                    {
                        DlrCtrNo = "HD-VS058-2026-001",
                        CarId = "2605C64655BN7I-CKD",
                        SOCode = "SO-202605-001",
                        OSOSOType = "P",
                        OSODApprovedDate = today.AddDays(-14),
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent 1.5 AT",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ColorCode = "W3H/BLK",
                        Color_Int_Ext_VN = "Trắng / Đen",
                        Color_Int_Ext_EN = "White / Black",
                        OriginNo = "TK-2026-10001",
                        ProductionYear = "2026",
                        UnitPrice = 515_000_000m,
                        UnitPriceActual = 515_000_000m,
                        AssemblyStatus = "CKD",
                        NumberOfSeats = "5",
                        SeatNumber = "5",
                        Source = "Việt Nam",
                        Quantity = 1,
                        TotalMoney = 515_000_000m,
                        DlrCtrStatusDtl = CtDealerContractConst.DlrCtrStatus.Signed,
                        Remark = "Xe đã giao đủ chứng từ",
                        LogLUBy = "seed"
                    }
                ]
            };
            db.CtDealerContracts.Add(ctr1);
            await db.SaveChangesAsync();
        }

        // Seed mẫu Sto_DlvMinutes (port 1:1 StoDlvMinutesController.cs — Sto_DlvMinutes)
        if (!await db.StoDlvMinutes.AnyAsync())
        {
            var today = DateTime.Today;
            db.StoDlvMinutes.Add(new StoDlvMinutes
            {
                DlvMnNo = "2605BBGN00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương (VS058)",
                FDealerCode = "HTCVN",
                VIN = "RLUGT41DBST012693",
                CarId = "2605C64655BN7I-CKD",
                TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
                RefOrdNo = "2605LXX00001",
                TranspReqNo = "2605YCVT00001",
                TransporterCode = "VCTRANS",
                TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                PlateNo = "30H-888.66",
                DriverId = "037090001234",
                DriverName = "Nguyễn Văn Tài",
                DriverFullName = "Nguyễn Văn Tài",
                DlvStartDate = today.AddDays(-5),
                ExpectedDlvEndDate = today.AddDays(-2),
                FDlvMnStatus = StoDlvMinutesConst.Status.Approved,
                FApprovedDate = today.AddDays(-5),
                FApprovedBy = "admin@minidms.com",
                TDlvMnStatus = StoDlvMinutesConst.Status.Pending,
                FStorageCode = "KHO-NB",
                TStorageCode = "OTHER",
                FProvinceCode = "NBI",
                FDistrictCode = "GV",
                TProvinceCode = "BDG",
                TDistrictCode = "TA",
                ProvinceNameFrom = "Ninh Bình",
                DistrictNameFrom = "Gia Viễn",
                ProvinceNameTo = "Bình Dương",
                DistrictNameTo = "Thuận An",
                FAddress = "KCN Gián Khẩu, Gia Viễn, Ninh Bình",
                TAddress = "Số 48B Đại lộ Bình Dương, Thuận An, Bình Dương",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                EngineNo = "G4FLST123456",
                ColorCode = "W3H/BLK",
                mcc_ColorName = "Trắng / Đen",
                TFVCode = "FEE-MN-01",
                TFValSys = 6_500_000m,
                TFValReal = 6_500_000m,
                CreatedDate = today.AddDays(-5),
                CreatedBy = "seed",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Req_RequestInvoice (port 1:1 ReqRequestInvoiceController.cs — Req_RequestInvoice)
        if (!await db.ReqRequestInvoices.AnyAsync())
        {
            var today = DateTime.Today;
            db.ReqRequestInvoices.Add(new ReqRequestInvoice
            {
                ReqInvoiceNo = "2605XHD00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương (VS058)",
                ReqInvoiceType = ReqRequestInvoiceConst.InvoiceType.Base,
                ReqInvoiceTypeName = "Hóa đơn gốc",
                ReqInvoiceExportType = ReqRequestInvoiceConst.ExportType.Before,
                DlrContractNo = "HD-VS058-2026-001",
                SalesType = DlsDealConst.SalesType.RetailNormal,
                CustomerCode = "KH-BL-001",
                CustomerName = "Nguyễn Văn Hùng",
                CustomerType = "INDIVIDUAL",
                CustomerTypeName = "Cá nhân",
                CustomerAddress = "123 Đại lộ Bình Dương, Thuận An, Bình Dương",
                CustomerEmail = "hung.nguyen@example.com",
                CustomerPhone = "0909123456",
                MST = "074090001122",
                TInvoiceCode = "1C26TYY",
                InvoiceCode = "QINV-202605-001",
                InvoiceNo = "0000123",
                InvoiceDate = today.AddDays(-7),
                InvoiceSign = "1",
                FormNo = "1C26TYY",
                InvoiceStatus = ReqRequestInvoiceConst.InvoiceStatus.Issued,
                InvoiceStatusName = "Đã phát hành",
                ReqInvoiceStatus = ReqRequestInvoiceConst.Status.Issued,
                ReqInvoiceStatusName = "Đã phát hành",
                FlagInvoice = "1",
                FlagIsQInvoice = "1",
                FlagPDI = "1",
                QtyCtrCarId = 1,
                TotalTPBeforeVAT = 468_181_818m,
                TotalValVAT = 46_818_182m,
                TotalTPAfterVAT = 515_000_000m,
                CreateDTime = today.AddDays(-7),
                CreateBy = "seed",
                InvoiceDTime = today.AddDays(-7),
                InvoiceBy = "sales@minidms.com",
                IssuedDTime = today.AddDays(-7),
                IssuedBy = "admin@minidms.com",
                LogLUBy = "seed",
                Details =
                [
                    new ReqRequestInvoiceDtl
                    {
                        ReqInvoiceNo = "2605XHD00001",
                        CtrCarId = "CTR-2605-001",
                        VIN = "RLUGT41DBST012693",
                        BrandName = "HYUNDAI",
                        CarType = "CKD",
                        UPBeforeVAT = 468_181_818m,
                        VAT = 10m,
                        ValVAT = 46_818_182m,
                        UPAfterVAT = 515_000_000m,
                        ReqInvoiceDtlStatus = ReqRequestInvoiceConst.Status.Issued,
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent 1.5 AT",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        ColorCode = "W3H/BLK",
                        ColorName = "Trắng / Đen",
                        EngineNo = "G4FLST123456",
                        NumberOfSeats = "5",
                        ProductionYearActual = "2026",
                        FGFormNo = "PXX-2026-001",
                        VINInfo = "PXX-2026-001",
                        LogLUBy = "seed"
                    }
                ],
                Products =
                [
                    new ReqRequestInvoicePrd
                    {
                        ReqInvoiceNo = "2605XHD00001",
                        Idx = 1,
                        ProductCode = "PK-PHIMCACHNHIET",
                        ProductName = "Dán phim cách nhiệt 3M",
                        Unit = "Bộ",
                        Qty = 1m,
                        VAT = 10m,
                        UP = 5_000_000m,
                        TPBeforeVAT = 5_000_000m,
                        ValVAT = 500_000m,
                        TPAfterVAT = 5_500_000m,
                        FlagIsProduct = "1",
                        FlagIsDiscount = "0",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 6 #1: Mst_SalesMan (port 1:1 MstSalesManController.cs — Mst_SalesMan)
        if (!await db.MstSalesMen.AnyAsync())
        {
            db.MstSalesMen.Add(new MstSalesMan
            {
                SMCode = "SM-VS058-001",
                SMHyundaiCode = "HTC-TVBH-001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương (VS058)",
                SMName = "Nguyễn Văn Minh",
                SMGender = MstSalesManConst.Gender.Nam,
                SMDateOfBirth = new DateTime(1994, 5, 12),
                SMPhoneNo = "0909112233",
                SMEmail = "minh.nv@hyundaibinhduong.vn",
                IdentityCardNo = "079094001234",
                SMAddress = "Số 12 Đại lộ Bình Dương, Thủ Dầu Một",
                ProvinceCode = "74",
                ProvinceName = "Bình Dương",
                QualificationCode = "DH",
                QualificationName = "Đại học",
                SMSpecialized = "Quản trị kinh doanh",
                SMYearExperence = "5",
                SMStartDate = DateTime.Today.AddYears(-2),
                DepartmentCode = "KD",
                DepartmentName = "Phòng Kinh Doanh",
                SMPosition = "NV",
                SMPostionCode = "TVBH",
                PositionDesc = "Tư vấn bán hàng",
                SMType = MstSalesManConst.SalesManType.TVBH,
                SMTypeName = "Tư vấn bán hàng",
                CertificateCode = "HTC-CERT-2026",
                SMStatus = MstSalesManConst.Status.ChinhThuc,
                FlagActive = "1",
                Total_Certificate = 1,
                DealerSaleCode = "VS058-01",
                DealerSaleName = "Showroom 3S Thủ Dầu Một",
                LogLUBy = "seed",
                Certificates =
                [
                    new MstSalesManCertificate
                    {
                        SMCerNo = "SMC-2026-0001",
                        SMCode = "SM-VS058-001",
                        SMHyundaiCode = "HTC-TVBH-001",
                        SMName = "Nguyễn Văn Minh",
                        DepartmentCode = "KD",
                        SMType = MstSalesManConst.SalesManType.TVBH,
                        DealerCode = "VS058",
                        CertificateCode = "HTC-CERT-2026",
                        CertificateName = "Chứng chỉ Tư vấn Bán hàng Chuẩn Hyundai",
                        EffStartCertificate = DateTime.Today.AddMonths(-6),
                        EffEndCertificate = DateTime.Today.AddYears(2)
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 6 #2: Plan_EstimateOrder (port 1:1 PlanEstimateOrderController.cs — Plan_EstimateOrder)
        if (!await db.PlanEstimateOrders.AnyAsync())
        {
            var curMonth = DateTime.Today.ToString("yyyy-MM");
            db.PlanEstimateOrders.Add(new PlanEstimateOrder
            {
                PLEOrdNo = "2605PLE00001",
                DealerCode = "VS058",
                MonthEstimate = curMonth,
                BusinessPlanCode = "BPL-2026-VS058",
                CreatedDTime = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "seed",
                PLEOrdStatus = PlanEstimateOrderConst.Status.Pending,
                Remark = "Kế hoạch dự kiến đặt hàng tháng hiện tại",
                LogLUBy = "seed",
                Details =
                [
                    new PlanEstimateOrderDtl
                    {
                        PLEOrdNo = "2605PLE00001",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        MCS_SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        QtySellCustomer = 12,
                        QtyInStock = 4,
                        QtyOnWay = 2,
                        QtyBOChuaXuatKho = 3,
                        QtyEOrdN1 = 15,
                        QtyESellCusN0 = 10,
                        QtyESellCusN1 = 14,
                        QtyESellCusN2 = 16,
                        QtyESellCusN3 = 18,
                        PLEOrdDtlStatus = PlanEstimateOrderConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 6 #3: SPL_SalesPolicyMst (port 1:1 SPLSalesPolicyMstController.cs — SPL_SalesPolicyMst)
        if (!await db.SplSalesPolicyMsts.AnyAsync())
        {
            db.SplSalesPolicyMsts.Add(new SplSalesPolicyMst
            {
                SPSRCode = "SPL-2026-001",
                SPNo = "QD-102/2026/HTV",
                StartDate = DateTime.Today.AddDays(-15),
                EndDate = DateTime.Today.AddMonths(2),
                SPSRType = SplSalesPolicyConst.PolicyType.Moi,
                FormBusinessSupportCode = "HTBL",
                Remark = "Chính sách hỗ trợ bán lẻ Accent & Creta Q2/2026",
                FlagMstValid = SplSalesPolicyConst.ValidFlag.Valid,
                FlagActive = "1",
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new SplSalesPolicyMstDetail
                    {
                        SPSRCode = "SPL-2026-001",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        AmountSupport = 15_000_000m,
                        YearOfManufacture = "2026",
                        Remark = "Hỗ trợ lệ phí trước bạ",
                        CreatedBy = "seed",
                        LogLUBy = "seed"
                    }
                ],
                DealerDetails =
                [
                    new SplSalesPolicyMstDetailDealer
                    {
                        SPSRCode = "SPL-2026-001",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        DealerCode = "VS058",
                        AmountSupport = 18_000_000m,
                        YearOfManufacture = "2026",
                        Remark = "Mức hỗ trợ riêng đại lý VS058",
                        CreatedBy = "seed",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 6 #4: Pmt_PaymentPDI (port 1:1 PmtPaymentPDIController.cs — Pmt_PaymentPDI)
        if (!await db.PmtPaymentPdis.AnyAsync())
        {
            var endPrev = DateTime.Today.AddDays(-10);
            var startPrev = endPrev.AddDays(-14);
            db.PmtPaymentPdis.Add(new PmtPaymentPdi
            {
                PmtPDINo = "2605PDI00001",
                PmtMonth = new DateTime(endPrev.Year, endPrev.Month, 1),
                CreateDTime = DateTime.UtcNow.AddDays(-9),
                CreateBy = "seed",
                PmtPeriodStartDTime = startPrev,
                PmtPeriodEndDTime = endPrev,
                VAT = 10m,
                PDINTotalAmount = 350_000m,
                PDIXTotalAmount = 450_000m,
                PDITotalAmount = 800_000m,
                RXTotalAmount = 150_000m,
                HTVSignStatus = PmtPaymentPdiConst.SignStatus.Approved,
                HTVSignDTime = DateTime.UtcNow.AddDays(-8),
                HTVSignBy = "htv_admin",
                TCMSSignStatus = PmtPaymentPdiConst.SignStatus.Approved,
                TCMSSignDTime = DateTime.UtcNow.AddDays(-8),
                TCMSSignBy = "tcms_admin",
                PmtPDIStatus = PmtPaymentPdiConst.Status.Finished,
                App1DTime = DateTime.UtcNow.AddDays(-9),
                App1By = "seed",
                App2DTime = DateTime.UtcNow.AddDays(-8),
                App2By = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentPdiDetail
                    {
                        PmtPDINo = "2605PDI00001",
                        VIN = "RLUGT41DBST012693",
                        CarId = "CAR-2026-001",
                        StorageCodeInit = "KHO-NB",
                        StorageDateInit = startPrev,
                        StorageCodeOut = "KHO-NB",
                        StorageDateOut = endPrev,
                        DealerCode = "VS058",
                        PDINAmount = 350_000m,
                        PDIXAmount = 450_000m,
                        PDIAmount = 800_000m,
                        RXAmount = 150_000m,
                        TotalAmount = 950_000m,
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        ActualSpec = "BN7I-STD-01",
                        ActualSpecDescription = "Accent 1.5 AT",
                        ColorCode = "W3H/BLK",
                        ColorExtNameVN = "Trắng",
                        AssemblyStatus = "CKD",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 6 #5: VAT_HTCInvoice (port 1:1 VATHTCInvoiceController.cs — VAT_HTCInvoice)
        if (!await db.VatHtcInvoices.AnyAsync())
        {
            db.VatHtcInvoices.Add(new VatHtcInvoice
            {
                HTCInvoiceCode = "2605HTCIV00001",
                DealerCode = "VS058",
                CreatedDate = DateTime.UtcNow.AddDays(-5),
                CreatedBy = "seed",
                VatHTCStatus = VatHtcInvoiceConst.Status.Finished,
                InvoiceIDCode = "1C26THT",
                InvoiceIDType = "HTC",
                HTCInvoiceNo = "0000128",
                HTCInvoiceDate = DateTime.Today.AddDays(-5),
                VAT = 10m,
                BankCode = "TCB",
                BankName = "Techcombank",
                Buyer_Company = "Công ty TNHH Hyundai Bình Dương",
                Buyer_Address = "Số 12 Đại lộ Bình Dương",
                Buyer_Tax = "3700123456",
                Buyer_Payment = "CK",
                ApprovedDate = DateTime.UtcNow.AddDays(-5),
                ApprovedBy = "seed",
                SourceInvoiceCode = VatHtcInvoiceConst.SourceCode.InvoiceRoot,
                SourceInvoiceName = "Hóa đơn gốc",
                InvoiceAdjType = VatHtcInvoiceConst.AdjType.Normal,
                OS_HDDT_InvoiceCode = "HTC-SEARCH-2605-001",
                FlagView = "1",
                TInvoiceCode = "01GTKT0/001",
                FlagisHTC = VatHtcInvoiceConst.FlagHtc.HTC,
                CongTien_Hang = 468_181_818m,
                CongTien_ThueGTGT = 46_818_182m,
                CongTien_TT = 515_000_000m,
                LogLUBy = "seed",
                Details =
                [
                    new VatHtcInvoiceDetail
                    {
                        HTCInvoiceCode = "2605HTCIV00001",
                        VIN = "RLUGT41DBST012693",
                        BankCode = "TCB",
                        HTCUnitPrice = 515_000_000m,
                        HTCVAT = 10m,
                        DonGia = 468_181_818m,
                        TienThueGTGT = 46_818_182m,
                        UnitPriceNew = 515_000_000m,
                        BrandName = "HYUNDAI",
                        CarType = "Xe ô tô con 5 chỗ",
                        HTCStatusDetail = VatHtcInvoiceConst.Status.Finished,
                        ApprovedDate = DateTime.UtcNow.AddDays(-5),
                        ApprovedBy = "seed",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        ActualSpec = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        EngineNo = "G4FLST123456",
                        OSO_SOCode = "SO-2026-001",
                        TInvoicePrice = 510_000_000m,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 6 #6: Car_DocReqList (port 1:1 CarDocReqListController.cs — Car_DocReqList)
        if (!await db.CarDocReqLists.AnyAsync())
        {
            db.CarDocReqLists.Add(new CarDocReqList
            {
                DRListCode = "2605DRL00001",
                VIN = "RLUGT41DBST012693",
                CreatedDate = DateTime.UtcNow.AddDays(-4),
                CreatedBy = "seed",
                DRListStatus = CarDocReqListConst.Status.Approved2,
                ApprovedDate1 = DateTime.UtcNow.AddDays(-4),
                ApprovedBy1 = "seed",
                ApprovedDate2 = DateTime.UtcNow.AddDays(-4),
                ApprovedBy2 = "seed",
                TypeCRR = CarDocReqListConst.DocReqType.Normal,
                Remark = "Đề nghị cấp hồ sơ xe lô tháng 5",
                LogLUBy = "seed",
                Details =
                [
                    new CarDocReqDtl
                    {
                        DRListCode = "2605DRL00001",
                        VIN = "RLUGT41DBST012693",
                        CarId = "CAR-2026-001",
                        DealerCode = "VS058",
                        DRDtlStatus = CarDocReqListConst.Status.Approved2,
                        ApprovedDate1 = DateTime.UtcNow.AddDays(-4),
                        ApprovedBy1 = "seed",
                        ApprovedDate2 = DateTime.UtcNow.AddDays(-4),
                        ApprovedBy2 = "seed",
                        BankApprStatus = "A",
                        BankApprDTime = DateTime.UtcNow.AddDays(-4),
                        BankApprBy = "seed",
                        DealerCodeRecieve = "VS058",
                        DealerNameRecieve = "Hyundai Bình Dương",
                        SOCode = "SO-2026-001",
                        ModelCode = "BN7I-CKD",
                        AC_SpecDescription = "Accent 1.5 AT",
                        BankCode = "TCB",
                        BankName = "Techcombank",
                        Grt_Percent = 100m,
                        DutyCompleted_Percent = 100m,
                        Payment_Percent = 100m,
                        UnitPriceActual = 515_000_000m,
                        HTCInvoiceNo = "0000128",
                        HTCInvoiceDate = DateTime.Today.AddDays(-5),
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 7 #1: CT_ContractOversea, CT_LC, CT_PackingList, CT_TKHQ
        if (!await db.CtContractOverseas.AnyAsync())
        {
            db.CtContractOverseas.Add(new CtContractOversea
            {
                ContractNo = "HDN-2026-001",
                CreatedDate = DateTime.UtcNow.AddDays(-25),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new CtContractOverseaDetail
                    {
                        ContractNo = "HDN-2026-001",
                        RefNo = "PI-2026-001",
                        LCTemp = "LCT-2026-001",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        ColorCode = "W3H/BLK",
                        Quantity = 10,
                        PortCode = "HP",
                        PlantCode = "HTMV",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        if (!await db.CtLcs.AnyAsync())
        {
            db.CtLcs.Add(new CtLc
            {
                LCNo = "LC-2026-001",
                ContractNo = "HDN-2026-001",
                BankName = "Ngân hàng TMCP Kỹ Thương Việt Nam (Techcombank)",
                CreatedDate = DateTime.UtcNow.AddDays(-22),
                CreatedBy = "seed",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.CtPackingLists.AnyAsync())
        {
            db.CtPackingLists.Add(new CtPackingList
            {
                PackingListNo = "PL-2026-001",
                ContractNo = "HDN-2026-001",
                LCNo = "LC-2026-001",
                DeclarationNo = "TK-2026-10001",
                PortCode = "HP",
                CreatedDate = DateTime.UtcNow.AddDays(-18),
                CreatedBy = "seed",
                ShippingDateStart = DateTime.Today.AddDays(-18),
                ShippingDateEndExpected = DateTime.Today.AddDays(-15),
                ShippingDateEnd = DateTime.Today.AddDays(-15),
                PLType = CtPackingListConst.PLType.HMC,
                PLStatus = CtPackingListConst.PLStatus.Approved,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.CtTkhqs.AnyAsync())
        {
            db.CtTkhqs.Add(new CtTkhq
            {
                DeclarationNo = "TK-2026-10001",
                PortCode = "HP",
                OpenDate = DateTime.Today.AddDays(-16),
                TaxPaymentDate = DateTime.Today.AddDays(-15),
                Remark = "Tờ khai lô CBU đợt 1 tháng 5",
                CreatedDate = DateTime.UtcNow.AddDays(-16),
                CreatedBy = "seed",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 7 #2: BPL_BusinessPlan
        if (!await db.BplBusinessPlans.AnyAsync())
        {
            db.BplBusinessPlans.Add(new BplBusinessPlan
            {
                BusinessPlanCode = "2605BPL00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                YearPlan = "2026",
                BusinessPlanStatus = BplBusinessPlanConst.Status.Approve2,
                Version = BplBusinessPlanConst.VersionPlan.Actual,
                TimesPlan = 1,
                AreaNameDealer = "Miền Nam",
                HTCStaffInCharge = "Nguyễn Văn A",
                CreatedDTime = DateTime.UtcNow.AddDays(-30),
                CreatedBy = "seed",
                Appr1DTime = DateTime.UtcNow.AddDays(-29),
                Appr1By = "seed",
                Appr2DTime = DateTime.UtcNow.AddDays(-28),
                Appr2By = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new BplBusinessPlanDtl
                    {
                        BusinessPlanCode = "2605BPL00001",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        YearPlan = "2026",
                        BusinessPlanDtlStatus = BplBusinessPlanConst.Status.Approve,
                        VersionDtl = BplBusinessPlanConst.VersionPlan.Actual,
                        Rtl_TotalQtyDeal = 120,
                        Rtl_QtyM1 = 10, Rtl_QtyM2 = 10, Rtl_QtyM3 = 12, Rtl_QtyM4 = 12,
                        Rtl_QtyM5 = 14, Rtl_QtyM6 = 14, Rtl_QtyM7 = 12, Rtl_QtyM8 = 12,
                        Rtl_QtyM9 = 14, Rtl_QtyM10 = 15, Rtl_QtyM11 = 15, Rtl_QtyM12 = 18,
                        Ord_QtyM1 = 12, Ord_QtyM2 = 10, Ord_QtyM3 = 12, Ord_QtyM4 = 12,
                        Ord_QtyM5 = 15, Ord_QtyM6 = 15, Ord_QtyM7 = 12, Ord_QtyM8 = 12,
                        Ord_QtyM9 = 15, Ord_QtyM10 = 15, Ord_QtyM11 = 16, Ord_QtyM12 = 18,
                        BO_TotalQtyBO = 5,
                        BO_QtyM1 = 2, BO_QtyM2 = 2, BO_QtyM3 = 2, BO_QtyM4 = 2,
                        BO_QtyM5 = 3, BO_QtyM6 = 3, BO_QtyM7 = 3, BO_QtyM8 = 3,
                        BO_QtyM9 = 4, BO_QtyM10 = 4, BO_QtyM11 = 4, BO_QtyM12 = 4,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 7 #3: Auto_MapVIN
        if (!await db.AutoMapVins.AnyAsync())
        {
            db.AutoMapVins.Add(new AutoMapVin
            {
                MyIdxSeq = 1,
                ATMVNo = "2605ATMV00001",
                ATMVType = AutoMapVinConst.AtmvType.Normal,
                CreateDTime = DateTime.UtcNow.AddDays(-10),
                CreateBy = "seed",
                ProcessDTime = DateTime.UtcNow.AddDays(-10),
                LogLUBy = "seed",
                DetailsCar =
                [
                    new AutoMapVinCarCar
                    {
                        MyIdxSeq = 1,
                        ATMVNo = "2605ATMV00001",
                        CarId = "CAR-2026-001",
                        DealerCode = "VS058",
                        SOCode = "SO-2026-001",
                        SpecCode = "BN7I-STD-01",
                        ModelCode = "BN7I-CKD",
                        ColorCode = "W3H/BLK",
                        VIN = "RLUGT41DBST012693",
                        DemandType = "DEMAND1",
                        StorageCode = "KHO-NB",
                        LogLUBy = "seed"
                    }
                ],
                DetailsVin =
                [
                    new AutoMapVinCarVin
                    {
                        MyIdxSeq = 1,
                        ATMVNo = "2605ATMV00001",
                        VIN = "RLUGT41DBST012693",
                        SpecCode = "BN7I-STD-01",
                        ModelCode = "BN7I-CKD",
                        ColorCode = "W3H/BLK",
                        ProductionMonth = "2026-05",
                        StorageCodeCurrent = "KHO-NB",
                        LogLUBy = "seed"
                    }
                ],
                HistoryCar =
                [
                    new AutoMapVinCarCarHist
                    {
                        MyIdxSeq = 1,
                        AutoID = 1,
                        RoundID = 1,
                        ATMVHistType = AutoMapVinConst.AtmvType.Normal,
                        ATMVNo = "2605ATMV00001",
                        CarID = "CAR-2026-001",
                        DealerCode = "VS058",
                        SOCode = "SO-2026-001",
                        SpecCode = "BN7I-STD-01",
                        ModelCode = "BN7I-CKD",
                        ColorCode = "W3H/BLK",
                        VIN = "RLUGT41DBST012693",
                        DemandType = "DEMAND1",
                        StorageCode = "KHO-NB",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 7 #4: Car_BankBillMinutes (nếu đã có PmtGuarantee)
        if (!await db.CarBankBillMinutes.AnyAsync())
        {
            db.CarBankBillMinutes.Add(new CarBankBillMinutes
            {
                BankBillMnNo = "2605BBM00001",
                BankGuarenteeCode = "TCB",
                BankCode = "TCB",
                MB_BankName = "Techcombank",
                BankBillDate = DateTime.Today.AddDays(-4),
                BankBillReciveDate = DateTime.Today.AddDays(-3),
                Remark = "Biên bản bàn giao hối phiếu lô tháng 5",
                CreatedDateTime = DateTime.UtcNow.AddDays(-4),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new CarBankBillMinutesDtl
                    {
                        BankBillMnNo = "2605BBM00001",
                        VIN = "RLUGT41DBST012693",
                        CarId = "CAR-2026-001",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        EngineNo = "G4FLST123456",
                        DeclarationNo = "TK-2026-10001",
                        GuaranteeBankCode = "TCB",
                        GuaranteeNo = "BL-2026-001",
                        BankGuaranteeNo = "TCB-BL-260501",
                        HTCInvoiceNo = "0000128",
                        HTCInvoiceDate = DateTime.Today.AddDays(-5),
                        MD_CompanyName = "Công ty TNHH Hyundai Bình Dương",
                        MD_DealerName = "Hyundai Bình Dương",
                        ClaimAmount = 515_000_000m,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 8 #1: DMS40_FnExp_Calc_FnExp_PmDc
        if (!await db.Dms40FnExpCalcFnExpPmDcs.AnyAsync())
        {
            var today = DateTime.Today;
            db.Dms40FnExpCalcFnExpPmDcs.Add(new Dms40FnExpCalcFnExpPmDc
            {
                CaNo = "VS058-2605CA001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                CAName = "Bảng tính CPTC/CKTT tháng 05/2026",
                TermFrom = today.AddDays(-15),
                TermTo = today,
                TermPrevFrom = today.AddDays(-45),
                TermPrevTo = today.AddDays(-16),
                FnExpPercent = 8.5m,
                PmtDsTCGPercent = 4.2m,
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                DlrSignStatus = CalcFnExpPmDcConst.SignStatus.Pending,
                HTCSignStatus = CalcFnExpPmDcConst.SignStatus.Pending,
                FnExpStatus = CalcFnExpPmDcConst.FnExpStatus.NotSign,
                CreateDTime = DateTime.UtcNow.AddDays(-1),
                CreateBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new Dms40FnExpCalcFnExpPmDcDtl
                    {
                        CaNo = "VS058-2605CA001",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST012693",
                        DealerCode = "VS058",
                        SOCode = "SO-202605-001",
                        ModelCode = "BN7I-CKD",
                        SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        AssemblyStatus = CarCarConst.AssemblyStatus.CKD,
                        FlagEarlyCancel = CarVinConst.Flag.Inactive,
                        UnitPriceActual = 515_000_000m,
                        SodApprovedDate = today.AddDays(-24),
                        SodDepositDutyEndDate = today.AddDays(-20),
                        TotalCompletedDate = today.AddDays(-10),
                        DateStart = today.AddDays(-18),
                        DateEnd = today.AddDays(-5),
                        TermActual = 13,
                        FnDepositCountDate = 5,
                        FnDepositAmount = 600_000m,
                        FnGrtCountDate = 3,
                        FnGrtAmount = 360_000m,
                        FnTotalAmount = 960_000m,
                        PDCountDate = 4,
                        PDAmount = 235_000m,
                        FnExpStatusDtl = CalcFnExpPmDcConst.SignStatus.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 8 #2: Car_DocReqTCGList
        if (!await db.CarDocReqTcgLists.AnyAsync())
        {
            db.CarDocReqTcgLists.Add(new CarDocReqTcgList
            {
                DRTCGListCode = "2605DRT00001",
                CreatedDate = DateTime.UtcNow.AddDays(-3),
                CreatedBy = "seed",
                DRTCGListStatus = CarDocReqTcgConst.Status.Approved2,
                ApprovedDate1 = DateTime.UtcNow.AddDays(-2),
                ApprovedBy1 = "seed",
                ApprovedDate2 = DateTime.UtcNow.AddDays(-2),
                ApprovedBy2 = "seed",
                TypeCRR = CarDocReqTcgConst.TypeCrrDealerTcg,
                Remark = "Đề nghị cấp giấy tờ TCG lô tháng 5",
                LogLUBy = "seed",
                Details =
                [
                    new CarDocReqTcgDtl
                    {
                        DRTCGListCode = "2605DRT00001",
                        VIN = "RLUGT41DBST012693",
                        CarId = "2605C64655BN7I-CKD",
                        DealerCode = "VS058",
                        DRTCGDtlStatus = CarDocReqTcgConst.Status.Approved2,
                        ApprovedDate1 = DateTime.UtcNow.AddDays(-2),
                        ApprovedBy1 = "seed",
                        ApprovedDate2 = DateTime.UtcNow.AddDays(-2),
                        ApprovedBy2 = "seed",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 8 #3: Car_InvoiceList
        if (!await db.CarInvoiceLists.AnyAsync())
        {
            db.CarInvoiceLists.Add(new CarInvoiceList
            {
                InvoiceListCode = "2605IVL00001",
                CreatedDate = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new CarInvoiceListDetail
                    {
                        InvoiceListCode = "2605IVL00001",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST012693",
                        InvoiceNo = "HD-2605-0001",
                        InvoiceDate = DateTime.Today.AddDays(-2),
                        InvoiceDealerCode = "VS058",
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 8 #4: Car_TestCar
        if (!await db.CarTestCars.AnyAsync())
        {
            var today = DateTime.Today;
            db.CarTestCars.Add(new CarTestCar
            {
                TestCarCode = "2605TC00001",
                DealerCode = "VS058",
                MD_DealerName = "Hyundai Bình Dương",
                CreatedDate = DateTime.UtcNow.AddDays(-4),
                CreatedBy = "seed",
                TestCarStatus = CarTestCarConst.Status.Pending,
                Remark = "Đăng ký xe lái thử showroom Bình Dương",
                LogLUBy = "seed",
                Details =
                [
                    new CarTestCarDtl
                    {
                        TestCarCode = "2605TC00001",
                        CarId = "2605C64656BN7I-CKD",
                        EffDateStart = today,
                        EffDateEnd = today.AddDays(90),
                        TestCarStatusDtl = CarTestCarConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 8 #5: Car_TransportMinutes
        if (!await db.CarTransportMinutes.AnyAsync())
        {
            var today = DateTime.Today;
            db.CarTransportMinutes.Add(new CarTransportMinutes
            {
                TransportMinutesNo = "2605TMN00001",
                DealerCode = "VS058",
                DLCreatedBy = "seed",
                DLCreatedDateTime = DateTime.UtcNow.AddDays(-3),
                DLTransportMinutesStatus = CarTransportMinutesConst.DlStatus.Pending,
                HTCTransportMinutesStatus = CarTransportMinutesConst.HtcStatus.Pending,
                TransportMinutesStatus = CarTransportMinutesConst.Status.Pending,
                TransportMinutesDate = today.AddDays(-3),
                LogLUBy = "seed",
                Details =
                [
                    new CarTransportMinutesDetail
                    {
                        TransportMinutesNo = "2605TMN00001",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST012693",
                        ActualSpec = "BN7I-STD-01",
                        ColorCode = "W3H/BLK",
                        VIN_Color_Vn_Combined = "Trắng",
                        EngineNo = "G4FLST123456",
                        DeliveryEndDate = today.AddDays(-4),
                        DeliveryOrderNo = "LXX-2605-001",
                        SOCode = "SO-202605-001",
                        DlrCtrNo = "HD-VS058-2026-001",
                        GuaranteeNo = "BL-2026-001",
                        BankCode = "TCB",
                        TransportMinutesDtlStatus = CarTransportMinutesConst.Status.Pending
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 8 #6: Config_MapVINCarCarInput
        if (!await db.ConfigMapVinCarCarInputs.AnyAsync())
        {
            var today = DateTime.Today;
            db.ConfigMapVinCarCarInputs.Add(new ConfigMapVinCarCarInput
            {
                CfgATMVIpCode = "2605CFG00001",
                ModelCode = "BN7I-CKD",
                EffDateStart = today.AddDays(-10),
                CreateDTime = DateTime.UtcNow.AddDays(-10),
                CreateBy = "seed",
                FlagActive = CarVinConst.Flag.Active,
                LogLUBy = "seed",
                Details =
                [
                    new ConfigMapVinCarCarInputDtl
                    {
                        CfgATMVIpCode = "2605CFG00001",
                        ModelCode = "BN7I-CKD",
                        DCPType = "DEPOSIT",
                        DCPTypeName = "Thanh toán đặt cọc + Bảo lãnh",
                        ValPmtDepositPercentFrom = 20m,
                        ValPmtDepositPercentTo = 100m,
                        FlagIsExistGuarantee = CarVinConst.Flag.Active,
                        FlagActive = CarVinConst.Flag.Active,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #1: Pmt_GrtClaim
        if (!await db.PmtGrtClaims.AnyAsync())
        {
            db.PmtGrtClaims.Add(new PmtGrtClaim
            {
                GrtClaimNo = "2605GC00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                FlagisHTCName = "HTC",
                GrtClaimTypeCode = PmtGrtClaimConst.TypeCode.DN,
                SignStatus = PmtGrtClaimConst.Status.Pending,
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                Remark = "Công văn đòi bảo lãnh mẫu",
                LogLUBy = "seed",
                Details =
                [
                    new PmtGrtClaimDetail
                    {
                        GrtClaimNo = "2605GC00001",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST018249",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        ColorCode = "W3H/BLK",
                        BankGuaranteeNo = "BL-TCB-2026-001",
                        PMGBankCode = "TCB",
                        BankName = "Techcombank",
                        BankCodeMonitor = "TCB",
                        UnitPriceActual = 515_000_000m,
                        GuaranteeValue = 412_000_000m,
                        DealerCode = "VS058",
                        CVFlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        VinSignStatus = PmtGrtClaimConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #2: Pmt_GrtClaimExt
        if (!await db.PmtGrtClaimExts.AnyAsync())
        {
            db.PmtGrtClaimExts.Add(new PmtGrtClaimExt
            {
                GrtClaimExtNo = "2605GE00001",
                DealerCode = "VS058",
                MD_DealerName = "Hyundai Bình Dương",
                NumberOfGuaranteeExt = 30,
                TotalCarId_NoStart = 1,
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                FlagisHTCName = "HTC",
                GrtClaimExtStatus = PmtGrtClaimExtConst.Status.Pending,
                CreatedDateTime = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                Remark = "Gia hạn bảo lãnh 30 ngày",
                LogLUBy = "seed",
                Details =
                [
                    new PmtGrtClaimExtDtl
                    {
                        GrtClaimExtNo = "2605GE00001",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST018249",
                        CC_ModelCode = "BN7I-CKD",
                        MCS_SpecCode = "BN7I-STD-01",
                        MCS_SpecDescription = "Accent 1.5 AT",
                        GuaranteeNo = "BL-2026-001",
                        PG_BankGuaranteeNo = "BL-TCB-2026-001",
                        GrtBankCode = "TCB",
                        MonitorBankCode = "TCB",
                        PGD_GuaranteeValue = 412_000_000m,
                        PMGD_GuaranteeValueOrg = 412_000_000m,
                        CC_UnitPriceActual = 515_000_000m,
                        GRTDateExpired = DateTime.Today.AddDays(30),
                        GrtClaimExtStatusDtl = PmtGrtClaimExtConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #3: Req_PaymentDiscount
        if (!await db.ReqPaymentDiscounts.AnyAsync())
        {
            db.ReqPaymentDiscounts.Add(new ReqPaymentDiscount
            {
                PaymentDiscountNo = "2605CK00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                CompanyName = "Công ty TNHH Hyundai Bình Dương",
                QtyCar = 1,
                DiscountPercent = 1.5m,
                SUMTotalDiscountPrice = 6_180_000m,
                DlrSignStatus = ReqPaymentDiscountConst.SignStatus.Pending,
                DlrSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Pending),
                HTCSignStatus = ReqPaymentDiscountConst.SignStatus.Pending,
                HTCSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Pending),
                PmtDctStatus = ReqPaymentDiscountConst.PmtDctStatus.NotSign,
                PmtDctStatusName = ReqPaymentDiscountConst.PmtDctStatus.Get(ReqPaymentDiscountConst.PmtDctStatus.NotSign),
                CreateDTime = DateTime.UtcNow.AddDays(-1),
                CreateBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new ReqPaymentDiscountDtl
                    {
                        PaymentDiscountNo = "2605CK00001",
                        DealerCode = "VS058",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST018249",
                        GuaranteeNo = "BL-2026-001",
                        BankGuaranteeNo = "BL-TCB-2026-001",
                        BankCode = "TCB",
                        UnitPrice = 520_000_000m,
                        UnitPriceActual = 515_000_000m,
                        PGD_GuaranteeValue = 412_000_000m,
                        TotalAmount = 412_000_000m,
                        DiscountPercentPhase1 = 1.5m,
                        DiscountPricePhase1 = 6_180_000m,
                        TotalDiscountPrice = 6_180_000m,
                        PmtDctDtlStatus = ReqPaymentDiscountConst.SignStatus.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #4: Sto_CarRetrieve
        if (!await db.StoCarRetrieves.AnyAsync())
        {
            db.StoCarRetrieves.Add(new StoCarRetrieve
            {
                RetrieveOrderNo = "2605CR00001",
                DealerCode = "VS058",
                md_DealerName = "Hyundai Bình Dương",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                RetrieveStatus = StoCarRetrieveConst.Status.Approved,
                ApprovedDate = DateTime.UtcNow.AddHours(-12),
                ApprovedBy = "seed",
                Remark = "Lệnh thu hồi mẫu",
                LogLUBy = "seed",
                Details =
                [
                    new StoCarRetrieveDetail
                    {
                        RetrieveOrderNo = "2605CR00001",
                        CarId = "2605C64655BN7I-CKD",
                        VIN = "RLUGT41DBST018249",
                        DealerCode = "VS058",
                        StorageCode = "KHO-NB",
                        ModelCode = "BN7I-CKD",
                        ExpectedStartDate = DateTime.Today,
                        ExpectedEndDate = DateTime.Today.AddDays(3),
                        RetrieveDtlStatus = StoCarRetrieveConst.Status.Approved,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #5: Sto_CBReq
        if (!await db.StoCBReqs.AnyAsync())
        {
            db.StoCBReqs.Add(new StoCBReq
            {
                CBReqNo = "2605CB00001",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                CBReqStatus = StoCBReqConst.Status.Approved,
                ApprovedDate = DateTime.UtcNow.AddHours(-12),
                ApprovedBy = "seed",
                Remark = "Yêu cầu đóng thùng mẫu",
                LogLUBy = "seed",
                Details =
                [
                    new StoCBReqDetail
                    {
                        CBReqNo = "2605CB00001",
                        VIN = "RLUGT41DBST018249",
                        ModelCode = "BN7I-CKD",
                        StorageCodeFrom = "KHO-NB",
                        StorageCodeTo = "KHO-DT",
                        StorageNameTo = "Kho đóng thùng",
                        LoaiThung = "THUNG-KIN",
                        CBReqDtlStatus = StoCBReqConst.Status.Approved,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #6: Sto_StorageRearrange
        if (!await db.StoStorageRearranges.AnyAsync())
        {
            db.StoStorageRearranges.Add(new StoStorageRearrange
            {
                StorageRearrangeNo = "2605DC00001",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                RearrangeStatus = StoStorageRearrangeConst.Status.Approved2,
                ApprovedDate1 = DateTime.UtcNow.AddHours(-12),
                ApprovedBy1 = "seed",
                ApprovedDate2 = DateTime.UtcNow.AddHours(-6),
                ApprovedBy2 = "seed",
                Remark = "Lệnh điều chuyển kho mẫu",
                LogLUBy = "seed",
                Details =
                [
                    new StoStorageRearrangeDetail
                    {
                        StorageRearrangeNo = "2605DC00001",
                        VIN = "RLUGT41DBST018249",
                        ModelCode = "BN7I-CKD",
                        StorageCodeFrom = "KHO-NB",
                        StorageCodeTo = "KHO-MN",
                        ExpectedStartDate = DateTime.Today,
                        ExpectedEndDate = DateTime.Today.AddDays(2),
                        RearrangeDtlStatus = StoStorageRearrangeConst.Status.Approved2,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }


        // Seed mẫu Wave 9 #7: Dlr_DriveTest
        if (!await db.DlrDriveTests.AnyAsync())
        {
            db.DlrDriveTests.Add(new DlrDriveTest
            {
                DriveTestCode = "2605DT00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                DriverTestGroup = DlrDriveTestConst.DriverTestGroups.Showroom,
                DriverTestType = "DEMO",
                ModelCode = "BN7I-CKD",
                ModelName = "Hyundai Accent",
                DrvTestPlateNo = "61A-88888",
                DriveDTime = DateTime.Today,
                DriveDTimeCopy = DateTime.Today.ToString("yyyy-MM-dd"),
                CustomerCode = "KH-VS058-001",
                FullName = "Nguyễn Văn Lái Thử",
                PhoneNo = "0909123456",
                DriverLicenseNo = "GPLX-790123456",
                DriverLisence = "GPLX-790123456",
                DriverTestStatus = DlrDriveTestConst.Status.Pending,
                FlagActive = CarVinConst.Flag.Active,
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 9 #8: Dlr_PDIRequest
        if (!await db.DlrPDIRequests.AnyAsync())
        {
            db.DlrPDIRequests.Add(new DlrPDIRequest
            {
                DlrPDIReqNo = "2605PDI00001",
                DealerCode = "VS058",
                FlagAccessory = CarVinConst.Flag.Active,
                Remark = "Yêu cầu PDI trước giao xe mẫu",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                DlrPDIReqStatus = DlrPDIRequestConst.Status.Pending,
                LogLUBy = "seed",
                Details =
                [
                    new DlrPDIRequestDtl
                    {
                        DlrPDIReqNo = "2605PDI00001",
                        VIN = "RLUGT41DBST018249",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        DlrContractNo = "HD-BL-001",
                        DCDDlrContractNo = "HD-BL-001",
                        DDCFullName = "Nguyễn Văn Khách",
                        ROStatus = DlrPDIRequestConst.Status.Pending,
                        DlrPDIReqDtlStatus = DlrPDIRequestConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #1: Dlr_ContractCancel
        if (!await db.DlrContractCancels.AnyAsync())
        {
            db.DlrContractCancels.Add(new DlrContractCancel
            {
                ContractCNo = "2606DNH00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                ApprovedDate = DateTime.UtcNow.AddDays(-1),
                ApprovedBy = "seed",
                ContractCancelStatus = DlrContractCancelConst.Status.Approved,
                Remark = "Đề nghị hủy HĐ bán lẻ mẫu",
                md_HTCStaffInCharge = "Nguyễn Văn Phụ Trách",
                ma_AreaCode = "MIEN-NAM",
                ma_AreaName = "Miền Nam",
                LogLUBy = "seed",
                Cars =
                [
                    new DlrContractCancelCar
                    {
                        ContractCNo = "2606DNH00001",
                        DlrContractNo = "HD-BL-001",
                        CtrCarId = "CTRCAR-001",
                        CtrCTDNo = "LYDO-01",
                        CtrCType = "RC1",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        ColorCode = "W3H/BLK",
                        TenMauTV = "Trắng",
                        mcctd_CtrCTDName = "Khách hàng đổi nhu cầu",
                        Remark = "Hủy theo đề nghị đại lý",
                        LogLUBy = "seed"
                    }
                ],
                Details =
                [
                    new DlrContractCancelDtl
                    {
                        ContractCNo = "2606DNH00001",
                        DlrContractNo = "HD-BL-001",
                        DC_DlrContractNoUser = "HD-BL-001",
                        ModelCode = "BN7I-CKD",
                        MCM_ModelName = "Hyundai Accent",
                        SpecCode = "BN7I-STD-01",
                        MCS_SpecDescription = "Accent 1.5 AT",
                        ColorCode = "W3H/BLK",
                        MCC_ColorName = "Trắng",
                        QtyRemain = 1,
                        Qty = 1,
                        ContractUpdateType = "LYDO-01",
                        DDC_CustomerCode = "2606KH00001",
                        DDC_FullName = "Nguyễn Văn Khách",
                        DDC_PhoneNo = "0909111222",
                        DDC_IDCardNo = "079090001122",
                        ma_AreaName = "Miền Nam",
                        md_HTCStaffInCharge = "Nguyễn Văn Phụ Trách"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #2: DMS40_DlrCtr_CancelMinutes
        if (!await db.Dms40DlrCtrCancelMinutes.AnyAsync())
        {
            db.Dms40DlrCtrCancelMinutes.Add(new Dms40DlrCtrCancelMinutes
            {
                CancelMinutesNo = "2606BBH00001",
                DlrCtrNo = "HD-VS058-2026-001",
                DealerCode = "VS058",
                CreateDTime = DateTime.UtcNow.AddDays(-1),
                CreateDate = DateTime.Today.AddDays(-1),
                CreateBy = "seed",
                DlrSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Pending,
                HTCSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Pending,
                CancelMinutesStatus = DlrCtrCancelMinutesConst.MinutesStatus.NotSign,
                Remark = "Biên bản hủy hợp đồng đại lý mẫu",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #3: Dlr_CA
        if (!await db.DlrCAs.AnyAsync())
        {
            db.DlrCAs.Add(new DlrCA
            {
                AutoId = "CA-VS058-001",
                DealerCode = "VS058",
                CAIssuer = "VNPT Certification Authority",
                CASubject = "CN=Cong ty TNHH Hyundai Binh Duong, MST=3700999888",
                FlagActive = CarVinConst.Flag.Active,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #4: Dlr_StorageLocal
        if (!await db.DlrStorageLocals.AnyAsync())
        {
            db.DlrStorageLocals.Add(new DlrStorageLocal
            {
                StorageCode = "KHO-VS058-01",
                StorageName = "Kho chính Hyundai Bình Dương",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                FlagActive = CarVinConst.Flag.Active,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #5: DLS_DealerCustomer
        if (!await db.DlsDealerCustomers.AnyAsync())
        {
            db.DlsDealerCustomers.Add(new DlsDealerCustomer
            {
                CustomerCode = "2606KH00001",
                DealerCode = "VS058",
                DealerName = "Hyundai Bình Dương",
                FullName = "Nguyễn Văn Khách",
                FullNameEN = "Nguyen Van Khach",
                Gender = DlsDealerCustomerConst.Genders.Male,
                Address = "123 Đại lộ Bình Dương, Thủ Dầu Một",
                PhoneNo = "0909111222",
                ProvinceCode = "74",
                ProvinceName = "Bình Dương",
                DistrictCode = "718",
                DistrictName = "Thủ Dầu Một",
                CustomerBaseCode = "WALKIN",
                CustomerBaseName = "Khách đến Showroom",
                Email = "khach.sample@example.com",
                IDCardType = "CCCD",
                IDCardNo = "079090001122",
                CustomerType = DlsDealerCustomerConst.CustomerTypes.Individual,
                CustomerTypeName = "Cá nhân",
                FlagActive = CarVinConst.Flag.Active,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #6: Sto_RearrangeCB
        if (!await db.StoRearrangeCBs.AnyAsync())
        {
            db.StoRearrangeCBs.Add(new StoRearrangeCB
            {
                StoRearCBNo = "2606DCB00001",
                Remark = "Lệnh điều chuyển đóng thùng mẫu",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                ApprovedDate = DateTime.UtcNow.AddHours(-12),
                ApprovedBy = "seed",
                RearCBStatus = StoRearrangeCBConst.Status.Approved,
                LogLUBy = "seed",
                Details =
                [
                    new StoRearrangeCBDetail
                    {
                        StoRearCBNo = "2606DCB00001",
                        VIN = "RLUGT41DBST018249",
                        CBReqNo = "2605CB00001",
                        StorageCodeFrom = "KHO-NB",
                        StorageCodeTo = "KHO-DT",
                        ExpectedStartDate = DateTime.Today,
                        ExpectedEndDate = DateTime.Today.AddDays(3),
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        LoaiThung = "THUNG-KIN",
                        TypeCB = "DANG-DONG-THUNG",
                        RearCBDtlStatus = StoRearrangeCBConst.Status.Approved,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #7: StoTranspReqDT (TranspReqType = STORAGEREARRCB)
        if (!await db.StoTranspReqs.AnyAsync(x => x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB))
        {
            db.StoTranspReqs.Add(new StoTranspReq
            {
                TranspReqNo = "2606VTDT00001",
                DealerCode = "HTCVN",
                TransporterCode = "VCTRANS",
                TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrCB,
                TranspReqStatus = StoTranspReqConst.Status.Pending,
                FDealerCode = "HTCVN",
                Remark = "Yêu cầu vận tải đóng thùng mẫu",
                CreatedDate = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new StoTranspReqDtl
                    {
                        TranspReqNo = "2606VTDT00001",
                        TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrCB,
                        RefOrdNo = "2606DCB00001",
                        StoRearCBNo = "2606DCB00001",
                        VIN = "RLUGT41DBST018249",
                        CDODStorageCode = "KHO-NB",
                        TStorageCode = "KHO-DT",
                        CVModelCode = "BN7I-CKD",
                        CVSpecCode = "BN7I-STD-01",
                        SCDLoaiThung = "THUNG-KIN",
                        TypeCB = "DANG-DONG-THUNG",
                        ExpectedStartDate = DateTime.Today,
                        ExpectedEndDate = DateTime.Today.AddDays(3),
                        TranspReqDtlStatus = StoTranspReqConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        // Seed mẫu Wave 10 #8: Pmt_TransportIns
        if (!await db.PmtTransportIns.AnyAsync())
        {
            db.PmtTransportIns.Add(new PmtTransportIns
            {
                TransportInsNo = "2606BHVC00001",
                PmtMonth = DateTime.Now.ToString("yyyy-MM"),
                PmtMonthView = DateTime.Now.ToString("MM/yyyy"),
                CreateDateTime = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "seed",
                TotalAmount = 3_500_000m,
                UnitPriceVAT = 280_000m,
                TotalAmountVAT = 3_780_000m,
                HTVSignStatus = PmtTransportInsConst.SignStatus.Pending,
                TCMSSignStatus = PmtTransportInsConst.SignStatus.Pending,
                TransportInsStatus = PmtTransportInsConst.Status.Pending,
                Remark = "Thanh toán bảo hiểm vận chuyển mẫu",
                LogLUBy = "seed",
                Details =
                [
                    new PmtTransportInsDetail
                    {
                        TransportInsNo = "2606BHVC00001",
                        VIN = "RLUGT41DBST018249",
                        DlvMnNo = "BBGN-2605-001",
                        CarId = "2605C64655BN7I-CKD",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        SpecCode = "BN7I-STD-01",
                        FStorageCode = "KHO-NB",
                        FProvinceName = "Ninh Bình",
                        TStorageCode = "KHO-VS058",
                        TProvinceName = "Bình Dương",
                        ExpectedDays = 4,
                        DelayDate = 0,
                        TransportCost = 2_500_000m,
                        DelayPenaty = 0m,
                        PriceCar = 515_000_000m,
                        InsuranceCost = 1_000_000m,
                        TotalPrice = 3_500_000m,
                        TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
                        InsuranceContractNo = "HD-BH-2026-01",
                        TrasportInsDtlStatus = PmtTransportInsConst.Status.Pending,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        await SeedWave11Async();
        await SeedWave12Async();
    }

    private async Task SeedWave11Async()
    {
        if (!await db.DlrContracts.AnyAsync())
        {
            var car1 = new DlrContractCar
            {
                DlrContractNo = "2606HD00001",
                CtrCarId = "2606HD00001.01",
                SpecCode = "BN7I-STD-01",
                ModelCode = "BN7I-CKD",
                ModelName = "Hyundai Accent",
                SpecDescription = "Accent 1.5 AT Đặc biệt",
                ColorCode = "PW6",
                ColorPairVn = "Trắng",
                ColorPairEn = "White",
                DlvExpectedDate = DateTime.Today.AddDays(10),
                VAT = 10m,
                UPAfterVAT = 529_000_000m,
                UPBeforeVAT = Math.Round(529_000_000m / 1.1m, 0),
                ValVAT = 529_000_000m - Math.Round(529_000_000m / 1.1m, 0),
                FlagCancel = "0",
                FlagDelivery = "0",
                LogLUBy = "seed"
            };
            db.DlrContracts.Add(new DlrContract
            {
                DlrContractNo = "2606HD00001",
                DlrContractNoUser = "HDBL-VS058-001",
                DealerCode = "VS058",
                AreaNameDealer = "Miền Nam",
                SalesGroupType = "CN",
                SalesGroupTypeName = "Cá nhân",
                SalesType = "BANLE",
                SalesTypeNameVN = "Bán lẻ thông thường",
                CustomerCode = "KH-VS058-001",
                FullName = "Nguyễn Văn An",
                Address = "123 Đại lộ Bình Dương",
                PhoneNo = "0909111222",
                ProvinceCode = "74",
                ProvinceName = "Bình Dương",
                IDCardNo = "079090001234",
                IDCardType = "CCCD",
                SMCode = "SM-VS058-001",
                SMName = "Nguyễn Văn Minh",
                PmtType = DlrContractConst.PmtType.TraGop,
                BankCode = "TCB",
                BankName = "Techcombank",
                ContractDate = DateTime.Today,
                DlrCtrStatus = DlrContractConst.Status.Pending,
                FlagDealFinish = CarVinConst.Flag.Inactive,
                DealerSaleCode = "VS058-01",
                DealerSaleName = "Showroom 3S Thủ Dầu Một",
                Remark = "Hợp đồng bán lẻ mẫu Wave 11",
                LogLUBy = "seed",
                Cars = [car1],
                Details =
                [
                    new DlrContractDtl
                    {
                        DlrContractNo = "2606HD00001",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        ColorCode = "PW6",
                        ColorPairVn = "Trắng",
                        ColorPairEn = "White",
                        Qty = 1,
                        DlvExpectedDate = car1.DlvExpectedDate,
                        UnitPrice = 529_000_000m,
                        TotalPrice = 529_000_000m
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Dms40DlrCtrCancelBankMDs.AnyAsync())
        {
            db.Dms40DlrCtrCancelBankMDs.Add(new Dms40DlrCtrCancelBankMD
            {
                CancelBankMDNo = "2606CBMD00001",
                DlrCtrNo = "HD-VS058-2026-001",
                DealerCode = "VS058",
                BankCodeMD = "TCB",
                MBBankName = "Techcombank",
                CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Pending,
                RemarkDlr = "Đề nghị hủy bảo lãnh ngân hàng MĐ mẫu",
                CreatedBy = "seed",
                LUDTime = DateTime.UtcNow,
                LUBy = "seed",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.OrdPerformanceInvoices.AnyAsync())
        {
            var ym = DateTime.Now.ToString("yyyy-MM");
            db.OrdPerformanceInvoices.Add(new OrdPerformanceInvoice
            {
                RefNo = "PI-2606-0001",
                OrderMonth = ym,
                ProductionMonth = ym,
                FlagAutoPL = CarVinConst.Flag.Active,
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new OrdPerformanceInvoiceDetail
                    {
                        RefNo = "PI-2606-0001",
                        LCTemp = "LC-2606-01",
                        SpecCode = "BN7I-STD-01",
                        ModelCode = "BN7I-CKD",
                        ColorCode = "PW6",
                        WorkOrderNo = "WO-2606-001",
                        PortCode = "HPH",
                        PlantCode = "HTMV",
                        Quantity = 10,
                        OrderMonth = ym,
                        ProductionMonth = ym,
                        ContractNo = "OS-2026-001"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.OrdOrderPlanHTMVs.AnyAsync())
        {
            db.OrdOrderPlanHTMVs.Add(new OrdOrderPlanHTMV
            {
                OrderPlanNo = "OP-HTMV-2606-01",
                PeriodDate = DateTime.Today,
                FlagIsMonth = CarVinConst.Flag.Active,
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new OrdOrderPlanHTMVDetail
                    {
                        OrderPlanNo = "OP-HTMV-2606-01",
                        SpecCode = "BN7I-STD-01",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        QtyBOApp = 5,
                        QtySalesOrderP = 3,
                        QtyStock = 12,
                        QtyBOHTMV = 2,
                        QtyStockDealer = 8,
                        QtySalesOrderPlan = 20,
                        QtySalesOrder = 18,
                        QtyHTMVApp = 18,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PdiVins.AnyAsync())
        {
            db.PdiVins.Add(new PdiVin
            {
                VIN = "RLUGT41DBST900001",
                ModelCode = "BN7I-CKD",
                ModelName = "Hyundai Accent",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT Đặc biệt",
                ColorCode = "PW6",
                ColorName = "Trắng",
                OrderNoMMS = "MMS-SX-2606-01",
                OrdCategoryTypeMMS = "CKD",
                OrdMonthMMS = DateTime.Now.ToString("yyyy-MM"),
                OrderNoMMSDelivery = "MMS-DLV-2606-01",
                OrdCategoryTypeMMSDelivery = "CKD",
                OrdMonthMMSDelivery = DateTime.Now.ToString("yyyy-MM"),
                EngineNo = "G4FL123456",
                KeyNo = "K900001",
                VINYear = "2026",
                RefNo = "PI-2606-0001",
                WorkOrderNo = "WO-2606-001",
                PDIStorageStatus = PdiVinConst.StorageStatus.Pending,
                FlagActive = CarVinConst.Flag.Active,
                CreatedBy = "seed",
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RDReqInvoices.AnyAsync())
        {
            db.RDReqInvoices.Add(new RDReqInvoice
            {
                ReqIVNo = "2606RDIV00001",
                Remark = "Đề nghị giao hồ sơ mẫu Wave 11",
                ReqIVStatus = RDReqInvoiceConst.Status.Pending,
                DMReqStatus = RDReqInvoiceConst.Status.Pending,
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new RDReqInvoiceDtl
                    {
                        ReqIVNo = "2606RDIV00001",
                        VIN = "RLUGT41DBST018249",
                        CarId = "2605C64655BN7I-CKD",
                        DealerCode = "VS058",
                        DealerName = "Hyundai Bình Dương",
                        TypeRDReqIv = RDReqInvoiceConst.TypeReq.Dealer,
                        MortageBankCode = "TCB",
                        PGBankCode = "TCB",
                        PGBankCodeMonitor = "VPB",
                        AC_SpecDescription = "Accent 1.5 AT Đặc biệt",
                        RDReqIvDtlStatus = RDReqInvoiceConst.Status.Pending
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RDReqRedeems.AnyAsync())
        {
            db.RDReqRedeems.Add(new RDReqRedeem
            {
                ReqDMNo = "2606RDDM00001",
                Remark = "Đề nghị giải chấp hồ sơ mẫu Wave 11",
                DMReqStatus = RDReqRedeemConst.Status.Pending,
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new RDReqRedeemDtl
                    {
                        ReqDMNo = "2606RDDM00001",
                        TypeDMReq = RDReqRedeemConst.TypeDMReq.Direct,
                        VIN = "RLUGT41DBST018249",
                        CarId = "2605C64655BN7I-CKD",
                        DealerCode = "VS058",
                        DealerName = "Hyundai Bình Dương",
                        MortageBankCode = "TCB",
                        PGBankCode = "TCB",
                        AC_SpecDescription = "Accent 1.5 AT Đặc biệt",
                        DMReqDtlStatus = RDReqRedeemConst.Status.Pending
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.VatTcgInvoices.AnyAsync())
        {
            db.VatTcgInvoices.Add(new VatTcgInvoice
            {
                TCGInvoiceCode = "2606TCG00001",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                FlagNotCheckDocReq = CarVinConst.Flag.Inactive,
                InvoiceIDCode = "1C26THT",
                InvoiceIDType = VatTcgInvoiceConst.InvoiceIdType.TCG,
                SourceInvoiceCode = VatTcgInvoiceConst.SourceCode.InvoiceRoot,
                SourceInvoiceName = "Hóa đơn gốc",
                InvoiceAdjType = VatTcgInvoiceConst.AdjType.Normal,
                VAT = 10m,
                CongTien_Hang = 470_000_000m,
                CongTien_ThueGTGT = 47_000_000m,
                CongTien_TT = 517_000_000m,
                VatTCGStatus = VatTcgInvoiceConst.Status.Pending,
                DonViBan = "CÔNG TY CP LIÊN DOANH Ô TÔ HYUNDAI THÀNH CÔNG VIỆT NAM",
                DonViBan_MaSoThue = "2700912345",
                MuaHang_DonVi = "CÔNG TY TNHH HYUNDAI BÌNH DƯƠNG",
                MuaHang_MST = "3702112233",
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new VatTcgInvoiceDetail
                    {
                        TCGInvoiceCode = "2606TCG00001",
                        VIN = "RLUGT41DBST018249",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        TCGUnitPrice = 470_000_000m,
                        TCGVAT = 10m,
                        DonGia = 470_000_000m,
                        TienThueGTGT = 47_000_000m,
                        TongTienGTGT = 47_000_000m,
                        THANHTIEN = 470_000_000m,
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        TCGStatusDetail = VatTcgInvoiceConst.Status.Pending
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

    }

    private async Task SeedWave12Async()
    {
        var now = DateTime.UtcNow;

        if (!await db.StoTranspReqs.AnyAsync(x => x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange))
        {
            db.StoTranspReqs.Add(new StoTranspReq
            {
                TranspReqNo = "YCVTNB-2606-001",
                DealerCode = "HTCVN",
                FDealerCode = "HTCVN",
                TransporterCode = "VT-THANG-LONG",
                TransporterName = "Công ty Vận tải Thăng Long",
                TransportContractNo = "HDVT-NB-2026",
                MTSTransportContractNo = "HDVT-NB-2026",
                TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrange,
                TranspReqStatus = StoTranspReqConst.Status.Pending,
                Remark = "Seed YCVT nội bộ Wave 12",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new StoTranspReqDtl
                    {
                        TranspReqNo = "YCVTNB-2606-001",
                        TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrange,
                        RefOrdNo = "DC-2606-001",
                        StorageRearrangeNo = "DC-2606-001",
                        VIN = "RLUGT41DBST018249",
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        CVSpecCode = "BN7I-STD-01",
                        CVModelCode = "BN7I-CKD",
                        CVColorCode = "PW6",
                        CDODStorageCode = "KHO-NB",
                        TStorageCode = "KHO-MIENNAM",
                        TranspReqDtlStatus = StoTranspReqConst.Status.Pending,
                        ExpectedStartDate = DateTime.Today,
                        ExpectedEndDate = DateTime.Today.AddDays(2),
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.StoTranspReqs.AnyAsync(x => x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve))
        {
            db.StoTranspReqs.Add(new StoTranspReq
            {
                TranspReqNo = "YCVTTH-2606-001",
                DealerCode = "VS058",
                FDealerCode = "VS058",
                TransporterCode = "VT-THANG-LONG",
                TransporterName = "Công ty Vận tải Thăng Long",
                TransportContractNo = "HDVT-TH-2026",
                MTSTransportContractNo = "HDVT-TH-2026",
                TranspReqType = StoTranspReqConst.TranspReqType.CarRetrieve,
                TranspReqStatus = StoTranspReqConst.Status.Pending,
                Remark = "Seed YCVT thu hồi Wave 12",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new StoTranspReqDtl
                    {
                        TranspReqNo = "YCVTTH-2606-001",
                        TranspReqType = StoTranspReqConst.TranspReqType.CarRetrieve,
                        RefOrdNo = "TH-2606-001",
                        VIN = "RLUGT41DBST018249",
                        CarId = "CAR-TH-001",
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        CVSpecCode = "BN7I-STD-01",
                        CVModelCode = "BN7I-CKD",
                        CVColorCode = "PW6",
                        CCDealerCode = "VS058",
                        CDODStorageCode = "KHO-VS058",
                        TStorageCode = "KHO-HTC",
                        TranspReqDtlStatus = StoTranspReqConst.Status.Pending,
                        ExpectedStartDate = DateTime.Today,
                        ExpectedEndDate = DateTime.Today.AddDays(3),
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.SplSPSupportRetails.AnyAsync())
        {
            db.SplSPSupportRetails.Add(new SplSPSupportRetail
            {
                DealerCode = "VS058",
                SPSRCode = "SP-2026-001",
                SPNo = "QD-2026/01/HTC",
                VIN = "RLUGT41DBST018249",
                SpecCode = "BN7I-STD-01",
                ModelCode = "BN7I-CKD",
                AmountSupport = 15_000_000m,
                AmountHTCAppr = 15_000_000m,
                DateSupport = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
                Remark = "Seed hỗ trợ bán lẻ Wave 12",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.HRSalesManViolates.AnyAsync())
        {
            db.HRSalesManViolates.Add(new HRSalesManViolate
            {
                SMCode = "SM-VS058-01",
                ViolateNumber = 1,
                DealerCode = "VS058",
                ViolateDateStart = DateTime.Today.AddDays(-5),
                ViolateDateEnd = DateTime.Today.AddDays(25),
                ViolateTypeId = HRSalesManViolateConst.ViolateType.TamThoi,
                ViolateTypeName = HRSalesManViolateConst.ViolateType.Get(HRSalesManViolateConst.ViolateType.TamThoi),
                SMHyundaiCode = "HY-VS058-001",
                SMName = "Trần Văn Minh",
                IdentityCardNo = "079091002233",
                SMPhoneNo = "0909333444",
                SMType = "TVBH",
                msmt_SMTypeName = "Tư vấn bán hàng (TVBH)",
                SMStatus = "1",
                SMStatusView = "Chính thức (1)",
                Remark = "Seed vi phạm chế tài Wave 12",
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MngQuotas.AnyAsync())
        {
            db.MngQuotas.Add(new MngQuota
            {
                DealerCode = "VS058",
                SpecCode = "BN7I-STD-01",
                QtyQuota = 25m,
                FlagActive = "1",
                md_DealerName = "Hyundai Bình Dương",
                mcm_ModelCode = "BN7I-CKD",
                mcm_ModelName = "Hyundai Accent",
                mcs_SpecDescription = "Accent 1.5 AT Đặc biệt",
                UpdateBy = "seed",
                UpdateDTime = now,
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MngDeviceCars.AnyAsync())
        {
            db.MngDeviceCars.Add(new MngDeviceCar
            {
                VIN = "RLUGT41DBST018249",
                DeviceTypeCode = "AVN-GEN5",
                SpecCode = "BN7I-STD-01",
                ModelCode = "BN7I-CKD",
                SpecDescription = "Accent 1.5 AT Đặc biệt",
                ColorCode = "PW6",
                ColorName = "Trắng",
                InputInvoiceNo = "HD-TB-2026-001",
                InputInvoiceDate = DateTime.Today.AddDays(-2),
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MMSMnfPlOrders.AnyAsync())
        {
            db.MMSMnfPlOrders.Add(new MMSMnfPlOrder
            {
                OrderNo = "MNF-2606-001",
                OrdCategoryType = "MTO",
                OrdType = MMSMnfPlOrderConst.OrdTypeConst.Monthly,
                OrdMonth = DateTime.Today.ToString("yyyy-MM"),
                Remark = "Seed kế hoạch đặt hàng SX Wave 12",
                OrderStatus = MMSMnfPlOrderConst.Status.Pending,
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new MMSMnfPlOrderSpec
                    {
                        OrderNo = "MNF-2606-001",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        ColorCode = "PW6",
                        VIN_Color_Vn_Combined = "Trắng",
                        QtyOrdMonthN0 = 30,
                        QtyDeliveryMonthN0 = 10,
                        QtyMonthN0 = 20,
                        QtyMonthN1 = 25,
                        QtyMonthN2 = 25,
                        QtyMonthN3 = 30,
                        QtyRemain = 30,
                        OrderStatusSpec = MMSMnfPlOrderConst.Status.Pending,
                        LogLUDTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MMSQCDocReqs.AnyAsync())
        {
            db.MMSQCDocReqs.Add(new MMSQCDocReq
            {
                DocReqNo = "QC-DOC-2606-001",
                CreateDTime = now,
                CreateBy = "seed",
                DocReqStatus = MMSQCDocReqConst.Status.Pending,
                Remark = "Seed đề nghị giao hồ sơ QC Wave 12",
                LogLUDTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new MMSQCDocReqDtl
                    {
                        DocReqNo = "QC-DOC-2606-001",
                        VIN = "RLUGT41DBST018249",
                        VINReal = "RLUGT41DBST018249",
                        Mv_VinReal = "RLUGT41DBST018249",
                        DocDeliverTypeCode = MMSQCDocReqConst.DocDeliverType.Normal,
                        CreateDTime = now,
                        CreateBy = "seed",
                        DocReqDtlStatus = MMSQCDocReqConst.Status.Pending,
                        Mv_ModelCode = "BN7I-CKD",
                        Mv_SpecCode = "BN7I-STD-01",
                        Mv_ColorCode = "PW6",
                        Mv_EngineNo = "G4FL123456",
                        Mv_OriginNo = "NG-2026-001",
                        Mv_FGFormNo = "PXX-2026-001",
                        Mv_FGFormDate = DateTime.Today.AddDays(-1),
                        Mv_QCNo = "GCN-2026-001",
                        Mv_IssuedDate = DateTime.Today.AddDays(-1),
                        Mv_OrderNo = "MNF-2606-001",
                        Mv_OrdMonth = DateTime.Today.ToString("yyyy-MM"),
                        SpecDescription = "Accent 1.5 AT Đặc biệt",
                        Vin_Color_VN_Combined = "Trắng",
                        Mv_FlagChangedFGFormNo = "0",
                        Mv_AvailDocStatus = "1",
                        LogLUDTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        // Wave 13 Turbo-A: 12 cụm nghiệp vụ/Master/System phi-báo-cáo (idempotent)
        if (!await db.DlrCtmVisits.AnyAsync())
        {
            db.DlrCtmVisits.Add(new DlrCtmVisit
            {
                DealerCode = "VS058",
                CtmVisitCode = "VISIT-2606-001",
                Gender = DlrCtmVisitConst.Gender.Male,
                RangeAgeCode = "25-35",
                ModelCode = "BN7I-CKD",
                VisitDTime = now,
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.DlrCtrPaymentTypes.AnyAsync())
        {
            db.DlrCtrPaymentTypes.AddRange(
                new DlrCtrPaymentType { DCPType = CtDealerContractConst.DcpType.DepositAndGuarantee, DCPTypeName = "Đặt cọc + Bảo lãnh (TTBL)", FlagActive = "1", Remark = "Seed Wave 13", LogLUDateTime = now, LogLUBy = "seed" },
                new DlrCtrPaymentType { DCPType = CtDealerContractConst.DcpType.Full100, DCPTypeName = "Thanh toán 100% trước giao xe", FlagActive = "1", Remark = "Seed Wave 13", LogLUDateTime = now, LogLUBy = "seed" },
                new DlrCtrPaymentType { DCPType = CtDealerContractConst.DcpType.Guarantee, DCPTypeName = "Bảo lãnh ngân hàng (BL)", FlagActive = "1", Remark = "Seed Wave 13", LogLUDateTime = now, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.DlrMstDealerContractFormPrints.AnyAsync())
        {
            db.DlrMstDealerContractFormPrints.Add(new DlrMstDealerContractFormPrint
            {
                TempPrint = "TPL-DLRCTR-001",
                DealerCode = "VS058",
                TempPrintType = DlrMstDealerContractFormPrintConst.TempPrintTypeConst.DlrContract,
                TempPrintName = "Mẫu hợp đồng bán lẻ chuẩn 2026",
                TempPrintBody = "{\"outputFormat\":\"pdf\",\"title\":\"HopDongBanLe\"}",
                CreateDTimeUTC = now,
                CreateBy = "seed",
                Remark = "Seed Wave 13",
                FlagActive = "1",
                LogLUDTimeUTC = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.DLSLogCarSvs.AnyAsync())
        {
            db.DLSLogCarSvs.Add(new DLSLogCarSv
            {
                AutoID = 1,
                DealerCode = "VS058",
                DealNo = "DEAL-2606-001",
                CarId = "CAR-0001",
                VIN = "RLUGT41DBST018249",
                FuncCode = "DLS_Deal_Approve_DL",
                ErrCode = "0",
                CreatedDateTime = now,
                CreatedBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.HRSalesManOfMonths.AnyAsync())
        {
            var hrMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
            db.HRSalesManOfMonths.Add(new HRSalesManOfMonth
            {
                DealerCode = "VS058",
                HRMonth = hrMonth,
                QtySMWorking = 1,
                QtySMNoWorking = 0,
                CreatedDateTime = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new HRSalesManOfMonthDtl
                    {
                        DealerCode = "VS058",
                        HRMonth = hrMonth,
                        SMCode = "SM-VS058-01",
                        SMHyundaiCode = "HY-0001",
                        SMName = "Nguyễn Văn An",
                        SMGender = "0",
                        SMPhoneNo = "0901234567",
                        SMEmail = "an.nv@vs058.vn",
                        DepartmentCode = "KD",
                        DepartmentName = "Phòng Kinh doanh",
                        SMPosition = "TVBH",
                        SMPositionCode = "TVBH",
                        SMType = "CHINHTHUC",
                        SMTypeName = "Chính thức",
                        SMStatus = "ACTIVE",
                        SMStatusName = "Đang làm việc",
                        SMFlagActive = "1",
                        DaysOfService = 730,
                        YearsOfService = "2 năm 0 tháng",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MngReportDataMonths.AnyAsync())
        {
            var rptMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
            db.MngReportDataMonths.Add(new MngReportDataMonth
            {
                AutoID = 1,
                RptMonth = rptMonth,
                RptName = "Chốt dữ liệu bán lẻ tháng",
                FilePath = $"/exports/monthly/retail_{DateTime.Today:yyyyMM}.xlsx",
                FilePathDtl = $"/exports/monthly/retail_dtl_{DateTime.Today:yyyyMM}.xlsx",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.StMinInvBalances.AnyAsync())
        {
            db.StMinInvBalances.Add(new StMinInvBalance
            {
                StMinInvNo = $"STMININV-{DateTime.Today:yyMM}-001",
                TotalQty = 5,
                FlagAllDealer = "0",
                CreateDTime = now,
                CreateBy = "seed",
                Remark = "Seed tồn kho tối thiểu Accent",
                FlagActive = "1",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Specs =
                [
                    new StMinInvBalanceSpec
                    {
                        StMinInvNo = $"STMININV-{DateTime.Today:yyMM}-001",
                        SpecCode = "BN7I-STD-01",
                        MCS_ModelCode = "BN7I-CKD",
                        MCS_SpecDescription = "Accent 1.5 AT Đặc biệt",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ],
                Dealers =
                [
                    new StMinInvBalanceDealer
                    {
                        StMinInvNo = $"STMININV-{DateTime.Today:yyMM}-001",
                        DealerCode = "VS058",
                        MD_DealerName = "Hyundai Đông Đô",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.StoStorageTransactions.AnyAsync())
        {
            db.StoStorageTransactions.Add(new StoStorageTransaction
            {
                VIN = "RLUGT41DBST018249",
                RefNo = "NK-2606-001",
                RefType = StoStorageTransactionConst.RefTypeConst.In,
                StorageCode = "KHO-NB",
                DTimeFrom = now.AddDays(-2),
                CreatedDTime = now,
                CreatedBy = "seed",
                Remark = "Seed nhập kho Ninh Bình",
                FlagInDay = "0",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.WOSchedules.AnyAsync())
        {
            var createdDate = DateTime.Today.ToString("yyyy-MM-dd");
            db.WOSchedules.Add(new WOSchedule
            {
                CreatedDate = createdDate,
                CreatedBy = "seed",
                FilePath = $"/imports/wo/WO_{DateTime.Today:yyyyMMdd}.xlsx",
                Remark = "Seed kế hoạch sản xuất Wave 13",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new WOScheduleDetail
                    {
                        CreatedDate = createdDate,
                        WorkOrderNo = "WO-2026-06-01",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        ColorCode = "PW6/BLK",
                        QtyOrder = 100,
                        QtyProduct = 40,
                        QtyRemain = 60,
                        QtyCurrProduct = 40,
                        QtyCurrEstimate = 20,
                        QtyCurrTotal = 60,
                        QtyCFOrder = 100,
                        QtyRemainOrder = 60
                    }
                ],
                DetailDates =
                [
                    new WOScheduleDetailDate
                    {
                        CreatedDate = createdDate,
                        WorkOrderNo = "WO-2026-06-01",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        ColorCode = "PW6/BLK",
                        PlanDate = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd"),
                        QtyPlan = 20
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MapSGSOs.AnyAsync())
        {
            db.MapSGSOs.Add(new MapSGSO
            {
                GroupCode = "GRP_SALES_HQ",
                ObjectCode = "MENU_DLRCONTRACT",
                sg_GroupName = "Nhóm Kinh doanh HQ",
                so_ObjectName = "Quản lý hợp đồng bán lẻ",
                so_ServiceCode = "DMSSALES",
                so_ObjectType = "MENU",
                so_FlagExecModal = "0",
                so_FlagActive = "1",
                BizUserType = "MAIN.HQ",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MapSGSUs.AnyAsync())
        {
            db.MapSGSUs.Add(new MapSGSU
            {
                GroupCode = "GRP_SALES_HQ",
                UserCode = "admin@minidms.local",
                sg_GroupName = "Nhóm Kinh doanh HQ",
                su_UserName = "Quản trị hệ thống",
                sg_FlagActive = "1",
                PartnerCode = "WEBHTC",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.AutoMapVINStorageRates.AnyAsync())
        {
            db.AutoMapVINStorageRates.Add(new AutoMapVINStorageRate
            {
                StorageCode = "KHO-NB",
                ModelCode = "BN7I-CKD",
                ModelName = "Hyundai Accent",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT Đặc biệt",
                ColorExtCode = "PW6",
                ColorExtNameVN = "Trắng",
                MBTVal = 100m,
                MBVal = 50m,
                MTVal = 20m,
                MNVal = 30m,
                FlagActive = "1",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Wave 14 Turbo-A: 14 cụm nghiệp vụ phi-Rpt* (idempotent)
        if (!await db.AutoMapVINDistributionSumRates.AnyAsync())
        {
            db.AutoMapVINDistributionSumRates.Add(new AutoMapVINDistributionSumRate
            {
                ModelCode = "BN7I-CKD",
                ModelName = "Hyundai Accent",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT Đặc biệt",
                ColorExtCode = "PW6",
                ColorExtNameVN = "Trắng",
                MBVal = 50m,
                MTVal = 20m,
                MNVal = 30m,
                FlagActive = "1",
                LogLUDateTime = now,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.DlrContractDtlHiss.AnyAsync())
        {
            db.DlrContractDtlHiss.Add(new DlrContractDtlHis
            {
                DealerCode = "VS058",
                DlrContractNo = "HD-VS058-2026-001",
                DlrContractNoUser = "HD-001/2026",
                FullName = "Nguyễn Văn Khách",
                VersionDTimeCurr = now.ToString("yyyy-MM-dd HH:mm:ss"),
                UpdateBy = "seed",
                UserName = "Admin Seed",
                ModelCode = "BN7I-CKD",
                ModelName = "Hyundai Accent",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT Đặc biệt",
                ColorCode = "PW6",
                ColorPairVn = "Trắng/Đen",
                ColorPairEn = "White/Black",
                Qty = 1m,
                ContractUpdateType = "CREATE",
                DlvExpectedDate = DateTime.Today.AddDays(10).ToString("yyyy-MM-dd"),
                CreatedDate = now
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RQBankingTransactions.AnyAsync())
        {
            db.RQBankingTransactions.Add(new RQBankingTransaction
            {
                RQ_BankingTransNo = "BKTR202606010001",
                DealerCode = "VS058",
                MD_DealerName = "Hyundai Phạm Văn Đồng",
                MD_TaxCode = "0101234567",
                BankCode = "VCB",
                MB_BankName = "Vietcombank",
                BizResNumber = "0101234567",
                Remark = "Giải ngân thanh toán xe lô 1",
                BkTransStatus = RQBankingTransConst.BkTransStatus.Pending,
                BkTransBankStatus = RQBankingTransConst.BkTransBankStatus.Pending,
                CreatedDate = now,
                CreatedBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Pmts =
                [
                    new RQBankingTransPmt
                    {
                        RQ_BankingTransNo = "BKTR202606010001",
                        BkTransType = "PMT",
                        PaymentNo = "PMT-2606-001",
                        PaymentType = "CK",
                        DisbursementType = "THANG",
                        TransferAmount = 500_000_000m,
                        LoanPeriod = 6,
                        InterestRate = 8.5m,
                        ReceivingUnit = "Hyundai Thành Công"
                    }
                ],
                PmtDtls =
                [
                    new RQBankingTransPmtDtl
                    {
                        RQ_BankingTransNo = "BKTR202606010001",
                        CarId = "CAR-SEED-001",
                        VIN = "RLH00000000000001",
                        ModelCode = "BN7I-CKD",
                        SpecDescription = "Accent 1.5 AT",
                        PMTPercent = 100m,
                        PMTAmount = 500_000_000m,
                        AmountActual = 500_000_000m
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RecCretaFLAwardMinutess.AnyAsync())
        {
            db.RecCretaFLAwardMinutess.Add(new RecCretaFLAwardMinutes
            {
                CretaFLAwardMinutesNo = "CRFL202606010001",
                DealerCode = "VS058",
                DealerName = "Hyundai Phạm Văn Đồng",
                CretaFLAwardMinutesStatus = CretaFLAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new RecCretaFLAwardMinutesDetail
                    {
                        CretaFLAwardMinutesNo = "CRFL202606010001",
                        DealerCode = "VS058",
                        MemberCode = "MB-SEED-01",
                        LicensePlate = "30A-99999",
                        PointType = "CRETAFL",
                        RefNo = "REF-CRFL-SEED-01",
                        PointsBeforeVAT = 1000m,
                        VAT = 10m,
                        VATAmount = 100m,
                        PointsWithVAT = 1100m,
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RecDLConfirmTVBHAwardMinutess.AnyAsync())
        {
            db.RecDLConfirmTVBHAwardMinutess.Add(new RecDLConfirmTVBHAwardMinutes
            {
                DLConfirmTVBHAwardMinutesNo = "DLTV202606010001",
                DealerCode = "VS058",
                DealerName = "Hyundai Phạm Văn Đồng",
                DLConfirmTVBHAwardMinutesStatus = DLConfirmTVBHAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new RecDLConfirmTVBHAwardMinutesDetail
                    {
                        DLConfirmTVBHAwardMinutesNo = "DLTV202606010001",
                        VIN = "RLH00000000000001",
                        DealerCode = "VS058",
                        OficialDisNumber = "CV-TVBH-2026-01",
                        SMCode = "SM-SEED-01",
                        SMName = "Nguyễn Văn Bán Hàng",
                        SupportCosts = 2_000_000m,
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RecHTVConfirmTVBHAwardMinutess.AnyAsync())
        {
            db.RecHTVConfirmTVBHAwardMinutess.Add(new RecHTVConfirmTVBHAwardMinutes
            {
                HTVConfirmTVBHAwardMinutesNo = "HTVTV202606010001",
                HTVConfirmTVBHAwardMinutesStatus = HTVConfirmTVBHAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new RecHTVConfirmTVBHAwardMinutesDetail
                    {
                        HTVConfirmTVBHAwardMinutesNo = "HTVTV202606010001",
                        DealerCode = "VS058",
                        DealerName = "Hyundai Phạm Văn Đồng",
                        RefNo = "CV-HTV-TVBH-01",
                        TotalAmount = 10_000_000m,
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.RecSaleAwardMinutess.AnyAsync())
        {
            db.RecSaleAwardMinutess.Add(new RecSaleAwardMinutes
            {
                SaleAwardMinutesNo = "SAM202606010001",
                DealerCode = "VS058",
                DealerName = "Hyundai Phạm Văn Đồng",
                SaleAwardMinutesStatus = SaleAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new RecSaleAwardMinutesDtl
                    {
                        SaleAwardMinutesNo = "SAM202606010001",
                        VIN = "RLH00000000000001",
                        DealerCode = "VS058",
                        DealerName = "Hyundai Phạm Văn Đồng",
                        DocumentNo = "CV-SALE-2026-01",
                        AmountAward = 5_000_000m,
                        ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentAVMs.AnyAsync())
        {
            db.PmtPaymentAVMs.Add(new PmtPaymentAVM
            {
                PaymentAVMNo = "PAVM202606010001",
                AmountTotal = 6_500_000m,
                VAT = 10m,
                CreateDTime = now,
                CreateBy = "seed",
                HTVSignStatus = PaymentAVMConst.Status.Approved2,
                TCMSSignStatus = "A",
                PaymentAVMStatus = PaymentAVMConst.Status.Finished,
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentAVMDetail
                    {
                        PaymentAVMNo = "PAVM202606010001",
                        VIN = "RLH00000000000001",
                        AVMCode = "AVM-360",
                        AVMName = "Camera 360 AVM",
                        UnitPrice = 6_500_000m,
                        PaymentAVMDtlStatus = PaymentAVMConst.Status.Finished,
                        ModelCode = "BN7I-CKD",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentAVMSs.AnyAsync())
        {
            db.PmtPaymentAVMSs.Add(new PmtPaymentAVMS
            {
                PaymentAVMSNo = "PAVMS202606010001",
                AmountTotal = 6_500_000m,
                VAT = 10m,
                VATAmountTotal = 650_000m,
                PmtPeriodStartDTime = new DateTime(now.Year, now.Month, 1),
                PmtPeriodEndDTime = new DateTime(now.Year, now.Month, 15),
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentAVMSDetail
                    {
                        PaymentAVMSNo = "PAVMS202606010001",
                        VIN = "RLH00000000000001",
                        AVMCode = "AVM-360",
                        AVMName = "Camera 360 AVM",
                        UnitPrice = 6_500_000m,
                        VAT = 10m,
                        PaymentAVMNo = "PAVM202606010001",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentAVNs.AnyAsync())
        {
            db.PmtPaymentAVNs.Add(new PmtPaymentAVN
            {
                PaymentAVNNo = "PAVN202606010001",
                AmountTotal = 8_000_000m,
                VAT = 10m,
                CreateDTime = now,
                CreateBy = "seed",
                HTVSignStatus = PaymentAVNConst.Status.Approved2,
                TCMSSignStatus = "A",
                PaymentAVNStatus = PaymentAVNConst.Status.Finished,
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentAVNDetail
                    {
                        PaymentAVNNo = "PAVN202606010001",
                        VIN = "RLH00000000000001",
                        AVNCode = "AVN-10",
                        AVNName = "Màn hình AVN 10 inch",
                        AVNSerialNo = "SN-AVN-SEED-01",
                        UnitPrice = 8_000_000m,
                        PaymentAVNDtlStatus = PaymentAVNConst.Status.Finished,
                        ModelCode = "BN7I-CKD",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentAVNSs.AnyAsync())
        {
            db.PmtPaymentAVNSs.Add(new PmtPaymentAVNS
            {
                PaymentAVNSNo = "PAVNS202606010001",
                AmountTotal = 8_000_000m,
                VAT = 10m,
                VATAmountTotal = 800_000m,
                PmtPeriodStartDTime = new DateTime(now.Year, now.Month, 1),
                PmtPeriodEndDTime = new DateTime(now.Year, now.Month, 15),
                CreateDTime = now,
                CreateBy = "seed",
                HTVSignStatus = PaymentAVNSConst.Status.Approved2,
                TCMSSignStatus = "A",
                PaymentAVNSStatus = PaymentAVNSConst.Status.Finished,
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentAVNSDetail
                    {
                        PaymentAVNSNo = "PAVNS202606010001",
                        VIN = "RLH00000000000001",
                        AVNCode = "AVN-10",
                        AVNName = "Màn hình AVN 10 inch",
                        UnitPrice = 8_000_000m,
                        VAT = 10m,
                        PaymentAVNNo = "PAVN202606010001",
                        PaymentAVNSDtlStatus = PaymentAVNSConst.Status.Finished,
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentBDs.AnyAsync())
        {
            db.PmtPaymentBDs.Add(new PmtPaymentBD
            {
                PaymentBDNo = "PBD202606010001",
                PmtMonth = new DateTime(now.Year, now.Month, 1).ToString("yyyy-MM-01"),
                PmtPeriodStartDTime = new DateTime(now.Year, now.Month, 1),
                PmtPeriodEndDTime = new DateTime(now.Year, now.Month, 15),
                VAT = 10m,
                AmountTotal = 1_200_000m,
                CreateDTime = now,
                CreateBy = "seed",
                HTVSignStatus = PmtBDStatusConst.Status.Approved2,
                TCMSSignStatus = "A",
                PaymentBDStatus = PmtBDStatusConst.Status.Finished,
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentBDDetail
                    {
                        PaymentBDNo = "PBD202606010001",
                        VIN = "RLH00000000000001",
                        RefNo = "STO-SEED-01",
                        StorageCode = "KHO-NB",
                        BDCount = 1,
                        BDAmount = 1_200_000m,
                        AmountTotal = 1_200_000m,
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentELBs.AnyAsync())
        {
            db.PmtPaymentELBs.Add(new PmtPaymentELB
            {
                PaymentELBNo = "PELB202606010001",
                AmountTotal = 250_000m,
                VAT = 10m,
                CreateDTime = now,
                CreateBy = "seed",
                HTVSignStatus = PaymentELBConst.Status.Approved2,
                TCMSSignStatus = "A",
                PaymentELBStatus = PaymentELBConst.Status.Finished,
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentELBDetail
                    {
                        PaymentELBNo = "PELB202606010001",
                        VIN = "RLH00000000000001",
                        AVMCode = "ELB-01",
                        AVMName = "Tem năng lượng",
                        UnitPrice = 250_000m,
                        PaymentELBDtlStatus = PaymentELBConst.Status.Finished,
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentELBSs.AnyAsync())
        {
            db.PmtPaymentELBSs.Add(new PmtPaymentELBS
            {
                PaymentELBSNo = "PELBS202606010001",
                AmountTotal = 250_000m,
                VAT = 10m,
                VATAmountTotal = 25_000m,
                PmtPeriodStartDTime = new DateTime(now.Year, now.Month, 1),
                PmtPeriodEndDTime = new DateTime(now.Year, now.Month, 15),
                CreateDTime = now,
                CreateBy = "seed",
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentELBSDetail
                    {
                        PaymentELBSNo = "PELBS202606010001",
                        VIN = "RLH00000000000001",
                        AVMCode = "ELB-01",
                        AVMName = "Tem năng lượng",
                        UnitPrice = 250_000m,
                        VAT = 10m,
                        PaymentELBNo = "PELB202606010001",
                        LogLUDateTime = now,
                        LogLUBy = "seed"
                    }
                ]
            });
            await db.SaveChangesAsync();
        }

        await SeedWave15Async();
        await SeedWave16Async();
        await SeedWave17Async();
        await SeedWave18Async();
        await SeedWave19Async();
        await SeedRichEnterpriseDataAsync();
        await SeedCarModelImagesAsync();
        await SeedBiFisAndThiOnlineAsync();
        await SeedReplenishmentAndCycleCountAsync();
        await SeedLotGenealogyAndAuditAsync();
    }

    private async Task SeedIfEmptyAsync<T>(DbSet<T> set, Func<IEnumerable<T>> factory) where T : class
    {
        if (await set.AnyAsync()) return;
        set.AddRange(factory());
        await db.SaveChangesAsync();
    }

    private async Task SeedWave15Async()
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var pmtMonth = monthStart.ToString("yyyy-MM-01");
        var pmtMonthView = monthStart.ToString("yyyy-MM");

        await SeedIfEmptyAsync(db.MstAreas, () =>
        [
            new MstArea { AreaCode = "MB", AreaName = "Miền Bắc", Level = "1", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstArea { AreaCode = "MT", AreaName = "Miền Trung", Level = "1", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstArea { AreaCode = "MN", AreaName = "Miền Nam", Level = "1", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstProvinces, () =>
        [
            new MstProvince { ProvinceCode = "HN", AreaCode = "MB", ProvinceName = "Thành phố Hà Nội", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "DN", AreaCode = "MT", ProvinceName = "Thành phố Đà Nẵng", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "HCM", AreaCode = "MN", ProvinceName = "Thành phố Hồ Chí Minh", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstBanks, () =>
        [
            new MstBank
            {
                BankCode = "VCB", BankCodeParent = "ALL", BankName = "Ngân hàng TMCP Ngoại thương Việt Nam",
                FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "1", FlagActive = "1",
                ProvinceCode = "HN", ProvinceName = "Thành phố Hà Nội", NumberOfGuaranteeExt = 30, BizUserType = "BANK.HO",
                PICEmail = "vcb-ho@example.com", LogLUDateTime = now, LogLUBy = "seed"
            },
            new MstBank
            {
                BankCode = "TCB", BankCodeParent = "ALL", BankName = "Ngân hàng TMCP Kỹ thương Việt Nam",
                FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "0", FlagActive = "1",
                ProvinceCode = "HN", ProvinceName = "Thành phố Hà Nội", NumberOfGuaranteeExt = 15, BizUserType = "BANK.HO",
                PICEmail = "tcb-ho@example.com", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstBankAccounts, () =>
        [
            new MstBankAccount
            {
                AccountNo = "0011001234567", BankCode = "VCB", DealerCode = "HTC", AccountName = "Công ty CP Liên doanh Ô tô Hyundai Thành Công",
                FlagAccGrtClaim = "1", FlagActive = "1", AccountNoHTC = "0011001234567", DealerName = "HTC", BankName = "Vietcombank",
                LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstBankDealers, () =>
        [
            new MstBankDealer
            {
                DealerCode = "DL001", BankCode = "VCB", BankName = "Vietcombank", DealerName = "Hyundai Giải Phóng",
                FlagActive = "1", FlagBankGrt = "1", FlagBankPmt = "1", CreditContractNo = "HDTD-2026-001",
                CreditContractDate = pmtMonth, CreditAmount = 50_000_000_000m, LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.ESignFiles, () =>
        [
            new ESignFile
            {
                FileName = "sample-esign-2026.pdf", FileType = ".pdf", FilePath = "/TempFiles/sample-esign-2026.pdf",
                FileDate = now.ToString("yyyy-MM-dd HH:mm:ss"), BusinessCode = "PmtPaymentStorage", RecordKey = "PSTG202606010001",
                SignStep = "TCMS", FileSizeBytes = 102400, UploadBy = "seed", UploadDTime = now
            }
        ]);

        await SeedIfEmptyAsync(db.InvoiceTempInvoices, () =>
        [
            new InvoiceTempInvoice
            {
                TInvoiceCode = "TINV-HTC-01", NetworkID = "4056000", DealerCode = "DL001", MST = "0108123456",
                PaymentMethodCode = "CK", InvoiceType = "01GTKT", TInvoiceName = "Hóa đơn GTGT bán xe ô tô",
                FormNo = "1", Sign = "C26THT", InvoiceCode = "QINV-01", NNTName = "Đại lý Hyundai Giải Phóng",
                NNTAddress = "Số 5 Ngọc Hồi, Hoàng Mai, Hà Nội", NNTAccNo = "0011001234567", NNTBankName = "Vietcombank",
                FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.PivotKHSXItems, () =>
        [
            new PivotKHSXItem
            {
                AUTOID = "1", MNFPLNO = "KHSX-2026-06", MNFPLTYPE = "M", SHOPCCCODE = "ASSY1", LINECODE = "LINE-A",
                ORDERNO = "ORD-SX-001", SPECCODE = "BN7I-STD-01", LOTNO = "LOT-2606-01", MODELCODE = "BN7I-CKD",
                COLORCODE = "W3H/BLK", CALENDARTYPE = "D", DATE = now.ToString("yyyy-MM-dd"), QTYPLAN = 12, MNFPLIDX = 1,
                MNFPLSTATUS = "A", FACTORYCODE = "HTMV1", MCS_SPECDESCRIPTION = "Accent 1.5 AT Tiêu chuẩn",
                VIN_COLOR_VN_COMBINED = "Trắng/Đen", MONHTMNFIDX = "1.1", SHOPCCCODEIDX = 1, LOTIDX = 1, SHOPCCCODECP = "ASSY1"
            }
        ]);

        await SeedIfEmptyAsync(db.PivotMnfPlanMnfSummaryItems, () =>
        [
            new PivotMnfPlanMnfSummaryItem
            {
                LOTNO = "LOT-2606-01", SHOPCCCODE = "ASSY1", ORDERNO = "ORD-SX-001", SPECCODE = "BN7I-STD-01",
                SPECDESCRIPTION = "Accent 1.5 AT Tiêu chuẩn", MODELCODE = "BN7I-CKD", MODELNAME = "Hyundai Accent",
                COLORCODE = "W3H", COLORNAMEVN = "Trắng", EFFDATE = now.ToString("yyyy-MM-dd"),
                QTYMNF = 10, QTYPLAN = 12, QTYRESULT = -2
            }
        ]);

        await SeedIfEmptyAsync(db.ReportPivotRetailContractItems, () =>
        [
            new ReportPivotRetailContractItem
            {
                TypeReport = "1", DCDEALERCODE = "DL001", DEALERNAME = "Hyundai Giải Phóng",
                SPECCODE = "BN7I-STD-01", MODELCODE = "BN7I-CKD", COLORCODE = "W3H", SPECDESCRIPTION = "Accent 1.5 AT",
                COLOREXTNAMEVN = "Trắng", DLRCONTRACTNO = "HD-DL001-001", TONDAUCHUAGIAO = 3, PHATSINHTRONGKY = 5,
                GIAOXETRONGKY = 4, SOLUONGHUY = 1, SOLUONGHUYRC = 1, SOLUONGHUYPS = 0, TONCUOICHUAGIAO = 3,
                AREACODEDEALER = "MB", AREANAMEDEALER = "Miền Bắc", BANKCODE = "VCB", BANKNAME = "Vietcombank",
                SALESTYPENAMEVN = "Bán lẻ thông thường", UNITPRICE = 489_000_000m, CREATEDDATE = now.ToString("yyyy-MM-dd"),
                ZONECODE = "Z1", ZONENAME = "Vùng 1", COLTHANG = pmtMonthView, COLTONCUOICHUAGIAO = 3, COLPHATSINHTRONGKY = 5
            }
        ]);

        await SeedIfEmptyAsync(db.ReportPivotRevenueBySpecItems, () =>
        [
            new ReportPivotRevenueBySpecItem
            {
                RptYear = now.Year.ToString(), DEALERCODE = "DL001", DEALERNAME = "Hyundai Giải Phóng",
                COMPANYNAME = "Công ty CP Giải Phóng", MODELCODE = "BN7I-CKD", ACTUALSPEC = "BN7I-STD-01",
                SPECDESCRIPTION = "Accent 1.5 AT Tiêu chuẩn", ASSEMBLYSTATUS = "CKD",
                SOLUONG_01 = 4, TONGDOANHTHU_01 = 1_956_000_000m, SOLUONG_02 = 6, TONGDOANHTHU_02 = 2_934_000_000m,
                SOLUONG = 10, TONGDOANHTHU = 4_890_000_000m
            }
        ]);

        await SeedIfEmptyAsync(db.PmtPaymentGPSs, () =>
        [
            new PmtPaymentGPS
            {
                PaymentGPSNo = "PGPS202606010001", PmtMonth = pmtMonth, PmtMonthView = pmtMonthView,
                CreateDateTime = now, CreateBy = "seed", AmountTotal = 1_500_000m, VAT = 10m,
                UnitPriceVAT = 150_000m, TotalAmountVAT = 1_650_000m, HTVSignStatus = "P", TCMSSignStatus = "P",
                PaymentGPSStatus = "P", LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentGPSDetail
                    {
                        PaymentGPSNo = "PGPS202606010001", VIN = "RLH00000000000001", ModelCode = "BN7I-CKD",
                        ModelName = "Hyundai Accent", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT",
                        GPSID = "GPS-88001", GPSStartDate = pmtMonth, PlanCostGPSDate = 30, PriceGPS = 50_000m,
                        ContractGPS = "HD-GPS-2026", CostGPSStartDate = pmtMonth, CostGPSEndDate = monthStart.AddDays(29).ToString("yyyy-MM-dd"),
                        DeductDate = 0, ActualCostGPSDate = 30, AmountGPS = 1_500_000m, PaymentGPSDtlStatus = "P",
                        LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);

        await SeedIfEmptyAsync(db.PmtPaymentPremiums, () =>
        [
            new PmtPaymentPremium
            {
                PaymentPremiumNo = "PPREM202606010001", AmountTotal = 1_200_000m, VAT = 10m,
                CreateDTime = now, CreateBy = "seed", HTVSignStatus = "F", HTVSignDTime = now, HTVSignBy = "seed",
                TCMSSignStatus = "A", TCMSSignDTime = now, TCMSSignBy = "seed", PaymentPremiumStatus = "F",
                LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentPremiumDetail
                    {
                        PaymentPremiumNo = "PPREM202606010001", VIN = "RLH00000000000001", EngineNo = "G4FL123456",
                        InStorageDate = pmtMonth, SpecCode = "BN7I-STD-01", AVMCode = "PREM-01", AVMName = "Tem Premium",
                        UnitPrice = 1_200_000m, PaymentPremiumDtlStatus = "F", ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent",
                        ColorExtNameVN = "Trắng", LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            },
            new PmtPaymentPremium
            {
                PaymentPremiumNo = "PPREM202606010002", AmountTotal = 1_300_000m, VAT = 10m,
                CreateDTime = now, CreateBy = "seed", HTVSignStatus = "P", TCMSSignStatus = "P", PaymentPremiumStatus = "P",
                LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentPremiumDetail
                    {
                        PaymentPremiumNo = "PPREM202606010002", VIN = "RLH00000000000002", EngineNo = "G4FL654321",
                        InStorageDate = pmtMonth, SpecCode = "BN7I-STD-01", AVMCode = "PREM-01", AVMName = "Tem Premium",
                        UnitPrice = 1_300_000m, PaymentPremiumDtlStatus = "P", ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent",
                        ColorExtNameVN = "Đen", LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);

        await SeedIfEmptyAsync(db.PmtPaymentPremiumSs, () =>
        [
            new PmtPaymentPremiumS
            {
                PaymentPremiumSNo = "PPREMS202606010001", AmountTotal = 1_200_000m, VAT = 10m, VATAmountTotal = 120_000m,
                PmtPeriodStartDTime = monthStart.AddMonths(-1), PmtPeriodEndDTime = monthStart.AddMonths(-1).AddDays(14),
                CreateDTime = now, CreateBy = "seed", LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentPremiumSDetail
                    {
                        PaymentPremiumSNo = "PPREMS202606010001", VIN = "RLH00000000000001", EngineNo = "G4FL123456",
                        InStorageDate = pmtMonth, PaymentPremiumNo = "PPREM202606010001", VAT = 10m,
                        SpecCode = "BN7I-STD-01", AVMCode = "PREM-01", AVMName = "Tem Premium", UnitPrice = 1_200_000m,
                        ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", ColorExtNameVN = "Trắng",
                        LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);

        await SeedIfEmptyAsync(db.PmtPaymentStorages, () =>
        [
            new PmtPaymentStorage
            {
                PaymentStorageNo = "PSTG202606010001", PmtMonth = monthStart.AddMonths(-1).ToString("yyyy-MM-01"),
                PmtPeriodStartDTime = monthStart.AddMonths(-1), PmtPeriodEndDTime = monthStart.AddDays(-1),
                VAT = 10m, AmountTotal = 800_000m, AmountVAT = 80_000m, AmountVATTotal = 880_000m,
                HTVSignStatus = "A2", TCMSSignStatus = "A", PaymentStorageStatus = "F",
                CreateDateTime = now, CreateBy = "seed", LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentStorageDetail
                    {
                        PaymentStorageNo = "PSTG202606010001", VIN = "RLH00000000000001", RefNo = "REF-STG-001",
                        StorageCode = "KHO-NB", DealerCode = "DL001", DateBegin = pmtMonth,
                        DateEnd = monthStart.AddDays(14).ToString("yyyy-MM-dd"), DateCount = 15, DelayTransport = 5,
                        AmountBCP = 200_000m, AmountLK = 600_000m, AmountTotal = 800_000m,
                        ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", ActualSpec = "BN7I-STD-01",
                        LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);
    }

    private async Task SeedWave16Async()
    {
        var now = DateTime.UtcNow;
        var today = now.ToString("yyyy-MM-dd");

        await SeedIfEmptyAsync(db.MstCarModels, () =>
        [
            new MstCarModel { ModelCode = "BN7I-CKD", ModelProductionCode = "BN7I", ModelName = "Hyundai Accent", SegmentType = "B-Sedan", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "SU2I-CKD", ModelProductionCode = "SU2I", ModelName = "Hyundai Creta", SegmentType = "B-SUV", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCarStdOpts, () =>
        [
            new MstCarStdOpt { ModelCode = "BN7I-CKD", StdOptCode = "STD-01", GradeCode = "GLS", StdOptDescription = "Tiêu chuẩn 1.5 AT", GradeDescription = "Bản Tiêu chuẩn", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCarOCNs, () =>
        [
            new MstCarOCN { ModelCode = "BN7I-CKD", OCNCode = "OCN-01", OCNDescription = "Gói trang bị tiêu chuẩn 2026", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCarSpecs, () =>
        [
            new MstCarSpec
            {
                ModelCode = "BN7I-CKD", RootSpec = "BN7I-STD", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                StdOptCode = "STD-01", OCNCode = "OCN-01", OCNDescription = "Gói trang bị tiêu chuẩn 2026", GradeCode = "GLS",
                AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 5, QuotaDate = 30,
                FlagActive = "1", UnitPrice = 489_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstCarColors, () =>
        [
            new MstCarColor
            {
                ModelCode = "BN7I-CKD", ColorCode = "W3H/BLK", SpecCode = "BN7I-STD-01", ColorExtType = "Solid",
                ColorExtCode = "W3H", ColorExtName = "Atlas White", ColorExtNameVN = "Trắng",
                ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen",
                ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Trắng / Đen", Color_Int_Ext_EN = "Atlas White / Black",
                LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstCarPrices, () =>
        [
            new MstCarPrice
            {
                SOType = "NORM", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                EffectiveDate = today, UnitPrice = 489_000_000m, ModelCode = "BN7I-CKD", ColorCode = "W3H/BLK",
                WSPriceGroupCode = "ALL", ProductionYear = now.Year, WSPriceGroupName = "Tất cả nhóm giá",
                LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstAmplitudeApprOrds, () =>
        [
            new MstAmplitudeApprOrd
            {
                DealerCode = "DL001", ModelCode = "BN7I-CKD", AmplitudeOrdMax = 15m, AmplitudePlanMax = 20m,
                md_DealerName = "Hyundai Giải Phóng", mcm_ModelName = "Hyundai Accent", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstATMVNewSpecs, () =>
        [
            new MstATMVNewSpec
            {
                ATMVNSCode = "ATMVNS-2026-001", CreateDTime = now, CreateBy = "seed", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new MstATMVNewSpecDtl
                    {
                        ATMVNSCode = "ATMVNS-2026-001", SpecCode = "BN7I-STD-01", EffDateStart = today,
                        EffDateEnd = now.AddMonths(3).ToString("yyyy-MM-dd"), QtyMap = 25,
                        mcs_SpecCode = "BN7I-STD-01", mcs_ModelCode = "BN7I-CKD", mcs_SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                        LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);

        await SeedIfEmptyAsync(db.MstAVMs, () =>
        [
            new MstAVM { AVMCode = "AVM-360", AVMName = "Camera 360 độ AVM", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstAVMSpecs, () =>
        [
            new MstAVMSpec { AVMCode = "AVM-360", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstAVNs, () =>
        [
            new MstAVN { AVNCode = "AVN-10", AVNName = "Màn hình AVN 10.25 inch", AVNCodeUser = "AVN10-GEN5", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCabinCertificates, () =>
        [
            new MstCabinCertificate { CabinCertificateNo = "GCN-CABIN-001", CarType = "Xe tải Porter H150", FlagActive = "1", CreatedDate = now, CreatedBy = "seed", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCalendars, () =>
        [
            new MstCalendar { CalendarType = "WORKINGDAY", Date = today, StatusValue = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCarAllocationByAreas, () =>
        [
            new MstCarAllocationByArea
            {
                ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                MBPercent = 45m, MTPercent = 20m, MNPercent = 35m, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstCarCancelTypes, () =>
        [
            new MstCarCancelType { CarCancelType = "CANCEL-CUST", CarCancelTypeName = "Khách hàng thay đổi nhu cầu", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCarDriverTests, () =>
        [
            new MstCarDriverTest
            {
                DrvTestPlateNo = "30A-999.01", SpecCode = "BN7I-STD-01", ModelCode = "BN7I-CKD", ColorCode = "W3H/BLK",
                DealerCode = "DL001", DrvTestVIN = "RLH00000000009001", Remark = "Xe lái thử mẫu Accent",
                DrvTestEngineNo = "G4FL990001", Price = 489_000_000m, AmountSupport1 = 15_000_000m, DateSupport1 = today,
                DealerName = "Hyundai Giải Phóng", ModelName = "Hyundai Accent", SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                Color_Int_Ext_VN = "Trắng / Đen", FlagActive = "1", CreatedDate = now, LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstCardTypes, () =>
        [
            new MstCardType { IDCardType = "CCCD", IDCardTypeName = "Căn cước công dân", CreatedDate = now, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCardType { IDCardType = "PASSPORT", IDCardTypeName = "Hộ chiếu", CreatedDate = now, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCarInvoices, () =>
        [
            new MstCarInvoice { SpecCode = "BN7I-STD-01", VehiclesType = "Ô tô con chở người", NumberOfSeats = 5, CarType = "Sedan", VAT = 10m, LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstContractUpdateTypes, () =>
        [
            new MstContractUpdateType { ContractUpdateType = "CHANGE-SPEC", ContractUpdateTypeName = "Điều chỉnh thông số kỹ thuật xe", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCostTypes, () =>
        [
            new MstCostType { CostTypeCode = "COST-VC", CostTypeName = "Chi phí vận chuyển xe", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCtmRangeAges, () =>
        [
            new MstCtmRangeAge { RangeAgeCode = "25-34", RangeAgeName = "Từ 25 đến 34 tuổi", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCtmRangeAge { RangeAgeCode = "35-44", RangeAgeName = "Từ 35 đến 44 tuổi", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCtrCancelTypeDtls, () =>
        [
            new MstCtrCancelTypeDtl { CtrCTDNo = "RC1-01", CtrCTDName = "Khách hàng không vay được ngân hàng", CtrCType = "RC1", mcct_CtrCTypeName = "Lý do tài chính", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);
    }

    private async Task SeedWave17Async()
    {
        var now = DateTime.UtcNow;
        var today = now.ToString("yyyy-MM-dd");
        var endQuarter = now.AddMonths(3).ToString("yyyy-MM-dd");

        await SeedIfEmptyAsync(db.MstCustomerBases, () =>
        [
            new MstCustomerBase { CustomerBaseCode = "CB-RETAIL", CustomerBaseName = "Khách hàng cá nhân bán lẻ", FlagActive = "1", LogLUDateTime = now, LogLuBy = "seed" },
            new MstCustomerBase { CustomerBaseCode = "CB-FLEET", CustomerBaseName = "Khách hàng doanh nghiệp / Lô", FlagActive = "1", LogLUDateTime = now, LogLuBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstCustomerTypes, () =>
        [
            new MstCustomerType { CustomerType = "CN", CustomerTypeName = "Cá nhân", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCustomerType { CustomerType = "DN", CustomerTypeName = "Doanh nghiệp", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDealers, () =>
        [
            new MstDealer
            {
                DealerCode = "DL001", DealerType = "3S", ProvinceCode = "HN", AreaCode = "MB", AreaName = "Miền Bắc",
                DealerName = "Hyundai Giải Phóng", FlagDirect = "0", FlagActive = "1", DealerScale = "3S",
                DealerPhoneNo = "02436813988", CompanyName = "Công ty CP Ô tô Giải Phóng", CompanyAddress = "Số 5 Ngọc Hồi, Hoàng Mai, Hà Nội",
                TaxCode = "0101234567", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0",
                LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstDealerInventoryThresholds, () =>
        [
            new MstDealerInventoryThreshold { DealerCode = "DL001", ModelCode = "BN7I-CKD", Qty = 10m, FlagActive = "1", MD_DealerName = "Hyundai Giải Phóng", MCM_ModelName = "Hyundai Accent", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDealerSales, () =>
        [
            new MstDealerSale
            {
                DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", DealerSaleCode = "DL001-SR1",
                DealerSaleName = "Showroom Giải Phóng 3S", DealerSaleAddress = "Số 5 Ngọc Hồi, Hoàng Mai, Hà Nội",
                ProvinceCode = "HN", ProvinceName = "Hà Nội", FlagActive = "1", CreateDTime = now, CreateBy = "seed", LogLUDTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstDealerSalesGroupTypes, () =>
        [
            new MstDealerSalesGroupType { SalesGroupType = "RETAIL", SalesGroupTypeName = "Bán lẻ", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstDealerSalesGroupType { SalesGroupType = "FLEET", SalesGroupTypeName = "Bán lô doanh nghiệp", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDealerSalesTypes, () =>
        [
            new MstDealerSalesType { SalesType = "RT-STD", SalesGroupType = "RETAIL", SalesTypeName = "Retail Standard", SalesTypeNameVN = "Bán lẻ tiêu chuẩn", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDealerTypes, () =>
        [
            new MstDealerType { DealerType = "3S", DealerTypeName = "Đại lý tiêu chuẩn 3S", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstDealerType { DealerType = "1S", DealerTypeName = "Showroom 1S", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDealerZones, () =>
        [
            new MstDealerZone { DealerCode = "DL001", ZoneCode = "ZONE-MB", Remark = "Khu vực Miền Bắc", FlagActive = "1", MD_DealerName = "Hyundai Giải Phóng", MZ_ZoneName = "Miền Bắc", LogLUDTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDelayTransportss, () =>
        [
            new MstDelayTransports { StorageCode = "KHO-NB", StorageName = "Kho Ninh Bình", DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", DelayTransport = 2, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDepartments, () =>
        [
            new MstDepartment { DepartmentCode = "DEPT-KD", DepartmentName = "Phòng Kinh doanh", DepartmentDesc = "Kinh doanh xe & đại lý", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDeviceTypes, () =>
        [
            new MstDeviceType { DeviceTypeCode = "GPS", DeviceTypeName = "Thiết bị định vị GPS", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDeviceType { DeviceTypeCode = "AVN", DeviceTypeName = "Màn hình giải trí AVN", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDeviceTypeSpecs, () =>
        [
            new MstDeviceTypeSpec { DeviceTypeCode = "GPS", SpecCode = "BN7I-STD-01", FlagActive = "1", DeviceTypeName = "Thiết bị định vị GPS", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDevicePriceSpecs, () =>
        [
            new MstDevicePriceSpec { DeviceTypeCode = "GPS", SpecCode = "BN7I-STD-01", DeviceCode = "GPS-V2", EffectiveDate = today, DeviceName = "Bộ GPS V2 tiêu chuẩn", Price = 2500000m, VAT = 8m, PriceVAT = 2700000m, SpecDescription = "Accent 1.5 AT", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDiscounts, () =>
        [
            new MstDiscount { EffectiveDate = today, EffectiveDateEnd = endQuarter, DiscountPercent = 1.5m, PenaltyPercent = 0.05m, FnExpPercent = 0.8m, PmtDsTCGPercent = 1.0m, PenaltyPercentTCKT = 0.04m, LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDistricts, () =>
        [
            new MstDistrict { DistrictCode = "HM", ProvinceCode = "HN", DistrictName = "Quận Hoàng Mai", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstDistrict { DistrictCode = "Q1", ProvinceCode = "HCM", DistrictName = "Quận 1", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstDOATConditions, () =>
        [
            new MstDOATCondition
            {
                DOATConditionCode = "DOAT-SEED-001", EffDateStart = today, EffDateEnd = endQuarter,
                FlagCQEndDate = "1", FlagTaxPaymentDate = "1", FlagPtmCoc = "1", FlagModel = "1",
                ValFrom = 10m, ValTo = 100m, FlagDutyComplete = "0", DutyCompleteValFrom = 0m, DutyCompleteValTo = 0m,
                CreateDTime = now, CreateBy = "seed", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed",
                Details = [new MstDOATConditionDtl { DOATConditionCode = "DOAT-SEED-001", ModelCode = "BN7I-CKD" }]
            }
        ]);

        await SeedIfEmptyAsync(db.MstEmailStaffWarnings, () =>
        [
            new MstEmailStaffWarning { EmailSWCode = "WARN-GUARANTEE", EmailSWValue = "canhbao.baolanh@hyundai.vn", Remark = "Cảnh báo bảo lãnh sắp hết hạn", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstFormBusinessSupports, () =>
        [
            new MstFormBusinessSupport { FormBusinessSupportCode = "FBS-TRAGOP", FormBusinessSupportName = "Hỗ trợ lãi suất trả góp", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstInsuranceCompanys, () =>
        [
            new MstInsuranceCompany { InsCompanyCode = "PVI", InsCompanyName = "Tổng công ty Bảo hiểm PVI", FlagActive = "1", BizUserType = "DN", CreatedDate = now, CreatedBy = "seed", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstInsuranceFees, () =>
        [
            new MstInsuranceFee { InsuranceContractNo = "HD-BHVC-2026", InsurancePercent = 0.085m, EffStartDate = today, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstInsuranceTypes, () =>
        [
            new MstInsuranceType { InsCompanyCode = "PVI", InsTypeCode = "BHVC-01", EffectiveDate = today, InsTypeName = "Bảo hiểm vật chất xe 1 năm", Rate = 1.45m, FlagActive = "1", CreatedDate = now, CreatedBy = "seed", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstInventoryCosts, () =>
        [
            new MstInventoryCost
            {
                CostTypeCode = "COST-VC", CostTypeName = "Chi phí lưu kho", StorageCode = "KHO-NB", StorageName = "Kho Ninh Bình",
                FlagActive = "1", ListModelCode = "BN7I-CKD", LogLUDTimeUTC = now, LogLUBy = "seed",
                Models = [new MstInventoryCostModel { CostTypeCode = "COST-VC", StorageCode = "KHO-NB", StorageName = "Kho Ninh Bình", ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", UnitPrice = 150000m, MCM_IsActive = "1", FlagExist = "1", LogLUDateTime = now, LogLUBy = "seed" }]
            }
        ]);

        await SeedIfEmptyAsync(db.MstInvoiceIDs, () =>
        [
            new MstInvoiceID { InvoiceIDCode = "1C26THT", InvoiceIDType = "HTC", CreatedDate = now, CreatedBy = "seed", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstInvoiceID { InvoiceIDCode = "1C26TTC", InvoiceIDType = "TCG", CreatedDate = now, CreatedBy = "seed", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstInvoiceSetups, () =>
        [
            new MstInvoiceSetup { ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", FlagInvoiceHTMV = "1", FlagInvoiceTCG = "0", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstMaintainTasks, () =>
        [
            new MstMaintainTask { MtnTkCode = "PDI-NEW", MtnTkName = "Kiểm tra PDI trước giao xe", MtnTkType = "PDI", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstMaintainTaskItems, () =>
        [
            new MstMaintainTaskItem { MtnTkCode = "PDI-NEW", MtnTkItemCode = "PDI-01", MtnTkItemName = "Kiểm tra ngoại thất & sơn", ViewIdx = 1, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);
    }

    private async Task SeedWave18Async()
    {
        var now = DateTime.UtcNow;
        var today = now.ToString("yyyy-MM-dd");
        var endQuarter = now.AddMonths(3).ToString("yyyy-MM-dd");

        await SeedIfEmptyAsync(db.MstMapVINSupplyDistributionSums, () =>
        [
            new MstMapVINSupplyDistributionSum { SPDBSCode = "SUM-MB", SPDBSName = "Tổng hợp phân phối Miền Bắc", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstMarriages, () =>
        [
            new MstMarriage { MarriageCode = "DOC-THAN", Description = "Độc thân", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstMarriage { MarriageCode = "DA-KET-HON", Description = "Đã kết hôn", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstMinInventories, () =>
        [
            new MstMinInventory { ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", QtyInv = 20m, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstMngRateTonKhoBanHangs, () =>
        [
            new MstMngRateTonKhoBanHang { DealerCode = "DL001", ModelCode = "BN7I-CKD", NguongBH = 15m, Remark = "Ngưỡng tồn kho bán hàng Q1", md_DealerName = "Hyundai Giải Phóng", mcm_ModelName = "Hyundai Accent", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstOrgCKSs, () =>
        [
            new MstOrgCKS { DealerCode = "DL001", OrgCKSNumber = "54010123456789ABCDEF", OrgCKSOrg = "VNPT-CA", EffDTimeStart = today, EffDTimeEnd = now.AddYears(2).ToString("yyyy-MM-dd"), Subject = "CN=HYUNDAI GIAI PHONG", MST = "0101234567", NNTFullName = "Công ty CP Ô tô Giải Phóng", FlagActive = "1", LogLUDTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstParamPDIs, () =>
        [
            new MstParamPDI { ParamCode = "PDI_MAX_DAYS", ParamValue = "7", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstParts, () =>
        [
            new MstPart { PartCode = "PT-LOC-DAU", PartName = "Lọc dầu động cơ 1.5", PartNameFS = "Loc dau dong co 1.5", PartDesc = "Phụ tùng bảo dưỡng định kỳ", PartUnitCodeStd = "CAI", PartUnitCodeDefault = "CAI", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstPaymentTerms, () =>
        [
            new MstPaymentTerm
            {
                PMTermNo = "PT-STD-2026", EffectiveDateFrom = today, EffectiveDateTo = endQuarter,
                DepositPercent = 10m, GuaranteePercent = 90m, GuaranteeDays = 30, DepositDutyEndDays = 7,
                GuaranteeEndDays = 45, DepositDealDateDays = 5, DutyCompletePercent = 100m,
                LogLUDateTime = now, LogLUBy = "seed",
                Details = [new MstPaymentTermDetail { PMTermNo = "PT-STD-2026", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", FlagDepositPmt = "1", MCM_ModelName = "Hyundai Accent", MCS_SpecDescription = "Accent 1.5 AT Tiêu chuẩn", LogLUDateTime = now, LogLUBy = "seed" }],
                Dealers = [new MstPaymentTermDealer { PMTermNo = "PT-STD-2026", DealerCode = "DL001", MD_DealerName = "Hyundai Giải Phóng", LogLUDateTime = now, LogLUBy = "seed" }]
            }
        ]);

        await SeedIfEmptyAsync(db.MstPaymentTypes, () =>
        [
            new MstPaymentType { PaymentType = "CK", PaymentTypeName = "Chuyển khoản ngân hàng", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstPaymentType { PaymentType = "BL", PaymentTypeName = "Bảo lãnh ngân hàng", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstPlants, () =>
        [
            new MstPlant { PlantCode = "HTMV-01", PlantName = "Nhà máy Hyundai Thành Công Ninh Bình", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstPointRegiss, () =>
        [
            new MstPointRegis { PointRegisCode = "PR-DL001-01", DealerCode = "DL001", PointRegisName = "Showroom Giải Phóng Km 9", MapLongitude = "105.8412", MapLatitude = "20.9631", Radius = 300m, FlagActive = "1", md_DealerName = "Hyundai Giải Phóng", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstPorts, () =>
        [
            new MstPort { PortCode = "HP-TANVU", PortName = "Cảng Tân Vũ Hải Phòng", ProvinceCode = "HP", PortAddress = "Đình Vũ, Hải An, Hải Phòng", PortType = "SEA", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstPortTypes, () =>
        [
            new MstPortType { PortType = "SEA", PortTypeName = "Cảng biển quốc tế", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstPortType { PortType = "ICD", PortTypeName = "Cảng cạn nội địa", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstPositions, () =>
        [
            new MstPosition { PositionCode = "TVBH", PositionDesc = "Tư vấn bán hàng", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstPosition { PositionCode = "TPKD", PositionDesc = "Trưởng phòng kinh doanh", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstQualifications, () =>
        [
            new MstQualification { QualificationCode = "DH", QualificationName = "Đại học", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstQualification { QualificationCode = "CD", QualificationName = "Cao đẳng", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstQuotas, () =>
        [
            new MstQuota
            {
                QuotaCode = "QT-2026-01", DealerCode = "DL001", QuotaName = "Quota nâng cấp Accent Q1",
                ModelCondition = "BN7I-CKD", ModelPromotion = "BN7I-CKD", SpecCodeCondition = "BN7I-STD-01", SpecCodePromotion = "BN7I-HIGH-01",
                QtyCondition = 1, QtyPromotion = 2, SOApprDateFrom = today, SOApprDateToInit = endQuarter, SOApprDateTo = endQuarter,
                FlagActive = "1", md_DealerName = "Hyundai Giải Phóng", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstRateApprOrderModelMaxs, () =>
        [
            new MstRateApprOrderModelMax { DealerCode = "DL001", ModelCode = "BN7I-CKD", RateApprMax = 80m, md_DealerName = "Hyundai Giải Phóng", mcm_ModelName = "Hyundai Accent", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstRegistrationInfos, () =>
        [
            new MstRegistrationInfo { RegistYear = now.Year.ToString(), ProvinceCode = "HN", ProvinceName = "Hà Nội", Qty = 1250m, RegistPercent = 18.5m, TotalAmount = 6750m, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstReqInvoiceTypes, () =>
        [
            new MstReqInvoiceType { ReqInvoiceType = "BASE", ReqInvoiceTypeName = "Hóa đơn gốc", FlagActive = "1", LogLUDTime = now, LogLUBy = "seed" },
            new MstReqInvoiceType { ReqInvoiceType = "ADJ", ReqInvoiceTypeName = "Hóa đơn điều chỉnh", FlagActive = "1", LogLUDTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSalesManCertificates, () =>
        [
            new MstSalesManCertificate
            {
                SMCerNo = "SMC-SEED-001", SMCode = "SM001", SMName = "Nguyễn Văn A", DepartmentCode = "SALES", SMType = "TVBH",
                DealerCode = "DL001", CertificateCode = "HTC-CERT-2026", CertificateName = "Chứng chỉ TVBH Chuẩn",
                EffStartCertificate = now.Date, EffEndCertificate = now.Date.AddYears(1), CreateDateTime = now, CreateBy = "seed", LogLUDateTime = now, LogLUBy = "seed"
            }
        ]);

        await SeedIfEmptyAsync(db.MstSalesManTypes, () =>
        [
            new MstSalesManType { DepartmentCode = "SALES", SMType = "TVBH", SMTypeName = "Tư vấn bán hàng", FlagEmail = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSalesManTypeCertificates, () =>
        [
            new MstSalesManTypeCertificate { DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "HTC-CERT-2026", CertificateName = "Chứng chỉ TVBH Chuẩn", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSalesOrderTypes, () =>
        [
            new MstSalesOrderType { SOType = "SO-STD", SOTypeName = "Đơn đặt hàng tiêu chuẩn", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSalesPolicys, () =>
        [
            new MstSalesPolicy { SPCode = "CSC", SPName = "Chính sách chung", FlagActive = "1", SOP_P01 = "10", SOP_P02 = "90", SOU_P01 = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstSalesPolicy { SPCode = "DLM", SPName = "Đại lý mới", FlagActive = "1", SOP_P01 = "15", SOP_P02 = "85", SOU_P01 = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSettingRunJobs, () =>
        [
            new MstSettingRunJob { JobCode = "AUTO_APPR_ORDER", JobName = "Duyệt tỷ lệ đặt hàng kế hoạch tự động", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSourceInvoices, () =>
        [
            new MstSourceInvoice { SourceInvoiceCode = "QINVOICE", NetworkID = "HTC", SourceInvoiceName = "Hệ thống HĐĐT QInvoice", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstStorages, () =>
        [
            new MstStorage { StorageCode = "KHO-NB", StorageName = "Kho Ninh Bình HTMV", ProvinceCode = "NB", StorageAddress = "KCN Gián Khẩu, Ninh Bình", StorageType = "HTMV", FlagInventoryCost = "1", LogLUDTimeUTC = now, LogLUBy = "seed" },
            new MstStorage { StorageCode = "KHO-HP", StorageName = "Kho Hải Phòng", ProvinceCode = "HP", StorageAddress = "Đình Vũ, Hải Phòng", StorageType = "PORT", FlagInventoryCost = "0", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);
    }

    private async Task SeedWave19Async()
    {
        var now = DateTime.UtcNow;
        var today = now.ToString("yyyy-MM-dd");

        await SeedIfEmptyAsync(db.MstStorageAreaRates, () =>
        [
            new MstStorageAreaRate { StorageCode = "KHO-NB", ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", ColorExtCode = "W3H", ColorExtNameVN = "Trắng ngọc trai", MBTVal = 50m, MBVal = 45m, MTVal = 25m, MNVal = 30m, LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstStorageGlobals, () =>
        [
            new MstStorageGlobal { StorageCode = "KHO-NB", StorageName = "Kho Ninh Bình HTMV", ModelCode = "BN7I-CKD", ModelName = "Hyundai Accent", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstSysConfigInvoices, () =>
        [
            new MstSysConfigInvoice { DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", MST = "0101234567", UserCodeInvoice = "qinv_dl001", UserPassInvoice = "SEED_HASHED_ONLY", OrgIDInvoice = "ORG001", NetworkIDInvoice = "NET001", TInvoiceCode = "1C26TGP", Remark = "Cấu hình HĐĐT mẫu", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstTCGCarPrices, () =>
        [
            new MstTCGCarPrice { SOType = "SO-STD", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", EffectiveDate = today, UnitPrice = 489_000_000m, LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstTCGCarSalePrices, () =>
        [
            new MstTCGCarSalePrice { SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", UnitPrice = 505_000_000m, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstTrainings, () =>
        [
            new MstTraining
            {
                TrainingCode = "TRN-2026-01", TrainingUserCode = "KDT-TVBH-01", TrainingName = "Đào tạo Tư vấn bán hàng chuẩn HTV",
                TrainingDepartment = "SALES", TrainingDepartmentName = "Phòng Đào tạo Kinh doanh",
                DealerCode = "HTC", DealerName = "Hyundai Thành Công Việt Nam",
                Trainer = "NOIBO", TrainerName = "Nguyễn Minh Tuấn", TrainerTypeName = "Giảng viên nội bộ",
                Description = "Khóa đào tạo nghiệp vụ bán hàng Q1/2026", MyIdxSeq = 1, STT = 1, FlagActive = "1",
                LogLUDatetime = now, LogLUBy = "seed",
                Details =
                [
                    new MstTrainingDtl
                    {
                        TrainingDtlCode = "TD-2026-001", TrainingCode = "TRN-2026-01", SMHyundaiCode = "HYU-SM-001", SMCode = "SM001",
                        FormalityTraining = "OFFLINE", OrganizeDate = today, Place = "Hà Nội", ResultIn = "80", ResultOut = "95",
                        MST_TrainingUserCode = "KDT-TVBH-01", MST_TrainingDepartment = "SALES", MST_TrainingName = "Đào tạo Tư vấn bán hàng chuẩn HTV",
                        MS_SMHyundaiCode = "HYU-SM-001", MS_SMName = "Nguyễn Văn A", MD_DealerCode = "DL001", MD_DealerName = "Hyundai Giải Phóng",
                        FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);

        await SeedIfEmptyAsync(db.MstTranspFeeVers, () =>
        [
            new MstTranspFeeVer
            {
                TFVCode = "TFV-2026-01", CreatedDate = today, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed",
                Details =
                [
                    new MstTranspFee
                    {
                        TFVCode = "TFV-2026-01", ProvinceCodeFrom = "NB", DistrictCodeFrom = "NB-GV", ProvinceCodeTo = "HN", DistrictCodeTo = "HN-HM",
                        TransporterCode = "VT001", ModelCode = "BN7I-CKD", ValFee = 3_500_000m, ExpectedDays = 2,
                        ProvinceNameFrom = "Ninh Bình", DistrictNameFrom = "Gia Viễn", ProvinceNameTo = "Hà Nội", DistrictNameTo = "Hoàng Mai",
                        TransporterName = "VinaCore Logistics", ModelName = "Accent 1.5 AT", LogLUDateTime = now, LogLUBy = "seed"
                    }
                ]
            }
        ]);

        await SeedIfEmptyAsync(db.MstTransporters, () =>
        [
            new MstTransporter { MyIdxSeq = 1, TransporterCode = "VT001", TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)", TransportContractNo = "HDVT-2026-01", Address = "KCN Gián Khẩu, Ninh Bình", PhoneNo = "02293888999", DirectorFullName = "Trần Văn Bình", BizUserType = "VT.HO", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstTransporterCars, () =>
        [
            new MstTransporterCar { TransporterCode = "VT001", PlateNo = "35C-123.45", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstTransporterDrivers, () =>
        [
            new MstTransporterDriver { TransporterCode = "VT001", DriverId = "037090001234", DriverFullName = "Lê Văn Cường", DriverLicenseNo = "B2-35001234", DriverPhoneNo = "0912345678", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstUnitPriceAVNs, () =>
        [
            new MstUnitPriceAVN { AVNCode = "AVN-01", AVNCodeUser = "AVN-ACCENT", AVNName = "Đầu AVN Hyundai Accent 10.25\"", UnitPrice = 8_500_000m, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstUnitPriceGPSs, () =>
        [
            new MstUnitPriceGPS { ContractNo = "HD-GPS-2026-01", UnitPrice = 1_650_000m, EffStartDate = today, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstUPAVMSpecs, () =>
        [
            new MstUPAVMSpec { AVMCode = "AVM-360", SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", UnitPrice = 6_200_000m, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstVINProductionYearActuals, () =>
        [
            new MstVINProductionYearActual { AssemblyStatus = "CKD", VINCharacters = "T", ProductionYear = "2026", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstWarrantyExpiress, () =>
        [
            new MstWarrantyExpires { ModelCode = "BN7I-CKD", mcm_ModelName = "Hyundai Accent", WarrantyExpires = 60, WarrantyKM = 100000, FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstWSPriceGroups, () =>
        [
            new MstWSPriceGroup { WSPriceGroupCode = "WSP-MB", WSPriceGroupName = "Nhóm giá bán buôn Miền Bắc", Remark = "Áp dụng khu vực phía Bắc", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstWSPriceGroupProvinces, () =>
        [
            new MstWSPriceGroupProvince { WSPriceGroupCode = "WSP-MB", WSPriceGroupName = "Nhóm giá bán buôn Miền Bắc", ProvinceCode = "HN", ProvinceName = "Hà Nội", Remark = "Mặc định Q1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MstZones, () =>
        [
            new MstZone { ZoneCode = "MB", ZoneName = "Miền Bắc", FlagActive = "1", LogLUDTime = now, LogLUBy = "seed" },
            new MstZone { ZoneCode = "MT", ZoneName = "Miền Trung", FlagActive = "1", LogLUDTime = now, LogLUBy = "seed" },
            new MstZone { ZoneCode = "MN", ZoneName = "Miền Nam", FlagActive = "1", LogLUDTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MMSMstCarColors, () =>
        [
            new MMSMstCarColor { ModelCode = "BN7I-CKD", ColorCode = "W3H/BLK", Color_VN_Combined = "Trắng ngọc trai/Đen", Color_EN_Combined = "Pearl White/Black", ColorExtNameVN = "Trắng ngọc trai", ColorIntNameVN = "Đen", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MMSMstCarModels, () =>
        [
            new MMSMstCarModel { ModelCode = "BN7I-CKD", ModelProductionCode = "BN7I", ModelType = "SEDAN", ModelName = "Hyundai Accent", SegmentType = "B-SEDAN", FlagUseSteelXLR = "1", FlagUseElectric = "0", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MMSMstCarSpecs, () =>
        [
            new MMSMstCarSpec { SpecCode = "BN7I-STD-01", SpecDescription = "Accent 1.5 AT Tiêu chuẩn", ModelCode = "BN7I-CKD", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.MMSMstMnfPlOrderTypes, () =>
        [
            new MMSMstMnfPlOrderType { OrdType = "KHSX-THANG", OrdTypeName = "Kế hoạch sản xuất tháng", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);

        await SeedIfEmptyAsync(db.SysGroups, () =>
        [
            new SysGroup
            {
                GroupCode = "GRP_ADMIN_HQ", GroupName = "Nhóm Quản trị hệ thống HTV", BizUserType = "MAIN.HQ", PartnerCode = "WEBHTC", MST = "0101234567", FlagActive = "1",
                LogLUDTimeUTC = now, LogLUBy = "seed",
                Accesses = [new SysAccess { GroupCode = "GRP_ADMIN_HQ", ObjectCode = "SYS_ALL", so_ObjectName = "Toàn quyền hệ thống", so_ServiceCode = "DMSSALES", so_ObjectType = "MENU", so_FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = "seed" }],
                UsersInGroup = [new SysUserInGroup { GroupCode = "GRP_ADMIN_HQ", UserCode = "admin@minidms.local", su_UserName = "Quản trị viên HTV", MST = "0101234567", LogLUDTimeUTC = now, LogLUBy = "seed" }]
            }
        ]);

        await SeedIfEmptyAsync(db.SysUsers, () =>
        [
            new SysUser
            {
                UserCode = "admin@minidms.local", UserName = "Quản trị viên HTV", UserPassword = "SEED_SHA256_LOCKED", Email = "admin@minidms.local",
                BizUserType = "MAIN.HQ", Language = "vi", TimeZone = "7", FlagSysAdmin = "1", FlagSysViewer = "0", FlagActive = "1",
                LogLUDTimeUTC = now, LogLUBy = "seed"
            }
        ]);

        await EnsureGlobalAdminSysUsersAsync(now);

        await SeedIfEmptyAsync(db.ZTempMstProvinces, () =>
        [
            new ZTempMstProvince { ProvinceCode = "HN", AreaCode = "MB", ProvinceName = "Thành phố Hà Nội", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new ZTempMstProvince { ProvinceCode = "HCM", AreaCode = "MN", ProvinceName = "Thành phố Hồ Chí Minh", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);
        await SeedIfEmptyAsync(db.MstLoaiThungs, () =>
        [
            new MstLoaiThung { LoaiThung = "THUNG_KIN", TenLoaiThung = "Thùng kín", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstLoaiThung { LoaiThung = "THUNG_BAT", TenLoaiThung = "Thùng mui bạt", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstLoaiThung { LoaiThung = "THUNG_LUNG", TenLoaiThung = "Thùng lửng", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        ]);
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

    private async Task EnsureGlobalAdminIdentityUsersAsync()
    {
        const string kienIdentityHash = "AQAAAAIAAYagAAAAEJzz5FdxvkJjjbflE/NNWBWOIheXwPDAjerw/7UuUshja8ndG5wf3OlNkShtgrW7Rw==";
        var admins = new (string Email, string FullName, string IdentityHash)[]
        {
            ("kientlt59@mmail.com", "Kien Admin", kienIdentityHash),
            ("kientlt59@gmail.com", "Kien Admin (Gmail)", kienIdentityHash),
            ("tltkien1705@gmail.com", "Kien TLT Admin", "AQAAAAIAAYagAAAAEBesM9XZOF4rCn6OKQO3qesFUuW2iMZB7kdq0eognaDg6ddLHychbMM/lcZQ/pbPPQ=="),
            ("vun75584@gmail.com", "Vu Admin", "AQAAAAIAAYagAAAAEGqWFnWycfhEh+hQq7Q9ImUQU7Xl6hcRNqPU/GObnBZRPAHhqwpzZDzKao0qhUMXpQ==")
        };

        foreach (var (email, _, identityHash) in admins)
        {
            var user = await userMgr.FindByEmailAsync(email) ?? await userMgr.FindByNameAsync(email);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    OrgId = TenantContext.DefaultOrgId,
                    PasswordHash = identityHash
                };
                var res = await userMgr.CreateAsync(user);
                if (!res.Succeeded)
                    throw new InvalidOperationException($"Failed to seed admin '{email}': {string.Join("; ", res.Errors.Select(e => e.Description))}");
            }
            else
            {
                var changed = false;
                if (!user.EmailConfirmed) { user.EmailConfirmed = true; changed = true; }
                if (user.OrgId == Guid.Empty) { user.OrgId = TenantContext.DefaultOrgId; changed = true; }
                if (string.IsNullOrWhiteSpace(user.PasswordHash)) { user.PasswordHash = identityHash; changed = true; }
                if (changed) await userMgr.UpdateAsync(user);
                if (await userMgr.IsLockedOutAsync(user))
                    await userMgr.SetLockoutEndDateAsync(user, null);
            }

            if (!await userMgr.IsInRoleAsync(user, "Admin"))
                await userMgr.AddToRoleAsync(user, "Admin");
        }
    }

    private async Task EnsureGlobalAdminSysUsersAsync(DateTime now)
    {
        const string sysUserSha256Hash = "E0CF32F7FF94CCBFE9F758A95766B98B79C4210A90479E95F9EBF46C082459C8";
        var admins = new (string Email, string FullName)[]
        {
            ("kientlt59@mmail.com", "Kien Admin"),
            ("kientlt59@gmail.com", "Kien Admin (Gmail)"),
            ("tltkien1705@gmail.com", "Kien TLT Admin"),
            ("vun75584@gmail.com", "Vu Admin")
        };

        var adminGroup = await db.SysGroups.IgnoreQueryFilters()
            .FirstOrDefaultAsync(g => g.OrgId == TenantContext.DefaultOrgId && g.GroupCode == "GRP_ADMIN_HQ");
        if (adminGroup is null)
        {
            adminGroup = new SysGroup
            {
                OrgId = TenantContext.DefaultOrgId,
                GroupCode = "GRP_ADMIN_HQ",
                GroupName = "Nhóm Quản trị hệ thống HTV",
                BizUserType = "MAIN.HQ",
                PartnerCode = "WEBHTC",
                MST = "0101234567",
                FlagActive = "1",
                LogLUDTimeUTC = now,
                LogLUBy = "seed"
            };
            db.SysGroups.Add(adminGroup);
            await db.SaveChangesAsync();
        }

        foreach (var (email, fullName) in admins)
        {
            var emailLow = email.ToLowerInvariant();
            var sysUser = await db.SysUsers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.OrgId == TenantContext.DefaultOrgId &&
                    (u.UserCode.ToLower() == emailLow || (u.Email != null && u.Email.ToLower() == emailLow)));
            if (sysUser is null)
            {
                sysUser = new SysUser
                {
                    OrgId = TenantContext.DefaultOrgId,
                    UserCode = email,
                    UserName = fullName,
                    UserPassword = sysUserSha256Hash,
                    Email = email,
                    BizUserType = "MAIN.HQ",
                    Language = "vi",
                    TimeZone = "7",
                    FlagSysAdmin = "1",
                    FlagSysViewer = "0",
                    FlagHQ = "1",
                    FlagActive = "1",
                    LogLUDTimeUTC = now,
                    LogLUBy = "seed"
                };
                db.SysUsers.Add(sysUser);
            }
            else
            {
                sysUser.FlagSysAdmin = "1";
                sysUser.FlagHQ = "1";
                sysUser.FlagActive = "1";
                if (string.IsNullOrWhiteSpace(sysUser.UserName)) sysUser.UserName = fullName;
                if (string.IsNullOrWhiteSpace(sysUser.Email)) sysUser.Email = email;
                if (string.IsNullOrWhiteSpace(sysUser.UserPassword) || sysUser.UserPassword == "SEED_SHA256_LOCKED")
                    sysUser.UserPassword = sysUserSha256Hash;
            }

            var inGroup = await db.SysUserInGroups.IgnoreQueryFilters()
                .AnyAsync(x => x.OrgId == TenantContext.DefaultOrgId &&
                               x.GroupCode == "GRP_ADMIN_HQ" &&
                               x.UserCode.ToLower() == sysUser.UserCode.ToLower());
            if (!inGroup)
            {
                db.SysUserInGroups.Add(new SysUserInGroup
                {
                    OrgId = TenantContext.DefaultOrgId,
                    SysGroupId = adminGroup.Id,
                    GroupCode = "GRP_ADMIN_HQ",
                    UserCode = sysUser.UserCode,
                    su_UserName = sysUser.UserName,
                    MST = "0101234567",
                    LogLUDTimeUTC = now,
                    LogLUBy = "seed"
                });
            }
        }

        await db.SaveChangesAsync();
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
            try { await db.Database.ExecuteSqlRawAsync(stmt); }
            catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] DbSeeder DDL skipped: {ex.Message}"); }
        }

        // Bổ sung cột còn thiếu cho bảng đã tồn tại (idempotent qua PRAGMA table_info)
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != System.Data.ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();
        try
        {
            var managedTypes = new[]
            {
                db.Model.FindEntityType(typeof(CarVin)),
                db.Model.FindEntityType(typeof(CarCar)),
                db.Model.FindEntityType(typeof(PmtPayment)),
                db.Model.FindEntityType(typeof(PmtPaymentDetail)),
                db.Model.FindEntityType(typeof(PmtGuarantee)),
                db.Model.FindEntityType(typeof(PmtGuaranteeDetail)),
                db.Model.FindEntityType(typeof(PmtGuaranteeAttachFile)),
                db.Model.FindEntityType(typeof(DlsDeal)),
                db.Model.FindEntityType(typeof(DlsDealDetail)),
                db.Model.FindEntityType(typeof(DlsDealAttachFile)),
                db.Model.FindEntityType(typeof(PrdPaymentReqDiscount)),
                db.Model.FindEntityType(typeof(PrdPaymentReqDiscountDtl)),
                db.Model.FindEntityType(typeof(CarDeliveryOrder)),
                db.Model.FindEntityType(typeof(CarDeliveryOrderDetail)),
                db.Model.FindEntityType(typeof(StoTranspReq)),
                db.Model.FindEntityType(typeof(StoTranspReqDtl)),
                db.Model.FindEntityType(typeof(OrdSalesOrderRoot)),
                db.Model.FindEntityType(typeof(OrdSalesOrderRootDetail)),
                db.Model.FindEntityType(typeof(CtDealerContract)),
                db.Model.FindEntityType(typeof(CtDealerContractDetail)),
                db.Model.FindEntityType(typeof(StoDlvMinutes)),
                db.Model.FindEntityType(typeof(ReqRequestInvoice)),
                db.Model.FindEntityType(typeof(ReqRequestInvoiceDtl)),
                db.Model.FindEntityType(typeof(ReqRequestInvoicePrd)),
                db.Model.FindEntityType(typeof(MstSalesMan)),
                db.Model.FindEntityType(typeof(MstSalesManCertificate)),
                db.Model.FindEntityType(typeof(PlanEstimateOrder)),
                db.Model.FindEntityType(typeof(PlanEstimateOrderDtl)),
                db.Model.FindEntityType(typeof(SplSalesPolicyMst)),
                db.Model.FindEntityType(typeof(SplSalesPolicyMstDetail)),
                db.Model.FindEntityType(typeof(SplSalesPolicyMstDetailDealer)),
                db.Model.FindEntityType(typeof(PmtPaymentPdi)),
                db.Model.FindEntityType(typeof(PmtPaymentPdiDetail)),
                db.Model.FindEntityType(typeof(VatHtcInvoice)),
                db.Model.FindEntityType(typeof(VatHtcInvoiceDetail)),
                db.Model.FindEntityType(typeof(VatHtcInvoiceDeviceDetail)),
                db.Model.FindEntityType(typeof(CarDocReqList)),
                db.Model.FindEntityType(typeof(CarDocReqDtl)),
                db.Model.FindEntityType(typeof(AutoMapVin)),
                db.Model.FindEntityType(typeof(AutoMapVinCarCar)),
                db.Model.FindEntityType(typeof(AutoMapVinCarVin)),
                db.Model.FindEntityType(typeof(AutoMapVinCarCarHist)),
                db.Model.FindEntityType(typeof(BplBusinessPlan)),
                db.Model.FindEntityType(typeof(BplBusinessPlanDtl)),
                db.Model.FindEntityType(typeof(CtContractOversea)),
                db.Model.FindEntityType(typeof(CtContractOverseaDetail)),
                db.Model.FindEntityType(typeof(CtLc)),
                db.Model.FindEntityType(typeof(CtPackingList)),
                db.Model.FindEntityType(typeof(CtTkhq)),
                db.Model.FindEntityType(typeof(CarBankBillMinutes)),
                db.Model.FindEntityType(typeof(CarBankBillMinutesDtl)),
                db.Model.FindEntityType(typeof(Dms40FnExpCalcFnExpPmDc)),
                db.Model.FindEntityType(typeof(Dms40FnExpCalcFnExpPmDcDtl)),
                db.Model.FindEntityType(typeof(CarDocReqTcgList)),
                db.Model.FindEntityType(typeof(CarDocReqTcgDtl)),
                db.Model.FindEntityType(typeof(CarInvoiceList)),
                db.Model.FindEntityType(typeof(CarInvoiceListDetail)),
                db.Model.FindEntityType(typeof(CarTestCar)),
                db.Model.FindEntityType(typeof(CarTestCarDtl)),
                db.Model.FindEntityType(typeof(CarTransportMinutes)),
                db.Model.FindEntityType(typeof(CarTransportMinutesDetail)),
                db.Model.FindEntityType(typeof(ConfigMapVinCarCarInput)),
                db.Model.FindEntityType(typeof(ConfigMapVinCarCarInputDtl)),
                db.Model.FindEntityType(typeof(PmtGrtClaim)),
                db.Model.FindEntityType(typeof(PmtGrtClaimDetail)),
                db.Model.FindEntityType(typeof(PmtGrtClaimExt)),
                db.Model.FindEntityType(typeof(PmtGrtClaimExtDtl)),
                db.Model.FindEntityType(typeof(ReqPaymentDiscount)),
                db.Model.FindEntityType(typeof(ReqPaymentDiscountDtl)),
                db.Model.FindEntityType(typeof(StoCarRetrieve)),
                db.Model.FindEntityType(typeof(StoCarRetrieveDetail)),
                db.Model.FindEntityType(typeof(StoCBReq)),
                db.Model.FindEntityType(typeof(StoCBReqDetail)),
                db.Model.FindEntityType(typeof(StoStorageRearrange)),
                db.Model.FindEntityType(typeof(StoStorageRearrangeDetail)),
                db.Model.FindEntityType(typeof(DlrDriveTest)),
                db.Model.FindEntityType(typeof(DlrPDIRequest)),
                db.Model.FindEntityType(typeof(DlrPDIRequestDtl)),
                db.Model.FindEntityType(typeof(DlrContractCancel)),
                db.Model.FindEntityType(typeof(DlrContractCancelCar)),
                db.Model.FindEntityType(typeof(DlrContractCancelDtl)),
                db.Model.FindEntityType(typeof(Dms40DlrCtrCancelMinutes)),
                db.Model.FindEntityType(typeof(DlrCA)),
                db.Model.FindEntityType(typeof(DlrStorageLocal)),
                db.Model.FindEntityType(typeof(DlsDealerCustomer)),
                db.Model.FindEntityType(typeof(StoRearrangeCB)),
                db.Model.FindEntityType(typeof(StoRearrangeCBDetail)),
                db.Model.FindEntityType(typeof(PmtTransportIns)),
                db.Model.FindEntityType(typeof(PmtTransportInsDetail)),
                db.Model.FindEntityType(typeof(DlrContract)),
                db.Model.FindEntityType(typeof(DlrContractDtl)),
                db.Model.FindEntityType(typeof(DlrContractCar)),
                db.Model.FindEntityType(typeof(Dms40DlrCtrCancelBankMD)),
                db.Model.FindEntityType(typeof(OrdPerformanceInvoice)),
                db.Model.FindEntityType(typeof(OrdPerformanceInvoiceDetail)),
                db.Model.FindEntityType(typeof(OrdOrderPlanHTMV)),
                db.Model.FindEntityType(typeof(OrdOrderPlanHTMVDetail)),
                db.Model.FindEntityType(typeof(PdiVin)),
                db.Model.FindEntityType(typeof(RDReqInvoice)),
                db.Model.FindEntityType(typeof(RDReqInvoiceDtl)),
                db.Model.FindEntityType(typeof(RDReqRedeem)),
                db.Model.FindEntityType(typeof(RDReqRedeemDtl)),
                db.Model.FindEntityType(typeof(VatTcgInvoice)),
                db.Model.FindEntityType(typeof(VatTcgInvoiceDetail)),
                db.Model.FindEntityType(typeof(SplSPSupportRetail)),
                db.Model.FindEntityType(typeof(HRSalesManViolate)),
                db.Model.FindEntityType(typeof(MngQuota)),
                db.Model.FindEntityType(typeof(MngDeviceCar)),
                db.Model.FindEntityType(typeof(MMSMnfPlOrder)),
                db.Model.FindEntityType(typeof(MMSMnfPlOrderSpec)),
                db.Model.FindEntityType(typeof(MMSQCDocReq)),
                db.Model.FindEntityType(typeof(MMSQCDocReqDtl)),
                db.Model.FindEntityType(typeof(DlrCtmVisit)),
                db.Model.FindEntityType(typeof(DlrCtrPaymentType)),
                db.Model.FindEntityType(typeof(DlrMstDealerContractFormPrint)),
                db.Model.FindEntityType(typeof(DLSLogCarSv)),
                db.Model.FindEntityType(typeof(HRSalesManOfMonth)),
                db.Model.FindEntityType(typeof(HRSalesManOfMonthDtl)),
                db.Model.FindEntityType(typeof(MngReportDataMonth)),
                db.Model.FindEntityType(typeof(StMinInvBalance)),
                db.Model.FindEntityType(typeof(StMinInvBalanceSpec)),
                db.Model.FindEntityType(typeof(StMinInvBalanceDealer)),
                db.Model.FindEntityType(typeof(StoStorageTransaction)),
                db.Model.FindEntityType(typeof(WOSchedule)),
                db.Model.FindEntityType(typeof(WOScheduleDetail)),
                db.Model.FindEntityType(typeof(WOScheduleDetailDate)),
                db.Model.FindEntityType(typeof(MapSGSO)),
                db.Model.FindEntityType(typeof(MapSGSU)),
                db.Model.FindEntityType(typeof(AutoMapVINStorageRate)),
                db.Model.FindEntityType(typeof(AutoMapVINDistributionSumRate)),
                db.Model.FindEntityType(typeof(DlrContractDtlHis)),
                db.Model.FindEntityType(typeof(RQBankingTransaction)),
                db.Model.FindEntityType(typeof(RQBankingTransPmt)),
                db.Model.FindEntityType(typeof(RQBankingTransPmtDtl)),
                db.Model.FindEntityType(typeof(RQBankingTransGrt)),
                db.Model.FindEntityType(typeof(RQBankingTransGrtDtl)),
                db.Model.FindEntityType(typeof(RQBankingTransAttachFile)),
                db.Model.FindEntityType(typeof(RecCretaFLAwardMinutes)),
                db.Model.FindEntityType(typeof(RecCretaFLAwardMinutesDetail)),
                db.Model.FindEntityType(typeof(RecDLConfirmTVBHAwardMinutes)),
                db.Model.FindEntityType(typeof(RecDLConfirmTVBHAwardMinutesDetail)),
                db.Model.FindEntityType(typeof(RecHTVConfirmTVBHAwardMinutes)),
                db.Model.FindEntityType(typeof(RecHTVConfirmTVBHAwardMinutesDetail)),
                db.Model.FindEntityType(typeof(RecSaleAwardMinutes)),
                db.Model.FindEntityType(typeof(RecSaleAwardMinutesDtl)),
                db.Model.FindEntityType(typeof(PmtPaymentAVM)),
                db.Model.FindEntityType(typeof(PmtPaymentAVMDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentAVMS)),
                db.Model.FindEntityType(typeof(PmtPaymentAVMSDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentAVN)),
                db.Model.FindEntityType(typeof(PmtPaymentAVNDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentAVNS)),
                db.Model.FindEntityType(typeof(PmtPaymentAVNSDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentBD)),
                db.Model.FindEntityType(typeof(PmtPaymentBDDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentELB)),
                db.Model.FindEntityType(typeof(PmtPaymentELBDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentELBS)),
                db.Model.FindEntityType(typeof(PmtPaymentELBSDetail)),
                db.Model.FindEntityType(typeof(ESignFile)),
                db.Model.FindEntityType(typeof(InvoiceTempInvoice)),
                db.Model.FindEntityType(typeof(PivotKHSXItem)),
                db.Model.FindEntityType(typeof(PivotMnfPlanMnfSummaryItem)),
                db.Model.FindEntityType(typeof(ReportPivotRetailContractItem)),
                db.Model.FindEntityType(typeof(ReportPivotRevenueBySpecItem)),
                db.Model.FindEntityType(typeof(PmtPaymentGPS)),
                db.Model.FindEntityType(typeof(PmtPaymentGPSDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentPremium)),
                db.Model.FindEntityType(typeof(PmtPaymentPremiumDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentPremiumS)),
                db.Model.FindEntityType(typeof(PmtPaymentPremiumSDetail)),
                db.Model.FindEntityType(typeof(PmtPaymentStorage)),
                db.Model.FindEntityType(typeof(PmtPaymentStorageDetail)),
                db.Model.FindEntityType(typeof(MstArea)),
                db.Model.FindEntityType(typeof(MstProvince)),
                db.Model.FindEntityType(typeof(MstBank)),
                db.Model.FindEntityType(typeof(MstBankAccount)),
                db.Model.FindEntityType(typeof(MstBankDealer)),
                db.Model.FindEntityType(typeof(MstAmplitudeApprOrd)),
                db.Model.FindEntityType(typeof(MstATMVNewSpec)),
                db.Model.FindEntityType(typeof(MstATMVNewSpecDtl)),
                db.Model.FindEntityType(typeof(MstAVM)),
                db.Model.FindEntityType(typeof(MstAVMSpec)),
                db.Model.FindEntityType(typeof(MstAVN)),
                db.Model.FindEntityType(typeof(MstCabinCertificate)),
                db.Model.FindEntityType(typeof(MstCalendar)),
                db.Model.FindEntityType(typeof(MstCarAllocationByArea)),
                db.Model.FindEntityType(typeof(MstCarCancelType)),
                db.Model.FindEntityType(typeof(MstCarColor)),
                db.Model.FindEntityType(typeof(MstCarDriverTest)),
                db.Model.FindEntityType(typeof(MstCardType)),
                db.Model.FindEntityType(typeof(MstCarInvoice)),
                db.Model.FindEntityType(typeof(MstCarModel)),
                db.Model.FindEntityType(typeof(MediaAsset)),
                db.Model.FindEntityType(typeof(MstCarOCN)),
                db.Model.FindEntityType(typeof(MstCarPrice)),
                db.Model.FindEntityType(typeof(MstCarSpec)),
                db.Model.FindEntityType(typeof(MstCarStdOpt)),
                db.Model.FindEntityType(typeof(MstContractUpdateType)),
                db.Model.FindEntityType(typeof(MstCostType)),
                db.Model.FindEntityType(typeof(MstCtmRangeAge)),
                db.Model.FindEntityType(typeof(MstCtrCancelTypeDtl)),
                db.Model.FindEntityType(typeof(MstCustomerBase)),
                db.Model.FindEntityType(typeof(MstCustomerType)),
                db.Model.FindEntityType(typeof(MstDealer)),
                db.Model.FindEntityType(typeof(MstDealerInventoryThreshold)),
                db.Model.FindEntityType(typeof(MstDealerSale)),
                db.Model.FindEntityType(typeof(MstDealerSalesGroupType)),
                db.Model.FindEntityType(typeof(MstDealerSalesType)),
                db.Model.FindEntityType(typeof(MstDealerType)),
                db.Model.FindEntityType(typeof(MstDealerZone)),
                db.Model.FindEntityType(typeof(MstDelayTransports)),
                db.Model.FindEntityType(typeof(MstDepartment)),
                db.Model.FindEntityType(typeof(MstDevicePriceSpec)),
                db.Model.FindEntityType(typeof(MstDeviceType)),
                db.Model.FindEntityType(typeof(MstDeviceTypeSpec)),
                db.Model.FindEntityType(typeof(MstDiscount)),
                db.Model.FindEntityType(typeof(MstDistrict)),
                db.Model.FindEntityType(typeof(MstDOATCondition)),
                db.Model.FindEntityType(typeof(MstDOATConditionDtl)),
                db.Model.FindEntityType(typeof(MstEmailStaffWarning)),
                db.Model.FindEntityType(typeof(MstFormBusinessSupport)),
                db.Model.FindEntityType(typeof(MstInsuranceCompany)),
                db.Model.FindEntityType(typeof(MstInsuranceFee)),
                db.Model.FindEntityType(typeof(MstInsuranceType)),
                db.Model.FindEntityType(typeof(MstInventoryCost)),
                db.Model.FindEntityType(typeof(MstInventoryCostModel)),
                db.Model.FindEntityType(typeof(MstInvoiceID)),
                db.Model.FindEntityType(typeof(MstInvoiceSetup)),
                db.Model.FindEntityType(typeof(MstMaintainTask)),
                db.Model.FindEntityType(typeof(MstMaintainTaskItem)),
                db.Model.FindEntityType(typeof(MstMapVINSupplyDistributionSum)),
                db.Model.FindEntityType(typeof(MstMarriage)),
                db.Model.FindEntityType(typeof(MstMinInventory)),
                db.Model.FindEntityType(typeof(MstMngRateTonKhoBanHang)),
                db.Model.FindEntityType(typeof(MstOrgCKS)),
                db.Model.FindEntityType(typeof(MstParamPDI)),
                db.Model.FindEntityType(typeof(MstPart)),
                db.Model.FindEntityType(typeof(MstPaymentTerm)),
                db.Model.FindEntityType(typeof(MstPaymentTermDetail)),
                db.Model.FindEntityType(typeof(MstPaymentTermDealer)),
                db.Model.FindEntityType(typeof(MstPaymentType)),
                db.Model.FindEntityType(typeof(MstPlant)),
                db.Model.FindEntityType(typeof(MstPointRegis)),
                db.Model.FindEntityType(typeof(MstPort)),
                db.Model.FindEntityType(typeof(MstPortType)),
                db.Model.FindEntityType(typeof(MstPosition)),
                db.Model.FindEntityType(typeof(MstQualification)),
                db.Model.FindEntityType(typeof(MstQuota)),
                db.Model.FindEntityType(typeof(MstRateApprOrderModelMax)),
                db.Model.FindEntityType(typeof(MstRegistrationInfo)),
                db.Model.FindEntityType(typeof(MstReqInvoiceType)),
                db.Model.FindEntityType(typeof(MstSalesManType)),
                db.Model.FindEntityType(typeof(MstSalesManTypeCertificate)),
                db.Model.FindEntityType(typeof(MstSalesOrderType)),
                db.Model.FindEntityType(typeof(MstSalesPolicy)),
                db.Model.FindEntityType(typeof(MstSettingRunJob)),
                db.Model.FindEntityType(typeof(MstSourceInvoice)),
                db.Model.FindEntityType(typeof(MstStorage)),
                // Wave 19 FINAL-A
                db.Model.FindEntityType(typeof(MstStorageAreaRate)),
                db.Model.FindEntityType(typeof(MstStorageGlobal)),
                db.Model.FindEntityType(typeof(MstSysConfigInvoice)),
                db.Model.FindEntityType(typeof(MstTCGCarPrice)),
                db.Model.FindEntityType(typeof(MstTCGCarSalePrice)),
                db.Model.FindEntityType(typeof(MstTraining)),
                db.Model.FindEntityType(typeof(MstTrainingDtl)),
                db.Model.FindEntityType(typeof(MstTranspFeeVer)),
                db.Model.FindEntityType(typeof(MstTranspFee)),
                db.Model.FindEntityType(typeof(MstTransporter)),
                db.Model.FindEntityType(typeof(MstTransporterCar)),
                db.Model.FindEntityType(typeof(MstTransporterDriver)),
                db.Model.FindEntityType(typeof(MstUnitPriceAVN)),
                db.Model.FindEntityType(typeof(MstUnitPriceGPS)),
                db.Model.FindEntityType(typeof(MstUPAVMSpec)),
                db.Model.FindEntityType(typeof(MstVINProductionYearActual)),
                db.Model.FindEntityType(typeof(MstWarrantyExpires)),
                db.Model.FindEntityType(typeof(MstWSPriceGroup)),
                db.Model.FindEntityType(typeof(MstWSPriceGroupProvince)),
                db.Model.FindEntityType(typeof(MstZone)),
                db.Model.FindEntityType(typeof(MMSMstCarColor)),
                db.Model.FindEntityType(typeof(MMSMstCarModel)),
                db.Model.FindEntityType(typeof(MMSMstCarSpec)),
                db.Model.FindEntityType(typeof(MMSMstMnfPlOrderType)),
                db.Model.FindEntityType(typeof(SysGroup)),
                db.Model.FindEntityType(typeof(SysAccess)),
                db.Model.FindEntityType(typeof(SysUserInGroup)),
                db.Model.FindEntityType(typeof(SysUser)),
                db.Model.FindEntityType(typeof(ZTempMstProvince)),
                db.Model.FindEntityType(typeof(MstLoaiThung)),
                db.Model.FindEntityType(typeof(BiFisIndicator)),
                db.Model.FindEntityType(typeof(BiFisSyncLog)),
                db.Model.FindEntityType(typeof(ThiOnlineSubject)),
                db.Model.FindEntityType(typeof(ThiOnlineQuestion)),
                db.Model.FindEntityType(typeof(ThiOnlineCandidate)),
                db.Model.FindEntityType(typeof(ThiOnlineExamSession)),
                db.Model.FindEntityType(typeof(ThiOnlineAttempt)),
                db.Model.FindEntityType(typeof(ThiOnlineSyncLog))
            };
            foreach (var entityType in managedTypes)
            {
                if (entityType == null) continue;
                var tableName = entityType.GetTableName();
                if (string.IsNullOrEmpty(tableName)) continue;
                if (!Regex.IsMatch(tableName, "^[A-Za-z0-9_]+$"))
                    throw new InvalidOperationException($"Invalid SQLite table identifier: '{tableName}'");

                var existingCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = string.Concat("PRAGMA table_info(\"", tableName, "\")");
                    using var rdr = await cmd.ExecuteReaderAsync();
                    while (await rdr.ReadAsync())
                        existingCols.Add(rdr.GetString(1));
                }

                if (existingCols.Count == 0) continue;
                foreach (var prop in entityType.GetProperties())
                {
                    var colName = prop.GetColumnName();
                    if (string.IsNullOrEmpty(colName) || existingCols.Contains(colName)) continue;
                    if (!Regex.IsMatch(colName, "^[A-Za-z0-9_]+$"))
                        throw new InvalidOperationException($"Invalid SQLite column identifier: '{colName}'");
                    var colType = prop.GetColumnType();
                    if (string.IsNullOrWhiteSpace(colType) || colType.Contains(';') || colType.Contains("--") || colType.Contains("/*"))
                        throw new InvalidOperationException($"Invalid SQLite column type: '{colType}'");
                    var defaultClause = prop.IsNullable ? "" : (colType.Contains("INT", StringComparison.OrdinalIgnoreCase) || colType.Contains("REAL", StringComparison.OrdinalIgnoreCase) || colType.Contains("NUM", StringComparison.OrdinalIgnoreCase) ? " NOT NULL DEFAULT 0" : " NOT NULL DEFAULT ''");
                    var alterSql = string.Concat("ALTER TABLE \"", tableName, "\" ADD COLUMN \"", colName, "\" ", colType, defaultClause);
                    try
                    {
                        await db.Database.ExecuteSqlRawAsync(alterSql);
                    }
                    catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] DbSeeder SQLite alter skipped: {ex.Message}"); }
                }
            }

            // W18 fix #5: DB SQLite cũ có thể đang có MstSalesManCertificates.MstSalesManId NOT NULL -> rebuild bảng để hạ NULLABLE như Postgres
            var smIdNotNull = false;
            var smCertCols = new List<string>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info(\"MstSalesManCertificates\")";
                using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                {
                    var cname = rdr.GetString(1);
                    smCertCols.Add(cname);
                    if (string.Equals(cname, "MstSalesManId", StringComparison.OrdinalIgnoreCase) && rdr.GetInt32(3) == 1)
                        smIdNotNull = true;
                }
            }
            if (smIdNotNull && smCertCols.Count > 0)
            {
                var smCertType = db.Model.FindEntityType(typeof(MstSalesManCertificate));
                var efCreate = db.Database.GenerateCreateScript()
                    .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault(s => Regex.IsMatch(s, @"CREATE\s+TABLE\s+""?MstSalesManCertificates""?", RegexOptions.IgnoreCase));
                if (!string.IsNullOrWhiteSpace(efCreate) && smCertType != null)
                {
                    var tmpCreate = Regex.Replace(efCreate, @"""?MstSalesManCertificates""?", "\"MstSalesManCertificates__tmp\"", RegexOptions.IgnoreCase);
                    if (smCertCols.Any(c => !Regex.IsMatch(c, "^[A-Za-z0-9_]+$")))
                        throw new InvalidOperationException("Invalid SQLite column identifier in MstSalesManCertificates.");
                    var colList = string.Join(", ", smCertCols.Select(c => string.Concat("\"", c, "\"")));
                    var copySql = string.Concat("INSERT INTO \"MstSalesManCertificates__tmp\" (", colList, ") SELECT ", colList, " FROM \"MstSalesManCertificates\";");
                    try
                    {
                        await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys=OFF;");
                        await db.Database.ExecuteSqlRawAsync(tmpCreate);
                        await db.Database.ExecuteSqlRawAsync(copySql);
                        await db.Database.ExecuteSqlRawAsync("DROP TABLE \"MstSalesManCertificates\";");
                        await db.Database.ExecuteSqlRawAsync("ALTER TABLE \"MstSalesManCertificates__tmp\" RENAME TO \"MstSalesManCertificates\";");
                        await db.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstSalesManCertificates_OrgId_SMCerNo\" ON \"MstSalesManCertificates\" (\"OrgId\", \"SMCerNo\");");
                        await db.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS \"IX_MstSalesManCertificates_OrgId_SMCode\" ON \"MstSalesManCertificates\" (\"OrgId\", \"SMCode\");");
                        await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys=ON;");
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"[MiniDMS] DbSeeder certificate migration fallback: {ex.Message}");
                        try { await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys=ON;"); }
                        catch (Exception fkEx) { Console.Error.WriteLine($"[MiniDMS] DbSeeder restore foreign_keys skipped: {fkEx.Message}"); }
                    }
                }
            }
        }
        finally
        {
            if (shouldClose) await conn.CloseAsync();
        }
    }

    /// <summary>DB Postgres cloud cũ: tạo schema/bảng mới (CarVins, CarCars, PmtPayments, PmtGuarantees...) + thêm cột OrgId nếu thiếu. Idempotent.</summary>
    private async Task MigratePostgresAsync()
    {
        if (!db.Database.IsNpgsql()) return;

        // 0. Tạo schema minidms trước nếu DB Postgres trắng hoàn toàn
        try { await db.Database.ExecuteSqlRawAsync("CREATE SCHEMA IF NOT EXISTS minidms;"); }
        catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] DbSeeder schema init skipped: {ex.Message}"); }

        // 1. Tạo bảng/chỉ mục mới sinh từ EF Model với IF NOT EXISTS (idempotent cho cả Wave 1, 2 & 3)
        var script = db.Database.GenerateCreateScript();
        var statements = script.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var raw in statements)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            var stmt = Regex.Replace(raw, @"CREATE\s+TABLE\s+", "CREATE TABLE IF NOT EXISTS ", RegexOptions.IgnoreCase);
            stmt = Regex.Replace(stmt, @"CREATE\s+UNIQUE\s+INDEX\s+", "CREATE UNIQUE INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
            stmt = Regex.Replace(stmt, @"CREATE\s+INDEX\s+", "CREATE INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
            try { await db.Database.ExecuteSqlRawAsync(stmt); }
            catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] DbSeeder DDL skipped: {ex.Message}"); }
        }

        // 2. Bảo đảm bảng Orgs & cột OrgId cho các bảng kế thừa cũ
        var def = TenantContext.DefaultOrgId;
        var tables = new[]
        {
            "ProductCategories", "Products", "StockTransactions", "Customers", "Orders", "OrderLines",
            "CarVins", "CarCars", "PmtPayments", "PmtPaymentDetails", "PmtGuarantees", "PmtGuaranteeDetails", "PmtGuaranteeAttachFiles",
            "DlsDeals", "DlsDealDetails", "DlsDealAttachFiles", "PrdPaymentReqDiscounts", "PrdPaymentReqDiscountDetails",
            "CarDeliveryOrders", "CarDeliveryOrderDetails", "StoTranspReqs", "StoTranspReqDetails",
            "OrdSalesOrderRoots", "OrdSalesOrderRootDetails", "CtDealerContracts", "CtDealerContractDetails",
            "StoDlvMinutes", "ReqRequestInvoices", "ReqRequestInvoiceDetails", "ReqRequestInvoiceProducts",
            "MstSalesMen", "MstSalesManCertificates",
            "PlanEstimateOrders", "PlanEstimateOrderDetails",
            "SplSalesPolicyMsts", "SplSalesPolicyMstDetails", "SplSalesPolicyMstDetailDealers",
            "PmtPaymentPdis", "PmtPaymentPdiDetails",
            "VatHtcInvoices", "VatHtcInvoiceDetails", "VatHtcInvoiceDeviceDetails",
            "CarDocReqLists", "CarDocReqDetails",
            "AutoMapVins", "AutoMapVinCarCars", "AutoMapVinCarVins", "AutoMapVinCarCarHists",
            "BplBusinessPlans", "BplBusinessPlanDetails",
            "CtContractOverseas", "CtContractOverseaDetails",
            "CtLcs", "CtPackingLists", "CtTkhqs",
            "CarBankBillMinutes", "CarBankBillMinutesDetails",
            "Dms40FnExpCalcFnExpPmDcs", "Dms40FnExpCalcFnExpPmDcDtls",
            "CarDocReqTcgLists", "CarDocReqTcgDtls",
            "CarInvoiceLists", "CarInvoiceListDetails",
            "CarTestCars", "CarTestCarDtls",
            "CarTransportMinutes", "CarTransportMinutesDetails",
            "ConfigMapVinCarCarInputs", "ConfigMapVinCarCarInputDtls",
            "PmtGrtClaims", "PmtGrtClaimDetails",
            "PmtGrtClaimExts", "PmtGrtClaimExtDtls",
            "ReqPaymentDiscounts", "ReqPaymentDiscountDtls",
            "StoCarRetrieves", "StoCarRetrieveDetails",
            "StoCBReqs", "StoCBReqDetails",
            "StoStorageRearranges", "StoStorageRearrangeDetails",
            "DlrDriveTests",
            "DlrPDIRequests", "DlrPDIRequestDtls",
            "DlrContractCancels", "DlrContractCancelCars", "DlrContractCancelDtls",
            "Dms40DlrCtrCancelMinutes",
            "DlrCAs", "DlrStorageLocals", "DlsDealerCustomers",
            "StoRearrangeCBs", "StoRearrangeCBDetails",
            "PmtTransportIns", "PmtTransportInsDetails",
            "DlrContracts", "DlrContractDtls", "DlrContractCars",
            "Dms40DlrCtrCancelBankMDs",
            "OrdPerformanceInvoices", "OrdPerformanceInvoiceDetails",
            "OrdOrderPlanHTMVs", "OrdOrderPlanHTMVDetails",
            "PdiVins",
            "RDReqInvoices", "RDReqInvoiceDtls",
            "RDReqRedeems", "RDReqRedeemDtls",
            "VatTcgInvoices", "VatTcgInvoiceDetails",
            "SplSPSupportRetails", "HRSalesManViolates", "MngQuotas", "MngDeviceCars",
            "MMSMnfPlOrders", "MMSMnfPlOrderSpecs", "MMSQCDocReqs", "MMSQCDocReqDtls",
            "DlrCtmVisits", "DlrCtrPaymentTypes", "DlrMstDealerContractFormPrints", "DLSLogCarSvs",
            "HRSalesManOfMonths", "HRSalesManOfMonthDtls", "MngReportDataMonths",
            "StMinInvBalances", "StMinInvBalanceSpecs", "StMinInvBalanceDealers",
            "StoStorageTransactions", "WOSchedules", "WOScheduleDetails", "WOScheduleDetailDates",
            "MapSGSOs", "MapSGSUs", "AutoMapVINStorageRates",
            "AutoMapVINDistributionSumRates", "DlrContractDtlHiss",
            "RQBankingTransactions", "RQBankingTransPmts", "RQBankingTransPmtDtls", "RQBankingTransGrts", "RQBankingTransGrtDtls", "RQBankingTransAttachFiles",
            "RecCretaFLAwardMinutess", "RecCretaFLAwardMinutesDetails",
            "RecDLConfirmTVBHAwardMinutess", "RecDLConfirmTVBHAwardMinutesDetails",
            "RecHTVConfirmTVBHAwardMinutess", "RecHTVConfirmTVBHAwardMinutesDetails",
            "RecSaleAwardMinutess", "RecSaleAwardMinutesDtls",
            "PmtPaymentAVMs", "PmtPaymentAVMDetails", "PmtPaymentAVMSs", "PmtPaymentAVMSDetails",
            "PmtPaymentAVNs", "PmtPaymentAVNDetails", "PmtPaymentAVNSs", "PmtPaymentAVNSDetails",
            "PmtPaymentBDs", "PmtPaymentBDDetails", "PmtPaymentELBs", "PmtPaymentELBDetails", "PmtPaymentELBSs", "PmtPaymentELBSDetails",
            "ESignFiles", "InvoiceTempInvoices", "PivotKHSXItems", "PivotMnfPlanMnfSummaryItems",
            "ReportPivotRetailContractItems", "ReportPivotRevenueBySpecItems",
            "PmtPaymentGPSs", "PmtPaymentGPSDetails",
            "PmtPaymentPremiums", "PmtPaymentPremiumDetails", "PmtPaymentPremiumSs", "PmtPaymentPremiumSDetails",
            "PmtPaymentStorages", "PmtPaymentStorageDetails",
            "MstAreas", "MstProvinces", "MstBanks", "MstBankAccounts", "MstBankDealers",
            "MstAmplitudeApprOrds", "MstATMVNewSpecs", "MstATMVNewSpecDtls",
            "MstAVMs", "MstAVMSpecs", "MstAVNs",
            "MstCabinCertificates", "MstCalendars", "MstCarAllocationByAreas",
            "MstCarCancelTypes", "MstCarColors", "MstCarDriverTests",
            "MstCardTypes", "MstCarInvoices", "MstCarModels",
            "MstCarOCNs", "MstCarPrices", "MstCarSpecs",
            "MstCarStdOpts", "MstContractUpdateTypes", "MstCostTypes",
            "MstCtmRangeAges", "MstCtrCancelTypeDtls",
            "MstCustomerBases", "MstCustomerTypes", "MstDealers",
            "MstDealerInventoryThresholds", "MstDealerSales", "MstDealerSalesGroupTypes",
            "MstDealerSalesTypes", "MstDealerTypes", "MstDealerZones",
            "MstDelayTransportss", "MstDepartments", "MstDevicePriceSpecs",
            "MstDeviceTypes", "MstDeviceTypeSpecs", "MstDiscounts",
            "MstDistricts", "MstDOATConditions", "MstDOATConditionDtls",
            "MstEmailStaffWarnings", "MstFormBusinessSupports", "MstInsuranceCompanys",
            "MstInsuranceFees", "MstInsuranceTypes", "MstInventoryCosts", "MstInventoryCostModels",
            "MstInvoiceIDs", "MstInvoiceSetups", "MstMaintainTasks", "MstMaintainTaskItems",
            "MstMapVINSupplyDistributionSums", "MstMarriages", "MstMinInventories",
            "MstMngRateTonKhoBanHangs", "MstOrgCKSs", "MstParamPDIs",
            "MstParts", "MstPaymentTerms", "MstPaymentTermDetails", "MstPaymentTermDealers",
            "MstPaymentTypes", "MstPlants", "MstPointRegiss",
            "MstPorts", "MstPortTypes", "MstPositions",
            "MstQualifications", "MstQuotas", "MstRateApprOrderModelMaxs",
            "MstRegistrationInfos", "MstReqInvoiceTypes", "MstSalesManTypes",
            "MstSalesManTypeCertificates", "MstSalesOrderTypes", "MstSalesPolicys",
            "MstSettingRunJobs", "MstSourceInvoices", "MstStorages",
            "MstStorageAreaRates", "MstStorageGlobals", "MstSysConfigInvoices", "MstTCGCarPrices", "MstTCGCarSalePrices",
            "MstTrainings", "MstTrainingDtls", "MstTranspFeeVers", "MstTranspFees",
            "MstTransporters", "MstTransporterCars", "MstTransporterDrivers",
            "MstUnitPriceAVNs", "MstUnitPriceGPSs", "MstUPAVMSpecs", "MstVINProductionYearActuals",
            "MstWarrantyExpiress", "MstWSPriceGroups", "MstWSPriceGroupProvinces", "MstZones",
            "MMSMstCarColors", "MMSMstCarModels", "MMSMstCarSpecs", "MMSMstMnfPlOrderTypes",
            "SysGroups", "SysAccesses", "SysUserInGroups", "SysUsers", "ZTempMstProvinces", "MstLoaiThungs"
        };
        var sql = new List<string>
        {
            "CREATE TABLE IF NOT EXISTS minidms.\"Orgs\" (\"Id\" uuid PRIMARY KEY, \"Name\" text NOT NULL DEFAULT '', \"ApiKey\" text NOT NULL DEFAULT '', \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Orgs_ApiKey\" ON minidms.\"Orgs\" (\"ApiKey\")",
            $"ALTER TABLE minidms.\"AspNetUsers\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'",
            "ALTER TABLE minidms.\"OrdSalesOrderRootDetails\" ADD COLUMN IF NOT EXISTS \"SORStatusDtl\" varchar(10) NOT NULL DEFAULT 'P'",
            "ALTER TABLE minidms.\"MstSalesManCertificates\" ADD COLUMN IF NOT EXISTS \"CreateDateTime\" timestamp NOT NULL DEFAULT now()",
            "ALTER TABLE minidms.\"MstSalesManCertificates\" ADD COLUMN IF NOT EXISTS \"CreateBy\" varchar(100)",
            "ALTER TABLE minidms.\"MstSalesManCertificates\" ADD COLUMN IF NOT EXISTS \"UpdateDateTime\" timestamp",
            "ALTER TABLE minidms.\"MstSalesManCertificates\" ADD COLUMN IF NOT EXISTS \"UpdateBy\" varchar(100)",
            "ALTER TABLE minidms.\"MstSalesManCertificates\" ADD COLUMN IF NOT EXISTS \"LogLUBy\" varchar(100)",
            "ALTER TABLE minidms.\"MstSalesManCertificates\" ALTER COLUMN \"MstSalesManId\" DROP NOT NULL",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"StorageRearrangeNo\" varchar(60)",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"RearrangeStartDate\" timestamp",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"RearrangeOutDate\" timestamp",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"RearrangeEndDate\" timestamp",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"ExpectedStartDate\" timestamp",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"ExpectedEndDate\" timestamp",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"SCDLoaiThung\" varchar(80)",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"TypeCB\" varchar(30)",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"ColorExtNameVN\" varchar(100)",
            "ALTER TABLE minidms.\"StoTranspReqDetails\" ADD COLUMN IF NOT EXISTS \"StoRearCBNo\" varchar(60)",
            "ALTER TABLE minidms.\"DlrContractCancelDtls\" ADD COLUMN IF NOT EXISTS \"SMCode\" varchar(60)",
            "ALTER TABLE minidms.\"PmtTransportIns\" ADD COLUMN IF NOT EXISTS \"VAT\" numeric(18,2) NOT NULL DEFAULT 8",
            "ALTER TABLE minidms.\"Dms40DlrCtrCancelBankMDs\" ADD COLUMN IF NOT EXISTS \"FinishDTime\" timestamp",
            "ALTER TABLE minidms.\"Dms40DlrCtrCancelBankMDs\" ADD COLUMN IF NOT EXISTS \"FinishBy\" varchar(100)",
            "ALTER TABLE minidms.\"Dms40DlrCtrCancelBankMDs\" ADD COLUMN IF NOT EXISTS \"CancelDTime\" timestamp",
            "ALTER TABLE minidms.\"Dms40DlrCtrCancelBankMDs\" ADD COLUMN IF NOT EXISTS \"CancelBy\" varchar(100)",
            "ALTER TABLE minidms.\"Dms40DlrCtrCancelBankMDs\" ADD COLUMN IF NOT EXISTS \"LUDTime\" timestamp",
            "ALTER TABLE minidms.\"Dms40DlrCtrCancelBankMDs\" ADD COLUMN IF NOT EXISTS \"LUBy\" varchar(100)",
            "ALTER TABLE minidms.\"DlrContracts\" ADD COLUMN IF NOT EXISTS \"ApproveBy\" varchar(100)",
            "ALTER TABLE minidms.\"DlrContracts\" ADD COLUMN IF NOT EXISTS \"CreateBy\" varchar(100)",
            "ALTER TABLE minidms.\"DlrContracts\" ADD COLUMN IF NOT EXISTS \"UpdateDTime\" timestamp",
            "ALTER TABLE minidms.\"DlrContracts\" ADD COLUMN IF NOT EXISTS \"UpdateBy\" varchar(100)",
            "ALTER TABLE minidms.\"DlrContracts\" ADD COLUMN IF NOT EXISTS \"CancelDTime\" timestamp",
            "ALTER TABLE minidms.\"DlrContracts\" ADD COLUMN IF NOT EXISTS \"CancelBy\" varchar(100)",
            "ALTER TABLE minidms.\"OrdPerformanceInvoices\" ADD COLUMN IF NOT EXISTS \"ExpectedMonth\" varchar(20)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"WebsiteLink\" varchar(300)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"FacebookLink\" varchar(300)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"FanpageLink\" varchar(300)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"GroupLink\" varchar(300)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ZaloLink\" varchar(300)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ListDealerHyundai\" varchar(500)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"AccountHTA\" varchar(150)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ChallengeStartDate\" varchar(30)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ChallengeEndDate\" varchar(30)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"UpdateStatusBy\" varchar(100)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"UpdateStatusDtime\" timestamp",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ViolateTypeId\" varchar(60)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ViolateTypeName\" varchar(200)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ViolateDateStart\" varchar(30)",
            "ALTER TABLE minidms.\"HRSalesManOfMonthDtls\" ADD COLUMN IF NOT EXISTS \"ViolateDateEnd\" varchar(30)",
            "ALTER TABLE minidms.\"RecSaleAwardMinutess\" ADD COLUMN IF NOT EXISTS \"CreateDate\" varchar(20)",
            "ALTER TABLE minidms.\"RecSaleAwardMinutess\" ADD COLUMN IF NOT EXISTS \"Appr1Date\" varchar(20)",
            "ALTER TABLE minidms.\"RecSaleAwardMinutess\" ADD COLUMN IF NOT EXISTS \"Appr2Date\" varchar(20)",
            "ALTER TABLE minidms.\"RecSaleAwardMinutess\" ADD COLUMN IF NOT EXISTS \"FinishDate\" varchar(20)",
            "ALTER TABLE minidms.\"RQBankingTransPmts\" ADD COLUMN IF NOT EXISTS \"InvoiceNo\" varchar(60)",
            "ALTER TABLE minidms.\"RQBankingTransPmts\" ADD COLUMN IF NOT EXISTS \"Representative\" varchar(150)",
            "ALTER TABLE minidms.\"RQBankingTransPmts\" ADD COLUMN IF NOT EXISTS \"FlagAuthority\" varchar(10)",
            "ALTER TABLE minidms.\"RQBankingTransPmts\" ADD COLUMN IF NOT EXISTS \"AuthorityInfo\" varchar(300)",
            "ALTER TABLE minidms.\"RQBankingTransPmts\" ADD COLUMN IF NOT EXISTS \"PaymentBankCode\" varchar(60)",
            "ALTER TABLE minidms.\"RQBankingTransGrts\" ADD COLUMN IF NOT EXISTS \"GrtRecPosition\" varchar(150)",
            "ALTER TABLE minidms.\"RQBankingTransGrts\" ADD COLUMN IF NOT EXISTS \"GrtRecDepartment\" varchar(150)",
            "ALTER TABLE minidms.\"RQBankingTransGrts\" ADD COLUMN IF NOT EXISTS \"GrtRecPersonAddress\" varchar(300)",
            "ALTER TABLE minidms.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"PartnerCode\" varchar(60)",
            "ALTER TABLE minidms.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"FlagHQ\" varchar(5)",
            "ALTER TABLE minidms.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ZoneCode\" varchar(60)",
            "ALTER TABLE minidms.\"MstCarModels\" ADD COLUMN IF NOT EXISTS \"ImageUrl\" varchar(300)",
            "CREATE TABLE IF NOT EXISTS minidms.\"MediaAssets\" (\"Id\" varchar(64) PRIMARY KEY, \"OwnerType\" varchar(40) NOT NULL, \"OwnerId\" varchar(80) NOT NULL, \"ContentType\" varchar(80) NOT NULL, \"Base64Data\" text NOT NULL, \"UpdatedAtUtc\" timestamp NOT NULL)",
        };
        foreach (var t in tables)
            sql.Add($"ALTER TABLE minidms.\"{t}\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'");
        foreach (var s in sql)
            try { await db.Database.ExecuteSqlRawAsync(s); }
            catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] DbSeeder OrgId alter skipped: {ex.Message}"); }
    }
}
