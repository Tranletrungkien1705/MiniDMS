using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 8 (âm + dương) cho 8 cụm port 1:1 từ 2023.3.DMS.Sales:
/// 1. CalcFnExpPmDcController (DMS40_FnExp_Calc_FnExp_PmDc)
/// 2. CarDocReqTCGListController (Car_DocReqTCGList)
/// 3. CarInvoiceListController (Car_InvoiceList)
/// 4. CarTestCarController (Car_TestCar)
/// 5. CarTransportMinutesController (Car_TransportMinutes)
/// 6. CarUpdPriceController (Car_Car UpdPrice)
/// 7. CarVINProfileController (Car_VIN Profile)
/// 8. ConfigMapVINCarCarInputController (Config_MapVINCarCarInput)
/// </summary>
public class Wave8Tests
{
    private static (
        AppDbContext db,
        ICarVinService vinSvc,
        ICarCarService carSvc,
        IPmtGuaranteeService grtSvc,
        ICalcFnExpPmDcService calcSvc,
        ICarDocReqTcgListService tcgSvc,
        ICarInvoiceListService invSvc,
        ICarTestCarService tcSvc,
        ICarTransportMinutesService tmSvc,
        ICarUpdPriceService updSvc,
        ICarVinProfileService vpSvc,
        IConfigMapVinCarCarInputService cfgSvc,
        SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        db.SaveChanges();

        var grtSvc = new PmtGuaranteeService(db);
        return (
            db,
            new CarVinService(db),
            new CarCarService(db),
            grtSvc,
            new CalcFnExpPmDcService(db),
            new CarDocReqTcgListService(db),
            new CarInvoiceListService(db),
            new CarTestCarService(db),
            new CarTransportMinutesService(db),
            new CarUpdPriceService(db),
            new CarVinProfileService(db),
            new ConfigMapVinCarCarInputService(db),
            conn
        );
    }

    private static async Task SeedCarAndVinAsync(ICarVinService vinSvc, ICarCarService carSvc, string vin, string carId, string dealerCode = "VS058", string paymentStatus = "P")
    {
        await vinSvc.CreateAsync(new CarVin
        {
            VIN = vin,
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ActualSpec = "BN7I-STD-01",
            ColorCode = "W3H/BLK",
            EngineNo = "ENG-" + carId,
            VINYear = "2026",
            StorageCodeInit = "KHO-NB",
            StorageCodeCurrent = "KHO-NB",
            CQStartDate = DateTime.Today.AddDays(-5),
            DocumentsStatus = "A",
            FlagisHTC = "1"
        }, "seed");

        await carSvc.CreateAsync(new CarCar
        {
            CarId = carId,
            DealerCode = dealerCode,
            SOCode = "SO-2026-001",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            SpecDescription = "Accent 1.5 AT",
            ColorCode = "W3H/BLK",
            AssemblyStatus = "CKD",
            VIN = vin,
            FlagMapVIN = "1",
            FlagAllowChangeVIN = "1",
            UnitPriceInit = 520_000_000m,
            UnitPriceActual = 515_000_000m,
            PaymentStatus = paymentStatus,
            DeliveryStatus = "P",
            FlagActive = "1",
            DepositDutyEndDate = DateTime.Today.AddDays(-10),
            DateEnd = DateTime.Today.AddDays(-5)
        }, "seed");
    }

