using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// =====================================================================
// Wave 18 Turbo-A: 27 dịch vụ danh mục Mst* (100% Error code verbatim, LIKE "\\", partial PUT anti-wipe)
// =====================================================================

// 1. MstMapVINSupplyDistributionSum
public class MstMapVINSupplyDistributionSumFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstMapVINSupplyDistributionSumCreateReq { public string SPDBSCode { get; set; } = ""; public string SPDBSName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstMapVINSupplyDistributionSumUpdateReq { public string? SPDBSName { get; set; } public string? FlagActive { get; set; } }
public interface IMstMapVINSupplyDistributionSumService
{
    Task<PagedResult<MstMapVINSupplyDistributionSum>> SearchAsync(MstMapVINSupplyDistributionSumFilter f);
    Task<List<MstMapVINSupplyDistributionSum>> GetAllActiveAsync();
    Task<MstMapVINSupplyDistributionSum?> GetByCodeAsync(string code);
    Task<MstMapVINSupplyDistributionSum?> GetByIdAsync(int id);
    Task<MstMapVINSupplyDistributionSum> CreateAsync(MstMapVINSupplyDistributionSumCreateReq req, string user);
    Task<MstMapVINSupplyDistributionSum> UpdateAsync(string code, MstMapVINSupplyDistributionSumUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstMapVINSupplyDistributionSumFilter f);
}
public class MstMapVINSupplyDistributionSumService(AppDbContext db) : IMstMapVINSupplyDistributionSumService
{
    public async Task<PagedResult<MstMapVINSupplyDistributionSum>> SearchAsync(MstMapVINSupplyDistributionSumFilter f)
    {
        var q = db.MstMapVINSupplyDistributionSums.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SPDBSCode, pat, "\\") || EF.Functions.Like(x.SPDBSName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SPDBSCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstMapVINSupplyDistributionSum>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstMapVINSupplyDistributionSum>> GetAllActiveAsync()
        => await db.MstMapVINSupplyDistributionSums.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.SPDBSCode).ToListAsync();
    public async Task<MstMapVINSupplyDistributionSum?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_Get", "SPDBSCode không được rỗng.");
        return await db.MstMapVINSupplyDistributionSums.AsNoTracking().FirstOrDefaultAsync(x => x.SPDBSCode == k);
    }
    public async Task<MstMapVINSupplyDistributionSum?> GetByIdAsync(int id) => await db.MstMapVINSupplyDistributionSums.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstMapVINSupplyDistributionSum> CreateAsync(MstMapVINSupplyDistributionSumCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SPDBSCode, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_Update_InvalidSPDBSCode", "SPDBSCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.SPDBSName, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_Update_InvalidInput", "SPDBSName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstMapVINSupplyDistributionSums.AsNoTracking().AnyAsync(x => x.SPDBSCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_MapVINSupplyDistributionSum_CheckDB_Exist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstMapVINSupplyDistributionSum { SPDBSCode = k, SPDBSName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstMapVINSupplyDistributionSums.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstMapVINSupplyDistributionSum> UpdateAsync(string code, MstMapVINSupplyDistributionSumUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_Update_InvalidSPDBSCode", "SPDBSCode không được rỗng.");
        var e = await db.MstMapVINSupplyDistributionSums.FirstOrDefaultAsync(x => x.SPDBSCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MapVINSupplyDistributionSum_CheckDB_NotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SPDBSName is not null) e.SPDBSName = Wave17Guard.RequireKey(req.SPDBSName, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_Update_InvalidInput", "SPDBSName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_MapVINSupplyDistributionSum_Update_InvalidSPDBSCode", "SPDBSCode không được rỗng.");
        var e = await db.MstMapVINSupplyDistributionSums.FirstOrDefaultAsync(x => x.SPDBSCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MapVINSupplyDistributionSum_CheckDB_NotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstMapVINSupplyDistributionSums.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstMapVINSupplyDistributionSumFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_MapVINSupplyDistributionSum", ["Mã TH", "Tên", "Hoạt động"], res.Items, x => [x.SPDBSCode, x.SPDBSName, x.FlagActive]);
    }
}

// 2. MstMarriage
public class MstMarriageFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstMarriageCreateReq { public string MarriageCode { get; set; } = ""; public string Description { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstMarriageUpdateReq { public string? Description { get; set; } public string? FlagActive { get; set; } }
public interface IMstMarriageService
{
    Task<PagedResult<MstMarriage>> SearchAsync(MstMarriageFilter f);
    Task<List<MstMarriage>> GetAllActiveAsync();
    Task<MstMarriage?> GetByCodeAsync(string code);
    Task<MstMarriage?> GetByIdAsync(int id);
    Task<MstMarriage> CreateAsync(MstMarriageCreateReq req, string user);
    Task<MstMarriage> UpdateAsync(string code, MstMarriageUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstMarriageFilter f);
}
public class MstMarriageService(AppDbContext db) : IMstMarriageService
{
    public async Task<PagedResult<MstMarriage>> SearchAsync(MstMarriageFilter f)
    {
        var q = db.MstMarriages.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.MarriageCode, pat, "\\") || EF.Functions.Like(x.Description, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.MarriageCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstMarriage>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstMarriage>> GetAllActiveAsync()
        => await db.MstMarriages.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.MarriageCode).ToListAsync();
    public async Task<MstMarriage?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Marriage_Get", "MarriageCode không được rỗng.");
        return await db.MstMarriages.AsNoTracking().FirstOrDefaultAsync(x => x.MarriageCode == k);
    }
    public async Task<MstMarriage?> GetByIdAsync(int id) => await db.MstMarriages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstMarriage> CreateAsync(MstMarriageCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.MarriageCode, "ErridNDMSSales.Mst_Marriage_Get", "MarriageCode không được rỗng.");
        var desc = Wave17Guard.RequireKey(req.Description, "ErridNDMSSales.Mst_Marriage_Get", "Description không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Marriage_Get", "FlagActive");
        if (await db.MstMarriages.AsNoTracking().AnyAsync(x => x.MarriageCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Marriage_Get", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstMarriage { MarriageCode = k, Description = desc, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstMarriages.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstMarriage> UpdateAsync(string code, MstMarriageUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Marriage_Get", "MarriageCode không được rỗng.");
        var e = await db.MstMarriages.FirstOrDefaultAsync(x => x.MarriageCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Marriage_Get", $"Không tìm thấy '{k}'.", 404);
        if (req.Description is not null) e.Description = Wave17Guard.RequireKey(req.Description, "ErridNDMSSales.Mst_Marriage_Get", "Description không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Marriage_Get", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Marriage_Get", "MarriageCode không được rỗng.");
        var e = await db.MstMarriages.FirstOrDefaultAsync(x => x.MarriageCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Marriage_Get", $"Không tìm thấy '{k}'.", 404);
        db.MstMarriages.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstMarriageFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Marriage", ["Mã", "Mô tả", "Hoạt động"], res.Items, x => [x.MarriageCode, x.Description, x.FlagActive]);
    }
}

// 3. MstMinInventory
public class MstMinInventoryFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstMinInventoryCreateReq { public string ModelCode { get; set; } = ""; public string? ModelName { get; set; } public string SpecCode { get; set; } = ""; public string? SpecDescription { get; set; } public decimal QtyInv { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstMinInventoryUpdateReq { public string? ModelName { get; set; } public string? SpecDescription { get; set; } public decimal? QtyInv { get; set; } public string? FlagActive { get; set; } }
public interface IMstMinInventoryService
{
    Task<PagedResult<MstMinInventory>> SearchAsync(MstMinInventoryFilter f);
    Task<List<MstMinInventory>> GetAllActiveAsync();
    Task<MstMinInventory?> GetByCodeAsync(string modelCode, string specCode);
    Task<MstMinInventory?> GetByIdAsync(int id);
    Task<MstMinInventory> CreateAsync(MstMinInventoryCreateReq req, string user);
    Task<MstMinInventory> UpdateAsync(string modelCode, string specCode, MstMinInventoryUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string specCode);
    Task<byte[]> ExportAsync(MstMinInventoryFilter f);
}
public class MstMinInventoryService(AppDbContext db) : IMstMinInventoryService
{
    public async Task<PagedResult<MstMinInventory>> SearchAsync(MstMinInventoryFilter f)
    {
        var q = db.MstMinInventories.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || EF.Functions.Like(x.SpecCode, pat, "\\") || (x.ModelName != null && EF.Functions.Like(x.ModelName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstMinInventory>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstMinInventory>> GetAllActiveAsync()
        => await db.MstMinInventories.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).ToListAsync();
    public async Task<MstMinInventory?> GetByCodeAsync(string modelCode, string specCode)
    {
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_MinInventory_GetByCode_Input_KeyIsEmpty", "ModelCode không được rỗng.");
        var s = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_MinInventory_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        return await db.MstMinInventories.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s);
    }
    public async Task<MstMinInventory?> GetByIdAsync(int id) => await db.MstMinInventories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstMinInventory> CreateAsync(MstMinInventoryCreateReq req, string user)
    {
        var m = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_MinInventory_Create_InvalidModelCode", "ModelCode không được rỗng.");
        var s = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_MinInventory_Create_InvalidSpecCode", "SpecCode không được rỗng.");
        if (req.QtyInv < 0) throw new CarDomainException("ErridNDMSSales.Mst_MinInventory_Create_InvalidQtyInv", "QtyInv không được âm.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_MinInventory_Create_InvalidInput", "FlagActive");
        if (await db.MstMinInventories.AsNoTracking().AnyAsync(x => x.ModelCode == m && x.SpecCode == s))
            throw new CarDomainException("ErridNDMSSales.Mst_MinInventory_CheckDB_MinInventoryExist", $"'{m}/{s}' đã tồn tại.", 409);
        var e = new MstMinInventory
        {
            ModelCode = m, ModelName = req.ModelName?.Trim(), SpecCode = s, SpecDescription = req.SpecDescription?.Trim(),
            QtyInv = req.QtyInv, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstMinInventories.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstMinInventory> UpdateAsync(string modelCode, string specCode, MstMinInventoryUpdateReq req, string user)
    {
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_MinInventory_Update_InvalidInput", "ModelCode không được rỗng.");
        var s = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_MinInventory_Update_InvalidInput", "SpecCode không được rỗng.");
        var e = await db.MstMinInventories.FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MinInventory_CheckDB_MinInventoryNotFound", $"Không tìm thấy '{m}/{s}'.", 404);
        if (req.ModelName is not null) e.ModelName = req.ModelName.Trim();
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.QtyInv.HasValue)
        {
            if (req.QtyInv.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_MinInventory_Update_InvalidQtyInv", "QtyInv không được âm.");
            e.QtyInv = req.QtyInv.Value;
        }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_MinInventory_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string modelCode, string specCode)
    {
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_MinInventory_Delete_InvalidInput", "ModelCode không được rỗng.");
        var s = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_MinInventory_Delete_InvalidInput", "SpecCode không được rỗng.");
        var e = await db.MstMinInventories.FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MinInventory_CheckDB_MinInventoryNotFound", $"Không tìm thấy '{m}/{s}'.", 404);
        db.MstMinInventories.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstMinInventoryFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_MinInventory", ["Model", "Tên Model", "Spec", "Đặc tả", "SL Tồn tối thiểu", "Hoạt động"], res.Items, x => [x.ModelCode, x.ModelName, x.SpecCode, x.SpecDescription, x.QtyInv, x.FlagActive]);
    }
}

// 4. MstMngRateTonKhoBanHang
public class MstMngRateTonKhoBanHangFilter { public string? KeyWord { get; set; } public string? DealerCode { get; set; } public string? ModelCode { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstMngRateTonKhoBanHangCreateReq { public string DealerCode { get; set; } = ""; public string ModelCode { get; set; } = ""; public decimal NguongBH { get; set; } public string? Remark { get; set; } public string? md_DealerName { get; set; } public string? mcm_ModelName { get; set; } }
public class MstMngRateTonKhoBanHangUpdateReq { public decimal? NguongBH { get; set; } public string? Remark { get; set; } public string? md_DealerName { get; set; } public string? mcm_ModelName { get; set; } }
public interface IMstMngRateTonKhoBanHangService
{
    Task<PagedResult<MstMngRateTonKhoBanHang>> SearchAsync(MstMngRateTonKhoBanHangFilter f);
    Task<List<MstMngRateTonKhoBanHang>> GetAllActiveAsync();
    Task<MstMngRateTonKhoBanHang?> GetByCodeAsync(string dealerCode, string modelCode);
    Task<MstMngRateTonKhoBanHang?> GetByIdAsync(int id);
    Task<MstMngRateTonKhoBanHang> CreateAsync(MstMngRateTonKhoBanHangCreateReq req, string user);
    Task<MstMngRateTonKhoBanHang> UpdateAsync(string dealerCode, string modelCode, MstMngRateTonKhoBanHangUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string modelCode);
    Task<byte[]> ExportAsync(MstMngRateTonKhoBanHangFilter f);
}
public class MstMngRateTonKhoBanHangService(AppDbContext db) : IMstMngRateTonKhoBanHangService
{
    public async Task<PagedResult<MstMngRateTonKhoBanHang>> SearchAsync(MstMngRateTonKhoBanHangFilter f)
    {
        var q = db.MstMngRateTonKhoBanHangs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.ModelCode, pat, "\\") || (x.md_DealerName != null && EF.Functions.Like(x.md_DealerName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) q = q.Where(x => x.ModelCode == f.ModelCode.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstMngRateTonKhoBanHang>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstMngRateTonKhoBanHang>> GetAllActiveAsync()
        => await db.MstMngRateTonKhoBanHangs.AsNoTracking().OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).ToListAsync();
    public async Task<MstMngRateTonKhoBanHang?> GetByCodeAsync(string dealerCode, string modelCode)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_GetByKey_Input_DealerCodeIsEmpty", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_GetByKey_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        return await db.MstMngRateTonKhoBanHangs.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
    }
    public async Task<MstMngRateTonKhoBanHang?> GetByIdAsync(int id) => await db.MstMngRateTonKhoBanHangs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstMngRateTonKhoBanHang> CreateAsync(MstMngRateTonKhoBanHangCreateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_Create_Input_DealerCodeIsEmpty", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_Create_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        if (req.NguongBH < 0) throw new CarDomainException("ErridNDMSSales.Mst_MngRateTonKhoBanHang_Create_Input_NguongBHLessThanZero", "NguongBH không được nhỏ hơn 0.");
        if (await db.MstMngRateTonKhoBanHangs.AsNoTracking().AnyAsync(x => x.DealerCode == d && x.ModelCode == m))
            throw new CarDomainException("ErridNDMSSales.Mst_MngRateTonKhoBanHang_CheckDB_DealerCodeExist", $"'{d}/{m}' đã tồn tại.", 409);
        var e = new MstMngRateTonKhoBanHang
        {
            DealerCode = d, ModelCode = m, NguongBH = req.NguongBH, Remark = req.Remark?.Trim(),
            md_DealerName = req.md_DealerName?.Trim(), mcm_ModelName = req.mcm_ModelName?.Trim(),
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstMngRateTonKhoBanHangs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstMngRateTonKhoBanHang> UpdateAsync(string dealerCode, string modelCode, MstMngRateTonKhoBanHangUpdateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_Update_Input_DealerCodeIsEmpty", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_Update_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        var e = await db.MstMngRateTonKhoBanHangs.FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MngRateTonKhoBanHang_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{d}/{m}'.", 404);
        if (req.NguongBH.HasValue)
        {
            if (req.NguongBH.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_MngRateTonKhoBanHang_Update_Input_NguongBHLessThanZero", "NguongBH không được nhỏ hơn 0.");
            e.NguongBH = req.NguongBH.Value;
        }
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.md_DealerName is not null) e.md_DealerName = req.md_DealerName.Trim();
        if (req.mcm_ModelName is not null) e.mcm_ModelName = req.mcm_ModelName.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string dealerCode, string modelCode)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_Delete_Input_DealerCodeIsEmpty", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_MngRateTonKhoBanHang_Delete_Input_ModelCodeIsEmpty", "ModelCode không được rỗng.");
        var e = await db.MstMngRateTonKhoBanHangs.FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MngRateTonKhoBanHang_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{d}/{m}'.", 404);
        db.MstMngRateTonKhoBanHangs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstMngRateTonKhoBanHangFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_MngRateTonKhoBanHang", ["Mã ĐL", "Tên ĐL", "Model", "Tên Model", "Ngưỡng BH", "Ghi chú"], res.Items, x => [x.DealerCode, x.md_DealerName, x.ModelCode, x.mcm_ModelName, x.NguongBH, x.Remark]);
    }
}

// 5. MstOrgCKS
public class MstOrgCKSFilter { public string? KeyWord { get; set; } public string? DealerCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstOrgCKSCreateReq { public string DealerCode { get; set; } = ""; public string OrgCKSNumber { get; set; } = ""; public string? OrgCKSOrg { get; set; } public string? EffDTimeStart { get; set; } public string? EffDTimeEnd { get; set; } public string? Subject { get; set; } public string? MST { get; set; } public string? NNTFullName { get; set; } public string? FlagActive { get; set; } = "0"; }
public class MstOrgCKSUpdateReq { public string? OrgCKSOrg { get; set; } public string? EffDTimeStart { get; set; } public string? EffDTimeEnd { get; set; } public string? Subject { get; set; } public string? MST { get; set; } public string? NNTFullName { get; set; } public string? FlagActive { get; set; } }
public interface IMstOrgCKSService
{
    Task<PagedResult<MstOrgCKS>> SearchAsync(MstOrgCKSFilter f);
    Task<MstOrgCKS?> GetByCodeAsync(string dealerCode, string orgCKSNumber);
    Task<MstOrgCKS?> GetByIdAsync(int id);
    Task<MstOrgCKS> CreateAsync(MstOrgCKSCreateReq req, string user);
    Task<MstOrgCKS> UpdateAsync(string dealerCode, string orgCKSNumber, MstOrgCKSUpdateReq req, string user);
    Task<MstOrgCKS> ApproveAsync(string dealerCode, string orgCKSNumber, string user);
    Task<MstOrgCKS> CancelAsync(string dealerCode, string orgCKSNumber, string user);
    Task DeleteAsync(string dealerCode, string orgCKSNumber);
    Task<byte[]> ExportAsync(MstOrgCKSFilter f);
}
public class MstOrgCKSService(AppDbContext db) : IMstOrgCKSService
{
    public async Task<PagedResult<MstOrgCKS>> SearchAsync(MstOrgCKSFilter f)
    {
        var q = db.MstOrgCKSs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.OrgCKSNumber, pat, "\\") || (x.MST != null && EF.Functions.Like(x.MST, pat, "\\")) || (x.NNTFullName != null && EF.Functions.Like(x.NNTFullName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.OrgCKSNumber).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstOrgCKS>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstOrgCKS?> GetByCodeAsync(string dealerCode, string orgCKSNumber)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstOrgCKSGetByOrgCKSNumber_InvalidDealerCode", "DealerCode không được rỗng.");
        var n = Wave17Guard.RequireKey(orgCKSNumber, "ErridNDMSSales.MstOrgCKSGetByOrgCKSNumber_InvalidOrgCKSNumber", "OrgCKSNumber không được rỗng.");
        return await db.MstOrgCKSs.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == d && x.OrgCKSNumber == n);
    }
    public async Task<MstOrgCKS?> GetByIdAsync(int id) => await db.MstOrgCKSs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstOrgCKS> CreateAsync(MstOrgCKSCreateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.MstOrgCKSCreate_InvalidDealerCode", "DealerCode không được rỗng.");
        var n = Wave17Guard.RequireKey(req.OrgCKSNumber, "ErridNDMSSales.MstOrgCKSCreate_InvalidOrgCKSNumber", "OrgCKSNumber không được rỗng.");
        if (Regex.IsMatch(n, @"[^a-zA-Z0-9-]"))
            throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CreateX_InvalidOrgCKSNumber", "OrgCKSNumber chỉ được chứa ký tự chữ, số và dấu '-'.");
        var org = Wave17Guard.RequireKey(req.OrgCKSOrg, "ErridNDMSSales.MstOrgCKSCreate_InvalidOrgCKSOrg", "OrgCKSOrg không được rỗng.");
        var effStart = Wave17Guard.RequireKey(req.EffDTimeStart, "ErridNDMSSales.MstOrgCKSCreate_InvalidEffDTimeStart", "EffDTimeStart không được rỗng.");
        var effEnd = Wave17Guard.RequireKey(req.EffDTimeEnd, "ErridNDMSSales.MstOrgCKSCreate_InvalidEffDTimeEnd", "EffDTimeEnd không được rỗng.");
        var subj = Wave17Guard.RequireKey(req.Subject, "ErridNDMSSales.MstOrgCKSCreate_InvalidSubject", "Subject không được rỗng.");
        if (DateTime.TryParse(effStart, CultureInfo.InvariantCulture, DateTimeStyles.None, out var sDt)
            && DateTime.TryParse(effEnd, CultureInfo.InvariantCulture, DateTimeStyles.None, out var eDt)
            && sDt >= eDt)
            throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CreateX_EffDTimeStartMustLessThanEffDTimeEnd", "EffDTimeStart phải nhỏ hơn EffDTimeEnd.");
        if (await db.MstOrgCKSs.AsNoTracking().AnyAsync(x => x.DealerCode == d && x.OrgCKSNumber == n))
            throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_OrgCKSNumberExist", $"CTS '{d}/{n}' đã tồn tại.", 409);
        var e = new MstOrgCKS
        {
            DealerCode = d, OrgCKSNumber = n, OrgCKSOrg = org,
            EffDTimeStart = effStart, EffDTimeEnd = effEnd,
            Subject = subj, MST = req.MST?.Trim(), NNTFullName = req.NNTFullName?.Trim(),
            FlagActive = "0", LogLUDTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstOrgCKSs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstOrgCKS> UpdateAsync(string dealerCode, string orgCKSNumber, MstOrgCKSUpdateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstOrgCKSUpdate_InvalidDealerCode", "DealerCode không được rỗng.");
        var n = Wave17Guard.RequireKey(orgCKSNumber, "ErridNDMSSales.MstOrgCKSUpdate_InvalidOrgCKSNumber", "OrgCKSNumber không được rỗng.");
        if (Regex.IsMatch(n, @"[^a-zA-Z0-9-]"))
            throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_UpdateX_InvalidOrgCKSNumber", "OrgCKSNumber chỉ được chứa ký tự chữ, số và dấu '-'.");
        var e = await db.MstOrgCKSs.FirstOrDefaultAsync(x => x.DealerCode == d && x.OrgCKSNumber == n);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_OrgCKSNumberNotFound", $"Không tìm thấy '{d}/{n}'.", 404);
        if (e.FlagActive != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_FlagActiveNotMatched", "Chỉ được cập nhật chữ ký số đang ở trạng thái Chờ duyệt (0).");
        if (req.OrgCKSOrg is not null) e.OrgCKSOrg = Wave17Guard.RequireKey(req.OrgCKSOrg, "ErridNDMSSales.MstOrgCKSUpdate_InvalidOrgCKSOrg", "OrgCKSOrg không được rỗng.");
        if (req.EffDTimeStart is not null) e.EffDTimeStart = Wave17Guard.RequireKey(req.EffDTimeStart, "ErridNDMSSales.MstOrgCKSUpdate_InvalidEffDTimeStart", "EffDTimeStart không được rỗng.");
        if (req.EffDTimeEnd is not null) e.EffDTimeEnd = Wave17Guard.RequireKey(req.EffDTimeEnd, "ErridNDMSSales.MstOrgCKSUpdate_InvalidEffDTimeEnd", "EffDTimeEnd không được rỗng.");
        if (!string.IsNullOrWhiteSpace(e.EffDTimeStart) && !string.IsNullOrWhiteSpace(e.EffDTimeEnd)
            && DateTime.TryParse(e.EffDTimeStart, CultureInfo.InvariantCulture, DateTimeStyles.None, out var sDt)
            && DateTime.TryParse(e.EffDTimeEnd, CultureInfo.InvariantCulture, DateTimeStyles.None, out var eDt)
            && sDt >= eDt)
            throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_UpdateX_EffDTimeStartMustLessThanEffDTimeEnd", "EffDTimeStart phải nhỏ hơn EffDTimeEnd.");
        if (req.Subject is not null) e.Subject = Wave17Guard.RequireKey(req.Subject, "ErridNDMSSales.MstOrgCKSUpdate_InvalidSubject", "Subject không được rỗng.");
        if (req.MST is not null) e.MST = Wave17Guard.RequireKey(req.MST, "ErridNDMSSales.MstOrgCKSUpdate_InvalidMST", "MST không được rỗng.");
        if (req.NNTFullName is not null) e.NNTFullName = Wave17Guard.RequireKey(req.NNTFullName, "ErridNDMSSales.MstOrgCKSUpdate_InvalidNNTFullName", "NNTFullName không được rỗng.");
        // FlagActive chỉ chuyển qua ApproveAsync (0->1) / CancelAsync (1->0), không cho cập nhật trực tiếp trong UpdateAsync
        e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstOrgCKS> ApproveAsync(string dealerCode, string orgCKSNumber, string user)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstOrgCKSApprove_InvalidDealerCode", "DealerCode không được rỗng.");
        var n = Wave17Guard.RequireKey(orgCKSNumber, "ErridNDMSSales.MstOrgCKSApprove_InvalidOrgCKSNumber", "OrgCKSNumber không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstOrgCKSs.FirstOrDefaultAsync(x => x.DealerCode == d && x.OrgCKSNumber == n);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_OrgCKSNumberNotFound", $"Không tìm thấy '{d}/{n}'.", 404);
            if (e.FlagActive != "0")
                throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_FlagActiveNotMatched", "Chỉ được duyệt chữ ký số đang ở trạng thái 0.");
            e.FlagActive = "1"; e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstOrgCKS> CancelAsync(string dealerCode, string orgCKSNumber, string user)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstOrgCKSCancel_InvalidDealerCode", "DealerCode không được rỗng.");
        var n = Wave17Guard.RequireKey(orgCKSNumber, "ErridNDMSSales.MstOrgCKSCancel_InvalidOrgCKSNumber", "OrgCKSNumber không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstOrgCKSs.FirstOrDefaultAsync(x => x.DealerCode == d && x.OrgCKSNumber == n);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_OrgCKSNumberNotFound", $"Không tìm thấy '{d}/{n}'.", 404);
            if (e.FlagActive != "1")
                throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_FlagActiveNotMatched", "Chỉ được hủy chữ ký số đang hoạt động (1).");
            e.FlagActive = "0"; e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task DeleteAsync(string dealerCode, string orgCKSNumber)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.MstOrgCKSUpdate_InvalidDealerCode", "DealerCode không được rỗng.");
        var n = Wave17Guard.RequireKey(orgCKSNumber, "ErridNDMSSales.MstOrgCKSUpdate_InvalidOrgCKSNumber", "OrgCKSNumber không được rỗng.");
        var e = await db.MstOrgCKSs.FirstOrDefaultAsync(x => x.DealerCode == d && x.OrgCKSNumber == n);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_OrgCKS_CheckDB_OrgCKSNumberNotFound", $"Không tìm thấy '{d}/{n}'.", 404);
        db.MstOrgCKSs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstOrgCKSFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_OrgCKS", ["Mã ĐL", "Số CTS", "Tổ chức cấp", "MST", "Tên DN", "Hoạt động"], res.Items, x => [x.DealerCode, x.OrgCKSNumber, x.OrgCKSOrg, x.MST, x.NNTFullName, x.FlagActive]);
    }
}

// 6. MstParamPDI
public class MstParamPDIFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstParamPDICreateReq { public string ParamCode { get; set; } = ""; public string ParamValue { get; set; } = "0"; }
public class MstParamPDIUpdateReq { public string? ParamValue { get; set; } }
public interface IMstParamPDIService
{
    Task<PagedResult<MstParamPDI>> SearchAsync(MstParamPDIFilter f);
    Task<List<MstParamPDI>> GetAllActiveAsync();
    Task<MstParamPDI?> GetByCodeAsync(string code);
    Task<MstParamPDI?> GetByIdAsync(int id);
    Task<MstParamPDI> CreateAsync(MstParamPDICreateReq req, string user);
    Task<MstParamPDI> UpdateAsync(string code, MstParamPDIUpdateReq req, string user);
    Task<MstParamPDI> SaveParamValueAsync(string paramValue, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstParamPDIFilter f);
}
public class MstParamPDIService(AppDbContext db) : IMstParamPDIService
{
    public async Task<PagedResult<MstParamPDI>> SearchAsync(MstParamPDIFilter f)
    {
        var q = db.MstParamPDIs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ParamCode, pat, "\\") || EF.Functions.Like(x.ParamValue, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ParamCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstParamPDI>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstParamPDI>> GetAllActiveAsync() => await db.MstParamPDIs.AsNoTracking().OrderBy(x => x.ParamCode).ToListAsync();
    public async Task<MstParamPDI?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_ParamPDI_Get", "ParamCode không được rỗng.");
        return await db.MstParamPDIs.AsNoTracking().FirstOrDefaultAsync(x => x.ParamCode == k);
    }
    public async Task<MstParamPDI?> GetByIdAsync(int id) => await db.MstParamPDIs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstParamPDI> CreateAsync(MstParamPDICreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ParamCode, "ErrHTC.Mst_ParamPDI_Save", "ParamCode không được rỗng.");
        var val = (req.ParamValue ?? "").Trim();
        if (string.IsNullOrEmpty(val) || !int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            throw new CarDomainException("ErrHTC.MstParamPDI_Save_InvalidParamValue", "ParamValue phải là số nguyên.");
        if (await db.MstParamPDIs.AsNoTracking().AnyAsync(x => x.ParamCode == k))
            throw new CarDomainException("ErrHTC.Mst_ParamPDI_Save", $"ParamCode '{k}' đã tồn tại.", 409);
        var e = new MstParamPDI { ParamCode = k, ParamValue = val, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstParamPDIs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstParamPDI> UpdateAsync(string code, MstParamPDIUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_ParamPDI_Save", "ParamCode không được rỗng.");
        var e = await db.MstParamPDIs.FirstOrDefaultAsync(x => x.ParamCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_ParamPDI_ParamCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ParamValue is not null)
        {
            var val = req.ParamValue.Trim();
            if (string.IsNullOrEmpty(val) || !int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                throw new CarDomainException("ErrHTC.MstParamPDI_Save_InvalidParamValue", "ParamValue phải là số nguyên.");
            e.ParamValue = val;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstParamPDI> SaveParamValueAsync(string paramValue, string user)
    {
        var val = (paramValue ?? "").Trim();
        if (string.IsNullOrEmpty(val) || !int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            throw new CarDomainException("ErrHTC.MstParamPDI_Save_InvalidParamValue", "ParamValue phải là số nguyên.");
        var e = await db.MstParamPDIs.OrderBy(x => x.Id).FirstOrDefaultAsync();
        if (e == null) throw new CarDomainException("ErrHTC.Mst_ParamPDI_Save_TableDetailBeBlank", "Chưa có tham số PDI.", 404);
        e.ParamValue = val; e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_ParamPDI_Save", "ParamCode không được rỗng.");
        var e = await db.MstParamPDIs.FirstOrDefaultAsync(x => x.ParamCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_ParamPDI_ParamCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstParamPDIs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstParamPDIFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_ParamPDI", ["Mã tham số", "Giá trị"], res.Items, x => [x.ParamCode, x.ParamValue]);
    }
}

// 7. MstPart
public class MstPartFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPartCreateReq { public string PartCode { get; set; } = ""; public string PartName { get; set; } = ""; public string? PartNameFS { get; set; } public string? PartDesc { get; set; } public string? PartUnitCodeStd { get; set; } public string? PartUnitCodeDefault { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstPartUpdateReq { public string? PartName { get; set; } public string? PartNameFS { get; set; } public string? PartDesc { get; set; } public string? PartUnitCodeStd { get; set; } public string? PartUnitCodeDefault { get; set; } public string? FlagActive { get; set; } }
public interface IMstPartService
{
    Task<PagedResult<MstPart>> SearchAsync(MstPartFilter f);
    Task<List<MstPart>> GetAllActiveAsync();
    Task<MstPart?> GetByCodeAsync(string code);
    Task<MstPart?> GetByIdAsync(int id);
    Task<MstPart> CreateAsync(MstPartCreateReq req, string user);
    Task<MstPart> UpdateAsync(string code, MstPartUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstPartFilter f);
}
public class MstPartService(AppDbContext db) : IMstPartService
{
    public async Task<PagedResult<MstPart>> SearchAsync(MstPartFilter f)
    {
        var q = db.MstParts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PartCode, pat, "\\") || EF.Functions.Like(x.PartName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PartCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPart>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPart>> GetAllActiveAsync()
        => await db.MstParts.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.PartCode).ToListAsync();
    public async Task<MstPart?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Part_Get", "PartCode không được rỗng.");
        return await db.MstParts.AsNoTracking().FirstOrDefaultAsync(x => x.PartCode == k);
    }
    public async Task<MstPart?> GetByIdAsync(int id) => await db.MstParts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPart> CreateAsync(MstPartCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.PartCode, "ErridNDMSSales.Mst_Part_Create_InvalidPartCode", "PartCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.PartName, "ErridNDMSSales.Mst_Part_Create_InvalidPartName", "PartName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Part_Create_InvalidInput", "FlagActive");
        if (await db.MstParts.AsNoTracking().AnyAsync(x => x.PartCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Part_CheckDB_PartExist", $"Vật tư '{k}' đã tồn tại.", 409);
        var e = new MstPart
        {
            PartCode = k, PartName = name, PartNameFS = req.PartNameFS?.Trim() ?? name, PartDesc = req.PartDesc?.Trim(),
            PartUnitCodeStd = req.PartUnitCodeStd?.Trim(), PartUnitCodeDefault = req.PartUnitCodeDefault?.Trim(),
            FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstParts.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPart> UpdateAsync(string code, MstPartUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Part_Update_InvalidInput", "PartCode không được rỗng.");
        var e = await db.MstParts.FirstOrDefaultAsync(x => x.PartCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Part_CheckDB_PartNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.PartName is not null) e.PartName = Wave17Guard.RequireKey(req.PartName, "ErridNDMSSales.Mst_Part_Update_InvalidPartName", "PartName không được rỗng.");
        if (req.PartNameFS is not null) e.PartNameFS = req.PartNameFS.Trim();
        if (req.PartDesc is not null) e.PartDesc = req.PartDesc.Trim();
        if (req.PartUnitCodeStd is not null) e.PartUnitCodeStd = req.PartUnitCodeStd.Trim();
        if (req.PartUnitCodeDefault is not null) e.PartUnitCodeDefault = req.PartUnitCodeDefault.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Part_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Part_Delete_InvalidInput", "PartCode không được rỗng.");
        var e = await db.MstParts.FirstOrDefaultAsync(x => x.PartCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Part_CheckDB_PartNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstParts.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPartFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Part", ["Mã VT", "Tên VT", "ĐVT chuẩn", "ĐVT mặc định", "Hoạt động"], res.Items, x => [x.PartCode, x.PartName, x.PartUnitCodeStd, x.PartUnitCodeDefault, x.FlagActive]);
    }
}

// 8. MstPaymentTerm (Header + Details + Dealers)
public class MstPaymentTermFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPaymentTermDetailInput { public string ModelCode { get; set; } = ""; public string SpecCode { get; set; } = ""; public string? FlagDepositPmt { get; set; } = "1"; public string? MCM_ModelName { get; set; } public string? MCS_SpecDescription { get; set; } }
public class MstPaymentTermDealerInput { public string DealerCode { get; set; } = ""; public string? MD_DealerName { get; set; } }
public class MstPaymentTermCreateReq
{
    public string PMTermNo { get; set; } = "";
    public string EffectiveDateFrom { get; set; } = "";
    public string EffectiveDateTo { get; set; } = "";
    public decimal DepositPercent { get; set; }
    public decimal GuaranteePercent { get; set; }
    public int GuaranteeDays { get; set; }
    public int DepositDutyEndDays { get; set; }
    public int GuaranteeEndDays { get; set; }
    public int DepositDealDateDays { get; set; }
    public decimal DutyCompletePercent { get; set; }
    public List<MstPaymentTermDetailInput>? Details { get; set; }
    public List<MstPaymentTermDealerInput>? Dealers { get; set; }
}
public class MstPaymentTermUpdateReq
{
    public string? EffectiveDateFrom { get; set; }
    public string? EffectiveDateTo { get; set; }
    public decimal? DepositPercent { get; set; }
    public decimal? GuaranteePercent { get; set; }
    public int? GuaranteeDays { get; set; }
    public int? DepositDutyEndDays { get; set; }
    public int? GuaranteeEndDays { get; set; }
    public int? DepositDealDateDays { get; set; }
    public decimal? DutyCompletePercent { get; set; }
    public List<MstPaymentTermDetailInput>? Details { get; set; }
    public List<MstPaymentTermDealerInput>? Dealers { get; set; }
}
public interface IMstPaymentTermService
{
    Task<PagedResult<MstPaymentTerm>> SearchAsync(MstPaymentTermFilter f);
    Task<string> GetSeqForPMTermNoAsync();
    Task<MstPaymentTerm?> GetByCodeAsync(string pmTermNo);
    Task<MstPaymentTerm?> GetByIdAsync(int id);
    Task<MstPaymentTerm> CreateAsync(MstPaymentTermCreateReq req, string user);
    Task<MstPaymentTerm> UpdateAsync(string pmTermNo, MstPaymentTermUpdateReq req, string user);
    Task DeleteAsync(string pmTermNo);
    Task<byte[]> ExportAsync(MstPaymentTermFilter f);
}
public class MstPaymentTermService(AppDbContext db) : IMstPaymentTermService
{
    public async Task<PagedResult<MstPaymentTerm>> SearchAsync(MstPaymentTermFilter f)
    {
        var q = db.MstPaymentTerms.AsNoTracking().Include(x => x.Details).Include(x => x.Dealers).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PMTermNo, pat, "\\") || EF.Functions.Like(x.EffectiveDateFrom, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.EffectiveDateFrom).ThenBy(x => x.PMTermNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPaymentTerm>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<string> GetSeqForPMTermNoAsync()
    {
        var count = await db.MstPaymentTerms.AsNoTracking().CountAsync() + 1;
        return $"PT-{DateTime.UtcNow:yyyyMMdd}-{count:D4}";
    }
    public async Task<MstPaymentTerm?> GetByCodeAsync(string pmTermNo)
    {
        var k = Wave17Guard.RequireKey(pmTermNo, "ErridNDMSSales.Mst_PaymentTerm_GetByPMTermNo_Input_KeyIsEmpty", "PMTermNo không được rỗng.");
        return await db.MstPaymentTerms.AsNoTracking().Include(x => x.Details).Include(x => x.Dealers).FirstOrDefaultAsync(x => x.PMTermNo == k);
    }
    public async Task<MstPaymentTerm?> GetByIdAsync(int id)
        => await db.MstPaymentTerms.AsNoTracking().Include(x => x.Details).Include(x => x.Dealers).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPaymentTerm> CreateAsync(MstPaymentTermCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.PMTermNo)
            ? throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_PMTermNoIsEmpty", "PMTermNo không được rỗng.")
            : req.PMTermNo.Trim();
        var df = Wave15Util.ParseDateReq(req.EffectiveDateFrom, "ErridNDMSSales.Mst_PaymentTerm_Create_EffectiveDateFromIsEmpty", "ErridNDMSSales.Mst_PaymentTerm_Create_EffectiveDateFromIsNotDate", "EffectiveDateFrom");
        var dt = Wave15Util.ParseDateReq(req.EffectiveDateTo, "ErridNDMSSales.Mst_PaymentTerm_Create_EffectiveDateToIsEmpty", "ErridNDMSSales.Mst_PaymentTerm_Create_EffectiveDateToIsNotDate", "EffectiveDateTo");
        if (df > dt) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_InvalidEffectiveDate", "EffectiveDateFrom phải <= EffectiveDateTo.");
        if (req.DepositPercent < 0 || req.DepositPercent > 100) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_InvalidDepositPercent", "DepositPercent phải từ 0..100.");
        if (req.GuaranteePercent < 0 || req.GuaranteePercent > 100) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_InvalidGuaranteePercent", "GuaranteePercent phải từ 0..100.");
        if (req.DutyCompletePercent < 0 || req.DutyCompletePercent > 100) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_InvalidDutyCompletePercent", "DutyCompletePercent phải từ 0..100.");
        if (req.GuaranteeDays < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_InvalidGuaranteeDays", "GuaranteeDays >= 0.");
        if (req.DepositDutyEndDays < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_DepositDutyEndDaysInvalid", "DepositDutyEndDays >= 0.");
        if (req.GuaranteeEndDays < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_GuaranteeEndDaysInvalid", "GuaranteeEndDays >= 0.");
        if (req.DepositDealDateDays < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_InvalidDepositDealDateDays", "DepositDealDateDays >= 0.");
        if (req.Details is null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_TableDtlBlank", "Danh sách chi tiết Model/Spec không được rỗng.");
        if (req.Dealers is null || req.Dealers.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Create_TableDealerBlank", "Danh sách đại lý áp dụng không được rỗng.");
        if (await db.MstPaymentTerms.AsNoTracking().AnyAsync(x => x.PMTermNo == no))
            throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_CheckDB_Exist", $"Điều khoản '{no}' đã tồn tại.", 409);

        var dfStr = df.ToString("yyyy-MM-dd");
        var dtStr = dt.ToString("yyyy-MM-dd");
        await CheckPaymentTermSpecOverlapAsync(null, dfStr, dtStr, req.Details.Select(d => d.SpecCode.Trim()), req.Dealers.Select(dl => dl.DealerCode.Trim()), "ErridNDMSSales.Mst_PaymentTerm_Create_SpecCodeExist");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = new MstPaymentTerm
            {
                PMTermNo = no,
                EffectiveDateFrom = dfStr,
                EffectiveDateTo = dtStr,
                DepositPercent = req.DepositPercent,
                GuaranteePercent = req.GuaranteePercent,
                GuaranteeDays = req.GuaranteeDays,
                DepositDutyEndDays = req.DepositDutyEndDays,
                GuaranteeEndDays = req.GuaranteeEndDays,
                DepositDealDateDays = req.DepositDealDateDays,
                DutyCompletePercent = req.DutyCompletePercent,
                LogLUDateTime = DateTime.UtcNow,
                LogLUBy = user
            };
            foreach (var d in req.Details)
            {
                var mc = Wave17Guard.RequireKey(d.ModelCode, "ErridNDMSSales.Mst_PaymentTerm_Create_DetailModelCodeEmpty", "ModelCode chi tiết không được rỗng.");
                var sc = Wave17Guard.RequireKey(d.SpecCode, "ErridNDMSSales.Mst_PaymentTerm_Create_DetailSpecCodeEmpty", "SpecCode chi tiết không được rỗng.");
                var fd = Wave17Guard.Flag01(d.FlagDepositPmt, "1", "ErridNDMSSales.Mst_PaymentTerm_Create_InvalidInput", "FlagDepositPmt");
                e.Details.Add(new MstPaymentTermDetail { PMTermNo = no, ModelCode = mc, SpecCode = sc, FlagDepositPmt = fd, MCM_ModelName = d.MCM_ModelName?.Trim(), MCS_SpecDescription = d.MCS_SpecDescription?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user });
            }
            foreach (var dl in req.Dealers)
            {
                var dc = Wave17Guard.RequireKey(dl.DealerCode, "ErridNDMSSales.Mst_PaymentTerm_Create_DealerDealerCodeEmpty", "DealerCode không được rỗng.");
                e.Dealers.Add(new MstPaymentTermDealer { PMTermNo = no, DealerCode = dc, MD_DealerName = dl.MD_DealerName?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user });
            }
            db.MstPaymentTerms.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    private async Task CheckPaymentTermSpecOverlapAsync(string? excludeTermNo, string dfStr, string dtStr, IEnumerable<string> specCodes, IEnumerable<string> dealerCodes, string errCode)
    {
        var specs = specCodes.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).ToList();
        var dealers = dealerCodes.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).ToList();
        if (specs.Count == 0 || dealers.Count == 0) return;
        var overlapping = await db.MstPaymentTerms.AsNoTracking()
            .Where(t => (excludeTermNo == null || t.PMTermNo != excludeTermNo)
                && string.Compare(t.EffectiveDateFrom, dtStr) <= 0
                && string.Compare(t.EffectiveDateTo, dfStr) >= 0)
            .Select(t => new { t.PMTermNo, Specs = t.Details.Select(d => d.SpecCode), Dealers = t.Dealers.Select(dl => dl.DealerCode) })
            .ToListAsync();
        foreach (var t in overlapping)
        {
            var dupSpec = t.Specs.FirstOrDefault(s => specs.Contains(s));
            var dupDealer = t.Dealers.FirstOrDefault(dl => dealers.Contains(dl));
            if (dupSpec != null && dupDealer != null)
                throw new CarDomainException(errCode, $"Spec '{dupSpec}' và Đại lý '{dupDealer}' đã có hiệu lực trùng với '{t.PMTermNo}'.", 409);
        }
    }
    public async Task<MstPaymentTerm> UpdateAsync(string pmTermNo, MstPaymentTermUpdateReq req, string user)
    {
        var no = Wave17Guard.RequireKey(pmTermNo, "ErridNDMSSales.Mst_PaymentTerm_Update_PMTermNoIsEmpty", "PMTermNo không được rỗng.");
        if (req.Details is not null && req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_TableDtlBlank", "Danh sách chi tiết Model/Spec không được rỗng.");
        if (req.Dealers is not null && req.Dealers.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_TableDealerBlank", "Danh sách đại lý áp dụng không được rỗng.");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstPaymentTerms.Include(x => x.Details).Include(x => x.Dealers).FirstOrDefaultAsync(x => x.PMTermNo == no);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_CheckDB_NotFound", $"Không tìm thấy '{no}'.", 404);
            if (req.EffectiveDateFrom is not null)
                e.EffectiveDateFrom = Wave15Util.ParseDateReq(req.EffectiveDateFrom, "ErridNDMSSales.Mst_PaymentTerm_Update_EffectiveDateFromIsEmpty", "ErridNDMSSales.Mst_PaymentTerm_Update_EffectiveDateFromIsNotDate", "EffectiveDateFrom").ToString("yyyy-MM-dd");
            if (req.EffectiveDateTo is not null)
                e.EffectiveDateTo = Wave15Util.ParseDateReq(req.EffectiveDateTo, "ErridNDMSSales.Mst_PaymentTerm_Update_EffectiveDateToIsEmpty", "ErridNDMSSales.Mst_PaymentTerm_Update_EffectiveDateToIsNotDate", "EffectiveDateTo").ToString("yyyy-MM-dd");
            if (DateTime.TryParse(e.EffectiveDateFrom, CultureInfo.InvariantCulture, DateTimeStyles.None, out var df)
                && DateTime.TryParse(e.EffectiveDateTo, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) && df > dt)
                throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_InvalidEffectiveDate", "EffectiveDateFrom phải <= EffectiveDateTo.");
            var nextSpecs = req.Details is not null ? req.Details.Select(d => d.SpecCode.Trim()) : e.Details.Select(d => d.SpecCode);
            var nextDealers = req.Dealers is not null ? req.Dealers.Select(dl => dl.DealerCode.Trim()) : e.Dealers.Select(dl => dl.DealerCode);
            await CheckPaymentTermSpecOverlapAsync(no, e.EffectiveDateFrom, e.EffectiveDateTo, nextSpecs, nextDealers, "ErridNDMSSales.Mst_PaymentTerm_Update_SpecCodeExist");
            if (req.DepositPercent.HasValue)
            {
                if (req.DepositPercent.Value < 0 || req.DepositPercent.Value > 100) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_InvalidDepositPercent", "DepositPercent phải từ 0..100.");
                e.DepositPercent = req.DepositPercent.Value;
            }
            if (req.GuaranteePercent.HasValue)
            {
                if (req.GuaranteePercent.Value < 0 || req.GuaranteePercent.Value > 100) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_InvalidGuaranteePercent", "GuaranteePercent phải từ 0..100.");
                e.GuaranteePercent = req.GuaranteePercent.Value;
            }
            if (req.DutyCompletePercent.HasValue)
            {
                if (req.DutyCompletePercent.Value < 0 || req.DutyCompletePercent.Value > 100) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_InvalidDutyCompletePercent", "DutyCompletePercent phải từ 0..100.");
                e.DutyCompletePercent = req.DutyCompletePercent.Value;
            }
            if (req.GuaranteeDays.HasValue)
            {
                if (req.GuaranteeDays.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_InvalidGuaranteeDays", "GuaranteeDays >= 0.");
                e.GuaranteeDays = req.GuaranteeDays.Value;
            }
            if (req.DepositDutyEndDays.HasValue)
            {
                if (req.DepositDutyEndDays.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_DepositDutyEndDaysInvalid", "DepositDutyEndDays >= 0.");
                e.DepositDutyEndDays = req.DepositDutyEndDays.Value;
            }
            if (req.GuaranteeEndDays.HasValue)
            {
                if (req.GuaranteeEndDays.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_GuaranteeEndDaysInvalid", "GuaranteeEndDays >= 0.");
                e.GuaranteeEndDays = req.GuaranteeEndDays.Value;
            }
            if (req.DepositDealDateDays.HasValue)
            {
                if (req.DepositDealDateDays.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_Update_InvalidDepositDealDateDays", "DepositDealDateDays >= 0.");
                e.DepositDealDateDays = req.DepositDealDateDays.Value;
            }
            if (req.Details is not null)
            {
                db.MstPaymentTermDetails.RemoveRange(e.Details);
                e.Details.Clear();
                foreach (var d in req.Details)
                {
                    var mc = Wave17Guard.RequireKey(d.ModelCode, "ErridNDMSSales.Mst_PaymentTerm_Update_DetailModelCodeEmpty", "ModelCode chi tiết không được rỗng.");
                    var sc = Wave17Guard.RequireKey(d.SpecCode, "ErridNDMSSales.Mst_PaymentTerm_Update_DetailSpecCodeEmpty", "SpecCode chi tiết không được rỗng.");
                    var fd = Wave17Guard.Flag01(d.FlagDepositPmt, "1", "ErridNDMSSales.Mst_PaymentTerm_Update_InvalidInput", "FlagDepositPmt");
                    e.Details.Add(new MstPaymentTermDetail { PMTermNo = no, ModelCode = mc, SpecCode = sc, FlagDepositPmt = fd, MCM_ModelName = d.MCM_ModelName?.Trim(), MCS_SpecDescription = d.MCS_SpecDescription?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user });
                }
            }
            if (req.Dealers is not null)
            {
                db.MstPaymentTermDealers.RemoveRange(e.Dealers);
                e.Dealers.Clear();
                foreach (var dl in req.Dealers)
                {
                    var dc = Wave17Guard.RequireKey(dl.DealerCode, "ErridNDMSSales.Mst_PaymentTerm_Update_DealerDealerCodeEmpty", "DealerCode không được rỗng.");
                    e.Dealers.Add(new MstPaymentTermDealer { PMTermNo = no, DealerCode = dc, MD_DealerName = dl.MD_DealerName?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user });
                }
            }
            e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task DeleteAsync(string pmTermNo)
    {
        var no = Wave17Guard.RequireKey(pmTermNo, "ErridNDMSSales.Mst_PaymentTerm_GetByPMTermNo_Input_KeyIsEmpty", "PMTermNo không được rỗng.");
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstPaymentTerms.Include(x => x.Details).Include(x => x.Dealers).FirstOrDefaultAsync(x => x.PMTermNo == no);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PaymentTerm_CheckDB_NotFound", $"Không tìm thấy '{no}'.", 404);
            db.MstPaymentTermDetails.RemoveRange(e.Details);
            db.MstPaymentTermDealers.RemoveRange(e.Dealers);
            db.MstPaymentTerms.Remove(e);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(MstPaymentTermFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_PaymentTerm", ["Số ĐKTT", "Hiệu lực từ", "Hiệu lực đến", "% Cọc", "% Bảo lãnh", "Ngày BL", "% Giao xe"], res.Items, x => [x.PMTermNo, x.EffectiveDateFrom, x.EffectiveDateTo, x.DepositPercent, x.GuaranteePercent, x.GuaranteeDays, x.DutyCompletePercent]);
    }
}

// 9. MstPaymentType
public class MstPaymentTypeFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPaymentTypeCreateReq { public string PaymentType { get; set; } = ""; public string PaymentTypeName { get; set; } = ""; }
public class MstPaymentTypeUpdateReq { public string? PaymentTypeName { get; set; } }
public interface IMstPaymentTypeService
{
    Task<PagedResult<MstPaymentType>> SearchAsync(MstPaymentTypeFilter f);
    Task<List<MstPaymentType>> GetAllActiveAsync();
    Task<MstPaymentType?> GetByCodeAsync(string code);
    Task<MstPaymentType?> GetByIdAsync(int id);
    Task<MstPaymentType> CreateAsync(MstPaymentTypeCreateReq req, string user);
    Task<MstPaymentType> UpdateAsync(string code, MstPaymentTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstPaymentTypeFilter f);
}
public class MstPaymentTypeService(AppDbContext db) : IMstPaymentTypeService
{
    public async Task<PagedResult<MstPaymentType>> SearchAsync(MstPaymentTypeFilter f)
    {
        var q = db.MstPaymentTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentType, pat, "\\") || EF.Functions.Like(x.PaymentTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PaymentType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPaymentType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPaymentType>> GetAllActiveAsync() => await db.MstPaymentTypes.AsNoTracking().OrderBy(x => x.PaymentType).ToListAsync();
    public async Task<MstPaymentType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_PaymentType_GetByPaymentType_PaymentTypeNullOrEmpty", "PaymentType không được rỗng.");
        return await db.MstPaymentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.PaymentType == k);
    }
    public async Task<MstPaymentType?> GetByIdAsync(int id) => await db.MstPaymentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPaymentType> CreateAsync(MstPaymentTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.PaymentType, "ErridNDMSSales.Mst_PaymentType_Create_InvalidPaymentType", "PaymentType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.PaymentTypeName, "ErridNDMSSales.Mst_PaymentType_Create_InvalidPaymentTypeName", "PaymentTypeName không được rỗng.");
        if (await db.MstPaymentTypes.AsNoTracking().AnyAsync(x => x.PaymentType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_PaymentType_CheckDB_PaymentTypeExist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstPaymentType { PaymentType = k, PaymentTypeName = name, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstPaymentTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPaymentType> UpdateAsync(string code, MstPaymentTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_PaymentType_Update_InvalidInput", "PaymentType không được rỗng.");
        var e = await db.MstPaymentTypes.FirstOrDefaultAsync(x => x.PaymentType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PaymentType_CheckDB_PaymentTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.PaymentTypeName is not null) e.PaymentTypeName = Wave17Guard.RequireKey(req.PaymentTypeName, "ErridNDMSSales.Mst_PaymentType_Update_PaymentTypeNameNullOrEmpty", "PaymentTypeName không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_PaymentType_Delete_InvalidKeyInput", "PaymentType không được rỗng.");
        var e = await db.MstPaymentTypes.FirstOrDefaultAsync(x => x.PaymentType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PaymentType_CheckDB_PaymentTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstPaymentTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPaymentTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_PaymentType", ["Mã PTTT", "Tên phương thức thanh toán"], res.Items, x => [x.PaymentType, x.PaymentTypeName]);
    }
}

// 10. MstPlant
public class MstPlantFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPlantCreateReq { public string PlantCode { get; set; } = ""; public string PlantName { get; set; } = ""; }
public class MstPlantUpdateReq { public string? PlantName { get; set; } }
public interface IMstPlantService
{
    Task<PagedResult<MstPlant>> SearchAsync(MstPlantFilter f);
    Task<List<MstPlant>> GetAllActiveAsync();
    Task<MstPlant?> GetByCodeAsync(string code);
    Task<MstPlant?> GetByIdAsync(int id);
    Task<MstPlant> CreateAsync(MstPlantCreateReq req, string user);
    Task<MstPlant> UpdateAsync(string code, MstPlantUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstPlantFilter f);
}
public class MstPlantService(AppDbContext db) : IMstPlantService
{
    public async Task<PagedResult<MstPlant>> SearchAsync(MstPlantFilter f)
    {
        var q = db.MstPlants.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PlantCode, pat, "\\") || EF.Functions.Like(x.PlantName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PlantCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPlant>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPlant>> GetAllActiveAsync() => await db.MstPlants.AsNoTracking().OrderBy(x => x.PlantCode).ToListAsync();
    public async Task<MstPlant?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Plant_GetByPlantCode_PlantCodeNullOrEmpty", "PlantCode không được rỗng.");
        return await db.MstPlants.AsNoTracking().FirstOrDefaultAsync(x => x.PlantCode == k);
    }
    public async Task<MstPlant?> GetByIdAsync(int id) => await db.MstPlants.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPlant> CreateAsync(MstPlantCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.PlantCode, "ErridNDMSSales.Mst_Plant_Create_InvalidPlantCode", "PlantCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.PlantName, "ErridNDMSSales.Mst_Plant_Create_InvalidPlantName", "PlantName không được rỗng.");
        if (await db.MstPlants.AsNoTracking().AnyAsync(x => x.PlantCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Plant_CheckDB_PlantCodeExist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstPlant { PlantCode = k, PlantName = name, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstPlants.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPlant> UpdateAsync(string code, MstPlantUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Plant_Update_InvalidInput", "PlantCode không được rỗng.");
        var e = await db.MstPlants.FirstOrDefaultAsync(x => x.PlantCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Plant_CheckDB_PlantCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.PlantName is not null) e.PlantName = Wave17Guard.RequireKey(req.PlantName, "ErridNDMSSales.Mst_Plant_Update_PlantNameNullOrEmpty", "PlantName không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Plant_Delete_InvalidKeyInput", "PlantCode không được rỗng.");
        var e = await db.MstPlants.FirstOrDefaultAsync(x => x.PlantCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Plant_CheckDB_PlantCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstPlants.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPlantFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Plant", ["Mã nhà máy", "Tên nhà máy"], res.Items, x => [x.PlantCode, x.PlantName]);
    }
}

// 11. MstPointRegis
public class MstPointRegisFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPointRegisCreateReq { public string PointRegisCode { get; set; } = ""; public string DealerCode { get; set; } = ""; public string PointRegisName { get; set; } = ""; public string? MapLongitude { get; set; } public string? MapLatitude { get; set; } public decimal Radius { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; public string? md_DealerName { get; set; } }
public class MstPointRegisUpdateReq { public string? PointRegisName { get; set; } public string? MapLongitude { get; set; } public string? MapLatitude { get; set; } public decimal? Radius { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } public string? md_DealerName { get; set; } }
public interface IMstPointRegisService
{
    Task<PagedResult<MstPointRegis>> SearchAsync(MstPointRegisFilter f);
    Task<List<MstPointRegis>> GetAllActiveAsync();
    Task<MstPointRegis?> GetByCodeAsync(string pointRegisCode, string dealerCode);
    Task<MstPointRegis?> GetByIdAsync(int id);
    Task<MstPointRegis> CreateAsync(MstPointRegisCreateReq req, string user);
    Task<MstPointRegis> UpdateAsync(string pointRegisCode, string dealerCode, MstPointRegisUpdateReq req, string user);
    Task DeleteAsync(string pointRegisCode, string dealerCode);
    Task<byte[]> ExportAsync(MstPointRegisFilter f);
}
public class MstPointRegisService(AppDbContext db) : IMstPointRegisService
{
    public async Task<PagedResult<MstPointRegis>> SearchAsync(MstPointRegisFilter f)
    {
        var q = db.MstPointRegiss.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PointRegisCode, pat, "\\") || EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.PointRegisName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.PointRegisCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPointRegis>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPointRegis>> GetAllActiveAsync()
        => await db.MstPointRegiss.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.PointRegisCode).ToListAsync();
    public async Task<MstPointRegis?> GetByCodeAsync(string pointRegisCode, string dealerCode)
    {
        var p = Wave17Guard.RequireKey(pointRegisCode, "ErridNDMSSales.Mst_PointRegis_GetByCode_Input_KeyIsEmpty", "PointRegisCode không được rỗng.");
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_PointRegis_GetByCode_Input_KeyIsEmpty", "DealerCode không được rỗng.");
        return await db.MstPointRegiss.AsNoTracking().FirstOrDefaultAsync(x => x.PointRegisCode == p && x.DealerCode == d);
    }
    public async Task<MstPointRegis?> GetByIdAsync(int id) => await db.MstPointRegiss.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPointRegis> CreateAsync(MstPointRegisCreateReq req, string user)
    {
        var p = Wave17Guard.RequireKey(req.PointRegisCode, "ErridNDMSSales.Mst_PointRegis_Create_InvalidPointRegisCode", "PointRegisCode không được rỗng.");
        var d = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_PointRegis_Create_InvalidDealerCode", "DealerCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.PointRegisName, "ErridNDMSSales.Mst_PointRegis_Create_InvalidPointRegisName", "PointRegisName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_PointRegis_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstPointRegiss.AsNoTracking().AnyAsync(x => x.PointRegisCode == p && x.DealerCode == d))
            throw new CarDomainException("ErridNDMSSales.Mst_PointRegis_CheckDB_PointRegisCodeExist", $"'{p}/{d}' đã tồn tại.", 409);
        var e = new MstPointRegis
        {
            PointRegisCode = p, DealerCode = d, PointRegisName = name, MapLongitude = req.MapLongitude?.Trim(),
            MapLatitude = req.MapLatitude?.Trim(), Radius = req.Radius, Remark = req.Remark?.Trim(),
            FlagActive = fa, md_DealerName = req.md_DealerName?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstPointRegiss.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPointRegis> UpdateAsync(string pointRegisCode, string dealerCode, MstPointRegisUpdateReq req, string user)
    {
        var p = Wave17Guard.RequireKey(pointRegisCode, "ErridNDMSSales.Mst_PointRegis_Update_InvalidInput", "PointRegisCode không được rỗng.");
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_PointRegis_Update_InvalidInput", "DealerCode không được rỗng.");
        var e = await db.MstPointRegiss.FirstOrDefaultAsync(x => x.PointRegisCode == p && x.DealerCode == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PointRegis_CheckDB_PointRegisCodeNotFound", $"Không tìm thấy '{p}/{d}'.", 404);
        if (req.PointRegisName is not null) e.PointRegisName = Wave17Guard.RequireKey(req.PointRegisName, "ErridNDMSSales.Mst_PointRegis_Update_InvalidInput", "PointRegisName không được rỗng.");
        if (req.MapLongitude is not null) e.MapLongitude = req.MapLongitude.Trim();
        if (req.MapLatitude is not null) e.MapLatitude = req.MapLatitude.Trim();
        if (req.Radius.HasValue) e.Radius = req.Radius.Value;
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.md_DealerName is not null) e.md_DealerName = req.md_DealerName.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_PointRegis_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string pointRegisCode, string dealerCode)
    {
        var p = Wave17Guard.RequireKey(pointRegisCode, "ErridNDMSSales.Mst_PointRegis_Delete_InvalidInput", "PointRegisCode không được rỗng.");
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_PointRegis_Delete_InvalidInput", "DealerCode không được rỗng.");
        var e = await db.MstPointRegiss.FirstOrDefaultAsync(x => x.PointRegisCode == p && x.DealerCode == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PointRegis_CheckDB_PointRegisCodeNotFound", $"Không tìm thấy '{p}/{d}'.", 404);
        db.MstPointRegiss.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPointRegisFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_PointRegis", ["Mã điểm", "Mã ĐL", "Tên điểm giao", "Kinh độ", "Vĩ độ", "Bán kính", "Hoạt động"], res.Items, x => [x.PointRegisCode, x.DealerCode, x.PointRegisName, x.MapLongitude, x.MapLatitude, x.Radius, x.FlagActive]);
    }
}

// 12. MstPort
public class MstPortFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPortCreateReq { public string PortCode { get; set; } = ""; public string PortName { get; set; } = ""; public string ProvinceCode { get; set; } = ""; public string? PortAddress { get; set; } public string PortType { get; set; } = ""; }
public class MstPortUpdateReq { public string? PortName { get; set; } public string? ProvinceCode { get; set; } public string? PortAddress { get; set; } public string? PortType { get; set; } }
public interface IMstPortService
{
    Task<PagedResult<MstPort>> SearchAsync(MstPortFilter f);
    Task<List<MstPort>> GetAllActiveAsync();
    Task<MstPort?> GetByCodeAsync(string code);
    Task<MstPort?> GetByIdAsync(int id);
    Task<MstPort> CreateAsync(MstPortCreateReq req, string user);
    Task<MstPort> UpdateAsync(string code, MstPortUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstPortFilter f);
}
public class MstPortService(AppDbContext db) : IMstPortService
{
    public async Task<PagedResult<MstPort>> SearchAsync(MstPortFilter f)
    {
        var q = db.MstPorts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PortCode, pat, "\\") || EF.Functions.Like(x.PortName, pat, "\\") || EF.Functions.Like(x.ProvinceCode, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PortCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPort>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPort>> GetAllActiveAsync() => await db.MstPorts.AsNoTracking().OrderBy(x => x.PortCode).ToListAsync();
    public async Task<MstPort?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Port_Get", "PortCode không được rỗng.");
        return await db.MstPorts.AsNoTracking().FirstOrDefaultAsync(x => x.PortCode == k);
    }
    public async Task<MstPort?> GetByIdAsync(int id) => await db.MstPorts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPort> CreateAsync(MstPortCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.PortCode, "ErridNDMSSales.Mst_Port_Create_PortCodeNullOrEmpty", "PortCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.PortName, "ErridNDMSSales.Mst_Port_Create_PortNameNullOrEmpty", "PortName không được rỗng.");
        var prov = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_Port_Create_ProvinceCodeNullOrEmpty", "ProvinceCode không được rỗng.");
        var ptype = Wave17Guard.RequireKey(req.PortType, "ErridNDMSSales.Mst_Port_Create_PortTypeNullOrEmpty", "PortType không được rỗng.");
        if (await db.MstPorts.AsNoTracking().AnyAsync(x => x.PortCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Port_CheckDB_PortExist", $"Cảng '{k}' đã tồn tại.", 409);
        var e = new MstPort { PortCode = k, PortName = name, ProvinceCode = prov, PortAddress = req.PortAddress?.Trim(), PortType = ptype, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstPorts.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPort> UpdateAsync(string code, MstPortUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Port_Update_PortCodeNullOrEmpty", "PortCode không được rỗng.");
        var e = await db.MstPorts.FirstOrDefaultAsync(x => x.PortCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Port_CheckDB_PortNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.PortName is not null) e.PortName = Wave17Guard.RequireKey(req.PortName, "ErridNDMSSales.Mst_Port_Update_PortNameNullOrEmpty", "PortName không được rỗng.");
        if (req.ProvinceCode is not null) e.ProvinceCode = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_Port_Update_InvalidInput", "ProvinceCode không được rỗng.");
        if (req.PortAddress is not null) e.PortAddress = req.PortAddress.Trim();
        if (req.PortType is not null) e.PortType = Wave17Guard.RequireKey(req.PortType, "ErridNDMSSales.Mst_Port_Update_InvalidInput", "PortType không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Port_Delete_PortCodeNullOrEmpty", "PortCode không được rỗng.");
        var e = await db.MstPorts.FirstOrDefaultAsync(x => x.PortCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Port_CheckDB_PortNotFound", $"Không tìm thấy '{k}'.", 404);
        if (await db.CtPackingLists.AsNoTracking().AnyAsync(x => x.PortCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Port_Delete_PortCodeInUse", $"Cảng '{k}' đang được sử dụng trong Packing List, không thể xóa.", 409);
        db.MstPorts.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPortFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Port", ["Mã cảng", "Tên cảng", "Mã tỉnh", "Địa chỉ", "Loại cảng"], res.Items, x => [x.PortCode, x.PortName, x.ProvinceCode, x.PortAddress, x.PortType]);
    }
}

// 13. MstPortType
public class MstPortTypeFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPortTypeCreateReq { public string PortType { get; set; } = ""; public string PortTypeName { get; set; } = ""; }
public class MstPortTypeUpdateReq { public string? PortTypeName { get; set; } }
public interface IMstPortTypeService
{
    Task<PagedResult<MstPortType>> SearchAsync(MstPortTypeFilter f);
    Task<List<MstPortType>> GetAllActiveAsync();
    Task<MstPortType?> GetByCodeAsync(string code);
    Task<MstPortType?> GetByIdAsync(int id);
    Task<MstPortType> CreateAsync(MstPortTypeCreateReq req, string user);
    Task<MstPortType> UpdateAsync(string code, MstPortTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstPortTypeFilter f);
}
public class MstPortTypeService(AppDbContext db) : IMstPortTypeService
{
    public async Task<PagedResult<MstPortType>> SearchAsync(MstPortTypeFilter f)
    {
        var q = db.MstPortTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PortType, pat, "\\") || EF.Functions.Like(x.PortTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PortType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPortType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPortType>> GetAllActiveAsync() => await db.MstPortTypes.AsNoTracking().OrderBy(x => x.PortType).ToListAsync();
    public async Task<MstPortType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_PortType_Get", "PortType không được rỗng.");
        return await db.MstPortTypes.AsNoTracking().FirstOrDefaultAsync(x => x.PortType == k);
    }
    public async Task<MstPortType?> GetByIdAsync(int id) => await db.MstPortTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPortType> CreateAsync(MstPortTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.PortType, "ErridNDMSSales.Mst_PortType_Create_InvalidPortType", "PortType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.PortTypeName, "ErridNDMSSales.Mst_PortType_Create_InvalidPortTypeName", "PortTypeName không được rỗng.");
        if (await db.MstPortTypes.AsNoTracking().AnyAsync(x => x.PortType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_PortType_CheckDB_PortTypeExist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstPortType { PortType = k, PortTypeName = name, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstPortTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPortType> UpdateAsync(string code, MstPortTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_PortType_Update_InvalidInput", "PortType không được rỗng.");
        var e = await db.MstPortTypes.FirstOrDefaultAsync(x => x.PortType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PortType_CheckDB_PortTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.PortTypeName is not null) e.PortTypeName = Wave17Guard.RequireKey(req.PortTypeName, "ErridNDMSSales.Mst_PortType_Update_InvalidPortTypeName", "PortTypeName không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_PortType_Delete_InvalidInput", "PortType không được rỗng.");
        var e = await db.MstPortTypes.FirstOrDefaultAsync(x => x.PortType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_PortType_CheckDB_PortTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstPortTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPortTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_PortType", ["Loại cảng", "Tên loại cảng"], res.Items, x => [x.PortType, x.PortTypeName]);
    }
}

// 14. MstPosition
public class MstPositionFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstPositionCreateReq { public string PositionCode { get; set; } = ""; public string PositionDesc { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstPositionUpdateReq { public string? PositionDesc { get; set; } public string? FlagActive { get; set; } }
public interface IMstPositionService
{
    Task<PagedResult<MstPosition>> SearchAsync(MstPositionFilter f);
    Task<List<MstPosition>> GetAllActiveAsync();
    Task<MstPosition?> GetByCodeAsync(string code);
    Task<MstPosition?> GetByIdAsync(int id);
    Task<MstPosition> CreateAsync(MstPositionCreateReq req, string user);
    Task<MstPosition> UpdateAsync(string code, MstPositionUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstPositionFilter f);
}
public class MstPositionService(AppDbContext db) : IMstPositionService
{
    public async Task<PagedResult<MstPosition>> SearchAsync(MstPositionFilter f)
    {
        var q = db.MstPositions.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PositionCode, pat, "\\") || EF.Functions.Like(x.PositionDesc, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.PositionCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstPosition>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstPosition>> GetAllActiveAsync()
        => await db.MstPositions.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.PositionCode).ToListAsync();
    public async Task<MstPosition?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Position_Get", "PositionCode không được rỗng.");
        return await db.MstPositions.AsNoTracking().FirstOrDefaultAsync(x => x.PositionCode == k);
    }
    public async Task<MstPosition?> GetByIdAsync(int id) => await db.MstPositions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstPosition> CreateAsync(MstPositionCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.PositionCode, "ErridNDMSSales.Mst_Position_Get", "PositionCode không được rỗng.");
        var desc = Wave17Guard.RequireKey(req.PositionDesc, "ErridNDMSSales.Mst_Position_Get", "PositionDesc không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.CommonAppData_InvalidFlagActiveMstPositionNotMatch", "FlagActive");
        if (await db.MstPositions.AsNoTracking().AnyAsync(x => x.PositionCode == k))
            throw new CarDomainException("ErrHTC.CommonAppData_MstPositionExist", $"Chức vụ '{k}' đã tồn tại.", 409);
        var e = new MstPosition { PositionCode = k, PositionDesc = desc, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstPositions.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstPosition> UpdateAsync(string code, MstPositionUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Position_Get", "PositionCode không được rỗng.");
        var e = await db.MstPositions.FirstOrDefaultAsync(x => x.PositionCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstPositionNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.PositionDesc is not null) e.PositionDesc = Wave17Guard.RequireKey(req.PositionDesc, "ErridNDMSSales.Mst_Position_Get", "PositionDesc không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.CommonAppData_InvalidFlagActiveMstPositionNotMatch", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Position_Get", "PositionCode không được rỗng.");
        var e = await db.MstPositions.FirstOrDefaultAsync(x => x.PositionCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstPositionNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstPositions.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstPositionFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Position", ["Mã chức vụ", "Mô tả", "Hoạt động"], res.Items, x => [x.PositionCode, x.PositionDesc, x.FlagActive]);
    }
}

// 15. MstQualification
public class MstQualificationFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstQualificationCreateReq { public string QualificationCode { get; set; } = ""; public string QualificationName { get; set; } = ""; public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstQualificationUpdateReq { public string? QualificationName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstQualificationService
{
    Task<PagedResult<MstQualification>> SearchAsync(MstQualificationFilter f);
    Task<List<MstQualification>> GetAllActiveAsync();
    Task<MstQualification?> GetByCodeAsync(string code);
    Task<MstQualification?> GetByIdAsync(int id);
    Task<MstQualification> CreateAsync(MstQualificationCreateReq req, string user);
    Task<MstQualification> UpdateAsync(string code, MstQualificationUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstQualificationFilter f);
}
public class MstQualificationService(AppDbContext db) : IMstQualificationService
{
    public async Task<PagedResult<MstQualification>> SearchAsync(MstQualificationFilter f)
    {
        var q = db.MstQualifications.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.QualificationCode, pat, "\\") || EF.Functions.Like(x.QualificationName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.QualificationCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstQualification>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstQualification>> GetAllActiveAsync()
        => await db.MstQualifications.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.QualificationCode).ToListAsync();
    public async Task<MstQualification?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Qualification_Get", "QualificationCode không được rỗng.");
        return await db.MstQualifications.AsNoTracking().FirstOrDefaultAsync(x => x.QualificationCode == k);
    }
    public async Task<MstQualification?> GetByIdAsync(int id) => await db.MstQualifications.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstQualification> CreateAsync(MstQualificationCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.QualificationCode, "ErridNDMSSales.Mst_Qualification_Get", "QualificationCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.QualificationName, "ErridNDMSSales.Mst_Qualification_Get", "QualificationName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_Qualification_InvalidFlagActiveNotMatch", "FlagActive");
        if (await db.MstQualifications.AsNoTracking().AnyAsync(x => x.QualificationCode == k))
            throw new CarDomainException("ErrHTC.Mst_Qualification_QualificationExist", $"Trình độ '{k}' đã tồn tại.", 409);
        var e = new MstQualification { QualificationCode = k, QualificationName = name, Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstQualifications.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstQualification> UpdateAsync(string code, MstQualificationUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Qualification_Get", "QualificationCode không được rỗng.");
        var e = await db.MstQualifications.FirstOrDefaultAsync(x => x.QualificationCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_Qualification_QualificationNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.QualificationName is not null) e.QualificationName = Wave17Guard.RequireKey(req.QualificationName, "ErridNDMSSales.Mst_Qualification_Get", "QualificationName không được rỗng.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_Qualification_InvalidFlagActiveNotMatch", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Qualification_Get", "QualificationCode không được rỗng.");
        var e = await db.MstQualifications.FirstOrDefaultAsync(x => x.QualificationCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_Qualification_QualificationNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstQualifications.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstQualificationFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Qualification", ["Mã trình độ", "Tên trình độ", "Ghi chú", "Hoạt động"], res.Items, x => [x.QualificationCode, x.QualificationName, x.Remark, x.FlagActive]);
    }
}

// 16. MstQuota
public class MstQuotaFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public string? DealerCode { get; set; } public string? SOApprDateFrom { get; set; } public string? SOApprDateTo { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstQuotaCreateReq
{
    public string QuotaCode { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string QuotaName { get; set; } = "";
    public string ModelCondition { get; set; } = "";
    public string ModelPromotion { get; set; } = "";
    public string SpecCodeCondition { get; set; } = "";
    public string SpecCodePromotion { get; set; } = "";
    public int QtyCondition { get; set; } = 1;
    public int QtyPromotion { get; set; } = 1;
    public string SOApprDateFrom { get; set; } = "";
    public string? SOApprDateToInit { get; set; }
    public string SOApprDateTo { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
    public string? md_DealerName { get; set; }
    public string? mcm1_ModelNameCondition { get; set; }
    public string? mcm2_ModelNamePromotion { get; set; }
    public string? mcs1_SpecDescriptionCondition { get; set; }
    public string? mcs2_SpecDescriptionPromotion { get; set; }
}
public class MstQuotaUpdateReq
{
    public string? QuotaName { get; set; }
    public int? QtyPromotion { get; set; }
    public string? SOApprDateTo { get; set; }
    public string? FlagActive { get; set; }
}
public interface IMstQuotaService
{
    Task<PagedResult<MstQuota>> SearchAsync(MstQuotaFilter f);
    Task<List<MstQuota>> GetAllActiveAsync();
    Task<List<MstQuota>> GetForUpgradeOrderAsync(string dealerCode, string modelCode, string specCode);
    Task<MstQuota?> GetByCodeAsync(string quotaCode, string dealerCode);
    Task<MstQuota?> GetByIdAsync(int id);
    Task<MstQuota> CreateAsync(MstQuotaCreateReq req, string user);
    Task<MstQuota> UpdateAsync(string quotaCode, string dealerCode, MstQuotaUpdateReq req, string user);
    Task DeleteAsync(string quotaCode, string dealerCode);
    Task<byte[]> ExportAsync(MstQuotaFilter f);
}
public class MstQuotaService(AppDbContext db) : IMstQuotaService
{
    public async Task<PagedResult<MstQuota>> SearchAsync(MstQuotaFilter f)
    {
        var q = db.MstQuotas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.QuotaCode, pat, "\\") || EF.Functions.Like(x.QuotaName, pat, "\\") || EF.Functions.Like(x.DealerCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        if (!string.IsNullOrWhiteSpace(f.SOApprDateFrom)) q = q.Where(x => string.Compare(x.SOApprDateFrom, f.SOApprDateFrom.Trim()) >= 0);
        if (!string.IsNullOrWhiteSpace(f.SOApprDateTo)) q = q.Where(x => string.Compare(x.SOApprDateTo, f.SOApprDateTo.Trim()) <= 0);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.SOApprDateFrom).ThenBy(x => x.QuotaCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstQuota>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstQuota>> GetAllActiveAsync()
        => await db.MstQuotas.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.QuotaCode).ToListAsync();
    public async Task<List<MstQuota>> GetForUpgradeOrderAsync(string dealerCode, string modelCode, string specCode)
    {
        var q = db.MstQuotas.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(dealerCode)) q = q.Where(x => x.DealerCode == dealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(modelCode)) q = q.Where(x => x.ModelCondition == modelCode.Trim());
        if (!string.IsNullOrWhiteSpace(specCode)) q = q.Where(x => x.SpecCodeCondition == specCode.Trim());
        return await q.OrderBy(x => x.QuotaCode).ToListAsync();
    }
    public async Task<MstQuota?> GetByCodeAsync(string quotaCode, string dealerCode)
    {
        var q = Wave17Guard.RequireKey(quotaCode, "ErridNDMSSales.Mst_Quota_Get", "QuotaCode không được rỗng.");
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_Quota_Get", "DealerCode không được rỗng.");
        return await db.MstQuotas.AsNoTracking().FirstOrDefaultAsync(x => x.QuotaCode == q && x.DealerCode == d);
    }
    public async Task<MstQuota?> GetByIdAsync(int id) => await db.MstQuotas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstQuota> CreateAsync(MstQuotaCreateReq req, string user)
    {
        var qc = Wave17Guard.RequireKey(req.QuotaCode, "ErridNDMSSales.Mst_Quota_Create_InvalidQuotaCode", "QuotaCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_Quota_Create_InvalidDealerCode", "DealerCode không được rỗng.");
        var qn = Wave17Guard.RequireKey(req.QuotaName, "ErridNDMSSales.Mst_Quota_Create_InvalidQuotaName", "QuotaName không được rỗng.");
        var mc = Wave17Guard.RequireKey(req.ModelCondition, "ErridNDMSSales.Mst_Quota_Create_InvalidModelCondition", "ModelCondition không được rỗng.");
        var mp = Wave17Guard.RequireKey(req.ModelPromotion, "ErridNDMSSales.Mst_Quota_Create_InvalidModelPromotion", "ModelPromotion không được rỗng.");
        var sc = Wave17Guard.RequireKey(req.SpecCodeCondition, "ErridNDMSSales.Mst_Quota_Create_InvalidSpecCodeCondition", "SpecCodeCondition không được rỗng.");
        var sp = Wave17Guard.RequireKey(req.SpecCodePromotion, "ErridNDMSSales.Mst_Quota_Create_InvalidSpecCodePromotion", "SpecCodePromotion không được rỗng.");
        if (sc == sp)
            throw new CarDomainException("ErridNDMSSales.Mst_Quota_Create_InvalidSpecCodeConditionAndSpecCodePromotion", "SpecCodeCondition và SpecCodePromotion không được trùng nhau.");
        var df = Wave15Util.ParseDateReq(req.SOApprDateFrom, "ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateFrom", "ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateFrom", "SOApprDateFrom");
        if (df <= DateTime.UtcNow.Date)
            throw new CarDomainException("ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateFromAfterSysDate", "SOApprDateFrom phải lớn hơn ngày hệ thống.");
        var dt = Wave15Util.ParseDateReq(req.SOApprDateTo, "ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateTo", "ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateTo", "SOApprDateTo");
        var dInit = string.IsNullOrWhiteSpace(req.SOApprDateToInit) ? dt : Wave15Util.ParseDateReq(req.SOApprDateToInit, "ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateToInit", "ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateToInit", "SOApprDateToInit");
        if (df > dt) throw new CarDomainException("ErridNDMSSales.Mst_Quota_Create_InvalidSOApprDateToAfterSOApprDateFrom", "SOApprDateFrom phải <= SOApprDateTo.");
        if (req.QtyCondition != 1) throw new CarDomainException("ErridNDMSSales.Mst_Quota_Create_InvalidQtyCondition", "QtyCondition phải bằng 1.");
        if (req.QtyPromotion <= 0) throw new CarDomainException("ErridNDMSSales.Mst_Quota_Create_InvalidQtyPromotion", "QtyPromotion phải > 0.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Quota_Create_InvalidFlagActive", "FlagActive");
        var dfStr = df.ToString("yyyy-MM-dd");
        var dtStr = dt.ToString("yyyy-MM-dd");
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (await db.MstQuotas.AsNoTracking().AnyAsync(x => x.QuotaCode == qc && x.DealerCode == dc))
                throw new CarDomainException("ErridNDMSSales.Mst_Quota_CheckDB_QuotaCodeExist", $"Quota '{qc}/{dc}' đã tồn tại.", 409);
            if (await db.MstQuotas.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.SpecCodeCondition == sc && x.FlagActive == "1"
                && string.Compare(x.SOApprDateFrom, dtStr) <= 0 && string.Compare(x.SOApprDateTo, dfStr) >= 0))
                throw new CarDomainException("ErridNDMSSales.Mst_Quota_CheckDB_QuotaCodeExist", $"Đã tồn tại Quota cho '{dc}/{sc}' trong khoảng thời gian trùng.", 409);
            var e = new MstQuota
            {
                QuotaCode = qc, DealerCode = dc, QuotaName = qn, ModelCondition = mc, ModelPromotion = mp,
                SpecCodeCondition = sc, SpecCodePromotion = sp, QtyCondition = req.QtyCondition, QtyPromotion = req.QtyPromotion,
                SOApprDateFrom = dfStr, SOApprDateToInit = dInit.ToString("yyyy-MM-dd"), SOApprDateTo = dtStr,
                FlagActive = fa, md_DealerName = req.md_DealerName?.Trim(),
                mcm1_ModelNameCondition = req.mcm1_ModelNameCondition?.Trim(), mcm2_ModelNamePromotion = req.mcm2_ModelNamePromotion?.Trim(),
                mcs1_SpecDescriptionCondition = req.mcs1_SpecDescriptionCondition?.Trim(), mcs2_SpecDescriptionPromotion = req.mcs2_SpecDescriptionPromotion?.Trim(),
                LogLUDateTime = DateTime.UtcNow, LogLUBy = user
            };
            db.MstQuotas.Add(e);
            if (!await db.MngQuotas.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.SpecCode == sp))
            {
                db.MngQuotas.Add(new MngQuota
                {
                    DealerCode = dc, SpecCode = sp, QtyQuota = 0m, FlagActive = "1",
                    md_DealerName = req.md_DealerName?.Trim(), mcm_ModelCode = mp, mcm_ModelName = req.mcm2_ModelNamePromotion?.Trim(),
                    mcs_SpecDescription = req.mcs2_SpecDescriptionPromotion?.Trim(),
                    LogLUDateTime = DateTime.UtcNow, LogLUBy = user
                });
            }
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstQuota> UpdateAsync(string quotaCode, string dealerCode, MstQuotaUpdateReq req, string user)
    {
        var qc = Wave17Guard.RequireKey(quotaCode, "ErridNDMSSales.Mst_Quota_Update_InvalidQuotaCode", "QuotaCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_Quota_Update_InvalidDealerCode", "DealerCode không được rỗng.");
        var e = await db.MstQuotas.FirstOrDefaultAsync(x => x.QuotaCode == qc && x.DealerCode == dc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Quota_CheckDB_QuotaCodeNotFound", $"Không tìm thấy '{qc}/{dc}'.", 404);
        if (req.QuotaName is not null) e.QuotaName = Wave17Guard.RequireKey(req.QuotaName, "ErridNDMSSales.Mst_Quota_Update_InvalidInput", "QuotaName không được rỗng.");
        if (req.QtyPromotion.HasValue)
        {
            if (req.QtyPromotion.Value <= 0) throw new CarDomainException("ErridNDMSSales.Mst_Quota_Update_InvalidQtyPromotion", "QtyPromotion phải > 0.");
            e.QtyPromotion = req.QtyPromotion.Value;
        }
        if (req.SOApprDateTo is not null)
        {
            var dt = Wave15Util.ParseDateReq(req.SOApprDateTo, "ErridNDMSSales.Mst_Quota_Update_InvalidSOApprDateTo", "ErridNDMSSales.Mst_Quota_Update_InvalidSOApprDateTo", "SOApprDateTo");
            e.SOApprDateTo = dt.ToString("yyyy-MM-dd");
        }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Quota_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string quotaCode, string dealerCode)
    {
        var qc = Wave17Guard.RequireKey(quotaCode, "ErridNDMSSales.Mst_Quota_Delete_InvalidQuotaCode", "QuotaCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_Quota_Delete_InvalidDealerCode", "DealerCode không được rỗng.");
        var e = await db.MstQuotas.FirstOrDefaultAsync(x => x.QuotaCode == qc && x.DealerCode == dc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Quota_CheckDB_QuotaCodeNotFound", $"Không tìm thấy '{qc}/{dc}'.", 404);
        db.MstQuotas.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstQuotaFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Quota", ["Mã CT", "Mã ĐL", "Tên CT", "Model ĐK", "Model ƯĐ", "Từ ngày", "Đến ngày", "Hoạt động"], res.Items, x => [x.QuotaCode, x.DealerCode, x.QuotaName, x.ModelCondition, x.ModelPromotion, x.SOApprDateFrom, x.SOApprDateTo, x.FlagActive]);
    }
}

// 17. MstRateApprOrderModelMax
public class MstRateApprOrderModelMaxFilter { public string? KeyWord { get; set; } public string? DealerCode { get; set; } public string? ModelCode { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstRateApprOrderModelMaxCreateReq { public string DealerCode { get; set; } = ""; public string ModelCode { get; set; } = ""; public decimal RateApprMax { get; set; } public string? md_DealerName { get; set; } public string? mcm_ModelName { get; set; } }
public class MstRateApprOrderModelMaxUpdateReq { public decimal? RateApprMax { get; set; } public string? md_DealerName { get; set; } public string? mcm_ModelName { get; set; } }
public interface IMstRateApprOrderModelMaxService
{
    Task<PagedResult<MstRateApprOrderModelMax>> SearchAsync(MstRateApprOrderModelMaxFilter f);
    Task<List<MstRateApprOrderModelMax>> GetAllActiveAsync();
    Task<MstRateApprOrderModelMax?> GetByCodeAsync(string dealerCode, string modelCode);
    Task<MstRateApprOrderModelMax?> GetByIdAsync(int id);
    Task<MstRateApprOrderModelMax> CreateAsync(MstRateApprOrderModelMaxCreateReq req, string user);
    Task<MstRateApprOrderModelMax> UpdateAsync(string dealerCode, string modelCode, MstRateApprOrderModelMaxUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string modelCode);
    Task<byte[]> ExportAsync(MstRateApprOrderModelMaxFilter f);
}
public class MstRateApprOrderModelMaxService(AppDbContext db) : IMstRateApprOrderModelMaxService
{
    public async Task<PagedResult<MstRateApprOrderModelMax>> SearchAsync(MstRateApprOrderModelMaxFilter f)
    {
        var q = db.MstRateApprOrderModelMaxs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.ModelCode, pat, "\\") || (x.md_DealerName != null && EF.Functions.Like(x.md_DealerName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) q = q.Where(x => x.ModelCode == f.ModelCode.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstRateApprOrderModelMax>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstRateApprOrderModelMax>> GetAllActiveAsync()
        => await db.MstRateApprOrderModelMaxs.AsNoTracking().OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).ToListAsync();
    public async Task<MstRateApprOrderModelMax?> GetByCodeAsync(string dealerCode, string modelCode)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_GetByCode_Input_KeyIsEmpty", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_GetByCode_Input_KeyIsEmpty", "ModelCode không được rỗng.");
        return await db.MstRateApprOrderModelMaxs.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
    }
    public async Task<MstRateApprOrderModelMax?> GetByIdAsync(int id) => await db.MstRateApprOrderModelMaxs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstRateApprOrderModelMax> CreateAsync(MstRateApprOrderModelMaxCreateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_Create_InvalidDealerCode", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_Create_InvalidModelCode", "ModelCode không được rỗng.");
        if (req.RateApprMax < 0 || req.RateApprMax > 100) throw new CarDomainException("ErridNDMSSales.Mst_RateApprOrderModelMax_Create_InvalidRateApprMax", "RateApprMax phải từ 0..100.");
        if (await db.MstRateApprOrderModelMaxs.AsNoTracking().AnyAsync(x => x.DealerCode == d && x.ModelCode == m))
            throw new CarDomainException("ErridNDMSSales.Mst_RateApprOrderModelMax_CheckDB_DealerCodeExist", $"'{d}/{m}' đã tồn tại.", 409);
        var e = new MstRateApprOrderModelMax
        {
            DealerCode = d, ModelCode = m, RateApprMax = req.RateApprMax,
            md_DealerName = req.md_DealerName?.Trim(), mcm_ModelName = req.mcm_ModelName?.Trim(),
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstRateApprOrderModelMaxs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstRateApprOrderModelMax> UpdateAsync(string dealerCode, string modelCode, MstRateApprOrderModelMaxUpdateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_Update_InvalidInput", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_Update_InvalidInput", "ModelCode không được rỗng.");
        var e = await db.MstRateApprOrderModelMaxs.FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_RateApprOrderModelMax_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{d}/{m}'.", 404);
        if (req.RateApprMax.HasValue)
        {
            if (req.RateApprMax.Value < 0 || req.RateApprMax.Value > 100) throw new CarDomainException("ErridNDMSSales.Mst_RateApprOrderModelMax_Update_InvalidRateApprMax", "RateApprMax phải từ 0..100.");
            e.RateApprMax = req.RateApprMax.Value;
        }
        if (req.md_DealerName is not null) e.md_DealerName = req.md_DealerName.Trim();
        if (req.mcm_ModelName is not null) e.mcm_ModelName = req.mcm_ModelName.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string dealerCode, string modelCode)
    {
        var d = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_Delete_InvalidInput", "DealerCode không được rỗng.");
        var m = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_RateApprOrderModelMax_Delete_InvalidInput", "ModelCode không được rỗng.");
        var e = await db.MstRateApprOrderModelMaxs.FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_RateApprOrderModelMax_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{d}/{m}'.", 404);
        db.MstRateApprOrderModelMaxs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstRateApprOrderModelMaxFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_RateApprOrderModelMax", ["Mã ĐL", "Tên ĐL", "Model", "Tên Model", "Tỷ lệ duyệt tối đa"], res.Items, x => [x.DealerCode, x.md_DealerName, x.ModelCode, x.mcm_ModelName, x.RateApprMax]);
    }
}

// 18. MstRegistrationInfo
public class MstRegistrationInfoFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstRegistrationInfoCreateReq { public string RegistYear { get; set; } = ""; public string ProvinceCode { get; set; } = ""; public string? ProvinceName { get; set; } public decimal Qty { get; set; } public decimal RegistPercent { get; set; } public decimal TotalAmount { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstRegistrationInfoUpdateReq { public string? ProvinceName { get; set; } public decimal? Qty { get; set; } public decimal? RegistPercent { get; set; } public decimal? TotalAmount { get; set; } public string? FlagActive { get; set; } }
public interface IMstRegistrationInfoService
{
    Task<PagedResult<MstRegistrationInfo>> SearchAsync(MstRegistrationInfoFilter f);
    Task<List<MstRegistrationInfo>> GetAllActiveAsync();
    Task<MstRegistrationInfo?> GetByCodeAsync(string registYear, string provinceCode);
    Task<MstRegistrationInfo?> GetByIdAsync(int id);
    Task<MstRegistrationInfo> CreateAsync(MstRegistrationInfoCreateReq req, string user);
    Task<MstRegistrationInfo> UpdateAsync(string registYear, string provinceCode, MstRegistrationInfoUpdateReq req, string user);
    Task DeleteAsync(string registYear, string provinceCode);
    Task<byte[]> ExportAsync(MstRegistrationInfoFilter f);
}
public class MstRegistrationInfoService(AppDbContext db) : IMstRegistrationInfoService
{
    public async Task<PagedResult<MstRegistrationInfo>> SearchAsync(MstRegistrationInfoFilter f)
    {
        var q = db.MstRegistrationInfos.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.RegistYear, pat, "\\") || EF.Functions.Like(x.ProvinceCode, pat, "\\") || (x.ProvinceName != null && EF.Functions.Like(x.ProvinceName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.RegistYear).ThenBy(x => x.ProvinceCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstRegistrationInfo>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstRegistrationInfo>> GetAllActiveAsync()
        => await db.MstRegistrationInfos.AsNoTracking().Where(x => x.FlagActive == "1").OrderByDescending(x => x.RegistYear).ThenBy(x => x.ProvinceCode).ToListAsync();
    public async Task<MstRegistrationInfo?> GetByCodeAsync(string registYear, string provinceCode)
    {
        var y = Wave17Guard.RequireKey(registYear, "ErridNDMSSales.Mst_RegistrationInfo_GetByCode_Input_KeyIsEmpty", "RegistYear không được rỗng.");
        var p = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_RegistrationInfo_GetByCode_Input_KeyIsEmpty", "ProvinceCode không được rỗng.");
        return await db.MstRegistrationInfos.AsNoTracking().FirstOrDefaultAsync(x => x.RegistYear == y && x.ProvinceCode == p);
    }
    public async Task<MstRegistrationInfo?> GetByIdAsync(int id) => await db.MstRegistrationInfos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstRegistrationInfo> CreateAsync(MstRegistrationInfoCreateReq req, string user)
    {
        var y = Wave17Guard.RequireKey(req.RegistYear, "ErridNDMSSales.Mst_RegistrationInfo_Create_RegistYearNullOrEmpty", "RegistYear không được rỗng.");
        var p = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_RegistrationInfo_Create_ProvinceCodeNullOrEmpty", "ProvinceCode không được rỗng.");
        if (req.Qty < 0) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_Create_InvalidQty", "Qty không được âm.");
        if (req.RegistPercent < 0) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_Create_InvalidRegistPercent", "RegistPercent không được âm.");
        if (req.TotalAmount < 0) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_Create_InvalidTotalAmount", "TotalAmount không được âm.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_RegistrationInfo_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstRegistrationInfos.AsNoTracking().AnyAsync(x => x.RegistYear == y && x.ProvinceCode == p))
            throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_CheckDB_RegistrationInfoExist", $"'{y}/{p}' đã tồn tại.", 409);
        var e = new MstRegistrationInfo
        {
            RegistYear = y, ProvinceCode = p, ProvinceName = req.ProvinceName?.Trim(),
            Qty = req.Qty, RegistPercent = req.RegistPercent, TotalAmount = req.TotalAmount,
            FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstRegistrationInfos.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstRegistrationInfo> UpdateAsync(string registYear, string provinceCode, MstRegistrationInfoUpdateReq req, string user)
    {
        var y = Wave17Guard.RequireKey(registYear, "ErridNDMSSales.Mst_RegistrationInfo_Update_RegistYearNullOrEmpty", "RegistYear không được rỗng.");
        var p = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_RegistrationInfo_Update_ProvinceCodeNullOrEmpty", "ProvinceCode không được rỗng.");
        var e = await db.MstRegistrationInfos.FirstOrDefaultAsync(x => x.RegistYear == y && x.ProvinceCode == p);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_CheckDB_RegistrationInfoNotFound", $"Không tìm thấy '{y}/{p}'.", 404);
        if (req.ProvinceName is not null) e.ProvinceName = req.ProvinceName.Trim();
        if (req.Qty.HasValue)
        {
            if (req.Qty.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_Update_InvalidQty", "Qty không được âm.");
            e.Qty = req.Qty.Value;
        }
        if (req.RegistPercent.HasValue)
        {
            if (req.RegistPercent.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_Update_InvalidRegistPercent", "RegistPercent không được âm.");
            e.RegistPercent = req.RegistPercent.Value;
        }
        if (req.TotalAmount.HasValue)
        {
            if (req.TotalAmount.Value < 0) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_Update_InvalidTotalAmount", "TotalAmount không được âm.");
            e.TotalAmount = req.TotalAmount.Value;
        }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_RegistrationInfo_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string registYear, string provinceCode)
    {
        var y = Wave17Guard.RequireKey(registYear, "ErridNDMSSales.Mst_RegistrationInfo_Delete_RegistYearNullOrEmpty", "RegistYear không được rỗng.");
        var p = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_RegistrationInfo_Delete_ProvinceCodeNullOrEmpty", "ProvinceCode không được rỗng.");
        var e = await db.MstRegistrationInfos.FirstOrDefaultAsync(x => x.RegistYear == y && x.ProvinceCode == p);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_RegistrationInfo_CheckDB_RegistrationInfoNotFound", $"Không tìm thấy '{y}/{p}'.", 404);
        db.MstRegistrationInfos.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstRegistrationInfoFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_RegistrationInfo", ["Năm", "Mã tỉnh", "Tên tỉnh", "SL xe", "Thị phần %", "Dung lượng TT", "Hoạt động"], res.Items, x => [x.RegistYear, x.ProvinceCode, x.ProvinceName, x.Qty, x.RegistPercent, x.TotalAmount, x.FlagActive]);
    }
}

// 19. MstReqInvoiceType
public class MstReqInvoiceTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstReqInvoiceTypeCreateReq { public string ReqInvoiceType { get; set; } = ""; public string ReqInvoiceTypeName { get; set; } = ""; public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstReqInvoiceTypeUpdateReq { public string? ReqInvoiceTypeName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstReqInvoiceTypeService
{
    Task<PagedResult<MstReqInvoiceType>> SearchAsync(MstReqInvoiceTypeFilter f);
    Task<List<MstReqInvoiceType>> GetAllActiveAsync();
    Task<MstReqInvoiceType?> GetByCodeAsync(string code);
    Task<MstReqInvoiceType?> GetByIdAsync(int id);
    Task<MstReqInvoiceType> CreateAsync(MstReqInvoiceTypeCreateReq req, string user);
    Task<MstReqInvoiceType> UpdateAsync(string code, MstReqInvoiceTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstReqInvoiceTypeFilter f);
}
public class MstReqInvoiceTypeService(AppDbContext db) : IMstReqInvoiceTypeService
{
    public async Task<PagedResult<MstReqInvoiceType>> SearchAsync(MstReqInvoiceTypeFilter f)
    {
        var q = db.MstReqInvoiceTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ReqInvoiceType, pat, "\\") || EF.Functions.Like(x.ReqInvoiceTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ReqInvoiceType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstReqInvoiceType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstReqInvoiceType>> GetAllActiveAsync()
        => await db.MstReqInvoiceTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ReqInvoiceType).ToListAsync();
    public async Task<MstReqInvoiceType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_ReqInvoiceType_Get", "ReqInvoiceType không được rỗng.");
        return await db.MstReqInvoiceTypes.AsNoTracking().FirstOrDefaultAsync(x => x.ReqInvoiceType == k);
    }
    public async Task<MstReqInvoiceType?> GetByIdAsync(int id) => await db.MstReqInvoiceTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstReqInvoiceType> CreateAsync(MstReqInvoiceTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ReqInvoiceType, "ErridNDMSSales.Mst_ReqInvoiceType_Get", "ReqInvoiceType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.ReqInvoiceTypeName, "ErridNDMSSales.Mst_ReqInvoiceType_Get", "ReqInvoiceTypeName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_ReqInvoiceType_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstReqInvoiceTypes.AsNoTracking().AnyAsync(x => x.ReqInvoiceType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_ReqInvoiceType_CheckDB_ReqInvoiceTypeExist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstReqInvoiceType { ReqInvoiceType = k, ReqInvoiceTypeName = name, Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDTime = DateTime.UtcNow, LogLUBy = user };
        db.MstReqInvoiceTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstReqInvoiceType> UpdateAsync(string code, MstReqInvoiceTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_ReqInvoiceType_Get", "ReqInvoiceType không được rỗng.");
        var e = await db.MstReqInvoiceTypes.FirstOrDefaultAsync(x => x.ReqInvoiceType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_ReqInvoiceType_CheckDB_ReqInvoiceTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ReqInvoiceTypeName is not null) e.ReqInvoiceTypeName = Wave17Guard.RequireKey(req.ReqInvoiceTypeName, "ErridNDMSSales.Mst_ReqInvoiceType_Get", "ReqInvoiceTypeName không được rỗng.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_ReqInvoiceType_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_ReqInvoiceType_Get", "ReqInvoiceType không được rỗng.");
        var e = await db.MstReqInvoiceTypes.FirstOrDefaultAsync(x => x.ReqInvoiceType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_ReqInvoiceType_CheckDB_ReqInvoiceTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstReqInvoiceTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstReqInvoiceTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_ReqInvoiceType", ["Mã loại HĐ", "Tên loại HĐ", "Ghi chú", "Hoạt động"], res.Items, x => [x.ReqInvoiceType, x.ReqInvoiceTypeName, x.Remark, x.FlagActive]);
    }
}

// 20. MstSalesManCertificate (dùng lại MstSalesManCertificate trong MstSalesMan.cs)
public class MstSalesManCertificateFilter { public string? KeyWord { get; set; } public string? DealerCode { get; set; } public string? DepartmentCode { get; set; } public string? SMType { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSalesManCertificateCreateReq
{
    public string? SMCerNo { get; set; }
    public string SMCode { get; set; } = "";
    public string? SMHyundaiCode { get; set; }
    public string? SMName { get; set; }
    public string DepartmentCode { get; set; } = "";
    public string SMType { get; set; } = "";
    public string? DealerCode { get; set; }
    public string CertificateCode { get; set; } = "";
    public string? CertificateName { get; set; }
    public DateTime? EffStartCertificate { get; set; }
    public DateTime? EffEndCertificate { get; set; }
    public string? Remark { get; set; }
}
public class MstSalesManCertificateUpdateReq
{
    public string? SMCode { get; set; }
    public string? SMHyundaiCode { get; set; }
    public string? SMName { get; set; }
    public string? DepartmentCode { get; set; }
    public string? SMType { get; set; }
    public string? DealerCode { get; set; }
    public string? CertificateCode { get; set; }
    public string? CertificateName { get; set; }
    public DateTime? EffStartCertificate { get; set; }
    public DateTime? EffEndCertificate { get; set; }
    public string? Remark { get; set; }
}
public interface IMstSalesManCertificateService
{
    Task<PagedResult<MstSalesManCertificate>> SearchAsync(MstSalesManCertificateFilter f);
    Task<MstSalesManCertificate?> GetByCodeAsync(string smCerNo);
    Task<MstSalesManCertificate?> GetByIdAsync(int id);
    Task<MstSalesManCertificate> CreateAsync(MstSalesManCertificateCreateReq req, string user);
    Task<MstSalesManCertificate> UpdateAsync(string smCerNo, MstSalesManCertificateUpdateReq req, string user);
    Task DeleteAsync(string smCerNo);
    Task<byte[]> ExportAsync(MstSalesManCertificateFilter f);
}
public class MstSalesManCertificateService(AppDbContext db) : IMstSalesManCertificateService
{
    public async Task<PagedResult<MstSalesManCertificate>> SearchAsync(MstSalesManCertificateFilter f)
    {
        var q = db.MstSalesManCertificates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SMCerNo, pat, "\\") || EF.Functions.Like(x.SMCode, pat, "\\") || EF.Functions.Like(x.CertificateCode, pat, "\\") || (x.SMName != null && EF.Functions.Like(x.SMName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.DepartmentCode)) q = q.Where(x => x.DepartmentCode == f.DepartmentCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.SMType)) q = q.Where(x => x.SMType == f.SMType.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDateTime).ThenBy(x => x.SMCerNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesManCertificate>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstSalesManCertificate?> GetByCodeAsync(string smCerNo)
    {
        var k = Wave17Guard.RequireKey(smCerNo, "ErrHTC.MstSalesManCertificateGetHQBySMCerNo_SMCerNoNullOrEmpty", "SMCerNo không được rỗng.");
        return await db.MstSalesManCertificates.AsNoTracking().FirstOrDefaultAsync(x => x.SMCerNo == k);
    }
    public async Task<MstSalesManCertificate?> GetByIdAsync(int id) => await db.MstSalesManCertificates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSalesManCertificate> CreateAsync(MstSalesManCertificateCreateReq req, string user)
    {
        var smCode = Wave17Guard.RequireKey(req.SMCode, "ErrHTC.MstSalesManCertificateCreateHQ_SMCodeNullOrEmpty", "SMCode không được rỗng.");
        var dept = Wave17Guard.RequireKey(req.DepartmentCode, "ErrHTC.MstSalesManCertificateCreateHQ_DepartmentCodeNullOrEmpty", "DepartmentCode không được rỗng.");
        var smType = Wave17Guard.RequireKey(req.SMType, "ErrHTC.MstSalesManCertificateCreateHQ_SMTypeNullOrEmpty", "SMType không được rỗng.");
        var certCode = Wave17Guard.RequireKey(req.CertificateCode, "ErrHTC.MstSalesManCertificateCreateHQ_CertificateCodeNullOrEmpty", "CertificateCode không được rỗng.");
        if (!req.EffStartCertificate.HasValue)
            throw new CarDomainException("ErrHTC.MstSalesManCertificateCreateHQ_EffStartCertificateNullOrEmpty", "EffStartCertificate không được rỗng.");
        if (req.EffEndCertificate.HasValue && req.EffStartCertificate.Value.Date >= req.EffEndCertificate.Value.Date)
            throw new CarDomainException("ErrHTC.MstSalesManCertificateCreateHQ_EffCertificateInvalid", "EffStartCertificate phải nhỏ hơn EffEndCertificate.");

        var cerNo = string.IsNullOrWhiteSpace(req.SMCerNo)
            ? $"SMC-{smCode}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
            : req.SMCerNo.Trim();
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (await db.MstSalesManCertificates.AsNoTracking().AnyAsync(x => x.SMCerNo == cerNo))
                throw new CarDomainException("ErrHTC.Mst_SalesManCertificate_CreateMulti_DuplicateSalesManCertificate", $"Chứng chỉ '{cerNo}' đã tồn tại.", 409);
            if (await db.MstDepartments.AsNoTracking().AnyAsync() && !await db.MstDepartments.AsNoTracking().AnyAsync(x => x.DepartmentCode == dept))
                throw new CarDomainException("ErrHTC.CommonAppData_MstDepartmentNotFound", $"Phòng ban '{dept}' không tồn tại.");
            if (await db.MstSalesManTypeCertificates.AsNoTracking().AnyAsync() && !await db.MstSalesManTypeCertificates.AsNoTracking().AnyAsync(x => x.DepartmentCode == dept && x.SMType == smType && x.CertificateCode == certCode))
                throw new CarDomainException("ErrHTC.MstSalesManCertificateImportHQ_MstSalesManTypeCertificateNotExist", $"Loại chứng chỉ '{dept}/{smType}/{certCode}' không tồn tại.");
            var hasSm = await db.MstSalesMen.AsNoTracking().AnyAsync();
            var parent = await db.MstSalesMen.FirstOrDefaultAsync(x => x.SMCode == smCode);
            if (hasSm && parent == null)
                throw new CarDomainException("ErrHTC.MstSalesManCertificateImportHQ_MstSalesManNotExist", $"Nhân sự '{smCode}' không tồn tại.");

            var e = new MstSalesManCertificate
            {
                MstSalesManId = parent?.Id,
                SMCerNo = cerNo,
                SMCode = smCode,
                SMHyundaiCode = req.SMHyundaiCode?.Trim() ?? parent?.SMHyundaiCode,
                SMName = req.SMName?.Trim() ?? parent?.SMName,
                DepartmentCode = dept,
                SMType = smType,
                DealerCode = req.DealerCode?.Trim() ?? parent?.DealerCode,
                CertificateCode = certCode,
                CertificateName = req.CertificateName?.Trim(),
                EffStartCertificate = req.EffStartCertificate.Value.Date,
                EffEndCertificate = req.EffEndCertificate?.Date,
                Remark = req.Remark?.Trim(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = user,
                LogLUDateTime = DateTime.UtcNow,
                LogLUBy = user
            };
            db.MstSalesManCertificates.Add(e);
            await db.SaveChangesAsync();

            if (parent != null)
            {
                var latestCert = await db.MstSalesManCertificates.AsNoTracking()
                    .Where(c => c.SMCode == smCode)
                    .OrderByDescending(c => c.EffStartCertificate)
                    .ThenByDescending(c => c.Id)
                    .Select(c => c.CertificateCode)
                    .FirstOrDefaultAsync();
                if (!string.IsNullOrEmpty(latestCert))
                {
                    parent.CertificateCode = latestCert;
                    parent.LogLUDateTime = DateTime.UtcNow;
                    parent.LogLUBy = user;
                    await db.SaveChangesAsync();
                }
            }
            return e;
        });
    }
    public async Task<MstSalesManCertificate> UpdateAsync(string smCerNo, MstSalesManCertificateUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(smCerNo, "ErrHTC.MstSalesManCertificateUpdateHQ_SMCerNoNullOrEmpty", "SMCerNo không được rỗng.");
        var e = await db.MstSalesManCertificates.FirstOrDefaultAsync(x => x.SMCerNo == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstSalesManCertificateNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SMCode is not null) e.SMCode = Wave17Guard.RequireKey(req.SMCode, "ErrHTC.MstSalesManCertificateUpdateHQ_SMCodeNullOrEmpty", "SMCode không được rỗng.");
        if (req.SMHyundaiCode is not null) e.SMHyundaiCode = req.SMHyundaiCode.Trim();
        if (req.SMName is not null) e.SMName = req.SMName.Trim();
        if (req.DepartmentCode is not null) e.DepartmentCode = Wave17Guard.RequireKey(req.DepartmentCode, "ErrHTC.MstSalesManCertificateUpdateHQ_DepartmentCodeNullOrEmpty", "DepartmentCode không được rỗng.");
        if (req.SMType is not null) e.SMType = Wave17Guard.RequireKey(req.SMType, "ErrHTC.MstSalesManCertificateUpdateHQ_SMTypeNullOrEmpty", "SMType không được rỗng.");
        if (req.DealerCode is not null) e.DealerCode = req.DealerCode.Trim();
        if (req.CertificateCode is not null) e.CertificateCode = Wave17Guard.RequireKey(req.CertificateCode, "ErrHTC.MstSalesManCertificateUpdateHQ_CertificateCodeNullOrEmpty", "CertificateCode không được rỗng.");
        if (req.CertificateName is not null) e.CertificateName = req.CertificateName.Trim();
        if (req.EffStartCertificate.HasValue) e.EffStartCertificate = req.EffStartCertificate.Value.Date;
        if (req.EffEndCertificate.HasValue) e.EffEndCertificate = req.EffEndCertificate.Value.Date;
        if (e.EffStartCertificate.HasValue && e.EffEndCertificate.HasValue && e.EffStartCertificate.Value.Date >= e.EffEndCertificate.Value.Date)
            throw new CarDomainException("ErrHTC.MstSalesManCertificateUpdateHQ_EffCertificateInvalid", "EffStartCertificate phải nhỏ hơn EffEndCertificate.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        e.UpdateDateTime = DateTime.UtcNow; e.UpdateBy = user; e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string smCerNo)
    {
        var k = Wave17Guard.RequireKey(smCerNo, "ErrHTC.MstSalesManCertificateDeleteHQ_SMCerNoNullOrEmpty", "SMCerNo không được rỗng.");
        var e = await db.MstSalesManCertificates.FirstOrDefaultAsync(x => x.SMCerNo == k);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstSalesManCertificateNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstSalesManCertificates.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSalesManCertificateFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SalesManCertificate", ["Số CC", "Mã NV", "Tên NV", "Phòng ban", "Loại NV", "Mã CC", "Từ ngày", "Đến ngày"], res.Items, x => [x.SMCerNo, x.SMCode, x.SMName, x.DepartmentCode, x.SMType, x.CertificateCode, x.EffStartCertificate?.ToString("yyyy-MM-dd"), x.EffEndCertificate?.ToString("yyyy-MM-dd")]);
    }
}

// 21. MstSalesManType
public class MstSalesManTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSalesManTypeCreateReq { public string DepartmentCode { get; set; } = ""; public string SMType { get; set; } = ""; public string SMTypeName { get; set; } = ""; public string? FlagEmail { get; set; } = "0"; public string? FlagActive { get; set; } = "1"; }
public class MstSalesManTypeUpdateReq { public string? SMTypeName { get; set; } public string? FlagEmail { get; set; } public string? FlagActive { get; set; } }
public interface IMstSalesManTypeService
{
    Task<PagedResult<MstSalesManType>> SearchAsync(MstSalesManTypeFilter f);
    Task<List<MstSalesManType>> GetAllActiveAsync();
    Task<MstSalesManType?> GetByCodeAsync(string departmentCode, string smType);
    Task<MstSalesManType?> GetByIdAsync(int id);
    Task<MstSalesManType> CreateAsync(MstSalesManTypeCreateReq req, string user);
    Task<MstSalesManType> UpdateAsync(string departmentCode, string smType, MstSalesManTypeUpdateReq req, string user);
    Task DeleteAsync(string departmentCode, string smType);
    Task<byte[]> ExportAsync(MstSalesManTypeFilter f);
}
public class MstSalesManTypeService(AppDbContext db) : IMstSalesManTypeService
{
    public async Task<PagedResult<MstSalesManType>> SearchAsync(MstSalesManTypeFilter f)
    {
        var q = db.MstSalesManTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DepartmentCode, pat, "\\") || EF.Functions.Like(x.SMType, pat, "\\") || EF.Functions.Like(x.SMTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DepartmentCode).ThenBy(x => x.SMType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesManType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstSalesManType>> GetAllActiveAsync()
        => await db.MstSalesManTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DepartmentCode).ThenBy(x => x.SMType).ToListAsync();
    public async Task<MstSalesManType?> GetByCodeAsync(string departmentCode, string smType)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManType_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManType_Get", "SMType không được rỗng.");
        return await db.MstSalesManTypes.AsNoTracking().FirstOrDefaultAsync(x => x.DepartmentCode == d && x.SMType == s);
    }
    public async Task<MstSalesManType?> GetByIdAsync(int id) => await db.MstSalesManTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSalesManType> CreateAsync(MstSalesManTypeCreateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(req.DepartmentCode, "ErridNDMSSales.Mst_SalesManType_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(req.SMType, "ErridNDMSSales.Mst_SalesManType_Get", "SMType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.SMTypeName, "ErridNDMSSales.Mst_SalesManType_Get", "SMTypeName không được rỗng.");
        var fe = Wave17Guard.Flag01(req.FlagEmail, "0", "ErrHTC.CommonAppData_InvalidFlagActiveMstSalesManTypeNotMatch", "FlagEmail");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.CommonAppData_InvalidFlagActiveMstSalesManTypeNotMatch", "FlagActive");
        if (await db.MstSalesManTypes.AsNoTracking().AnyAsync(x => x.DepartmentCode == d && x.SMType == s))
            throw new CarDomainException("ErrHTC.CommonAppData_MstSalesManTypeExist", $"'{d}/{s}' đã tồn tại.", 409);
        var e = new MstSalesManType { DepartmentCode = d, SMType = s, SMTypeName = name, FlagEmail = fe, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstSalesManTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSalesManType> UpdateAsync(string departmentCode, string smType, MstSalesManTypeUpdateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManType_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManType_Get", "SMType không được rỗng.");
        var e = await db.MstSalesManTypes.FirstOrDefaultAsync(x => x.DepartmentCode == d && x.SMType == s);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstSalesManTypeNotFound", $"Không tìm thấy '{d}/{s}'.", 404);
        if (req.SMTypeName is not null) e.SMTypeName = Wave17Guard.RequireKey(req.SMTypeName, "ErridNDMSSales.Mst_SalesManType_Get", "SMTypeName không được rỗng.");
        if (req.FlagEmail is not null) e.FlagEmail = Wave17Guard.RequireFlag01(req.FlagEmail, "ErrHTC.CommonAppData_InvalidFlagActiveMstSalesManTypeNotMatch", "FlagEmail");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.CommonAppData_InvalidFlagActiveMstSalesManTypeNotMatch", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string departmentCode, string smType)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManType_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManType_Get", "SMType không được rỗng.");
        var e = await db.MstSalesManTypes.FirstOrDefaultAsync(x => x.DepartmentCode == d && x.SMType == s);
        if (e == null) throw new CarDomainException("ErrHTC.CommonAppData_MstSalesManTypeNotFound", $"Không tìm thấy '{d}/{s}'.", 404);
        db.MstSalesManTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSalesManTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SalesManType", ["Phòng ban", "Loại NV", "Tên loại NV", "Nhận Email", "Hoạt động"], res.Items, x => [x.DepartmentCode, x.SMType, x.SMTypeName, x.FlagEmail, x.FlagActive]);
    }
}

// 22. MstSalesManTypeCertificate
public class MstSalesManTypeCertificateFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSalesManTypeCertificateCreateReq { public string DepartmentCode { get; set; } = ""; public string SMType { get; set; } = ""; public string CertificateCode { get; set; } = ""; public string CertificateName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstSalesManTypeCertificateUpdateReq { public string? CertificateName { get; set; } public string? FlagActive { get; set; } }
public interface IMstSalesManTypeCertificateService
{
    Task<PagedResult<MstSalesManTypeCertificate>> SearchAsync(MstSalesManTypeCertificateFilter f);
    Task<List<MstSalesManTypeCertificate>> GetAllActiveAsync();
    Task<List<MstSalesManTypeCertificate>> GetActiveByDepartmentCodeSMTypeAsync(string departmentCode, string smType);
    Task<MstSalesManTypeCertificate?> GetByCodeAsync(string departmentCode, string smType, string certificateCode);
    Task<MstSalesManTypeCertificate?> GetByIdAsync(int id);
    Task<MstSalesManTypeCertificate> CreateAsync(MstSalesManTypeCertificateCreateReq req, string user);
    Task<MstSalesManTypeCertificate> UpdateAsync(string departmentCode, string smType, string certificateCode, MstSalesManTypeCertificateUpdateReq req, string user);
    Task DeleteAsync(string departmentCode, string smType, string certificateCode);
    Task<byte[]> ExportAsync(MstSalesManTypeCertificateFilter f);
}
public class MstSalesManTypeCertificateService(AppDbContext db) : IMstSalesManTypeCertificateService
{
    public async Task<PagedResult<MstSalesManTypeCertificate>> SearchAsync(MstSalesManTypeCertificateFilter f)
    {
        var q = db.MstSalesManTypeCertificates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DepartmentCode, pat, "\\") || EF.Functions.Like(x.SMType, pat, "\\") || EF.Functions.Like(x.CertificateCode, pat, "\\") || EF.Functions.Like(x.CertificateName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DepartmentCode).ThenBy(x => x.SMType).ThenBy(x => x.CertificateCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesManTypeCertificate>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstSalesManTypeCertificate>> GetAllActiveAsync()
        => await db.MstSalesManTypeCertificates.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CertificateCode).ToListAsync();
    public async Task<List<MstSalesManTypeCertificate>> GetActiveByDepartmentCodeSMTypeAsync(string departmentCode, string smType)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_GetActiveByDepartmentCodeSMType_InvalidKeyInput", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManTypeCertificate_GetActiveByDepartmentCodeSMType_InvalidKeyInput", "SMType không được rỗng.");
        return await db.MstSalesManTypeCertificates.AsNoTracking().Where(x => x.FlagActive == "1" && x.DepartmentCode == d && x.SMType == s).OrderBy(x => x.CertificateCode).ToListAsync();
    }
    public async Task<MstSalesManTypeCertificate?> GetByCodeAsync(string departmentCode, string smType, string certificateCode)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "SMType không được rỗng.");
        var c = Wave17Guard.RequireKey(certificateCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "CertificateCode không được rỗng.");
        return await db.MstSalesManTypeCertificates.AsNoTracking().FirstOrDefaultAsync(x => x.DepartmentCode == d && x.SMType == s && x.CertificateCode == c);
    }
    public async Task<MstSalesManTypeCertificate?> GetByIdAsync(int id) => await db.MstSalesManTypeCertificates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSalesManTypeCertificate> CreateAsync(MstSalesManTypeCertificateCreateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(req.DepartmentCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_GetActiveByDepartmentCodeSMType_InvalidKeyInput", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(req.SMType, "ErridNDMSSales.Mst_SalesManTypeCertificate_GetActiveByDepartmentCodeSMType_InvalidKeyInput", "SMType không được rỗng.");
        var c = Wave17Guard.RequireKey(req.CertificateCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "CertificateCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.CertificateName, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "CertificateName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "FlagActive");
        if (await db.MstSalesManTypeCertificates.AsNoTracking().AnyAsync(x => x.DepartmentCode == d && x.SMType == s && x.CertificateCode == c))
            throw new CarDomainException("ErrHTC.MstSalesManCertificateImportHQ_MstSalesManTypeCertificateNotExist", $"'{d}/{s}/{c}' đã tồn tại.", 409);
        var e = new MstSalesManTypeCertificate { DepartmentCode = d, SMType = s, CertificateCode = c, CertificateName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstSalesManTypeCertificates.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSalesManTypeCertificate> UpdateAsync(string departmentCode, string smType, string certificateCode, MstSalesManTypeCertificateUpdateReq req, string user)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "SMType không được rỗng.");
        var c = Wave17Guard.RequireKey(certificateCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "CertificateCode không được rỗng.");
        var e = await db.MstSalesManTypeCertificates.FirstOrDefaultAsync(x => x.DepartmentCode == d && x.SMType == s && x.CertificateCode == c);
        if (e == null) throw new CarDomainException("ErrHTC.MstSalesManCertificateImportHQ_MstSalesManTypeCertificateNotExist", $"Không tìm thấy '{d}/{s}/{c}'.", 404);
        if (req.CertificateName is not null) e.CertificateName = Wave17Guard.RequireKey(req.CertificateName, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "CertificateName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string departmentCode, string smType, string certificateCode)
    {
        var d = Wave17Guard.RequireKey(departmentCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "DepartmentCode không được rỗng.");
        var s = Wave17Guard.RequireKey(smType, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "SMType không được rỗng.");
        var c = Wave17Guard.RequireKey(certificateCode, "ErridNDMSSales.Mst_SalesManTypeCertificate_Get", "CertificateCode không được rỗng.");
        var e = await db.MstSalesManTypeCertificates.FirstOrDefaultAsync(x => x.DepartmentCode == d && x.SMType == s && x.CertificateCode == c);
        if (e == null) throw new CarDomainException("ErrHTC.MstSalesManCertificateImportHQ_MstSalesManTypeCertificateNotExist", $"Không tìm thấy '{d}/{s}/{c}'.", 404);
        db.MstSalesManTypeCertificates.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSalesManTypeCertificateFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SalesManTypeCertificate", ["Phòng ban", "Loại NV", "Mã CC", "Tên CC", "Hoạt động"], res.Items, x => [x.DepartmentCode, x.SMType, x.CertificateCode, x.CertificateName, x.FlagActive]);
    }
}

// 23. MstSalesOrderType
public class MstSalesOrderTypeFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSalesOrderTypeCreateReq { public string SOType { get; set; } = ""; public string SOTypeName { get; set; } = ""; }
public class MstSalesOrderTypeUpdateReq { public string? SOTypeName { get; set; } }
public interface IMstSalesOrderTypeService
{
    Task<PagedResult<MstSalesOrderType>> SearchAsync(MstSalesOrderTypeFilter f);
    Task<List<MstSalesOrderType>> GetAllActiveAsync();
    Task<MstSalesOrderType?> GetByCodeAsync(string code);
    Task<MstSalesOrderType?> GetByIdAsync(int id);
    Task<MstSalesOrderType> CreateAsync(MstSalesOrderTypeCreateReq req, string user);
    Task<MstSalesOrderType> UpdateAsync(string code, MstSalesOrderTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstSalesOrderTypeFilter f);
}
public class MstSalesOrderTypeService(AppDbContext db) : IMstSalesOrderTypeService
{
    public async Task<PagedResult<MstSalesOrderType>> SearchAsync(MstSalesOrderTypeFilter f)
    {
        var q = db.MstSalesOrderTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SOType, pat, "\\") || EF.Functions.Like(x.SOTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SOType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesOrderType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstSalesOrderType>> GetAllActiveAsync() => await db.MstSalesOrderTypes.AsNoTracking().OrderBy(x => x.SOType).ToListAsync();
    public async Task<MstSalesOrderType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SalesOrderType_GetBySOType_InvalidKeyInput", "SOType không được rỗng.");
        return await db.MstSalesOrderTypes.AsNoTracking().FirstOrDefaultAsync(x => x.SOType == k);
    }
    public async Task<MstSalesOrderType?> GetByIdAsync(int id) => await db.MstSalesOrderTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSalesOrderType> CreateAsync(MstSalesOrderTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SOType, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidSOType", "SOType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.SOTypeName, "ErridNDMSSales.Mst_SalesOrderType_Create_InvalidSOTypeName", "SOTypeName không được rỗng.");
        if (await db.MstSalesOrderTypes.AsNoTracking().AnyAsync(x => x.SOType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeExist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstSalesOrderType { SOType = k, SOTypeName = name, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstSalesOrderTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSalesOrderType> UpdateAsync(string code, MstSalesOrderTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SalesOrderType_Update_InvalidInput", "SOType không được rỗng.");
        var e = await db.MstSalesOrderTypes.FirstOrDefaultAsync(x => x.SOType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SOTypeName is not null) e.SOTypeName = Wave17Guard.RequireKey(req.SOTypeName, "ErridNDMSSales.Mst_SalesOrderType_Update_InvalidSOTypeName", "SOTypeName không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SalesOrderType_Delete_InvalidKeyInput", "SOType không được rỗng.");
        var e = await db.MstSalesOrderTypes.FirstOrDefaultAsync(x => x.SOType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SalesOrderType_CheckDB_SOTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstSalesOrderTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSalesOrderTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SalesOrderType", ["Mã loại ĐH", "Tên loại ĐH"], res.Items, x => [x.SOType, x.SOTypeName]);
    }
}

// 24. MstSalesPolicy
public class MstSalesPolicyFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSalesPolicyCreateReq { public string SPCode { get; set; } = ""; public string SPName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; public string? SOP_P01 { get; set; } public string? SOP_P02 { get; set; } public string? SOP_P03 { get; set; } public string? SOP_P11 { get; set; } public string? SOP_P12 { get; set; } public string? SOP_P13 { get; set; } public string? SOU_P01 { get; set; } public string? SOU_P02 { get; set; } public string? SOU_P03 { get; set; } public string? SOU_P11 { get; set; } public string? SOU_P12 { get; set; } public string? SOU_P13 { get; set; } }
public class MstSalesPolicyUpdateReq { public string? SPName { get; set; } public string? FlagActive { get; set; } public string? SOP_P01 { get; set; } public string? SOP_P02 { get; set; } public string? SOP_P03 { get; set; } public string? SOP_P11 { get; set; } public string? SOP_P12 { get; set; } public string? SOP_P13 { get; set; } public string? SOU_P01 { get; set; } public string? SOU_P02 { get; set; } public string? SOU_P03 { get; set; } public string? SOU_P11 { get; set; } public string? SOU_P12 { get; set; } public string? SOU_P13 { get; set; } }
public interface IMstSalesPolicyService
{
    Task<PagedResult<MstSalesPolicy>> SearchAsync(MstSalesPolicyFilter f);
    Task<List<MstSalesPolicy>> GetAllActiveAsync();
    Task<List<MstSalesPolicy>> GetListSPCodeAsync();
    Task<MstSalesPolicy?> GetByCodeAsync(string code);
    Task<MstSalesPolicy?> GetByIdAsync(int id);
    Task<MstSalesPolicy> CreateAsync(MstSalesPolicyCreateReq req, string user);
    Task<MstSalesPolicy> UpdateAsync(string code, MstSalesPolicyUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstSalesPolicyFilter f);
}
public class MstSalesPolicyService(AppDbContext db) : IMstSalesPolicyService
{
    private static readonly string[] OrderPolicyCodes = ["CSC", "DLM", "KCK", "CCK", "NG"];
    public async Task<PagedResult<MstSalesPolicy>> SearchAsync(MstSalesPolicyFilter f)
    {
        var q = db.MstSalesPolicys.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SPCode, pat, "\\") || EF.Functions.Like(x.SPName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SPCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesPolicy>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstSalesPolicy>> GetAllActiveAsync()
        => await db.MstSalesPolicys.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.SPCode).ToListAsync();
    public async Task<List<MstSalesPolicy>> GetListSPCodeAsync()
        => await db.MstSalesPolicys.AsNoTracking().Where(x => x.FlagActive == "1" && OrderPolicyCodes.Contains(x.SPCode)).OrderBy(x => x.SPCode).ToListAsync();
    public async Task<MstSalesPolicy?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SalesPolicy_Get", "SPCode không được rỗng.");
        return await db.MstSalesPolicys.AsNoTracking().FirstOrDefaultAsync(x => x.SPCode == k);
    }
    public async Task<MstSalesPolicy?> GetByIdAsync(int id) => await db.MstSalesPolicys.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSalesPolicy> CreateAsync(MstSalesPolicyCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SPCode, "ErridNDMSSales.Mst_SalesPolicy_Get", "SPCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.SPName, "ErridNDMSSales.Mst_SalesPolicy_Get", "SPName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_SalesPolicy_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstSalesPolicys.AsNoTracking().AnyAsync(x => x.SPCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesPolicy_CheckDB_SPCodeExist", $"Chính sách '{k}' đã tồn tại.", 409);
        var e = new MstSalesPolicy
        {
            SPCode = k, SPName = name, FlagActive = fa,
            SOP_P01 = req.SOP_P01?.Trim(), SOP_P02 = req.SOP_P02?.Trim(), SOP_P03 = req.SOP_P03?.Trim(),
            SOP_P11 = req.SOP_P11?.Trim(), SOP_P12 = req.SOP_P12?.Trim(), SOP_P13 = req.SOP_P13?.Trim(),
            SOU_P01 = req.SOU_P01?.Trim(), SOU_P02 = req.SOU_P02?.Trim(), SOU_P03 = req.SOU_P03?.Trim(),
            SOU_P11 = req.SOU_P11?.Trim(), SOU_P12 = req.SOU_P12?.Trim(), SOU_P13 = req.SOU_P13?.Trim(),
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstSalesPolicys.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSalesPolicy> UpdateAsync(string code, MstSalesPolicyUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SalesPolicy_Get", "SPCode không được rỗng.");
        var e = await db.MstSalesPolicys.FirstOrDefaultAsync(x => x.SPCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SalesPolicy_CheckDB_SPCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SPName is not null) e.SPName = Wave17Guard.RequireKey(req.SPName, "ErridNDMSSales.Mst_SalesPolicy_Get", "SPName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_SalesPolicy_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (req.SOP_P01 is not null) e.SOP_P01 = req.SOP_P01.Trim();
        if (req.SOP_P02 is not null) e.SOP_P02 = req.SOP_P02.Trim();
        if (req.SOP_P03 is not null) e.SOP_P03 = req.SOP_P03.Trim();
        if (req.SOP_P11 is not null) e.SOP_P11 = req.SOP_P11.Trim();
        if (req.SOP_P12 is not null) e.SOP_P12 = req.SOP_P12.Trim();
        if (req.SOP_P13 is not null) e.SOP_P13 = req.SOP_P13.Trim();
        if (req.SOU_P01 is not null) e.SOU_P01 = req.SOU_P01.Trim();
        if (req.SOU_P02 is not null) e.SOU_P02 = req.SOU_P02.Trim();
        if (req.SOU_P03 is not null) e.SOU_P03 = req.SOU_P03.Trim();
        if (req.SOU_P11 is not null) e.SOU_P11 = req.SOU_P11.Trim();
        if (req.SOU_P12 is not null) e.SOU_P12 = req.SOU_P12.Trim();
        if (req.SOU_P13 is not null) e.SOU_P13 = req.SOU_P13.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SalesPolicy_Get", "SPCode không được rỗng.");
        var e = await db.MstSalesPolicys.FirstOrDefaultAsync(x => x.SPCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SalesPolicy_CheckDB_SPCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstSalesPolicys.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSalesPolicyFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SalesPolicy", ["Mã CS", "Tên chính sách", "SOP_P01", "SOP_P02", "SOU_P01", "Hoạt động"], res.Items, x => [x.SPCode, x.SPName, x.SOP_P01, x.SOP_P02, x.SOU_P01, x.FlagActive]);
    }
}

// 25. MstSettingRunJob
public class MstSettingRunJobFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSettingRunJobCreateReq { public string JobCode { get; set; } = ""; public string JobName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstSettingRunJobUpdateReq { public string? JobName { get; set; } public string? FlagActive { get; set; } }
public interface IMstSettingRunJobService
{
    Task<PagedResult<MstSettingRunJob>> SearchAsync(MstSettingRunJobFilter f);
    Task<List<MstSettingRunJob>> GetAllAsync();
    Task<MstSettingRunJob?> GetByCodeAsync(string code);
    Task<MstSettingRunJob?> GetByIdAsync(int id);
    Task<MstSettingRunJob> CreateAsync(MstSettingRunJobCreateReq req, string user);
    Task<MstSettingRunJob> UpdateAsync(string code, MstSettingRunJobUpdateReq req, string user);
    Task<MstSettingRunJob> SaveFlagAsync(string flagActive, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstSettingRunJobFilter f);
}
public class MstSettingRunJobService(AppDbContext db) : IMstSettingRunJobService
{
    public async Task<PagedResult<MstSettingRunJob>> SearchAsync(MstSettingRunJobFilter f)
    {
        var q = db.MstSettingRunJobs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.JobCode, pat, "\\") || EF.Functions.Like(x.JobName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.JobCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSettingRunJob>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstSettingRunJob>> GetAllAsync() => await db.MstSettingRunJobs.AsNoTracking().OrderBy(x => x.JobCode).ToListAsync();
    public async Task<MstSettingRunJob?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_SettingRunJob_Get", "JobCode không được rỗng.");
        return await db.MstSettingRunJobs.AsNoTracking().FirstOrDefaultAsync(x => x.JobCode == k);
    }
    public async Task<MstSettingRunJob?> GetByIdAsync(int id) => await db.MstSettingRunJobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSettingRunJob> CreateAsync(MstSettingRunJobCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.JobCode, "ErrHTC.Mst_SettingRunJob_Save", "JobCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.JobName, "ErrHTC.Mst_SettingRunJob_Save", "JobName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErrHTC.Mst_SettingRunJob_CheckDB_StatusNotMatched", "FlagActive");
        if (await db.MstSettingRunJobs.AsNoTracking().AnyAsync(x => x.JobCode == k))
            throw new CarDomainException("ErrHTC.Mst_SettingRunJob_CheckDB_JobCodeExist", $"Job '{k}' đã tồn tại.", 409);
        var e = new MstSettingRunJob { JobCode = k, JobName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstSettingRunJobs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSettingRunJob> UpdateAsync(string code, MstSettingRunJobUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_SettingRunJob_Save", "JobCode không được rỗng.");
        var e = await db.MstSettingRunJobs.FirstOrDefaultAsync(x => x.JobCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_SettingRunJob_CheckDB_JobCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.JobName is not null) e.JobName = Wave17Guard.RequireKey(req.JobName, "ErrHTC.Mst_SettingRunJob_Save", "JobName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErrHTC.Mst_SettingRunJob_CheckDB_StatusNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSettingRunJob> SaveFlagAsync(string flagActive, string user)
    {
        var fa = Wave17Guard.RequireFlag01(flagActive, "ErrHTC.Mst_SettingRunJob_CheckDB_StatusNotMatched", "FlagActive");
        var e = await db.MstSettingRunJobs.OrderBy(x => x.Id).FirstOrDefaultAsync();
        if (e == null) throw new CarDomainException("ErrHTC.Mst_SettingRunJob_Save_Input_Mst_SettingRunJobTblNotFound", "Chưa có cấu hình Job.", 404);
        e.FlagActive = fa; e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrHTC.Mst_SettingRunJob_Save", "JobCode không được rỗng.");
        var e = await db.MstSettingRunJobs.FirstOrDefaultAsync(x => x.JobCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_SettingRunJob_CheckDB_JobCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstSettingRunJobs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSettingRunJobFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SettingRunJob", ["Mã Job", "Tên Job", "Hoạt động"], res.Items, x => [x.JobCode, x.JobName, x.FlagActive]);
    }
}

// 26. MstSourceInvoice
public class MstSourceInvoiceFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstSourceInvoiceCreateReq { public string SourceInvoiceCode { get; set; } = ""; public string? NetworkID { get; set; } public string SourceInvoiceName { get; set; } = ""; public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstSourceInvoiceUpdateReq { public string? NetworkID { get; set; } public string? SourceInvoiceName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstSourceInvoiceService
{
    Task<PagedResult<MstSourceInvoice>> SearchAsync(MstSourceInvoiceFilter f);
    Task<List<MstSourceInvoice>> GetAllActiveAsync();
    Task<MstSourceInvoice?> GetByCodeAsync(string code);
    Task<MstSourceInvoice?> GetByIdAsync(int id);
    Task<MstSourceInvoice> CreateAsync(MstSourceInvoiceCreateReq req, string user);
    Task<MstSourceInvoice> UpdateAsync(string code, MstSourceInvoiceUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstSourceInvoiceFilter f);
}
public class MstSourceInvoiceService(AppDbContext db) : IMstSourceInvoiceService
{
    public async Task<PagedResult<MstSourceInvoice>> SearchAsync(MstSourceInvoiceFilter f)
    {
        var q = db.MstSourceInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SourceInvoiceCode, pat, "\\") || EF.Functions.Like(x.SourceInvoiceName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SourceInvoiceCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstSourceInvoice>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstSourceInvoice>> GetAllActiveAsync()
        => await db.MstSourceInvoices.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.SourceInvoiceCode).ToListAsync();
    public async Task<MstSourceInvoice?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SourceInvoice_Get", "SourceInvoiceCode không được rỗng.");
        return await db.MstSourceInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.SourceInvoiceCode == k);
    }
    public async Task<MstSourceInvoice?> GetByIdAsync(int id) => await db.MstSourceInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstSourceInvoice> CreateAsync(MstSourceInvoiceCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SourceInvoiceCode, "ErridNDMSSales.Mst_SourceInvoice_Get", "SourceInvoiceCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.SourceInvoiceName, "ErridNDMSSales.Mst_SourceInvoice_Get", "SourceInvoiceName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_SourceInvoice_CheckDB_FlagActiveNotMatch", "FlagActive");
        if (await db.MstSourceInvoices.AsNoTracking().AnyAsync(x => x.SourceInvoiceCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_SourceInvoice_CheckDB_SourceInvoiceNotExist", $"Nguồn '{k}' đã tồn tại.", 409);
        var e = new MstSourceInvoice { SourceInvoiceCode = k, NetworkID = req.NetworkID?.Trim(), SourceInvoiceName = name, Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstSourceInvoices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstSourceInvoice> UpdateAsync(string code, MstSourceInvoiceUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SourceInvoice_Get", "SourceInvoiceCode không được rỗng.");
        var e = await db.MstSourceInvoices.FirstOrDefaultAsync(x => x.SourceInvoiceCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SourceInvoice_CheckDB_SourceInvoiceNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.NetworkID is not null) e.NetworkID = req.NetworkID.Trim();
        if (req.SourceInvoiceName is not null) e.SourceInvoiceName = Wave17Guard.RequireKey(req.SourceInvoiceName, "ErridNDMSSales.Mst_SourceInvoice_Get", "SourceInvoiceName không được rỗng.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_SourceInvoice_CheckDB_FlagActiveNotMatch", "FlagActive");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_SourceInvoice_Get", "SourceInvoiceCode không được rỗng.");
        var e = await db.MstSourceInvoices.FirstOrDefaultAsync(x => x.SourceInvoiceCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_SourceInvoice_CheckDB_SourceInvoiceNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstSourceInvoices.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstSourceInvoiceFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_SourceInvoice", ["Mã nguồn", "NetworkID", "Tên nguồn", "Ghi chú", "Hoạt động"], res.Items, x => [x.SourceInvoiceCode, x.NetworkID, x.SourceInvoiceName, x.Remark, x.FlagActive]);
    }
}

// 27. MstStorage
public class MstStorageFilter { public string? KeyWord { get; set; } public string? StorageType { get; set; } public string? FlagInventoryCost { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstStorageCreateReq { public string StorageCode { get; set; } = ""; public string StorageName { get; set; } = ""; public string ProvinceCode { get; set; } = ""; public string? StorageAddress { get; set; } public string StorageType { get; set; } = ""; public string? FlagInventoryCost { get; set; } = "0"; }
public class MstStorageUpdateReq { public string? StorageName { get; set; } public string? StorageAddress { get; set; } public string? ProvinceCode { get; set; } public string? StorageType { get; set; } public string? FlagInventoryCost { get; set; } }
public interface IMstStorageService
{
    Task<PagedResult<MstStorage>> SearchAsync(MstStorageFilter f);
    Task<List<MstStorage>> GetAllActiveAsync();
    Task<List<MstStorage>> GetByStorageTypeAsync(string storageType);
    Task<MstStorage?> GetByCodeAsync(string code);
    Task<MstStorage?> GetByIdAsync(int id);
    Task<MstStorage> CreateAsync(MstStorageCreateReq req, string user);
    Task<MstStorage> UpdateAsync(string code, MstStorageUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstStorageFilter f);
}
public class MstStorageService(AppDbContext db) : IMstStorageService
{
    public async Task<PagedResult<MstStorage>> SearchAsync(MstStorageFilter f)
    {
        var q = db.MstStorages.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.StorageCode, pat, "\\") || EF.Functions.Like(x.StorageName, pat, "\\") || EF.Functions.Like(x.ProvinceCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.StorageType)) q = q.Where(x => x.StorageType == f.StorageType.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagInventoryCost)) q = q.Where(x => x.FlagInventoryCost == f.FlagInventoryCost.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.StorageCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstStorage>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstStorage>> GetAllActiveAsync() => await db.MstStorages.AsNoTracking().OrderBy(x => x.StorageCode).ToListAsync();
    public async Task<List<MstStorage>> GetByStorageTypeAsync(string storageType)
    {
        var t = Wave17Guard.RequireKey(storageType, "ErridNDMSSales.Mst_Storage_GetByStorageTypeInvalidStorageType", "StorageType không được rỗng.");
        return await db.MstStorages.AsNoTracking().Where(x => x.StorageType == t).OrderBy(x => x.StorageCode).ToListAsync();
    }
    public async Task<MstStorage?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Storage_GetByStorageCodeInvalidStorageCode", "StorageCode không được rỗng.");
        return await db.MstStorages.AsNoTracking().FirstOrDefaultAsync(x => x.StorageCode == k);
    }
    public async Task<MstStorage?> GetByIdAsync(int id) => await db.MstStorages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstStorage> CreateAsync(MstStorageCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.StorageCode, "ErridNDMSSales.Mst_Storage_Create_InvalidStorageCode", "StorageCode không được rỗng.");
        var prov = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_Storage_Create_InvalidProvinceCode", "ProvinceCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.StorageName, "ErridNDMSSales.Mst_Storage_Create_InvalidStorageName", "StorageName không được rỗng.");
        var stype = Wave17Guard.RequireKey(req.StorageType, "ErridNDMSSales.Mst_Storage_Create_InvalidStorageType", "StorageType không được rỗng.");
        var fic = Wave17Guard.Flag01(req.FlagInventoryCost, "0", "ErridNDMSSales.Mst_Storage_Create_InvalidFlagInventoryCost", "FlagInventoryCost");
        if (await db.MstStorages.AsNoTracking().AnyAsync(x => x.StorageCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_Storage_CheckDB_StorageExist", $"Kho '{k}' đã tồn tại.", 409);
        var e = new MstStorage
        {
            StorageCode = k, StorageName = name, ProvinceCode = prov, StorageAddress = req.StorageAddress?.Trim(),
            StorageType = stype, FlagInventoryCost = fic, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
        };
        db.MstStorages.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstStorage> UpdateAsync(string code, MstStorageUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Storage_Update_InvalidStorageCode", "StorageCode không được rỗng.");
        var e = await db.MstStorages.FirstOrDefaultAsync(x => x.StorageCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Storage_CheckDB_StorageNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.StorageName is not null) e.StorageName = Wave17Guard.RequireKey(req.StorageName, "ErridNDMSSales.Mst_Storage_Update_InvalidStorageName", "StorageName không được rỗng.");
        if (req.StorageAddress is not null) e.StorageAddress = req.StorageAddress.Trim();
        if (req.ProvinceCode is not null) e.ProvinceCode = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_Storage_Update_InvalidInput", "ProvinceCode không được rỗng.");
        if (req.StorageType is not null) e.StorageType = Wave17Guard.RequireKey(req.StorageType, "ErridNDMSSales.Mst_Storage_Update_InvalidInput", "StorageType không được rỗng.");
        if (req.FlagInventoryCost is not null) e.FlagInventoryCost = Wave17Guard.RequireFlag01(req.FlagInventoryCost, "ErridNDMSSales.Mst_Storage_Update_InvalidFlagInventoryCost", "FlagInventoryCost");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Storage_Delete_InvalidStorageCode", "StorageCode không được rỗng.");
        var e = await db.MstStorages.FirstOrDefaultAsync(x => x.StorageCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Storage_CheckDB_StorageNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstStorages.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstStorageFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Storage", ["Mã kho", "Tên kho", "Mã tỉnh", "Địa chỉ", "Loại kho", "Tính CP TCMS"], res.Items, x => [x.StorageCode, x.StorageName, x.ProvinceCode, x.StorageAddress, x.StorageType, x.FlagInventoryCost]);
    }
}
