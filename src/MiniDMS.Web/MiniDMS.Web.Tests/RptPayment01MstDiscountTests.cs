using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>Số liệu tính tay theo RptPayment_01_New20210601_Mst của 2010.HTC: tiền * số ngày * % / 36000.</summary>
public class RptPayment01MstDiscountTests
{
    [Theory]
    [InlineData(10, 30, "CSC", 250_000)]    // trong hạn: 100tr * 10 * 9 / 36000
    [InlineData(45, 30, "CSC", 750_000)]    // sớm quá kỳ hạn: chỉ tính 30 ngày
    [InlineData(-5, 30, "CSC", -250_000)]   // quá hạn: phạt 100tr * 5 * 18 / 36000
    [InlineData(10, 30, "KCK", 0)]          // đơn không chiết khấu
    [InlineData(-5, 30, "KCK", 0)]
    public void Value_FollowsSourceFormula(int days, int term, string spCode, int expected)
        => Assert.Equal((decimal)expected, RptPayment01MstDiscount.Value(100_000_000m, days, term, 9m, 18m, spCode));

    [Theory]
    [InlineData("CSC", 625_000)]
    [InlineData("KCK", 0)]
    public async Task Report_FillsPm1To3AndTotals(string spCode, int expectedTotal)
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        await using var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Tổ chức kiểm thử", ApiKey = TenantContext.DefaultApiKey });
        db.SaveChanges();

        db.MstDiscounts.Add(new MstDiscount { EffectiveDate = "2026-01-01", EffectiveDateEnd = "2026-12-31", DiscountPercent = 9m, PenaltyPercent = 18m });
        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot { SORCode = "SO-1", DealerCode = "DL01", SOType = "P", SPCode = spCode });
        db.CarCars.Add(new CarCar { CarId = "CAR-1", DealerCode = "DL01", SOCode = "SO-1", ModelCode = "M1", SpecCode = "S1", AssemblyStatus = "CKD", UnitPriceActual = 500_000_000m });
        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-1", BankGuaranteeNo = "NH-1", DealerCode = "DL01", BankCode = "NH", GuaranteeStatus = "A", Term = 30,
            Details = [new PmtGuaranteeDetail { GuaranteeNo = "BL-1", CarId = "CAR-1", GuaranteeValue = 200_000_000m, DateEnd = new(2026, 3, 20), GuaranteeDetailStatus = "A" }]
        });
        db.PmtPayments.AddRange(
            Payment("TT-1", new(2026, 1, 20), 100_000_000m),   // sớm 59 ngày, chặn ở 30: +750.000
            Payment("TT-2", new(2026, 3, 25), 50_000_000m));   // trễ 5 ngày: -125.000
        db.SaveChanges();

        var row = Assert.Single((await new RptPayment01Service(db).SearchAsync(new RptPayment01SearchFilter())).Items);

        Assert.Null(row.DISCOUNTWARNING);
        Assert.Equal((59, -5), (row.PM1_DISCOUNTDAYS, row.PM2_DISCOUNTDAYS));
        Assert.Equal((9m, 18m), (row.PM1_DISCOUNTPERCENT, row.PM1_PENALTYPERCENT));
        Assert.Equal(expectedTotal, row.DISCOUNTVALUE);
        Assert.Equal(expectedTotal, row.GUARANTEEDISCOUNT);
        Assert.Equal(expectedTotal == 0 ? 0m : 750_000m, row.PM1_DISCOUNTVALUE);
    }

    private static PmtPayment Payment(string no, DateTime paid, decimal amount) => new()
    {
        PaymentNo = no, DealerCode = "DL01", PaymentStatus = "F", PaymentEndDate = paid, CreatedDate = paid,
        Details = [new PmtPaymentDetail { PaymentNo = no, CarId = "CAR-1", GuaranteeNo = "BL-1", Amount = amount }]
    };
}
