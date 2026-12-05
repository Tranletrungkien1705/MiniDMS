using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho MiniDMS Turbo-B Wave 2 (15 Báo cáo Rpt* tiếp theo theo alphabet).
/// Phủ dương + âm (fromDate > toDate 400 trên cả Search & Export CSV, lọc Dealer/Model/VIN, multi-tenant HasQueryFilter).
/// </summary>
public class TurboBWave2ReportTests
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
                VIN = "KMHW2000000000001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                ActualSpec = "BN7I-STD-01",
                ColorCode = "PW6",
                EngineNo = "ENG-W2-01",
                CQNo = "CQ-W2-01",
                CONo = "CO-W2-01",
                ProductionMonth = today.ToString("yyyy-MM"),
                ProductionYearActual = today.Year.ToString(),
                StorageCodeCurrent = "KHO-NB",
                StoreDate = today.AddDays(-10)
            },
            new CarVin
            {
                VIN = "KMHW2000000000002",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                ActualSpec = "NX4E-PRE-01",
                ColorCode = "R4G",
                EngineNo = "ENG-W2-02",
                ProductionMonth = today.ToString("yyyy-MM"),
                ProductionYearActual = today.Year.ToString(),
                StorageCodeCurrent = "KHO-MN",
                StoreDate = today.AddDays(-6)
            });

        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-W2-001",
            SOType = OrdSalesOrderRootConst.SOType.Plan,
            SPCode = "CSC",
            DealerCode = "DL01",
            DealerName = "Hyundai Giải Phóng",
            AreaCode = "MB",
            AreaName = "Miền Bắc",
            HTCStaffInCharge = "Nguyễn Văn A",
            OrderMonth = today.ToString("yyyy-MM"),
            SORStatus = OrdSalesOrderRootConst.Status.Approved,
            LUDTime = today.AddDays(-12),
            ApprDTime = today.AddDays(-11),
            Details =
            [
                new OrdSalesOrderRootDetail
                {
                    SORCode = "SO-W2-001",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    UnitPriceInit = 500_000_000m,
                    RequestedQuantity = 3,
                    Approved1QuantityTotal = 2,
                    Approved2QuantityTotal = 2,
                    CancelQuantityTotal = 0,
                    UnApprovedQuantityTotal = 1,
                    TotalAmount = 1_500_000_000m
                }
            ]
        });

        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W2-01",
                DealerCode = "DL01",
                SOCode = "SO-W2-001",
                ModelCode = "BN7I-CKD",
                SpecCode = "BN7I-STD-01",
                SpecDescription = "Accent 1.5 AT",
                ColorCode = "PW6",
                AssemblyStatus = "CKD",
                VIN = "KMHW2000000000001",
                FlagMapVIN = CarVinConst.Flag.Active,
                MapVINDate = today.AddDays(-9),
                MapVINBy = "mapadmin",
                MapVINStorage = "KHO-NB",
                MapVINType = "AUTO",
                FlagActive = CarVinConst.Flag.Active,
                UnitPriceInit = 500_000_000m,
                UnitPriceActual = 500_000_000m,
                DeliveryStatus = CarCarConst.Stage.Approved,
                FlagCarDeliveryOrder = CarVinConst.Flag.Active,
                ApprovedDate = today.AddDays(-11),
                CreatedDate = today.AddDays(-12)
            },
            new CarCar
            {
                CarId = "CAR-W2-02",
                DealerCode = "DL02",
                SOCode = "SO-W2-001",
                ModelCode = "NX4E-CKD",
                SpecCode = "NX4E-PRE-01",
                SpecDescription = "Tucson 2.0",
                ColorCode = "R4G",
                AssemblyStatus = "CBU",
                VIN = "KMHW2000000000002",
                FlagMapVIN = CarVinConst.Flag.Active,
                MapVINDate = today.AddDays(-5),
                FlagActive = CarVinConst.Flag.Active,
                UnitPriceInit = 850_000_000m,
                UnitPriceActual = 850_000_000m,
                DeliveryStatus = CarCarConst.Stage.Pending,
                FlagCarDeliveryOrder = CarVinConst.Flag.Inactive,
                ApprovedDate = today.AddDays(-7),
                CreatedDate = today.AddDays(-8)
            });

        db.DlrContracts.Add(new DlrContract
        {
            DlrContractNo = "HDLR-W2-01",
            DealerCode = "DL01",
            AreaNameDealer = "MB",
            HTCStaffInCharge = "Nguyễn Văn A",
            FullName = "Lê Thị C",
            BankCode = "VCB",
            BankName = "Vietcombank",
            DlrCtrStatus = DlrContractConst.Status.Approved,
            ApproveDTime = today.AddDays(-20),
            CreatedDate = today.AddDays(-20),
            Details =
            [
                new DlrContractDtl
                {
                    DlrContractNo = "HDLR-W2-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    Qty = 4,
                    QtyDelivery = 1,
                    QtyCancel = 0,
                    UnitPrice = 500_000_000m,
                    TotalPrice = 2_000_000_000m
                }
            ]
        });

        db.DlrContractCancels.Add(new DlrContractCancel
        {
            ContractCNo = "HDH-W2-01",
            DealerCode = "DL01",
            ContractCancelStatus = DlrContractCancelConst.Status.Approved,
            CreatedDate = today.AddDays(-10),
            Details =
            [
                new DlrContractCancelDtl
                {
                    ContractCNo = "HDH-W2-01",
                    DlrContractNo = "HDLR-W2-01",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    ColorCode = "PW6",
                    Qty = 1
                }
            ]
        });

        db.DlsDeals.AddRange(
            new DlsDeal
            {
                DealNo = "DEAL-W2-01",
                DealerCode = "DL01",
                DealerName = "Hyundai Giải Phóng",
                BankCode = "VCB",
                BankName = "Vietcombank",
                SalesType = DlsDealConst.SalesType.RetailNormal,
                DealDate = today.AddDays(-4),
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = "DEAL-W2-01",
                        CarId = "CAR-W2-01",
                        VIN = "KMHW2000000000001",
                        ModelCode = "BN7I-CKD",
                        SpecCode = "BN7I-STD-01",
                        SpecDescription = "Accent 1.5 AT",
                        ColorCode = "PW6",
                        Price = 450_000_000m,
                        UnitPrice = 500_000_000m,
                        DeliveryDate = today.AddDays(-2),
                        DeliveryStatus = DlsDealConst.DeliveryStatus.Approved
                    }
                ]
            },
            new DlsDeal
            {
                DealNo = "DEAL-W2-02",
                DealerCode = "DL02",
                DealerName = "Hyundai Đông Đô",
                BankCode = null,
                SalesType = DlsDealConst.SalesType.RetailNormal,
                DealDate = today.AddDays(-3),
                Details =
                [
                    new DlsDealDetail
                    {
                        DealNo = "DEAL-W2-02",
                        CarId = "CAR-W2-02",
                        VIN = "KMHW2000000000002",
                        ModelCode = "NX4E-CKD",
                        SpecCode = "NX4E-PRE-01",
                        SpecDescription = "Tucson 2.0",
                        ColorCode = "R4G",
                        Price = 850_000_000m,
                        UnitPrice = 850_000_000m,
                        DeliveryDate = today.AddDays(-1),
                        DeliveryStatus = DlsDealConst.DeliveryStatus.Pending
                    }
                ]
            });

        db.OrdOrderPlanHTMVs.Add(new OrdOrderPlanHTMV
        {
            OrderPlanNo = "DBDH-2026-01",
            PeriodDate = today,
            FlagIsMonth = "1",
            Details =
            [
                new OrdOrderPlanHTMVDetail
                {
                    OrderPlanNo = "DBDH-2026-01",
                    ModelCode = "BN7I-CKD",
                    ModelName = "Accent",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    QtyStockDealer = 2,
                    QtyBOApp = 1,
                    QtyStock = 3,
                    QtyBOHTMV = 1,
                    QtySalesOrderPlan = 5,
                    QtySalesOrder = 6,
                    QtyHTMVApp = 4,
                    QtySalesOrderP = 3
                }
            ]
        });

        var bpDtl = new BplBusinessPlanDtl
        {
            BusinessPlanCode = "BPL-W2-DL01",
            ModelCode = "BN7I-CKD",
            YearPlan = today.Year.ToString(),
            Rtl_QtyM = 5
        };
        static void SetPlanMonth(BplBusinessPlanDtl d, int month, decimal val)
        {
            switch (month)
            {
                case 1: d.Rtl_QtyM1 = val; break; case 2: d.Rtl_QtyM2 = val; break; case 3: d.Rtl_QtyM3 = val; break;
                case 4: d.Rtl_QtyM4 = val; break; case 5: d.Rtl_QtyM5 = val; break; case 6: d.Rtl_QtyM6 = val; break;
                case 7: d.Rtl_QtyM7 = val; break; case 8: d.Rtl_QtyM8 = val; break; case 9: d.Rtl_QtyM9 = val; break;
                case 10: d.Rtl_QtyM10 = val; break; case 11: d.Rtl_QtyM11 = val; break; case 12: d.Rtl_QtyM12 = val; break;
            }
        }
        SetPlanMonth(bpDtl, today.Month, 5);
        SetPlanMonth(bpDtl, today.AddMonths(1).Month, 6);
        SetPlanMonth(bpDtl, today.AddMonths(2).Month, 7);

        db.BplBusinessPlans.Add(new BplBusinessPlan
        {
            BusinessPlanCode = "BPL-W2-DL01",
            DealerCode = "DL01",
            AreaNameDealer = "MB",
            HTCStaffInCharge = "Nguyễn Văn A",
            YearPlan = today.Year.ToString(),
            BusinessPlanStatus = "A",
            Version = BplBusinessPlanConst.VersionPlan.Actual,
            Details = [bpDtl]
        });

        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-W2-01",
            BankGuaranteeNo = "VCB-W2-01",
            DealerCode = "DL02",
            BankCode = "VCB",
            BankName = "Vietcombank",
            BankCodeMonitor = "BIDV",
            GuaranteeStatus = CarCarConst.Stage.Approved,
            DateOpen = today.AddDays(-15),
            DateExpired = today.AddDays(10),
            DateEnd = today.AddDays(10),
            TotalAmount = 500_000_000m,
            Details =
            [
                new PmtGuaranteeDetail
                {
                    GuaranteeNo = "BL-W2-01",
                    CarId = "CAR-W2-02",
                    VIN = "KMHW2000000000002",
                    ModelCode = "NX4E-CKD",
                    SpecCode = "NX4E-PRE-01",
                    SpecDescription = "Tucson 2.0",
                    UnitPriceActual = 850_000_000m,
                    GuaranteeValue = 500_000_000m,
                    GuaranteeValueOrg = 500_000_000m,
                    GuaranteePercent = 58.82m,
                    GuaranteeDetailStatus = CarCarConst.Stage.Approved,
                    DateStart = today.AddDays(-10),
                    DateEnd = today.AddDays(10),
                    DateExpired = today.AddDays(10)
                }
            ]
        });

        db.PmtPayments.Add(new PmtPayment
        {
            PaymentNo = "TT-W2-01",
            DealerCode = "DL02",
            PaymentStatus = CarCarConst.Stage.Finished,
            PaymentEndDate = today.AddDays(-1),
            TotalAmount = 100_000_000m,
            PaymentValue = 100_000_000m,
            Details =
            [
                new PmtPaymentDetail
                {
                    PaymentNo = "TT-W2-01",
                    CarId = "CAR-W2-02",
                    VIN = "KMHW2000000000002",
                    GuaranteeNo = "BL-W2-01",
                    Amount = 100_000_000m,
                    UnitPriceActual = 850_000_000m
                }
            ]
        });

        db.CarDeliveryOrders.Add(new CarDeliveryOrder
        {
            DeliveryOrderNo = "LXX-W2-01",
            DealerCode = "DL01",
            md_DealerName = "Hyundai Giải Phóng",
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved,
            CreatedDate = today.AddDays(-5),
            ApprovedDate2 = today.AddDays(-4),
            Details =
            [
                new CarDeliveryOrderDetail
                {
                    DeliveryOrderNo = "LXX-W2-01",
                    CarId = "CAR-W2-01",
                    DeliveryVIN = "KMHW2000000000001",
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    SpecDescription = "Accent 1.5 AT",
                    ColorCode = "PW6",
                    ConfirmStatus = CarDeliveryOrderConst.Status.Approved,
                    DeliveryOutDate = today.AddDays(-4)
                }
            ]
        });

        db.MstSalesMen.AddRange(
            new MstSalesMan
            {
                SMCode = "SM-W2-01",
                SMHyundaiCode = "HSM-01",
                DealerCode = "DL01",
                DealerName = "Hyundai Giải Phóng",
                SMName = "Nguyễn Văn A",
                IdentityCardNo = "001099000111",
                ProvinceCode = "MB",
                SMType = MstSalesManConst.SalesManType.TVBH,
                SMStatus = MstSalesManConst.Status.ChinhThuc,
                FlagActive = "1",
                SMStartDate = today.AddDays(-5)
            },
            new MstSalesMan
            {
                SMCode = "SM-W2-02",
                SMHyundaiCode = "HSM-02",
                DealerCode = "DL01",
                DealerName = "Hyundai Giải Phóng",
                SMName = "Trần Thị B",
                IdentityCardNo = "001099000222",
                ProvinceCode = "MB",
                SMType = MstSalesManConst.SalesManType.TVBH,
                SMStatus = MstSalesManConst.Status.NghiViec,
                FlagActive = "1",
                SMStartDate = today.AddDays(-5)
            });

        db.SaveChanges();
    }

    [Fact]
    public async Task Rpt15_DlrContractInstock_Search_Export_And_Guards()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDlrContractInstockService(db);

        var res = await svc.SearchAsync(new RptDlrContractInstockSearchFilter { MDDealerCodeConditionList = "DL01", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(2, res.Items[0].TONCUOICHUAGIAO); // 4 - 1(dlv) - 1(cancel) = 2
        Assert.Equal("15-30 Ngày", res.Items[0].RD_INSTOCK);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDlrContractInstockSearchFilter()));
        Assert.Contains("HDLR-W2-01", csv);

        var exDate = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptDlrContractInstockSearchFilter
        { CreatedDateFrom = DateTime.Today, CreatedDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, exDate.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDlrContractInstock_InvalidCreateDate, exDate.ErrorCode);

        var exBegin = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDlrContractInstockSearchFilter
        { DateBegin = "2027", CreatedDateFrom = DateTime.Today }));
        Assert.Equal(400, exBegin.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDlrContractInstock_BeginAfterCreate, exBegin.ErrorCode);
    }

    [Fact]
    public async Task Rpt16_DLSDealDetailLoanEUBankMarketSum01_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDLSDealDetailLoanEUBankMarketSum01Service(db);

        var res = await svc.SearchAsync(new RptDLSDealDetailLoanEUBankMarketSum01SearchFilter { Dealer = "DL01", BankCode = "VCB", VIN = "00001" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("Vay ngân hàng", res.Items[0].PAYMENTMETHOD);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDLSDealDetailLoanEUBankMarketSum01SearchFilter()));
        Assert.Contains("DEAL-W2-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDLSDealDetailLoanEUBankMarketSum01SearchFilter
        { DeliveryFrom = DateTime.Today, DeliveryTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDLSDealDetailLoanBank_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt17_DLSDealLoanEUBankMarketSum01_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDLSDealLoanEUBankMarketSum01Service(db);

        var res = await svc.SearchAsync(new RptDLSDealLoanEUBankMarketSum01SearchFilter());
        Assert.Equal(1, res.TotalCount); // Chỉ đếm giao dịch vay NH VCB; không gom tiền mặt vào nhóm CASH
        Assert.Equal("VCB", res.Items[0].BankCode);
        Assert.Equal(1, res.Items[0].Qty);
        Assert.Equal(1, res.Items[0].QtyAll);
        Assert.Equal(100m, res.Items[0].BankPercent);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDLSDealLoanEUBankMarketSum01SearchFilter()));
        Assert.Contains("VCB", csv);
        Assert.DoesNotContain("CASH", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptDLSDealLoanEUBankMarketSum01SearchFilter
        { DealDateFrom = DateTime.Today, DealDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDLSDealLoanBank_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt18_DMS40OrdSalesOrderRoot_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDMS40OrdSalesOrderRootService(db);

        var res = await svc.SearchAsync(new RptDMS40OrdSalesOrderRootSearchFilter { SORCode = "SO-W2", DealerCode = "DL01" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(3, res.Items[0].RequestedQuantity);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDMS40OrdSalesOrderRootSearchFilter()));
        Assert.Contains("SO-W2-001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDMS40OrdSalesOrderRootSearchFilter
        { LUDTimeFrom = DateTime.Today, LUDTimeTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDMS40OrdSalesOrderRoot_Error, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt19_DuBaoDatHang5THTMV_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDuBaoDatHang5THTMVService(db);

        var res = await svc.SearchAsync(new RptDuBaoDatHang5THTMVSearchFilter { RptDBDH5TCode = "DBDH-2026", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(7, res.Items[0].TotalStorage);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptDuBaoDatHang5THTMVSearchFilter()));
        Assert.Contains("DBDH-2026-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptDuBaoDatHang5THTMVSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDuBaoDatHang5THTMV_UpdateMulti, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt20_DuKienDongTienTT_Summary_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptDuKienDongTienTTService(db);

        var res = await svc.SearchAsync(new RptDuKienDongTienTTSearchFilter { DealerCode = "DL02", BankCode = "VCB" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(400_000_000m, res.Items[0].GuaranteeValueNoPayment);

        var dtl = await svc.SearchDetailAsync(new RptDuKienDongTienTTSearchFilter { VIN = "00002" });
        Assert.Equal(1, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptDuKienDongTienTTSearchFilter()));
        Assert.Contains("BL-W2-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptDuKienDongTienTTSearchFilter
        { TDateFrom = DateTime.Today, TDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptDuKienDongTienTT_InvalidDate, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt21_EstimateDeliveryPlan_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptEstimateDeliveryPlanService(db);

        var res = await svc.SearchAsync(new RptEstimateDeliveryPlanSearchFilter { DealerCode = "DL02", SOCode = "SO-W2" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].QTYMAP);

        // Xe đã duyệt giao (Approved) ở DL01 phải bị loại khỏi kế hoạch dự kiến giao
        var approvedExcluded = await svc.SearchAsync(new RptEstimateDeliveryPlanSearchFilter { DealerCode = "DL01" });
        Assert.Equal(0, approvedExcluded.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptEstimateDeliveryPlanSearchFilter()));
        Assert.Contains("NX4E-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptEstimateDeliveryPlanSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptEstimateDeliveryPlan_InvalidDateTo, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt22_GoiYDatHang_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptGoiYDatHangService(db);

        var res = await svc.SearchAsync(new RptGoiYDatHangSearchFilter { DealerCode = "DL01", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(18m, res.Items[0].QtyTotal_HTC); // 5 + 6 + 7

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptGoiYDatHangSearchFilter()));
        Assert.Contains("DL01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptGoiYDatHangSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptGoiYDatHang_Error, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt23_GuaranteeDebit01_Search_Detail_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptGuaranteeDebit01Service(db);

        var res = await svc.SearchAsync(new RptGuaranteeDebit01SearchFilter { GuaranteeNo = "BL-W2", DealerCode = "DL02" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(400_000_000m, res.Items[0].TT_EFFREMAIN);

        var dtl = await svc.SearchDetailAsync(new RptGuaranteeDebit01SearchFilter { GuaranteeNo = "BL-W2" });
        Assert.Equal(1, dtl.TotalCount);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptGuaranteeDebit01SearchFilter()));
        Assert.Contains("BL-W2-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptGuaranteeDebit01SearchFilter
        { DateOpenFrom = DateTime.Today, DateOpenTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptGuaranteeDebit01_InvalidGroupBy, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt24_HMCReportV2_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptHMCReportV2Service(db);

        var res = await svc.SearchAsync(new RptHMCReportV2SearchFilter { DealerCode = "DL01", AssemblyStatus = "CKD" });
        Assert.True(res.TotalCount >= 1);
        Assert.All(res.Items, x => Assert.Equal("A26BX", x.DISTRIBUTORCODE));

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptHMCReportV2SearchFilter { AssemblyStatus = "CBU" }));
        Assert.Contains("A26AD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptHMCReportV2SearchFilter
        { RptDateFrom = DateTime.Today, RptDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptHMCReportV2_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt25_HRSalesMan_Dealer_Area_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptHRSalesManService(db);

        var res = await svc.SearchAsync(new RptHRSalesManSearchFilter { DealerCode = "DL01", SMType = "TVBH" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].TOTALQTYSMWORKING);
        Assert.Equal(1, res.Items[0].TOTALQTYSMNOWORKING);

        var areaRes = await svc.SearchAsync(new RptHRSalesManSearchFilter { ReportMode = "Area", AreaCode = "MB" });
        Assert.Equal(1, areaRes.TotalCount);
        Assert.Equal("MB", areaRes.Items[0].AREACODE);
        Assert.Equal("", areaRes.Items[0].DEALERCODE);
        Assert.Equal(1, areaRes.Items[0].TOTALQTYSMWORKING);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptHRSalesManSearchFilter { ReportMode = "Area" }));
        Assert.Contains("MB", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptHRSalesManSearchFilter
        { HRMonthFrom = "2026-12", HRMonthTo = "2026-01" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptHRSalesMan_TypeDealer, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt26_MapVIN_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var svc = new RptMapVINService(db);

        var res = await svc.SearchAsync(new RptMapVINSearchFilter { DealerCode = "DL01", VIN = "00001" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-W2-01", res.Items[0].CARID);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptMapVINSearchFilter()));
        Assert.Contains("KMHW2000000000001", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptMapVINSearchFilter
        { MapVINDateFrom = DateTime.Today, MapVINDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptMapVIN_Get, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt27_Master_Sections_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        var today = DateTime.Today;
        db.CtPackingLists.AddRange(
            new CtPackingList { PackingListNo = "PL-W2-ARR", LCNo = "LC-W2-1", ContractNo = "HDN-W2", ShippingDateStart = today, ShippingDateEnd = today, PLType = CtPackingListConst.PLType.HMC, PLStatus = CtPackingListConst.PLStatus.Finished },
            new CtPackingList { PackingListNo = "PL-W2-SHIP", LCNo = "LC-W2-2", ContractNo = "HDN-W2", ShippingDateStart = today, ShippingDateEnd = today.AddMonths(1), PLType = CtPackingListConst.PLType.HMC, PLStatus = CtPackingListConst.PLStatus.Approved });
        db.CarVins.AddRange(
            new CarVin { VIN = "KMHW2000000000010", ModelCode = "QX1-CBU", SpecCode = "QX1-STD", ActualSpec = "QX1-STD", ColorCode = "W2", PackingListNo = "PL-W2-ARR", StoreDate = today.AddDays(-2) },
            new CarVin { VIN = "KMHW2000000000011", ModelCode = "QX1-CBU", SpecCode = "QX1-STD", ActualSpec = "QX1-STD", ColorCode = "W2", PackingListNo = "PL-W2-SHIP" });
        db.OrdPerformanceInvoices.Add(new OrdPerformanceInvoice
        {
            RefNo = "PI-W2-01", ProductionMonth = today.ToString("yyyy-MM"), OrderMonth = today.ToString("yyyy-MM"),
            Details = [new OrdPerformanceInvoiceDetail { RefNo = "PI-W2-01", LCTemp = "LCT-1", ModelCode = "QX1-CBU", SpecCode = "QX1-STD", ColorCode = "W2", WorkOrderNo = "WO-1", PortCode = "HP", PlantCode = "HMC", Quantity = 3, ProductionMonth = today.ToString("yyyy-MM") }]
        });
        db.CarCars.Add(new CarCar
        {
            CarId = "CAR-W2-UNSOLD", DealerCode = "DL01", SOCode = "SO-W2-001", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6",
            VIN = "KMHW2000000000012", FlagMapVIN = CarVinConst.Flag.Active, FlagActive = CarVinConst.Flag.Active, DeliveryStatus = CarCarConst.Stage.Approved, ApprovedDate = today.AddDays(-1)
        });
        db.SaveChanges();

        var svc = new RptMasterService(db);

        var banLe = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "BanLe", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, banLe.TotalCount);
        Assert.Equal(1, banLe.Items[0].Total);

        var nhapHang = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "NhapHang", ModelCode = "QX1-CBU" });
        Assert.Equal(1, nhapHang.TotalCount);
        Assert.Equal(1, nhapHang.Items[0].Total);

        var shipping = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "Shipping", ModelCode = "QX1-CBU" });
        Assert.Equal(1, shipping.TotalCount);
        Assert.Equal(1, shipping.Items[0].Total);

        var sanXuat = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "SanXuat", ModelCode = "QX1-CBU" });
        Assert.Equal(1, sanXuat.TotalCount);
        Assert.True(sanXuat.Items[0].Total >= 1);

        var tonKhoHtc = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "TonKhoHTC", ModelCode = "BN7I-CKD" });
        Assert.Equal(0, tonKhoHtc.TotalCount); // KMHW2000000000001 đã xuất LXX + bán lẻ
        var tonKhoHtc2 = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "TonKhoHTC", ModelCode = "NX4E-CKD" });
        Assert.Equal(1, tonKhoHtc2.TotalCount); // KMHW2000000000002 chưa xuất

        var tonKhoDl = await svc.SearchAsync(new RptMasterSearchFilter { ReportSection = "TonKhoDaiLy", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, tonKhoDl.TotalCount);
        Assert.Equal(1, tonKhoDl.Items[0].Total); // Chỉ CAR-W2-UNSOLD, loại CAR-W2-01 đã bán lẻ

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptMasterSearchFilter { ReportSection = "DatHang" }));
        Assert.Contains("BN7I-CKD", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchAsync(new RptMasterSearchFilter
        { TDateFrom = DateTime.Today, TDateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptMaster_InvalidInput, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt28_MasterData_Search_Export_And_Guard()
    {
        var (conn, db, _) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        db.CarVins.Add(new CarVin
        {
            VIN = "KMHW2000000000014", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ActualSpec = "BN7I-STD-01", ColorCode = "PW6",
            StoreDate = DateTime.Today.AddDays(-2)
        });
        db.CarCars.AddRange(
            new CarCar
            {
                CarId = "CAR-W2-DLR", DealerCode = "DL01", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6",
                VIN = "KMHW2000000000015", FlagActive = CarVinConst.Flag.Active, DeliveryStatus = CarCarConst.Stage.Approved, ApprovedDate = DateTime.Today.AddDays(-1)
            },
            new CarCar
            {
                CarId = "CAR-W2-HTC", DealerCode = "DL01", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6",
                VIN = "KMHW2000000000014", FlagActive = CarVinConst.Flag.Active, DeliveryStatus = CarCarConst.Stage.Pending
            });
        db.SaveChanges();
        var svc = new RptMasterDataService(db);

        var res = await svc.SearchAsync(new RptMasterDataSearchFilter { DealerCode = "DL01", RptType = "BANLE" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1m, res.Items[0].Qty);

        var tkHtc = await svc.SearchAsync(new RptMasterDataSearchFilter { RptType = "TONKHOHTC", AreaCode = "MB" });
        Assert.Contains(tkHtc.Items, x => x.RptType == "TONKHOHTC" && x.Qty >= 1);

        var tkDlr = await svc.SearchAsync(new RptMasterDataSearchFilter { RptType = "TONKHODAILY", DealerCode = "DL01" });
        Assert.Equal(1, tkDlr.TotalCount);
        Assert.Equal(1m, tkDlr.Items[0].Qty);

        var tkAll = await svc.SearchAsync(new RptMasterDataSearchFilter { RptType = "TONKHOHTCDAILY" });
        Assert.Contains(tkAll.Items, x => x.RptType == "TONKHOHTCDAILY" && x.Qty >= 1);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptMasterDataSearchFilter()));
        Assert.Contains("DATHANG", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptMasterDataSearchFilter
        { RptMonthFrom = "2026-12", RptMonthTo = "2026-01" }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptMasterData_Error, ex.ErrorCode);
    }

    [Fact]
    public async Task Rpt29_MatchInvDealerAndContract_Search_Export_Guard_And_TenantIsolation()
    {
        var (conn, db, tenant) = NewEnv(); await using var _ = conn; await using var __ = db;
        SeedRichData(db);
        // Thêm 1 xe tồn kho đại lý chưa bán lẻ để kiểm chứng trừ xe đã bán lẻ (CAR-W2-01 bị loại, CAR-W2-UNSOLD được giữ)
        db.CarCars.Add(new CarCar
        {
            CarId = "CAR-W2-UNSOLD", DealerCode = "DL01", ModelCode = "BN7I-CKD", SpecCode = "BN7I-STD-01", ColorCode = "PW6",
            VIN = "KMHW2000000000016", FlagActive = CarVinConst.Flag.Active, DeliveryStatus = CarCarConst.Stage.Approved, ApprovedDate = DateTime.Today.AddDays(-1)
        });
        db.SaveChanges();
        var svc = new RptMatchInvDealerAndContractService(db);

        var res = await svc.SearchAsync(new RptMatchInvDealerAndContractSearchFilter { DealerCode = "DL01", ModelCode = "BN7I-CKD" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal(1, res.Items[0].InStock); // Chỉ CAR-W2-UNSOLD (loại CAR-W2-01 đã bán lẻ)
        Assert.Equal(2, res.Items[0].Stock1530); // 4 - 1 - 1 = 2 aged 20 days

        // Tắt cờ InStockFlag & Stock1530Flag -> InStock = 0, Stock1530 = 0
        var flagOff = await svc.SearchAsync(new RptMatchInvDealerAndContractSearchFilter
        { DealerCode = "DL01", ModelCode = "BN7I-CKD", InStockFlag = "0", Stock1530Flag = "0" });
        Assert.Equal(0, flagOff.Items[0].InStock);
        Assert.Equal(0, flagOff.Items[0].Stock1530);
        Assert.Equal(0, flagOff.Items[0].QtyMatchDlCtr);

        var csv = Encoding.UTF8.GetString(await svc.ExportCsvAsync(new RptMatchInvDealerAndContractSearchFilter()));
        Assert.Contains("DL01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.ExportCsvAsync(new RptMatchInvDealerAndContractSearchFilter
        { DateFrom = DateTime.Today, DateTo = DateTime.Today.AddDays(-1) }));
        Assert.Equal(400, ex.StatusCode);
        Assert.Equal(TurboBWave2Errors.RptMatchInvDealerAndContract_Get, ex.ErrorCode);

        // Tenant isolation: switch OrgId -> 0 rows visible (HasQueryFilter enforced)
        tenant.OrgId = Guid.NewGuid();
        var emptyRes = await svc.SearchAsync(new RptMatchInvDealerAndContractSearchFilter());
        Assert.Equal(0, emptyRes.TotalCount);
    }
}
