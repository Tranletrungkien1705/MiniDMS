using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 2 cho cụm Pmt_Guarantee & Pmt_Payment (2023.3.DMS.Sales):
/// - Guard + mã lỗi nguồn ErridNDMSSales.*
/// - Công thức PaymentValue = TotalAmount - DiscountValue, AvailableGuarantee = TotalAmount - AllocatedAmount,
///   TermWarning = TermActual - 3, Fee >0 <=3 (PERCENT), FlagDtlDiscount (KCK/CKTT → '0')
/// - Side-effect LIVE liên kết Car_Car (PaymentStatus, DutyCompletePercent, TotalCompletedDate, GrtEndDate)
///   và Pmt_Guarantee (DateEnd, AvailableGuarantee) qua ConfirmHQ ↔ UndoConfirmHQ
/// - Partial Update chống wipe cột & lọc FlagDateEnd ('1'/'2')
/// </summary>
public class PmtWave2ServiceTests
{
    private static (AppDbContext db, ICarCarService carSvc, IPmtGuaranteeService grtSvc, IPmtPaymentService pmtSvc, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        // Guard PmtGuarantee_CreateDL_DealerContractNotFound: đại lý VS058 phải có hợp đồng đại lý hợp lệ
        db.CtDealerContracts.Add(new CtDealerContract
        {
            DlrCtrNo = "HD-VS058-001",
            DealerCode = "VS058",
            DlrSignStatus = "A",
            HTCSignStatus = "A2",
            DlrCtrStatus = "S"
        });
        db.SaveChanges();

        var carSvc = new CarCarService(db);
        var grtSvc = new PmtGuaranteeService(db);
        var pmtSvc = new PmtPaymentService(db, grtSvc);
        return (db, carSvc, grtSvc, pmtSvc, conn);
    }

    private static async Task<CarCar> SeedCar(ICarCarService carSvc, string carId, string dealerCode = "VS058", decimal price = 500_000_000m, string soCode = "SO-2026-001")
    {
        return await carSvc.CreateAsync(new CarCar
        {
            CarId = carId,
            DealerCode = dealerCode,
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            SOCode = soCode,
            UnitPriceInit = price,
            UnitPriceActual = price,
            FlagActive = "1",
            FlagisHTC = "1",
            PaymentStatus = "P",
            DeliveryStatus = "N"
        }, "seed");
    }

    [Fact]
    public async Task Guarantee_CreateDL_Guards_FeeOver3_DateRange_SumMismatch_AndDiscountPolicy()
    {
        var (_, carSvc, grtSvc, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCar(carSvc, "CAR-GRT-001", "VS058", 500_000_000m, "SO-2026-KCK");

            // Guard Fee PERCENT > 3 (QA fix C1)
            var exFee = await Assert.ThrowsAsync<CarDomainException>(() => grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00001",
                BankGuaranteeNo = "MB-001",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(60),
                Term = 60,
                TermActual = 60,
                TotalAmount = 400_000_000m,
                TypeFee = "PERCENT",
                Fee = 3.5m,
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-GRT-001", GuaranteeValue = 400_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Pmt_Guarantee_Create_InvalidFee", exFee.ErrorCode);

            // Guard DateExpired < DateOpen + TermActual
            var exDate = await Assert.ThrowsAsync<CarDomainException>(() => grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00001",
                BankGuaranteeNo = "MB-001",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(10),
                Term = 30,
                TermActual = 30,
                TotalAmount = 400_000_000m,
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-GRT-001", GuaranteeValue = 400_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Pmt_Guarantee_Create_InvalidDateExpired", exDate.ErrorCode);

            // Guard CheckSumAmountFailed
            var exSum = await Assert.ThrowsAsync<CarDomainException>(() => grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00001",
                BankGuaranteeNo = "MB-001",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(60),
                Term = 60,
                TermActual = 60,
                TotalAmount = 450_000_000m,
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-GRT-001", GuaranteeValue = 400_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Pmt_Guarantee_Create_CheckSumAmountFailed", exSum.ErrorCode);

            // Happy path + kiểm công thức + chính sách KCK → FlagDtlDiscount='0'
            var created = await grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00001",
                BankGuaranteeNo = "MB-001",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(60),
                Term = 60,
                TermActual = 60,
                TotalAmount = 400_000_000m,
                TypeFee = "PERCENT",
                Fee = 1.5m,
                Remark = "BL gốc",
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-GRT-001", GuaranteeValue = 400_000_000m }]
            }, "dl");

            Assert.Equal(57, created.TermWarning);
            Assert.Equal(400_000_000m, created.AvailableGuarantee);
            Assert.Single(created.Details);
            Assert.Equal(80m, created.Details[0].GuaranteePercent);
            Assert.Equal("0", created.Details[0].FlagDtlDiscount); // SOCode kết thúc KCK

