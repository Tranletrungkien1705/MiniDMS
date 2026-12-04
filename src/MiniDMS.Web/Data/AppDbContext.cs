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
    public DbSet<OrdSalesOrderRoot> OrdSalesOrderRoots => Set<OrdSalesOrderRoot>();
    public DbSet<OrdSalesOrderRootDetail> OrdSalesOrderRootDetails => Set<OrdSalesOrderRootDetail>();
    public DbSet<CtDealerContract> CtDealerContracts => Set<CtDealerContract>();
    public DbSet<CtDealerContractDetail> CtDealerContractDetails => Set<CtDealerContractDetail>();
    public DbSet<StoDlvMinutes> StoDlvMinutes => Set<StoDlvMinutes>();
    public DbSet<ReqRequestInvoice> ReqRequestInvoices => Set<ReqRequestInvoice>();
    public DbSet<ReqRequestInvoiceDtl> ReqRequestInvoiceDetails => Set<ReqRequestInvoiceDtl>();
    public DbSet<ReqRequestInvoicePrd> ReqRequestInvoiceProducts => Set<ReqRequestInvoicePrd>();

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

        b.Entity<OrdSalesOrderRoot>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SORCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.SOType });
            e.HasIndex(x => new { x.OrgId, x.SORStatus });
            e.HasMany(x => x.Details).WithOne(d => d.SalesOrderRoot).HasForeignKey(d => d.OrdSalesOrderRootId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<OrdSalesOrderRootDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.SORCode, x.SpecCode, x.ModelCode, x.ColorCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ModelCode });
            e.Property(x => x.UnitPriceInit).HasPrecision(18, 2);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtDealerContract>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrCtrNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DlrCtrStatus });
            e.HasIndex(x => new { x.OrgId, x.BankCodeMD });
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.DepositPercent).HasPrecision(18, 2);
            e.Property(x => x.GuaranteePercent).HasPrecision(18, 2);
            e.Property(x => x.DutyCompletePercent).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.Contract).HasForeignKey(d => d.CtDealerContractId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<CtDealerContractDetail>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlrCtrNo, x.CarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CarId });
            e.HasIndex(x => new { x.OrgId, x.SOCode });
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.UnitPriceActual).HasPrecision(18, 2);
            e.Property(x => x.TotalMoney).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<StoDlvMinutes>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.DlvMnNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.HasIndex(x => new { x.OrgId, x.TranspReqNo });
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.FDlvMnStatus });
            e.Property(x => x.TFValSys).HasPrecision(18, 2);
            e.Property(x => x.TFValReal).HasPrecision(18, 2);
            e.Property(x => x.TPValSys).HasPrecision(18, 2);
            e.Property(x => x.TPValReal).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqRequestInvoice>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DealerCode });
            e.HasIndex(x => new { x.OrgId, x.DlrContractNo });
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceStatus });
            e.HasIndex(x => new { x.OrgId, x.InvoiceStatus });
            e.Property(x => x.TotalTPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalValVAT).HasPrecision(18, 2);
            e.Property(x => x.TotalTPAfterVAT).HasPrecision(18, 2);
            e.HasMany(x => x.Details).WithOne(d => d.RequestInvoice).HasForeignKey(d => d.ReqRequestInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Products).WithOne(p => p.RequestInvoice).HasForeignKey(p => p.ReqRequestInvoiceId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqRequestInvoiceDtl>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceNo, x.CtrCarId }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.VIN });
            e.Property(x => x.UPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.ValVAT).HasPrecision(18, 2);
            e.Property(x => x.UPAfterVAT).HasPrecision(18, 2);
            e.HasQueryFilter(x => x.OrgId == _tenant.OrgId);
        });

        b.Entity<ReqRequestInvoicePrd>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.ReqInvoiceNo, x.Idx }).IsUnique();
            e.Property(x => x.Qty).HasPrecision(18, 4);
            e.Property(x => x.VAT).HasPrecision(18, 2);
            e.Property(x => x.UP).HasPrecision(18, 2);
            e.Property(x => x.TPBeforeVAT).HasPrecision(18, 2);
            e.Property(x => x.ValVAT).HasPrecision(18, 2);
            e.Property(x => x.TPAfterVAT).HasPrecision(18, 2);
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
