using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm MMS_MnfPl_Order — port 1:1 MMSMnfPlOrderController.SearchHQ.</summary>
public class MMSMnfPlOrderSearchFilter
{
    public string? OrderNo { get; set; } // LIKE
    public string? OrdMonth { get; set; } // ==
    public string? OrdType { get; set; } // ==
    public string? OrderStatus { get; set; } // ==
    public string? SpecCode { get; set; } // == trên Details
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public DateTime? ApprDateFrom { get; set; }
    public DateTime? ApprDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MMSMnfPlOrderSpecInput
{
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string ColorCode { get; set; } = "";
    public string? VIN_Color_Vn_Combined { get; set; }
    public int QtyOrdMonthN0 { get; set; }
    public int QtyDeliveryMonthN0 { get; set; }
    public int QtyMonthN0 { get; set; }
    public int QtyMonthN1 { get; set; }
    public int QtyMonthN2 { get; set; }
    public int QtyMonthN3 { get; set; }
}

public class MMSMnfPlOrderCreateReq
{
    public string? OrderNo { get; set; }
    public string OrdCategoryType { get; set; } = "MTO";
    public string OrdType { get; set; } = MMSMnfPlOrderConst.OrdTypeConst.Monthly;
    public string OrdMonth { get; set; } = DateTime.Today.ToString("yyyy-MM");
    public string? Remark { get; set; }
    public List<MMSMnfPlOrderSpecInput> Details { get; set; } = [];
}

public class MMSMnfPlOrderUpdateReq
{
    public string? OrdType { get; set; }
    public string? OrdMonth { get; set; }
    public string? Remark { get; set; }
    public List<MMSMnfPlOrderSpecInput>? Details { get; set; }
}

public interface IMMSMnfPlOrderService
{
    Task<PagedResult<MMSMnfPlOrder>> SearchHQAsync(MMSMnfPlOrderSearchFilter filter);
    Task<MMSMnfPlOrder?> GetByIdAsync(int id);
    Task<MMSMnfPlOrder?> GetByOrderNoAsync(string orderNo);
    Task<string> GetSeqAsync();
    Task<MMSMnfPlOrder> CreateHQAsync(MMSMnfPlOrderCreateReq req, string user);
    Task<MMSMnfPlOrder> UpdateHQAsync(string orderNo, MMSMnfPlOrderUpdateReq req, string user);
    Task<MMSMnfPlOrder> ApproveHQAsync(string orderNo, string user);
    Task DeleteHQAsync(string orderNo, string user);
    Task<byte[]> ExportExcelAsync(MMSMnfPlOrderSearchFilter filter);
}

public class MMSMnfPlOrderService(AppDbContext db) : IMMSMnfPlOrderService
{
    static MMSMnfPlOrderService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<MMSMnfPlOrder>> SearchHQAsync(MMSMnfPlOrderSearchFilter f)
    {
        var q = db.MMSMnfPlOrders.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.OrderNo))
        {
            var pat = LikePat(f.OrderNo);
            q = q.Where(x => EF.Functions.Like(x.OrderNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrdMonth))
        {
            var om = f.OrdMonth.Trim();
            q = q.Where(x => x.OrdMonth == om);
        }
        if (!string.IsNullOrWhiteSpace(f.OrdType))
        {
            var ot = f.OrdType.Trim();
            q = q.Where(x => x.OrdType == ot);
        }
        if (!string.IsNullOrWhiteSpace(f.OrderStatus))
        {
            var st = f.OrderStatus.Trim();
            q = q.Where(x => x.OrderStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.SpecCode == sc));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime < f.CreateDTimeTo.Value.Date.AddDays(1));
        if (f.ApprDateFrom.HasValue)
            q = q.Where(x => x.ApprDTime != null && x.ApprDTime >= f.ApprDateFrom.Value.Date);
        if (f.ApprDateTo.HasValue)
            q = q.Where(x => x.ApprDTime != null && x.ApprDTime < f.ApprDateTo.Value.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MMSMnfPlOrder>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MMSMnfPlOrder?> GetByIdAsync(int id)
        => await db.MMSMnfPlOrders.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MMSMnfPlOrder?> GetByOrderNoAsync(string orderNo)
    {
        var key = orderNo.Trim();
        return await db.MMSMnfPlOrders.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderNo == key);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"MNF-{DateTime.Now:yyMM}-";
        var count = await db.MMSMnfPlOrders.CountAsync(x => EF.Functions.Like(x.OrderNo, $"{prefix}%", "\\"));
        return $"{prefix}{count + 1:D3}";
    }

