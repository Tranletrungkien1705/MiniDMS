using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>
/// Unit tests cho các màn hình đóng 100% nguồn 2023.3.DMS.Sales:
/// - PivotLxxExpectService (port 1:1 FrmPivotDuKienCoLXX.cs)
/// - PenaltyPmtDelayDetailService (port 1:1 FrmRptPenaltyPmtDelay.cs — Rpt_Car_Car_CalcDateTTC)
/// </summary>
public class Final100PercentTests
{
    private static (SqliteConnection Conn, AppDbContext Db) NewEnv()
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
        return (conn, db);
    }

    [Fact]
    public async Task PivotLxxExpect_Matrix_Details_And_Export()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var today = DateTime.Today;

        db.MstDealers.Add(new MstDealer
        {
            DealerCode = "DL001",
            DealerName = "Hyundai Giải Phóng",
            ProvinceCode = "HN",
            AreaCode = "MB"
        });
        db.MstCarColors.Add(new MstCarColor
        {
            ModelCode = "NX4E-CKD",
            ColorCode = "N9V/BLK",
            ColorExtNameVN = "Xám Amazon",
            Color_Int_Ext_VN = "Xám Amazon / Đen"
        });
        db.CarVins.Add(new CarVin
        {
            VIN = "RLUNX4E2026999001",
            ModelCode = "NX4E-CKD",
            SpecCode = "NX4E-PRE-01",
            ColorCode = "N9V/BLK",
            StorageCodeCurrent = "KHO-NB"
        });
        db.CarCars.Add(new CarCar
        {
            CarId = "CAR-PIVOT-01",
            DealerCode = "DL001",
            SOCode = "SO-PV-01",
            ModelCode = "NX4E-CKD",
            SpecCode = "NX4E-PRE-01",
            SpecDescription = "Tucson 2.0 Xăng Đặc biệt",
            ColorCode = "N9V/BLK",
            VIN = "RLUNX4E2026999001",
            UnitPriceInit = 859_000_000m,
            UnitPriceActual = 859_000_000m,
            FlagActive = CarVinConst.Flag.Active,
            CarCancelType = CarCarConst.CancelType.NONE,
            FlagCarDeliveryOrder = CarVinConst.Flag.Inactive,
            DeliveryStatus = CarCarConst.Stage.Null,
            DepositDutyEndDate = today.AddDays(3),
            DutyCompletePercent = 80m
        });
        await db.SaveChangesAsync();

        var expectSvc = new RptCarDeliveryOrderExpectService(db);
        var pivotSvc = new PivotLxxExpectService(db, expectSvc);

        var res = await pivotSvc.GetPivotAsync(new PivotLxxExpectFilterDto { DealerCode = "DL001", UseDepositDate = true });
        Assert.Equal(1, res.Summary.TotalCars);
        Assert.Single(res.MatrixRows);
        Assert.Equal("Hyundai Giải Phóng", res.MatrixRows[0].DealerName);
        Assert.Equal("Xám Amazon", res.MatrixRows[0].ColorNameVN);
        Assert.Equal(today.AddDays(3), res.MatrixRows[0].ExpectedDate);

        var csvPivot = Encoding.UTF8.GetString(await pivotSvc.ExportPivotCsvAsync(new PivotLxxExpectFilterDto()));
        Assert.Contains("Hyundai Giải Phóng", csvPivot);

        var csvDetail = Encoding.UTF8.GetString(await pivotSvc.ExportDetailCsvAsync(new PivotLxxExpectFilterDto()));
        Assert.Contains("CAR-PIVOT-01", csvDetail);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => pivotSvc.GetPivotAsync(new PivotLxxExpectFilterDto
        {
            DateFrom = today,
            DateTo = today.AddDays(-2)
        }));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public async Task PenaltyPmtDelayDetail_Search_Export_And_Guard()
    {
        var (conn, db) = NewEnv(); await using var _ = conn; await using var __ = db;
        var today = DateTime.Today;

        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot
        {
            SORCode = "SO-TTC-01",
            DealerCode = "DL001",
            DealerName = "Hyundai Giải Phóng",
            SORStatus = OrdSalesOrderRootConst.Status.Approved,
            ApprDTime = today.AddDays(-30)
        });
        db.CarCars.Add(new CarCar
        {
            CarId = "CAR-TTC-01",
            DealerCode = "DL001",
            SOCode = "SO-TTC-01",
            ModelCode = "BN7I-CKD",
            SpecCode = "BN7I-STD-01",
            SpecDescription = "Accent 1.5 AT",
            AssemblyStatus = "CKD",
            VIN = "RLUBN7I2026888001",
            UnitPriceInit = 500_000_000m,
            UnitPriceActual = 500_000_000m,
            PaymentStatus = CarCarConst.Stage.Finished,
            DepositDutyEndDate = today.AddDays(-25),
            GrtEndDate = today.AddDays(-20),
            FlagPmtDelayDone = "0",
            FlagisHTC = "1"
        });
        db.PmtPayments.Add(new PmtPayment
        {
            PaymentNo = "PMT-TTC-01",
            DealerCode = "DL001",
            PaymentStatus = CarCarConst.Stage.Finished,
            PaymentEndDate = today.AddDays(-10),
            Details =
            [
                new PmtPaymentDetail
                {
                    PaymentNo = "PMT-TTC-01",
                    CarId = "CAR-TTC-01",
                    Amount = 500_000_000m,
                    UnitPriceActual = 500_000_000m
                }
            ]
        });
        await db.SaveChangesAsync();

        var svc = new PenaltyPmtDelayDetailService(db);
        var res = await svc.SearchDetailAsync(new RptPenaltyPmtDelaySearchFilter { DealerCodeInput = "DL001" });
        Assert.Equal(1, res.TotalCount);
        Assert.Equal("CAR-TTC-01", res.Items[0].CarId);
        Assert.True(res.Items[0].TotalDatePenalty > 0);
        Assert.True(res.Items[0].AmountPenaltyTTC > 0);

        var csv = Encoding.UTF8.GetString(await svc.ExportDetailCsvAsync(new RptPenaltyPmtDelaySearchFilter { DealerCodeInput = "DL001" }));
        Assert.Contains("CAR-TTC-01", csv);

        var ex = await Assert.ThrowsAsync<CarDomainException>(() => svc.SearchDetailAsync(new RptPenaltyPmtDelaySearchFilter
        {
            ApprovedDate2From = today,
            ApprovedDate2To = today.AddDays(-1)
        }));
        Assert.Equal(400, ex.StatusCode);
    }
}
