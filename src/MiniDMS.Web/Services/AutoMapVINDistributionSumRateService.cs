using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Auto_MapVIN_DistributionSumRate — port 1:1 AutoMapVINDistributionSumRateController.Search.</summary>
public class AutoMapVINDistributionSumRateSearchFilter
{
    public string? KeyWord { get; set; } // LIKE ModelCode / SpecCode / ColorExtCode
    public string? ModelCode { get; set; } // ==
    public string? SpecCode { get; set; } // ==
    public string? FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class AutoMapVINDistributionSumRateCreateReq
{
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string ColorExtCode { get; set; } = "";
    public string? ColorExtNameVN { get; set; }
    public decimal MBVal { get; set; }
    public decimal MTVal { get; set; }
    public decimal MNVal { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class AutoMapVINDistributionSumRateUpdateReq
{
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorExtNameVN { get; set; }
    public decimal? MBVal { get; set; }
    public decimal? MTVal { get; set; }
    public decimal? MNVal { get; set; }
    public string? FlagActive { get; set; }
}

public interface IAutoMapVINDistributionSumRateService
{
    Task<PagedResult<AutoMapVINDistributionSumRate>> SearchAsync(AutoMapVINDistributionSumRateSearchFilter filter);
    Task<List<AutoMapVINDistributionSumRate>> GetAllActiveAsync();
    Task<AutoMapVINDistributionSumRate?> GetByIdAsync(int id);
    Task<AutoMapVINDistributionSumRate?> GetByKeyAsync(string modelCode, string specCode, string colorExtCode);
    Task<AutoMapVINDistributionSumRate> CreateAsync(AutoMapVINDistributionSumRateCreateReq req, string user);
    Task<AutoMapVINDistributionSumRate> UpdateAsync(string modelCode, string specCode, string colorExtCode, AutoMapVINDistributionSumRateUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string specCode, string colorExtCode, string user);
    Task<byte[]> ExportExcelAsync(AutoMapVINDistributionSumRateSearchFilter filter);
}

public class AutoMapVINDistributionSumRateService(AppDbContext db) : IAutoMapVINDistributionSumRateService
{
    static AutoMapVINDistributionSumRateService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<AutoMapVINDistributionSumRate>> SearchAsync(AutoMapVINDistributionSumRateSearchFilter f)
    {
        var q = db.AutoMapVINDistributionSumRates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\")
                || (x.ModelName != null && EF.Functions.Like(x.ModelName, pat, "\\"))
                || EF.Functions.Like(x.SpecCode, pat, "\\")
                || EF.Functions.Like(x.ColorExtCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) { var m = f.ModelCode.Trim(); q = q.Where(x => x.ModelCode == m); }
        if (!string.IsNullOrWhiteSpace(f.SpecCode)) { var s = f.SpecCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).ThenBy(x => x.ColorExtCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<AutoMapVINDistributionSumRate>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<AutoMapVINDistributionSumRate>> GetAllActiveAsync()
        => await db.AutoMapVINDistributionSumRates.AsNoTracking()
            .Where(x => x.FlagActive == "1")
            .OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode)
            .ToListAsync();

    public async Task<AutoMapVINDistributionSumRate?> GetByIdAsync(int id)
        => await db.AutoMapVINDistributionSumRates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<AutoMapVINDistributionSumRate?> GetByKeyAsync(string modelCode, string specCode, string colorExtCode)
    {
        var m = modelCode.Trim();
        var s = specCode.Trim();
        var c = colorExtCode.Trim();
        return await db.AutoMapVINDistributionSumRates.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s && x.ColorExtCode == c);
    }

    public async Task<AutoMapVINDistributionSumRate> CreateAsync(AutoMapVINDistributionSumRateCreateReq req, string user)
    {
        var m = (req.ModelCode ?? "").Trim();
        var s = (req.SpecCode ?? "").Trim();
        var c = (req.ColorExtCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(m))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_ModelCodeNullOrEmpty", "Mã dòng xe (ModelCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_SpecCodeNullOrEmpty", "Mã đặc tả xe (SpecCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(c))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_ColorExtCodeNullOrEmpty", "Mã màu ngoại thất (ColorExtCode) không được rỗng.");

        if (req.MBVal < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_MBValLessThanZero", "Tỷ lệ Miền Bắc (MBVal) không được âm.");
        if (req.MTVal < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_MTValLessThanZero", "Tỷ lệ Miền Trung (MTVal) không được âm.");
        if (req.MNVal < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_MNValLessThanZero", "Tỷ lệ Miền Nam (MNVal) không được âm.");
        if (req.MBVal + req.MTVal + req.MNVal != 100m)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Create_InvalidValue", "Tổng tỷ lệ phân bổ 3 miền (MBVal + MTVal + MNVal) phải bằng 100%.");

        if (await db.AutoMapVINDistributionSumRates.AsNoTracking().AnyAsync(x => x.ModelCode == m && x.SpecCode == s && x.ColorExtCode == c))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_CheckDB_DistributionSumRateExist", $"Cấu hình tỷ lệ tổng hợp '{m}/{s}/{c}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new AutoMapVINDistributionSumRate
            {
                ModelCode = m,
                ModelName = req.ModelName?.Trim(),
                SpecCode = s,
                SpecDescription = req.SpecDescription?.Trim(),
                ColorExtCode = c,
                ColorExtNameVN = req.ColorExtNameVN?.Trim(),
                MBVal = req.MBVal,
                MTVal = req.MTVal,
                MNVal = req.MNVal,
                FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.AutoMapVINDistributionSumRates.Add(entity);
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

    public async Task<AutoMapVINDistributionSumRate> UpdateAsync(string modelCode, string specCode, string colorExtCode, AutoMapVINDistributionSumRateUpdateReq req, string user)
    {
        var m = (modelCode ?? "").Trim();
        var s = (specCode ?? "").Trim();
        var c = (colorExtCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(m))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        if (string.IsNullOrWhiteSpace(c))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_ColorExtCodeNullOrEmpty", "ColorExtCode không được rỗng.");

        var entity = await db.AutoMapVINDistributionSumRates
            .FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s && x.ColorExtCode == c);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_CheckDB_DistributionSumRateNotFound", $"Không tìm thấy cấu hình '{m}/{s}/{c}'.", 404);

        var mb = req.MBVal ?? entity.MBVal;
        var mt = req.MTVal ?? entity.MTVal;
        var mn = req.MNVal ?? entity.MNVal;
        if (mb < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_MBValLessThanZero", "MBVal không được âm.");
        if (mt < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_MTValLessThanZero", "MTVal không được âm.");
        if (mn < 0)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_MNValLessThanZero", "MNVal không được âm.");
        if (mb + mt + mn != 100m)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Update_InvalidTotalVal", "Tổng tỷ lệ phân bổ 3 miền (MBVal + MTVal + MNVal) phải bằng 100%.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.ModelName != null) entity.ModelName = req.ModelName.Trim();
            if (req.SpecDescription != null) entity.SpecDescription = req.SpecDescription.Trim();
            if (req.ColorExtNameVN != null) entity.ColorExtNameVN = req.ColorExtNameVN.Trim();
            entity.MBVal = mb;
            entity.MTVal = mt;
            entity.MNVal = mn;
            if (!string.IsNullOrWhiteSpace(req.FlagActive)) entity.FlagActive = req.FlagActive.Trim();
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

    public async Task DeleteAsync(string modelCode, string specCode, string colorExtCode, string user)
    {
        var m = (modelCode ?? "").Trim();
        var s = (specCode ?? "").Trim();
        var c = (colorExtCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(m))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Delete_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Delete_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        if (string.IsNullOrWhiteSpace(c))
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_Delete_ColorExtCodeNullOrEmpty", "ColorExtCode không được rỗng.");

        var entity = await db.AutoMapVINDistributionSumRates
            .FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s && x.ColorExtCode == c);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Auto_MapVIN_DistributionSumRate_CheckDB_DistributionSumRateNotFound", $"Không tìm thấy cấu hình '{m}/{s}/{c}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.AutoMapVINDistributionSumRates.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(AutoMapVINDistributionSumRateSearchFilter filter)
    {
        var list = (await SearchAsync(new AutoMapVINDistributionSumRateSearchFilter
        {
            KeyWord = filter.KeyWord,
            ModelCode = filter.ModelCode,
            SpecCode = filter.SpecCode,
            FlagActive = filter.FlagActive,
            PageIndex = 0,
            PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Auto_MapVIN_DistributionSumRate");
        string[] hdr = ["STT", "ModelCode", "ModelName", "SpecCode", "SpecDescription", "ColorExtCode", "ColorExtNameVN", "MBVal", "MTVal", "MNVal", "FlagActive"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.ModelCode;
            ws.Cells[r, 3].Value = x.ModelName;
            ws.Cells[r, 4].Value = x.SpecCode;
            ws.Cells[r, 5].Value = x.SpecDescription;
            ws.Cells[r, 6].Value = x.ColorExtCode;
            ws.Cells[r, 7].Value = x.ColorExtNameVN;
            ws.Cells[r, 8].Value = x.MBVal;
            ws.Cells[r, 9].Value = x.MTVal;
            ws.Cells[r, 10].Value = x.MNVal;
            ws.Cells[r, 11].Value = x.FlagActive;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
