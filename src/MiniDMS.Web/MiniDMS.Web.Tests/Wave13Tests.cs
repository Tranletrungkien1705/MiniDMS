using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho Wave 13 Turbo-A (12 cụm phi-báo-cáo 2023.3.DMS.Sales)
/// + regression tests cho các guard trong AUDIT_FIX_QUEUE_MiniDMS_W12.
/// </summary>
public class Wave13Tests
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

    private static void SeedVinAndCar(AppDbContext db, string vin, string carId, string dealerCode = "DL01", DateTime? storeDate = null)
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
                StoreDate = storeDate,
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

    // 1. DlrCtmVisit
    [Fact]
    public async Task DlrCtmVisit_Crud_AntiWipe_LikeEscape_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new DlrCtmVisitService(db);

        // Negative: null code / invalid gender -> 400
        var ex1 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateDLAsync(new DlrCtmVisitCreateReq { DealerCode = "DL01", CtmVisitCode = "" }, "u1"));
        Assert.Equal(400, ex1.StatusCode);

        var exGender = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateDLAsync(new DlrCtmVisitCreateReq { DealerCode = "DL01", CtmVisitCode = "CV-01", Gender = "9" }, "u1"));
        Assert.Equal(400, exGender.StatusCode);

        var created = await svc.CreateDLAsync(new DlrCtmVisitCreateReq
        {
            DealerCode = "DL01",
            CtmVisitCode = "CV_50%_TEST",
            Gender = DlrCtmVisitConst.Gender.FeMale,
            RangeAgeCode = "25-35",
            ModelCode = "BN7I-CKD"
        }, "u1");
        await svc.CreateDLAsync(new DlrCtmVisitCreateReq
        {
            DealerCode = "DL01",
            CtmVisitCode = "CVX50XTEST",
            Gender = DlrCtmVisitConst.Gender.Male,
            RangeAgeCode = "35-45",
            ModelCode = "MX5"
        }, "u1");

        // Duplicate -> 409
        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateDLAsync(new DlrCtmVisitCreateReq { DealerCode = "DL01", CtmVisitCode = "CV_50%_TEST", Gender = "1" }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        // LIKE escape %/_ matches only the literal item
        var found = await svc.SearchAsync(new DlrCtmVisitSearchFilter { KeyWord = "50%" });
        Assert.Single(found.Items);
        Assert.Equal("CV_50%_TEST", found.Items[0].CtmVisitCode);

        // Partial update anti-wipe (Gender omitted -> preserved)
        var upd = await svc.UpdateAsync("DL01", "CV_50%_TEST", new DlrCtmVisitUpdateReq { ModelCode = "QX5" }, "u2");
        Assert.Equal(DlrCtmVisitConst.Gender.FeMale, upd.Gender);
        Assert.Equal("25-35", upd.RangeAgeCode);
        Assert.Equal("QX5", upd.ModelCode);

        // Delete & 404
        await svc.DeleteAsync("DL01", "CV_50%_TEST", "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateAsync("DL01", "CV_50%_TEST", new DlrCtmVisitUpdateReq { ModelCode = "A" }, "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 2. DlrCtrPaymentType
    [Fact]
    public async Task DlrCtrPaymentType_Crud_AntiWipe_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new DlrCtrPaymentTypeService(db);

        var c = await svc.CreateAsync(new DlrCtrPaymentTypeCreateReq
        {
            DCPType = "PAY_BANK",
            DCPTypeName = "Chuyển khoản ngân hàng",
            FlagActive = "1",
            Remark = "Ghi chú gốc"
        }, "u1");
        Assert.Equal("PAY_BANK", c.DCPType);

        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new DlrCtrPaymentTypeCreateReq { DCPType = "PAY_BANK", DCPTypeName = "Dup" }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        var upd = await svc.UpdateAsync("PAY_BANK", new DlrCtrPaymentTypeUpdateReq { DCPTypeName = "CK Ngân hàng" }, "u2");
        Assert.Equal("Ghi chú gốc", upd.Remark);
        Assert.Equal("1", upd.FlagActive);

        var actives = await svc.GetAllActiveAsync();
        Assert.Contains(actives, x => x.DCPType == "PAY_BANK");

        await svc.DeleteAsync("PAY_BANK", "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync("PAY_BANK", "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 3. DlrMstDealerContractFormPrint
    [Fact]
    public async Task DlrMstDealerContractFormPrint_SaveUpsert_PreservesCreateAudit_And_Deletes()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new DlrMstDealerContractFormPrintService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.SaveAsync(new DlrMstDealerContractFormPrintSaveReq { TempPrint = "" }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var saved = await svc.SaveAsync(new DlrMstDealerContractFormPrintSaveReq
        {
            TempPrint = "TPL-W13",
            DealerCode = "DL01",
            TempPrintType = DlrMstDealerContractFormPrintConst.TempPrintTypeConst.DlrContract,
            TempPrintName = "Mẫu HĐ W13",
            TempPrintBody = "<p>HĐ</p>",
            Remark = "V1",
            FlagActive = "1"
        }, "creator");

        var updated = await svc.SaveAsync(new DlrMstDealerContractFormPrintSaveReq
        {
            TempPrint = "TPL-W13",
            TempPrintName = "Mẫu HĐ W13 v2"
        }, "updater");
        Assert.Equal("creator", updated.CreateBy);
        Assert.Equal("<p>HĐ</p>", updated.TempPrintBody);
        Assert.Equal("Mẫu HĐ W13 v2", updated.TempPrintName);

        await svc.DeleteAsync("TPL-W13", "updater");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteAsync("TPL-W13", "updater"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 4. DLSLogCarSv
    [Fact]
    public async Task DLSLogCarSv_Create_GetByVin_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new DLSLogCarSvService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new DLSLogCarSvCreateReq { DealerCode = "DL01", DealNo = "", CarId = "C1", VIN = "V1" }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var log = await svc.CreateAsync(new DLSLogCarSvCreateReq
        {
            DealerCode = "DL01",
            DealNo = "DEAL-W13-01",
            CarId = "CAR-W13-01",
            VIN = "KMHW13LOG00000001",
            FuncCode = "SAVE_DEAL",
            ErrCode = "OK"
        }, "u1");
        Assert.True(log.Id > 0);

        var byVin = await svc.GetByVinAsync("KMHW13LOG00000001");
        Assert.NotNull(byVin);
        Assert.Equal("DEAL-W13-01", byVin!.DealNo);

        var page = await svc.SearchAsync(new DLSLogCarSvSearchFilter { KeyWord = "SAVE_DEAL" });
        Assert.Single(page.Items);
    }

    // 5. HRSalesManOfMonth
    [Fact]
    public async Task HRSalesManOfMonth_MasterDetail_JsonSafe_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new HRSalesManOfMonthService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new HRSalesManOfMonthCreateReq { DealerCode = "DL01", HRMonth = "invalid-month" }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var created = await svc.CreateHQAsync(new HRSalesManOfMonthCreateReq
        {
            DealerCode = "DL01",
            HRMonth = "2026-06",
            Details =
            [
                new HRSalesManOfMonthDtlInput
                {
                    SMCode = "SM01",
                    SMName = "Nguyễn Văn A",
                    DaysOfService = 26,
                    DepartmentCode = "KD01",
                    DepartmentName = "Phòng Kinh Doanh 1",
                    SMPosition = "TVBH",
                    SMPositionCode = "TVBH",
                    SMType = "TVBH",
                    SMTypeName = "Chính thức",
                    CertificateCode = "CERT-001",
                    DealerSaleCode = "SHOWROOM-01",
                    DealerSaleName = "Showroom Phạm Văn Đồng"
                }
            ]
        }, "u1");
        Assert.Equal("2026-06-01", created.HRMonth);
        Assert.Single(created.Details);

        // [JsonIgnore] prevents cycle
        var json = JsonSerializer.Serialize(created);
        Assert.Contains("SM01", json);

        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new HRSalesManOfMonthCreateReq
            {
                DealerCode = "DL01",
                HRMonth = "2026-06",
                Details = [new HRSalesManOfMonthDtlInput { SMCode = "SM01", SMName = "A" }]
            }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        var upd = await svc.UpdateHQAsync("DL01", "2026-06", new HRSalesManOfMonthUpdateReq
        {
            Details =
            [
                new HRSalesManOfMonthDtlInput { SMCode = "SM01", SMName = "Nguyễn Văn A", DaysOfService = 28 },
                new HRSalesManOfMonthDtlInput { SMCode = "SM02", SMName = "Trần Thị B", DaysOfService = 15 }
            ]
        }, "u2");
        Assert.Equal(2, upd.Details.Count);
        var sm01 = upd.Details.First(d => d.SMCode == "SM01");
        Assert.Equal("Phòng Kinh Doanh 1", sm01.DepartmentName);
        Assert.Equal("CERT-001", sm01.CertificateCode);
        Assert.Equal("SHOWROOM-01", sm01.DealerSaleCode);
        Assert.Equal("Showroom Phạm Văn Đồng", sm01.DealerSaleName);

        await svc.DeleteHQAsync("DL01", "2026-06", "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync("DL01", "2026-06", "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 6. MngReportDataMonth
    [Fact]
    public async Task MngReportDataMonth_Crud_AntiWipe_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new MngReportDataMonthService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new MngReportDataMonthCreateReq { RptMonth = "2026-06", RptName = "" }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var c = await svc.CreateHQAsync(new MngReportDataMonthCreateReq
        {
            RptMonth = "2026-06",
            RptName = "Báo cáo tháng 6",
            FilePath = "/files/r6.xlsx",
            FilePathDtl = "/files/r6_dtl.xlsx"
        }, "u1");
        Assert.Equal("2026-06-01", c.RptMonth);

        var u = await svc.UpdateHQAsync(c.Id, new MngReportDataMonthUpdateReq { RptName = "BC Tháng 06 (Sửa)" }, "u2");
        Assert.Equal("/files/r6.xlsx", u.FilePath);
        Assert.Equal("BC Tháng 06 (Sửa)", u.RptName);

        await svc.DeleteHQAsync(c.Id, "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync(c.Id, "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 7. StMinInvBalance
    [Fact]
    public async Task StMinInvBalance_Create_Overlap409_Update_Report_And_SoftDelete()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new StMinInvBalanceService(db);

        var seq = await svc.GetSeqAsync();
        Assert.StartsWith("STMININV-", seq);

        var exQty = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new StMinInvBalanceCreateReq
            {
                TotalQty = 0,
                Specs = [new StMinInvBalanceSpecInput { SpecCode = "S1" }],
                Dealers = [new StMinInvBalanceDealerInput { DealerCode = "DL01" }]
            }, "u1"));
        Assert.Equal(400, exQty.StatusCode);

        var c = await svc.CreateAsync(new StMinInvBalanceCreateReq
        {
            StMinInvNo = "SMIB-W13-01",
            TotalQty = 10,
            FlagAllDealer = "0",
            Remark = "Định mức Accent",
            Specs = [new StMinInvBalanceSpecInput { SpecCode = "BN7I-STD-01", MCS_ModelCode = "BN7I-CKD", MCS_SpecDescription = "Accent 1.5 AT" }],
            Dealers = [new StMinInvBalanceDealerInput { DealerCode = "DL01", MD_DealerName = "Hyundai Hà Nội" }]
        }, "u1");
        Assert.Single(c.Specs);
        Assert.Single(c.Dealers);

        // Overlapping Spec+Dealer -> 409
        var exOverlap = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new StMinInvBalanceCreateReq
            {
                StMinInvNo = "SMIB-W13-02",
                TotalQty = 5,
                Specs = [new StMinInvBalanceSpecInput { SpecCode = "BN7I-STD-01" }],
                Dealers = [new StMinInvBalanceDealerInput { DealerCode = "DL01" }]
            }, "u1"));
        Assert.Equal(409, exOverlap.StatusCode);

        var upd = await svc.UpdateAsync("SMIB-W13-01", new StMinInvBalanceUpdateReq
        {
            Dealers = [new StMinInvBalanceDealerInput { DealerCode = "DL02", MD_DealerName = "Hyundai Sài Gòn" }]
        }, "u2");
        Assert.Equal("Định mức Accent", upd.Remark);
        Assert.Single(upd.Dealers);
        Assert.Equal("DL02", upd.Dealers[0].DealerCode);

        var report = await svc.GetReportAsync();
        Assert.Contains(report, r => r.StMinInvNo == "SMIB-W13-01" && r.ListDealer.Contains("DL02"));

        await svc.DeleteAsync("SMIB-W13-01", "u2");
        var afterDel = await svc.GetByCodeAsync("SMIB-W13-01");
        Assert.Equal("0", afterDel!.FlagActive);
    }

    // 8. StoStorageTransaction
    [Fact]
    public async Task StoStorageTransaction_Create_FlagInDay_UpdateOut_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new StoStorageTransactionService(db);

        var ex400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new StoStorageTransactionCreateReq { VIN = "", RefNo = "R1", StorageCode = "KHO-A" }, "u1"));
        Assert.Equal(400, ex400.StatusCode);

        var day = new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc);
        var t0 = await svc.CreateAsync(new StoStorageTransactionCreateReq
        {
            VIN = "KMHSTO00000000001",
            RefNo = "REF-STO-00",
            RefType = StoStorageTransactionConst.RefTypeConst.Out,
            StorageCode = "KHO-0",
            StorageCodeTo = "KHO-A",
            DTimeFrom = day,
            DTimeTo = day.AddHours(2),
            Remark = "Xuất tới KHO-A trong ngày"
        }, "u1");
        Assert.Equal("0", t0.FlagInDay);

        // Nhập vào KHO-A trong cùng ngày đã xuất tới KHO-A -> FlagInDay = "1"
        var t1 = await svc.CreateAsync(new StoStorageTransactionCreateReq
        {
            VIN = "KMHSTO00000000001",
            RefNo = "REF-STO-01",
            RefType = StoStorageTransactionConst.RefTypeConst.In,
            StorageCode = "KHO-A",
            DTimeFrom = day.AddHours(3),
            Remark = "Same day transfer into KHO-A"
        }, "u1");
        Assert.Equal("1", t1.FlagInDay);

        // Duplicate VIN + RefNo -> 409
        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new StoStorageTransactionCreateReq
            {
                VIN = "KMHSTO00000000001",
                RefNo = "REF-STO-01",
                RefType = StoStorageTransactionConst.RefTypeConst.In,
                StorageCode = "KHO-A",
                DTimeFrom = day.AddHours(4)
            }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        var t2 = await svc.CreateAsync(new StoStorageTransactionCreateReq
        {
            VIN = "KMHSTO00000000002",
            RefNo = "REF-STO-03",
            RefType = StoStorageTransactionConst.RefTypeConst.In,
            StorageCode = "KHO-B",
            DTimeFrom = day
        }, "u1");
        Assert.Equal("0", t2.FlagInDay);

        var updatedOut = await svc.UpdateOutAsync("KMHSTO00000000002", "REF-STO-03", new StoStorageTransactionUpdateOutReq
        {
            StorageCodeTo = "KHO-C",
            RefNoTo = "OUT-03",
            DTimeTo = day.AddDays(2)
        }, "u2");
        Assert.Equal("KHO-C", updatedOut.StorageCodeTo);

        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.UpdateOutAsync("UNKNOWN", "REF-STO-03", new StoStorageTransactionUpdateOutReq { StorageCodeTo = "K", RefNoTo = "O", DTimeTo = day }, "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 9. WOSchedule (3 levels: Header -> Detail -> PlanDate)
    [Fact]
    public async Task WOSchedule_3Level_Create_Update_Delete_And_Negatives()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new WOScheduleService(db);

        var exBlankDtl = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new WOScheduleCreateReq { CreatedDate = "2026-06-20" }, "u1"));
        Assert.Equal(400, exBlankDtl.StatusCode);

        var created = await svc.CreateHQAsync(new WOScheduleCreateReq
        {
            CreatedDate = "2026-06-20",
            FilePath = "/wo/20260620.xlsx",
            Remark = "Kế hoạch tuần 3",
            Details =
            [
                new WOScheduleDetailInput
                {
                    WorkOrderNo = "WO-2606-01",
                    SpecCode = "BN7I-STD-01",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "PW6",
                    QtyOrder = 10,
                    QtyProduct = 4,
                    QtyRemain = 6,
                    PlanDates =
                    [
                        new WOSchedulePlanDateInput { PlanDate = "2026-06-21", QtyPlan = 4 },
                        new WOSchedulePlanDateInput { PlanDate = "2026-06-22", QtyPlan = 6 }
                    ]
                }
            ]
        }, "u1");
        Assert.Single(created.Details);
        Assert.Equal(2, created.DetailDates.Count);

        var json = JsonSerializer.Serialize(created);
        Assert.Contains("WO-2606-01", json);

        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateHQAsync(new WOScheduleCreateReq
            {
                CreatedDate = "2026-06-20",
                Details = [new WOScheduleDetailInput { WorkOrderNo = "WO-X", SpecCode = "S", ModelCode = "M", ColorCode = "C", PlanDates = [new WOSchedulePlanDateInput { PlanDate = "2026-06-21", QtyPlan = 1 }] }]
            }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        var upd = await svc.UpdateHQAsync("2026-06-20", new WOScheduleUpdateReq { Remark = "Đã điều chỉnh" }, "u2");
        Assert.Equal("/wo/20260620.xlsx", upd.FilePath);
        Assert.Equal("Đã điều chỉnh", upd.Remark);

        // Anti-wipe: UpdateHQAsync có gửi Details (nhưng PlanDates = null) -> bảo toàn DetailDates + QtyCurr*
        var updDtl = await svc.UpdateHQAsync("2026-06-20", new WOScheduleUpdateReq
        {
            Details =
            [
                new WOScheduleDetailInput
                {
                    WorkOrderNo = "WO-2606-01",
                    SpecCode = "BN7I-STD-01",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "PW6",
                    QtyOrder = 12,
                    QtyCurrProduct = 3,
                    QtyCurrEstimate = 4,
                    QtyCurrTotal = 7,
                    QtyRemainOrder = 5,
                    PlanDates = null!
                }
            ]
        }, "u3");
        Assert.Equal(2, updDtl.DetailDates.Count);
        Assert.Equal(3, updDtl.Details[0].QtyCurrProduct);
        Assert.Equal(4, updDtl.Details[0].QtyCurrEstimate);
        Assert.Equal(7, updDtl.Details[0].QtyCurrTotal);
        Assert.Equal(5, updDtl.Details[0].QtyRemainOrder);

        await svc.DeleteHQAsync("2026-06-20", "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() => svc.DeleteHQAsync("2026-06-20", "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 10. MapSGSO & 11. MapSGSU
    [Fact]
    public async Task MapSGSO_And_MapSGSU_SaveForGroup_Search_Delete()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var soSvc = new MapSGSOService(db);
        var suSvc = new MapSGSUService(db);

        var exSo400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            soSvc.SaveForGroupAsync(new MapSGSOSaveGroupReq { GroupCode = "" }, "u1"));
        Assert.Equal(400, exSo400.StatusCode);

        var soList = await soSvc.SaveForGroupAsync(new MapSGSOSaveGroupReq
        {
            GroupCode = "GRP_W13",
            sg_GroupName = "Nhóm W13",
            Items =
            [
                new MapSGSOItemInput { ObjectCode = "MNU_A", so_ObjectName = "Menu A" },
                new MapSGSOItemInput { ObjectCode = "MNU_B", so_ObjectName = "Menu B" }
            ]
        }, "u1");
        Assert.Equal(2, soList.Count);

        await soSvc.DeleteAsync("GRP_W13", "MNU_B", "u1");
        Assert.Single(await soSvc.GetByGroupCodeAsync("GRP_W13"));

        var exSu400 = await Assert.ThrowsAsync<CarDomainException>(() =>
            suSvc.SaveForGroupAsync(new MapSGSUSaveGroupReq { GroupCode = "" }, "u1"));
        Assert.Equal(400, exSu400.StatusCode);

        var suList = await suSvc.SaveForGroupAsync(new MapSGSUSaveGroupReq
        {
            GroupCode = "GRP_W13",
            sg_GroupName = "Nhóm W13",
            Items = [new MapSGSUItemInput { UserCode = "USER01", su_UserName = "User Một" }]
        }, "u1");
        Assert.Single(suList);

        await suSvc.DeleteAsync("GRP_W13", "USER01", "u1");
        Assert.Empty(await suSvc.GetByGroupCodeAsync("GRP_W13"));
    }

    // 12. AutoMapVINStorageRate
    [Fact]
    public async Task AutoMapVINStorageRate_Crud_Sum100Validation_And_AntiWipe()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;
        var svc = new AutoMapVINStorageRateService(db);

        // Sum != 100 -> 400
        var exBadSum = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new AutoMapVINStorageRateCreateReq
            {
                StorageCode = "KHO-HY",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorExtCode = "PW6",
                MBTVal = 50,
                MBVal = 40,
                MTVal = 20,
                MNVal = 20 // sum = 80 != 100
            }, "u1"));
        Assert.Equal(400, exBadSum.StatusCode);

        var created = await svc.CreateAsync(new AutoMapVINStorageRateCreateReq
        {
            StorageCode = "KHO-HY",
            ModelCode = "BN7I-CKD",
            ModelName = "Accent",
            SpecCode = "BN7I-STD-01",
            ColorExtCode = "PW6",
            MBTVal = 45,
            MBVal = 50,
            MTVal = 20,
            MNVal = 30
        }, "u1");
        Assert.Equal(100m, created.MBVal + created.MTVal + created.MNVal);

        var exDup = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.CreateAsync(new AutoMapVINStorageRateCreateReq
            {
                StorageCode = "KHO-HY",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorExtCode = "PW6",
                MBVal = 50,
                MTVal = 20,
                MNVal = 30
            }, "u1"));
        Assert.Equal(409, exDup.StatusCode);

        // Partial update keeps sum = 100 and ModelName intact
        var upd = await svc.UpdateAsync("KHO-HY", "BN7I-CKD", "BN7I-STD-01", "PW6",
            new AutoMapVINStorageRateUpdateReq { MBVal = 60, MTVal = 10 }, "u2");
        Assert.Equal("Accent", upd.ModelName);
        Assert.Equal(60m, upd.MBVal);
        Assert.Equal(10m, upd.MTVal);
        Assert.Equal(30m, upd.MNVal);

        await svc.DeleteAsync("KHO-HY", "BN7I-CKD", "BN7I-STD-01", "PW6", "u2");
        var ex404 = await Assert.ThrowsAsync<CarDomainException>(() =>
            svc.DeleteAsync("KHO-HY", "BN7I-CKD", "BN7I-STD-01", "PW6", "u2"));
        Assert.Equal(404, ex404.StatusCode);
    }

    // 13. Wave 12 Audit Fix Guards (AUDIT_FIX_QUEUE_MiniDMS_W12)
    [Fact]
    public async Task W12AuditFixes_StoDlvMinutes_HRSalesManViolate_MngDeviceCar_And_SplPolicyGuards()
    {
        var (conn, db) = NewEnv();
        await using var _ = conn;
        await using var __ = db;

        var dt1 = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc);
        var dt2 = new DateTime(2026, 6, 20, 0, 0, 0, DateTimeKind.Utc);
        SeedVinAndCar(db, "KMHW12FIX00000001", "CAR-FIX-01", "DL01", dt1);
        SeedVinAndCar(db, "KMHW12FIX00000002", "CAR-FIX-02", "DL01", dt2);

        // (a) StoTranspReqNB: StoDlvMinutes active guard blocks RejectHQAsync & DeleteDtlHQAsync
        db.StoStorageRearranges.Add(new StoStorageRearrange
        {
            StorageRearrangeNo = "DCK-FIX-01",
            RearrangeStatus = StoStorageRearrangeConst.Status.Approved2,
            CreatedBy = "seed",
            LogLUBy = "seed",
            Details = [new StoStorageRearrangeDetail { OrgId = TenantContext.DefaultOrgId, StorageRearrangeNo = "DCK-FIX-01", VIN = "KMHW12FIX00000001", StorageCodeFrom = "KHO-NB", StorageCodeTo = "KHO-MN", RearrangeDtlStatus = StoStorageRearrangeConst.Status.Approved2 }]
        });
        db.SaveChanges();
        var nbSvc = new StoTranspReqNBService(db);
        var reqNb = await nbSvc.CreateHQAsync(new StoTranspReqNBCreateReq
        {
            TranspReqNo = "YCVT-FIX-NB",
            TransporterCode = "VTP-01",
            Details = [new StoTranspReqNBDtlInput { RefOrdNo = "DCK-FIX-01", VIN = "KMHW12FIX00000001" }]
        }, "u1");
        db.StoDlvMinutes.Add(new StoDlvMinutes
        {
            DlvMnNo = "BBGN-FIX-01",
            DealerCode = "DL01",
            VIN = "KMHW12FIX00000001",
            TranspReqNo = reqNb.TranspReqNo,
            RefOrdNo = "DCK-FIX-01",
            TransporterCode = "VTP-01",
            FDlvMnStatus = StoDlvMinutesConst.Status.Pending,
            TDlvMnStatus = StoDlvMinutesConst.Status.Pending
        });
        db.SaveChanges();
        await Assert.ThrowsAsync<CarDomainException>(() => nbSvc.DeleteDtlHQAsync(reqNb.TranspReqNo, "KMHW12FIX00000001", "u1"));
        await Assert.ThrowsAsync<CarDomainException>(() => nbSvc.RejectHQAsync(reqNb.TranspReqNo, "u1"));

        // (b) HRSalesManViolate: inactive SM blocked + VV forbids ViolateDateEnd + TT requires ViolateDateEnd > Today
        db.MstSalesMen.Add(new MstSalesMan { SMCode = "SM-INACT", SMHyundaiCode = "TVBH-00", SMName = "Nghỉ việc", DealerCode = "DL01", FlagActive = "0" });
        db.MstSalesMen.Add(new MstSalesMan { SMCode = "SM-ACT", SMHyundaiCode = "TVBH-01", SMName = "Đang làm", DealerCode = "DL01", FlagActive = "1" });
        db.SaveChanges();
        var hrSvc = new HRSalesManViolateService(db);
        await Assert.ThrowsAsync<CarDomainException>(() =>
            hrSvc.CreateHQAsync(new HRSalesManViolateCreateReq { SMCode = "SM-INACT", SMHyundaiCode = "TVBH-00", DealerCode = "DL01", ViolateTypeId = "TT", ViolateDateStart = DateTime.Today, ViolateDateEnd = DateTime.Today.AddDays(5) }, "u1"));
        var v1 = await hrSvc.CreateHQAsync(new HRSalesManViolateCreateReq
        {
            SMCode = "SM-ACT",
            SMHyundaiCode = "TVBH-01",
            DealerCode = "DL01",
            ViolateTypeId = "TT",
            ViolateDateStart = DateTime.Today,
            ViolateDateEnd = DateTime.Today.AddDays(10)
        }, "u1");
        await Assert.ThrowsAsync<CarDomainException>(() =>
            hrSvc.UpdateHQAsync("SM-ACT", v1.ViolateNumber, new HRSalesManViolateUpdateReq { ViolateDateEnd = DateTime.Today.AddDays(-1) }, "u1"));
        var v2 = await hrSvc.CreateHQAsync(new HRSalesManViolateCreateReq
        {
            SMCode = "SM-ACT",
            SMHyundaiCode = "TVBH-01",
            DealerCode = "DL01",
            ViolateTypeId = "VV",
            ViolateDateStart = DateTime.Today.AddDays(11)
        }, "u1");
        await Assert.ThrowsAsync<CarDomainException>(() =>
            hrSvc.UpdateHQAsync("SM-ACT", v2.ViolateNumber, new HRSalesManViolateUpdateReq { ViolateDateEnd = DateTime.Today.AddDays(20) }, "u1"));

        // (c) MngDeviceCar: StoreDateFrom/StoreDateTo filters by CarVin.StoreDate
        var devSvc = new MngDeviceCarService(db);
        await devSvc.CreateHQAsync(new MngDeviceCarCreateReq { VIN = "KMHW12FIX00000001", DeviceTypeCode = "CAM", SpecCode = "BN7I-STD-01" }, "u1");
        await devSvc.CreateHQAsync(new MngDeviceCarCreateReq { VIN = "KMHW12FIX00000002", DeviceTypeCode = "CAM", SpecCode = "BN7I-STD-01" }, "u1");
        var filtered = await devSvc.SearchHQAsync(new MngDeviceCarSearchFilter
        {
            StoreDateFrom = new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc),
            StoreDateTo = new DateTime(2026, 6, 25, 0, 0, 0, DateTimeKind.Utc)
        });
        Assert.Single(filtered.Items);
        Assert.Equal("KMHW12FIX00000002", filtered.Items[0].VIN);

        // (d) SplSPSupportRetail: policy spec guard rejects mismatched spec when SplSalesPolicyMstDetails exists
        db.SplSalesPolicyMsts.Add(new SplSalesPolicyMst
        {
            SPSRCode = "CS-FIX-01",
            SPNo = "SP-FIX-01",
            Remark = "Chính sách Guard",
            Details = [new SplSalesPolicyMstDetail { OrgId = TenantContext.DefaultOrgId, SPSRCode = "CS-FIX-01", ModelCode = "OTHER-MODEL", SpecCode = "OTHER-SPEC", AmountSupport = 5_000_000 }]
        });
        db.SaveChanges();
        var splSvc = new SplSPSupportRetailService(db);
        await Assert.ThrowsAsync<CarDomainException>(() =>
            splSvc.CreateHQAsync([new SplSPSupportRetailCreateItem { SPSRCode = "CS-FIX-01", VIN = "KMHW12FIX00000001" }], "u1"));
    }
}
