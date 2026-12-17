using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Ord_OrderPlan_HTMV — port 1:1 OrdOrderPlanHTMVController.Search.</summary>
public class OrdOrderPlanHTMVSearchFilter
{
    public string? OrderPlanNo { get; set; } // =
    public string? FlagIsMonth { get; set; } // = (1=Tháng, 0=Tuần)
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class OrdOrderPlanHTMVDetailInput
{
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public int QtyBOApp { get; set; }
    public int QtySalesOrderP { get; set; }
    public int QtyStock { get; set; }
    public int QtyBOHTMV { get; set; }
    public int QtyStockDealer { get; set; }
    public int QtySalesOrderPlan { get; set; }
    public int QtySalesOrder { get; set; }
    public int QtyHTMVApp { get; set; }
}

public class OrdOrderPlanHTMVCreateReq
{
    public string OrderPlanNo { get; set; } = "";
    public DateTime PeriodDate { get; set; } = DateTime.Today;
    public string FlagIsMonth { get; set; } = CarVinConst.Flag.Active;
    public List<OrdOrderPlanHTMVDetailInput> Details { get; set; } = [];
}

public class OrdOrderPlanHTMVUpdateReq
{
    public DateTime? PeriodDate { get; set; }
    public string? FlagIsMonth { get; set; }
    public List<OrdOrderPlanHTMVDetailInput>? Details { get; set; }
}

public interface IOrdOrderPlanHTMVService
{
    Task<PagedResult<OrdOrderPlanHTMV>> SearchAsync(OrdOrderPlanHTMVSearchFilter filter);
    Task<OrdOrderPlanHTMV?> GetByIdAsync(int id);
    Task<OrdOrderPlanHTMV?> GetByCodeAsync(string orderPlanNo);
    Task<OrdOrderPlanHTMV> CreateHQAsync(OrdOrderPlanHTMVCreateReq req, string user);
    Task<OrdOrderPlanHTMV> UpdateHQAsync(string orderPlanNo, OrdOrderPlanHTMVUpdateReq req, string user);
    Task DeleteHQAsync(string orderPlanNo, string user);
    Task<byte[]> ExportExcelAsync(OrdOrderPlanHTMVSearchFilter filter);
}

public class OrdOrderPlanHTMVService(AppDbContext db) : IOrdOrderPlanHTMVService
{
    static OrdOrderPlanHTMVService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<OrdOrderPlanHTMV>> SearchAsync(OrdOrderPlanHTMVSearchFilter f)
    {
        var q = db.OrdOrderPlanHTMVs.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.OrderPlanNo))
        {
            var k = f.OrderPlanNo.Trim();
            q = q.Where(x => x.OrderPlanNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagIsMonth))
        {
            var k = f.FlagIsMonth.Trim();
            q = q.Where(x => x.FlagIsMonth == k);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.PeriodDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<OrdOrderPlanHTMV>(items, total, idx, size);
    }

