using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// =====================================================================
// Wave 17 Turbo-A: 27 dịch vụ danh mục Mst* (100% Error code verbatim, LIKE "\\", partial PUT anti-wipe)
// =====================================================================

internal static class Wave17Guard
{
    public static string Flag01(string? raw, string defaultVal, string errCode, string fieldName)
    {
        var v = string.IsNullOrWhiteSpace(raw) ? defaultVal : raw.Trim();
        if (v != "1" && v != "0")
            throw new CarDomainException(errCode, $"{fieldName} phải là '1' hoặc '0'.");
        return v;
    }

    public static string RequireFlag01(string? raw, string errCode, string fieldName)
    {
        var v = (raw ?? "").Trim();
        if (v != "1" && v != "0")
            throw new CarDomainException(errCode, $"{fieldName} phải là '1' hoặc '0'.");
        return v;
    }

    public static string RequireKey(string? raw, string errCode, string msg)
    {
        var v = (raw ?? "").Trim();
        if (string.IsNullOrEmpty(v)) throw new CarDomainException(errCode, msg);
        return v;
    }
}

// 1. MstCustomerBase
public class MstCustomerBaseFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstCustomerBaseCreateReq { public string CustomerBaseCode { get; set; } = ""; public string CustomerBaseName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstCustomerBaseUpdateReq { public string? CustomerBaseName { get; set; } public string? FlagActive { get; set; } }
public interface IMstCustomerBaseService
{
    Task<PagedResult<MstCustomerBase>> SearchAsync(MstCustomerBaseFilter f);
    Task<List<MstCustomerBase>> GetAllActiveAsync();
    Task<MstCustomerBase?> GetByCodeAsync(string code);
    Task<MstCustomerBase?> GetByIdAsync(int id);
    Task<MstCustomerBase> CreateAsync(MstCustomerBaseCreateReq req, string user);
    Task<MstCustomerBase> UpdateAsync(string code, MstCustomerBaseUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstCustomerBaseFilter f);
}
public class MstCustomerBaseService(AppDbContext db) : IMstCustomerBaseService
{
    public async Task<PagedResult<MstCustomerBase>> SearchAsync(MstCustomerBaseFilter f)
    {
        var q = db.MstCustomerBases.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CustomerBaseCode, pat, "\\") || EF.Functions.Like(x.CustomerBaseName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CustomerBaseCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCustomerBase>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstCustomerBase>> GetAllActiveAsync()
        => await db.MstCustomerBases.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CustomerBaseCode).ToListAsync();
    public async Task<MstCustomerBase?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_CustomerBase_GetByCode_InvalidCustomerBaseCode", "CustomerBaseCode không được rỗng.");
        return await db.MstCustomerBases.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerBaseCode == k);
    }
    public async Task<MstCustomerBase?> GetByIdAsync(int id) => await db.MstCustomerBases.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstCustomerBase> CreateAsync(MstCustomerBaseCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.CustomerBaseCode, "ErridNDMSSales.Mst_CustomerBase_Create_InvalidCustomerBaseCode", "CustomerBaseCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.CustomerBaseName, "ErridNDMSSales.Mst_CustomerBase_Create_InvalidInput", "CustomerBaseName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_CustomerBase_Create_InvalidInput", "FlagActive");
        if (await db.MstCustomerBases.AsNoTracking().AnyAsync(x => x.CustomerBaseCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_CustomerBase_CheckDB_CustomerBaseExist", $"Mã '{k}' đã tồn tại.", 409);
        var e = new MstCustomerBase { CustomerBaseCode = k, CustomerBaseName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLuBy = user };
        db.MstCustomerBases.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstCustomerBase> UpdateAsync(string code, MstCustomerBaseUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_CustomerBase_Update_InvalidCustomerBaseCode", "CustomerBaseCode không được rỗng.");
        var e = await db.MstCustomerBases.FirstOrDefaultAsync(x => x.CustomerBaseCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CustomerBase_CheckDB_CustomerBaseNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.CustomerBaseName is not null) e.CustomerBaseName = Wave17Guard.RequireKey(req.CustomerBaseName, "ErridNDMSSales.Mst_CustomerBase_Update_InvalidInput", "CustomerBaseName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_CustomerBase_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLuBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_CustomerBase_Delete_InvalidCustomerBaseCode", "CustomerBaseCode không được rỗng.");
        var e = await db.MstCustomerBases.FirstOrDefaultAsync(x => x.CustomerBaseCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CustomerBase_CheckDB_CustomerBaseNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCustomerBases.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstCustomerBaseFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CustomerBase", ["Mã", "Tên nhóm KH", "Hoạt động"], res.Items, x => [x.CustomerBaseCode, x.CustomerBaseName, x.FlagActive]);
    }
}

// 2. MstCustomerType
public class MstCustomerTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstCustomerTypeCreateReq { public string CustomerType { get; set; } = ""; public string CustomerTypeName { get; set; } = ""; public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstCustomerTypeUpdateReq { public string? CustomerTypeName { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstCustomerTypeService
{
    Task<PagedResult<MstCustomerType>> SearchAsync(MstCustomerTypeFilter f);
    Task<List<MstCustomerType>> GetAllActiveAsync();
    Task<MstCustomerType?> GetByCodeAsync(string code);
    Task<MstCustomerType?> GetByIdAsync(int id);
    Task<MstCustomerType> CreateAsync(MstCustomerTypeCreateReq req, string user);
    Task<MstCustomerType> UpdateAsync(string code, MstCustomerTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstCustomerTypeFilter f);
}
public class MstCustomerTypeService(AppDbContext db) : IMstCustomerTypeService
{
    public async Task<PagedResult<MstCustomerType>> SearchAsync(MstCustomerTypeFilter f)
    {
        var q = db.MstCustomerTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CustomerType, pat, "\\") || EF.Functions.Like(x.CustomerTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CustomerType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCustomerType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstCustomerType>> GetAllActiveAsync()
        => await db.MstCustomerTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CustomerType).ToListAsync();
    public async Task<MstCustomerType?> GetByCodeAsync(string code)
        => await db.MstCustomerTypes.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerType == (code ?? "").Trim());
    public async Task<MstCustomerType?> GetByIdAsync(int id) => await db.MstCustomerTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstCustomerType> CreateAsync(MstCustomerTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.CustomerType, "ErrProductCenter.Mst_CustomerType_Create_InvalidCustomerType", "CustomerType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.CustomerTypeName, "ErrProductCenter.Mst_CustomerType_Create_InvalidOrganName", "CustomerTypeName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_CustomerType_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstCustomerTypes.AsNoTracking().AnyAsync(x => x.CustomerType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_CustomerType_CheckDB_CustomerTypeExist", $"Loại KH '{k}' đã tồn tại.", 409);
        var e = new MstCustomerType { CustomerType = k, CustomerTypeName = name, Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstCustomerTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstCustomerType> UpdateAsync(string code, MstCustomerTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErrProductCenter.Mst_CustomerType_Update", "CustomerType không được rỗng.");
        var e = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.CustomerType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CustomerType_CheckDB_CustomerTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.CustomerTypeName is not null) e.CustomerTypeName = Wave17Guard.RequireKey(req.CustomerTypeName, "ErrProductCenter.Mst_CustomerType_UpdateX_InvalidOrganName", "CustomerTypeName không được rỗng.");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_CustomerType_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErrProductCenter.Mst_CustomerType_Delete", "CustomerType không được rỗng.");
        var e = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.CustomerType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CustomerType_CheckDB_CustomerTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCustomerTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstCustomerTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CustomerType", ["Loại KH", "Tên loại KH", "Ghi chú", "Hoạt động"], res.Items, x => [x.CustomerType, x.CustomerTypeName, x.Remark, x.FlagActive]);
    }
}

// 3. MstDealer
public class MstDealerFilter
{
    public string? KeyWord { get; set; }
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? FlagAutoLXX { get; set; }
    public string? FlagAutoMapVIN { get; set; }
    public string? FlagAutoSOAppr { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}
public class MstDealerCreateReq
{
    public string DealerCode { get; set; } = "";
    public string? DealerType { get; set; }
    public string? ProvinceCode { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string? AreaRootCode { get; set; }
    public string? AreaRootName { get; set; }
    public string? BUCode { get; set; }
    public string? BUPattern { get; set; }
    public string DealerName { get; set; } = "";
    public string? FlagDirect { get; set; } = "0";
    public string? FlagActive { get; set; } = "1";
    public string? DealerScale { get; set; }
    public string? DealerPhoneNo { get; set; }
    public string? DealerFaxNo { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? ShowroomAddress { get; set; }
    public string? GarageAddress { get; set; }
    public string? GaragePhoneNo { get; set; }
    public string? GarageFaxNo { get; set; }
    public string? DirectorName { get; set; }
    public string? DirectorPhoneNo { get; set; }
    public string? DirectorEmail { get; set; }
    public string? SalesManagerName { get; set; }
    public string? SalesManagerPhoneNo { get; set; }
    public string? SalesManagerEmail { get; set; }
    public string? GarageManagerName { get; set; }
    public string? GarageManagerPhoneNo { get; set; }
    public string? GarageManagerEmail { get; set; }
    public string? TaxCode { get; set; }
    public string? ContactName { get; set; }
    public string? Signer { get; set; }
    public string? SignerPosition { get; set; }
    public string? CtrNoSigner { get; set; }
    public string? CtrNoSignerPosition { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public string? Remark { get; set; }
    public string? DealerAddress01 { get; set; }
    public string? DealerAddress02 { get; set; }
    public string? DealerAddress03 { get; set; }
    public string? DealerAddress04 { get; set; }
    public string? DealerAddress05 { get; set; }
    public string? FlagTCG { get; set; } = "0";
    public string? FlagAutoLXX { get; set; } = "0";
    public string? FlagAutoMapVIN { get; set; } = "0";
    public string? FlagAutoSOAppr { get; set; } = "0";
}
public class MstDealerUpdateReq
{
    public string? DealerType { get; set; }
    public string? ProvinceCode { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string? AreaRootCode { get; set; }
    public string? AreaRootName { get; set; }
    public string? BUCode { get; set; }
    public string? BUPattern { get; set; }
    public string? DealerName { get; set; }
    public string? FlagDirect { get; set; }
    public string? FlagActive { get; set; }
    public string? DealerScale { get; set; }
    public string? DealerPhoneNo { get; set; }
    public string? DealerFaxNo { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? ShowroomAddress { get; set; }
    public string? GarageAddress { get; set; }
    public string? GaragePhoneNo { get; set; }
    public string? GarageFaxNo { get; set; }
    public string? DirectorName { get; set; }
    public string? DirectorPhoneNo { get; set; }
    public string? DirectorEmail { get; set; }
    public string? SalesManagerName { get; set; }
    public string? SalesManagerPhoneNo { get; set; }
    public string? SalesManagerEmail { get; set; }
    public string? GarageManagerName { get; set; }
    public string? GarageManagerPhoneNo { get; set; }
    public string? GarageManagerEmail { get; set; }
    public string? TaxCode { get; set; }
    public string? ContactName { get; set; }
    public string? Signer { get; set; }
    public string? SignerPosition { get; set; }
    public string? CtrNoSigner { get; set; }
    public string? CtrNoSignerPosition { get; set; }
    public string? HTCSTAFFINCHARGE { get; set; }
    public string? Remark { get; set; }
    public string? DealerAddress01 { get; set; }
    public string? DealerAddress02 { get; set; }
    public string? DealerAddress03 { get; set; }
    public string? DealerAddress04 { get; set; }
    public string? DealerAddress05 { get; set; }
    public string? FlagTCG { get; set; }
    public string? FlagAutoLXX { get; set; }
    public string? FlagAutoMapVIN { get; set; }
    public string? FlagAutoSOAppr { get; set; }
}
public interface IMstDealerService
{
    Task<PagedResult<MstDealer>> SearchAsync(MstDealerFilter f);
    Task<List<MstDealer>> GetAllActiveAsync();
    Task<MstDealer?> GetByCodeAsync(string code);
    Task<MstDealer?> GetByIdAsync(int id);
    Task<MstDealer> CreateAsync(MstDealerCreateReq req, string user);
    Task<MstDealer> UpdateAsync(string code, MstDealerUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDealerFilter f);
}
public class MstDealerService(AppDbContext db) : IMstDealerService
{
    public async Task<PagedResult<MstDealer>> SearchAsync(MstDealerFilter f)
    {
        var q = db.MstDealers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.DealerName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dPat = Wave15Util.LikePat(f.DealerCode);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, dPat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerName))
        {
            var pat = Wave15Util.LikePat(f.DealerName);
            q = q.Where(x => EF.Functions.Like(x.DealerName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagAutoLXX)) q = q.Where(x => x.FlagAutoLXX == f.FlagAutoLXX.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagAutoMapVIN)) q = q.Where(x => x.FlagAutoMapVIN == f.FlagAutoMapVIN.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagAutoSOAppr)) q = q.Where(x => x.FlagAutoSOAppr == f.FlagAutoSOAppr.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealer>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDealer>> GetAllActiveAsync()
        => await db.MstDealers.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DealerCode).ToListAsync();
    public async Task<MstDealer?> GetByCodeAsync(string code)
        => await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == (code ?? "").Trim());
    public async Task<MstDealer?> GetByIdAsync(int id) => await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealer> CreateAsync(MstDealerCreateReq req, string user)
    {
        var code = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_Dealer_Create_InvalidDealerCode", "DealerCode không được rỗng.");
        var dealerType = Wave17Guard.RequireKey(req.DealerType, "ErridNDMSSales.MstDealer_Create_DealerTypeNullOrEmpty", "DealerType không được rỗng.");
        var provinceCode = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.MstDealer_Create_ProvinceCodeNullOrEmpty", "ProvinceCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.DealerName, "ErridNDMSSales.Mst_Dealer_Create_InvalidDealerName", "DealerName không được rỗng.");
        var fd = Wave17Guard.Flag01(req.FlagDirect, "0", "ErridNDMSSales.Mst_Dealer_Create_InvalidInput", "FlagDirect");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_Dealer_Create_InvalidInput", "FlagActive");
        var ftcg = Wave17Guard.Flag01(req.FlagTCG, "0", "ErridNDMSSales.Mst_Dealer_Create_InvalidInput", "FlagTCG");
        var flxx = Wave17Guard.Flag01(req.FlagAutoLXX, "0", "ErridNDMSSales.Mst_Dealer_Create_InvalidInput", "FlagAutoLXX");
        var fvin = Wave17Guard.Flag01(req.FlagAutoMapVIN, "0", "ErridNDMSSales.Mst_Dealer_Create_InvalidInput", "FlagAutoMapVIN");
        var fso = Wave17Guard.Flag01(req.FlagAutoSOAppr, "0", "ErridNDMSSales.Mst_Dealer_Create_InvalidInput", "FlagAutoSOAppr");
        if (await db.MstDealers.AsNoTracking().AnyAsync(x => x.DealerCode == code))
            throw new CarDomainException("ErridNDMSSales.Mst_Dealer_CheckDB_DealerExist", $"Đại lý '{code}' đã tồn tại.", 409);

        var buCode = req.BUCode?.Trim();
        var buPattern = req.BUPattern?.Trim();
        if (fd != "1")
        {
            if (string.IsNullOrWhiteSpace(buCode))
                buCode = code.Equals("HTC", StringComparison.OrdinalIgnoreCase) ? "HTC" : $"HTC.{code}";
            if (string.IsNullOrWhiteSpace(buPattern))
                buPattern = $"{buCode}%";
        }

        var e = new MstDealer
        {
            DealerCode = code, DealerType = dealerType, ProvinceCode = provinceCode,
            AreaCode = req.AreaCode?.Trim(), AreaName = req.AreaName?.Trim(), AreaRootCode = req.AreaRootCode?.Trim(), AreaRootName = req.AreaRootName?.Trim(),
            BUCode = buCode, BUPattern = buPattern, DealerName = name,
            FlagDirect = fd, FlagActive = fa, DealerScale = req.DealerScale?.Trim(),
            DealerPhoneNo = req.DealerPhoneNo?.Trim(), DealerFaxNo = req.DealerFaxNo?.Trim(),
            CompanyName = req.CompanyName?.Trim(), CompanyAddress = req.CompanyAddress?.Trim(), ShowroomAddress = req.ShowroomAddress?.Trim(),
            GarageAddress = req.GarageAddress?.Trim(), GaragePhoneNo = req.GaragePhoneNo?.Trim(), GarageFaxNo = req.GarageFaxNo?.Trim(),
            DirectorName = req.DirectorName?.Trim(), DirectorPhoneNo = req.DirectorPhoneNo?.Trim(), DirectorEmail = req.DirectorEmail?.Trim(),
            SalesManagerName = req.SalesManagerName?.Trim(), SalesManagerPhoneNo = req.SalesManagerPhoneNo?.Trim(), SalesManagerEmail = req.SalesManagerEmail?.Trim(),
            GarageManagerName = req.GarageManagerName?.Trim(), GarageManagerPhoneNo = req.GarageManagerPhoneNo?.Trim(), GarageManagerEmail = req.GarageManagerEmail?.Trim(),
            TaxCode = req.TaxCode?.Trim(), ContactName = req.ContactName?.Trim(), Signer = req.Signer?.Trim(), SignerPosition = req.SignerPosition?.Trim(),
            CtrNoSigner = req.CtrNoSigner?.Trim(), CtrNoSignerPosition = req.CtrNoSignerPosition?.Trim(), HTCSTAFFINCHARGE = req.HTCSTAFFINCHARGE?.Trim(),
            Remark = req.Remark?.Trim(),
            DealerAddress01 = req.DealerAddress01?.Trim(), DealerAddress02 = req.DealerAddress02?.Trim(),
            DealerAddress03 = req.DealerAddress03?.Trim(), DealerAddress04 = req.DealerAddress04?.Trim(), DealerAddress05 = req.DealerAddress05?.Trim(),
            FlagTCG = ftcg, FlagAutoLXX = flxx, FlagAutoMapVIN = fvin, FlagAutoSOAppr = fso,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstDealers.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealer> UpdateAsync(string code, MstDealerUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstDealers.FirstOrDefaultAsync(x => x.DealerCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Dealer_CheckDB_DealerNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.DealerType is not null) e.DealerType = req.DealerType.Trim();
        if (req.ProvinceCode is not null) e.ProvinceCode = req.ProvinceCode.Trim();
        if (req.AreaCode is not null) e.AreaCode = req.AreaCode.Trim();
        if (req.AreaName is not null) e.AreaName = req.AreaName.Trim();
        if (req.AreaRootCode is not null) e.AreaRootCode = req.AreaRootCode.Trim();
        if (req.AreaRootName is not null) e.AreaRootName = req.AreaRootName.Trim();
        if (req.BUCode is not null) e.BUCode = req.BUCode.Trim();
        if (req.BUPattern is not null) e.BUPattern = req.BUPattern.Trim();
        if (req.DealerName is not null) e.DealerName = Wave17Guard.RequireKey(req.DealerName, "ErridNDMSSales.Mst_Dealer_Update_InvalidDealerName", "DealerName không được rỗng.");
        if (req.FlagDirect is not null) e.FlagDirect = Wave17Guard.RequireFlag01(req.FlagDirect, "ErridNDMSSales.Mst_Dealer_Update_InvalidInput", "FlagDirect");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_Dealer_Update_InvalidInput", "FlagActive");
        if (req.DealerScale is not null) e.DealerScale = req.DealerScale.Trim();
        if (req.DealerPhoneNo is not null) e.DealerPhoneNo = req.DealerPhoneNo.Trim();
        if (req.DealerFaxNo is not null) e.DealerFaxNo = req.DealerFaxNo.Trim();
        if (req.CompanyName is not null) e.CompanyName = req.CompanyName.Trim();
        if (req.CompanyAddress is not null) e.CompanyAddress = req.CompanyAddress.Trim();
        if (req.ShowroomAddress is not null) e.ShowroomAddress = req.ShowroomAddress.Trim();
        if (req.GarageAddress is not null) e.GarageAddress = req.GarageAddress.Trim();
        if (req.GaragePhoneNo is not null) e.GaragePhoneNo = req.GaragePhoneNo.Trim();
        if (req.GarageFaxNo is not null) e.GarageFaxNo = req.GarageFaxNo.Trim();
        if (req.DirectorName is not null) e.DirectorName = req.DirectorName.Trim();
        if (req.DirectorPhoneNo is not null) e.DirectorPhoneNo = req.DirectorPhoneNo.Trim();
        if (req.DirectorEmail is not null) e.DirectorEmail = req.DirectorEmail.Trim();
        if (req.SalesManagerName is not null) e.SalesManagerName = req.SalesManagerName.Trim();
        if (req.SalesManagerPhoneNo is not null) e.SalesManagerPhoneNo = req.SalesManagerPhoneNo.Trim();
        if (req.SalesManagerEmail is not null) e.SalesManagerEmail = req.SalesManagerEmail.Trim();
        if (req.GarageManagerName is not null) e.GarageManagerName = req.GarageManagerName.Trim();
        if (req.GarageManagerPhoneNo is not null) e.GarageManagerPhoneNo = req.GarageManagerPhoneNo.Trim();
        if (req.GarageManagerEmail is not null) e.GarageManagerEmail = req.GarageManagerEmail.Trim();
        if (req.TaxCode is not null) e.TaxCode = req.TaxCode.Trim();
        if (req.ContactName is not null) e.ContactName = req.ContactName.Trim();
        if (req.Signer is not null) e.Signer = req.Signer.Trim();
        if (req.SignerPosition is not null) e.SignerPosition = req.SignerPosition.Trim();
        if (req.CtrNoSigner is not null) e.CtrNoSigner = req.CtrNoSigner.Trim();
        if (req.CtrNoSignerPosition is not null) e.CtrNoSignerPosition = req.CtrNoSignerPosition.Trim();
        if (req.HTCSTAFFINCHARGE is not null) e.HTCSTAFFINCHARGE = req.HTCSTAFFINCHARGE.Trim();
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.DealerAddress01 is not null) e.DealerAddress01 = req.DealerAddress01.Trim();
        if (req.DealerAddress02 is not null) e.DealerAddress02 = req.DealerAddress02.Trim();
        if (req.DealerAddress03 is not null) e.DealerAddress03 = req.DealerAddress03.Trim();
        if (req.DealerAddress04 is not null) e.DealerAddress04 = req.DealerAddress04.Trim();
        if (req.DealerAddress05 is not null) e.DealerAddress05 = req.DealerAddress05.Trim();
        if (req.FlagTCG is not null) e.FlagTCG = Wave17Guard.RequireFlag01(req.FlagTCG, "ErridNDMSSales.Mst_Dealer_Update_InvalidInput", "FlagTCG");
        if (req.FlagAutoLXX is not null) e.FlagAutoLXX = Wave17Guard.RequireFlag01(req.FlagAutoLXX, "ErridNDMSSales.Mst_Dealer_Update_InvalidInput", "FlagAutoLXX");
        if (req.FlagAutoMapVIN is not null) e.FlagAutoMapVIN = Wave17Guard.RequireFlag01(req.FlagAutoMapVIN, "ErridNDMSSales.Mst_Dealer_Update_InvalidInput", "FlagAutoMapVIN");
        if (req.FlagAutoSOAppr is not null) e.FlagAutoSOAppr = Wave17Guard.RequireFlag01(req.FlagAutoSOAppr, "ErridNDMSSales.Mst_Dealer_Update_InvalidInput", "FlagAutoSOAppr");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_Dealer_Delete_InvalidInput", "DealerCode không được rỗng.");
        var e = await db.MstDealers.FirstOrDefaultAsync(x => x.DealerCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Dealer_CheckDB_DealerNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstDealers.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Dealer", ["Mã ĐL", "Tên ĐL", "Loại ĐL", "Tỉnh", "MST", "SĐT", "Hoạt động"], res.Items,
            x => [x.DealerCode, x.DealerName, x.DealerType, x.ProvinceCode, x.TaxCode, x.DealerPhoneNo, x.FlagActive]);
    }
}

// 4. MstDealerInventoryThreshold
public class MstDealerInventoryThresholdFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDealerInventoryThresholdCreateReq { public string DealerCode { get; set; } = ""; public string ModelCode { get; set; } = ""; public decimal Qty { get; set; } public string? FlagActive { get; set; } = "1"; public string? MD_DealerName { get; set; } public string? MCM_ModelName { get; set; } }
public class MstDealerInventoryThresholdUpdateReq { public decimal? Qty { get; set; } public string? FlagActive { get; set; } public string? MD_DealerName { get; set; } public string? MCM_ModelName { get; set; } }
public interface IMstDealerInventoryThresholdService
{
    Task<PagedResult<MstDealerInventoryThreshold>> SearchAsync(MstDealerInventoryThresholdFilter f);
    Task<MstDealerInventoryThreshold?> GetByCodeAsync(string dealerCode, string modelCode);
    Task<MstDealerInventoryThreshold?> GetByIdAsync(int id);
    Task<MstDealerInventoryThreshold> CreateAsync(MstDealerInventoryThresholdCreateReq req, string user);
    Task<MstDealerInventoryThreshold> UpdateAsync(string dealerCode, string modelCode, MstDealerInventoryThresholdUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string modelCode);
    Task<byte[]> ExportAsync(MstDealerInventoryThresholdFilter f);
}
public class MstDealerInventoryThresholdService(AppDbContext db) : IMstDealerInventoryThresholdService
{
    public async Task<PagedResult<MstDealerInventoryThreshold>> SearchAsync(MstDealerInventoryThresholdFilter f)
    {
        var q = db.MstDealerInventoryThresholds.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealerInventoryThreshold>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstDealerInventoryThreshold?> GetByCodeAsync(string dealerCode, string modelCode)
        => await db.MstDealerInventoryThresholds.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == (dealerCode ?? "").Trim() && x.ModelCode == (modelCode ?? "").Trim());
    public async Task<MstDealerInventoryThreshold?> GetByIdAsync(int id) => await db.MstDealerInventoryThresholds.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealerInventoryThreshold> CreateAsync(MstDealerInventoryThresholdCreateReq req, string user)
    {
        var dc = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidDealerCode", "DealerCode không được rỗng.");
        var mc = Wave17Guard.RequireKey(req.ModelCode, "ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidModelCode", "ModelCode không được rỗng.");
        if (req.Qty < 0) throw new CarDomainException("ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidQty", "Qty phải >= 0.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidFlagActive", "FlagActive");
        if (await db.MstDealerInventoryThresholds.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.ModelCode == mc))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerInventoryThreshold_CheckDB_Exist", $"Ngưỡng '{dc}/{mc}' đã tồn tại.", 409);
        var e = new MstDealerInventoryThreshold { DealerCode = dc, ModelCode = mc, Qty = req.Qty, FlagActive = fa, MD_DealerName = req.MD_DealerName?.Trim(), MCM_ModelName = req.MCM_ModelName?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDealerInventoryThresholds.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealerInventoryThreshold> UpdateAsync(string dealerCode, string modelCode, MstDealerInventoryThresholdUpdateReq req, string user)
    {
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidDealerCode", "DealerCode không được rỗng.");
        var mc = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidModelCode", "ModelCode không được rỗng.");
        var e = await db.MstDealerInventoryThresholds.FirstOrDefaultAsync(x => x.DealerCode == dc && x.ModelCode == mc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerInventoryThreshold_CheckDB_NotFound", $"Không tìm thấy '{dc}/{mc}'.", 404);
        if (req.Qty is not null)
        {
            if (req.Qty < 0) throw new CarDomainException("ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidQty", "Qty phải >= 0.");
            e.Qty = req.Qty.Value;
        }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DealerInventoryThreshold_Update_InvalidFlagActive", "FlagActive");
        if (req.MD_DealerName is not null) e.MD_DealerName = req.MD_DealerName.Trim();
        if (req.MCM_ModelName is not null) e.MCM_ModelName = req.MCM_ModelName.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string dealerCode, string modelCode)
    {
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DealerInventoryThreshold_Delete_InvalidDealerCode", "DealerCode không được rỗng.");
        var mc = Wave17Guard.RequireKey(modelCode, "ErridNDMSSales.Mst_DealerInventoryThreshold_Delete_InvalidModelCode", "ModelCode không được rỗng.");
        var e = await db.MstDealerInventoryThresholds.FirstOrDefaultAsync(x => x.DealerCode == dc && x.ModelCode == mc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerInventoryThreshold_CheckDB_NotFound", $"Không tìm thấy '{dc}/{mc}'.", 404);
        db.MstDealerInventoryThresholds.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerInventoryThresholdFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DealerInventoryThreshold", ["Mã ĐL", "Mã Model", "Ngưỡng tồn", "Hoạt động"], res.Items, x => [x.DealerCode, x.ModelCode, x.Qty, x.FlagActive]);
    }
}

// 5. MstDealerSale
public class MstDealerSaleFilter { public string? KeyWord { get; set; } public string? DealerCode { get; set; } public string? DealerSaleCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDealerSaleCreateReq { public string DealerCode { get; set; } = ""; public string? DealerName { get; set; } public string DealerSaleCode { get; set; } = ""; public string DealerSaleName { get; set; } = ""; public string? DealerSaleAddress { get; set; } public string? ProvinceCode { get; set; } public string? ProvinceName { get; set; } public string? DistrictCode { get; set; } public string? DistrictName { get; set; } public string? DealerScale { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstDealerSaleUpdateReq { public string? DealerName { get; set; } public string? DealerSaleName { get; set; } public string? DealerSaleAddress { get; set; } public string? ProvinceCode { get; set; } public string? ProvinceName { get; set; } public string? DistrictCode { get; set; } public string? DistrictName { get; set; } public string? DealerScale { get; set; } public string? FlagActive { get; set; } }
public interface IMstDealerSaleService
{
    Task<PagedResult<MstDealerSale>> SearchAsync(MstDealerSaleFilter f);
    Task<List<MstDealerSale>> GetAllActiveAsync();
    Task<MstDealerSale?> GetByCodeAsync(string dealerCode, string dealerSaleCode);
    Task<MstDealerSale?> GetByIdAsync(int id);
    Task<MstDealerSale> CreateAsync(MstDealerSaleCreateReq req, string user);
    Task<MstDealerSale> UpdateAsync(string dealerCode, string dealerSaleCode, MstDealerSaleUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string dealerSaleCode);
    Task<byte[]> ExportAsync(MstDealerSaleFilter f);
}
public class MstDealerSaleService(AppDbContext db) : IMstDealerSaleService
{
    public async Task<PagedResult<MstDealerSale>> SearchAsync(MstDealerSaleFilter f)
    {
        var q = db.MstDealerSales.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.DealerSaleCode, pat, "\\") || EF.Functions.Like(x.DealerSaleName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dPat = Wave15Util.LikePat(f.DealerCode);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, dPat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerSaleCode)) q = q.Where(x => x.DealerSaleCode == f.DealerSaleCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.DealerSaleCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealerSale>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDealerSale>> GetAllActiveAsync()
        => await db.MstDealerSales.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DealerCode).ThenBy(x => x.DealerSaleCode).ToListAsync();
    public async Task<MstDealerSale?> GetByCodeAsync(string dealerCode, string dealerSaleCode)
        => await db.MstDealerSales.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == (dealerCode ?? "").Trim() && x.DealerSaleCode == (dealerSaleCode ?? "").Trim());
    public async Task<MstDealerSale?> GetByIdAsync(int id) => await db.MstDealerSales.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealerSale> CreateAsync(MstDealerSaleCreateReq req, string user)
    {
        var dc = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_DealerSale_Update", "DealerCode không được rỗng.");
        var sc = Wave17Guard.RequireKey(req.DealerSaleCode, "ErridNDMSSales.Mst_DealerSale_Update", "DealerSaleCode không được rỗng.");
        var sn = Wave17Guard.RequireKey(req.DealerSaleName, "ErridNDMSSales.Mst_DealerSale_Update", "DealerSaleName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DealerSale_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstDealerSales.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.DealerSaleCode == sc))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerSale_CheckDB_DealerSaleExist", $"Điểm bán hàng '{dc}/{sc}' đã tồn tại.", 409);
        var now = DateTime.UtcNow;
        var e = new MstDealerSale
        {
            DealerCode = dc, DealerName = req.DealerName?.Trim(), DealerSaleCode = sc, DealerSaleName = sn,
            DealerSaleAddress = req.DealerSaleAddress?.Trim(), ProvinceCode = req.ProvinceCode?.Trim(), ProvinceName = req.ProvinceName?.Trim(),
            DistrictCode = req.DistrictCode?.Trim(), DistrictName = req.DistrictName?.Trim(), DealerScale = req.DealerScale?.Trim(),
            FlagActive = fa, CreateDTime = now, CreateBy = user, LogLUDTime = now, LogLUBy = user
        };
        db.MstDealerSales.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealerSale> UpdateAsync(string dealerCode, string dealerSaleCode, MstDealerSaleUpdateReq req, string user)
    {
        var dc = (dealerCode ?? "").Trim(); var sc = (dealerSaleCode ?? "").Trim();
        var e = await db.MstDealerSales.FirstOrDefaultAsync(x => x.DealerCode == dc && x.DealerSaleCode == sc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerSale_CheckDB_DealerSaleNotFound", $"Không tìm thấy '{dc}/{sc}'.", 404);
        if (req.DealerName is not null) e.DealerName = req.DealerName.Trim();
        if (req.DealerSaleName is not null) e.DealerSaleName = Wave17Guard.RequireKey(req.DealerSaleName, "ErridNDMSSales.Mst_DealerSale_Update", "DealerSaleName không được rỗng.");
        if (req.DealerSaleAddress is not null) e.DealerSaleAddress = req.DealerSaleAddress.Trim();
        if (req.ProvinceCode is not null) e.ProvinceCode = req.ProvinceCode.Trim();
        if (req.ProvinceName is not null) e.ProvinceName = req.ProvinceName.Trim();
        if (req.DistrictCode is not null) e.DistrictCode = req.DistrictCode.Trim();
        if (req.DistrictName is not null) e.DistrictName = req.DistrictName.Trim();
        if (req.DealerScale is not null) e.DealerScale = req.DealerScale.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DealerSale_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string dealerCode, string dealerSaleCode)
    {
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DealerSale_Delete", "DealerCode không được rỗng.");
        var sc = Wave17Guard.RequireKey(dealerSaleCode, "ErridNDMSSales.Mst_DealerSale_Delete", "DealerSaleCode không được rỗng.");
        var e = await db.MstDealerSales.FirstOrDefaultAsync(x => x.DealerCode == dc && x.DealerSaleCode == sc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerSale_CheckDB_DealerSaleNotFound", $"Không tìm thấy '{dc}/{sc}'.", 404);
        db.MstDealerSales.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerSaleFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DealerSale", ["Mã ĐL", "Mã ĐBH", "Tên ĐBH", "Địa chỉ", "Tỉnh", "Hoạt động"], res.Items,
            x => [x.DealerCode, x.DealerSaleCode, x.DealerSaleName, x.DealerSaleAddress, x.ProvinceCode, x.FlagActive]);
    }
}

// 6. MstDealerSalesGroupType
public class MstDealerSalesGroupTypeFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDealerSalesGroupTypeCreateReq { public string SalesGroupType { get; set; } = ""; public string SalesGroupTypeName { get; set; } = ""; }
public class MstDealerSalesGroupTypeUpdateReq { public string? SalesGroupTypeName { get; set; } }
public interface IMstDealerSalesGroupTypeService
{
    Task<PagedResult<MstDealerSalesGroupType>> SearchAsync(MstDealerSalesGroupTypeFilter f);
    Task<List<MstDealerSalesGroupType>> GetAllActiveAsync();
    Task<MstDealerSalesGroupType?> GetByCodeAsync(string code);
    Task<MstDealerSalesGroupType?> GetByIdAsync(int id);
    Task<MstDealerSalesGroupType> CreateAsync(MstDealerSalesGroupTypeCreateReq req, string user);
    Task<MstDealerSalesGroupType> UpdateAsync(string code, MstDealerSalesGroupTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDealerSalesGroupTypeFilter f);
}
public class MstDealerSalesGroupTypeService(AppDbContext db) : IMstDealerSalesGroupTypeService
{
    public async Task<PagedResult<MstDealerSalesGroupType>> SearchAsync(MstDealerSalesGroupTypeFilter f)
    {
        var q = db.MstDealerSalesGroupTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SalesGroupType, pat, "\\") || EF.Functions.Like(x.SalesGroupTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SalesGroupType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealerSalesGroupType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDealerSalesGroupType>> GetAllActiveAsync()
        => await db.MstDealerSalesGroupTypes.AsNoTracking().OrderBy(x => x.SalesGroupType).ToListAsync();
    public async Task<MstDealerSalesGroupType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerSalesGroupType_GetBySalesGroupType_InvalidKeyInput", "SalesGroupType không được rỗng.");
        return await db.MstDealerSalesGroupTypes.AsNoTracking().FirstOrDefaultAsync(x => x.SalesGroupType == k);
    }
    public async Task<MstDealerSalesGroupType?> GetByIdAsync(int id) => await db.MstDealerSalesGroupTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealerSalesGroupType> CreateAsync(MstDealerSalesGroupTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SalesGroupType, "ErridNDMSSales.Mst_DealerSalesGroupType_Create_InvalidSalesGroupType", "SalesGroupType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.SalesGroupTypeName, "ErridNDMSSales.Mst_DealerSalesGroupType_Create_InvalidSalesGroupTypeName", "SalesGroupTypeName không được rỗng.");
        if (await db.MstDealerSalesGroupTypes.AsNoTracking().AnyAsync(x => x.SalesGroupType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesGroupType_CheckDB_SalesGroupTypeExist", $"Nhóm '{k}' đã tồn tại.", 409);
        var e = new MstDealerSalesGroupType { SalesGroupType = k, SalesGroupTypeName = name, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstDealerSalesGroupTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealerSalesGroupType> UpdateAsync(string code, MstDealerSalesGroupTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerSalesGroupType_Update_InvalidKeyInput", "SalesGroupType không được rỗng.");
        var e = await db.MstDealerSalesGroupTypes.FirstOrDefaultAsync(x => x.SalesGroupType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesGroupType_CheckDB_SalesGroupTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SalesGroupTypeName is not null) e.SalesGroupTypeName = Wave17Guard.RequireKey(req.SalesGroupTypeName, "ErridNDMSSales.Mst_DealerSalesGroupType_Update_SalesGroupTypeNameNullOrEmpty", "SalesGroupTypeName không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerSalesGroupType_Delete_SalesGroupTypeNullOrEmpty", "SalesGroupType không được rỗng.");
        var e = await db.MstDealerSalesGroupTypes.FirstOrDefaultAsync(x => x.SalesGroupType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesGroupType_CheckDB_SalesGroupTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstDealerSalesGroupTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerSalesGroupTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DealerSalesGroupType", ["Mã nhóm", "Tên nhóm"], res.Items, x => [x.SalesGroupType, x.SalesGroupTypeName]);
    }
}

// 7. MstDealerSalesType
public class MstDealerSalesTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDealerSalesTypeCreateReq { public string SalesType { get; set; } = ""; public string? SalesGroupType { get; set; } public string SalesTypeName { get; set; } = ""; public string? SalesTypeNameVN { get; set; } public string? SalesTypeDescription { get; set; } public string? SalesTypeDescriptionVN { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstDealerSalesTypeUpdateReq { public string? SalesGroupType { get; set; } public string? SalesTypeName { get; set; } public string? SalesTypeNameVN { get; set; } public string? SalesTypeDescription { get; set; } public string? SalesTypeDescriptionVN { get; set; } public string? FlagActive { get; set; } }
public interface IMstDealerSalesTypeService
{
    Task<PagedResult<MstDealerSalesType>> SearchAsync(MstDealerSalesTypeFilter f);
    Task<List<MstDealerSalesType>> GetAllActiveAsync();
    Task<MstDealerSalesType?> GetByCodeAsync(string code);
    Task<MstDealerSalesType?> GetByIdAsync(int id);
    Task<MstDealerSalesType> CreateAsync(MstDealerSalesTypeCreateReq req, string user);
    Task<MstDealerSalesType> UpdateAsync(string code, MstDealerSalesTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDealerSalesTypeFilter f);
}
public class MstDealerSalesTypeService(AppDbContext db) : IMstDealerSalesTypeService
{
    public async Task<PagedResult<MstDealerSalesType>> SearchAsync(MstDealerSalesTypeFilter f)
    {
        var q = db.MstDealerSalesTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SalesType, pat, "\\") || EF.Functions.Like(x.SalesTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SalesType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealerSalesType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDealerSalesType>> GetAllActiveAsync()
        => await db.MstDealerSalesTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.SalesType).ToListAsync();
    public async Task<MstDealerSalesType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerSalesType_GetBySalesType_SalesTypeNullOrEmpty", "SalesType không được rỗng.");
        return await db.MstDealerSalesTypes.AsNoTracking().FirstOrDefaultAsync(x => x.SalesType == k);
    }
    public async Task<MstDealerSalesType?> GetByIdAsync(int id) => await db.MstDealerSalesTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealerSalesType> CreateAsync(MstDealerSalesTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.SalesType, "ErridNDMSSales.Mst_DealerSalesType_Create_SalesTypeNullOrEmpty", "SalesType không được rỗng.");
        var sgt = Wave17Guard.RequireKey(req.SalesGroupType, "ErridNDMSSales.Mst_DealerSalesType_Create_InvalidInput", "SalesGroupType không được rỗng.");
        if (!await db.MstDealerSalesGroupTypes.AsNoTracking().AnyAsync(x => x.SalesGroupType == sgt))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesGroupType_CheckDB_SalesGroupTypeNotFound", $"Nhóm loại hình bán hàng '{sgt}' không tồn tại.");
        var name = Wave17Guard.RequireKey(req.SalesTypeName, "ErridNDMSSales.Mst_DealerSalesType_Create_InvalidSalesTypeName", "SalesTypeName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DealerSalesType_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstDealerSalesTypes.AsNoTracking().AnyAsync(x => x.SalesType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesType_CheckDB_SalesTypeExist", $"Loại bán hàng '{k}' đã tồn tại.", 409);
        var e = new MstDealerSalesType
        {
            SalesType = k, SalesGroupType = sgt, SalesTypeName = name,
            SalesTypeNameVN = req.SalesTypeNameVN?.Trim(), SalesTypeDescription = req.SalesTypeDescription?.Trim(),
            SalesTypeDescriptionVN = req.SalesTypeDescriptionVN?.Trim(), FlagActive = fa, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
        };
        db.MstDealerSalesTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealerSalesType> UpdateAsync(string code, MstDealerSalesTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerSalesType_Update_SalesTypeNullOrEmpty", "SalesType không được rỗng.");
        var e = await db.MstDealerSalesTypes.FirstOrDefaultAsync(x => x.SalesType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesType_CheckDB_SalesTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.SalesGroupType is not null)
        {
            var sgt = Wave17Guard.RequireKey(req.SalesGroupType, "ErridNDMSSales.Mst_DealerSalesType_Update_InvalidInput", "SalesGroupType không được rỗng.");
            if (!await db.MstDealerSalesGroupTypes.AsNoTracking().AnyAsync(x => x.SalesGroupType == sgt))
                throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesGroupType_CheckDB_SalesGroupTypeNotFound", $"Nhóm loại hình bán hàng '{sgt}' không tồn tại.");
            e.SalesGroupType = sgt;
        }
        if (req.SalesTypeName is not null) e.SalesTypeName = Wave17Guard.RequireKey(req.SalesTypeName, "ErridNDMSSales.Mst_DealerSalesType_Update_InvalidSalesTypeName", "SalesTypeName không được rỗng.");
        if (req.SalesTypeNameVN is not null) e.SalesTypeNameVN = Wave17Guard.RequireKey(req.SalesTypeNameVN, "ErridNDMSSales.Mst_DealerSalesType_Update_InvalidInput", "SalesTypeNameVN không được rỗng.");
        if (req.SalesTypeDescription is not null) e.SalesTypeDescription = req.SalesTypeDescription.Trim();
        if (req.SalesTypeDescriptionVN is not null) e.SalesTypeDescriptionVN = req.SalesTypeDescriptionVN.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DealerSalesType_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerSalesType_Delete_InvalidKeyInput", "SalesType không được rỗng.");
        var e = await db.MstDealerSalesTypes.FirstOrDefaultAsync(x => x.SalesType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerSalesType_CheckDB_SalesTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstDealerSalesTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerSalesTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DealerSalesType", ["Mã loại BH", "Nhóm", "Tên loại BH", "Tên VN", "Hoạt động"], res.Items,
            x => [x.SalesType, x.SalesGroupType, x.SalesTypeName, x.SalesTypeNameVN, x.FlagActive]);
    }
}

// 8. MstDealerType
public class MstDealerTypeFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDealerTypeCreateReq { public string DealerType { get; set; } = ""; public string DealerTypeName { get; set; } = ""; }
public class MstDealerTypeUpdateReq { public string? DealerTypeName { get; set; } }
public interface IMstDealerTypeService
{
    Task<PagedResult<MstDealerType>> SearchAsync(MstDealerTypeFilter f);
    Task<List<MstDealerType>> GetAllActiveAsync();
    Task<MstDealerType?> GetByCodeAsync(string code);
    Task<MstDealerType?> GetByIdAsync(int id);
    Task<MstDealerType> CreateAsync(MstDealerTypeCreateReq req, string user);
    Task<MstDealerType> UpdateAsync(string code, MstDealerTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDealerTypeFilter f);
}
public class MstDealerTypeService(AppDbContext db) : IMstDealerTypeService
{
    public async Task<PagedResult<MstDealerType>> SearchAsync(MstDealerTypeFilter f)
    {
        var q = db.MstDealerTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerType, pat, "\\") || EF.Functions.Like(x.DealerTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealerType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDealerType>> GetAllActiveAsync() => await db.MstDealerTypes.AsNoTracking().OrderBy(x => x.DealerType).ToListAsync();
    public async Task<MstDealerType?> GetByCodeAsync(string code) => await db.MstDealerTypes.AsNoTracking().FirstOrDefaultAsync(x => x.DealerType == (code ?? "").Trim());
    public async Task<MstDealerType?> GetByIdAsync(int id) => await db.MstDealerTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealerType> CreateAsync(MstDealerTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.DealerType, "ErridNDMSSales.Mst_DealerType_Create_InvalidDealerType", "DealerType không được rỗng.");
        var name = Wave17Guard.RequireKey(req.DealerTypeName, "ErridNDMSSales.Mst_DealerType_Create_InvalidDealerTypeName", "DealerTypeName không được rỗng.");
        if (await db.MstDealerTypes.AsNoTracking().AnyAsync(x => x.DealerType == k))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerType_CheckDB_DealerTypeExist", $"Loại ĐL '{k}' đã tồn tại.", 409);
        var e = new MstDealerType { DealerType = k, DealerTypeName = name, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstDealerTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealerType> UpdateAsync(string code, MstDealerTypeUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstDealerTypes.FirstOrDefaultAsync(x => x.DealerType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerType_CheckDB_DealerTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.DealerTypeName is not null) e.DealerTypeName = Wave17Guard.RequireKey(req.DealerTypeName, "ErridNDMSSales.Mst_DealerType_Update_InvalidDealerTypeName", "DealerTypeName không được rỗng.");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DealerType_Delete_InvalidInput", "DealerType không được rỗng.");
        var e = await db.MstDealerTypes.FirstOrDefaultAsync(x => x.DealerType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerType_CheckDB_DealerTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstDealerTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DealerType", ["Loại đại lý", "Tên loại đại lý"], res.Items, x => [x.DealerType, x.DealerTypeName]);
    }
}

// 9. MstDealerZone
public class MstDealerZoneFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDealerZoneCreateReq { public string DealerCode { get; set; } = ""; public string ZoneCode { get; set; } = ""; public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; public string? MD_DealerName { get; set; } public string? MZ_ZoneName { get; set; } }
public class MstDealerZoneUpdateReq { public string? Remark { get; set; } public string? FlagActive { get; set; } public string? MD_DealerName { get; set; } public string? MZ_ZoneName { get; set; } }
public interface IMstDealerZoneService
{
    Task<PagedResult<MstDealerZone>> SearchAsync(MstDealerZoneFilter f);
    Task<MstDealerZone?> GetByCodeAsync(string dealerCode, string zoneCode);
    Task<MstDealerZone?> GetByIdAsync(int id);
    Task<MstDealerZone> CreateAsync(MstDealerZoneCreateReq req, string user);
    Task<MstDealerZone> UpdateAsync(string dealerCode, string zoneCode, MstDealerZoneUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string zoneCode);
    Task<byte[]> ExportAsync(MstDealerZoneFilter f);
}
public class MstDealerZoneService(AppDbContext db) : IMstDealerZoneService
{
    public async Task<PagedResult<MstDealerZone>> SearchAsync(MstDealerZoneFilter f)
    {
        var q = db.MstDealerZones.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.ZoneCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.ZoneCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDealerZone>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstDealerZone?> GetByCodeAsync(string dealerCode, string zoneCode)
        => await db.MstDealerZones.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == (dealerCode ?? "").Trim() && x.ZoneCode == (zoneCode ?? "").Trim());
    public async Task<MstDealerZone?> GetByIdAsync(int id) => await db.MstDealerZones.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDealerZone> CreateAsync(MstDealerZoneCreateReq req, string user)
    {
        var dc = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_DealerZone_Update_InvalidDealerCode", "DealerCode không được rỗng.");
        var zc = Wave17Guard.RequireKey(req.ZoneCode, "ErridNDMSSales.Mst_DealerZone_Update_InvalidZoneCode", "ZoneCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DealerZone_Update_InvalidFlagActive", "FlagActive");
        if (await db.MstDealerZones.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.ZoneCode == zc))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerZone_CheckDB_DealerZoneExist", $"Phân vùng '{dc}/{zc}' đã tồn tại.", 409);
        if (fa == "1" && await db.MstDealerZones.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.ZoneCode != zc && x.FlagActive == "1"))
            throw new CarDomainException("ErridNDMSSales.Mst_DealerZone_Update_DealerBelongToAnotherZone", $"Đại lý '{dc}' đã thuộc vùng khác đang hoạt động.", 409);
        var e = new MstDealerZone { DealerCode = dc, ZoneCode = zc, Remark = req.Remark?.Trim(), FlagActive = fa, MD_DealerName = req.MD_DealerName?.Trim(), MZ_ZoneName = req.MZ_ZoneName?.Trim(), LogLUDTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDealerZones.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDealerZone> UpdateAsync(string dealerCode, string zoneCode, MstDealerZoneUpdateReq req, string user)
    {
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DealerZone_Update_InvalidDealerCode", "DealerCode không được rỗng.");
        var zc = Wave17Guard.RequireKey(zoneCode, "ErridNDMSSales.Mst_DealerZone_Update_InvalidZoneCode", "ZoneCode không được rỗng.");
        var e = await db.MstDealerZones.FirstOrDefaultAsync(x => x.DealerCode == dc && x.ZoneCode == zc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerZone_CheckDB_DealerZoneNotFound", $"Không tìm thấy '{dc}/{zc}'.", 404);
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null)
        {
            var newFa = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DealerZone_Update_InvalidFlagActive", "FlagActive");
            if (newFa == "1" && await db.MstDealerZones.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.ZoneCode != zc && x.FlagActive == "1"))
                throw new CarDomainException("ErridNDMSSales.Mst_DealerZone_Update_DealerBelongToAnotherZone", $"Đại lý '{dc}' đã thuộc vùng khác đang hoạt động.", 409);
            e.FlagActive = newFa;
        }
        if (req.MD_DealerName is not null) e.MD_DealerName = req.MD_DealerName.Trim();
        if (req.MZ_ZoneName is not null) e.MZ_ZoneName = req.MZ_ZoneName.Trim();
        e.LogLUDTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string dealerCode, string zoneCode)
    {
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DealerZone_Update_InvalidDealerCode", "DealerCode không được rỗng.");
        var zc = Wave17Guard.RequireKey(zoneCode, "ErridNDMSSales.Mst_DealerZone_Update_InvalidZoneCode", "ZoneCode không được rỗng.");
        var e = await db.MstDealerZones.FirstOrDefaultAsync(x => x.DealerCode == dc && x.ZoneCode == zc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DealerZone_CheckDB_DealerZoneNotFound", $"Không tìm thấy '{dc}/{zc}'.", 404);
        db.MstDealerZones.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDealerZoneFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DealerZone", ["Mã ĐL", "Mã vùng", "Ghi chú", "Hoạt động"], res.Items, x => [x.DealerCode, x.ZoneCode, x.Remark, x.FlagActive]);
    }
}

// 10. MstDelayTransports
public class MstDelayTransportsFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDelayTransportsCreateReq { public string StorageCode { get; set; } = ""; public string? StorageName { get; set; } public string DealerCode { get; set; } = ""; public string? DealerName { get; set; } public int DelayTransport { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstDelayTransportsUpdateReq { public string? StorageName { get; set; } public string? DealerName { get; set; } public int? DelayTransport { get; set; } public string? FlagActive { get; set; } }
public interface IMstDelayTransportsService
{
    Task<PagedResult<MstDelayTransports>> SearchAsync(MstDelayTransportsFilter f);
    Task<List<MstDelayTransports>> GetAllActiveAsync();
    Task<MstDelayTransports?> GetByCodeAsync(string storageCode, string dealerCode);
    Task<MstDelayTransports?> GetByIdAsync(int id);
    Task<MstDelayTransports> CreateAsync(MstDelayTransportsCreateReq req, string user);
    Task<MstDelayTransports> UpdateAsync(string storageCode, string dealerCode, MstDelayTransportsUpdateReq req, string user);
    Task DeleteAsync(string storageCode, string dealerCode);
    Task<byte[]> ExportAsync(MstDelayTransportsFilter f);
}
public class MstDelayTransportsService(AppDbContext db) : IMstDelayTransportsService
{
    public async Task<PagedResult<MstDelayTransports>> SearchAsync(MstDelayTransportsFilter f)
    {
        var q = db.MstDelayTransportss.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.StorageCode, pat, "\\") || EF.Functions.Like(x.DealerCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.StorageCode).ThenBy(x => x.DealerCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDelayTransports>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDelayTransports>> GetAllActiveAsync()
        => await db.MstDelayTransportss.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.StorageCode).ThenBy(x => x.DealerCode).ToListAsync();
    public async Task<MstDelayTransports?> GetByCodeAsync(string storageCode, string dealerCode)
    {
        var sc = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_DelayTransports_GetByCode_Input_KeyIsEmpty", "StorageCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DelayTransports_GetByCode_Input_KeyIsEmpty", "DealerCode không được rỗng.");
        return await db.MstDelayTransportss.AsNoTracking().FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
    }
    public async Task<MstDelayTransports?> GetByIdAsync(int id) => await db.MstDelayTransportss.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDelayTransports> CreateAsync(MstDelayTransportsCreateReq req, string user)
    {
        var sc = Wave17Guard.RequireKey(req.StorageCode, "ErridNDMSSales.Mst_DelayTransports_Create_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(req.DealerCode, "ErridNDMSSales.Mst_DelayTransports_Create_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
        if (req.DelayTransport < 0) throw new CarDomainException("ErridNDMSSales.Mst_DelayTransports_Create_InvalidDelayTransport", "DelayTransport phải >= 0.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DelayTransports_Create_InvalidInput", "FlagActive");
        if (await db.MstDelayTransportss.AsNoTracking().AnyAsync(x => x.StorageCode == sc && x.DealerCode == dc))
            throw new CarDomainException("ErridNDMSSales.Mst_DelayTransports_CheckDB_DelayTransportsExist", $"Cấu hình '{sc}/{dc}' đã tồn tại.", 409);
        var e = new MstDelayTransports { StorageCode = sc, StorageName = req.StorageName?.Trim(), DealerCode = dc, DealerName = req.DealerName?.Trim(), DelayTransport = req.DelayTransport, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDelayTransportss.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDelayTransports> UpdateAsync(string storageCode, string dealerCode, MstDelayTransportsUpdateReq req, string user)
    {
        var sc = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_DelayTransports_Update_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DelayTransports_Update_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
        var e = await db.MstDelayTransportss.FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DelayTransports_CheckDB_DelayTransportsNotFound", $"Không tìm thấy '{sc}/{dc}'.", 404);
        if (req.StorageName is not null) e.StorageName = req.StorageName.Trim();
        if (req.DealerName is not null) e.DealerName = req.DealerName.Trim();
        if (req.DelayTransport is not null)
        {
            if (req.DelayTransport < 0) throw new CarDomainException("ErridNDMSSales.Mst_DelayTransports_Update_InvalidDelayTransport", "DelayTransport phải >= 0.");
            e.DelayTransport = req.DelayTransport.Value;
        }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DelayTransports_Update_InvalidFlagActive", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string storageCode, string dealerCode)
    {
        var sc = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_DelayTransports_Delete_StorageCodeNullOrEmpty", "StorageCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(dealerCode, "ErridNDMSSales.Mst_DelayTransports_Delete_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
        var e = await db.MstDelayTransportss.FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DelayTransports_CheckDB_DelayTransportsNotFound", $"Không tìm thấy '{sc}/{dc}'.", 404);
        db.MstDelayTransportss.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDelayTransportsFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DelayTransports", ["Mã kho", "Mã ĐL", "Thời gian trễ", "Hoạt động"], res.Items, x => [x.StorageCode, x.DealerCode, x.DelayTransport, x.FlagActive]);
    }
}

// 11. MstDepartment
public class MstDepartmentFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDepartmentCreateReq { public string DepartmentCode { get; set; } = ""; public string DepartmentName { get; set; } = ""; public string? DepartmentDesc { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstDepartmentUpdateReq { public string? DepartmentName { get; set; } public string? DepartmentDesc { get; set; } public string? FlagActive { get; set; } }
public interface IMstDepartmentService
{
    Task<PagedResult<MstDepartment>> SearchAsync(MstDepartmentFilter f);
    Task<List<MstDepartment>> GetAllActiveAsync();
    Task<MstDepartment?> GetByCodeAsync(string code);
    Task<MstDepartment?> GetByIdAsync(int id);
    Task<MstDepartment> CreateAsync(MstDepartmentCreateReq req, string user);
    Task<MstDepartment> UpdateAsync(string code, MstDepartmentUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDepartmentFilter f);
}
public class MstDepartmentService(AppDbContext db) : IMstDepartmentService
{
    public async Task<PagedResult<MstDepartment>> SearchAsync(MstDepartmentFilter f)
    {
        var q = db.MstDepartments.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DepartmentCode, pat, "\\") || EF.Functions.Like(x.DepartmentName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DepartmentCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDepartment>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDepartment>> GetAllActiveAsync()
        => await db.MstDepartments.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DepartmentCode).ToListAsync();
    public async Task<MstDepartment?> GetByCodeAsync(string code) => await db.MstDepartments.AsNoTracking().FirstOrDefaultAsync(x => x.DepartmentCode == (code ?? "").Trim());
    public async Task<MstDepartment?> GetByIdAsync(int id) => await db.MstDepartments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDepartment> CreateAsync(MstDepartmentCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.DepartmentCode, "BizidNDMSSalesCloud.Mst_Department_Create_InvalidDepartmentCode", "DepartmentCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.DepartmentName, "BizidNDMSSalesCloud.Mst_Department_Create_InvalidDepartmentName", "DepartmentName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "BizidNDMSSalesCloud.Mst_Department_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstDepartments.AsNoTracking().AnyAsync(x => x.DepartmentCode == k))
            throw new CarDomainException("BizidNDMSSalesCloud.Mst_Department_CheckDB_DepartmentExist", $"Phòng ban '{k}' đã tồn tại.", 409);
        var e = new MstDepartment { DepartmentCode = k, DepartmentName = name, DepartmentDesc = req.DepartmentDesc?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDepartments.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDepartment> UpdateAsync(string code, MstDepartmentUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstDepartments.FirstOrDefaultAsync(x => x.DepartmentCode == k);
        if (e == null) throw new CarDomainException("BizidNDMSSalesCloud.Mst_Department_CheckDB_DepartmentNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.DepartmentName is not null) e.DepartmentName = Wave17Guard.RequireKey(req.DepartmentName, "BizidNDMSSalesCloud.Mst_Department_UpdateX_InvalidDepartmentName", "DepartmentName không được rỗng.");
        if (req.DepartmentDesc is not null) e.DepartmentDesc = req.DepartmentDesc.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "BizidNDMSSalesCloud.Mst_Department_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "BizidNDMSSalesCloud.Mst_Department_Delete", "DepartmentCode không được rỗng.");
        var e = await db.MstDepartments.FirstOrDefaultAsync(x => x.DepartmentCode == k);
        if (e == null) throw new CarDomainException("BizidNDMSSalesCloud.Mst_Department_CheckDB_DepartmentNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstDepartments.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDepartmentFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Department", ["Mã PB", "Tên PB", "Mô tả", "Hoạt động"], res.Items, x => [x.DepartmentCode, x.DepartmentName, x.DepartmentDesc, x.FlagActive]);
    }
}

// 12. MstDevicePriceSpec
public class MstDevicePriceSpecFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDevicePriceSpecCreateReq { public string DeviceTypeCode { get; set; } = ""; public string SpecCode { get; set; } = ""; public string DeviceCode { get; set; } = ""; public string EffectiveDate { get; set; } = ""; public string DeviceName { get; set; } = ""; public decimal Price { get; set; } public decimal VAT { get; set; } public decimal? PriceVAT { get; set; } public string? SpecDescription { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstDevicePriceSpecUpdateReq { public string? DeviceName { get; set; } public decimal? Price { get; set; } public decimal? VAT { get; set; } public decimal? PriceVAT { get; set; } public string? SpecDescription { get; set; } public string? FlagActive { get; set; } }
public interface IMstDevicePriceSpecService
{
    Task<PagedResult<MstDevicePriceSpec>> SearchAsync(MstDevicePriceSpecFilter f);
    Task<List<MstDevicePriceSpec>> GetAllAsync();
    Task<MstDevicePriceSpec?> GetByCodeAsync(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate);
    Task<MstDevicePriceSpec?> GetByIdAsync(int id);
    Task<MstDevicePriceSpec> CreateAsync(MstDevicePriceSpecCreateReq req, string user);
    Task<MstDevicePriceSpec> UpdateAsync(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate, MstDevicePriceSpecUpdateReq req, string user);
    Task DeleteAsync(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate);
    Task<byte[]> ExportAsync(MstDevicePriceSpecFilter f);
}
public class MstDevicePriceSpecService(AppDbContext db) : IMstDevicePriceSpecService
{
    public async Task<PagedResult<MstDevicePriceSpec>> SearchAsync(MstDevicePriceSpecFilter f)
    {
        var q = db.MstDevicePriceSpecs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DeviceTypeCode, pat, "\\") || EF.Functions.Like(x.SpecCode, pat, "\\") || EF.Functions.Like(x.DeviceCode, pat, "\\") || EF.Functions.Like(x.DeviceName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DeviceTypeCode).ThenBy(x => x.SpecCode).ThenBy(x => x.DeviceCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDevicePriceSpec>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDevicePriceSpec>> GetAllAsync() => await db.MstDevicePriceSpecs.AsNoTracking().OrderBy(x => x.DeviceTypeCode).ToListAsync();
    public async Task<MstDevicePriceSpec?> GetByCodeAsync(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate)
    {
        var dt = Wave17Guard.RequireKey(deviceTypeCode, "ErridNDMSSales.Mst_DevicePrice_Spec_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_DevicePrice_Spec_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(deviceCode, "ErridNDMSSales.Mst_DevicePrice_Spec_GetByCode_Input_KeyIsEmpty", "DeviceCode không được rỗng.");
        var ed = Wave17Guard.RequireKey(effectiveDate, "ErridNDMSSales.Mst_DevicePrice_Spec_GetByCode_Input_KeyIsEmpty", "EffectiveDate không được rỗng.");
        return await db.MstDevicePriceSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp && x.DeviceCode == dc && x.EffectiveDate == ed);
    }
    public async Task<MstDevicePriceSpec?> GetByIdAsync(int id) => await db.MstDevicePriceSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDevicePriceSpec> CreateAsync(MstDevicePriceSpecCreateReq req, string user)
    {
        var dt = Wave17Guard.RequireKey(req.DeviceTypeCode, "ErridNDMSSales.Mst_DevicePrice_Spec_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_DevicePrice_Spec_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        var dc = Wave17Guard.RequireKey(req.DeviceCode, "ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidDeviceCode", "DeviceCode không được rỗng.");
        var ed = Wave17Guard.RequireKey(req.EffectiveDate, "ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidEffectiveDate", "EffectiveDate không được rỗng.");
        var dn = Wave17Guard.RequireKey(req.DeviceName, "ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidDeviceName", "DeviceName không được rỗng.");
        if (req.Price < 0) throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidPrice", "Price phải >= 0.");
        if (req.VAT < 0 || req.VAT > 100) throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidVAT", "VAT phải từ 0 đến 100.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DevicePrice_Spec_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstDevicePriceSpecs.AsNoTracking().AnyAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp && x.DeviceCode == dc && x.EffectiveDate == ed))
            throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CheckDB_DevicePrice_SpecExist", $"Giá thiết bị '{dt}/{sp}/{dc}/{ed}' đã tồn tại.", 409);
        var pVat = req.PriceVAT ?? Math.Round(req.Price * (1m + req.VAT / 100m), 0, MidpointRounding.AwayFromZero);
        var e = new MstDevicePriceSpec { DeviceTypeCode = dt, SpecCode = sp, DeviceCode = dc, EffectiveDate = ed, DeviceName = dn, Price = req.Price, VAT = req.VAT, PriceVAT = pVat, SpecDescription = req.SpecDescription?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDevicePriceSpecs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDevicePriceSpec> UpdateAsync(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate, MstDevicePriceSpecUpdateReq req, string user)
    {
        var dt = (deviceTypeCode ?? "").Trim(); var sp = (specCode ?? "").Trim(); var dc = (deviceCode ?? "").Trim(); var ed = (effectiveDate ?? "").Trim();
        var e = await db.MstDevicePriceSpecs.FirstOrDefaultAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp && x.DeviceCode == dc && x.EffectiveDate == ed);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CheckDB_DevicePrice_SpecNotFound", $"Không tìm thấy '{dt}/{sp}/{dc}/{ed}'.", 404);
        if (req.DeviceName is not null) e.DeviceName = Wave17Guard.RequireKey(req.DeviceName, "ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidDeviceName", "DeviceName không được rỗng.");
        if (req.Price is not null) { if (req.Price < 0) throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidPrice", "Price phải >= 0."); e.Price = req.Price.Value; }
        if (req.VAT is not null) { if (req.VAT < 0 || req.VAT > 100) throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CreateMulti_InvalidVAT", "VAT phải từ 0 đến 100."); e.VAT = req.VAT.Value; }
        if (req.PriceVAT is not null) e.PriceVAT = req.PriceVAT.Value;
        else if (req.Price is not null || req.VAT is not null) e.PriceVAT = Math.Round(e.Price * (1m + e.VAT / 100m), 0, MidpointRounding.AwayFromZero);
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DevicePrice_Spec_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string deviceTypeCode, string specCode, string deviceCode, string effectiveDate)
    {
        var dt = (deviceTypeCode ?? "").Trim(); var sp = (specCode ?? "").Trim(); var dc = (deviceCode ?? "").Trim(); var ed = (effectiveDate ?? "").Trim();
        var e = await db.MstDevicePriceSpecs.FirstOrDefaultAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp && x.DeviceCode == dc && x.EffectiveDate == ed);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DevicePrice_Spec_CheckDB_DevicePrice_SpecNotFound", $"Không tìm thấy '{dt}/{sp}/{dc}/{ed}'.", 404);
        db.MstDevicePriceSpecs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDevicePriceSpecFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DevicePrice_Spec", ["Loại TB", "Spec", "Mã TB", "Ngày HL", "Tên TB", "Giá", "VAT", "Giá VAT", "Hoạt động"], res.Items,
            x => [x.DeviceTypeCode, x.SpecCode, x.DeviceCode, x.EffectiveDate, x.DeviceName, x.Price, x.VAT, x.PriceVAT, x.FlagActive]);
    }
}

// 13. MstDeviceType
public class MstDeviceTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDeviceTypeCreateReq { public string DeviceTypeCode { get; set; } = ""; public string DeviceTypeName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstDeviceTypeUpdateReq { public string? DeviceTypeName { get; set; } public string? FlagActive { get; set; } }
public interface IMstDeviceTypeService
{
    Task<PagedResult<MstDeviceType>> SearchAsync(MstDeviceTypeFilter f);
    Task<List<MstDeviceType>> GetAllAsync();
    Task<MstDeviceType?> GetByCodeAsync(string code);
    Task<MstDeviceType?> GetByIdAsync(int id);
    Task<MstDeviceType> CreateAsync(MstDeviceTypeCreateReq req, string user);
    Task<MstDeviceType> UpdateAsync(string code, MstDeviceTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDeviceTypeFilter f);
}
public class MstDeviceTypeService(AppDbContext db) : IMstDeviceTypeService
{
    public async Task<PagedResult<MstDeviceType>> SearchAsync(MstDeviceTypeFilter f)
    {
        var q = db.MstDeviceTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DeviceTypeCode, pat, "\\") || EF.Functions.Like(x.DeviceTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DeviceTypeCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDeviceType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDeviceType>> GetAllAsync() => await db.MstDeviceTypes.AsNoTracking().OrderBy(x => x.DeviceTypeCode).ToListAsync();
    public async Task<MstDeviceType?> GetByCodeAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DeviceType_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        return await db.MstDeviceTypes.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceTypeCode == k);
    }
    public async Task<MstDeviceType?> GetByIdAsync(int id) => await db.MstDeviceTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDeviceType> CreateAsync(MstDeviceTypeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.DeviceTypeCode, "ErridNDMSSales.Mst_DeviceType_Create_InvalidDeviceTypeCode", "DeviceTypeCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.DeviceTypeName, "ErridNDMSSales.Mst_DeviceType_Create_InvalidDeviceTypeName", "DeviceTypeName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DeviceType_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstDeviceTypes.AsNoTracking().AnyAsync(x => x.DeviceTypeCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_DeviceType_CheckDB_DeviceTypeCodeExist", $"Loại thiết bị '{k}' đã tồn tại.", 409);
        var e = new MstDeviceType { DeviceTypeCode = k, DeviceTypeName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDeviceTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDeviceType> UpdateAsync(string code, MstDeviceTypeUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DeviceType_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var e = await db.MstDeviceTypes.FirstOrDefaultAsync(x => x.DeviceTypeCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DeviceType_CheckDB_DeviceTypeCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.DeviceTypeName is not null) e.DeviceTypeName = Wave17Guard.RequireKey(req.DeviceTypeName, "ErridNDMSSales.Mst_DeviceType_Update_InvalidDeviceTypeName", "DeviceTypeName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DeviceType_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_DeviceType_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var e = await db.MstDeviceTypes.FirstOrDefaultAsync(x => x.DeviceTypeCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DeviceType_CheckDB_DeviceTypeCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstDeviceTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDeviceTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DeviceType", ["Mã loại TB", "Tên loại TB", "Hoạt động"], res.Items, x => [x.DeviceTypeCode, x.DeviceTypeName, x.FlagActive]);
    }
}

// 14. MstDeviceTypeSpec
public class MstDeviceTypeSpecFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDeviceTypeSpecCreateReq { public string DeviceTypeCode { get; set; } = ""; public string SpecCode { get; set; } = ""; public string? FlagActive { get; set; } = "1"; public string? DeviceTypeName { get; set; } public string? SpecDescription { get; set; } }
public class MstDeviceTypeSpecUpdateReq { public string? FlagActive { get; set; } public string? DeviceTypeName { get; set; } public string? SpecDescription { get; set; } }
public interface IMstDeviceTypeSpecService
{
    Task<PagedResult<MstDeviceTypeSpec>> SearchAsync(MstDeviceTypeSpecFilter f);
    Task<List<MstDeviceTypeSpec>> GetAllAsync();
    Task<MstDeviceTypeSpec?> GetByCodeAsync(string deviceTypeCode, string specCode);
    Task<MstDeviceTypeSpec?> GetByIdAsync(int id);
    Task<MstDeviceTypeSpec> CreateAsync(MstDeviceTypeSpecCreateReq req, string user);
    Task<MstDeviceTypeSpec> UpdateAsync(string deviceTypeCode, string specCode, MstDeviceTypeSpecUpdateReq req, string user);
    Task DeleteAsync(string deviceTypeCode, string specCode);
    Task<byte[]> ExportAsync(MstDeviceTypeSpecFilter f);
}
public class MstDeviceTypeSpecService(AppDbContext db) : IMstDeviceTypeSpecService
{
    public async Task<PagedResult<MstDeviceTypeSpec>> SearchAsync(MstDeviceTypeSpecFilter f)
    {
        var q = db.MstDeviceTypeSpecs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DeviceTypeCode, pat, "\\") || EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DeviceTypeCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDeviceTypeSpec>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDeviceTypeSpec>> GetAllAsync() => await db.MstDeviceTypeSpecs.AsNoTracking().OrderBy(x => x.DeviceTypeCode).ThenBy(x => x.SpecCode).ToListAsync();
    public async Task<MstDeviceTypeSpec?> GetByCodeAsync(string deviceTypeCode, string specCode)
    {
        var dt = Wave17Guard.RequireKey(deviceTypeCode, "ErridNDMSSales.Mst_DeviceType_Spec_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_DeviceType_Spec_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        return await db.MstDeviceTypeSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp);
    }
    public async Task<MstDeviceTypeSpec?> GetByIdAsync(int id) => await db.MstDeviceTypeSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDeviceTypeSpec> CreateAsync(MstDeviceTypeSpecCreateReq req, string user)
    {
        var dt = Wave17Guard.RequireKey(req.DeviceTypeCode, "ErridNDMSSales.Mst_DeviceType_Spec_Create_InvalidDeviceTypeCode", "DeviceTypeCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(req.SpecCode, "ErridNDMSSales.Mst_DeviceType_Spec_Create_InvalidSpecCode", "SpecCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DeviceType_Spec_CreateMulti_InvalidFlagActive", "FlagActive");
        if (await db.MstDeviceTypeSpecs.AsNoTracking().AnyAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp))
            throw new CarDomainException("ErridNDMSSales.Mst_DeviceType_Spec_CheckDB_DeviceType_SpecExist", $"Thiết bị-Spec '{dt}/{sp}' đã tồn tại.", 409);
        var e = new MstDeviceTypeSpec { DeviceTypeCode = dt, SpecCode = sp, FlagActive = fa, DeviceTypeName = req.DeviceTypeName?.Trim(), SpecDescription = req.SpecDescription?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDeviceTypeSpecs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDeviceTypeSpec> UpdateAsync(string deviceTypeCode, string specCode, MstDeviceTypeSpecUpdateReq req, string user)
    {
        var dt = Wave17Guard.RequireKey(deviceTypeCode, "ErridNDMSSales.Mst_DeviceType_Spec_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_DeviceType_Spec_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        var e = await db.MstDeviceTypeSpecs.FirstOrDefaultAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DeviceType_Spec_CheckDB_DeviceType_SpecNotFound", $"Không tìm thấy '{dt}/{sp}'.", 404);
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DeviceType_Spec_CreateMulti_InvalidFlagActive", "FlagActive");
        if (req.DeviceTypeName is not null) e.DeviceTypeName = req.DeviceTypeName.Trim();
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string deviceTypeCode, string specCode)
    {
        var dt = Wave17Guard.RequireKey(deviceTypeCode, "ErridNDMSSales.Mst_DeviceType_Spec_GetByCode_Input_KeyIsEmpty", "DeviceTypeCode không được rỗng.");
        var sp = Wave17Guard.RequireKey(specCode, "ErridNDMSSales.Mst_DeviceType_Spec_GetByCode_Input_KeyIsEmpty", "SpecCode không được rỗng.");
        var e = await db.MstDeviceTypeSpecs.FirstOrDefaultAsync(x => x.DeviceTypeCode == dt && x.SpecCode == sp);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DeviceType_Spec_CheckDB_DeviceType_SpecNotFound", $"Không tìm thấy '{dt}/{sp}'.", 404);
        db.MstDeviceTypeSpecs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDeviceTypeSpecFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DeviceType_Spec", ["Loại TB", "Spec", "Tên loại TB", "Hoạt động"], res.Items, x => [x.DeviceTypeCode, x.SpecCode, x.DeviceTypeName, x.FlagActive]);
    }
}

// 15. MstDiscount
public class MstDiscountFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDiscountCreateReq { public string EffectiveDate { get; set; } = ""; public string? EffectiveDateEnd { get; set; } public decimal DiscountPercent { get; set; } public decimal PenaltyPercent { get; set; } public decimal FnExpPercent { get; set; } public decimal PmtDsTCGPercent { get; set; } public decimal PenaltyPercentTCKT { get; set; } }
public class MstDiscountUpdateReq { public string? EffectiveDateEnd { get; set; } public decimal? DiscountPercent { get; set; } public decimal? PenaltyPercent { get; set; } public decimal? FnExpPercent { get; set; } public decimal? PmtDsTCGPercent { get; set; } public decimal? PenaltyPercentTCKT { get; set; } }
public interface IMstDiscountService
{
    Task<PagedResult<MstDiscount>> SearchAsync(MstDiscountFilter f);
    Task<List<MstDiscount>> GetActiveAsync();
    Task<MstDiscount?> GetByCodeAsync(string effectiveDate);
    Task<MstDiscount?> GetByIdAsync(int id);
    Task<MstDiscount> CreateAsync(MstDiscountCreateReq req, string user);
    Task<MstDiscount> UpdateAsync(string effectiveDate, MstDiscountUpdateReq req, string user);
    Task DeleteAsync(string effectiveDate);
    Task<byte[]> ExportAsync(MstDiscountFilter f);
}
public class MstDiscountService(AppDbContext db) : IMstDiscountService
{
    public async Task<PagedResult<MstDiscount>> SearchAsync(MstDiscountFilter f)
    {
        var q = db.MstDiscounts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.EffectiveDate, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.EffectiveDate).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDiscount>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDiscount>> GetActiveAsync()
    {
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return await db.MstDiscounts.AsNoTracking()
            .Where(x => string.Compare(x.EffectiveDate, today) <= 0
                && (string.IsNullOrEmpty(x.EffectiveDateEnd) || string.Compare(x.EffectiveDateEnd, today) >= 0))
            .OrderByDescending(x => x.EffectiveDate)
            .ToListAsync();
    }
    public async Task<MstDiscount?> GetByCodeAsync(string effectiveDate) => await db.MstDiscounts.AsNoTracking().FirstOrDefaultAsync(x => x.EffectiveDate == (effectiveDate ?? "").Trim());
    public async Task<MstDiscount?> GetByIdAsync(int id) => await db.MstDiscounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDiscount> CreateAsync(MstDiscountCreateReq req, string user)
    {
        var ed = Wave17Guard.RequireKey(req.EffectiveDate, "Erridn.DMSSales.CmSys_InvalidStdCode", "EffectiveDate không được rỗng.");
        if (req.DiscountPercent < 0 || req.PenaltyPercent < 0 || req.FnExpPercent < 0 || req.PmtDsTCGPercent < 0 || req.PenaltyPercentTCKT < 0)
            throw new CarDomainException("Erridn.DMSSales.CmSys_InvalidStdCode", "Tỷ lệ chiết khấu/phạt phải >= 0.");
        if (await db.MstDiscounts.AsNoTracking().AnyAsync(x => x.EffectiveDate == ed))
            throw new CarDomainException("ErridNDMSSales.Mst_Discount_Get", $"Cấu hình ngày '{ed}' đã tồn tại.", 409);
        var e = new MstDiscount { EffectiveDate = ed, EffectiveDateEnd = req.EffectiveDateEnd?.Trim(), DiscountPercent = req.DiscountPercent, PenaltyPercent = req.PenaltyPercent, FnExpPercent = req.FnExpPercent, PmtDsTCGPercent = req.PmtDsTCGPercent, PenaltyPercentTCKT = req.PenaltyPercentTCKT, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstDiscounts.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDiscount> UpdateAsync(string effectiveDate, MstDiscountUpdateReq req, string user)
    {
        var ed = (effectiveDate ?? "").Trim();
        var e = await db.MstDiscounts.FirstOrDefaultAsync(x => x.EffectiveDate == ed);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Discount_Get", $"Không tìm thấy '{ed}'.", 404);
        if (req.EffectiveDateEnd is not null) e.EffectiveDateEnd = req.EffectiveDateEnd.Trim();
        if (req.DiscountPercent is not null) { if (req.DiscountPercent < 0) throw new CarDomainException("Erridn.DMSSales.CmSys_InvalidStdCode", "DiscountPercent phải >= 0."); e.DiscountPercent = req.DiscountPercent.Value; }
        if (req.PenaltyPercent is not null) { if (req.PenaltyPercent < 0) throw new CarDomainException("Erridn.DMSSales.CmSys_InvalidStdCode", "PenaltyPercent phải >= 0."); e.PenaltyPercent = req.PenaltyPercent.Value; }
        if (req.FnExpPercent is not null) { if (req.FnExpPercent < 0) throw new CarDomainException("Erridn.DMSSales.CmSys_InvalidStdCode", "FnExpPercent phải >= 0."); e.FnExpPercent = req.FnExpPercent.Value; }
        if (req.PmtDsTCGPercent is not null) { if (req.PmtDsTCGPercent < 0) throw new CarDomainException("Erridn.DMSSales.CmSys_InvalidStdCode", "PmtDsTCGPercent phải >= 0."); e.PmtDsTCGPercent = req.PmtDsTCGPercent.Value; }
        if (req.PenaltyPercentTCKT is not null) { if (req.PenaltyPercentTCKT < 0) throw new CarDomainException("Erridn.DMSSales.CmSys_InvalidStdCode", "PenaltyPercentTCKT phải >= 0."); e.PenaltyPercentTCKT = req.PenaltyPercentTCKT.Value; }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string effectiveDate)
    {
        var ed = (effectiveDate ?? "").Trim();
        var e = await db.MstDiscounts.FirstOrDefaultAsync(x => x.EffectiveDate == ed);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Discount_Get", $"Không tìm thấy '{ed}'.", 404);
        db.MstDiscounts.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDiscountFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Discount", ["Từ ngày", "Đến ngày", "CK (%)", "Phạt (%)", "CPTC (%)", "CK TCG (%)", "Phạt TCKT (%)"], res.Items,
            x => [x.EffectiveDate, x.EffectiveDateEnd, x.DiscountPercent, x.PenaltyPercent, x.FnExpPercent, x.PmtDsTCGPercent, x.PenaltyPercentTCKT]);
    }
}

// 16. MstDistrict
public class MstDistrictFilter { public string? KeyWord { get; set; } public string? ProvinceCode { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDistrictCreateReq { public string DistrictCode { get; set; } = ""; public string ProvinceCode { get; set; } = ""; public string DistrictName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstDistrictUpdateReq { public string? DistrictName { get; set; } public string? FlagActive { get; set; } }
public interface IMstDistrictService
{
    Task<PagedResult<MstDistrict>> SearchAsync(MstDistrictFilter f);
    Task<List<MstDistrict>> GetAllActiveAsync();
    Task<List<MstDistrict>> GetByProvinceCodeAsync(string provinceCode);
    Task<MstDistrict?> GetByCodeAsync(string districtCode, string provinceCode);
    Task<MstDistrict?> GetByIdAsync(int id);
    Task<MstDistrict> CreateAsync(MstDistrictCreateReq req, string user);
    Task<MstDistrict> UpdateAsync(string districtCode, string provinceCode, MstDistrictUpdateReq req, string user);
    Task DeleteAsync(string districtCode, string provinceCode);
    Task<byte[]> ExportAsync(MstDistrictFilter f);
}
public class MstDistrictService(AppDbContext db) : IMstDistrictService
{
    public async Task<PagedResult<MstDistrict>> SearchAsync(MstDistrictFilter f)
    {
        var q = db.MstDistricts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DistrictCode, pat, "\\") || EF.Functions.Like(x.DistrictName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ProvinceCode)) q = q.Where(x => x.ProvinceCode == f.ProvinceCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ProvinceCode).ThenBy(x => x.DistrictCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDistrict>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstDistrict>> GetAllActiveAsync() => await db.MstDistricts.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DistrictCode).ToListAsync();
    public async Task<List<MstDistrict>> GetByProvinceCodeAsync(string provinceCode) => await db.MstDistricts.AsNoTracking().Where(x => x.ProvinceCode == (provinceCode ?? "").Trim() && x.FlagActive == "1").OrderBy(x => x.DistrictCode).ToListAsync();
    public async Task<MstDistrict?> GetByCodeAsync(string districtCode, string provinceCode) => await db.MstDistricts.AsNoTracking().FirstOrDefaultAsync(x => x.DistrictCode == (districtCode ?? "").Trim() && x.ProvinceCode == (provinceCode ?? "").Trim());
    public async Task<MstDistrict?> GetByIdAsync(int id) => await db.MstDistricts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDistrict> CreateAsync(MstDistrictCreateReq req, string user)
    {
        var dc = Wave17Guard.RequireKey(req.DistrictCode, "ErridNDMSSales.Mst_District_Create_InvalidDistrictCode", "DistrictCode không được rỗng.");
        var pc = Wave17Guard.RequireKey(req.ProvinceCode, "ErridNDMSSales.Mst_District_Create_InvalidInput", "ProvinceCode không được rỗng.");
        var dn = Wave17Guard.RequireKey(req.DistrictName, "ErridNDMSSales.Mst_District_Create_InvalidDistrictName", "DistrictName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_District_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstDistricts.AsNoTracking().AnyAsync(x => x.DistrictCode == dc && x.ProvinceCode == pc))
            throw new CarDomainException("ErridNDMSSales.Mst_District_CheckDB_DistrictExist", $"Quận/Huyện '{dc}/{pc}' đã tồn tại.", 409);
        var e = new MstDistrict { DistrictCode = dc, ProvinceCode = pc, DistrictName = dn, FlagActive = fa, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstDistricts.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstDistrict> UpdateAsync(string districtCode, string provinceCode, MstDistrictUpdateReq req, string user)
    {
        var dc = (districtCode ?? "").Trim(); var pc = (provinceCode ?? "").Trim();
        var e = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == dc && x.ProvinceCode == pc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_District_CheckDB_DistrictNotFound", $"Không tìm thấy '{dc}/{pc}'.", 404);
        if (req.DistrictName is not null) e.DistrictName = Wave17Guard.RequireKey(req.DistrictName, "ErridNDMSSales.Mst_District_Update_InvalidDistrictName", "DistrictName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_District_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string districtCode, string provinceCode)
    {
        var dc = Wave17Guard.RequireKey(districtCode, "ErridNDMSSales.Mst_District_Delete_InvalidInput", "DistrictCode không được rỗng.");
        var pc = Wave17Guard.RequireKey(provinceCode, "ErridNDMSSales.Mst_District_Delete_InvalidInput", "ProvinceCode không được rỗng.");
        var e = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == dc && x.ProvinceCode == pc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_District_CheckDB_DistrictNotFound", $"Không tìm thấy '{dc}/{pc}'.", 404);
        db.MstDistricts.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstDistrictFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_District", ["Mã Q/H", "Mã Tỉnh", "Tên Quận/Huyện", "Hoạt động"], res.Items, x => [x.DistrictCode, x.ProvinceCode, x.DistrictName, x.FlagActive]);
    }
}

// 17. MstDOATCondition
public class MstDOATConditionFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstDOATConditionCreateReq
{
    public string? DOATConditionCode { get; set; }
    public string EffDateStart { get; set; } = "";
    public string EffDateEnd { get; set; } = "";
    public string? FlagCQEndDate { get; set; } = "0";
    public string? FlagTaxPaymentDate { get; set; } = "0";
    public string? FlagPtmCoc { get; set; } = "0";
    public string? FlagModel { get; set; } = "0";
    public decimal ValFrom { get; set; }
    public decimal ValTo { get; set; }
    public string? FlagDutyComplete { get; set; } = "0";
    public decimal DutyCompleteValFrom { get; set; }
    public decimal DutyCompleteValTo { get; set; }
    public string? FlagActive { get; set; } = "1";
    public List<string>? ModelCodes { get; set; }
}
public class MstDOATConditionUpdateReq
{
    public string? EffDateStart { get; set; }
    public string? EffDateEnd { get; set; }
    public string? FlagCQEndDate { get; set; }
    public string? FlagTaxPaymentDate { get; set; }
    public string? FlagPtmCoc { get; set; }
    public string? FlagModel { get; set; }
    public decimal? ValFrom { get; set; }
    public decimal? ValTo { get; set; }
    public string? FlagDutyComplete { get; set; }
    public decimal? DutyCompleteValFrom { get; set; }
    public decimal? DutyCompleteValTo { get; set; }
    public string? FlagActive { get; set; }
    public List<string>? ModelCodes { get; set; }
}
public interface IMstDOATConditionService
{
    Task<PagedResult<MstDOATCondition>> SearchAsync(MstDOATConditionFilter f);
    Task<string> GetSeqAsync();
    Task<MstDOATCondition?> GetByCodeAsync(string code);
    Task<MstDOATCondition?> GetByIdAsync(int id);
    Task<MstDOATCondition> CreateAsync(MstDOATConditionCreateReq req, string user);
    Task<MstDOATCondition> UpdateAsync(string code, MstDOATConditionUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstDOATConditionFilter f);
}
public class MstDOATConditionService(AppDbContext db) : IMstDOATConditionService
{
    public async Task<PagedResult<MstDOATCondition>> SearchAsync(MstDOATConditionFilter f)
    {
        var q = db.MstDOATConditions.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DOATConditionCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstDOATCondition>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<string> GetSeqAsync()
    {
        var cnt = await db.MstDOATConditions.AsNoTracking().CountAsync();
        return $"DOAT-{DateTime.UtcNow:yyyyMMdd}-{(cnt + 1):D3}";
    }
    public async Task<MstDOATCondition?> GetByCodeAsync(string code)
        => await db.MstDOATConditions.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.DOATConditionCode == (code ?? "").Trim());
    public async Task<MstDOATCondition?> GetByIdAsync(int id)
        => await db.MstDOATConditions.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstDOATCondition> CreateAsync(MstDOATConditionCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.DOATConditionCode) ? await GetSeqAsync() : req.DOATConditionCode.Trim();
        var s = Wave17Guard.RequireKey(req.EffDateStart, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidEffDateStart", "EffDateStart không được rỗng.");
        var eDate = Wave17Guard.RequireKey(req.EffDateEnd, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidEffDateEnd", "EffDateEnd không được rỗng.");
        if (string.Compare(s, eDate, StringComparison.Ordinal) > 0)
            throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_InvalidEffDateEndAfterEffDateStart", "EffDateEnd phải >= EffDateStart.");
        var fcq = Wave17Guard.Flag01(req.FlagCQEndDate, "0", "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagCQEndDate", "FlagCQEndDate");
        var ftax = Wave17Guard.Flag01(req.FlagTaxPaymentDate, "0", "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagTaxPaymentDate", "FlagTaxPaymentDate");
        var fcoc = Wave17Guard.Flag01(req.FlagPtmCoc, "0", "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagPtmCoc", "FlagPtmCoc");
        var fmod = Wave17Guard.Flag01(req.FlagModel, "0", "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagModel", "FlagModel");
        var fduty = Wave17Guard.Flag01(req.FlagDutyComplete, "0", "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagDutyComplete", "FlagDutyComplete");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_DOATCondition_CheckDB_FlagActiveNotMatched", "FlagActive");

        decimal vf = 0m, vt = 0m, df = 0m, dt = 0m;
        if (fcoc == "1")
        {
            if (req.ValFrom < 0 || req.ValTo < 0 || req.ValFrom > req.ValTo)
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_InvalidVal", "Khoảng % thanh toán cọc không hợp lệ.");
            vf = req.ValFrom; vt = req.ValTo;
        }
        if (fduty == "1")
        {
            if (req.DutyCompleteValFrom < 0 || req.DutyCompleteValTo < 0 || req.DutyCompleteValFrom > req.DutyCompleteValTo)
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_InvalidDutyCompleteVal", "Khoảng % hoàn thành nghĩa vụ không hợp lệ.");
            df = req.DutyCompleteValFrom; dt = req.DutyCompleteValTo;
        }
        if (await db.MstDOATConditions.AsNoTracking().AnyAsync(x => x.DOATConditionCode == code))
            throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_CheckDB_MstDOATConditionExist", $"Điều kiện '{code}' đã tồn tại.", 409);

        var distinctModels = (req.ModelCodes ?? []).Select(m => (m ?? "").Trim()).Where(m => m.Length > 0).Distinct().ToList();
        if (fmod == "1" && distinctModels.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_Input_DOATConditionDtlInvalid", "Khi FlagModel = 1 phải có ít nhất 1 Model chi tiết.");
        var now = DateTime.UtcNow;
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (fa == "1")
            {
                foreach (var old in await db.MstDOATConditions.Where(x => x.FlagActive == "1" && x.DOATConditionCode != code).ToListAsync())
                {
                    old.FlagActive = "0";
                    old.LogLUDateTime = now;
                    old.LogLUBy = user;
                }
            }
            var item = new MstDOATCondition
            {
                DOATConditionCode = code, EffDateStart = s, EffDateEnd = eDate,
                FlagCQEndDate = fcq, FlagTaxPaymentDate = ftax, FlagPtmCoc = fcoc, FlagModel = fmod,
                ValFrom = vf, ValTo = vt, FlagDutyComplete = fduty, DutyCompleteValFrom = df, DutyCompleteValTo = dt,
                CreateDTime = now, CreateBy = user, FlagActive = fa, LogLUDateTime = now, LogLUBy = user,
                Details = distinctModels.Select(m => new MstDOATConditionDtl { DOATConditionCode = code, ModelCode = m }).ToList()
            };
            db.MstDOATConditions.Add(item);
            await db.SaveChangesAsync();
            if (await db.MstDOATConditions.AsNoTracking().CountAsync(x => x.FlagActive == "1") > 1)
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_MoreThanOneDOATConditionCodeActive", "Chỉ được phép có tối đa 1 điều kiện DOAT đang hoạt động.");
            return item;
        });
    }
    public async Task<MstDOATCondition> UpdateAsync(string code, MstDOATConditionUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstDOATConditions.Include(x => x.Details).FirstOrDefaultAsync(x => x.DOATConditionCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_CheckDB_MstDOATConditionNotFound", $"Không tìm thấy '{k}'.", 404);
            if (req.EffDateStart is not null) e.EffDateStart = Wave17Guard.RequireKey(req.EffDateStart, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidEffDateStart", "EffDateStart không được rỗng.");
            if (req.EffDateEnd is not null) e.EffDateEnd = Wave17Guard.RequireKey(req.EffDateEnd, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidEffDateEnd", "EffDateEnd không được rỗng.");
            if (string.Compare(e.EffDateStart, e.EffDateEnd, StringComparison.Ordinal) > 0)
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_InvalidEffDateEndAfterEffDateStart", "EffDateEnd phải >= EffDateStart.");
            if (req.FlagCQEndDate is not null) e.FlagCQEndDate = Wave17Guard.RequireFlag01(req.FlagCQEndDate, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagCQEndDate", "FlagCQEndDate");
            if (req.FlagTaxPaymentDate is not null) e.FlagTaxPaymentDate = Wave17Guard.RequireFlag01(req.FlagTaxPaymentDate, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagTaxPaymentDate", "FlagTaxPaymentDate");
            if (req.FlagPtmCoc is not null) e.FlagPtmCoc = Wave17Guard.RequireFlag01(req.FlagPtmCoc, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagPtmCoc", "FlagPtmCoc");
            if (req.FlagModel is not null) e.FlagModel = Wave17Guard.RequireFlag01(req.FlagModel, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagModel", "FlagModel");
            if (req.FlagDutyComplete is not null) e.FlagDutyComplete = Wave17Guard.RequireFlag01(req.FlagDutyComplete, "ErridNDMSSales.Mst_DOATCondition_Add_InvalidFlagDutyComplete", "FlagDutyComplete");
            if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_DOATCondition_CheckDB_FlagActiveNotMatched", "FlagActive");
            if (req.ValFrom is not null) e.ValFrom = req.ValFrom.Value;
            if (req.ValTo is not null) e.ValTo = req.ValTo.Value;
            if (e.FlagPtmCoc == "1" && (e.ValFrom < 0 || e.ValTo < 0 || e.ValFrom > e.ValTo))
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_InvalidVal", "Khoảng % thanh toán cọc không hợp lệ.");
            if (req.DutyCompleteValFrom is not null) e.DutyCompleteValFrom = req.DutyCompleteValFrom.Value;
            if (req.DutyCompleteValTo is not null) e.DutyCompleteValTo = req.DutyCompleteValTo.Value;
            if (e.FlagDutyComplete == "1" && (e.DutyCompleteValFrom < 0 || e.DutyCompleteValTo < 0 || e.DutyCompleteValFrom > e.DutyCompleteValTo))
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_InvalidDutyCompleteVal", "Khoảng % hoàn thành nghĩa vụ không hợp lệ.");
            if (req.ModelCodes is not null)
            {
                var distinctModels = req.ModelCodes.Select(m => (m ?? "").Trim()).Where(m => m.Length > 0).Distinct().ToList();
                if (e.FlagModel == "1" && distinctModels.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_Input_DOATConditionDtlInvalid", "Khi FlagModel = 1 phải có ít nhất 1 Model chi tiết.");
                db.MstDOATConditionDtls.RemoveRange(e.Details);
                e.Details = distinctModels.Select(m => new MstDOATConditionDtl { MstDOATConditionId = e.Id, DOATConditionCode = e.DOATConditionCode, ModelCode = m }).ToList();
            }
            else if (e.FlagModel == "1" && e.Details.Count == 0)
            {
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_Input_DOATConditionDtlInvalid", "Khi FlagModel = 1 phải có ít nhất 1 Model chi tiết.");
            }
            if (e.FlagActive == "1")
            {
                foreach (var old in await db.MstDOATConditions.Where(x => x.FlagActive == "1" && x.DOATConditionCode != k).ToListAsync())
                {
                    old.FlagActive = "0";
                    old.LogLUDateTime = DateTime.UtcNow;
                    old.LogLUBy = user;
                }
            }
            e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
            await db.SaveChangesAsync();
            if (await db.MstDOATConditions.AsNoTracking().CountAsync(x => x.FlagActive == "1") > 1)
                throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_Add_MoreThanOneDOATConditionCodeActive", "Chỉ được phép có tối đa 1 điều kiện DOAT đang hoạt động.");
            return e;
        });
    }
    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstDOATConditions.Include(x => x.Details).FirstOrDefaultAsync(x => x.DOATConditionCode == k);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_DOATCondition_CheckDB_MstDOATConditionNotFound", $"Không tìm thấy '{k}'.", 404);
            db.MstDOATConditionDtls.RemoveRange(e.Details);
            db.MstDOATConditions.Remove(e);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(MstDOATConditionFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_DOATCondition", ["Mã ĐK", "Hiệu lực từ", "Hiệu lực đến", "Cọc (%)", "Nghĩa vụ (%)", "Hoạt động"], res.Items,
            x => [x.DOATConditionCode, x.EffDateStart, x.EffDateEnd, $"{x.ValFrom}-{x.ValTo}", $"{x.DutyCompleteValFrom}-{x.DutyCompleteValTo}", x.FlagActive]);
    }
}

// 18. MstEmailStaffWarning
public class MstEmailStaffWarningFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstEmailStaffWarningCreateReq { public string EmailSWCode { get; set; } = ""; public string? EmailSWValue { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstEmailStaffWarningUpdateReq { public string? EmailSWValue { get; set; } public string? Remark { get; set; } public string? FlagActive { get; set; } }
public interface IMstEmailStaffWarningService
{
    Task<PagedResult<MstEmailStaffWarning>> SearchAsync(MstEmailStaffWarningFilter f);
    Task<MstEmailStaffWarning?> GetByCodeAsync(string code);
    Task<MstEmailStaffWarning?> GetByIdAsync(int id);
    Task<MstEmailStaffWarning> CreateAsync(MstEmailStaffWarningCreateReq req, string user);
    Task<MstEmailStaffWarning> UpdateAsync(string code, MstEmailStaffWarningUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstEmailStaffWarningFilter f);
}
public class MstEmailStaffWarningService(AppDbContext db) : IMstEmailStaffWarningService
{
    public async Task<PagedResult<MstEmailStaffWarning>> SearchAsync(MstEmailStaffWarningFilter f)
    {
        var q = db.MstEmailStaffWarnings.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.EmailSWCode, pat, "\\") || (x.EmailSWValue != null && EF.Functions.Like(x.EmailSWValue, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.EmailSWCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstEmailStaffWarning>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<MstEmailStaffWarning?> GetByCodeAsync(string code) => await db.MstEmailStaffWarnings.AsNoTracking().FirstOrDefaultAsync(x => x.EmailSWCode == (code ?? "").Trim());
    public async Task<MstEmailStaffWarning?> GetByIdAsync(int id) => await db.MstEmailStaffWarnings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstEmailStaffWarning> CreateAsync(MstEmailStaffWarningCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.EmailSWCode, "ErridNDMSSales.Mst_EmailStaffWarning_Update_InvalidEmailSWCode", "EmailSWCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_EmailStaffWarning_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstEmailStaffWarnings.AsNoTracking().AnyAsync(x => x.EmailSWCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_EmailStaffWarning_CheckDB_Exist", $"Cấu hình '{k}' đã tồn tại.", 409);
        var e = new MstEmailStaffWarning { EmailSWCode = k, EmailSWValue = req.EmailSWValue?.Trim(), Remark = req.Remark?.Trim(), FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstEmailStaffWarnings.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstEmailStaffWarning> UpdateAsync(string code, MstEmailStaffWarningUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_EmailStaffWarning_Update_InvalidEmailSWCode", "EmailSWCode không được rỗng.");
        var e = await db.MstEmailStaffWarnings.FirstOrDefaultAsync(x => x.EmailSWCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_EmailStaffWarning_CheckDB_NotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.EmailSWValue is not null) e.EmailSWValue = req.EmailSWValue.Trim();
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_EmailStaffWarning_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_EmailStaffWarning_Update_InvalidEmailSWCode", "EmailSWCode không được rỗng.");
        var e = await db.MstEmailStaffWarnings.FirstOrDefaultAsync(x => x.EmailSWCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_EmailStaffWarning_CheckDB_NotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstEmailStaffWarnings.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstEmailStaffWarningFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_EmailStaffWarning", ["Mã cấu hình", "Email cảnh báo", "Ghi chú", "Hoạt động"], res.Items, x => [x.EmailSWCode, x.EmailSWValue, x.Remark, x.FlagActive]);
    }
}

// 19. MstFormBusinessSupport
public class MstFormBusinessSupportFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstFormBusinessSupportCreateReq { public string FormBusinessSupportCode { get; set; } = ""; public string FormBusinessSupportName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstFormBusinessSupportUpdateReq { public string? FormBusinessSupportName { get; set; } public string? FlagActive { get; set; } }
public interface IMstFormBusinessSupportService
{
    Task<PagedResult<MstFormBusinessSupport>> SearchAsync(MstFormBusinessSupportFilter f);
    Task<List<MstFormBusinessSupport>> GetAllActiveAsync();
    Task<MstFormBusinessSupport?> GetByCodeAsync(string code);
    Task<MstFormBusinessSupport?> GetByIdAsync(int id);
    Task<MstFormBusinessSupport> CreateAsync(MstFormBusinessSupportCreateReq req, string user);
    Task<MstFormBusinessSupport> UpdateAsync(string code, MstFormBusinessSupportUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstFormBusinessSupportFilter f);
}
public class MstFormBusinessSupportService(AppDbContext db) : IMstFormBusinessSupportService
{
    public async Task<PagedResult<MstFormBusinessSupport>> SearchAsync(MstFormBusinessSupportFilter f)
    {
        var q = db.MstFormBusinessSupports.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.FormBusinessSupportCode, pat, "\\") || EF.Functions.Like(x.FormBusinessSupportName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.FormBusinessSupportCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstFormBusinessSupport>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstFormBusinessSupport>> GetAllActiveAsync() => await db.MstFormBusinessSupports.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.FormBusinessSupportCode).ToListAsync();
    public async Task<MstFormBusinessSupport?> GetByCodeAsync(string code) => await db.MstFormBusinessSupports.AsNoTracking().FirstOrDefaultAsync(x => x.FormBusinessSupportCode == (code ?? "").Trim());
    public async Task<MstFormBusinessSupport?> GetByIdAsync(int id) => await db.MstFormBusinessSupports.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstFormBusinessSupport> CreateAsync(MstFormBusinessSupportCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.FormBusinessSupportCode, "Erridn.DMSSales.CmSys_InvalidStdCode", "FormBusinessSupportCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.FormBusinessSupportName, "Erridn.DMSSales.CmSys_InvalidStdCode", "FormBusinessSupportName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "Erridn.DMSSales.CmSys_InvalidStdCode", "FlagActive");
        if (await db.MstFormBusinessSupports.AsNoTracking().AnyAsync(x => x.FormBusinessSupportCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_FormBusinessSupport_Get", $"Hình thức '{k}' đã tồn tại.", 409);
        var e = new MstFormBusinessSupport { FormBusinessSupportCode = k, FormBusinessSupportName = name, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstFormBusinessSupports.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstFormBusinessSupport> UpdateAsync(string code, MstFormBusinessSupportUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstFormBusinessSupports.FirstOrDefaultAsync(x => x.FormBusinessSupportCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_FormBusinessSupport_Get", $"Không tìm thấy '{k}'.", 404);
        if (req.FormBusinessSupportName is not null) e.FormBusinessSupportName = Wave17Guard.RequireKey(req.FormBusinessSupportName, "Erridn.DMSSales.CmSys_InvalidStdCode", "FormBusinessSupportName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "Erridn.DMSSales.CmSys_InvalidStdCode", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstFormBusinessSupports.FirstOrDefaultAsync(x => x.FormBusinessSupportCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_FormBusinessSupport_Get", $"Không tìm thấy '{k}'.", 404);
        db.MstFormBusinessSupports.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstFormBusinessSupportFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_FormBusinessSupport", ["Mã HT", "Tên hình thức HTKD", "Hoạt động"], res.Items, x => [x.FormBusinessSupportCode, x.FormBusinessSupportName, x.FlagActive]);
    }
}

// 20. MstInsuranceCompany
public class MstInsuranceCompanyFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstInsuranceCompanyCreateReq { public string InsCompanyCode { get; set; } = ""; public string InsCompanyName { get; set; } = ""; public string? FlagActive { get; set; } = "1"; public string? Remark { get; set; } public string? BizUserType { get; set; } }
public class MstInsuranceCompanyUpdateReq { public string? InsCompanyName { get; set; } public string? FlagActive { get; set; } public string? Remark { get; set; } public string? BizUserType { get; set; } }
public interface IMstInsuranceCompanyService
{
    Task<PagedResult<MstInsuranceCompany>> SearchAsync(MstInsuranceCompanyFilter f);
    Task<List<MstInsuranceCompany>> GetAllActiveAsync();
    Task<MstInsuranceCompany?> GetByCodeAsync(string code);
    Task<MstInsuranceCompany?> GetByIdAsync(int id);
    Task<MstInsuranceCompany> CreateAsync(MstInsuranceCompanyCreateReq req, string user);
    Task<MstInsuranceCompany> UpdateAsync(string code, MstInsuranceCompanyUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstInsuranceCompanyFilter f);
}
public class MstInsuranceCompanyService(AppDbContext db) : IMstInsuranceCompanyService
{
    public async Task<PagedResult<MstInsuranceCompany>> SearchAsync(MstInsuranceCompanyFilter f)
    {
        var q = db.MstInsuranceCompanys.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.InsCompanyCode, pat, "\\") || EF.Functions.Like(x.InsCompanyName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InsCompanyCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstInsuranceCompany>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstInsuranceCompany>> GetAllActiveAsync() => await db.MstInsuranceCompanys.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InsCompanyCode).ToListAsync();
    public async Task<MstInsuranceCompany?> GetByCodeAsync(string code) => await db.MstInsuranceCompanys.AsNoTracking().FirstOrDefaultAsync(x => x.InsCompanyCode == (code ?? "").Trim());
    public async Task<MstInsuranceCompany?> GetByIdAsync(int id) => await db.MstInsuranceCompanys.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstInsuranceCompany> CreateAsync(MstInsuranceCompanyCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.InsCompanyCode, "ErridNDMSSales.Mst_InsuranceCompany_Create_InvalidInsCompanyCode", "InsCompanyCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.InsCompanyName, "ErridNDMSSales.Mst_InsuranceCompany_Create_InvalidInput", "InsCompanyName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_InsuranceCompany_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstInsuranceCompanys.AsNoTracking().AnyAsync(x => x.InsCompanyCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_InsuranceCompany_CheckDB_InsuranceCompanyExist", $"Công ty BH '{k}' đã tồn tại.", 409);
        var now = DateTime.UtcNow;
        var e = new MstInsuranceCompany { InsCompanyCode = k, InsCompanyName = name, FlagActive = fa, Remark = req.Remark?.Trim(), BizUserType = req.BizUserType?.Trim(), CreatedDate = now, CreatedBy = user, LogLUDateTime = now, LogLUBy = user };
        db.MstInsuranceCompanys.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstInsuranceCompany> UpdateAsync(string code, MstInsuranceCompanyUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstInsuranceCompanys.FirstOrDefaultAsync(x => x.InsCompanyCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceCompany_CheckDB_InsuranceCompanyNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.InsCompanyName is not null) e.InsCompanyName = Wave17Guard.RequireKey(req.InsCompanyName, "ErridNDMSSales.Mst_InsuranceCompany_Update_InvalidInput", "InsCompanyName không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_InsuranceCompany_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.BizUserType is not null) e.BizUserType = req.BizUserType.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_InsuranceCompany_Delete_InvalidInput", "InsCompanyCode không được rỗng.");
        var e = await db.MstInsuranceCompanys.FirstOrDefaultAsync(x => x.InsCompanyCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceCompany_CheckDB_InsuranceCompanyNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstInsuranceCompanys.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstInsuranceCompanyFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_InsuranceCompany", ["Mã CT BH", "Tên CT BH", "Loại KH", "Ghi chú", "Hoạt động"], res.Items,
            x => [x.InsCompanyCode, x.InsCompanyName, x.BizUserType, x.Remark, x.FlagActive]);
    }
}

// 21. MstInsuranceFee
public class MstInsuranceFeeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstInsuranceFeeCreateReq { public string InsuranceContractNo { get; set; } = ""; public decimal InsurancePercent { get; set; } public string EffStartDate { get; set; } = ""; public string? FlagActive { get; set; } = "1"; }
public class MstInsuranceFeeUpdateReq { public decimal? InsurancePercent { get; set; } public string? EffStartDate { get; set; } public string? FlagActive { get; set; } }
public interface IMstInsuranceFeeService
{
    Task<PagedResult<MstInsuranceFee>> SearchAsync(MstInsuranceFeeFilter f);
    Task<List<MstInsuranceFee>> GetAllActiveAsync();
    Task<MstInsuranceFee?> GetByCodeAsync(string contractNo);
    Task<MstInsuranceFee?> GetByIdAsync(int id);
    Task<MstInsuranceFee> CreateAsync(MstInsuranceFeeCreateReq req, string user);
    Task<MstInsuranceFee> UpdateAsync(string contractNo, MstInsuranceFeeUpdateReq req, string user);
    Task DeleteAsync(string contractNo);
    Task<byte[]> ExportAsync(MstInsuranceFeeFilter f);
}
public class MstInsuranceFeeService(AppDbContext db) : IMstInsuranceFeeService
{
    public async Task<PagedResult<MstInsuranceFee>> SearchAsync(MstInsuranceFeeFilter f)
    {
        var q = db.MstInsuranceFees.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.InsuranceContractNo, pat, "\\") || EF.Functions.Like(x.EffStartDate, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InsuranceContractNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstInsuranceFee>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstInsuranceFee>> GetAllActiveAsync() => await db.MstInsuranceFees.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InsuranceContractNo).ToListAsync();
    public async Task<MstInsuranceFee?> GetByCodeAsync(string contractNo)
    {
        var k = Wave17Guard.RequireKey(contractNo, "ErridNDMSSales.Mst_InsuranceFee_GetByCode_Input_InsuranceContractNoIsEmpty", "InsuranceContractNo không được rỗng.");
        return await db.MstInsuranceFees.AsNoTracking().FirstOrDefaultAsync(x => x.InsuranceContractNo == k);
    }
    public async Task<MstInsuranceFee?> GetByIdAsync(int id) => await db.MstInsuranceFees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstInsuranceFee> CreateAsync(MstInsuranceFeeCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.InsuranceContractNo, "ErridNDMSSales.Mst_InsuranceFee_Create_InvalidInsuranceContractNo", "InsuranceContractNo không được rỗng.");
        var ed = Wave17Guard.RequireKey(req.EffStartDate, "ErridNDMSSales.Mst_InsuranceFee_Create_InvalidEffStartDate", "EffStartDate không được rỗng.");
        if (req.InsurancePercent < 0) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceFee_Create_InvalidInsurancePercent", "InsurancePercent phải >= 0.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_InsuranceFee_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstInsuranceFees.AsNoTracking().AnyAsync(x => x.InsuranceContractNo == k))
            throw new CarDomainException("ErridNDMSSales.Mst_InsuranceFee_CheckDB_InsuranceFeeExist", $"Hợp đồng BH '{k}' đã tồn tại.", 409);
        var e = new MstInsuranceFee { InsuranceContractNo = k, InsurancePercent = req.InsurancePercent, EffStartDate = ed, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstInsuranceFees.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstInsuranceFee> UpdateAsync(string contractNo, MstInsuranceFeeUpdateReq req, string user)
    {
        var k = (contractNo ?? "").Trim();
        var e = await db.MstInsuranceFees.FirstOrDefaultAsync(x => x.InsuranceContractNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceFee_CheckDB_InsuranceFeeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.InsurancePercent is not null)
        {
            if (req.InsurancePercent < 0) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceFee_Update_InvalidInsurancePercent", "InsurancePercent phải >= 0.");
            e.InsurancePercent = req.InsurancePercent.Value;
        }
        if (req.EffStartDate is not null) e.EffStartDate = Wave17Guard.RequireKey(req.EffStartDate, "ErridNDMSSales.Mst_InsuranceFee_Update_InvalidEffStartDate", "EffStartDate không được rỗng.");
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_InsuranceFee_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string contractNo)
    {
        var k = Wave17Guard.RequireKey(contractNo, "ErridNDMSSales.Mst_InsuranceFee_Delete_InvalidInput", "InsuranceContractNo không được rỗng.");
        var e = await db.MstInsuranceFees.FirstOrDefaultAsync(x => x.InsuranceContractNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceFee_CheckDB_InsuranceFeeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (await db.PmtTransportInsDetails.AsNoTracking().AnyAsync(x => x.InsuranceContractNo == k))
            throw new CarDomainException("ErridNDMSSales.Mst_InsuranceFee_Delete_ExistInsuranceContractNo", $"Hợp đồng bảo hiểm '{k}' đang được sử dụng trong thanh toán bảo hiểm vận chuyển.", 409);
        db.MstInsuranceFees.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstInsuranceFeeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_InsuranceFee", ["Số HĐ BH", "Tỷ lệ phí (%)", "Ngày hiệu lực", "Hoạt động"], res.Items, x => [x.InsuranceContractNo, x.InsurancePercent, x.EffStartDate, x.FlagActive]);
    }
}

// 22. MstInsuranceType
public class MstInsuranceTypeFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstInsuranceTypeCreateReq { public string InsCompanyCode { get; set; } = ""; public string InsTypeCode { get; set; } = ""; public string EffectiveDate { get; set; } = ""; public string InsTypeName { get; set; } = ""; public decimal Rate { get; set; } public string? FlagActive { get; set; } = "1"; public string? Remark { get; set; } }
public class MstInsuranceTypeUpdateReq { public string? InsTypeName { get; set; } public decimal? Rate { get; set; } public string? FlagActive { get; set; } public string? Remark { get; set; } }
public interface IMstInsuranceTypeService
{
    Task<PagedResult<MstInsuranceType>> SearchAsync(MstInsuranceTypeFilter f);
    Task<List<MstInsuranceType>> GetAllActiveAsync();
    Task<MstInsuranceType?> GetByCodeAsync(string insCompanyCode, string insTypeCode, string effectiveDate);
    Task<MstInsuranceType?> GetByIdAsync(int id);
    Task<MstInsuranceType> CreateAsync(MstInsuranceTypeCreateReq req, string user);
    Task<MstInsuranceType> UpdateAsync(string insCompanyCode, string insTypeCode, string effectiveDate, MstInsuranceTypeUpdateReq req, string user);
    Task DeleteAsync(string insCompanyCode, string insTypeCode, string effectiveDate);
    Task<byte[]> ExportAsync(MstInsuranceTypeFilter f);
}
public class MstInsuranceTypeService(AppDbContext db) : IMstInsuranceTypeService
{
    public async Task<PagedResult<MstInsuranceType>> SearchAsync(MstInsuranceTypeFilter f)
    {
        var q = db.MstInsuranceTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.InsCompanyCode, pat, "\\") || EF.Functions.Like(x.InsTypeCode, pat, "\\") || EF.Functions.Like(x.InsTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InsCompanyCode).ThenBy(x => x.InsTypeCode).ThenBy(x => x.EffectiveDate).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstInsuranceType>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstInsuranceType>> GetAllActiveAsync() => await db.MstInsuranceTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InsCompanyCode).ThenBy(x => x.InsTypeCode).ToListAsync();
    public async Task<MstInsuranceType?> GetByCodeAsync(string insCompanyCode, string insTypeCode, string effectiveDate)
    {
        var cc = Wave17Guard.RequireKey(insCompanyCode, "ErridNDMSSales.Mst_InsuranceType_GetByCode_InvalidKeyInput", "InsCompanyCode không được rỗng.");
        var tc = Wave17Guard.RequireKey(insTypeCode, "ErridNDMSSales.Mst_InsuranceType_GetByCode_InvalidKeyInput", "InsTypeCode không được rỗng.");
        var ed = Wave17Guard.RequireKey(effectiveDate, "ErridNDMSSales.Mst_InsuranceType_GetByCode_InvalidKeyInput", "EffectiveDate không được rỗng.");
        return await db.MstInsuranceTypes.AsNoTracking().FirstOrDefaultAsync(x => x.InsCompanyCode == cc && x.InsTypeCode == tc && x.EffectiveDate == ed);
    }
    public async Task<MstInsuranceType?> GetByIdAsync(int id) => await db.MstInsuranceTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstInsuranceType> CreateAsync(MstInsuranceTypeCreateReq req, string user)
    {
        var cc = Wave17Guard.RequireKey(req.InsCompanyCode, "ErridNDMSSales.Mst_InsuranceType_Create_InsCompanyCodeNullOrEmpty", "InsCompanyCode không được rỗng.");
        var tc = Wave17Guard.RequireKey(req.InsTypeCode, "ErridNDMSSales.Mst_InsuranceType_Create_InsTypeCodeNullOrEmpty", "InsTypeCode không được rỗng.");
        var ed = Wave17Guard.RequireKey(req.EffectiveDate, "ErridNDMSSales.Mst_InsuranceType_Create_EffectiveDateNullOrEmpty", "EffectiveDate không được rỗng.");
        var tn = Wave17Guard.RequireKey(req.InsTypeName, "ErridNDMSSales.Mst_InsuranceType_Create_InsTypeNameNullOrEmpty", "InsTypeName không được rỗng.");
        if (req.Rate < 0 || req.Rate > 100) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceType_Create_RateInvalid", "Rate phải từ 0 đến 100.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_InsuranceType_Create_FlagActiveInvalid", "FlagActive");
        if (await db.MstInsuranceTypes.AsNoTracking().AnyAsync(x => x.InsCompanyCode == cc && x.InsTypeCode == tc && x.EffectiveDate == ed))
            throw new CarDomainException("ErridNDMSSales.Mst_InsuranceType_CheckDB_InsuranceTypeExist", $"Loại hình BH '{cc}/{tc}/{ed}' đã tồn tại.", 409);
        var now = DateTime.UtcNow;
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (fa == "1")
            {
                foreach (var old in await db.MstInsuranceTypes.Where(x => x.InsCompanyCode == cc && x.InsTypeCode == tc && x.FlagActive == "1").ToListAsync())
                {
                    old.FlagActive = "0";
                    old.LogLUDateTime = now;
                    old.LogLUBy = user;
                }
            }
            var e = new MstInsuranceType { InsCompanyCode = cc, InsTypeCode = tc, EffectiveDate = ed, InsTypeName = tn, Rate = req.Rate, FlagActive = fa, Remark = req.Remark?.Trim(), CreatedDate = now, CreatedBy = user, LogLUDateTime = now, LogLUBy = user };
            db.MstInsuranceTypes.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstInsuranceType> UpdateAsync(string insCompanyCode, string insTypeCode, string effectiveDate, MstInsuranceTypeUpdateReq req, string user)
    {
        var cc = (insCompanyCode ?? "").Trim(); var tc = (insTypeCode ?? "").Trim(); var ed = (effectiveDate ?? "").Trim();
        var e = await db.MstInsuranceTypes.FirstOrDefaultAsync(x => x.InsCompanyCode == cc && x.InsTypeCode == tc && x.EffectiveDate == ed);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceType_CheckDB_InsuranceTypeNotFound", $"Không tìm thấy '{cc}/{tc}/{ed}'.", 404);
        if (req.InsTypeName is not null) e.InsTypeName = Wave17Guard.RequireKey(req.InsTypeName, "ErridNDMSSales.Mst_InsuranceType_Update_InsTypeNameNullOrEmpty", "InsTypeName không được rỗng.");
        if (req.Rate is not null) { if (req.Rate < 0 || req.Rate > 100) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceType_Update_RateInvalid", "Rate phải từ 0 đến 100."); e.Rate = req.Rate.Value; }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_InsuranceType_Update_FlagActiveInvalid", "FlagActive");
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string insCompanyCode, string insTypeCode, string effectiveDate)
    {
        var cc = Wave17Guard.RequireKey(insCompanyCode, "ErridNDMSSales.Mst_InsuranceType_Delete_InsCompanyCodeNullOrEmpty", "InsCompanyCode không được rỗng.");
        var tc = Wave17Guard.RequireKey(insTypeCode, "ErridNDMSSales.Mst_InsuranceType_Delete_InsTypeCodeNullOrEmpty", "InsTypeCode không được rỗng.");
        var ed = Wave17Guard.RequireKey(effectiveDate, "ErridNDMSSales.Mst_InsuranceType_Delete_EffectiveDateNullOrEmpty", "EffectiveDate không được rỗng.");
        var e = await db.MstInsuranceTypes.FirstOrDefaultAsync(x => x.InsCompanyCode == cc && x.InsTypeCode == tc && x.EffectiveDate == ed);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InsuranceType_CheckDB_InsuranceTypeNotFound", $"Không tìm thấy '{cc}/{tc}/{ed}'.", 404);
        db.MstInsuranceTypes.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstInsuranceTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_InsuranceType", ["CT BH", "Mã loại BH", "Ngày HL", "Tên loại BH", "Tỷ lệ (%)", "Hoạt động"], res.Items,
            x => [x.InsCompanyCode, x.InsTypeCode, x.EffectiveDate, x.InsTypeName, x.Rate, x.FlagActive]);
    }
}

// 23. MstInventoryCost
public class MstInventoryCostFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstInventoryCostModelInput { public string ModelCode { get; set; } = ""; public string? ModelName { get; set; } public decimal UnitPrice { get; set; } public string? Remark { get; set; } }
public class MstInventoryCostCreateReq { public string CostTypeCode { get; set; } = ""; public string? CostTypeName { get; set; } public string StorageCode { get; set; } = ""; public string? StorageName { get; set; } public string? FlagActive { get; set; } = "1"; public List<MstInventoryCostModelInput> Models { get; set; } = []; }
public class MstInventoryCostUpdateReq { public string? CostTypeName { get; set; } public string? StorageName { get; set; } public string? FlagActive { get; set; } public List<MstInventoryCostModelInput>? Models { get; set; } }
public interface IMstInventoryCostService
{
    Task<PagedResult<MstInventoryCost>> SearchAsync(MstInventoryCostFilter f);
    Task<List<MstInventoryCost>> GetAllActiveAsync();
    Task<MstInventoryCost?> GetByKeyAsync(string costTypeCode, string storageCode);
    Task<MstInventoryCost?> GetByIdAsync(int id);
    Task<MstInventoryCost> CreateAsync(MstInventoryCostCreateReq req, string user);
    Task<MstInventoryCost> UpdateAsync(string costTypeCode, string storageCode, MstInventoryCostUpdateReq req, string user);
    Task DeleteAsync(string costTypeCode, string storageCode);
    Task<byte[]> ExportAsync(MstInventoryCostFilter f);
}
public class MstInventoryCostService(AppDbContext db) : IMstInventoryCostService
{
    public async Task<PagedResult<MstInventoryCost>> SearchAsync(MstInventoryCostFilter f)
    {
        var q = db.MstInventoryCosts.AsNoTracking().Include(x => x.Models).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CostTypeCode, pat, "\\") || EF.Functions.Like(x.StorageCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CostTypeCode).ThenBy(x => x.StorageCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstInventoryCost>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstInventoryCost>> GetAllActiveAsync()
        => await db.MstInventoryCosts.AsNoTracking().Include(x => x.Models).Where(x => x.FlagActive == "1").OrderBy(x => x.CostTypeCode).ToListAsync();
    public async Task<MstInventoryCost?> GetByKeyAsync(string costTypeCode, string storageCode)
        => await db.MstInventoryCosts.AsNoTracking().Include(x => x.Models).FirstOrDefaultAsync(x => x.CostTypeCode == (costTypeCode ?? "").Trim() && x.StorageCode == (storageCode ?? "").Trim());
    public async Task<MstInventoryCost?> GetByIdAsync(int id)
        => await db.MstInventoryCosts.AsNoTracking().Include(x => x.Models).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstInventoryCost> CreateAsync(MstInventoryCostCreateReq req, string user)
    {
        var ct = Wave17Guard.RequireKey(req.CostTypeCode, "ErridNDMSSales.Mst_InventoryCost_Create_InvalidCostTypeCode", "CostTypeCode không được rỗng.");
        var sc = Wave17Guard.RequireKey(req.StorageCode, "ErridNDMSSales.Mst_InventoryCost_Create_InvalidStorageCode", "StorageCode không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_InventoryCost_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstInventoryCosts.AsNoTracking().AnyAsync(x => x.CostTypeCode == ct && x.StorageCode == sc))
            throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_CheckDB_StorageGlobalExist", $"Chi phí kho '{ct}/{sc}' đã tồn tại.", 409);
        if (req.Models == null || req.Models.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_Create_InvalidInputDetail", "Danh sách Model chi phí lưu kho không được rỗng.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;
        var modelEntities = new List<MstInventoryCostModel>();
        foreach (var m in req.Models)
        {
            var mc = Wave17Guard.RequireKey(m.ModelCode, "ErridNDMSSales.Mst_InventoryCost_Create_InvalidModelCode", "ModelCode không được rỗng.");
            if (!seen.Add(mc)) throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_Create_DuplicateModelCode", $"Trùng ModelCode '{mc}'.");
            if (m.UnitPrice < 0) throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_Create_UnitPriceLessThanZero", "UnitPrice phải >= 0.");
            modelEntities.Add(new MstInventoryCostModel { CostTypeCode = ct, StorageCode = sc, StorageName = req.StorageName?.Trim(), ModelCode = mc, ModelName = m.ModelName?.Trim(), UnitPrice = m.UnitPrice, MCM_IsActive = "1", FlagExist = "1", Remark = m.Remark?.Trim(), LogLUDateTime = now, LogLUBy = user });
        }

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = new MstInventoryCost
            {
                CostTypeCode = ct, CostTypeName = req.CostTypeName?.Trim(), StorageCode = sc, StorageName = req.StorageName?.Trim(),
                FlagActive = fa, ListModelCode = string.Join(",", seen), LogLUDTimeUTC = now, LogLUBy = user, Models = modelEntities
            };
            db.MstInventoryCosts.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstInventoryCost> UpdateAsync(string costTypeCode, string storageCode, MstInventoryCostUpdateReq req, string user)
    {
        var ct = (costTypeCode ?? "").Trim(); var sc = (storageCode ?? "").Trim();
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstInventoryCosts.Include(x => x.Models).FirstOrDefaultAsync(x => x.CostTypeCode == ct && x.StorageCode == sc);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_CheckDB_StorageGlobalNotFound", $"Không tìm thấy '{ct}/{sc}'.", 404);
            if (req.CostTypeName is not null) e.CostTypeName = req.CostTypeName.Trim();
            if (req.StorageName is not null) e.StorageName = req.StorageName.Trim();
            if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_InventoryCost_CheckDB_FlagActiveNotMatched", "FlagActive");
            var now = DateTime.UtcNow;
            if (req.Models is not null)
            {
                if (req.Models.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_Update_InvalidInputDetail", "Danh sách Model chi phí lưu kho không được rỗng.");
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var list = new List<MstInventoryCostModel>();
                foreach (var m in req.Models)
                {
                    var mc = Wave17Guard.RequireKey(m.ModelCode, "ErridNDMSSales.Mst_InventoryCost_Update_InvalidModelCode", "ModelCode không được rỗng.");
                    if (!seen.Add(mc)) throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_Update_DuplicateModelCode", $"Trùng ModelCode '{mc}'.");
                    if (m.UnitPrice < 0) throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_Update_UnitPriceLessThanZero", "UnitPrice phải >= 0.");
                    list.Add(new MstInventoryCostModel { MstInventoryCostId = e.Id, CostTypeCode = e.CostTypeCode, StorageCode = e.StorageCode, StorageName = e.StorageName, ModelCode = mc, ModelName = m.ModelName?.Trim(), UnitPrice = m.UnitPrice, MCM_IsActive = "1", FlagExist = "1", Remark = m.Remark?.Trim(), LogLUDateTime = now, LogLUBy = user });
                }
                db.MstInventoryCostModels.RemoveRange(e.Models);
                e.Models = list;
                e.ListModelCode = string.Join(",", seen);
            }
            e.LogLUDTimeUTC = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task DeleteAsync(string costTypeCode, string storageCode)
    {
        var ct = Wave17Guard.RequireKey(costTypeCode, "ErridNDMSSales.Mst_InventoryCost_Delete_InvalidInput", "CostTypeCode không được rỗng.");
        var sc = Wave17Guard.RequireKey(storageCode, "ErridNDMSSales.Mst_InventoryCost_Delete_InvalidInput", "StorageCode không được rỗng.");
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstInventoryCosts.Include(x => x.Models).FirstOrDefaultAsync(x => x.CostTypeCode == ct && x.StorageCode == sc);
            if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InventoryCost_CheckDB_StorageGlobalNotFound", $"Không tìm thấy '{ct}/{sc}'.", 404);
            db.MstInventoryCostModels.RemoveRange(e.Models);
            db.MstInventoryCosts.Remove(e);
            await db.SaveChangesAsync();
        });
    }
    public async Task<byte[]> ExportAsync(MstInventoryCostFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_InventoryCost", ["Loại CP", "Kho", "DS Model", "Hoạt động"], res.Items, x => [x.CostTypeCode, x.StorageCode, x.ListModelCode, x.FlagActive]);
    }
}

// 24. MstInvoiceID
public class MstInvoiceIDFilter { public string? KeyWord { get; set; } public string? InvoiceIDType { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstInvoiceIDCreateReq { public string InvoiceIDCode { get; set; } = ""; public string InvoiceIDType { get; set; } = "HTC"; public string? FlagActive { get; set; } = "1"; }
public class MstInvoiceIDUpdateReq { public string? FlagActive { get; set; } }
public interface IMstInvoiceIDService
{
    Task<PagedResult<MstInvoiceID>> SearchAsync(MstInvoiceIDFilter f);
    Task<List<MstInvoiceID>> GetAllActiveAsync(string? invoiceIDType = null);
    Task<MstInvoiceID?> GetByCodeAsync(string invoiceIDCode, string invoiceIDType);
    Task<MstInvoiceID?> GetByIdAsync(int id);
    Task<MstInvoiceID> CreateAsync(MstInvoiceIDCreateReq req, string user);
    Task<MstInvoiceID> UpdateAsync(string invoiceIDCode, string invoiceIDType, MstInvoiceIDUpdateReq req, string user);
    Task DeleteAsync(string invoiceIDCode, string invoiceIDType);
    Task<byte[]> ExportAsync(MstInvoiceIDFilter f);
}
public class MstInvoiceIDService(AppDbContext db) : IMstInvoiceIDService
{
    public async Task<PagedResult<MstInvoiceID>> SearchAsync(MstInvoiceIDFilter f)
    {
        var q = db.MstInvoiceIDs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.InvoiceIDCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.InvoiceIDType)) q = q.Where(x => x.InvoiceIDType == f.InvoiceIDType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InvoiceIDType).ThenBy(x => x.InvoiceIDCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstInvoiceID>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstInvoiceID>> GetAllActiveAsync(string? invoiceIDType = null)
    {
        var q = db.MstInvoiceIDs.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(invoiceIDType)) q = q.Where(x => x.InvoiceIDType == invoiceIDType.Trim().ToUpperInvariant());
        return await q.OrderBy(x => x.InvoiceIDCode).ToListAsync();
    }
    public async Task<MstInvoiceID?> GetByCodeAsync(string invoiceIDCode, string invoiceIDType)
        => await db.MstInvoiceIDs.AsNoTracking().FirstOrDefaultAsync(x => x.InvoiceIDCode == (invoiceIDCode ?? "").Trim() && x.InvoiceIDType == (invoiceIDType ?? "HTC").Trim().ToUpperInvariant());
    public async Task<MstInvoiceID?> GetByIdAsync(int id) => await db.MstInvoiceIDs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstInvoiceID> CreateAsync(MstInvoiceIDCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.InvoiceIDCode, "ErridNDMSSales.Mst_InvoiceID_Create_InvalidInvoiceIDCode", "InvoiceIDCode không được rỗng.");
        var tp = (req.InvoiceIDType ?? "HTC").Trim().ToUpperInvariant();
        if (tp != "HTC" && tp != "TCG") throw new CarDomainException("ErridNDMSSales.Mst_InvoiceID_Create_InvalidInvoiceIDType", "InvoiceIDType phải là HTC hoặc TCG.");
        _ = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_InvoiceID_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstInvoiceIDs.AsNoTracking().AnyAsync(x => x.InvoiceIDCode == k && x.InvoiceIDType == tp))
            throw new CarDomainException("ErridNDMSSales.Mst_InvoiceID_CheckDB_InvoiceIDExist", $"Ký hiệu HĐ '{k}/{tp}' đã tồn tại.", 409);
        var now = DateTime.UtcNow;
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            foreach (var old in await db.MstInvoiceIDs.Where(x => x.InvoiceIDType == tp && x.FlagActive == "1").ToListAsync())
            {
                old.FlagActive = "0";
                old.LogLUDTimeUTC = now;
                old.LogLUBy = user;
            }
            var e = new MstInvoiceID { InvoiceIDCode = k, InvoiceIDType = tp, CreatedDate = now, CreatedBy = user, FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = user };
            db.MstInvoiceIDs.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }
    public async Task<MstInvoiceID> UpdateAsync(string invoiceIDCode, string invoiceIDType, MstInvoiceIDUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(invoiceIDCode, "ErridNDMSSales.Mst_InvoiceID_Update_InvalidKeyInput", "InvoiceIDCode không được rỗng.");
        var tp = (invoiceIDType ?? "HTC").Trim().ToUpperInvariant();
        var e = await db.MstInvoiceIDs.FirstOrDefaultAsync(x => x.InvoiceIDCode == k && x.InvoiceIDType == tp);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InvoiceID_CheckDB_InvoiceIDNotFound", $"Không tìm thấy '{k}/{tp}'.", 404);
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_InvoiceID_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string invoiceIDCode, string invoiceIDType)
    {
        var k = Wave17Guard.RequireKey(invoiceIDCode, "ErridNDMSSales.Mst_InvoiceID_Delete_InvalidKeyInput", "InvoiceIDCode không được rỗng.");
        var tp = (invoiceIDType ?? "HTC").Trim().ToUpperInvariant();
        var e = await db.MstInvoiceIDs.FirstOrDefaultAsync(x => x.InvoiceIDCode == k && x.InvoiceIDType == tp);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_InvoiceID_CheckDB_InvoiceIDNotFound", $"Không tìm thấy '{k}/{tp}'.", 404);
        db.MstInvoiceIDs.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstInvoiceIDFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_InvoiceID", ["Ký hiệu HĐ", "Đơn vị (HTC/TCG)", "Hoạt động"], res.Items, x => [x.InvoiceIDCode, x.InvoiceIDType, x.FlagActive]);
    }
}

// 25. MstInvoiceSetup
public class MstInvoiceSetupFilter { public string? KeyWord { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstInvoiceSetupCreateReq { public string ModelCode { get; set; } = ""; public string? ModelName { get; set; } public string? FlagInvoiceHTMV { get; set; } = "0"; public string? FlagInvoiceTCG { get; set; } = "0"; }
public class MstInvoiceSetupUpdateReq { public string? ModelName { get; set; } public string? FlagInvoiceHTMV { get; set; } public string? FlagInvoiceTCG { get; set; } }
public interface IMstInvoiceSetupService
{
    Task<PagedResult<MstInvoiceSetup>> SearchAsync(MstInvoiceSetupFilter f);
    Task<List<MstInvoiceSetup>> GetAllActiveAsync();
    Task<MstInvoiceSetup?> GetByCodeAsync(string modelCode);
    Task<MstInvoiceSetup?> GetByIdAsync(int id);
    Task<MstInvoiceSetup> CreateAsync(MstInvoiceSetupCreateReq req, string user);
    Task<MstInvoiceSetup> UpdateAsync(string modelCode, MstInvoiceSetupUpdateReq req, string user);
    Task DeleteAsync(string modelCode);
    Task<byte[]> ExportAsync(MstInvoiceSetupFilter f);
}
public class MstInvoiceSetupService(AppDbContext db) : IMstInvoiceSetupService
{
    public async Task<PagedResult<MstInvoiceSetup>> SearchAsync(MstInvoiceSetupFilter f)
    {
        var q = db.MstInvoiceSetups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || (x.ModelName != null && EF.Functions.Like(x.ModelName, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstInvoiceSetup>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstInvoiceSetup>> GetAllActiveAsync() => await db.MstInvoiceSetups.AsNoTracking().OrderBy(x => x.ModelCode).ToListAsync();
    public async Task<MstInvoiceSetup?> GetByCodeAsync(string modelCode)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErrHTC.Mst_InvoiceSetup_GetByCode_Input_KeyIsEmpty", "ModelCode không được rỗng.");
        return await db.MstInvoiceSetups.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == k);
    }
    public async Task<MstInvoiceSetup?> GetByIdAsync(int id) => await db.MstInvoiceSetups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstInvoiceSetup> CreateAsync(MstInvoiceSetupCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.ModelCode, "ErrHTC.Mst_InvoiceSetup_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var f1 = Wave17Guard.Flag01(req.FlagInvoiceHTMV, "0", "ErrHTC.Mst_InvoiceSetup_Create_InvalidFlagInvoiceHTMV", "FlagInvoiceHTMV");
        var f2 = Wave17Guard.Flag01(req.FlagInvoiceTCG, "0", "ErrHTC.Mst_InvoiceSetup_Create_InvalidFlagInvoiceTCG", "FlagInvoiceTCG");
        if (await db.MstInvoiceSetups.AsNoTracking().AnyAsync(x => x.ModelCode == k))
            throw new CarDomainException("ErrHTC.Mst_InvoiceSetup_CheckDB_ModelCodeExist", $"Model '{k}' đã tồn tại.", 409);
        var e = new MstInvoiceSetup { ModelCode = k, ModelName = req.ModelName?.Trim(), FlagInvoiceHTMV = f1, FlagInvoiceTCG = f2, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstInvoiceSetups.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstInvoiceSetup> UpdateAsync(string modelCode, MstInvoiceSetupUpdateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErrHTC.Mst_InvoiceSetup_Update_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var e = await db.MstInvoiceSetups.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_InvoiceSetup_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ModelName is not null) e.ModelName = req.ModelName.Trim();
        if (req.FlagInvoiceHTMV is not null) e.FlagInvoiceHTMV = Wave17Guard.RequireFlag01(req.FlagInvoiceHTMV, "ErrHTC.Mst_InvoiceSetup_Update_InvalidFlagInvoiceHTMV", "FlagInvoiceHTMV");
        if (req.FlagInvoiceTCG is not null) e.FlagInvoiceTCG = Wave17Guard.RequireFlag01(req.FlagInvoiceTCG, "ErrHTC.Mst_InvoiceSetup_Update_InvalidFlagInvoiceTCG", "FlagInvoiceTCG");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string modelCode)
    {
        var k = Wave17Guard.RequireKey(modelCode, "ErrHTC.Mst_InvoiceSetup_GetByCode_Input_KeyIsEmpty", "ModelCode không được rỗng.");
        var e = await db.MstInvoiceSetups.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_InvoiceSetup_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstInvoiceSetups.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstInvoiceSetupFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_InvoiceSetup", ["Mã Model", "Tên Model", "HĐ HTMV", "HĐ TCG"], res.Items, x => [x.ModelCode, x.ModelName, x.FlagInvoiceHTMV, x.FlagInvoiceTCG]);
    }
}

// 26. MstMaintainTask
public class MstMaintainTaskFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstMaintainTaskCreateReq { public string MtnTkCode { get; set; } = ""; public string MtnTkName { get; set; } = ""; public string? MtnTkType { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstMaintainTaskUpdateReq { public string? MtnTkName { get; set; } public string? MtnTkType { get; set; } public string? FlagActive { get; set; } }
public interface IMstMaintainTaskService
{
    Task<PagedResult<MstMaintainTask>> SearchAsync(MstMaintainTaskFilter f);
    Task<List<MstMaintainTask>> GetAllActiveAsync();
    Task<MstMaintainTask?> GetByCodeAsync(string code);
    Task<MstMaintainTask?> GetByIdAsync(int id);
    Task<MstMaintainTask> CreateAsync(MstMaintainTaskCreateReq req, string user);
    Task<MstMaintainTask> UpdateAsync(string code, MstMaintainTaskUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstMaintainTaskFilter f);
}
public class MstMaintainTaskService(AppDbContext db) : IMstMaintainTaskService
{
    public async Task<PagedResult<MstMaintainTask>> SearchAsync(MstMaintainTaskFilter f)
    {
        var q = db.MstMaintainTasks.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.MtnTkCode, pat, "\\") || EF.Functions.Like(x.MtnTkName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.MtnTkCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstMaintainTask>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstMaintainTask>> GetAllActiveAsync() => await db.MstMaintainTasks.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.MtnTkCode).ToListAsync();
    public async Task<MstMaintainTask?> GetByCodeAsync(string code) => await db.MstMaintainTasks.AsNoTracking().FirstOrDefaultAsync(x => x.MtnTkCode == (code ?? "").Trim());
    public async Task<MstMaintainTask?> GetByIdAsync(int id) => await db.MstMaintainTasks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstMaintainTask> CreateAsync(MstMaintainTaskCreateReq req, string user)
    {
        var k = Wave17Guard.RequireKey(req.MtnTkCode, "ErridNDMSSales.Mst_MaintainTask_Create_InvalidMtnTkCode", "MtnTkCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.MtnTkName, "ErridNDMSSales.Mst_MaintainTask_Create_InvalidMtnTkName", "MtnTkName không được rỗng.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_MaintainTask_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstMaintainTasks.AsNoTracking().AnyAsync(x => x.MtnTkCode == k))
            throw new CarDomainException("ErridNDMSSales.Mst_MaintainTask_CheckDB_MtnTkExist", $"Công việc '{k}' đã tồn tại.", 409);
        var e = new MstMaintainTask { MtnTkCode = k, MtnTkName = name, MtnTkType = req.MtnTkType?.Trim(), FlagActive = fa, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstMaintainTasks.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstMaintainTask> UpdateAsync(string code, MstMaintainTaskUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstMaintainTasks.FirstOrDefaultAsync(x => x.MtnTkCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MaintainTask_CheckDB_MtnTkNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.MtnTkName is not null) e.MtnTkName = Wave17Guard.RequireKey(req.MtnTkName, "ErridNDMSSales.Mst_MaintainTask_Update_InvalidMtnTkName", "MtnTkName không được rỗng.");
        if (req.MtnTkType is not null) e.MtnTkType = req.MtnTkType.Trim();
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_MaintainTask_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string code)
    {
        var k = Wave17Guard.RequireKey(code, "ErridNDMSSales.Mst_MaintainTask_Delete_InvalidInput", "MtnTkCode không được rỗng.");
        var e = await db.MstMaintainTasks.FirstOrDefaultAsync(x => x.MtnTkCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MaintainTask_CheckDB_MtnTkNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstMaintainTasks.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstMaintainTaskFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_MaintainTask", ["Mã CV", "Tên công việc", "Loại CV", "Hoạt động"], res.Items, x => [x.MtnTkCode, x.MtnTkName, x.MtnTkType, x.FlagActive]);
    }
}

// 27. MstMaintainTaskItem
public class MstMaintainTaskItemFilter { public string? KeyWord { get; set; } public string? FlagActive { get; set; } public int PageIndex { get; set; } = 0; public int PageSize { get; set; } = 50; }
public class MstMaintainTaskItemCreateReq { public string MtnTkCode { get; set; } = ""; public string MtnTkItemCode { get; set; } = ""; public string MtnTkItemName { get; set; } = ""; public int ViewIdx { get; set; } public string? FlagActive { get; set; } = "1"; }
public class MstMaintainTaskItemUpdateReq { public string? MtnTkItemName { get; set; } public int? ViewIdx { get; set; } public string? FlagActive { get; set; } }
public interface IMstMaintainTaskItemService
{
    Task<PagedResult<MstMaintainTaskItem>> SearchAsync(MstMaintainTaskItemFilter f);
    Task<List<MstMaintainTaskItem>> GetAllActiveAsync();
    Task<MstMaintainTaskItem?> GetByCodeAsync(string mtnTkCode, string mtnTkItemCode);
    Task<MstMaintainTaskItem?> GetByIdAsync(int id);
    Task<MstMaintainTaskItem> CreateAsync(MstMaintainTaskItemCreateReq req, string user);
    Task<MstMaintainTaskItem> UpdateAsync(string mtnTkCode, string mtnTkItemCode, MstMaintainTaskItemUpdateReq req, string user);
    Task DeleteAsync(string mtnTkCode, string mtnTkItemCode);
    Task<byte[]> ExportAsync(MstMaintainTaskItemFilter f);
}
public class MstMaintainTaskItemService(AppDbContext db) : IMstMaintainTaskItemService
{
    public async Task<PagedResult<MstMaintainTaskItem>> SearchAsync(MstMaintainTaskItemFilter f)
    {
        var q = db.MstMaintainTaskItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.MtnTkCode, pat, "\\") || EF.Functions.Like(x.MtnTkItemCode, pat, "\\") || EF.Functions.Like(x.MtnTkItemName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.MtnTkCode).ThenBy(x => x.ViewIdx).ThenBy(x => x.MtnTkItemCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstMaintainTaskItem>(items, total, f.PageIndex, f.PageSize);
    }
    public async Task<List<MstMaintainTaskItem>> GetAllActiveAsync() => await db.MstMaintainTaskItems.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.MtnTkCode).ThenBy(x => x.ViewIdx).ToListAsync();
    public async Task<MstMaintainTaskItem?> GetByCodeAsync(string mtnTkCode, string mtnTkItemCode) => await db.MstMaintainTaskItems.AsNoTracking().FirstOrDefaultAsync(x => x.MtnTkCode == (mtnTkCode ?? "").Trim() && x.MtnTkItemCode == (mtnTkItemCode ?? "").Trim());
    public async Task<MstMaintainTaskItem?> GetByIdAsync(int id) => await db.MstMaintainTaskItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<MstMaintainTaskItem> CreateAsync(MstMaintainTaskItemCreateReq req, string user)
    {
        var tk = Wave17Guard.RequireKey(req.MtnTkCode, "ErridNDMSSales.Mst_MaintainTaskItem_Create_InvalidMtnTkCode", "MtnTkCode không được rỗng.");
        var ic = Wave17Guard.RequireKey(req.MtnTkItemCode, "ErridNDMSSales.Mst_MaintainTaskItem_Create_InvalidMtnTkItemCode", "MtnTkItemCode không được rỗng.");
        var name = Wave17Guard.RequireKey(req.MtnTkItemName, "ErridNDMSSales.Mst_MaintainTaskItem_Create_InvalidMtnTkItemName", "MtnTkItemName không được rỗng.");
        if (req.ViewIdx < 0) throw new CarDomainException("ErridNDMSSales.Mst_MaintainTaskItem_Create_InvalidViewIdx", "ViewIdx phải >= 0.");
        var fa = Wave17Guard.Flag01(req.FlagActive, "1", "ErridNDMSSales.Mst_MaintainTaskItem_CheckDB_FlagActiveNotMatched", "FlagActive");
        if (await db.MstMaintainTaskItems.AsNoTracking().AnyAsync(x => x.MtnTkCode == tk && x.MtnTkItemCode == ic))
            throw new CarDomainException("ErridNDMSSales.Mst_MaintainTaskItem_CheckDB_MaintainTaskItemExist", $"Hạng mục '{tk}/{ic}' đã tồn tại.", 409);
        var e = new MstMaintainTaskItem { MtnTkCode = tk, MtnTkItemCode = ic, MtnTkItemName = name, ViewIdx = req.ViewIdx, FlagActive = fa, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstMaintainTaskItems.Add(e);
        await db.SaveChangesAsync();
        return e;
    }
    public async Task<MstMaintainTaskItem> UpdateAsync(string mtnTkCode, string mtnTkItemCode, MstMaintainTaskItemUpdateReq req, string user)
    {
        var tk = (mtnTkCode ?? "").Trim(); var ic = (mtnTkItemCode ?? "").Trim();
        var e = await db.MstMaintainTaskItems.FirstOrDefaultAsync(x => x.MtnTkCode == tk && x.MtnTkItemCode == ic);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MaintainTaskItem_CheckDB_MaintainTaskItemNotFound", $"Không tìm thấy '{tk}/{ic}'.", 404);
        if (req.MtnTkItemName is not null) e.MtnTkItemName = Wave17Guard.RequireKey(req.MtnTkItemName, "ErridNDMSSales.Mst_MaintainTaskItem_Update_InvalidMtnTkItemName", "MtnTkItemName không được rỗng.");
        if (req.ViewIdx is not null) { if (req.ViewIdx < 0) throw new CarDomainException("ErridNDMSSales.Mst_MaintainTaskItem_Update_InvalidViewIdx", "ViewIdx phải >= 0."); e.ViewIdx = req.ViewIdx.Value; }
        if (req.FlagActive is not null) e.FlagActive = Wave17Guard.RequireFlag01(req.FlagActive, "ErridNDMSSales.Mst_MaintainTaskItem_CheckDB_FlagActiveNotMatched", "FlagActive");
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }
    public async Task DeleteAsync(string mtnTkCode, string mtnTkItemCode)
    {
        var tk = Wave17Guard.RequireKey(mtnTkCode, "ErridNDMSSales.Mst_MaintainTaskItem_Delete_InvalidInput", "MtnTkCode không được rỗng.");
        var ic = Wave17Guard.RequireKey(mtnTkItemCode, "ErridNDMSSales.Mst_MaintainTaskItem_Delete_InvalidInput", "MtnTkItemCode không được rỗng.");
        var e = await db.MstMaintainTaskItems.FirstOrDefaultAsync(x => x.MtnTkCode == tk && x.MtnTkItemCode == ic);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_MaintainTaskItem_CheckDB_MaintainTaskItemNotFound", $"Không tìm thấy '{tk}/{ic}'.", 404);
        db.MstMaintainTaskItems.Remove(e);
        await db.SaveChangesAsync();
    }
    public async Task<byte[]> ExportAsync(MstMaintainTaskItemFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_MaintainTaskItem", ["Mã CV", "Mã hạng mục", "Tên hạng mục", "Thứ tự", "Hoạt động"], res.Items,
            x => [x.MtnTkCode, x.MtnTkItemCode, x.MtnTkItemName, x.ViewIdx, x.FlagActive]);
    }
}
