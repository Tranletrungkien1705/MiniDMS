using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Map_SG_SO — port 1:1 MapSGSOController.</summary>
public class MapSGSOSearchFilter
{
    public string? KeyWord { get; set; } // LIKE GroupCode / ObjectCode / so_ObjectName
    public string? GroupCode { get; set; } // ==
    public string? ObjectCode { get; set; } // ==
    public string? BizUserType { get; set; } // ==
    public string? so_ObjectType { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MapSGSOItemInput
{
    public string ObjectCode { get; set; } = "";
    public string? so_ObjectName { get; set; }
    public string? so_ServiceCode { get; set; }
    public string? so_ObjectType { get; set; } = "MENU";
    public string? so_FlagExecModal { get; set; }
    public string? so_FlagActive { get; set; } = "1";
    public string? BizUserType { get; set; } = "MAIN.HQ";
}

public class MapSGSOSaveGroupReq
{
    public string GroupCode { get; set; } = "";
    public string? sg_GroupName { get; set; }
    public List<MapSGSOItemInput> Items { get; set; } = [];
}

public interface IMapSGSOService
{
    Task<PagedResult<MapSGSO>> SearchAsync(MapSGSOSearchFilter filter);
    Task<MapSGSO?> GetByIdAsync(int id);
    Task<List<MapSGSO>> GetByGroupCodeAsync(string groupCode);
    Task<List<MapSGSO>> SaveForGroupAsync(MapSGSOSaveGroupReq req, string user);
    Task DeleteAsync(string groupCode, string objectCode, string user);
    Task<byte[]> ExportExcelAsync(MapSGSOSearchFilter filter);
}

public class MapSGSOService(AppDbContext db) : IMapSGSOService
{
    static MapSGSOService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<MapSGSO>> SearchAsync(MapSGSOSearchFilter f)
    {
        var q = db.MapSGSOs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.GroupCode, pat, "\\")
                || EF.Functions.Like(x.ObjectCode, pat, "\\")
                || (x.so_ObjectName != null && EF.Functions.Like(x.so_ObjectName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.GroupCode)) { var g = f.GroupCode.Trim(); q = q.Where(x => x.GroupCode == g); }
        if (!string.IsNullOrWhiteSpace(f.ObjectCode)) { var o = f.ObjectCode.Trim(); q = q.Where(x => x.ObjectCode == o); }
        if (!string.IsNullOrWhiteSpace(f.BizUserType)) { var b = f.BizUserType.Trim(); q = q.Where(x => x.BizUserType == b); }
        if (!string.IsNullOrWhiteSpace(f.so_ObjectType)) { var t = f.so_ObjectType.Trim(); q = q.Where(x => x.so_ObjectType == t); }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GroupCode).ThenBy(x => x.ObjectCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MapSGSO>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MapSGSO?> GetByIdAsync(int id)
        => await db.MapSGSOs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<List<MapSGSO>> GetByGroupCodeAsync(string groupCode)
    {
        var g = (groupCode ?? "").Trim();
        return await db.MapSGSOs.AsNoTracking()
            .Where(x => x.GroupCode == g)
            .OrderBy(x => x.ObjectCode)
            .ToListAsync();
    }

    public async Task<List<MapSGSO>> SaveForGroupAsync(MapSGSOSaveGroupReq req, string user)
    {
        var groupCode = (req.GroupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(groupCode))
            throw new CarDomainException("ErridNDMSSales.Map_SG_SO_Save_InvalidInput", "Mã nhóm người dùng (GroupCode) không được rỗng.");

        var clean = (req.Items ?? []).Where(i => !string.IsNullOrWhiteSpace(i.ObjectCode))
            .GroupBy(i => i.ObjectCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var old = await db.MapSGSOs.Where(x => x.GroupCode == groupCode).ToListAsync();
            if (old.Count > 0) db.MapSGSOs.RemoveRange(old);

            var added = clean.Select(i => new MapSGSO
            {
                GroupCode = groupCode,
                ObjectCode = i.ObjectCode.Trim(),
                sg_GroupName = req.sg_GroupName?.Trim(),
                so_ObjectName = i.so_ObjectName?.Trim(),
                so_ServiceCode = i.so_ServiceCode?.Trim(),
                so_ObjectType = string.IsNullOrWhiteSpace(i.so_ObjectType) ? "MENU" : i.so_ObjectType.Trim(),
                so_FlagExecModal = i.so_FlagExecModal?.Trim(),
                so_FlagActive = string.IsNullOrWhiteSpace(i.so_FlagActive) ? "1" : i.so_FlagActive.Trim(),
                BizUserType = string.IsNullOrWhiteSpace(i.BizUserType) ? "MAIN.HQ" : i.BizUserType.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            if (added.Count > 0) db.MapSGSOs.AddRange(added);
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

    public async Task DeleteAsync(string groupCode, string objectCode, string user)
    {
        var g = (groupCode ?? "").Trim();
        var o = (objectCode ?? "").Trim();
        var entity = await db.MapSGSOs.FirstOrDefaultAsync(x => x.GroupCode == g && x.ObjectCode == o);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Map_SG_SO_Save_InvalidInput", $"Không tìm thấy phân quyền '{g}' / '{o}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.MapSGSOs.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(MapSGSOSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Map_SG_SO");
        string[] headers = ["STT", "GroupCode", "ObjectCode", "so_ObjectName", "so_ObjectType", "BizUserType", "so_FlagActive"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.GroupCode;
            ws.Cells[r, 3].Value = x.ObjectCode;
            ws.Cells[r, 4].Value = x.so_ObjectName;
            ws.Cells[r, 5].Value = x.so_ObjectType;
            ws.Cells[r, 6].Value = x.BizUserType;
            ws.Cells[r, 7].Value = x.so_FlagActive;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
