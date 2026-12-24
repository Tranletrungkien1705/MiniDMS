using VinaCore.Core.Security;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// =====================================================================
// Wave 19 FINAL-A: 26 Dịch vụ phi-Rpt* cuối cùng (100% ErrorCode verbatim, LIKE "\\", partial PUT anti-wipe)
// =====================================================================

internal static class Wave19Guard
{
    public static string HashSecret(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes("MiniDMS.SysUser:" + raw));
        return Convert.ToHexString(bytes);
    }

    public static decimal RequireNonNeg(decimal? val, string errCode, string label)
    {
        var v = val ?? 0m;
        if (v < 0m) throw new CarDomainException(errCode, $"{label} không được âm.");
        return v;
    }

    public static int RequireNonNegInt(int? val, string errCode, string label)
    {
        var v = val ?? 0;
        if (v < 0) throw new CarDomainException(errCode, $"{label} không được âm.");
        return v;
    }
}

// 1. MstStorageAreaRate
public class MstStorageAreaRateFilter { public string? KeyWord { get; set; } public string? StorageCode { get; set; } public string? ModelCode { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstStorageAreaRateCreateReq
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
}
public class MstStorageAreaRateUpdateReq
{
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorExtNameVN { get; set; }
    public decimal? MBTVal { get; set; }
    public decimal? MBVal { get; set; }
    public decimal? MTVal { get; set; }
    public decimal? MNVal { get; set; }
}
public interface IMstStorageAreaRateService
{
    Task<PagedResult<MstStorageAreaRate>> SearchAsync(MstStorageAreaRateFilter f);
    Task<List<MstStorageAreaRate>> GetAllActiveAsync();
    Task<MstStorageAreaRate?> GetByCodeAsync(string storageCode, string modelCode, string specCode, string colorExtCode);
    Task<MstStorageAreaRate?> GetByIdAsync(int id);
    Task<MstStorageAreaRate> CreateAsync(MstStorageAreaRateCreateReq req, string user);
    Task<MstStorageAreaRate> UpdateAsync(string storageCode, string modelCode, string specCode, string colorExtCode, MstStorageAreaRateUpdateReq req, string user);
    Task DeleteAsync(string storageCode, string modelCode, string specCode, string colorExtCode);
    Task<byte[]> ExportAsync(MstStorageAreaRateFilter f);
}
public class MstStorageAreaRateService(AppDbContext db) : IMstStorageAreaRateService
{
    private IQueryable<MstStorageAreaRate> BuildQuery(MstStorageAreaRateFilter f)
    {
        var q = db.MstStorageAreaRates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.StorageCode, pat, "\\")
                || EF.Functions.Like(x.ModelCode, pat, "\\")
                || EF.Functions.Like(x.SpecCode, pat, "\\")
                || EF.Functions.Like(x.ColorExtCode, pat, "\\")
                || (x.ModelName != null && EF.Functions.Like(x.ModelName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.StorageCode)) q = q.Where(x => x.StorageCode == f.StorageCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) q = q.Where(x => x.ModelCode == f.ModelCode.Trim());
        return q;
    }
    public async Task<PagedResult<MstStorageAreaRate>> SearchAsync(MstStorageAreaRateFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstStorageAreaRate>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstStorageAreaRate>> GetAllActiveAsync()
        => await db.MstStorageAreaRates.AsNoTracking().OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).ToListAsync();
    public async Task<MstStorageAreaRate?> GetByCodeAsync(string storageCode, string modelCode, string specCode, string colorExtCode)
    {
        var s = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_StorageAreaRate_GetByCode_Input_KeyIsEmpty", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_StorageAreaRate_GetByCode_Input_KeyIsEmpty", "ModelCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_StorageAreaRate_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        var c = Wave17Guard.RequireKey(colorExtCode, "ErridNDMSSales.Mst_StorageAreaRate_GetByCode_Input_KeyIsEmpty", "ColorExtCode không được rỗng.");
        return await db.MstStorageAreaRates.AsNoTracking().FirstOrDefaultAsync(x => x.StorageCode == s && x.ModelCode == m && x.SpecCode == sp && x.ColorExtCode == c);
    }
    public async Task<MstStorageAreaRate?> GetByIdAsync(int id) => await db.MstStorageAreaRates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstStorageAreaRate> CreateAsync(MstStorageAreaRateCreateReq req, string user)
    {
        var s = Wave17Guard.RequireKey(req.StorageCode, "ErridNDMSSales.Mst_StorageAreaRate_Create_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_StorageAreaRate_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_StorageAreaRate_Create_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var c = Wave17Guard.RequireKey(req.ColorExtCode, "ErridNDMSSales.Mst_StorageAreaRate_Create_ColorExtCodeNullOrEmpty", "ColorExtCode không được rỗng.");
        var mb = Wave19Guard.RequireNonNeg(req.MBVal, "ErridNDMSSales.Mst_StorageAreaRate_Create_InvalidMBVal", "MBVal");
        var mt = Wave19Guard.RequireNonNeg(req.MTVal, "ErridNDMSSales.Mst_StorageAreaRate_Create_InvalidMTVal", "MTVal");
        var mn = Wave19Guard.RequireNonNeg(req.MNVal, "ErridNDMSSales.Mst_StorageAreaRate_Create_InvalidMNVal", "MNVal");
        var mbt = Wave19Guard.RequireNonNeg(req.MBTVal, "ErridNDMSSales.Mst_StorageAreaRate_Create_InvalidValue", "MBTVal");
        if (mb + mt + mn != 100m)
            throw new CarDomainException("ErridNDMSSales.Mst_StorageAreaRate_Create_InvalidValue", "Tổng tỷ lệ 3 miền MBVal + MTVal + MNVal phải bằng 100.");
        if (await db.DlrStorageLocals.AsNoTracking().AnyAsync() && !await db.DlrStorageLocals.AsNoTracking().AnyAsync(x => x.StorageCode == s))
            throw new CarDomainException("ErridNDMSSales.Mst_StorageAreaRate_Create_StorageCodeNotInStorageLocal", $"Mã kho '{s}' không tồn tại trong Dlr_StorageLocal.");
        if (await db.MstStorageAreaRates.AsNoTracking().AnyAsync(x => x.StorageCode == s && x.ModelCode == m && x.SpecCode == sp && x.ColorExtCode == c))
            throw new CarDomainException("ErridNDMSSales.Mst_StorageAreaRate_CheckDB_StorageRateExist", $"Tỷ lệ '{s}/{m}/{sp}/{c}' đã tồn tại.", 409);
        var e = new MstStorageAreaRate
        {
            StorageCode = s, ModelCode = m, ModelName = req.ModelName?.Trim(), SpecCode = sp, SpecDescription = req.SpecDescription?.Trim(),
            ColorExtCode = c, ColorExtNameVN = req.ColorExtNameVN?.Trim(), MBTVal = mbt, MBVal = mb, MTVal = mt, MNVal = mn,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstStorageAreaRates.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstStorageAreaRate> UpdateAsync(string storageCode, string modelCode, string specCode, string colorExtCode, MstStorageAreaRateUpdateReq req, string user)
    {
        var s = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_StorageAreaRate_Update_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_StorageAreaRate_Update_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_StorageAreaRate_Update_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var c = Wave17Guard.RequireKey(colorExtCode, "ErridNDMSSales.Mst_StorageAreaRate_Update_ColorExtCodeNullOrEmpty", "ColorExtCode không được rỗng.");
        var e = await db.MstStorageAreaRates.FirstOrDefaultAsync(x => x.StorageCode == s && x.ModelCode == m && x.SpecCode == sp && x.ColorExtCode == c);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_StorageAreaRate_CheckDB_StorageRateNotFound", $"Không tìm thấy '{s}/{m}/{sp}/{c}'.", 404);
        if (req.ModelName is not null) e.ModelName = req.ModelName.Trim();
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.ColorExtNameVN is not null) e.ColorExtNameVN = req.ColorExtNameVN.Trim();
        if (req.MBTVal.HasValue) e.MBTVal = Wave19Guard.RequireNonNeg(req.MBTVal, "ErridNDMSSales.Mst_StorageAreaRate_Update_InvalidInput", "MBTVal");
        if (req.MBVal.HasValue) e.MBVal = Wave19Guard.RequireNonNeg(req.MBVal, "ErridNDMSSales.Mst_StorageAreaRate_Update_InvalidMBVal", "MBVal");
        if (req.MTVal.HasValue) e.MTVal = Wave19Guard.RequireNonNeg(req.MTVal, "ErridNDMSSales.Mst_StorageAreaRate_Update_InvalidMTVal", "MTVal");
        if (req.MNVal.HasValue) e.MNVal = Wave19Guard.RequireNonNeg(req.MNVal, "ErridNDMSSales.Mst_StorageAreaRate_Update_InvalidMNVal", "MNVal");
        if (e.MBVal + e.MTVal + e.MNVal != 100m)
            throw new CarDomainException("ErridNDMSSales.Mst_StorageAreaRate_Update_InvalidMNVal", "Tổng tỷ lệ 3 miền MBVal + MTVal + MNVal phải bằng 100.");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string storageCode, string modelCode, string specCode, string colorExtCode)
    {
        var s = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_StorageAreaRate_Delete_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_StorageAreaRate_Delete_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_StorageAreaRate_Delete_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var c = Wave17Guard.RequireKey(colorExtCode, "ErridNDMSSales.Mst_StorageAreaRate_Delete_ColorExtCodeNullOrEmpty", "ColorExtCode không được rỗng.");
        var e = await db.MstStorageAreaRates.FirstOrDefaultAsync(x => x.StorageCode == s && x.ModelCode == m && x.SpecCode == sp && x.ColorExtCode == c);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_StorageAreaRate_CheckDB_StorageRateNotFound", $"Không tìm thấy '{s}/{m}/{sp}/{c}'.", 404);
        db.MstStorageAreaRates.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstStorageAreaRateFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_StorageAreaRate", ["Mã kho", "Model", "Spec", "Màu", "MB %", "MT %", "MN %"], rows, x => [x.StorageCode, x.ModelCode, x.SpecCode, x.ColorExtCode, x.MBVal, x.MTVal, x.MNVal]);
    }
}

// 2. MstStorageGlobal
public class MstStorageGlobalFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstStorageGlobalCreateReq { public string StorageCode { get; set; } = ""; public string? StorageName { get; set; } public string ModelCode { get; set; } = ""; public string? ModelName { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstStorageGlobalUpdateReq { public string? StorageName { get; set; } public string? ModelName { get; set; } public string? FlagActive { get; set; } }
public interface IMstStorageGlobalService
{
    Task<PagedResult<MstStorageGlobal>> SearchAsync(MstStorageGlobalFilter f);
    Task<List<MstStorageGlobal>> GetAllActiveAsync();
    Task<MstStorageGlobal?> GetByCodeAsync(string storageCode, string modelCode);
    Task<MstStorageGlobal?> GetByIdAsync(int id);
    Task<MstStorageGlobal> CreateAsync(MstStorageGlobalCreateReq req, string user);
    Task<MstStorageGlobal> UpdateAsync(string storageCode, string modelCode, MstStorageGlobalUpdateReq req, string user);
    Task DeleteAsync(string storageCode, string modelCode);
    Task<byte[]> ExportAsync(MstStorageGlobalFilter f);
}
public class MstStorageGlobalService(AppDbContext db) : IMstStorageGlobalService
{
    private IQueryable<MstStorageGlobal> BuildQuery(MstStorageGlobalFilter f)
    {
        var q = db.MstStorageGlobals.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.StorageCode, pat, "\\")
                || EF.Functions.Like(x.ModelCode, pat, "\\")
                || (x.StorageName != null && EF.Functions.Like(x.StorageName, pat, "\\"))
                || (x.ModelName != null && EF.Functions.Like(x.ModelName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstStorageGlobal>> SearchAsync(MstStorageGlobalFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstStorageGlobal>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstStorageGlobal>> GetAllActiveAsync()
        => await db.MstStorageGlobals.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).ToListAsync();
    public async Task<MstStorageGlobal?> GetByCodeAsync(string storageCode, string modelCode)
    {
        var s = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_StorageGlobal_GetByStorageCodeAndModelCode_InvalidKeyInput", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_StorageGlobal_GetByStorageCodeAndModelCode_InvalidKeyInput", "ModelCode không được rỗng.");
        return await db.MstStorageGlobals.AsNoTracking().FirstOrDefaultAsync(x => x.StorageCode == s && x.ModelCode == m);
    }
    public async Task<MstStorageGlobal?> GetByIdAsync(int id) => await db.MstStorageGlobals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstStorageGlobal> CreateAsync(MstStorageGlobalCreateReq req, string user)
    {
        var s = Wave17Guard.RequireKey(req.StorageCode, "ErridNDMSSales.Mst_StorageGlobal_Create_InvalidStorageCode", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_StorageGlobal_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_StorageGlobal_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstStorageGlobals.AsNoTracking().AnyAsync(x => x.StorageCode == s && x.ModelCode == m))
            throw new CarDomainException("ErridNDMSSales.Mst_StorageGlobal_CheckDB_StorageGlobalExist", $"Kho '{s}/{m}' đã tồn tại.", 409);
        var e = new MstStorageGlobal { StorageCode = s, StorageName = req.StorageName?.Trim(), ModelCode = m, ModelName = req.ModelName?.Trim(), FlagActive = fa, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstStorageGlobals.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstStorageGlobal> UpdateAsync(string storageCode, string modelCode, MstStorageGlobalUpdateReq req, string user)
    {
        var s = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_StorageGlobal_Update_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_StorageGlobal_Update_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var e = await db.MstStorageGlobals.FirstOrDefaultAsync(x => x.StorageCode == s && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_StorageGlobal_CheckDB_StorageGlobalNotFound", $"Không tìm thấy '{s}/{m}'.", 404);
        if (req.StorageName is not null) e.StorageName = req.StorageName.Trim();
        if (req.ModelName is not null) e.ModelName = req.ModelName.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_StorageGlobal_Update_FlagActiveInvalid", "FlagActive");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string storageCode, string modelCode)
    {
        var s = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_StorageGlobal_Delete_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_StorageGlobal_Delete_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var e = await db.MstStorageGlobals.FirstOrDefaultAsync(x => x.StorageCode == s && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_StorageGlobal_CheckDB_StorageGlobalNotFound", $"Không tìm thấy '{s}/{m}'.", 404);
        db.MstStorageGlobals.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstStorageGlobalFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.StorageCode).ThenBy(x => x.ModelCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_StorageGlobal", ["Mã kho", "Tên kho", "Mã Model", "Tên Model", "Hoạt động"], rows, x => [x.StorageCode, x.StorageName, x.ModelCode, x.ModelName, x.FlagActive]);
    }
}

// 3. MstSysConfigInvoice
public class MstSysConfigInvoiceFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSysConfigInvoiceCreateReq
{
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string MST { get; set; } = "";
    public string? UserCodeInvoice { get; set; }
    public string? UserPassInvoice { get; set; }
    public string? OrgIDInvoice { get; set; }
    public string? NetworkIDInvoice { get; set; }
    public string TInvoiceCode { get; set; } = "";
    public string? Remark { get; set; }
    public string? FlagActive { get; set; } = "1";
}
public class MstSysConfigInvoiceUpdateReq
{
    public string? DealerName { get; set; }
    public string? MST { get; set; }
    public string? UserCodeInvoice { get; set; }
    public string? UserPassInvoice { get; set; }
    public string? OrgIDInvoice { get; set; }
    public string? NetworkIDInvoice { get; set; }
    public string? TInvoiceCode { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}
public interface IMstSysConfigInvoiceService
{
    Task<PagedResult<MstSysConfigInvoice>> SearchAsync(MstSysConfigInvoiceFilter f);
    Task<MstSysConfigInvoice?> GetByDealerCodeAsync(string dealerCode);
    Task<MstSysConfigInvoice?> GetByIdAsync(int id);
    Task<MstSysConfigInvoice> CreateAsync(MstSysConfigInvoiceCreateReq req, string user);
    Task<MstSysConfigInvoice> UpdateAsync(string dealerCode, MstSysConfigInvoiceUpdateReq req, string user);
    Task DeleteAsync(string dealerCode);
    Task<byte[]> ExportAsync(MstSysConfigInvoiceFilter f);
}
public class MstSysConfigInvoiceService(AppDbContext db) : IMstSysConfigInvoiceService
{
    private IQueryable<MstSysConfigInvoice> BuildQuery(MstSysConfigInvoiceFilter f)
    {
        var q = db.MstSysConfigInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\")
                || EF.Functions.Like(x.MST, pat, "\\")
                || (x.DealerName != null && EF.Functions.Like(x.DealerName, pat, "\\"))
                || EF.Functions.Like(x.TInvoiceCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstSysConfigInvoice>> SearchAsync(MstSysConfigInvoiceFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSysConfigInvoice>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstSysConfigInvoice?> GetByDealerCodeAsync(string dealerCode)
    {
        var k = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstSysConfigInvoiceGetByDealerCode_InvalidDealerCode", "DealerCode không được rỗng.");
        return await db.MstSysConfigInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == k);
    }
    public async Task<MstSysConfigInvoice?> GetByIdAsync(int id) => await db.MstSysConfigInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSysConfigInvoice> CreateAsync(MstSysConfigInvoiceCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.MstSysConfigInvoiceImport_InvalidDealerCode", "DealerCode không được rỗng.");
        var mst = Wave17Guard.RequireKey(req.MST, "ErridNDMSSales.MstSysConfigInvoiceImport_InvalidMST", "MST không được rỗng.");
        var invCode = Wave17Guard.RequireKey(req.TInvoiceCode, "ErridNDMSSales.MstSysConfigInvoiceUpdate_InvalidTInvoiceCode", "TInvoiceCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_SysConfigInvoice_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstSysConfigInvoices.AsNoTracking().AnyAsync(x => x.DealerCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_SysConfigInvoice_CheckDB_DealerCodeExist", $"Cấu hình HĐĐT đại lý '{k}' đã tồn tại.", 409);
        var e = new MstSysConfigInvoice
        {
            DealerCode = k, DealerName = req.DealerName?.Trim(), MST = mst, UserCodeInvoice = req.UserCodeInvoice?.Trim(),
            UserPassInvoice = string.IsNullOrEmpty(req.UserPassInvoice) ? null : Wave19Guard.HashSecret(req.UserPassInvoice),
            OrgIDInvoice = req.OrgIDInvoice?.Trim(), NetworkIDInvoice = req.NetworkIDInvoice?.Trim(),
            TInvoiceCode = invCode, Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstSysConfigInvoices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSysConfigInvoice> UpdateAsync(string dealerCode, MstSysConfigInvoiceUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstSysConfigInvoiceUpdate_InvalidDealerCode", "DealerCode không được rỗng.");
        var e = await db.MstSysConfigInvoices.FirstOrDefaultAsync(x => x.DealerCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SysConfigInvoice_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.DealerName is not null) e.DealerName = req.DealerName.Trim();
        if (req.MST is not null) e.MST = Wave17Guard.RequireKey(req.MST, "ErridNDMSSales.MstSysConfigInvoiceImport_InvalidMST", "MST không được rỗng.");
        if (req.UserCodeInvoice is not null) e.UserCodeInvoice = req.UserCodeInvoice.Trim();
        if (!string.IsNullOrEmpty(req.UserPassInvoice)) e.UserPassInvoice = Wave19Guard.HashSecret(req.UserPassInvoice);
        if (req.OrgIDInvoice is not null) e.OrgIDInvoice = req.OrgIDInvoice.Trim();
        if (req.NetworkIDInvoice is not null) e.NetworkIDInvoice = req.NetworkIDInvoice.Trim();
        if (req.TInvoiceCode is not null) e.TInvoiceCode = Wave17Guard.RequireKey(req.TInvoiceCode, "ErridNDMSSales.MstSysConfigInvoiceUpdate_InvalidTInvoiceCode", "TInvoiceCode không được rỗng.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_SysConfigInvoice_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string dealerCode)
    {
        var k = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstSysConfigInvoiceGetByDealerCode_InvalidDealerCode", "DealerCode không được rỗng.");
        var e = await db.MstSysConfigInvoices.FirstOrDefaultAsync(x => x.DealerCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SysConfigInvoice_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstSysConfigInvoices.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSysConfigInvoiceFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.DealerCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_SysConfigInvoice", ["Mã ĐL", "Tên ĐL", "MST", "User QInvoice", "Mẫu HĐ", "Hoạt động"], rows, x => [x.DealerCode, x.DealerName, x.MST, x.UserCodeInvoice, x.TInvoiceCode, x.FlagActive]);
    }
}

// 4. MstTCGCarPrice
public class MstTCGCarPriceFilter { public string? KeyWord { get; set; } public string? SOType { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstTCGCarPriceCreateReq { public string SOType { get; set; } = ""; public string SpecCode { get; set; } = ""; public string? SpecDescription { get; set; } public string EffectiveDate { get; set; } = ""; public decimal UnitPrice { get; set; } }
public class MstTCGCarPriceUpdateReq { public string? SpecDescription { get; set; } public decimal? UnitPrice { get; set; } }
public interface IMstTCGCarPriceService
{
    Task<PagedResult<MstTCGCarPrice>> SearchAsync(MstTCGCarPriceFilter f);
    Task<List<MstTCGCarPrice>> GetAllActiveAsync();
    Task<MstTCGCarPrice?> GetByCodeAsync(string soType, string specCode, string effectiveDate);
    Task<MstTCGCarPrice?> GetByIdAsync(int id);
    Task<MstTCGCarPrice> CreateAsync(MstTCGCarPriceCreateReq req, string user);
    Task<MstTCGCarPrice> UpdateAsync(string soType, string specCode, string effectiveDate, MstTCGCarPriceUpdateReq req, string user);
    Task DeleteAsync(string soType, string specCode, string effectiveDate);
    Task<byte[]> ExportAsync(MstTCGCarPriceFilter f);
}
public class MstTCGCarPriceService(AppDbContext db) : IMstTCGCarPriceService
{
    private IQueryable<MstTCGCarPrice> BuildQuery(MstTCGCarPriceFilter f)
    {
        var q = db.MstTCGCarPrices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SOType, pat, "\\") || EF.Functions.Like(x.SpecCode, pat, "\\") || (x.SpecDescription != null && EF.Functions.Like(x.SpecDescription, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.SOType)) q = q.Where(x => x.SOType == f.SOType.Trim());
        return q;
    }
    public async Task<PagedResult<MstTCGCarPrice>> SearchAsync(MstTCGCarPriceFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SOType).ThenBy(x => x.SpecCode).ThenByDescending(x => x.EffectiveDate).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTCGCarPrice>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTCGCarPrice>> GetAllActiveAsync()
        => await db.MstTCGCarPrices.AsNoTracking().OrderBy(x => x.SOType).ThenBy(x => x.SpecCode).ToListAsync();
    public async Task<MstTCGCarPrice?> GetByCodeAsync(string soType, string specCode, string effectiveDate)
    {
        var s = Wave17Guard.RequireKey(soType, "ErridNDMSSales.Mst_TCGCarPrice_GetByCode_InvalidKeyInput", "SOType không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_TCGCarPrice_GetByCode_InvalidKeyInput", "SpecCode không được rỗng.");
        var d = Wave17Guard.RequireKey(effectiveDate, "ErridNDMSSales.Mst_TCGCarPrice_GetByCode_InvalidKeyInput", "EffectiveDate không được rỗng.");
        return await db.MstTCGCarPrices.AsNoTracking().FirstOrDefaultAsync(x => x.SOType == s && x.SpecCode == sp && x.EffectiveDate == d);
    }
    public async Task<MstTCGCarPrice?> GetByIdAsync(int id) => await db.MstTCGCarPrices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTCGCarPrice> CreateAsync(MstTCGCarPriceCreateReq req, string user)
    {
        var s = Wave17Guard.RequireKey(req.SOType, "ErridNDMSSales.Mst_TCGCarPrice_Create_InvalidKeyInput", "SOType không được rỗng.");
        var sp = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_TCGCarPrice_Create_InvalidKeyInput", "SpecCode không được rỗng.");
        var dt = Wave15Util.ParseDateReq(req.EffectiveDate, "ErridNDMSSales.Mst_TCGCarPrice_Create_InvalidKeyInput", "ErridNDMSSales.Mst_TCGCarPrice_Create_InvalidEffectiveDate", "EffectiveDate").ToString("yyyy-MM-dd");
        var p = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_TCGCarPrice_Create_InvalidUnitPrice", "UnitPrice");
        if (await db.MstTCGCarPrices.AsNoTracking().AnyAsync(x => x.SOType == s && x.SpecCode == sp && x.EffectiveDate == dt))
            throw new CarDomainException("ErridNDMSSales.Mst_TCGCarPrice_CheckDB_CarPriceExist", $"Giá TCG '{s}/{sp}/{dt}' đã tồn tại.", 409);
        var e = new MstTCGCarPrice { SOType = s, SpecCode = sp, SpecDescription = req.SpecDescription?.Trim(), EffectiveDate = dt, UnitPrice = p, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstTCGCarPrices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstTCGCarPrice> UpdateAsync(string soType, string specCode, string effectiveDate, MstTCGCarPriceUpdateReq req, string user)
    {
        var s = Wave17Guard.RequireKey(soType, "ErridNDMSSales.Mst_TCGCarPrice_Update_SOTypeNullOrEmpty", "SOType không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_TCGCarPrice_Update_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var dt = Wave15Util.ParseDateReq(effectiveDate, "ErridNDMSSales.Mst_TCGCarPrice_Update_EffectiveDateNullOrEmpty", "ErridNDMSSales.Mst_TCGCarPrice_Update_EffectiveDateInvalid", "EffectiveDate").ToString("yyyy-MM-dd");
        var e = await db.MstTCGCarPrices.FirstOrDefaultAsync(x => x.SOType == s && x.SpecCode == sp && x.EffectiveDate == dt);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TCGCarPrice_CheckDB_CarPriceNotFound", $"Không tìm thấy '{s}/{sp}/{dt}'.", 404);
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.UnitPrice.HasValue) e.UnitPrice = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_TCGCarPrice_Update_InvalidInput", "UnitPrice");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string soType, string specCode, string effectiveDate)
    {
        var s = Wave17Guard.RequireKey(soType, "ErridNDMSSales.Mst_TCGCarPrice_Delete_InvalidKeyInput", "SOType không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_TCGCarPrice_Delete_InvalidKeyInput", "SpecCode không được rỗng.");
        var d = Wave17Guard.RequireKey(effectiveDate, "ErridNDMSSales.Mst_TCGCarPrice_Delete_InvalidKeyInput", "EffectiveDate không được rỗng.");
        var e = await db.MstTCGCarPrices.FirstOrDefaultAsync(x => x.SOType == s && x.SpecCode == sp && x.EffectiveDate == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TCGCarPrice_CheckDB_CarPriceNotFound", $"Không tìm thấy '{s}/{sp}/{d}'.", 404);
        db.MstTCGCarPrices.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstTCGCarPriceFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.SOType).ThenBy(x => x.SpecCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_TCGCarPrice", ["Loại ĐH", "Spec", "Mô tả", "Hiệu lực", "Đơn giá"], rows, x => [x.SOType, x.SpecCode, x.SpecDescription, x.EffectiveDate, x.UnitPrice]);
    }
}

// 5. MstTCGCarSalePrice
public class MstTCGCarSalePriceFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstTCGCarSalePriceCreateReq { public string SpecCode { get; set; } = ""; public string? SpecDescription { get; set; } public decimal UnitPrice { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstTCGCarSalePriceUpdateReq { public string? SpecDescription { get; set; } public decimal? UnitPrice { get; set; } public string? FlagActive { get; set; } }
public interface IMstTCGCarSalePriceService
{
    Task<PagedResult<MstTCGCarSalePrice>> SearchAsync(MstTCGCarSalePriceFilter f);
    Task<List<MstTCGCarSalePrice>> GetAllActiveAsync();
    Task<MstTCGCarSalePrice?> GetByCodeAsync(string specCode);
    Task<MstTCGCarSalePrice?> GetByIdAsync(int id);
    Task<MstTCGCarSalePrice> CreateAsync(MstTCGCarSalePriceCreateReq req, string user);
    Task<MstTCGCarSalePrice> UpdateAsync(string specCode, MstTCGCarSalePriceUpdateReq req, string user);
    Task DeleteAsync(string specCode);
    Task<byte[]> ExportAsync(MstTCGCarSalePriceFilter f);
}
public class MstTCGCarSalePriceService(AppDbContext db) : IMstTCGCarSalePriceService
{
    private IQueryable<MstTCGCarSalePrice> BuildQuery(MstTCGCarSalePriceFilter f)
    {
        var q = db.MstTCGCarSalePrices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\") || (x.SpecDescription != null && EF.Functions.Like(x.SpecDescription, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTCGCarSalePrice>> SearchAsync(MstTCGCarSalePriceFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTCGCarSalePrice>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTCGCarSalePrice>> GetAllActiveAsync()
        => await db.MstTCGCarSalePrices.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.SpecCode).ToListAsync();
    public async Task<MstTCGCarSalePrice?> GetByCodeAsync(string specCode)
    {
        var k = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_TCGCarSalePrice_GetByCode_InvalidKeyInput", "SpecCode không được rỗng.");
        return await db.MstTCGCarSalePrices.AsNoTracking().FirstOrDefaultAsync(x => x.SpecCode == k);
    }
    public async Task<MstTCGCarSalePrice?> GetByIdAsync(int id) => await db.MstTCGCarSalePrices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTCGCarSalePrice> CreateAsync(MstTCGCarSalePriceCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_TCGCarSalePrice_Create_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var p = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_TCGCarSalePrice_Create_InvalidUnitPrice", "UnitPrice");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_TCGCarSalePrice_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstTCGCarSalePrices.AsNoTracking().AnyAsync(x => x.SpecCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_TCGCarSalePrice_CheckDB_CarPriceExist", $"Giá bán TCG '{k}' đã tồn tại.", 409);
        var e = new MstTCGCarSalePrice { SpecCode = k, SpecDescription = req.SpecDescription?.Trim(), UnitPrice = p, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstTCGCarSalePrices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstTCGCarSalePrice> UpdateAsync(string specCode, MstTCGCarSalePriceUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_TCGCarSalePrice_Update_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var e = await db.MstTCGCarSalePrices.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TCGCarSalePrice_CheckDB_CarPriceNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.UnitPrice.HasValue) e.UnitPrice = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_TCGCarSalePrice_Update_InvalidInput", "UnitPrice");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_TCGCarSalePrice_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string specCode)
    {
        var k = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_TCGCarSalePrice_Delete_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var e = await db.MstTCGCarSalePrices.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TCGCarSalePrice_CheckDB_CarPriceNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstTCGCarSalePrices.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstTCGCarSalePriceFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.SpecCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_TCGCarSalePrice", ["Spec", "Mô tả", "Đơn giá", "Hoạt động"], rows, x => [x.SpecCode, x.SpecDescription, x.UnitPrice, x.FlagActive]);
    }
}

// 6. MstTraining
public class MstTrainingFilter
{
    public string? KeyWord { get; set; }
    public string? TrainingUserCode { get; set; }
    public string? TrainingName { get; set; }
    public string? TrainingDepartment { get; set; }
    public string? DealerCode { get; set; }
    public string? Trainer { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}
public class MstTrainingCreateReq
{
    public string? TrainingCode { get; set; }
    public string TrainingUserCode { get; set; } = "";
    public string TrainingName { get; set; } = "";
    public string TrainingDepartment { get; set; } = "";
    public string? TrainingDepartmentName { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string Trainer { get; set; } = "";
    public string? TrainerName { get; set; }
    public string? TrainerTypeName { get; set; }
    public string? Description { get; set; }
    public string? FlagActive { get; set; } = "1";
}
public class MstTrainingUpdateReq
{
    public string? TrainingUserCode { get; set; }
    public string? TrainingName { get; set; }
    public string? TrainingDepartment { get; set; }
    public string? TrainingDepartmentName { get; set; }
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? Trainer { get; set; }
    public string? TrainerName { get; set; }
    public string? TrainerTypeName { get; set; }
    public string? Description { get; set; }
    public string? FlagActive { get; set; }
}
public interface IMstTrainingService
{
    Task<PagedResult<MstTraining>> SearchAsync(MstTrainingFilter f);
    Task<List<MstTraining>> GetAllActiveAsync();
    Task<MstTraining?> GetByCodeAsync(string trainingCode);
    Task<MstTraining?> GetByIdAsync(int id);
    Task<MstTraining> CreateAsync(MstTrainingCreateReq req, string user);
    Task<MstTraining> UpdateAsync(string trainingCode, MstTrainingUpdateReq req, string user);
    Task DeleteAsync(string trainingCode);
    Task<byte[]> ExportAsync(MstTrainingFilter f);
}
public class MstTrainingService(AppDbContext db) : IMstTrainingService
{
    private IQueryable<MstTraining> BuildQuery(MstTrainingFilter f)
    {
        var q = db.MstTrainings.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TrainingCode, pat, "\\")
                || EF.Functions.Like(x.TrainingUserCode, pat, "\\")
                || EF.Functions.Like(x.TrainingName, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TrainingUserCode))
        {
            var pat = Wave15Util.LikePat(f.TrainingUserCode);
            q = q.Where(x => EF.Functions.Like(x.TrainingUserCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TrainingName))
        {
            var pat = Wave15Util.LikePat(f.TrainingName);
            q = q.Where(x => EF.Functions.Like(x.TrainingName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TrainingDepartment)) q = q.Where(x => x.TrainingDepartment == f.TrainingDepartment.Trim());
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.Trainer)) q = q.Where(x => x.Trainer == f.Trainer.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTraining>> SearchAsync(MstTrainingFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TrainingCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTraining>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTraining>> GetAllActiveAsync()
        => await db.MstTrainings.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.TrainingCode).ToListAsync();
    public async Task<MstTraining?> GetByCodeAsync(string trainingCode)
    {
        var k = Wave17Guard.RequireKey(trainingCode, "ErrHTC.Mst_Training_Get_HQ", "TrainingCode không được rỗng.");
        return await db.MstTrainings.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TrainingCode == k);
    }
    public async Task<MstTraining?> GetByIdAsync(int id)
        => await db.MstTrainings.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTraining> CreateAsync(MstTrainingCreateReq req, string user)
    {
        var uCode = Wave17Guard.RequireKey(req.TrainingUserCode, "ErrHTC.Mst_Training_Create_InvalidTrainingUserCode", "TrainingUserCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.TrainingName, "ErrHTC.Mst_Training_Create_InvalidTrainingName", "TrainingName không được rỗng.");
        var dept = Wave17Guard.RequireKey(req.TrainingDepartment, "ErrHTC.Mst_Training_Create_InvalidTrainingDepartment", "TrainingDepartment không được rỗng.");
        var dealer = Wave17Guard.RequireKey(req.DealerCode, "ErrHTC.MstTrainingCreateMultiHQ_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
        var trainer = Wave17Guard.RequireKey(req.Trainer, "ErrHTC.Mst_Training_Create_InvalidTrainer", "Trainer không được rỗng.");
        if (trainer == "NOIBO" && string.IsNullOrWhiteSpace(req.TrainerName))
            throw new CarDomainException("ErrHTC.MstTrainingCreateMultiHQ_TrainerNameNullOrEmpty", "TrainerName bắt buộc khi giảng viên là NOIBO.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.CommonAppData_InvalidFlagActiveMstTrainingNotMatch", "FlagActive");
        var code = string.IsNullOrWhiteSpace(req.TrainingCode) ? uCode : req.TrainingCode.Trim();
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (await db.MstTrainings.AsNoTracking().AnyAsync(x => x.TrainingCode == code || x.TrainingUserCode == uCode))
                throw new CarDomainException("ErrHTC.Mst_Training_Create_ExistTrainingUserCode", $"Khóa đào tạo '{code}/{uCode}' đã tồn tại.", 409);
            var e = new MstTraining
            {
                TrainingCode = code, TrainingUserCode = uCode, TrainingName = name, TrainingDepartment = dept,
                TrainingDepartmentName = req.TrainingDepartmentName?.Trim(), DealerCode = dealer, DealerName = req.DealerName?.Trim(),
                Trainer = trainer, TrainerName = req.TrainerName?.Trim(), TrainerTypeName = req.TrainerTypeName?.Trim(),
                Description = req.Description?.Trim(), FlagActive = fa, LogLUDatetime = DateTime.UtcNow, LogLUBy = user
            };
            db.MstTrainings.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstTraining> UpdateAsync(string trainingCode, MstTrainingUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(trainingCode, "ErrHTC.Mst_Training_Get_HQ", "TrainingCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstTrainings.FirstOrDefaultAsync(x => x.TrainingCode == k);
            if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstTrainingNotFound", $"Không tìm thấy '{k}'.", 404);
            if (req.TrainingUserCode is not null)
            {
                var u = Wave17Guard.RequireKey(req.TrainingUserCode, "ErrHTC.Mst_Training_Create_InvalidTrainingUserCode", "TrainingUserCode không được rỗng.");
                if (u != e.TrainingUserCode && await db.MstTrainings.AsNoTracking().AnyAsync(x => x.TrainingUserCode == u && x.TrainingCode != k))
                    throw new CarDomainException("ErrHTC.Mst_Training_Create_ExistTrainingUserCode", $"Mã '{u}' đã tồn tại.", 409);
                e.TrainingUserCode = u;
            }
            if (req.TrainingName is not null) e.TrainingName = Wave17Guard.RequireKey(req.TrainingName, "ErrHTC.Mst_Training_Create_InvalidTrainingName", "TrainingName không được rỗng.");
            if (req.TrainingDepartment is not null) e.TrainingDepartment = Wave17Guard.RequireKey(req.TrainingDepartment, "ErrHTC.Mst_Training_Create_InvalidTrainingDepartment", "TrainingDepartment không được rỗng.");
            if (req.TrainingDepartmentName is not null) e.TrainingDepartmentName = req.TrainingDepartmentName.Trim();
            if (req.DealerCode is not null) e.DealerCode = Wave17Guard.RequireKey(req.DealerCode, "ErrHTC.MstTrainingCreateMultiHQ_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
            if (req.DealerName is not null) e.DealerName = req.DealerName.Trim();
            if (req.Trainer is not null) e.Trainer = Wave17Guard.RequireKey(req.Trainer, "ErrHTC.Mst_Training_Create_InvalidTrainer", "Trainer không được rỗng.");
            if (req.TrainerName is not null) e.TrainerName = req.TrainerName.Trim();
            if (e.Trainer == "NOIBO" && string.IsNullOrWhiteSpace(e.TrainerName))
                throw new CarDomainException("ErrHTC.MstTrainingCreateMultiHQ_TrainerNameNullOrEmpty", "TrainerName bắt buộc khi giảng viên là NOIBO.");
            if (req.TrainerTypeName is not null) e.TrainerTypeName = req.TrainerTypeName.Trim();
            if (req.Description is not null) e.Description = req.Description.Trim();
            if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.CommonAppData_InvalidFlagActiveMstTrainingNotMatch", "FlagActive");
            e.LogLUDatetime = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task DeleteAsync(string trainingCode)
    {
        var k = Wave17Guard.RequireKey(trainingCode, "ErrHTC.MstTrainingDeleteHQ_TrainingCodeNullOrEmpty", "TrainingCode không được rỗng.");
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstTrainings.Include(x => x.Details).FirstOrDefaultAsync(x => x.TrainingCode == k);
            if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstTrainingNotFound", $"Không tìm thấy '{k}'.", 404);
            db.MstTrainings.Remove(e);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(MstTrainingFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.TrainingCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_Training", ["Mã hệ thống", "Mã khóa", "Tên khóa", "Bộ phận", "Đơn vị", "Giảng viên", "Hoạt động"], rows, x => [x.TrainingCode, x.TrainingUserCode, x.TrainingName, x.TrainingDepartment, x.DealerCode, x.Trainer, x.FlagActive]);
    }
}

// 7. MstTrainingDtl
public class MstTrainingDtlFilter
{
    public string? KeyWord { get; set; }
    public string? TrainingCode { get; set; }
    public string? SMHyundaiCode { get; set; }
    public string? OrganizeDate { get; set; }
    public string? SMName { get; set; }
    public string? TrainingName { get; set; }
    public string? TrainingUserCode { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}
public class MstTrainingDtlCreateReq
{
    public string? TrainingDtlCode { get; set; }
    public string TrainingCode { get; set; } = "";
    public string SMHyundaiCode { get; set; } = "";
    public string? SMCode { get; set; }
    public string? FormalityTraining { get; set; }
    public string OrganizeDate { get; set; } = "";
    public string Place { get; set; } = "";
    public string? ResultIn { get; set; }
    public string? ResultOut { get; set; }
    public string? MS_SMName { get; set; }
    public string? MD_DealerCode { get; set; }
    public string? MD_DealerName { get; set; }
    public string? FlagActive { get; set; } = "1";
}
public class MstTrainingDtlUpdateReq
{
    public string? TrainingCode { get; set; }
    public string? SMHyundaiCode { get; set; }
    public string? SMCode { get; set; }
    public string? FormalityTraining { get; set; }
    public string? OrganizeDate { get; set; }
    public string? Place { get; set; }
    public string? ResultIn { get; set; }
    public string? ResultOut { get; set; }
    public string? MS_SMName { get; set; }
    public string? MD_DealerCode { get; set; }
    public string? MD_DealerName { get; set; }
    public string? FlagActive { get; set; }
}
public interface IMstTrainingDtlService
{
    Task<PagedResult<MstTrainingDtl>> SearchAsync(MstTrainingDtlFilter f);
    Task<List<MstTrainingDtl>> SearchBySMHyundaiCodeAsync(string smHyundaiCode);
    Task<MstTrainingDtl?> GetByCodeAsync(string trainingDtlCode);
    Task<MstTrainingDtl?> GetByIdAsync(int id);
    Task<MstTrainingDtl> CreateAsync(MstTrainingDtlCreateReq req, string user);
    Task<MstTrainingDtl> UpdateAsync(string trainingDtlCode, MstTrainingDtlUpdateReq req, string user);
    Task DeleteAsync(string trainingDtlCode);
    Task<byte[]> ExportAsync(MstTrainingDtlFilter f);
}
public class MstTrainingDtlService(AppDbContext db) : IMstTrainingDtlService
{
    private IQueryable<MstTrainingDtl> BuildQuery(MstTrainingDtlFilter f)
    {
        var q = db.MstTrainingDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TrainingDtlCode, pat, "\\")
                || EF.Functions.Like(x.TrainingCode, pat, "\\")
                || EF.Functions.Like(x.SMHyundaiCode, pat, "\\")
                || (x.MS_SMName != null && EF.Functions.Like(x.MS_SMName, pat, "\\"))
                || EF.Functions.Like(x.Place, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TrainingCode)) q = q.Where(x => x.TrainingCode == f.TrainingCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.SMHyundaiCode)) q = q.Where(x => x.SMHyundaiCode == f.SMHyundaiCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.OrganizeDate)) q = q.Where(x => x.OrganizeDate == f.OrganizeDate.Trim());
        if (!string.IsNullOrWhiteSpace(f.SMName))
        {
            var pat = Wave15Util.LikePat(f.SMName);
            q = q.Where(x => x.MS_SMName != null && EF.Functions.Like(x.MS_SMName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TrainingName))
        {
            var pat = Wave15Util.LikePat(f.TrainingName);
            q = q.Where(x => x.MST_TrainingName != null && EF.Functions.Like(x.MST_TrainingName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TrainingUserCode))
        {
            var pat = Wave15Util.LikePat(f.TrainingUserCode);
            q = q.Where(x => x.MST_TrainingUserCode != null && EF.Functions.Like(x.MST_TrainingUserCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTrainingDtl>> SearchAsync(MstTrainingDtlFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TrainingDtlCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTrainingDtl>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTrainingDtl>> SearchBySMHyundaiCodeAsync(string smHyundaiCode)
    {
        var k = Wave17Guard.RequireKey(smHyundaiCode, "ErrHTC.MstTrainingDtlCreateHQ_SMHyundaiCodeNullOrEmpty", "SMHyundaiCode không được rỗng.");
        return await db.MstTrainingDtls.AsNoTracking().Where(x => x.SMHyundaiCode == k).OrderByDescending(x => x.OrganizeDate).ToListAsync();
    }
    public async Task<MstTrainingDtl?> GetByCodeAsync(string trainingDtlCode)
    {
        var k = Wave17Guard.RequireKey(trainingDtlCode, "ErrHTC.MstTrainingDtlGetHQByTrainingDtlCode_TrainingDtlCodeNullOrEmpty", "TrainingDtlCode không được rỗng.");
        return await db.MstTrainingDtls.AsNoTracking().FirstOrDefaultAsync(x => x.TrainingDtlCode == k);
    }
    public async Task<MstTrainingDtl?> GetByIdAsync(int id) => await db.MstTrainingDtls.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTrainingDtl> CreateAsync(MstTrainingDtlCreateReq req, string user)
    {
        var tCode = Wave17Guard.RequireKey(req.TrainingCode, "ErrHTC.MstTrainingDtlCreateHQ_TrainingCodeNullOrEmpty", "TrainingCode không được rỗng.");
        var smCode = Wave17Guard.RequireKey(req.SMHyundaiCode, "ErrHTC.MstTrainingDtlCreateHQ_SMHyundaiCodeNullOrEmpty", "SMHyundaiCode không được rỗng.");
        var orgDate = Wave15Util.ParseDateReq(req.OrganizeDate, "ErrHTC.MstTrainingDtlCreateHQ_OrganizeDateNullOrEmpty", "ErrHTC.Mst_TrainingDtl_CreateMulti_InvalidOrganizeDate", "OrganizeDate").ToString("yyyy-MM-dd");
        var place = Wave17Guard.RequireKey(req.Place, "ErrHTC.MstTrainingDtlCreateHQ_PlaceNullOrEmpty", "Place không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.CommonAppData_InvalidFlagActiveMstTrainingDtlNotMatch", "FlagActive");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var header = await db.MstTrainings.AsNoTracking().FirstOrDefaultAsync(x => x.TrainingCode == tCode);
            if (header == null) throw new CarDomainException("ErrHTC.MstTrainingDtlCreateHQ_TrainingCodeNotExist", $"Khóa đào tạo '{tCode}' không tồn tại.");
            if (await db.MstSalesMen.AsNoTracking().AnyAsync() && !await db.MstSalesMen.AsNoTracking().AnyAsync(x => x.SMHyundaiCode == smCode))
                throw new CarDomainException("ErrHTC.MstTrainingDtlCreateHQ_SMHyundaiCodeNotExist", $"Nhân viên '{smCode}' không tồn tại trong Mst_SalesMan.");
            if (await db.MstTrainingDtls.AsNoTracking().AnyAsync(x => x.TrainingCode == tCode && x.SMHyundaiCode == smCode && x.OrganizeDate == orgDate))
                throw new CarDomainException("ErrHTC.MstTrainingDtlCreateHQ_MstTrainingDtlExist", $"Chi tiết '{tCode}/{smCode}/{orgDate}' đã tồn tại.", 409);
            if (await db.MstTrainingDtls.AsNoTracking().AnyAsync(x => x.SMHyundaiCode == smCode && x.OrganizeDate == orgDate && x.TrainingCode != tCode))
                throw new CarDomainException("ErrHTC.Mst_TrainingDtl_CreateMulti_ExistOrganizeDate", $"Nhân viên '{smCode}' đã học khóa khác trong ngày '{orgDate}'.", 409);
            var dtlCode = string.IsNullOrWhiteSpace(req.TrainingDtlCode) ? $"TD-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}" : req.TrainingDtlCode.Trim();
            if (await db.MstTrainingDtls.AsNoTracking().AnyAsync(x => x.TrainingDtlCode == dtlCode))
                throw new CarDomainException("ErrHTC.CommonAppData_MstTrainingDtlExist", $"Mã chi tiết '{dtlCode}' đã tồn tại.", 409);
            var e = new MstTrainingDtl
            {
                MstTrainingId = header.Id, TrainingDtlCode = dtlCode, TrainingCode = tCode, SMHyundaiCode = smCode,
                SMCode = req.SMCode?.Trim(), FormalityTraining = req.FormalityTraining?.Trim(), OrganizeDate = orgDate,
                Place = place, ResultIn = req.ResultIn?.Trim(), ResultOut = req.ResultOut?.Trim(),
                MST_TrainingUserCode = header.TrainingUserCode, MST_TrainingDepartment = header.TrainingDepartment, MST_TrainingName = header.TrainingName,
                MS_SMHyundaiCode = smCode, MS_SMName = req.MS_SMName?.Trim(), MD_DealerCode = req.MD_DealerCode?.Trim() ?? header.DealerCode,
                MD_DealerName = req.MD_DealerName?.Trim() ?? header.DealerName, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
            };
            db.MstTrainingDtls.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstTrainingDtl> UpdateAsync(string trainingDtlCode, MstTrainingDtlUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(trainingDtlCode, "ErrHTC.MstTrainingDtlGetHQByTrainingDtlCode_TrainingDtlCodeNullOrEmpty", "TrainingDtlCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstTrainingDtls.FirstOrDefaultAsync(x => x.TrainingDtlCode == k);
            if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstTrainingDtlNotFound", $"Không tìm thấy '{k}'.", 404);
            if (req.TrainingCode is not null)
            {
                var tc = Wave17Guard.RequireKey(req.TrainingCode, "ErrHTC.MstTrainingDtlCreateHQ_TrainingCodeNullOrEmpty", "TrainingCode không được rỗng.");
                var header = await db.MstTrainings.AsNoTracking().FirstOrDefaultAsync(x => x.TrainingCode == tc);
                if (header == null) throw new CarDomainException("ErrHTC.MstTrainingDtlCreateHQ_TrainingCodeNotExist", $"Khóa đào tạo '{tc}' không tồn tại.");
                e.TrainingCode = tc; e.MstTrainingId = header.Id;
                e.MST_TrainingUserCode = header.TrainingUserCode; e.MST_TrainingDepartment = header.TrainingDepartment; e.MST_TrainingName = header.TrainingName;
            }
            if (req.SMHyundaiCode is not null)
            {
                var sm = Wave17Guard.RequireKey(req.SMHyundaiCode, "ErrHTC.MstTrainingDtlCreateHQ_SMHyundaiCodeNullOrEmpty", "SMHyundaiCode");
                if (await db.MstSalesMen.AsNoTracking().AnyAsync() && !await db.MstSalesMen.AsNoTracking().AnyAsync(x => x.SMHyundaiCode == sm))
                    throw new CarDomainException("ErrHTC.MstTrainingDtlCreateHQ_SMHyundaiCodeNotExist", $"Nhân viên '{sm}' không tồn tại trong Mst_SalesMan.");
                e.SMHyundaiCode = sm; e.MS_SMHyundaiCode = sm;
            }
            if (req.SMCode is not null) e.SMCode = req.SMCode.Trim();
            if (req.FormalityTraining is not null) e.FormalityTraining = req.FormalityTraining.Trim();
            if (req.OrganizeDate is not null) e.OrganizeDate = Wave15Util.ParseDateReq(req.OrganizeDate, "ErrHTC.MstTrainingDtlCreateHQ_OrganizeDateNullOrEmpty", "ErrHTC.Mst_TrainingDtl_CreateMulti_InvalidOrganizeDate", "OrganizeDate").ToString("yyyy-MM-dd");
            if (req.Place is not null) e.Place = Wave17Guard.RequireKey(req.Place, "ErrHTC.MstTrainingDtlCreateHQ_PlaceNullOrEmpty", "Place không được rỗng.");
            if (req.ResultIn is not null) e.ResultIn = req.ResultIn.Trim();
            if (req.ResultOut is not null) e.ResultOut = req.ResultOut.Trim();
            if (req.MS_SMName is not null) e.MS_SMName = req.MS_SMName.Trim();
            if (req.MD_DealerCode is not null) e.MD_DealerCode = req.MD_DealerCode.Trim();
            if (req.MD_DealerName is not null) e.MD_DealerName = req.MD_DealerName.Trim();
            if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.CommonAppData_InvalidFlagActiveMstTrainingDtlNotMatch", "FlagActive");
            if (await db.MstTrainingDtls.AsNoTracking().AnyAsync(x => x.TrainingCode == e.TrainingCode && x.SMHyundaiCode == e.SMHyundaiCode && x.OrganizeDate == e.OrganizeDate && x.TrainingDtlCode != k))
                throw new CarDomainException("ErrHTC.MstTrainingDtlCreateHQ_MstTrainingDtlExist", "Bản ghi trùng khóa đào tạo/nhân sự/ngày.", 409);
            if (await db.MstTrainingDtls.AsNoTracking().AnyAsync(x => x.SMHyundaiCode == e.SMHyundaiCode && x.OrganizeDate == e.OrganizeDate && x.TrainingCode != e.TrainingCode && x.TrainingDtlCode != k))
                throw new CarDomainException("ErrHTC.Mst_TrainingDtl_CreateMulti_ExistOrganizeDate", $"Nhân viên '{e.SMHyundaiCode}' đã học khóa khác trong ngày '{e.OrganizeDate}'.", 409);
            e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task DeleteAsync(string trainingDtlCode)
    {
        var k = Wave17Guard.RequireKey(trainingDtlCode, "ErrHTC.MstTrainingDtlGetHQByTrainingDtlCode_TrainingDtlCodeNullOrEmpty", "TrainingDtlCode không được rỗng.");
        var e = await db.MstTrainingDtls.FirstOrDefaultAsync(x => x.TrainingDtlCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstTrainingDtlNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstTrainingDtls.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstTrainingDtlFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.TrainingDtlCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_TrainingDtl", ["Mã CT", "Mã khóa", "Mã NV", "Họ tên", "Ngày TC", "Địa điểm", "KQ vào", "KQ ra"], rows, x => [x.TrainingDtlCode, x.TrainingCode, x.SMHyundaiCode, x.MS_SMName, x.OrganizeDate, x.Place, x.ResultIn, x.ResultOut]);
    }
}

// 8. MstTranspFee (Mst_TranspFeeVer + Mst_TranspFee)
public class MstTranspFeeFilter { public string? KeyWord { get; set; } public string? TFVCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstTranspFeeItemInput
{
    public string ProvinceCodeFrom { get; set; } = "";
    public string DistrictCodeFrom { get; set; } = "";
    public string ProvinceCodeTo { get; set; } = "";
    public string DistrictCodeTo { get; set; } = "";
    public string TransporterCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public decimal ValFee { get; set; }
    public int ExpectedDays { get; set; }
    public string? ProvinceNameFrom { get; set; }
    public string? ProvinceNameTo { get; set; }
    public string? DistrictNameFrom { get; set; }
    public string? DistrictNameTo { get; set; }
    public string? TransporterName { get; set; }
    public string? ModelName { get; set; }
}
public class MstTranspFeeCreateReq
{
    public string TFVCode { get; set; } = "";
    public string? CreatedDate { get; set; }
    public string? FlagActive { get; set; } = "1";
    public List<MstTranspFeeItemInput> Details { get; set; } = [];
    // Hỗ trợ form phẳng 1 dòng từ UI Create:
    public string? ProvinceCodeFrom { get; set; }
    public string? DistrictCodeFrom { get; set; }
    public string? ProvinceCodeTo { get; set; }
    public string? DistrictCodeTo { get; set; }
    public string? TransporterCode { get; set; }
    public string? ModelCode { get; set; }
    public decimal? ValFee { get; set; }
    public int? ExpectedDays { get; set; }
}
public class MstTranspFeeUpdateReq
{
    public string? FlagActive { get; set; }
    public List<MstTranspFeeItemInput>? Details { get; set; }
}
public interface IMstTranspFeeService
{
    Task<PagedResult<MstTranspFee>> SearchAsync(MstTranspFeeFilter f);
    Task<List<MstTranspFeeVer>> GetTFVCodesAsync();
    Task<MstTranspFeeVer?> GetByTFVCodeAsync(string tfvCode);
    Task<MstTranspFeeVer?> GetVerByIdAsync(int id);
    Task<MstTranspFeeVer> CreateAsync(MstTranspFeeCreateReq req, string user);
    Task<MstTranspFeeVer> UpdateAsync(string tfvCode, MstTranspFeeUpdateReq req, string user);
    Task DeleteAsync(string tfvCode);
    Task<byte[]> ExportAsync(MstTranspFeeFilter f);
}
public class MstTranspFeeService(AppDbContext db) : IMstTranspFeeService
{
    private IQueryable<MstTranspFee> BuildQuery(MstTranspFeeFilter f)
    {
        var q = db.MstTranspFees.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TFVCode, pat, "\\")
                || EF.Functions.Like(x.ProvinceCodeFrom, pat, "\\")
                || EF.Functions.Like(x.ProvinceCodeTo, pat, "\\")
                || EF.Functions.Like(x.TransporterCode, pat, "\\")
                || EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TFVCode)) q = q.Where(x => x.TFVCode == f.TFVCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.Version != null && x.Version.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTranspFee>> SearchAsync(MstTranspFeeFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TFVCode).ThenBy(x => x.ProvinceCodeFrom).ThenBy(x => x.ProvinceCodeTo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTranspFee>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTranspFeeVer>> GetTFVCodesAsync()
        => await db.MstTranspFeeVers.AsNoTracking().OrderByDescending(x => x.CreatedDate).ThenBy(x => x.TFVCode).ToListAsync();
    public async Task<MstTranspFeeVer?> GetByTFVCodeAsync(string tfvCode)
    {
        var k = Wave17Guard.RequireKey(tfvCode, "ErrHTC.Mst_TranspFeeVer_Create_TFVCodeNullOrEmpty", "TFVCode không được rỗng.");
        return await db.MstTranspFeeVers.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TFVCode == k);
    }
    public async Task<MstTranspFeeVer?> GetVerByIdAsync(int id)
        => await db.MstTranspFeeVers.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);
    private static List<MstTranspFee> ValidateBuildDetails(string tfvCode, List<MstTranspFeeItemInput> items, string user)
    {
        if (items.Count == 0)
            throw new CarDomainException("ErrHTC.Mst_TranspFeeVer_Create_TableDetailBeBlank", "Danh sách chi tiết biểu cước không được rỗng.");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var list = new List<MstTranspFee>(items.Count);
        foreach (var d in items)
        {
            var pf = Wave17Guard.RequireKey(d.ProvinceCodeFrom, "ErrHTC.MstTranspFee_Import_InvalidProvinceCodeFrom", "ProvinceCodeFrom không được rỗng.");
            var df = Wave17Guard.RequireKey(d.DistrictCodeFrom, "ErrHTC.MstTranspFee_Import_InvalidDistrictCodeFrom", "DistrictCodeFrom không được rỗng.");
            var pt = Wave17Guard.RequireKey(d.ProvinceCodeTo, "ErrHTC.MstTranspFee_Import_InvalidProvinceCodeTo", "ProvinceCodeTo không được rỗng.");
            var dt = Wave17Guard.RequireKey(d.DistrictCodeTo, "ErrHTC.MstTranspFee_Import_InvalidDistrictCodeTo", "DistrictCodeTo không được rỗng.");
            if (string.Equals(pf, pt, StringComparison.OrdinalIgnoreCase) && string.Equals(df, dt, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErrHTC.Mst_TranspFeeVer_Create_InvalidDistrict", $"Điểm đi ({pf}/{df}) không được trùng điểm đến ({pt}/{dt}).");
            var tr = Wave17Guard.RequireKey(d.TransporterCode, "ErrHTC.Mst_TranspFeeVer_Create_InvalidInput", "TransporterCode không được rỗng.");
            var mc = Wave17Guard.RequireKey(d.ModelCode, "ErrHTC.Mst_TranspFeeVer_Create_InvalidInput", "ModelCode không được rỗng.");
            var fee = Wave19Guard.RequireNonNeg(d.ValFee, "ErrHTC.MstTranspFee_Import_InvalidValFee", "ValFee");
            var days = Wave19Guard.RequireNonNegInt(d.ExpectedDays, "ErrHTC.MstTranspFee_Import_InvalidExpectedDays", "ExpectedDays");
            var dupKey = $"{pf}|{df}|{pt}|{dt}|{tr}|{mc}";
            if (!seen.Add(dupKey))
                throw new CarDomainException("ErrHTC.Mst_TranspFeeVer_Create_DuplicateKeyDetail", $"Trùng tuyến cước '{dupKey}'.", 409);
            list.Add(new MstTranspFee
            {
                TFVCode = tfvCode, ProvinceCodeFrom = pf, DistrictCodeFrom = df, ProvinceCodeTo = pt, DistrictCodeTo = dt,
                TransporterCode = tr, ModelCode = mc, ValFee = fee, ExpectedDays = days,
                ProvinceNameFrom = d.ProvinceNameFrom?.Trim(), ProvinceNameTo = d.ProvinceNameTo?.Trim(),
                DistrictNameFrom = d.DistrictNameFrom?.Trim(), DistrictNameTo = d.DistrictNameTo?.Trim(),
                TransporterName = d.TransporterName?.Trim(), ModelName = d.ModelName?.Trim(),
                LogLUDateTime = DateTime.UtcNow, LogLUBy = user
            });
        }
        return list;
    }
    public async Task<MstTranspFeeVer> CreateAsync(MstTranspFeeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.TFVCode, "ErrHTC.Mst_TranspFeeVer_Create_TFVCodeNullOrEmpty", "TFVCode không được rỗng.");
        var items = req.Details.Count > 0 ? req.Details
            : (!string.IsNullOrWhiteSpace(req.ProvinceCodeFrom) ? [new MstTranspFeeItemInput
            {
                ProvinceCodeFrom = req.ProvinceCodeFrom ?? "", DistrictCodeFrom = req.DistrictCodeFrom ?? "",
                ProvinceCodeTo = req.ProvinceCodeTo ?? "", DistrictCodeTo = req.DistrictCodeTo ?? "",
                TransporterCode = req.TransporterCode ?? "", ModelCode = req.ModelCode ?? "",
                ValFee = req.ValFee ?? 0m, ExpectedDays = req.ExpectedDays ?? 0
            }] : []);
        var details = ValidateBuildDetails(k, items, user);
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_TranspFeeVer_Create_InvalidInput", "FlagActive");
        var cdate = string.IsNullOrWhiteSpace(req.CreatedDate) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : Wave15Util.ParseDateReq(req.CreatedDate, "ErrHTC.Mst_TranspFeeVer_Create_InvalidInput", "ErrHTC.Mst_TranspFeeVer_Create_InvalidInput", "CreatedDate").ToString("yyyy-MM-dd");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (await db.MstTranspFeeVers.AsNoTracking().AnyAsync(x => x.TFVCode == k))
                throw new CarDomainException("ErrHTC.Mst_TranspFeeVer_CheckDB_TFVCodeExist", $"Phiên bản '{k}' đã tồn tại.", 409);
            var ver = new MstTranspFeeVer { TFVCode = k, CreatedDate = cdate, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user, Details = details };
            db.MstTranspFeeVers.Add(ver);
            await db.SaveChangesAsync();
            return ver;
        });
    }
    public async Task<MstTranspFeeVer> UpdateAsync(string tfvCode, MstTranspFeeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(tfvCode, "ErrHTC.Mst_TranspFeeVer_Create_TFVCodeNullOrEmpty", "TFVCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var ver = await db.MstTranspFeeVers.Include(x => x.Details).FirstOrDefaultAsync(x => x.TFVCode == k);
            if (ver == null) throw new CarDomainException("ErrHTC.Mst_TranspFeeVer_CheckDB_TFVCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            if (req.FlagActive is not null) ver.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_TranspFeeVer_Create_InvalidInput", "FlagActive");
            if (req.Details is not null)
            {
                var next = ValidateBuildDetails(k, req.Details, user);
                db.MstTranspFees.RemoveRange(ver.Details);
                await db.SaveChangesAsync();
                foreach (var d in next) d.MstTranspFeeVerId = ver.Id;
                db.MstTranspFees.AddRange(next);
            }
            ver.LogLUDateTime = DateTime.UtcNow; ver.LogLUBy = user;
            await db.SaveChangesAsync();
            return (await db.MstTranspFeeVers.AsNoTracking().Include(x => x.Details).FirstAsync(x => x.Id == ver.Id));
        });
    }
    public async Task DeleteAsync(string tfvCode)
    {
        var k = Wave17Guard.RequireKey(tfvCode, "ErrHTC.Mst_TranspFeeVer_Create_TFVCodeNullOrEmpty", "TFVCode không được rỗng.");
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var ver = await db.MstTranspFeeVers.Include(x => x.Details).FirstOrDefaultAsync(x => x.TFVCode == k);
            if (ver == null) throw new CarDomainException("ErrHTC.Mst_TranspFeeVer_CheckDB_TFVCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            db.MstTranspFeeVers.Remove(ver);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(MstTranspFeeFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.TFVCode).ThenBy(x => x.ProvinceCodeFrom).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_TranspFee", ["Phiên bản", "Tỉnh đi", "Huyện đi", "Tỉnh đến", "Huyện đến", "ĐVVT", "Model", "Cước phí", "Số ngày"], rows, x => [x.TFVCode, x.ProvinceCodeFrom, x.DistrictCodeFrom, x.ProvinceCodeTo, x.DistrictCodeTo, x.TransporterCode, x.ModelCode, x.ValFee, x.ExpectedDays]);
    }
}

// 9. MstTransporter
public class MstTransporterFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstTransporterCreateReq
{
    public string TransporterCode { get; set; } = "";
    public string TransporterName { get; set; } = "";
    public string TransportContractNo { get; set; } = "";
    public string? Address { get; set; }
    public string? PhoneNo { get; set; }
    public string? FaxNo { get; set; }
    public string? DirectorFullName { get; set; }
    public string? DirectorPhoneNo { get; set; }
    public string? ContactorFullName { get; set; }
    public string? ContactorPhoneNo { get; set; }
    public string? Remark { get; set; }
    public string? BizUserType { get; set; }
    public string? FlagActive { get; set; } = "1";
}
public class MstTransporterUpdateReq
{
    public string? TransporterName { get; set; }
    public string? TransportContractNo { get; set; }
    public string? Address { get; set; }
    public string? PhoneNo { get; set; }
    public string? FaxNo { get; set; }
    public string? DirectorFullName { get; set; }
    public string? DirectorPhoneNo { get; set; }
    public string? ContactorFullName { get; set; }
    public string? ContactorPhoneNo { get; set; }
    public string? Remark { get; set; }
    public string? BizUserType { get; set; }
    public string? FlagActive { get; set; }
}
public interface IMstTransporterService
{
    Task<PagedResult<MstTransporter>> SearchAsync(MstTransporterFilter f);
    Task<List<MstTransporter>> GetAllActiveAsync();
    Task<MstTransporter?> GetByCodeAsync(string code);
    Task<MstTransporter?> GetByIdAsync(int id);
    Task<MstTransporter> CreateAsync(MstTransporterCreateReq req, string user);
    Task<MstTransporter> UpdateAsync(string code, MstTransporterUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstTransporterFilter f);
}
public class MstTransporterService(AppDbContext db) : IMstTransporterService
{
    private IQueryable<MstTransporter> BuildQuery(MstTransporterFilter f)
    {
        var q = db.MstTransporters.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TransporterCode, pat, "\\") || EF.Functions.Like(x.TransporterName, pat, "\\") || EF.Functions.Like(x.TransportContractNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTransporter>> SearchAsync(MstTransporterFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TransporterCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTransporter>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTransporter>> GetAllActiveAsync()
        => await db.MstTransporters.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.TransporterCode).ToListAsync();
    public async Task<MstTransporter?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Transporter_Get", "TransporterCode không được rỗng.");
        return await db.MstTransporters.AsNoTracking().FirstOrDefaultAsync(x => x.TransporterCode == k);
    }
    public async Task<MstTransporter?> GetByIdAsync(int id) => await db.MstTransporters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTransporter> CreateAsync(MstTransporterCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.TransporterCode, "ErridNDMSSales.Mst_Transporter_Create_InvalidTransporterCode", "TransporterCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.TransporterName, "ErridNDMSSales.Mst_Transporter_Create_InvalidTransporterName", "TransporterName không được rỗng.");
        var cNo = Wave17Guard.RequireKey(req.TransportContractNo, "ErridNDMSSales.Mst_Transporter_Create_InvalidTransportContractNo", "TransportContractNo không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Transporter_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstTransporters.AsNoTracking().AnyAsync(x => x.TransporterCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Transporter_CheckDB_TransporterCodeExist", $"ĐVVT '{k}' đã tồn tại.", 409);
        var e = new MstTransporter
        {
            TransporterCode = k, TransporterName = name, TransportContractNo = cNo, Address = req.Address?.Trim(),
            PhoneNo = req.PhoneNo?.Trim(), FaxNo = req.FaxNo?.Trim(), DirectorFullName = req.DirectorFullName?.Trim(),
            DirectorPhoneNo = req.DirectorPhoneNo?.Trim(), ContactorFullName = req.ContactorFullName?.Trim(), ContactorPhoneNo = req.ContactorPhoneNo?.Trim(),
            Remark = req.Remark?.Trim(), BizUserType = req.BizUserType?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstTransporters.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstTransporter> UpdateAsync(string code, MstTransporterUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Transporter_Update_InvalidInput", "TransporterCode không được rỗng.");
        var e = await db.MstTransporters.FirstOrDefaultAsync(x => x.TransporterCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Transporter_CheckDB_TransporterCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.TransporterName is not null) e.TransporterName = Wave17Guard.RequireKey(req.TransporterName, "ErridNDMSSales.Mst_Transporter_Update_InvalidTransporterName", "TransporterName không được rỗng.");
        if (req.TransportContractNo is not null) e.TransportContractNo = Wave17Guard.RequireKey(req.TransportContractNo, "ErridNDMSSales.Mst_Transporter_Update_InvalidTransportContractNo", "TransportContractNo không được rỗng.");
        if (req.Address is not null) e.Address = req.Address.Trim();
        if (req.PhoneNo is not null) e.PhoneNo = req.PhoneNo.Trim();
        if (req.FaxNo is not null) e.FaxNo = req.FaxNo.Trim();
        if (req.DirectorFullName is not null) e.DirectorFullName = req.DirectorFullName.Trim();
        if (req.DirectorPhoneNo is not null) e.DirectorPhoneNo = req.DirectorPhoneNo.Trim();
        if (req.ContactorFullName is not null) e.ContactorFullName = req.ContactorFullName.Trim();
        if (req.ContactorPhoneNo is not null) e.ContactorPhoneNo = req.ContactorPhoneNo.Trim();
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.BizUserType is not null) e.BizUserType = req.BizUserType.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Transporter_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Transporter_Delete_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var e = await db.MstTransporters.FirstOrDefaultAsync(x => x.TransporterCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Transporter_CheckDB_TransporterCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstTransporters.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstTransporterFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.TransporterCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_Transporter", ["Mã ĐVVT", "Tên ĐVVT", "Số HĐ", "Điện thoại", "Địa chỉ", "Hoạt động"], rows, x => [x.TransporterCode, x.TransporterName, x.TransportContractNo, x.PhoneNo, x.Address, x.FlagActive]);
    }
}

// 10. MstTransporterCar
public class MstTransporterCarFilter { public string? KeyWord { get; set; } public string? TransporterCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstTransporterCarCreateReq { public string TransporterCode { get; set; } = ""; public string PlateNo { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstTransporterCarUpdateReq { public string? FlagActive { get; set; } }
public interface IMstTransporterCarService
{
    Task<PagedResult<MstTransporterCar>> SearchAsync(MstTransporterCarFilter f);
    Task<List<MstTransporterCar>> GetAllActiveAsync();
    Task<List<MstTransporterCar>> GetByTransporterCodeAsync(string transporterCode);
    Task<MstTransporterCar?> GetByCodeAsync(string transporterCode, string plateNo);
    Task<MstTransporterCar?> GetByIdAsync(int id);
    Task<MstTransporterCar> CreateAsync(MstTransporterCarCreateReq req, string user);
    Task<MstTransporterCar> UpdateAsync(string transporterCode, string plateNo, MstTransporterCarUpdateReq req, string user);
    Task DeleteAsync(string transporterCode, string plateNo);
    Task<byte[]> ExportAsync(MstTransporterCarFilter f);
}
public class MstTransporterCarService(AppDbContext db) : IMstTransporterCarService
{
    private IQueryable<MstTransporterCar> BuildQuery(MstTransporterCarFilter f)
    {
        var q = db.MstTransporterCars.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TransporterCode, pat, "\\") || EF.Functions.Like(x.PlateNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TransporterCode)) q = q.Where(x => x.TransporterCode == f.TransporterCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTransporterCar>> SearchAsync(MstTransporterCarFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TransporterCode).ThenBy(x => x.PlateNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTransporterCar>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTransporterCar>> GetAllActiveAsync()
        => await db.MstTransporterCars.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.TransporterCode).ThenBy(x => x.PlateNo).ToListAsync();
    public async Task<List<MstTransporterCar>> GetByTransporterCodeAsync(string transporterCode)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterCar_Get", "TransporterCode không được rỗng.");
        return await db.MstTransporterCars.AsNoTracking().Where(x => x.TransporterCode == tr).OrderBy(x => x.PlateNo).ToListAsync();
    }
    public async Task<MstTransporterCar?> GetByCodeAsync(string transporterCode, string plateNo)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterCar_Get", "TransporterCode không được rỗng.");
        var pl = Wave17Guard.RequireKey(plateNo, "ErridNDMSSales.Mst_TransporterCar_Get", "PlateNo không được rỗng.");
        return await db.MstTransporterCars.AsNoTracking().FirstOrDefaultAsync(x => x.TransporterCode == tr && x.PlateNo == pl);
    }
    public async Task<MstTransporterCar?> GetByIdAsync(int id) => await db.MstTransporterCars.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTransporterCar> CreateAsync(MstTransporterCarCreateReq req, string user)
    {
        var tr = Wave17Guard.RequireKey(req.TransporterCode, "ErridNDMSSales.Mst_TransporterCar_Create_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var pl = Wave17Guard.RequireKey(req.PlateNo, "ErridNDMSSales.Mst_TransporterCar_Create_PlateNoNullOrEmpty", "PlateNo không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_TransporterCar_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstTransporterCars.AsNoTracking().AnyAsync(x => x.TransporterCode == tr && x.PlateNo == pl))
            throw new CarDomainException("ErridNDMSSales.Mst_TransporterCar_CheckDB_TransporterCarExist", $"Xe '{tr}/{pl}' đã tồn tại.", 409);
        var e = new MstTransporterCar { TransporterCode = tr, PlateNo = pl, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstTransporterCars.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstTransporterCar> UpdateAsync(string transporterCode, string plateNo, MstTransporterCarUpdateReq req, string user)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterCar_Update_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var pl = Wave17Guard.RequireKey(plateNo, "ErridNDMSSales.Mst_TransporterCar_Update_PlateNoNullOrEmpty", "PlateNo không được rỗng.");
        var e = await db.MstTransporterCars.FirstOrDefaultAsync(x => x.TransporterCode == tr && x.PlateNo == pl);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TransporterCar_CheckDB_TransporterCarNotFound", $"Không tìm thấy '{tr}/{pl}'.", 404);
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_TransporterCar_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string transporterCode, string plateNo)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterCar_Delete_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var pl = Wave17Guard.RequireKey(plateNo, "ErridNDMSSales.Mst_TransporterCar_Delete_PlateNoNullOrEmpty", "PlateNo không được rỗng.");
        var e = await db.MstTransporterCars.FirstOrDefaultAsync(x => x.TransporterCode == tr && x.PlateNo == pl);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TransporterCar_CheckDB_TransporterCarNotFound", $"Không tìm thấy '{tr}/{pl}'.", 404);
        db.MstTransporterCars.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstTransporterCarFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.TransporterCode).ThenBy(x => x.PlateNo).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_TransporterCar", ["Mã ĐVVT", "Biển số xe", "Hoạt động"], rows, x => [x.TransporterCode, x.PlateNo, x.FlagActive]);
    }
}

// 11. MstTransporterDriver
public class MstTransporterDriverFilter { public string? KeyWord { get; set; } public string? TransporterCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstTransporterDriverCreateReq { public string TransporterCode { get; set; } = ""; public string DriverId { get; set; } = ""; public string DriverFullName { get; set; } = ""; public string DriverLicenseNo { get; set; } = ""; public string? DriverPhoneNo { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstTransporterDriverUpdateReq { public string? DriverFullName { get; set; } public string? DriverLicenseNo { get; set; } public string? DriverPhoneNo { get; set; } public string? FlagActive { get; set; } }
public interface IMstTransporterDriverService
{
    Task<PagedResult<MstTransporterDriver>> SearchAsync(MstTransporterDriverFilter f);
    Task<List<MstTransporterDriver>> GetAllActiveAsync();
    Task<List<MstTransporterDriver>> GetByTransporterCodeAsync(string transporterCode);
    Task<MstTransporterDriver?> GetByCodeAsync(string transporterCode, string driverId);
    Task<MstTransporterDriver?> GetByIdAsync(int id);
    Task<MstTransporterDriver> CreateAsync(MstTransporterDriverCreateReq req, string user);
    Task<MstTransporterDriver> UpdateAsync(string transporterCode, string driverId, MstTransporterDriverUpdateReq req, string user);
    Task DeleteAsync(string transporterCode, string driverId);
    Task<byte[]> ExportAsync(MstTransporterDriverFilter f);
}
public class MstTransporterDriverService(AppDbContext db) : IMstTransporterDriverService
{
    private IQueryable<MstTransporterDriver> BuildQuery(MstTransporterDriverFilter f)
    {
        var q = db.MstTransporterDrivers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TransporterCode, pat, "\\") || EF.Functions.Like(x.DriverId, pat, "\\") || EF.Functions.Like(x.DriverFullName, pat, "\\") || EF.Functions.Like(x.DriverLicenseNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TransporterCode)) q = q.Where(x => x.TransporterCode == f.TransporterCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstTransporterDriver>> SearchAsync(MstTransporterDriverFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TransporterCode).ThenBy(x => x.DriverId).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstTransporterDriver>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstTransporterDriver>> GetAllActiveAsync()
        => await db.MstTransporterDrivers.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.TransporterCode).ThenBy(x => x.DriverId).ToListAsync();
    public async Task<List<MstTransporterDriver>> GetByTransporterCodeAsync(string transporterCode)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterDriver_Get", "TransporterCode không được rỗng.");
        return await db.MstTransporterDrivers.AsNoTracking().Where(x => x.TransporterCode == tr).OrderBy(x => x.DriverId).ToListAsync();
    }
    public async Task<MstTransporterDriver?> GetByCodeAsync(string transporterCode, string driverId)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterDriver_Get", "TransporterCode không được rỗng.");
        var di = Wave17Guard.RequireKey(driverId, "ErridNDMSSales.Mst_TransporterDriver_Get", "DriverId không được rỗng.");
        return await db.MstTransporterDrivers.AsNoTracking().FirstOrDefaultAsync(x => x.TransporterCode == tr && x.DriverId == di);
    }
    public async Task<MstTransporterDriver?> GetByIdAsync(int id) => await db.MstTransporterDrivers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstTransporterDriver> CreateAsync(MstTransporterDriverCreateReq req, string user)
    {
        var tr = Wave17Guard.RequireKey(req.TransporterCode, "ErridNDMSSales.Mst_TransporterDriver_Create_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var di = Wave17Guard.RequireKey(req.DriverId, "ErridNDMSSales.Mst_TransporterDriver_Create_DriverIdNullOrEmpty", "DriverId không được rỗng.");
        var fn = Wave17Guard.RequireKey(req.DriverFullName, "ErridNDMSSales.Mst_TransporterDriver_Create_DriverFullNameNullOrEmpty", "DriverFullName không được rỗng.");
        var ln = Wave17Guard.RequireKey(req.DriverLicenseNo, "ErridNDMSSales.Mst_TransporterDriver_Create_DriverLicenseNoNullOrEmpty", "DriverLicenseNo không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_TransporterDriver_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstTransporterDrivers.AsNoTracking().AnyAsync(x => x.TransporterCode == tr && x.DriverId == di))
            throw new CarDomainException("ErridNDMSSales.Mst_TransporterDriver_CheckDB_TransporterDriverExist", $"Tài xế '{tr}/{di}' đã tồn tại.", 409);
        var e = new MstTransporterDriver { TransporterCode = tr, DriverId = di, DriverFullName = fn, DriverLicenseNo = ln, DriverPhoneNo = req.DriverPhoneNo?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstTransporterDrivers.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstTransporterDriver> UpdateAsync(string transporterCode, string driverId, MstTransporterDriverUpdateReq req, string user)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterDriver_Update_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var di = Wave17Guard.RequireKey(driverId, "ErridNDMSSales.Mst_TransporterDriver_Update_DriverIdNullOrEmpty", "DriverId không được rỗng.");
        var e = await db.MstTransporterDrivers.FirstOrDefaultAsync(x => x.TransporterCode == tr && x.DriverId == di);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TransporterDriver_CheckDB_TransporterDriverNotFound", $"Không tìm thấy '{tr}/{di}'.", 404);
        if (req.DriverFullName is not null) e.DriverFullName = Wave17Guard.RequireKey(req.DriverFullName, "ErridNDMSSales.Mst_TransporterDriver_Update_DriverFullNameNullOrEmpty", "DriverFullName không được rỗng.");
        if (req.DriverLicenseNo is not null) e.DriverLicenseNo = Wave17Guard.RequireKey(req.DriverLicenseNo, "ErridNDMSSales.Mst_TransporterDriver_Update_DriverLicenseNoNullOrEmpty", "DriverLicenseNo không được rỗng.");
        if (req.DriverPhoneNo is not null) e.DriverPhoneNo = req.DriverPhoneNo.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_TransporterDriver_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string transporterCode, string driverId)
    {
        var tr = Wave17Guard.RequireKey(transporterCode, "ErridNDMSSales.Mst_TransporterDriver_Delete_TransporterCodeNullOrEmpty", "TransporterCode không được rỗng.");
        var di = Wave17Guard.RequireKey(driverId, "ErridNDMSSales.Mst_TransporterDriver_Delete_DriverIdNullOrEmpty", "DriverId không được rỗng.");
        var e = await db.MstTransporterDrivers.FirstOrDefaultAsync(x => x.TransporterCode == tr && x.DriverId == di);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_TransporterDriver_CheckDB_TransporterDriverNotFound", $"Không tìm thấy '{tr}/{di}'.", 404);
        db.MstTransporterDrivers.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstTransporterDriverFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.TransporterCode).ThenBy(x => x.DriverId).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_TransporterDriver", ["Mã ĐVVT", "CMND/CCCD", "Họ tên", "Bằng lái", "SĐT", "Hoạt động"], rows, x => [x.TransporterCode, x.DriverId, x.DriverFullName, x.DriverLicenseNo, x.DriverPhoneNo, x.FlagActive]);
    }
}

// 12. MstUnitPriceAVN
public class MstUnitPriceAVNFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstUnitPriceAVNCreateReq { public string AVNCode { get; set; } = ""; public string? AVNCodeUser { get; set; } public string? AVNName { get; set; } public decimal UnitPrice { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstUnitPriceAVNUpdateReq { public string? AVNCodeUser { get; set; } public string? AVNName { get; set; } public decimal? UnitPrice { get; set; } public string? FlagActive { get; set; } }
public interface IMstUnitPriceAVNService
{
    Task<PagedResult<MstUnitPriceAVN>> SearchAsync(MstUnitPriceAVNFilter f);
    Task<List<MstUnitPriceAVN>> GetAllActiveAsync();
    Task<MstUnitPriceAVN?> GetByCodeAsync(string avnCode);
    Task<MstUnitPriceAVN?> GetByIdAsync(int id);
    Task<MstUnitPriceAVN> CreateAsync(MstUnitPriceAVNCreateReq req, string user);
    Task<MstUnitPriceAVN> UpdateAsync(string avnCode, MstUnitPriceAVNUpdateReq req, string user);
    Task DeleteAsync(string avnCode);
    Task<byte[]> ExportAsync(MstUnitPriceAVNFilter f);
}
public class MstUnitPriceAVNService(AppDbContext db) : IMstUnitPriceAVNService
{
    private IQueryable<MstUnitPriceAVN> BuildQuery(MstUnitPriceAVNFilter f)
    {
        var q = db.MstUnitPriceAVNs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AVNCode, pat, "\\") || (x.AVNCodeUser != null && EF.Functions.Like(x.AVNCodeUser, pat, "\\")) || (x.AVNName != null && EF.Functions.Like(x.AVNName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstUnitPriceAVN>> SearchAsync(MstUnitPriceAVNFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AVNCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstUnitPriceAVN>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstUnitPriceAVN>> GetAllActiveAsync()
        => await db.MstUnitPriceAVNs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AVNCode).ToListAsync();
    public async Task<MstUnitPriceAVN?> GetByCodeAsync(string avnCode)
    {
        var k = Wave17Guard.RequireKey(avnCode, "ErridNDMSSales.Mst_UnitPriceAVN_Get", "AVNCode không được rỗng.");
        return await db.MstUnitPriceAVNs.AsNoTracking().FirstOrDefaultAsync(x => x.AVNCode == k);
    }
    public async Task<MstUnitPriceAVN?> GetByIdAsync(int id) => await db.MstUnitPriceAVNs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstUnitPriceAVN> CreateAsync(MstUnitPriceAVNCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.AVNCode, "ErridNDMSSales.Mst_UnitPriceAVN_Create_InvalidAVNCode", "AVNCode không được rỗng.");
        var p = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_UnitPriceAVN_Create_InvalidUnitPriceAVN", "UnitPrice");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_UnitPriceAVN_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstUnitPriceAVNs.AsNoTracking().AnyAsync(x => x.AVNCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_UnitPriceAVN_CheckDB_AVNExist", $"Mã AVN '{k}' đã tồn tại.", 409);
        var e = new MstUnitPriceAVN { AVNCode = k, AVNCodeUser = req.AVNCodeUser?.Trim(), AVNName = req.AVNName?.Trim(), UnitPrice = p, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstUnitPriceAVNs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstUnitPriceAVN> UpdateAsync(string avnCode, MstUnitPriceAVNUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(avnCode, "ErridNDMSSales.Mst_UnitPriceAVN_Update_InvalidInput", "AVNCode không được rỗng.");
        var e = await db.MstUnitPriceAVNs.FirstOrDefaultAsync(x => x.AVNCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_UnitPriceAVN_CheckDB_AVNNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.AVNCodeUser is not null) e.AVNCodeUser = req.AVNCodeUser.Trim();
        if (req.AVNName is not null) e.AVNName = req.AVNName.Trim();
        if (req.UnitPrice.HasValue) e.UnitPrice = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_UnitPriceAVN_Update_InvalidInput", "UnitPrice");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_UnitPriceAVN_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string avnCode)
    {
        var k = Wave17Guard.RequireKey(avnCode, "ErridNDMSSales.Mst_UnitPriceAVN_Delete_InvalidInput", "AVNCode không được rỗng.");
        var e = await db.MstUnitPriceAVNs.FirstOrDefaultAsync(x => x.AVNCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_UnitPriceAVN_CheckDB_AVNNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstUnitPriceAVNs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstUnitPriceAVNFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.AVNCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_UnitPriceAVN", ["Mã AVN", "Mã đầu", "Tên AVN", "Đơn giá", "Hoạt động"], rows, x => [x.AVNCode, x.AVNCodeUser, x.AVNName, x.UnitPrice, x.FlagActive]);
    }
}

// 13. MstUnitPriceGPS
public class MstUnitPriceGPSFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstUnitPriceGPSCreateReq { public string ContractNo { get; set; } = ""; public decimal UnitPrice { get; set; } public string EffStartDate { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstUnitPriceGPSUpdateReq { public decimal? UnitPrice { get; set; } public string? EffStartDate { get; set; } public string? FlagActive { get; set; } }
public interface IMstUnitPriceGPSService
{
    Task<PagedResult<MstUnitPriceGPS>> SearchAsync(MstUnitPriceGPSFilter f);
    Task<List<MstUnitPriceGPS>> GetAllActiveAsync();
    Task<MstUnitPriceGPS?> GetByCodeAsync(string contractNo);
    Task<MstUnitPriceGPS?> GetByIdAsync(int id);
    Task<MstUnitPriceGPS> CreateAsync(MstUnitPriceGPSCreateReq req, string user);
    Task<MstUnitPriceGPS> UpdateAsync(string contractNo, MstUnitPriceGPSUpdateReq req, string user);
    Task DeleteAsync(string contractNo);
    Task<byte[]> ExportAsync(MstUnitPriceGPSFilter f);
}
public class MstUnitPriceGPSService(AppDbContext db) : IMstUnitPriceGPSService
{
    private IQueryable<MstUnitPriceGPS> BuildQuery(MstUnitPriceGPSFilter f)
    {
        var q = db.MstUnitPriceGPSs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ContractNo, pat, "\\") || EF.Functions.Like(x.EffStartDate, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstUnitPriceGPS>> SearchAsync(MstUnitPriceGPSFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ContractNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstUnitPriceGPS>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstUnitPriceGPS>> GetAllActiveAsync()
        => await db.MstUnitPriceGPSs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ContractNo).ToListAsync();
    public async Task<MstUnitPriceGPS?> GetByCodeAsync(string contractNo)
    {
        var k = Wave17Guard.RequireKey(contractNo, "ErridNDMSSales.Mst_UnitPriceGPS_Get", "ContractNo không được rỗng.");
        return await db.MstUnitPriceGPSs.AsNoTracking().FirstOrDefaultAsync(x => x.ContractNo == k);
    }
    public async Task<MstUnitPriceGPS?> GetByIdAsync(int id) => await db.MstUnitPriceGPSs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstUnitPriceGPS> CreateAsync(MstUnitPriceGPSCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ContractNo, "ErridNDMSSales.Mst_UnitPriceGPS_Create_Input_ContractNoIsEmpty", "ContractNo không được rỗng.");
        var dt = Wave15Util.ParseDateReq(req.EffStartDate, "ErridNDMSSales.Mst_UnitPriceGPS_Create_Input_EffStartDateIsEmpty", "ErridNDMSSales.Mst_UnitPriceGPS_Create_InvalidEffStartDate", "EffStartDate").ToString("yyyy-MM-dd");
        var p = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_UnitPriceGPS_Create_Input_UnitPriceLessThanZero", "UnitPrice");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_UnitPriceGPS_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstUnitPriceGPSs.AsNoTracking().AnyAsync(x => x.ContractNo == k))
            throw new CarDomainException("ErridNDMSSales.Mst_UnitPriceGPS_CheckDB_UnitPriceGPSExist", $"Hợp đồng GPS '{k}' đã tồn tại.", 409);
        var e = new MstUnitPriceGPS { ContractNo = k, UnitPrice = p, EffStartDate = dt, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstUnitPriceGPSs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstUnitPriceGPS> UpdateAsync(string contractNo, MstUnitPriceGPSUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(contractNo, "ErridNDMSSales.Mst_UnitPriceGPS_Update_Input_ContractNoIsEmpty", "ContractNo không được rỗng.");
        var e = await db.MstUnitPriceGPSs.FirstOrDefaultAsync(x => x.ContractNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_UnitPriceGPS_CheckDB_UnitPriceGPSNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.UnitPrice.HasValue) e.UnitPrice = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErridNDMSSales.Mst_UnitPriceGPS_Update_Input_UnitPriceLessThanZero", "UnitPrice");
        if (req.EffStartDate is not null) e.EffStartDate = Wave15Util.ParseDateReq(req.EffStartDate, "ErridNDMSSales.Mst_UnitPriceGPS_Update_Input_EffStartDateIsEmpty", "ErridNDMSSales.Mst_UnitPriceGPS_Create_InvalidEffStartDate", "EffStartDate").ToString("yyyy-MM-dd");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_UnitPriceGPS_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string contractNo)
    {
        var k = Wave17Guard.RequireKey(contractNo, "ErridNDMSSales.Mst_UnitPriceGPS_Delete_Input_ContractNoIsEmpty", "ContractNo không được rỗng.");
        var e = await db.MstUnitPriceGPSs.FirstOrDefaultAsync(x => x.ContractNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_UnitPriceGPS_CheckDB_UnitPriceGPSNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstUnitPriceGPSs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstUnitPriceGPSFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.ContractNo).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_UnitPriceGPS", ["Số HĐ", "Đơn giá", "Ngày hiệu lực", "Hoạt động"], rows, x => [x.ContractNo, x.UnitPrice, x.EffStartDate, x.FlagActive]);
    }
}

// 14. MstUPAVMSpec
public class MstUPAVMSpecFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstUPAVMSpecCreateReq { public string AVMCode { get; set; } = ""; public string SpecCode { get; set; } = ""; public string? SpecDescription { get; set; } public decimal UnitPrice { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstUPAVMSpecUpdateReq { public string? SpecDescription { get; set; } public decimal? UnitPrice { get; set; } public string? FlagActive { get; set; } }
public interface IMstUPAVMSpecService
{
    Task<PagedResult<MstUPAVMSpec>> SearchAsync(MstUPAVMSpecFilter f);
    Task<List<MstUPAVMSpec>> GetAllActiveAsync();
    Task<MstUPAVMSpec?> GetByCodeAsync(string avmCode, string specCode);
    Task<MstUPAVMSpec?> GetByIdAsync(int id);
    Task<MstUPAVMSpec> CreateAsync(MstUPAVMSpecCreateReq req, string user);
    Task<MstUPAVMSpec> UpdateAsync(string avmCode, string specCode, MstUPAVMSpecUpdateReq req, string user);
    Task DeleteAsync(string avmCode, string specCode);
    Task<byte[]> ExportAsync(MstUPAVMSpecFilter f);
}
public class MstUPAVMSpecService(AppDbContext db) : IMstUPAVMSpecService
{
    private IQueryable<MstUPAVMSpec> BuildQuery(MstUPAVMSpecFilter f)
    {
        var q = db.MstUPAVMSpecs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AVMCode, pat, "\\") || EF.Functions.Like(x.SpecCode, pat, "\\") || (x.SpecDescription != null && EF.Functions.Like(x.SpecDescription, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstUPAVMSpec>> SearchAsync(MstUPAVMSpecFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AVMCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstUPAVMSpec>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstUPAVMSpec>> GetAllActiveAsync()
        => await db.MstUPAVMSpecs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AVMCode).ThenBy(x => x.SpecCode).ToListAsync();
    public async Task<MstUPAVMSpec?> GetByCodeAsync(string avmCode, string specCode)
    {
        var a = Wave17Guard.RequireKey(avmCode, "ErrHTC.Mst_UPAVMSpec_Get", "AVMCode không được rỗng.");
        var s = Wave17Guard.RequireKey(specCode, "ErrHTC.Mst_UPAVMSpec_Get", "SpecCode không được rỗng.");
        return await db.MstUPAVMSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.AVMCode == a && x.SpecCode == s);
    }
    public async Task<MstUPAVMSpec?> GetByIdAsync(int id) => await db.MstUPAVMSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstUPAVMSpec> CreateAsync(MstUPAVMSpecCreateReq req, string user)
    {
        var a = Wave17Guard.RequireKey(req.AVMCode, "ErrHTC.Mst_UPAVMSpec_Create_InvalidAVMCode", "AVMCode không được rỗng.");
        var s = Wave17Guard.RequireKey(req.SpecCode, "ErrHTC.Mst_UPAVMSpec_Create_InvalidSpecCode", "SpecCode không được rỗng.");
        var p = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErrHTC.Mst_UPAVMSpec_Create_InvalidInput", "UnitPrice");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_UPAVMSpec_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstUPAVMSpecs.AsNoTracking().AnyAsync(x => x.AVMCode == a && x.SpecCode == s))
            throw new CarDomainException("ErrHTC.Mst_UPAVMSpec_CheckDB_Exist", $"Đơn giá AVM '{a}/{s}' đã tồn tại.", 409);
        var e = new MstUPAVMSpec { AVMCode = a, SpecCode = s, SpecDescription = req.SpecDescription?.Trim(), UnitPrice = p, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstUPAVMSpecs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstUPAVMSpec> UpdateAsync(string avmCode, string specCode, MstUPAVMSpecUpdateReq req, string user)
    {
        var a = Wave17Guard.RequireKey(avmCode, "ErrHTC.Mst_UPAVMSpec_Update_InvalidInput", "AVMCode không được rỗng.");
        var s = Wave17Guard.RequireKey(specCode, "ErrHTC.Mst_UPAVMSpec_Update_InvalidInput", "SpecCode không được rỗng.");
        var e = await db.MstUPAVMSpecs.FirstOrDefaultAsync(x => x.AVMCode == a && x.SpecCode == s);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_UPAVMSpec_CheckDB_NotFound", $"Không tìm thấy '{a}/{s}'.", 404);
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.UnitPrice.HasValue) e.UnitPrice = Wave19Guard.RequireNonNeg(req.UnitPrice, "ErrHTC.Mst_UPAVMSpec_Update_InvalidInput", "UnitPrice");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_UPAVMSpec_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string avmCode, string specCode)
    {
        var a = Wave17Guard.RequireKey(avmCode, "ErrHTC.Mst_UPAVMSpec_Delete_InvalidInput", "AVMCode không được rỗng.");
        var s = Wave17Guard.RequireKey(specCode, "ErrHTC.Mst_UPAVMSpec_Delete_InvalidInput", "SpecCode không được rỗng.");
        var e = await db.MstUPAVMSpecs.FirstOrDefaultAsync(x => x.AVMCode == a && x.SpecCode == s);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_UPAVMSpec_CheckDB_NotFound", $"Không tìm thấy '{a}/{s}'.", 404);
        db.MstUPAVMSpecs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstUPAVMSpecFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.AVMCode).ThenBy(x => x.SpecCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_UPAVMSpec", ["Mã AVM", "Mã Spec", "Mô tả", "Đơn giá", "Hoạt động"], rows, x => [x.AVMCode, x.SpecCode, x.SpecDescription, x.UnitPrice, x.FlagActive]);
    }
}

// 15. MstVINProductionYearActual
public class MstVINProductionYearActualFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstVINProductionYearActualCreateReq { public string AssemblyStatus { get; set; } = ""; public string VINCharacters { get; set; } = ""; public string ProductionYear { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstVINProductionYearActualUpdateReq { public string? ProductionYear { get; set; } public string? FlagActive { get; set; } }
public interface IMstVINProductionYearActualService
{
    Task<PagedResult<MstVINProductionYearActual>> SearchAsync(MstVINProductionYearActualFilter f);
    Task<List<MstVINProductionYearActual>> GetAllActiveAsync();
    Task<MstVINProductionYearActual?> GetByCodeAsync(string assemblyStatus, string vinCharacters);
    Task<MstVINProductionYearActual?> GetByIdAsync(int id);
    Task<MstVINProductionYearActual> CreateAsync(MstVINProductionYearActualCreateReq req, string user);
    Task<MstVINProductionYearActual> UpdateAsync(string assemblyStatus, string vinCharacters, MstVINProductionYearActualUpdateReq req, string user);
    Task DeleteAsync(string assemblyStatus, string vinCharacters);
    Task<byte[]> ExportAsync(MstVINProductionYearActualFilter f);
}
public class MstVINProductionYearActualService(AppDbContext db) : IMstVINProductionYearActualService
{
    private IQueryable<MstVINProductionYearActual> BuildQuery(MstVINProductionYearActualFilter f)
    {
        var q = db.MstVINProductionYearActuals.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AssemblyStatus, pat, "\\") || EF.Functions.Like(x.VINCharacters, pat, "\\") || EF.Functions.Like(x.ProductionYear, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstVINProductionYearActual>> SearchAsync(MstVINProductionYearActualFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AssemblyStatus).ThenBy(x => x.VINCharacters).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstVINProductionYearActual>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstVINProductionYearActual>> GetAllActiveAsync()
        => await db.MstVINProductionYearActuals.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AssemblyStatus).ThenBy(x => x.VINCharacters).ToListAsync();
    public async Task<MstVINProductionYearActual?> GetByCodeAsync(string assemblyStatus, string vinCharacters)
    {
        var a = Wave17Guard.RequireKey(assemblyStatus, "ErridNDMSSales.Mst_VINProductionYear_Actual_GetByCode_Input_KeyIsEmpty", "AssemblyStatus không được rỗng.");
        var v = Wave17Guard.RequireKey(vinCharacters, "ErridNDMSSales.Mst_VINProductionYear_Actual_GetByCode_Input_KeyIsEmpty", "VINCharacters không được rỗng.");
        return await db.MstVINProductionYearActuals.AsNoTracking().FirstOrDefaultAsync(x => x.AssemblyStatus == a && x.VINCharacters == v);
    }
    public async Task<MstVINProductionYearActual?> GetByIdAsync(int id) => await db.MstVINProductionYearActuals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstVINProductionYearActual> CreateAsync(MstVINProductionYearActualCreateReq req, string user)
    {
        var a = Wave17Guard.RequireKey(req.AssemblyStatus, "ErridNDMSSales.Mst_VINProductionYear_Actual_Create_AssemblyStatusNullOrEmpty", "AssemblyStatus không được rỗng.");
        var v = Wave17Guard.RequireKey(req.VINCharacters, "ErridNDMSSales.Mst_VINProductionYear_Actual_Create_VINCharactersNullOrEmpty", "VINCharacters không được rỗng.");
        var yrRaw = Wave17Guard.RequireKey(req.ProductionYear, "ErridNDMSSales.Mst_VINProductionYear_Actual_Create_ProductionYearNullOrEmpty", "ProductionYear không được rỗng.");
        if (!int.TryParse(yrRaw, out var yr) || yr < 1990 || yr > 2100)
            throw new CarDomainException("ErridNDMSSales.Mst_VINProductionYear_Actual_Create_InvalidProductionYear", $"Năm sản xuất '{yrRaw}' không hợp lệ.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_VINProductionYear_Actual_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstVINProductionYearActuals.AsNoTracking().AnyAsync(x => x.AssemblyStatus == a && x.VINCharacters == v))
            throw new CarDomainException("ErridNDMSSales.Mst_VINProductionYear_Actual_CheckDB_VINProductionYearActualExist", $"Cấu hình '{a}/{v}' đã tồn tại.", 409);
        var e = new MstVINProductionYearActual { AssemblyStatus = a, VINCharacters = v, ProductionYear = yrRaw, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstVINProductionYearActuals.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstVINProductionYearActual> UpdateAsync(string assemblyStatus, string vinCharacters, MstVINProductionYearActualUpdateReq req, string user)
    {
        var a = Wave17Guard.RequireKey(assemblyStatus, "ErridNDMSSales.Mst_VINProductionYear_Actual_Update_AssemblyStatusNullOrEmpty", "AssemblyStatus không được rỗng.");
        var v = Wave17Guard.RequireKey(vinCharacters, "ErridNDMSSales.Mst_VINProductionYear_Actual_Update_VINCharactersNullOrEmpty", "VINCharacters không được rỗng.");
        var e = await db.MstVINProductionYearActuals.FirstOrDefaultAsync(x => x.AssemblyStatus == a && x.VINCharacters == v);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_VINProductionYear_Actual_CheckDB_VINProductionYearActualNotFound", $"Không tìm thấy '{a}/{v}'.", 404);
        if (req.ProductionYear is not null)
        {
            var yrRaw = Wave17Guard.RequireKey(req.ProductionYear, "ErridNDMSSales.Mst_VINProductionYear_Actual_Update_ProductionYearNullOrEmpty", "ProductionYear không được rỗng.");
            if (!int.TryParse(yrRaw, out var yr) || yr < 1990 || yr > 2100)
                throw new CarDomainException("ErridNDMSSales.Mst_VINProductionYear_Actual_Update_InvalidProductionYear", $"Năm sản xuất '{yrRaw}' không hợp lệ.");
            e.ProductionYear = yrRaw;
        }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_VINProductionYear_Actual_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string assemblyStatus, string vinCharacters)
    {
        var a = Wave17Guard.RequireKey(assemblyStatus, "ErridNDMSSales.Mst_VINProductionYear_Actual_Delete_AssemblyStatusNullOrEmpty", "AssemblyStatus không được rỗng.");
        var v = Wave17Guard.RequireKey(vinCharacters, "ErridNDMSSales.Mst_VINProductionYear_Actual_Delete_VINCharactersNullOrEmpty", "VINCharacters không được rỗng.");
        var e = await db.MstVINProductionYearActuals.FirstOrDefaultAsync(x => x.AssemblyStatus == a && x.VINCharacters == v);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_VINProductionYear_Actual_CheckDB_VINProductionYearActualNotFound", $"Không tìm thấy '{a}/{v}'.", 404);
        db.MstVINProductionYearActuals.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstVINProductionYearActualFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.AssemblyStatus).ThenBy(x => x.VINCharacters).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_VINProductionYear_Actual", ["Loại xe", "Ký tự VIN", "Năm SX", "Hoạt động"], rows, x => [x.AssemblyStatus, x.VINCharacters, x.ProductionYear, x.FlagActive]);
    }
}

// 16. MstWarrantyExpires
public class MstWarrantyExpiresFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstWarrantyExpiresCreateReq { public string ModelCode { get; set; } = ""; public int WarrantyExpires { get; set; } public int WarrantyKM { get; set; } public string? mcm_ModelName { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstWarrantyExpiresUpdateReq { public int? WarrantyExpires { get; set; } public int? WarrantyKM { get; set; } public string? mcm_ModelName { get; set; } public string? FlagActive { get; set; } }
public interface IMstWarrantyExpiresService
{
    Task<PagedResult<MstWarrantyExpires>> SearchAsync(MstWarrantyExpiresFilter f);
    Task<List<MstWarrantyExpires>> GetAllActiveAsync();
    Task<MstWarrantyExpires?> GetByModelCodeAsync(string modelCode);
    Task<MstWarrantyExpires?> GetByIdAsync(int id);
    Task<MstWarrantyExpires> CreateAsync(MstWarrantyExpiresCreateReq req, string user);
    Task<MstWarrantyExpires> UpdateAsync(string modelCode, MstWarrantyExpiresUpdateReq req, string user);
    Task DeleteAsync(string modelCode);
    Task<byte[]> ExportAsync(MstWarrantyExpiresFilter f);
}
public class MstWarrantyExpiresService(AppDbContext db) : IMstWarrantyExpiresService
{
    private IQueryable<MstWarrantyExpires> BuildQuery(MstWarrantyExpiresFilter f)
    {
        var q = db.MstWarrantyExpiress.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || (x.mcm_ModelName != null && EF.Functions.Like(x.mcm_ModelName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstWarrantyExpires>> SearchAsync(MstWarrantyExpiresFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstWarrantyExpires>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstWarrantyExpires>> GetAllActiveAsync()
        => await db.MstWarrantyExpiress.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ToListAsync();
    public async Task<MstWarrantyExpires?> GetByModelCodeAsync(string modelCode)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_WarrantyExpires_GetByModelCode_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        return await db.MstWarrantyExpiress.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == k);
    }
    public async Task<MstWarrantyExpires?> GetByIdAsync(int id) => await db.MstWarrantyExpiress.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstWarrantyExpires> CreateAsync(MstWarrantyExpiresCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_WarrantyExpires_Create_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        var exp = Wave19Guard.RequireNonNegInt(req.WarrantyExpires, "ErridNDMSSales.Mst_WarrantyExpires_Create_Input_WarrantyExpiresLessThanZero", "WarrantyExpires");
        var km = Wave19Guard.RequireNonNegInt(req.WarrantyKM, "ErridNDMSSales.Mst_WarrantyExpires_Create_Input_WarrantyKMLessThanZero", "WarrantyKM");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_WarrantyExpires_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstWarrantyExpiress.AsNoTracking().AnyAsync(x => x.ModelCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_WarrantyExpires_CheckDB_ModelCodeExist", $"Model '{k}' đã tồn tại.", 409);
        var e = new MstWarrantyExpires { ModelCode = k, WarrantyExpires = exp, WarrantyKM = km, mcm_ModelName = req.mcm_ModelName?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstWarrantyExpiress.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstWarrantyExpires> UpdateAsync(string modelCode, MstWarrantyExpiresUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_WarrantyExpires_Update_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        var e = await db.MstWarrantyExpiress.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_WarrantyExpires_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.WarrantyExpires.HasValue) e.WarrantyExpires = Wave19Guard.RequireNonNegInt(req.WarrantyExpires, "ErridNDMSSales.Mst_WarrantyExpires_Update_Input_WarrantyExpiresLessThanZero", "WarrantyExpires");
        if (req.WarrantyKM.HasValue) e.WarrantyKM = Wave19Guard.RequireNonNegInt(req.WarrantyKM, "ErridNDMSSales.Mst_WarrantyExpires_Update_Input_WarrantyKMLessThanZero", "WarrantyKM");
        if (req.mcm_ModelName is not null) e.mcm_ModelName = req.mcm_ModelName.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_WarrantyExpires_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string modelCode)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_WarrantyExpires_Delete_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        var e = await db.MstWarrantyExpiress.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_WarrantyExpires_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstWarrantyExpiress.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstWarrantyExpiresFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.ModelCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_WarrantyExpires", ["Mã Model", "Tên Model", "Bảo hành (tháng)", "Giới hạn (km)", "Hoạt động"], rows, x => [x.ModelCode, x.mcm_ModelName, x.WarrantyExpires, x.WarrantyKM, x.FlagActive]);
    }
}

// 17. MstWSPriceGroup
public class MstWSPriceGroupFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstWSPriceGroupCreateReq { public string WSPriceGroupCode { get; set; } = ""; public string WSPriceGroupName { get; set; } = ""; public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstWSPriceGroupUpdateReq { public string? WSPriceGroupName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstWSPriceGroupService
{
    Task<PagedResult<MstWSPriceGroup>> SearchAsync(MstWSPriceGroupFilter f);
    Task<List<MstWSPriceGroup>> GetAllActiveAsync();
    Task<MstWSPriceGroup?> GetByCodeAsync(string code);
    Task<MstWSPriceGroup?> GetByIdAsync(int id);
    Task<MstWSPriceGroup> CreateAsync(MstWSPriceGroupCreateReq req, string user);
    Task<MstWSPriceGroup> UpdateAsync(string code, MstWSPriceGroupUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstWSPriceGroupFilter f);
}
public class MstWSPriceGroupService(AppDbContext db) : IMstWSPriceGroupService
{
    private IQueryable<MstWSPriceGroup> BuildQuery(MstWSPriceGroupFilter f)
    {
        var q = db.MstWSPriceGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.WSPriceGroupCode, pat, "\\") || EF.Functions.Like(x.WSPriceGroupName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstWSPriceGroup>> SearchAsync(MstWSPriceGroupFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.WSPriceGroupCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstWSPriceGroup>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstWSPriceGroup>> GetAllActiveAsync()
        => await db.MstWSPriceGroups.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.WSPriceGroupCode).ToListAsync();
    public async Task<MstWSPriceGroup?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_WSPriceGroup_GetByWSPriceGroupCodeInvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        return await db.MstWSPriceGroups.AsNoTracking().FirstOrDefaultAsync(x => x.WSPriceGroupCode == k);
    }
    public async Task<MstWSPriceGroup?> GetByIdAsync(int id) => await db.MstWSPriceGroups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstWSPriceGroup> CreateAsync(MstWSPriceGroupCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.WSPriceGroupCode, "ErrHTC.Mst_WSPriceGroup_Create_InvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.WSPriceGroupName, "ErrHTC.Mst_WSPriceGroup_Create_InvalidWSPriceGroupName", "WSPriceGroupName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_WSPriceGroup_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstWSPriceGroups.AsNoTracking().AnyAsync(x => x.WSPriceGroupCode == k))
            throw new CarDomainException("ErrHTC.Mst_WSPriceGroup_CheckDB_WSPriceGroupCodeExist", $"Nhóm giá sỉ '{k}' đã tồn tại.", 409);
        var e = new MstWSPriceGroup { WSPriceGroupCode = k, WSPriceGroupName = name, Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstWSPriceGroups.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstWSPriceGroup> UpdateAsync(string code, MstWSPriceGroupUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_WSPriceGroup_Update_InvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var e = await db.MstWSPriceGroups.FirstOrDefaultAsync(x => x.WSPriceGroupCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_WSPriceGroup_CheckDB_WSPriceGroupCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.WSPriceGroupName is not null) e.WSPriceGroupName = Wave17Guard.RequireKey(req.WSPriceGroupName, "ErrHTC.Mst_WSPriceGroup_Update_InvalidWSPriceGroupName", "WSPriceGroupName không được rỗng.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_WSPriceGroup_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_WSPriceGroup_GetByWSPriceGroupCodeInvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var e = await db.MstWSPriceGroups.FirstOrDefaultAsync(x => x.WSPriceGroupCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_WSPriceGroup_CheckDB_WSPriceGroupCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstWSPriceGroups.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstWSPriceGroupFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.WSPriceGroupCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_WSPriceGroup", ["Mã nhóm", "Tên nhóm", "Ghi chú", "Hoạt động"], rows, x => [x.WSPriceGroupCode, x.WSPriceGroupName, x.Remark, x.FlagActive]);
    }
}

// 18. MstWSPriceGroupProvince
public class MstWSPriceGroupProvinceFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstWSPriceGroupProvinceCreateReq { public string WSPriceGroupCode { get; set; } = ""; public string ProvinceCode { get; set; } = ""; public string? WSPriceGroupName { get; set; } public string? ProvinceName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstWSPriceGroupProvinceUpdateReq { public string? WSPriceGroupName { get; set; } public string? ProvinceName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstWSPriceGroupProvinceService
{
    Task<PagedResult<MstWSPriceGroupProvince>> SearchAsync(MstWSPriceGroupProvinceFilter f);
    Task<MstWSPriceGroupProvince?> GetByKeyAsync(string wsPriceGroupCode, string provinceCode);
    Task<MstWSPriceGroupProvince?> GetByIdAsync(int id);
    Task<MstWSPriceGroupProvince> CreateAsync(MstWSPriceGroupProvinceCreateReq req, string user);
    Task<MstWSPriceGroupProvince> UpdateAsync(string wsPriceGroupCode, string provinceCode, MstWSPriceGroupProvinceUpdateReq req, string user);
    Task DeleteAsync(string wsPriceGroupCode, string provinceCode);
    Task<byte[]> ExportAsync(MstWSPriceGroupProvinceFilter f);
}
public class MstWSPriceGroupProvinceService(AppDbContext db) : IMstWSPriceGroupProvinceService
{
    private IQueryable<MstWSPriceGroupProvince> BuildQuery(MstWSPriceGroupProvinceFilter f)
    {
        var q = db.MstWSPriceGroupProvinces.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.WSPriceGroupCode, pat, "\\")
                || EF.Functions.Like(x.ProvinceCode, pat, "\\")
                || (x.WSPriceGroupName != null && EF.Functions.Like(x.WSPriceGroupName, pat, "\\"))
                || (x.ProvinceName != null && EF.Functions.Like(x.ProvinceName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstWSPriceGroupProvince>> SearchAsync(MstWSPriceGroupProvinceFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.WSPriceGroupCode).ThenBy(x => x.ProvinceCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstWSPriceGroupProvince>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstWSPriceGroupProvince?> GetByKeyAsync(string wsPriceGroupCode, string provinceCode)
    {
        var g = Wave17Guard.RequireKey(wsPriceGroupCode, "ErrHTC.Mst_WSPriceGroupProvince_GetByKeyInvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var p = Wave17Guard.RequireKey(provinceCode, "ErrHTC.Mst_WSPriceGroupProvince_GetByKeyInvalidProvinceCode", "ProvinceCode không được rỗng.");
        return await db.MstWSPriceGroupProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.WSPriceGroupCode == g && x.ProvinceCode == p);
    }
    public async Task<MstWSPriceGroupProvince?> GetByIdAsync(int id) => await db.MstWSPriceGroupProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstWSPriceGroupProvince> CreateAsync(MstWSPriceGroupProvinceCreateReq req, string user)
    {
        var g = Wave17Guard.RequireKey(req.WSPriceGroupCode, "ErrHTC.Mst_WSPriceGroupProvince_Create_InvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var p = Wave17Guard.RequireKey(req.ProvinceCode, "ErrHTC.Mst_WSPriceGroupProvince_Create_InvalidProvinceCode", "ProvinceCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_WSPriceGroupProvince_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstWSPriceGroupProvinces.AsNoTracking().AnyAsync(x => x.WSPriceGroupCode == g && x.ProvinceCode == p))
            throw new CarDomainException("ErrHTC.Mst_WSPriceGroupProvince_CheckDB_KeyExist", $"Mapping '{g}/{p}' đã tồn tại.", 409);
        if (fa == "1" && await db.MstWSPriceGroupProvinces.AsNoTracking().AnyAsync(x => x.ProvinceCode == p && x.FlagActive == "1" && x.WSPriceGroupCode != g))
            throw new CarDomainException("ErrHTC.Mst_WSPriceGroupProvince_Create_ProvinceActiveExisted", $"Tỉnh '{p}' đang active ở nhóm giá sỉ khác.", 409);
        var e = new MstWSPriceGroupProvince { WSPriceGroupCode = g, ProvinceCode = p, WSPriceGroupName = req.WSPriceGroupName?.Trim(), ProvinceName = req.ProvinceName?.Trim(), Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstWSPriceGroupProvinces.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstWSPriceGroupProvince> UpdateAsync(string wsPriceGroupCode, string provinceCode, MstWSPriceGroupProvinceUpdateReq req, string user)
    {
        var g = Wave17Guard.RequireKey(wsPriceGroupCode, "ErrHTC.Mst_WSPriceGroupProvince_Update_InvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var p = Wave17Guard.RequireKey(provinceCode, "ErrHTC.Mst_WSPriceGroupProvince_Update_InvalidProvinceCode", "ProvinceCode không được rỗng.");
        var e = await db.MstWSPriceGroupProvinces.FirstOrDefaultAsync(x => x.WSPriceGroupCode == g && x.ProvinceCode == p);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_WSPriceGroupProvince_CheckDB_KeyNotFound", $"Không tìm thấy '{g}/{p}'.", 404);
        if (req.WSPriceGroupName is not null) e.WSPriceGroupName = req.WSPriceGroupName.Trim();
        if (req.ProvinceName is not null) e.ProvinceName = req.ProvinceName.Trim();
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null)
        {
            var nextFa = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_WSPriceGroupProvince_CheckDB_FlagActiveNotMatched", "FlagActive");
            if (nextFa == "1" && await db.MstWSPriceGroupProvinces.AsNoTracking().AnyAsync(x => x.ProvinceCode == p && x.FlagActive == "1" && x.WSPriceGroupCode != g))
                throw new CarDomainException("ErrHTC.Mst_WSPriceGroupProvince_Update_ProvinceActiveExisted", $"Tỉnh '{p}' đang active ở nhóm giá sỉ khác.", 409);
            e.FlagActive = nextFa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string wsPriceGroupCode, string provinceCode)
    {
        var g = Wave17Guard.RequireKey(wsPriceGroupCode, "ErrHTC.Mst_WSPriceGroupProvince_GetByKeyInvalidWSPriceGroupCode", "WSPriceGroupCode không được rỗng.");
        var p = Wave17Guard.RequireKey(provinceCode, "ErrHTC.Mst_WSPriceGroupProvince_GetByKeyInvalidProvinceCode", "ProvinceCode không được rỗng.");
        var e = await db.MstWSPriceGroupProvinces.FirstOrDefaultAsync(x => x.WSPriceGroupCode == g && x.ProvinceCode == p);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_WSPriceGroupProvince_CheckDB_KeyNotFound", $"Không tìm thấy '{g}/{p}'.", 404);
        db.MstWSPriceGroupProvinces.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstWSPriceGroupProvinceFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.WSPriceGroupCode).ThenBy(x => x.ProvinceCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_WSPriceGroupProvince", ["Mã nhóm", "Tên nhóm", "Mã tỉnh", "Tên tỉnh", "Hoạt động"], rows, x => [x.WSPriceGroupCode, x.WSPriceGroupName, x.ProvinceCode, x.ProvinceName, x.FlagActive]);
    }
}

// 19. MstZone
public class MstZoneFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstZoneCreateReq { public string ZoneCode { get; set; } = ""; public string ZoneName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstZoneUpdateReq { public string? ZoneName { get; set; } public string? FlagActive { get; set; } }
public interface IMstZoneService
{
    Task<PagedResult<MstZone>> SearchAsync(MstZoneFilter f);
    Task<List<MstZone>> GetAllActiveAsync();
    Task<MstZone?> GetByCodeAsync(string code);
    Task<MstZone?> GetByIdAsync(int id);
    Task<MstZone> CreateAsync(MstZoneCreateReq req, string user);
    Task<MstZone> UpdateAsync(string code, MstZoneUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstZoneFilter f);
}
public class MstZoneService(AppDbContext db) : IMstZoneService
{
    private IQueryable<MstZone> BuildQuery(MstZoneFilter f)
    {
        var q = db.MstZones.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ZoneCode, pat, "\\") || EF.Functions.Like(x.ZoneName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstZone>> SearchAsync(MstZoneFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ZoneCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstZone>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstZone>> GetAllActiveAsync()
        => await db.MstZones.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ZoneCode).ToListAsync();
    public async Task<MstZone?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Zone_Get", "ZoneCode không được rỗng.");
        return await db.MstZones.AsNoTracking().FirstOrDefaultAsync(x => x.ZoneCode == k);
    }
    public async Task<MstZone?> GetByIdAsync(int id) => await db.MstZones.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstZone> CreateAsync(MstZoneCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ZoneCode, "ErridNDMSSales.Mst_Zone_Update_InvalidZoneCode", "ZoneCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.ZoneName, "ErridNDMSSales.Mst_Zone_Update_InvalidInput", "ZoneName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Zone_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstZones.AsNoTracking().AnyAsync(x => x.ZoneCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Zone_CheckDB_ZoneExist", $"Phân vùng '{k}' đã tồn tại.", 409);
        var e = new MstZone { ZoneCode = k, ZoneName = name, FlagActive = fa, LogLUDTime = DateTime.UtcNow, LogLUBy = user };
        db.MstZones.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstZone> UpdateAsync(string code, MstZoneUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Zone_Update_InvalidZoneCode", "ZoneCode không được rỗng.");
        var e = await db.MstZones.FirstOrDefaultAsync(x => x.ZoneCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Zone_CheckDB_ZoneNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ZoneName is not null) e.ZoneName = Wave17Guard.RequireKey(req.ZoneName, "ErridNDMSSales.Mst_Zone_Update_InvalidInput", "ZoneName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Zone_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Zone_Update_InvalidZoneCode", "ZoneCode không được rỗng.");
        var e = await db.MstZones.FirstOrDefaultAsync(x => x.ZoneCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Zone_CheckDB_ZoneNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstZones.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstZoneFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.ZoneCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_Zone", ["Mã vùng", "Tên vùng", "Hoạt động"], rows, x => [x.ZoneCode, x.ZoneName, x.FlagActive]);
    }
}

// 20. MMSMstCarColor
public class MMSMstCarColorFilter { public string? KeyWord { get; set; } public string? ModelCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MMSMstCarColorCreateReq { public string ModelCode { get; set; } = ""; public string ColorCode { get; set; } = ""; public string? Color_VN_Combined { get; set; } public string? Color_EN_Combined { get; set; } public string? ColorExtNameVN { get; set; } public string? ColorIntNameVN { get; set; } public string? ColorExtNameEN { get; set; } public string? ColorIntNameEN { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MMSMstCarColorUpdateReq { public string? Color_VN_Combined { get; set; } public string? Color_EN_Combined { get; set; } public string? ColorExtNameVN { get; set; } public string? ColorIntNameVN { get; set; } public string? ColorExtNameEN { get; set; } public string? ColorIntNameEN { get; set; } public string? FlagActive { get; set; } }
public interface IMMSMstCarColorService
{
    Task<PagedResult<MMSMstCarColor>> SearchAsync(MMSMstCarColorFilter f);
    Task<List<MMSMstCarColor>> GetAllActiveAsync();
    Task<MMSMstCarColor?> GetByCodeAsync(string modelCode, string colorCode);
    Task<MMSMstCarColor?> GetByIdAsync(int id);
    Task<MMSMstCarColor> CreateAsync(MMSMstCarColorCreateReq req, string user);
    Task<MMSMstCarColor> UpdateAsync(string modelCode, string colorCode, MMSMstCarColorUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string colorCode);
    Task<byte[]> ExportAsync(MMSMstCarColorFilter f);
}
public class MMSMstCarColorService(AppDbContext db) : IMMSMstCarColorService
{
    private IQueryable<MMSMstCarColor> BuildQuery(MMSMstCarColorFilter f)
    {
        var q = db.MMSMstCarColors.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || EF.Functions.Like(x.ColorCode, pat, "\\") || (x.Color_VN_Combined != null && EF.Functions.Like(x.Color_VN_Combined, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) q = q.Where(x => x.ModelCode == f.ModelCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MMSMstCarColor>> SearchAsync(MMSMstCarColorFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.ColorCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MMSMstCarColor>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MMSMstCarColor>> GetAllActiveAsync()
        => await db.MMSMstCarColors.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ThenBy(x => x.ColorCode).ToListAsync();
    public async Task<MMSMstCarColor?> GetByCodeAsync(string modelCode, string colorCode)
    {
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.MMS_Mst_CarColor_Get_HQ", "ModelCode không được rỗng.");
        var c = Wave17Guard.RequireKey(colorCode, "ErridNDMSSales.MMS_Mst_CarColor_Get_HQ", "ColorCode không được rỗng.");
        return await db.MMSMstCarColors.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == m && x.ColorCode == c);
    }
    public async Task<MMSMstCarColor?> GetByIdAsync(int id) => await db.MMSMstCarColors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MMSMstCarColor> CreateAsync(MMSMstCarColorCreateReq req, string user)
    {
        var m = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_CarColor_Create_InvalidInput", "ModelCode không được rỗng.");
        var c = Wave17Guard.RequireKey(req.ColorCode, "ErridNDMSSales.Mst_CarColor_Create_ColorCodeNullOrEmpty", "ColorCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_CarColor_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MMSMstCarColors.AsNoTracking().AnyAsync(x => x.ModelCode == m && x.ColorCode == c))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_CheckDB_CarColorExist", $"Màu MMS '{m}/{c}' đã tồn tại.", 409);
        var vnComb = !string.IsNullOrWhiteSpace(req.Color_VN_Combined) ? req.Color_VN_Combined.Trim() : $"{req.ColorExtNameVN}/{req.ColorIntNameVN}".Trim('/');
        var enComb = !string.IsNullOrWhiteSpace(req.Color_EN_Combined) ? req.Color_EN_Combined.Trim() : $"{req.ColorExtNameEN}/{req.ColorIntNameEN}".Trim('/');
        var e = new MMSMstCarColor
        {
            ModelCode = m, ColorCode = c, Color_VN_Combined = vnComb, Color_EN_Combined = enComb,
            ColorExtNameVN = req.ColorExtNameVN?.Trim(), ColorIntNameVN = req.ColorIntNameVN?.Trim(),
            ColorExtNameEN = req.ColorExtNameEN?.Trim(), ColorIntNameEN = req.ColorIntNameEN?.Trim(),
            FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MMSMstCarColors.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MMSMstCarColor> UpdateAsync(string modelCode, string colorCode, MMSMstCarColorUpdateReq req, string user)
    {
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_CarColor_Create_InvalidInput", "ModelCode không được rỗng.");
        var c = Wave17Guard.RequireKey(colorCode, "ErridNDMSSales.Mst_CarColor_Create_InvalidColorCode", "ColorCode không được rỗng.");
        var e = await db.MMSMstCarColors.FirstOrDefaultAsync(x => x.ModelCode == m && x.ColorCode == c);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_CheckDB_CarColorNotFound", $"Không tìm thấy '{m}/{c}'.", 404);
        if (req.Color_VN_Combined is not null) e.Color_VN_Combined = req.Color_VN_Combined.Trim();
        if (req.Color_EN_Combined is not null) e.Color_EN_Combined = req.Color_EN_Combined.Trim();
        if (req.ColorExtNameVN is not null) e.ColorExtNameVN = req.ColorExtNameVN.Trim();
        if (req.ColorIntNameVN is not null) e.ColorIntNameVN = req.ColorIntNameVN.Trim();
        if (req.ColorExtNameEN is not null) e.ColorExtNameEN = req.ColorExtNameEN.Trim();
        if (req.ColorIntNameEN is not null) e.ColorIntNameEN = req.ColorIntNameEN.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_CarColor_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string modelCode, string colorCode)
    {
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_CarColor_Create_InvalidInput", "ModelCode không được rỗng.");
        var c = Wave17Guard.RequireKey(colorCode, "ErridNDMSSales.Mst_CarColor_Create_InvalidColorCode", "ColorCode không được rỗng.");
        var e = await db.MMSMstCarColors.FirstOrDefaultAsync(x => x.ModelCode == m && x.ColorCode == c);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_CheckDB_CarColorNotFound", $"Không tìm thấy '{m}/{c}'.", 404);
        db.MMSMstCarColors.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MMSMstCarColorFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.ModelCode).ThenBy(x => x.ColorCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("MMS_MstCarColor", ["Model", "Mã màu", "Tên màu VN", "Tên màu EN", "Hoạt động"], rows, x => [x.ModelCode, x.ColorCode, x.Color_VN_Combined, x.Color_EN_Combined, x.FlagActive]);
    }
}

// 21. MMSMstCarModel
public class MMSMstCarModelFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MMSMstCarModelCreateReq { public string ModelCode { get; set; } = ""; public string? ModelProductionCode { get; set; } public string? ModelType { get; set; } public string ModelName { get; set; } = ""; public string? SegmentType { get; set; } public string? FlagUseSteelXLR { get; set; } public string? FlagUseElectric { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MMSMstCarModelUpdateReq { public string? ModelProductionCode { get; set; } public string? ModelType { get; set; } public string? ModelName { get; set; } public string? SegmentType { get; set; } public string? FlagUseSteelXLR { get; set; } public string? FlagUseElectric { get; set; } public string? FlagActive { get; set; } }
public interface IMMSMstCarModelService
{
    Task<PagedResult<MMSMstCarModel>> SearchAsync(MMSMstCarModelFilter f);
    Task<List<MMSMstCarModel>> GetAllActiveAsync();
    Task<MMSMstCarModel?> GetByCodeAsync(string modelCode);
    Task<MMSMstCarModel?> GetByIdAsync(int id);
    Task<MMSMstCarModel> CreateAsync(MMSMstCarModelCreateReq req, string user);
    Task<MMSMstCarModel> UpdateAsync(string modelCode, MMSMstCarModelUpdateReq req, string user);
    Task DeleteAsync(string modelCode);
    Task<byte[]> ExportAsync(MMSMstCarModelFilter f);
}
public class MMSMstCarModelService(AppDbContext db) : IMMSMstCarModelService
{
    private IQueryable<MMSMstCarModel> BuildQuery(MMSMstCarModelFilter f)
    {
        var q = db.MMSMstCarModels.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || EF.Functions.Like(x.ModelName, pat, "\\") || (x.ModelProductionCode != null && EF.Functions.Like(x.ModelProductionCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MMSMstCarModel>> SearchAsync(MMSMstCarModelFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MMSMstCarModel>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MMSMstCarModel>> GetAllActiveAsync()
        => await db.MMSMstCarModels.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ToListAsync();
    public async Task<MMSMstCarModel?> GetByCodeAsync(string modelCode)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.MMS_Mst_CarModel_Get_HQ", "ModelCode không được rỗng.");
        return await db.MMSMstCarModels.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == k);
    }
    public async Task<MMSMstCarModel?> GetByIdAsync(int id) => await db.MMSMstCarModels.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MMSMstCarModel> CreateAsync(MMSMstCarModelCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_CarModel_Create_InvalidInput", "ModelCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.ModelName, "ErridNDMSSales.Mst_CarModel_Create_InvalidInput", "ModelName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_CarModel_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MMSMstCarModels.AsNoTracking().AnyAsync(x => x.ModelCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeExist", $"Model MMS '{k}' đã tồn tại.", 409);
        var e = new MMSMstCarModel { ModelCode = k, ModelProductionCode = req.ModelProductionCode?.Trim(), ModelType = req.ModelType?.Trim(), ModelName = name, SegmentType = req.SegmentType?.Trim(), FlagUseSteelXLR = req.FlagUseSteelXLR?.Trim(), FlagUseElectric = req.FlagUseElectric?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MMSMstCarModels.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MMSMstCarModel> UpdateAsync(string modelCode, MMSMstCarModelUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_CarModel_Create_InvalidInput", "ModelCode không được rỗng.");
        var e = await db.MMSMstCarModels.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ModelProductionCode is not null) e.ModelProductionCode = req.ModelProductionCode.Trim();
        if (req.ModelType is not null) e.ModelType = req.ModelType.Trim();
        if (req.ModelName is not null) e.ModelName = Wave17Guard.RequireKey(req.ModelName, "ErridNDMSSales.Mst_CarModel_Create_InvalidInput", "ModelName không được rỗng.");
        if (req.SegmentType is not null) e.SegmentType = req.SegmentType.Trim();
        if (req.FlagUseSteelXLR is not null) e.FlagUseSteelXLR = req.FlagUseSteelXLR.Trim();
        if (req.FlagUseElectric is not null) e.FlagUseElectric = req.FlagUseElectric.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_CarModel_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string modelCode)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_CarModel_Create_InvalidInput", "ModelCode không được rỗng.");
        var e = await db.MMSMstCarModels.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MMSMstCarModels.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MMSMstCarModelFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.ModelCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("MMS_MstCarModel", ["Mã Model", "Tên Model", "Mã SX", "Phân khúc", "Hoạt động"], rows, x => [x.ModelCode, x.ModelName, x.ModelProductionCode, x.SegmentType, x.FlagActive]);
    }
}

// 22. MMSMstCarSpec
public class MMSMstCarSpecFilter { public string? KeyWord { get; set; } public string? ModelCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MMSMstCarSpecCreateReq { public string SpecCode { get; set; } = ""; public string SpecDescription { get; set; } = ""; public string ModelCode { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MMSMstCarSpecUpdateReq { public string? SpecDescription { get; set; } public string? ModelCode { get; set; } public string? FlagActive { get; set; } }
public interface IMMSMstCarSpecService
{
    Task<PagedResult<MMSMstCarSpec>> SearchAsync(MMSMstCarSpecFilter f);
    Task<List<MMSMstCarSpec>> GetAllActiveAsync();
    Task<MMSMstCarSpec?> GetByCodeAsync(string specCode);
    Task<MMSMstCarSpec?> GetByIdAsync(int id);
    Task<MMSMstCarSpec> CreateAsync(MMSMstCarSpecCreateReq req, string user);
    Task<MMSMstCarSpec> UpdateAsync(string specCode, MMSMstCarSpecUpdateReq req, string user);
    Task DeleteAsync(string specCode);
    Task<byte[]> ExportAsync(MMSMstCarSpecFilter f);
}
public class MMSMstCarSpecService(AppDbContext db) : IMMSMstCarSpecService
{
    private IQueryable<MMSMstCarSpec> BuildQuery(MMSMstCarSpecFilter f)
    {
        var q = db.MMSMstCarSpecs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\") || EF.Functions.Like(x.SpecDescription, pat, "\\") || EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) q = q.Where(x => x.ModelCode == f.ModelCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MMSMstCarSpec>> SearchAsync(MMSMstCarSpecFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MMSMstCarSpec>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MMSMstCarSpec>> GetAllActiveAsync()
        => await db.MMSMstCarSpecs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.SpecCode).ToListAsync();
    public async Task<MMSMstCarSpec?> GetByCodeAsync(string specCode)
    {
        var k = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.MMS_Mst_CarSpec_Get_HQ", "SpecCode không được rỗng.");
        return await db.MMSMstCarSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.SpecCode == k);
    }
    public async Task<MMSMstCarSpec?> GetByIdAsync(int id) => await db.MMSMstCarSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MMSMstCarSpec> CreateAsync(MMSMstCarSpecCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "SpecCode không được rỗng.");
        var desc = Wave17Guard.RequireKey(req.SpecDescription, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "SpecDescription không được rỗng.");
        var mc = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "ModelCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_CarSpec_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MMSMstCarSpecs.AsNoTracking().AnyAsync(x => x.SpecCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeExist", $"Spec MMS '{k}' đã tồn tại.", 409);
        var e = new MMSMstCarSpec { SpecCode = k, SpecDescription = desc, ModelCode = mc, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MMSMstCarSpecs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MMSMstCarSpec> UpdateAsync(string specCode, MMSMstCarSpecUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "SpecCode không được rỗng.");
        var e = await db.MMSMstCarSpecs.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SpecDescription is not null) e.SpecDescription = Wave17Guard.RequireKey(req.SpecDescription, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "SpecDescription không được rỗng.");
        if (req.ModelCode is not null) e.ModelCode = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "ModelCode không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_CarSpec_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string specCode)
    {
        var k = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_CarSpec_Create_InvalidInput", "SpecCode không được rỗng.");
        var e = await db.MMSMstCarSpecs.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MMSMstCarSpecs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MMSMstCarSpecFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.SpecCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("MMS_MstCarSpec", ["Mã Spec", "Đặc tả", "Model", "Hoạt động"], rows, x => [x.SpecCode, x.SpecDescription, x.ModelCode, x.FlagActive]);
    }
}

// 23. MMSMstMnfPlOrderType
public class MMSMstMnfPlOrderTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MMSMstMnfPlOrderTypeCreateReq { public string OrdType { get; set; } = ""; public string OrdTypeName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MMSMstMnfPlOrderTypeUpdateReq { public string? OrdTypeName { get; set; } public string? FlagActive { get; set; } }
public interface IMMSMstMnfPlOrderTypeService
{
    Task<PagedResult<MMSMstMnfPlOrderType>> SearchAsync(MMSMstMnfPlOrderTypeFilter f);
    Task<List<MMSMstMnfPlOrderType>> GetAllActiveAsync();
    Task<MMSMstMnfPlOrderType?> GetByCodeAsync(string ordType);
    Task<MMSMstMnfPlOrderType?> GetByIdAsync(int id);
    Task<MMSMstMnfPlOrderType> CreateAsync(MMSMstMnfPlOrderTypeCreateReq req, string user);
    Task<MMSMstMnfPlOrderType> UpdateAsync(string ordType, MMSMstMnfPlOrderTypeUpdateReq req, string user);
    Task DeleteAsync(string ordType);
    Task<byte[]> ExportAsync(MMSMstMnfPlOrderTypeFilter f);
}
public class MMSMstMnfPlOrderTypeService(AppDbContext db) : IMMSMstMnfPlOrderTypeService
{
    private IQueryable<MMSMstMnfPlOrderType> BuildQuery(MMSMstMnfPlOrderTypeFilter f)
    {
        var q = db.MMSMstMnfPlOrderTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.OrdType, pat, "\\") || EF.Functions.Like(x.OrdTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MMSMstMnfPlOrderType>> SearchAsync(MMSMstMnfPlOrderTypeFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.OrdType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MMSMstMnfPlOrderType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MMSMstMnfPlOrderType>> GetAllActiveAsync()
        => await db.MMSMstMnfPlOrderTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.OrdType).ToListAsync();
    public async Task<MMSMstMnfPlOrderType?> GetByCodeAsync(string ordType)
    {
        var k = Wave17Guard.RequireKey(ordType, "ErridNDMSSales.MMS_MnfPl_Order_Get_HQ", "OrdType không được rỗng.");
        return await db.MMSMstMnfPlOrderTypes.AsNoTracking().FirstOrDefaultAsync(x => x.OrdType == k);
    }
    public async Task<MMSMstMnfPlOrderType?> GetByIdAsync(int id) => await db.MMSMstMnfPlOrderTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MMSMstMnfPlOrderType> CreateAsync(MMSMstMnfPlOrderTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.OrdType, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidInput", "OrdType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.OrdTypeName, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidInput", "OrdTypeName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_SalesOrderType_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MMSMstMnfPlOrderTypes.AsNoTracking().AnyAsync(x => x.OrdType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeExist", $"Loại ĐH KHSX '{k}' đã tồn tại.", 409);
        var e = new MMSMstMnfPlOrderType { OrdType = k, OrdTypeName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MMSMstMnfPlOrderTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MMSMstMnfPlOrderType> UpdateAsync(string ordType, MMSMstMnfPlOrderTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(ordType, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidInput", "OrdType không được rỗng.");
        var e = await db.MMSMstMnfPlOrderTypes.FirstOrDefaultAsync(x => x.OrdType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.OrdTypeName is not null) e.OrdTypeName = Wave17Guard.RequireKey(req.OrdTypeName, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidInput", "OrdTypeName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_SalesOrderType_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string ordType)
    {
        var k = Wave17Guard.RequireKey(ordType, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidInput", "OrdType không được rỗng.");
        var e = await db.MMSMstMnfPlOrderTypes.FirstOrDefaultAsync(x => x.OrdType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MMSMstMnfPlOrderTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MMSMstMnfPlOrderTypeFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.OrdType).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("MMS_MstMnfPlOrderType", ["Mã loại ĐH", "Tên loại ĐH", "Hoạt động"], rows, x => [x.OrdType, x.OrdTypeName, x.FlagActive]);
    }
}

// 24. SysGroup (Sys_Group + Sys_Access + Sys_UserInGroup)
public class SysGroupFilter { public string? KeyWord { get; set; } public string? BizUserType { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class SysGroupAccessInput { public string ObjectCode { get; set; } = ""; public string? so_ObjectName { get; set; } public string? so_ServiceCode { get; set; } public string? so_ObjectType { get; set; } public string? so_FlagActive { get; set; } = "1"; }
public class SysGroupUserInput { public string UserCode { get; set; } = ""; public string? su_UserName { get; set; } public string? MST { get; set; } }
public class SysGroupCreateReq
{
    public string GroupCode { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string? MST { get; set; }
    public string? PartnerCode { get; set; }
    public string? BizUserType { get; set; } = "MAIN.HQ";
    public string? FlagActive { get; set; } = "1";
    public List<SysGroupAccessInput> Accesses { get; set; } = [];
    public List<SysGroupUserInput> UsersInGroup { get; set; } = [];
}
public class SysGroupUpdateReq
{
    public string? GroupName { get; set; }
    public string? MST { get; set; }
    public string? PartnerCode { get; set; }
    public string? BizUserType { get; set; }
    public string? FlagActive { get; set; }
    public List<SysGroupAccessInput>? Accesses { get; set; }
    public List<SysGroupUserInput>? UsersInGroup { get; set; }
}
public interface ISysGroupService
{
    Task<PagedResult<SysGroup>> SearchAsync(SysGroupFilter f);
    Task<List<SysGroup>> GetAllActiveAsync();
    Task<SysGroup?> GetByCodeAsync(string groupCode);
    Task<SysGroup?> GetByIdAsync(int id);
    Task<List<SysAccess>> GetMapSysObjectAsync(string groupCode);
    Task<List<SysUserInGroup>> GetMapSysUserAsync(string groupCode);
    Task<SysGroup> CreateAsync(SysGroupCreateReq req, string user);
    Task<SysGroup> UpdateAsync(string groupCode, SysGroupUpdateReq req, string user);
    Task<List<SysAccess>> SetGroupObjectsAsync(string groupCode, List<SysGroupAccessInput> accesses, string user);
    Task<List<SysUserInGroup>> SetGroupUsersAsync(string groupCode, List<SysGroupUserInput> users, string user);
    Task DeleteAsync(string groupCode);
    Task<byte[]> ExportAsync(SysGroupFilter f);
}
public class SysGroupService(AppDbContext db) : ISysGroupService
{
    private IQueryable<SysGroup> BuildQuery(SysGroupFilter f)
    {
        var q = db.SysGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.GroupCode, pat, "\\") || EF.Functions.Like(x.GroupName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.BizUserType)) q = q.Where(x => x.BizUserType == f.BizUserType.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<SysGroup>> SearchAsync(SysGroupFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GroupCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<SysGroup>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<SysGroup>> GetAllActiveAsync()
        => await db.SysGroups.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.GroupCode).ToListAsync();
    public async Task<SysGroup?> GetByCodeAsync(string groupCode)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Get", "GroupCode không được rỗng.");
        return await db.SysGroups.AsNoTracking().Include(x => x.Accesses).Include(x => x.UsersInGroup).FirstOrDefaultAsync(x => x.GroupCode == k);
    }
    public async Task<SysGroup?> GetByIdAsync(int id)
        => await db.SysGroups.AsNoTracking().Include(x => x.Accesses).Include(x => x.UsersInGroup).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<List<SysAccess>> GetMapSysObjectAsync(string groupCode)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Get", "GroupCode không được rỗng.");
        return await db.SysAccesses.AsNoTracking().Where(x => x.GroupCode == k).OrderBy(x => x.ObjectCode).ToListAsync();
    }
    public async Task<List<SysUserInGroup>> GetMapSysUserAsync(string groupCode)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Get", "GroupCode không được rỗng.");
        return await db.SysUserInGroups.AsNoTracking().Where(x => x.GroupCode == k).OrderBy(x => x.UserCode).ToListAsync();
    }
    public async Task<SysGroup> CreateAsync(SysGroupCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.GroupCode, "ErridNDMSSales.Sys_Group_Create_InvalidGroupCode", "GroupCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.GroupName, "ErridNDMSSales.Sys_Group_Create_InvalidGroupName", "GroupName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Sys_Group_CheckDB_FlagActiveNotMatched", "FlagActive");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (await db.SysGroups.AsNoTracking().AnyAsync(x => x.GroupCode == k))
                throw new CarDomainException("ErridNDMSSales.Sys_Group_CheckDB_GroupCodeExist", $"Nhóm '{k}' đã tồn tại.", 409);
            var e = new SysGroup
            {
                GroupCode = k, GroupName = name, MST = req.MST?.Trim(), PartnerCode = req.PartnerCode?.Trim(),
                BizUserType = string.IsNullOrWhiteSpace(req.BizUserType) ? "MAIN.HQ" : req.BizUserType.Trim(),
                FlagActive = fa, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user,
                Accesses = req.Accesses.Where(a => !string.IsNullOrWhiteSpace(a.ObjectCode)).DistinctBy(a => a.ObjectCode.Trim()).Select(a => new SysAccess
                {
                    GroupCode = k, ObjectCode = a.ObjectCode.Trim(), so_ObjectName = a.so_ObjectName?.Trim(),
                    so_ServiceCode = a.so_ServiceCode?.Trim(), so_ObjectType = a.so_ObjectType?.Trim(),
                    so_FlagActive = string.IsNullOrWhiteSpace(a.so_FlagActive) ? "1" : a.so_FlagActive.Trim(),
                    LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
                }).ToList(),
                UsersInGroup = req.UsersInGroup.Where(u => !string.IsNullOrWhiteSpace(u.UserCode)).DistinctBy(u => u.UserCode.Trim()).Select(u => new SysUserInGroup
                {
                    GroupCode = k, UserCode = u.UserCode.Trim(), su_UserName = u.su_UserName?.Trim(), MST = u.MST?.Trim(),
                    LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
                }).ToList()
            };
            db.SysGroups.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<SysGroup> UpdateAsync(string groupCode, SysGroupUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Update_InvalidGroupCode", "GroupCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.SysGroups.Include(x => x.Accesses).Include(x => x.UsersInGroup).FirstOrDefaultAsync(x => x.GroupCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            if (req.GroupName is not null) e.GroupName = Wave17Guard.RequireKey(req.GroupName, "ErridNDMSSales.Sys_Group_Update_InvalidGroupName", "GroupName không được rỗng.");
            if (req.MST is not null) e.MST = req.MST.Trim();
            if (req.PartnerCode is not null) e.PartnerCode = req.PartnerCode.Trim();
            if (req.BizUserType is not null) e.BizUserType = req.BizUserType.Trim();
            if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Sys_Group_CheckDB_FlagActiveNotMatched", "FlagActive");
            if (req.Accesses is not null)
            {
                db.SysAccesses.RemoveRange(e.Accesses);
                await db.SaveChangesAsync();
                db.SysAccesses.AddRange(req.Accesses.Where(a => !string.IsNullOrWhiteSpace(a.ObjectCode)).DistinctBy(a => a.ObjectCode.Trim()).Select(a => new SysAccess
                {
                    SysGroupId = e.Id, GroupCode = k, ObjectCode = a.ObjectCode.Trim(), so_ObjectName = a.so_ObjectName?.Trim(),
                    so_ServiceCode = a.so_ServiceCode?.Trim(), so_ObjectType = a.so_ObjectType?.Trim(),
                    so_FlagActive = string.IsNullOrWhiteSpace(a.so_FlagActive) ? "1" : a.so_FlagActive.Trim(),
                    LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
                }));
            }
            if (req.UsersInGroup is not null)
            {
                db.SysUserInGroups.RemoveRange(e.UsersInGroup);
                await db.SaveChangesAsync();
                db.SysUserInGroups.AddRange(req.UsersInGroup.Where(u => !string.IsNullOrWhiteSpace(u.UserCode)).DistinctBy(u => u.UserCode.Trim()).Select(u => new SysUserInGroup
                {
                    SysGroupId = e.Id, GroupCode = k, UserCode = u.UserCode.Trim(), su_UserName = u.su_UserName?.Trim(), MST = u.MST?.Trim(),
                    LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
                }));
            }
            e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return (await db.SysGroups.AsNoTracking().Include(x => x.Accesses).Include(x => x.UsersInGroup).FirstAsync(x => x.Id == e.Id));
        });
    }
    public async Task<List<SysAccess>> SetGroupObjectsAsync(string groupCode, List<SysGroupAccessInput> accesses, string user)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Update_InvalidGroupCode", "GroupCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.SysGroups.Include(x => x.Accesses).FirstOrDefaultAsync(x => x.GroupCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            db.SysAccesses.RemoveRange(e.Accesses);
            await db.SaveChangesAsync();
            var next = (accesses ?? []).Where(a => !string.IsNullOrWhiteSpace(a.ObjectCode)).DistinctBy(a => a.ObjectCode.Trim()).Select(a => new SysAccess
            {
                SysGroupId = e.Id, GroupCode = k, ObjectCode = a.ObjectCode.Trim(), so_ObjectName = a.so_ObjectName?.Trim(),
                so_ServiceCode = a.so_ServiceCode?.Trim(), so_ObjectType = a.so_ObjectType?.Trim(),
                so_FlagActive = string.IsNullOrWhiteSpace(a.so_FlagActive) ? "1" : a.so_FlagActive.Trim(),
                LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
            }).ToList();
            if (next.Count > 0) db.SysAccesses.AddRange(next);
            e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return next;
        });
    }
    public async Task<List<SysUserInGroup>> SetGroupUsersAsync(string groupCode, List<SysGroupUserInput> users, string user)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Update_InvalidGroupCode", "GroupCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.SysGroups.Include(x => x.UsersInGroup).FirstOrDefaultAsync(x => x.GroupCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            db.SysUserInGroups.RemoveRange(e.UsersInGroup);
            await db.SaveChangesAsync();
            var next = (users ?? []).Where(u => !string.IsNullOrWhiteSpace(u.UserCode)).DistinctBy(u => u.UserCode.Trim()).Select(u => new SysUserInGroup
            {
                SysGroupId = e.Id, GroupCode = k, UserCode = u.UserCode.Trim(), su_UserName = u.su_UserName?.Trim(), MST = u.MST?.Trim(),
                LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
            }).ToList();
            if (next.Count > 0) db.SysUserInGroups.AddRange(next);
            e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return next;
        });
    }
    public async Task DeleteAsync(string groupCode)
    {
        var k = Wave17Guard.RequireKey(groupCode, "ErridNDMSSales.Sys_Group_Update_InvalidGroupCode", "GroupCode không được rỗng.");
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.SysGroups.Include(x => x.Accesses).Include(x => x.UsersInGroup).FirstOrDefaultAsync(x => x.GroupCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            db.SysGroups.Remove(e);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(SysGroupFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.GroupCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Sys_Group", ["Mã nhóm", "Tên nhóm", "Loại ĐV", "MST", "Partner", "Hoạt động"], rows, x => [x.GroupCode, x.GroupName, x.BizUserType, x.MST, x.PartnerCode, x.FlagActive]);
    }
}

// 25. SysUser (Sys_User — tuyệt đối không trả UserPassword / VerificationCode)
public class SysUserFilter
{
    public string? KeyWord { get; set; }
    public string? UserCode { get; set; }
    public string? UserName { get; set; }
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public string? TransporterCode { get; set; }
    public string? InsCompanyCode { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}
public class SysUserCreateReq
{
    public string UserCode { get; set; } = "";
    public string UserName { get; set; } = "";
    public string UserPassword { get; set; } = "";
    public string? Email { get; set; }
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public string? TransporterCode { get; set; }
    public string? InsCompanyCode { get; set; }
    public string? Language { get; set; } = "vi";
    public string? PhoneNo { get; set; }
    public string? TimeZone { get; set; } = "7";
    public string? FlagSysAdmin { get; set; } = "0";
    public string? FlagSysViewer { get; set; } = "0";
    public string? FlagDLAdmin { get; set; } = "0";
    public string? FlagNNTAdmin { get; set; } = "0";
    public string? FlagActive { get; set; } = "1";
    public string? BizUserType { get; set; } = "MAIN.HQ";
    public string? DepartmentCode { get; set; }
    public string? Position { get; set; }
    public string? MST { get; set; }
    public string? NetworkID { get; set; }
    public string? PartnerCode { get; set; }
    public string? FlagHQ { get; set; } = "0";
    public string? ZoneCode { get; set; }
}
public class SysUserUpdateReq
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public string? TransporterCode { get; set; }
    public string? InsCompanyCode { get; set; }
    public string? Language { get; set; }
    public string? PhoneNo { get; set; }
    public string? TimeZone { get; set; }
    public string? FlagSysAdmin { get; set; }
    public string? FlagSysViewer { get; set; }
    public string? FlagDLAdmin { get; set; }
    public string? FlagNNTAdmin { get; set; }
    public string? FlagActive { get; set; }
    public string? BizUserType { get; set; }
    public string? DepartmentCode { get; set; }
    public string? Position { get; set; }
    public string? MST { get; set; }
    public string? NetworkID { get; set; }
    public string? PartnerCode { get; set; }
    public string? FlagHQ { get; set; }
    public string? ZoneCode { get; set; }
}
public class SysUserChangePasswordReq
{
    public string? OldPassword { get; set; }
    public string NewPassword { get; set; } = "";
}
public interface ISysUserService
{
    Task<PagedResult<SysUser>> SearchAsync(SysUserFilter f);
    Task<List<SysUser>> GetAllActiveAsync();
    Task<SysUser?> GetByUserCodeAsync(string userCode);
    Task<SysUser?> GetByIdAsync(int id);
    Task<List<SysUserInGroup>> GetGroupsByUserCodeAsync(string userCode);
    Task<List<SysAccess>> GetObjectsByUserCodeAsync(string userCode);
    Task<SysUser> CreateAsync(SysUserCreateReq req, string actor);
    Task<SysUser> UpdateAsync(string userCode, SysUserUpdateReq req, string actor);
    Task<SysUser> ActivateAsync(string userCode, string flagActive, string actor);
    Task<List<SysUserInGroup>> SetUserGroupsAsync(string userCode, List<string> groupCodes, string actor);
    Task UpdateUserPasswordAsync(string userCode, SysUserChangePasswordReq req, string actor);
    Task DeleteAsync(string userCode);
    Task<byte[]> ExportAsync(SysUserFilter f);
}
public class SysUserService(AppDbContext db) : ISysUserService
{
    private IQueryable<SysUser> BuildQuery(SysUserFilter f)
    {
        var q = db.SysUsers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.UserCode, pat, "\\")
                || EF.Functions.Like(x.UserName, pat, "\\")
                || (x.Email != null && EF.Functions.Like(x.Email, pat, "\\"))
                || (x.DealerCode != null && EF.Functions.Like(x.DealerCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.UserCode))
        {
            var pat = Wave15Util.LikePat(f.UserCode);
            q = q.Where(x => EF.Functions.Like(x.UserCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.UserName))
        {
            var pat = Wave15Util.LikePat(f.UserName);
            q = q.Where(x => EF.Functions.Like(x.UserName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.BankCode)) q = q.Where(x => x.BankCode == f.BankCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.TransporterCode)) q = q.Where(x => x.TransporterCode == f.TransporterCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.InsCompanyCode)) q = q.Where(x => x.InsCompanyCode == f.InsCompanyCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<SysUser>> SearchAsync(SysUserFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UserCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<SysUser>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<SysUser>> GetAllActiveAsync()
        => await db.SysUsers.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.UserCode).ToListAsync();
    public async Task<SysUser?> GetByUserCodeAsync(string userCode)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        return await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(x => x.UserCode == k);
    }
    public async Task<SysUser?> GetByIdAsync(int id) => await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<List<SysUserInGroup>> GetGroupsByUserCodeAsync(string userCode)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        return await db.SysUserInGroups.AsNoTracking().Where(x => x.UserCode == k).OrderBy(x => x.GroupCode).ToListAsync();
    }
    public async Task<List<SysAccess>> GetObjectsByUserCodeAsync(string userCode)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        var groupCodes = await db.SysUserInGroups.AsNoTracking().Where(x => x.UserCode == k).Select(x => x.GroupCode).ToListAsync();
        if (groupCodes.Count == 0) return [];
        return await db.SysAccesses.AsNoTracking().Where(x => groupCodes.Contains(x.GroupCode)).OrderBy(x => x.ObjectCode).ToListAsync();
    }
    public async Task<SysUser> CreateAsync(SysUserCreateReq req, string actor)
    {
        var k = Wave17Guard.RequireKey(req.UserCode, "ErridNDMSSales.Sys_User_Create_InvalidUserCode", "UserCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.UserName, "ErridNDMSSales.Sys_User_Create_InvalidUserName", "UserName không được rỗng.");
        var pwd = Wave17Guard.RequireKey(req.UserPassword, "ErridNDMSSales.Sys_User_Create_InvalidUserPassword", "UserPassword không được rỗng.");
        if (TenantContext.IsBlockedSamplePassword(pwd))
            throw new CarDomainException("ErridNDMSSales.Sys_User_Create_InvalidUserPassword", TenantContext.SamplePasswordRejected);
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive");
        var fAdmin = Wave17Guard.Flag01(req.FlagSysAdmin, "0", "ErridNDMSSales.Sys_User_CheckDB_FlagSysAdminNotMatched", "FlagSysAdmin");
        var fViewer = Wave17Guard.Flag01(req.FlagSysViewer, "0", "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagSysViewer");
        var fHq = Wave17Guard.Flag01(req.FlagHQ, "0", "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagHQ");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (await db.SysUsers.AsNoTracking().AnyAsync(x => x.UserCode == k))
                throw new CarDomainException("ErridNDMSSales.Sys_User_CheckDB_UserCodeExist", $"Tài khoản '{k}' đã tồn tại.", 409);
            var e = new SysUser
            {
                UserCode = k, UserName = name, UserPassword = VinaPasswordHash.HashPassword(pwd),
                Email = string.IsNullOrWhiteSpace(req.Email) ? k : req.Email.Trim(),
                DealerCode = req.DealerCode?.Trim(), BankCode = req.BankCode?.Trim(),
                TransporterCode = req.TransporterCode?.Trim(), InsCompanyCode = req.InsCompanyCode?.Trim(),
                Language = string.IsNullOrWhiteSpace(req.Language) ? "vi" : req.Language.Trim(),
                PhoneNo = req.PhoneNo?.Trim(), TimeZone = string.IsNullOrWhiteSpace(req.TimeZone) ? "7" : req.TimeZone.Trim(),
                FlagSysAdmin = fAdmin, FlagSysViewer = fViewer,
                FlagDLAdmin = string.IsNullOrWhiteSpace(req.FlagDLAdmin) ? "0" : req.FlagDLAdmin.Trim(),
                FlagNNTAdmin = string.IsNullOrWhiteSpace(req.FlagNNTAdmin) ? "0" : req.FlagNNTAdmin.Trim(),
                FlagActive = fa, BizUserType = string.IsNullOrWhiteSpace(req.BizUserType) ? "MAIN.HQ" : req.BizUserType.Trim(),
                DepartmentCode = req.DepartmentCode?.Trim(), Position = req.Position?.Trim(),
                MST = req.MST?.Trim(), NetworkID = req.NetworkID?.Trim(),
                PartnerCode = req.PartnerCode?.Trim(), FlagHQ = fHq, ZoneCode = req.ZoneCode?.Trim(),
                LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = actor
            };
            db.SysUsers.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<SysUser> UpdateAsync(string userCode, SysUserUpdateReq req, string actor)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        var e = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.UserName is not null) e.UserName = Wave17Guard.RequireKey(req.UserName, "ErridNDMSSales.Sys_User_Update_InvalidUserName", "UserName không được rỗng.");
        if (req.Email is not null) e.Email = req.Email.Trim();
        if (req.DealerCode is not null) e.DealerCode = req.DealerCode.Trim();
        if (req.BankCode is not null) e.BankCode = req.BankCode.Trim();
        if (req.TransporterCode is not null) e.TransporterCode = req.TransporterCode.Trim();
        if (req.InsCompanyCode is not null) e.InsCompanyCode = req.InsCompanyCode.Trim();
        if (req.Language is not null) e.Language = req.Language.Trim();
        if (req.PhoneNo is not null) e.PhoneNo = req.PhoneNo.Trim();
        if (req.TimeZone is not null) e.TimeZone = req.TimeZone.Trim();
        if (req.FlagSysAdmin is not null) e.FlagSysAdmin = Wave17Guard.RequireFlag01(req.FlagSysAdmin, "ErridNDMSSales.Sys_User_CheckDB_FlagSysAdminNotMatched", "FlagSysAdmin");
        if (req.FlagSysViewer is not null) e.FlagSysViewer = Wave17Guard.RequireFlag01(req.FlagSysViewer, "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagSysViewer");
        if (req.FlagDLAdmin is not null) e.FlagDLAdmin = Wave17Guard.RequireFlag01(req.FlagDLAdmin, "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagDLAdmin");
        if (req.FlagNNTAdmin is not null) e.FlagNNTAdmin = Wave17Guard.RequireFlag01(req.FlagNNTAdmin, "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagNNTAdmin");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (req.BizUserType is not null) e.BizUserType = req.BizUserType.Trim();
        if (req.DepartmentCode is not null) e.DepartmentCode = req.DepartmentCode.Trim();
        if (req.Position is not null) e.Position = req.Position.Trim();
        if (req.MST is not null) e.MST = req.MST.Trim();
        if (req.NetworkID is not null) e.NetworkID = req.NetworkID.Trim();
        if (req.PartnerCode is not null) e.PartnerCode = req.PartnerCode.Trim();
        if (req.FlagHQ is not null) e.FlagHQ = Wave17Guard.RequireFlag01(req.FlagHQ, "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagHQ");
        if (req.ZoneCode is not null) e.ZoneCode = req.ZoneCode.Trim();
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = actor;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task UpdateUserPasswordAsync(string userCode, SysUserChangePasswordReq req, string actor)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_ChangePassword_InvalidUserCode", "UserCode không được rỗng.");
        var np = Wave17Guard.RequireKey(req.NewPassword, "ErridNDMSSales.Sys_User_ChangePassword_InvalidNewPassword", "NewPassword không được rỗng.");
        var e = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (!string.IsNullOrEmpty(req.OldPassword) && !VinaPasswordHash.VerifyPassword(req.OldPassword, e.UserPassword)
            && e.UserPassword != Wave19Guard.HashSecret(req.OldPassword)) // tài khoản lưu bằng cách băm cũ
            throw new CarDomainException("ErridNDMSSales.Sys_User_ChangePassword_PasswordNotMatch", "Mật khẩu cũ không khớp.");
        if (TenantContext.IsBlockedSamplePassword(np))
            throw new CarDomainException("ErridNDMSSales.Sys_User_ChangePassword_InvalidNewPassword", TenantContext.SamplePasswordRejected);
        e.UserPassword = VinaPasswordHash.HashPassword(np);
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = actor;
        await db.SaveChangesAsync();
    }
    public async Task<SysUser> ActivateAsync(string userCode, string flagActive, string actor)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        var fa = Wave17Guard.RequireFlag01(flagActive, "ErridNDMSSales.Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive");
        var e = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        e.FlagActive = fa;
        e.LogLUDTimeUTC = DateTime.UtcNow;
        e.LogLUBy = actor;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<List<SysUserInGroup>> SetUserGroupsAsync(string userCode, List<string> groupCodes, string actor)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var u = await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(x => x.UserCode == k);
            if (u == null) throw new CarDomainException("ErridNDMSSales.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            var existing = await db.SysUserInGroups.Where(x => x.UserCode == k).ToListAsync();
            if (existing.Count > 0) db.SysUserInGroups.RemoveRange(existing);
            await db.SaveChangesAsync();
            var wanted = (groupCodes ?? []).Where(g => !string.IsNullOrWhiteSpace(g)).Select(g => g.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var groups = await db.SysGroups.AsNoTracking().Where(g => wanted.Contains(g.GroupCode)).ToListAsync();
            var added = groups.Select(g => new SysUserInGroup
            {
                SysGroupId = g.Id, GroupCode = g.GroupCode, UserCode = u.UserCode, su_UserName = u.UserName, MST = u.MST,
                LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = actor
            }).ToList();
            if (added.Count > 0) db.SysUserInGroups.AddRange(added);
            await db.SaveChangesAsync();
            return added;
        });
    }
    public async Task DeleteAsync(string userCode)
    {
        var k = Wave17Guard.RequireKey(userCode, "ErridNDMSSales.Sys_User_Update_InvalidUserCode", "UserCode không được rỗng.");
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy '{k}'.", 404);
            var links = await db.SysUserInGroups.Where(x => x.UserCode == k).ToListAsync();
            if (links.Count > 0) db.SysUserInGroups.RemoveRange(links);
            db.SysUsers.Remove(e);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(SysUserFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.UserCode).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Sys_User", ["UserCode", "Họ tên", "Email", "Đại lý", "Loại ĐV", "SysAdmin", "Hoạt động"], rows, x => [x.UserCode, x.UserName, x.Email, x.DealerCode, x.BizUserType, x.FlagSysAdmin, x.FlagActive]);
    }
}

// 26. ZTempMstProvince
public class ZTempMstProvinceFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class ZTempMstProvinceCreateReq { public string ProvinceCode { get; set; } = ""; public string? AreaCode { get; set; } public string ProvinceName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class ZTempMstProvinceUpdateReq { public string? AreaCode { get; set; } public string? ProvinceName { get; set; } public string? FlagActive { get; set; } }
public interface IZTempMstProvinceService
{
    Task<PagedResult<ZTempMstProvince>> SearchAsync(ZTempMstProvinceFilter f);
    Task<List<ZTempMstProvince>> GetAllActiveAsync();
    Task<ZTempMstProvince?> GetByCodeAsync(string provinceCode);
    Task<ZTempMstProvince?> GetByIdAsync(int id);
    Task<ZTempMstProvince> CreateAsync(ZTempMstProvinceCreateReq req, string user);
    Task<ZTempMstProvince> UpdateAsync(string provinceCode, ZTempMstProvinceUpdateReq req, string user);
    Task DeleteAsync(string provinceCode);
    Task<byte[]> ExportAsync(ZTempMstProvinceFilter f);
}
public class ZTempMstProvinceService(AppDbContext db) : IZTempMstProvinceService
{
    private IQueryable<ZTempMstProvince> BuildQuery(ZTempMstProvinceFilter f)
    {
        var q = db.ZTempMstProvinces.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ProvinceCode, pat, "\\") || EF.Functions.Like(x.ProvinceName, pat, "\\") || (x.AreaCode != null && EF.Functions.Like(x.AreaCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<ZTempMstProvince>> SearchAsync(ZTempMstProvinceFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ProvinceName).ThenBy(x => x.ProvinceCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<ZTempMstProvince>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<ZTempMstProvince>> GetAllActiveAsync()
        => await db.ZTempMstProvinces.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ProvinceName).ToListAsync();
    public async Task<ZTempMstProvince?> GetByCodeAsync(string provinceCode)
    {
        var k = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_Province_Get_ProvinceCodeIsEmpty", "ProvinceCode không được rỗng.");
        return await db.ZTempMstProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.ProvinceCode == k);
    }
    public async Task<ZTempMstProvince?> GetByIdAsync(int id) => await db.ZTempMstProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<ZTempMstProvince> CreateAsync(ZTempMstProvinceCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_Province_Create_InvalidProvinceCode", "ProvinceCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.ProvinceName, "ErridNDMSSales.Mst_Province_Create_InvalidProvinceName", "ProvinceName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Province_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.ZTempMstProvinces.AsNoTracking().AnyAsync(x => x.ProvinceCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_CheckDB_ProvinceExist", $"Tỉnh '{k}' đã tồn tại.", 409);
        var e = new ZTempMstProvince { ProvinceCode = k, AreaCode = req.AreaCode?.Trim(), ProvinceName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.ZTempMstProvinces.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<ZTempMstProvince> UpdateAsync(string provinceCode, ZTempMstProvinceUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_Province_Update_InvalidProvinceCode", "ProvinceCode không được rỗng.");
        var e = await db.ZTempMstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.AreaCode is not null) e.AreaCode = req.AreaCode.Trim();
        if (req.ProvinceName is not null) e.ProvinceName = Wave17Guard.RequireKey(req.ProvinceName, "ErridNDMSSales.Mst_Province_Update_InvalidProvinceName", "ProvinceName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Province_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string provinceCode)
    {
        var k = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_Province_Delete_InvalidProvinceCode", "ProvinceCode không được rỗng.");
        var e = await db.ZTempMstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy '{k}'.", 404);
        db.ZTempMstProvinces.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(ZTempMstProvinceFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.ProvinceName).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("ZTemp_MstProvince", ["Mã tỉnh", "Khu vực", "Tên tỉnh", "Hoạt động"], rows, x => [x.ProvinceCode, x.AreaCode, x.ProvinceName, x.FlagActive]);
    }
}

// 27. OrdSalesOrder.UpdateStatusHQ (FlagPmtDelayDone batch update trên Car_Car — Order.cs:4031-4295)
public class OrdSalesOrderUpdateStatusHqItem
{
    public string CarId { get; set; } = "";
    public string FlagPmtDelayDone { get; set; } = "";
}
public class OrdSalesOrderUpdateStatusHqReq
{
    public List<OrdSalesOrderUpdateStatusHqItem> Items { get; set; } = [];
    public string? CarId { get; set; }
    public string? FlagPmtDelayDone { get; set; }
    public string? UserBUPattern { get; set; }
}
public class OrdSalesOrderUpdateStatusHqResult
{
    public int UpdatedCount { get; set; }
    public List<OrdSalesOrderUpdateStatusHqItem> UpdatedCars { get; set; } = [];
}
public interface IOrdSalesOrderStatusHqService
{
    Task<OrdSalesOrderUpdateStatusHqResult> UpdateStatusHQAsync(OrdSalesOrderUpdateStatusHqReq req, string actor);
}
public class OrdSalesOrderStatusHqService(AppDbContext db) : IOrdSalesOrderStatusHqService
{
    public async Task<OrdSalesOrderUpdateStatusHqResult> UpdateStatusHQAsync(OrdSalesOrderUpdateStatusHqReq req, string actor)
    {
        var rawItems = req.Items.Count > 0
            ? req.Items
            : (!string.IsNullOrWhiteSpace(req.CarId) || !string.IsNullOrWhiteSpace(req.FlagPmtDelayDone)
                ? [new OrdSalesOrderUpdateStatusHqItem { CarId = req.CarId ?? "", FlagPmtDelayDone = req.FlagPmtDelayDone ?? "" }]
                : []);
        if (rawItems.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_Input_CarTblNotFound", "Danh sách Car_Car cập nhật không được rỗng.");

        var normalized = new List<OrdSalesOrderUpdateStatusHqItem>(rawItems.Count);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in rawItems)
        {
            var carId = item.CarId?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_InvalidCarId", "CarId không được rỗng.");
            var flag = item.FlagPmtDelayDone?.Trim() ?? "";
            if (flag != "1" && flag != "0")
                throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_InvalidFlagPmtDelayDone", $"FlagPmtDelayDone '{flag}' phải là '1' hoặc '0'.");
            if (!seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_UpdateStatus_DuplicateCarId", $"Trùng CarId '{carId}' trong batch.");
            normalized.Add(new OrdSalesOrderUpdateStatusHqItem { CarId = carId, FlagPmtDelayDone = flag });
        }

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var hasDealers = await db.MstDealers.AsNoTracking().AnyAsync();
            var sysUser = string.IsNullOrWhiteSpace(actor)
                ? null
                : await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(x => x.UserCode == actor);
            string? effectiveBuPattern = !string.IsNullOrWhiteSpace(req.UserBUPattern) ? req.UserBUPattern.Trim() : null;
            if (effectiveBuPattern == null && sysUser != null && sysUser.FlagSysAdmin != "1" && !string.IsNullOrWhiteSpace(sysUser.DealerCode))
            {
                var actorDealer = await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == sysUser.DealerCode);
                effectiveBuPattern = actorDealer?.BUPattern ?? sysUser.DealerCode;
            }

            var updated = new List<OrdSalesOrderUpdateStatusHqItem>(normalized.Count);
            var now = DateTime.UtcNow;
            foreach (var item in normalized)
            {
                var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == item.CarId)
                    ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe '{item.CarId}'.", 404);
                if (car.FlagActive != "1")
                    throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", $"Xe '{item.CarId}' không ở trạng thái hoạt động.");

                if (hasDealers)
                {
                    var dealer = await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == car.DealerCode)
                        ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_MstDealerNotFound", $"Không tìm thấy đại lý '{car.DealerCode}'.", 404);
                    if (dealer.FlagActive != "1")
                        throw new CarDomainException("ErridNDMSSales.CommonAppData_MstDealerInvalidFlagActive", $"Đại lý '{car.DealerCode}' không ở trạng thái hoạt động.");
                    if (!string.IsNullOrWhiteSpace(effectiveBuPattern) && effectiveBuPattern != "%" && effectiveBuPattern != "*")
                    {
                        var prefix = effectiveBuPattern.EndsWith('%') ? effectiveBuPattern[..^1] : effectiveBuPattern;
                        var buCode = dealer.BUCode ?? "";
                        var matched = buCode.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(dealer.BUPattern, effectiveBuPattern, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(dealer.DealerCode, effectiveBuPattern, StringComparison.OrdinalIgnoreCase);
                        if (!matched)
                            throw new CarDomainException("ErridNDMSSales.CommonAppData_MstDealerCannotAccessData", $"Không có quyền truy cập dữ liệu đại lý '{car.DealerCode}'.", 403);
                    }
                }

                car.FlagPmtDelayDone = item.FlagPmtDelayDone;
                car.LogLUDateTime = now;
                car.LogLUBy = actor;
                updated.Add(item);
            }

            await db.SaveChangesAsync();
            return new OrdSalesOrderUpdateStatusHqResult { UpdatedCount = updated.Count, UpdatedCars = updated };
        });
    }
}

// 28. MstLoaiThung (Mst_LoaiThung — MstLoaiThungController .cs)
public class MstLoaiThungFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstLoaiThungCreateReq { public string LoaiThung { get; set; } = ""; public string TenLoaiThung { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstLoaiThungUpdateReq { public string? TenLoaiThung { get; set; } public string? FlagActive { get; set; } }
public interface IMstLoaiThungService
{
    Task<PagedResult<MstLoaiThung>> SearchAsync(MstLoaiThungFilter f);
    Task<List<MstLoaiThung>> GetAllActiveAsync();
    Task<MstLoaiThung?> GetByCodeAsync(string loaiThung);
    Task<MstLoaiThung?> GetByIdAsync(int id);
    Task<MstLoaiThung> CreateAsync(MstLoaiThungCreateReq req, string user);
    Task<MstLoaiThung> UpdateAsync(string loaiThung, MstLoaiThungUpdateReq req, string user);
    Task DeleteAsync(string loaiThung);
    Task<byte[]> ExportAsync(MstLoaiThungFilter f);
}
public class MstLoaiThungService(AppDbContext db) : IMstLoaiThungService
{
    private IQueryable<MstLoaiThung> BuildQuery(MstLoaiThungFilter f)
    {
        var q = db.MstLoaiThungs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.LoaiThung, pat, "\\") || EF.Functions.Like(x.TenLoaiThung, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        return q;
    }
    public async Task<PagedResult<MstLoaiThung>> SearchAsync(MstLoaiThungFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.LoaiThung).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstLoaiThung>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstLoaiThung>> GetAllActiveAsync()
        => await db.MstLoaiThungs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.LoaiThung).ToListAsync();
    public async Task<MstLoaiThung?> GetByCodeAsync(string loaiThung)
    {
        var k = Wave17Guard.RequireKey(loaiThung, "ErrHTC.Mst_LoaiThung_Get_HQ", "LoaiThung không được rỗng.");
        return await db.MstLoaiThungs.AsNoTracking().FirstOrDefaultAsync(x => x.LoaiThung == k);
    }
    public async Task<MstLoaiThung?> GetByIdAsync(int id) => await db.MstLoaiThungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstLoaiThung> CreateAsync(MstLoaiThungCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.LoaiThung, "ErrHTC.Mst_LoaiThung_Get_HQ", "LoaiThung không được rỗng.");
        var name = Wave17Guard.RequireKey(req.TenLoaiThung, "ErrHTC.Mst_LoaiThung_Get_HQ", "TenLoaiThung không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_LoaiThung_Get_HQ", "FlagActive");
        if (await db.MstLoaiThungs.AsNoTracking().AnyAsync(x => x.LoaiThung == k))
            throw new CarDomainException("ErrHTC.CommonAppData_LoaiThungFound", $"Loại thùng '{k}' đã tồn tại.", 409);
        var e = new MstLoaiThung { LoaiThung = k, TenLoaiThung = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstLoaiThungs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstLoaiThung> UpdateAsync(string loaiThung, MstLoaiThungUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(loaiThung, "ErrHTC.Mst_LoaiThung_Get_HQ", "LoaiThung không được rỗng.");
        var e = await db.MstLoaiThungs.FirstOrDefaultAsync(x => x.LoaiThung == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_LoaiThungNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.TenLoaiThung is not null) e.TenLoaiThung = Wave17Guard.RequireKey(req.TenLoaiThung, "ErrHTC.Mst_LoaiThung_Get_HQ", "TenLoaiThung không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_LoaiThung_Get_HQ", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string loaiThung)
    {
        var k = Wave17Guard.RequireKey(loaiThung, "ErrHTC.Mst_LoaiThung_Get_HQ", "LoaiThung không được rỗng.");
        var e = await db.MstLoaiThungs.FirstOrDefaultAsync(x => x.LoaiThung == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_LoaiThungNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstLoaiThungs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstLoaiThungFilter f)
    {
        var rows = await BuildQuery(f).OrderBy(x => x.LoaiThung).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("Mst_LoaiThung", ["Mã loại thùng", "Tên loại thùng", "Hoạt động"], rows, x => [x.LoaiThung, x.TenLoaiThung, x.FlagActive]);
    }
}
