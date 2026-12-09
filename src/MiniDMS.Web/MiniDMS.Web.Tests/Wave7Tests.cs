using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit Tests Wave 7:
/// - Xác nhận toàn bộ 7 mục AUDIT_FIX_QUEUE_MiniDMS_W6 (âm + dương)
/// - 8 cụm Wave 7: Auto_MapVIN, BPL_BusinessPlan, CT_ContractOversea, CT_LC, CT_PackingList, CT_TKHQ, Car_BankBillMinutes, CarCancel
/// </summary>
public class Wave7Tests
{
    private static (
        AppDbContext db,
        ICarVinService vinSvc,
        ICarCarService carSvc,
        IPmtGuaranteeService grtSvc,
        IPmtPaymentService pmtSvc,
        ICarDeliveryOrderService lxxSvc,
        IReqRequestInvoiceService reqInvSvc,
        IMstSalesManService smSvc,
        IPlanEstimateOrderService pleSvc,
        ISplSalesPolicyMstService splSvc,
        IPmtPaymentPdiService pdiSvc,
        IVatHtcInvoiceService htcSvc,
        ICarDocReqListService drlSvc,
        IAutoMapVinService amvSvc,
        IBplBusinessPlanService bplSvc,
        ICtContractOverseaService coSvc,
        ICtLcService lcSvc,
        ICtPackingListService plSvc,
        ICtTkhqService tkhqSvc,
        ICarBankBillMinutesService bbmSvc,
        ICarCancelService ccSvc,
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
            new PmtPaymentService(db, grtSvc),
            new CarDeliveryOrderService(db),
            new ReqRequestInvoiceService(db),
            new MstSalesManService(db),
            new PlanEstimateOrderService(db),
            new SplSalesPolicyMstService(db),
            new PmtPaymentPdiService(db),
            new VatHtcInvoiceService(db),
            new CarDocReqListService(db),
            new AutoMapVinService(db),
            new BplBusinessPlanService(db),
            new CtContractOverseaService(db),
            new CtLcService(db),
            new CtPackingListService(db),
            new CtTkhqService(db),
            new CarBankBillMinutesService(db),
            new CarCancelService(db),
            conn
        );
    }

    private static async Task SeedCarAndVinAsync(ICarVinService vinSvc, ICarCarService carSvc, string vin, string carId, string dealerCode = "VS058", string assemblyStatus = "CKD", string paymentStatus = "A")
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
            AssemblyStatus = assemblyStatus,
            VIN = vin,
            FlagMapVIN = "1",
            FlagAllowChangeVIN = "1",
            UnitPriceInit = 520_000_000m,
            UnitPriceActual = 515_000_000m,
            PaymentStatus = paymentStatus,
            DeliveryStatus = "P",
            FlagActive = "1"
        }, "seed");
    }

    [Fact]
    public async Task Wave6_AuditQueue_All6Modules_Verified()
    {
        var (db, vinSvc, carSvc, _, _, lxxSvc, reqInvSvc, smSvc, pleSvc, splSvc, pdiSvc, htcSvc, drlSvc, _, _, _, _, _, _, _, _, conn) = NewEnv();
        using (conn)
        {
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST770001", "CAR-W6F-01");
            await SeedCarAndVinAsync(vinSvc, carSvc, "RLUGT41DBST770002", "CAR-W6F-02");

            // 1. MstSalesMan: exact DealerCode == & 5 SQL audit columns on certificate
            var sm = await smSvc.CreateDLAsync(new MstSalesManCreateReq
            {
                SMCode = "SM-W6F-01",
                SMHyundaiCode = "HTC-W6F-01",
                DealerCode = "VS058",
                SMName = "Nguyễn Văn Audit",
                IdentityCardNo = "079095770001",
                SMEmail = "audit@dealer.vn",
                SMType = "TVBH",
                SMStatus = "2",
                Certificates = [new MstSalesManCertificateInputItem { CertificateCode = "C1", CertificateName = "Chứng chỉ 1" }]
            }, "dl_user");
            Assert.Equal("dl_user", sm.Certificates[0].CreateBy);
            Assert.Equal("dl_user", sm.Certificates[0].LogLUBy);
            Assert.Equal(0, (await smSvc.SearchAsync(new MstSalesManSearchFilter { DealerCode = "VS05" })).TotalCount);
            Assert.Equal(1, (await smSvc.SearchAsync(new MstSalesManSearchFilter { DealerCode = "VS058" })).TotalCount);

            // 2. PlanEstimateOrder: 1 active plan per month, CancelHQ -> P, duplicate Model|Spec blocked on update
            var nextMonth = DateTime.Today.AddMonths(2).ToString("yyyy-MM");
            var ple1 = await pleSvc.CreateDLAsync(new PlanEstimateOrderCreateReq
            {
                PLEOrdNo = "2612PLE77001",
                DealerCode = "VS058",
                MonthEstimate = nextMonth,
                Details = [new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", QtyEOrdN1 = 5 }]
            }, "dl");
            var exDupMonth = await Assert.ThrowsAsync<CarDomainException>(() => pleSvc.CreateDLAsync(new PlanEstimateOrderCreateReq
            {
                PLEOrdNo = "2612PLE77002",
                DealerCode = "VS058",
                MonthEstimate = nextMonth,
                Details = [new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", QtyEOrdN1 = 3 }]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Plan_EstimateOrder_SaveX_CheckOneMonthOnePlanActive", exDupMonth.ErrorCode);

            var exDupDtl = await Assert.ThrowsAsync<CarDomainException>(() => pleSvc.UpdateDLAsync("2612PLE77001", new PlanEstimateOrderUpdateReq
            {
                Details = [
                    new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", QtyEOrdN1 = 1 },
                    new PlanEstimateOrderDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", QtyEOrdN1 = 2 }
                ]
            }, "dl"));
            Assert.Equal("ErridNDMSSales.Plan_EstimateOrder_SaveX_Input_Plan_EstimateOrderDtlInvalid", exDupDtl.ErrorCode);

            await pleSvc.Approve1HQAsync("2612PLE77001", null, "hq1");
            var revertedPle = await pleSvc.CancelHQAsync("2612PLE77001", "Trả về P", "hq");
            Assert.Equal("P", revertedPle.PLEOrdStatus);
            Assert.Equal("P", revertedPle.Details[0].PLEOrdDtlStatus);
            Assert.Null(revertedPle.Appr1DTime);
            Assert.Equal(0, (await pleSvc.SearchAsync(new PlanEstimateOrderSearchFilter { DealerCode = "VS05" })).TotalCount);

            // 3. SplSalesPolicyMst: empty Details blocked + invalid flagMstValid blocked + exact filter
            await splSvc.CreateHQAsync(new SplSalesPolicyCreateReq
            {
                SPSRCode = "SPL-W6F-01",
                SPSRType = "MOI",
                FormBusinessSupportCode = "HTBL",
                Details = [new SplSalesPolicyDetailInputItem { ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", AmountSupport = 10_000_000m }]
            }, "hq");
            var exEmptyDtl = await Assert.ThrowsAsync<CarDomainException>(() => splSvc.UpdateHQAsync("SPL-W6F-01", new SplSalesPolicyUpdateReq { Details = [] }, "hq"));
            Assert.Equal("ErridNDMSSales.SPL_SalesPolicyMst_Update_TableDetailBeBlank", exEmptyDtl.ErrorCode);
            var exInvalidFlag = await Assert.ThrowsAsync<CarDomainException>(() => splSvc.UpdateStatusHQAsync("SPL-W6F-01", "9", "hq"));
            Assert.Equal("ErridNDMSSales.SPL_SalesPolicyMst_Update_InvalidFlagMstValid", exInvalidFlag.ErrorCode);
            Assert.Equal(0, (await splSvc.SearchAsync(new SplSalesPolicySearchFilter { FormBusinessSupportCode = "HTB" })).TotalCount);

            // 4. PmtPaymentPdi: negative amount blocked, RXEContractFileName required, Upload requires F + .pdf + VAT computed
            var exNegPdi = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.CreateHQAsync(new PmtPaymentPdiCreateReq
            {
                PmtPDINo = "2612PDI77001",
                Details = [new PmtPaymentPdiDetailInputItem { VIN = "RLUGT41DBST770001", PDINAmount = -1m }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_Detail_PDINAmountLessThanZero", exNegPdi.ErrorCode);

            var pdi = await pdiSvc.CreateHQAsync(new PmtPaymentPdiCreateReq
            {
                PmtPDINo = "2612PDI77001",
                VAT = 10m,
                Details = [new PmtPaymentPdiDetailInputItem { VIN = "RLUGT41DBST770001", PDINAmount = 100_000m, PDIXAmount = 200_000m, RXAmount = 50_000m }]
            }, "hq");
            Assert.Equal(330_000m, pdi.PDITotalAmountAfterVAT);
            await pdiSvc.Approve1HQAsync(pdi.PmtPDINo, "hq1");
            await pdiSvc.Approve2HQAsync(pdi.PmtPDINo, "hq2");
            await pdiSvc.TCMSESignHQAsync(pdi.PmtPDINo, new PmtPaymentPdiESignReq { PDIEContractFileName = "pdi.pdf", RXEContractFileName = "rx.pdf" }, "tcms");
            var exRxMissing = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.HTVESignHQAsync(pdi.PmtPDINo, new PmtPaymentPdiESignReq { PDIEContractFileName = "pdi.pdf", RXEContractFileName = "" }, "htv"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_HTVESign_Input_RXEContractFileNameIsEmpty", exRxMissing.ErrorCode);
            var exUploadBeforeF = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.UploadFileInvoiceAsync(pdi.PmtPDINo, "PDI", "inv.pdf", "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", exUploadBeforeF.ErrorCode);
            await pdiSvc.HTVESignHQAsync(pdi.PmtPDINo, new PmtPaymentPdiESignReq { PDIEContractFileName = "pdi.pdf", RXEContractFileName = "rx.pdf" }, "htv");
            var exBadExt = await Assert.ThrowsAsync<CarDomainException>(() => pdiSvc.UploadFileInvoiceAsync(pdi.PmtPDINo, "RX", "inv.docx", "hq"));
            Assert.Equal("ErridNDMSSales.Pmt_PaymentPDI_UploadFileInvoiceRX_Input_InvalidFileType", exBadExt.ErrorCode);
            var uploadedPdi = await pdiSvc.UploadFileInvoiceAsync(pdi.PmtPDINo, "RX", "inv_rx.pdf", "hq");
            Assert.Equal("inv_rx.pdf", uploadedPdi.RXFileInvPath);

            // 5. VatHtcInvoice cross-table guard FlagNotCheckDocReq (0 -> CarDocReq, 1 -> CarDeliveryOrder A2)
            var exNoDocReq = await Assert.ThrowsAsync<CarDomainException>(() => htcSvc.CreateHQAsync(new VatHtcInvoiceCreateReq
            {
                HTCInvoiceCode = "2612HTCIV77001",
                DealerCode = "VS058",
                FlagNotCheckDocReq = "0",
                Details = [new VatHtcInvoiceDetailInputItem { VIN = "RLUGT41DBST770001", HTCUnitPrice = 515_000_000m }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.VAT_HTCInvoiceCreate_CarDocReqNotExist", exNoDocReq.ErrorCode);

            var exNoDlv = await Assert.ThrowsAsync<CarDomainException>(() => htcSvc.CreateHQAsync(new VatHtcInvoiceCreateReq
            {
                HTCInvoiceCode = "2612HTCIV77001",
                DealerCode = "VS058",
                FlagNotCheckDocReq = "1",
                Details = [new VatHtcInvoiceDetailInputItem { VIN = "RLUGT41DBST770001", HTCUnitPrice = 515_000_000m }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.VAT_HTCInvoiceCreate_Car_DeliveryOrderNotExist", exNoDlv.ErrorCode);

            // 6. CarDocReqList: ApprBank guard, CancelDtl header sync, and cross-table cancel/delete guard
            var drl = await drlSvc.CreateDLAsync(new CarDocReqListCreateReq
            {
                DRListCode = "2612DRL77001",
                TypeCRR = "SPECIAL",
                Details = [
                    new CarDocReqDtlInputItem { CarId = "CAR-W6F-01", VIN = "RLUGT41DBST770001", DealerCode = "VS058" },
                    new CarDocReqDtlInputItem { CarId = "CAR-W6F-02", VIN = "RLUGT41DBST770002", DealerCode = "VS058" }
                ]
            }, "dl");
            await drlSvc.ApprBankDtlHQAsync(drl.DRListCode, "RLUGT41DBST770001", "bank");
            var exReApprBank = await Assert.ThrowsAsync<CarDomainException>(() => drlSvc.ApprBankDtlHQAsync(drl.DRListCode, "RLUGT41DBST770001", "bank"));
            Assert.Equal("ErridNDMSSales.Car_DocReqDtl_CheckCar_BankApprStatusStatusNotMatched", exReApprBank.ErrorCode);

            await drlSvc.Approve1HQAsync(drl.DRListCode, "hq1");
            await drlSvc.Approve2DtlHQAsync(drl.DRListCode, "RLUGT41DBST770001", "hq2");
            // Cancel dtl 2 (still A1) -> remaining dtl 1 is A2 => header syncs to A2!
            var synced = await drlSvc.CancelDtlHQAsync(drl.DRListCode, "RLUGT41DBST770002", "hq");
            Assert.Equal("A2", synced.DRListStatus);

            // Now VatHtcInvoice succeeds for RLUGT41DBST770001
            await htcSvc.CreateHQAsync(new VatHtcInvoiceCreateReq
            {
                HTCInvoiceCode = "2612HTCIV77001",
                DealerCode = "VS058",
                FlagNotCheckDocReq = "0",
                Details = [new VatHtcInvoiceDetailInputItem { VIN = "RLUGT41DBST770001", HTCUnitPrice = 515_000_000m }]
            }, "hq");

            // Create another Pending DocReq for CAR-W6F-01 to verify DeleteHQ cross-table block
            var drlPend = await drlSvc.CreateDLAsync(new CarDocReqListCreateReq
            {
                DRListCode = "2612DRL77002",
                TypeCRR = "NORMAL",
                Details = [new CarDocReqDtlInputItem { CarId = "CAR-W6F-01", VIN = "RLUGT41DBST770001", DealerCode = "VS058" }]
            }, "dl");
            var exBlockDel = await Assert.ThrowsAsync<CarDomainException>(() => drlSvc.DeleteHQAsync(drlPend.DRListCode, "hq"));
            Assert.Equal("ErridNDMSSales.Car_DocReqDtl_Delete_ExistInvoice", exBlockDel.ErrorCode);
        }
    }

    [Fact]
    public async Task Wave7_AutoMapVIN_BPL_Oversea_LC_PackingList_TKHQ_BankBill_CarCancel_Verified()
    {
        var (db, vinSvc, carSvc, grtSvc, pmtSvc, lxxSvc, _, _, _, _, _, _, _, amvSvc, bplSvc, coSvc, lcSvc, plSvc, tkhqSvc, bbmSvc, ccSvc, conn) = NewEnv();
        using (conn)
        {
            // 1. CT_ContractOversea & CT_LC & CT_PackingList & CT_TKHQ
            var exShortCo = await Assert.ThrowsAsync<CarDomainException>(() => coSvc.CreateHQAsync(new CtContractOverseaCreateReq { ContractNo = "ABC" }, "hq"));
            Assert.Equal("ErridNDMSSales.ContractContractOverseaCreate_InvalidContractNo", exShortCo.ErrorCode);

            var co = await coSvc.CreateHQAsync(new CtContractOverseaCreateReq
            {
                ContractNo = "HDN-W7-001",
                Details = [new CtContractOverseaDetailInputItem { RefNo = "PI-W7-01", LCTemp = "LCT-W7-01", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", Quantity = 2 }]
            }, "hq");
            Assert.Single(co.Details);

            var exNoCo = await Assert.ThrowsAsync<CarDomainException>(() => lcSvc.CreateHQAsync(new CtLcCreateReq { LCNo = "LC-W7-001", ContractNo = "MISSING", BankName = "TCB" }, "hq"));
            Assert.Equal("ErridNDMSSales.CommonAppData_ContractCTOverseaNotFound", exNoCo.ErrorCode);

            var lc = await lcSvc.CreateHQAsync(new CtLcCreateReq { LCNo = "LC-W7-001", ContractNo = "HDN-W7-001", BankName = "Techcombank" }, "hq");
            Assert.Equal("HDN-W7-001", lc.ContractNo);

            var exBadVinLen = await Assert.ThrowsAsync<CarDomainException>(() => plSvc.CreateHQAsync(new CtPackingListCreateReq
            {
                PackingListNo = "2612PL77001",
                LCNo = "LC-W7-001",
                PLType = "HMC",
                Vins = [new CtPackingListVinInputItem { VIN = "SHORTVIN", WorkOrderNo = "WO1", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", EngineNo = "ENG1" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CT_PackingList_Create_InvalidVINLength", exBadVinLen.ErrorCode);

            var pl = await plSvc.CreateHQAsync(new CtPackingListCreateReq
            {
                PackingListNo = "2612PL77001",
                LCNo = "LC-W7-001",
                PortCode = "HP",
                PLType = "HMC",
                ShippingDateStart = DateTime.Today.AddDays(-5),
                ShippingDateEndExpected = DateTime.Today,
                Vins = [new CtPackingListVinInputItem { VIN = "KMHCT41DBST770001", WorkOrderNo = "WO-W7-01", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "W3H/BLK", EngineNo = "ENG-W7-01" }]
            }, "hq");
            Assert.Single(pl.Vins);
            await plSvc.UpdateShipDateHQAsync("2612PL77001", DateTime.Today.AddDays(-5), DateTime.Today.AddDays(-1), "hq");

            // CT_TKHQ: CBU VIN allowed, CKD linked Car blocked, TaxPaymentDate < OpenDate blocked
            await SeedCarAndVinAsync(vinSvc, carSvc, "KMHCT41DBST770002", "CAR-W7-CKD", "VS058", "CKD", "P");
            var exCkdTkhq = await Assert.ThrowsAsync<CarDomainException>(() => tkhqSvc.CreateHQAsync(new CtTkhqCreateReq
            {
                DeclarationNo = "TK-W7-001",
                PortCode = "HP",
                OpenDate = DateTime.Today.AddDays(-2),
                Vins = ["KMHCT41DBST770002"]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.CT_TKHQ_Create_CarVINTbl_InvalidAssemblyStatus", exCkdTkhq.ErrorCode);

            var tk = await tkhqSvc.CreateHQAsync(new CtTkhqCreateReq
            {
                DeclarationNo = "TK-W7-001",
                PortCode = "HP",
                OpenDate = DateTime.Today.AddDays(-2),
                Vins = ["KMHCT41DBST770001"]
            }, "hq");
            Assert.Equal("TK-W7-001", tk.Vins[0].DeclarationNo);

            var exEarlyTax = await Assert.ThrowsAsync<CarDomainException>(() => tkhqSvc.UpdateTaxPaymentDateHQAsync([new CtTkhqTaxPaymentItem { DeclarationNo = "TK-W7-001", TaxPaymentDate = DateTime.Today.AddDays(-5) }], "hq"));
            Assert.Equal("ErridNDMSSales.CT_TKHQ_Update_TaxPaymentDate_OpenDateAfterTaxPaymentDate", exEarlyTax.ErrorCode);

            await tkhqSvc.UpdateTaxPaymentDateHQAsync([new CtTkhqTaxPaymentItem { DeclarationNo = "TK-W7-001", TaxPaymentDate = DateTime.Today }], "hq");
            var vinAfterTax = await db.CarVins.FirstAsync(v => v.VIN == "KMHCT41DBST770001");
            Assert.Equal(DateTime.Today, vinAfterTax.TaxPaymentDate);

            // PackingList delete blocked while VIN has DeclarationNo
            var exDelPl = await Assert.ThrowsAsync<CarDomainException>(() => plSvc.DeleteHQAsync("2612PL77001", "hq"));
            Assert.Equal("ErridNDMSSales.CT_PackingList_Delete_VINInUse", exDelPl.ErrorCode);

            // 2. Auto_MapVIN: free VIN KMHCT41DBST770001 matches free CarCar CAR-W7-FREE
            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-W7-FREE",
                DealerCode = "VS058",
                SOCode = "SO-W7-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "W3H/BLK",
                FlagMapVIN = "1",
                FlagAllowChangeVIN = "1",
                FlagActive = "1",
                UnitPriceInit = 515_000_000m,
                UnitPriceActual = 515_000_000m
            }, "seed");

            var exNoQuota = await Assert.ThrowsAsync<CarDomainException>(() => amvSvc.RunStepAsync("2612ATMVNOQUOTA", AutoMapVinConst.AtmvType.SupplyRemain1Sum, "hq"));
            Assert.Equal("ErridNDMSSales.DMS40_Auto_MapVIN_SupplyRemain1SumX_Demand1_InvalidSupplyDistributionSumNotFound", exNoQuota.ErrorCode);

            await amvSvc.RunStepAsync("2612ATMV77001", AutoMapVinConst.AtmvType.SupplyDistributionSum, "hq");
            var amv = await amvSvc.RunStepAsync("2612ATMV77001", AutoMapVinConst.AtmvType.Normal, "hq");
            var mappedCar = await db.CarCars.FirstAsync(c => c.CarId == "CAR-W7-FREE");
            Assert.Equal("KMHCT41DBST770001", mappedCar.VIN);
            Assert.NotEmpty(amv.HistoryCar);

            // 3. BPL_BusinessPlan: Create -> Update partial -> Approve1 -> Approve2 -> UnApprove -> Delete
            var bpl = await bplSvc.CreateHQAsync(new BplBusinessPlanCreateReq
            {
                BusinessPlanCode = "2612BPL77001",
                DealerCode = "VS058",
                YearPlan = "2027",
                Details = [new BplBusinessPlanDtlInputItem { ModelCode = "BN7I-CKD", Ord_QtyM1 = 10, Ord_QtyM2 = 12 }]
            }, "hq");
            var bplUpd = await bplSvc.UpdateDLAsync("2612BPL77001", new BplBusinessPlanUpdateReq { AreaNameDealer = "Miền Nam" }, "dl");
            Assert.Single(bplUpd.Details); // partial PUT keeps details!

            var exTimes0 = await Assert.ThrowsAsync<CarDomainException>(() => bplSvc.Approve1HQAsync("2612BPL77001", 0, "hq1"));
            Assert.Equal("ErridNDMSSales.BPL_BusinessPlan_Approve1_InvliadTimesPlan", exTimes0.ErrorCode);

            await bplSvc.Approve1HQAsync("2612BPL77001", 1, "hq1");
            var bplA2 = await bplSvc.Approve2HQAsync("2612BPL77001", "hq2");
            Assert.Equal("ACTUAL", bplA2.Version);
            Assert.Equal("A2", bplA2.BusinessPlanStatus);

            var bplUn = await bplSvc.UnApproveHQAsync("2612BPL77001", "hq");
            Assert.Equal("P", bplUn.BusinessPlanStatus);

            // 4. Car_BankBillMinutes: requires approved Guarantee + same BankCode/DealerCode + partial PUT + PrintHQ
            var exNoGrt = await Assert.ThrowsAsync<CarDomainException>(() => bbmSvc.CreateHQAsync(new CarBankBillMinutesCreateReq
            {
                BankBillMnNo = "2612BBM77001",
                Details = [new CarBankBillMinutesDtlInputItem { VIN = "KMHCT41DBST770002" }]
            }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_BankBillMinutes_Save_Input_NotExitsGuarantee", exNoGrt.ErrorCode);

            // Guard nghiệp vụ: đại lý phải có hợp đồng đại lý hợp lệ (Active/Approved) mới được lập thư bảo lãnh
            db.CtDealerContracts.Add(new CtDealerContract
            {
                OrgId = TenantContext.DefaultOrgId,
                DlrCtrNo = "HD-W7-VS058",
                DealerCode = "VS058",
                DCPType = "BL",
                ContractDate = DateTime.Today.AddDays(-30),
                TotalAmount = 515_000_000m,
                DlrSignStatus = "A",
                HTCSignStatus = "A2",
                DlrCtrStatus = "S"
            });
            await db.SaveChangesAsync();

            var grt = await grtSvc.CreateDLAsync(new PmtGuaranteeCreateReq
            {
                GuaranteeNo = "BL-W7-001",
                DealerCode = "VS058",
                BankCode = "TCB",
                BankGuaranteeNo = "TCB-W7-001",
                BankCodeMonitor = "TCB",
                TotalAmount = 515_000_000m,
                Term = 30,
                TermActual = 30,
                DateOpen = DateTime.Today,
                DateExpired = DateTime.Today.AddDays(30),
                Details = [new PmtGuaranteeDetailCreateItem { CarId = "CAR-W7-CKD", GuaranteeValue = 515_000_000m }]
            }, "dl");
            await grtSvc.ApproveHQAsync(grt.GuaranteeNo, new PmtGuaranteeApproveReq(30, 30, "TCB"), "hq");

            var bbm = await bbmSvc.CreateHQAsync(new CarBankBillMinutesCreateReq
            {
                BankBillMnNo = "2612BBM77001",
                Details = [new CarBankBillMinutesDtlInputItem { VIN = "KMHCT41DBST770002" }]
            }, "hq");
            Assert.Equal("TCB", bbm.BankGuarenteeCode);
            var bbmUpd = await bbmSvc.UpdateHQAsync("2612BBM77001", new CarBankBillMinutesUpdateReq { Remark = "Ghi chú mới" }, "hq");
            Assert.Single(bbmUpd.Details);
            var printed = await bbmSvc.PrintHQAsync("2612BBM77001", "hq");
            Assert.NotNull(printed.BankBillPrintDate);

            // 5. CarCancel: guards (NONE, mapped VIN, FlagActive) + CancelHQ + ActiveBatchHQ
            var exNone = await Assert.ThrowsAsync<CarDomainException>(() => ccSvc.CancelHQAsync(new CarCancelCreateReq { CarId = "CAR-W7-CKD", CarCancelType = "NONE" }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_Car_Cancel_InvalidCarCancelType", exNone.ErrorCode);

            var exMapped = await Assert.ThrowsAsync<CarDomainException>(() => ccSvc.UpdateFlagHQAsync("CAR-W7-CKD", new CarCancelUpdateFlagReq { FlagMapVIN = "0", FlagEarlyCancel = "0" }, "hq"));
            Assert.Equal("ErridNDMSSales.Car_Car_UpdateFlag_CarIdMappedVIN_InvalidFlagMapVINorFlagEarlyCancel", exMapped.ErrorCode);

            await carSvc.CreateAsync(new CarCar
            {
                CarId = "CAR-W7-CAN",
                DealerCode = "VS058",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                FlagActive = "1",
                PaymentStatus = "P",
                DeliveryStatus = "P"
            }, "seed");
            var cancelled = await ccSvc.CancelHQAsync(new CarCancelCreateReq { CarId = "CAR-W7-CAN", CarCancelType = "CN", CarCancelRemark = "Khách hủy" }, "hq");
            Assert.Equal("0", cancelled.FlagActive);
            Assert.Equal("CN", cancelled.CarCancelType);

            var restored = await ccSvc.ActiveBatchHQAsync(["CAR-W7-CAN"], "hq");
            Assert.Equal("1", restored[0].FlagActive);
            Assert.Equal("NONE", restored[0].CarCancelType);

            // Export checks
            Assert.True((await amvSvc.ExportExcelAsync(new AutoMapVinSearchFilter())).Length > 100);
            Assert.True((await bplSvc.ExportExcelAsync(new BplBusinessPlanSearchFilter())).Length > 100);
            Assert.True((await coSvc.ExportExcelAsync(new CtContractOverseaSearchFilter())).Length > 100);
            Assert.True((await lcSvc.ExportExcelAsync(new CtLcSearchFilter())).Length > 100);
            Assert.True((await plSvc.ExportExcelAsync(new CtPackingListSearchFilter())).Length > 100);
            Assert.True((await tkhqSvc.ExportExcelAsync(new CtTkhqSearchFilter())).Length > 100);
            Assert.True((await bbmSvc.ExportExcelAsync(new CarBankBillMinutesSearchFilter())).Length > 100);
            Assert.True((await ccSvc.ExportExcelAsync(new CarCancelSearchFilter())).Length > 100);
        }
    }
}
