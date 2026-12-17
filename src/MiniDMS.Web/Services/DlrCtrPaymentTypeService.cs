using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DlrCtr_PaymentType — port 1:1 DlrCtrPaymentTypeController.</summary>
public class DlrCtrPaymentTypeSearchFilter
{
    public string? KeyWord { get; set; } // LIKE DCPType / DCPTypeName
    public string? DCPType { get; set; } // ==
    public string? FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrCtrPaymentTypeCreateReq
{
    public string DCPType { get; set; } = "";
    public string DCPTypeName { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
    public string? Remark { get; set; }
}

public class DlrCtrPaymentTypeUpdateReq
{
    public string? DCPTypeName { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public interface IDlrCtrPaymentTypeService
{
    Task<PagedResult<DlrCtrPaymentType>> SearchAsync(DlrCtrPaymentTypeSearchFilter filter);
    Task<List<DlrCtrPaymentType>> GetAllActiveAsync();
    Task<DlrCtrPaymentType?> GetByIdAsync(int id);
    Task<DlrCtrPaymentType?> GetByCodeAsync(string dcpType);
    Task<DlrCtrPaymentType> CreateAsync(DlrCtrPaymentTypeCreateReq req, string user);
    Task<DlrCtrPaymentType> UpdateAsync(string dcpType, DlrCtrPaymentTypeUpdateReq req, string user);
    Task DeleteAsync(string dcpType, string user);
    Task<byte[]> ExportExcelAsync(DlrCtrPaymentTypeSearchFilter filter);
}

public class DlrCtrPaymentTypeService(AppDbContext db) : IDlrCtrPaymentTypeService
{
    static DlrCtrPaymentTypeService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<DlrCtrPaymentType>> SearchAsync(DlrCtrPaymentTypeSearchFilter f)
    {
        var q = db.DlrCtrPaymentTypes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DCPType, pat, "\\")
                || EF.Functions.Like(x.DCPTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DCPType))
        {
            var code = f.DCPType.Trim();
            q = q.Where(x => x.DCPType == code);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DCPType)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<DlrCtrPaymentType>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<DlrCtrPaymentType>> GetAllActiveAsync()
        => await db.DlrCtrPaymentTypes.AsNoTracking()
            .Where(x => x.FlagActive == "1")
            .OrderBy(x => x.DCPType)
            .ToListAsync();

    public async Task<DlrCtrPaymentType?> GetByIdAsync(int id)
        => await db.DlrCtrPaymentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<DlrCtrPaymentType?> GetByCodeAsync(string dcpType)
    {
        var code = dcpType.Trim();
        return await db.DlrCtrPaymentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.DCPType == code);
    }

    public async Task<DlrCtrPaymentType> CreateAsync(DlrCtrPaymentTypeCreateReq req, string user)
    {
        var code = (req.DCPType ?? "").Trim();
        var name = (req.DCPTypeName ?? "").Trim();

        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new CarDomainException("ErridNDMSSales.DlrCtr_PaymentType_Get", "Mã và tên phương thức thanh toán (DCPType, DCPTypeName) không được rỗng.");

        if (await db.DlrCtrPaymentTypes.AsNoTracking().AnyAsync(x => x.DCPType == code))
            throw new CarDomainException("ErridNDMSSales.DlrCtr_PaymentType_CheckDB_PaymentTypeExist", $"Phương thức thanh toán '{code}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new DlrCtrPaymentType
            {
                DCPType = code,
                DCPTypeName = name,
                FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
                Remark = req.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.DlrCtrPaymentTypes.Add(entity);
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

    public async Task<DlrCtrPaymentType> UpdateAsync(string dcpType, DlrCtrPaymentTypeUpdateReq req, string user)
    {
        var code = (dcpType ?? "").Trim();
        var entity = await db.DlrCtrPaymentTypes.FirstOrDefaultAsync(x => x.DCPType == code);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DlrCtr_PaymentType_CheckDB_PaymentTypeNotFound", $"Không tìm thấy phương thức thanh toán '{code}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DCPTypeName != null) entity.DCPTypeName = req.DCPTypeName.Trim();
            if (req.FlagActive != null) entity.FlagActive = req.FlagActive.Trim();
            if (req.Remark != null) entity.Remark = req.Remark.Trim();
            entity.LogLUDateTime = DateTime.UtcNow;
            entity.LogLUBy = user;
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

    public async Task DeleteAsync(string dcpType, string user)
    {
        var code = (dcpType ?? "").Trim();
        var entity = await db.DlrCtrPaymentTypes.FirstOrDefaultAsync(x => x.DCPType == code);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DlrCtr_PaymentType_CheckDB_PaymentTypeNotFound", $"Không tìm thấy phương thức thanh toán '{code}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.DlrCtrPaymentTypes.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(DlrCtrPaymentTypeSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DlrCtr_PaymentType");
        string[] headers = ["STT", "DCPType", "DCPTypeName", "FlagActive", "Remark", "LogLUBy"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.DCPType;
            ws.Cells[r, 3].Value = x.DCPTypeName;
            ws.Cells[r, 4].Value = x.FlagActive;
            ws.Cells[r, 5].Value = x.Remark;
            ws.Cells[r, 6].Value = x.LogLUBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