    [Fact]
    public async Task CalcFnExpPmDc_FullWorkflow_And_NegativeGuards()
    {
        var (_, vinSvc, carSvc, _, calcSvc, _, _, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880001", "CAR-W8-01");

            // Âm: thứ tự kỳ tính sai -> CalcFnExpPmDcCreateHQ_InvalidTermDate
            var exBadDate = await Assert.ThrowsAsync<CarDomainException>(() => calcSvc.CreateHQAsync(new CalcFnExpPmDcCreateReq
            {
                DealerCode = "VS058",
                TermPrevFrom = DateTime.Today.AddDays(-10),
                TermPrevTo = DateTime.Today.AddDays(-20),
                TermFrom = DateTime.Today.AddDays(-5),
                TermTo = DateTime.Today,
                FnExpPercent = 8.5m,
                PmtDsTCGPercent = 4m,
                Details = [new CalcFnExpPmDcDtlInput { CarId = "CAR-W8-01" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CalcFnExpPmDcCreateHQ_InvalidTermDate", exBadDate.ErrorCode);

            // Âm: % ngoài 0..100 -> CalcFnExpPmDcCreateHQ_FnExpPercentInvalid
            var exPct = await Assert.ThrowsAsync<CarDomainException>(() => calcSvc.CreateHQAsync(new CalcFnExpPmDcCreateReq
            {
                DealerCode = "VS058",
                TermPrevFrom = DateTime.Today.AddDays(-45),
                TermPrevTo = DateTime.Today.AddDays(-16),
                TermFrom = DateTime.Today.AddDays(-15),
                TermTo = DateTime.Today,
                FnExpPercent = 120m,
                PmtDsTCGPercent = 4m,
                Details = [new CalcFnExpPmDcDtlInput { CarId = "CAR-W8-01" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CalcFnExpPmDcCreateHQ_FnExpPercentInvalid", exPct.ErrorCode);

            // Dương: Create -> ConfirmDL -> CancelHQ -> ConfirmDL -> Approve1HQ -> Approve2HQ -> Approve2DL
            var created = await calcSvc.CreateHQAsync(new CalcFnExpPmDcCreateReq
            {
                CaNo = "VS058-2606CA001",
                DealerCode = "VS058",
                TermPrevFrom = DateTime.Today.AddDays(-45),
                TermPrevTo = DateTime.Today.AddDays(-16),
                TermFrom = DateTime.Today.AddDays(-15),
                TermTo = DateTime.Today,
                FnExpPercent = 8.5m,
                PmtDsTCGPercent = 4m,
                Details = [new CalcFnExpPmDcDtlInput { CarId = "CAR-W8-01" }]
            }, "hq");
            Assert.Equal("P", created.DlrSignStatus);
            Assert.Equal("NS", created.FnExpStatus);

            // Exact == search
            Assert.Equal(0, (await calcSvc.SearchAsync(new CalcFnExpPmDcSearchFilter { DealerCode = "VS05" })).TotalCount);
            var searchRes = await calcSvc.SearchAsync(new CalcFnExpPmDcSearchFilter { CaNo = "VS058-2606CA001" });
            Assert.Equal(1, searchRes.TotalCount);
            Assert.True(searchRes.Items[0].FnTotalAmount_Total > 0m);

            // Âm: không thể Approve1HQ khi ĐL chưa Confirm
            var exJump = await Assert.ThrowsAsync<CarDomainException>(() => calcSvc.ApproveMultiHQAsync(["VS058-2606CA001"], "hq"));
            Assert.Equal("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_StatusNotMatched", exJump.ErrorCode);

            await calcSvc.ConfirmMultiDLAsync(["VS058-2606CA001"], "dl");
            // Âm: không thể DeleteHQ khi đã xác nhận A1
            var exDel = await Assert.ThrowsAsync<CarDomainException>(() => calcSvc.DeleteHQAsync("VS058-2606CA001", "hq"));
            Assert.Equal("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_Save_InvalidDlrSignStatus", exDel.ErrorCode);

            // CancelMultiHQ reset về P/P
            await calcSvc.CancelMultiHQAsync(["VS058-2606CA001"], "hq");
            await calcSvc.ConfirmMultiDLAsync(["VS058-2606CA001"], "dl");
            await calcSvc.ApproveMultiHQAsync(["VS058-2606CA001"], "hq");
            await calcSvc.Approve2HQAsync("VS058-2606CA001", null, null, "hq2");
            var signed = await calcSvc.Approve2DLAsync("VS058-2606CA001", "dl2");
            Assert.Equal("S", signed.FnExpStatus);
            Assert.Equal("A2", signed.DlrSignStatus);
            Assert.Equal("A2", signed.HTCSignStatus);
        }
    }

    [Fact]
    public async Task CarDocReqTCGList_And_CarInvoiceList_Verified()
    {
        var (_, vinSvc, carSvc, _, _, tcgSvc, invSvc, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880002", "CAR-W8-02");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880003", "CAR-W8-03");

            // 1. Car_DocReqTCGList
            var tcg = await tcgSvc.CreateAsync(new CarDocReqTcgCreateReq
            {
                DRTCGListCode = "2606DRT88001",
                Details =
                [
                    new CarDocReqTcgDtlInput { VIN = "RLUGT41DBST880002", CarId = "CAR-W8-02", DealerCode = "VS058" },
                    new CarDocReqTcgDtlInput { VIN = "RLUGT41DBST880003", CarId = "CAR-W8-03", DealerCode = "VS058" }
                ]
            }, "dl");
            Assert.Equal("P", tcg.DRTCGListStatus);

            // Âm: trùng VIN ở đề nghị khác đang hiệu lực
            var exDup = await Assert.ThrowsAsync<CarDomainException>(() => tcgSvc.CreateAsync(new CarDocReqTcgCreateReq
            {
                DRTCGListCode = "2606DRT88002",
                Details = [new CarDocReqTcgDtlInput { VIN = "RLUGT41DBST880002", CarId = "CAR-W8-02", DealerCode = "VS058" }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Car_DocReqTCGList_Create_CarIdBelongToAnotherDocReq", exDup.ErrorCode);

            // Xóa 1 chi tiết khi P -> thành công; duyệt chi tiết còn lại -> header tự lên A2
            await tcgSvc.DeleteDtlDLAsync([new CarDocReqTcgDtlKey { DRTCGListCode = "2606DRT88001", VIN = "RLUGT41DBST880003" }], "dl");
            await tcgSvc.Approve2DtlHQAsync("2606DRT88001", "RLUGT41DBST880002", "hq");
            var loadedTcg = await tcgSvc.GetByCodeAsync("2606DRT88001");
            Assert.NotNull(loadedTcg);
            Assert.Equal("A2", loadedTcg!.DRTCGListStatus);

            // Xóa hết chi tiết của master P -> tự xóa master rỗng (DocReq.cs:13657-13677)
            await tcgSvc.CreateAsync(new CarDocReqTcgCreateReq
            {
                DRTCGListCode = "2606DRT88003",
                Details = [new CarDocReqTcgDtlInput { VIN = "RLUGT41DBST880003", CarId = "CAR-W8-03", DealerCode = "VS058" }]
            }, "dl");
            await tcgSvc.DeleteDtlDLAsync([new CarDocReqTcgDtlKey { DRTCGListCode = "2606DRT88003", VIN = "RLUGT41DBST880003" }], "dl");
            Assert.Null(await tcgSvc.GetByCodeAsync("2606DRT88003"));

            // 2. Car_InvoiceList
            var exEmptyInv = await Assert.ThrowsAsync<CarDomainException>(() => invSvc.CreateHQAsync(new CarInvoiceListCreateReq
            {
                InvoiceListCode = "",
                Details = [new CarInvoiceListDetailInput { CarId = "CAR-W8-02", InvoiceNo = "HD01", InvoiceDate = DateTime.Today, InvoiceDealerCode = "VS058" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_InvoiceList_Create_HQ_InvoiceListCodeNullOrEmpty", exEmptyInv.ErrorCode);

            var inv = await invSvc.CreateHQAsync(new CarInvoiceListCreateReq
            {
                InvoiceListCode = "2606IVL88001",
                Details = [new CarInvoiceListDetailInput { CarId = "CAR-W8-02", InvoiceNo = "HD-88001", InvoiceDate = DateTime.Today, InvoiceDealerCode = "VS058" }]
            }, "hq");
            Assert.Single(inv.Details);
            Assert.Equal(1, (await invSvc.SearchAsync(new CarInvoiceListSearchFilter { InvoiceNo = "HD-88001" })).TotalCount);
        }
    }

    [Fact]
    public async Task CarTestCar_And_CarTransportMinutes_StateTransitions_Verified()
    {
        var (db, vinSvc, carSvc, _, _, _, _, tcSvc, tmSvc, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880004", "CAR-W8-04");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880005", "CAR-W8-05");

            // 1. Car_TestCar: âm EffDateEnd < EffDateStart
            var exDate = await Assert.ThrowsAsync<CarDomainException>(() => tcSvc.CreateDLAsync(new CarTestCarCreateReq
            {
                TestCarCode = "2606TC88001",
                DealerCode = "VS058",
                Details = [new CarTestCarDtlInput { CarId = "CAR-W8-04", EffDateStart = DateTime.Today, EffDateEnd = DateTime.Today.AddDays(-1) }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Car_TestCar_Save_Input_InvalidEffDateEndAfterEffDateStart", exDate.ErrorCode);

            var tc = await tcSvc.CreateDLAsync(new CarTestCarCreateReq
            {
                TestCarCode = "2606TC88001",
                DealerCode = "VS058",
                Remark = "Ghi chú ban đầu",
                Details = [new CarTestCarDtlInput { CarId = "CAR-W8-04", EffDateStart = DateTime.Today, EffDateEnd = DateTime.Today.AddDays(30) }]
            }, "dl");

            // Partial PUT anti-wipe: Details = null giữ nguyên chi tiết
            var tcUpd = await tcSvc.UpdateDLAsync("2606TC88001", new CarTestCarUpdateReq { Remark = "Đã cập nhật" }, "dl");
            Assert.Single(tcUpd.Details);
            Assert.Equal("Đã cập nhật", tcUpd.Remark);

            await tcSvc.ApproveAHQAsync("2606TC88001", "hq");
            await tcSvc.ApproveFHQAsync("2606TC88001", "hq");
            var carAfterF = await db.CarCars.FirstAsync(x => x.CarId == "CAR-W8-04");
            Assert.Equal("1", carAfterF.FlagTestCar);

            await tcSvc.CancelDtlHQAsync("2606TC88001", ["CAR-W8-04"], "hq");
            var carAfterCancel = await db.CarCars.FirstAsync(x => x.CarId == "CAR-W8-04");
            Assert.Equal("0", carAfterCancel.FlagTestCar);

            // 2. Car_TransportMinutes: Create -> Approve1DL -> HTCAppr1 -> Approve2HQ
            var exWrongDealer = await Assert.ThrowsAsync<CarDomainException>(() => tmSvc.CreateDLAsync(new CarTransportMinutesCreateReq
            {
                TransportMinutesNo = "2606TMN88001",
                DealerCode = "OTHER",
                Details = [new CarTransportMinutesDtlInput { CarId = "CAR-W8-05" }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Car_TransportMinutes_Create_CarIdBelongToAnotherDealer", exWrongDealer.ErrorCode);

            var tm = await tmSvc.CreateDLAsync(new CarTransportMinutesCreateReq
            {
                TransportMinutesNo = "2606TMN88001",
                DealerCode = "VS058",
                Details = [new CarTransportMinutesDtlInput { CarId = "CAR-W8-05", GuaranteeNo = "BL-88", BankCode = "TCB" }]
            }, "dl");
            Assert.Equal("P", tm.TransportMinutesStatus);

            await tmSvc.Approve1DLAsync("2606TMN88001", null, "dl");
            await tmSvc.HTCAppr1HQAsync("2606TMN88001", "hq1");
            var tmA2 = await tmSvc.Approve2HQAsync("2606TMN88001", null, "hq2");
            Assert.Equal("A2", tmA2.HTCTransportMinutesStatus);
            Assert.Equal("A", tmA2.TransportMinutesStatus);
            Assert.Equal("A", tmA2.Details[0].TransportMinutesDtlStatus);
        }
    }

    [Fact]
    public async Task CarUpdPrice_CarVINProfile_ConfigMapVINCarCarInput_Verified()
    {
        var (db, vinSvc, carSvc, grtSvc, _, _, _, _, _, updSvc, vpSvc, cfgSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880006", "CAR-W8-06", "VS058", "P");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST880007", "CAR-W8-07", "VS058", "A");

            // 1. CarUpdPrice: PaymentStatus != 'P' bị chặn
            var exPaid = await Assert.ThrowsAsync<CarDomainException>(() => updSvc.UpdatePriceHQAsync(new CarUpdPriceReq
            {
                CarId = "CAR-W8-07",
                UnitPriceActualNew = 530_000_000m,
                CheckTestCar = "1"
            }, false, "hq"));
            Assert.Equal("ErridNDMSSales.Car_Car_Update01_PaymentStatusNotMatched", exPaid.ErrorCode);

            var updatedCar = await updSvc.UpdatePriceHQAsync(new CarUpdPriceReq
            {
                CarId = "CAR-W8-06",
                UnitPriceActualNew = 525_000_000m,
                CheckTestCar = "1"
            }, true, "sales");
            Assert.Equal(525_000_000m, updatedCar.UnitPriceActual);

            // ImportBatchHQAsync rollback toàn batch khi dòng sau lỗi
            var exBatch = await Assert.ThrowsAsync<CarDomainException>(() => updSvc.ImportBatchHQAsync(
            [
                new CarUpdPriceReq { CarId = "CAR-W8-06", UnitPriceActualNew = 540_000_000m },
                new CarUpdPriceReq { CarId = "CAR-W8-07", UnitPriceActualNew = 540_000_000m }
            ], "hq"));
            Assert.Equal("ErridNDMSSales.Car_Car_Update01_PaymentStatusNotMatched", exBatch.ErrorCode);
            var car6AfterFail = await db.CarCars.AsNoTracking().FirstAsync(c => c.CarId == "CAR-W8-06");
            Assert.Equal(525_000_000m, car6AfterFail.UnitPriceActual);

            // CarVINProfile.UpdateDateStartHQAsync âm -> hằng thật CommonAppData_PaymentGuaranteeDetailNotFound
            var exNotFoundGrt = await Assert.ThrowsAsync<CarDomainException>(() => vpSvc.UpdateDateStartHQAsync(new CarVinProfileDateStartReq
            {
                GuaranteeNo = "NO-SUCH-BL",
                CarId = "CAR-W8-06",
                GuaranteeValueNew = 400_000_000m,
                DateExpired = DateTime.Today.AddDays(30),
                FlagDtlDiscount = "0"
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailNotFound", exNotFoundGrt.ErrorCode);

            // 2. CarVINProfile: kiểm tra chuyển nhượng bị chặn khi chưa có InvoiceNoFactory, partial update giữ nguyên trường khác
            var exNoInvFac = await Assert.ThrowsAsync<CarDomainException>(() => vpSvc.UpdMultiInvTransferredHQAsync(
            [
                new CarVinProfileInvTransferredItem { VIN = "RLUGT41DBST880006", InvoiceNoTransferred = "CG-001", InvoiceTransferredDate = DateTime.Today }
            ], "hq"));
            Assert.Equal("ErridNDMSSales.Car_VIN_UpdMulti_InvoiceTransferred_TCGInvoiceNotExist", exNoInvFac.ErrorCode);

            await vpSvc.UpdMultiInvFactoryHQAsync(
            [
                new CarVinProfileInvFactoryItem { VIN = "RLUGT41DBST880006", InvoiceNoFactory = "NM-001", InvoiceFactoryDate = DateTime.Today }
            ], "hq");
            await vpSvc.UpdMultiProfileHQAsync(
            [
                new CarVinProfileUpdateItem { VIN = "RLUGT41DBST880006", CQNo = "CQ-88006", CONo = "CO-88006", MortageBankCode = "TCB", MortageStartDate = DateTime.Today.AddDays(-2) }
            ], "hq");
            await vpSvc.UpdBillNoHQAsync(new CarVinProfileBillNoReq { VIN = "RLUGT41DBST880006", BillNo = "BILL-88", MortageEndDate = DateTime.Today }, "hq");
            var vinProfile = await vpSvc.GetByVinAsync("RLUGT41DBST880006");
            Assert.NotNull(vinProfile);
            Assert.Equal("NM-001", vinProfile!.InvoiceNoFactory);
            Assert.Equal("CQ-88006", vinProfile.CQNo);
            Assert.Equal("BILL-88", vinProfile.BillNo);

            // 3. Config_MapVINCarCarInput: ngày quá khứ bị chặn; tạo mới tự đóng bản cũ cùng ModelCode
            var exPast = await Assert.ThrowsAsync<CarDomainException>(() => cfgSvc.CreateAsync(new ConfigMapVinCarCarInputCreateReq
            {
                ModelCode = "BN7I-CKD",
                EffDateStart = DateTime.Today.AddDays(-1),
                Details = [new ConfigMapVinCarCarInputDtlInput { DCPType = "DEPOSIT", ValPmtDepositPercentFrom = 20, ValPmtDepositPercentTo = 100 }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Config_MapVINCarCarInput_Add_InvalidEffDateStartAfterSysDate", exPast.ErrorCode);

            var cfg1 = await cfgSvc.CreateAsync(new ConfigMapVinCarCarInputCreateReq
            {
                CfgATMVIpCode = "2606CFG88001",
                ModelCode = "BN7I-CKD",
                EffDateStart = DateTime.Today,
                Details = [new ConfigMapVinCarCarInputDtlInput { DCPType = "DEPOSIT", ValPmtDepositPercentFrom = 20, ValPmtDepositPercentTo = 100, FlagIsExistGuarantee = "1" }]
            }, "hq");
            Assert.Equal("1", cfg1.FlagActive);

            var cfg2 = await cfgSvc.CreateAsync(new ConfigMapVinCarCarInputCreateReq
            {
                CfgATMVIpCode = "2606CFG88002",
                ModelCode = "BN7I-CKD",
                EffDateStart = DateTime.Today.AddDays(5),
                Details = [new ConfigMapVinCarCarInputDtlInput { DCPType = "FULL", ValPmtDepositPercentFrom = 100, ValPmtDepositPercentTo = 100, FlagIsExistGuarantee = "0" }]
            }, "hq");
            Assert.Equal("1", cfg2.FlagActive);
            var cfg1Reload = await db.ConfigMapVinCarCarInputs.AsNoTracking().FirstAsync(x => x.CfgATMVIpCode == "2606CFG88001");
            Assert.Equal("0", cfg1Reload.FlagActive);
        }
    }
}
