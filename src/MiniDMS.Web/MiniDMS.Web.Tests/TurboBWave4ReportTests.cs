using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho MiniDMS Turbo-B Wave 4 (15 Báo cáo Rpt* #45..#59 theo alphabet).
/// Phủ dương + âm (400 CarDomainException chuẩn Error*.cs), Search/Detail/Export CSV, và multi-tenant HasQueryFilter.
/// </summary>
public class TurboBWave4ReportTests
{
    private static (SqliteConnection Conn, AppDbContext Db, TenantContext Tenant) NewEnv()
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
        return (conn, db, tenant);
    }

    private static void SeedRichData(AppDbContext db)
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var month = today.ToString("yyyy-MM");

        db.MstSalesMen.Add(new MstSalesMan
        {
            SMCode = "SM-W4-01",
            DealerCode = "DL01",
            SMName = "Nguyễn Bán Hàng",
            SMStatus = MstSalesManConst.Status.ChinhThuc,
            SMType = MstSalesManConst.SalesManType.TVBH,
            SMPhoneNo = "0909888777",
            FlagActive = "1"
        });

        db.DlrCAs.Add(new DlrCA
        {
            AutoId = "CA-W4-01",
            DealerCode = "DL01",
            CAIssuer = "VNPT-CA",
            CASubject = "CN=Hyundai Giai Phong",
            FlagActive = "1",
            LogLUDateTime = today.AddDays(-10)
        });

        db.CtDealerContracts.Add(new CtDealerContract
        {
            DlrCtrNo = "HDNT-W4-01",
            DealerCode = "DL01",
            DCPType = CtDealerContractConst.DcpType.DepositAndGuarantee,
            BankCodeMD = "VCB",
            BankNameMD = "Vietcombank",
            DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Signed,
            DlrSignStatus = CtDealerContractConst.SignStatus.Approved,
            HTCSignStatus = CtDealerContractConst.SignStatus.Approved2,
            ContractDate = today.AddDays(-20),
            CreateDTime = today.AddDays(-20)
        });

        db.OrdPerformanceInvoices.Add(new OrdPerformanceInvoice
        {
            RefNo = "PI-W4-01",
            ProductionMonth = month,
            OrderMonth = month,
            ExpectedMonth = month,
            CreatedDate = today.AddDays(-25),
            Details =
            [
                new OrdPerformanceInvoiceDetail
                {
                    RefNo = "PI-W4-01",
                    LCTemp = "LCT-W4-01",
                    SpecCode = "BN7I-STD-01",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "PW6",
                    WorkOrderNo = "WO-W4-01",
                    PortCode = "HPH",
                    PlantCode = "HTC1",
                    Quantity = 2,
                    OrderMonth = month
                }
            ]
        });

        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-W4-01",
            SOType = OrdSalesOrderRootConst.SOType.Plan,
            SPCode = "CSC",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaCode = "MB",
            AreaName = "Miền Bắc",
            OrderMonth = month,
            SORStatus = OrdSalesOrderRootConst.Status.Approved,
            CreateDTime = monthStart,
            ApprDTime = monthStart,
            LUDTime = monthStart,
            Details =
            [
                new OrdSalesOrderRootDetail
                {
                    SORCode = "SO-W4-01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    RequestedQuantity = 2,
                    Approved2Quantity = 2,
                    Approved2QuantityTotal = 2
                }
            ]
        });

        db.CarVins.Add(new CarVin
        {
            VIN = "KMHW4000000000001",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ColorCode = "PW6",
            EngineNo = "G4FLW40001",
            CQNo = "CQ-W4-01",
            CONo = "CO-W4-01",
            StorageCodeCurrent = "KHO-NB",
            DocumentsStatus = CarCarConst.Stage.Approved,
            MortageBankCode = "VCB",
            MortageEndDate = today.AddDays(15),
            StatusMortageEnd = "P",
            StoreDate = today.AddDays(-15)
        });

        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W4-01",
                DealerCode = "DL01",
                SOCode = "SO-W4-01",
                DlrCtrNo = "HDNT-W4-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                AssemblyStatus = "CKD",
                VIN = "KMHW4000000000001",
                FlagMapVIN = CarVinConst.Flag.Active,
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagCarDeliveryOrder = "1",
                DepositDutyEndDate = today.AddDays(-16),
                GrtEndDate = today.AddDays(-12),
                ApprovedDate = today.AddDays(-18),
                CreatedDate = today.AddDays(-19),
                FlagActive = "1",
                FlagisHTC = "1"
            },
            new CarCar
            {
                CarId = "CAR-W4-02",
                DealerCode = "DL01",
                SOCode = "SO-W4-01",
                DlrCtrNo = "HDNT-W4-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                AssemblyStatus = "CKD",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Pending,
                DeliveryStatus = CarCarConst.Stage.Pending,
                ApprovedDate = today.AddDays(-18),
                CreatedDate = today.AddDays(-19),
                FlagActive = "1",
                FlagisHTC = "1"
            });

        db.MngQuotas.Add(new MngQuota
        {
            DealerCode = "DL01",
            md_DealerName = "Hyundai Giải Phóng",
            mcm_ModelCode = "BN7I-CKD",
            mcm_ModelName = "Accent",
            SpecCode = "BN7I-STD-01",
            mcs_SpecDescription = "Accent 1.5 AT",
            QtyQuota = 4,
            FlagActive = "1"
        });

        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-W4-01",
            BankGuaranteeNo = "VCB-BL-W4-01",
            DealerCode = "DL01",
            BankCode = "VCB",
            BankName = "Vietcombank",
            BankCodeMonitor = "VCB-MON",
            GuaranteeType = PmtGuaranteeConst.GuaranteeType.BL,
            GuaranteeStatus = CarCarConst.Stage.Approved,
            TotalAmount = 350_000_000m,
            Fee = 1.5m,
            DateOpen = today.AddDays(-14),
            ApprovedDate = today.AddDays(-14),
            Details =
            [
                new PmtGuaranteeDetail
                {
                    GuaranteeNo = "BL-W4-01",
                    CarId = "CAR-W4-01",
                    UnitPriceActual = 500_000_000m,
                    GuaranteeValue = 350_000_000m,
                    GuaranteePercent = 70m,
                    DateStart = today.AddDays(-13),
                    DateEnd = today.AddDays(25),
                    DateExpired = today.AddDays(25),
                    GuaranteeDetailStatus = CarCarConst.Stage.Approved
                }
            ]
        });

        db.PmtPayments.AddRange(
            new PmtPayment
            {
                PaymentNo = "PMT-W4-01",
                DealerCode = "DL01",
                BankCodeSend = "VCB",
                BankNameSend = "Vietcombank",
                BankLending = "VCB",
                Funds = PmtPaymentConst.Funds.Loan,
                TotalAmount = 150_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                PaymentEndDate = monthStart,
                CreatedDate = monthStart,
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W4-01",
                        CarId = "CAR-W4-01",
                        Amount = 150_000_000m,
                        UnitPriceActual = 500_000_000m
                    }
                ]
            },
            new PmtPayment
            {
                PaymentNo = "PMT-W4-02",
                DealerCode = "DL01",
                BankCodeSend = "VCB",
                BankNameSend = "Vietcombank",
                BankLending = "VCB",
                Funds = PmtPaymentConst.Funds.Loan,
                TotalAmount = 350_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                PaymentEndDate = today,
                CreatedDate = today,
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W4-02",
                        CarId = "CAR-W4-01",
                        GuaranteeNo = "BL-W4-01",
                        Amount = 350_000_000m,
                        UnitPriceActual = 500_000_000m
                    }
                ]
            });

        db.CarDocReqLists.Add(new CarDocReqList
        {
            DRListCode = "DR-W4-01",
            TypeCRR = CarDocReqListConst.DocReqType.Normal,
            DRListStatus = CarDocReqListConst.Status.Approved2,
            Details =
            [
                new CarDocReqDtl
                {
                    DRListCode = "DR-W4-01",
                    CarId = "CAR-W4-01",
                    VIN = "KMHW4000000000001",
                    DealerCode = "DL01",
                    DRDtlStatus = CarCarConst.Stage.Finished
                }
            ]
        });

        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-W4-01",
            DealerCode = "DL01",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved2,
            ApprovedDate2 = today.AddDays(-10),
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W4-01",
                    CarId = "CAR-W4-01",
                    DeliveryVIN = "KMHW4000000000001",
                    DeliveryOutDate = monthStart,
                    DeliveryEndDate = today,
                    ConfirmStatus = CarDeliveryOrderConst.Status.Approved
                }
            ]
        });

        db.VatHtcInvoices.Add(new VatHtcInvoice
        {
            HTCInvoiceCode = "INV-W4-01",
            DealerCode = "DL01",
            VatHTCStatus = VatHtcInvoiceConst.Status.Finished,
            HTCInvoiceNo = "0000123",
            InvoiceIDCode = "1C26THB",
            HTCInvoiceDate = today.AddDays(-8),
            CreatedDate = today.AddDays(-8),
            Buyer_Company = "Hyundai Giải Phóng",
            CongTien_Hang = 500_000_000m,
            CongTien_ThueGTGT = 50_000_000m,
            CongTien_TT = 550_000_000m,
            FlagisHTC = VatHtcInvoiceConst.FlagHtc.HTC,
            Details =
            [
                new VatHtcInvoiceDetail
                {
                    HTCInvoiceCode = "INV-W4-01",
                    VIN = "KMHW4000000000001",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    CarType = "CKD",
                    HTCStatusDetail = VatHtcInvoiceConst.Status.Finished,
                    DonGia = 500_000_000m,
                    TienThueGTGT = 50_000_000m,
                    HTCUnitPrice = 550_000_000m
                }
            ]
        });

        db.DlrContracts.Add(new DlrContract
        {
            DlrContractNo = "HDLR-W4-01",
            DealerCode = "DL01",
            AreaNameDealer = "MB",
            DlrCtrStatus = DlrContractConst.Status.Approved,
            CustomerCode = "KH-W4-01",
            FullName = "Phạm Khách Hàng",
            PhoneNo = "0912345678",
            SMCode = "SM-W4-01",
            CreatedDate = today.AddDays(-6),
            Details =
            [
                new DlrContractDtl
                {
                    DlrContractNo = "HDLR-W4-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    Qty = 1
                }
            ]
        });

        db.DlsDealerCustomers.Add(new DlsDealerCustomer
        {
            CustomerCode = "KH-W4-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            FullName = "Phạm Khách Hàng",
            Gender = DlsDealerCustomerConst.Genders.Male,
            Address = "Hà Nội",
            PhoneNo = "0912345678",
            ProvinceCode = "HN",
            ProvinceName = "MB",
            CustomerBaseCode = "SHOWROOM",
            IDCardNo = "001090000001"
        });

        db.DlsDeals.Add(new DlsDeal
        {
            DealNo = "DEAL-W4-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaNameDealer = "MB",
            AreaNameCus = "MB",
            CustomerCodeBuyer = "KH-W4-01",
            DlrContractNo = "HDLR-W4-01",
            SalesType = DlsDealConst.SalesType.RetailNormal,
            DealDate = today.AddDays(-4),
            SMCode = "SM-W4-01",
            BuyerName = "Phạm Khách Hàng",
            BuyerPhone = "0912345678",
            BuyerAddress = "Hà Nội",
            FlagInitDeal = CarVinConst.Flag.Inactive,
            CtmCareFlag = CarVinConst.Flag.Active,
            CtmCareUpdDate = today.AddDays(-2),
            CreatedDate = today.AddDays(-4),
            Details =
            [
                new DlsDealDetail
                {
                    DealNo = "DEAL-W4-01",
                    CarId = "CAR-W4-01",
                    VIN = "KMHW4000000000001",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "PW6",
                    DeliveryStatus = DlsDealConst.DeliveryStatus.Approved,
                    DeliveryDate = today.AddDays(-3),
                    UnitPrice = 540_000_000m,
                    Price = 540_000_000m
                }
            ]
        });

        db.BplBusinessPlans.Add(new BplBusinessPlan
        {
            BusinessPlanCode = "BPL-W4-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaNameDealer = "MB",
            HTCStaffInCharge = "NV Hỗ Trợ",
            YearPlan = today.Year.ToString(),
            BusinessPlanStatus = BplBusinessPlanConst.Status.Approve2,
            TimesPlan = 1,
            CreatedDTime = today.AddDays(-12),
            Appr2DTime = today.AddDays(-10),
            Details =
            [
                new BplBusinessPlanDtl
                {
                    BusinessPlanCode = "BPL-W4-01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    YearPlan = today.Year.ToString(),
                    Ord_QtyM1 = 4, Ord_QtyM2 = 4, Ord_QtyM3 = 4, Ord_QtyM4 = 4,
                    Ord_QtyM5 = 4, Ord_QtyM6 = 4, Ord_QtyM7 = 4, Ord_QtyM8 = 4,
                    Ord_QtyM9 = 4, Ord_QtyM10 = 4, Ord_QtyM11 = 4, Ord_QtyM12 = 4,
                    Rtl_QtyM1 = 3, Rtl_QtyM2 = 3, Rtl_QtyM3 = 3, Rtl_QtyM4 = 3,
                    Rtl_QtyM5 = 3, Rtl_QtyM6 = 3, Rtl_QtyM7 = 3, Rtl_QtyM8 = 3,
                    Rtl_QtyM9 = 3, Rtl_QtyM10 = 3, Rtl_QtyM11 = 3, Rtl_QtyM12 = 3
                }
            ]
        });

        db.SaveChanges();
    }

    [Fact]
    public async Task Rpt45_PmtGuaranteeBankMarketSum01_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPmtGuaranteeBankMarketSum01Service(db);

        var res = await svc.SearchAsync(new RptPmtGuaranteeBankMarketSum01SearchFilter { Bank = "VCB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(350_000_000m, res.Items[0].TOTALAMOUNT);
        Assert.Equal(100m, res.Items[0].MARKETPERCENT);

        var dtl = await svc.SearchDetailAsync(new RptPmtGuaranteeBankMarketSum01SearchFilter { Dealer = "DL01" });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal("BL-W4-01", dtl.Items[0].GUARANTEE_NO);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPmtGuaranteeBankMarketSum01SearchFilter()));
        Assert.Contains("VCB", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPmtGuaranteeBankMarketSum01SearchFilter
        { OpenDateFrom = DateTime.Today, OpenDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_PmtGuaranteeBankMarketSum_01_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt46_PmtPaymentDtlByDealer_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPmtPaymentDtlByDealerService(db);

        var res = await svc.SearchAsync(new RptPmtPaymentDtlByDealerSearchFilter { DealerCodeInput = "DL01", RptYear = DateTime.Today.Year.ToString() });
        Assert.True(res.TotalCount >= 1);
        Assert.Contains(res.Items, x => x.CARID == "CAR-W4-01");

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPmtPaymentDtlByDealerSearchFilter { DealerCodeInput = "DL01" }));
        Assert.Contains("CAR-W4-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPmtPaymentDtlByDealerSearchFilter
        { RptYear = "not-a-year" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_PmtPaymentDtl_ByDealer_HQ, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt47_PmtPaymentLoanBankMarketSum01_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPmtPaymentLoanBankMarketSum01Service(db);

        var res = await svc.SearchAsync(new RptPmtPaymentLoanBankMarketSum01SearchFilter { Bank = "VCB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(500_000_000m, res.Items[0].TOTALAMOUNT);

        var dtl = await svc.SearchDetailAsync(new RptPmtPaymentLoanBankMarketSum01SearchFilter { Dealer = "DL01" });
        Assert.Equal(2, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPmtPaymentLoanBankMarketSum01SearchFilter()));
        Assert.Contains("VCB", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPmtPaymentLoanBankMarketSum01SearchFilter
        { MoneyIncomeFrom = DateTime.Today, MoneyIncomeTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_PmtPaymentLoanBankMarketSum_01_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt48_PrincipleContract_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPrincipleContractService(db);

        var res = await svc.SearchAsync(new RptPrincipleContractSearchFilter { DealerCode = "DL01", PrincipleContractNo = "HDNT-W4" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("HDNT-W4-01", res.Items[0].PrincipleContractNo);
        Assert.Equal("VNPT-CA", res.Items[0].JobTitle);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPrincipleContractSearchFilter()));
        Assert.Contains("HDNT-W4-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPrincipleContractSearchFilter
        { PrincipleContractDateFrom = DateTime.Today, PrincipleContractDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_PrincipleContract_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt49_ProfileGuaranteeEffect_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptProfileGuaranteeEffectService(db);

        var res = await svc.SearchAsync(new RptProfileGuaranteeEffectSearchFilter { DealerCodeInput = "DL01", BankGuaranteeNo = "VCB-BL-W4-01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W4-01", res.Items[0].cc_CarId);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptProfileGuaranteeEffectSearchFilter()));
        Assert.Contains("VCB-BL-W4-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptProfileGuaranteeEffectSearchFilter
        { ApprovedDateFrom = DateTime.Today, ApprovedDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_ProfileGuaranteeEffect_InvalidApprovedDateTo, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt50_QuotaForDealer_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptQuotaForDealerService(db);

        var res = await svc.SearchAsync(new RptQuotaForDealerSearchFilter { DealerCode = "DL01", FlagActive = "1" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(4m, res.Items[0].QtyQuota);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptQuotaForDealerSearchFilter()));
        Assert.Contains("BN7I-STD-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptQuotaForDealerSearchFilter { FlagActive = "INVALID" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Mng_Quota_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt51_ReportCarDocReq_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptReportCarDocReqService(db);

        var res = await svc.SearchAsync(new RptReportCarDocReqSearchFilter { VinNo = "00001" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("DR-W4-01", res.Items[0].CDRLDRLISTCODE);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptReportCarDocReqSearchFilter()));
        Assert.Contains("KMHW4000000000001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptReportCarDocReqSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_ReportCarDocReq_InvalidInput_CVMortageEndDate, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt52_RevenueHTCInvoice_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptRevenueHTCInvoiceService(db);

        var res = await svc.SearchAsync(new RptRevenueHTCInvoiceSearchFilter
        {
            strnrptYear = DateTime.Today.Year.ToString(),
            TypeReport = "0"
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("DL01", res.Items[0].DEALERCODE);
        Assert.True(res.Items[0].TONGDOANHTHU > 0);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptRevenueHTCInvoiceSearchFilter { TypeReport = "0" }));
        Assert.Contains("DL01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptRevenueHTCInvoiceSearchFilter { TypeReport = "9" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_Revenue_HTCInvoice_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt53_SaleBaoCaoTongHopGet_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSaleBaoCaoTongHopGetService(db);

        var res = await svc.SearchAsync(new RptSaleBaoCaoTongHopGetSearchFilter
        {
            TDateReport = DateTime.Today,
            DealerCode = "DL01"
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].Sale_BanLe);
        Assert.Equal(1, res.Items[0].Sale_XeBanTaiTinh);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSaleBaoCaoTongHopGetSearchFilter()));
        Assert.Contains("DL01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSaleBaoCaoTongHopGetSearchFilter
        { TDateReport = new DateTime(1800, 1, 1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_Sale_BaoCaoTongHopGet_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt54_SalesBalanceOrder_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSalesBalanceOrderService(db);

        var res = await svc.SearchAsync(new RptSalesBalanceOrderSearchFilter { ReportType = "Thang" });
        Assert.True(res.TotalCount >= 1);

        var dtl = await svc.SearchDetailAsync(new RptSalesBalanceOrderSearchFilter { ModelCode = "BN7I-CKD" });
        Assert.Equal(1, dtl.TotalCount);
        Assert.True(dtl.Items[0].Total_QtyMN + dtl.Items[0].Total_QtyMAG >= 1);
        Assert.True(dtl.Items[0].PHATSINHTRONGKY + dtl.Items[0].PHATSINHCUNGKY >= 1);
        Assert.True(dtl.Items[0].TonCuoiChuaGiao >= 1);
        Assert.True(dtl.Items[0].Sold_BalanceContract >= 1);
        Assert.Equal(Math.Round(0.4m * dtl.Items[0].SalesRate_11M + 0.6m * dtl.Items[0].SalesRate_1M, 2), dtl.Items[0].SalesRate);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSalesBalanceOrderSearchFilter()));
        Assert.Contains("SBO", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSalesBalanceOrderSearchFilter
        { ReportType = "BadType" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_SalesBalanceOrder_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt55_SalesCtmCare01_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSalesCtmCare01Service(db);

        var res = await svc.SearchAsync(new RptSalesCtmCare01SearchFilter { ZoneCode = "MB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("DEAL-W4-01", res.Items[0].DEALNO);
        Assert.Equal("KMHW4000000000001", res.Items[0].CV_VIN);
        Assert.Equal("NV Hỗ Trợ", res.Items[0].HTCSTAFFINCHARGE);
        Assert.Equal("MB", res.Items[0].PROVINCENAME);
        Assert.Equal("HN", res.Items[0].DLSDC_DRIVER_PROVINCECODE);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSalesCtmCare01SearchFilter()));
        Assert.Contains("DEAL-W4-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSalesCtmCare01SearchFilter
        { DeliveryDateFrom = DateTime.Today, DeliveryDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.RptSales_CtmCare_01_InvalidDeliveryDateTo, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt56_SalesDelivery01_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSalesDelivery01Service(db);

        var res = await svc.SearchAsync(new RptSalesDelivery01SearchFilter { TypeRpt = "Dealer", Dealer = "DL01" });
        Assert.Equal(1, res.TotalCount);
        Assert.True(res.Items[0].Z_CAR_DLV_INMONTH >= 1);

        var dtl = await svc.SearchDetailAsync(new RptSalesDelivery01SearchFilter { Dealer = "DL01" });
        Assert.True(dtl.TotalCount >= 1);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSalesDelivery01SearchFilter { TypeRpt = "Model" }));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSalesDelivery01SearchFilter
        { TypeRpt = "InvalidGroup" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.RptSales_Delivery_01_InvalidGroupByList, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt57_SalesExpectedTarget_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSalesExpectedTargetService(db);

        var res = await svc.SearchAsync(new RptSalesExpectedTargetSearchFilter { rptSaleExpTgNo = "BPL-W4" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("BPL-W4-01", res.Items[0].RptSaleExpTgNo);

        var dtl = await svc.SearchDetailAsync(new RptSalesExpectedTargetSearchFilter { rptSaleExpTgNo = "BPL-W4" });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal(36m, dtl.Items[0].CTDLDangKy_YN);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSalesExpectedTargetSearchFilter()));
        Assert.Contains("BPL-W4-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptSalesExpectedTargetSearchFilter
        { createDateFrom = DateTime.Today, createDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.Rpt_SalesExpectedTarget_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt58_SalesPeriod01_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSalesPeriod01Service(db);

        var res = await svc.SearchAsync(new RptSalesPeriod01SearchFilter
        {
            ReportType = "Dealer",
            Type = "Month",
            Year = DateTime.Today.Year,
            Month = DateTime.Today.Month,
            Dealer = "DL01"
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(2, res.Items[0].Z_CAR_ORDER_APPROVE);

        var dtl = await svc.SearchDetailAsync(new RptSalesPeriod01SearchFilter
        {
            Type = "Month",
            Year = DateTime.Today.Year,
            Month = DateTime.Today.Month,
            Dealer = "DL01"
        });
        Assert.True(dtl.TotalCount >= 1);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSalesPeriod01SearchFilter
        {
            ReportType = "Model",
            Type = "Year",
            Year = DateTime.Today.Year
        }));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSalesPeriod01SearchFilter
        {
            ReportType = "BadMode"
        }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.RptSales_Period_01_GroupByModeCode, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt59_SalesReport_Summary_Detail_Export_Guard_And_TenantIsolation()
    {
        var (conn, db, tenant) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSalesReportService(db);

        var res = await svc.SearchAsync(new RptSalesReportSearchFilter
        {
            ReportType = "Dealer",
            MonthReport = DateTime.Today.ToString("yyyy-MM")
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("DL01", res.Items[0].DealerCode);

        var dtl = await svc.SearchDetailAsync(new RptSalesReportSearchFilter { MonthReport = DateTime.Today.ToString("yyyy-MM") });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal("CAR-W4-01", dtl.Items[0].CarId);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSalesReportSearchFilter { ReportType = "Model" }));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSalesReportSearchFilter { ReportType = "BadMode" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave4Errors.RptStatistic_HTCStockOut02X_InvalidGroupByList, ex.ErrorCode);

        // Tenant isolation: switch OrgId -> 0 rows visible (HasQueryFilter enforced)
        tenant.OrgId = Guid.NewGuid();
        var emptyRes = await svc.SearchAsync(new RptSalesReportSearchFilter());
        Assert.Equal(0, emptyRes.TotalCount);
    }

    [Fact]
    public async Task W4AuditFix_46_And_53_Verify_CancelledCar_FinishedPayment_And_PrevYearStock()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var today = DateTime.Today;

        // #46: Xe bị hủy (CarCancelDate != null) phải bị loại, và payment chưa Finished không được tính làm PMT_MAX_END
        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W4-CANCEL",
                DealerCode = "DL01",
                SOCode = "SO-W4-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "PW6",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Pending,
                DeliveryStatus = CarCarConst.Stage.Pending,
                CarCancelDate = today.AddDays(-1),
                CreatedDate = today.AddDays(-10),
                FlagActive = "1"
            },
            // #53: Xe tồn kho từ năm trước (> 1 năm trước, chưa bán lẻ trước today.AddYears(-1))
            new CarCar
            {
                CarId = "CAR-W4-PREV",
                DealerCode = "DL01",
                SOCode = "SO-W4-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ColorCode = "PW6",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                ApprovedDate = today.AddYears(-1).AddDays(-5),
                CreatedDate = today.AddYears(-1).AddDays(-5),
                FlagActive = "1"
            });

        var svc46Before = new RptPmtPaymentDtlByDealerService(db);
        var before46 = await svc46Before.SearchAsync(new RptPmtPaymentDtlByDealerSearchFilter { DealerCodeInput = "DL01", RptYear = today.Year.ToString() });
        var car1BeforeTotal = Assert.Single(before46.Items, x => x.CARID == "CAR-W4-01").PERIODEND_TOTALPMTCOC;

        db.PmtPayments.Add(new PmtPayment
        {
            PaymentNo = "PMT-W4-PEND",
            DealerCode = "DL01",
            BankCodeSend = "VCB",
            Funds = PmtPaymentConst.Funds.Self,
            TotalAmount = 50_000_000m,
            PaymentStatus = CarCarConst.Stage.Pending,
            PaymentEndDate = today.AddDays(5),
            Details =
            [
                new PmtPaymentDetail
                {
                    PaymentNo = "PMT-W4-PEND",
                    CarId = "CAR-W4-01",
                    Amount = 50_000_000m
                }
            ]
        });
        db.SaveChanges();

        var svc46 = new RptPmtPaymentDtlByDealerService(db);
        var res46 = await svc46.SearchAsync(new RptPmtPaymentDtlByDealerSearchFilter { DealerCodeInput = "DL01", RptYear = today.Year.ToString() });
        Assert.DoesNotContain(res46.Items, x => x.CARID == "CAR-W4-CANCEL");
        var car1 = Assert.Single(res46.Items, x => x.CARID == "CAR-W4-01");
        Assert.Equal(car1BeforeTotal, car1.PERIODEND_TOTALPMTCOC);

        var svc53 = new RptSaleBaoCaoTongHopGetService(db);
        var res53 = await svc53.SearchAsync(new RptSaleBaoCaoTongHopGetSearchFilter { TDateReport = today, DealerCode = "DL01" });
        Assert.Equal(1, res53.TotalCount);
        Assert.Equal(1, res53.Items[0].Sale_TonKhoNamTruoc);
        Assert.Equal(1, res53.Items[0].Sale_XeBanTaiTinh);
    }
}
