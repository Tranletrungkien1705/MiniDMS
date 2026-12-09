using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 12 (8 cụm tiếp theo 2023.3.DMS.Sales):
/// StoTranspReqNB, StoTranspReqTH, SPLSPSupportRetail, HRSalesManViolate,
/// MngQuota, MngDeviceCar, MMSMnfPlOrder, MMSQCDocReq.
/// </summary>
public class Wave12Tests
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

    private static void SeedVinAndCar(AppDbContext db, string vin, string carId, string dealerCode = "DL01")
    {
        if (!db.CarVins.Any(v => v.VIN == vin))
        {
            db.CarVins.Add(new CarVin
            {
                VIN = vin,
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "ENG-" + vin[^4..],
                StorageCodeCurrent = "KHO-NB",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC
            });
        }
        if (!db.CarCars.Any(c => c.CarId == carId))
        {
            db.CarCars.Add(new CarCar
            {
                CarId = carId,
                VIN = vin,
                DealerCode = dealerCode,
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "PW6",
                SpecDescription = "Accent 1.5 AT",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                PaymentStatus = CarCarConst.Stage.Approved,
                CreatedDate = DateTime.UtcNow
            });
        }
        db.SaveChanges();
    }

    // ────────────────────────────────────────────────────────────────
    // 1. StoTranspReqNB (YCVT điều chuyển nội bộ — STORAGEREARRANGE)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task StoTranspReqNB_Lifecycle_DeleteDtl_LoadBBGN_And_Guards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        SeedVinAndCar(db, "KMHNB000000000001", "CAR-NB-01");
        SeedVinAndCar(db, "KMHNB000000000002", "CAR-NB-02");
        db.StoStorageRearranges.Add(new StoStorageRearrange
        {
            StorageRearrangeNo = "DCK-2606-001",
            RearrangeStatus = StoStorageRearrangeConst.Status.Approved2,
            CreatedBy = "seed",
            LogLUBy = "seed",
            Details =
            [
                new StoStorageRearrangeDetail
                {
                    StorageRearrangeNo = "DCK-2606-001",
                    VIN = "KMHNB000000000001",
                    StorageCodeFrom = "KHO-NB",
                    StorageCodeTo = "KHO-MN",
                    RearrangeDtlStatus = StoStorageRearrangeConst.Status.Approved2
                },
                new StoStorageRearrangeDetail
                {
                    StorageRearrangeNo = "DCK-2606-001",
                    VIN = "KMHNB000000000002",
                    StorageCodeFrom = "KHO-NB",
                    StorageCodeTo = "KHO-MN",
                    RearrangeDtlStatus = StoStorageRearrangeConst.Status.Approved2
                }
            ]
        });
        await db.SaveChangesAsync();

        var svc = new StoTranspReqNBService(db);

        // Negative: lệnh điều chuyển chưa tồn tại -> 409
        var exBadRear = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new StoTranspReqNBCreateReq
            {
                TranspReqNo = "YCNB-ERR",
                TransporterCode = "DVVT-01",
                Details = [new StoTranspReqNBDtlInput { VIN = "KMHNB000000000001", RefOrdNo = "NO-REAR" }]
            }, "sto.user"));
        Assert.Equal(409, exBadRear.StatusCode);
        Assert.Equal("ErridNDMSSales.Sto_TranspReq_Create_InvalidDeliveryDtlStatus_OrInvalidDate", exBadRear.ErrorCode);

        // CreateHQ thành công với 2 VIN
        var created = await svc.CreateHQAsync(new StoTranspReqNBCreateReq
        {
            TranspReqNo = "YCNB-2606-001",
            TransporterCode = "DVVT-01",
            TransporterName = "Vận tải 01",
            Details =
            [
                new StoTranspReqNBDtlInput { VIN = "KMHNB000000000001", RefOrdNo = "DCK-2606-001" },
                new StoTranspReqNBDtlInput { VIN = "KMHNB000000000002", RefOrdNo = "DCK-2606-001" }
            ]
        }, "sto.user");
        Assert.Equal(StoTranspReqConst.TranspReqType.StorageRearrange, created.TranspReqType);
        Assert.Equal(2, created.Details.Count);

        // Duplicate VIN pending -> 409
        var exDupVin = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new StoTranspReqNBCreateReq
            {
                TranspReqNo = "YCNB-2606-002",
                TransporterCode = "DVVT-01",
                Details = [new StoTranspReqNBDtlInput { VIN = "KMHNB000000000001", RefOrdNo = "DCK-2606-001" }]
            }, "sto.user"));
        Assert.Equal(409, exDupVin.StatusCode);

        // Delete 1 detail + LoadForBBGN + Approve P -> A
        await svc.DeleteDtlHQAsync("YCNB-2606-001", "KMHNB000000000002", "sto.user");
        var bbgn = await svc.LoadForBBGNHQAsync("YCNB-2606-001", "KMHNB000000000001");
        Assert.Equal("KHO-MN", bbgn.Details[0].TStorageCode);

        var approved = await svc.ApproveHQAsync("YCNB-2606-001", "sto.mgr");
        Assert.Equal(StoTranspReqConst.Status.Approved, approved.TranspReqStatus);

        // Approve again -> 409
        var exReAppr = await Assert.ThrowsAsync<CarDomainException>(() => svc.ApproveHQAsync("YCNB-2606-001", "sto.mgr"));
        Assert.Equal(409, exReAppr.StatusCode);

        // Search LIKE (escape safe) + JSON no cycle
        var search = await svc.SearchAsync(new StoTranspReqNBSearchFilter { TranspReqNo = "YCNB-2606" });
        Assert.Equal(1, search.TotalCount);
        Assert.Contains("YCNB-2606-001", JsonSerializer.Serialize(approved));
    }

    // ────────────────────────────────────────────────────────────────
    // 2. StoTranspReqTH (YCVT thu hồi xe — CARRETRIEVE)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task StoTranspReqTH_Lifecycle_DeleteDtl_And_DealerGuard()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        SeedVinAndCar(db, "KMHTH000000000001", "CAR-TH-01", "DL01");
        SeedVinAndCar(db, "KMHTH000000000002", "CAR-TH-02", "DL01");
        db.StoCarRetrieves.Add(new StoCarRetrieve
        {
            RetrieveOrderNo = "THX-2606-001",
            DealerCode = "DL01",
            RetrieveStatus = StoCarRetrieveConst.Status.Approved,
            CreatedBy = "seed",
            LogLUBy = "seed",
            Details =
            [
                new StoCarRetrieveDetail
                {
                    RetrieveOrderNo = "THX-2606-001",
                    CarId = "CAR-TH-01",
                    VIN = "KMHTH000000000001",
                    DealerCode = "DL01",
                    LastStorageCode = "KHO-DL01",
                    StorageCode = "KHO-HTC",
                    RetrieveDtlStatus = StoCarRetrieveConst.Status.Approved
                },
                new StoCarRetrieveDetail
                {
                    RetrieveOrderNo = "THX-2606-001",
                    CarId = "CAR-TH-02",
                    VIN = "KMHTH000000000002",
                    DealerCode = "DL01",
                    LastStorageCode = "KHO-DL01",
                    StorageCode = "KHO-HTC",
                    RetrieveDtlStatus = StoCarRetrieveConst.Status.Approved
                }
            ]
        });
        await db.SaveChangesAsync();

        var svc = new StoTranspReqTHService(db);

        // Negative: sai DealerCode -> 409
        var exDealer = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new StoTranspReqTHCreateReq
            {
                TranspReqNo = "YCTH-ERR",
                DealerCode = "DL99",
                TransporterCode = "DVVT-01",
                Details = [new StoTranspReqTHDtlInput { CarId = "CAR-TH-01", RefOrdNo = "THX-2606-001" }]
            }, "sto.user"));
        Assert.Equal(409, exDealer.StatusCode);
        Assert.Equal("ErridNDMSSales.Sto_TranspReq_Create_CarIdBelongToAnotherDealer", exDealer.ErrorCode);

        // CreateHQ + Approve + Reject
        var created = await svc.CreateHQAsync(new StoTranspReqTHCreateReq
        {
            TranspReqNo = "YCTH-2606-001",
            DealerCode = "DL01",
            TransporterCode = "DVVT-01",
            Details =
            [
                new StoTranspReqTHDtlInput { CarId = "CAR-TH-01", RefOrdNo = "THX-2606-001" },
                new StoTranspReqTHDtlInput { CarId = "CAR-TH-02", RefOrdNo = "THX-2606-001" }
            ]
        }, "sto.user");
        Assert.Equal(StoTranspReqConst.TranspReqType.CarRetrieve, created.TranspReqType);

        await svc.DeleteDtlHQAsync("YCTH-2606-001", "CAR-TH-02", "sto.user");
        var approved = await svc.ApproveHQAsync("YCTH-2606-001", "sto.mgr");
        Assert.Equal(StoTranspReqConst.Status.Approved, approved.TranspReqStatus);

        var rejected = await svc.RejectHQAsync("YCTH-2606-001", "sto.mgr");
        Assert.Equal(StoTranspReqConst.Status.Rejected, rejected.TranspReqStatus);

        // DeleteDtl khi YCVT đã duyệt/từ chối (không còn ở trạng thái P) -> 409 Conflict (guard bảo vệ lệnh đã duyệt)
        var exNotFound = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.DeleteDtlHQAsync("YCTH-2606-001", "CAR-NONE", "sto.user"));
        Assert.Equal(409, exNotFound.StatusCode);
        Assert.Equal("ErridNDMSSales.Sto_TranspReq_Del_InvalidTransReq", exNotFound.ErrorCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 3. SPLSPSupportRetail (Hỗ trợ bán lẻ theo chính sách)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task SplSPSupportRetail_Create_AntiWipeUpdateMulti_And_Delete()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        SeedVinAndCar(db, "KMHSPL00000000001", "CAR-SPL-01", "DL01");
        SeedVinAndCar(db, "KMHSPL00000000002", "CAR-SPL-02", "DL01");
        db.SplSalesPolicyMsts.Add(new SplSalesPolicyMst
        {
            SPSRCode = "CSBH-2606-01",
            SPNo = "SP-2606-01",
            Remark = "Hỗ trợ bán lẻ T6",
            CreatedBy = "seed",
            LogLUBy = "seed"
        });
        await db.SaveChangesAsync();

        var svc = new SplSPSupportRetailService(db);

        // Negative: unknown VIN -> 404
        var exNoVin = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync([new SplSPSupportRetailCreateItem { SPSRCode = "CSBH-2606-01", VIN = "KMHNONE0000000000", AmountSupport = 5_000_000m }], "spl.user"));
        Assert.Equal(404, exNoVin.StatusCode);
        Assert.Equal("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidCar_Vin", exNoVin.ErrorCode);

        // Negative: unknown Policy -> 404
        var exNoPol = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync([new SplSPSupportRetailCreateItem { SPSRCode = "NO-POLICY", VIN = "KMHSPL00000000001", AmountSupport = 5_000_000m }], "spl.user"));
        Assert.Equal(404, exNoPol.StatusCode);
        Assert.Equal("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidSPSRCode", exNoPol.ErrorCode);

        var created = await svc.CreateHQAsync(
        [
            new SplSPSupportRetailCreateItem { SPSRCode = "CSBH-2606-01", VIN = "KMHSPL00000000001", AmountSupport = 10_000_000m, AmountHTCAppr = 8_000_000m, Remark = "Ghi chú gốc" },
            new SplSPSupportRetailCreateItem { SPSRCode = "CSBH-2606-01", VIN = "KMHSPL00000000002", AmountSupport = 12_000_000m, AmountHTCAppr = 12_000_000m }
        ], "spl.user");
        Assert.Equal(2, created.Count);

        // Negative: negative AmountSupport on UpdateMulti -> 400
        var exNeg = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateMultiHQAsync([new SplSPSupportRetailUpdateItem { SPSRCode = "CSBH-2606-01", VIN = "KMHSPL00000000001", Status = "E", AmountSupport = -1m }], "spl.user"));
        Assert.Equal("ErridNDMSSales.SPL_SPSupportRetail_Update_InvalidAmountSupport", exNeg.ErrorCode);

        // Anti-wipe partial update + Status = "D" delete on second record
        var updated = await svc.UpdateMultiHQAsync(
        [
            new SplSPSupportRetailUpdateItem { SPSRCode = "CSBH-2606-01", VIN = "KMHSPL00000000001", Status = "E", AmountSupport = 11_000_000m },
            new SplSPSupportRetailUpdateItem { SPSRCode = "CSBH-2606-01", VIN = "KMHSPL00000000002", Status = "D" }
        ], "spl.mgr");
        Assert.Single(updated);
        Assert.Equal(11_000_000m, updated[0].AmountSupport);
        Assert.Equal(8_000_000m, updated[0].AmountHTCAppr);
        Assert.Equal("Ghi chú gốc", updated[0].Remark);
        Assert.Null(await svc.GetByKeyAsync("CSBH-2606-01", "KMHSPL00000000002"));

        var search = await svc.SearchHQAsync(new SplSPSupportRetailSearchFilter { SPSRCode = "CSBH-2606-01" });
        Assert.Equal(1, search.TotalCount);
    }

    // ────────────────────────────────────────────────────────────────
    // 4. HRSalesManViolate (Vi phạm chế tài NVBH)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task HRSalesManViolate_SequentialNumber_Guards_And_AntiWipe()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        db.MstSalesMen.Add(new MstSalesMan
        {
            SMCode = "SM-001",
            SMHyundaiCode = "HY-SM-001",
            DealerCode = "DL01",
            SMName = "Lê Minh Hoàng",
            IdentityCardNo = "079099001122",
            SMPhoneNo = "0909000111",
            SMStatus = MstSalesManConst.Status.ChinhThuc,
            LogLUBy = "seed"
        });
        await db.SaveChangesAsync();

        var svc = new HRSalesManViolateService(db);

        // Negative: DealerCode mismatch -> 409
        var exDlr = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new HRSalesManViolateCreateReq
            {
                SMCode = "SM-001",
                SMHyundaiCode = "HY-SM-001",
                DealerCode = "DL99",
                ViolateTypeId = HRSalesManViolateConst.ViolateType.TamThoi,
                ViolateDateStart = DateTime.Today,
                ViolateDateEnd = DateTime.Today.AddDays(10)
            }, "hr.user"));
        Assert.Equal(409, exDlr.StatusCode);
        Assert.Equal("ErridNDMSSales.HR_SalesManViolate_Create_DealerCodeNotMatch", exDlr.ErrorCode);

        // Negative: TT end date <= Today -> 400
        var exEnd = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new HRSalesManViolateCreateReq
            {
                SMCode = "SM-001",
                SMHyundaiCode = "HY-SM-001",
                DealerCode = "DL01",
                ViolateTypeId = HRSalesManViolateConst.ViolateType.TamThoi,
                ViolateDateStart = DateTime.Today.AddDays(-5),
                ViolateDateEnd = DateTime.Today
            }, "hr.user"));
        Assert.Equal("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateEndSmallThanToDay", exEnd.ErrorCode);

        // Create #1 (TT) + Anti-wipe Update
        var v1 = await svc.CreateHQAsync(new HRSalesManViolateCreateReq
        {
            SMCode = "SM-001",
            SMHyundaiCode = "HY-SM-001",
            DealerCode = "DL01",
            ViolateTypeId = HRSalesManViolateConst.ViolateType.TamThoi,
            ViolateDateStart = DateTime.Today,
            ViolateDateEnd = DateTime.Today.AddDays(5),
            Remark = "Cảnh cáo lần 1"
        }, "hr.user");
        Assert.Equal(1, v1.ViolateNumber);

        var upd = await svc.UpdateHQAsync("SM-001", 1, new HRSalesManViolateUpdateReq
        {
            ViolateDateEnd = DateTime.Today.AddDays(7)
        }, "hr.mgr");
        Assert.Equal("Cảnh cáo lần 1", upd.Remark);
        Assert.Equal(DateTime.Today.AddDays(7), upd.ViolateDateEnd);

        // Create #2 (VV) -> #3 blocked by VV!
        var v2 = await svc.CreateHQAsync(new HRSalesManViolateCreateReq
        {
            SMCode = "SM-001",
            SMHyundaiCode = "HY-SM-001",
            DealerCode = "DL01",
            ViolateTypeId = HRSalesManViolateConst.ViolateType.VinhVien,
            ViolateDateStart = DateTime.Today.AddDays(8)
        }, "hr.mgr");
        Assert.Equal(2, v2.ViolateNumber);

        var exVv = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new HRSalesManViolateCreateReq
            {
                SMCode = "SM-001",
                SMHyundaiCode = "HY-SM-001",
                DealerCode = "DL01",
                ViolateTypeId = HRSalesManViolateConst.ViolateType.TamThoi,
                ViolateDateStart = DateTime.Today.AddDays(10),
                ViolateDateEnd = DateTime.Today.AddDays(20)
            }, "hr.mgr"));
        Assert.Equal(409, exVv.StatusCode);
        Assert.Equal("ErridNDMSSales.HR_SalesManViolate_Create_ViolateTypeIdNotMatch", exVv.ErrorCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 5. MngQuota (Hạn mức đại lý theo Spec)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task MngQuota_CRUD_AntiWipe_And_Negative()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new MngQuotaService(db);

        var created = await svc.CreateAsync(new MngQuotaCreateReq
        {
            DealerCode = "VS058",
            SpecCode = "BN7I-STD-01",
            QtyQuota = 25,
            FlagActive = "1",
            md_DealerName = "Hyundai Bình Dương"
        }, "hq.user");
        Assert.Equal(25m, created.QtyQuota);

        // Duplicate -> 409
        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new MngQuotaCreateReq { DealerCode = "VS058", SpecCode = "BN7I-STD-01", QtyQuota = 10 }, "hq.user"));
        Assert.Equal(409, exDup.StatusCode);

        // Negative QtyQuota -> 400
        var exNeg = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateAsync("VS058", "BN7I-STD-01", new MngQuotaUpdateReq { QtyQuota = -5 }, "hq.user"));
        Assert.Equal("ErridNDMSSales.Mng_Quota_Update_InvalidQtyQuota", exNeg.ErrorCode);

        // Partial PUT anti-wipe (FlagActive & md_DealerName preserved)
        var upd = await svc.UpdateAsync("VS058", "BN7I-STD-01", new MngQuotaUpdateReq { QtyQuota = 40 }, "hq.mgr");
        Assert.Equal(40m, upd.QtyQuota);
        Assert.Equal("1", upd.FlagActive);
        Assert.Equal("Hyundai Bình Dương", upd.md_DealerName);

        var found = await svc.SearchAsync(new MngQuotaSearchFilter { KeyWord = "Bình Dương" });
        Assert.Equal(1, found.TotalCount);

        await svc.DeleteAsync("VS058", "BN7I-STD-01", "hq.mgr");
        Assert.Null(await svc.GetByKeyAsync("VS058", "BN7I-STD-01"));

        var exDel = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync("VS058", "BN7I-STD-01", "hq.mgr"));
        Assert.Equal(404, exDel.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 6. MngDeviceCar (Quản lý thiết bị gắn theo VIN)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task MngDeviceCar_Create_AntiWipeUpdateMulti_And_NullWipeGuard()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new MngDeviceCarService(db);

        // Invalid date range on search -> 400
        var exDate = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.SearchHQAsync(new MngDeviceCarSearchFilter
            {
                InputInvoiceDateFrom = new DateTime(2026, 7, 10),
                InputInvoiceDateTo = new DateTime(2026, 7, 1)
            }));
        Assert.Equal("ErrHTC.MngDeviceCar_SearchHQ_InvalidStoreDateCondition", exDate.ErrorCode);

        var created = await svc.CreateHQAsync(new MngDeviceCarCreateReq
        {
            VIN = "KMHDEV00000000001",
            DeviceTypeCode = "AVN",
            SpecCode = "BN7I-STD-01",
            ModelCode = "BN7I-CKD",
            InputInvoiceNo = "HD-AVN-001",
            InputInvoiceDate = new DateTime(2026, 6, 15)
        }, "dev.user");
        Assert.Equal("HD-AVN-001", created.InputInvoiceNo);

        // Anti-wipe: null InputInvoiceNo preserves existing HD-AVN-001 while updating date
        var upd = await svc.UpdateMultiHQAsync(
        [
            new MngDeviceCarUpdateItem
            {
                VIN = "KMHDEV00000000001",
                DeviceTypeCode = "AVN",
                SpecCode = "BN7I-STD-01",
                InputInvoiceNo = null,
                InputInvoiceDate = new DateTime(2026, 6, 20)
            }
        ], "dev.mgr");
        Assert.Equal("HD-AVN-001", upd[0].InputInvoiceNo);
        Assert.Equal(new DateTime(2026, 6, 20), upd[0].InputInvoiceDate);

        // Explicit wipe "" when InputInvoiceNo exists -> 409
        var exWipe = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateMultiHQAsync([new MngDeviceCarUpdateItem { VIN = "KMHDEV00000000001", DeviceTypeCode = "AVN", SpecCode = "BN7I-STD-01", InputInvoiceNo = "" }], "dev.mgr"));
        Assert.Equal(409, exWipe.StatusCode);
        Assert.Equal("ErrHTC.Mng_Device_Car_UpdateMulti_InputInvoiceNoNotUpdNull", exWipe.ErrorCode);

        // Missing key -> 404
        var exNotFound = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateMultiHQAsync([new MngDeviceCarUpdateItem { VIN = "KMHNONE0000000000", DeviceTypeCode = "AVN", SpecCode = "X" }], "dev.mgr"));
        Assert.Equal(404, exNotFound.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 7. MMSMnfPlOrder (Đơn hàng kế hoạch sản xuất MMS)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task MMSMnfPlOrder_Create_AntiWipeUpdate_Approve_And_DeleteGuard()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new MMSMnfPlOrderService(db);

        // Duplicate spec+color -> 409
        var exDupSpec = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new MMSMnfPlOrderCreateReq
            {
                OrderNo = "MMS-ERR",
                Details =
                [
                    new MMSMnfPlOrderSpecInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6", QtyMonthN0 = 5 },
                    new MMSMnfPlOrderSpecInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6", QtyMonthN0 = 3 }
                ]
            }, "mms.user"));
        Assert.Equal(409, exDupSpec.StatusCode);

        var created = await svc.CreateHQAsync(new MMSMnfPlOrderCreateReq
        {
            OrderNo = "MMS-2606-001",
            OrdType = MMSMnfPlOrderConst.OrdTypeConst.Monthly,
            OrdMonth = "2026-06",
            Remark = "Đợt SX T6",
            Details =
            [
                new MMSMnfPlOrderSpecInput { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6", QtyMonthN0 = 10, QtyMonthN1 = 12 }
            ]
        }, "mms.user");
        Assert.Equal(MMSMnfPlOrderConst.Status.Pending, created.OrderStatus);

        // Partial PUT anti-wipe (Details = null, OrdType = null -> preserved)
        var upd = await svc.UpdateHQAsync("MMS-2606-001", new MMSMnfPlOrderUpdateReq { Remark = "Đợt SX T6 (Cập nhật)" }, "mms.user");
        Assert.Single(upd.Details);
        Assert.Equal(MMSMnfPlOrderConst.OrdTypeConst.Monthly, upd.OrdType);
        Assert.Equal("Đợt SX T6 (Cập nhật)", upd.Remark);

        var approved = await svc.ApproveHQAsync("MMS-2606-001", "mms.mgr");
        Assert.Equal(MMSMnfPlOrderConst.Status.Approved, approved.OrderStatus);
        Assert.All(approved.Details, d => Assert.Equal(MMSMnfPlOrderConst.Status.Approved, d.OrderStatusSpec));

        // Update & Delete rejected once Approved
        var exUpdA = await Assert.ThrowsAsync<CarDomainException>(() => svc.UpdateHQAsync("MMS-2606-001", new MMSMnfPlOrderUpdateReq { Remark = "Fail" }, "mms.user"));
        Assert.Equal(409, exUpdA.StatusCode);
        var exDelA = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync("MMS-2606-001", "mms.user"));
        Assert.Equal(409, exDelA.StatusCode);

        var search = await svc.SearchHQAsync(new MMSMnfPlOrderSearchFilter { SpecCode = "BN7I-STD-01" });
        Assert.Equal(1, search.TotalCount);
        Assert.Contains("MMS-2606-001", JsonSerializer.Serialize(approved));
    }

    // ────────────────────────────────────────────────────────────────
    // 8. MMSQCDocReq (Đề nghị giao hồ sơ QC nhà máy)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task MMSQCDocReq_Create_PartialApprove_And_CancelDtl()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        SeedVinAndCar(db, "KMHQC000000000001", "CAR-QC-01");
        SeedVinAndCar(db, "KMHQC000000000002", "CAR-QC-02");
        SeedVinAndCar(db, "KMHQC000000000003", "CAR-QC-03");

        var svc = new MMSQCDocReqService(db);

        // Invalid DocDeliverTypeCode filter -> 400
        var exType = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.SearchHQAsync(new MMSQCDocReqSearchFilter { DocDeliverTypeCode = "BADTYPE" }));
        Assert.Equal("ErridNDMSSales.MMSQCDocReq_SearchHQ_RD_InvalidDocDeliverTypeCode", exType.ErrorCode);

        var created = await svc.CreateHQAsync(new MMSQCDocReqCreateReq
        {
            DocReqNo = "QCDR-2606-001",
            Remark = "Giao HS QC lô 1",
            Details =
            [
                new MMSQCDocReqDtlInput { VIN = "KMHQC000000000001", Mv_FGFormNo = "FG-001", Mv_OriginNo = "XSX-001" },
                new MMSQCDocReqDtlInput { VIN = "KMHQC000000000002", Mv_FGFormNo = "FG-002", Mv_OriginNo = "XSX-002" }
            ]
        }, "qc.user");
        Assert.Equal(2, created.Details.Count);
        Assert.Equal(MMSQCDocReqConst.Status.Pending, created.DocReqStatus);

        // Partial approve VIN 1 -> master stays P
        var part = await svc.ApproveDtlHQAsync("QCDR-2606-001", ["KMHQC000000000001"], "qc.mgr");
        Assert.Equal(MMSQCDocReqConst.Status.Pending, part.DocReqStatus);

        // Approve VIN 2 -> master becomes A
        var full = await svc.ApproveDtlHQAsync("QCDR-2606-001", ["KMHQC000000000002"], "qc.mgr");
        Assert.Equal(MMSQCDocReqConst.Status.Approved, full.DocReqStatus);

        // Duplicate approve -> 409
        var exReAppr = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.ApproveDtlHQAsync("QCDR-2606-001", ["KMHQC000000000001"], "qc.mgr"));
        Assert.Equal(409, exReAppr.StatusCode);

        // Second doc: CancelDtl transitions all -> C, double cancel -> 409, unknown VIN -> 404
        var doc2 = await svc.CreateHQAsync(new MMSQCDocReqCreateReq
        {
            DocReqNo = "QCDR-2606-002",
            Details = [new MMSQCDocReqDtlInput { VIN = "KMHQC000000000003" }]
        }, "qc.user");
        var canceled = await svc.CancelDtlHQAsync(doc2.DocReqNo, ["KMHQC000000000003"], "qc.mgr");
        Assert.Equal(MMSQCDocReqConst.Status.Cancel, canceled.DocReqStatus);

        var exReCan = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CancelDtlHQAsync(doc2.DocReqNo, ["KMHQC000000000003"], "qc.mgr"));
        Assert.Equal(409, exReCan.StatusCode);

        var exMissingVin = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CancelDtlHQAsync(doc2.DocReqNo, ["KMHNONE"], "qc.mgr"));
        Assert.Equal(404, exMissingVin.StatusCode);
    }
}
