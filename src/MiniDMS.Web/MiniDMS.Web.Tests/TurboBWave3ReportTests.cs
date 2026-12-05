using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho MiniDMS Turbo-B Wave 3 (15 Báo cáo Rpt* #30..#44 theo alphabet).
/// Phủ dương + âm (fromDate > toDate 400 trên Search/Export CSV), lọc chính xác, và multi-tenant HasQueryFilter.
/// </summary>
public class TurboBWave3ReportTests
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
        var month = today.ToString("yyyy-MM");

        db.CtLcs.Add(new CtLc
        {
            LCNo = "LC-W3-01",
            ContractNo = "HDN-W3-01",
            BankName = "Vietcombank"
        });
        db.CtPackingLists.Add(new CtPackingList
        {
            PackingListNo = "PL-W3-01",
            LCNo = "LC-W3-01",
            ContractNo = "HDN-W3-01",
            PortCode = "HPH",
            ShippingDateStart = today.AddDays(-25),
            ShippingDateEnd = today.AddDays(-18),
            PLStatus = CtPackingListConst.PLStatus.Approved
        });
        db.CtTkhqs.Add(new CtTkhq
        {
            DeclarationNo = "TK-W3-01",
            PortCode = "HPH",
            OpenDate = today.AddDays(-16),
            TaxPaymentDate = today.AddDays(-15)
        });

        db.CarVins.AddRange(
            new CarVin
            {
                VIN = "KMHW3000000000001",
                PackingListNo = "PL-W3-01",
                DeclarationNo = "TK-W3-01",
                WorkOrderNo = "WO-W3-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "ENG-W3-01",
                CQNo = "CQ-W3-01",
                CONo = "CO-W3-01",
                CODate = today.AddDays(-12),
                DocumentsStatus = CarCarConst.Stage.Approved,
                MortageBankCode = "VCB",
                MortageStartDate = today.AddDays(-20),
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-15),
                TypeCB = CarVinConst.TypeCB.ChuaDongThung,
                InvoiceNoFactory = "INVF-W3-01",
                TCGUnitPrice = 520_000_000m
            },
            new CarVin
            {
                VIN = "KMHW3000000000002",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ActualSpec = "NX4E-PRE-01",
                ColorCode = "R4G",
                EngineNo = "ENG-W3-02",
                DocumentsStatus = CarCarConst.Stage.Approved,
                MortageBankCode = "BIDV",
                MortageStartDate = today.AddDays(-5),
                MortageEndDate = today.AddDays(-1),
                StorageCodeCurrent = "KHO-MN",
                StoreDate = today.AddDays(-10)
            });

        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-W3-001",
            SOType = OrdSalesOrderRootConst.SOType.Plan,
            SPCode = "CSC",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaCode = "MB",
            AreaName = "Miền Bắc",
            OrderMonth = month,
            SORStatus = OrdSalesOrderRootConst.Status.Approved,
            ApprDTime = today.AddDays(-30),
            LUDTime = today.AddDays(-30),
            Details =
            [
                new OrdSalesOrderRootDetail
                {
                    SORCode = "SO-W3-001",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    RequestedQuantity = 2,
                    Approved2QuantityTotal = 2
                }
            ]
        });

        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W3-01",
                DealerCode = "DL01",
                SOCode = "SO-W3-001",
                DlrCtrNo = "CTR-W3-01",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                AssemblyStatus = "CKD",
                VIN = "KMHW3000000000001",
                FlagMapVIN = CarVinConst.Flag.Active,
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                DepositDutyEndDate = today.AddDays(-25),
                GrtEndDate = today.AddDays(-20),
                CPTCStatus = "1",
                FlagPmtDelayDone = "0",
                FlagActive = "1",
                FlagEarlyCancel = "0",
                FlagisHTC = "1"
            },
            new CarCar
            {
                CarId = "CAR-W3-02",
                DealerCode = "DL01",
                SOCode = "SO-W3-001",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                SpecDescription = "Tucson Prestige",
                ColorCode = "R4G",
                AssemblyStatus = "CBU",
                VIN = "KMHW3000000000002",
                FlagMapVIN = CarVinConst.Flag.Active,
                UnitPriceInit = 800_000_000m,
                UnitPriceActual = 800_000_000m,
                PaymentStatus = CarCarConst.Stage.Finished,
                DeliveryStatus = CarCarConst.Stage.Approved,
                DepositDutyEndDate = today.AddDays(-25),
                GrtEndDate = today.AddDays(-18),
                FlagActive = "1",
                FlagEarlyCancel = "0",
                FlagisHTC = "1"
            });

        db.MngQuotas.AddRange(
            new MngQuota
            {
                DealerCode = "DL01",
                md_DealerName = "Hyundai Giải Phóng",
                mcm_ModelCode = "BN7I-CKD",
                mcm_ModelName = "Accent",
                SpecCode = "BN7I-STD-01",
                mcs_SpecDescription = "Accent 1.5 AT",
                QtyQuota = 3,
                FlagActive = "1"
            },
            new MngQuota
            {
                DealerCode = "DL01",
                md_DealerName = "Hyundai Giải Phóng",
                mcm_ModelCode = "NX4E-CKD",
                mcm_ModelName = "Tucson",
                SpecCode = "NX4E-PRE-01",
                QtyQuota = 1,
                FlagActive = "1"
            });

        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-W3-01",
            DealerCode = "DL01",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved2,
            ApprovedDate2 = today.AddDays(-22),
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W3-01",
                    CarId = "CAR-W3-01",
                    DeliveryVIN = "KMHW3000000000001",
                    DeliveryOutDate = today.AddDays(-21),
                    ConfirmStatus = CarDeliveryOrderConst.Status.Approved
                }
            ]
        });

        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-W3-01",
            BankGuaranteeNo = "VCB-BL-001",
            DealerCode = "DL01",
            BankCode = "VCB",
            BankCodeMonitor = "VCB-MON",
            DateOpen = today.AddDays(-17),
            GuaranteeStatus = CarCarConst.Stage.Approved,
            ApprovedDate = today.AddDays(-17),
            Details =
            [
                new PmtGuaranteeDetail
                {
                    GuaranteeNo = "BL-W3-01",
                    CarId = "CAR-W3-01",
                    UnitPriceActual = 500_000_000m,
                    GuaranteeValue = 350_000_000m,
                    GuaranteePercent = 70m,
                    DateStart = today.AddDays(-16),
                    DateEnd = today.AddDays(30),
                    DateExpired = today.AddDays(30),
                    GuaranteeDetailStatus = CarCarConst.Stage.Approved
                },
                new PmtGuaranteeDetail
                {
                    GuaranteeNo = "BL-W3-01",
                    CarId = "CAR-W3-02",
                    UnitPriceActual = 800_000_000m,
                    GuaranteeValue = 560_000_000m,
                    GuaranteePercent = 70m,
                    GuaranteeDetailStatus = CarCarConst.Stage.Cancel,
                    CancelDTime = today.AddDays(-10)
                }
            ]
        });

        db.PmtPayments.AddRange(
            new PmtPayment
            {
                PaymentNo = "PMT-W3-01",
                DealerCode = "DL01",
                PaymentStatus = CarCarConst.Stage.Finished,
                PaymentEndDate = today.AddDays(-18),
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W3-01",
                        CarId = "CAR-W3-01",
                        Amount = 150_000_000m,
                        UnitPriceActual = 500_000_000m
                    }
                ]
            },
            new PmtPayment
            {
                PaymentNo = "PMT-W3-02",
                DealerCode = "DL01",
                PaymentStatus = CarCarConst.Stage.Finished,
                PaymentEndDate = today.AddDays(-5),
                Details =
                [
                    new PmtPaymentDetail
                    {
                        PaymentNo = "PMT-W3-02",
                        CarId = "CAR-W3-01",
                        GuaranteeNo = "BL-W3-01",
                        Amount = 150_000_000m,
                        UnitPriceActual = 500_000_000m
                    }
                ]
            });

        db.CarDocReqLists.Add(new CarDocReqList
        {
            DRListCode = "DR-W3-01",
            TypeCRR = CarDocReqListConst.DocReqType.Normal,
            DRListStatus = CarDocReqListConst.Status.Approved2,
            Details =
            [
                new CarDocReqDtl
                {
                    DRListCode = "DR-W3-01",
                    CarId = "CAR-W3-01",
                    VIN = "KMHW3000000000001",
                    DealerCode = "DL01",
                    DRDtlStatus = CarCarConst.Stage.Finished
                }
            ]
        });

        db.DlsDealerCustomers.Add(new DlsDealerCustomer
        {
            CustomerCode = "KH-W3-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            FullName = "Trần Văn Bình",
            Gender = "M",
            Address = "Hà Nội",
            PhoneNo = "0901234567",
            ProvinceCode = "01",
            DistrictCode = "001",
            CustomerBaseCode = "SHOWROOM",
            IDCardNo = "001090000001",
            RangeAgeCode = "25-35",
            CreatedDate = today.AddDays(-3)
        });

        db.DlrDriveTests.Add(new DlrDriveTest
        {
            DriveTestCode = "DT-W3-01",
            CustomerCode = "KH-W3-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            ModelCode = "BN7I-CKD",
            ModelName = "Accent",
            Gender = "0",
            RangeAgeCode = "25-35",
            DrvTestPlateNo = "30A-99999",
            DriverTestGroup = DlrDriveTestConst.DriverTestGroups.Showroom,
            DriverTestStatus = DlrDriveTestConst.Status.Approved,
            DriveDTime = today.AddDays(-2),
            FlagActive = "1"
        });

        db.BplBusinessPlans.Add(new BplBusinessPlan
        {
            BusinessPlanCode = "BPL-W3-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaNameDealer = "MB",
            HTCStaffInCharge = "Nguyễn Văn A",
            YearPlan = today.Year.ToString(),
            BusinessPlanStatus = BplBusinessPlanConst.Status.Approve2,
            TimesPlan = 1,
            Appr2DTime = today.AddDays(-10),
            Details =
            [
                new BplBusinessPlanDtl
                {
                    BusinessPlanCode = "BPL-W3-01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    YearPlan = today.Year.ToString(),
                    Rtl_QtyM1 = 5, Rtl_QtyM2 = 5, Rtl_QtyM3 = 5, Rtl_QtyM4 = 5,
                    Rtl_QtyM5 = 5, Rtl_QtyM6 = 5, Rtl_QtyM7 = 5, Rtl_QtyM8 = 5,
                    Rtl_QtyM9 = 5, Rtl_QtyM10 = 5, Rtl_QtyM11 = 5, Rtl_QtyM12 = 5
                }
            ]
        });

        db.MMSMnfPlOrders.Add(new MMSMnfPlOrder
        {
            OrderNo = "MMS-W3-01",
            OrdMonth = month,
            OrderStatus = MMSMnfPlOrderConst.Status.Approved,
            CreateDTime = today.AddDays(-15),
            ApprDTime = today.AddDays(-14),
            Details =
            [
                new MMSMnfPlOrderSpec
                {
                    OrderNo = "MMS-W3-01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    QtyOrdMonthN0 = 3
                }
            ]
        });

        db.PdiVins.Add(new PdiVin
        {
            VIN = "KMHW3000000000001",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            ColorCode = "PW6",
            OrderNoMMSDelivery = "MMS-W3-01",
            OrdCategoryTypeMMSDelivery = "MTO",
            PDIStorageStatus = PdiVinConst.StorageStatus.Finished,
            FlagActive = "1"
        });

        db.StoCBReqs.Add(new StoCBReq
        {
            CBReqNo = "CBR-W3-01",
            CBReqStatus = StoCBReqConst.Status.Approved,
            Details =
            [
                new StoCBReqDetail
                {
                    CBReqNo = "CBR-W3-01",
                    VIN = "KMHW3000000000001",
                    StorageCodeTo = "KHO-CB",
                    LoaiThung = "TKI",
                    CBReqDtlStatus = StoCBReqConst.Status.Approved
                }
            ]
        });

        db.StoRearrangeCBs.Add(new StoRearrangeCB
        {
            StoRearCBNo = "RCB-W3-01",
            RearCBStatus = StoRearrangeCBConst.Status.Approved,
            ApprovedDate = today.AddDays(-8),
            Details =
            [
                new StoRearrangeCBDetail
                {
                    StoRearCBNo = "RCB-W3-01",
                    CBReqNo = "CBR-W3-01",
                    VIN = "KMHW3000000000001",
                    StorageCodeTo = "KHO-CB",
                    ModelCode = "BN7I-CKD",
                    SpecDescription = "Accent 1.5 AT",
                    LoaiThung = "TKI",
                    RearCBDtlStatus = StoRearrangeCBConst.Status.Approved
                }
            ]
        });

        db.StoTranspReqs.Add(new StoTranspReq
        {
            TranspReqNo = "YCVT-W3-01",
            DealerCode = "DL01",
            TransporterCode = "VT01",
            TransporterName = "Vận tải Thành Công",
            TranspReqStatus = StoTranspReqConst.Status.Finished,
            ApprovedDate = today.AddDays(-6),
            Details =
            [
                new StoTranspReqDtl
                {
                    TranspReqNo = "YCVT-W3-01",
                    RefOrdNo = "LXX-W3-01",
                    VIN = "KMHW3000000000001",
                    CVModelCode = "BN7I-CKD",
                    TStorageCode = "DL01",
                    ExpectedStartDate = today.AddDays(-5)
                }
            ]
        });

        db.StoDlvMinutes.Add(new StoDlvMinutes
        {
            DlvMnNo = "BBGN-W3-01",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            VIN = "KMHW3000000000001",
            ModelCode = "BN7I-CKD",
            RefOrdNo = "LXX-W3-01",
            TranspReqNo = "YCVT-W3-01",
            TransporterCode = "VT01",
            TransporterName = "Vận tải Thành Công",
            PlateNo = "29C-12345",
            DriverId = "001085000001",
            FStorageCode = "KHO-NB",
            TStorageCode = "DL01",
            FDlvMnStatus = StoDlvMinutesConst.Status.Approved,
            TDlvMnStatus = StoDlvMinutesConst.Status.Pending,
            DlvStartDate = today.AddDays(-4),
            ProvinceNameFrom = "Ninh Bình",
            DistrictNameFrom = "Gia Viễn",
            ProvinceNameTo = "Hà Nội",
            DistrictNameTo = "Hoàng Mai"
        });

        db.SaveChanges();
    }

    [Fact]
    public async Task Rpt30_MinimumSurvivalRealTime_Search_Shortage_And_Export()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptMinimumSurvivalRealTimeService(db);

        var res = await svc.SearchAsync(new RptMinimumSurvivalRealTimeSearchFilter { DealerCodeInput = "DL01", SpecCode = "BN7I-STD-01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(3, res.Items[0].QtyMinCar);
        Assert.Equal(1, res.Items[0].QtyCar);
        Assert.Equal(-2, res.Items[0].QtyRemain);

        var shortage = await svc.CheckShortageAsync("DL01");
        Assert.True(shortage.HasShortage);
        Assert.Equal(1, shortage.ShortageCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptMinimumSurvivalRealTimeSearchFilter { DealerCodeInput = "DL01" }));
        Assert.Contains("BN7I-STD-01", csv);
    }

    [Fact]
    public async Task Rpt31_NhapXuatTonTrongKy_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptNhapXuatTonTrongKyService(db);

        var res = await svc.SearchAsync(new RptNhapXuatTonTrongKySearchFilter
        {
            TDate_From = DateTime.Today.AddDays(-10),
            TDate_To = DateTime.Today
        });
        Assert.Equal(2, res.TotalCount);
        var vcb = res.Items.Single(x => x.MortageBankCode == "VCB");
        Assert.Equal(1, vcb.SoLuongDauKy);
        Assert.Equal(1, vcb.SoLuongCuoiKy);

        var dtl = await svc.SearchDetailAsync(new RptNhapXuatTonTrongKySearchFilter { MortageBankCode = "VCB" });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal("LC-W3-01", dtl.Items[0].LCNo);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptNhapXuatTonTrongKySearchFilter()));
        Assert.Contains("VCB", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptNhapXuatTonTrongKySearchFilter
        { TDate_From = DateTime.Today, TDate_To = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_NhapXuatTonTrongKy_InvalidDateInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt32_NXTQuyenDoiNo_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptNXTQuyenDoiNoService(db);

        var res = await svc.SearchAsync(new RptNXTQuyenDoiNoSearchFilter
        {
            TDate_From = DateTime.Today.AddDays(-10),
            TDate_To = DateTime.Today
        });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("VCB-MON", res.Items[0].BankCodeMonitor);
        Assert.Equal(1, res.Items[0].SLDauKy);
        Assert.Equal(350_000_000m, res.Items[0].GiaTriDauKy);
        Assert.Equal(150_000_000m, res.Items[0].GiaTriGiamKy);
        Assert.Equal(200_000_000m, res.Items[0].GiaTriCuoiKy);
        Assert.Equal(res.Items[0].GiaTriDauKy + res.Items[0].GiaTriTangKy - res.Items[0].GiaTriGiamKy, res.Items[0].GiaTriCuoiKy);

        var dtl = await svc.SearchDetailAsync(new RptNXTQuyenDoiNoSearchFilter { VIN = "00001" });
        Assert.Equal(1, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptNXTQuyenDoiNoSearchFilter()));
        Assert.Contains("DR-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptNXTQuyenDoiNoSearchFilter
        { TDate_From = DateTime.Today, TDate_To = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_NXT_QuyenDoiNo_InvalidDateInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt33_Payment01_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPayment01Service(db);

        var res = await svc.SearchAsync(new RptPayment01SearchFilter { DealerCode = "DL01", GrtNo = "VCB-BL" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(300_000_000m, res.Items[0].TOTALCOMPLETEDAMOUNT);
        Assert.Equal(150_000_000m, res.Items[0].GUARANTEECOMPLETEDAMOUNT);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPayment01SearchFilter { FlagisHTC = "HTC" }));
        Assert.Contains("CAR-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPayment01SearchFilter
        { DateOpenFrom = DateTime.Today, DateOpenTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.RptPayment_01_Mst, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt34_Payment01TCKT_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPayment01TCKTService(db);

        var resAll = await svc.SearchAsync(new RptPayment01SearchFilter { DealerCode = "DL01" });
        Assert.Equal(2, resAll.TotalCount);

        var res = await svc.SearchAsync(new RptPayment01SearchFilter { DealerCode = "DL01", PMGDCancelDTimeFrom = DateTime.Today.AddDays(-11) });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W3-01", res.Items[0].CARID);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPayment01SearchFilter()));
        Assert.Contains("VCB-BL-001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPayment01SearchFilter
        { PMGDCancelDTimeFrom = DateTime.Today, PMGDCancelDTimeTo = DateTime.Today.AddDays(-2) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.RptPayment_01_TCKT_Mst, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt35_PenaltyPmtDelay_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPenaltyPmtDelayService(db);

        var res = await svc.SearchAsync(new RptPenaltyPmtDelaySearchFilter { SOCode = "SO-W3-001", FlagisHTC = "HTC" });
        Assert.Equal(1, res.TotalCount);
        Assert.True(res.Items[0].MAX_QTYDATEDELAYPMTCOC > 0);
        Assert.Equal(18m, res.Items[0].MDC_PENALTYPERCENT);
        var expectedPenalty = Math.Round(res.Items[0].TOTALDATEPENALTY * ((18m / 100m) / 360m) * res.Items[0].TOTALUNITPRICEACTUAL, 2);
        Assert.Equal(expectedPenalty, res.Items[0].AMOUNTPENALTYTTC);
        Assert.True(res.Items[0].AMOUNTPENALTYTTC > 0);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPenaltyPmtDelaySearchFilter()));
        Assert.Contains("SO-W3-001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPenaltyPmtDelaySearchFilter
        { ApprovedDate2From = DateTime.Today, ApprovedDate2To = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_PenaltyPmtDelay_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt36_PivotDlrCtmVisit_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotDlrCtmVisitService(db);

        var res = await svc.SearchAsync(new RptPivotDlrCtmVisitSearchFilter { DealerCode = "DL01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("Nam", res.Items[0].GENDERNAME);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotDlrCtmVisitSearchFilter()));
        Assert.Contains("VISIT-KH-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPivotDlrCtmVisitSearchFilter
        { VisitDateFrom = DateTime.Today, VisitDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.RptPivot_DlrCtmVisit_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt37_PivotDlrTestDriver_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotDlrTestDriverService(db);

        var res = await svc.SearchAsync(new RptPivotDlrTestDriverSearchFilter { DealerCode = "DL01", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("Trần Văn Bình", res.Items[0].DDCFULLNAME);
        Assert.Equal("Nam", res.Items[0].GENDERNAME);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotDlrTestDriverSearchFilter()));
        Assert.Contains("DT-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPivotDlrTestDriverSearchFilter
        { DriverDateFrom = DateTime.Today, DriverDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.RptPivot_Dlr_TestDriver_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt38_PivotPlanRetail_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotPlanRetailService(db);

        var res = await svc.SearchAsync(new RptPivotPlanRetailSearchFilter { DealerCode = "DL01", PlanMonth = DateTime.Today.ToString("yyyy-MM") });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(5m, res.Items[0].QtyPlan1st);
        Assert.Equal(1m, res.Items[0].QtyInv);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotPlanRetailSearchFilter()));
        Assert.Contains("BN7I-STD-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPivotPlanRetailSearchFilter
        { PlanMonth = "bad-month" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_PlanRetail_Get_ForPivot, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt39_PivotQLDatHangTraHang_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotQLDatHangTraHangService(db);

        var res = await svc.SearchAsync(new RptPivotQLDatHangTraHangSearchFilter { OrderNo = "MMS-W3", OrderStatusQtyReturn = "CHUATRA" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].QTYVINPL);
        Assert.Equal(2, res.Items[0].QTYREMAIN);
        Assert.Equal("Chưa trả hết", res.Items[0].TTDonHang);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotQLDatHangTraHangSearchFilter()));
        Assert.Contains("MMS-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPivotQLDatHangTraHangSearchFilter
        { CreateDTimeFrom = DateTime.Today, CreateDTimeTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_Statistic_MnfPlOrder, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt40_PivotRearrangeCB_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotRearrangeCBService(db);

        var res = await svc.SearchAsync(new RptPivotRearrangeCBSearchFilter { TDate = DateTime.Today, StorageCodeTo = "KHO-CB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("    6-10", res.Items[0].Range_Date);
        Assert.Equal("TKI", res.Items[0].SCDLoaiThung);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotRearrangeCBSearchFilter()));
        Assert.Contains("RCB-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPivotRearrangeCBSearchFilter
        { TDate = new DateTime(1800, 1, 1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.RptPivot_RearrangeCB_InvalidTDate, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt41_PivotShippingReport_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotShippingReportService(db);

        var res = await svc.SearchAsync(new RptPivotShippingReportSearchFilter { VIN = "00001", FlagConfirmTkng = "1" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("Y", res.Items[0].FlagIsOnWay);
        Assert.Equal("HDN-W3-01", res.Items[0].ContractNo);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotShippingReportSearchFilter()));
        Assert.Contains("PL-W3-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPivotShippingReportSearchFilter
        { ShippingDateStartFrom = DateTime.Today, ShippingDateStartTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Car_VIN_Get_ProfileForRpt, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt42_PivotTransPlan_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotTransPlanService(db);

        var res = await svc.SearchAsync(new RptPivotTransPlanSearchFilter { DealerCode = "DL01", ExpectedDateFrom = DateTime.Today.AddDays(-30) });
        Assert.Equal(2, res.TotalCount);
        Assert.Contains(res.Items, x => x.FLAG_CHUNGCHUNG == "KH");
        Assert.Contains(res.Items, x => x.FLAG_CHUNGCHUNG == "TT");

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotTransPlanSearchFilter { ExpectedDateFrom = DateTime.Today.AddDays(-30) }));
        Assert.Contains("KMHW3000000000001", csv);

        var exNull = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPivotTransPlanSearchFilter { DealerCode = "DL01" }));
        Assert.Equal(400, exNull.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_PivotTransPlan_Search_ExpectedDateFromNullOrEmpty, exNull.ErrorCode);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPivotTransPlanSearchFilter
        { ExpectedDateFrom = DateTime.Today, ExpectedDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_PivotTransPlan, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt43_PivotTransPlanF_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPivotTransPlanFService(db);

        var res = await svc.SearchAsync(new RptPivotTransPlanSearchFilter { DealerCode = "DL01" });
        Assert.Equal(2, res.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptPivotTransPlanSearchFilter()));
        Assert.Contains("VT01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptPivotTransPlanSearchFilter
        { SDMDlvStartDateFrom = DateTime.Today, SDMDlvStartDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_PivotTransPlanF, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt44_PlanRetail_Master_Detail_Export_Guard_And_TenantIsolation()
    {
        var (conn, db, tenant) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptPlanRetailService(db);

        var res = await svc.SearchAsync(new RptPlanRetailSearchFilter { DealerCode = "DL01", PlanTimes = 1 });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("BPL-W3-01", res.Items[0].Remark);

        var dtl = await svc.SearchDetailAsync(new RptPlanRetailSearchFilter { DealerCode = "DL01" });
        Assert.Equal(1, dtl.TotalCount);
        Assert.Equal(5m, dtl.Items[0].QtyPlan1st);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptPlanRetailSearchFilter()));
        Assert.Contains("BN7I-STD-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptPlanRetailSearchFilter
        { CreateDateFrom = DateTime.Today, CreateDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave3Errors.Rpt_PlanRetail_Get, ex.ErrorCode);

        // Tenant isolation: switch OrgId -> 0 rows visible (HasQueryFilter enforced)
        tenant.OrgId = Guid.NewGuid();
        var emptyRes = await svc.SearchAsync(new RptPlanRetailSearchFilter());
        Assert.Equal(0, emptyRes.TotalCount);
    }
}
