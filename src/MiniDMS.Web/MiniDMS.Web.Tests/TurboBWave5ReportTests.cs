using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho MiniDMS Turbo-B Wave 5 (15 Báo cáo Rpt* #60..#74 theo alphabet).
/// Phủ dương + âm (400 CarDomainException chuẩn Error*.cs), Search/Detail/Export CSV, và multi-tenant HasQueryFilter.
/// </summary>
public class TurboBWave5ReportTests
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

        db.BplBusinessPlans.Add(new BplBusinessPlan
        {
            BusinessPlanCode = "BPL-W5-01",
            DealerCode = "VN009",
            DealerName = "Hyundai Giải Phóng (VN009)",
            YearPlan = today.Year.ToString(),
            BusinessPlanStatus = BplBusinessPlanConst.Status.Approve2,
            Version = BplBusinessPlanConst.VersionPlan.Actual,
            AreaNameDealer = "MB",
            HTCStaffInCharge = "Nguyễn Phụ Trách",
            CreatedDTime = today.AddDays(-30)
        });

        db.MstSalesMen.AddRange(
            new MstSalesMan
            {
                SMCode = "SM-W5-01",
                SMHyundaiCode = "HSM-W5-01",
                DealerCode = "VN009",
                DealerName = "Hyundai Giải Phóng (VN009)",
                SMName = "Trần TVBH Một",
                IdentityCardNo = "001090005001",
                SMType = MstSalesManConst.SalesManType.TVBH,
                SMStatus = MstSalesManConst.Status.ChinhThuc,
                CertificateCode = "CERT-01",
                SMStartDate = today.AddMonths(-6),
                FlagActive = "1",
                Certificates =
                [
                    new MstSalesManCertificate
                    {
                        SMCerNo = "SMC-W5-01",
                        SMCode = "SM-W5-01",
                        DealerCode = "VN009",
                        SMType = MstSalesManConst.SalesManType.TVBH,
                        CertificateCode = "CERT-01",
                        CertificateName = "TVBH Chuyên nghiệp",
                        EffStartCertificate = today.AddMonths(-3),
                        EffEndCertificate = today.AddYears(1)
                    }
                ]
            },
            new MstSalesMan
            {
                SMCode = "SM-W5-02",
                SMHyundaiCode = "HSM-W5-02",
                DealerCode = "VN009",
                DealerName = "Hyundai Giải Phóng (VN009)",
                SMName = "Lê TVBH Hai",
                IdentityCardNo = "001090005002",
                SMType = MstSalesManConst.SalesManType.TVBH,
                SMStatus = MstSalesManConst.Status.ThuViec,
                SMStartDate = today.AddMonths(-2),
                FlagActive = "1"
            });

        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-W5-01",
            SOType = OrdSalesOrderRootConst.SOType.Plan,
            SPCode = "CSC",
            DealerCode = "VN009",
            DealerName = "Hyundai Giải Phóng (VN009)",
            AreaCode = "MB",
            AreaName = "Miền Bắc",
            OrderMonth = month,
            SORStatus = OrdSalesOrderRootConst.Status.Approved,
            HTCStaffInCharge = "Nguyễn Phụ Trách",
            CreateDTime = today.AddDays(-25),
            ApprDTime = today.AddDays(-24),
            LUDTime = today.AddDays(-24),
            Details =
            [
                new OrdSalesOrderRootDetail
                {
                    SORCode = "SO-W5-01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    RequestedQuantity = 4,
                    Approved2Quantity = 4,
                    Approved2QuantityTotal = 4
                }
            ]
        });

        db.CarVins.AddRange(
            new CarVin
            {
                VIN = "KMHW5000000000001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "G4FLW50001",
                CQNo = "CQ-W5-01",
                CONo = "CO-W5-01",
                CODate = today.AddDays(-30),
                CQStartDate = today.AddDays(-22),
                CustomsClearanceDate = today.AddDays(-28),
                TaxPaymentDate = today.AddDays(-25),
                DeclarationNo = "TKHQ-W5-01",
                ProductionMonth = month,
                ProductionYearActual = today.Year.ToString(),
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-20),
                MortageBankCode = "VCB",
                MortageEndDate = today.AddDays(10)
            },
            new CarVin
            {
                VIN = "KMHW5000000000002",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "G4FLW50002",
                CQStartDate = today.AddDays(-18),
                TaxPaymentDate = today.AddDays(-17),
                DeclarationNo = "TKHQ-W5-02",
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-19)
            },
            new CarVin
            {
                VIN = "KMHW5000000000003",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "G4FLW50003",
                CQStartDate = today.AddDays(-10),
                TaxPaymentDate = today.AddDays(-9),
                DeclarationNo = "TKHQ-W5-03",
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-12)
            },
            new CarVin
            {
                VIN = "KMHW5NOTMAP000001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-40)
            });

        // 1) CAR-W5-SOLD: Đã giao ĐL & bán lẻ khách hàng (VN009)
        // 2) CAR-W5-DLRSTK: Đã giao ĐL, đang tồn kho ĐL (VN009)
        // 3) CAR-W5-DMS40: MapVIN + đủ 100% nghĩa vụ + store/CQ/tax đủ + chưa LXX + đang ĐC kho chưa hoàn tất (VN068)
        // 4) CAR-W5-BACKORD: Chưa giao ĐL, chưa LXX, thanh toán một phần (50%) (VN068)
        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W5-SOLD",
                DealerCode = "VN009",
                SOCode = "SO-W5-01",
                DlrCtrNo = "HDLR-W5-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW5000000000001",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Finished,
                DutyCompletePercent = 100m,
                DepositDutyEndDate = today.AddDays(-20),
                ApprovedDate = today.AddDays(-22),
                CreatedDate = today.AddDays(-23),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W5-DLRSTK",
                DealerCode = "VN009",
                SOCode = "SO-W5-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW5000000000002",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Finished,
                DutyCompletePercent = 100m,
                DepositDutyEndDate = today.AddDays(-18),
                ApprovedDate = today.AddDays(-20),
                CreatedDate = today.AddDays(-21),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W5-DMS40",
                DealerCode = "VN068",
                SOCode = "SO-W5-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW5000000000003",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Pending,
                DutyCompletePercent = 100m,
                DepositDutyEndDate = today.AddDays(-10),
                ApprovedDate = today.AddDays(-14),
                CreatedDate = today.AddDays(-15),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W5-BACKORD",
                DealerCode = "VN068",
                SOCode = "SO-W5-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                FlagMapVIN = "0",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Pending,
                DeliveryStatus = CarCarConst.Stage.Pending,
                DutyCompletePercent = 50m,
                DepositDutyEndDate = today.AddDays(-20),
                ApprovedDate = today.AddDays(-22),
                CreatedDate = today.AddDays(-23),
                FlagActive = "1"
            });

        db.PmtPayments.AddRange(
            new PmtPayment
            {
                PaymentNo = "PMT-W5-01",
                DealerCode = "VN009",
                BankCodeSend = "VCB",
                Funds = PmtPaymentConst.Funds.Self,
                TotalAmount = 500_000_000m,
                PaymentValue = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                PaymentEndDate = today.AddDays(-19),
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W5-01",
                        CarId = "CAR-W5-SOLD",
                        VIN = "KMHW5000000000001",
                        Amount = 500_000_000m,
                        UnitPriceActual = 500_000_000m
                    }
                ]
            },
            new PmtPayment
            {
                PaymentNo = "PMT-W5-02",
                DealerCode = "VN068",
                BankCodeSend = "VCB",
                Funds = PmtPaymentConst.Funds.Self,
                TotalAmount = 750_000_000m,
                PaymentValue = 750_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                PaymentEndDate = today.AddDays(-8),
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W5-02",
                        CarId = "CAR-W5-DMS40",
                        VIN = "KMHW5000000000003",
                        Amount = 500_000_000m,
                        UnitPriceActual = 500_000_000m
                    },
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W5-02",
                        CarId = "CAR-W5-BACKORD",
                        Amount = 250_000_000m,
                        UnitPriceActual = 500_000_000m
                    }
                ]
            });

        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-W5-01",
            BankGuaranteeNo = "VCB-BL-W5-01",
            DealerCode = "VN009",
            BankCode = "VCB",
            BankName = "Vietcombank",
            GuaranteeType = PmtGuaranteeConst.GuaranteeType.BL,
            GuaranteeStatus = CarCarConst.Stage.Approved,
            TotalAmount = 500_000_000m,
            DateOpen = today.AddDays(-20),
            Details =
            [
                new PmtGuaranteeDetail
                {
                    GuaranteeNo = "BL-W5-01",
                    CarId = "CAR-W5-DLRSTK",
                    UnitPriceActual = 500_000_000m,
                    GuaranteeValue = 500_000_000m,
                    GuaranteePercent = 100m,
                    DateStart = today.AddDays(-19),
                    DateExpired = today.AddDays(30),
                    GuaranteeDetailStatus = CarCarConst.Stage.Approved
                }
            ]
        });

        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-W5-01",
            DealerCode = "VN009",
            md_DealerName = "Hyundai Giải Phóng (VN009)",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Finished,
            CreatedDate = today.AddDays(-18),
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W5-01",
                    CarId = "CAR-W5-SOLD",
                    DeliveryVIN = "KMHW5000000000001",
                    ConfirmStatus = CarDeliveryOrderConst.Status.Finished,
                    DeliveryOutDate = today.AddDays(-17),
                    DeliveryEndDate = today.AddDays(-16)
                },
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W5-01",
                    CarId = "CAR-W5-DLRSTK",
                    DeliveryVIN = "KMHW5000000000002",
                    ConfirmStatus = CarDeliveryOrderConst.Status.Finished,
                    DeliveryOutDate = today.AddDays(-15),
                    DeliveryEndDate = today.AddDays(-14)
                }
            ]
        });

        db.DlrContracts.Add(new DlrContract
        {
            DlrContractNo = "HDLR-W5-01",
            DealerCode = "VN009",
            AreaNameDealer = "MB",
            SMCode = "SM-W5-01",
            SMName = "Trần TVBH Một",
            HTCStaffInCharge = "Nguyễn Phụ Trách",
            SalesTypeNameVN = "Bán lẻ thông thường",
            DlrCtrStatus = DlrContractConst.Status.Approved,
            ContractDate = today.AddDays(-6),
            CreatedDate = today.AddDays(-6)
        });

        db.DlsDealerCustomers.Add(new DlsDealerCustomer
        {
            CustomerCode = "KH-W5-01",
            DealerCode = "VN009",
            FullName = "Nguyễn Văn Mua",
            Gender = DlsDealerCustomerConst.Genders.Male,
            Address = "10 Giải Phóng",
            PhoneNo = "0901234567",
            ProvinceCode = "HN",
            ProvinceName = "Hà Nội",
            DistrictCode = "HM",
            DistrictName = "Hoàng Mai",
            CustomerBaseCode = "SHOWROOM",
            IDCardNo = "001095000001"
        });

        db.DlsDeals.Add(new DlsDeal
        {
            DealNo = "DEAL-W5-01",
            DealerCode = "VN009",
            DealerName = "Hyundai Giải Phóng (VN009)",
            AreaNameDealer = "MB",
            AreaNameCus = "MB",
            CustomerCodeBuyer = "KH-W5-01",
            DlrContractNo = "HDLR-W5-01",
            SalesType = DlsDealConst.SalesType.RetailNormal,
            DealDate = today.AddDays(-5),
            SMCode = "SM-W5-01",
            BuyerName = "Nguyễn Văn Mua",
            BuyerPhone = "0901234567",
            BuyerProvince = "Hà Nội",
            BuyerDistrictName = "Hoàng Mai",
            CreatedDate = today.AddDays(-5),
            Details =
            [
                new DlsDealDetail
                {
                    DealNo = "DEAL-W5-01",
                    CarId = "CAR-W5-SOLD",
                    CtrCarId = "CTR-W5-01",
                    VIN = "KMHW5000000000001",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    ColorNameVN = "Trắng",
                    PlateNo = "30K-55555",
                    Price = 535_000_000m,
                    UnitPrice = 500_000_000m,
                    DealNoPrevious = "DEAL-INIT-W5-01",
                    DeliveryDate = today,
                    DeliveryStatus = DlsDealConst.DeliveryStatus.Approved,
                    FlagCurrent = CarVinConst.Flag.Active
                }
            ]
        });

        db.StoStorageRearranges.Add(new StoStorageRearrange
        {
            StorageRearrangeNo = "DCK-W5-01",
            RearrangeStatus = StoStorageRearrangeConst.Status.Approved2,
            CreatedDate = today.AddDays(-5),
            Details =
            [
                new StoStorageRearrangeDetail
                {
                    StorageRearrangeNo = "DCK-W5-01",
                    VIN = "KMHW5000000000003",
                    StorageCodeFrom = "KHO-NB",
                    StorageCodeTo = "KHO-BN",
                    RearrangeDtlStatus = StoStorageRearrangeConst.Status.Approved2,
                    RearrangeEndDate = null
                }
            ]
        });

        db.StoDlvMinutes.Add(new StoDlvMinutes
        {
            DlvMnNo = "BBGN-W5-01",
            DealerCode = "VN068",
            VIN = "KMHW5000000000003",
            CarId = "CAR-W5-DMS40",
            TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrange,
            RefOrdNo = "DCK-W5-01",
            TranspReqNo = "YCVT-W5-01",
            TransporterCode = "VT01",
            DlvStartDate = today.AddDays(-4),
            FDlvMnStatus = StoDlvMinutesConst.Status.Approved,
            TDlvMnStatus = StoDlvMinutesConst.Status.Pending,
            FStorageCode = "KHO-NB",
            TStorageCode = "KHO-BN"
        });

        db.SplSalesPolicyMsts.Add(new SplSalesPolicyMst
        {
            SPSRCode = "CSBH-W5-01",
            SPNo = "QD-100/HTC",
            SPSRType = SplSalesPolicyConst.PolicyType.Moi,
            FormBusinessSupportCode = "HTBL",
            Remark = "Hỗ trợ bán lẻ Accent",
            FlagMstValid = "1",
            FlagActive = "1"
        });

        db.PrdPaymentReqDiscounts.Add(new PrdPaymentReqDiscount
        {
            PRDiscountNo = "CK-W5-01",
            SPSRCode = "CSBH-W5-01",
            DealerCode = "VN009",
            PRDiscountStatus = PrdDiscountConst.Status.Approve2,
            CreatedDate = today.AddDays(-3),
            Appr2Date = today.AddDays(-1)
        });

        db.SplSPSupportRetails.Add(new SplSPSupportRetail
        {
            DealerCode = "VN009",
            SPSRCode = "CSBH-W5-01",
            VIN = "KMHW5000000000001",
            SpecCode = "BN7I-STD-01",
            ModelCode = "BN7I-CKD",
            AmountSupport = 10_000_000m,
            AmountHTCAppr = 10_000_000m,
            DateSupport = today.AddDays(-2),
            HTCDatePayment = today.AddDays(-1),
            PRDiscountNo = "CK-W5-01",
            SPNo = "QD-100/HTC"
        });

        db.CarDocReqLists.Add(new CarDocReqList
        {
            DRListCode = "DNGT-W5-01",
            VIN = "KMHW5000000000002",
            DRListStatus = "A",
            CreatedDate = today.AddDays(-7),
            ApprovedDate1 = today.AddDays(-6),
            ApprovedDate2 = today.AddDays(-5),
            Details =
            [
                new CarDocReqDtl
                {
                    DRListCode = "DNGT-W5-01",
                    CarId = "CAR-W5-DLRSTK",
                    VIN = "KMHW5000000000002",
                    DealerCode = "VN009",
                    DRDtlStatus = "A",
                    BankGuaranteeNo = "VCB-BL-W5-01",
                    DutyCompleted_Percent = 100m,
                    MortageEndDate = today.AddDays(10)
                }
            ]
        });

        db.SaveChanges();
    }

    [Fact]
    public async Task Rpt60_SellCustomerDealerForSaleMst_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSellCustomerDealerForSaleMstService(db);

        var res = await svc.SearchAsync(new RptSellCustomerDealerForSaleMstSearchFilter
        {
            DateFrom = DateTime.Today.AddDays(-30),
            DateTo = DateTime.Today,
            DealerCode = "VN009"
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W5-SOLD", res.Items[0].CARID);
        Assert.Equal(535_000_000m, res.Items[0].DCD_UNITPRICE);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSellCustomerDealerForSaleMstSearchFilter
        {
            DateFrom = DateTime.Today.AddDays(-30),
            DateTo = DateTime.Today
        }));
        Assert.Contains("CAR-W5-SOLD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSellCustomerDealerForSaleMstSearchFilter
        {
            DateFrom = DateTime.Today,
            DateTo = DateTime.Today.AddDays(-1)
        }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_DealerStock_21_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt61_ShareHTCStock03_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptShareHTCStock03Service(db);

        var res = await svc.SearchAsync(new RptShareHTCStock03SearchFilter { DealerCodeInput = "VN068" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W5-DMS40", res.Items[0].CARID);
        Assert.Equal(100m, res.Items[0].DUTYCOMPLETEDPERCENT);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptShareHTCStock03SearchFilter()));
        Assert.Contains("CAR-W5-DMS40", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptShareHTCStock03SearchFilter
        { DeliveryRangeType = "BAD_RANGE" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptShare_HTCStock03_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt62_SMCertificate_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSMCertificateService(db);

        var res = await svc.SearchAsync(new RptSMCertificateSearchFilter
        {
            DealerCode = "VN009",
            HRMonth = DateTime.Today.ToString("yyyy-MM")
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(2, res.Items[0].TotalQtySM);
        Assert.Equal(1, res.Items[0].TotalQtySMOtherNone);
        Assert.Equal(50, res.Items[0].Rate);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSMCertificateSearchFilter()));
        Assert.Contains("VN009", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSMCertificateSearchFilter
        { HRMonth = "bad-month" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.Rpt_SMCertificate_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt63_SPLSPSupportRetail_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptSPLSPSupportRetailService(db);

        var res = await svc.SearchAsync(new RptSPLSPSupportRetailSearchFilter
        {
            DealerCodeConditionList = "VN009,VN068",
            SPNo = "QD-100"
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(10_000_000m, res.Items[0].AmountSupport);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptSPLSPSupportRetailSearchFilter()));
        Assert.Contains("CSBH-W5-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptSPLSPSupportRetailSearchFilter
        { TDate_From = DateTime.Today, TDate_To = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.Rpt_SPL_SPSupportRetail_InvalidDateInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt64_StatisticDealerStock21_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticDealerStock21Service(db);

        var res = await svc.SearchAsync(new RptStatisticDealerStock21SearchFilter
        {
            Date_From = DateTime.Today.AddDays(-30),
            Date_To = DateTime.Today,
            DealerCode = "VN009"
        });
        Assert.Equal(2, res.TotalCount);
        Assert.Contains(res.Items, x => x.MyStatus == "SELLCUSTOMER" && x.TT_CARID == 1);
        Assert.Contains(res.Items, x => x.MyStatus == "INSTOCK" && x.TT_CARID == 1);

        var dtl = await svc.SearchDetailAsync(new RptStatisticDealerStock21SearchFilter
        {
            Date_From = DateTime.Today.AddDays(-30),
            Date_To = DateTime.Today,
            DealerCode = "VN009"
        });
        Assert.Contains(dtl.Items, x => x.PLATENO == "30K-55555");

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptStatisticDealerStock21SearchFilter
        { Date_From = DateTime.Today.AddDays(-30), Date_To = DateTime.Today }));
        Assert.Contains("CAR-W5-DLRSTK", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticDealerStock21SearchFilter()));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_DealerStock_21_MstX_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt65_StatisticDealerStockForSaleMst_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticDealerStockForSaleMstService(db);

        var res = await svc.SearchAsync(new RptStatisticDealerStockForSaleMstSearchFilter
        {
            DateFrom = DateTime.Today.AddDays(-30),
            DateTo = DateTime.Today,
            ZoneCode = "MB"
        });
        Assert.Equal(2, res.TotalCount);
        Assert.Contains(res.Items, x => x.CARID == "CAR-W5-SOLD" && x.PRICENEW == 535_000_000m);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticDealerStockForSaleMstSearchFilter
        { DateFrom = DateTime.Today.AddDays(-30), DateTo = DateTime.Today }));
        Assert.Contains("CAR-W5-SOLD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticDealerStockForSaleMstSearchFilter()));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_DealerStock_ForSale_Mst_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt66_StatisticDMS40CarDeliveryOrder_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticDMS40CarDeliveryOrderService(db);

        var res = await svc.SearchAsync(new RptStatisticDMS40CarDeliveryOrderSearchFilter { DealerCodeInput = "VN068" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W5-DMS40", res.Items[0].CarId);
        Assert.Equal("DCK-W5-01", res.Items[0].ssr_StorageRearrangeNo);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticDMS40CarDeliveryOrderSearchFilter()));
        Assert.Contains("DCK-W5-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticDMS40CarDeliveryOrderSearchFilter
        { FlagDataWH = "INVALID" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.Rpt_Statistic_DMS40CarDeliveryOrder_HQ, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt67_StatisticGrpDealer01_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticGrpDealer01Service(db);

        var res = await svc.SearchAsync(new RptStatisticGrpDealer01SearchFilter { GroupByList = "MDDEALERCODE,CCMODELCODE" });
        Assert.Equal(6, res.TotalCount); // RIGHT JOIN 6 GrpDealers
        var vn009 = Assert.Single(res.Items, x => x.MDDEALERCODE == "VN009");
        Assert.Equal(1, vn009.TT_DATE);
        Assert.Equal(1, vn009.TT_STOCK);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticGrpDealer01SearchFilter()));
        Assert.Contains("VS086", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticGrpDealer01SearchFilter
        { GroupByList = "BAD_COL" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_GrpDealer01_InvalidGroupByList, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt68_StatisticGrpDealer02_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticGrpDealer02Service(db);

        var res = await svc.SearchAsync(new RptStatisticGrpDealer02SearchFilter
        {
            DateFrom = DateTime.Today.AddDays(-7),
            DateTo = DateTime.Today
        });
        Assert.Equal(6, res.TotalCount); // RIGHT JOIN 6 GrpDealers
        Assert.Contains(res.Items, x => x.CARID == "CAR-W5-SOLD" && x.MDDEALERCODE == "VN009");

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticGrpDealer02SearchFilter()));
        Assert.Contains("DEAL-W5-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticGrpDealer02SearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_GrpDealer02, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt69_StatisticGrpDealer03_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticGrpDealer03Service(db);

        var resAll = await svc.SearchAsync(new RptStatisticGrpDealer03SearchFilter());
        Assert.Equal(6, resAll.TotalCount); // RIGHT JOIN 6 GrpDealers

        var res = await svc.SearchAsync(new RptStatisticGrpDealer03SearchFilter { DealerCode = "VN009" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W5-DLRSTK", res.Items[0].CARID);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticGrpDealer03SearchFilter()));
        Assert.Contains("CAR-W5-DLRSTK", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticGrpDealer03SearchFilter
        { FlagDataWH = "INVALID" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_GrpDealer03, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt70_StatisticGrpDealerInStock02_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticGrpDealerInStock02Service(db);

        var res = await svc.SearchAsync(new RptStatisticGrpDealerInStock02SearchFilter { StatusChung = "INSTOCK" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W5-DLRSTK", res.Items[0].CarId);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticGrpDealerInStock02SearchFilter()));
        Assert.Contains("BOChuaXuatKho", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticGrpDealerInStock02SearchFilter
        { StatusChung = "BAD_STATUS" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_GrpDealerInStock02_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt71_StatisticHTCBackOrderDealer01_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCBackOrderDealer01Service(db);

        var res = await svc.SearchAsync(new RptStatisticHTCBackOrderDealer01SearchFilter { DealerCode = "VN068" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].DutyCompletedPercent_100);
        Assert.Equal(1, res.Items[0].DutyCompletedPercent_099);

        var dtl = await svc.SearchDetailAsync(new RptStatisticHTCBackOrderDealer01SearchFilter { DealerCode = "VN068" });
        Assert.Equal(2, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCBackOrderDealer01SearchFilter()));
        Assert.Contains("VN068", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCBackOrderDealer01SearchFilter
        { FlagDataWH = "INVALID" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_HTCBackOrder_Dealer_01_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt72_StatisticHTCBackOrderSpecCode01_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCBackOrderSpecCode01Service(db);

        var res = await svc.SearchAsync(new RptStatisticHTCBackOrderSpecCode01SearchFilter { SpecCode = "BN7I-STD-01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].DutyCompletedPercent_100);
        Assert.Equal(1, res.Items[0].DutyCompletedPercent_099);

        var dtl = await svc.SearchDetailAsync(new RptStatisticHTCBackOrderSpecCode01SearchFilter { SpecCode = "BN7I-STD-01" });
        Assert.Equal(2, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCBackOrderSpecCode01SearchFilter()));
        Assert.Contains("BN7I-STD-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCBackOrderSpecCode01SearchFilter
        { FlagDataWH = "INVALID" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_HTCBackOrder_SpecCode_01_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt73_StatisticHTCCarDocReq_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCCarDocReqService(db);

        var res = await svc.SearchAsync(new RptStatisticHTCCarDocReqSearchFilter { DealerCode = "VN009" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("DNGT-W5-01", res.Items[0].DRListCode);
        Assert.Equal(1, res.Items[0].DutyCompletedPercent_100);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCCarDocReqSearchFilter()));
        Assert.Contains("DNGT-W5-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCCarDocReqSearchFilter
        { CreatedDateFrom = DateTime.Today, CreatedDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_HTC_CarDocReq, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt74_StatisticHTCStock01_Master_Detail_Export_Guard_And_TenantIsolation()
    {
        var (conn, db, tenant) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStock01Service(db);

        var res = await svc.SearchAsync(new RptStatisticHTCStock01SearchFilter
        {
            TDate = DateTime.Today,
            ModelCode = "BN7I-CKD"
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(2, res.Items[0].TOTAL_ALL); // 1 MapVINNotLXX (CAR-W5-DMS40) + 1 NotMapVIN (KMHW5NOTMAP000001)
        Assert.Equal(1, res.Items[0].TOTAL_MAPVINNOTLXX);
        Assert.Equal(1, res.Items[0].TOTAL_NOTMAPVIN);

        var dtl = await svc.SearchDetailAsync(new RptStatisticHTCStock01SearchFilter { TDate = DateTime.Today });
        Assert.Equal(2, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStock01SearchFilter()));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStock01SearchFilter
        { TDate = new DateTime(1850, 1, 1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave5Errors.RptStatistic_HTCStock01_InvalidInput, ex.ErrorCode);

        // Tenant isolation: switch OrgId -> 0 rows visible (HasQueryFilter enforced)
        tenant.OrgId = Guid.NewGuid();
        var emptyRes = await svc.SearchAsync(new RptStatisticHTCStock01SearchFilter { TDate = DateTime.Today });
        Assert.Equal(0, emptyRes.TotalCount);
    }
}
