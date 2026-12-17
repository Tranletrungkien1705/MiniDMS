using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// 1. MstArea
public class MstAreaFilter
{
    public string? KeyWord { get; set; }
    public string? Level { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstAreaCreateReq
{
    public string AreaCode { get; set; } = "";
    public string AreaName { get; set; } = "";
    public string? AreaRootCode { get; set; }
    public string? Level { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class MstAreaUpdateReq
{
    public string? AreaName { get; set; }
    public string? AreaRootCode { get; set; }
    public string? Level { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstAreaService
{
    Task<PagedResult<MstArea>> SearchAsync(MstAreaFilter filter);
    Task<List<MstArea>> GetAllActiveAsync();
    Task<MstArea?> GetByCodeAsync(string code);
    Task<MstArea?> GetByIdAsync(int id);
    Task<MstArea> CreateAsync(MstAreaCreateReq req, string user);
    Task<MstArea> UpdateAsync(string code, MstAreaUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstAreaFilter filter);
}

public class MstAreaService(AppDbContext db) : IMstAreaService
{
    public async Task<PagedResult<MstArea>> SearchAsync(MstAreaFilter f)
    {
        var q = db.MstAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AreaCode, pat, "\\") || EF.Functions.Like(x.AreaName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.Level)) { var lv = f.Level.Trim(); q = q.Where(x => x.Level == lv); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AreaCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstArea>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstArea>> GetAllActiveAsync()
        => await db.MstAreas.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AreaCode).ToListAsync();

    public async Task<MstArea?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(x => x.AreaCode == k);
    }

    public async Task<MstArea?> GetByIdAsync(int id)
        => await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstArea> CreateAsync(MstAreaCreateReq req, string user)
    {
        var code = (req.AreaCode ?? "").Trim();
        var name = (req.AreaName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.Mst_Area_Create_InvalidAreaCode", "Mã khu vực không được rỗng.");
        if (string.IsNullOrWhiteSpace(name))
            throw new CarDomainException("ErridNDMSSales.Mst_Area_Create_InvalidAreaName", "Tên khu vực không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_Area_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstAreas.AsNoTracking().AnyAsync(x => x.AreaCode == code))
            throw new CarDomainException("ErridNDMSSales.Mst_Area_CheckDB_AreaExist", $"Khu vực '{code}' đã tồn tại.", 409);

        var root = string.IsNullOrWhiteSpace(req.AreaRootCode) ? null : req.AreaRootCode.Trim();
        var level = req.Level?.Trim();
        if (root != null && !string.Equals(root, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var parent = await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(x => x.AreaCode == root);
            if (parent == null)
                throw new CarDomainException("ErridNDMSSales.Mst_Area_Create_InvalidAreaRootCode", $"Khu vực cha '{root}' không tồn tại.");
            level = int.TryParse(parent.Level, out var plv) ? (plv + 1).ToString() : (string.IsNullOrEmpty(level) ? "2" : level);
        }

        var e = new MstArea
        {
            AreaCode = code,
            AreaName = name,
            AreaRootCode = root,
            Level = level,
            FlagActive = fa,
            LogLUDTimeUTC = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstAreas.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstArea> UpdateAsync(string code, MstAreaUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstAreas.FirstOrDefaultAsync(x => x.AreaCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Area_CheckDB_AreaNotFound", $"Không tìm thấy khu vực '{k}'.", 404);
        if (req.AreaName != null)
        {
            if (string.IsNullOrWhiteSpace(req.AreaName))
                throw new CarDomainException("ErridNDMSSales.Mst_Area_Update_InvalidAreaName", "Tên khu vực không được rỗng.");
            e.AreaName = req.AreaName.Trim();
        }
        if (req.AreaRootCode != null)
        {
            var root = req.AreaRootCode.Trim();
            if (!string.IsNullOrEmpty(root) && !string.Equals(root, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                var parent = await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(x => x.AreaCode == root);
                if (parent == null)
                    throw new CarDomainException("ErridNDMSSales.Mst_Area_Update_InvalidAreaRootCode", $"Khu vực cha '{root}' không tồn tại.");
                e.Level = int.TryParse(parent.Level, out var plv) ? (plv + 1).ToString() : e.Level;
            }
            e.AreaRootCode = root;
        }
        if (req.Level != null && req.AreaRootCode == null) e.Level = req.Level.Trim();
        if (req.FlagActive != null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0")
                throw new CarDomainException("ErridNDMSSales.Mst_Area_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDTimeUTC = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstAreas.FirstOrDefaultAsync(x => x.AreaCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Area_CheckDB_AreaNotFound", $"Không tìm thấy khu vực '{k}'.", 404);
        db.MstAreas.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstAreaFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Area", ["Mã KV", "Tên KV", "KV Cha", "Cấp", "Active"], res.Items,
            x => [x.AreaCode, x.AreaName, x.AreaRootCode, x.Level, x.FlagActive]);
    }
}

// 2. MstProvince
public class MstProvinceFilter
{
    public string? KeyWord { get; set; }
    public string? AreaCode { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstProvinceCreateReq
{
    public string ProvinceCode { get; set; } = "";
    public string? AreaCode { get; set; }
    public string ProvinceName { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
}

public class MstProvinceUpdateReq
{
    public string? AreaCode { get; set; }
    public string? ProvinceName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstProvinceService
{
    Task<PagedResult<MstProvince>> SearchAsync(MstProvinceFilter filter);
    Task<List<MstProvince>> GetAllActiveAsync();
    Task<MstProvince?> GetByCodeAsync(string code);
    Task<MstProvince?> GetByIdAsync(int id);
    Task<MstProvince> CreateAsync(MstProvinceCreateReq req, string user);
    Task<MstProvince> UpdateAsync(string code, MstProvinceUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstProvinceFilter filter);
}

public class MstProvinceService(AppDbContext db) : IMstProvinceService
{
    public async Task<PagedResult<MstProvince>> SearchAsync(MstProvinceFilter f)
    {
        var q = db.MstProvinces.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ProvinceCode, pat, "\\") || EF.Functions.Like(x.ProvinceName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.AreaCode)) { var ac = f.AreaCode.Trim(); q = q.Where(x => x.AreaCode == ac); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ProvinceCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstProvince>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstProvince>> GetAllActiveAsync()
        => await db.MstProvinces.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ProvinceCode).ToListAsync();

    public async Task<MstProvince?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_Get_ProvinceCodeIsEmpty", "ProvinceCode không được rỗng.");
        return await db.MstProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.ProvinceCode == k);
    }

    public async Task<MstProvince?> GetByIdAsync(int id)
        => await db.MstProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstProvince> CreateAsync(MstProvinceCreateReq req, string user)
    {
        var code = (req.ProvinceCode ?? "").Trim();
        var name = (req.ProvinceName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_Create_InvalidProvinceCode", "Mã tỉnh/thành phố không được rỗng.");
        if (string.IsNullOrWhiteSpace(name))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_Create_InvalidProvinceName", "Tên tỉnh/thành phố không được rỗng.");
        if (await db.MstProvinces.AsNoTracking().AnyAsync(x => x.ProvinceCode == code))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_CheckDB_ProvinceExist", $"Tỉnh/thành phố '{code}' đã tồn tại.", 409);

        var e = new MstProvince
        {
            ProvinceCode = code,
            AreaCode = req.AreaCode?.Trim(),
            ProvinceName = name,
            FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstProvinces.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstProvince> UpdateAsync(string code, MstProvinceUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_Update_InvalidProvinceCode", "Mã tỉnh/thành phố không được rỗng.");
        var e = await db.MstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/thành '{k}'.", 404);
        if (req.ProvinceName != null)
        {
            if (string.IsNullOrWhiteSpace(req.ProvinceName))
                throw new CarDomainException("ErridNDMSSales.Mst_Province_Update_InvalidProvinceName", "Tên tỉnh/thành phố không được rỗng.");
            e.ProvinceName = req.ProvinceName.Trim();
        }
        if (req.AreaCode != null) e.AreaCode = req.AreaCode.Trim();
        if (req.FlagActive != null) e.FlagActive = req.FlagActive.Trim();
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Mst_Province_Delete_InvalidProvinceCode", "Mã tỉnh/thành phố không được rỗng.");
        var e = await db.MstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/thành '{k}'.", 404);
        db.MstProvinces.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstProvinceFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Province", ["Mã Tỉnh", "Khu vực", "Tên Tỉnh/TP", "Active"], res.Items,
            x => [x.ProvinceCode, x.AreaCode, x.ProvinceName, x.FlagActive]);
    }
}

// 3. MstBank
public class MstBankFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagPaymentBank { get; set; }
    public string? FlagMortageBank { get; set; }
    public string? FlagMonitorBank { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstBankCreateReq
{
    public string BankCode { get; set; } = "";
    public string? BankCodeParent { get; set; } = "ALL";
    public string BankName { get; set; } = "";
    public string? BankBUCode { get; set; }
    public string? FlagPaymentBank { get; set; } = "1";
    public string? FlagMortageBank { get; set; } = "1";
    public string? FlagMonitorBank { get; set; } = "0";
    public string? FlagActive { get; set; } = "1";
    public string? PhoneNo { get; set; }
    public string? FaxNo { get; set; }
    public string? Address { get; set; }
    public string? PICName { get; set; }
    public string? PICPhoneNo { get; set; }
    public string? PICEmail { get; set; }
    public string? ProvinceCode { get; set; }
    public string? ProvinceName { get; set; }
    public string? BenBankCode { get; set; }
    public int NumberOfGuaranteeExt { get; set; } = 15;
    public string? BizUserType { get; set; } = "BANK.HO";
    public string? Remark { get; set; }
}

public class MstBankUpdateReq
{
    public string? BankCodeParent { get; set; }
    public string? BankName { get; set; }
    public string? FlagPaymentBank { get; set; }
    public string? FlagMortageBank { get; set; }
    public string? FlagMonitorBank { get; set; }
    public string? FlagActive { get; set; }
    public string? PhoneNo { get; set; }
    public string? FaxNo { get; set; }
    public string? Address { get; set; }
    public string? PICName { get; set; }
    public string? PICEmail { get; set; }
    public string? ProvinceCode { get; set; }
    public string? BenBankCode { get; set; }
    public int? NumberOfGuaranteeExt { get; set; }
    public string? BizUserType { get; set; }
    public string? Remark { get; set; }
}

public interface IMstBankService
{
    Task<PagedResult<MstBank>> SearchAsync(MstBankFilter filter);
    Task<List<MstBank>> GetAllActiveAsync();
    Task<MstBank?> GetByCodeAsync(string code);
    Task<MstBank?> GetByIdAsync(int id);
    Task<MstBank> CreateAsync(MstBankCreateReq req, string user);
    Task<MstBank> UpdateAsync(string code, MstBankUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstBankFilter filter);
}

public class MstBankService(AppDbContext db) : IMstBankService
{
    public async Task<PagedResult<MstBank>> SearchAsync(MstBankFilter f)
    {
        var q = db.MstBanks.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.BankCode, pat, "\\") || EF.Functions.Like(x.BankName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(f.FlagPaymentBank)) { var fp = f.FlagPaymentBank.Trim(); q = q.Where(x => x.FlagPaymentBank == fp); }
        if (!string.IsNullOrWhiteSpace(f.FlagMortageBank)) { var fmo = f.FlagMortageBank.Trim(); q = q.Where(x => x.FlagMortageBank == fmo); }
        if (!string.IsNullOrWhiteSpace(f.FlagMonitorBank)) { var fm = f.FlagMonitorBank.Trim(); q = q.Where(x => x.FlagMonitorBank == fm); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.BankCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstBank>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstBank>> GetAllActiveAsync()
        => await db.MstBanks.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.BankCode).ToListAsync();

    public async Task<MstBank?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_GetByBankCode_InvalidBankCode", "BankCode không được rỗng.");
        return await db.MstBanks.AsNoTracking().FirstOrDefaultAsync(x => x.BankCode == k);
    }

    public async Task<MstBank?> GetByIdAsync(int id)
        => await db.MstBanks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstBank> CreateAsync(MstBankCreateReq req, string user)
    {
        var code = (req.BankCode ?? "").Trim();
        var name = (req.BankName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidBankCode", "Mã ngân hàng không được rỗng.");
        if (string.IsNullOrWhiteSpace(name))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_BankNameNullOrEmpty", "Tên ngân hàng không được rỗng.");
        if (req.NumberOfGuaranteeExt < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidNumberOfGuaranteeExtLessThanZero", "Số ngày gia hạn bảo lãnh không được âm.");
        var parent = string.IsNullOrWhiteSpace(req.BankCodeParent) ? "ALL" : req.BankCodeParent.Trim();
        var flagPayment = string.IsNullOrWhiteSpace(req.FlagPaymentBank) ? "0" : req.FlagPaymentBank.Trim();
        var flagMortage = string.IsNullOrWhiteSpace(req.FlagMortageBank) ? "0" : req.FlagMortageBank.Trim();
        var flagMonitor = string.IsNullOrWhiteSpace(req.FlagMonitorBank) ? "0" : req.FlagMonitorBank.Trim();
        var flagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (flagPayment != "1" && flagPayment != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidFlagPaymentBank", "FlagPaymentBank phải là 1 hoặc 0.");
        if (flagMortage != "1" && flagMortage != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidFlagMortageBank", "FlagMortageBank phải là 1 hoặc 0.");
        if (flagMonitor != "1" && flagMonitor != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidFlagMonitorBank", "FlagMonitorBank phải là 1 hoặc 0.");
        if (flagActive != "1" && flagActive != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (flagMonitor == "1" && !string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidMonitorBank", "Chỉ hội sở (BankCodeParent=ALL) mới được làm ngân hàng giám sát.");
        if (!string.IsNullOrWhiteSpace(req.PICEmail) && !req.PICEmail.Contains('@'))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Create_InvalidEmail", "PICEmail không hợp lệ.");

        string? provCode = string.IsNullOrWhiteSpace(req.ProvinceCode) ? null : req.ProvinceCode.Trim();
        string? provName = req.ProvinceName?.Trim();
        if (provCode != null)
        {
            var prov = await db.MstProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.ProvinceCode == provCode && x.FlagActive == "1");
            if (prov == null)
                throw new CarDomainException("ErridNDMSSales.Mst_Bank_Inmport_InvalidProvinceCode", $"Tỉnh/TP '{provCode}' không tồn tại hoặc ngừng hoạt động.");
            provName ??= prov.ProvinceName;
        }

        if (await db.MstBanks.AsNoTracking().AnyAsync(x => x.BankCode == code))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_CheckDB_BankExist", $"Ngân hàng '{code}' đã tồn tại.", 409);

        var e = new MstBank
        {
            BankCode = code,
            BankCodeParent = parent,
            BankName = name,
            BankBUCode = req.BankBUCode?.Trim(),
            FlagPaymentBank = flagPayment,
            FlagMortageBank = flagMortage,
            FlagMonitorBank = flagMonitor,
            FlagActive = flagActive,
            PhoneNo = req.PhoneNo?.Trim(),
            FaxNo = req.FaxNo?.Trim(),
            Address = req.Address?.Trim(),
            PICName = req.PICName?.Trim(),
            PICPhoneNo = req.PICPhoneNo?.Trim(),
            PICEmail = req.PICEmail?.Trim(),
            ProvinceCode = provCode,
            ProvinceName = provName,
            BenBankCode = req.BenBankCode?.Trim(),
            NumberOfGuaranteeExt = req.NumberOfGuaranteeExt,
            BizUserType = req.BizUserType?.Trim(),
            Remark = req.Remark?.Trim(),
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstBanks.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstBank> UpdateAsync(string code, MstBankUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidBankCode", "BankCode không được rỗng.");
        var e = await db.MstBanks.FirstOrDefaultAsync(x => x.BankCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Bank_CheckDB_BankNotFound", $"Không tìm thấy ngân hàng '{k}'.", 404);

        var nextParent = req.BankCodeParent != null ? req.BankCodeParent.Trim() : e.BankCodeParent;
        var nextMonitor = req.FlagMonitorBank != null ? req.FlagMonitorBank.Trim() : e.FlagMonitorBank;
        if (nextMonitor == "1" && !string.Equals(nextParent, "ALL", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidMonitorBank", "Chỉ hội sở (BankCodeParent=ALL) mới được làm ngân hàng giám sát.");
        if (req.PICEmail != null && !string.IsNullOrWhiteSpace(req.PICEmail) && !req.PICEmail.Contains('@'))
            throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidEmail", "PICEmail không hợp lệ.");

        if (req.BankCodeParent != null) e.BankCodeParent = nextParent;
        if (req.BankName != null)
        {
            if (string.IsNullOrWhiteSpace(req.BankName))
                throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidBankName", "Tên ngân hàng không được rỗng.");
            e.BankName = req.BankName.Trim();
        }
        if (req.FlagPaymentBank != null)
        {
            var fp = req.FlagPaymentBank.Trim();
            if (fp != "1" && fp != "0") throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidFlagPaymentBank", "FlagPaymentBank phải là 1 hoặc 0.");
            e.FlagPaymentBank = fp;
        }
        if (req.FlagMortageBank != null)
        {
            var fmo = req.FlagMortageBank.Trim();
            if (fmo != "1" && fmo != "0") throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidFlagMortageBank", "FlagMortageBank phải là 1 hoặc 0.");
            e.FlagMortageBank = fmo;
        }
        if (req.FlagMonitorBank != null)
        {
            if (nextMonitor != "1" && nextMonitor != "0") throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidFlagMonitorBank", "FlagMonitorBank phải là 1 hoặc 0.");
            e.FlagMonitorBank = nextMonitor;
        }
        if (req.FlagActive != null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_Bank_Update_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        if (req.PhoneNo != null) e.PhoneNo = req.PhoneNo.Trim();
        if (req.FaxNo != null) e.FaxNo = req.FaxNo.Trim();
        if (req.Address != null) e.Address = req.Address.Trim();
        if (req.PICName != null) e.PICName = req.PICName.Trim();
        if (req.PICEmail != null) e.PICEmail = req.PICEmail.Trim();
        if (req.ProvinceCode != null)
        {
            var pc = req.ProvinceCode.Trim();
            if (!string.IsNullOrEmpty(pc))
            {
                var prov = await db.MstProvinces.AsNoTracking().FirstOrDefaultAsync(x => x.ProvinceCode == pc && x.FlagActive == "1");
                if (prov == null)
                    throw new CarDomainException("ErridNDMSSales.Mst_Bank_Inmport_InvalidProvinceCode", $"Tỉnh/TP '{pc}' không tồn tại hoặc ngừng hoạt động.");
                e.ProvinceName = prov.ProvinceName;
            }
            e.ProvinceCode = pc;
        }
        if (req.BenBankCode != null) e.BenBankCode = req.BenBankCode.Trim();
        if (req.BizUserType != null) e.BizUserType = req.BizUserType.Trim();
        if (req.NumberOfGuaranteeExt.HasValue) e.NumberOfGuaranteeExt = req.NumberOfGuaranteeExt.Value;
        if (req.Remark != null) e.Remark = req.Remark.Trim();
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstBanks.FirstOrDefaultAsync(x => x.BankCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Bank_CheckDB_BankNotFound", $"Không tìm thấy ngân hàng '{k}'.", 404);
        db.MstBanks.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstBankFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Bank", ["Mã NH", "NH Cha", "Tên NH", "TT", "Thế chấp", "Giám sát", "Email PIC", "Active"], res.Items,
            x => [x.BankCode, x.BankCodeParent, x.BankName, x.FlagPaymentBank, x.FlagMortageBank, x.FlagMonitorBank, x.PICEmail, x.FlagActive]);
    }
}

// 4. MstBankAccount
public class MstBankAccountFilter
{
    public string? KeyWord { get; set; }
    public string? AccountNo { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstBankAccountCreateReq
{
    public string AccountNo { get; set; } = "";
    public string BankCode { get; set; } = "";
    public string? DealerCode { get; set; }
    public string AccountName { get; set; } = "";
    public string? FlagAccGrtClaim { get; set; } = "0";
    public string? FlagActive { get; set; } = "1";
    public string? AccountNoHTC { get; set; }
    public string? DealerName { get; set; }
    public string? BankName { get; set; }
}

public class MstBankAccountUpdateReq
{
    public string? DealerCode { get; set; }
    public string? AccountName { get; set; }
    public string? FlagAccGrtClaim { get; set; }
    public string? FlagActive { get; set; }
    public string? AccountNoHTC { get; set; }
}

public interface IMstBankAccountService
{
    Task<PagedResult<MstBankAccount>> SearchAsync(MstBankAccountFilter filter);
    Task<List<MstBankAccount>> GetActiveByDealerAsync(string? dealerCode);
    Task<MstBankAccount?> GetByIdAsync(int id);
    Task<MstBankAccount?> GetByKeyAsync(string accountNo, string bankCode);
    Task<MstBankAccount> CreateAsync(MstBankAccountCreateReq req, string user);
    Task<MstBankAccount> UpdateAsync(string accountNo, string bankCode, MstBankAccountUpdateReq req, string user);
    Task DeleteAsync(string accountNo, string bankCode);
    Task<byte[]> ExportAsync(MstBankAccountFilter filter);
}

public class MstBankAccountService(AppDbContext db) : IMstBankAccountService
{
    public async Task<PagedResult<MstBankAccount>> SearchAsync(MstBankAccountFilter f)
    {
        var q = db.MstBankAccounts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AccountNo, pat, "\\")
                || EF.Functions.Like(x.BankCode, pat, "\\")
                || EF.Functions.Like(x.AccountName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.AccountNo)) { var ac = f.AccountNo.Trim(); q = q.Where(x => x.AccountNo == ac); }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) { var dc = f.DealerCode.Trim(); q = q.Where(x => x.DealerCode == dc); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.BankCode).ThenBy(x => x.AccountNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstBankAccount>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstBankAccount>> GetActiveByDealerAsync(string? dealerCode)
    {
        var q = db.MstBankAccounts.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(dealerCode)) { var dc = dealerCode.Trim(); q = q.Where(x => x.DealerCode == dc); }
        return await q.OrderBy(x => x.AccountNo).ToListAsync();
    }

    public async Task<MstBankAccount?> GetByIdAsync(int id)
        => await db.MstBankAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstBankAccount?> GetByKeyAsync(string accountNo, string bankCode)
    {
        var a = (accountNo ?? "").Trim();
        var b = (bankCode ?? "").Trim();
        return await db.MstBankAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.AccountNo == a && x.BankCode == b);
    }

    public async Task<MstBankAccount> CreateAsync(MstBankAccountCreateReq req, string user)
    {
        var acc = (req.AccountNo ?? "").Trim();
        var bank = (req.BankCode ?? "").Trim();
        var dealer = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(acc))
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Create_InvalidAccountNo", "Số tài khoản không được rỗng.");
        if (string.IsNullOrWhiteSpace(bank))
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Create_InvalidBankCode", "Mã ngân hàng không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealer))
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Create_DealerCodeNullOrEmpty", "Mã đại lý (DealerCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(req.AccountName))
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Create_InvalidInput", "Tên tài khoản không được rỗng.");
        var fClaim = string.IsNullOrWhiteSpace(req.FlagAccGrtClaim) ? "0" : req.FlagAccGrtClaim.Trim();
        var fActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fClaim != "1" && fClaim != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Create_InvalidFlagAccGrtClaim", "FlagAccGrtClaim phải là 1 hoặc 0.");
        if (fActive != "1" && fActive != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_CheckDB_InvalidFlagActiveNotMatch", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstBankAccounts.AsNoTracking().AnyAsync(x => x.AccountNo == acc && x.BankCode == bank))
            throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_CheckDB_BankAccountExist", $"Tài khoản '{acc}/{bank}' đã tồn tại.", 409);

        var e = new MstBankAccount
        {
            AccountNo = acc,
            BankCode = bank,
            DealerCode = dealer,
            AccountName = req.AccountName.Trim(),
            FlagAccGrtClaim = fClaim,
            FlagActive = fActive,
            AccountNoHTC = req.AccountNoHTC?.Trim(),
            DealerName = req.DealerName?.Trim(),
            BankName = req.BankName?.Trim(),
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstBankAccounts.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstBankAccount> UpdateAsync(string accountNo, string bankCode, MstBankAccountUpdateReq req, string user)
    {
        var a = (accountNo ?? "").Trim();
        var b = (bankCode ?? "").Trim();
        var e = await db.MstBankAccounts.FirstOrDefaultAsync(x => x.AccountNo == a && x.BankCode == b);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_CheckDB_BankAccountNotFound", $"Không tìm thấy tài khoản '{a}/{b}'.", 404);
        if (req.DealerCode != null)
        {
            if (string.IsNullOrWhiteSpace(req.DealerCode))
                throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Update_DealerCodeNullOrEmpty", "Mã đại lý không được rỗng.");
            e.DealerCode = req.DealerCode.Trim();
        }
        if (req.AccountName != null) e.AccountName = req.AccountName.Trim();
        if (req.FlagAccGrtClaim != null)
        {
            var fc = req.FlagAccGrtClaim.Trim();
            if (fc != "1" && fc != "0") throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_Update_InvalidFlagAccGrtClaim", "FlagAccGrtClaim phải là 1 hoặc 0.");
            e.FlagAccGrtClaim = fc;
        }
        if (req.FlagActive != null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_CheckDB_InvalidFlagActiveNotMatch", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        if (req.AccountNoHTC != null) e.AccountNoHTC = req.AccountNoHTC.Trim();
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string accountNo, string bankCode)
    {
        var a = (accountNo ?? "").Trim();
        var b = (bankCode ?? "").Trim();
        var e = await db.MstBankAccounts.FirstOrDefaultAsync(x => x.AccountNo == a && x.BankCode == b);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_BankAccount_CheckDB_BankAccountNotFound", $"Không tìm thấy tài khoản '{a}/{b}'.", 404);
        db.MstBankAccounts.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstBankAccountFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_BankAccount", ["Số TK", "Mã NH", "Đại lý", "Tên TK", "TK Công văn", "Active"], res.Items,
            x => [x.AccountNo, x.BankCode, x.DealerCode, x.AccountName, x.FlagAccGrtClaim, x.FlagActive]);
    }
}

// 5. MstBankDealer
public class MstBankDealerFilter
{
    public string? BankCode { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagBankGrt { get; set; }
    public string? FlagBankPmt { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstBankDealerCreateReq
{
    public string DealerCode { get; set; } = "";
    public string BankCode { get; set; } = "";
    public string? BankName { get; set; }
    public string? DealerName { get; set; }
    public string? FlagActive { get; set; } = "1";
    public string? FlagBankGrt { get; set; } = "1";
    public string? FlagBankPmt { get; set; } = "1";
    public string? BankBranchCode { get; set; }
    public string? BankBranchName { get; set; }
    public string? CreditContractNo { get; set; }
    public string? CreditContractDate { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Remark { get; set; }
}

public class MstBankDealerUpdateReq
{
    public string? FlagActive { get; set; }
    public string? FlagBankGrt { get; set; }
    public string? FlagBankPmt { get; set; }
    public string? BankBranchCode { get; set; }
    public string? BankBranchName { get; set; }
    public string? CreditContractNo { get; set; }
    public string? CreditContractDate { get; set; }
    public decimal? CreditAmount { get; set; }
    public string? Remark { get; set; }
}

public interface IMstBankDealerService
{
    Task<PagedResult<MstBankDealer>> SearchAsync(MstBankDealerFilter filter);
    Task<List<MstBankDealer>> GetActiveByDealerAsync(string dealerCode, bool? forGrt = null, bool? forPmt = null);
    Task<MstBankDealer?> GetByIdAsync(int id);
    Task<MstBankDealer?> GetByKeyAsync(string bankCode, string dealerCode);
    Task<MstBankDealer> CreateAsync(MstBankDealerCreateReq req, string user);
    Task<MstBankDealer> UpdateAsync(string bankCode, string dealerCode, MstBankDealerUpdateReq req, string user);
    Task DeleteAsync(string bankCode, string dealerCode);
    Task<byte[]> ExportAsync(MstBankDealerFilter filter);
}

public class MstBankDealerService(AppDbContext db) : IMstBankDealerService
{
    public async Task<PagedResult<MstBankDealer>> SearchAsync(MstBankDealerFilter f)
    {
        var q = db.MstBankDealers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var pat = Wave15Util.LikePat(f.BankCode);
            q = q.Where(x => EF.Functions.Like(x.BankCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = Wave15Util.LikePat(f.DealerCode);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagBankGrt)) { var fg = f.FlagBankGrt.Trim(); q = q.Where(x => x.FlagBankGrt == fg); }
        if (!string.IsNullOrWhiteSpace(f.FlagBankPmt)) { var fp = f.FlagBankPmt.Trim(); q = q.Where(x => x.FlagBankPmt == fp); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.BankCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstBankDealer>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstBankDealer>> GetActiveByDealerAsync(string dealerCode, bool? forGrt = null, bool? forPmt = null)
    {
        var dc = (dealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException(
                forGrt == true ? "ErridNDMSSales.Mst_BankDealer_GetActiveGrtByDealerCode_DealerCodeNullOrEmpty" : "ErridNDMSSales.Mst_BankDealer_GetActivePmtByDealerCode_DealerCodeNullOrEmpty",
                "Mã đại lý không được rỗng.");
        var q = db.MstBankDealers.AsNoTracking().Where(x => x.DealerCode == dc && x.FlagActive == "1");
        if (forGrt == true) q = q.Where(x => x.FlagBankGrt == "1");
        if (forPmt == true) q = q.Where(x => x.FlagBankPmt == "1");
        return await q.OrderBy(x => x.BankCode).ToListAsync();
    }

    public async Task<MstBankDealer?> GetByIdAsync(int id)
        => await db.MstBankDealers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstBankDealer?> GetByKeyAsync(string bankCode, string dealerCode)
    {
        var b = (bankCode ?? "").Trim();
        var d = (dealerCode ?? "").Trim();
        return await db.MstBankDealers.AsNoTracking().FirstOrDefaultAsync(x => x.BankCode == b && x.DealerCode == d);
    }

    public async Task<MstBankDealer> CreateAsync(MstBankDealerCreateReq req, string user)
    {
        var d = (req.DealerCode ?? "").Trim();
        var b = (req.BankCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(d) || string.IsNullOrWhiteSpace(b))
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Create_InvalidKeyInput", "DealerCode và BankCode không được rỗng.");
        if (req.CreditAmount < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Create_InvalidCreditAmount", "Hạn mức tín dụng không được âm.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        var fg = string.IsNullOrWhiteSpace(req.FlagBankGrt) ? "1" : req.FlagBankGrt.Trim();
        var fp = string.IsNullOrWhiteSpace(req.FlagBankPmt) ? "1" : req.FlagBankPmt.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (fg != "1" && fg != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Create_InvalidFlagBankGrt", "FlagBankGrt phải là 1 hoặc 0.");
        if (fp != "1" && fp != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Create_InvalidFlagBankPmt", "FlagBankPmt phải là 1 hoặc 0.");
        if (await db.MstBankDealers.AsNoTracking().AnyAsync(x => x.BankCode == b && x.DealerCode == d))
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_CheckDB_BankDealerExist", $"Ngân hàng đại lý '{b}/{d}' đã tồn tại.", 409);

        var e = new MstBankDealer
        {
            DealerCode = d,
            BankCode = b,
            BankName = req.BankName?.Trim(),
            DealerName = req.DealerName?.Trim(),
            FlagActive = fa,
            FlagBankGrt = fg,
            FlagBankPmt = fp,
            BankBranchCode = req.BankBranchCode?.Trim(),
            BankBranchName = req.BankBranchName?.Trim(),
            CreditContractNo = req.CreditContractNo?.Trim(),
            CreditContractDate = req.CreditContractDate?.Trim(),
            CreditAmount = req.CreditAmount,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstBankDealers.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstBankDealer> UpdateAsync(string bankCode, string dealerCode, MstBankDealerUpdateReq req, string user)
    {
        var b = (bankCode ?? "").Trim();
        var d = (dealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(b) || string.IsNullOrWhiteSpace(d))
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Update_InvalidKeyInput", "BankCode và DealerCode không được rỗng.");
        var e = await db.MstBankDealers.FirstOrDefaultAsync(x => x.BankCode == b && x.DealerCode == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_CheckDB_BankDealerNotFound", $"Không tìm thấy '{b}/{d}'.", 404);
        if (req.CreditAmount.HasValue && req.CreditAmount.Value < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Update_InvalidCreditAmount", "Hạn mức tín dụng không được âm.");

        if (req.FlagActive != null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Update_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        if (req.FlagBankGrt != null)
        {
            var fg = req.FlagBankGrt.Trim();
            if (fg != "1" && fg != "0") throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Update_InvalidFlagBankGrt", "FlagBankGrt phải là 1 hoặc 0.");
            e.FlagBankGrt = fg;
        }
        if (req.FlagBankPmt != null)
        {
            var fp = req.FlagBankPmt.Trim();
            if (fp != "1" && fp != "0") throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Update_InvalidFlagBankPmt", "FlagBankPmt phải là 1 hoặc 0.");
            e.FlagBankPmt = fp;
        }
        if (req.BankBranchCode != null) e.BankBranchCode = req.BankBranchCode.Trim();
        if (req.BankBranchName != null) e.BankBranchName = req.BankBranchName.Trim();
        if (req.CreditContractNo != null) e.CreditContractNo = req.CreditContractNo.Trim();
        if (req.CreditContractDate != null) e.CreditContractDate = req.CreditContractDate.Trim();
        if (req.CreditAmount.HasValue) e.CreditAmount = req.CreditAmount.Value;
        if (req.Remark != null) e.Remark = req.Remark.Trim();
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string bankCode, string dealerCode)
    {
        var b = (bankCode ?? "").Trim();
        var d = (dealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(b) || string.IsNullOrWhiteSpace(d))
            throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_Delete_InvalidKeyInput", "BankCode và DealerCode không được rỗng.");
        var e = await db.MstBankDealers.FirstOrDefaultAsync(x => x.BankCode == b && x.DealerCode == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_BankDealer_CheckDB_BankDealerNotFound", $"Không tìm thấy '{b}/{d}'.", 404);
        db.MstBankDealers.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstBankDealerFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_BankDealer", ["Đại lý", "Ngân hàng", "BL", "TT", "Số HĐTD", "Hạn mức", "Active"], res.Items,
            x => [x.DealerCode, x.BankCode, x.FlagBankGrt, x.FlagBankPmt, x.CreditContractNo, x.CreditAmount, x.FlagActive]);
    }
}
