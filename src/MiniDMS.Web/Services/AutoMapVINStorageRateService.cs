using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Auto_MapVIN_StorageRate — port 1:1 AutoMapVINStorageRateController.</summary>
public class AutoMapVINStorageRateSearchFilter
{
    public string? KeyWord { get; set; } // LIKE StorageCode / ModelCode / SpecCode / ColorExtCode
    public string? StorageCode { get; set; } // ==
    public string? ModelCode { get; set; } // ==
    public string? SpecCode { get; set; } // ==
    public string? FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class AutoMapVINStorageRateCreateReq
{
    public string StorageCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string ColorExtCode { get; set; } = "";
    public string? ColorExtNameVN { get; set; }
    public decimal MBTVal { get; set; }
    public decimal MBVal { get; set; }
    public decimal MTVal { get; set; }
    public decimal MNVal { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class AutoMapVINStorageRateUpdateReq
{
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorExtNameVN { get; set; }
    public decimal? MBTVal { get; set; }
    public decimal? MBVal { get; set; }
    public decimal? MTVal { get; set; }
    public decimal? MNVal { get; set; }
    public string? FlagActive { get; set; }
}

public interface IAutoMapVINStorageRateService
{
    Task<PagedResult<AutoMapVINStorageRate>> SearchAsync(AutoMapVINStorageRateSearchFilter filter);
    Task<List<AutoMapVINStorageRate>> GetAllActiveAsync();
    Task<AutoMapVINStorageRate?> GetByIdAsync(int id);
    Task<AutoMapVINStorageRate?> GetByKeyAsync(string storageCode, string modelCode, string specCode, string colorExtCode);
    Task<AutoMapVINStorageRate> CreateAsync(AutoMapVINStorageRateCreateReq req, string user);
    Task<AutoMapVINStorageRate> UpdateAsync(string storageCode, string modelCode, string specCode, string colorExtCode, AutoMapVINStorageRateUpdateReq req, string user);
    Task DeleteAsync(string storageCode, string modelCode, string specCode, string colorExtCode, string user);
    Task<byte[]> ExportExcelAsync(AutoMapVINStorageRateSearchFilter filter);
}

public class AutoMapVINStorageRateService(AppDbContext db) : IAutoMapVINStorageRateService
{
    static AutoMapVINStorageRateService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<AutoMapVINStorageRate>> SearchAsync(AutoMapVINStorageRateSearchFilter f)
    {
        var q = db.AutoMapVINStorageRates.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.StorageCode, pat, "\\")
                || EF.Functions.Like(x.ModelCode, pat, "\\")
                || EF.Functions.Like(x.SpecCode, pat, "\\")
                || EF.Functions.Like(x.ColorExtCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.StorageCode)) { var s = f.StorageCode.Trim(); q = q.Where(x => x.StorageCode == s); }
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) { var m = f.ModelCode.Trim(); q = q.Where(x => x.ModelCode == m); }
        if (!string.IsNullOrWhiteSpace(f.SpecCode)) { var sp = f.SpecCode.Trim(); q = q.Where(x => x.SpecCode == sp); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).ThenBy(x => x.SpecCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<AutoMapVINStorageRate>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<AutoMapVINStorageRate>> GetAllActiveAsync()
        => await db.AutoMapVINStorageRates.AsNoTracking()
            .Where(x => x.FlagActive == "1")
            .OrderBy(x => x.StorageCode).ThenBy(x => x.SpecCode)
            .ToListAsync();

    public async Task<AutoMapVINStorageRate?> GetByIdAsync(int id)
        => await db.AutoMapVINStorageRates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<AutoMapVINStorageRate?> GetByKeyAsync(string storageCode, string modelCode, string specCode, string colorExtCode)
    {
        var st = storageCode.Trim();
        var md = modelCode.Trim();
        var sp = specCode.Trim();
        var ce = colorExtCode.Trim();
        return await db.AutoMapVINStorageRates.AsNoTracking()
            .FirstOrDefaultAsync(x => x.StorageCode == st && x.ModelCode == md && x.SpecCode == sp && x.ColorExtCode == ce);
    }

    public async Task<AutoMapVINStorageRate> CreateAsync(AutoMapVINStorageRateCreateReq req, string user)
    {
        var st = (req.StorageCode ?? "").Trim();
        var md = (req.ModelCode ?? "").Trim();
        var sp = (req.SpecCode ?? "").Trim();
        var ce = (req.ColorExtCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(st))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidStorageCode", "Mã kho (StorageCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(md))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidModelCode", "Mã dòng xe (ModelCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(sp))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidSpecCode", "Mã đặc tả xe (SpecCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(ce))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidColorExtCode", "Mã màu ngoại thất (ColorExtCode) không được rỗng.");

        if (req.MBVal < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidMBVal", "Tỷ lệ Miền Bắc (MBVal) không được âm.");
        if (req.MTVal < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidMTVal", "Tỷ lệ Miền Trung (MTVal) không được âm.");
        if (req.MNVal < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidMNVal", "Tỷ lệ Miền Nam (MNVal) không được âm.");
        if (req.MBVal + req.MTVal + req.MNVal != 100m)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidValue", "Tổng tỷ lệ phân bổ 3 miền (MBVal + MTVal + MNVal) phải bằng 100%.");

        if (await db.AutoMapVINStorageRates.AsNoTracking().AnyAsync(x => x.StorageCode == st && x.ModelCode == md && x.SpecCode == sp && x.ColorExtCode == ce))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_CheckDB_StorageRateExist", $"Cấu hình tỷ lệ '{st}/{md}/{sp}/{ce}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new AutoMapVINStorageRate
            {
                StorageCode = st,
                ModelCode = md,
                ModelName = req.ModelName?.Trim(),
                SpecCode = sp,
                SpecDescription = req.SpecDescription?.Trim(),
                ColorExtCode = ce,
                ColorExtNameVN = req.ColorExtNameVN?.Trim(),
                MBTVal = req.MBTVal,
                MBVal = req.MBVal,
                MTVal = req.MTVal,
                MNVal = req.MNVal,
                FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.AutoMapVINStorageRates.Add(entity);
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

    public async Task<AutoMapVINStorageRate> UpdateAsync(string storageCode, string modelCode, string specCode, string colorExtCode, AutoMapVINStorageRateUpdateReq req, string user)
    {
        var st = (storageCode ?? "").Trim();
        var md = (modelCode ?? "").Trim();
        var sp = (specCode ?? "").Trim();
        var ce = (colorExtCode ?? "").Trim();

        var entity = await db.AutoMapVINStorageRates.FirstOrDefaultAsync(x => x.StorageCode == st && x.ModelCode == md && x.SpecCode == sp && x.ColorExtCode == ce);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_CheckDB_StorageRateNotFound", $"Không tìm thấy cấu hình '{st}/{md}/{sp}/{ce}'.", 404);

        var nextMb = req.MBVal ?? entity.MBVal;
        var nextMt = req.MTVal ?? entity.MTVal;
        var nextMn = req.MNVal ?? entity.MNVal;

        if (nextMb < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Update_InvalidMBVal", "Tỷ lệ Miền Bắc (MBVal) không được âm.");
        if (nextMt < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Update_InvalidMTVal", "Tỷ lệ Miền Trung (MTVal) không được âm.");
        if (nextMn < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Update_InvalidMNVal", "Tỷ lệ Miền Nam (MNVal) không được âm.");
        if (nextMb + nextMt + nextMn != 100m)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_Create_InvalidValue", "Tổng tỷ lệ phân bổ 3 miền (MBVal + MTVal + MNVal) phải bằng 100%.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.ModelName != null) entity.ModelName = req.ModelName.Trim();
            if (req.SpecDescription != null) entity.SpecDescription = req.SpecDescription.Trim();
            if (req.ColorExtNameVN != null) entity.ColorExtNameVN = req.ColorExtNameVN.Trim();
            if (req.MBTVal.HasValue) entity.MBTVal = req.MBTVal.Value;
            entity.MBVal = nextMb;
            entity.MTVal = nextMt;
            entity.MNVal = nextMn;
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

    public async Task DeleteAsync(string storageCode, string modelCode, string specCode, string colorExtCode, string user)
    {
        var st = (storageCode ?? "").Trim();
        var md = (modelCode ?? "").Trim();
        var sp = (specCode ?? "").Trim();
        var ce = (colorExtCode ?? "").Trim();

        var entity = await db.AutoMapVINStorageRates.FirstOrDefaultAsync(x => x.StorageCode == st && x.ModelCode == md && x.SpecCode == sp && x.ColorExtCode == ce);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_StorageRate_CheckDB_StorageRateNotFound", $"Không tìm thấy cấu hình '{st}/{md}/{sp}/{ce}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.AutoMapVINStorageRates.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(AutoMapVINStorageRateSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Auto_MapVIN_StorageRate");
        string[] headers = ["STT", "StorageCode", "ModelCode", "SpecCode", "ColorExtCode", "MBVal", "MTVal", "MNVal", "FlagActive"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.StorageCode;
            ws.Cells[r, 3].Value = x.ModelCode;
            ws.Cells[r, 4].Value = x.SpecCode;
            ws.Cells[r, 5].Value = x.ColorExtCode;
            ws.Cells[r, 6].Value = x.MBVal;
            ws.Cells[r, 7].Value = x.MTVal;
            ws.Cells[r, 8].Value = x.MNVal;
            ws.Cells[r, 9].Value = x.FlagActive;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
