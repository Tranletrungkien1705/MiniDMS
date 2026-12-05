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
                md_DealerName = "Hyundai Bình Dương (VS058)",
                md_DealerPhoneNo = "0274-3888999",
                md_DealerFaxNo = "0274-3888990",
                DeliveryAddress = "Số 48B Đại lộ Bình Dương, Thuận An, Bình Dương",
                TransportCompanyName = "Công ty CP Vận tải Thành Công (TC-TRANS)",
                TransportCompanyPhoneNo = "024-39998888",
                TransportCompanyFaxNo = "024-39998889",
                DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved2,
                CreatedDate = today.AddDays(-8),
                CreatedBy = "seed",
                ApprovedDate1 = today.AddDays(-8),
                ApprovedBy1 = "admin@minidms.com",
                ApprovedDate2 = today.AddDays(-7),
                ApprovedBy2 = "admin@minidms.com",
                LogLUBy = "seed",
                Details =
                [
                    new CarDeliveryOrderDetail
                    {
                        MyIdxSeq = 1,
                        DeliveryOrderNo = "2605LXX00001",
                        CarId = "2605C64655BN7I-CKD",
                        StorageCode = "KHO-NB",
                        CVStorageCodeCurrent = "KHO-NB",
                        DeliveryVIN = "RLUGT41DBST012693",
                        DeliveryExpectedDate = today.AddDays(-5),
                        DeliveryRemark = "Xuất xe Accent cho Hyundai Bình Dương",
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
                        OSOSOCode = "SO-202605-001",
                        UnitPriceActual = 515_000_000m,
                        cdo_ApprovedDate2 = today.AddDays(-7),
                        LogLUBy = "seed"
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                TransporterCode = "TCTRANS",
                TransporterName = "Công ty CP Vận tải Thành Công",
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
                db.Model.FindEntityType(typeof(PmtTransportInsDetail))
            };
            foreach (var entityType in managedTypes)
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

    /// <summary>DB Postgres cloud cũ: tạo schema/bảng mới (CarVins, CarCars, PmtPayments, PmtGuarantees...) + thêm cột OrgId nếu thiếu. Idempotent.</summary>
    private async Task MigratePostgresAsync()
    {
        if (!db.Database.IsNpgsql()) return;

        // 0. Tạo schema minidms trước nếu DB Postgres trắng hoàn toàn
        try { await db.Database.ExecuteSqlRawAsync("CREATE SCHEMA IF NOT EXISTS minidms;"); } catch { }

        // 1. Tạo bảng/chỉ mục mới sinh từ EF Model với IF NOT EXISTS (idempotent cho cả Wave 1, 2 & 3)
        var script = db.Database.GenerateCreateScript();
        var statements = script.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var raw in statements)
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            var stmt = Regex.Replace(raw, @"CREATE\s+TABLE\s+", "CREATE TABLE IF NOT EXISTS ", RegexOptions.IgnoreCase);
            stmt = Regex.Replace(stmt, @"CREATE\s+UNIQUE\s+INDEX\s+", "CREATE UNIQUE INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
            stmt = Regex.Replace(stmt, @"CREATE\s+INDEX\s+", "CREATE INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
            try { await db.Database.ExecuteSqlRawAsync(stmt); } catch { }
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
            "PmtTransportIns", "PmtTransportInsDetails"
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
        };
        foreach (var t in tables)
            sql.Add($"ALTER TABLE minidms.\"{t}\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'");
        foreach (var s in sql)
            try { await db.Database.ExecuteSqlRawAsync(s); } catch { }
    }
}
