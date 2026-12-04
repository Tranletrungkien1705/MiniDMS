using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests phủ toàn bộ Wave 1 (Car_VIN & Car_Car) và các mục Audit Fix Queue:
/// - Partial PUT không wipe cột
/// - Car_VIN: UpdateXnkInfo (DocumentsStatus='P', StorageCodeInit, CQExpectedDate, TaxPaymentDate, 3 side-effect CODate), UpdateXnkUnitPrice (HasValue kể cả 0), ModelCode exact IN
/// - Car_Car: UnmapVin side-effect lên Car_VIN + MapVINType='NONE', UpdateSpecMulti guards, CancelCar guards, UpdateStatus TypeStatus ('TTC'/'CPTC'), FlagEarlyCancel='0'
/// </summary>
public class CarWave1AuditTests
{
    private static (AppDbContext db, ICarVinService vinSvc, ICarCarService carSvc, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        db.SaveChanges();
        return (db, new CarVinService(db), new CarCarService(db), conn);
    }

    [Fact]
    public async Task CarVin_PatchByVin_DoesNotWipeOmittedFields()
    {
        var (_, vinSvc, _, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST900001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                PackingListNo = "PL-2026-01",
                StorageCodeCurrent = "KHO-NB",
                TCGUnitPrice = 450_000_000m,
                DocumentsStatus = "P",
                Remark = "Ghi chú gốc"
            }, "tester");

            var patched = await vinSvc.PatchByVinAsync("RLUGT41DBST900001", new CarVinPatchReq
            {
                Remark = "Đã sửa ghi chú"
            }, "tester2");

