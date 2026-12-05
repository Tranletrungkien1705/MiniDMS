using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 17 Turbo-A (27 controller danh mục Mst*):
/// Phủ 27/27: Create + Get + Search LIKE (escape %/_) + Partial PUT anti-wipe + Delete + Negative 400/404/409.
/// </summary>
public class Wave17Tests
{
    private static (SqliteConnection Conn, AppDbContext Db) NewEnv()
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
        db.SaveChanges();
        return (conn, db);
    }

    // 1..5: MstCustomerBase, MstCustomerType, MstDealer, MstDealerInventoryThreshold, MstDealerSale
    [Fact]
    public async Task Group1_Customer_Dealer_Threshold_DealerSale_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var cbSvc = new MstCustomerBaseService(db);
        var ctSvc = new MstCustomerTypeService(db);
        var dlSvc = new MstDealerService(db);
        var thSvc = new MstDealerInventoryThresholdService(db);
        var dsSvc = new MstDealerSaleService(db);

        // 1. MstCustomerBase
        await Assert.ThrowsAsync<CarDomainException>(() => cbSvc.CreateAsync(new MstCustomerBaseCreateReq { CustomerBaseCode = "", CustomerBaseName = "X" }, "u1"));
        var cb1 = await cbSvc.CreateAsync(new MstCustomerBaseCreateReq { CustomerBaseCode = "CB%1", CustomerBaseName = "Cá nhân" }, "u1");
        await cbSvc.CreateAsync(new MstCustomerBaseCreateReq { CustomerBaseCode = "CBX1", CustomerBaseName = "Khác" }, "u1");
        Assert.Single((await cbSvc.SearchAsync(new MstCustomerBaseFilter { KeyWord = "CB%1" })).Items);
        Assert.Equal(cb1.Id, (await cbSvc.GetByCodeAsync("CB%1"))!.Id);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => cbSvc.CreateAsync(new MstCustomerBaseCreateReq { CustomerBaseCode = "CB%1", CustomerBaseName = "Dup" }, "u1"))).StatusCode);
        var cbUpd = await cbSvc.UpdateAsync("CB%1", new MstCustomerBaseUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Cá nhân", cbUpd.CustomerBaseName);
        Assert.Equal("0", cbUpd.FlagActive);
        await cbSvc.DeleteAsync("CB%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => cbSvc.DeleteAsync("CB%1"))).StatusCode);

        // 2. MstCustomerType
        await Assert.ThrowsAsync<CarDomainException>(() => ctSvc.CreateAsync(new MstCustomerTypeCreateReq { CustomerType = "", CustomerTypeName = "X" }, "u1"));
        await ctSvc.CreateAsync(new MstCustomerTypeCreateReq { CustomerType = "CT_1", CustomerTypeName = "Doanh nghiệp", Remark = "VIP" }, "u1");
        await ctSvc.CreateAsync(new MstCustomerTypeCreateReq { CustomerType = "CTX1", CustomerTypeName = "Cá nhân" }, "u1");
        Assert.Single((await ctSvc.SearchAsync(new MstCustomerTypeFilter { KeyWord = "CT_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ctSvc.CreateAsync(new MstCustomerTypeCreateReq { CustomerType = "CT_1", CustomerTypeName = "Dup" }, "u1"))).StatusCode);
        var ctUpd = await ctSvc.UpdateAsync("CT_1", new MstCustomerTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("VIP", ctUpd.Remark);
        await ctSvc.DeleteAsync("CT_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ctSvc.DeleteAsync("CT_1"))).StatusCode);

        // 3. MstDealer (47 fields + flags + DealerType/ProvinceCode required + auto BUCode/BUPattern + DealerCode LIKE)
        await Assert.ThrowsAsync<CarDomainException>(() => dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "", DealerName = "X", DealerType = "3S", ProvinceCode = "HN" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "DL1", DealerName = "X", DealerType = "", ProvinceCode = "HN" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "DL1", DealerName = "X", DealerType = "3S", ProvinceCode = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "DL1", DealerName = "X", DealerType = "3S", ProvinceCode = "HN", FlagAutoLXX = "9" }, "u1"));
        var dl1 = await dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "DL%1", DealerName = "Hyundai GP", DealerType = "3S", ProvinceCode = "HN", TaxCode = "010123", FlagAutoLXX = "1", DealerAddress01 = "Ngọc Hồi" }, "u1");
        Assert.Equal("HTC.DL%1", dl1.BUCode);
        Assert.Equal("HTC.DL%1%", dl1.BUPattern);
        await dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "DLX1", DealerName = "Hyundai X", DealerType = "3S", ProvinceCode = "HCM" }, "u1");
        Assert.Single((await dlSvc.SearchAsync(new MstDealerFilter { KeyWord = "DL%1", FlagAutoLXX = "1" })).Items);
        Assert.Single((await dlSvc.SearchAsync(new MstDealerFilter { DealerCode = "DL%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dlSvc.CreateAsync(new MstDealerCreateReq { DealerCode = "DL%1", DealerName = "Dup", DealerType = "3S", ProvinceCode = "HN" }, "u1"))).StatusCode);
        var dlUpd = await dlSvc.UpdateAsync("DL%1", new MstDealerUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("010123", dlUpd.TaxCode);
        Assert.Equal("Ngọc Hồi", dlUpd.DealerAddress01);
        await dlSvc.DeleteAsync("DL%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dlSvc.DeleteAsync("DL%1"))).StatusCode);

        // 4. MstDealerInventoryThreshold
        await Assert.ThrowsAsync<CarDomainException>(() => thSvc.CreateAsync(new MstDealerInventoryThresholdCreateReq { DealerCode = "D1", ModelCode = "M1", Qty = -1 }, "u1"));
        await thSvc.CreateAsync(new MstDealerInventoryThresholdCreateReq { DealerCode = "D%1", ModelCode = "M1", Qty = 12, MD_DealerName = "GP" }, "u1");
        await thSvc.CreateAsync(new MstDealerInventoryThresholdCreateReq { DealerCode = "DX1", ModelCode = "M1", Qty = 5 }, "u1");
        Assert.Single((await thSvc.SearchAsync(new MstDealerInventoryThresholdFilter { KeyWord = "D%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => thSvc.CreateAsync(new MstDealerInventoryThresholdCreateReq { DealerCode = "D%1", ModelCode = "M1", Qty = 1 }, "u1"))).StatusCode);
        var thUpd = await thSvc.UpdateAsync("D%1", "M1", new MstDealerInventoryThresholdUpdateReq { Qty = 20 }, "u2");
        Assert.Equal("GP", thUpd.MD_DealerName);
        Assert.Equal(20m, thUpd.Qty);
        await thSvc.DeleteAsync("D%1", "M1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => thSvc.DeleteAsync("D%1", "M1"))).StatusCode);

        // 5. MstDealerSale
        await Assert.ThrowsAsync<CarDomainException>(() => dsSvc.CreateAsync(new MstDealerSaleCreateReq { DealerCode = "", DealerSaleCode = "S1", DealerSaleName = "X" }, "u1"));
        await dsSvc.CreateAsync(new MstDealerSaleCreateReq { DealerCode = "D1", DealerSaleCode = "SR%1", DealerSaleName = "Showroom 1", ProvinceCode = "HN" }, "u1");
        await dsSvc.CreateAsync(new MstDealerSaleCreateReq { DealerCode = "D1", DealerSaleCode = "SRX1", DealerSaleName = "Showroom X" }, "u1");
        Assert.Single((await dsSvc.SearchAsync(new MstDealerSaleFilter { KeyWord = "SR%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dsSvc.CreateAsync(new MstDealerSaleCreateReq { DealerCode = "D1", DealerSaleCode = "SR%1", DealerSaleName = "Dup" }, "u1"))).StatusCode);
        var dsUpd = await dsSvc.UpdateAsync("D1", "SR%1", new MstDealerSaleUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("HN", dsUpd.ProvinceCode);
        await dsSvc.DeleteAsync("D1", "SR%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dsSvc.DeleteAsync("D1", "SR%1"))).StatusCode);
    }

    // 6..11: MstDealerSalesGroupType, MstDealerSalesType, MstDealerType, MstDealerZone, MstDelayTransports, MstDepartment
    [Fact]
    public async Task Group2_SalesTypes_DealerType_Zone_Delay_Dept_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var sgSvc = new MstDealerSalesGroupTypeService(db);
        var stSvc = new MstDealerSalesTypeService(db);
        var dtSvc = new MstDealerTypeService(db);
        var dzSvc = new MstDealerZoneService(db);
        var dySvc = new MstDelayTransportsService(db);
        var dpSvc = new MstDepartmentService(db);

        // 6. MstDealerSalesGroupType
        await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.CreateAsync(new MstDealerSalesGroupTypeCreateReq { SalesGroupType = "" }, "u1"));
        await sgSvc.CreateAsync(new MstDealerSalesGroupTypeCreateReq { SalesGroupType = "SG%1", SalesGroupTypeName = "Bán lẻ" }, "u1");
        await sgSvc.CreateAsync(new MstDealerSalesGroupTypeCreateReq { SalesGroupType = "SGX1", SalesGroupTypeName = "Bán lô" }, "u1");
        Assert.Single((await sgSvc.SearchAsync(new MstDealerSalesGroupTypeFilter { KeyWord = "SG%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.CreateAsync(new MstDealerSalesGroupTypeCreateReq { SalesGroupType = "SG%1", SalesGroupTypeName = "Dup" }, "u1"))).StatusCode);
        var sgUpd = await sgSvc.UpdateAsync("SG%1", new MstDealerSalesGroupTypeUpdateReq { SalesGroupTypeName = "Bán lẻ mới" }, "u2");
        Assert.Equal("Bán lẻ mới", sgUpd.SalesGroupTypeName);
        await sgSvc.DeleteAsync("SG%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.DeleteAsync("SG%1"))).StatusCode);

        // 7. MstDealerSalesType (SalesGroupType required + exists + SalesTypeNameVN non-empty on update)
        await Assert.ThrowsAsync<CarDomainException>(() => stSvc.CreateAsync(new MstDealerSalesTypeCreateReq { SalesType = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => stSvc.CreateAsync(new MstDealerSalesTypeCreateReq { SalesType = "ST_BAD", SalesGroupType = "NO_SUCH", SalesTypeName = "Bad" }, "u1"));
        await stSvc.CreateAsync(new MstDealerSalesTypeCreateReq { SalesType = "ST_1", SalesGroupType = "SGX1", SalesTypeName = "Standard", SalesTypeNameVN = "Tiêu chuẩn" }, "u1");
        await stSvc.CreateAsync(new MstDealerSalesTypeCreateReq { SalesType = "STX1", SalesGroupType = "SGX1", SalesTypeName = "Fleet" }, "u1");
        Assert.Single((await stSvc.SearchAsync(new MstDealerSalesTypeFilter { KeyWord = "ST_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => stSvc.CreateAsync(new MstDealerSalesTypeCreateReq { SalesType = "ST_1", SalesGroupType = "SGX1", SalesTypeName = "Dup" }, "u1"))).StatusCode);
        await Assert.ThrowsAsync<CarDomainException>(() => stSvc.UpdateAsync("ST_1", new MstDealerSalesTypeUpdateReq { SalesTypeNameVN = "" }, "u2"));
        var stUpd = await stSvc.UpdateAsync("ST_1", new MstDealerSalesTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Tiêu chuẩn", stUpd.SalesTypeNameVN);
        await stSvc.DeleteAsync("ST_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => stSvc.DeleteAsync("ST_1"))).StatusCode);

        // 8. MstDealerType
        await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.CreateAsync(new MstDealerTypeCreateReq { DealerType = "" }, "u1"));
        await dtSvc.CreateAsync(new MstDealerTypeCreateReq { DealerType = "3S%1", DealerTypeName = "Đại lý 3S" }, "u1");
        await dtSvc.CreateAsync(new MstDealerTypeCreateReq { DealerType = "3SX1", DealerTypeName = "Đại lý 1S" }, "u1");
        Assert.Single((await dtSvc.SearchAsync(new MstDealerTypeFilter { KeyWord = "3S%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.CreateAsync(new MstDealerTypeCreateReq { DealerType = "3S%1", DealerTypeName = "Dup" }, "u1"))).StatusCode);
        var dtUpd = await dtSvc.UpdateAsync("3S%1", new MstDealerTypeUpdateReq { DealerTypeName = "3S Plus" }, "u2");
        Assert.Equal("3S Plus", dtUpd.DealerTypeName);
        await dtSvc.DeleteAsync("3S%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.DeleteAsync("3S%1"))).StatusCode);

        // 9. MstDealerZone (1 active zone per dealer)
        await Assert.ThrowsAsync<CarDomainException>(() => dzSvc.CreateAsync(new MstDealerZoneCreateReq { DealerCode = "", ZoneCode = "Z1" }, "u1"));
        await dzSvc.CreateAsync(new MstDealerZoneCreateReq { DealerCode = "DL%1", ZoneCode = "Z1", Remark = "Bắc" }, "u1");
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dzSvc.CreateAsync(new MstDealerZoneCreateReq { DealerCode = "DL%1", ZoneCode = "Z2", FlagActive = "1" }, "u1"))).StatusCode);
        await dzSvc.CreateAsync(new MstDealerZoneCreateReq { DealerCode = "DLX1", ZoneCode = "Z1" }, "u1");
        Assert.Single((await dzSvc.SearchAsync(new MstDealerZoneFilter { KeyWord = "DL%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dzSvc.CreateAsync(new MstDealerZoneCreateReq { DealerCode = "DL%1", ZoneCode = "Z1" }, "u1"))).StatusCode);
        var dzUpd = await dzSvc.UpdateAsync("DL%1", "Z1", new MstDealerZoneUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Bắc", dzUpd.Remark);
        await dzSvc.DeleteAsync("DL%1", "Z1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dzSvc.DeleteAsync("DL%1", "Z1"))).StatusCode);

        // 10. MstDelayTransports
        await Assert.ThrowsAsync<CarDomainException>(() => dySvc.CreateAsync(new MstDelayTransportsCreateReq { StorageCode = "K1", DealerCode = "D1", DelayTransport = -1 }, "u1"));
        await dySvc.CreateAsync(new MstDelayTransportsCreateReq { StorageCode = "K%1", DealerCode = "D1", DelayTransport = 3, StorageName = "Ninh Bình" }, "u1");
        await dySvc.CreateAsync(new MstDelayTransportsCreateReq { StorageCode = "KX1", DealerCode = "D1", DelayTransport = 1 }, "u1");
        Assert.Single((await dySvc.SearchAsync(new MstDelayTransportsFilter { KeyWord = "K%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dySvc.CreateAsync(new MstDelayTransportsCreateReq { StorageCode = "K%1", DealerCode = "D1", DelayTransport = 2 }, "u1"))).StatusCode);
        var dyUpd = await dySvc.UpdateAsync("K%1", "D1", new MstDelayTransportsUpdateReq { DelayTransport = 5 }, "u2");
        Assert.Equal("Ninh Bình", dyUpd.StorageName);
        Assert.Equal(5, dyUpd.DelayTransport);
        await dySvc.DeleteAsync("K%1", "D1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dySvc.DeleteAsync("K%1", "D1"))).StatusCode);

        // 11. MstDepartment
        await Assert.ThrowsAsync<CarDomainException>(() => dpSvc.CreateAsync(new MstDepartmentCreateReq { DepartmentCode = "" }, "u1"));
        await dpSvc.CreateAsync(new MstDepartmentCreateReq { DepartmentCode = "PB_1", DepartmentName = "Kinh doanh", DepartmentDesc = "KD" }, "u1");
        await dpSvc.CreateAsync(new MstDepartmentCreateReq { DepartmentCode = "PBX1", DepartmentName = "Kế toán" }, "u1");
        Assert.Single((await dpSvc.SearchAsync(new MstDepartmentFilter { KeyWord = "PB_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dpSvc.CreateAsync(new MstDepartmentCreateReq { DepartmentCode = "PB_1", DepartmentName = "Dup" }, "u1"))).StatusCode);
        var dpUpd = await dpSvc.UpdateAsync("PB_1", new MstDepartmentUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("KD", dpUpd.DepartmentDesc);
        await dpSvc.DeleteAsync("PB_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dpSvc.DeleteAsync("PB_1"))).StatusCode);
    }

    // 12..19: MstDevicePriceSpec, MstDeviceType, MstDeviceTypeSpec, MstDiscount, MstDistrict, MstDOATCondition, MstEmailStaffWarning, MstFormBusinessSupport
    [Fact]
    public async Task Group3_Device_Discount_District_DOAT_Email_FormBiz_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var dpsSvc = new MstDevicePriceSpecService(db);
        var dtSvc = new MstDeviceTypeService(db);
        var dtsSvc = new MstDeviceTypeSpecService(db);
        var dscSvc = new MstDiscountService(db);
        var dstSvc = new MstDistrictService(db);
        var doatSvc = new MstDOATConditionService(db);
        var emSvc = new MstEmailStaffWarningService(db);
        var fbSvc = new MstFormBusinessSupportService(db);

        // 12. MstDevicePriceSpec (VAT 0..100)
        await Assert.ThrowsAsync<CarDomainException>(() => dpsSvc.CreateAsync(new MstDevicePriceSpecCreateReq { DeviceTypeCode = "G", SpecCode = "S", DeviceCode = "D", EffectiveDate = "2026-06-01", DeviceName = "N", Price = -1 }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => dpsSvc.CreateAsync(new MstDevicePriceSpecCreateReq { DeviceTypeCode = "G", SpecCode = "S", DeviceCode = "D", EffectiveDate = "2026-06-01", DeviceName = "N", Price = 100, VAT = 101 }, "u1"));
        var dps1 = await dpsSvc.CreateAsync(new MstDevicePriceSpecCreateReq { DeviceTypeCode = "GPS", SpecCode = "SP%1", DeviceCode = "D1", EffectiveDate = "2026-06-01", DeviceName = "GPS Pro", Price = 1_000_000m, VAT = 10m }, "u1");
        Assert.Equal(1_100_000m, dps1.PriceVAT);
        await dpsSvc.CreateAsync(new MstDevicePriceSpecCreateReq { DeviceTypeCode = "GPS", SpecCode = "SPX1", DeviceCode = "D1", EffectiveDate = "2026-06-01", DeviceName = "GPS Std", Price = 500_000m, VAT = 8m }, "u1");
        Assert.Single((await dpsSvc.SearchAsync(new MstDevicePriceSpecFilter { KeyWord = "SP%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dpsSvc.CreateAsync(new MstDevicePriceSpecCreateReq { DeviceTypeCode = "GPS", SpecCode = "SP%1", DeviceCode = "D1", EffectiveDate = "2026-06-01", DeviceName = "Dup" }, "u1"))).StatusCode);
        var dpsUpd = await dpsSvc.UpdateAsync("GPS", "SP%1", "D1", "2026-06-01", new MstDevicePriceSpecUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(1_100_000m, dpsUpd.PriceVAT);
        await dpsSvc.DeleteAsync("GPS", "SP%1", "D1", "2026-06-01");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dpsSvc.DeleteAsync("GPS", "SP%1", "D1", "2026-06-01"))).StatusCode);

        // 13. MstDeviceType
        await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.CreateAsync(new MstDeviceTypeCreateReq { DeviceTypeCode = "" }, "u1"));
        await dtSvc.CreateAsync(new MstDeviceTypeCreateReq { DeviceTypeCode = "DEV_1", DeviceTypeName = "Camera" }, "u1");
        await dtSvc.CreateAsync(new MstDeviceTypeCreateReq { DeviceTypeCode = "DEVX1", DeviceTypeName = "GPS" }, "u1");
        Assert.Single((await dtSvc.SearchAsync(new MstDeviceTypeFilter { KeyWord = "DEV_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.CreateAsync(new MstDeviceTypeCreateReq { DeviceTypeCode = "DEV_1", DeviceTypeName = "Dup" }, "u1"))).StatusCode);
        var dtUpd = await dtSvc.UpdateAsync("DEV_1", new MstDeviceTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Camera", dtUpd.DeviceTypeName);
        await dtSvc.DeleteAsync("DEV_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dtSvc.DeleteAsync("DEV_1"))).StatusCode);

        // 14. MstDeviceTypeSpec
        await Assert.ThrowsAsync<CarDomainException>(() => dtsSvc.CreateAsync(new MstDeviceTypeSpecCreateReq { DeviceTypeCode = "", SpecCode = "S1" }, "u1"));
        await dtsSvc.CreateAsync(new MstDeviceTypeSpecCreateReq { DeviceTypeCode = "GPS", SpecCode = "S%1", DeviceTypeName = "GPS" }, "u1");
        await dtsSvc.CreateAsync(new MstDeviceTypeSpecCreateReq { DeviceTypeCode = "GPS", SpecCode = "SX1" }, "u1");
        Assert.Single((await dtsSvc.SearchAsync(new MstDeviceTypeSpecFilter { KeyWord = "S%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dtsSvc.CreateAsync(new MstDeviceTypeSpecCreateReq { DeviceTypeCode = "GPS", SpecCode = "S%1" }, "u1"))).StatusCode);
        var dtsUpd = await dtsSvc.UpdateAsync("GPS", "S%1", new MstDeviceTypeSpecUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("GPS", dtsUpd.DeviceTypeName);
        await dtsSvc.DeleteAsync("GPS", "S%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dtsSvc.DeleteAsync("GPS", "S%1"))).StatusCode);

        // 15. MstDiscount (GetActiveAsync lọc theo ngày hiệu lực)
        await Assert.ThrowsAsync<CarDomainException>(() => dscSvc.CreateAsync(new MstDiscountCreateReq { EffectiveDate = "2026-01-01", DiscountPercent = -1 }, "u1"));
        await dscSvc.CreateAsync(new MstDiscountCreateReq { EffectiveDate = "2099%01", DiscountPercent = 1.5m, PenaltyPercent = 0.05m }, "u1");
        await dscSvc.CreateAsync(new MstDiscountCreateReq { EffectiveDate = "2099X01", DiscountPercent = 2.0m }, "u1");
        await dscSvc.CreateAsync(new MstDiscountCreateReq { EffectiveDate = "2020-01-01", EffectiveDateEnd = "2020-12-31", DiscountPercent = 0.5m }, "u1");
        await dscSvc.CreateAsync(new MstDiscountCreateReq { EffectiveDate = "2025-01-01", EffectiveDateEnd = "2099-12-31", DiscountPercent = 3.0m }, "u1");
        Assert.Single(await dscSvc.GetActiveAsync());
        Assert.Single((await dscSvc.SearchAsync(new MstDiscountFilter { KeyWord = "2099%01" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dscSvc.CreateAsync(new MstDiscountCreateReq { EffectiveDate = "2099%01" }, "u1"))).StatusCode);
        var dscUpd = await dscSvc.UpdateAsync("2099%01", new MstDiscountUpdateReq { DiscountPercent = 1.8m }, "u2");
        Assert.Equal(0.05m, dscUpd.PenaltyPercent);
        await dscSvc.DeleteAsync("2099%01");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dscSvc.DeleteAsync("2099%01"))).StatusCode);

        // 16. MstDistrict
        await Assert.ThrowsAsync<CarDomainException>(() => dstSvc.CreateAsync(new MstDistrictCreateReq { DistrictCode = "", ProvinceCode = "HN" }, "u1"));
        await dstSvc.CreateAsync(new MstDistrictCreateReq { DistrictCode = "D_1", ProvinceCode = "HN", DistrictName = "Hoàng Mai" }, "u1");
        await dstSvc.CreateAsync(new MstDistrictCreateReq { DistrictCode = "DX1", ProvinceCode = "HN", DistrictName = "Cầu Giấy" }, "u1");
        Assert.Single((await dstSvc.SearchAsync(new MstDistrictFilter { KeyWord = "D_1" })).Items);
        Assert.Equal(2, (await dstSvc.GetByProvinceCodeAsync("HN")).Count);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dstSvc.CreateAsync(new MstDistrictCreateReq { DistrictCode = "D_1", ProvinceCode = "HN", DistrictName = "Dup" }, "u1"))).StatusCode);
        var dstUpd = await dstSvc.UpdateAsync("D_1", "HN", new MstDistrictUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Hoàng Mai", dstUpd.DistrictName);
        await dstSvc.DeleteAsync("D_1", "HN");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dstSvc.DeleteAsync("D_1", "HN"))).StatusCode);

        // 17. MstDOATCondition (Tx + Details + FlagModel="1" requires detail + only 1 active)
        Assert.StartsWith("DOAT-", await doatSvc.GetSeqAsync());
        await Assert.ThrowsAsync<CarDomainException>(() => doatSvc.CreateAsync(new MstDOATConditionCreateReq { EffDateStart = "2026-06-10", EffDateEnd = "2026-06-01" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => doatSvc.CreateAsync(new MstDOATConditionCreateReq { EffDateStart = "2026-06-01", EffDateEnd = "2026-06-30", FlagPtmCoc = "1", ValFrom = 80, ValTo = 20 }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => doatSvc.CreateAsync(new MstDOATConditionCreateReq { EffDateStart = "2026-06-01", EffDateEnd = "2026-06-30", FlagModel = "1", ModelCodes = [] }, "u1"));
        var doat1 = await doatSvc.CreateAsync(new MstDOATConditionCreateReq { DOATConditionCode = "DOAT%1", EffDateStart = "2026-06-01", EffDateEnd = "2026-06-30", FlagPtmCoc = "1", ValFrom = 10, ValTo = 100, ModelCodes = ["BN7I-CKD", "CRETA"] }, "u1");
        await doatSvc.CreateAsync(new MstDOATConditionCreateReq { DOATConditionCode = "DOATX1", EffDateStart = "2026-06-01", EffDateEnd = "2026-06-30" }, "u1");
        Assert.Equal("0", (await doatSvc.GetByCodeAsync("DOAT%1"))!.FlagActive);
        Assert.Single((await doatSvc.SearchAsync(new MstDOATConditionFilter { KeyWord = "DOAT%1" })).Items);
        Assert.Equal(2, doat1.Details.Count);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => doatSvc.CreateAsync(new MstDOATConditionCreateReq { DOATConditionCode = "DOAT%1", EffDateStart = "2026-06-01", EffDateEnd = "2026-06-30" }, "u1"))).StatusCode);
        var doatUpd = await doatSvc.UpdateAsync("DOAT%1", new MstDOATConditionUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(2, doatUpd.Details.Count);
        await doatSvc.DeleteAsync("DOAT%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => doatSvc.DeleteAsync("DOAT%1"))).StatusCode);

        // 18. MstEmailStaffWarning
        await Assert.ThrowsAsync<CarDomainException>(() => emSvc.CreateAsync(new MstEmailStaffWarningCreateReq { EmailSWCode = "" }, "u1"));
        await emSvc.CreateAsync(new MstEmailStaffWarningCreateReq { EmailSWCode = "EM%1", EmailSWValue = "a@b.vn", Remark = "R1" }, "u1");
        await emSvc.CreateAsync(new MstEmailStaffWarningCreateReq { EmailSWCode = "EMX1", EmailSWValue = "x@b.vn" }, "u1");
        Assert.Single((await emSvc.SearchAsync(new MstEmailStaffWarningFilter { KeyWord = "EM%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => emSvc.CreateAsync(new MstEmailStaffWarningCreateReq { EmailSWCode = "EM%1" }, "u1"))).StatusCode);
        var emUpd = await emSvc.UpdateAsync("EM%1", new MstEmailStaffWarningUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("a@b.vn", emUpd.EmailSWValue);
        await emSvc.DeleteAsync("EM%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => emSvc.DeleteAsync("EM%1"))).StatusCode);

        // 19. MstFormBusinessSupport
        await Assert.ThrowsAsync<CarDomainException>(() => fbSvc.CreateAsync(new MstFormBusinessSupportCreateReq { FormBusinessSupportCode = "" }, "u1"));
        await fbSvc.CreateAsync(new MstFormBusinessSupportCreateReq { FormBusinessSupportCode = "FB_1", FormBusinessSupportName = "Trả góp" }, "u1");
        await fbSvc.CreateAsync(new MstFormBusinessSupportCreateReq { FormBusinessSupportCode = "FBX1", FormBusinessSupportName = "Tiền mặt" }, "u1");
        Assert.Single((await fbSvc.SearchAsync(new MstFormBusinessSupportFilter { KeyWord = "FB_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => fbSvc.CreateAsync(new MstFormBusinessSupportCreateReq { FormBusinessSupportCode = "FB_1", FormBusinessSupportName = "Dup" }, "u1"))).StatusCode);
        var fbUpd = await fbSvc.UpdateAsync("FB_1", new MstFormBusinessSupportUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Trả góp", fbUpd.FormBusinessSupportName);
        await fbSvc.DeleteAsync("FB_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => fbSvc.DeleteAsync("FB_1"))).StatusCode);
    }

    // 20..27: MstInsuranceCompany, MstInsuranceFee, MstInsuranceType, MstInventoryCost, MstInvoiceID, MstInvoiceSetup, MstMaintainTask, MstMaintainTaskItem
    [Fact]
    public async Task Group4_Insurance_InventoryCost_Invoice_Maintain_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var icSvc = new MstInsuranceCompanyService(db);
        var ifSvc = new MstInsuranceFeeService(db);
        var itSvc = new MstInsuranceTypeService(db);
        var invSvc = new MstInventoryCostService(db);
        var iidSvc = new MstInvoiceIDService(db);
        var isSvc = new MstInvoiceSetupService(db);
        var mtSvc = new MstMaintainTaskService(db);
        var mtiSvc = new MstMaintainTaskItemService(db);

        // 20. MstInsuranceCompany
        await Assert.ThrowsAsync<CarDomainException>(() => icSvc.CreateAsync(new MstInsuranceCompanyCreateReq { InsCompanyCode = "" }, "u1"));
        await icSvc.CreateAsync(new MstInsuranceCompanyCreateReq { InsCompanyCode = "PVI%1", InsCompanyName = "PVI", BizUserType = "DN" }, "u1");
        await icSvc.CreateAsync(new MstInsuranceCompanyCreateReq { InsCompanyCode = "PVIX1", InsCompanyName = "BMI" }, "u1");
        Assert.Single((await icSvc.SearchAsync(new MstInsuranceCompanyFilter { KeyWord = "PVI%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => icSvc.CreateAsync(new MstInsuranceCompanyCreateReq { InsCompanyCode = "PVI%1", InsCompanyName = "Dup" }, "u1"))).StatusCode);
        var icUpd = await icSvc.UpdateAsync("PVI%1", new MstInsuranceCompanyUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("DN", icUpd.BizUserType);
        await icSvc.DeleteAsync("PVI%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => icSvc.DeleteAsync("PVI%1"))).StatusCode);

        // 21. MstInsuranceFee (+ chặn xóa khi đang dùng trong PmtTransportInsDetails)
        await Assert.ThrowsAsync<CarDomainException>(() => ifSvc.CreateAsync(new MstInsuranceFeeCreateReq { InsuranceContractNo = "C1", EffStartDate = "2026-06-01", InsurancePercent = -0.1m }, "u1"));
        await ifSvc.CreateAsync(new MstInsuranceFeeCreateReq { InsuranceContractNo = "HD_1", EffStartDate = "2026-06-01", InsurancePercent = 0.085m }, "u1");
        await ifSvc.CreateAsync(new MstInsuranceFeeCreateReq { InsuranceContractNo = "HDX1", EffStartDate = "2026-06-01", InsurancePercent = 0.09m }, "u1");
        Assert.Single((await ifSvc.SearchAsync(new MstInsuranceFeeFilter { KeyWord = "HD_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ifSvc.CreateAsync(new MstInsuranceFeeCreateReq { InsuranceContractNo = "HD_1", EffStartDate = "2026-06-01" }, "u1"))).StatusCode);
        var ifUpd = await ifSvc.UpdateAsync("HD_1", new MstInsuranceFeeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(0.085m, ifUpd.InsurancePercent);
        var insHdr = new PmtTransportIns { TransportInsNo = "TI-1", PmtMonth = "2026-06" };
        db.PmtTransportIns.Add(insHdr);
        await db.SaveChangesAsync();
        db.PmtTransportInsDetails.Add(new PmtTransportInsDetail { PmtTransportInsId = insHdr.Id, TransportInsNo = "TI-1", VIN = "V1", InsuranceContractNo = "HD_1" });
        await db.SaveChangesAsync();
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ifSvc.DeleteAsync("HD_1"))).StatusCode);
        db.PmtTransportInsDetails.RemoveRange(db.PmtTransportInsDetails);
        await db.SaveChangesAsync();
        await ifSvc.DeleteAsync("HD_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ifSvc.DeleteAsync("HD_1"))).StatusCode);

        // 22. MstInsuranceType (Rate 0..100 + deactivate old same InsCompanyCode/InsTypeCode)
        await Assert.ThrowsAsync<CarDomainException>(() => itSvc.CreateAsync(new MstInsuranceTypeCreateReq { InsCompanyCode = "PVI", InsTypeCode = "T1", EffectiveDate = "2026-06-01", InsTypeName = "N", Rate = -1 }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => itSvc.CreateAsync(new MstInsuranceTypeCreateReq { InsCompanyCode = "PVI", InsTypeCode = "T1", EffectiveDate = "2026-06-01", InsTypeName = "N", Rate = 101 }, "u1"));
        await itSvc.CreateAsync(new MstInsuranceTypeCreateReq { InsCompanyCode = "PVI", InsTypeCode = "T%1", EffectiveDate = "2026-06-01", InsTypeName = "Vật chất", Rate = 1.45m }, "u1");
        await itSvc.CreateAsync(new MstInsuranceTypeCreateReq { InsCompanyCode = "PVI", InsTypeCode = "T%1", EffectiveDate = "2026-07-01", InsTypeName = "Vật chất mới", Rate = 1.50m }, "u1");
        Assert.Equal("0", (await itSvc.GetByCodeAsync("PVI", "T%1", "2026-06-01"))!.FlagActive);
        await itSvc.CreateAsync(new MstInsuranceTypeCreateReq { InsCompanyCode = "PVI", InsTypeCode = "TX1", EffectiveDate = "2026-06-01", InsTypeName = "TNDS", Rate = 0.5m }, "u1");
        Assert.Equal(2, (await itSvc.SearchAsync(new MstInsuranceTypeFilter { KeyWord = "T%1" })).Items.Count);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => itSvc.CreateAsync(new MstInsuranceTypeCreateReq { InsCompanyCode = "PVI", InsTypeCode = "T%1", EffectiveDate = "2026-06-01", InsTypeName = "Dup" }, "u1"))).StatusCode);
        var itUpd = await itSvc.UpdateAsync("PVI", "T%1", "2026-06-01", new MstInsuranceTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(1.45m, itUpd.Rate);
        await itSvc.DeleteAsync("PVI", "T%1", "2026-06-01");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => itSvc.DeleteAsync("PVI", "T%1", "2026-06-01"))).StatusCode);

        // 23. MstInventoryCost (Tx + empty Models guard + duplicate ModelCode + UnitPrice < 0)
        await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateAsync(new MstInventoryCostCreateReq { CostTypeCode = "C1", StorageCode = "S1", Models = [] }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateAsync(new MstInventoryCostCreateReq { CostTypeCode = "C1", StorageCode = "S1", Models = [new() { ModelCode = "M1", UnitPrice = -1 }] }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateAsync(new MstInventoryCostCreateReq { CostTypeCode = "C1", StorageCode = "S1", Models = [new() { ModelCode = "M1", UnitPrice = 10 }, new() { ModelCode = "M1", UnitPrice = 20 }] }, "u1"));
        var inv1 = await invSvc.CreateAsync(new MstInventoryCostCreateReq { CostTypeCode = "CP%1", StorageCode = "K1", StorageName = "Ninh Bình", Models = [new() { ModelCode = "BN7I", UnitPrice = 150_000m }] }, "u1");
        await invSvc.CreateAsync(new MstInventoryCostCreateReq { CostTypeCode = "CPX1", StorageCode = "K1", Models = [new() { ModelCode = "CRETA", UnitPrice = 200_000m }] }, "u1");
        Assert.Single((await invSvc.SearchAsync(new MstInventoryCostFilter { KeyWord = "CP%1" })).Items);
        Assert.Single(inv1.Models);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateAsync(new MstInventoryCostCreateReq { CostTypeCode = "CP%1", StorageCode = "K1", Models = [new() { ModelCode = "M1" }] }, "u1"))).StatusCode);
        await Assert.ThrowsAsync<CarDomainException>(() => invSvc.UpdateAsync("CP%1", "K1", new MstInventoryCostUpdateReq { Models = [] }, "u2"));
        var invUpd = await invSvc.UpdateAsync("CP%1", "K1", new MstInventoryCostUpdateReq { FlagActive = "0" }, "u2");
        Assert.Single(invUpd.Models);
        await invSvc.DeleteAsync("CP%1", "K1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => invSvc.DeleteAsync("CP%1", "K1"))).StatusCode);

        // 24. MstInvoiceID (deactivate old same InvoiceIDType + force FlagActive="1" on new)
        await Assert.ThrowsAsync<CarDomainException>(() => iidSvc.CreateAsync(new MstInvoiceIDCreateReq { InvoiceIDCode = "1C", InvoiceIDType = "BAD" }, "u1"));
        await iidSvc.CreateAsync(new MstInvoiceIDCreateReq { InvoiceIDCode = "1C%1", InvoiceIDType = "HTC" }, "u1");
        await iidSvc.CreateAsync(new MstInvoiceIDCreateReq { InvoiceIDCode = "1C%2", InvoiceIDType = "HTC", FlagActive = "0" }, "u1");
        Assert.Equal("0", (await iidSvc.GetByCodeAsync("1C%1", "HTC"))!.FlagActive);
        Assert.Equal("1", (await iidSvc.GetByCodeAsync("1C%2", "HTC"))!.FlagActive);
        await iidSvc.CreateAsync(new MstInvoiceIDCreateReq { InvoiceIDCode = "1CX1", InvoiceIDType = "TCG" }, "u1");
        Assert.Equal(2, (await iidSvc.SearchAsync(new MstInvoiceIDFilter { KeyWord = "1C%" })).Items.Count);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => iidSvc.CreateAsync(new MstInvoiceIDCreateReq { InvoiceIDCode = "1C%1", InvoiceIDType = "HTC" }, "u1"))).StatusCode);
        var iidUpd = await iidSvc.UpdateAsync("1C%1", "HTC", new MstInvoiceIDUpdateReq { FlagActive = "1" }, "u2");
        Assert.Equal("1", iidUpd.FlagActive);
        await iidSvc.DeleteAsync("1C%1", "HTC");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => iidSvc.DeleteAsync("1C%1", "HTC"))).StatusCode);

        // 25. MstInvoiceSetup
        await Assert.ThrowsAsync<CarDomainException>(() => isSvc.CreateAsync(new MstInvoiceSetupCreateReq { ModelCode = "M1", FlagInvoiceHTMV = "9" }, "u1"));
        await isSvc.CreateAsync(new MstInvoiceSetupCreateReq { ModelCode = "MD_1", ModelName = "Accent", FlagInvoiceHTMV = "1", FlagInvoiceTCG = "0" }, "u1");
        await isSvc.CreateAsync(new MstInvoiceSetupCreateReq { ModelCode = "MDX1", ModelName = "Creta" }, "u1");
        Assert.Single((await isSvc.SearchAsync(new MstInvoiceSetupFilter { KeyWord = "MD_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => isSvc.CreateAsync(new MstInvoiceSetupCreateReq { ModelCode = "MD_1" }, "u1"))).StatusCode);
        var isUpd = await isSvc.UpdateAsync("MD_1", new MstInvoiceSetupUpdateReq { FlagInvoiceTCG = "1" }, "u2");
        Assert.Equal("1", isUpd.FlagInvoiceHTMV);
        await isSvc.DeleteAsync("MD_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => isSvc.DeleteAsync("MD_1"))).StatusCode);

        // 26. MstMaintainTask
        await Assert.ThrowsAsync<CarDomainException>(() => mtSvc.CreateAsync(new MstMaintainTaskCreateReq { MtnTkCode = "" }, "u1"));
        await mtSvc.CreateAsync(new MstMaintainTaskCreateReq { MtnTkCode = "MT%1", MtnTkName = "PDI", MtnTkType = "PDI" }, "u1");
        await mtSvc.CreateAsync(new MstMaintainTaskCreateReq { MtnTkCode = "MTX1", MtnTkName = "BD" }, "u1");
        Assert.Single((await mtSvc.SearchAsync(new MstMaintainTaskFilter { KeyWord = "MT%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => mtSvc.CreateAsync(new MstMaintainTaskCreateReq { MtnTkCode = "MT%1", MtnTkName = "Dup" }, "u1"))).StatusCode);
        var mtUpd = await mtSvc.UpdateAsync("MT%1", new MstMaintainTaskUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("PDI", mtUpd.MtnTkType);
        await mtSvc.DeleteAsync("MT%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => mtSvc.DeleteAsync("MT%1"))).StatusCode);

        // 27. MstMaintainTaskItem
        await Assert.ThrowsAsync<CarDomainException>(() => mtiSvc.CreateAsync(new MstMaintainTaskItemCreateReq { MtnTkCode = "MT1", MtnTkItemCode = "I1", MtnTkItemName = "N", ViewIdx = -1 }, "u1"));
        await mtiSvc.CreateAsync(new MstMaintainTaskItemCreateReq { MtnTkCode = "MT1", MtnTkItemCode = "IT_1", MtnTkItemName = "Kiểm tra sơn", ViewIdx = 1 }, "u1");
        await mtiSvc.CreateAsync(new MstMaintainTaskItemCreateReq { MtnTkCode = "MT1", MtnTkItemCode = "ITX1", MtnTkItemName = "Kiểm tra lốp", ViewIdx = 2 }, "u1");
        Assert.Single((await mtiSvc.SearchAsync(new MstMaintainTaskItemFilter { KeyWord = "IT_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => mtiSvc.CreateAsync(new MstMaintainTaskItemCreateReq { MtnTkCode = "MT1", MtnTkItemCode = "IT_1", MtnTkItemName = "Dup" }, "u1"))).StatusCode);
        var mtiUpd = await mtiSvc.UpdateAsync("MT1", "IT_1", new MstMaintainTaskItemUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(1, mtiUpd.ViewIdx);
        await mtiSvc.DeleteAsync("MT1", "IT_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => mtiSvc.DeleteAsync("MT1", "IT_1"))).StatusCode);
    }
}
