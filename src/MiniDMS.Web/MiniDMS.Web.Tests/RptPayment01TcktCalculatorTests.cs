using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>Số liệu tính tay theo f_DiscountRate_Get_01 và RatioDebtPolicy_V20 của 2010.HTC.</summary>
public class RptPayment01TcktCalculatorTests
{
    private static readonly DateTime Paid = new(2026, 3, 10); // Thứ Ba

    private static List<string> MarchWeekdays() => Enumerable.Range(1, 31).Select(d => new DateTime(2026, 3, d))
        .Where(d => d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)).Select(d => d.ToString("yyyy-MM-dd")).ToList();

    private static MstDiscount Discount() => new() { EffectiveDate = "2026-01-01", DiscountPercent = 9m, PenaltyPercent = 18m };

    private static MstSalesPolicy Policy() => new()
    { SPCode = "CSC", SPName = "Chính sách chung", SOU_P01 = "100", SOP_P01 = "60", SOP_P02 = "90", SOP_P11 = "30", SOP_P12 = "50" };

    private static RptPayment01TcktCalculator Calc() => new([Discount()], MarchWeekdays(), [Policy()]);

    [Theory]
    [InlineData(10, 20, 12, 250_000)]   // trong hạn 10 ngày, nhập đúng 2 ngày làm việc: 100tr * 10 * 9 / 36000
    [InlineData(10, 20, 13, 0)]         // trong hạn nhưng nhập muộn 3 ngày làm việc
    [InlineData(13, 20, 17, 175_000)]   // cuối tuần không tính: thứ Sáu trả, thứ Ba nhập; 7 ngày
    [InlineData(25, 20, 25, -250_000)]  // quá hạn 5 ngày: 100tr * -5 * 18 / 36000
    public void DiscountValue_FollowsSourceFormula(int paidDay, int endDay, int createdDay, int expected)
    {
        var (value, warning) = Calc().DiscountValue(100_000_000m, "1", new(2026, 3, paidDay), new(2026, 3, endDay), new(2026, 3, createdDay, 15, 0, 0));
        Assert.Equal((decimal?)expected, value);
        Assert.Null(warning);
    }

    [Fact]
    public void DiscountValue_NoDiscountFlag_IsZero()
        => Assert.Equal(0m, Calc().DiscountValue(100_000_000m, "0", Paid, new(2026, 3, 20), Paid).Value);

    [Fact]
    public void DiscountValue_MissingSetup_IsNotCalculated()
    {
        var beforeConfig = Calc().DiscountValue(100_000_000m, "1", new(2025, 12, 31), new(2026, 3, 20), new(2025, 12, 31));
        Assert.Null(beforeConfig.Value);
        Assert.Contains("31/12/2025", beforeConfig.Warning);

        var noCalendar = new RptPayment01TcktCalculator([Discount()], [], []).DiscountValue(100_000_000m, "1", Paid, new(2026, 3, 20), Paid);
        Assert.Null(noCalendar.Value);
        Assert.Contains("Lịch làm việc", noCalendar.Warning);
    }

    [Fact]
    public void DebtPolicyRatio_ByOrderTypeAssemblyAndDelivery()
    {
        var c = Calc();
        Assert.Equal(1m, c.DebtPolicyRatio("U", "CSC", "CKD", false));
        Assert.Equal(0.6m, c.DebtPolicyRatio("P", "CSC", "CBU", true));
        Assert.Equal(0.9m, c.DebtPolicyRatio("P", "CSC", "CKD", true));
        Assert.Equal(0.3m, c.DebtPolicyRatio("P", "CSC", "CBU", false));
        Assert.Equal(0.5m, c.DebtPolicyRatio("P", "CSC", "CKD", false));
        Assert.Equal(1m, c.DebtPolicyRatio(null, null, "CKD", false));
        Assert.Null(c.DebtPolicyRatio("P", "KHONG-CO", "CKD", false));
        Assert.Null(RptPayment01TcktCalculator.DebtPolicyPaymentEndDate([(Paid, 1m)], null));
    }

    [Fact]
    public async Task TcktReport_FillsDiscountAndDebtPolicyColumns()
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        await using var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Tổ chức kiểm thử", ApiKey = TenantContext.DefaultApiKey });
        db.SaveChanges();

        db.MstDiscounts.Add(Discount());
        db.MstSalesPolicys.Add(Policy());
        db.MstCalendars.AddRange(MarchWeekdays().Select(d => new MstCalendar { Date = d, StatusValue = "0" }));
        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot { SORCode = "SO-1", DealerCode = "DL01", SOType = "P", SPCode = "CSC" });
        db.CarCars.Add(new CarCar { CarId = "CAR-1", DealerCode = "DL01", SOCode = "SO-1", ModelCode = "M1", SpecCode = "S1", AssemblyStatus = "CKD", UnitPriceActual = 500_000_000m });
        db.PmtGuarantees.Add(new PmtGuarantee
        {
            GuaranteeNo = "BL-1", BankGuaranteeNo = "NH-1", DealerCode = "DL01", BankCode = "NH", GuaranteeStatus = "A", Term = 30,
            Details = [new PmtGuaranteeDetail { GuaranteeNo = "BL-1", CarId = "CAR-1", GuaranteeValue = 350_000_000m, DateEnd = new(2026, 3, 20), GuaranteeDetailStatus = "A" }]
        });
        db.PmtPayments.AddRange(
            Payment("TT-1", new(2026, 3, 5), 150_000_000m, null),
            Payment("TT-2", Paid, 100_000_000m, "BL-1"),
            Payment("TT-3", new(2026, 3, 25), 50_000_000m, "BL-1"));
        db.SaveChanges();

        var row = Assert.Single((await new RptPayment01TCKTService(db).SearchAsync(new RptPayment01SearchFilter())).Items);

        Assert.Equal(10, row.PM1_DISCOUNTDAYS);
        Assert.Equal(9m, row.PM1_DISCOUNTPERCENT);
        Assert.Equal(18m, row.PM1_PENALTYPERCENT);
        Assert.Equal(250_000m, row.PM1_DISCOUNTVALUE);
        Assert.Equal(-125_000m, row.PM2_DISCOUNTVALUE);
        Assert.Equal(125_000m, row.DISCOUNTVALUE);
        Assert.Equal(125_000m, row.GUARANTEEDISCOUNT);
        Assert.Equal(2_625_000m, row.DISCOUNTVALUE_D); // 350tr * 30 * 9% / 360
        Assert.Equal(250_000_000m, row.DEBTPOLICY_VALUE); // CKD chưa giao: 50%
        Assert.Equal(Paid, row.DEBTPOLICY_PAYMENTENDDATE);
        Assert.Null(row.DISCOUNTWARNING);
    }

    private static PmtPayment Payment(string no, DateTime paid, decimal amount, string? guaranteeNo) => new()
    {
        PaymentNo = no, DealerCode = "DL01", PaymentStatus = "F", PaymentEndDate = paid, CreatedDate = paid,
        Details = [new PmtPaymentDetail { PaymentNo = no, CarId = "CAR-1", GuaranteeNo = guaranteeNo, Amount = amount }]
    };
}
