using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho MiniDMS Turbo-B Wave 1 (14 Báo cáo Rpt* đầu tiên theo alphabet).
/// Phủ dương + âm (fromDate > toDate 400, lọc Dealer/Model/VIN, Export CSV, multi-tenant HasQueryFilter).
/// </summary>
public class TurboBWave1ReportTests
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
        db.CarVins.AddRange(
            new CarVin
            {
                VIN = "KMHRPT00000000001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "ENG-RPT-01",
                CQNo = "CQ-01",
                CONo = "CO-01",
                ProductionMonth = "2026-11",
                ProductionYearActual = "2026",
                DocumentsStatus = "F",
                StoreDate = today.AddDays(-15),
                StorageCodeCurrent = "KHO-NB"
            },
            new CarVin
            {
                VIN = "KMHRPT00000000002",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ActualSpec = "NX4E-PRE-01",
                ColorCode = "R4G",
                EngineNo = "ENG-RPT-02",
                ProductionMonth = "2026-11",
                ProductionYearActual = "2026",
                DocumentsStatus = "P",
                StoreDate = today.AddDays(-10),
                StorageCodeCurrent = "KHO-MN"
            });

        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-RPT-001",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaCode = "MB",
            AreaName = "Miền Bắc",
            HTCStaffInCharge = "Nguyễn Văn A",
            OrderMonth = today.ToString("yyyy-MM"),
            ApprDTime = today.AddDays(-12),
            Details =
            [
                new OrdSalesOrderRootDetail
                {
                    SORCode = "SO-RPT-001",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "R4G",
                    RequestedQuantity = 2
                }
            ]
        });

        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-RPT-01",
                DealerCode = "DL01",
                SOCode = "SO-RPT-001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                VIN = "KMHRPT00000000001",
                FlagMapVIN = CarVinConst.Flag.Active,
                FlagActive = CarVinConst.Flag.Active,
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Approved,
                DeliveryStatus = CarCarConst.Stage.Approved,
                DutyCompletePercent = 100m,
                TotalCompletedDate = today.AddDays(-2),
                ApprovedDate = today.AddDays(-12),
                DepositDutyEndDate = today.AddDays(-5),
                OrderMonth = today.ToString("yyyy-MM"),
                CreatedDate = today.AddDays(-14)
            },
            new CarCar
            {
                CarId = "CAR-RPT-02",
                DealerCode = "DL02",
                SOCode = "SO-RPT-001",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                SpecDescription = "Tucson 2.0",
                ColorCode = "R4G",
                VIN = "KMHRPT00000000002",
                FlagMapVIN = CarVinConst.Flag.Active,
                FlagActive = CarVinConst.Flag.Active,
                UnitPriceInit = 850_000_000m,
                UnitPriceActual = 850_000_000m,
                PaymentStatus = CarCarConst.Stage.Pending,
                DeliveryStatus = CarCarConst.Stage.Pending,
                DutyCompletePercent = 30m,
                FlagPmtDelayDone = "1",
                TTCStatus = "0",
                ApprovedDate = today.AddDays(-8),
                DepositDutyEndDate = today.AddDays(-3),
                OrderMonth = today.ToString("yyyy-MM"),
                CreatedDate = today.AddDays(-8)
            });

        db.StoDlvMinutes.Add(new StoDlvMinutes
        {
            DlvMnNo = "BBGN-RPT-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            VIN = "KMHRPT00000000001",
            CarId = "CAR-RPT-01",
            RefOrdNo = "CDO-RPT-01",
            TranspReqNo = "YCVT-RPT-01",
            TransporterCode = "DVVT-01",
            PlateNo = "29H-12345",
            DriverId = "TX01",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            SpecDescription = "Accent 1.5 AT",
            ColorCode = "PW6",
            GPSDvNo = "GPS-001",
            GPSDvAddress = "Giải Phóng, Hà Nội",
            GPSDvResponse = "OK",
            TProvinceCode = "HN",
            ProvinceNameTo = "Hà Nội",
            TDistrictCode = "HM",
            DistrictNameTo = "Hoàng Mai",
            DlvStartDate = today.AddDays(-5),
            DlvEndDate = today.AddDays(-3),
            FDlvMnStatus = StoDlvMinutesConst.Status.Approved,
            TDlvMnStatus = StoDlvMinutesConst.Status.Approved
        });

        db.MngDeviceCars.Add(new MngDeviceCar
        {
            VIN = "KMHRPT00000000001",
            DeviceTypeCode = "GPS",
            SpecCode = "BN7I-STD-01",
            ModelCode = "BN7I-CKD",
            SpecDescription = "Accent 1.5 AT",
            ColorCode = "PW6",
            ColorName = "Trắng",
            InputInvoiceDate = today.AddDays(-2)
        });

        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-RPT-01",
            DealerCode = "DL02",
            md_DealerName = "Hyundai Đông Đô",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved,
            CreatedDate = today.AddDays(-10),
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-RPT-01",
                    CarId = "CAR-RPT-02",
                    DeliveryVIN = "KMHRPT00000000002",
                    ModelCode = "NX4E-CKD",
                    SpecCode = "NX4E-PRE-01",
                    SpecDescription = "Tucson 2.0",
                    ColorCode = "R4G",
                    StorageCode = "KHO-MN",
                    UnitPriceActual = 850_000_000m,
                    DeliveryStartDate = today.AddDays(-9),
                    DeliveryOutDate = today.AddDays(-8),
                    DeliveryExpectedDate = today.AddDays(-6)
                }
            ]
        });

        db.PmtGuarantees.AddRange(
            new PmtGuarantee
            {
                GuaranteeNo = "BL-RPT-01",
                BankGuaranteeNo = "VCB-BL-01",
                DealerCode = "DL02",
                BankCode = "VCB",
                BankName = "Vietcombank",
                GuaranteeStatus = CarCarConst.Stage.Approved,
                DateOpen = today.AddDays(-20),
                DateExpired = today.AddDays(-2),
                DateEnd = today.AddDays(-2),
                TotalAmount = 500_000_000m,
                Details =
                [
                    new PmtGuaranteeDetail
                    {
                        GuaranteeNo = "BL-RPT-01",
                        CarId = "CAR-RPT-02",
                        VIN = "KMHRPT00000000002",
                        UnitPriceActual = 850_000_000m,
                        GuaranteeValue = 500_000_000m,
                        GuaranteePercent = 58.82m,
                        GuaranteeDetailStatus = CarCarConst.Stage.Approved,
                        PMPDAmount_SumForGuarantee = 100_000_000m,
                        PMPDGuaranteeRemain = 400_000_000m,
                        DateStart = today.AddDays(-20),
                        DateEnd = today.AddDays(-2),
                        DateExpired = today.AddDays(-2)
                    }
                ]
            },
            new PmtGuarantee
            {
                GuaranteeNo = "BL-RPT-02",
                BankGuaranteeNo = "VCB-BL-02",
                DealerCode = "DL01",
                BankCode = "VCB",
                BankName = "Vietcombank",
                GuaranteeStatus = CarCarConst.Stage.Approved,
                DateOpen = today.AddDays(-20),
                DateExpired = today.AddDays(-3),
                DateEnd = today.AddDays(-3),
                TotalAmount = 500_000_000m,
                Details =
                [
                    new PmtGuaranteeDetail
                    {
                        GuaranteeNo = "BL-RPT-02",
                        CarId = "CAR-RPT-01",
                        VIN = "KMHRPT00000000001",
                        UnitPriceActual = 500_000_000m,
                        GuaranteeValue = 500_000_000m,
                        GuaranteePercent = 100m,
                        GuaranteeDetailStatus = CarCarConst.Stage.Approved,
                        PMPDAmount_SumForGuarantee = 500_000_000m,
                        PMPDGuaranteeRemain = 0m,
                        DateStart = today.AddDays(-20),
                        DateEnd = today.AddDays(-3),
                        DateExpired = today.AddDays(-3)
                    }
                ]
            });

        db.PmtPayments.Add(new PmtPayment
        {
            PaymentNo = "TT-RPT-01",
            DealerCode = "DL01",
            PaymentStatus = CarCarConst.Stage.Approved,
            PaymentEndDate = today.AddDays(-2),
            PaymentType_TTCORTTBL = "TTC",
            TotalAmount = 500_000_000m,
            PaymentValue = 500_000_000m,
            Details =
            [
                new PmtPaymentDetail
                {
                    PaymentNo = "TT-RPT-01",
                    CarId = "CAR-RPT-01",
                    VIN = "KMHRPT00000000001",
                    Amount = 500_000_000m,
                    UnitPriceActual = 500_000_000m
                }
            ]
        });

        db.CarInvoiceLists.Add(new CarInvoiceList
        {
            InvoiceListCode = "INVLIST-01",
            Details =
            [
                new CarInvoiceListDetail
                {
                    InvoiceListCode = "INVLIST-01",
                    CarId = "CAR-RPT-01",
                    VIN = "KMHRPT00000000001",
                    InvoiceNo = "HD-0001",
                    InvoiceDate = today.AddDays(-2),
                    InvoiceDealerCode = "DL01"
                }
            ]
        });

        db.DlsDeals.Add(new DlsDeal
        {
            DealNo = "DEAL-RPT-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            CustomerCodeBuyer = "CTM-01",
            BuyerName = "Trần Văn B",
            DealDate = today.AddDays(-3),
            LogLUDateTime = today.AddDays(-1),
            LogLUBy = "sales1",
            Details =
            [
                new DlsDealDetail
                {
                    DealNo = "DEAL-RPT-01",
                    CarId = "CAR-RPT-01",
                    VIN = "KMHRPT00000000001",
                    PlateNo = "30A-99999",
                    DeliveryDate = today,
                    DeliveryStatus = DlsDealConst.DeliveryStatus.Approved
                }
            ]
        });

        db.DlsDealerCustomers.Add(new DlsDealerCustomer
        {
            CustomerCode = "CTM-01",
            DealerCode = "DL01",
            FullName = "Trần Văn B",
            Address = "Hà Nội",
            PhoneNo = "0909111222",
            ProvinceCode = "HN",
            DistrictCode = "HM",
            CustomerBaseCode = "WALKIN",
            IDCardNo = "001099001122",
            LogLUDateTime = today.AddDays(-1),
            LogLUBy = "sales1"
        });

        db.BplBusinessPlans.Add(new BplBusinessPlan
        {
            BusinessPlanCode = "BPL-2026-DL01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            YearPlan = "2026",
            BusinessPlanStatus = "A",
            Version = "1",
            TimesPlan = 1,
            AreaNameDealer = "Miền Bắc",
            HTCStaffInCharge = "Nguyễn Văn A",
            CreatedDTime = today.AddDays(-5),
            Details =
            [
                new BplBusinessPlanDtl
                {
                    BusinessPlanCode = "BPL-2026-DL01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    YearPlan = "2026",
                    Rtl_QtyM1 = 15,
                    Ord_QtyM1 = 20,
                    BO_QtyM1 = 8
                }
            ]
        });

        db.DlrContracts.Add(new DlrContract
        {
            DlrContractNo = "HDLR-RPT-01",
            DealerCode = "DL01",
            AreaNameDealer = "Miền Bắc",
            FullName = "Trần Văn B",
            Address = "Hà Nội",
            BankCode = "VCB",
            BankName = "Vietcombank",
            SalesTypeNameVN = "Bán lẻ thông thường",
            DlrCtrStatus = DlrContractConst.Status.Approved,
            ApproveDTime = today.AddDays(-4),
            CreatedDate = today.AddDays(-4),
            Details =
            [
                new DlrContractDtl
                {
                    DlrContractNo = "HDLR-RPT-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    Qty = 5,
                    QtyDelivery = 2,
                    QtyCancel = 1,
                    UnitPrice = 500_000_000m,
                    TotalPrice = 2_500_000_000m
                }
            ]
        });

        db.DlrContractCancels.Add(new DlrContractCancel
        {
            ContractCNo = "HDH-RPT-01",
            DealerCode = "DL01",
            ContractCancelStatus = DlrContractCancelConst.Status.Approved,
            CreatedDate = today.AddDays(-3),
            Details =
            [
                new DlrContractCancelDtl
                {
                    ContractCNo = "HDH-RPT-01",
                    DlrContractNo = "HDLR-RPT-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "PW6",
                    Qty = 1
                }
            ]
        });

        db.SaveChanges();
    }

    [Fact]
    public async Task Rpt01_AddressDeliveryGps_Search_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptAddressDeliveryActualAndPlanForGPSService(db);

        var res = await svc.SearchAsync(new RptAddressDeliveryActualAndPlanForGPSSearchFilter { VIN = "00001", DealerCodeInput = "DL01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("BBGN-RPT-01", res.Items[0].DlvMnNo);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptAddressDeliveryActualAndPlanForGPSSearchFilter()));
        Assert.Contains("DlvMnNo,TranspReqNo,GPSDvNo", csv);
        Assert.Contains("BBGN-RPT-01", csv);

        var warn = await svc.SearchWarningDealRetailAsync(new RptWarningDealRetailForGPSSearchFilter { VIN = "00001" });
        Assert.Equal(1, warn.TotalCount);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptAddressDeliveryActualAndPlanForGPSSearchFilter
        { DlvEndDateFrom = DateTime.Today, DlvEndDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptAddressDelivery_InvalidTo, ex.ErrorCode);

        var exExp = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptAddressDeliveryActualAndPlanForGPSSearchFilter
        { DlvEndDateFrom = DateTime.Today, DlvEndDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, exExp.StatusCode);
    }

    [Fact]
    public async Task Rpt02_BaoCaoMoi_Search_Filter_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptBaoCaoMoiService(db);

        var res = await svc.SearchAsync(new RptBaoCaoMoiSearchFilter { DealerCode = "DL02", ModelCode = "NX4E-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-RPT-02", res.Items[0].CARID);
        Assert.Equal("BOChuaXuatKho", res.Items[0].STATUSCHUNG);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptBaoCaoMoiSearchFilter()));
        Assert.DoesNotContain("CAR-RPT-01", csv); // đã bán lẻ -> loại
        Assert.Contains("CAR-RPT-02", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptBaoCaoMoiSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-2) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptBaoCaoMoi_InvalidTo, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt03_BaoCaoXeThieuBBBG_Search_Detail_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptBaoCaoXeThieuBBBGService(db);

        var res = await svc.SearchAsync(new RptBaoCaoXeThieuBBBGSearchFilter { DealerCode = "DL02" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].TONGSOVIN);

        var dtl = await svc.SearchDetailAsync(new RptBaoCaoXeThieuBBBGSearchFilter { VIN = "00002" });
        Assert.Equal(1, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptBaoCaoXeThieuBBBGSearchFilter()));
        Assert.Contains("DL02", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptBaoCaoXeThieuBBBGSearchFilter
        { ReportFrom = DateTime.Today, ReportTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Rpt04_BCSupportDealerSales_Deal_Customer_Export_And_Guards()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptBCSupportDealerSalesService(db);

        var dealRes = await svc.SearchAsync(new RptBCSupportDealerSalesSearchFilter { DealNo = "DEAL-RPT", indexCmbSupportType = 0 });
        Assert.Equal(1, dealRes.Deals.TotalCount);

        var custRes = await svc.SearchAsync(new RptBCSupportDealerSalesSearchFilter { CtmCode = "CTM-01", indexCmbSupportType = 7 });
        Assert.Equal(1, custRes.Customers.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptBCSupportDealerSalesSearchFilter { indexCmbSupportType = 7 }));
        Assert.Contains("CTM-01", csv);

        var exBadType = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptBCSupportDealerSalesSearchFilter { indexCmbSupportType = 9 }));
        Assert.Equal(400, exBadType.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptBCSupportDealerSales_InvalidSupportType, exBadType.ErrorCode);

        var exBadDate = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptBCSupportDealerSalesSearchFilter
        { DateUpdFrom = DateTime.Today, DateUpdTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, exBadDate.StatusCode);
    }

    [Fact]
    public async Task Rpt05_BLDenHanThanhToan_Mode0_Mode1_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptBLDenHanThanhToanService(db);

        var m0 = await svc.SearchAsync(new RptBLDenHanThanhToanSearchFilter { ReportType = 0, BankCode = "VCB" });
        Assert.Equal(1, m0.TotalCount);
        Assert.Equal(400_000_000m, m0.Items[0].GuaranteeValueNoPayment);

        var m1 = await svc.SearchAsync(new RptBLDenHanThanhToanSearchFilter { ReportType = 1, DealerCode = "DL01" });
        Assert.Equal(1, m1.TotalCount);
        Assert.Equal(500_000_000m, m1.Items[0].SumAmountTotal_TTC);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptBLDenHanThanhToanSearchFilter()));
        Assert.Contains("BL-RPT-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptBLDenHanThanhToanSearchFilter
        { TDate_From = DateTime.Today, TDate_To = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptBLDenHanThanhToan_InvalidDate, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt06_BusinessPlanSummary_Search_Filter_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptBusinessPlanSummaryService(db);

        var res = await svc.SearchAsync(new RptBusinessPlanSummarySearchFilter { DealerCodeInput = "DL01", YearPlan = "2026", BusinessPlanStatus = "A" });
        Assert.Equal(3, res.TotalCount); // 1 RETAIL + 1 ORDER + 1 BO for M1

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptBusinessPlanSummarySearchFilter { ModelCode = "BN7I-CKD", YearPlan = "2026", BusinessPlanStatus = "A" }));
        Assert.Contains("RETAIL", csv);
        Assert.Contains("ORDER", csv);
        Assert.Contains("BO", csv);

        var exStatus = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptBusinessPlanSummarySearchFilter { YearPlan = "2026" }));
        Assert.Equal(400, exStatus.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptBusinessPlanSummary_InvalidStatus, exStatus.ErrorCode);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptBusinessPlanSummarySearchFilter
        { YearPlan = "2026", BusinessPlanStatus = "A", CreatedFrom = DateTime.Today, CreatedTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Rpt07_CarAllocationByArea_Search_Export_And_EmptyMonthGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptCarAllocationByAreaService(db);
        var ym = DateTime.Today.ToString("yyyy-MM");

        var res = await svc.SearchAsync(new RptCarAllocationByAreaSearchFilter { ReportMonth = ym, ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].SLMAPVIN);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptCarAllocationByAreaSearchFilter { ReportMonth = ym }));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptCarAllocationByAreaSearchFilter { ReportMonth = "" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptCarAllocationByArea_ReportMonthNull, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt08_CarColorChangeHistory_Search_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptCarColorChangeHistoryService(db);

        var res = await svc.SearchAsync(new RptCarColorChangeHistorySearchFilter { CarID = "CAR-RPT-01", SOCode = "SO-RPT" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("PW6", res.Items[0].NEWCOLORCODE);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptCarColorChangeHistorySearchFilter()));
        Assert.Contains("CAR-RPT-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptCarColorChangeHistorySearchFilter
        { ChangeDateFrom = DateTime.Today, ChangeDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Rpt09_CarDeliveryOrderExpect_Search_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptCarDeliveryOrderExpectService(db);

        var res = await svc.SearchAsync(new RptCarDeliveryOrderExpectSearchFilter { DealerCode = "DL02", FlagTTCoc = "0" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-RPT-02", res.Items[0].CARID);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptCarDeliveryOrderExpectSearchFilter { VIN = "00002" }));
        Assert.Contains("CAR-RPT-02", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptCarDeliveryOrderExpectSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Rpt10_CarDeliveryOutButNotDutyComplete_Spec_Dealer_Export_And_Guards()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptCarDeliveryOutButNotDutyCompleteService(db);

        var bySpec = await svc.SearchAsync(new RptCarDeliveryOutButNotDutyCompleteSearchFilter { ReportType = "Spec" });
        Assert.Equal(1, bySpec.TotalCount);
        Assert.Equal("NX4E-PRE-01", bySpec.Items[0].SPECCODE);

        var byDealer = await svc.SearchAsync(new RptCarDeliveryOutButNotDutyCompleteSearchFilter { ReportType = "Dealer" });
        Assert.Equal(1, byDealer.TotalCount);
        Assert.Equal("DL02", byDealer.Items[0].DEALERCODE);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptCarDeliveryOutButNotDutyCompleteSearchFilter()));
        Assert.Contains("CAR-RPT-02", csv);

        var exType = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptCarDeliveryOutButNotDutyCompleteSearchFilter { ReportType = "Bad" }));
        Assert.Equal(400, exType.StatusCode);

        var exDate = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptCarDeliveryOutButNotDutyCompleteSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, exDate.StatusCode);
    }

    [Fact]
    public async Task Rpt11_CompletedCarMonthly_Search_Perform_Export_And_EmptyGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptCompletedCarMonthlyService(db);
        var ym = DateTime.Today.ToString("yyyy-MM");

        var res = await svc.SearchAsync(new RptCompletedCarMonthlySearchFilter { PeriodMonth = ym, DealerCode = "DL01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-RPT-01", res.Items[0].CarId);

        var cnt = await svc.PerformMonthlySnapshotAsync(ym);
        Assert.Equal(1, cnt);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptCompletedCarMonthlySearchFilter { DealerCode = "DL01" }));
        Assert.Contains("CAR-RPT-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptCompletedCarMonthlySearchFilter()));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptCompletedCarMonthly_InputEmpty, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt12_DebitReport02New_Search_Full_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDebitReport02NewService(db);

        var res = await svc.SearchAsync(new RptDebitReport02NewSearchFilter { Dealer = "DL01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].RIT_QUANTITY);

        var full = await svc.GetFullExportDataAsync(new RptDebitReport02NewSearchFilter());
        Assert.Equal(2, full.Summary.Count);
        Assert.Single(full.Invoices);
        Assert.Single(full.Deliveries);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDebitReport02NewSearchFilter()));
        Assert.Contains("DL01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDebitReport02NewSearchFilter
        { PaymentDateFrom = DateTime.Today, PaymentDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptDebitReport02New_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt13_DelayguaranteePaymentRealTime_Search_CheckDelay_Export_And_DateGuard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDelayguaranteePaymentRealTimeService(db);

        var res = await svc.SearchAsync(new RptDelayguaranteePaymentRealTimeSearchFilter { DealerCodeInput = "DL02", VIN = "00002" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-RPT-02", res.Items[0].CARID);

        var chk = await svc.CheckDelayAsync("DL02");
        Assert.Single(chk);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDelayguaranteePaymentRealTimeSearchFilter()));
        Assert.Contains("CAR-RPT-02", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDelayguaranteePaymentRealTimeSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task Rpt14_DlrContract_Search_Export_Detail_DateGuard_And_TenantIsolation()
    {
        var (conn, db, tenant) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDlrContractService(db);

        var res = await svc.SearchAsync(new RptDlrContractSearchFilter { DealerCode = "DL01", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(5, res.Items[0].PHATSINHTRONGKY);
        Assert.Equal(2, res.Items[0].GIAOXETRONGKY);
        Assert.Equal(1, res.Items[0].SOLUONGHUY);
        Assert.Equal(2, res.Items[0].TONCUOICHUAGIAO);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptDlrContractSearchFilter()));
        Assert.Contains("HDLR-RPT-01", csv);

        var exCreate = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptDlrContractSearchFilter
        { CreatedDateFrom = DateTime.Today, CreatedDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, exCreate.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptDlrContract_InvalidCreateDate, exCreate.ErrorCode);

        var exDlv = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDlrContractSearchFilter
        { DeliveryDateFrom = DateTime.Today, DeliveryDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, exDlv.StatusCode);
        Assert.Equal(TurboBWave1Errors.RptDlrContract_InvalidDeliveryDate, exDlv.ErrorCode);

        // Tenant isolation: switch OrgId -> 0 rows visible (HasQueryFilter enforced)
        tenant.OrgId = Guid.NewGuid();
        var emptyRes = await svc.SearchAsync(new RptDlrContractSearchFilter());
        Assert.Equal(0, emptyRes.TotalCount);
    }
}
