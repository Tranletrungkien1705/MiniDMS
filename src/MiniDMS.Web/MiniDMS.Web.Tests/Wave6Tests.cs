using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 6:
/// - Vá 4 nhóm AUDIT_FIX_QUEUE_MiniDMS_W5 (OrdSalesOrderRoot, CTDealerContract, StoDlvMinutes, ReqRequestInvoice)
/// - 6 cụm mới Wave 6: Mst_SalesMan, Plan_EstimateOrder, SPL_SalesPolicyMst, Pmt_PaymentPDI, VAT_HTCInvoice, Car_DocReqList
/// </summary>
public class Wave6Tests
{
    private static (
        AppDbContext db,
        ICarVinService vinSvc,
        ICarCarService carSvc,
        ICarDeliveryOrderService lxxSvc,
        IStoTranspReqService ycvtSvc,
        IOrdSalesOrderRootService sorSvc,
        ICtDealerContractService ctrSvc,
        IStoDlvMinutesService bbgnSvc,
        IReqRequestInvoiceService invSvc,
        IMstSalesManService smSvc,
        IPlanEstimateOrderService pleSvc,
        ISplSalesPolicyMstService splSvc,
        IPmtPaymentPdiService pdiSvc,
        IVatHtcInvoiceService htcSvc,
        ICarDocReqListService drlSvc,
        SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "TestOrg", ApiKey = "test-org" });
        db.SaveChanges();

        return (
            db,
            new CarVinService(db),
            new CarCarService(db),
            new CarDeliveryOrderService(db),
            new StoTranspReqService(db),
            new OrdSalesOrderRootService(db),
            new CtDealerContractService(db),
            new StoDlvMinutesService(db),
            new ReqRequestInvoiceService(db),
            new MstSalesManService(db),
            new PlanEstimateOrderService(db),
            new SplSalesPolicyMstService(db),
            new PmtPaymentPdiService(db),
            new VatHtcInvoiceService(db),
            new CarDocReqListService(db),
            conn
        );
    }

    private static async Task SeedCarAndVinAsync(ICarVinService vinSvc, ICarCarService carSvc, string vin, string carId, string dealerCode = "VS058")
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
            CQStartDate = DateTime.Today.AddDays(-3),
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
            PaymentStatus = "F", // đủ 100% thanh toán → qua guard Approve2 LXX
            DeliveryStatus = "P",
            FlagActive = "1"
        }, "seed");
    }

    [Fact]
    public async Task Wave5_AuditQueue_All4Groups_Verified()
    {
        var (db, vinSvc, carSvc, lxxSvc, ycvtSvc, sorSvc, ctrSvc, bbgnSvc, invSvc, _, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990001", "CAR-W5F-01");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST990002", "CAR-W5F-02");

            // 1. OrdSalesOrderRoot: DealerCode exact =, OrderMonth/SORStatusDtl, Cancel2HQ reverts A->P for U, FinishHQ SPCode guard
            var sorU = await sorSvc.CreateDLAsync(new OrdSalesOrderRootCreateReq
            {
                SORCode = "2612SOU99001",
                SOType = "U",
                DealerCode = "VS058",
                SPCode = "KCK",
                MonthOrder = "2026-12",
                Details = [new OrdSalesOrderRootDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", UnitPriceInit = 500_000_000m, RequestedQuantity = 2 }]
            }, "dl");

            Assert.Equal(0, (await sorSvc.SearchAsync(new OrdSalesOrderRootSearchFilter { DealerCode = "VS05" })).TotalCount);
            Assert.Equal(1, (await sorSvc.SearchAsync(new OrdSalesOrderRootSearchFilter { DealerCode = "VS058", OrderMonth = "2026-12", SORStatusDtl = "P" })).TotalCount);

            await sorSvc.Approve1HQAsync("2612SOU99001", new OrdSalesOrderRootApproveReq
            {
                Details = [new OrdSalesOrderRootApproveItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", ApprovedQuantity = 2, ApprovedDate = DateTime.Today }]
            }, "hq");

            var reverted = await sorSvc.Cancel2HQAsync("2612SOU99001", "hq");
            Assert.Equal("P", reverted.SORStatus);
            Assert.Equal("P", reverted.Details[0].SORStatusDtl);
            Assert.Equal(0, reverted.Details[0].Approved1Quantity);

            // SPCode not in {CSC,KCK,CCK,DLM,NG} blocked at FinishHQ
            await sorSvc.CreateDLAsync(new OrdSalesOrderRootCreateReq
            {
                SORCode = "2612SOU99002",
                SOType = "U",
                DealerCode = "VS058",
                SPCode = "OTHER",
                MonthOrder = "2026-12",
                Details = [new OrdSalesOrderRootDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", UnitPriceInit = 500_000_000m, RequestedQuantity = 1 }]
            }, "dl");
            await sorSvc.Approve1HQAsync("2612SOU99002", new OrdSalesOrderRootApproveReq
            {
                Details = [new OrdSalesOrderRootApproveItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", ApprovedQuantity = 1, ApprovedDate = DateTime.Today }]
            }, "hq");
            var exSpFinish = await Assert.ThrowsAsync<CarDomainException>(() => sorSvc.FinishHQAsync("2612SOU99002", "hq"));
            Assert.Equal("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Finish_NotAllowSPCode", exSpFinish.ErrorCode);

            // 2. CTDealerContract: exact DealerCode, duplicate CarId guard, CancelDL/RejectHQ require DlrSign=A, Approve2 requires FileName
            await ctrSvc.CreateDLAsync(new CtDealerContractCreateReq
            {
                DlrCtrNo = "HD-W5F-001",
                DealerCode = "VS058",
                DCPType = "TTBL",
                Details = [new CtDealerContractDetailInputItem { CarId = "CAR-W5F-01", OriginNo = "TK-01", ProductionYear = "2026", UnitPrice = 515_000_000m }]
            }, "dl");
            Assert.Equal(0, (await ctrSvc.SearchAsync(new CtDealerContractSearchFilter { DealerCode = "VS05" })).TotalCount);

            var exDupCar = await Assert.ThrowsAsync<CarDomainException>(() => ctrSvc.CreateDLAsync(new CtDealerContractCreateReq
            {
                DlrCtrNo = "HD-W5F-002",
                DealerCode = "VS058",
                DCPType = "TTBL",
                Details = [new CtDealerContractDetailInputItem { CarId = "CAR-W5F-01", OriginNo = "TK-01", ProductionYear = "2026", UnitPrice = 515_000_000m }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.DMS40_CT_DealerContract_CheckCar_Input_ExistContractInvalidStatus", exDupCar.ErrorCode);

            var exCancelDraft = await Assert.ThrowsAsync<CarDomainException>(() => ctrSvc.CancelDLAsync("HD-W5F-001", "cancel", "dl"));
            Assert.Equal("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", exCancelDraft.ErrorCode);

            await ctrSvc.ApproveDLAsync("HD-W5F-001", new CtDealerContractApproveFileReq("HD_W5F_001_DL.pdf", null), "dl");
            await ctrSvc.Approve1HQAsync("HD-W5F-001", null, "hq1");
            var exEmptyFile = await Assert.ThrowsAsync<CarDomainException>(() => ctrSvc.Approve2HQAsync("HD-W5F-001", new CtDealerContractApproveFileReq("", null), "hq2"));
            Assert.Equal("ErridNDMSSales.DMS40_CT_DealerContract_HTCApprove2_Input_FileNameIsEmpty", exEmptyFile.ErrorCode);

            // 3. StoDlvMinutes: ApproveHQ updates CarDeliveryOrderDetail.DeliveryOutDate = DlvStartDate & duplicate (VIN, TranspReqNo) guard
            await lxxSvc.CreateHQAsync(new CarDeliveryOrderCreateReq
            {
                DeliveryOrderNo = "2612LXX99001",
                DealerCode = "VS058",
                Details = [new CarDeliveryOrderDetailInputItem { CarId = "CAR-W5F-02" }]
            }, "hq");
            await lxxSvc.Approve1ConfirmHQAsync("2612LXX99001", "hq_checker1");
            await lxxSvc.Approve2ConfirmHQAsync("2612LXX99001", "hq_checker2");

            await ycvtSvc.CreateHQAsync(new StoTranspReqCreateReq
            {
                TranspReqNo = "2612YCVT99001",
                DealerCode = "VS058",
                TransporterCode = "VCTRANS",
                Details = [new StoTranspReqDtlInputItem { VIN = "RLUGT41DBST990002", CarId = "CAR-W5F-02", RefOrdNo = "2612LXX99001" }]
            }, "hq");
            await ycvtSvc.ApproveHQAsync("2612YCVT99001", "hq");

            var startDate = DateTime.Today.AddDays(-2);
            await bbgnSvc.CreateHQAsync(new StoDlvMinutesCreateReq
            {
                DlvMnNo = "2612BBGN99001",
                DealerCode = "VS058",
                VIN = "RLUGT41DBST990002",
                RefOrdNo = "2612LXX99001",
                TranspReqNo = "2612YCVT99001",
                TransporterCode = "VCTRANS",
                PlateNo = "30H-999.01",
                DriverId = "037090009999",
                DlvStartDate = startDate,
                FStorageCode = "KHO-NB",
                TStorageCode = "OTHER"
            }, "hq");

            var exDupBbgn = await Assert.ThrowsAsync<CarDomainException>(() => bbgnSvc.CreateHQAsync(new StoDlvMinutesCreateReq
            {
                DlvMnNo = "2612BBGN99002",
                DealerCode = "VS058",
                VIN = "RLUGT41DBST990002",
                RefOrdNo = "2612LXX99001",
                TranspReqNo = "2612YCVT99001",
                TransporterCode = "VCTRANS",
                PlateNo = "30H-999.01",
                DriverId = "037090009999",
                DlvStartDate = startDate,
                FStorageCode = "KHO-NB",
                TStorageCode = "OTHER"
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Sto_DlvMinutes_Create_ExistVIN_TranReqNo", exDupBbgn.ErrorCode);

            await bbgnSvc.ApproveHQAsync("2612BBGN99001", "hq");
            var lxxAfterAppr = await lxxSvc.GetByDeliveryOrderNoAsync("2612LXX99001");
            Assert.Equal(startDate.Date, lxxAfterAppr!.Details[0].DeliveryOutDate);

            // 4. ReqRequestInvoice: default FlagIsQInvoice=0, IN search, ReqInvoiceStatus=P guards
            var reqInv = await invSvc.CreateBaseAsync(new ReqRequestInvoiceCreateReq
            {
                ReqInvoiceNo = "2612XHD99001",
                DealerCode = "VS058",
                ReqInvoiceExportType = "BEFORE",
                DlrContractNo = "HD-W5F-001",
                CustomerCode = "KH01",
                CustomerName = "Khách W5",
                FlagPDI = "1",
                Details = [new ReqRequestInvoiceDtlInputItem { CtrCarId = "CAR-W5F-02", VIN = "RLUGT41DBST990002", VAT = 10m, UPAfterVAT = 550_000_000m }]
            }, "dl");
            Assert.Equal("0", reqInv.FlagIsQInvoice);
            Assert.Equal(1, (await invSvc.SearchAsync(new ReqRequestInvoiceSearchFilter { DealerCode = "VS058,OTHER", ReqInvoiceStatus = "P,F" })).TotalCount);

            await invSvc.AddInvoiceAsync("2612XHD99001", "dl");
            var exDraftIssued = await Assert.ThrowsAsync<CarDomainException>(() => invSvc.AddInvoiceDraftAsync("2612XHD99001", "dl"));
            Assert.Equal("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", exDraftIssued.ErrorCode);
        }
    }

    [Fact]
    public async Task Wave6_SalesMan_And_PlanEstimate_And_SalesPolicy_Verified()
    {
        var (_, _, _, _, _, _, _, _, _, smSvc, pleSvc, splSvc, _, _, _, conn) = NewEnv();
        using (conn)
        {
            // 1. Mst_SalesMan: TVBH requires Email + partial PUT + status transition 2->1->0 + block edit when 0
            var exEmail = await Assert.ThrowsAsync<CarDomainException>(() => smSvc.CreateDLAsync(new MstSalesManCreateReq
            {
                DealerCode = "VS058",
                SMName = "Trần Văn A",
                IdentityCardNo = "079095000111",
                SMType = "TVBH"
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMEmail", exEmail.ErrorCode);

            var sm = await smSvc.CreateDLAsync(new MstSalesManCreateReq
            {
                SMCode = "SM-TEST-001",
                SMHyundaiCode = "HTC-TEST-001",
                DealerCode = "VS058",
                SMName = "Trần Văn A",
                IdentityCardNo = "079095000111",
                SMEmail = "a.tran@dealer.vn",
                SMPhoneNo = "0901112223",
                SMType = "TVBH",
                SMStatus = "2",
                Certificates = [new MstSalesManCertificateInputItem { CertificateCode = "C1", CertificateName = "TVBH 1" }]
            }, "dl");

            var patchedSm = await smSvc.UpdateDLAsync("SM-TEST-001", new MstSalesManUpdateReq { SMAddress = "Bình Dương" }, "dl");
            Assert.Equal("Bình Dương", patchedSm.SMAddress);
            Assert.Equal("0901112223", patchedSm.SMPhoneNo);

            await smSvc.UpdateStatusDLAsync("SM-TEST-001", new MstSalesManStatusReq { SMStatus = "1", SMStartDate = DateTime.Today.AddDays(-10) }, "dl");
            // 1 -> 2 invalid
            var exInvalidTrans = await Assert.ThrowsAsync<CarDomainException>(() => smSvc.UpdateStatusDLAsync("SM-TEST-001", new MstSalesManStatusReq { SMStatus = "2" }, "dl"));
            Assert.Equal("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStatusCHINGTHUC", exInvalidTrans.ErrorCode);

            await smSvc.UpdateStatusDLAsync("SM-TEST-001", new MstSalesManStatusReq
            {
                SMStatus = "0",
                SMEndDate = DateTime.Today,
                SMReason = "Chuyển công tác",
                SMDesc = "Nghỉ theo nguyện vọng"
            }, "dl");
            var exEditRetired = await Assert.ThrowsAsync<CarDomainException>(() => smSvc.UpdateDLAsync("SM-TEST-001", new MstSalesManUpdateReq { SMPhoneNo = "0999" }, "dl"));
            Assert.Equal("ErridNDMSSales.Mst_SalesMan_Update_NVNghiViecOnlyEditSMStatus", exEditRetired.ErrorCode);

            // 2. Plan_EstimateOrder: past MonthEstimate blocked, P -> A1 -> A2
            var exPast = await Assert.ThrowsAsync<CarDomainException>(() => pleSvc.CreateDLAsync(new PlanEstimateOrderCreateReq
            {
                PLEOrdNo = "2612PLE99001",
                DealerCode = "VS058",
                MonthEstimate = "2020-01",
                Details = [new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", QtyEOrdN1 = 5 }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Plan_EstimateOrder_SaveX_MonthEstimateBeforeSysDate", exPast.ErrorCode);

            var ple = await pleSvc.CreateDLAsync(new PlanEstimateOrderCreateReq
            {
                PLEOrdNo = "2612PLE99001",
                DealerCode = "VS058",
                MonthEstimate = DateTime.Today.AddMonths(1).ToString("yyyy-MM"),
                Remark = "Ghi chú ban đầu",
                Details = [new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", QtyEOrdN1 = 10 }]
            }, "dl");
            var patchedPle = await pleSvc.UpdateDLAsync("2612PLE99001", new PlanEstimateOrderUpdateReq { BusinessPlanCode = "BPL-99" }, "dl");
            Assert.Equal("Ghi chú ban đầu", patchedPle.Remark);
            await pleSvc.Approve1HQAsync("2612PLE99001", null, "hq1");
            var pleA2 = await pleSvc.Approve2HQAsync("2612PLE99001", null, "hq2");
            Assert.Equal("A2", pleA2.PLEOrdStatus);
            Assert.Equal("A2", pleA2.Details[0].PLEOrdDtlStatus);

            // 3. SPL_SalesPolicyMst: GIAHAN requires valid SPSRRoot + block delete when child extension exists
            var exRoot = await Assert.ThrowsAsync<CarDomainException>(() => splSvc.CreateHQAsync(new SplSalesPolicyCreateReq
            {
                SPSRCode = "SPL-EXT-01",
                SPSRType = "GIAHAN",
                SPSRRoot = "NO-ROOT",
                FormBusinessSupportCode = "HTBL",
                Details = [new SplSalesPolicyDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", AmountSupport = 10_000_000m }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.SPL_SalesPolicyMstCreate_NoExistSPSRRoot", exRoot.ErrorCode);

            await splSvc.CreateHQAsync(new SplSalesPolicyCreateReq
            {
                SPSRCode = "SPL-ROOT-01",
                SPSRType = "MOI",
                FormBusinessSupportCode = "HTBL",
                Details = [new SplSalesPolicyDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", AmountSupport = 12_000_000m }]
            }, "hq");
            await splSvc.CreateHQAsync(new SplSalesPolicyCreateReq
            {
                SPSRCode = "SPL-EXT-01",
                SPSRType = "GIAHAN",
                SPSRRoot = "SPL-ROOT-01",
                FormBusinessSupportCode = "HTBL",
                Details = [new SplSalesPolicyDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", AmountSupport = 15_000_000m }]
            }, "hq");
            var exDelRoot = await Assert.ThrowsAsync<CarDomainException>(() => splSvc.DeleteHQAsync("SPL-ROOT-01", "hq"));
            Assert.Equal("ErridNDMSSales.SPL_SalesPolicyMst_Delete_IsSPSRRootInOtherSPSRCode", exDelRoot.ErrorCode);
        }
    }

    [Fact]
    public async Task Wave6_PmtPaymentPdi_VatHtcInvoice_CarDocReqList_Verified()
    {
        var (_, vinSvc, carSvc, _, _, _, _, _, _, _, _, _, pdiSvc, htcSvc, drlSvc, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST550001", "CAR-W6-01");

            // 1. Pmt_PaymentPDI: period continuity + P -> A1 -> A2 -> TCMS ESign -> HTV ESign (F)
            var p1 = await pdiSvc.CreateHQAsync(new PmtPaymentPdiCreateReq
            {
                PmtPDINo = "2612PDI55001",
                PmtPeriodStartDTime = DateTime.Today.AddDays(-20),
                PmtPeriodEndDTime = DateTime.Today.AddDays(-11),
                VAT = 10m,
                Details = [new PmtPaymentPdiDetailInputItem { VIN = "RLUGT41DBST550001", PDINAmount = 350_000m, PDIXAmount = 450_000m, RXAmount = 150_000m }]
            }, "hq");
            Assert.Equal(800_000m, p1.PDITotalAmount);

            // Cannot create p2 while p1 is still P
            var exPrev = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.CreateHQAsync(new PmtPaymentPdiCreateReq
            {
                PmtPDINo = "2612PDI55002",
                PmtPeriodStartDTime = DateTime.Today.AddDays(-10),
                PmtPeriodEndDTime = DateTime.Today,
                Details = [new PmtPaymentPdiDetailInputItem { VIN = "RLUGT41DBST550001" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_Create_InvalidPrevPmtPDIStatus", exPrev.ErrorCode);

            await pdiSvc.Approve1HQAsync("2612PDI55001", "hq1");
            await pdiSvc.Approve2HQAsync("2612PDI55001", "hq2");

            // HTV cannot sign before TCMS
            var exOrder = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.HTVESignHQAsync("2612PDI55001", new PmtPaymentPdiESignReq { PDIEContractFileName = "a.pdf", RXEContractFileName = "b.pdf" }, "htv"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", exOrder.ErrorCode);

            await pdiSvc.TCMSESignHQAsync("2612PDI55001", new PmtPaymentPdiESignReq { PDIEContractFileName = "pdi_tcms.pdf", RXEContractFileName = "rx_tcms.pdf" }, "tcms");
            var finPdi = await pdiSvc.HTVESignHQAsync("2612PDI55001", new PmtPaymentPdiESignReq { PDIEContractFileName = "pdi_htv.pdf", RXEContractFileName = "rx_htv.pdf" }, "htv");
            Assert.Equal("F", finPdi.PmtPDIStatus);

            // Non-continuous start date blocked
            var exGap = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.CreateHQAsync(new PmtPaymentPdiCreateReq
            {
                PmtPDINo = "2612PDI55002",
                PmtPeriodStartDTime = DateTime.Today.AddDays(-8), // expected -10
                PmtPeriodEndDTime = DateTime.Today,
                Details = [new PmtPaymentPdiDetailInputItem { VIN = "RLUGT41DBST550001" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_PmtPeriodNotContinuous", exGap.ErrorCode);

            // 2. Car_DocReqList trước khi xuất VAT_HTCInvoice (guard liên bảng FlagNotCheckDocReq != '1'):
            var exLoan = await Assert.ThrowsAsync<CarDomainException>(() => drlSvc.CreateDLAsync(new CarDocReqListCreateReq
            {
                DRListCode = "2612DRL55001",
                TypeCRR = "SPECIAL",
                LoanSupportDay = 15,
                Details = [new CarDocReqDtlInputItem { CarId = "CAR-W6-01", VIN = "RLUGT41DBST550001", DealerCode = "VS058" }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Car_DocReqList_Update_InvalidLoanSupportDayOrLetterRepresentationNo", exLoan.ErrorCode);

            var drl = await drlSvc.CreateDLAsync(new CarDocReqListCreateReq
            {
                DRListCode = "2612DRL55001",
                TypeCRR = "SPECIAL",
                LoanSupportDay = 15,
                LetterRepresentationNo = "TT-01",
                LetterRepresentationDate = DateTime.Today,
                Details = [new CarDocReqDtlInputItem { CarId = "CAR-W6-01", VIN = "RLUGT41DBST550001", DealerCode = "VS058", BankCode = "TCB" }]
            }, "dl");
            var drlA1 = await drlSvc.Approve1HQAsync(drl.DRListCode, "hq1");
            Assert.Equal("A1", drlA1.DRListStatus);
            var drlA2 = await drlSvc.Approve2DtlHQAsync(drl.DRListCode, "RLUGT41DBST550001", "hq2");
            Assert.Equal("A2", drlA2.DRListStatus);

            // 3. VAT_HTCInvoice: CreateHQ -> IssueHQ (F) -> CreateInvReplace (cannot delete INVOICEREPLACE)
            var htc = await htcSvc.CreateHQAsync(new VatHtcInvoiceCreateReq
            {
                HTCInvoiceCode = "2612HTCIV55001",
                DealerCode = "VS058",
                VAT = 10m,
                Buyer_Company = "Hyundai Bình Dương",
                Details = [new VatHtcInvoiceDetailInputItem { VIN = "RLUGT41DBST550001", HTCUnitPrice = 515_000_000m, HTCVAT = 10m }]
            }, "hq");
            Assert.Equal(515_000_000m, htc.CongTien_TT);

            await htcSvc.IssueHQAsync("2612HTCIV55001", new VatHtcInvoiceIssueReq { HTCInvoiceNo = "0000999" }, "hq");
            var rep = await htcSvc.CreateHQAsync(new VatHtcInvoiceCreateReq
            {
                HTCInvoiceCode = "2612HTCIV55002",
                DealerCode = "VS058",
                SourceInvoiceCode = "INVOICEREPLACE",
                RefNo = "2612HTCIV55001",
                VAT = 10m,
                Details = [new VatHtcInvoiceDetailInputItem { VIN = "RLUGT41DBST550001", HTCUnitPrice = 520_000_000m, HTCVAT = 10m }]
            }, "hq");
            var exDelRep = await Assert.ThrowsAsync<CarDomainException>(() => htcSvc.DeleteHQAsync(rep.HTCInvoiceCode, "hq"));
            Assert.Equal("ErridNDMSSales.VAT_HTCInvoiceDelete_NotDelInvoiceReplace", exDelRep.ErrorCode);

            // Export checks
            Assert.True((await pdiSvc.ExportExcelAsync(new PmtPaymentPdiSearchFilter())).Length > 100);
            Assert.True((await htcSvc.ExportExcelAsync(new VatHtcInvoiceSearchFilter())).Length > 100);
            Assert.True((await drlSvc.ExportExcelAsync(new CarDocReqListSearchFilter())).Length > 100);
        }
    }
}
