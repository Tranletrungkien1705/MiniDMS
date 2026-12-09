using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 11 (8 cụm cuối 2023.3.DMS.Sales):
/// DlrContract, DlrCtrCancelBankMD, OrdPerformanceInvoice, OrdOrderPlanHTMV,
/// PdiVin, RDReqInvoice, RDReqRedeem, VatTcgInvoice.
/// </summary>
public class Wave11Tests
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

    private static CarCar SeedCar(AppDbContext db, string carId, string dealerCode = "DL01", string? vin = null)
    {
        var car = new CarCar
        {
            CarId = carId,
            DealerCode = dealerCode,
            SpecCode = "CRE-15L-A",
            ModelCode = "CRETA",
            ColorCode = "RED",
            SpecDescription = "Creta 1.5L Đặc biệt",
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            PaymentStatus = CarCarConst.Stage.Approved,
            CreatedDate = DateTime.UtcNow
        };
        db.CarCars.Add(car);
        if (!string.IsNullOrWhiteSpace(vin))
        {
            db.CarVins.Add(new CarVin
            {
                VIN = vin,
                ModelCode = "CRETA",
                SpecCode = "CRE-15L-A",
                ColorCode = "RED",
                EngineNo = "ENG-" + vin[^4..],
                FlagisHTC = CarVinConst.FlagIsHtc.HTC
            });
        }
        db.SaveChanges();
        return car;
    }

    // ────────────────────────────────────────────────────────────────
    // 1. DlrContract (Hợp đồng bán lẻ đại lý)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task DlrContract_Lifecycle_And_AntiWipe_And_Negative()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new DlrContractService(db);

        var created = await svc.CreateDLAsync(new DlrContractCreateReq
        {
            DlrContractNo = "HD-BL-001",
            DlrContractNoUser = "2026/01/HD-BL",
            DealerCode = "DL01",
            FullName = "Nguyễn Văn An",
            IDCardNo = "012345678901",
            SMCode = "SM01",
            Remark = "Ghi chú gốc",
            Cars =
            [
                new DlrContractCarInput
                {
                    SpecCode = "CRE-15L-A",
                    ModelCode = "CRETA",
                    ColorCode = "RED",
                    VAT = 10m,
                    UPAfterVAT = 699_000_000m
                },
                new DlrContractCarInput
                {
                    SpecCode = "CRE-15L-A",
                    ModelCode = "CRETA",
                    ColorCode = "WHT",
                    VAT = 10m,
                    UPAfterVAT = 699_000_000m
                }
            ]
        }, "dl01.user");

        Assert.Equal(DlrContractConst.Status.Pending, created.DlrCtrStatus);
        Assert.Equal(2, created.Cars.Count);
        Assert.Equal(2, created.Details.Count);
        Assert.Equal(1_398_000_000m, created.Details.Sum(d => d.TotalPrice));

        // Partial PUT (Cars = null) must preserve existing Cars & Details + Remark
        var updated = await svc.UpdateDLAsync("HD-BL-001", new DlrContractUpdateReq
        {
            FullName = "Nguyễn Văn An (Sửa)"
        }, "dl01.user");
        Assert.Equal("Nguyễn Văn An (Sửa)", updated.FullName);
        Assert.Equal("Ghi chú gốc", updated.Remark);
        Assert.Equal(2, updated.Cars.Count);

        // UpdateTerms
        var termed = await svc.UpdateTermsAsync("HD-BL-001", new DlrContractTermsReq
        {
            Promotion = "Tặng phim cách nhiệt"
        }, "dl01.user");
        Assert.Equal("Tặng phim cách nhiệt", termed.Promotion);

        // Json serialization must not hit reference cycles
        var json = JsonSerializer.Serialize(termed);
        Assert.Contains("HD-BL-001", json);

        // Approve P -> A, then UpdateDL & Cancel must reject (only P can cancel)
        var approved = await svc.ApproveAsync("HD-BL-001", "dl01.mgr");
        Assert.Equal(DlrContractConst.Status.Approved, approved.DlrCtrStatus);

        var exUpd = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateDLAsync("HD-BL-001", new DlrContractUpdateReq { FullName = "Fail" }, "dl01.user"));
        Assert.Equal("ErridNDMSSales.Dlr_Contract_CheckDB_DlrCtrStatusNotMatched", exUpd.ErrorCode);

        var exCancelApproved = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CancelAsync("HD-BL-001", "dl01.mgr"));
        Assert.Equal("ErridNDMSSales.Dlr_Contract_CancelMulti_InvalidStatus", exCancelApproved.ErrorCode);

        // Search IN + LIKE filters
        var found = await svc.SearchAsync(new DlrContractSearchFilter
        {
            DealerCode = "DL01,DL02",
            FullName = "An",
            ModelCode = "CRETA"
        });
        Assert.Equal(1, found.TotalCount);

        // Cancel P -> C on second contract, Delete rejects non-P
        var toCancel = await svc.CreateDLAsync(new DlrContractCreateReq
        {
            DlrContractNo = "HD-BL-002",
            DlrContractNoUser = "2026/02/HD-BL",
            DealerCode = "DL01",
            FullName = "Trần Thị Bình",
            Cars = [new DlrContractCarInput { SpecCode = "CRE-15L-A", ModelCode = "CRETA", ColorCode = "RED", VAT = 10m, UPAfterVAT = 699_000_000m }]
        }, "dl01.user");
        var canceled = await svc.CancelAsync(toCancel.DlrContractNo, "dl01.mgr");
        Assert.Equal(DlrContractConst.Status.Cancel, canceled.DlrCtrStatus);

        var exDel = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteDLAsync("HD-BL-001", "dl01.user"));
        Assert.Equal("ErridNDMSSales.Dlr_Contract_CheckDB_DlrCtrStatusNotMatched", exDel.ErrorCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 2. DlrCtrCancelBankMD (Hủy HĐ đại lý bảo lãnh ngân hàng MĐ)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task DlrCtrCancelBankMD_Lifecycle_And_Guards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        db.CtDealerContracts.AddRange(
            new CtDealerContract
            {
                DlrCtrNo = "HD-BL-900",
                DealerCode = "DL01",
                BankCodeMD = "TCB",
                BankNameMD = "Techcombank",
                DlrSignStatus = CtDealerContractConst.SignStatus.Approved,
                HTCSignStatus = CtDealerContractConst.SignStatus.Approved2,
                DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Signed
            },
            new CtDealerContract
            {
                DlrCtrNo = "HD-BL-901",
                DealerCode = "DL02",
                BankCodeMD = "VPB",
                BankNameMD = "VPBank",
                DlrSignStatus = CtDealerContractConst.SignStatus.Approved,
                HTCSignStatus = CtDealerContractConst.SignStatus.Approved2,
                DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Signed
            });
        await db.SaveChangesAsync();

        var svc = new DlrCtrCancelBankMDService(db);

        var created = await svc.CreateDLAsync(new DlrCtrCancelBankMDCreateReq
        {
            CancelBankMDNo = "CBMD-001",
            DlrCtrNo = "HD-BL-900",
            DealerCode = "DL01",
            BankCodeMD = "TCB",
            MBBankName = "Techcombank",
            RemarkDlr = "Khách đổi xe"
        }, "dl01.user");
        Assert.Equal(DlrCtrCancelBankMDConst.Status.Pending, created.CancelBankMDStatus);

        // Duplicate active request on same DlrCtrNo -> 409
        var exDupCtr = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateDLAsync(new DlrCtrCancelBankMDCreateReq
            {
                CancelBankMDNo = "CBMD-002",
                DlrCtrNo = "HD-BL-900",
                DealerCode = "DL01"
            }, "dl01.user"));
        Assert.Equal(409, exDupCtr.StatusCode);
        Assert.Equal("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistCancelBankMD_NotCancel", exDupCtr.ErrorCode);

        // Approve P -> F: MUST clear BankCodeMD = null while keeping CtDealerContract Signed (NOT cancelled!)
        var approved = await svc.ApproveHQAsync("CBMD-001", "Đồng ý hủy", "hq.bank");
        Assert.Equal(DlrCtrCancelBankMDConst.Status.Finished, approved.CancelBankMDStatus);
        Assert.Equal("Đồng ý hủy", approved.RemarkBank);
        var ctrAfter = await db.CtDealerContracts.AsNoTracking().FirstAsync(c => c.DlrCtrNo == "HD-BL-900");
        Assert.Equal(CtDealerContractConst.DlrCtrStatus.Signed, ctrAfter.DlrCtrStatus);
        Assert.Null(ctrAfter.BankCodeMD);

        // Approve again when F -> invalid status
        var exReApprove = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.ApproveHQAsync("CBMD-001", "Again", "hq.bank"));
        Assert.Equal("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_StatusNotMatched", exReApprove.ErrorCode);

        // Reject branch on second record + DeleteDL allowed after Reject? Only P allowed in DeleteDL!
        var rec2 = await svc.CreateDLAsync(new DlrCtrCancelBankMDCreateReq
        {
            CancelBankMDNo = "CBMD-003",
            DlrCtrNo = "HD-BL-901",
            DealerCode = "DL02",
            BankCodeMD = "VPB"
        }, "dl02.user");
        var rejected = await svc.RejectHQAsync(rec2.CancelBankMDNo, "Thiếu hồ sơ", "hq.bank");
        Assert.Equal(DlrCtrCancelBankMDConst.Status.Rejected, rejected.CancelBankMDStatus);

        // Delete on Finished throws InvalidCancelBankMDStatus
        var exDel = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.DeleteDLAsync("CBMD-001", "dl01.user"));
        Assert.Equal("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_InvalidCancelBankMDStatus", exDel.ErrorCode);

        // Search IN status
        var search = await svc.SearchAsync(new DlrCtrCancelBankMDSearchFilter { CancelBankMDStatus = "F,R" });
        Assert.Equal(2, search.TotalCount);

        // Delete on Rejected succeeds
        await svc.DeleteDLAsync(rec2.CancelBankMDNo, "dl02.user");
        Assert.Null(await svc.GetByNoAsync(rec2.CancelBankMDNo));
    }

    // ────────────────────────────────────────────────────────────────
    // 3. OrdPerformanceInvoice (PI nhập khẩu CKD)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task OrdPerformanceInvoice_CRUD_DetailDelete_And_Guards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new OrdPerformanceInvoiceService(db);

        var created = await svc.CreateHQAsync(new OrdPerformanceInvoiceCreateReq
        {
            RefNo = "PI-2026-001",
            OrderMonth = "2026-05",
            ProductionMonth = "2026-06",
            FlagAutoPL = "1",
            Details =
            [
                new OrdPIDetailInput
                {
                    LCTemp = "LC-01",
                    SpecCode = "CRE-15L-A",
                    ModelCode = "CRETA",
                    ColorCode = "RED",
                    WorkOrderNo = "WO-01",
                    PortCode = "HP",
                    PlantCode = "HTMV",
                    Quantity = 10
                },
                new OrdPIDetailInput
                {
                    LCTemp = "LC-01",
                    SpecCode = "CRE-15L-A",
                    ModelCode = "CRETA",
                    ColorCode = "WHT",
                    WorkOrderNo = "WO-02",
                    PortCode = "HP",
                    PlantCode = "HTMV",
                    Quantity = 5
                }
            ]
        }, "hq.ord");
        Assert.Equal(2, created.Details.Count);

        // Anti-wipe partial update (Details = null, OrderMonth updated, ProductionMonth preserved)
        var upd = await svc.UpdateHQAsync("PI-2026-001", new OrdPerformanceInvoiceUpdateReq
        {
            OrderMonth = "2026-07"
        }, "hq.ord");
        Assert.Equal("2026-07", upd.OrderMonth);
        Assert.Equal("2026-06", upd.ProductionMonth);
        Assert.Equal(2, upd.Details.Count);

        // Delete one detail
        await svc.DeleteDtlHQAsync("PI-2026-001", "WO-02", "CRE-15L-A", "WHT", "hq.ord");
        var afterDelDtl = await svc.GetByRefNoAsync("PI-2026-001");
        Assert.NotNull(afterDelDtl);
        Assert.Single(afterDelDtl!.Details);

        // Cannot delete last detail
        var exLast = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.DeleteDtlHQAsync("PI-2026-001", "WO-01", "CRE-15L-A", "RED", "hq.ord"));
        Assert.Equal("ErridNDMSSales.OrdPerformanceInvoiceDeleteDtlHQ_DetailCountInvalid", exLast.ErrorCode);

        // Duplicate RefNo -> 409
        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new OrdPerformanceInvoiceCreateReq
            {
                RefNo = "PI-2026-001",
                OrderMonth = "2026-07",
                ProductionMonth = "2026-08",
                Details = [new OrdPIDetailInput { LCTemp = "LC", SpecCode = "S", ModelCode = "M", ColorCode = "C", WorkOrderNo = "W", PortCode = "P", PlantCode = "PL", Quantity = 1 }]
            }, "hq.ord"));
        Assert.Equal(409, exDup.StatusCode);

        var res = await svc.SearchAsync(new OrdPerformanceInvoiceSearchFilter { WorkOrderNo = "WO-01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Contains("PI-2026-001", JsonSerializer.Serialize(res.Items[0]));

        await svc.DeleteHQAsync("PI-2026-001", "hq.ord");
        Assert.Null(await svc.GetByRefNoAsync("PI-2026-001"));
    }

    // ────────────────────────────────────────────────────────────────
    // 4. OrdOrderPlanHTMV (Kế hoạch đặt hàng HTMV)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task OrdOrderPlanHTMV_CRUD_AntiWipe_And_DuplicateCheck()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new OrdOrderPlanHTMVService(db);

        var created = await svc.CreateHQAsync(new OrdOrderPlanHTMVCreateReq
        {
            OrderPlanNo = "OP-HTMV-01",
            PeriodDate = new DateTime(2026, 6, 1),
            FlagIsMonth = "1",
            Details =
            [
                new OrdOrderPlanHTMVDetailInput
                {
                    SpecCode = "CRE-15L-A",
                    ModelCode = "CRETA",
                    QtySalesOrderPlan = 120,
                    QtyHTMVApp = 100
                }
            ]
        }, "hq.plan");
        Assert.Single(created.Details);
        Assert.Equal("1", created.FlagIsMonth);

        // Anti-wipe partial update (Details = null, FlagIsMonth = null -> preserve)
        var upd = await svc.UpdateHQAsync("OP-HTMV-01", new OrdOrderPlanHTMVUpdateReq
        {
            PeriodDate = new DateTime(2026, 7, 1)
        }, "hq.plan");
        Assert.Equal("1", upd.FlagIsMonth);
        Assert.Equal(new DateTime(2026, 7, 1), upd.PeriodDate);
        Assert.Single(upd.Details);

        // Duplicate OrderPlanNo -> 409
        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new OrdOrderPlanHTMVCreateReq
            {
                OrderPlanNo = "OP-HTMV-01",
                Details = [new OrdOrderPlanHTMVDetailInput { SpecCode = "S", ModelCode = "M" }]
            }, "hq.plan"));
        Assert.Equal(409, exDup.StatusCode);

        var found = await svc.SearchAsync(new OrdOrderPlanHTMVSearchFilter { OrderPlanNo = "OP-HTMV-01" });
        Assert.Equal(1, found.TotalCount);
        Assert.Contains("CRE-15L-A", JsonSerializer.Serialize(found.Items[0]));

        await svc.DeleteHQAsync("OP-HTMV-01", "hq.plan");
        Assert.Null(await svc.GetByCodeAsync("OP-HTMV-01"));
    }

    // ────────────────────────────────────────────────────────────────
    // 5. PdiVin (Quản lý VIN kho PDI nhà máy)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task PdiVin_Lifecycle_And_Guards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new PdiVinService(db);

        var created = await svc.CreateHQAsync(new PdiVinCreateReq
        {
            VIN = "KMH00000000011111",
            ModelCode = "CRETA",
            SpecCode = "CRE-15L-A",
            ColorCode = "RED",
            OrderNoMMS = "MMS-01",
            EngineNo = "G4FL123456"
        }, "pdi.user");
        Assert.Equal(PdiVinConst.StorageStatus.Pending, created.PDIStorageStatus);

        // Partial PUT anti-wipe
        var upd = await svc.UpdateHQAsync("KMH00000000011111", new PdiVinUpdateReq
        {
            AVNSerialNo = "AVN-9988"
        }, "pdi.user");
        Assert.Equal("G4FL123456", upd.EngineNo);
        Assert.Equal("AVN-9988", upd.AVNSerialNo);

        // P -> A -> F
        var approved = await svc.UpdateStatusHQAsync("KMH00000000011111", PdiVinConst.StorageStatus.Approved, "Đã ghép PL", "pdi.mgr");
        Assert.Equal(PdiVinConst.StorageStatus.Approved, approved.PDIStorageStatus);
        Assert.NotNull(approved.PLDTime);

        // UpdateHQ when A -> rejects (only P allowed)
        var exUpdA = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateHQAsync("KMH00000000011111", new PdiVinUpdateReq { Remark = "Cannot" }, "pdi.user"));
        Assert.Equal("ErridNDMSSales.PDI_VIN_CheckDB_PDIStorageStatusNotMatched", exUpdA.ErrorCode);

        // Delete when A rejects
        var exDel = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync("KMH00000000011111", "pdi.mgr"));
        Assert.Equal("ErridNDMSSales.PDI_VIN_CheckDB_PDIStorageStatusNotMatched", exDel.ErrorCode);

        var finished = await svc.UpdateStatusHQAsync("KMH00000000011111", PdiVinConst.StorageStatus.Finished, "Xong PDI", "pdi.mgr");
        Assert.Equal(PdiVinConst.StorageStatus.Finished, finished.PDIStorageStatus);
        Assert.NotNull(finished.FinishDTime);

        // Finished -> cannot transition further
        var exSt = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateStatusHQAsync("KMH00000000011111", PdiVinConst.StorageStatus.Cancel, null, "pdi.mgr"));
        Assert.Equal(409, exSt.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 6. RDReqInvoice (Đề nghị giao hồ sơ RD)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task RDReqInvoice_Workflow_Approve_And_CarIdGuards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        SeedCar(db, "CAR-W11-01", "DL01", "KMH11111111110001");
        SeedCar(db, "CAR-W11-02", "DL01", "KMH11111111110002");
        foreach (var v in db.CarVins.Where(x => x.VIN == "KMH11111111110001" || x.VIN == "KMH11111111110002"))
        {
            v.DocumentsStatus = "A";
            v.MortageBankCode = "HTC.HO";
            v.RedeemDate = DateTime.UtcNow.AddDays(-1);
        }
        await db.SaveChangesAsync();

        var svc = new RDReqInvoiceService(db);

        // Unknown CarId -> 404
        var exNotFound = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RDReqInvoiceCreateReq
            {
                ReqIVNo = "RDIV-001",
                Details =
                [
                    new RDReqInvoiceDtlInput
                    {
                        VIN = "KMH99999999999999",
                        CarId = "NO-SUCH-CAR",
                        DealerCode = "DL01",
                        TypeRDReqIv = RDReqInvoiceConst.TypeReq.Dealer,
                        MortageBankCode = "HTC.HO"
                    }
                ]
            }, "rd.user"));
        Assert.Equal(404, exNotFound.StatusCode);
        Assert.Equal("ErridNDMSSales.RD_ReqInvoice_Create_CarIdNotFound", exNotFound.ErrorCode);

        var created = await svc.CreateHQAsync(new RDReqInvoiceCreateReq
        {
            ReqIVNo = "RDIV-001",
            Remark = "Đợt 1",
            Details =
            [
                new RDReqInvoiceDtlInput { VIN = "KMH11111111110001", CarId = "CAR-W11-01", DealerCode = "DL01", TypeRDReqIv = RDReqInvoiceConst.TypeReq.Dealer, MortageBankCode = "HTC.HO" },
                new RDReqInvoiceDtlInput { VIN = "KMH11111111110002", CarId = "CAR-W11-02", DealerCode = "DL01", TypeRDReqIv = RDReqInvoiceConst.TypeReq.Bank, MortageBankCode = "HTC.HO" }
            ]
        }, "rd.user");
        Assert.Equal(2, created.Details.Count);
        Assert.Equal(RDReqInvoiceConst.Status.Pending, created.ReqIVStatus);

        // Delete 1 detail while P, then approve remaining detail -> master transitions to A
        var afterDel = await svc.DeleteDtlHQAsync("RDIV-001", "KMH11111111110002", "CAR-W11-02", "rd.user");
        Assert.Single(afterDel.Details);

        var approved = await svc.ApproveDtlHQAsync("RDIV-001", "KMH11111111110001", "rd.mgr");
        Assert.Equal(RDReqInvoiceConst.Status.Approved, approved.ReqIVStatus);
        Assert.All(approved.Details, d => Assert.Equal(RDReqInvoiceConst.Status.Approved, d.RDReqIvDtlStatus));

        // JSON cycle check + Search
        var s = JsonSerializer.Serialize(approved);
        Assert.Contains("RDIV-001", s);
        var paged = await svc.SearchAsync(new RDReqInvoiceSearchFilter { MortageBankCode = "HTC.HO" });
        Assert.Equal(1, paged.TotalCount);
    }

    // ────────────────────────────────────────────────────────────────
    // 7. RDReqRedeem (Đề nghị giải chấp hồ sơ RD)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task RDReqRedeem_Workflow_Approve_And_CarIdGuards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        SeedCar(db, "CAR-DM-01", "DL02", "KMH22222222220001");
        SeedCar(db, "CAR-DM-02", "DL02", "KMH22222222220002");
        foreach (var v in db.CarVins.Where(x => x.VIN == "KMH22222222220001" || x.VIN == "KMH22222222220002"))
        {
            v.DocumentsStatus = "A";
            v.MortageBankCode = "BIDV";
        }
        await db.SaveChangesAsync();

        var svc = new RDReqRedeemService(db);

        // Unknown CarId -> 404
        var exNotFound = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new RDReqRedeemCreateReq
            {
                ReqDMNo = "RDDM-001",
                Details = [new RDReqRedeemDtlInput { VIN = "KMH0", CarId = "CAR-NONE", MortageBankCode = "BIDV" }]
            }, "rd.user"));
        Assert.Equal(404, exNotFound.StatusCode);
        Assert.Equal("ErridNDMSSales.RD_ReqRedeem_Create_CarIdNotFound", exNotFound.ErrorCode);

        var created = await svc.CreateHQAsync(new RDReqRedeemCreateReq
        {
            ReqDMNo = "RDDM-001",
            Details =
            [
                new RDReqRedeemDtlInput { VIN = "KMH22222222220001", CarId = "CAR-DM-01", MortageBankCode = "BIDV", TypeDMReq = RDReqRedeemConst.TypeDMReq.Direct },
                new RDReqRedeemDtlInput { VIN = "KMH22222222220002", CarId = "CAR-DM-02", MortageBankCode = "BIDV", TypeDMReq = RDReqRedeemConst.TypeDMReq.Guarantee }
            ]
        }, "rd.user");
        Assert.Equal(2, created.Details.Count);

        // Approve only first detail -> master remains P while second detail is P, and MortageBankCode = HTC.HO
        var partialApp = await svc.ApproveDtlHQAsync("RDDM-001", "KMH22222222220001", "rd.mgr");
        Assert.Equal(RDReqRedeemConst.Status.Pending, partialApp.DMReqStatus);
        var vin1 = await db.CarVins.AsNoTracking().FirstAsync(v => v.VIN == "KMH22222222220001");
        Assert.Equal("HTC.HO", vin1.MortageBankCode);

        // Approve all remaining -> master becomes A
        var fullApp = await svc.ApproveDtlHQAsync("RDDM-001", null, "rd.mgr");
        Assert.Equal(RDReqRedeemConst.Status.Approved, fullApp.DMReqStatus);

        // Cannot delete when A
        var exDel = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync("RDDM-001", "rd.user"));
        Assert.Equal(409, exDel.StatusCode);
    }

    // ────────────────────────────────────────────────────────────────
    // 8. VatTcgInvoice (Hóa đơn GTGT TCG / HĐĐT)
    // ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task VatTcgInvoice_Issue_Retrieve_ReplaceGuard_And_Search()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new VatTcgInvoiceService(db);

        var created = await svc.CreateHQAsync(new VatTcgInvoiceCreateReq
        {
            TCGInvoiceCode = "VAT-TCG-001",
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            InvoiceAdjType = VatTcgInvoiceConst.AdjType.Normal,
            VAT = 10m,
            MuaHang_Ten = "Đại lý Hyundai A",
            Details =
            [
                new VatTcgInvoiceDtlInput
                {
                    VIN = "KMH33333333330001",
                    ModelCode = "CRETA",
                    SpecCode = "CRE-15L-A",
                    TCGUnitPrice = 600_000_000m,
                    TCGVAT = 10m
                }
            ]
        }, "vat.user");
        Assert.Equal(VatTcgInvoiceConst.Status.Pending, created.VatTCGStatus);
        Assert.Equal(660_000_000m, created.CongTien_TT);

        // Same VIN in another Pending invoice -> 409
        var exPend = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new VatTcgInvoiceCreateReq
            {
                TCGInvoiceCode = "VAT-TCG-002",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                Details = [new VatTcgInvoiceDtlInput { VIN = "KMH33333333330001", TCGUnitPrice = 600_000_000m }]
            }, "vat.user"));
        Assert.Equal(409, exPend.StatusCode);
        Assert.Equal("ErridNDMSSales.VAT_TCGInvoice_VINExist2InvoicePending", exPend.ErrorCode);

        // Issue P -> A
        var issued = await svc.IssueHQAsync("VAT-TCG-001", new VatTcgIssueReq
        {
            TCGInvoiceNo = "0000123",
            OS_HDDT_InvoiceCode = "HDDT-2026-001"
        }, "vat.mgr");
        Assert.Equal(VatTcgInvoiceConst.Status.Approved, issued.VatTCGStatus);
        Assert.Equal("0000123", issued.TCGInvoiceNo);

        // Replace invoice checks OneRootOneReplace + NotDelInvoiceReplace
        var rep = await svc.CreateHQAsync(new VatTcgInvoiceCreateReq
        {
            TCGInvoiceCode = "VAT-TCG-REP1",
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            SourceInvoiceCode = VatTcgInvoiceConst.SourceCode.InvoiceReplace,
            InvoiceAdjType = VatTcgInvoiceConst.AdjType.Normal,
            RefNo = "VAT-TCG-001",
            Details = [new VatTcgInvoiceDtlInput { VIN = "KMH33333333330002", TCGUnitPrice = 610_000_000m }]
        }, "vat.user");
        Assert.Equal(VatTcgInvoiceConst.SourceCode.InvoiceReplace, rep.SourceInvoiceCode);

        var exDelRep = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync("VAT-TCG-REP1", "vat.user"));
        Assert.Equal("ErridNDMSSales.VAT_TCGInvoiceDelete_NotDelInvoiceReplace", exDelRep.ErrorCode);

        var exDupRep = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new VatTcgInvoiceCreateReq
            {
                TCGInvoiceCode = "VAT-TCG-REP2",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                SourceInvoiceCode = VatTcgInvoiceConst.SourceCode.InvoiceReplace,
                InvoiceAdjType = VatTcgInvoiceConst.AdjType.Normal,
                RefNo = "VAT-TCG-001",
                Details = [new VatTcgInvoiceDtlInput { VIN = "KMH33333333330003", TCGUnitPrice = 610_000_000m }]
            }, "vat.user"));
        Assert.Equal(409, exDupRep.StatusCode);
        Assert.Equal("ErridNDMSSales.VAT_TCGInvoice_CheckOneRootOneReplace", exDupRep.ErrorCode);

        // Search HDDT vs HDG
        var hddt = await svc.SearchAsync(new VatTcgInvoiceSearchFilter { FormInvoice = "HDDT" });
        Assert.Equal(1, hddt.TotalCount);
        var hdg = await svc.SearchAsync(new VatTcgInvoiceSearchFilter { FormInvoice = "HDG" });
        Assert.Equal(1, hdg.TotalCount);

        // Tạo hóa đơn thay thế đã tự động hủy hóa đơn gốc (A -> C) → thu hồi hóa đơn gốc bị chặn (409)
        var rootAfterReplace = await svc.GetByCodeAsync("VAT-TCG-001");
        Assert.Equal(VatTcgInvoiceConst.Status.Cancel, rootAfterReplace!.VatTCGStatus);
        var exRetrieveRoot = await Assert.ThrowsAsync<CarDomainException>(() => svc.RetrieveHQAsync("VAT-TCG-001", "Sai MST người mua", "vat.mgr"));
        Assert.Equal(409, exRetrieveRoot.StatusCode);
    }
}