    public Task<OrdOrderPlanHTMV?> GetByIdAsync(int id)
        => db.OrdOrderPlanHTMVs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<OrdOrderPlanHTMV?> GetByCodeAsync(string orderPlanNo)
    {
        var k = (orderPlanNo ?? "").Trim();
        return db.OrdOrderPlanHTMVs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderPlanNo == k);
    }

    public async Task<OrdOrderPlanHTMV> CreateHQAsync(OrdOrderPlanHTMVCreateReq req, string user)
    {
        var code = (req.OrderPlanNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_OrderPlanNoNotFound", "Mã kế hoạch (OrderPlanNo) không được trống.");
        if (await db.OrdOrderPlanHTMVs.AnyAsync(x => x.OrderPlanNo == code))
            throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Create", $"Kế hoạch '{code}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_Ord_OrderPlan_HTMVDetailTblNotFound", "Danh sách chi tiết kế hoạch không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var master = new OrdOrderPlanHTMV
            {
                OrderPlanNo = code,
                PeriodDate = req.PeriodDate,
                FlagIsMonth = req.FlagIsMonth == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active,
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };

            AddDetails(master, req.Details, user, now);
            db.OrdOrderPlanHTMVs.Add(master);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<OrdOrderPlanHTMV> UpdateHQAsync(string orderPlanNo, OrdOrderPlanHTMVUpdateReq req, string user)
    {
        var k = (orderPlanNo ?? "").Trim();
        var master = await db.OrdOrderPlanHTMVs.Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderPlanNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_OrderPlanNoNotFound", $"Không tìm thấy kế hoạch đặt hàng '{k}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            if (req.PeriodDate.HasValue) master.PeriodDate = req.PeriodDate.Value;
            if (req.FlagIsMonth != null) master.FlagIsMonth = req.FlagIsMonth == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;

            if (req.Details != null)
            {
                if (req.Details.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_Ord_OrderPlan_HTMVDetailTblInvalid", "Danh sách chi tiết không được trống.");
                db.OrdOrderPlanHTMVDetails.RemoveRange(master.Details);
                master.Details.Clear();
                AddDetails(master, req.Details, user, now);
            }

            master.UpdateDTime = now;
            master.UpdateBy = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteHQAsync(string orderPlanNo, string user)
    {
        var k = (orderPlanNo ?? "").Trim();
        var master = await db.OrdOrderPlanHTMVs.Include(x => x.Details).FirstOrDefaultAsync(x => x.OrderPlanNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_OrderPlanNoNotFound", $"Không tìm thấy kế hoạch '{k}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.OrdOrderPlanHTMVs.Remove(master);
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

    private static void AddDetails(OrdOrderPlanHTMV master, List<OrdOrderPlanHTMVDetailInput> details, string user, DateTime now)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in details)
        {
            var spec = (d.SpecCode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(spec))
                throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_SpecCodeNotFound", "SpecCode không được trống.");
            if (!seen.Add(spec))
                throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_Ord_OrderPlan_HTMVDetailTblInvalid", $"SpecCode '{spec}' bị trùng.");
            if (d.QtySalesOrderPlan < 0 || d.QtySalesOrder < 0 || d.QtyHTMVApp < 0)
                throw new CarDomainException("ErridNDMSSales.Ord_OrderPlan_HTMV_Update_Input_InvalidValue", "Số lượng đặt hàng không được âm.");

            master.Details.Add(new OrdOrderPlanHTMVDetail
            {
                OrderPlanNo = master.OrderPlanNo,
                SpecCode = spec,
                ModelCode = d.ModelCode?.Trim() ?? "",
                ModelName = d.ModelName?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                QtyBOApp = d.QtyBOApp,
                QtySalesOrderP = d.QtySalesOrderP,
                QtyStock = d.QtyStock,
                QtyBOHTMV = d.QtyBOHTMV,
                QtyStockDealer = d.QtyStockDealer,
                QtySalesOrderPlan = d.QtySalesOrderPlan,
                QtySalesOrder = d.QtySalesOrder,
                QtyHTMVApp = d.QtyHTMVApp,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
    }

    public async Task<byte[]> ExportExcelAsync(OrdOrderPlanHTMVSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Ord_OrderPlan_HTMV");
        string[] headers = ["Mã KH", "Loại kỳ", "Ngày kỳ", "Số Spec", "Tổng dự báo", "Tổng ĐH", "HTMV xác nhận"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.OrderPlanNo;
            ws.Cells[r, 2].Value = x.FlagIsMonth == "1" ? "Tháng" : "Tuần";
            ws.Cells[r, 3].Value = x.PeriodDate.ToString("yyyy-MM-dd");
            ws.Cells[r, 4].Value = x.Details.Count;
            ws.Cells[r, 5].Value = x.Details.Sum(d => d.QtySalesOrderPlan);
            ws.Cells[r, 6].Value = x.Details.Sum(d => d.QtySalesOrder);
            ws.Cells[r, 7].Value = x.Details.Sum(d => d.QtyHTMVApp);
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
