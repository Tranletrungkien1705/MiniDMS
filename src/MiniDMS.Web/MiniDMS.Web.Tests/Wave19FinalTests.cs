using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 19 FINAL-A (26/26 controller phi-Rpt* cuối cùng + kiểm tra bảo mật SysUser &amp; W18 fix #5):
/// Create + Get + Search LIKE (escape %/_) + Partial PUT anti-wipe + Delete + Negative 400/404/409.
/// </summary>
public class Wave19FinalTests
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

    // 1..7: MstStorageAreaRate, MstStorageGlobal, MstSysConfigInvoice, MstTCGCarPrice, MstTCGCarSalePrice, MstTraining, MstTrainingDtl
    [Fact]
    public async Task Group1_StorageAreaRate_StorageGlobal_SysConfigInv_TcgPrices_Training_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var arSvc = new MstStorageAreaRateService(db);
        var sgSvc = new MstStorageGlobalService(db);
        var sciSvc = new MstSysConfigInvoiceService(db);
        var tpSvc = new MstTCGCarPriceService(db);
        var tspSvc = new MstTCGCarSalePriceService(db);
        var trSvc = new MstTrainingService(db);
        var trdSvc = new MstTrainingDtlService(db);

        // 1. MstStorageAreaRate (+ tổng 3 miền == 100 + check DlrStorageLocals)
        db.DlrStorageLocals.Add(new DlrStorageLocal { StorageCode = "KHO%1", StorageName = "Kho 1", DealerCode = "D1", FlagActive = "1" });
        db.DlrStorageLocals.Add(new DlrStorageLocal { StorageCode = "KHOX1", StorageName = "Kho X", DealerCode = "D1", FlagActive = "1" });
        await db.SaveChangesAsync();
        await Assert.ThrowsAsync<CarDomainException>(() => arSvc.CreateAsync(new MstStorageAreaRateCreateReq { StorageCode = "KHO%1", ModelCode = "M1", SpecCode = "SP1", ColorExtCode = "C1", MBVal = -1, MTVal = 50, MNVal = 51 }, "u1"));
        var exSumCreate = await Assert.ThrowsAsync<CarDomainException>(() => arSvc.CreateAsync(new MstStorageAreaRateCreateReq { StorageCode = "KHO%1", ModelCode = "M1", SpecCode = "SP1", ColorExtCode = "C1", MBVal = 40, MTVal = 30, MNVal = 20 }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_StorageAreaRate_Create_InvalidValue", exSumCreate.ErrorCode);
        var exBadStorage = await Assert.ThrowsAsync<CarDomainException>(() => arSvc.CreateAsync(new MstStorageAreaRateCreateReq { StorageCode = "NO_KHO", ModelCode = "M1", SpecCode = "SP1", ColorExtCode = "C1", MBVal = 40, MTVal = 30, MNVal = 30 }, "u1"));
        Assert.Equal("ErridNDMSSales.Mst_StorageAreaRate_Create_StorageCodeNotInStorageLocal", exBadStorage.ErrorCode);
        await arSvc.CreateAsync(new MstStorageAreaRateCreateReq { StorageCode = "KHO%1", ModelCode = "M1", SpecCode = "SP1", ColorExtCode = "W3H", ModelName = "Accent", MBVal = 40, MTVal = 30, MNVal = 30 }, "u1");
        await arSvc.CreateAsync(new MstStorageAreaRateCreateReq { StorageCode = "KHOX1", ModelCode = "M1", SpecCode = "SP1", ColorExtCode = "W3H", MBVal = 50, MTVal = 25, MNVal = 25 }, "u1");
        Assert.Single((await arSvc.SearchAsync(new MstStorageAreaRateFilter { KeyWord = "KHO%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => arSvc.CreateAsync(new MstStorageAreaRateCreateReq { StorageCode = "KHO%1", ModelCode = "M1", SpecCode = "SP1", ColorExtCode = "W3H", MBVal = 40, MTVal = 30, MNVal = 30 }, "u1"))).StatusCode);
        var exSumUpd = await Assert.ThrowsAsync<CarDomainException>(() => arSvc.UpdateAsync("KHO%1", "M1", "SP1", "W3H", new MstStorageAreaRateUpdateReq { MBVal = 45 }, "u2"));
        Assert.Equal("ErridNDMSSales.Mst_StorageAreaRate_Update_InvalidMNVal", exSumUpd.ErrorCode);
        var arUpd = await arSvc.UpdateAsync("KHO%1", "M1", "SP1", "W3H", new MstStorageAreaRateUpdateReq { MBVal = 45, MTVal = 25, MNVal = 30 }, "u2");
        Assert.Equal("Accent", arUpd.ModelName);
        Assert.Equal(45m, arUpd.MBVal);
        await arSvc.DeleteAsync("KHO%1", "M1", "SP1", "W3H");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => arSvc.DeleteAsync("KHO%1", "M1", "SP1", "W3H"))).StatusCode);

        // 2. MstStorageGlobal
        await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.CreateAsync(new MstStorageGlobalCreateReq { StorageCode = "", ModelCode = "M1" }, "u1"));
        await sgSvc.CreateAsync(new MstStorageGlobalCreateReq { StorageCode = "SG_1", StorageName = "Kho NB", ModelCode = "M1", ModelName = "Accent" }, "u1");
        await sgSvc.CreateAsync(new MstStorageGlobalCreateReq { StorageCode = "SGX1", ModelCode = "M1" }, "u1");
        Assert.Single((await sgSvc.SearchAsync(new MstStorageGlobalFilter { KeyWord = "SG_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.CreateAsync(new MstStorageGlobalCreateReq { StorageCode = "SG_1", ModelCode = "M1" }, "u1"))).StatusCode);
        var sgUpd = await sgSvc.UpdateAsync("SG_1", "M1", new MstStorageGlobalUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Kho NB", sgUpd.StorageName);
        await sgSvc.DeleteAsync("SG_1", "M1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.DeleteAsync("SG_1", "M1"))).StatusCode);

        // 3. MstSysConfigInvoice (+ JsonIgnore UserPassInvoice)
        await Assert.ThrowsAsync<CarDomainException>(() => sciSvc.CreateAsync(new MstSysConfigInvoiceCreateReq { DealerCode = "D1", MST = "", TInvoiceCode = "1C" }, "u1"));
        var sci = await sciSvc.CreateAsync(new MstSysConfigInvoiceCreateReq { DealerCode = "DL%1", DealerName = "GP", MST = "010123", TInvoiceCode = "1C26TGP", UserCodeInvoice = "u_qinv", UserPassInvoice = "TOP_SECRET_INV" }, "u1");
        var sciJson = JsonSerializer.Serialize(sci);
        Assert.DoesNotContain("TOP_SECRET_INV", sciJson);
        Assert.DoesNotContain("UserPassInvoice", sciJson);
        await sciSvc.CreateAsync(new MstSysConfigInvoiceCreateReq { DealerCode = "DLX1", MST = "010999", TInvoiceCode = "1C26X" }, "u1");
        Assert.Single((await sciSvc.SearchAsync(new MstSysConfigInvoiceFilter { KeyWord = "DL%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => sciSvc.CreateAsync(new MstSysConfigInvoiceCreateReq { DealerCode = "DL%1", MST = "010123", TInvoiceCode = "1C" }, "u1"))).StatusCode);
        var sciUpd = await sciSvc.UpdateAsync("DL%1", new MstSysConfigInvoiceUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("GP", sciUpd.DealerName);
        await sciSvc.DeleteAsync("DL%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => sciSvc.DeleteAsync("DL%1"))).StatusCode);

        // 4. MstTCGCarPrice
        await Assert.ThrowsAsync<CarDomainException>(() => tpSvc.CreateAsync(new MstTCGCarPriceCreateReq { SOType = "SO", SpecCode = "S1", EffectiveDate = "bad-date", UnitPrice = 100 }, "u1"));
        await tpSvc.CreateAsync(new MstTCGCarPriceCreateReq { SOType = "SO%1", SpecCode = "SP1", SpecDescription = "Accent", EffectiveDate = "2026-01-01", UnitPrice = 490_000_000m }, "u1");
        await tpSvc.CreateAsync(new MstTCGCarPriceCreateReq { SOType = "SOX1", SpecCode = "SP1", EffectiveDate = "2026-01-01", UnitPrice = 500_000_000m }, "u1");
        Assert.Single((await tpSvc.SearchAsync(new MstTCGCarPriceFilter { KeyWord = "SO%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tpSvc.CreateAsync(new MstTCGCarPriceCreateReq { SOType = "SO%1", SpecCode = "SP1", EffectiveDate = "2026-01-01", UnitPrice = 1 }, "u1"))).StatusCode);
        var tpUpd = await tpSvc.UpdateAsync("SO%1", "SP1", "2026-01-01", new MstTCGCarPriceUpdateReq { UnitPrice = 495_000_000m }, "u2");
        Assert.Equal("Accent", tpUpd.SpecDescription);
        await tpSvc.DeleteAsync("SO%1", "SP1", "2026-01-01");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => tpSvc.DeleteAsync("SO%1", "SP1", "2026-01-01"))).StatusCode);

        // 5. MstTCGCarSalePrice
        await Assert.ThrowsAsync<CarDomainException>(() => tspSvc.CreateAsync(new MstTCGCarSalePriceCreateReq { SpecCode = "S1", UnitPrice = -5 }, "u1"));
        await tspSvc.CreateAsync(new MstTCGCarSalePriceCreateReq { SpecCode = "SP_1", SpecDescription = "Std", UnitPrice = 510_000_000m }, "u1");
        await tspSvc.CreateAsync(new MstTCGCarSalePriceCreateReq { SpecCode = "SPX1", UnitPrice = 520_000_000m }, "u1");
        Assert.Single((await tspSvc.SearchAsync(new MstTCGCarSalePriceFilter { KeyWord = "SP_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tspSvc.CreateAsync(new MstTCGCarSalePriceCreateReq { SpecCode = "SP_1", UnitPrice = 1 }, "u1"))).StatusCode);
        var tspUpd = await tspSvc.UpdateAsync("SP_1", new MstTCGCarSalePriceUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Std", tspUpd.SpecDescription);
        await tspSvc.DeleteAsync("SP_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => tspSvc.DeleteAsync("SP_1"))).StatusCode);

        // 6 & 7. MstTraining + MstTrainingDtl
        await Assert.ThrowsAsync<CarDomainException>(() => trSvc.CreateAsync(new MstTrainingCreateReq { TrainingUserCode = "T1", TrainingName = "N", TrainingDepartment = "SALES", DealerCode = "HTC", Trainer = "NOIBO", TrainerName = "" }, "u1"));
        await trSvc.CreateAsync(new MstTrainingCreateReq { TrainingCode = "TR%1", TrainingUserCode = "TU%1", TrainingName = "TVBH", TrainingDepartment = "SALES", DealerCode = "HTC", Trainer = "NOIBO", TrainerName = "Giảng viên A", Description = "Ghi chú" }, "u1");
        await trSvc.CreateAsync(new MstTrainingCreateReq { TrainingCode = "TRX1", TrainingUserCode = "TUX1", TrainingName = "Khác", TrainingDepartment = "SALES", DealerCode = "HTC", Trainer = "BENTHU3" }, "u1");
        Assert.Single((await trSvc.SearchAsync(new MstTrainingFilter { KeyWord = "TR%1", TrainingUserCode = "TU%1", TrainingName = "TVBH", TrainingDepartment = "SALES", DealerCode = "HTC", Trainer = "NOIBO" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => trSvc.CreateAsync(new MstTrainingCreateReq { TrainingCode = "TR%1", TrainingUserCode = "TU%1", TrainingName = "Dup", TrainingDepartment = "SALES", DealerCode = "HTC", Trainer = "BENTHU3" }, "u1"))).StatusCode);

        await Assert.ThrowsAsync<CarDomainException>(() => trdSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingCode = "NO_SUCH", SMHyundaiCode = "SM1", OrganizeDate = "2026-01-01", Place = "HN" }, "u1"));
        await trdSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingDtlCode = "TD%1", TrainingCode = "TR%1", SMHyundaiCode = "SM01", MS_SMName = "Nguyễn Văn A", OrganizeDate = "2026-01-10", Place = "Hà Nội", ResultIn = "80" }, "u1");
        await trdSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingDtlCode = "TDX1", TrainingCode = "TRX1", SMHyundaiCode = "SM02", OrganizeDate = "2026-01-10", Place = "HCM" }, "u1");
        Assert.Single((await trdSvc.SearchAsync(new MstTrainingDtlFilter { KeyWord = "TD%1", OrganizeDate = "2026-01-10", SMName = "Văn A", TrainingName = "TVBH", TrainingUserCode = "TU%1" })).Items);
        Assert.Single(await trdSvc.SearchBySMHyundaiCodeAsync("SM01"));
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => trdSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingDtlCode = "TD-DUP", TrainingCode = "TR%1", SMHyundaiCode = "SM01", OrganizeDate = "2026-01-10", Place = "HN" }, "u1"))).StatusCode);
        var exSameDateOtherCourse = await Assert.ThrowsAsync<CarDomainException>(() => trdSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingDtlCode = "TD-CONFLICT", TrainingCode = "TRX1", SMHyundaiCode = "SM01", OrganizeDate = "2026-01-10", Place = "HN" }, "u1"));
        Assert.Equal("ErrHTC.Mst_TrainingDtl_CreateMulti_ExistOrganizeDate", exSameDateOtherCourse.ErrorCode);
        var trdUpd = await trdSvc.UpdateAsync("TD%1", new MstTrainingDtlUpdateReq { ResultOut = "95" }, "u2");
        Assert.Equal("80", trdUpd.ResultIn);
        Assert.Equal("95", trdUpd.ResultOut);
        await trdSvc.DeleteAsync("TD%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => trdSvc.DeleteAsync("TD%1"))).StatusCode);
        var trUpd = await trSvc.UpdateAsync("TR%1", new MstTrainingUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Ghi chú", trUpd.Description);
        await trSvc.DeleteAsync("TR%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => trSvc.DeleteAsync("TR%1"))).StatusCode);
    }

    // 8..14: MstTranspFee, MstTransporter, MstTransporterCar, MstTransporterDriver, MstUnitPriceAVN, MstUnitPriceGPS, MstUPAVMSpec
    [Fact]
    public async Task Group2_TranspFee_Transporter_Car_Driver_UnitPrices_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var tfSvc = new MstTranspFeeService(db);
        var trSvc = new MstTransporterService(db);
        var tcSvc = new MstTransporterCarService(db);
        var tdSvc = new MstTransporterDriverService(db);
        var avnSvc = new MstUnitPriceAVNService(db);
        var gpsSvc = new MstUnitPriceGPSService(db);
        var avmSvc = new MstUPAVMSpecService(db);

        // 8. MstTranspFee (+ chặn điểm đi trùng điểm đến + filter FlagActive)
        await Assert.ThrowsAsync<CarDomainException>(() => tfSvc.CreateAsync(new MstTranspFeeCreateReq { TFVCode = "TF1" }, "u1"));
        var exSameDistrict = await Assert.ThrowsAsync<CarDomainException>(() => tfSvc.CreateAsync(new MstTranspFeeCreateReq
        {
            TFVCode = "TF-SAME",
            Details = [new MstTranspFeeItemInput { ProvinceCodeFrom = "HN", DistrictCodeFrom = "HM", ProvinceCodeTo = "HN", DistrictCodeTo = "HM", TransporterCode = "VT1", ModelCode = "M1", ValFee = 100 }]
        }, "u1"));
        Assert.Equal("ErrHTC.Mst_TranspFeeVer_Create_InvalidDistrict", exSameDistrict.ErrorCode);
        await Assert.ThrowsAsync<CarDomainException>(() => tfSvc.CreateAsync(new MstTranspFeeCreateReq
        {
            TFVCode = "TF-DUP",
            Details =
            [
                new MstTranspFeeItemInput { ProvinceCodeFrom = "NB", DistrictCodeFrom = "GV", ProvinceCodeTo = "HN", DistrictCodeTo = "HM", TransporterCode = "VT1", ModelCode = "M1", ValFee = 100 },
                new MstTranspFeeItemInput { ProvinceCodeFrom = "NB", DistrictCodeFrom = "GV", ProvinceCodeTo = "HN", DistrictCodeTo = "HM", TransporterCode = "VT1", ModelCode = "M1", ValFee = 200 }
            ]
        }, "u1"));
        await tfSvc.CreateAsync(new MstTranspFeeCreateReq { TFVCode = "TFV%1", ProvinceCodeFrom = "NB", DistrictCodeFrom = "GV", ProvinceCodeTo = "HN", DistrictCodeTo = "HM", TransporterCode = "VT1", ModelCode = "M1", ValFee = 3_000_000m, ExpectedDays = 2 }, "u1");
        await tfSvc.CreateAsync(new MstTranspFeeCreateReq { TFVCode = "TFVX1", ProvinceCodeFrom = "NB", DistrictCodeFrom = "GV", ProvinceCodeTo = "HP", DistrictCodeTo = "HA", TransporterCode = "VT1", ModelCode = "M1", ValFee = 2_000_000m, ExpectedDays = 1 }, "u1");
        Assert.Single((await tfSvc.SearchAsync(new MstTranspFeeFilter { KeyWord = "TFV%1", FlagActive = "1" })).Items);
        Assert.Empty((await tfSvc.SearchAsync(new MstTranspFeeFilter { KeyWord = "TFV%1", FlagActive = "0" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tfSvc.CreateAsync(new MstTranspFeeCreateReq { TFVCode = "TFV%1", ProvinceCodeFrom = "NB", DistrictCodeFrom = "GV", ProvinceCodeTo = "HN", DistrictCodeTo = "HM", TransporterCode = "VT1", ModelCode = "M1", ValFee = 1 }, "u1"))).StatusCode);
        var tfUpd = await tfSvc.UpdateAsync("TFV%1", new MstTranspFeeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Single(tfUpd.Details);
        await tfSvc.DeleteAsync("TFV%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => tfSvc.DeleteAsync("TFV%1"))).StatusCode);

        // 9. MstTransporter
        await Assert.ThrowsAsync<CarDomainException>(() => trSvc.CreateAsync(new MstTransporterCreateReq { TransporterCode = "", TransporterName = "N", TransportContractNo = "C" }, "u1"));
        await trSvc.CreateAsync(new MstTransporterCreateReq { TransporterCode = "VT_1", TransporterName = "VT 1", TransportContractNo = "HD1", Address = "Ninh Bình" }, "u1");
        await trSvc.CreateAsync(new MstTransporterCreateReq { TransporterCode = "VTX1", TransporterName = "VT X", TransportContractNo = "HDX" }, "u1");
        Assert.Single((await trSvc.SearchAsync(new MstTransporterFilter { KeyWord = "VT_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => trSvc.CreateAsync(new MstTransporterCreateReq { TransporterCode = "VT_1", TransporterName = "Dup", TransportContractNo = "HD1" }, "u1"))).StatusCode);
        var trUpd = await trSvc.UpdateAsync("VT_1", new MstTransporterUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Ninh Bình", trUpd.Address);
        await trSvc.DeleteAsync("VT_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => trSvc.DeleteAsync("VT_1"))).StatusCode);

        // 10. MstTransporterCar
        await Assert.ThrowsAsync<CarDomainException>(() => tcSvc.CreateAsync(new MstTransporterCarCreateReq { TransporterCode = "VT", PlateNo = "" }, "u1"));
        await tcSvc.CreateAsync(new MstTransporterCarCreateReq { TransporterCode = "VT1", PlateNo = "35C%1" }, "u1");
        await tcSvc.CreateAsync(new MstTransporterCarCreateReq { TransporterCode = "VT1", PlateNo = "35CX1" }, "u1");
        Assert.Single((await tcSvc.SearchAsync(new MstTransporterCarFilter { KeyWord = "35C%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tcSvc.CreateAsync(new MstTransporterCarCreateReq { TransporterCode = "VT1", PlateNo = "35C%1" }, "u1"))).StatusCode);
        var tcUpd = await tcSvc.UpdateAsync("VT1", "35C%1", new MstTransporterCarUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("0", tcUpd.FlagActive);
        await tcSvc.DeleteAsync("VT1", "35C%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => tcSvc.DeleteAsync("VT1", "35C%1"))).StatusCode);

        // 11. MstTransporterDriver
        await Assert.ThrowsAsync<CarDomainException>(() => tdSvc.CreateAsync(new MstTransporterDriverCreateReq { TransporterCode = "VT1", DriverId = "D1", DriverFullName = "", DriverLicenseNo = "B2" }, "u1"));
        await tdSvc.CreateAsync(new MstTransporterDriverCreateReq { TransporterCode = "VT1", DriverId = "ID_1", DriverFullName = "Tài xế 1", DriverLicenseNo = "B2-1", DriverPhoneNo = "0901" }, "u1");
        await tdSvc.CreateAsync(new MstTransporterDriverCreateReq { TransporterCode = "VT1", DriverId = "IDX1", DriverFullName = "Tài xế X", DriverLicenseNo = "B2-X" }, "u1");
        Assert.Single((await tdSvc.SearchAsync(new MstTransporterDriverFilter { KeyWord = "ID_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => tdSvc.CreateAsync(new MstTransporterDriverCreateReq { TransporterCode = "VT1", DriverId = "ID_1", DriverFullName = "Dup", DriverLicenseNo = "B2" }, "u1"))).StatusCode);
        var tdUpd = await tdSvc.UpdateAsync("VT1", "ID_1", new MstTransporterDriverUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("0901", tdUpd.DriverPhoneNo);
        await tdSvc.DeleteAsync("VT1", "ID_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => tdSvc.DeleteAsync("VT1", "ID_1"))).StatusCode);

        // 12. MstUnitPriceAVN
        await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.CreateAsync(new MstUnitPriceAVNCreateReq { AVNCode = "A1", UnitPrice = -1 }, "u1"));
        await avnSvc.CreateAsync(new MstUnitPriceAVNCreateReq { AVNCode = "AVN%1", AVNName = "Đầu 1", UnitPrice = 8_000_000m }, "u1");
        await avnSvc.CreateAsync(new MstUnitPriceAVNCreateReq { AVNCode = "AVNX1", UnitPrice = 9_000_000m }, "u1");
        Assert.Single((await avnSvc.SearchAsync(new MstUnitPriceAVNFilter { KeyWord = "AVN%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.CreateAsync(new MstUnitPriceAVNCreateReq { AVNCode = "AVN%1", UnitPrice = 1 }, "u1"))).StatusCode);
        var avnUpd = await avnSvc.UpdateAsync("AVN%1", new MstUnitPriceAVNUpdateReq { UnitPrice = 8_500_000m }, "u2");
        Assert.Equal("Đầu 1", avnUpd.AVNName);
        await avnSvc.DeleteAsync("AVN%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => avnSvc.DeleteAsync("AVN%1"))).StatusCode);

        // 13. MstUnitPriceGPS
        await Assert.ThrowsAsync<CarDomainException>(() => gpsSvc.CreateAsync(new MstUnitPriceGPSCreateReq { ContractNo = "C1", EffStartDate = "bad", UnitPrice = 100 }, "u1"));
        await gpsSvc.CreateAsync(new MstUnitPriceGPSCreateReq { ContractNo = "GPS_1", EffStartDate = "2026-01-01", UnitPrice = 1_500_000m }, "u1");
        await gpsSvc.CreateAsync(new MstUnitPriceGPSCreateReq { ContractNo = "GPSX1", EffStartDate = "2026-01-01", UnitPrice = 1_600_000m }, "u1");
        Assert.Single((await gpsSvc.SearchAsync(new MstUnitPriceGPSFilter { KeyWord = "GPS_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => gpsSvc.CreateAsync(new MstUnitPriceGPSCreateReq { ContractNo = "GPS_1", EffStartDate = "2026-01-01", UnitPrice = 1 }, "u1"))).StatusCode);
        var gpsUpd = await gpsSvc.UpdateAsync("GPS_1", new MstUnitPriceGPSUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("2026-01-01", gpsUpd.EffStartDate);
        await gpsSvc.DeleteAsync("GPS_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => gpsSvc.DeleteAsync("GPS_1"))).StatusCode);

        // 14. MstUPAVMSpec
        await Assert.ThrowsAsync<CarDomainException>(() => avmSvc.CreateAsync(new MstUPAVMSpecCreateReq { AVMCode = "", SpecCode = "S1", UnitPrice = 100 }, "u1"));
        await avmSvc.CreateAsync(new MstUPAVMSpecCreateReq { AVMCode = "AVM%1", SpecCode = "S1", SpecDescription = "Spec 1", UnitPrice = 6_000_000m }, "u1");
        await avmSvc.CreateAsync(new MstUPAVMSpecCreateReq { AVMCode = "AVMX1", SpecCode = "S1", UnitPrice = 6_000_000m }, "u1");
        Assert.Single((await avmSvc.SearchAsync(new MstUPAVMSpecFilter { KeyWord = "AVM%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => avmSvc.CreateAsync(new MstUPAVMSpecCreateReq { AVMCode = "AVM%1", SpecCode = "S1", UnitPrice = 1 }, "u1"))).StatusCode);
        var avmUpd = await avmSvc.UpdateAsync("AVM%1", "S1", new MstUPAVMSpecUpdateReq { UnitPrice = 6_500_000m }, "u2");
        Assert.Equal("Spec 1", avmUpd.SpecDescription);
        await avmSvc.DeleteAsync("AVM%1", "S1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => avmSvc.DeleteAsync("AVM%1", "S1"))).StatusCode);
    }

    // 15..20: MstVINProductionYearActual, MstWarrantyExpires, MstWSPriceGroup, MstWSPriceGroupProvince, MstZone, MMSMstCarColor
    [Fact]
    public async Task Group3_VinYear_Warranty_WSPrice_Zone_MmsColor_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var vySvc = new MstVINProductionYearActualService(db);
        var wrSvc = new MstWarrantyExpiresService(db);
        var wgSvc = new MstWSPriceGroupService(db);
        var wgpSvc = new MstWSPriceGroupProvinceService(db);
        var znSvc = new MstZoneService(db);
        var mcSvc = new MMSMstCarColorService(db);

        // 15. MstVINProductionYearActual
        await Assert.ThrowsAsync<CarDomainException>(() => vySvc.CreateAsync(new MstVINProductionYearActualCreateReq { AssemblyStatus = "CKD", VINCharacters = "T", ProductionYear = "1800" }, "u1"));
        await vySvc.CreateAsync(new MstVINProductionYearActualCreateReq { AssemblyStatus = "CKD%1", VINCharacters = "T", ProductionYear = "2026" }, "u1");
        await vySvc.CreateAsync(new MstVINProductionYearActualCreateReq { AssemblyStatus = "CKDX1", VINCharacters = "T", ProductionYear = "2026" }, "u1");
        Assert.Single((await vySvc.SearchAsync(new MstVINProductionYearActualFilter { KeyWord = "CKD%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => vySvc.CreateAsync(new MstVINProductionYearActualCreateReq { AssemblyStatus = "CKD%1", VINCharacters = "T", ProductionYear = "2026" }, "u1"))).StatusCode);
        var vyUpd = await vySvc.UpdateAsync("CKD%1", "T", new MstVINProductionYearActualUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("2026", vyUpd.ProductionYear);
        await vySvc.DeleteAsync("CKD%1", "T");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => vySvc.DeleteAsync("CKD%1", "T"))).StatusCode);

        // 16. MstWarrantyExpires
        await Assert.ThrowsAsync<CarDomainException>(() => wrSvc.CreateAsync(new MstWarrantyExpiresCreateReq { ModelCode = "M1", WarrantyExpires = -1, WarrantyKM = 100 }, "u1"));
        await wrSvc.CreateAsync(new MstWarrantyExpiresCreateReq { ModelCode = "WR_1", mcm_ModelName = "Accent", WarrantyExpires = 60, WarrantyKM = 100000 }, "u1");
        await wrSvc.CreateAsync(new MstWarrantyExpiresCreateReq { ModelCode = "WRX1", WarrantyExpires = 36, WarrantyKM = 100000 }, "u1");
        Assert.Single((await wrSvc.SearchAsync(new MstWarrantyExpiresFilter { KeyWord = "WR_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => wrSvc.CreateAsync(new MstWarrantyExpiresCreateReq { ModelCode = "WR_1", WarrantyExpires = 60, WarrantyKM = 100000 }, "u1"))).StatusCode);
        var wrUpd = await wrSvc.UpdateAsync("WR_1", new MstWarrantyExpiresUpdateReq { WarrantyKM = 150000 }, "u2");
        Assert.Equal("Accent", wrUpd.mcm_ModelName);
        await wrSvc.DeleteAsync("WR_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => wrSvc.DeleteAsync("WR_1"))).StatusCode);

        // 17. MstWSPriceGroup
        await Assert.ThrowsAsync<CarDomainException>(() => wgSvc.CreateAsync(new MstWSPriceGroupCreateReq { WSPriceGroupCode = "", WSPriceGroupName = "N" }, "u1"));
        await wgSvc.CreateAsync(new MstWSPriceGroupCreateReq { WSPriceGroupCode = "WSP%1", WSPriceGroupName = "Miền Bắc", Remark = "MB" }, "u1");
        await wgSvc.CreateAsync(new MstWSPriceGroupCreateReq { WSPriceGroupCode = "WSPX1", WSPriceGroupName = "Miền Nam" }, "u1");
        Assert.Single((await wgSvc.SearchAsync(new MstWSPriceGroupFilter { KeyWord = "WSP%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => wgSvc.CreateAsync(new MstWSPriceGroupCreateReq { WSPriceGroupCode = "WSP%1", WSPriceGroupName = "Dup" }, "u1"))).StatusCode);
        var wgUpd = await wgSvc.UpdateAsync("WSP%1", new MstWSPriceGroupUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("MB", wgUpd.Remark);
        await wgSvc.DeleteAsync("WSP%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => wgSvc.DeleteAsync("WSP%1"))).StatusCode);

        // 18. MstWSPriceGroupProvince (+ single active province rule)
        await Assert.ThrowsAsync<CarDomainException>(() => wgpSvc.CreateAsync(new MstWSPriceGroupProvinceCreateReq { WSPriceGroupCode = "", ProvinceCode = "HN" }, "u1"));
        await wgpSvc.CreateAsync(new MstWSPriceGroupProvinceCreateReq { WSPriceGroupCode = "G_1", ProvinceCode = "HN", ProvinceName = "Hà Nội", Remark = "R1" }, "u1");
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => wgpSvc.CreateAsync(new MstWSPriceGroupProvinceCreateReq { WSPriceGroupCode = "G_2", ProvinceCode = "HN" }, "u1"))).StatusCode);
        await wgpSvc.CreateAsync(new MstWSPriceGroupProvinceCreateReq { WSPriceGroupCode = "GX1", ProvinceCode = "HP" }, "u1");
        Assert.Single((await wgpSvc.SearchAsync(new MstWSPriceGroupProvinceFilter { KeyWord = "G_1" })).Items);
        var wgpUpd = await wgpSvc.UpdateAsync("G_1", "HN", new MstWSPriceGroupProvinceUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("R1", wgpUpd.Remark);
        await wgpSvc.DeleteAsync("G_1", "HN");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => wgpSvc.DeleteAsync("G_1", "HN"))).StatusCode);

        // 19. MstZone
        await Assert.ThrowsAsync<CarDomainException>(() => znSvc.CreateAsync(new MstZoneCreateReq { ZoneCode = "", ZoneName = "N" }, "u1"));
        await znSvc.CreateAsync(new MstZoneCreateReq { ZoneCode = "ZN%1", ZoneName = "Vùng 1" }, "u1");
        await znSvc.CreateAsync(new MstZoneCreateReq { ZoneCode = "ZNX1", ZoneName = "Vùng X" }, "u1");
        Assert.Single((await znSvc.SearchAsync(new MstZoneFilter { KeyWord = "ZN%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => znSvc.CreateAsync(new MstZoneCreateReq { ZoneCode = "ZN%1", ZoneName = "Dup" }, "u1"))).StatusCode);
        var znUpd = await znSvc.UpdateAsync("ZN%1", new MstZoneUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Vùng 1", znUpd.ZoneName);
        await znSvc.DeleteAsync("ZN%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => znSvc.DeleteAsync("ZN%1"))).StatusCode);

        // 20. MMSMstCarColor
        await Assert.ThrowsAsync<CarDomainException>(() => mcSvc.CreateAsync(new MMSMstCarColorCreateReq { ModelCode = "M1", ColorCode = "" }, "u1"));
        await mcSvc.CreateAsync(new MMSMstCarColorCreateReq { ModelCode = "M1", ColorCode = "CLR_1", Color_VN_Combined = "Trắng/Đen" }, "u1");
        await mcSvc.CreateAsync(new MMSMstCarColorCreateReq { ModelCode = "M1", ColorCode = "CLRX1", Color_VN_Combined = "Đỏ" }, "u1");
        Assert.Single((await mcSvc.SearchAsync(new MMSMstCarColorFilter { KeyWord = "CLR_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => mcSvc.CreateAsync(new MMSMstCarColorCreateReq { ModelCode = "M1", ColorCode = "CLR_1" }, "u1"))).StatusCode);
        var mcUpd = await mcSvc.UpdateAsync("M1", "CLR_1", new MMSMstCarColorUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Trắng/Đen", mcUpd.Color_VN_Combined);
        await mcSvc.DeleteAsync("M1", "CLR_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => mcSvc.DeleteAsync("M1", "CLR_1"))).StatusCode);
    }

    // 21..26: MMSMstCarModel, MMSMstCarSpec, MMSMstMnfPlOrderType, SysGroup, SysUser (+ zero secret leak), ZTempMstProvince + W18 fix #5
    [Fact]
    public async Task Group4_MmsModel_MmsSpec_MmsOrdType_SysGroup_SysUser_ZTempProvince_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var mmSvc = new MMSMstCarModelService(db);
        var msSvc = new MMSMstCarSpecService(db);
        var moSvc = new MMSMstMnfPlOrderTypeService(db);
        var sgSvc = new SysGroupService(db);
        var suSvc = new SysUserService(db);
        var zpSvc = new ZTempMstProvinceService(db);

        // 21. MMSMstCarModel
        await Assert.ThrowsAsync<CarDomainException>(() => mmSvc.CreateAsync(new MMSMstCarModelCreateReq { ModelCode = "", ModelName = "N" }, "u1"));
        await mmSvc.CreateAsync(new MMSMstCarModelCreateReq { ModelCode = "MOD%1", ModelName = "Accent", SegmentType = "B" }, "u1");
        await mmSvc.CreateAsync(new MMSMstCarModelCreateReq { ModelCode = "MODX1", ModelName = "Creta" }, "u1");
        Assert.Single((await mmSvc.SearchAsync(new MMSMstCarModelFilter { KeyWord = "MOD%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => mmSvc.CreateAsync(new MMSMstCarModelCreateReq { ModelCode = "MOD%1", ModelName = "Dup" }, "u1"))).StatusCode);
        var mmUpd = await mmSvc.UpdateAsync("MOD%1", new MMSMstCarModelUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("B", mmUpd.SegmentType);
        await mmSvc.DeleteAsync("MOD%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => mmSvc.DeleteAsync("MOD%1"))).StatusCode);

        // 22. MMSMstCarSpec
        await Assert.ThrowsAsync<CarDomainException>(() => msSvc.CreateAsync(new MMSMstCarSpecCreateReq { SpecCode = "", SpecDescription = "D", ModelCode = "M1" }, "u1"));
        await msSvc.CreateAsync(new MMSMstCarSpecCreateReq { SpecCode = "SPC_1", SpecDescription = "Standard", ModelCode = "M1" }, "u1");
        await msSvc.CreateAsync(new MMSMstCarSpecCreateReq { SpecCode = "SPCX1", SpecDescription = "High", ModelCode = "M1" }, "u1");
        Assert.Single((await msSvc.SearchAsync(new MMSMstCarSpecFilter { KeyWord = "SPC_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => msSvc.CreateAsync(new MMSMstCarSpecCreateReq { SpecCode = "SPC_1", SpecDescription = "Dup", ModelCode = "M1" }, "u1"))).StatusCode);
        var msUpd = await msSvc.UpdateAsync("SPC_1", new MMSMstCarSpecUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Standard", msUpd.SpecDescription);
        await msSvc.DeleteAsync("SPC_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => msSvc.DeleteAsync("SPC_1"))).StatusCode);

        // 23. MMSMstMnfPlOrderType
        await Assert.ThrowsAsync<CarDomainException>(() => moSvc.CreateAsync(new MMSMstMnfPlOrderTypeCreateReq { OrdType = "", OrdTypeName = "N" }, "u1"));
        await moSvc.CreateAsync(new MMSMstMnfPlOrderTypeCreateReq { OrdType = "ORD%1", OrdTypeName = "Kế hoạch tháng" }, "u1");
        await moSvc.CreateAsync(new MMSMstMnfPlOrderTypeCreateReq { OrdType = "ORDX1", OrdTypeName = "Bổ sung" }, "u1");
        Assert.Single((await moSvc.SearchAsync(new MMSMstMnfPlOrderTypeFilter { KeyWord = "ORD%1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => moSvc.CreateAsync(new MMSMstMnfPlOrderTypeCreateReq { OrdType = "ORD%1", OrdTypeName = "Dup" }, "u1"))).StatusCode);
        var moUpd = await moSvc.UpdateAsync("ORD%1", new MMSMstMnfPlOrderTypeUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Kế hoạch tháng", moUpd.OrdTypeName);
        await moSvc.DeleteAsync("ORD%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => moSvc.DeleteAsync("ORD%1"))).StatusCode);

        // 24. SysGroup (+ SysAccess + SysUserInGroup)
        await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.CreateAsync(new SysGroupCreateReq { GroupCode = "", GroupName = "N" }, "u1"));
        var sg = await sgSvc.CreateAsync(new SysGroupCreateReq
        {
            GroupCode = "GRP%1", GroupName = "Nhóm 1", BizUserType = "MAIN.HQ", PartnerCode = "WEBHTC",
            Accesses = [new SysGroupAccessInput { ObjectCode = "MNU_ORDER", so_ObjectName = "Đơn hàng" }],
            UsersInGroup = [new SysGroupUserInput { UserCode = "u%1@test.local", su_UserName = "User 1" }]
        }, "u1");
        Assert.Single(sg.Accesses);
        Assert.Single(sg.UsersInGroup);
        await sgSvc.CreateAsync(new SysGroupCreateReq { GroupCode = "GRPX1", GroupName = "Nhóm X" }, "u1");
        Assert.Single((await sgSvc.SearchAsync(new SysGroupFilter { KeyWord = "GRP%1" })).Items);
        Assert.Single(await sgSvc.GetMapSysObjectAsync("GRP%1"));
        Assert.Single(await sgSvc.GetMapSysUserAsync("GRP%1"));
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.CreateAsync(new SysGroupCreateReq { GroupCode = "GRP%1", GroupName = "Dup" }, "u1"))).StatusCode);
        var sgUpd = await sgSvc.UpdateAsync("GRP%1", new SysGroupUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Nhóm 1", sgUpd.GroupName);
        Assert.Single(sgUpd.Accesses);

        // 25. SysUser (+ JSON never leaks UserPassword or VerificationCode + UpdateUserPassword + PartnerCode/FlagHQ/ZoneCode + 5 filters)
        await Assert.ThrowsAsync<CarDomainException>(() => suSvc.CreateAsync(new SysUserCreateReq { UserCode = "u1", UserName = "U1", UserPassword = "" }, "u1"));
        var su = await suSvc.CreateAsync(new SysUserCreateReq { UserCode = "u%1@test.local", UserName = "Nguyễn A", UserPassword = "MySecretPassword!123", DealerCode = "DL001", BankCode = "TCB", TransporterCode = "VT01", InsCompanyCode = "PVI", PartnerCode = "WEBHTC", FlagHQ = "1", ZoneCode = "MB", PhoneNo = "0909" }, "u1");
        var suJson = JsonSerializer.Serialize(su);
        Assert.DoesNotContain("MySecretPassword", suJson);
        Assert.DoesNotContain("UserPassword", suJson);
        Assert.DoesNotContain("VerificationCode", suJson);
        Assert.NotEqual("MySecretPassword!123", su.UserPassword);
        Assert.Equal("WEBHTC", su.PartnerCode);
        Assert.Equal("1", su.FlagHQ);
        Assert.Equal("MB", su.ZoneCode);
        Assert.Single(await suSvc.GetGroupsByUserCodeAsync("u%1@test.local"));
        Assert.Single(await suSvc.GetObjectsByUserCodeAsync("u%1@test.local"));
        await suSvc.CreateAsync(new SysUserCreateReq { UserCode = "ux1@test.local", UserName = "User X", UserPassword = "P1" }, "u1");
        Assert.Single((await suSvc.SearchAsync(new SysUserFilter { KeyWord = "u%1", UserCode = "u%1", UserName = "Nguyễn A", BankCode = "TCB", TransporterCode = "VT01", InsCompanyCode = "PVI" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => suSvc.CreateAsync(new SysUserCreateReq { UserCode = "u%1@test.local", UserName = "Dup", UserPassword = "P1" }, "u1"))).StatusCode);
        await Assert.ThrowsAsync<CarDomainException>(() => suSvc.UpdateUserPasswordAsync("u%1@test.local", new SysUserChangePasswordReq { OldPassword = "WRONG", NewPassword = "NewPass!456" }, "u2"));
        await suSvc.UpdateUserPasswordAsync("u%1@test.local", new SysUserChangePasswordReq { OldPassword = "MySecretPassword!123", NewPassword = "NewPass!456" }, "u2");
        var suUpd = await suSvc.UpdateAsync("u%1@test.local", new SysUserUpdateReq { FlagActive = "0", ZoneCode = "MN" }, "u2");
        Assert.Equal("0909", suUpd.PhoneNo);
        Assert.Equal("MN", suUpd.ZoneCode);
        await suSvc.DeleteAsync("u%1@test.local");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => suSvc.DeleteAsync("u%1@test.local"))).StatusCode);
        await sgSvc.DeleteAsync("GRP%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => sgSvc.DeleteAsync("GRP%1"))).StatusCode);

        // 26. ZTempMstProvince
        await Assert.ThrowsAsync<CarDomainException>(() => zpSvc.CreateAsync(new ZTempMstProvinceCreateReq { ProvinceCode = "", ProvinceName = "N" }, "u1"));
        await zpSvc.CreateAsync(new ZTempMstProvinceCreateReq { ProvinceCode = "PR_1", AreaCode = "MB", ProvinceName = "Hà Nội" }, "u1");
        await zpSvc.CreateAsync(new ZTempMstProvinceCreateReq { ProvinceCode = "PRX1", ProvinceName = "Hải Phòng" }, "u1");
        Assert.Single((await zpSvc.SearchAsync(new ZTempMstProvinceFilter { KeyWord = "PR_1" })).Items);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => zpSvc.CreateAsync(new ZTempMstProvinceCreateReq { ProvinceCode = "PR_1", ProvinceName = "Dup" }, "u1"))).StatusCode);
        var zpUpd = await zpSvc.UpdateAsync("PR_1", new ZTempMstProvinceUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("MB", zpUpd.AreaCode);
        await zpSvc.DeleteAsync("PR_1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => zpSvc.DeleteAsync("PR_1"))).StatusCode);

        // W18 fix #5: MstSalesManCertificate với master data -> check tồn tại + cập nhật MstSalesMan.CertificateCode theo EffStartCertificate mới nhất
        db.MstDepartments.Add(new MstDepartment { DepartmentCode = "SALES", DepartmentName = "Kinh doanh" });
        db.MstSalesManTypeCertificates.Add(new MstSalesManTypeCertificate { DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT-OLD", CertificateName = "Cũ" });
        db.MstSalesManTypeCertificates.Add(new MstSalesManTypeCertificate { DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT-NEW", CertificateName = "Mới" });
        db.MstSalesMen.Add(new MstSalesMan { SMCode = "SM01", SMHyundaiCode = "HYU-01", DealerCode = "DL001", SMName = "NV 1", IdentityCardNo = "001", DepartmentCode = "SALES", SMType = "TVBH" });
        await db.SaveChangesAsync();

        var smcSvc = new MstSalesManCertificateService(db);
        await Assert.ThrowsAsync<CarDomainException>(() => smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCode = "SM01", DepartmentCode = "BAD", SMType = "TVBH", CertificateCode = "CERT-OLD", EffStartCertificate = new DateTime(2025, 1, 1) }, "u1"));
        await smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCerNo = "C-OLD", SMCode = "SM01", DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT-OLD", EffStartCertificate = new DateTime(2025, 1, 1) }, "u1");
        await smcSvc.CreateAsync(new MstSalesManCertificateCreateReq { SMCerNo = "C-NEW", SMCode = "SM01", DepartmentCode = "SALES", SMType = "TVBH", CertificateCode = "CERT-NEW", EffStartCertificate = new DateTime(2026, 1, 1) }, "u1");
        var smRefreshed = await db.MstSalesMen.AsNoTracking().FirstAsync(x => x.SMCode == "SM01");
        Assert.Equal("CERT-NEW", smRefreshed.CertificateCode);

        // MstTrainingDtl check tồn tại MstSalesMen khi bảng có dữ liệu
        var trCheckSvc = new MstTrainingService(db);
        var trdCheckSvc = new MstTrainingDtlService(db);
        await trCheckSvc.CreateAsync(new MstTrainingCreateReq { TrainingCode = "TR-SM", TrainingUserCode = "TU-SM", TrainingName = "Check SM", TrainingDepartment = "SALES", DealerCode = "DL001", Trainer = "NOIBO", TrainerName = "GV" }, "u1");
        var exBadSm = await Assert.ThrowsAsync<CarDomainException>(() => trdCheckSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingCode = "TR-SM", SMHyundaiCode = "NO_SUCH_SM", OrganizeDate = "2026-03-01", Place = "HN" }, "u1"));
        Assert.Equal("ErrHTC.MstTrainingDtlCreateHQ_SMHyundaiCodeNotExist", exBadSm.ErrorCode);
        await trdCheckSvc.CreateAsync(new MstTrainingDtlCreateReq { TrainingDtlCode = "TD-SM-OK", TrainingCode = "TR-SM", SMHyundaiCode = "HYU-01", OrganizeDate = "2026-03-01", Place = "HN" }, "u1");
    }

    // Mục 6: OrdSalesOrder.UpdateStatusHQ (FlagPmtDelayDone batch update trên CarCar + check quyền đại lý + ExecTxAsync)
    [Fact]
    public async Task FinalPolish_OrdSalesOrderUpdateStatusHQ_BatchFlagPmtDelayDone()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        db.MstDealers.Add(new MstDealer { DealerCode = "DL-MB", DealerName = "Đại lý MB", BUCode = "BU1.DLMB", BUPattern = "BU1%", FlagActive = "1" });
        db.MstDealers.Add(new MstDealer { DealerCode = "DL-MN", DealerName = "Đại lý MN", BUCode = "BU2.DLMN", BUPattern = "BU2%", FlagActive = "1" });
        db.CarCars.Add(new CarCar { CarId = "CAR-01", DealerCode = "DL-MB", ModelCode = "M1", SpecCode = "S1", ColorCode = "C1", FlagActive = "1", FlagPmtDelayDone = "0" });
        db.CarCars.Add(new CarCar { CarId = "CAR-02", DealerCode = "DL-MN", ModelCode = "M1", SpecCode = "S1", ColorCode = "C1", FlagActive = "1", FlagPmtDelayDone = "0" });
        db.CarCars.Add(new CarCar { CarId = "CAR-INACTIVE", DealerCode = "DL-MB", ModelCode = "M1", SpecCode = "S1", ColorCode = "C1", FlagActive = "0", FlagPmtDelayDone = "0" });
        await db.SaveChangesAsync();

        var svc = new OrdSalesOrderStatusHqService(db);

        // Negative: empty / invalid flag / duplicate / not found / inactive / dealer access denied
        var exEmpty = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq(), "hq_admin"));
        Assert.Equal("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_Input_CarTblNotFound", exEmpty.ErrorCode);

        var exFlag = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq { CarId = "CAR-01", FlagPmtDelayDone = "9" }, "hq_admin"));
        Assert.Equal("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_InvalidFlagPmtDelayDone", exFlag.ErrorCode);

        var exDup = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq
        {
            Items =
            [
                new OrdSalesOrderUpdateStatusHqItem { CarId = "CAR-01", FlagPmtDelayDone = "1" },
                new OrdSalesOrderUpdateStatusHqItem { CarId = "CAR-01", FlagPmtDelayDone = "0" }
            ]
        }, "hq_admin"));
        Assert.Equal("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_DuplicateCarId", exDup.ErrorCode);

        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq { CarId = "CAR-NONE", FlagPmtDelayDone = "1" }, "hq_admin"));
        Assert.Equal(404, ex404.StatusCode);
        Assert.Equal("ErridNDMSSales.CommonAppData_CarCarIdNotFound", ex404.ErrorCode);

        var exInact = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq { CarId = "CAR-INACTIVE", FlagPmtDelayDone = "1" }, "hq_admin"));
        Assert.Equal("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", exInact.ErrorCode);

        var exDenied = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq
        {
            UserBUPattern = "BU1%",
            Items =
            [
                new OrdSalesOrderUpdateStatusHqItem { CarId = "CAR-01", FlagPmtDelayDone = "1" },
                new OrdSalesOrderUpdateStatusHqItem { CarId = "CAR-02", FlagPmtDelayDone = "1" }
            ]
        }, "user_bu1"));
        Assert.Equal(403, exDenied.StatusCode);
        Assert.Equal("ErridNDMSSales.CommonAppData_MstDealerCannotAccessData", exDenied.ErrorCode);
        // Atomic rollback check: CAR-01 must still be "0" after CAR-02 failed
        Assert.Equal("0", (await db.CarCars.AsNoTracking().FirstAsync(x => x.CarId == "CAR-01")).FlagPmtDelayDone);

        // Positive batch update with HQ access
        var res = await svc.UpdateStatusHQAsync(new OrdSalesOrderUpdateStatusHqReq
        {
            Items =
            [
                new OrdSalesOrderUpdateStatusHqItem { CarId = "CAR-01", FlagPmtDelayDone = "1" },
                new OrdSalesOrderUpdateStatusHqItem { CarId = "CAR-02", FlagPmtDelayDone = "1" }
            ]
        }, "hq_admin");
        Assert.Equal(2, res.UpdatedCount);
        Assert.Equal("1", (await db.CarCars.AsNoTracking().FirstAsync(x => x.CarId == "CAR-01")).FlagPmtDelayDone);
        Assert.Equal("1", (await db.CarCars.AsNoTracking().FirstAsync(x => x.CarId == "CAR-02")).FlagPmtDelayDone);
    }

    // 27. MstLoaiThung (Mst_LoaiThung — MstLoaiThungController .cs)
    [Fact]
    public async Task FinalPolish_MstLoaiThung_FullCrud()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var ltSvc = new MstLoaiThungService(db);

        await Assert.ThrowsAsync<CarDomainException>(() => ltSvc.CreateAsync(new MstLoaiThungCreateReq { LoaiThung = "", TenLoaiThung = "X" }, "u1"));
        await ltSvc.CreateAsync(new MstLoaiThungCreateReq { LoaiThung = "THUNG%1", TenLoaiThung = "Thùng kín" }, "u1");
        await ltSvc.CreateAsync(new MstLoaiThungCreateReq { LoaiThung = "THUNGX1", TenLoaiThung = "Thùng bạt" }, "u1");
        Assert.Single((await ltSvc.SearchAsync(new MstLoaiThungFilter { KeyWord = "THUNG%1" })).Items);
        Assert.Equal(2, (await ltSvc.GetAllActiveAsync()).Count);
        Assert.Equal(409, (await Assert.ThrowsAsync<CarDomainException>(() => ltSvc.CreateAsync(new MstLoaiThungCreateReq { LoaiThung = "THUNG%1", TenLoaiThung = "Dup" }, "u1"))).StatusCode);
        var ltUpd = await ltSvc.UpdateAsync("THUNG%1", new MstLoaiThungUpdateReq { FlagActive = "0" }, "u2");
        Assert.Equal("Thùng kín", ltUpd.TenLoaiThung);
        Assert.Equal("0", ltUpd.FlagActive);
        await ltSvc.DeleteAsync("THUNG%1");
        Assert.Equal(404, (await Assert.ThrowsAsync<CarDomainException>(() => ltSvc.DeleteAsync("THUNG%1"))).StatusCode);
    }
}
