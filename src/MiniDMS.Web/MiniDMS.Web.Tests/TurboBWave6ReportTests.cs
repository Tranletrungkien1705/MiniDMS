using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho MiniDMS Turbo-B Wave 6 FINAL-B (15 Báo cáo Rpt* cuối cùng #75..#89).
/// Phủ dương + âm (400 CarDomainException chuẩn Error*.cs), Search/Summary/Detail/Plan/Export CSV, và multi-tenant HasQueryFilter.
/// </summary>
public class TurboBWave6ReportTests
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
        var prevMonthDate = monthStart.AddDays(-5);
        var month = today.ToString("yyyy-MM");
        var year = today.Year.ToString();

        db.BplBusinessPlans.AddRange(
            new BplBusinessPlan
            {
                BusinessPlanCode = "BP-VN009",
                DealerCode = "VN009",
                DealerName = "Hyundai Giải Phóng",
                YearPlan = year,
                AreaNameDealer = "MB",
                BusinessPlanStatus = BplBusinessPlanConst.Status.Approve2,
                Version = BplBusinessPlanConst.VersionPlan.Actual,
                Details =
                [
                    new BplBusinessPlanDtl
                    {
                        BusinessPlanCode = "BP-VN009",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent",
                        YearPlan = year,
                        BusinessPlanDtlStatus = BplBusinessPlanConst.Status.Approve2,
                        VersionDtl = BplBusinessPlanConst.VersionPlan.Actual,
                        Ord_QtyM3 = 3
                    }
                ]
            },
            new BplBusinessPlan { BusinessPlanCode = "BP-VN068", DealerCode = "VN068", DealerName = "Hyundai Đông Đô", YearPlan = year, AreaNameDealer = "MB" }
        );

        db.MstSalesMen.AddRange(
            new MstSalesMan
            {
                SMCode = "SM-W6-01",
                DealerCode = "VN009",
                SMName = "Nguyễn Văn A",
                SMStatus = MstSalesManConst.Status.ChinhThuc,
                SMType = MstSalesManConst.SalesManType.TVBH,
                FlagActive = "1",
                LogLUDateTime = today.AddDays(-3)
            },
            new MstSalesMan
            {
                SMCode = "SM-W6-02",
                DealerCode = "VN009",
                SMName = "Trần Thị B",
                SMStatus = MstSalesManConst.Status.ChinhThuc,
                SMType = MstSalesManConst.SalesManType.TVBH,
                FlagActive = "1",
                LogLUDateTime = today.AddDays(-1)
            }
        );

        db.CtLcs.Add(new CtLc
        {
            LCNo = "LC-W6-01",
            ContractNo = "HDNT-NK-W6",
            BankName = "Vietcombank"
        });

        db.CtPackingLists.Add(new CtPackingList
        {
            PackingListNo = "PKL-W6-01",
            LCNo = "LC-W6-01",
            ContractNo = "HDNT-NK-W6",
            DeclarationNo = "TKHQ-W6-01",
            PortCode = "HPH",
            ShippingDateStart = today.AddDays(-25),
            ShippingDateEnd = today.AddDays(-15),
            CreatedDate = today.AddDays(-28)
        });

        db.OrdPerformanceInvoices.Add(new OrdPerformanceInvoice
        {
            RefNo = "PI-W6-01",
            ProductionMonth = month,
            OrderMonth = month,
            ExpectedMonth = month,
            CreatedDate = today.AddDays(-26),
            Details =
            [
                new OrdPerformanceInvoiceDetail
                {
                    RefNo = "PI-W6-01",
                    ContractNo = "HDNT-NK-W6",
                    LCTemp = "LC-W6-01",
                    SpecCode = "BN7I-STD-01",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "PW6",
                    WorkOrderNo = "WO-W6-01",
                    PortCode = "HPH",
                    PlantCode = "HTC1",
                    Quantity = 5,
                    OrderMonth = month
                }
            ]
        });

        db.MMSMnfPlOrders.Add(new MMSMnfPlOrder
        {
            OrderNo = "MNF-W6-01",
            OrdMonth = month,
            OrderStatus = MMSMnfPlOrderConst.Status.Approved,
            Details =
            [
                new MMSMnfPlOrderSpec
                {
                    OrderNo = "MNF-W6-01",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ModelCode = "BN7I-CKD",
                    ColorCode = "PW6",
                    VIN_Color_Vn_Combined = "Trắng",
                    QtyMonthN0 = 5,
                    QtyMapLot = 2,
                    QtyRemain = 3
                }
            ]
        });

        db.PdiVins.Add(new PdiVin
        {
            VIN = "KMHW6STOCK0000001",
            SpecCode = "BN7I-STD-01",
            SpecDescription = "Accent 1.5 AT",
            ModelCode = "BN7I-CKD",
            ColorCode = "PW6",
            ColorExtNameVN = "Trắng",
            ColorIntNameVN = "Đen",
            PDIStorageStatus = PdiVinConst.StorageStatus.Pending,
            FinishDTime = today.AddDays(-2),
            FlagActive = "1"
        });

        db.PlanEstimateOrders.Add(new PlanEstimateOrder
        {
            PLEOrdNo = "EO-W6-01",
            DealerCode = "VN009",
            MonthEstimate = $"{year}-03",
            PLEOrdStatus = PlanEstimateOrderConst.Status.Approved2,
            Appr2DTime = today.AddDays(-10),
            Details =
            [
                new PlanEstimateOrderDtl
                {
                    PLEOrdNo = "EO-W6-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    MCS_SpecDescription = "Accent 1.5 AT",
                    QtyEOrdN1 = 4
                }
            ]
        });

        db.OrdSalesOrderRoots.AddRange(
            new OrdSalesOrderRoot
            {
                SORCode = "SO-W6-01",
                SOType = OrdSalesOrderRootConst.SOType.Plan,
                SPCode = "CSC",
                DealerCode = "VN009",
                DealerName = "Hyundai Giải Phóng",
                AreaCode = "MB",
                AreaName = "Miền Bắc",
                OrderMonth = $"{year}-03",
                SORStatus = OrdSalesOrderRootConst.Status.Approved,
                CreateDTime = today.AddDays(-20),
                ApprDTime = today.AddDays(-19),
                LUDTime = today.AddDays(-18),
                Details =
                [
                    new OrdSalesOrderRootDetail
                    {
                        SORCode = "SO-W6-01",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        ColorCode = "PW6",
                        RequestedQuantity = 3,
                        Approved2Quantity = 3,
                        Approved2QuantityTotal = 3,
                        Approved2Date = today.AddDays(-18)
                    }
                ]
            },
            new OrdSalesOrderRoot
            {
                SORCode = "SO-W6-PEND",
                SOType = OrdSalesOrderRootConst.SOType.Plan,
                SPCode = "CSC",
                DealerCode = "VN068",
                DealerName = "Hyundai Đông Đô",
                AreaCode = "MB",
                AreaName = "Miền Bắc",
                OrderMonth = $"{year}-03",
                OrderDate = today.AddDays(-5),
                SORStatus = OrdSalesOrderRootConst.Status.Pending,
                CreateDTime = today.AddDays(-5),
                LUDTime = today.AddDays(-5),
                Details =
                [
                    new OrdSalesOrderRootDetail
                    {
                        SORCode = "SO-W6-PEND",
                        ModelCode = "BN7I-CKD",
                        ModelName = "Accent",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        ColorCode = "PW6",
                        RequestedQuantity = 2,
                        QtyRemain = 2
                    }
                ]
            }
        );

        // VINs:
        // 1) KMHW6NOTMAP000001: chưa MapVIN, tồn kho HTC (CQStartDate <= today, StoreDate = -40)
        // 2) KMHW6STOCK0000001: đã MapVIN CAR-W6-INHTC, chưa xuất kho, đang tồn HS ngân hàng (DocumentsStatus='A', MortageEndDate=null)
        // 3) KMHW6OUTWAY000001: đã MapVIN CAR-W6-ONWAY, đã xuất kho chưa nhận (DeliveryOutDate != null, DeliveryEndDate == null)
        // 4) KMHW6INSTK0000001: đã MapVIN CAR-W6-DLRSTK, đã xuất kho & đã nhận tại ĐL, đã xuất hồ sơ ngân hàng (MortageEndDate != null)
        // 5) KMHW6SOLD00000001: đã bán lẻ NTD tháng trước (cho RptStockAndSalesDealer)
        db.CarVins.AddRange(
            new CarVin
            {
                VIN = "KMHW6NOTMAP000001",
                WorkOrderNo = "WO-W6-01",
                PackingListNo = "PKL-W6-01",
                ProductionMonth = month,
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                InvoiceSpecName = "Accent 1.5 AT",
                ColorCode = "PW6",
                EngineNo = "ENG-NM-01",
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-40),
                CQStartDate = today.AddDays(-35),
                CQExpectedDate = today.AddDays(-35),
                DocumentsStatus = "A",
                TInvoicePrice = 420_000_000m
            },
            new CarVin
            {
                VIN = "KMHW6STOCK0000001",
                WorkOrderNo = "WO-W6-01",
                PackingListNo = "PKL-W6-01",
                ProductionMonth = month,
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                InvoiceSpecName = "Accent 1.5 AT",
                ColorCode = "PW6",
                EngineNo = "ENG-IN-01",
                CQNo = "CQ-W6-01",
                CONo = "CO-W6-01",
                CODate = today.AddDays(-50),
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-20),
                CQStartDate = today.AddDays(-15),
                CQExpectedDate = today.AddDays(-15),
                DocumentsStatus = "A",
                MortageBankCode = "VCB",
                MortageStartDate = today.AddDays(-25),
                MortageEndDate = null,
                TCGUnitPrice = 450_000_000m
            },
            new CarVin
            {
                VIN = "KMHW6OUTWAY000001",
                WorkOrderNo = "WO-W6-01",
                PackingListNo = "PKL-W6-01",
                ProductionMonth = month,
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                InvoiceSpecName = "Accent 1.5 AT",
                ColorCode = "PW6",
                EngineNo = "ENG-OW-01",
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-12),
                CQStartDate = today.AddDays(-10)
            },
            new CarVin
            {
                VIN = "KMHW6INSTK0000001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "ENG-HS-01",
                CQNo = "CQ-W6-04",
                DocumentsStatus = "F",
                MortageBankCode = "BIDV",
                MortageStartDate = today.AddDays(-30),
                MortageEndDate = today.AddDays(-1),
                TCGUnitPrice = 460_000_000m
            },
            new CarVin
            {
                VIN = "KMHW6INHTC0000002",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                InvoiceSpecName = "Accent 1.5 AT",
                ColorCode = "PW6",
                EngineNo = "ENG-HT-02",
                CQStartDate = today.AddDays(-5),
                StoreDate = today.AddDays(-8)
            },
            new CarVin
            {
                VIN = "KMHW6SOLD00000001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "ENG-SD-01"
            }
        );

        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W6-HTC02",
                DealerCode = "HTC",
                SOCode = "SO-W6-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW6INHTC0000002",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Pending,
                DeliveryStatus = CarCarConst.Stage.Null,
                ApprovedDate = today.AddDays(-6),
                CreatedDate = today.AddDays(-8),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W6-INHTC",
                DealerCode = "VN009",
                SOCode = "SO-W6-01",
                DlrCtrNo = "HDLR-W6-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW6STOCK0000001",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                ApprovedDate = today.AddDays(-18),
                CreatedDate = today.AddDays(-19),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W6-ONWAY",
                DealerCode = "VN009",
                SOCode = "SO-W6-01",
                DlrCtrNo = "HDLR-W6-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW6OUTWAY000001",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagCarDeliveryOrder = "1",
                ApprovedDate = today.AddDays(-15),
                CreatedDate = today.AddDays(-16),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W6-DLRSTK",
                DealerCode = "VN009",
                SOCode = "SO-W6-01",
                DlrCtrNo = "HDLR-W6-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW6INSTK0000001",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagCarDeliveryOrder = "1",
                ApprovedDate = today.AddDays(-20),
                CreatedDate = today.AddDays(-21),
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-W6-SOLD",
                DealerCode = "VN009",
                SOCode = "SO-W6-01",
                DlrCtrNo = "HDLR-W6-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHW6SOLD00000001",
                FlagMapVIN = "1",
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagCarDeliveryOrder = "1",
                ApprovedDate = prevMonthDate.AddDays(-5),
                CreatedDate = prevMonthDate.AddDays(-6),
                FlagActive = "1"
            }
        );

        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-W6-01",
            DealerCode = "VN009",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved,
            CreatedDate = today.AddDays(-3),
            ApprovedDate2 = today.AddDays(-2),
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W6-01",
                    CarId = "CAR-W6-ONWAY",
                    OSOSOCode = "SO-W6-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "PW6",
                    StorageCode = "KHO-NB",
                    DeliveryVIN = "KMHW6OUTWAY000001",
                    ConfirmStatus = CarDeliveryOrderConst.Status.Approved,
                    DeliveryOutDate = today.AddDays(-1),
                    DeliveryExpectedDate = today.AddDays(2),
                    DeliveryEndDate = null,
                    LogLUDateTime = today.AddDays(-1)
                },
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W6-01",
                    CarId = "CAR-W6-DLRSTK",
                    OSOSOCode = "SO-W6-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "PW6",
                    StorageCode = "KHO-NB",
                    DeliveryVIN = "KMHW6INSTK0000001",
                    ConfirmStatus = CarDeliveryOrderConst.Status.Finished,
                    DeliveryOutDate = today.AddDays(-5),
                    DeliveryEndDate = today.AddDays(-2),
                    LogLUDateTime = today.AddDays(-2)
                }
            ]
        });

        db.StoTranspReqs.Add(new StoTranspReq
        {
            TranspReqNo = "YCVT-W6-01",
            DealerCode = "VN009",
            TransporterCode = "VT-HOANGHA",
            TransporterName = "Vận tải Hoàng Hà",
            TranspReqStatus = "A",
            Details =
            [
                new StoTranspReqDtl
                {
                    TranspReqNo = "YCVT-W6-01",
                    TranspReqType = "CARTRANSPORT",
                    CarId = "CAR-W6-ONWAY",
                    RefOrdNo = "LXX-W6-01",
                    TranspReqDtlStatus = "A",
                    ColorExtNameVN = "Trắng"
                }
            ]
        });

        db.DlsDeals.Add(new DlsDeal
        {
            DealNo = "DEAL-W6-01",
            DealerCode = "VN009",
            DealerCodeBuyer = "",
            DealDate = prevMonthDate,
            Details =
            [
                new DlsDealDetail
                {
                    DealNo = "DEAL-W6-01",
                    CarId = "CAR-W6-SOLD",
                    CtrCarId = "CTR-W6-01",
                    VIN = "KMHW6SOLD00000001",
                    DeliveryDate = prevMonthDate,
                    DeliveryStatus = DlsDealConst.DeliveryStatus.Finish
                }
            ]
        });

        db.VatHtcInvoices.Add(new VatHtcInvoice
        {
            HTCInvoiceNo = "HDHTC-W6-01",
            HTCInvoiceCode = "0001122",
            DealerCode = "VN009",
            SourceInvoiceCode = VatHtcInvoiceConst.SourceCode.InvoiceRoot,
            VatHTCStatus = "A",
            HTCInvoiceDate = today.AddDays(-1),
            Details =
            [
                new VatHtcInvoiceDetail
                {
                    HTCInvoiceCode = "0001122",
                    VIN = "KMHW6OUTWAY000001",
                    HTCStatusDetail = "A"
                }
            ]
        });

        db.CarDocReqLists.Add(new CarDocReqList
        {
            DRListCode = "DNGT-W6-01",
            VIN = "KMHW6INSTK0000001",
            TypeCRR = CarDocReqListConst.DocReqType.Dealer,
            DRListStatus = "A",
            Details =
            [
                new CarDocReqDtl
                {
                    DRListCode = "DNGT-W6-01",
                    CarId = "CAR-W6-DLRSTK",
                    DealerCode = "VN009",
                    VIN = "KMHW6INSTK0000001",
                    DRDtlStatus = "A"
                }
            ]
        });

        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-W6-01",
            DealerCode = "VN009",
            BankCode = "VCB",
            GuaranteeStatus = CarCarConst.Stage.Approved,
            Details =
            [
                new PmtGuaranteeDetail
                {
                    GuaranteeNo = "BL-W6-01",
                    CarId = "CAR-W6-INHTC",
                    GuaranteeValue = 500_000_000m,
                    GuaranteeDetailStatus = "A"
                }
            ]
        });

        db.SaveChanges();
    }

    [Fact]
    public async Task Rpt75_StatisticHTCStock01NotMapVin_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStock01NotMapVinService(db);

        var res = await svc.SearchAsync(new RptStatisticHTCStock01NotMapVinSearchFilter { StorageCode = "KHO-NB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("KMHW6NOTMAP000001", res.Items[0].VIN);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStock01NotMapVinSearchFilter()));
        Assert.Contains("KMHW6NOTMAP000001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStock01NotMapVinSearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatistic_HTCStock01_NotMapVin_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt76_StatisticHTCStock02_Search_Summary_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStock02Service(db);

        var res = await svc.SearchAsync(new RptStatisticHTCStock02SearchFilter { ModelCode = "BN7I-CKD" });
        Assert.True(res.TotalCount >= 2);

        var summary = await svc.SearchSummaryAsync(new RptStatisticHTCStock02SearchFilter { Range_Date = "31-90" });
        Assert.True(summary.TotalCount >= 1);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStock02SearchFilter()));
        Assert.Contains("KMHW6NOTMAP000001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStock02SearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatistic_HTCStock02, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt77_StatisticHTCStock03_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStock03Service(db);

        var res = await svc.SearchAsync(new RptStatisticHTCStock03SearchFilter { DeliveryRangeType = "DlvImmediate" });
        Assert.True(res.TotalCount >= 1);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStock03SearchFilter()));
        Assert.Contains("KMHW6STOCK0000001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStock03SearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatistic_HTCStock03_HQ, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt78_StatisticHTCStockOut01_Detail_Summary_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStockOut01Service(db);

        var res = await svc.SearchAsync(new RptStatisticHTCStockOut01SearchFilter { DealerCodeInput = "VN009" });
        Assert.Equal(2, res.TotalCount);

        var sum = await svc.SearchSummaryAsync(new RptStatisticHTCStockOut01SearchFilter { ModelCode = "BN7I-CKD" });
        Assert.Equal(1, sum.TotalCount);
        Assert.Equal(2, sum.Items[0].Total);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStockOut01SearchFilter()));
        Assert.Contains("LXX-W6-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStockOut01SearchFilter
        {
            CDODeliveryOutDateFrom = DateTime.Today,
            CDODeliveryOutDateTo = DateTime.Today.AddDays(-2)
        }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatistic_HTCStockOut01_InvalidCDODeliveryOutDateFrom, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt79_StatisticHTCStockOut02_PivotDealerModel_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStockOut02Service(db);

        var byDlr = await svc.SearchAsync(new RptStatisticHTCStockOut02SearchFilter { ReportType = "Dealer", LstDealerCode = "VN009" });
        Assert.Equal(1, byDlr.TotalCount);
        Assert.Equal("VN009", byDlr.Items[0].DealerCode);

        var byModel = await svc.SearchAsync(new RptStatisticHTCStockOut02SearchFilter { ReportType = "Model", LstModelCode = "BN7I-CKD" });
        Assert.Equal(1, byModel.TotalCount);
        Assert.Equal("BN7I-CKD", byModel.Items[0].CCModelCode);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStockOut02SearchFilter { ReportType = "Dealer" }));
        Assert.Contains("VN009", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStockOut02SearchFilter { ReportType = "INVALID" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatistic_HTCStockOut02X_InvalidGroupByList, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt80_StatisticHTCStockOutOnWay_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticHTCStockOutOnWayService(db);

        var res = await svc.SearchAsync(new RptStatisticHTCStockOutOnWaySearchFilter { TransporterCode = "VT-HOANGHA" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W6-ONWAY", res.Items[0].CARID);
        Assert.Equal("YCVT-W6-01", res.Items[0].TRANSPORTREQNO);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticHTCStockOutOnWaySearchFilter()));
        Assert.Contains("CAR-W6-ONWAY", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticHTCStockOutOnWaySearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatistic_HTCStockOutOnWay_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt81_StatisticPIInStock_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStatisticPIInStockService(db);

        var res = await svc.SearchAsync(new RptStatisticPIInStockSearchFilter { DateTo = DateTime.Today });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("WO-W6-01", res.Items[0].WWOWORKORDERNO);
        Assert.Equal(5, res.Items[0].SOLUONGPI);
        Assert.Equal(3, res.Items[0].SOLUONGDATOICANG);
        Assert.Equal(2, res.Items[0].SOLUONGTONPI);

        var dtl = await svc.SearchDetailAsync(new RptStatisticPIInStockSearchFilter { DateTo = DateTime.Today });
        Assert.True(dtl.TotalCount >= 4);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStatisticPIInStockSearchFilter { DateTo = DateTime.Today }));
        Assert.Contains("WO-W6-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStatisticPIInStockSearchFilter { DateTo = null }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStatisticPIInStock_Search_DateToNullOrEmpty, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt82_StockAndSalesDealer_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStockAndSalesDealerService(db);

        var res = await svc.SearchAsync(new RptStockAndSalesDealerSearchFilter { DealerCode = "VN009", QtyMonth = 0 });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("VN009", res.Items[0].DEALERCODE);
        Assert.True(res.Items[0].QTYTONKHO >= 2);
        Assert.Equal(1m, res.Items[0].QTYSALETOTAL);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStockAndSalesDealerSearchFilter()));
        Assert.Contains("VN009", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStockAndSalesDealerSearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.Rpt_StockAndSalesDealer_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt83_StockInHTC_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptStockInHTCService(db);

        var res = await svc.SearchAsync(new RptStockInHTCSearchFilter { ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].TOTAL); // chỉ CAR-W6-INHTC chưa có DeliveryOutDate

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptStockInHTCSearchFilter()));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptStockInHTCSearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptStockInHTC_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt84_TheoDoiKiemTraDatHang_Spec_Plan_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptTheoDoiKiemTraDatHangService(db);
        var year = DateTime.Today.Year.ToString();

        var res = await svc.SearchAsync(new RptTheoDoiKiemTraDatHangSearchFilter { YearPlan = year, DealerCodeInput = "VN009" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(3, res.Items[0].OrdN3);
        Assert.Equal(4, res.Items[0].EstN3);

        var plan = await svc.SearchPlanAsync(new RptTheoDoiKiemTraDatHangSearchFilter { YearPlan = year, DealerCodeInput = "VN009" });
        Assert.Equal(1, plan.Count);
        Assert.Equal(3, plan[0].Ord_QtyM3);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptTheoDoiKiemTraDatHangSearchFilter { YearPlan = year }));
        Assert.Contains("BN7I-STD-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptTheoDoiKiemTraDatHangSearchFilter { YearPlan = "BADYEAR" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.Rpt_TheoDoiKiemTraDatHang_InvalidYearPlan, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt85_TongHopXeDaiLy_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptTongHopXeDaiLyService(db);

        var res = await svc.SearchAsync(new RptTongHopXeDaiLySearchFilter { DealerCodeInput = "VN009" });
        Assert.True(res.TotalCount >= 2);

        var dtl = await svc.SearchDetailAsync(new RptTongHopXeDaiLySearchFilter { DealerCodeInput = "VN009" });
        Assert.True(dtl.TotalCount >= 3);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptTongHopXeDaiLySearchFilter()));
        Assert.Contains("VN009", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptTongHopXeDaiLySearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.Rpt_SummaryCarAtDealer_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt86_TonHoSoNganHang_Master_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptTonHoSoNganHangService(db);

        var res = await svc.SearchAsync(new RptTonHoSoNganHangSearchFilter { MortageBankCode = "VCB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].SLTuoiHoSo);
        Assert.Equal(1, res.Items[0].SLTuoiHoSo_0_90);

        var dtl = await svc.SearchDetailAsync(new RptTonHoSoNganHangSearchFilter { MortageBankCode = "VCB" });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal("KMHW6STOCK0000001", dtl.Items[0].VIN);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptTonHoSoNganHangSearchFilter()));
        Assert.Contains("VCB", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptTonHoSoNganHangSearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.Rpt_TonHoSoNganHang_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt87_UpdSalesManByDelear_LatestSM_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptUpdSalesManByDelearService(db);

        var res = await svc.SearchAsync(new RptUpdSalesManByDelearSearchFilter { DealerCode = "VN009" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("SM-W6-02", res.Items[0].SMCode);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptUpdSalesManByDelearSearchFilter()));
        Assert.Contains("SM-W6-02", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptUpdSalesManByDelearSearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.Rpt_UpdSalesManByDealer_HQ, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt88_WOOrderAndSchedule01_Totals_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptWOOrderAndSchedule01Service(db);

        var res = await svc.SearchAsync(new RptWOOrderAndSchedule01SearchFilter
        {
            IsSpecCode = "1",
            IsColorCode = "1",
            CheckC0 = "1",
            CheckC1 = "1",
            CheckC100 = "1",
            CheckChuaXN = "1",
            CheckXeTonKho = "1",
            CheckXeOCang = "1",
            CheckXeDangShip = "1",
            CheckXeSXXong = "1",
            CheckXeCoLSX = "1"
        });
        Assert.True(res.TotalCount >= 1);
        Assert.True(res.Items[0].TOTAL1 >= 3);
        Assert.True(res.Items[0].TOTAL2 >= 2);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptWOOrderAndSchedule01SearchFilter { IsSpecCode = "1" }));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptWOOrderAndSchedule01SearchFilter { FlagDataWH = "BAD" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.RptWO_OrderAndSchedule_01, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt89_XuatHoSo_Master_Detail_Export_Guard_And_TenantIsolation()
    {
        var (conn, db, tenant) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptXuatHoSoService(db);

        var res = await svc.SearchAsync(new RptXuatHoSoSearchFilter
        {
            TDate_From = DateTime.Today.AddDays(-5),
            TDate_To = DateTime.Today
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("1", res.Items[0].TypeReport);
        Assert.Equal(1, res.Items[0].SoLuong);

        var dtl = await svc.SearchDetailAsync(new RptXuatHoSoSearchFilter
        {
            TDate_From = DateTime.Today.AddDays(-5),
            TDate_To = DateTime.Today
        });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal("KMHW6INSTK0000001", dtl.Items[0].VIN);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptXuatHoSoSearchFilter
        {
            TDate_From = DateTime.Today.AddDays(-5),
            TDate_To = DateTime.Today
        }));
        Assert.Contains("Giao hồ sơ trực tiếp Đại lý", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptXuatHoSoSearchFilter
        {
            TDate_From = DateTime.Today,
            TDate_To = DateTime.Today.AddDays(-3)
        }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave6Errors.Rpt_XuatHoSo_InvalidDateInput, ex.ErrorCode);

        // Tenant isolation: switch OrgId -> 0 rows visible (HasQueryFilter enforced)
        tenant.OrgId = Guid.NewGuid();
        var emptyRes = await svc.SearchAsync(new RptXuatHoSoSearchFilter
        {
            TDate_From = DateTime.Today.AddDays(-5),
            TDate_To = DateTime.Today
        });
        Assert.Equal(0, emptyRes.TotalCount);
    }

    [Fact]
    public async Task Wave6Polish_EdgeCases_76_77_82_84_85_86_88()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        var today = DateTime.Today;
        var prevMonth = new DateTime(today.Year, today.Month, 1).AddDays(-5);
        var nextMonth = new DateTime(today.Year, today.Month, 1).AddMonths(1).AddDays(2);
        var year = today.Year;

        // #76: CarVin chưa MapVIN, StoreDate != null nhưng CQStartDate == null -> MYDAYS=null, RANGE_DATE=""
        db.CtPackingLists.Add(new CtPackingList { PackingListNo = "PKL-POL-1", CreatedDate = today.AddDays(-20) });
        db.CarVins.Add(new CarVin
        {
            VIN = "KMHPOL76NOCQ00001",
            PackingListNo = "PKL-POL-1",
            ModelCode = "POL-M1",
            SpecCode = "POL-S1",
            StoreDate = today.AddDays(-15),
            CQStartDate = null,
            CQExpectedDate = today.AddDays(1),
            DocumentsStatus = "A",
            CODate = null,
            MortageBankCode = "ACB",
            MortageStartDate = today.AddDays(-5),
            TCGUnitPrice = 300_000_000m
        });

        // #77: Car với CDOD ConfirmStatus='P' (chưa duyệt A/F) -> vẫn nằm tồn kho #77 và không lấy DeliveryOrderNo từ LXX 'P'
        db.CarVins.Add(new CarVin
        {
            VIN = "KMHPOL77PENDING01",
            ModelCode = "POL-M1",
            SpecCode = "POL-S1",
            CQStartDate = today.AddDays(-2)
        });
        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-POL-A",
            SOType = OrdSalesOrderRootConst.SOType.Plan,
            SPCode = "CSC",
            DealerCode = "VN009",
            OrderMonth = $"{year}-01",
            SORStatus = OrdSalesOrderRootConst.Status.Approved,
            Details =
            [
                new OrdSalesOrderRootDetail
                {
                    SORCode = "SO-POL-A",
                    ModelCode = "POL-M1",
                    SpecCode = "POL-S1",
                    ColorCode = "PW6",
                    RequestedQuantity = 2
                }
            ]
        });
        db.CarCars.Add(new CarCar
        {
            CarId = "CAR-POL-77",
            DealerCode = "VN009",
            SOCode = "SO-POL-A",
            ModelCode = "POL-M1",
            SpecCode = "POL-S1",
            ColorCode = "PW6",
            VIN = "KMHPOL77PENDING01",
            FlagMapVIN = "1",
            UnitPriceActual = 500_000_000m,
            DeliveryStatus = CarCarConst.Stage.Null,
            FlagActive = "1"
        });
        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-POL-P",
            DealerCode = "VN009",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Pending,
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-POL-P",
                    CarId = "CAR-POL-77",
                    ConfirmStatus = CarDeliveryOrderConst.Status.Pending,
                    DeliveryOutDate = today.AddDays(-1),
                    LogLUDateTime = today
                }
            ]
        });

        // #82 & #85:
        // - CAR-POL-BO-OLD: Không VIN, ApprovedDate tháng trước -> BOKhongVINQuaKhu
        // - CAR-POL-BO-FUT: Không VIN, ApprovedDate tháng sau -> BOKhongVINTuongLai
        // - CAR-POL-CANCEL-DEAL: có Deal bán lẻ bị hủy ('C') -> vẫn tính tồn kho
        // - CAR-POL-BUY-IN: mua ngang FlagInitDeal='0' đã nhập kho ĐL (DeliveryDate <= today) -> chuyển sang VN068 BUYDEALER
        // - CAR-POL-BUY-WAIT: mua ngang FlagInitDeal='0' chưa nhập kho ĐL (DeliveryDate == null) -> KHÔNG phải BUYDEALER
        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-POL-BO-OLD",
                DealerCode = "VN009",
                SOCode = "SO-POL-A",
                ModelCode = "POL-M1",
                SpecCode = "POL-S1",
                ColorCode = "PW6",
                DeliveryStatus = CarCarConst.Stage.Pending,
                ApprovedDate = prevMonth,
                CreatedDate = prevMonth,
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-POL-BO-FUT",
                DealerCode = "VN009",
                SOCode = "SO-POL-A",
                ModelCode = "POL-M1",
                SpecCode = "POL-S1",
                ColorCode = "PW6",
                DeliveryStatus = CarCarConst.Stage.Pending,
                ApprovedDate = nextMonth,
                CreatedDate = nextMonth,
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-POL-CANCEL-DEAL",
                DealerCode = "VN009",
                SOCode = "SO-POL-A",
                ModelCode = "POL-M1",
                SpecCode = "POL-S1",
                ColorCode = "PW6",
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-POL-BUY-IN",
                DealerCode = "VN009",
                SOCode = "SO-POL-A",
                ModelCode = "POL-M1",
                SpecCode = "POL-S1",
                ColorCode = "PW6",
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagActive = "1"
            },
            new CarCar
            {
                CarId = "CAR-POL-BUY-WAIT",
                DealerCode = "VN009",
                SOCode = "SO-POL-A",
                ModelCode = "POL-M1",
                SpecCode = "POL-S1",
                ColorCode = "PW6",
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagActive = "1"
            },
            // #88: Car không có SO hợp lệ (SOCode null) -> không lọt SOApprove & filter SOType
            new CarCar
            {
                CarId = "CAR-POL-NOSO",
                DealerCode = "VN009",
                SOCode = null,
                ModelCode = "POL-NOSO",
                SpecCode = "POL-SNOSO",
                ColorCode = "PW6",
                UnitPriceActual = 400_000_000m,
                FlagActive = "1"
            }
        );

        db.DlsDeals.AddRange(
            new DlsDeal
            {
                DealNo = "DEAL-POL-CANCEL",
                DealerCode = "VN009",
                DealerCodeBuyer = "",
                DealDate = prevMonth,
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = "DEAL-POL-CANCEL",
                        CarId = "CAR-POL-CANCEL-DEAL",
                        CtrCarId = "CTR-C1",
                        DeliveryDate = prevMonth,
                        DeliveryStatus = DlsDealConst.DeliveryStatus.Cancel
                    }
                ]
            },
            new DlsDeal
            {
                DealNo = "DEAL-POL-BUY-IN",
                DealerCode = "VN009",
                DealerCodeBuyer = "VN068",
                FlagInitDeal = "0",
                DealDate = today.AddDays(-2),
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = "DEAL-POL-BUY-IN",
                        CarId = "CAR-POL-BUY-IN",
                        CtrCarId = "CTR-B1",
                        DeliveryDate = today.AddDays(-1),
                        DeliveryStatus = DlsDealConst.DeliveryStatus.Approved
                    }
                ]
            },
            new DlsDeal
            {
                DealNo = "DEAL-POL-BUY-WAIT",
                DealerCode = "VN009",
                DealerCodeBuyer = "VN079",
                FlagInitDeal = "0",
                DealDate = today.AddDays(-1),
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = "DEAL-POL-BUY-WAIT",
                        CarId = "CAR-POL-BUY-WAIT",
                        CtrCarId = "CTR-B2",
                        DeliveryDate = null,
                        DeliveryStatus = DlsDealConst.DeliveryStatus.Pending
                    }
                ]
            }
        );

        // #84: T12 năm trước -> QtyEOrdN1_Old = 4, SO T1 = 2 -> DBKtraDH_KHDH_SpecN1 = "50.0%"
        db.PlanEstimateOrders.Add(new PlanEstimateOrder
        {
            PLEOrdNo = "EO-POL-DEC",
            DealerCode = "VN009",
            MonthEstimate = $"{year - 1}-12",
            PLEOrdStatus = PlanEstimateOrderConst.Status.Approved2,
            Details =
            [
                new PlanEstimateOrderDtl
                {
                    PLEOrdNo = "EO-POL-DEC",
                    ModelCode = "POL-M1",
                    SpecCode = "POL-S1",
                    MCS_SpecDescription = "Spec 1",
                    QtyEOrdN1 = 4
                }
            ]
        });

        db.SaveChanges();

        // Assert #76
        var r76 = await new RptStatisticHTCStock02Service(db).SearchAsync(new RptStatisticHTCStock02SearchFilter { ModelCode = "POL-M1" });
        var vin76 = Assert.Single(r76.Items, x => x.VIN == "KMHPOL76NOCQ00001");
        Assert.Null(vin76.MYDAYS);
        Assert.Equal("", vin76.RANGE_DATE);

        // Assert #77
        var r77 = await new RptStatisticHTCStock03Service(db).SearchAsync(new RptStatisticHTCStock03SearchFilter());
        var vin77 = Assert.Single(r77.Items, x => x.VIN == "KMHPOL77PENDING01");
        Assert.Null(vin77.DELIVERYORDERNO);

        // Assert #82
        var svc82 = new RptStockAndSalesDealerService(db);
        var r82Old = await svc82.SearchAsync(new RptStockAndSalesDealerSearchFilter { DealerCode = "VN009", Status = "BOKhongVINQuaKhu" });
        Assert.Equal(1, Assert.Single(r82Old.Items).QTYTONKHO);
        var r82Fut = await svc82.SearchAsync(new RptStockAndSalesDealerSearchFilter { DealerCode = "VN009", Status = "BOKhongVINTuongLai" });
        Assert.Equal(1, Assert.Single(r82Fut.Items).QTYTONKHO);
        var r82Cancel = await svc82.SearchAsync(new RptStockAndSalesDealerSearchFilter { DealerCode = "VN009", Status = "BOChuaXuatKho" });
        Assert.Equal(2, Assert.Single(r82Cancel.Items).QTYTONKHO); // CAR-POL-CANCEL-DEAL + CAR-POL-BUY-WAIT
        var r82Buy = await svc82.SearchAsync(new RptStockAndSalesDealerSearchFilter { DealerCode = "VN068", Status = "BUYDEALER" });
        Assert.Equal(1, Assert.Single(r82Buy.Items).QTYTONKHO);
        var r82BuyWait = await svc82.SearchAsync(new RptStockAndSalesDealerSearchFilter { DealerCode = "VN079", Status = "BUYDEALER" });
        Assert.Equal(0, r82BuyWait.TotalCount);

        // Assert #84
        var r84 = await new RptTheoDoiKiemTraDatHangService(db).SearchAsync(new RptTheoDoiKiemTraDatHangSearchFilter { YearPlan = year.ToString(), DealerCodeInput = "VN009" });
        var row84 = Assert.Single(r84.Items, x => x.SpecCode == "POL-S1");
        Assert.Equal(4, row84.QtyEOrdN1_Old);
        Assert.Equal(2, row84.OrdN1);
        Assert.Equal("50.0%", row84.DBKtraDH_KHDH_SpecN1);

        // Assert #85
        var svc85 = new RptTongHopXeDaiLyService(db);
        var r85Buy = await svc85.SearchAsync(new RptTongHopXeDaiLySearchFilter { StatusChung = "BUYDEALER" });
        var buyRow = Assert.Single(r85Buy.Items);
        Assert.Equal("VN068", buyRow.CCDEALERCODE);
        Assert.Equal(1, buyRow.QTY);

        // Assert #86
        var svc86 = new RptTonHoSoNganHangService(db);
        var r86Sum = await svc86.SearchAsync(new RptTonHoSoNganHangSearchFilter { MortageBankCode = "ACB" });
        var sum86 = Assert.Single(r86Sum.Items);
        Assert.Equal(0, sum86.SLTuoiHoSo_0_90);
        Assert.Equal(0, sum86.SLTuoiHoSo);
        var r86Dtl = await svc86.SearchDetailAsync(new RptTonHoSoNganHangSearchFilter { MortageBankCode = "ACB" });
        Assert.Null(Assert.Single(r86Dtl.Items).TuoiHoSo);

        // Assert #88
        var r88 = await new RptWOOrderAndSchedule01Service(db).SearchAsync(new RptWOOrderAndSchedule01SearchFilter { CheckC0 = "1", IsSpecCode = "1" });
        Assert.DoesNotContain(r88.Items, x => x.MCS_SPECCODE == "POL-SNOSO");
    }
}
