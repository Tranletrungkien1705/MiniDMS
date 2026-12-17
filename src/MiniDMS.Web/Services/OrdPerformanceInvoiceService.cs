using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Ord_PerformanceInvoice — port 1:1 OrdPerformanceInvoiceController.SearchHQ.</summary>
public class OrdPerformanceInvoiceSearchFilter
{
    public string? RefNo { get; set; }            // LIKE
    public string? OrderMonth { get; set; }       // IN
    public string? ProductionMonth { get; set; }  // IN
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? OrderMonthFrom { get; set; }   // >=
    public string? OrderMonthTo { get; set; }     // <=
    public string? WorkOrderNo { get; set; }      // LIKE on Details
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class OrdPIDetailInput
{
    public string LCTemp { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public string WorkOrderNo { get; set; } = "";
    public string PortCode { get; set; } = "";
    public string PlantCode { get; set; } = "";
    public int Quantity { get; set; } = 1;
    public string? ContractNo { get; set; }
}

public class OrdPerformanceInvoiceCreateReq
{
    public string RefNo { get; set; } = "";
    public string OrderMonth { get; set; } = "";
    public string ProductionMonth { get; set; } = "";
    public string? ExpectedMonth { get; set; }
    public string FlagAutoPL { get; set; } = CarVinConst.Flag.Inactive;
    public List<OrdPIDetailInput> Details { get; set; } = [];
}

public class OrdPerformanceInvoiceUpdateReq
{
    public string? OrderMonth { get; set; }
    public string? ProductionMonth { get; set; }
    public string? ExpectedMonth { get; set; }
    public string? FlagAutoPL { get; set; }
    public List<OrdPIDetailInput>? Details { get; set; }
}

public interface IOrdPerformanceInvoiceService
{
    Task<PagedResult<OrdPerformanceInvoice>> SearchAsync(OrdPerformanceInvoiceSearchFilter filter);
    Task<OrdPerformanceInvoice?> GetByIdAsync(int id);
    Task<OrdPerformanceInvoice?> GetByRefNoAsync(string refNo);
    Task<OrdPerformanceInvoice> CreateHQAsync(OrdPerformanceInvoiceCreateReq req, string user);
    Task<OrdPerformanceInvoice> UpdateHQAsync(string refNo, OrdPerformanceInvoiceUpdateReq req, string user);
    Task DeleteDtlHQAsync(string refNo, string workOrderNo, string specCode, string colorCode, string user);
    Task DeleteHQAsync(string refNo, string user);
    Task<byte[]> ExportExcelAsync(OrdPerformanceInvoiceSearchFilter filter);
}

public class OrdPerformanceInvoiceService(AppDbContext db) : IOrdPerformanceInvoiceService
{
    static OrdPerformanceInvoiceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<OrdPerformanceInvoice>> SearchAsync(OrdPerformanceInvoiceSearchFilter f)
    {
        var q = db.OrdPerformanceInvoices.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.RefNo))
        {
            var pat = $"%{EscapeLike(f.RefNo.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.RefNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrderMonth))
        {
            var ms = f.OrderMonth.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (ms.Length > 0) q = q.Where(x => ms.Contains(x.OrderMonth));
        }
        if (!string.IsNullOrWhiteSpace(f.ProductionMonth))
        {
            var ms = f.ProductionMonth.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (ms.Length > 0) q = q.Where(x => ms.Contains(x.ProductionMonth));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.OrderMonthFrom))
        {
            var om = f.OrderMonthFrom.Trim();
            q = q.Where(x => string.Compare(x.OrderMonth, om) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.OrderMonthTo))
        {
            var om = f.OrderMonthTo.Trim();
            q = q.Where(x => string.Compare(x.OrderMonth, om) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.WorkOrderNo))
        {
            var pat = $"%{EscapeLike(f.WorkOrderNo.Trim())}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.WorkOrderNo, pat, "\\")));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<OrdPerformanceInvoice>(items, total, idx, size);
    }

    public Task<OrdPerformanceInvoice?> GetByIdAsync(int id)
        => db.OrdPerformanceInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<OrdPerformanceInvoice?> GetByRefNoAsync(string refNo)
    {
        var k = (refNo ?? "").Trim();
        return db.OrdPerformanceInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.RefNo == k);
    }

