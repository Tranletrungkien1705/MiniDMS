using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DLR_CtmVisit — port 1:1 DlrCtmVisitController.</summary>
public class DlrCtmVisitSearchFilter
{
    public string? KeyWord { get; set; } // LIKE CtmVisitCode / ModelCode / DealerCode
    public string? DealerCode { get; set; } // ==
    public string? Gender { get; set; } // == (0/1/2)
    public string? ModelCode { get; set; } // ==
    public DateTime? VisitDateFrom { get; set; }
    public DateTime? VisitDateTo { get; set; }
    public string? FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrCtmVisitCreateReq
{
    public string DealerCode { get; set; } = "";
    public string CtmVisitCode { get; set; } = "";
    public string Gender { get; set; } = DlrCtmVisitConst.Gender.Male;
    public string? RangeAgeCode { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? VisitDTime { get; set; }
}

public class DlrCtmVisitUpdateReq
{
    public string? Gender { get; set; }
    public string? RangeAgeCode { get; set; }
    public string? ModelCode { get; set; }
    public string? FlagActive { get; set; }
}

public interface IDlrCtmVisitService
{
    Task<PagedResult<DlrCtmVisit>> SearchAsync(DlrCtmVisitSearchFilter filter);
    Task<DlrCtmVisit?> GetByIdAsync(int id);
    Task<DlrCtmVisit?> GetByKeyAsync(string dealerCode, string ctmVisitCode);
    Task<DlrCtmVisit> CreateDLAsync(DlrCtmVisitCreateReq req, string user);
    Task<DlrCtmVisit> UpdateAsync(string dealerCode, string ctmVisitCode, DlrCtmVisitUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string ctmVisitCode, string user);
    Task<byte[]> ExportExcelAsync(DlrCtmVisitSearchFilter filter);
}

public class DlrCtmVisitService(AppDbContext db) : IDlrCtmVisitService
{
    static DlrCtmVisitService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<DlrCtmVisit>> SearchAsync(DlrCtmVisitSearchFilter f)
    {
        var q = db.DlrCtmVisits.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CtmVisitCode, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\")
                || (x.ModelCode != null && EF.Functions.Like(x.ModelCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.Gender))
        {
            var g = f.Gender.Trim();
            q = q.Where(x => x.Gender == g);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(x => x.ModelCode == mc);
        }
        if (f.VisitDateFrom.HasValue)
        {
            var from = f.VisitDateFrom.Value.Date;
            q = q.Where(x => x.VisitDTime >= from);
        }
        if (f.VisitDateTo.HasValue)
        {
            var to = f.VisitDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.VisitDTime < to);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.VisitDTime).ThenBy(x => x.CtmVisitCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<DlrCtmVisit>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<DlrCtmVisit?> GetByIdAsync(int id)
        => await db.DlrCtmVisits.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<DlrCtmVisit?> GetByKeyAsync(string dealerCode, string ctmVisitCode)
    {
        var dc = dealerCode.Trim();
        var cv = ctmVisitCode.Trim();
        return await db.DlrCtmVisits.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == dc && x.CtmVisitCode == cv);
    }

    public async Task<DlrCtmVisit> CreateDLAsync(DlrCtmVisitCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        var ctmVisitCode = (req.CtmVisitCode ?? "").Trim();
        var gender = (req.Gender ?? "").Trim();

        if (string.IsNullOrWhiteSpace(ctmVisitCode) || ctmVisitCode.Length < 3)
            throw new CarDomainException("ErridNDMSSales.DlrCtmVisit_Create_Input_CtmVisitCodeIsNullOrEmpty", "Mã lượt khách ghé thăm (CtmVisitCode) không hợp lệ.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DLR_CtmVisit_Create_DL", "Mã đại lý (DealerCode) không được rỗng.");
        if (gender != DlrCtmVisitConst.Gender.Male && gender != DlrCtmVisitConst.Gender.FeMale && gender != DlrCtmVisitConst.Gender.Other)
            throw new CarDomainException("ErridNDMSSales.DlrCtmVisit_Create_Input_GenderInvalid", $"Giới tính '{gender}' không hợp lệ (chỉ chấp nhận 0/1/2).");

        if (await db.DlrCtmVisits.AsNoTracking().AnyAsync(x => x.DealerCode == dealerCode && x.CtmVisitCode == ctmVisitCode))
            throw new CarDomainException("ErridNDMSSales.DLR_CtmVisit_CheckDB_CtmVisitCodeFound", $"Lượt khách '{ctmVisitCode}' của đại lý '{dealerCode}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new DlrCtmVisit
            {
                DealerCode = dealerCode,
                CtmVisitCode = ctmVisitCode,
                Gender = gender,
                RangeAgeCode = req.RangeAgeCode?.Trim(),
                ModelCode = req.ModelCode?.Trim(),
                VisitDTime = req.VisitDTime ?? now,
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.DlrCtmVisits.Add(entity);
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

    public async Task<DlrCtmVisit> UpdateAsync(string dealerCode, string ctmVisitCode, DlrCtmVisitUpdateReq req, string user)
    {
        var dc = (dealerCode ?? "").Trim();
        var cv = (ctmVisitCode ?? "").Trim();
        var entity = await db.DlrCtmVisits.FirstOrDefaultAsync(x => x.DealerCode == dc && x.CtmVisitCode == cv);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DLR_CtmVisit_CheckDB_CtmVisitCodeNotFound", $"Không tìm thấy lượt khách '{cv}' của đại lý '{dc}'.", 404);

        if (req.Gender != null)
        {
            var g = req.Gender.Trim();
            if (g != DlrCtmVisitConst.Gender.Male && g != DlrCtmVisitConst.Gender.FeMale && g != DlrCtmVisitConst.Gender.Other)
                throw new CarDomainException("ErridNDMSSales.DlrCtmVisit_Create_Input_GenderInvalid", $"Giới tính '{g}' không hợp lệ.");
            entity.Gender = g;
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.RangeAgeCode != null) entity.RangeAgeCode = req.RangeAgeCode.Trim();
            if (req.ModelCode != null) entity.ModelCode = req.ModelCode.Trim();
            if (req.FlagActive != null) entity.FlagActive = req.FlagActive.Trim();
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

    public async Task DeleteAsync(string dealerCode, string ctmVisitCode, string user)
    {
        var dc = (dealerCode ?? "").Trim();
        var cv = (ctmVisitCode ?? "").Trim();
        var entity = await db.DlrCtmVisits.FirstOrDefaultAsync(x => x.DealerCode == dc && x.CtmVisitCode == cv);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DLR_CtmVisit_CheckDB_CtmVisitCodeNotFound", $"Không tìm thấy lượt khách '{cv}' của đại lý '{dc}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.DlrCtmVisits.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(DlrCtmVisitSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DLR_CtmVisit");
        string[] headers = ["STT", "DealerCode", "CtmVisitCode", "Gender", "RangeAgeCode", "ModelCode", "VisitDTime", "FlagActive", "CreatedBy"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.CtmVisitCode;
            ws.Cells[r, 4].Value = x.Gender;
            ws.Cells[r, 5].Value = x.RangeAgeCode;
            ws.Cells[r, 6].Value = x.ModelCode;
            ws.Cells[r, 7].Value = x.VisitDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 8].Value = x.FlagActive;
            ws.Cells[r, 9].Value = x.CreatedBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
