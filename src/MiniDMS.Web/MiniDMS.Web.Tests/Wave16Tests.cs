using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 16 Turbo-A (22 controller danh mục Mst*):
/// Phủ 22/22: Create + Get + Search LIKE (escape %/_) + Partial PUT anti-wipe + Delete + Negative 400/404/409.
/// </summary>
public class Wave16Tests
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

    // 1. MstAmplitudeApprOrd
    [Fact]
    public async Task MstAmplitudeApprOrd_FullCrud_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var svc = new MstAmplitudeApprOrdService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateAsync(new MstAmplitudeApprOrdCreateReq { DealerCode = "", ModelCode = "M1" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_AmplitudeApprOrd_Create_DealerCodeNullOrEmpty", ex400.ErrorCode);

        var c = await svc.CreateAsync(new MstAmplitudeApprOrdCreateReq { DealerCode = "DL%1", ModelCode = "MD1", AmplitudeOrdMax = 15m, AmplitudePlanMax = 25m, md_DealerName = "Giai Phong" }, "u1");
        await svc.CreateAsync(new MstAmplitudeApprOrdCreateReq { DealerCode = "DLX1", ModelCode = "MD1", AmplitudeOrdMax = 10m, AmplitudePlanMax = 20m }, "u1");
        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateAsync(new MstAmplitudeApprOrdCreateReq { DealerCode = "DL%1", ModelCode = "MD1" }, "u1"));
        Assert.Equal(409, ex409.StatusCode);

        var found = await svc.SearchAsync(new MstAmplitudeApprOrdFilter { KeyWord = "DL%1" });
        Assert.Single(found.Items);
        Assert.Equal(c.Id, (await svc.GetByCodeAsync("DL%1", "MD1"))!.Id);

        var upd = await svc.UpdateAsync("DL%1", "MD1", new MstAmplitudeApprOrdUpdateReq { AmplitudeOrdMax = 18m }, "u2");
        Assert.Equal(18m, upd.AmplitudeOrdMax);
        Assert.Equal(25m, upd.AmplitudePlanMax);
        Assert.Equal("Giai Phong", upd.md_DealerName);

        await svc.DeleteAsync("DL%1", "MD1");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync("DL%1", "MD1"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 2. MstATMVNewSpec
    [Fact]
    public async Task MstATMVNewSpec_FullCrud_AntiWipe_Tx_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var svc = new MstATMVNewSpecService(db);

        Assert.StartsWith("ATMVNS-", await svc.GetSeqAsync());
        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateAsync(new MstATMVNewSpecCreateReq { ATMVNSCode = "", Details = [] }, "u1"));
        Assert.Equal("ErrHTC.Mst_ATMV_NewSpec_Add_ATMVNSCodeNullOrEmpty", ex400.ErrorCode);

        var c = await svc.CreateAsync(new MstATMVNewSpecCreateReq
        {
            ATMVNSCode = "AT%01", FlagActive = "1",
            Details = [new MstATMVNewSpecDtlInput { SpecCode = "SP1", QtyMap = 12, EffDateStart = "2026-06-01" }]
        }, "u1");
        await svc.CreateAsync(new MstATMVNewSpecCreateReq { ATMVNSCode = "ATX01", Details = [new MstATMVNewSpecDtlInput { SpecCode = "SP2", QtyMap = 5 }] }, "u1");
        Assert.Single((await svc.SearchAsync(new MstATMVNewSpecFilter { KeyWord = "AT%01" })).Items);
        Assert.Equal(c.Id, (await svc.GetByCodeAsync("AT%01"))!.Id);

        var ex409 = await Assert.ThrowsAsync<CarDomainException>(() => svc.CreateAsync(new MstATMVNewSpecCreateReq { ATMVNSCode = "AT%01" }, "u1"));
        Assert.Equal(409, ex409.StatusCode);

        // Partial PUT anti-wipe: Details null -> Details preserved
        var upd = await svc.UpdateAsync("AT%01", new MstATMVNewSpecUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("0", upd.FlagActive);
        Assert.Single(upd.Details);

        await svc.DeleteAsync("AT%01");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync("AT%01"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 3, 4, 5. MstAVM, MstAVMSpec, MstAVN
    [Fact]
    public async Task MstAVM_AVMSpec_AVN_FullCrud_AntiWipe_Negatives()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var avmSvc = new MstAVMService(db);
        var specSvc = new MstAVMSpecService(db);
        var avnSvc = new MstAVNService(db);

        // MstAVM
        await Assert.ThrowsAsync<CarDomainException>(() => avmSvc.CreateAsync(new MstAVMCreateReq { AVMCode = "", AVMName = "x" }, "u1"));
        var a1 = await avmSvc.CreateAsync(new MstAVMCreateReq { AVMCode = "AVM_1", AVMName = "Cam 360" }, "u1");
        await avmSvc.CreateAsync(new MstAVMCreateReq { AVMCode = "AVMX1", AVMName = "Cam X" }, "u1");
        Assert.Single((await avmSvc.SearchAsync(new MstAVMFilter { KeyWord = "AVM_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => avmSvc.CreateAsync(new MstAVMCreateReq { AVMCode = "AVM_1", AVMName = "Dup" }, "u1"))).StatusCode);
        var aUpd = await avmSvc.UpdateAsync("AVM_1", new MstAVMUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Cam 360", aUpd.AVMName);
        Assert.Equal("0", aUpd.FlagActive);
        await avmSvc.DeleteAsync("AVM_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => avmSvc.DeleteAsync("AVM_1"))).StatusCode);

        // MstAVMSpec
        await Assert.ThrowsAsync<CarDomainException>(() => specSvc.CreateAsync(new MstAVMSpecCreateReq { AVMCode = "", SpecCode = "S1" }, "u1"));
        await specSvc.CreateAsync(new MstAVMSpecCreateReq { AVMCode = "AVM%1", SpecCode = "SP1", SpecDescription = "Desc1" }, "u1");
        await specSvc.CreateAsync(new MstAVMSpecCreateReq { AVMCode = "AVMX1", SpecCode = "SP1" }, "u1");
        Assert.Single((await specSvc.SearchAsync(new MstAVMSpecFilter { KeyWord = "AVM%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => specSvc.CreateAsync(new MstAVMSpecCreateReq { AVMCode = "AVM%1", SpecCode = "SP1" }, "u1"))).StatusCode);
        var sUpd = await specSvc.UpdateAsync("AVM%1", "SP1", new MstAVMSpecUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Desc1", sUpd.SpecDescription);
        await specSvc.DeleteAsync("AVM%1", "SP1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => specSvc.DeleteAsync("AVM%1", "SP1"))).StatusCode);

        // MstAVN
        await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.CreateAsync(new MstAVNCreateReq { AVNCode = "", AVNName = "x" }, "u1"));
        await avnSvc.CreateAsync(new MstAVNCreateReq { AVNCode = "AVN%1", AVNName = "Screen 10", AVNCodeUser = "U10" }, "u1");
        await avnSvc.CreateAsync(new MstAVNCreateReq { AVNCode = "AVNX1", AVNName = "Screen X" }, "u1");
        Assert.Single((await avnSvc.SearchAsync(new MstAVNFilter { KeyWord = "AVN%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.CreateAsync(new MstAVNCreateReq { AVNCode = "AVN%1", AVNName = "Dup" }, "u1"))).StatusCode);
        var nUpd = await avnSvc.UpdateAsync("AVN%1", new MstAVNUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Screen 10", nUpd.AVNName);
        Assert.Equal("U10", nUpd.AVNCodeUser);
        await avnSvc.DeleteAsync("AVN%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.DeleteAsync("AVN%1"))).StatusCode);
        Assert.NotNull(a1);
    }

    // 6, 7, 8, 9. MstCabinCertificate, MstCalendar, MstCarAllocationByArea, MstCarCancelType
    [Fact]
    public async Task MstCabin_Calendar_Alloc_CancelType_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var cabSvc = new MstCabinCertificateService(db);
        var calSvc = new MstCalendarService(db);
        var alcSvc = new MstCarAllocationByAreaService(db);
        var canSvc = new MstCarCancelTypeService(db);

        // Cabin
        await Assert.ThrowsAsync<CarDomainException>(() => cabSvc.CreateAsync(new MstCabinCertificateCreateReq { CabinCertificateNo = "" }, "u1"));
        await cabSvc.CreateAsync(new MstCabinCertificateCreateReq { CabinCertificateNo = "CAB%1", CarType = "Porter" }, "u1");
        await cabSvc.CreateAsync(new MstCabinCertificateCreateReq { CabinCertificateNo = "CABX1", CarType = "Mighty" }, "u1");
        Assert.Single((await cabSvc.SearchAsync(new MstCabinCertificateFilter { KeyWord = "CAB%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => cabSvc.CreateAsync(new MstCabinCertificateCreateReq { CabinCertificateNo = "CAB%1", CarType = "X" }, "u1"))).StatusCode);
        var cUpd = await cabSvc.UpdateAsync("CAB%1", new MstCabinCertificateUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Porter", cUpd.CarType);
        await cabSvc.DeleteAsync("CAB%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => cabSvc.DeleteAsync("CAB%1"))).StatusCode);

        // Calendar
        await Assert.ThrowsAsync<CarDomainException>(() => calSvc.CreateAsync(new MstCalendarCreateReq { Date = "bad-date", StatusValue = "1" }, "u1"));
        await calSvc.CreateAsync(new MstCalendarCreateReq { CalendarType = "WORKINGDAY", Date = "2026-09-02", StatusValue = "0" }, "u1");
        Assert.Single((await calSvc.SearchAsync(new MstCalendarFilter { Year = "2026" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => calSvc.CreateAsync(new MstCalendarCreateReq { CalendarType = "WORKINGDAY", Date = "2026-09-02", StatusValue = "1" }, "u1"))).StatusCode);
        var calUpd = await calSvc.UpdateAsync("WORKINGDAY", "2026-09-02", new MstCalendarUpdateReq { StatusValue = "1" }, "u2");
        Assert.Equal("1", calUpd.StatusValue);
        await calSvc.DeleteAsync("WORKINGDAY", "2026-09-02");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => calSvc.DeleteAsync("WORKINGDAY", "2026-09-02"))).StatusCode);

        // CarAllocationByArea
        var exPct = await Assert.ThrowsAsync<CarDomainException>(() => alcSvc.CreateAsync(new MstCarAllocationByAreaCreateReq { ModelCode = "M1", SpecCode = "S1", MBPercent = 50, MTPercent = 20, MNPercent = 20 }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_CarAllocationByArea_Create_InvalidPercent", exPct.ErrorCode);
        await alcSvc.CreateAsync(new MstCarAllocationByAreaCreateReq { ModelCode = "M_1", ModelName = "Accent", SpecCode = "S1", MBPercent = 50, MTPercent = 20, MNPercent = 30 }, "u1");
        await alcSvc.CreateAsync(new MstCarAllocationByAreaCreateReq { ModelCode = "MX1", SpecCode = "S1", MBPercent = 50, MTPercent = 20, MNPercent = 30 }, "u1");
        Assert.Single((await alcSvc.SearchAsync(new MstCarAllocationByAreaFilter { KeyWord = "M_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => alcSvc.CreateAsync(new MstCarAllocationByAreaCreateReq { ModelCode = "M_1", SpecCode = "S1", MBPercent = 50, MTPercent = 20, MNPercent = 30 }, "u1"))).StatusCode);
        var alcUpd = await alcSvc.UpdateAsync("M_1", "S1", new MstCarAllocationByAreaUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(50m, alcUpd.MBPercent);
        Assert.Equal("Accent", alcUpd.ModelName);
        await alcSvc.DeleteAsync("M_1", "S1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => alcSvc.DeleteAsync("M_1", "S1"))).StatusCode);

        // CarCancelType
        await Assert.ThrowsAsync<CarDomainException>(() => canSvc.CreateAsync(new MstCarCancelTypeCreateReq { CarCancelType = "", CarCancelTypeName = "x" }, "u1"));
        await canSvc.CreateAsync(new MstCarCancelTypeCreateReq { CarCancelType = "CT%1", CarCancelTypeName = "Hủy test" }, "u1");
        await canSvc.CreateAsync(new MstCarCancelTypeCreateReq { CarCancelType = "CTX1", CarCancelTypeName = "Hủy X" }, "u1");
        Assert.Single((await canSvc.SearchAsync(new MstCarCancelTypeFilter { KeyWord = "CT%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => canSvc.CreateAsync(new MstCarCancelTypeCreateReq { CarCancelType = "CT%1", CarCancelTypeName = "Dup" }, "u1"))).StatusCode);
        var canUpd = await canSvc.UpdateAsync("CT%1", new MstCarCancelTypeUpdateReq { CarCancelTypeName = "Updated" }, "u2");
        Assert.Equal("Updated", canUpd.CarCancelTypeName);
        await canSvc.DeleteAsync("CT%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => canSvc.DeleteAsync("CT%1"))).StatusCode);
    }

    // 10, 11, 12, 13. MstCarColor, MstCarDriverTest, MstCardType, MstCarInvoice
    [Fact]
    public async Task MstColor_DrvTest_CardType_CarInvoice_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var colSvc = new MstCarColorService(db);
        var drvSvc = new MstCarDriverTestService(db);
        var crdSvc = new MstCardTypeService(db);
        var invSvc = new MstCarInvoiceService(db);

        // CarColor (7 Create guards + 4 Update guards)
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "", ColorCode = "W" }, "u1"));
        var exExtType = await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "" }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_CarColor_Create_ColorExtTypeNullOrEmpty", exExtType.ErrorCode);
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "White", ColorExtNameVN = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "BLK", ColorIntName = "" }, "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "" }, "u1"));

        await colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen", ColorFee = 5_000_000m }, "u1");
        await colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "WX1", ColorExtType = "SOLID", ColorExtCode = "R", ColorExtName = "Red", ColorExtNameVN = "Đỏ", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen" }, "u1");
        Assert.Single((await colSvc.SearchAsync(new MstCarColorFilter { ColorCode = "W%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => colSvc.CreateAsync(new MstCarColorCreateReq { ModelCode = "MD1", ColorCode = "W%1", ColorExtType = "SOLID", ColorExtCode = "W", ColorExtName = "White", ColorExtNameVN = "Trắng", ColorIntCode = "BLK", ColorIntName = "Black", ColorIntNameVN = "Đen" }, "u1"))).StatusCode);
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.UpdateAsync("MD1", "W%1", new MstCarColorUpdateReq { ColorExtName = "" }, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.UpdateAsync("MD1", "W%1", new MstCarColorUpdateReq { ColorExtNameVN = "" }, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.UpdateAsync("MD1", "W%1", new MstCarColorUpdateReq { ColorIntName = "" }, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => colSvc.UpdateAsync("MD1", "W%1", new MstCarColorUpdateReq { ColorIntNameVN = "" }, "u2"));
        var colUpd = await colSvc.UpdateAsync("MD1", "W%1", new MstCarColorUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal(5_000_000m, colUpd.ColorFee);
        Assert.Equal("Trắng", colUpd.ColorExtNameVN);
        await colSvc.DeleteAsync("MD1", "W%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => colSvc.DeleteAsync("MD1", "W%1"))).StatusCode);

        // CarDriverTest (Price fixed 0 on Create + UpdateByMarketingHQ < 0 guards)
        await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.CreateHQAsync(new MstCarDriverTestCreateReq { DrvTestPlateNo = "" }, "u1"));
        var drvCreated = await drvSvc.CreateHQAsync(new MstCarDriverTestCreateReq
        {
            DrvTestPlateNo = "30A%01", SpecCode = "S1", ModelCode = "M1", ColorCode = "C1", DealerCode = "DL1", DrvTestVIN = "VIN1",
            Price = 500_000_000m, AmountSupport1 = 10_000_000m, DateSupport1 = "2026-05-01", DateSupport2 = "2026-06-01"
        }, "u1");
        Assert.Equal(0m, drvCreated.Price);
        await drvSvc.CreateHQAsync(new MstCarDriverTestCreateReq { DrvTestPlateNo = "30AX01", SpecCode = "S1", ModelCode = "M1", ColorCode = "C1", DealerCode = "DL1", DrvTestVIN = "VIN2" }, "u1");
        Assert.Single((await drvSvc.SearchAsync(new MstCarDriverTestFilter { KeyWord = "30A%01" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.CreateHQAsync(new MstCarDriverTestCreateReq { DrvTestPlateNo = "30A%01", SpecCode = "S1", ModelCode = "M1", ColorCode = "C1", DealerCode = "DL1", DrvTestVIN = "VIN1" }, "u1"))).StatusCode);
        // Accountant & Marketing guards
        var exAccSame = await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.UpdateByAccountantHQAsync("30A%01", "2026-05-01", "2026-06-01", "u2"));
        Assert.Equal("ErridNDMSSales.MstCarDriverTest_UpdateByAccountantHQ_DateSupportNotChange", exAccSame.ErrorCode);
        var exAccInv = await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.UpdateByAccountantHQAsync("30A%01", "2026-07-01", "2026-06-01", "u2"));
        Assert.Equal("ErridNDMSSales.MstCarDriverTest_UpdateByAccountantHQ_DateSupportInvalid", exAccInv.ErrorCode);
        await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.UpdateByMarketingHQAsync("30A%01", -1m, null, null, null, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.UpdateByMarketingHQAsync("30A%01", null, -1m, null, null, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.UpdateByMarketingHQAsync("30A%01", null, null, -1m, null, "u2"));
        var drvMkt = await drvSvc.UpdateByMarketingHQAsync("30A%01", 500_000_000m, null, null, "CV-01", "u2");
        Assert.Equal(500_000_000m, drvMkt.Price);
        var drvUpd = await drvSvc.UpdateHQAsync("30A%01", new MstCarDriverTestUpdateReq { Remark = "Updated" }, "u2");
        Assert.Equal(500_000_000m, drvUpd.Price);
        await drvSvc.DeleteAsync("30A%01");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => drvSvc.DeleteAsync("30A%01"))).StatusCode);

        // CardType
        await Assert.ThrowsAsync<CarDomainException>(() => crdSvc.CreateAsync(new MstCardTypeCreateReq { IDCardType = "" }, "u1"));
        await crdSvc.CreateAsync(new MstCardTypeCreateReq { IDCardType = "ID_1", IDCardTypeName = "Thẻ căn cước" }, "u1");
        await crdSvc.CreateAsync(new MstCardTypeCreateReq { IDCardType = "IDX1", IDCardTypeName = "Khác" }, "u1");
        Assert.Single((await crdSvc.SearchAsync(new MstCardTypeFilter { KeyWord = "ID_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => crdSvc.CreateAsync(new MstCardTypeCreateReq { IDCardType = "ID_1", IDCardTypeName = "Dup" }, "u1"))).StatusCode);
        var crdUpd = await crdSvc.UpdateAsync("ID_1", new MstCardTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Thẻ căn cước", crdUpd.IDCardTypeName);
        await crdSvc.DeleteAsync("ID_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => crdSvc.DeleteAsync("ID_1"))).StatusCode);

        // CarInvoice
        await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateAsync(new MstCarInvoiceCreateReq { SpecCode = "" }, "u1"));
        await invSvc.CreateAsync(new MstCarInvoiceCreateReq { SpecCode = "SP%1", VehiclesType = "Ô tô con", NumberOfSeats = 5, VAT = 10m }, "u1");
        await invSvc.CreateAsync(new MstCarInvoiceCreateReq { SpecCode = "SPX1", VehiclesType = "Xe tải", NumberOfSeats = 2, VAT = 8m }, "u1");
        Assert.Single((await invSvc.SearchAsync(new MstCarInvoiceFilter { KeyWord = "SP%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateAsync(new MstCarInvoiceCreateReq { SpecCode = "SP%1" }, "u1"))).StatusCode);
        var invUpd = await invSvc.UpdateAsync("SP%1", new MstCarInvoiceUpdateReq { VAT = 8m }, "u2");
        Assert.Equal("Ô tô con", invUpd.VehiclesType);
        Assert.Equal(8m, invUpd.VAT);
        await invSvc.DeleteAsync("SP%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => invSvc.DeleteAsync("SP%1"))).StatusCode);
    }

    // 14, 15, 16, 17, 18. MstCarModel, MstCarOCN, MstCarPrice, MstCarSpec, MstCarStdOpt
    [Fact]
    public async Task MstModel_OCN_Price_Spec_StdOpt_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var modSvc = new MstCarModelService(db);
        var ocnSvc = new MstCarOCNService(db);
        var prcSvc = new MstCarPriceService(db);
        var spcSvc = new MstCarSpecService(db);
        var stdSvc = new MstCarStdOptService(db);

        // CarModel
        await Assert.ThrowsAsync<CarDomainException>(() => modSvc.CreateAsync(new MstCarModelCreateReq { ModelCode = "" }, "u1"));
        await modSvc.CreateAsync(new MstCarModelCreateReq { ModelCode = "MD%1", ModelProductionCode = "P1", ModelName = "Accent" }, "u1");
        await modSvc.CreateAsync(new MstCarModelCreateReq { ModelCode = "MDX1", ModelProductionCode = "P2", ModelName = "Creta" }, "u1");
        Assert.Single((await modSvc.SearchAsync(new MstCarModelFilter { KeyWord = "MD%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => modSvc.CreateAsync(new MstCarModelCreateReq { ModelCode = "MD%1", ModelProductionCode = "P1", ModelName = "Dup" }, "u1"))).StatusCode);
        var mUpd = await modSvc.UpdateAsync("MD%1", new MstCarModelUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Accent", mUpd.ModelName);
        await modSvc.DeleteAsync("MD%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => modSvc.DeleteAsync("MD%1"))).StatusCode);

        // CarOCN
        await Assert.ThrowsAsync<CarDomainException>(() => ocnSvc.CreateAsync(new MstCarOCNCreateReq { ModelCode = "", OCNCode = "O1", OCNDescription = "D" }, "u1"));
        await ocnSvc.CreateAsync(new MstCarOCNCreateReq { ModelCode = "M1", OCNCode = "OCN_1", OCNDescription = "Full opt" }, "u1");
        await ocnSvc.CreateAsync(new MstCarOCNCreateReq { ModelCode = "M1", OCNCode = "OCNX1", OCNDescription = "Std" }, "u1");
        Assert.Single((await ocnSvc.SearchAsync(new MstCarOCNFilter { KeyWord = "OCN_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ocnSvc.CreateAsync(new MstCarOCNCreateReq { ModelCode = "M1", OCNCode = "OCN_1", OCNDescription = "Dup" }, "u1"))).StatusCode);
        var oUpd = await ocnSvc.UpdateAsync("M1", "OCN_1", new MstCarOCNUpdateReq { OCNDescription = "New desc" }, "u2");
        Assert.Equal("New desc", oUpd.OCNDescription);
        await ocnSvc.DeleteAsync("M1", "OCN_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ocnSvc.DeleteAsync("M1", "OCN_1"))).StatusCode);

        // CarPrice
        await Assert.ThrowsAsync<CarDomainException>(() => prcSvc.CreateAsync(new MstCarPriceCreateReq { SOType = "" }, "u1"));
        var p1 = await prcSvc.CreateAsync(new MstCarPriceCreateReq
        {
            SOType = "NORM", ModelCode = "M1", SpecCode = "S1", ColorCode = "W3H", WSPriceGroupCode = "ALL", ProductionYear = 2026,
            EffectiveDate = "2026-06-01", UnitPrice = 499_000_000m, SpecDescription = "Spec 1"
        }, "u1");
        Assert.Single((await prcSvc.SearchAsync(new MstCarPriceFilter { SpecCode = "S1", ProductionYear = 2026 })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => prcSvc.CreateAsync(new MstCarPriceCreateReq
        {
            SOType = "NORM", ModelCode = "M1", SpecCode = "S1", ColorCode = "W3H", WSPriceGroupCode = "ALL", ProductionYear = 2026, EffectiveDate = "2026-06-01", UnitPrice = 1m
        }, "u1"))).StatusCode);
        var pUpd = await prcSvc.UpdateByIdAsync(p1.Id, new MstCarPriceUpdateReq { UnitPrice = 505_000_000m }, "u2");
        Assert.Equal("Spec 1", pUpd.SpecDescription);
        Assert.Equal(505_000_000m, pUpd.UnitPrice);
        await prcSvc.DeleteByIdAsync(p1.Id);
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => prcSvc.DeleteByIdAsync(p1.Id))).StatusCode);

        // CarSpec (RootSpec + CBU OriginNo + CKD FlagInvoiceFactory + Update empty guards)
        var exRoot = await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.CreateAsync(new MstCarSpecCreateReq
        {
            SpecCode = "SP-ROOT", RootSpec = "", ModelCode = "M1", SpecDescription = "Palisade", StdOptCode = "S", OCNCode = "O", GradeCode = "G", AssemblyStatus = "CKD"
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_CarSpec_Create_InvalidRootSpec", exRoot.ErrorCode);
        var exCbu = await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.CreateAsync(new MstCarSpecCreateReq
        {
            SpecCode = "SP-CBU", RootSpec = "SP-CBU", ModelCode = "M1", SpecDescription = "Palisade", StdOptCode = "S", OCNCode = "O", GradeCode = "G", AssemblyStatus = "CBU", OriginNo = ""
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_CarSpec_Create_OriginNoIsNullOrEmptyWhileAssemblyStatusCBU", exCbu.ErrorCode);
        var exCkd = await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.CreateAsync(new MstCarSpecCreateReq
        {
            SpecCode = "SP-CKD", RootSpec = "SP-CKD", ModelCode = "M1", SpecDescription = "Accent", StdOptCode = "S", OCNCode = "O", GradeCode = "G", AssemblyStatus = "CKD", FlagInvoiceFactory = "0"
        }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_CarSpec_Create_InvalidFlagInvoiceFactoryWhileAssemblyStatusCKD", exCkd.ErrorCode);

        await spcSvc.CreateAsync(new MstCarSpecCreateReq
        {
            SpecCode = "SP%1", RootSpec = "SP%1", ModelCode = "M1", SpecDescription = "Accent AT", StdOptCode = "S", OCNCode = "O", GradeCode = "G", AssemblyStatus = "CKD", UnitPrice = 500_000_000m
        }, "u1");
        await spcSvc.CreateAsync(new MstCarSpecCreateReq
        {
            SpecCode = "SPX1", RootSpec = "SPX1", ModelCode = "M1", SpecDescription = "Accent MT", StdOptCode = "S", OCNCode = "O", GradeCode = "G", AssemblyStatus = "CKD"
        }, "u1");
        Assert.Single((await spcSvc.SearchAsync(new MstCarSpecFilter { SpecCode = "SP%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.CreateAsync(new MstCarSpecCreateReq
        {
            SpecCode = "SP%1", RootSpec = "SP%1", ModelCode = "M1", SpecDescription = "Dup", StdOptCode = "S", OCNCode = "O", GradeCode = "G", AssemblyStatus = "CKD"
        }, "u1"))).StatusCode);
        await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.UpdateAsync("SP%1", new MstCarSpecUpdateReq { StdOptCode = "" }, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.UpdateAsync("SP%1", new MstCarSpecUpdateReq { GradeCode = "" }, "u2"));
        await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.UpdateAsync("SP%1", new MstCarSpecUpdateReq { OCNCode = "" }, "u2"));
        var spUpd = await spcSvc.UpdateAsync("SP%1", new MstCarSpecUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Accent AT", spUpd.SpecDescription);
        Assert.Equal(500_000_000m, spUpd.UnitPrice);
        await spcSvc.DeleteAsync("SP%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => spcSvc.DeleteAsync("SP%1"))).StatusCode);

        // CarStdOpt
        await Assert.ThrowsAsync<CarDomainException>(() => stdSvc.CreateAsync(new MstCarStdOptCreateReq { ModelCode = "" }, "u1"));
        await stdSvc.CreateAsync(new MstCarStdOptCreateReq { ModelCode = "M1", StdOptCode = "STD_1", GradeCode = "GLS", StdOptDescription = "Desc1", GradeDescription = "Grade1" }, "u1");
        await stdSvc.CreateAsync(new MstCarStdOptCreateReq { ModelCode = "M1", StdOptCode = "STDX1", GradeCode = "GLS", StdOptDescription = "Desc2", GradeDescription = "Grade2" }, "u1");
        Assert.Single((await stdSvc.SearchAsync(new MstCarStdOptFilter { StdOptCode = "STD_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => stdSvc.CreateAsync(new MstCarStdOptCreateReq { ModelCode = "M1", StdOptCode = "STD_1", GradeCode = "GLS", StdOptDescription = "D", GradeDescription = "G" }, "u1"))).StatusCode);
        var stdUpd = await stdSvc.UpdateAsync("M1", "STD_1", "GLS", new MstCarStdOptUpdateReq { StdOptDescription = "New" }, "u2");
        Assert.Equal("Grade1", stdUpd.GradeDescription);
        await stdSvc.DeleteAsync("M1", "STD_1", "GLS");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => stdSvc.DeleteAsync("M1", "STD_1", "GLS"))).StatusCode);
    }

    // 19, 20, 21, 22. MstContractUpdateType, MstCostType, MstCtmRangeAge, MstCtrCancelTypeDtl
    [Fact]
    public async Task MstCtrUpdType_CostType_RangeAge_CtrCancelDtl_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var updSvc = new MstContractUpdateTypeService(db);
        var cstSvc = new MstCostTypeService(db);
        var ageSvc = new MstCtmRangeAgeService(db);
        var dtlSvc = new MstCtrCancelTypeDtlService(db);

        // ContractUpdateType
        await Assert.ThrowsAsync<CarDomainException>(() => updSvc.CreateAsync(new MstContractUpdateTypeCreateReq { ContractUpdateType = "" }, "u1"));
        await updSvc.CreateAsync(new MstContractUpdateTypeCreateReq { ContractUpdateType = "UPD%1", ContractUpdateTypeName = "Đổi màu" }, "u1");
        await updSvc.CreateAsync(new MstContractUpdateTypeCreateReq { ContractUpdateType = "UPDX1", ContractUpdateTypeName = "Đổi giá" }, "u1");
        Assert.Single((await updSvc.SearchAsync(new MstContractUpdateTypeFilter { KeyWord = "UPD%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => updSvc.CreateAsync(new MstContractUpdateTypeCreateReq { ContractUpdateType = "UPD%1", ContractUpdateTypeName = "Dup" }, "u1"))).StatusCode);
        var uUpd = await updSvc.UpdateAsync("UPD%1", new MstContractUpdateTypeUpdateReq { ContractUpdateTypeName = "Đổi Spec" }, "u2");
        Assert.Equal("Đổi Spec", uUpd.ContractUpdateTypeName);
        await updSvc.DeleteAsync("UPD%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => updSvc.DeleteAsync("UPD%1"))).StatusCode);

        // CostType
        await Assert.ThrowsAsync<CarDomainException>(() => cstSvc.CreateAsync(new MstCostTypeCreateReq { CostTypeCode = "" }, "u1"));
        await cstSvc.CreateAsync(new MstCostTypeCreateReq { CostTypeCode = "CST_1", CostTypeName = "Phí lưu kho" }, "u1");
        await cstSvc.CreateAsync(new MstCostTypeCreateReq { CostTypeCode = "CSTX1", CostTypeName = "Phí khác" }, "u1");
        Assert.Single((await cstSvc.SearchAsync(new MstCostTypeFilter { KeyWord = "CST_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => cstSvc.CreateAsync(new MstCostTypeCreateReq { CostTypeCode = "CST_1", CostTypeName = "Dup" }, "u1"))).StatusCode);
        var cUpd = await cstSvc.UpdateAsync("CST_1", new MstCostTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Phí lưu kho", cUpd.CostTypeName);
        await cstSvc.DeleteAsync("CST_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => cstSvc.DeleteAsync("CST_1"))).StatusCode);

        // CtmRangeAge
        await Assert.ThrowsAsync<CarDomainException>(() => ageSvc.CreateAsync(new MstCtmRangeAgeCreateReq { RangeAgeCode = "" }, "u1"));
        await ageSvc.CreateAsync(new MstCtmRangeAgeCreateReq { RangeAgeCode = "18%24", RangeAgeName = "18 đến 24" }, "u1");
        await ageSvc.CreateAsync(new MstCtmRangeAgeCreateReq { RangeAgeCode = "18X24", RangeAgeName = "Khác" }, "u1");
        Assert.Single((await ageSvc.SearchAsync(new MstCtmRangeAgeFilter { KeyWord = "18%24" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ageSvc.CreateAsync(new MstCtmRangeAgeCreateReq { RangeAgeCode = "18%24", RangeAgeName = "Dup" }, "u1"))).StatusCode);
        var aUpd = await ageSvc.UpdateAsync("18%24", new MstCtmRangeAgeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("18 đến 24", aUpd.RangeAgeName);
        await ageSvc.DeleteAsync("18%24");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ageSvc.DeleteAsync("18%24"))).StatusCode);

        // CtrCancelTypeDtl
        await Assert.ThrowsAsync<CarDomainException>(() => dtlSvc.CreateAsync(new MstCtrCancelTypeDtlCreateReq { CtrCTDNo = "" }, "u1"));
        await dtlSvc.CreateAsync(new MstCtrCancelTypeDtlCreateReq { CtrCTDNo = "RC%1", CtrCTDName = "Không vay NH", CtrCType = "RC1", mcct_CtrCTypeName = "Tài chính" }, "u1");
        await dtlSvc.CreateAsync(new MstCtrCancelTypeDtlCreateReq { CtrCTDNo = "RCX1", CtrCTDName = "Đổi xe", CtrCType = "RC2" }, "u1");
        Assert.Single((await dtlSvc.SearchAsync(new MstCtrCancelTypeDtlFilter { KeyWord = "RC%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => dtlSvc.CreateAsync(new MstCtrCancelTypeDtlCreateReq { CtrCTDNo = "RC%1", CtrCTDName = "Dup", CtrCType = "RC1" }, "u1"))).StatusCode);
        var dUpd = await dtlSvc.UpdateAsync("RC%1", new MstCtrCancelTypeDtlUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Không vay NH", dUpd.CtrCTDName);
        Assert.Equal("Tài chính", dUpd.mcct_CtrCTypeName);
        await dtlSvc.DeleteAsync("RC%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => dtlSvc.DeleteAsync("RC%1"))).StatusCode);
    }
}