            Assert.Equal("Đã sửa ghi chú", patched.Remark);
            Assert.Equal("PL-2026-01", patched.PackingListNo);
            Assert.Equal("KHO-NB", patched.StorageCodeCurrent);
            Assert.Equal(450_000_000m, patched.TCGUnitPrice);
            Assert.Equal("BN7I-CKD", patched.ModelCode);
        }
    }

    [Fact]
    public async Task CarVin_UpdateXnkInfo_EnforcesDocumentsStatusP_AndAppliesCoDateSideEffects()
    {
        var (_, vinSvc, _, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST900002",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                PackingListNo = "PL-2026-02",
                DocumentsStatus = "P",
                TaxPaymentDate = new DateTime(2026, 1, 1)
            }, "tester");

            var updated = await vinSvc.UpdateXnkInfoAsync([
                new CarVinUpdateXnkInfoItem(
                    VIN: "RLUGT41DBST900002",
                    StoreDate: new DateTime(2026, 5, 1),
                    CQStartDate: new DateTime(2026, 5, 2),
                    CQEndDate: new DateTime(2026, 5, 3),
                    CustomsClearanceDate: new DateTime(2026, 5, 4),
                    CODate: new DateTime(2026, 5, 5),
                    Remark: "CO hoàn tất",
                    StorageCodeInit: "KHO-HP",
                    CQExpectedDate: new DateTime(2026, 5, 3),
                    CONo: "CO-2026-888")
            ], "tester");

            Assert.Equal(1, updated);
            var after = await vinSvc.GetByVinAsync("RLUGT41DBST900002");
            Assert.NotNull(after);
            Assert.Equal("KHO-HP", after!.StorageCodeInit);
            Assert.Equal("KHO-HP", after.StorageCodeCurrent);
            Assert.Equal(new DateTime(2026, 5, 3), after.CQExpectedDate);
            // Luôn cập nhật TaxPaymentDate = CQStartDate (kể cả đã có giá trị cũ)
            Assert.Equal(new DateTime(2026, 5, 2), after.TaxPaymentDate);
            // 3 side-effect khi CODate != null
            Assert.Equal("A", after.DocumentsStatus);
            Assert.Equal("A", after.StatusMortageEnd);
            Assert.NotNull(after.LogDateTimeStatusMortageEnd);
            Assert.NotNull(after.DRFullDocDate);

            // Lần gọi thứ 2 phải bị chặn vì DocumentsStatus đã chuyển 'A' != 'P'
            var ex = await Assert.ThrowsAsync<CarDomainException>(() => vinSvc.UpdateXnkInfoAsync([
                new CarVinUpdateXnkInfoItem("RLUGT41DBST900002", null, null, null, null, null, "Retry")
            ], "tester"));
            Assert.Equal("ErridNDMSSales.Car_VIN_UpdateMulti_InvalidDocumentsStatus", ex.ErrorCode);
        }
    }

    [Fact]
    public async Task CarVin_UpdateXnkUnitPrice_BlocksNullifyingExistingZeroPrice_AndModelCodeExactIn()
    {
        var (_, vinSvc, _, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin { VIN = "VIN-ZERO-001", ModelCode = "BN7I-CKD", TCGUnitPrice = 0m }, "t");
            await vinSvc.CreateAsync(new CarVin { VIN = "VIN-PARTIAL-002", ModelCode = "BN7I-CKD-EXT" }, "t");

            var ex = await Assert.ThrowsAsync<CarDomainException>(() =>
                vinSvc.UpdateXnkUnitPriceAsync([new CarVinUpdateXnkPriceItem("VIN-ZERO-001", null, "0")], "t"));
            Assert.Equal("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_InputCarVINTbl_TCGUnitPriceInvalid", ex.ErrorCode);

            // ModelCode 1 giá trị phải dùng exact IN (không match BN7I-CKD-EXT)
            var found = await vinSvc.SearchAsync(new CarVinSearchFilter { ModelCode = "BN7I-CKD" });
            Assert.Single(found.Items);
            Assert.Equal("VIN-ZERO-001", found.Items[0].VIN);
        }
    }

    [Fact]
    public async Task CarCar_UnmapVin_ResetsLinkedCarVinAndMapVinType()
    {
        var (_, vinSvc, carSvc, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST900010",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                StorageCodeCurrent = "KHO-NB",
                MortageEndDate = new DateTime(2026, 6, 1),
                FlagisHTC = "1"
            }, "t");
            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-UNMAP-001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                UnitPriceActual = 500_000_000m
            }, "t");

            await carSvc.MapVinAsync([new MapVinPairReq("CAR-UNMAP-001", "RLUGT41DBST900010")], "t");
            await carSvc.UnmapVinAsync(["CAR-UNMAP-001"], "t");

            var carRow = await carSvc.GetByCarIdAsync("CAR-UNMAP-001");
            var vinRow = await vinSvc.GetByVinAsync("RLUGT41DBST900010");
            Assert.Null(carRow!.Car.VIN);
            Assert.Equal("NONE", carRow.Car.MapVINType);
            Assert.Null(vinRow!.MortageEndDate);
            Assert.Equal("0", vinRow.FlagisHTC);
        }
    }

    [Fact]
    public async Task CarCar_Guards_UpdateSpecMulti_CancelCar_UpdateStatusTypeMode_EarlyCancelFilter_AndPatch()
    {
        var (_, vinSvc, carSvc, conn) = NewEnv();
        using (conn)
        {
            await vinSvc.CreateAsync(new CarVin { VIN = "RLUGT41DBST900020", ModelCode = "BN7I-CKD" }, "t");
            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-GUARD-001",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                SpecCode = "SPEC-A",
                ColorCode = "R2P",
                UnitPriceActual = 500_000_000m,
                DepositDutyEndDate = DateTime.Today.AddDays(3), // <= Today + 7
                FlagEarlyCancel = "0",
                CPTCStatus = "0",
                TTCStatus = "0"
            }, "t");

            // Filter FlagEarlyCancel='0' phải loại xe có DepositDutyEndDate <= Today + 7
            var nonEarly = await carSvc.SearchAsync(new CarCarSearchFilter { FlagEarlyCancel = "0" });
            Assert.Empty(nonEarly.Items);

            // Partial PUT không wipe ColorCode / UnitPriceActual
            var patched = await carSvc.PatchByCarIdAsync("CAR-GUARD-001", new CarCarPatchReq { Remark = "Patch OK" }, "t");
            Assert.Equal("Patch OK", patched.Remark);
            Assert.Equal("R2P", patched.ColorCode);
            Assert.Equal(500_000_000m, patched.UnitPriceActual);

            // UpdateStatus độc lập theo TypeStatus='TTC' không đụng CPTCStatus
            await carSvc.UpdateStatusAsync([new UpdateStatusItemReq("CAR-GUARD-001", null, "1", "TTC")], "t");
            var st1 = (await carSvc.GetByCarIdAsync("CAR-GUARD-001"))!.Car;
            Assert.Equal("0", st1.CPTCStatus);
            Assert.Equal("1", st1.TTCStatus);

            // Map VIN → UpdateSpecMulti bị chặn CommonAppData_CarVINNotFree
            await carSvc.MapVinAsync([new MapVinPairReq("CAR-GUARD-001", "RLUGT41DBST900020")], "t");
            var exSpecVin = await Assert.ThrowsAsync<CarDomainException>(() =>
                carSvc.UpdateSpecMultiAsync([new UpdateSpecItemReq("CAR-GUARD-001", "SPEC-B")], "t"));
            Assert.Equal("ErridNDMSSales.CommonAppData_CarVINNotFree", exSpecVin.ErrorCode);

            await carSvc.UnmapVinAsync(["CAR-GUARD-001"], "t");
            await carSvc.DisableMapVinAsync("CAR-GUARD-001", "t");

            // Khóa FlagAllowChangeVIN='0' → UpdateSpecMulti bị chặn CommonAppData_CarInvalidFlagAllowChangeVIN
            var exSpecLock = await Assert.ThrowsAsync<CarDomainException>(() =>
                carSvc.UpdateSpecMultiAsync([new UpdateSpecItemReq("CAR-GUARD-001", "SPEC-B")], "t"));
            Assert.Equal("ErridNDMSSales.CommonAppData_CarInvalidFlagAllowChangeVIN", exSpecLock.ErrorCode);

            // CancelCar với loại hủy sai → Car_Car_Cancel_InvalidCarCancelType
            var exType = await Assert.ThrowsAsync<CarDomainException>(() =>
                carSvc.CancelCarAsync(new CancelCarReq("CAR-GUARD-001", "BAD", "test"), "t"));
            Assert.Equal("ErridNDMSSales.Car_Car_Cancel_InvalidCarCancelType", exType.ErrorCode);

            // CancelCar khi PaymentStatus != 'P' → CommonAppData_CarInvalidPaymentStatus
            await carSvc.PatchByCarIdAsync("CAR-GUARD-001", new CarCarPatchReq { PaymentStatus = "F" }, "t");
            var exPmt = await Assert.ThrowsAsync<CarDomainException>(() =>
                carSvc.CancelCarAsync(new CancelCarReq("CAR-GUARD-001", "ED", "test"), "t"));
            Assert.Equal("ErridNDMSSales.CommonAppData_CarInvalidPaymentStatus", exPmt.ErrorCode);

            // CancelCar khi DeliveryStatus != 'N' → CommonAppData_CarInvalidDeliveryStatus
            await carSvc.PatchByCarIdAsync("CAR-GUARD-001", new CarCarPatchReq { PaymentStatus = "P", DeliveryStatus = "A" }, "t");
            var exDlv = await Assert.ThrowsAsync<CarDomainException>(() =>
                carSvc.CancelCarAsync(new CancelCarReq("CAR-GUARD-001", "ED", "test"), "t"));
            Assert.Equal("ErridNDMSSales.CommonAppData_CarInvalidDeliveryStatus", exDlv.ErrorCode);
        }
    }

    [Fact]
    public async Task CarVin_UpdateXnkInfo_EnforcesStorageCodeInitGuards_AndCoNoForStatusMortageEnd()
    {
        var (_, vinSvc, _, conn) = NewEnv();
        using (conn)
        {
            // Guard 1: VIN đã có StorageCodeInit='KHO-NB' → đổi sang 'KHO-HP' phải chặn Car_VIN_UpdateMulti_VINBeInStorage
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST900099",
                ModelCode = "BN7I-CKD",
                PackingListNo = "PL-2026-99",
                DocumentsStatus = "P",
                StorageCodeInit = "KHO-NB"
            }, "t");

            var exStorageChange = await Assert.ThrowsAsync<CarDomainException>(() => vinSvc.UpdateXnkInfoAsync([
                new CarVinUpdateXnkInfoItem("RLUGT41DBST900099", new DateTime(2026, 5, 1), null, null, null, null, null, StorageCodeInit: "KHO-HP")
            ], "t"));
            Assert.Equal("ErridNDMSSales.Car_VIN_UpdateMulti_VINBeInStorage", exStorageChange.ErrorCode);

            // Guard 2: VIN chưa có StorageCodeInit mà truyền CODate → chặn Car_VIN_UpdateMulti_InvalidStorageCodeInit
            await vinSvc.CreateAsync(new CarVin
            {
                VIN = "RLUGT41DBST900098",
                ModelCode = "BN7I-CKD",
                PackingListNo = "PL-2026-98",
                DocumentsStatus = "P"
            }, "t");

            var exNoInit = await Assert.ThrowsAsync<CarDomainException>(() => vinSvc.UpdateXnkInfoAsync([
                new CarVinUpdateXnkInfoItem("RLUGT41DBST900098", new DateTime(2026, 5, 1), new DateTime(2026, 5, 2), new DateTime(2026, 5, 3), new DateTime(2026, 5, 4), new DateTime(2026, 5, 5), null)
            ], "t"));
            Assert.Equal("ErridNDMSSales.Car_VIN_UpdateMulti_InvalidStorageCodeInit", exNoInit.ErrorCode);

            // Có CODate + StorageCodeInit nhưng CONo rỗng → DocumentsStatus='A', StatusMortageEnd KHÔNG đổi sang 'A'
            await vinSvc.UpdateXnkInfoAsync([
                new CarVinUpdateXnkInfoItem("RLUGT41DBST900098", new DateTime(2026, 5, 1), new DateTime(2026, 5, 2), new DateTime(2026, 5, 3), new DateTime(2026, 5, 4), new DateTime(2026, 5, 5), null, StorageCodeInit: "KHO-NB", CONo: "")
            ], "t");
            var after = await vinSvc.GetByVinAsync("RLUGT41DBST900098");
            Assert.Equal("A", after!.DocumentsStatus);
            Assert.NotEqual("A", after.StatusMortageEnd);
        }
    }
}