            // Guard CarId đã thuộc BL khác → 409
            var exDupCar = await Assert.ThrowsAsync<CarDomainException>(() => grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00002",
                BankGuaranteeNo = "MB-002",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(60),
                Term = 60,
                TermActual = 60,
                TotalAmount = 100_000_000m,
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-GRT-001", GuaranteeValue = 100_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Pmt_Guarantee_Create_CarIdBelongToAnotherGuarantee", exDupCar.ErrorCode);

            // Partial UpdateHQ không wipe BankGuaranteeNo hay Fee
            var upd = await grtSvc.UpdateHQAsync("2612GRT00001", new PmtGuaranteeUpdateReq { Remark = "Cập nhật ghi chú" }, "hq");
            Assert.Equal("Cập nhật ghi chú", upd.Remark);
            Assert.Equal("MB-001", upd.BankGuaranteeNo);
            Assert.Equal(1.5m, upd.Fee);
        }
    }

    [Fact]
    public async Task EndToEnd_GuaranteeApprove_PaymentConfirm_UndoConfirm_SideEffects_AndRejectARGuard()
    {
        var (_, carSvc, grtSvc, pmtSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCar(carSvc, "CAR-FLOW-001", "VS058", 500_000_000m, "SO-2026-009");

            // 1. Tạo BL 400tr (80%)
            await grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00100",
                BankGuaranteeNo = "MB-FLOW-100",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(60),
                Term = 60,
                TermActual = 60,
                TotalAmount = 400_000_000m,
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-FLOW-001", GuaranteeValue = 400_000_000m }]
            }, "dl");

            // ApproveHQ thiếu BankCodeMonitor với NH MBB → bị chặn
            var exMon = await Assert.ThrowsAsync<CarDomainException>(() =>
                grtSvc.ApproveHQAsync("2612GRT00100", new PmtGuaranteeApproveReq(60, 60, null), "hq"));
            Assert.Equal("ErridNDMSSales.PmtGuarantee_ApproveHQ_BankCodeMonitorRequiredForNonTCGDealer", exMon.ErrorCode);

            // ApproveHQ thành công → đồng bộ Car_Car.GrtEndDate & DateStart
            await grtSvc.ApproveHQAsync("2612GRT00100", new PmtGuaranteeApproveReq(60, 60, "MBB-GS"), "hq");
            var carAfterGrt = (await carSvc.GetByCarIdAsync("CAR-FLOW-001"))!.Car;
            Assert.Equal(DateTime.Today.AddDays(60), carAfterGrt.GrtEndDate);
            Assert.Equal(DateTime.Today, carAfterGrt.DateStart);

            // 2. Tạo phiếu thanh toán cọc 100tr (20%, tự có) + chiết khấu 5tr → PaymentValue = 95tr, TransferType = INHOUSE
            var pmtDeposit = await pmtSvc.CreateDLAsync(new PmtPaymentCreateReq
            {
                PaymentNo = "2612PMT00101",
                DealerCode = "VS058",
                PaymentType = "PMT",
                BankPaymentNo = "UNC-101",
                TotalAmount = 100_000_000m,
                DiscountValue = 5_000_000m,
                BankCodeSend = "MBB",
                BankAccountSend = "111222333",
                BankCodeReceive = "MBB",
                BankAccountReceive = "999888777",
                Funds = "1",
                Details = [new PmtPaymentDetailCreateItem { CarId = "CAR-FLOW-001", Amount = 100_000_000m }]
            }, "dl");
            Assert.Equal(95_000_000m, pmtDeposit.PaymentValue);
            Assert.Equal("INHOUSE", pmtDeposit.TransferType);

            // Guard OverDeposit: tạo thêm cọc 10tr → cọc (110tr) + BL (400tr) > 500tr → bị chặn
            var exOver = await Assert.ThrowsAsync<CarDomainException>(() => pmtSvc.CreateDLAsync(new PmtPaymentCreateReq
            {
                PaymentNo = "2612PMT00102",
                DealerCode = "VS058",
                PaymentType = "PMT",
                TotalAmount = 10_000_000m,
                BankAccountReceive = "999888777",
                Funds = "1",
                Details = [new PmtPaymentDetailCreateItem { CarId = "CAR-FLOW-001", Amount = 10_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.CmApp_Pmt_Payment_DtlPositive_AccumulateOverDeposit", exOver.ErrorCode);

            // Duyệt & Xác nhận phiếu cọc 100tr → Car_Car.DutyCompletePercent = 20%, PaymentStatus vẫn 'P'
            await pmtSvc.ApproveAHQAsync("2612PMT00101", new PmtPaymentApproveReq(null, DateTime.Today, null, null), "hq");
            await pmtSvc.ConfirmHQAsync("2612PMT00101", new PmtPaymentConfirmReq("KT-2026-00101", DateTime.Today), "hq");
            var car20 = (await carSvc.GetByCarIdAsync("CAR-FLOW-001"))!.Car;
            Assert.Equal(20m, car20.DutyCompletePercent);
            Assert.Equal("P", car20.PaymentStatus);

            // 3. Tạo phiếu thanh toán bảo lãnh 400tr (80%, vốn vay Funds='0')
            // Guard thiếu BankLending khi Funds='0'
            var exLoan = await Assert.ThrowsAsync<CarDomainException>(() => pmtSvc.CreateDLAsync(new PmtPaymentCreateReq
            {
                PaymentNo = "2612PMT00103",
                DealerCode = "VS058",
                PaymentType = "PMT",
                TotalAmount = 400_000_000m,
                BankAccountReceive = "999888777",
                Funds = "0",
                Details = [new PmtPaymentDetailCreateItem { CarId = "CAR-FLOW-001", GuaranteeNo = "2612GRT00100", Amount = 400_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Pmt_Payment_Save_BankLendingEmpty", exLoan.ErrorCode);

            await pmtSvc.CreateDLAsync(new PmtPaymentCreateReq
            {
                PaymentNo = "2612PMT00103",
                DealerCode = "VS058",
                PaymentType = "PMT",
                TotalAmount = 400_000_000m,
                BankCodeSend = "VCB",
                BankAccountSend = "00112233",
                BankCodeReceive = "MBB",
                BankAccountReceive = "999888777",
                Funds = "0",
                BankLending = "VCB",
                InterestRate = 7.2m,
                LoanPeriod = 6m,
                Details = [new PmtPaymentDetailCreateItem { CarId = "CAR-FLOW-001", GuaranteeNo = "2612GRT00100", Amount = 400_000_000m }]
            }, "dl");

            // Guard RejectGrtAHQ phải bị chặn vì đã có thanh toán active liên kết BL
            var exRejGrt = await Assert.ThrowsAsync<CarDomainException>(() =>
                grtSvc.RejectGrtAHQAsync("2612GRT00100", "Thử hủy", "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_Guarantee_Reject_AR_AccumulatePaymentNotZero", exRejGrt.ErrorCode);

            // PushBankDL + UpdateInterestRateHQ (đồng bộ xuống detail)
            var pushed = await pmtSvc.PushBankDLAsync("2612PMT00103", "dl");
            Assert.Equal("1", pushed.PmtBakingStatus);
            await pmtSvc.UpdateInterestRateHQAsync([new PmtPaymentInterestRateItem("2612PMT00103", 8.1m, 9m)], "hq");
            var afterRate = await pmtSvc.GetByPaymentNoAsync("2612PMT00103");
            Assert.Equal(8.1m, afterRate!.InterestRate);
            Assert.Equal(8.1m, afterRate.Details[0].InterestRate);

            // ApproveA + ConfirmHQ phiếu 400tr → Car_Car đủ 100% ('F') VÀ Pmt_Guarantee tất toán (DateEnd != null, AvailableGuarantee = 0)
            await pmtSvc.ApproveAHQAsync("2612PMT00103", new PmtPaymentApproveReq(null, DateTime.Today, null, null), "hq");
            await pmtSvc.ConfirmHQAsync("2612PMT00103", new PmtPaymentConfirmReq("KT-2026-00103", DateTime.Today), "hq");

            var car100 = (await carSvc.GetByCarIdAsync("CAR-FLOW-001"))!.Car;
            var grtSettled = await grtSvc.GetByGuaranteeNoAsync("2612GRT00100");
            Assert.Equal("F", car100.PaymentStatus);
            Assert.Equal(100m, car100.DutyCompletePercent);
            Assert.NotNull(car100.TotalCompletedDate);
            Assert.Equal(0m, grtSettled!.AvailableGuarantee);
            Assert.NotNull(grtSettled.DateEnd);

            // Search FlagDateEnd='1' (đã tất toán) ra 1, '2' (chưa tất toán) ra 0
            Assert.Single((await grtSvc.SearchAsync(new PmtGuaranteeSearchFilter { FlagDateEnd = "1" })).Items);
            Assert.Empty((await grtSvc.SearchAsync(new PmtGuaranteeSearchFilter { FlagDateEnd = "2" })).Items);

            // UndoConfirmHQ (F → A) → Car_Car quay lại 'P' (20%) và Pmt_Guarantee.DateEnd xóa về null
            await pmtSvc.UndoConfirmHQAsync("2612PMT00103", "hq");
            var carReverted = (await carSvc.GetByCarIdAsync("CAR-FLOW-001"))!.Car;
            var grtReverted = await grtSvc.GetByGuaranteeNoAsync("2612GRT00100");
            Assert.Equal("P", carReverted.PaymentStatus);
            Assert.Equal(20m, carReverted.DutyCompletePercent);
            Assert.Null(grtReverted!.DateEnd);
            Assert.Equal(400_000_000m, grtReverted.AvailableGuarantee);
        }
    }

    [Fact]
    public async Task Guarantee_AuditW2_GuardsStatusA_AndRecalculatesSettlementOnValueUpdate()
    {
        var (_, carSvc, grtSvc, pmtSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCar(carSvc, "CAR-AUD-001", "VS058", 500_000_000m);

            var g = await grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "2612GRT00200",
                BankGuaranteeNo = "MB-AUD-200",
                DealerCode = "VS058",
                BankCode = "MBB",
                GuaranteeType = "BL",
                DateOpen = DateTime.Today.AddDays(-10),
                DateExpired = DateTime.Today.AddDays(50),
                Term = 60,
                TermActual = 60,
                TotalAmount = 400_000_000m,
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-AUD-001", GuaranteeValue = 400_000_000m }]
            }, "dl");

            // Khi BL đang ở trạng thái 'P' → chặn UpdDateExpiredHQ / UpdDateEndHQ / UpdGuaranteeValueHQ
            var exSt1 = await Assert.ThrowsAsync<CarDomainException>(() =>
                grtSvc.UpdDateExpiredHQAsync(g.GuaranteeNo, new PmtGuaranteeUpdDateExpiredReq("CAR-AUD-001", DateTime.Today.AddDays(70)), "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched", exSt1.ErrorCode);

            var exSt2 = await Assert.ThrowsAsync<CarDomainException>(() =>
                grtSvc.UpdGuaranteeValueHQAsync(g.GuaranteeNo, new PmtGuaranteeUpdValueReq("CAR-AUD-001", 350_000_000m), "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched", exSt2.ErrorCode);

            // Duyệt BL (P → A) với DateStart = Today
            await grtSvc.ApproveHQAsync(g.GuaranteeNo, new PmtGuaranteeApproveReq(60, 60, "MBB-GS"), "hq");

            // Guard DateEndNew <= DateStart → InvalidDateEnd
            var exEnd = await Assert.ThrowsAsync<CarDomainException>(() =>
                grtSvc.UpdDateEndHQAsync(g.GuaranteeNo, new PmtGuaranteeUpdDateEndReq("CAR-AUD-001", DateTime.Today), "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateDateEnd_InvalidDateEnd", exEnd.ErrorCode);

            // Guard DateExpiredNew <= DateStart → InvalidDateExpired
            var exExp = await Assert.ThrowsAsync<CarDomainException>(() =>
                grtSvc.UpdDateExpiredHQAsync(g.GuaranteeNo, new PmtGuaranteeUpdDateExpiredReq("CAR-AUD-001", DateTime.Today), "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateDateExpired_InvalidDateExpired", exExp.ErrorCode);

            // Thanh toán xác nhận 350tr qua BL
            await pmtSvc.CreateDLAsync(new PmtPaymentCreateReq
            {
                PaymentNo = "2612PMT00201",
                DealerCode = "VS058",
                PaymentType = "PMT",
                TotalAmount = 350_000_000m,
                BankCodeSend = "MBB",
                BankAccountSend = "001",
                BankCodeReceive = "MBB",
                BankAccountReceive = "999",
                Funds = "1",
                Details = [new PmtPaymentDetailCreateItem { CarId = "CAR-AUD-001", GuaranteeNo = g.GuaranteeNo, Amount = 350_000_000m }]
            }, "dl");
            await pmtSvc.ApproveAHQAsync("2612PMT00201", new PmtPaymentApproveReq(null, DateTime.Today, null, null), "hq");
            await pmtSvc.ConfirmHQAsync("2612PMT00201", new PmtPaymentConfirmReq("KT-AUD-201", DateTime.Today), "hq");

            // Giảm GT BL về đúng 350tr → RecalculateSettlementAsync tự tất toán BL (DateEnd != null, AvailableGuarantee = 0)
            var updatedGrt = await grtSvc.UpdGuaranteeValueHQAsync(g.GuaranteeNo, new PmtGuaranteeUpdValueReq("CAR-AUD-001", 350_000_000m), "hq");
            Assert.NotNull(updatedGrt.DateEnd);
            Assert.Equal(0m, updatedGrt.AvailableGuarantee);
        }
    }
}
