using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Mng_ReportData_Month — port 1:1 MngReportDataMonthController.</summary>
public class MngReportDataMonthSearchFilter
{
    public string? KeyWord { get; set; } // LIKE RptName / FilePath
    public string? RptMonth { get; set; } // == (chuẩn hóa YYYY-MM-DD)
    public string? RptName { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MngReportDataMonthCreateReq
{
    public string RptMonth { get; set; } = "";
    public string RptName { get; set; } = "";
    public string? FilePath { get; set; }
    public string? FilePathDtl { get; set; }
}

public class MngReportDataMonthUpdateReq
{
    public string? RptName { get; set; }
    public string? FilePath { get; set; }
    public string? FilePathDtl { get; set; }
}

public interface IMngReportDataMonthService
{
    Task<PagedResult<MngReportDataMonth>> SearchAsync(MngReportDataMonthSearchFilter filter);
    Task<MngReportDataMonth?> GetByIdAsync(int id);
    Task<MngReportDataMonth> CreateHQAsync(MngReportDataMonthCreateReq req, string user);
    Task<MngReportDataMonth> UpdateHQAsync(int id, MngReportDataMonthUpdateReq req, string user);
    Task DeleteHQAsync(int id, string user);
    Task<byte[]> ExportExcelAsync(MngReportDataMonthSearchFilter filter);
}

public class MngReportDataMonthService(AppDbContext db) : IMngReportDataMonthService
{
    static MngReportDataMonthService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    private static string NormalizeDate(string? raw)
    {
        var s = (raw ?? "").Trim();
        if (string.IsNullOrWhiteSpace(s)) return "";
        if (s.Length == 7 && DateTime.TryParseExact(s + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ym))
            return ym.ToString("yyyy-MM-dd");
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt.ToString("yyyy-MM-dd");
        return s;
    }

    public async Task<PagedResult<MngReportDataMonth>> SearchAsync(MngReportDataMonthSearchFilter f)
    {
        var q = db.MngReportDataMonths.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.RptName, pat, "\\")
                || EF.Functions.Like(x.RptMonth, pat, "\\")
                || (x.FilePath != null && EF.Functions.Like(x.FilePath, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.RptMonth))
        {
            var rm = NormalizeDate(f.RptMonth);
            q = q.Where(x => x.RptMonth == rm);
        }
        if (!string.IsNullOrWhiteSpace(f.RptName))
        {
            var rn = f.RptName.Trim();
            q = q.Where(x => x.RptName == rn);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.RptMonth).ThenByDescending(x => x.AutoID)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MngReportDataMonth>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MngReportDataMonth?> GetByIdAsync(int id)
        => await db.MngReportDataMonths.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MngReportDataMonth> CreateHQAsync(MngReportDataMonthCreateReq req, string user)
    {
        var rptMonth = NormalizeDate(req.RptMonth);
        var rptName = (req.RptName ?? "").Trim();

        if (string.IsNullOrWhiteSpace(rptMonth) || string.IsNullOrWhiteSpace(rptName))
            throw new CarDomainException("ErrHTC.Mng_ReportData_MonthX_Mng_ReportData_MonthInvalid", "Tháng dữ liệu (RptMonth) và Tên dữ liệu (RptName) không được rỗng.");

        var now = DateTime.UtcNow;
        var nextAutoId = (await db.MngReportDataMonths.AsNoTracking().Select(x => (long?)x.AutoID).MaxAsync() ?? 0) + 1;

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new MngReportDataMonth
            {
                AutoID = nextAutoId,
                RptMonth = rptMonth,
                RptName = rptName,
                FilePath = req.FilePath?.Trim(),
                FilePathDtl = req.FilePathDtl?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.MngReportDataMonths.Add(entity);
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

    public async Task<MngReportDataMonth> UpdateHQAsync(int id, MngReportDataMonthUpdateReq req, string user)
    {
        var entity = await db.MngReportDataMonths.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            throw new CarDomainException("ErrHTC.Mng_ReportData_MonthX_Mng_ReportData_MonthNotFound", $"Không tìm thấy bản ghi dữ liệu tháng ID={id}.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.RptName != null) entity.RptName = req.RptName.Trim();
            if (req.FilePath != null) entity.FilePath = req.FilePath.Trim();
            if (req.FilePathDtl != null) entity.FilePathDtl = req.FilePathDtl.Trim();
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

    public async Task DeleteHQAsync(int id, string user)
    {
        var entity = await db.MngReportDataMonths.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null)
            throw new CarDomainException("ErrHTC.Mng_ReportData_MonthX_Mng_ReportData_MonthNotFound", $"Không tìm thấy bản ghi dữ liệu tháng ID={id}.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.MngReportDataMonths.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(MngReportDataMonthSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Mng_ReportData_Month");
        string[] headers = ["STT", "AutoID", "RptMonth", "RptName", "FilePath", "FilePathDtl", "LogLUDateTime", "LogLUBy"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.AutoID;
            ws.Cells[r, 3].Value = x.RptMonth;
            ws.Cells[r, 4].Value = x.RptName;
            ws.Cells[r, 5].Value = x.FilePath;
            ws.Cells[r, 6].Value = x.FilePathDtl;
            ws.Cells[r, 7].Value = x.LogLUDateTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 8].Value = x.LogLUBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