    public async Task<OrdPerformanceInvoice> CreateHQAsync(OrdPerformanceInvoiceCreateReq req, string user)
    {
        var refNo = (req.RefNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(refNo))
            throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_RefNoNullOrEmpty", "Số RefNo không được trống.");
        if (string.IsNullOrWhiteSpace(req.OrderMonth))
            throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_OrderMonthNullOrEmpty", "Tháng đặt hàng (OrderMonth) không được trống.");
        if (string.IsNullOrWhiteSpace(req.ProductionMonth))
            throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_ProductionMonthNullOrEmpty", "Tháng sản xuất (ProductionMonth) không được trống.");
        if (await db.OrdPerformanceInvoices.AnyAsync(x => x.RefNo == refNo))
            throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_CheckDB_RefNoExist", $"Số RefNo '{refNo}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailNullOrEmpty", "Danh sách chi tiết PI không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var master = new OrdPerformanceInvoice
            {
                RefNo = refNo,
                OrderMonth = req.OrderMonth.Trim(),
                ProductionMonth = req.ProductionMonth.Trim(),
                ExpectedMonth = req.ExpectedMonth?.Trim(),
                FlagAutoPL = req.FlagAutoPL == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive,
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };

            AddDetails(master, req.Details);
            await CheckCrossPIAsync(master);
            db.OrdPerformanceInvoices.Add(master);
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

    public async Task<OrdPerformanceInvoice> UpdateHQAsync(string refNo, OrdPerformanceInvoiceUpdateReq req, string user)
    {
        var k = (refNo ?? "").Trim();
        var master = await db.OrdPerformanceInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.RefNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_CheckDB_RefNoNotFound", $"Không tìm thấy Performance Invoice '{k}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.OrderMonth != null) master.OrderMonth = req.OrderMonth.Trim();
            if (req.ProductionMonth != null) master.ProductionMonth = req.ProductionMonth.Trim();
            if (req.ExpectedMonth != null) master.ExpectedMonth = req.ExpectedMonth.Trim();
            if (req.FlagAutoPL != null) master.FlagAutoPL = req.FlagAutoPL == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive;

            if (req.Details != null)
            {
                if (req.Details.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_Create_TableDetailBeBlank", "Danh sách chi tiết PI không được trống.");
                db.OrdPerformanceInvoiceDetails.RemoveRange(master.Details);
                master.Details.Clear();
                AddDetails(master, req.Details);
                await CheckCrossPIAsync(master);
            }

            master.LogLUDateTime = DateTime.UtcNow;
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

    public async Task DeleteDtlHQAsync(string refNo, string workOrderNo, string specCode, string colorCode, string user)
    {
        var k = (refNo ?? "").Trim();
        var master = await db.OrdPerformanceInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.RefNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_CheckDB_RefNoNotFound", $"Không tìm thấy Performance Invoice '{k}'.", 404);
        var dtl = master.Details.FirstOrDefault(d => d.WorkOrderNo == workOrderNo && d.SpecCode == specCode && d.ColorCode == colorCode)
            ?? throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceDeleteDtlHQ_DetailNullOrEmpty", "Không tìm thấy dòng chi tiết PI cần xóa.", 404);
        if (master.Details.Count <= 1)
            throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceDeleteDtlHQ_DetailCountInvalid", "Không thể xóa dòng cuối cùng của PI (hãy xóa cả PI).", 409);

        var hasCtrRef = await db.CtContractOverseaDetails.AsNoTracking().AnyAsync(c =>
            c.RefNo == k && c.SpecCode == specCode && c.ColorCode == colorCode);
        if (hasCtrRef)
            throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoiceDetail_SaveMulti_CannotDelRefToContract", "Dòng chi tiết PI đã tham chiếu hợp đồng ngoại, không được xóa.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            master.Details.Remove(dtl);
            db.OrdPerformanceInvoiceDetails.Remove(dtl);
            master.LogLUDateTime = DateTime.UtcNow;
            master.LogLUBy = user;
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

    public async Task DeleteHQAsync(string refNo, string user)
    {
        var k = (refNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_DeleteHQ_RefNoNullOrEmpty", "Số RefNo không được trống.");
        var master = await db.OrdPerformanceInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.RefNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_CheckDB_RefNoNotFound", $"Không tìm thấy Performance Invoice '{k}'.", 404);

        var referenced = await db.CtContractOverseaDetails.AsNoTracking().AnyAsync(d => d.RefNo == k);
        if (referenced)
            throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_Delete_ExistRefToContract", $"PI '{k}' đang được tham chiếu bởi hợp đồng ngoại.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.OrdPerformanceInvoices.Remove(master);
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

    private static void AddDetails(OrdPerformanceInvoice master, List<OrdPIDetailInput> details)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in details)
        {
            if (string.IsNullOrWhiteSpace(d.LCTemp))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailLCTempNullOrEmpty", "LCTemp không được trống.");
            if (string.IsNullOrWhiteSpace(d.SpecCode))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailSpecCodeNullOrEmpty", "SpecCode không được trống.");
            if (string.IsNullOrWhiteSpace(d.ModelCode))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailModelCodeNullOrEmpty", "ModelCode không được trống.");
            if (string.IsNullOrWhiteSpace(d.ColorCode))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailColorCodeNullOrEmpty", "ColorCode không được trống.");
            if (string.IsNullOrWhiteSpace(d.WorkOrderNo))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailWorkOrderNoNullOrEmpty", "WorkOrderNo không được trống.");
            if (string.IsNullOrWhiteSpace(d.PortCode))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailPortCodeNullOrEmpty", "PortCode không được trống.");
            if (string.IsNullOrWhiteSpace(d.PlantCode))
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailPlantCodeNullOrEmpty", "PlantCode không được trống.");
            if (d.Quantity <= 0)
                throw new CarDomainException("ErridNDMSSales.OrdPerformanceInvoiceCreateHQ_DetailQuantityInvalid", "Số lượng phải lớn hơn 0.");

            var key = $"{master.RefNo}|{d.LCTemp.Trim()}|{d.SpecCode.Trim()}|{d.ModelCode.Trim()}|{d.ColorCode.Trim()}";
            if (!seen.Add(key))
                throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_Create_DuplicateKeyDetail", $"Trùng chi tiết '{key}'.");

            master.Details.Add(new OrdPerformanceInvoiceDetail
            {
                RefNo = master.RefNo,
                LCTemp = d.LCTemp.Trim(),
                SpecCode = d.SpecCode.Trim(),
                ModelCode = d.ModelCode.Trim(),
                ColorCode = d.ColorCode.Trim(),
                WorkOrderNo = d.WorkOrderNo.Trim(),
                PortCode = d.PortCode.Trim(),
                PlantCode = d.PlantCode.Trim(),
                Quantity = d.Quantity,
                OrderMonth = master.OrderMonth,
                ProductionMonth = master.ProductionMonth,
                ContractNo = d.ContractNo?.Trim()
            });
        }
    }

    private async Task CheckCrossPIAsync(OrdPerformanceInvoice master)
    {
        var workOrders = master.Details.Select(d => d.WorkOrderNo).Distinct().ToList();
        if (workOrders.Count > 0)
        {
            var conflictWo = await db.OrdPerformanceInvoiceDetails.AsNoTracking()
                .AnyAsync(d => d.RefNo != master.RefNo && workOrders.Contains(d.WorkOrderNo));
            if (conflictWo)
                throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_Check_OtherPIButSameWorkOrderNo", "Tồn tại WorkOrderNo đã thuộc một Performance Invoice khác.", 409);
        }

        var lcs = master.Details.Select(d => d.LCTemp).Distinct().ToList();
        if (lcs.Count > 0 && !string.IsNullOrWhiteSpace(master.ProductionMonth))
        {
            var conflictPmLc = await db.OrdPerformanceInvoiceDetails.AsNoTracking()
                .AnyAsync(d => d.RefNo != master.RefNo && d.ProductionMonth == master.ProductionMonth && lcs.Contains(d.LCTemp));
            if (conflictPmLc)
                throw new CarDomainException("ErridNDMSSales.Ord_PerformanceInvoice_Check_OtherPIButSameSetPMAndLC", "Tồn tại cùng ProductionMonth và LCTemp trên một Performance Invoice khác.", 409);
        }
    }

    public async Task<byte[]> ExportExcelAsync(OrdPerformanceInvoiceSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Ord_PerformanceInvoice");
        string[] headers = ["RefNo", "Tháng ĐH", "Tháng SX", "Auto PL", "Số dòng", "Tổng SL", "Ngày tạo"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.RefNo;
            ws.Cells[r, 2].Value = x.OrderMonth;
            ws.Cells[r, 3].Value = x.ProductionMonth;
            ws.Cells[r, 4].Value = x.FlagAutoPL;
            ws.Cells[r, 5].Value = x.Details.Count;
            ws.Cells[r, 6].Value = x.Details.Sum(d => d.Quantity);
            ws.Cells[r, 7].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
