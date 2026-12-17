using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Map_SG_SU — port 1:1 MapSGSUController.</summary>
public class MapSGSUSearchFilter
{
    public string? KeyWord { get; set; } // LIKE GroupCode / UserCode / su_UserName
    public string? GroupCode { get; set; } // ==
    public string? UserCode { get; set; } // ==
    public string? PartnerCode { get; set; } // ==
    public string? sg_FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MapSGSUItemInput
{
    public string UserCode { get; set; } = "";
    public string? su_UserName { get; set; }
    public string? PartnerCode { get; set; } = "WEBHTC";
}

public class MapSGSUSaveGroupReq
{
    public string GroupCode { get; set; } = "";
    public string? sg_GroupName { get; set; }
    public string? sg_FlagActive { get; set; } = "1";
    public List<MapSGSUItemInput> Items { get; set; } = [];
}

public interface IMapSGSUService
{
    Task<PagedResult<MapSGSU>> SearchAsync(MapSGSUSearchFilter filter);
    Task<MapSGSU?> GetByIdAsync(int id);
    Task<List<MapSGSU>> GetByGroupCodeAsync(string groupCode);
    Task<List<MapSGSU>> SaveForGroupAsync(MapSGSUSaveGroupReq req, string user);
    Task DeleteAsync(string groupCode, string userCode, string user);
    Task<byte[]> ExportExcelAsync(MapSGSUSearchFilter filter);
}

public class MapSGSUService(AppDbContext db) : IMapSGSUService
{
    static MapSGSUService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<MapSGSU>> SearchAsync(MapSGSUSearchFilter f)
    {
        var q = db.MapSGSUs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.GroupCode, pat, "\\")
                || EF.Functions.Like(x.UserCode, pat, "\\")
                || (x.su_UserName != null && EF.Functions.Like(x.su_UserName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.GroupCode)) { var g = f.GroupCode.Trim(); q = q.Where(x => x.GroupCode == g); }
        if (!string.IsNullOrWhiteSpace(f.UserCode)) { var u = f.UserCode.Trim(); q = q.Where(x => x.UserCode == u); }
        if (!string.IsNullOrWhiteSpace(f.PartnerCode)) { var p = f.PartnerCode.Trim(); q = q.Where(x => x.PartnerCode == p); }
        if (!string.IsNullOrWhiteSpace(f.sg_FlagActive)) { var fa = f.sg_FlagActive.Trim(); q = q.Where(x => x.sg_FlagActive == fa); }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GroupCode).ThenBy(x => x.UserCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MapSGSU>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MapSGSU?> GetByIdAsync(int id)
        => await db.MapSGSUs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<List<MapSGSU>> GetByGroupCodeAsync(string groupCode)
    {
        var g = (groupCode ?? "").Trim();
        return await db.MapSGSUs.AsNoTracking()
            .Where(x => x.GroupCode == g)
            .OrderBy(x => x.UserCode)
            .ToListAsync();
    }

    public async Task<List<MapSGSU>> SaveForGroupAsync(MapSGSUSaveGroupReq req, string user)
    {
        var groupCode = (req.GroupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(groupCode))
            throw new CarDomainException("ErridNDMSSales.Map_SG_SU_Save_InvalidInput", "Mã nhóm người dùng (GroupCode) không được rỗng.");

        var clean = (req.Items ?? []).Where(i => !string.IsNullOrWhiteSpace(i.UserCode))
            .GroupBy(i => i.UserCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var old = await db.MapSGSUs.Where(x => x.GroupCode == groupCode).ToListAsync();
            if (old.Count > 0) db.MapSGSUs.RemoveRange(old);

            var added = clean.Select(i => new MapSGSU
            {
                GroupCode = groupCode,
                UserCode = i.UserCode.Trim(),
                sg_GroupName = req.sg_GroupName?.Trim(),
                su_UserName = i.su_UserName?.Trim(),
                sg_FlagActive = string.IsNullOrWhiteSpace(req.sg_FlagActive) ? "1" : req.sg_FlagActive.Trim(),
                PartnerCode = string.IsNullOrWhiteSpace(i.PartnerCode) ? "WEBHTC" : i.PartnerCode.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            if (added.Count > 0) db.MapSGSUs.AddRange(added);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return added;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteAsync(string groupCode, string userCode, string user)
    {
        var g = (groupCode ?? "").Trim();
        var u = (userCode ?? "").Trim();
        var entity = await db.MapSGSUs.FirstOrDefaultAsync(x => x.GroupCode == g && x.UserCode == u);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Map_SG_SU_Save_InvalidInput", $"Không tìm thấy gán người dùng '{g}' / '{u}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.MapSGSUs.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(MapSGSUSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Map_SG_SU");
        string[] headers = ["STT", "GroupCode", "sg_GroupName", "UserCode", "su_UserName", "PartnerCode", "sg_FlagActive"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.GroupCode;
            ws.Cells[r, 3].Value = x.sg_GroupName;
            ws.Cells[r, 4].Value = x.UserCode;
            ws.Cells[r, 5].Value = x.su_UserName;
            ws.Cells[r, 6].Value = x.PartnerCode;
            ws.Cells[r, 7].Value = x.sg_FlagActive;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
