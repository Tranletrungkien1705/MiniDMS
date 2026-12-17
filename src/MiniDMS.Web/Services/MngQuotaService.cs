using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Mng_Quota — port 1:1 MngQuotaController.Search.</summary>
public class MngQuotaSearchFilter
{
    public string? KeyWord { get; set; } // LIKE SpecCode / DealerCode / md_DealerName
    public string? DealerCode { get; set; } // ==
    public string? SpecCode { get; set; } // ==
    public string? FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MngQuotaCreateReq
{
    public string DealerCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public decimal QtyQuota { get; set; }
    public string? FlagActive { get; set; } = "1";
    public string? md_DealerName { get; set; }
    public string? mcm_ModelCode { get; set; }
    public string? mcm_ModelName { get; set; }
    public string? mcs_SpecDescription { get; set; }
}

public class MngQuotaUpdateReq
{
    public decimal? QtyQuota { get; set; }
    public string? FlagActive { get; set; }
    public string? md_DealerName { get; set; }
    public string? mcm_ModelCode { get; set; }
    public string? mcm_ModelName { get; set; }
    public string? mcs_SpecDescription { get; set; }
}

public interface IMngQuotaService
{
    Task<PagedResult<MngQuota>> SearchAsync(MngQuotaSearchFilter filter);
    Task<MngQuota?> GetByIdAsync(int id);
    Task<MngQuota?> GetByKeyAsync(string dealerCode, string specCode);
    Task<MngQuota> CreateAsync(MngQuotaCreateReq req, string user);
    Task<MngQuota> UpdateAsync(string dealerCode, string specCode, MngQuotaUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string specCode, string user);
    Task<byte[]> ExportExcelAsync(MngQuotaSearchFilter filter);
}

public class MngQuotaService(AppDbContext db) : IMngQuotaService
{
    static MngQuotaService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<MngQuota>> SearchAsync(MngQuotaSearchFilter f)
    {
        var q = db.MngQuotas.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\")
                || (x.md_DealerName != null && EF.Functions.Like(x.md_DealerName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var sc = f.SpecCode.Trim();
            q = q.Where(x => x.SpecCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.SpecCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MngQuota>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MngQuota?> GetByIdAsync(int id)
        => await db.MngQuotas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MngQuota?> GetByKeyAsync(string dealerCode, string specCode)
    {
        var dc = dealerCode.Trim();
        var sc = specCode.Trim();
        return await db.MngQuotas.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == dc && x.SpecCode == sc);
    }

    public async Task<MngQuota> CreateAsync(MngQuotaCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        var specCode = (req.SpecCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_Create_InvalidDealerCode", "Mã đại lý (DealerCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(specCode))
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_Create_InvalidSpecCode", "Mã đặc tả xe (SpecCode) không được rỗng.");
        if (req.QtyQuota < 0)
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_Create_InvalidQtyQuota", "Số lượng Quota không được âm.");

        if (await db.MngQuotas.AsNoTracking().AnyAsync(x => x.DealerCode == dealerCode && x.SpecCode == specCode))
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_CheckDB_DealerCodeExist", $"Quota cho đại lý '{dealerCode}' và spec '{specCode}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var carInfo = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.SpecCode == specCode);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new MngQuota
            {
                DealerCode = dealerCode,
                SpecCode = specCode,
                QtyQuota = req.QtyQuota,
                FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
                UpdateBy = user,
                UpdateDTime = now,
                md_DealerName = req.md_DealerName?.Trim(),
                mcm_ModelCode = req.mcm_ModelCode?.Trim() ?? carInfo?.ModelCode,
                mcm_ModelName = req.mcm_ModelName?.Trim(),
                mcs_SpecDescription = req.mcs_SpecDescription?.Trim() ?? carInfo?.SpecDescription,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.MngQuotas.Add(entity);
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

    public async Task<MngQuota> UpdateAsync(string dealerCode, string specCode, MngQuotaUpdateReq req, string user)
    {
        var dc = (dealerCode ?? "").Trim();
        var sc = (specCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc) || string.IsNullOrWhiteSpace(sc))
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_Update_InvalidInput", "Mã đại lý và SpecCode không được rỗng.");

        var entity = await db.MngQuotas.FirstOrDefaultAsync(x => x.DealerCode == dc && x.SpecCode == sc);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_CheckDB_DealerCodeNotFound", $"Không tìm thấy Quota '{dc}' - '{sc}'.", 404);

        if (req.QtyQuota.HasValue && req.QtyQuota.Value < 0)
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_Update_InvalidQtyQuota", "Số lượng Quota không được âm.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            if (req.QtyQuota.HasValue) entity.QtyQuota = req.QtyQuota.Value;
            if (req.FlagActive != null) entity.FlagActive = req.FlagActive.Trim();
            if (req.md_DealerName != null) entity.md_DealerName = req.md_DealerName.Trim();
            if (req.mcm_ModelCode != null) entity.mcm_ModelCode = req.mcm_ModelCode.Trim();
            if (req.mcm_ModelName != null) entity.mcm_ModelName = req.mcm_ModelName.Trim();
            if (req.mcs_SpecDescription != null) entity.mcs_SpecDescription = req.mcs_SpecDescription.Trim();
            entity.UpdateBy = user;
            entity.UpdateDTime = now;
            entity.LogLUDateTime = now;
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

    public async Task DeleteAsync(string dealerCode, string specCode, string user)
    {
        var dc = (dealerCode ?? "").Trim();
        var sc = (specCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc) || string.IsNullOrWhiteSpace(sc))
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_Delete_InvalidInput", "Mã đại lý và SpecCode không được rỗng.");

        var entity = await db.MngQuotas.FirstOrDefaultAsync(x => x.DealerCode == dc && x.SpecCode == sc);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Mng_Quota_CheckDB_DealerCodeNotFound", $"Không tìm thấy Quota '{dc}' - '{sc}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.MngQuotas.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(MngQuotaSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Mng_Quota");
        string[] headers = ["DealerCode", "md_DealerName", "mcm_ModelCode", "mcm_ModelName", "SpecCode", "mcs_SpecDescription", "QtyQuota", "FlagActive", "UpdateBy"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.DealerCode;
            ws.Cells[r + 2, 2].Value = x.md_DealerName ?? "";
            ws.Cells[r + 2, 3].Value = x.mcm_ModelCode ?? "";
            ws.Cells[r + 2, 4].Value = x.mcm_ModelName ?? "";
            ws.Cells[r + 2, 5].Value = x.SpecCode;
            ws.Cells[r + 2, 6].Value = x.mcs_SpecDescription ?? "";
            ws.Cells[r + 2, 7].Value = x.QtyQuota;
            ws.Cells[r + 2, 8].Value = x.FlagActive;
            ws.Cells[r + 2, 9].Value = x.UpdateBy ?? "";
        }
        return pkg.GetAsByteArray();
    }
}
