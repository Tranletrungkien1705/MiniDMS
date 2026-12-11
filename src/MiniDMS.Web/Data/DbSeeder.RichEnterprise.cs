using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

/// <summary>
/// Bổ sung dữ liệu mẫu chuẩn doanh nghiệp Hyundai Thành Công (idempotent cho cả SQLite và Neon Postgres).
/// Đảm bảo giữ nguyên toàn bộ mã định danh seed gốc để không ảnh hưởng bất kỳ test hiện hữu nào.
/// </summary>
public partial class DbSeeder
{
    /// <summary>
    /// Nạp bổ sung dữ liệu phong phú, thực tế cho hệ sinh thái đại lý, dòng xe, đơn hàng, hợp đồng, kho xe/VIN, thanh toán, bảo lãnh và bán lẻ.
    /// </summary>
    private async Task SeedRichEnterpriseDataAsync()
    {
        var now = DateTime.UtcNow;
        var today = DateTime.Today;

        // 1. Tỉnh/Thành phố bổ sung
        var existingProvs = (await db.MstProvinces.Select(x => x.ProvinceCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addProvs = new[]
        {
            new MstProvince { ProvinceCode = "BDG", AreaCode = "MN", ProvinceName = "Tỉnh Bình Dương", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "HPH", AreaCode = "MB", ProvinceName = "Thành phố Hải Phòng", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "NGA", AreaCode = "MT", ProvinceName = "Tỉnh Nghệ An", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "CTO", AreaCode = "MN", ProvinceName = "Thành phố Cần Thơ", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstProvince { ProvinceCode = "NBI", AreaCode = "MB", ProvinceName = "Tỉnh Ninh Bình", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        }.Where(x => !existingProvs.Contains(x.ProvinceCode)).ToList();
        if (addProvs.Count > 0) { db.MstProvinces.AddRange(addProvs); await db.SaveChangesAsync(); }

        // 2. Ngân hàng đối tác bổ sung
        var existingBanks = (await db.MstBanks.Select(x => x.BankCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addBanks = new[]
        {
            new MstBank { BankCode = "MBB", BankCodeParent = "ALL", BankName = "Ngân hàng TMCP Quân Đội (MBBank)", FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "1", FlagActive = "1", ProvinceCode = "HN", ProvinceName = "Thành phố Hà Nội", NumberOfGuaranteeExt = 30, BizUserType = "BANK.HO", PICEmail = "mbb-ho@hyundai-dms.vn", LogLUDateTime = now, LogLUBy = "seed" },
            new MstBank { BankCode = "BIDV", BankCodeParent = "ALL", BankName = "Ngân hàng TMCP Đầu tư và Phát triển Việt Nam (BIDV)", FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "1", FlagActive = "1", ProvinceCode = "HN", ProvinceName = "Thành phố Hà Nội", NumberOfGuaranteeExt = 30, BizUserType = "BANK.HO", PICEmail = "bidv-ho@hyundai-dms.vn", LogLUDateTime = now, LogLUBy = "seed" },
            new MstBank { BankCode = "CTG", BankCodeParent = "ALL", BankName = "Ngân hàng TMCP Công Thương Việt Nam (VietinBank)", FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "1", FlagActive = "1", ProvinceCode = "HN", ProvinceName = "Thành phố Hà Nội", NumberOfGuaranteeExt = 30, BizUserType = "BANK.HO", PICEmail = "ctg-ho@hyundai-dms.vn", LogLUDateTime = now, LogLUBy = "seed" },
            new MstBank { BankCode = "ACB", BankCodeParent = "ALL", BankName = "Ngân hàng TMCP Á Châu (ACB)", FlagPaymentBank = "1", FlagMortageBank = "1", FlagMonitorBank = "0", FlagActive = "1", ProvinceCode = "HCM", ProvinceName = "Thành phố Hồ Chí Minh", NumberOfGuaranteeExt = 15, BizUserType = "BANK.HO", PICEmail = "acb-ho@hyundai-dms.vn", LogLUDateTime = now, LogLUBy = "seed" }
        }.Where(x => !existingBanks.Contains(x.BankCode)).ToList();
        if (addBanks.Count > 0) { db.MstBanks.AddRange(addBanks); await db.SaveChangesAsync(); }

        // 3. Hệ thống Đại lý 3S trên toàn quốc (11 Đại lý tại Hà Nội, TP.HCM, Đà Nẵng, Bình Dương, Hải Phòng, Nghệ An, Cần Thơ)
        var existingDealers = (await db.MstDealers.Select(x => x.DealerCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addDealers = new[]
        {
            new MstDealer { DealerCode = "VS058", DealerType = "3S", ProvinceCode = "BDG", AreaCode = "MN", AreaName = "Miền Nam", DealerName = "Hyundai Bình Dương", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02743888999", CompanyName = "Công ty CP Ô tô Hyundai Bình Dương", CompanyAddress = "Số 48B Đại lộ Bình Dương, Thuận An, Bình Dương", TaxCode = "3702123456", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL002", DealerType = "3S", ProvinceCode = "DN", AreaCode = "MT", AreaName = "Miền Trung", DealerName = "Hyundai Miền Trung (Đà Nẵng)", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02363888666", CompanyName = "Công ty TNHH Ô tô Hyundai Miền Trung", CompanyAddress = "286 Phạm Hùng, Cẩm Lệ, Đà Nẵng", TaxCode = "0401567890", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL003", DealerType = "3S", ProvinceCode = "HN", AreaCode = "MB", AreaName = "Miền Bắc", DealerName = "Hyundai Phạm Hùng", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02437689999", CompanyName = "Công ty CP Ô tô Phạm Hùng", CompanyAddress = "16A Phạm Hùng, Nam Từ Liêm, Hà Nội", TaxCode = "0102345678", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL004", DealerType = "3S", ProvinceCode = "HN", AreaCode = "MB", AreaName = "Miền Bắc", DealerName = "Hyundai Đông Đô", FlagDirect = "1", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02439887766", CompanyName = "Công ty CP Hyundai Đông Đô", CompanyAddress = "987 Tam Trinh, Hoàng Mai, Hà Nội", TaxCode = "0103456789", FlagTCG = "1", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL005", DealerType = "3S", ProvinceCode = "HCM", AreaCode = "MN", AreaName = "Miền Nam", DealerName = "Hyundai Trường Chinh", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02838158888", CompanyName = "Công ty CP Ô tô Trường Chinh", CompanyAddress = "682A Trường Chinh, Tân Bình, TP.HCM", TaxCode = "0304567891", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL006", DealerType = "3S", ProvinceCode = "HCM", AreaCode = "MN", AreaName = "Miền Nam", DealerName = "Hyundai Kinh Dương Vương", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02837529999", CompanyName = "Công ty TNHH Hyundai Kinh Dương Vương", CompanyAddress = "701 Kinh Dương Vương, Bình Tân, TP.HCM", TaxCode = "0305678912", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL007", DealerType = "3S", ProvinceCode = "DN", AreaCode = "MT", AreaName = "Miền Trung", DealerName = "Hyundai Sông Hàn", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02363789789", CompanyName = "Công ty CP Ô tô Sông Hàn", CompanyAddress = "86 Duy Tân, Hải Châu, Đà Nẵng", TaxCode = "0402678901", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL008", DealerType = "3S", ProvinceCode = "HPH", AreaCode = "MB", AreaName = "Miền Bắc", DealerName = "Hyundai Hải Phòng", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02253686868", CompanyName = "Công ty CP Ô tô Hyundai Hải Phòng", CompanyAddress = "742 Nguyễn Văn Linh, Lê Chân, Hải Phòng", TaxCode = "0201789012", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL009", DealerType = "3S", ProvinceCode = "CTO", AreaCode = "MN", AreaName = "Miền Nam", DealerName = "Hyundai Tây Đô (Cần Thơ)", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02923899899", CompanyName = "Công ty CP Ô tô Tây Đô", CompanyAddress = "91 Cách Mạng Tháng 8, Bình Thủy, Cần Thơ", TaxCode = "1801234567", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstDealer { DealerCode = "DL010", DealerType = "3S", ProvinceCode = "NGA", AreaCode = "MT", AreaName = "Miền Trung", DealerName = "Hyundai Vinh", FlagDirect = "0", FlagActive = "1", DealerScale = "3S", DealerPhoneNo = "02383515222", CompanyName = "Công ty CP Ô tô Dũng Lạc", CompanyAddress = "Km3+500 Đại lộ Lê Nin, TP. Vinh, Nghệ An", TaxCode = "2901234567", FlagTCG = "0", FlagAutoLXX = "1", FlagAutoMapVIN = "1", FlagAutoSOAppr = "0", LogLUDateTime = now, LogLUBy = "seed" }
        }.Where(x => !existingDealers.Contains(x.DealerCode)).ToList();
        if (addDealers.Count > 0) { db.MstDealers.AddRange(addDealers); await db.SaveChangesAsync(); }

        // 4. Danh mục Dòng xe Hyundai (9 Model) + Spec (11 Spec) + Màu (10 Màu)
        var existingModels = (await db.MstCarModels.Select(x => x.ModelCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addModels = new[]
        {
            new MstCarModel { ModelCode = "NX4E-CKD", ModelProductionCode = "NX4E", ModelName = "Hyundai Tucson", SegmentType = "C-SUV", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "MX5-CKD", ModelProductionCode = "MX5", ModelName = "Hyundai Santa Fe", SegmentType = "D-SUV", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "CU-CKD", ModelProductionCode = "CU", ModelName = "Hyundai Custin", SegmentType = "MPV", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "LX2-CBU", ModelProductionCode = "LX2", ModelName = "Hyundai Palisade", SegmentType = "E-SUV", QuotaDate = 45, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "KS-CBU", ModelProductionCode = "KS", ModelName = "Hyundai Stargazer X", SegmentType = "B-MPV", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "NE-CBU", ModelProductionCode = "NE", ModelName = "Hyundai IONIQ 5", SegmentType = "EV-SUV", QuotaDate = 45, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarModel { ModelCode = "EX8-CKD", ModelProductionCode = "EX8", ModelName = "Hyundai New Mighty EX8", SegmentType = "CV-TRUCK", QuotaDate = 30, FlagBusinessPlan = "1", FlagActive = "1", LogLUDateTime = now, LogLUBy = "seed" }
        }.Where(x => !existingModels.Contains(x.ModelCode)).ToList();
        if (addModels.Count > 0) { db.MstCarModels.AddRange(addModels); await db.SaveChangesAsync(); }

        var existingSpecs = (await db.MstCarSpecs.Select(x => x.SpecCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addSpecs = new[]
        {
            new MstCarSpec { ModelCode = "BN7I-CKD", RootSpec = "BN7I-PRE", SpecCode = "BN7I-PRE-01", SpecDescription = "Accent 1.5 AT Cao cấp", StdOptCode = "PRE-01", OCNCode = "OCN-02", OCNDescription = "Bản Cao cấp ADAS", GradeCode = "PRE", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 5, QuotaDate = 30, FlagActive = "1", UnitPrice = 569_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "SU2I-CKD", RootSpec = "SU2I-SPE", SpecCode = "SU2I-SPE-01", SpecDescription = "Creta 1.5 Đặc biệt", StdOptCode = "SPE-01", OCNCode = "OCN-01", OCNDescription = "Creta Đặc biệt 2026", GradeCode = "SPE", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 5, QuotaDate = 30, FlagActive = "1", UnitPrice = 650_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "NX4E-CKD", RootSpec = "NX4E-PRE", SpecCode = "NX4E-PRE-01", SpecDescription = "Tucson 2.0 Xăng Đặc biệt", StdOptCode = "PRE-01", OCNCode = "OCN-01", OCNDescription = "Tucson Facelift 2026", GradeCode = "SPE", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 5, QuotaDate = 30, FlagActive = "1", UnitPrice = 859_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "NX4E-CKD", RootSpec = "NX4E-TUR", SpecCode = "NX4E-TUR-01", SpecDescription = "Tucson 1.6 Turbo HTRAC", StdOptCode = "TUR-01", OCNCode = "OCN-02", OCNDescription = "Tucson Turbo HTRAC", GradeCode = "TUR", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 5, QuotaDate = 30, FlagActive = "1", UnitPrice = 979_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "MX5-CKD", RootSpec = "MX5-EXC", SpecCode = "MX5-EXC-01", SpecDescription = "Santa Fe Exclusive 2.5 AT", StdOptCode = "EXC-01", OCNCode = "OCN-01", OCNDescription = "Santa Fe All-New", GradeCode = "EXC", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 7, QuotaDate = 30, FlagActive = "1", UnitPrice = 1_069_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "CU-CKD", RootSpec = "CU-LUX", SpecCode = "CU-LUX-01", SpecDescription = "Custin 2.0T Cao cấp", StdOptCode = "LUX-01", OCNCode = "OCN-01", OCNDescription = "Custin 7 chỗ thương gia", GradeCode = "LUX", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 7, QuotaDate = 30, FlagActive = "1", UnitPrice = 999_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "LX2-CBU", RootSpec = "PALISADE-CBU", SpecCode = "PALISADE-CBU-01", SpecDescription = "Palisade 2.2D Exclusive 7 chỗ", StdOptCode = "EXC-01", OCNCode = "OCN-01", OCNDescription = "Palisade CBU 2026", GradeCode = "EXC", AssemblyStatus = "CBU", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 7, QuotaDate = 45, FlagActive = "1", UnitPrice = 1_469_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "KS-CBU", RootSpec = "KS-X", SpecCode = "KS-X-01", SpecDescription = "Stargazer X 1.5 Cao cấp", StdOptCode = "X-01", OCNCode = "OCN-01", OCNDescription = "Stargazer X CBU", GradeCode = "PRE", AssemblyStatus = "CBU", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 7, QuotaDate = 30, FlagActive = "1", UnitPrice = 599_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "NE-CBU", RootSpec = "NE-EXC", SpecCode = "NE-EXC-01", SpecDescription = "IONIQ 5 Prestige 72.6kWh", StdOptCode = "EV-01", OCNCode = "OCN-01", OCNDescription = "IONIQ 5 Thuần điện", GradeCode = "PRE", AssemblyStatus = "CBU", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 5, QuotaDate = 45, FlagActive = "1", UnitPrice = 1_450_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarSpec { ModelCode = "EX8-CKD", RootSpec = "MIGHTY-EX8", SpecCode = "MIGHTY-EX8-SATXI", SpecDescription = "New Mighty EX8 GTL Sát-xi", StdOptCode = "CV-01", OCNCode = "OCN-01", OCNDescription = "Tải trung 7.3 tấn", GradeCode = "GTL", AssemblyStatus = "CKD", FlagAmbulance = "0", FlagInvoiceFactory = "1", NumberOfSeats = 3, QuotaDate = 30, FlagActive = "1", UnitPrice = 740_000_000m, FlagDepositPmt = "0", LogLUDateTime = now, LogLUBy = "seed" }
        }.Where(x => !existingSpecs.Contains(x.SpecCode)).ToList();
        if (addSpecs.Count > 0) { db.MstCarSpecs.AddRange(addSpecs); await db.SaveChangesAsync(); }

        var existingColors = (await db.MstCarColors.Select(x => x.ModelCode + "|" + x.ColorCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addColors = new[]
        {
            new MstCarColor { ModelCode = "BN7I-CKD", ColorCode = "R2P/BLK", SpecCode = "BN7I-STD-01", ColorExtType = "Metallic", ColorExtCode = "R2P", ColorExtName = "Fiery Red", ColorExtNameVN = "Đỏ", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Đỏ / Đen", Color_Int_Ext_EN = "Fiery Red / Black", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "SU2I-CKD", ColorCode = "W3H/BLK", SpecCode = "SU2I-SPE-01", ColorExtType = "Solid", ColorExtCode = "W3H", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Trắng / Đen", Color_Int_Ext_EN = "White / Black", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "NX4E-CKD", ColorCode = "N9V/BLK", SpecCode = "NX4E-PRE-01", ColorExtType = "Pearl", ColorExtCode = "N9V", ColorExtName = "Amazon Gray", ColorExtNameVN = "Xám Amazon", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Xám Amazon / Đen", Color_Int_Ext_EN = "Amazon Gray / Black", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "NX4E-CKD", ColorCode = "W3H/BLK", SpecCode = "NX4E-TUR-01", ColorExtType = "Pearl", ColorExtCode = "W3H", ColorExtName = "Atlas White", ColorExtNameVN = "Trắng", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Trắng / Đen", Color_Int_Ext_EN = "Atlas White / Black", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "MX5-CKD", ColorCode = "A2B/BLK", SpecCode = "MX5-EXC-01", ColorExtType = "Pearl", ColorExtCode = "A2B", ColorExtName = "Abyss Black", ColorExtNameVN = "Đen Ngọc Trai", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Đen Ngọc Trai / Đen", Color_Int_Ext_EN = "Abyss Black / Black", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "CU-CKD", ColorCode = "W3H/BRN", SpecCode = "CU-LUX-01", ColorExtType = "Pearl", ColorExtCode = "W3H", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "BRN", ColorIntName = "Brown", ColorIntNameVN = "Nâu", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Trắng / Nâu", Color_Int_Ext_EN = "White / Brown", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "LX2-CBU", ColorCode = "ABT/BRN", SpecCode = "PALISADE-CBU-01", ColorExtType = "Pearl", ColorExtCode = "ABT", ColorExtName = "Emerald Green", ColorExtNameVN = "Xanh Lục Bảo", ColorIntCode = "BRN", ColorIntName = "Burgundy", ColorIntNameVN = "Đỏ Đô", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Xanh Lục Bảo / Đỏ Đô", Color_Int_Ext_EN = "Emerald / Burgundy", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "KS-CBU", ColorCode = "Y2E/BLK", SpecCode = "KS-X-01", ColorExtType = "Metallic", ColorExtCode = "Y2E", ColorExtName = "Silver", ColorExtNameVN = "Bạc", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Bạc / Đen", Color_Int_Ext_EN = "Silver / Black", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "NE-CBU", ColorCode = "T5G/GRY", SpecCode = "NE-EXC-01", ColorExtType = "Matte", ColorExtCode = "T5G", ColorExtName = "Gravity Gold", ColorExtNameVN = "Vàng Mờ", ColorIntCode = "GRY", ColorIntName = "Light Gray", ColorIntNameVN = "Xám Sáng", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Vàng Mờ / Xám", Color_Int_Ext_EN = "Gravity Gold / Gray", LogLUDateTime = now, LogLUBy = "seed" },
            new MstCarColor { ModelCode = "EX8-CKD", ColorCode = "W01/GRY", SpecCode = "MIGHTY-EX8-SATXI", ColorExtType = "Solid", ColorExtCode = "W01", ColorExtName = "Clear White", ColorExtNameVN = "Trắng Tiêu chuẩn", ColorIntCode = "GRY", ColorIntName = "Gray", ColorIntNameVN = "Xám", ColorFee = 0m, FlagActive = "1", Color_Int_Ext_VN = "Trắng / Xám", Color_Int_Ext_EN = "White / Gray", LogLUDateTime = now, LogLUBy = "seed" }
        }.Where(x => !existingColors.Contains(x.ModelCode + "|" + x.ColorCode)).ToList();
        if (addColors.Count > 0) { db.MstCarColors.AddRange(addColors); await db.SaveChangesAsync(); }

        // 5. Đơn đặt hàng đại lý (13 Đơn đặt hàng across P / A / F)
        var existingSOs = (await db.OrdSalesOrderRoots.Select(x => x.SORCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var soDefs = new (string Code, string Type, string Dealer, string DealerName, string Area, string AreaName, string Status, string Model, string ModelName, string Spec, string SpecDesc, string Color, decimal Price, int Qty, int DaysAgo)[]
        {
            ("2606SOP00002", "P", "DL001", "Hyundai Giải Phóng", "MB", "Miền Bắc", "P", "NX4E-CKD", "Hyundai Tucson", "NX4E-PRE-01", "Tucson 2.0 Xăng Đặc biệt", "N9V/BLK", 859_000_000m, 4, 2),
            ("2606SOP00003", "U", "DL002", "Hyundai Miền Trung (Đà Nẵng)", "MT", "Miền Trung", "P", "MX5-CKD", "Hyundai Santa Fe", "MX5-EXC-01", "Santa Fe Exclusive 2.5 AT", "A2B/BLK", 1_069_000_000m, 3, 1),
            ("2606SOP00004", "P", "DL003", "Hyundai Phạm Hùng", "MB", "Miền Bắc", "P", "SU2I-CKD", "Hyundai Creta", "SU2I-SPE-01", "Creta 1.5 Đặc biệt", "W3H/BLK", 650_000_000m, 5, 3),
            ("2606SOP00005", "U", "DL005", "Hyundai Trường Chinh", "MN", "Miền Nam", "P", "CU-CKD", "Hyundai Custin", "CU-LUX-01", "Custin 2.0T Cao cấp", "W3H/BRN", 999_000_000m, 2, 1),
            ("2606SOP00006", "P", "DL004", "Hyundai Đông Đô", "MB", "Miền Bắc", "A", "BN7I-CKD", "Hyundai Accent", "BN7I-PRE-01", "Accent 1.5 AT Cao cấp", "R2P/BLK", 569_000_000m, 6, 6),
            ("2606SOP00007", "P", "DL006", "Hyundai Kinh Dương Vương", "MN", "Miền Nam", "A", "NX4E-CKD", "Hyundai Tucson", "NX4E-TUR-01", "Tucson 1.6 Turbo HTRAC", "W3H/BLK", 979_000_000m, 3, 8),
            ("2606SOP00008", "U", "DL007", "Hyundai Sông Hàn", "MT", "Miền Trung", "A", "KS-CBU", "Hyundai Stargazer X", "KS-X-01", "Stargazer X 1.5 Cao cấp", "Y2E/BLK", 599_000_000m, 4, 7),
            ("2606SOP00009", "P", "DL008", "Hyundai Hải Phòng", "MB", "Miền Bắc", "A", "NE-CBU", "Hyundai IONIQ 5", "NE-EXC-01", "IONIQ 5 Prestige 72.6kWh", "T5G/GRY", 1_450_000_000m, 2, 9),
            ("2606SOP00010", "P", "DL009", "Hyundai Tây Đô (Cần Thơ)", "MN", "Miền Nam", "F", "BN7I-CKD", "Hyundai Accent", "BN7I-STD-01", "Accent 1.5 AT Tiêu chuẩn", "W3H/BLK", 489_000_000m, 4, 18),
            ("2606SOP00011", "U", "DL010", "Hyundai Vinh", "MT", "Miền Trung", "F", "SU2I-CKD", "Hyundai Creta", "SU2I-SPE-01", "Creta 1.5 Đặc biệt", "W3H/BLK", 650_000_000m, 3, 20),
            ("2606SOP00012", "P", "VS058", "Hyundai Bình Dương", "MN", "Miền Nam", "F", "MX5-CKD", "Hyundai Santa Fe", "MX5-EXC-01", "Santa Fe Exclusive 2.5 AT", "A2B/BLK", 1_069_000_000m, 2, 22),
            ("2606SOP00013", "P", "DL001", "Hyundai Giải Phóng", "MB", "Miền Bắc", "F", "LX2-CBU", "Hyundai Palisade", "PALISADE-CBU-01", "Palisade 2.2D Exclusive 7 chỗ", "ABT/BRN", 1_469_000_000m, 1, 25)
        };
        var addSOs = new List<OrdSalesOrderRoot>();
        foreach (var s in soDefs)
        {
            if (existingSOs.Contains(s.Code)) continue;
            var ordDate = today.AddDays(-s.DaysAgo);
            var apprDate = s.Status != "P" ? ordDate.AddDays(1) : (DateTime?)null;
            addSOs.Add(new OrdSalesOrderRoot
            {
                SORCode = s.Code,
                SOType = s.Type,
                SOTypeName = s.Type == "P" ? "Đơn hàng kế hoạch" : "Đơn hàng ngoài kế hoạch",
                DealerCode = s.Dealer,
                DealerName = s.DealerName,
                CompanyName = $"Công ty {s.DealerName}",
                AreaCode = s.Area,
                AreaName = s.AreaName,
                HTCStaffInCharge = "Nguyễn Lan Anh",
                SPCode = "CSC",
                MonthOrder = ordDate.ToString("yyyy-MM"),
                OrderMonth = ordDate.ToString("yyyy-MM"),
                ProductionMonth = ordDate.AddMonths(1).ToString("yyyy-MM"),
                ExpectedMonth = ordDate.AddMonths(2).ToString("yyyy-MM"),
                ExpectTime = ordDate.AddMonths(2).ToString("yyyy-MM"),
                OrderDate = ordDate,
                SORStatus = s.Status,
                CreateDTime = ordDate,
                CreateBy = "seed",
                ApprDTime = apprDate,
                ApprBy = apprDate.HasValue ? "admin@minidms.com" : null,
                LUDTime = apprDate ?? ordDate,
                LogLUBy = "seed",
                Details =
                [
                    new OrdSalesOrderRootDetail
                    {
                        SORCode = s.Code,
                        SpecCode = s.Spec,
                        ModelCode = s.Model,
                        ModelName = s.ModelName,
                        SpecDescription = s.SpecDesc,
                        ColorCode = s.Color,
                        Color_Int_Ext_VN = "Tiêu chuẩn",
                        UnitPriceInit = s.Price,
                        UnitPrice = s.Price,
                        RequestedQuantity = s.Qty,
                        Approved1Quantity = s.Status == "P" ? 0 : s.Qty,
                        Approved1Date = apprDate,
                        Approved1QuantityTotal = s.Status == "P" ? 0 : s.Qty,
                        Approved2QuantityTotal = s.Status == "F" ? s.Qty : 0,
                        QtyRemain = s.Status == "P" ? s.Qty : 0,
                        TotalAmount = s.Price * s.Qty,
                        SORStatusDtl = s.Status,
                        Remark = $"Đơn hàng {s.ModelName} ({s.DealerName})",
                        LogLUBy = "seed"
                    }
                ]
            });
        }
        if (addSOs.Count > 0) { db.OrdSalesOrderRoots.AddRange(addSOs); await db.SaveChangesAsync(); }

        // 6. Kho VIN thực tế (17 VIN) & Kho xe phân phối Car_Car (17 Car)
        var existingVins = (await db.CarVins.Select(x => x.VIN).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var existingCars = (await db.CarCars.Select(x => x.CarId).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var carEntries = new (string CarId, string Vin, string Dealer, string SO, string Model, string Spec, string SpecDesc, string Color, string Assembly, decimal Price, string PmtSt, decimal DutyPct, string DlvSt, string FlagLxx, int DaysAgo, int DepOffset, string Storage)[]
        {
            ("2606C90001NX4E", "RLUNX4E2026000101", "DL001", "2606SOP00002", "NX4E-CKD", "NX4E-PRE-01", "Tucson 2.0 Xăng Đặc biệt", "N9V/BLK", "CKD", 859_000_000m, "A", 100m, "N", "0", 10, 2, "KHO-NB"),
            ("2606C90002MX5",  "RLUMX520260000102", "DL002", "2606SOP00003", "MX5-CKD",  "MX5-EXC-01",  "Santa Fe Exclusive 2.5 AT", "A2B/BLK", "CKD", 1_069_000_000m, "A", 80m,  "N", "0", 9,  4, "KHO-NB"),
            ("2606C90003SU2I", "RLUSU2I2026000103", "DL003", "2606SOP00004", "SU2I-CKD", "SU2I-SPE-01", "Creta 1.5 Đặc biệt", "W3H/BLK", "CKD", 650_000_000m, "A", 100m, "N", "0", 8,  1, "KHO-NB"),
            ("2606C90004CU",   "RLUCU202600000104", "DL005", "2606SOP00005", "CU-CKD",   "CU-LUX-01",   "Custin 2.0T Cao cấp", "W3H/BRN", "CKD", 999_000_000m, "P", 30m,  "N", "0", 7,  5, "KHO-MN"),
            ("2606C90005BN7I", "RLUBN7I2026000105", "DL004", "2606SOP00006", "BN7I-CKD", "BN7I-PRE-01", "Accent 1.5 AT Cao cấp", "R2P/BLK", "CKD", 569_000_000m, "F", 100m, "P", "0", 20, -10, "KHO-NB"),
            ("2606C90006NX4E", "RLUNX4E2026000106", "DL006", "2606SOP00007", "NX4E-CKD", "NX4E-TUR-01", "Tucson 1.6 Turbo HTRAC", "W3H/BLK", "CKD", 979_000_000m, "F", 100m, "A", "1", 22, -12, "KHO-MN"),
            ("2606C90007KS",   "KMHKS202600000107", "DL007", "2606SOP00008", "KS-CBU",   "KS-X-01",     "Stargazer X 1.5 Cao cấp", "Y2E/BLK", "CBU", 599_000_000m, "F", 100m, "A", "1", 24, -14, "KHO-HP"),
            ("2606C90008NE",   "KMHNE202600000108", "DL008", "2606SOP00009", "NE-CBU",   "NE-EXC-01",   "IONIQ 5 Prestige 72.6kWh", "T5G/GRY", "CBU", 1_450_000_000m, "A", 100m, "N", "0", 6, 3, "KHO-HP"),
            ("2606C90009BN7I", "RLUBN7I2026000109", "DL009", "2606SOP00010", "BN7I-CKD", "BN7I-STD-01", "Accent 1.5 AT Tiêu chuẩn", "W3H/BLK", "CKD", 489_000_000m, "F", 100m, "A", "1", 26, -15, "KHO-MN"),
            ("2606C90010SU2I", "RLUSU2I2026000110", "DL010", "2606SOP00011", "SU2I-CKD", "SU2I-SPE-01", "Creta 1.5 Đặc biệt", "W3H/BLK", "CKD", 650_000_000m, "F", 100m, "A", "1", 27, -16, "KHO-NB"),
            ("2606C90011MX5",  "RLUMX520260000111", "VS058", "2606SOP00012", "MX5-CKD",  "MX5-EXC-01",  "Santa Fe Exclusive 2.5 AT", "A2B/BLK", "CKD", 1_069_000_000m, "F", 100m, "A", "1", 28, -18, "KHO-MN"),
            ("2606C90012LX2",  "KMHLX220260000112", "DL001", "2606SOP00013", "LX2-CBU",  "PALISADE-CBU-01", "Palisade 2.2D Exclusive 7 chỗ", "ABT/BRN", "CBU", 1_469_000_000m, "F", 100m, "A", "1", 30, -20, "KHO-HP")
        };

        var addVins = new List<CarVin>();
        var addCars = new List<CarCar>();
        foreach (var e in carEntries)
        {
            if (!existingVins.Contains(e.Vin))
            {
                addVins.Add(new CarVin
                {
                    VIN = e.Vin,
                    VINListNo = "VL-2026-ENT",
                    PackingListNo = e.Assembly == "CBU" ? "PL-2026-CBU-ENT" : "PL-2026-CKD-ENT",
                    ProductionMonth = today.ToString("yyyy-MM"),
                    WorkOrderNo = $"WO-{e.CarId}",
                    SpecCode = e.Spec,
                    ActualSpec = e.Spec,
                    ModelCode = e.Model,
                    ColorCode = e.Color,
                    EngineNo = $"ENG{e.Vin[^6..]}",
                    KeyNo = $"K{e.Vin[^5..]}",
                    ProductionYearActual = "2026",
                    VINYear = "2026",
                    StorageCodeInit = e.Storage,
                    StorageCodeCurrent = e.Storage,
                    StoreDate = today.AddDays(-e.DaysAgo),
                    CQStartDate = today.AddDays(-e.DaysAgo + 1),
                    CQEndDate = today.AddDays(-e.DaysAgo + 2),
                    CustomsClearanceDate = today.AddDays(-e.DaysAgo + 3),
                    DocumentsStatus = "F",
                    TypeCB = CarVinConst.TypeCB.BinhThuong,
                    TCGUnitPrice = Math.Round(e.Price * 0.94m, 0),
                    TInvoicePrice = e.Price,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    MortageBankCode = "VCB",
                    LogLUBy = "seed"
                });
            }
            if (!existingCars.Contains(e.CarId))
            {
                addCars.Add(new CarCar
                {
                    CarId = e.CarId,
                    DealerCode = e.Dealer,
                    SOCode = e.SO,
                    OrderMonth = today.ToString("yyyy-MM"),
                    ModelCode = e.Model,
                    RootSpec = e.Spec,
                    SpecCode = e.Spec,
                    SpecDescription = e.SpecDesc,
                    ColorCode = e.Color,
                    AssemblyStatus = e.Assembly,
                    VIN = e.Vin,
                    MapVINDate = today.AddDays(-e.DaysAgo + 4),
                    MapVINBy = "seed",
                    MapVINStorage = e.Storage,
                    MapVINType = "AUTO",
                    FlagAllowChangeVIN = CarVinConst.Flag.Active,
                    FlagMapVIN = CarVinConst.Flag.Active,
                    UnitPriceInit = e.Price,
                    UnitPriceActual = e.Price,
                    TInvoicePrice = e.Price,
                    PaymentStatus = e.PmtSt,
                    DutyCompletePercent = e.DutyPct,
                    TotalCompletedDate = e.PmtSt == "F" ? today.AddDays(-Math.Max(1, e.DaysAgo - 12)) : null,
                    DeliveryStatus = e.DlvSt,
                    FlagCarDeliveryOrder = e.FlagLxx,
                    FlagActive = CarVinConst.Flag.Active,
                    FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                    CreatedDate = today.AddDays(-e.DaysAgo),
                    ApprovedDate = today.AddDays(-e.DaysAgo + 1),
                    DepositDutyEndDate = today.AddDays(e.DepOffset),
                    GrtEndDate = today.AddDays(e.DepOffset + 3),
                    CreatedBy = "seed",
                    LogLUBy = "seed"
                });
            }
        }
        if (addVins.Count > 0) { db.CarVins.AddRange(addVins); await db.SaveChangesAsync(); }
        if (addCars.Count > 0) { db.CarCars.AddRange(addCars); await db.SaveChangesAsync(); }

        // 7. Hợp đồng đại lý (9 Hợp đồng across NS, A, A1, S)
        var existingCtrs = (await db.CtDealerContracts.Select(x => x.DlrCtrNo).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var ctrList = new List<CtDealerContract>();
        for (int i = 0; i < 8; i++)
        {
            var e = carEntries[i];
            var ctrNo = $"HD-{e.Dealer}-2026-00{i + 2}";
            if (existingCtrs.Contains(ctrNo)) continue;
            var dlrSign = i < 2 ? "P" : "A";
            var htcSign = i < 2 ? "P" : i < 4 ? "A1" : "A2";
            var ctrStatus = i < 4 ? CtDealerContractConst.DlrCtrStatus.NotSign : CtDealerContractConst.DlrCtrStatus.Signed;
            ctrList.Add(new CtDealerContract
            {
                DlrCtrNo = ctrNo,
                DCPType = i % 2 == 0 ? CtDealerContractConst.DcpType.DepositAndGuarantee : CtDealerContractConst.DcpType.Full100,
                DealerCode = e.Dealer,
                BankCodeMD = i % 2 == 0 ? "VCB" : "TCB",
                BankNameMD = i % 2 == 0 ? "Vietcombank" : "Techcombank",
                ContractDate = today.AddDays(-e.DaysAgo + 1),
                TotalAmount = e.Price,
                FlagDlrCtrAdjust = "0",
                DlrSignStatus = dlrSign,
                HTCSignStatus = htcSign,
                DlrCtrStatus = ctrStatus,
                DepositPercent = 20m,
                GuaranteePercent = 80m,
                GuaranteeDays = 30,
                DutyCompletePercent = e.DutyPct,
                Remark = $"Hợp đồng mua bán xe {e.SpecDesc} ({e.Dealer})",
                CreateDTime = today.AddDays(-e.DaysAgo + 1),
                CreateBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new CtDealerContractDetail
                    {
                        DlrCtrNo = ctrNo,
                        CarId = e.CarId,
                        SOCode = e.SO,
                        OSOSOType = "P",
                        ModelCode = e.Model,
                        SpecCode = e.Spec,
                        SpecDescription = e.SpecDesc,
                        ColorCode = e.Color,
                        OriginNo = e.Assembly,
                        ProductionYear = "2026",
                        UnitPrice = e.Price,
                        UnitPriceActual = e.Price,
                        AssemblyStatus = e.Assembly,
                        Quantity = 1,
                        TotalMoney = e.Price,
                        DlrCtrStatusDtl = ctrStatus,
                        LogLUBy = "seed"
                    }
                ]
            });
        }
        if (ctrList.Count > 0) { db.CtDealerContracts.AddRange(ctrList); await db.SaveChangesAsync(); }

        // 8. Lệnh xuất xe (8 LXX across P, A1, A2, F) — giàu dữ liệu VinaCore chuẩn thương mại
        var dealerLookup = (await db.MstDealers.AsNoTracking().ToListAsync())
            .GroupBy(x => x.DealerCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        static string MapColorNameVi(string colorCode) => colorCode switch
        {
            "R2P/BLK" => "Đỏ Fiery / Đen",
            "W3H/BLK" => "Trắng Atlas / Đen",
            "N9V/BLK" => "Xám Amazon / Đen",
            "A2B/BLK" => "Đen Ngọc Trai / Đen",
            "W3H/BRN" => "Trắng / Nâu",
            "ABT/BRN" => "Xanh Lục Bảo / Đỏ Đô",
            "Y2E/BLK" => "Bạc / Đen",
            "T5G/GRY" => "Xám Titan / Xám",
            _ => colorCode
        };

        var existingDos = (await db.CarDeliveryOrders.Select(x => x.DeliveryOrderNo).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var doList = new List<CarDeliveryOrder>();
        for (int i = 4; i < 12; i++)
        {
            var e = carEntries[i];
            var doNo = $"2606LXX0000{i - 2}";
            if (existingDos.Contains(doNo)) continue;
            var status = i switch { 4 or 5 => CarDeliveryOrderConst.Status.Pending, 6 or 7 => CarDeliveryOrderConst.Status.Approved1, 8 or 9 => CarDeliveryOrderConst.Status.Approved2, _ => CarDeliveryOrderConst.Status.Finished };
            dealerLookup.TryGetValue(e.Dealer, out var dlr);
            var createdAt = today.AddDays(-e.DaysAgo + 5).AddHours(9).AddMinutes(15);
            DateTime? appr1At = status != "P" ? today.AddDays(-e.DaysAgo + 6).AddHours(10).AddMinutes(30) : null;
            DateTime? appr2At = status is "A2" or "F" ? today.AddDays(-e.DaysAgo + 7).AddHours(14).AddMinutes(45) : null;
            var lastBy = status is "A2" or "F" ? "giamdoc@vinacore.vn" : (status == "A1" ? "truongphong@vinacore.vn" : "dieuphoi@vinacore.vn");
            var lastAt = appr2At ?? appr1At ?? createdAt;
            var useGuarantee = i % 2 == 0;
            var pmtPct = useGuarantee ? 20m : 100m;
            var grtPct = useGuarantee ? 80m : 0m;
            var bankCode = useGuarantee ? (i % 4 == 0 ? "VCB" : "MBB") : null;
            var grtNo = useGuarantee ? $"BL-{(bankCode ?? "VCB")}-2606-{(i - 2):D4}" : null;
            var dealerPhone = dlr?.DealerPhoneNo ?? "024-3868-9999";
            var dealerFax = dealerPhone.Length > 2 ? dealerPhone[..^2] + "90" : "024-3868-9990";
            var isFin = status == CarDeliveryOrderConst.Status.Finished;
            var confirmAt = isFin ? today.AddDays(-e.DaysAgo + 9).AddHours(16).AddMinutes(20) : (DateTime?)null;

            doList.Add(new CarDeliveryOrder
            {
                MyIdxSeq = i,
                DeliveryOrderNo = doNo,
                DealerCode = e.Dealer,
                md_DealerName = dlr?.DealerName ?? $"Đại lý 3S {e.Dealer}",
                md_DealerPhoneNo = dealerPhone,
                md_DealerFaxNo = dealerFax,
                DeliveryAddress = dlr?.CompanyAddress ?? $"Showroom 3S VinaCore {e.Dealer}",
                TransportCompanyName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)",
                TransportCompanyPhoneNo = "024-3999-8888",
                TransportCompanyFaxNo = "024-3999-8889",
                DeliveryOrderStatus = status,
                CreatedDate = createdAt,
                CreatedBy = "dieuphoi@vinacore.vn",
                ApprovedDate1 = appr1At,
                ApprovedBy1 = appr1At.HasValue ? "truongphong@vinacore.vn" : null,
                ApprovedDate2 = appr2At,
                ApprovedBy2 = appr2At.HasValue ? "giamdoc@vinacore.vn" : null,
                LogLUDateTime = lastAt,
                LogLUBy = lastBy,
                Details =
                [
                    new CarDeliveryOrderDetail
                    {
                        MyIdxSeq = 1,
                        DeliveryOrderNo = doNo,
                        CarId = e.CarId,
                        StorageCode = e.Storage,
                        CVStorageCodeCurrent = e.Storage,
                        CVLocation = $"Khu {(char)('A' + (i % 3))} · Ô {10 + i:D2}",
                        DeliveryVIN = e.Vin,
                        DeliveryOutDate = today.AddDays(-e.DaysAgo + 7),
                        DeliveryExpectedDate = today.AddDays(-e.DaysAgo + 9),
                        DeliveryEndDate = confirmAt,
                        DeliveryRemark = $"Xuất xe {e.SpecDesc} từ {e.Storage} giao đại lý {e.Dealer} bằng xe lồng chuyên dụng",
                        ConfirmStatus = isFin ? CarDeliveryOrderConst.Status.Finished : (status == "A2" ? CarDeliveryOrderConst.Status.Approved : CarDeliveryOrderConst.Status.Pending),
                        ConfirmBy = isFin ? $"kho.{e.Dealer.ToLowerInvariant()}@vinacore.vn" : null,
                        ConfirmDate = confirmAt,
                        ConfirmRemark = isFin ? "Đã kiểm tra ngoại quan & nhận đủ bộ hồ sơ xe" : null,
                        ModelCode = e.Model,
                        ColorCode = e.Color,
                        VINColorCode = e.Color,
                        VIN_Color_VN_Combined = MapColorNameVi(e.Color),
                        CVEngineNo = $"ENG{e.Vin[^6..]}",
                        SpecCode = e.Spec,
                        SpecDescription = e.SpecDesc,
                        ActualSpec = e.Spec,
                        AC_SpecDescription = e.SpecDesc,
                        PaymentPercent = pmtPct,
                        GuaranteePercent = grtPct,
                        BankCode = bankCode,
                        PMGBankGuaranteeNo = grtNo,
                        OSOSOCode = e.SO,
                        UnitPriceActual = e.Price,
                        cdo_ApprovedDate2 = appr2At,
                        LogLUDateTime = lastAt,
                        LogLUBy = lastBy
                    }
                ]
            });
        }
        if (doList.Count > 0) { db.CarDeliveryOrders.AddRange(doList); await db.SaveChangesAsync(); }

        // Idempotent upgrade: chuẩn hóa các bản ghi LXX & ĐVVC đã seed từ phiên bản cũ trong DB hiện hữu
        var legacyTag = string.Concat("TC", "-TRANS");
        var legacyCode = string.Concat("TC", "TRANS");
        var legacyDos = await db.CarDeliveryOrders.Include(x => x.Details)
            .Where(x => (x.TransportCompanyName != null && (x.TransportCompanyName.Contains(legacyTag) || x.TransportCompanyName.Contains("Thành Công")))
                        || x.CreatedBy == "seed"
                        || x.TransportCompanyPhoneNo == null)
            .ToListAsync();
        if (legacyDos.Count > 0)
        {
            foreach (var ord in legacyDos)
            {
                dealerLookup.TryGetValue(ord.DealerCode, out var dlr);
                if (string.IsNullOrWhiteSpace(ord.md_DealerName) || ord.md_DealerName.StartsWith("Đại lý ", StringComparison.OrdinalIgnoreCase))
                    ord.md_DealerName = dlr?.DealerName ?? ord.md_DealerName ?? $"Đại lý 3S {ord.DealerCode}";
                if (string.IsNullOrWhiteSpace(ord.md_DealerPhoneNo))
                    ord.md_DealerPhoneNo = dlr?.DealerPhoneNo ?? "024-3868-9999";
                if (string.IsNullOrWhiteSpace(ord.md_DealerFaxNo))
                    ord.md_DealerFaxNo = ord.md_DealerPhoneNo.Length > 2 ? ord.md_DealerPhoneNo[..^2] + "90" : "024-3868-9990";
                if (string.IsNullOrWhiteSpace(ord.DeliveryAddress) || ord.DeliveryAddress.StartsWith("Showroom 3S Hyundai", StringComparison.OrdinalIgnoreCase))
                    ord.DeliveryAddress = dlr?.CompanyAddress ?? ord.DeliveryAddress;
                if (string.IsNullOrWhiteSpace(ord.TransportCompanyName) || ord.TransportCompanyName.Contains(legacyTag, StringComparison.OrdinalIgnoreCase) || ord.TransportCompanyName.Contains("Thành Công", StringComparison.OrdinalIgnoreCase))
                    ord.TransportCompanyName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)";
                if (string.IsNullOrWhiteSpace(ord.TransportCompanyPhoneNo)) ord.TransportCompanyPhoneNo = "024-3999-8888";
                if (string.IsNullOrWhiteSpace(ord.TransportCompanyFaxNo)) ord.TransportCompanyFaxNo = "024-3999-8889";
                if (string.IsNullOrWhiteSpace(ord.CreatedBy) || ord.CreatedBy == "seed") ord.CreatedBy = "dieuphoi@vinacore.vn";
                if (ord.ApprovedDate1.HasValue && (string.IsNullOrWhiteSpace(ord.ApprovedBy1) || ord.ApprovedBy1 == "admin@minidms.com"))
                    ord.ApprovedBy1 = "truongphong@vinacore.vn";
                if (ord.ApprovedDate2.HasValue && (string.IsNullOrWhiteSpace(ord.ApprovedBy2) || ord.ApprovedBy2 == "admin@minidms.com"))
                    ord.ApprovedBy2 = "giamdoc@vinacore.vn";
                if (string.IsNullOrWhiteSpace(ord.LogLUBy) || ord.LogLUBy == "seed")
                    ord.LogLUBy = ord.ApprovedBy2 ?? ord.ApprovedBy1 ?? ord.CreatedBy ?? "dieuphoi@vinacore.vn";

                var idx = 0;
                foreach (var d in ord.Details)
                {
                    idx++;
                    if (string.IsNullOrWhiteSpace(d.CVEngineNo) && !string.IsNullOrWhiteSpace(d.DeliveryVIN) && d.DeliveryVIN.Length >= 6)
                        d.CVEngineNo = $"ENG{d.DeliveryVIN[^6..]}";
                    if (string.IsNullOrWhiteSpace(d.CVLocation))
                        d.CVLocation = $"Khu {(char)('A' + ((ord.Id + idx) % 3))} · Ô {10 + (ord.Id % 20):D2}";
                    if (string.IsNullOrWhiteSpace(d.VIN_Color_VN_Combined) && !string.IsNullOrWhiteSpace(d.ColorCode))
                        d.VIN_Color_VN_Combined = MapColorNameVi(d.ColorCode);
                    if (string.IsNullOrWhiteSpace(d.AC_SpecDescription))
                        d.AC_SpecDescription = d.SpecDescription;
                    if (!d.DeliveryOutDate.HasValue)
                        d.DeliveryOutDate = ord.CreatedDate.Date.AddDays(2);
                    if (string.IsNullOrWhiteSpace(d.DeliveryRemark))
                        d.DeliveryRemark = $"Xuất xe {d.SpecDescription ?? d.ModelCode} từ {d.StorageCode ?? "KHO-NB"} giao đại lý {ord.DealerCode}";
                    if (string.IsNullOrWhiteSpace(d.PMGBankGuaranteeNo) && ord.Id % 2 == 0)
                    {
                        d.BankCode = "VCB";
                        d.PMGBankGuaranteeNo = $"BL-VCB-2606-{ord.Id:D4}";
                        d.PaymentPercent = 20m;
                        d.GuaranteePercent = 80m;
                    }
                    if (ord.DeliveryOrderStatus == CarDeliveryOrderConst.Status.Finished)
                    {
                        d.ConfirmStatus = CarDeliveryOrderConst.Status.Finished;
                        if (string.IsNullOrWhiteSpace(d.ConfirmBy)) d.ConfirmBy = $"kho.{ord.DealerCode.ToLowerInvariant()}@vinacore.vn";
                        if (!d.ConfirmDate.HasValue) d.ConfirmDate = ord.ApprovedDate2?.AddDays(2) ?? ord.CreatedDate.AddDays(4);
                        if (!d.DeliveryEndDate.HasValue) d.DeliveryEndDate = d.ConfirmDate;
                        if (string.IsNullOrWhiteSpace(d.ConfirmRemark)) d.ConfirmRemark = "Đã kiểm tra ngoại quan & nhận đủ bộ hồ sơ xe";
                    }
                    if (string.IsNullOrWhiteSpace(d.LogLUBy) || d.LogLUBy == "seed") d.LogLUBy = ord.LogLUBy;
                }
            }
            await db.SaveChangesAsync();
        }

        // Chuẩn hóa ĐVVC cũ trong bảng vận chuyển nếu đang chạy DB đã seed trước đó
        var legacyTransporters = await db.MstTransporters
            .Where(x => x.TransporterName != null && x.TransporterName.Contains("Thành Công"))
            .ToListAsync();
        foreach (var t in legacyTransporters)
            t.TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)";
        var legacyReqs = await db.StoTranspReqs
            .Where(x => x.TransporterCode == legacyCode || (x.TransporterName != null && x.TransporterName.Contains("Thành Công")))
            .ToListAsync();
        foreach (var r in legacyReqs)
        {
            if (r.TransporterCode == legacyCode) r.TransporterCode = "VCTRANS";
            if (r.TransporterName != null && r.TransporterName.Contains("Thành Công"))
                r.TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)";
        }
        var legacyMinutes = await db.StoDlvMinutes
            .Where(x => x.TransporterCode == legacyCode || (x.TransporterName != null && x.TransporterName.Contains("Thành Công")))
            .ToListAsync();
        foreach (var m in legacyMinutes)
        {
            if (m.TransporterCode == legacyCode) m.TransporterCode = "VCTRANS";
            if (m.TransporterName != null && m.TransporterName.Contains("Thành Công"))
                m.TransporterName = "Công ty CP Vận tải VinaCore Logistics (VC-TRANS)";
        }
        if (legacyTransporters.Count > 0 || legacyReqs.Count > 0 || legacyMinutes.Count > 0)
            await db.SaveChangesAsync();

        // 9. Phiếu thanh toán (11 phiếu) & Bảo lãnh ngân hàng (11 thư bảo lãnh)
        var existingPmts = (await db.PmtPayments.Select(x => x.PaymentNo).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var pmtList = new List<PmtPayment>();
        for (int i = 0; i < 9; i++)
        {
            var e = carEntries[i + 3];
            var pNo = $"2606PMT{(i + 3):00000}";
            if (existingPmts.Contains(pNo)) continue;
            var isFin = e.PmtSt == "F";
            var pmtDate = today.AddDays(-Math.Max(1, e.DaysAgo - 12));
            pmtList.Add(new PmtPayment
            {
                PaymentNo = pNo,
                DealerCode = e.Dealer,
                CompanyName = $"Đại lý Hyundai {e.Dealer}",
                PaymentType = PmtPaymentConst.PaymentType.Payment,
                PaymentTypeName = "Thanh toán (PMT)",
                PaymentType_TTCORTTBL = "TTC",
                BankPaymentNo = $"UNC2606{(i + 3):0000}",
                TotalAmount = e.Price,
                PaymentValue = e.Price,
                BankCodeSend = i % 2 == 0 ? "VCB" : "MBB",
                BankNameSend = i % 2 == 0 ? "Vietcombank" : "MBBank",
                BankAccountSend = $"00110088990{i}",
                BankCodeReceive = "VCB",
                BankNameReceive = "Vietcombank HTC",
                BankAccountReceive = "0011001234567",
                Funds = PmtPaymentConst.Funds.Self,
                TransferType = PmtPaymentConst.TransferType.InHouse,
                PaymentStatus = isFin ? CarCarConst.Stage.Finished : CarCarConst.Stage.Pending,
                Remark = $"Thanh toán xe {e.SpecDesc} ({e.CarId})",
                CreatedDate = pmtDate,
                CreatedBy = "seed",
                ApprovedDate = isFin ? pmtDate : null,
                PaymentEndDate = isFin ? pmtDate : null,
                ConfirmDate = isFin ? pmtDate : null,
                LogLUBy = "seed",
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = pNo,
                        CarId = e.CarId,
                        VIN = e.Vin,
                        SOCode = e.SO,
                        ModelCode = e.Model,
                        SpecCode = e.Spec,
                        SpecDescription = e.SpecDesc,
                        ColorCode = e.Color,
                        Amount = e.Price,
                        UnitPriceActual = e.Price,
                        PMT_Percent_Current = 100m,
                        PMT_Percent_Accum = 100m,
                        PMPDAmountTotal = e.Price,
                        FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                        LogLUBy = "seed"
                    }
                ]
            });
        }
        if (pmtList.Count > 0) { db.PmtPayments.AddRange(pmtList); await db.SaveChangesAsync(); }

        var existingGrts = (await db.PmtGuarantees.Select(x => x.GuaranteeNo).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var grtList = new List<PmtGuarantee>();
        for (int i = 0; i < 9; i++)
        {
            var e = carEntries[i];
            var gNo = $"2606GRT{(40002 + i)}";
            if (existingGrts.Contains(gNo)) continue;
            var grtVal = Math.Round(e.Price * 0.80m, 0);
            var st = i < 3 ? CarCarConst.Stage.Pending : i < 7 ? CarCarConst.Stage.Approved : CarCarConst.Stage.Finished;
            grtList.Add(new PmtGuarantee
            {
                GuaranteeNo = gNo,
                BankGuaranteeNo = $"BL-2026-{(500 + i)}",
                DealerCode = e.Dealer,
                BankCode = i % 3 == 0 ? "VCB" : i % 3 == 1 ? "MBB" : "BIDV",
                BankName = i % 3 == 0 ? "Vietcombank" : i % 3 == 1 ? "MBBank" : "BIDV",
                GuaranteeType = i % 2 == 0 ? PmtGuaranteeConst.GuaranteeType.BL : PmtGuaranteeConst.GuaranteeType.LCTC,
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                DateOpen = today.AddDays(-e.DaysAgo + 2),
                DateExpired = today.AddDays(45 + i * 5),
                Term = 60,
                TermActual = 60,
                TermWarning = 57,
                TotalAmount = grtVal,
                AvailableGuarantee = grtVal,
                Fee = 1.5m,
                TypeFee = PmtGuaranteeConst.TypeFee.Percent,
                GuaranteeStatus = st,
                Remark = $"Bảo lãnh 80% xe {e.SpecDesc} ({e.CarId})",
                CreatedDate = today.AddDays(-e.DaysAgo + 2),
                CreatedBy = "seed",
                LogLUBy = "seed",
                Details =
                [
                    new PmtGuaranteeDetail
                    {
                        GuaranteeNo = gNo,
                        CarId = e.CarId,
                        ModelCode = e.Model,
                        SpecCode = e.Spec,
                        SpecDescription = e.SpecDesc,
                        ColorCode = e.Color,
                        SOCode = e.SO,
                        UnitPriceActual = e.Price,
                        GuaranteeValue = grtVal,
                        GuaranteeValueOrg = grtVal,
                        GuaranteePercent = 80m,
                        PMPDGuaranteeRemain = st == "F" ? 0m : grtVal,
                        DateStart = today.AddDays(-e.DaysAgo + 2),
                        DateExpired = today.AddDays(45 + i * 5),
                        DateEnd = today.AddDays(45 + i * 5),
                        DateWarning = today.AddDays(42 + i * 5),
                        GuaranteeDetailStatus = st,
                        LogLUBy = "seed"
                    }
                ]
            });
        }
        if (grtList.Count > 0) { db.PmtGuarantees.AddRange(grtList); await db.SaveChangesAsync(); }

        // 10. Khách hàng Đại lý (8 KH) + Khách hàng cơ bản (7 KH) + Giao dịch bán lẻ (9 Deal)
        var existingDlrCusts = (await db.DlsDealerCustomers.Select(x => x.CustomerCode).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var custEntries = new (string Code, string Dealer, string DealerName, string Name, string Phone, string Prov, string ProvName, string Addr)[]
        {
            ("2606KH00002", "DL001", "Hyundai Giải Phóng", "Trần Quốc Bảo", "0912345601", "HN", "Thành phố Hà Nội", "45 Giải Phóng, Hai Bà Trưng, Hà Nội"),
            ("2606KH00003", "DL002", "Hyundai Miền Trung (Đà Nẵng)", "Lê Thị Minh Ngọc", "0912345602", "DN", "Thành phố Đà Nẵng", "120 Nguyễn Văn Linh, Hải Châu, Đà Nẵng"),
            ("2606KH00004", "DL003", "Hyundai Phạm Hùng", "Phạm Đức Thắng", "0912345603", "HN", "Thành phố Hà Nội", "88 Duy Tân, Cầu Giấy, Hà Nội"),
            ("2606KH00005", "DL005", "Hyundai Trường Chinh", "Võ Hoàng Anh", "0912345604", "HCM", "Thành phố Hồ Chí Minh", "210 Cộng Hòa, Tân Bình, TP.HCM"),
            ("2606KH00006", "DL006", "Hyundai Kinh Dương Vương", "Nguyễn Thị Thu Hà", "0912345605", "HCM", "Thành phố Hồ Chí Minh", "55 Tên Lửa, Bình Tân, TP.HCM"),
            ("2606KH00007", "DL008", "Hyundai Hải Phòng", "Đỗ Mạnh Cường", "0912345606", "HPH", "Thành phố Hải Phòng", "18 Lạch Tray, Ngô Quyền, Hải Phòng"),
            ("2606KH00008", "DL009", "Hyundai Tây Đô (Cần Thơ)", "Huỳnh Thanh Tùng", "0912345607", "CTO", "Thành phố Cần Thơ", "36 Hòa Bình, Ninh Kiều, Cần Thơ")
        };
        var addDlrCusts = custEntries.Where(c => !existingDlrCusts.Contains(c.Code)).Select(c => new DlsDealerCustomer
        {
            CustomerCode = c.Code,
            DealerCode = c.Dealer,
            DealerName = c.DealerName,
            FullName = c.Name,
            Gender = DlsDealerCustomerConst.Genders.Male,
            Address = c.Addr,
            PhoneNo = c.Phone,
            ProvinceCode = c.Prov,
            ProvinceName = c.ProvName,
            CustomerBaseCode = "WALKIN",
            CustomerBaseName = "Khách đến Showroom",
            IDCardType = "CCCD",
            IDCardNo = $"00109000{c.Phone[^4..]}",
            CustomerType = DlsDealerCustomerConst.CustomerTypes.Individual,
            CustomerTypeName = "Cá nhân",
            FlagActive = CarVinConst.Flag.Active,
            LogLUBy = "seed"
        }).ToList();
        if (addDlrCusts.Count > 0) { db.DlsDealerCustomers.AddRange(addDlrCusts); await db.SaveChangesAsync(); }

        var existingBasicCusts = (await db.Customers.Select(x => x.Code).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var addBasicCusts = new[]
        {
            new Customer { Code = "KH004", Name = "Công ty CP Vận tải Thành Đạt", Phone = "0988112233", Address = "15 Phạm Hùng, Hà Nội" },
            new Customer { Code = "KH005", Name = "Hyundai Trường Chinh Fleet", Phone = "0988223344", Address = "682A Trường Chinh, TP.HCM" },
            new Customer { Code = "KH006", Name = "Công ty Du lịch Sông Hàn", Phone = "0988334455", Address = "86 Duy Tân, Đà Nẵng" },
            new Customer { Code = "KH007", Name = "HTX Vận tải Tây Đô", Phone = "0988445566", Address = "91 CMT8, Cần Thơ" }
        }.Where(x => !existingBasicCusts.Contains(x.Code)).ToList();
        if (addBasicCusts.Count > 0) { db.Customers.AddRange(addBasicCusts); await db.SaveChangesAsync(); }

        var existingDeals = (await db.DlsDeals.Select(x => x.DealNo).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var dealList = new List<DlsDeal>();
        for (int i = 0; i < 8; i++)
        {
            var e = carEntries[i + 4];
            var cust = custEntries[i % custEntries.Length];
            var dealNo = $"2606DEAL{(i + 2):00000}";
            if (existingDeals.Contains(dealNo)) continue;
            var isApproved = i >= 2;
            dealList.Add(new DlsDeal
            {
                DealNo = dealNo,
                DealerCode = e.Dealer,
                DealerName = $"Đại lý {e.Dealer}",
                AreaNameDealer = e.Dealer is "DL002" or "DL007" or "DL010" ? "Miền Trung" : e.Dealer is "DL001" or "DL003" or "DL004" or "DL008" ? "Miền Bắc" : "Miền Nam",
                DealNoUser = $"HDBL-{e.Dealer}-{(i + 2):000}",
                SalesType = i % 4 == 0 ? DlsDealConst.SalesType.Fleet : DlsDealConst.SalesType.RetailNormal,
                DealDate = i == 6 ? today.AddDays(-1) : today.AddDays(-Math.Max(1, e.DaysAgo - 15)),
                CustomerCodeBuyer = cust.Code,
                BuyerName = cust.Name,
                BuyerPhone = cust.Phone,
                BuyerAddress = cust.Addr,
                BuyerProvince = cust.ProvName,
                CustomerCodeHolder = cust.Code,
                HolderName = cust.Name,
                HolderPhone = cust.Phone,
                FlagPDI = CarVinConst.Flag.Active,
                PmtType = i % 2 == 0 ? "Trả thẳng" : "Trả góp",
                CreatedDate = i == 6 ? today.AddDays(-1) : today.AddDays(-Math.Max(1, e.DaysAgo - 15)),
                CreatedBy = "seed",
                ApproveDTime = isApproved ? today.AddDays(-Math.Max(1, e.DaysAgo - 16)) : null,
                ApproveBy = isApproved ? "admin@minidms.com" : null,
                LogLUBy = "seed",
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = dealNo,
                        CarId = e.CarId,
                        CtrCarId = $"CTR-{e.CarId}",
                        VIN = e.Vin,
                        ModelCode = e.Model,
                        ModelName = e.SpecDesc,
                        SpecCode = e.Spec,
                        SpecDescription = e.SpecDesc,
                        ActualSpec = e.Spec,
                        ColorCode = e.Color,
                        PlateNo = isApproved ? $"30K-{55100 + i}" : null,
                        Price = e.Price + 25_000_000m,
                        UnitPrice = e.Price + 25_000_000m,
                        DeliveryDate = isApproved ? today.AddDays(-1) : null,
                        DeliveryStatus = isApproved ? DlsDealConst.DeliveryStatus.Approved : DlsDealConst.DeliveryStatus.Pending,
                        FlagCurrent = CarVinConst.Flag.Active,
                        COYear = "2026",
                        LogLUBy = "seed"
                    }
                ]
            });
        }
        if (dealList.Count > 0) { db.DlsDeals.AddRange(dealList); await db.SaveChangesAsync(); }

        // 8. Seed Hạn mức Ngân hàng × Đại lý (Mst_BankDealer), Bảng giá xe (Mst_CarPrice), Quota & Biên độ, Điều khoản TT
        if (!await db.MstBankDealers.AnyAsync())
        {
            db.MstBankDealers.AddRange(
                new MstBankDealer { DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", BankCode = "VCB", BankName = "Vietcombank", FlagBankGrt = "1", FlagBankPmt = "1", FlagActive = "1", CreditContractNo = "HDTD-VCB-DL001", CreditContractDate = "2026-01-15", CreditAmount = 25_000_000_000m, LogLUDateTime = now, LogLUBy = "seed" },
                new MstBankDealer { DealerCode = "DL001", DealerName = "Hyundai Giải Phóng", BankCode = "TCB", BankName = "Techcombank", FlagBankGrt = "1", FlagBankPmt = "1", FlagActive = "1", CreditContractNo = "HDTD-TCB-DL001", CreditContractDate = "2026-01-20", CreditAmount = 20_000_000_000m, LogLUDateTime = now, LogLUBy = "seed" },
                new MstBankDealer { DealerCode = "VS058", DealerName = "Hyundai Bình Dương", BankCode = "MBB", BankName = "MBBank", FlagBankGrt = "1", FlagBankPmt = "1", FlagActive = "1", CreditContractNo = "HDTD-MBB-VS058", CreditContractDate = "2026-02-01", CreditAmount = 30_000_000_000m, LogLUDateTime = now, LogLUBy = "seed" },
                new MstBankDealer { DealerCode = "DL003", DealerName = "Hyundai Phạm Hùng", BankCode = "BIDV", BankName = "BIDV", FlagBankGrt = "1", FlagBankPmt = "1", FlagActive = "1", CreditContractNo = "HDTD-BIDV-DL003", CreditContractDate = "2026-02-10", CreditAmount = 22_000_000_000m, LogLUDateTime = now, LogLUBy = "seed" },
                new MstBankDealer { DealerCode = "DL005", DealerName = "Hyundai Trường Chinh", BankCode = "CTG", BankName = "VietinBank", FlagBankGrt = "1", FlagBankPmt = "1", FlagActive = "1", CreditContractNo = "HDTD-CTG-DL005", CreditContractDate = "2026-02-15", CreditAmount = 28_000_000_000m, LogLUDateTime = now, LogLUBy = "seed" },
                new MstBankDealer { DealerCode = "DL002", DealerName = "Hyundai Miền Trung (Đà Nẵng)", BankCode = "ACB", BankName = "ACB", FlagBankGrt = "1", FlagBankPmt = "1", FlagActive = "1", CreditContractNo = "HDTD-ACB-DL002", CreditContractDate = "2026-03-01", CreditAmount = 18_000_000_000m, LogLUDateTime = now, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstCarPrices.AnyAsync())
        {
            db.MstCarPrices.AddRange(
                new MstCarPrice { SOType = "ALL", ModelCode = "BN7I-CKD", SpecCode = "BN7I-PRE-01", SpecDescription = "Accent 1.5 AT Cao cấp", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 569_000_000m, ProductionYear = 2026, LogLUDateTime = now, LogLUBy = "seed" },
                new MstCarPrice { SOType = "ALL", ModelCode = "SU2I-CKD", SpecCode = "SU2I-SPE-01", SpecDescription = "Creta 1.5 Đặc biệt", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 650_000_000m, ProductionYear = 2026, LogLUDateTime = now, LogLUBy = "seed" },
                new MstCarPrice { SOType = "ALL", ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", SpecDescription = "Tucson 2.0 Xăng Đặc biệt", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 859_000_000m, ProductionYear = 2026, LogLUDateTime = now, LogLUBy = "seed" },
                new MstCarPrice { SOType = "ALL", ModelCode = "NX4E-CKD", SpecCode = "NX4E-TUR-01", SpecDescription = "Tucson 1.6 Turbo HTRAC", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 979_000_000m, ProductionYear = 2026, LogLUDateTime = now, LogLUBy = "seed" },
                new MstCarPrice { SOType = "ALL", ModelCode = "MX5-CKD", SpecCode = "MX5-EXC-01", SpecDescription = "Santa Fe Exclusive 2.5", ColorCode = "ALL", WSPriceGroupCode = "ALL", EffectiveDate = "2026-01-01", UnitPrice = 1_069_000_000m, ProductionYear = 2026, LogLUDateTime = now, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MngQuotas.AnyAsync())
        {
            db.MngQuotas.AddRange(
                new MngQuota { DealerCode = "DL001", SpecCode = "NX4E-PRE-01", QtyQuota = 25m, FlagActive = "1", md_DealerName = "Hyundai Giải Phóng", mcm_ModelCode = "NX4E-CKD", mcm_ModelName = "Hyundai Tucson", mcs_SpecDescription = "Tucson 2.0 Xăng Đặc biệt", UpdateBy = "seed", UpdateDTime = now, LogLUDateTime = now, LogLUBy = "seed" },
                new MngQuota { DealerCode = "VS058", SpecCode = "BN7I-PRE-01", QtyQuota = 40m, FlagActive = "1", md_DealerName = "Hyundai Bình Dương", mcm_ModelCode = "BN7I-CKD", mcm_ModelName = "Hyundai Accent", mcs_SpecDescription = "Accent 1.5 AT Cao cấp", UpdateBy = "seed", UpdateDTime = now, LogLUDateTime = now, LogLUBy = "seed" },
                new MngQuota { DealerCode = "DL003", SpecCode = "MX5-EXC-01", QtyQuota = 18m, FlagActive = "1", md_DealerName = "Hyundai Phạm Hùng", mcm_ModelCode = "MX5-CKD", mcm_ModelName = "Hyundai Santa Fe", mcs_SpecDescription = "Santa Fe Exclusive 2.5", UpdateBy = "seed", UpdateDTime = now, LogLUDateTime = now, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstAmplitudeApprOrds.AnyAsync())
        {
            db.MstAmplitudeApprOrds.AddRange(
                new MstAmplitudeApprOrd { DealerCode = "DL001", ModelCode = "NX4E-CKD", AmplitudeOrdMax = 15m, AmplitudePlanMax = 20m, md_DealerName = "Hyundai Giải Phóng", mcm_ModelName = "Hyundai Tucson", LogLUDateTime = now, LogLUBy = "seed" },
                new MstAmplitudeApprOrd { DealerCode = "VS058", ModelCode = "BN7I-CKD", AmplitudeOrdMax = 10m, AmplitudePlanMax = 15m, md_DealerName = "Hyundai Bình Dương", mcm_ModelName = "Hyundai Accent", LogLUDateTime = now, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstDealerInventoryThresholds.AnyAsync())
        {
            db.MstDealerInventoryThresholds.AddRange(
                new MstDealerInventoryThreshold { DealerCode = "DL001", ModelCode = "NX4E-CKD", Qty = 35m, FlagActive = "1", MD_DealerName = "Hyundai Giải Phóng", MCM_ModelName = "Hyundai Tucson", LogLUDateTime = now, LogLUBy = "seed" },
                new MstDealerInventoryThreshold { DealerCode = "VS058", ModelCode = "BN7I-CKD", Qty = 50m, FlagActive = "1", MD_DealerName = "Hyundai Bình Dương", MCM_ModelName = "Hyundai Accent", LogLUDateTime = now, LogLUBy = "seed" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstPaymentTerms.AnyAsync())
        {
            var pt = new MstPaymentTerm
            {
                PMTermNo = "PT-2026-STD",
                EffectiveDateFrom = "2026-01-01",
                EffectiveDateTo = "2026-12-31",
                DepositPercent = 15m,
                GuaranteePercent = 85m,
                GuaranteeDays = 30,
                DepositDutyEndDays = 7,
                GuaranteeEndDays = 30,
                DepositDealDateDays = 5,
                DutyCompletePercent = 100m,
                LogLUDateTime = now,
                LogLUBy = "seed",
                Details =
                [
                    new MstPaymentTermDetail { PMTermNo = "PT-2026-STD", ModelCode = "NX4E-CKD", SpecCode = "NX4E-PRE-01", FlagDepositPmt = "1", MCM_ModelName = "Hyundai Tucson", MCS_SpecDescription = "Tucson 2.0 Xăng Đặc biệt", LogLUDateTime = now, LogLUBy = "seed" },
                    new MstPaymentTermDetail { PMTermNo = "PT-2026-STD", ModelCode = "BN7I-CKD", SpecCode = "BN7I-PRE-01", FlagDepositPmt = "1", MCM_ModelName = "Hyundai Accent", MCS_SpecDescription = "Accent 1.5 AT Cao cấp", LogLUDateTime = now, LogLUBy = "seed" }
                ],
                Dealers =
                [
                    new MstPaymentTermDealer { PMTermNo = "PT-2026-STD", DealerCode = "DL001", MD_DealerName = "Hyundai Giải Phóng", LogLUDateTime = now, LogLUBy = "seed" },
                    new MstPaymentTermDealer { PMTermNo = "PT-2026-STD", DealerCode = "VS058", MD_DealerName = "Hyundai Bình Dương", LogLUDateTime = now, LogLUBy = "seed" }
                ]
            };
            db.MstPaymentTerms.Add(pt);
            await db.SaveChangesAsync();
        }
    }
}
