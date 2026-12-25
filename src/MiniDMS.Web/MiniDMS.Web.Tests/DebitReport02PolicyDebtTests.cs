using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using MiniDMS.Services;
using Xunit;

namespace MiniDMS.Web.Tests;

/// <summary>RptDebitReport02New: phải thu theo chính sách = giá xe × tỉ lệ Mst_SalesPolicy (RatioDebtPolicy_V20).</summary>
public class DebitReport02PolicyDebtTests
{
    private static CarCar Car(string id, string dealer, string deliveryStatus) => new()
    {
        CarId = id, DealerCode = dealer, SOCode = "SO1", ModelCode = "M", SpecCode = "S", AssemblyStatus = "CBU",
        UnitPriceActual = 1_000m, DeliveryStatus = deliveryStatus
    };

    private static PmtPayment Payment(string no, string carId, decimal amount, string status) => new()
    {
        PaymentNo = no, DealerCode = "DL1", PaymentStatus = status, PaymentEndDate = DateTime.Today,
        Details = [new PmtPaymentDetail { PaymentNo = no, CarId = carId, Amount = amount }]
    };

    [Fact]
    public async Task PolicyDebt_UsesDeliveredAndOrderedRatios_AndOnlySettledMoney()
    {
        await using var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        await using var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Tổ chức kiểm thử", ApiKey = TenantContext.DefaultApiKey });
        db.MstSalesPolicys.Add(new MstSalesPolicy { SPCode = "CSC", SPName = "Chung", SOP_P01 = "40", SOP_P11 = "20" });
        db.OrdSalesOrderRoots.Add(new OrdSalesOrderRoot { SORCode = "SO1", SOType = "P", SPCode = "CSC", DealerCode = "DL1" });
        db.MstDealers.AddRange(
            new MstDealer { DealerCode = "DL1", DealerName = "Đại lý 1", FlagTCG = "1" },
            new MstDealer { DealerCode = "DL2", DealerName = "Đại lý 2", FlagTCG = "0" });
        db.CarCars.AddRange(Car("GIAO", "DL1", CarCarConst.Stage.Approved), Car("DAT", "DL2", CarCarConst.Stage.Pending));
        db.PmtPayments.AddRange(
            Payment("T1", "GIAO", 150m, CarCarConst.Stage.Finished),
            Payment("T2", "GIAO", 90m, CarCarConst.Stage.Approved),     // chưa nổi tiền ⇒ không tính
            Payment("T3", "DAT", 300m, CarCarConst.Stage.Finished));
        await db.SaveChangesAsync();
        var svc = new RptDebitReport02NewService(db);

        var full = await svc.GetFullExportDataAsync(new RptDebitReport02NewSearchFilter());
        var dlv = Assert.Single(full.Deliveries);
        Assert.Equal((400m, 150m, 250m), (dlv.DEALERDEBT_POLICY, dlv.TOTALRECEIVED, dlv.DEALERDEBT_POLICY_REMAIN));
        var ord = Assert.Single(full.Orders);
        Assert.Equal((200m, 0m), (ord.DEALERDEBT_POLICY, ord.DEALERDEBT_POLICY_REMAIN));   // thu vượt mức thì còn phải thu = 0

        // DealerType là cờ TCG của đại lý, không phải pháp nhân của xe.
        var tcg = await svc.GetFullExportDataAsync(new RptDebitReport02NewSearchFilter { DealerType = "1" });
        Assert.Equal("GIAO", Assert.Single(tcg.Deliveries).CARID);
        Assert.Empty(tcg.Orders);
    }
}
