using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    // Giữ REFERENCE tenant (không chốt giá trị ở ctor): AppDbContext có thể bị dựng trong UseAuthentication
    // (Identity validate security-stamp) TRƯỚC khi middleware set OrgId. Đọc _tenant.OrgId lazy → EF
    // re-evaluate query filter lúc chạy query (trong controller, sau middleware) nên luôn đúng tenant.
    private readonly ITenantContext _tenant;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant) : base(options)
        => _tenant = tenant;

    public DbSet<Org> Orgs => Set<Org>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<CarVin> CarVins => Set<CarVin>();
    public DbSet<CarCar> CarCars => Set<CarCar>();
    public DbSet<PmtPayment> PmtPayments => Set<PmtPayment>();
    public DbSet<PmtPaymentDetail> PmtPaymentDetails => Set<PmtPaymentDetail>();
    public DbSet<PmtGuarantee> PmtGuarantees => Set<PmtGuarantee>();
    public DbSet<PmtGuaranteeDetail> PmtGuaranteeDetails => Set<PmtGuaranteeDetail>();
    public DbSet<PmtGuaranteeAttachFile> PmtGuaranteeAttachFiles => Set<PmtGuaranteeAttachFile>();
    public DbSet<DlsDeal> DlsDeals => Set<DlsDeal>();
    public DbSet<DlsDealDetail> DlsDealDetails => Set<DlsDealDetail>();
    public DbSet<DlsDealAttachFile> DlsDealAttachFiles => Set<DlsDealAttachFile>();
    public DbSet<PrdPaymentReqDiscount> PrdPaymentReqDiscounts => Set<PrdPaymentReqDiscount>();
    public DbSet<PrdPaymentReqDiscountDtl> PrdPaymentReqDiscountDetails => Set<PrdPaymentReqDiscountDtl>();
    public DbSet<CarDeliveryOrder> CarDeliveryOrders => Set<CarDeliveryOrder>();
    public DbSet<CarDeliveryOrderDetail> CarDeliveryOrderDetails => Set<CarDeliveryOrderDetail>();
    public DbSet<StoTranspReq> StoTranspReqs => Set<StoTranspReq>();
    public DbSet<StoTranspReqDtl> StoTranspReqDetails => Set<StoTranspReqDtl>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        if (Database.IsNpgsql()) b.HasDefaultSchema("minidms");
        base.OnModelCreating(b);

        b.Entity<Org>().HasIndex(x => x.ApiKey).IsUnique();
        b.Entity<ProductCategory>().HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        b.Entity<StockTransaction>().HasQueryFilter(x => x.OrgId == _tenant.OrgId);

        b.Entity<Product>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SKU }).IsUnique();   // SKU duy nhất trong 1 tổ chức
            e.Property(x => x.CostPrice).HasPrecision(18, 2);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Order>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.OrderNo }).IsUnique();
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.PaidAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrderLine>(e =>
        {
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<Customer>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.Code }).IsUnique();
            e.Property(x => x.DebtBalance).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarVin>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.VIN }).IsUnique();
            e.Property(x => x.TCGUnitPrice).HasPrecision(18, 2);
            e.Property(x => x.TInvoicePrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarCar>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UnitPriceInit).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.TInvoicePrice).HasPrecision(18, 2);
            e.Property(x => x.DutyCompletePercent).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPayment>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.PaymentStatus });
            e.HasIndex(x => new { x.OrgId, x.AccountingRecordNo });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.DiscountValue).HasPrecision(18, 2);
            e.Property(x => x.PaymentValue).HasPrecision(18, 2);
            e.Property(x => x.InterestRate).HasPrecision(18, 4);
            e.Property(x => x.LoanPeriod).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Payment).HasForeignKey(d => d.PmtPaymentId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtPaymentDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PaymentNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo });
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.PMT_Percent_Current).HasPrecision(18, 2);
            e.Property(x => x.PMT_Percent_Accum).HasPrecision(18, 2);
            e.Property(x => x.PMPDAmountTotal).HasPrecision(18, 2);
            e.Property(x => x.InterestRate).HasPrecision(18, 4);
            e.Property(x => x.LoanPeriod).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGuarantee>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.BankCode });
            e.HasIndex(x => new { x.OrgId, x.GuaranteeStatus });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.AllocatedAmount).HasPrecision(18, 2);
            e.Property(x => x.AvailableGuarantee).HasPrecision(18, 2);
            e.Property(x => x.DiscountPmtValue).HasPrecision(18, 2);
            e.Property(x => x.Fee).HasPrecision(18, 4);
            e.HasMany(x => x.Details).WithOne(d => d.Guarantee).HasForeignKey(d => d.PmtGuaranteeId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.AttachFiles).WithOne(f => f.Guarantee).HasForeignKey(f => f.PmtGuaranteeId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGuaranteeDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.GuaranteeValue).HasPrecision(18, 2);
            e.Property(x => x.GuaranteeValueOrg).HasPrecision(18, 2);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 2);
            e.Property(x => x.PMPDAmount_SumForGuarantee).HasPrecision(18, 2);
            e.Property(x => x.PMPDGuaranteeRemain).HasPrecision(18, 2);
            e.Property(x => x.PMPDDiscount_Sum).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PmtGuaranteeAttachFile>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.GuaranteeNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDeal>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DealerCodeBuyer });
            e.HasIndex(x => new { x.OrgId, x.SalesType });
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo });
            e.HasMany(x => x.Details).WithOne(d => d.Deal).HasForeignKey(d => d.DlsDealId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.AttachFiles).WithOne(f => f.Deal).HasForeignKey(f => f.DlsDealId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDealDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.DeliveryStatus });
            e.Property(x => x.Price).HasPrecision(18, 2);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<DlsDealAttachFile>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DealNo, x.DlsFileType });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PrdPaymentReqDiscount>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PRDiscountNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SPSRCode });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.PRDiscountStatus });
            e.HasMany(x => x.Details).WithOne(d => d.Request).HasForeignKey(d => d.PrdPaymentReqDiscountId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<PrdPaymentReqDiscountDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.PRDiscountNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.AmountDealerRequest).HasPrecision(18, 2);
            e.Property(x => x.AmountHTCAppr).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceInit).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.AmountTotal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDeliveryOrder>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeliveryOrderNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DeliveryOrderStatus });
            e.HasMany(x => x.Details).WithOne(d => d.DeliveryOrder).HasForeignKey(d => d.CarDeliveryOrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CarDeliveryOrderDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DeliveryOrderNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.DeliveryVIN });
            e.HasIndex(x => new { x.OrgId, x.ConfirmStatus });
            e.Property(x => x.PaymentPercent).HasPrecision(18, 2);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoTranspReq>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TranspReqNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.TransporterCode });
            e.HasIndex(x => new { x.OrgId, x.TranspReqStatus });
            e.HasMany(x => x.Details).WithOne(d => d.TranspReq).HasForeignKey(d => d.StoTranspReqId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoTranspReqDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.TranspReqNo, x.VIN }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.RefOrdNo });
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });
    }

    public override int SaveChanges() { StampOrg(); return base.SaveChanges(); }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { StampOrg(); return base.SaveChangesAsync(ct); }

    private void StampOrg()
    {
        foreach (var entry in ChangeTracker.Entries<IOrgOwned>())
            if (entry.State == EntityState.Added && entry.Entity.OrgId == Guid.Empty)
                entry.Entity.OrgId = _tenant.OrgId;
    }
}
