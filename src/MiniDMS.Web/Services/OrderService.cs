using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync(DateTime? from, DateTime? to, OrderStatus? status);
    Task<Order?> GetByIdAsync(int id);
    Task<int> CreateAsync(Order order, List<OrderLine> lines);
    Task ConfirmAsync(int id, string user);
    Task MarkDeliveredAsync(int id, string user);
    Task RecordPaymentAsync(int id, decimal amount, string user);
    Task CancelAsync(int id, string user);
    Task<List<Customer>> GetCustomersAsync(string? search = null);
    Task<int> CreateCustomerAsync(Customer customer);
    Task UpdateEInvoiceAsync(int orderId, Guid eid, string series, long? number, string status, string? code);
    Task UpdateAccountingAsync(int orderId, string entryNo);
}

public class OrderService(AppDbContext db, IStockService stock, IWmsClient wms, IReconcileClient recon) : IOrderService
{
    public Task<List<Order>> GetAllAsync(DateTime? from, DateTime? to, OrderStatus? status)
    {
        var q = db.Orders.Include(o => o.Customer).AsQueryable();
        if (from.HasValue)   q = q.Where(o => o.OrderDate >= from.Value);
        if (to.HasValue)     q = q.Where(o => o.OrderDate <= to.Value);
        if (status.HasValue) q = q.Where(o => o.Status == status.Value);
        return q.OrderByDescending(o => o.OrderDate).AsNoTracking().ToListAsync();
    }

    public Task<Order?> GetByIdAsync(int id) =>
        db.Orders.Include(o => o.Customer).Include(o => o.Lines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<int> CreateAsync(Order order, List<OrderLine> lines)
    {
        order.OrderNo = $"ORD-{DateTime.Now:yyyyMMdd-HHmmss}";
        order.TotalAmount = lines.Sum(l => l.LineTotal);
        order.Lines = lines;
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order.Id;
    }

    public async Task ConfirmAsync(int id, string user)
    {
        var o = await db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id)
            ?? throw new KeyNotFoundException();
        if (o.Status != OrderStatus.Draft) throw new InvalidOperationException("Chỉ xác nhận đơn ở trạng thái Nháp");
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null; // lỗi giữa chừng thì không trừ dở kho
        // Kiểm tra ĐỦ tồn kho cho TẤT CẢ dòng TRƯỚC KHI trừ bất kỳ dòng nào — StockOutAsync tự SaveChangesAsync()
        // trên CÙNG DbContext nên nếu trừ dở dang giữa chừng rồi lỗi, sẽ flush luôn Status=Confirmed đã set trước đó
        // (đã xác nhận bug thật: đơn báo lỗi 400 "tồn kho không đủ" nhưng vẫn bị lưu Confirmed + trừ kho 1 phần).
        foreach (var l in o.Lines)
        {
            var bal = await stock.GetBalanceAsync(l.ProductId);
            if (bal == null || bal.Balance < l.Quantity)
                throw new InvalidOperationException($"Tồn kho không đủ cho '{l.Product?.Name ?? l.ProductId.ToString()}' (hiện có: {bal?.Balance ?? 0}, cần {l.Quantity}).");
        }
        o.Status = OrderStatus.Confirmed;
        // Deduct stock for each line
        foreach (var l in o.Lines)
            await stock.StockOutAsync(l.ProductId, l.Quantity, $"Đơn hàng {o.OrderNo}", o.OrderNo, user);
        await db.SaveChangesAsync();
        if (tx != null) await tx.CommitAsync();
        // Tích hợp: đẩy công nợ đại lý sang MiniReconcile (best-effort).
        var cust = await db.Customers.FirstOrDefaultAsync(c => c.Id == o.CustomerId);
        await recon.PostDebtAsync(o, cust);
    }

    public async Task MarkDeliveredAsync(int id, string user)
    {
        var o = await db.Orders.Include(x => x.Customer).Include(x => x.Lines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException();
        if (o.Status != OrderStatus.Confirmed) throw new InvalidOperationException("Chỉ giao đơn đã xác nhận");
        o.Status = OrderStatus.Delivered;
        // Tích hợp: giao đơn → xuất kho bên MiniWMS theo mã SP (best-effort, không chặn giao đơn).
        try
        {
            var r = await wms.IssueOrderAsync(o);
            if (r is { Ok: true, DocCode: { } dc })
                o.Note = ((o.Note ?? "") + $" | Xuất kho WMS {dc} ({r.Warehouse})").Trim(' ', '|');
        }
        catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] OrderService WMS sync skipped: {ex.Message}"); }
        await db.SaveChangesAsync();
    }

    public async Task RecordPaymentAsync(int id, decimal amount, string user)
    {
        if (amount <= 0) throw new ArgumentException("Số tiền thanh toán phải lớn hơn 0.");
        var o = await db.Orders.Include(o => o.Customer).FirstOrDefaultAsync(o => o.Id == id)
            ?? throw new KeyNotFoundException();
        var oldPaid = o.PaidAmount;
        var newPaid = Math.Min(o.TotalAmount, oldPaid + amount);
        var delta = Math.Max(0, newPaid - oldPaid);
        o.PaidAmount = newPaid;
        o.PaymentStatus = o.PaidAmount >= o.TotalAmount ? PaymentStatus.Paid : PaymentStatus.PartialPaid;
        if (o.Customer != null)
            o.Customer.DebtBalance = Math.Max(0, o.Customer.DebtBalance - delta);
        await db.SaveChangesAsync();
    }

    public async Task CancelAsync(int id, string user)
    {
        var o = await db.Orders.FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException();
        if (o.Status == OrderStatus.Delivered) throw new InvalidOperationException("Không hủy đơn đã giao");
        o.Status = OrderStatus.Cancelled;
        await db.SaveChangesAsync();
    }

    public async Task<List<Customer>> GetCustomersAsync(string? search = null)
    {
        var q = db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pat = $"%{search.Trim()}%";
            q = db.Database.IsNpgsql()
                ? q.Where(c => EF.Functions.ILike(c.Name, pat) || EF.Functions.ILike(c.Code, pat))
                : q.Where(c => EF.Functions.Like(c.Name, pat) || EF.Functions.Like(c.Code, pat));
        }
        return await q.OrderBy(c => c.Name).AsNoTracking().ToListAsync();
    }

    public async Task<int> CreateCustomerAsync(Customer customer)
    {
        customer.Code = $"KH{DateTime.Now:yyMMddHHmm}";
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer.Id;
    }

    public async Task UpdateEInvoiceAsync(int orderId, Guid eid, string series, long? number, string status, string? code)
    {
        var o = await db.Orders.FirstOrDefaultAsync(x => x.Id == orderId) ?? throw new KeyNotFoundException();
        o.EInvoiceId = eid;
        o.EInvoiceSeries = series;
        o.EInvoiceNumber = number;
        o.EInvoiceStatus = status;
        o.EInvoiceCode = code;
        o.EInvoiceIssuedAt = DateTime.Now;
        await db.SaveChangesAsync();
    }

    public async Task UpdateAccountingAsync(int orderId, string entryNo)
    {
        var o = await db.Orders.FirstOrDefaultAsync(x => x.Id == orderId) ?? throw new KeyNotFoundException();
        o.AccountingEntryNo = entryNo;
        o.AccountingSyncedAt = DateTime.Now;
        await db.SaveChangesAsync();
    }
}