    private static List<MMSMnfPlOrderSpec> BuildSpecs(string orderNo, List<MMSMnfPlOrderSpecInput> inputs, DateTime now, string user)
    {
        if (inputs == null || inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Save_HQ_arrobjDSDataNull", "Danh sách chi tiết Spec đặt hàng sản xuất không được rỗng.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<MMSMnfPlOrderSpec>();
        foreach (var d in inputs)
        {
            var mc = (d.ModelCode ?? "").Trim();
            var sc = (d.SpecCode ?? "").Trim();
            var cc = (d.ColorCode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(mc))
                throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrderImportHQ_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
            if (string.IsNullOrWhiteSpace(sc))
                throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrderImportHQ_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
            if (string.IsNullOrWhiteSpace(cc))
                throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrderImportHQ_ColorCodeNullOrEmpty", "ColorCode không được rỗng.");
            if (!seen.Add($"{mc}|{sc}|{cc}"))
                throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrderImportHQ_DuplicateModelSpecColor", $"Trùng cặp Model/Spec/Color '{mc}/{sc}/{cc}'.", 409);

            list.Add(new MMSMnfPlOrderSpec
            {
                OrderNo = orderNo,
                ModelCode = mc,
                ModelName = d.ModelName?.Trim(),
                SpecCode = sc,
                SpecDescription = d.SpecDescription?.Trim(),
                ColorCode = cc,
                VIN_Color_Vn_Combined = d.VIN_Color_Vn_Combined?.Trim(),
                QtyOrdMonthN0 = d.QtyOrdMonthN0,
                QtyDeliveryMonthN0 = d.QtyDeliveryMonthN0,
                QtyMonthN0 = d.QtyMonthN0,
                QtyMonthN1 = d.QtyMonthN1,
                QtyMonthN2 = d.QtyMonthN2,
                QtyMonthN3 = d.QtyMonthN3,
                QtyRemain = d.QtyOrdMonthN0,
                OrderStatusSpec = MMSMnfPlOrderConst.Status.Pending,
                LogLUDTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    public async Task<MMSMnfPlOrder> CreateHQAsync(MMSMnfPlOrderCreateReq req, string user)
    {
        var orderNo = string.IsNullOrWhiteSpace(req.OrderNo) ? await GetSeqAsync() : req.OrderNo.Trim();
        if (await db.MMSMnfPlOrders.AsNoTracking().AnyAsync(x => x.OrderNo == orderNo))
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Save_HQ", $"Số đơn hàng '{orderNo}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var details = BuildSpecs(orderNo, req.Details, now, user);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new MMSMnfPlOrder
            {
                OrderNo = orderNo,
                OrdCategoryType = string.IsNullOrWhiteSpace(req.OrdCategoryType) ? "MTO" : req.OrdCategoryType.Trim(),
                OrdType = string.IsNullOrWhiteSpace(req.OrdType) ? MMSMnfPlOrderConst.OrdTypeConst.Monthly : req.OrdType.Trim(),
                OrdMonth = string.IsNullOrWhiteSpace(req.OrdMonth) ? DateTime.Today.ToString("yyyy-MM") : req.OrdMonth.Trim(),
                Remark = req.Remark?.Trim(),
                OrderStatus = MMSMnfPlOrderConst.Status.Pending,
                CreateDTime = now,
                CreateBy = user,
                LogLUDTime = now,
                LogLUBy = user,
                Details = details
            };
            db.MMSMnfPlOrders.Add(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByOrderNoAsync(orderNo))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<MMSMnfPlOrder> UpdateHQAsync(string orderNo, MMSMnfPlOrderUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(orderNo))
            throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrder_UpdateHQ_OrderNoNullOrEmpty", "Số đơn hàng (OrderNo) không được rỗng.");

        var key = orderNo.Trim();
        var entity = await db.MMSMnfPlOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Get_HQ", $"Không tìm thấy đơn hàng kế hoạch SX '{key}'.", 404);
        if (entity.OrderStatus != MMSMnfPlOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Save_HQ", $"Đơn hàng '{key}' đã ở trạng thái '{entity.OrderStatus}', không thể sửa.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(req.OrdType)) entity.OrdType = req.OrdType.Trim();
            if (!string.IsNullOrWhiteSpace(req.OrdMonth)) entity.OrdMonth = req.OrdMonth.Trim();
            if (req.Remark != null) entity.Remark = req.Remark.Trim();

            if (req.Details != null)
            {
                var nextDetails = BuildSpecs(key, req.Details, now, user);
                db.MMSMnfPlOrderSpecs.RemoveRange(entity.Details);
                entity.Details = nextDetails;
            }

            entity.LUDTime = now;
            entity.LUBy = user;
            entity.LogLUDTime = now;
            entity.LogLUBy = user;

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByOrderNoAsync(key))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<MMSMnfPlOrder> ApproveHQAsync(string orderNo, string user)
    {
        if (string.IsNullOrWhiteSpace(orderNo))
            throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrder_UpdateHQ_OrderNoNullOrEmpty", "Số đơn hàng không được rỗng.");

        var key = orderNo.Trim();
        var entity = await db.MMSMnfPlOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Get_HQ", $"Không tìm thấy đơn hàng '{key}'.", 404);
        if (entity.OrderStatus != MMSMnfPlOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Save_HQ", $"Đơn hàng '{key}' phải ở trạng thái P để duyệt.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.OrderStatus = MMSMnfPlOrderConst.Status.Approved;
            entity.ApprDate = now.Date;
            entity.ApprDTime = now;
            entity.LogLUDTime = now;
            entity.LogLUBy = user;
            foreach (var d in entity.Details)
            {
                d.OrderStatusSpec = MMSMnfPlOrderConst.Status.Approved;
                d.LogLUDTime = now;
                d.LogLUBy = user;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return entity;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteHQAsync(string orderNo, string user)
    {
        if (string.IsNullOrWhiteSpace(orderNo))
            throw new CarDomainException("ErridNDMSSales.MMSMnfPlOrder_DeleteHQ_OrderNoNullOrEmpty", "Số đơn hàng không được rỗng.");

        var key = orderNo.Trim();
        var entity = await db.MMSMnfPlOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Get_HQ", $"Không tìm thấy đơn hàng '{key}'.", 404);
        if (entity.OrderStatus != MMSMnfPlOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.MMS_MnfPl_Order_Save_HQ", $"Chỉ được xóa đơn hàng ở trạng thái P (hiện tại '{entity.OrderStatus}').", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.MMSMnfPlOrders.Remove(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(MMSMnfPlOrderSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchHQAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("MMS_MnfPl_Order");
        string[] headers = ["OrderNo", "OrdType", "OrdMonth", "CreateDTime", "OrderStatus", "Remark", "ApprDate", "OrdCategoryType"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.OrderNo;
            ws.Cells[r + 2, 2].Value = x.OrdType;
            ws.Cells[r + 2, 3].Value = x.OrdMonth;
            ws.Cells[r + 2, 4].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r + 2, 5].Value = x.OrderStatus;
            ws.Cells[r + 2, 6].Value = x.Remark ?? "";
            ws.Cells[r + 2, 7].Value = x.ApprDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r + 2, 8].Value = x.OrdCategoryType;
        }
        return pkg.GetAsByteArray();
    }
}
