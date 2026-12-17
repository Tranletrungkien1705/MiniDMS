using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// =====================================================================
// Wave 16 Turbo-A: 22 dịch vụ danh mục Mst* (100% Error code verbatim, LIKE "\\", partial PUT anti-wipe)
// =====================================================================

// 1. MstAmplitudeApprOrd
public class MstAmplitudeApprOrdFilter
{
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstAmplitudeApprOrdCreateReq
{
    public string DealerCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public decimal AmplitudeOrdMax { get; set; }
    public decimal AmplitudePlanMax { get; set; }
    public string? md_DealerName { get; set; }
    public string? mcm_ModelName { get; set; }
}

public class MstAmplitudeApprOrdUpdateReq
{
    public decimal? AmplitudeOrdMax { get; set; }
    public decimal? AmplitudePlanMax { get; set; }
    public string? md_DealerName { get; set; }
    public string? mcm_ModelName { get; set; }
}

public interface IMstAmplitudeApprOrdService
{
    Task<PagedResult<MstAmplitudeApprOrd>> SearchAsync(MstAmplitudeApprOrdFilter f);
    Task<List<MstAmplitudeApprOrd>> GetAllActiveAsync();
    Task<MstAmplitudeApprOrd?> GetByCodeAsync(string dealerCode, string modelCode);
    Task<MstAmplitudeApprOrd?> GetByIdAsync(int id);
    Task<MstAmplitudeApprOrd> CreateAsync(MstAmplitudeApprOrdCreateReq req, string user);
    Task<MstAmplitudeApprOrd> UpdateAsync(string dealerCode, string modelCode, MstAmplitudeApprOrdUpdateReq req, string user);
    Task DeleteAsync(string dealerCode, string modelCode);
    Task<byte[]> ExportAsync(MstAmplitudeApprOrdFilter f);
}

public class MstAmplitudeApprOrdService(AppDbContext db) : IMstAmplitudeApprOrdService
{
    public async Task<PagedResult<MstAmplitudeApprOrd>> SearchAsync(MstAmplitudeApprOrdFilter f)
    {
        var q = db.MstAmplitudeApprOrds.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\") || EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstAmplitudeApprOrd>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstAmplitudeApprOrd>> GetAllActiveAsync()
        => await db.MstAmplitudeApprOrds.AsNoTracking().OrderBy(x => x.DealerCode).ThenBy(x => x.ModelCode).ToListAsync();

    public async Task<MstAmplitudeApprOrd?> GetByCodeAsync(string dealerCode, string modelCode)
    {
        var d = (dealerCode ?? "").Trim(); var m = (modelCode ?? "").Trim();
        if (string.IsNullOrEmpty(d) || string.IsNullOrEmpty(m))
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_GetByDealerCode_InvalidKeyInput", "DealerCode và ModelCode không được rỗng.");
        return await db.MstAmplitudeApprOrds.AsNoTracking().FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
    }

    public async Task<MstAmplitudeApprOrd?> GetByIdAsync(int id)
        => await db.MstAmplitudeApprOrds.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstAmplitudeApprOrd> CreateAsync(MstAmplitudeApprOrdCreateReq req, string user)
    {
        var dc = (req.DealerCode ?? "").Trim();
        var mc = (req.ModelCode ?? "").Trim();
        if (string.IsNullOrEmpty(dc))
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Create_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
        if (string.IsNullOrEmpty(mc))
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (req.AmplitudeOrdMax < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Create_InvalidAmplitudeOrdMax", "AmplitudeOrdMax phải >= 0.");
        if (req.AmplitudePlanMax < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Create_InvalidAmplitudePlanMax", "AmplitudePlanMax phải >= 0.");
        if (await db.MstAmplitudeApprOrds.AsNoTracking().AnyAsync(x => x.DealerCode == dc && x.ModelCode == mc))
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_CheckDB_DealerCodeExist", $"Biên độ '{dc}/{mc}' đã tồn tại.", 409);

        var e = new MstAmplitudeApprOrd
        {
            DealerCode = dc,
            ModelCode = mc,
            AmplitudeOrdMax = req.AmplitudeOrdMax,
            AmplitudePlanMax = req.AmplitudePlanMax,
            md_DealerName = req.md_DealerName?.Trim(),
            mcm_ModelName = req.mcm_ModelName?.Trim(),
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstAmplitudeApprOrds.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstAmplitudeApprOrd> UpdateAsync(string dealerCode, string modelCode, MstAmplitudeApprOrdUpdateReq req, string user)
    {
        var d = (dealerCode ?? "").Trim(); var m = (modelCode ?? "").Trim();
        var e = await db.MstAmplitudeApprOrds.FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{d}/{m}'.", 404);

        if (req.AmplitudeOrdMax is not null)
        {
            if (req.AmplitudeOrdMax < 0)
                throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Update_InvalidAmplitudeOrdMaxLessThanZero", "AmplitudeOrdMax phải >= 0.");
            e.AmplitudeOrdMax = req.AmplitudeOrdMax.Value;
        }
        if (req.AmplitudePlanMax is not null)
        {
            if (req.AmplitudePlanMax < 0)
                throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Update_InvalidAmplitudePlanMaxLessThanZero", "AmplitudePlanMax phải >= 0.");
            e.AmplitudePlanMax = req.AmplitudePlanMax.Value;
        }
        if (req.md_DealerName is not null) e.md_DealerName = req.md_DealerName.Trim();
        if (req.mcm_ModelName is not null) e.mcm_ModelName = req.mcm_ModelName.Trim();
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string dealerCode, string modelCode)
    {
        var d = (dealerCode ?? "").Trim(); var m = (modelCode ?? "").Trim();
        if (string.IsNullOrEmpty(d))
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Delete_DealerCodeNullOrEmpty", "DealerCode không được rỗng.");
        if (string.IsNullOrEmpty(m))
            throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_Delete_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        var e = await db.MstAmplitudeApprOrds.FirstOrDefaultAsync(x => x.DealerCode == d && x.ModelCode == m);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_AmplitudeApprOrd_CheckDB_DealerCodeNotFound", $"Không tìm thấy '{d}/{m}'.", 404);
        db.MstAmplitudeApprOrds.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstAmplitudeApprOrdFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_AmplitudeApprOrd",
            ["Mã ĐL", "Tên ĐL", "Mã Model", "Tên Model", "Biên độ ĐH (%)", "Biên độ KH (%)"],
            res.Items,
            x => [x.DealerCode, x.md_DealerName, x.ModelCode, x.mcm_ModelName, x.AmplitudeOrdMax, x.AmplitudePlanMax]);
    }
}

// 2. MstATMVNewSpec
public class MstATMVNewSpecFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstATMVNewSpecDtlInput
{
    public string SpecCode { get; set; } = "";
    public string? EffDateStart { get; set; }
    public string? EffDateEnd { get; set; }
    public int QtyMap { get; set; }
    public string? mcs_ModelCode { get; set; }
    public string? mcs_SpecDescription { get; set; }
}

public class MstATMVNewSpecCreateReq
{
    public string? ATMVNSCode { get; set; }
    public string? FlagActive { get; set; } = "1";
    public List<MstATMVNewSpecDtlInput> Details { get; set; } = [];
}

public class MstATMVNewSpecUpdateReq
{
    public string? FlagActive { get; set; }
    public List<MstATMVNewSpecDtlInput>? Details { get; set; }
}

public interface IMstATMVNewSpecService
{
    Task<PagedResult<MstATMVNewSpec>> SearchAsync(MstATMVNewSpecFilter f);
    Task<List<MstATMVNewSpec>> GetAllAsync();
    Task<MstATMVNewSpec?> GetByCodeAsync(string code);
    Task<MstATMVNewSpec?> GetByIdAsync(int id);
    Task<string> GetSeqAsync();
    Task<MstATMVNewSpec> CreateAsync(MstATMVNewSpecCreateReq req, string user);
    Task<MstATMVNewSpec> UpdateAsync(string code, MstATMVNewSpecUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstATMVNewSpecFilter f);
}

public class MstATMVNewSpecService(AppDbContext db) : IMstATMVNewSpecService
{
    public async Task<PagedResult<MstATMVNewSpec>> SearchAsync(MstATMVNewSpecFilter f)
    {
        var q = db.MstATMVNewSpecs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ATMVNSCode, pat, "\\") || x.Details.Any(d => EF.Functions.Like(d.SpecCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstATMVNewSpec>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstATMVNewSpec>> GetAllAsync()
        => await db.MstATMVNewSpecs.AsNoTracking().Include(x => x.Details).OrderByDescending(x => x.CreateDTime).ToListAsync();

    public async Task<MstATMVNewSpec?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return await db.MstATMVNewSpecs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.ATMVNSCode == k);
    }

    public async Task<MstATMVNewSpec?> GetByIdAsync(int id)
        => await db.MstATMVNewSpecs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<string> GetSeqAsync()
    {
        var cnt = await db.MstATMVNewSpecs.AsNoTracking().CountAsync();
        return $"ATMVNS-{DateTime.UtcNow:yyyyMMdd}-{(cnt + 1):D3}";
    }

    public async Task<MstATMVNewSpec> CreateAsync(MstATMVNewSpecCreateReq req, string user)
    {
        var code = (req.ATMVNSCode ?? "").Trim();
        if (string.IsNullOrEmpty(code))
            throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_Add_ATMVNSCodeNullOrEmpty", "ATMVNSCode không được rỗng.");
        foreach (var d in req.Details)
        {
            if (d.QtyMap < 0)
                throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_Add_InvalidQtyMap", "QtyMap phải >= 0.");
        }
        if (await db.MstATMVNewSpecs.AsNoTracking().AnyAsync(x => x.ATMVNSCode == code))
            throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_CheckDB_ATMVNewSpecExist", $"Mã thiết lập '{code}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_Update_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = new MstATMVNewSpec
            {
                ATMVNSCode = code,
                CreateDTime = now,
                CreateBy = user,
                FlagActive = fa,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = req.Details.Select(d => new MstATMVNewSpecDtl
                {
                    ATMVNSCode = code,
                    SpecCode = (d.SpecCode ?? "").Trim(),
                    EffDateStart = d.EffDateStart?.Trim(),
                    EffDateEnd = d.EffDateEnd?.Trim(),
                    QtyMap = d.QtyMap,
                    mcs_SpecCode = (d.SpecCode ?? "").Trim(),
                    mcs_ModelCode = d.mcs_ModelCode?.Trim(),
                    mcs_SpecDescription = d.mcs_SpecDescription?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList()
            };
            db.MstATMVNewSpecs.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<MstATMVNewSpec> UpdateAsync(string code, MstATMVNewSpecUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_Update_ATMVNSCodeNullOrEmpty", "ATMVNSCode không được rỗng.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = await db.MstATMVNewSpecs.Include(x => x.Details).FirstOrDefaultAsync(x => x.ATMVNSCode == k);
            if (e == null) throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_CheckDB_ATMVNewSpecNotFound", $"Không tìm thấy '{k}'.", 404);
            var now = DateTime.UtcNow;
            if (req.FlagActive is not null)
            {
                var fa = req.FlagActive.Trim();
                if (fa != "1" && fa != "0")
                    throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_Update_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
                e.FlagActive = fa;
            }
            if (req.Details is not null)
            {
                foreach (var d in req.Details)
                    if (d.QtyMap < 0)
                        throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_Add_InvalidQtyMap", "QtyMap phải >= 0.");
                db.MstATMVNewSpecDtls.RemoveRange(e.Details);
                e.Details = req.Details.Select(d => new MstATMVNewSpecDtl
                {
                    ATMVNSCode = k,
                    SpecCode = (d.SpecCode ?? "").Trim(),
                    EffDateStart = d.EffDateStart?.Trim(),
                    EffDateEnd = d.EffDateEnd?.Trim(),
                    QtyMap = d.QtyMap,
                    mcs_SpecCode = (d.SpecCode ?? "").Trim(),
                    mcs_ModelCode = d.mcs_ModelCode?.Trim(),
                    mcs_SpecDescription = d.mcs_SpecDescription?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList();
            }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstATMVNewSpecs.Include(x => x.Details).FirstOrDefaultAsync(x => x.ATMVNSCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_ATMV_NewSpec_CheckDB_ATMVNewSpecNotFound", $"Không tìm thấy '{k}'.", 404);
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            db.MstATMVNewSpecs.Remove(e);
            await db.SaveChangesAsync();
        });
    }

    public async Task<byte[]> ExportAsync(MstATMVNewSpecFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_ATMV_NewSpec",
            ["Mã thiết lập", "Active", "Số dòng Spec", "Người tạo", "Ngày tạo"],
            res.Items,
            x => [x.ATMVNSCode, x.FlagActive, x.Details.Count, x.CreateBy, x.CreateDTime.ToString("yyyy-MM-dd")]);
    }
}

// 3. MstAVM
public class MstAVMFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstAVMCreateReq
{
    public string AVMCode { get; set; } = "";
    public string AVMName { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
}

public class MstAVMUpdateReq
{
    public string? AVMName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstAVMService
{
    Task<PagedResult<MstAVM>> SearchAsync(MstAVMFilter f);
    Task<List<MstAVM>> GetAllActiveAsync();
    Task<MstAVM?> GetByCodeAsync(string code);
    Task<MstAVM?> GetByIdAsync(int id);
    Task<MstAVM> CreateAsync(MstAVMCreateReq req, string user);
    Task<MstAVM> UpdateAsync(string code, MstAVMUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstAVMFilter f);
}

public class MstAVMService(AppDbContext db) : IMstAVMService
{
    public async Task<PagedResult<MstAVM>> SearchAsync(MstAVMFilter f)
    {
        var q = db.MstAVMs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AVMCode, pat, "\\") || EF.Functions.Like(x.AVMName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AVMCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstAVM>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstAVM>> GetAllActiveAsync()
        => await db.MstAVMs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AVMCode).ToListAsync();

    public async Task<MstAVM?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErrHTC.Mst_AVM_GetByAVMCodeInvalidAVMCode", "AVMCode không được rỗng.");
        return await db.MstAVMs.AsNoTracking().FirstOrDefaultAsync(x => x.AVMCode == k);
    }

    public async Task<MstAVM?> GetByIdAsync(int id)
        => await db.MstAVMs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstAVM> CreateAsync(MstAVMCreateReq req, string user)
    {
        var code = (req.AVMCode ?? "").Trim();
        var name = (req.AVMName ?? "").Trim();
        if (string.IsNullOrEmpty(code))
            throw new CarDomainException("ErrHTC.Mst_AVM_Create_InvalidAVMCode", "AVMCode không được rỗng.");
        if (string.IsNullOrEmpty(name))
            throw new CarDomainException("ErrHTC.Mst_AVM_Create_InvalidAVMName", "AVMName không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErrHTC.Mst_AVM_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstAVMs.AsNoTracking().AnyAsync(x => x.AVMCode == code))
            throw new CarDomainException("ErrHTC.Mst_AVM_CheckDB_AVMCodeExist", $"AVM '{code}' đã tồn tại.", 409);

        var e = new MstAVM
        {
            AVMCode = code,
            AVMName = name,
            FlagActive = fa,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstAVMs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstAVM> UpdateAsync(string code, MstAVMUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstAVMs.FirstOrDefaultAsync(x => x.AVMCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_AVM_CheckDB_AVMCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.AVMName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.AVMName))
                throw new CarDomainException("ErrHTC.Mst_AVM_Update_InvalidAVMName", "AVMName không được rỗng.");
            e.AVMName = req.AVMName.Trim();
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErrHTC.Mst_AVM_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstAVMs.FirstOrDefaultAsync(x => x.AVMCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_AVM_CheckDB_AVMCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstAVMs.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstAVMFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_AVM", ["Mã AVM", "Tên AVM", "Active"], res.Items, x => [x.AVMCode, x.AVMName, x.FlagActive]);
    }
}

// 4. MstAVMSpec
public class MstAVMSpecFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstAVMSpecCreateReq
{
    public string AVMCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class MstAVMSpecUpdateReq
{
    public string? SpecDescription { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstAVMSpecService
{
    Task<PagedResult<MstAVMSpec>> SearchAsync(MstAVMSpecFilter f);
    Task<List<MstAVMSpec>> GetAllActiveAsync();
    Task<MstAVMSpec?> GetByKeyAsync(string avmCode, string specCode);
    Task<MstAVMSpec?> GetByIdAsync(int id);
    Task<MstAVMSpec> CreateAsync(MstAVMSpecCreateReq req, string user);
    Task<MstAVMSpec> UpdateAsync(string avmCode, string specCode, MstAVMSpecUpdateReq req, string user);
    Task DeleteAsync(string avmCode, string specCode);
    Task<byte[]> ExportAsync(MstAVMSpecFilter f);
}

public class MstAVMSpecService(AppDbContext db) : IMstAVMSpecService
{
    public async Task<PagedResult<MstAVMSpec>> SearchAsync(MstAVMSpecFilter f)
    {
        var q = db.MstAVMSpecs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AVMCode, pat, "\\") || EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AVMCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstAVMSpec>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstAVMSpec>> GetAllActiveAsync()
        => await db.MstAVMSpecs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AVMCode).ThenBy(x => x.SpecCode).ToListAsync();

    public async Task<MstAVMSpec?> GetByKeyAsync(string avmCode, string specCode)
    {
        var a = (avmCode ?? "").Trim(); var s = (specCode ?? "").Trim();
        return await db.MstAVMSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.AVMCode == a && x.SpecCode == s);
    }

    public async Task<MstAVMSpec?> GetByIdAsync(int id)
        => await db.MstAVMSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstAVMSpec> CreateAsync(MstAVMSpecCreateReq req, string user)
    {
        var a = (req.AVMCode ?? "").Trim(); var s = (req.SpecCode ?? "").Trim();
        if (string.IsNullOrEmpty(a))
            throw new CarDomainException("ErrHTC.Mst_AVMSpec_Create_InvalidAVMCode", "AVMCode không được rỗng.");
        if (string.IsNullOrEmpty(s))
            throw new CarDomainException("ErrHTC.Mst_AVMSpec_Create_InvalidSpecCode", "SpecCode không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErrHTC.Mst_AVMSpec_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstAVMSpecs.AsNoTracking().AnyAsync(x => x.AVMCode == a && x.SpecCode == s))
            throw new CarDomainException("ErrHTC.Mst_AVMSpec_CheckDB_Exist", $"Ánh xạ '{a}/{s}' đã tồn tại.", 409);

        var e = new MstAVMSpec
        {
            AVMCode = a,
            SpecCode = s,
            SpecDescription = req.SpecDescription?.Trim(),
            FlagActive = fa,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstAVMSpecs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstAVMSpec> UpdateAsync(string avmCode, string specCode, MstAVMSpecUpdateReq req, string user)
    {
        var a = (avmCode ?? "").Trim(); var s = (specCode ?? "").Trim();
        var e = await db.MstAVMSpecs.FirstOrDefaultAsync(x => x.AVMCode == a && x.SpecCode == s);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_AVMSpec_CheckDB_NotFound", $"Không tìm thấy '{a}/{s}'.", 404);
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErrHTC.Mst_AVMSpec_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string avmCode, string specCode)
    {
        var a = (avmCode ?? "").Trim(); var s = (specCode ?? "").Trim();
        var e = await db.MstAVMSpecs.FirstOrDefaultAsync(x => x.AVMCode == a && x.SpecCode == s);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_AVMSpec_CheckDB_NotFound", $"Không tìm thấy '{a}/{s}'.", 404);
        db.MstAVMSpecs.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstAVMSpecFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_AVMSpec", ["Mã AVM", "Mã Spec", "Mô tả Spec", "Active"], res.Items,
            x => [x.AVMCode, x.SpecCode, x.SpecDescription, x.FlagActive]);
    }
}

// 5. MstAVN
public class MstAVNFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstAVNCreateReq
{
    public string AVNCode { get; set; } = "";
    public string AVNName { get; set; } = "";
    public string? AVNCodeUser { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class MstAVNUpdateReq
{
    public string? AVNName { get; set; }
    public string? AVNCodeUser { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstAVNService
{
    Task<PagedResult<MstAVN>> SearchAsync(MstAVNFilter f);
    Task<List<MstAVN>> GetAllActiveAsync();
    Task<MstAVN?> GetByCodeAsync(string code);
    Task<MstAVN?> GetByIdAsync(int id);
    Task<MstAVN> CreateAsync(MstAVNCreateReq req, string user);
    Task<MstAVN> UpdateAsync(string code, MstAVNUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstAVNFilter f);
}

public class MstAVNService(AppDbContext db) : IMstAVNService
{
    public async Task<PagedResult<MstAVN>> SearchAsync(MstAVNFilter f)
    {
        var q = db.MstAVNs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.AVNCode, pat, "\\") || EF.Functions.Like(x.AVNName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.AVNCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstAVN>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstAVN>> GetAllActiveAsync()
        => await db.MstAVNs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.AVNCode).ToListAsync();

    public async Task<MstAVN?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErrHTC.Mst_AVN_GetByAVNCodeInvalidAVNCode", "AVNCode không được rỗng.");
        return await db.MstAVNs.AsNoTracking().FirstOrDefaultAsync(x => x.AVNCode == k);
    }

    public async Task<MstAVN?> GetByIdAsync(int id)
        => await db.MstAVNs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstAVN> CreateAsync(MstAVNCreateReq req, string user)
    {
        var code = (req.AVNCode ?? "").Trim();
        var name = (req.AVNName ?? "").Trim();
        if (string.IsNullOrEmpty(code))
            throw new CarDomainException("ErrHTC.Mst_AVN_Create_InvalidAVNCode", "AVNCode không được rỗng.");
        if (string.IsNullOrEmpty(name))
            throw new CarDomainException("ErrHTC.Mst_AVN_Create_InvalidAVNName", "AVNName không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErrHTC.Mst_AVN_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstAVNs.AsNoTracking().AnyAsync(x => x.AVNCode == code))
            throw new CarDomainException("ErrHTC.Mst_AVN_CheckDB_AVNCodeExist", $"AVN '{code}' đã tồn tại.", 409);

        var e = new MstAVN
        {
            AVNCode = code,
            AVNName = name,
            AVNCodeUser = req.AVNCodeUser?.Trim(),
            FlagActive = fa,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.MstAVNs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstAVN> UpdateAsync(string code, MstAVNUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstAVNs.FirstOrDefaultAsync(x => x.AVNCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_AVN_CheckDB_AVNCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.AVNName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.AVNName))
                throw new CarDomainException("ErrHTC.Mst_AVN_Update_InvalidAVNName", "AVNName không được rỗng.");
            e.AVNName = req.AVNName.Trim();
        }
        if (req.AVNCodeUser is not null) e.AVNCodeUser = req.AVNCodeUser.Trim();
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErrHTC.Mst_AVN_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstAVNs.FirstOrDefaultAsync(x => x.AVNCode == k);
        if (e == null) throw new CarDomainException("ErrHTC.Mst_AVN_CheckDB_AVNCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstAVNs.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstAVNFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_AVN", ["Mã AVN", "Tên AVN", "Mã người dùng", "Active"], res.Items,
            x => [x.AVNCode, x.AVNName, x.AVNCodeUser, x.FlagActive]);
    }
}

// 6. MstCabinCertificate
public class MstCabinCertificateFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCabinCertificateCreateReq
{
    public string CabinCertificateNo { get; set; } = "";
    public string CarType { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
}

public class MstCabinCertificateUpdateReq
{
    public string? CarType { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCabinCertificateService
{
    Task<PagedResult<MstCabinCertificate>> SearchAsync(MstCabinCertificateFilter f);
    Task<List<MstCabinCertificate>> GetAllActiveAsync();
    Task<MstCabinCertificate?> GetByNoAsync(string no);
    Task<MstCabinCertificate?> GetByIdAsync(int id);
    Task<MstCabinCertificate> CreateAsync(MstCabinCertificateCreateReq req, string user);
    Task<MstCabinCertificate> UpdateAsync(string no, MstCabinCertificateUpdateReq req, string user);
    Task DeleteAsync(string no);
    Task<byte[]> ExportAsync(MstCabinCertificateFilter f);
}

public class MstCabinCertificateService(AppDbContext db) : IMstCabinCertificateService
{
    public async Task<PagedResult<MstCabinCertificate>> SearchAsync(MstCabinCertificateFilter f)
    {
        var q = db.MstCabinCertificates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CabinCertificateNo, pat, "\\") || EF.Functions.Like(x.CarType, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CabinCertificateNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCabinCertificate>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCabinCertificate>> GetAllActiveAsync()
        => await db.MstCabinCertificates.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CabinCertificateNo).ToListAsync();

    public async Task<MstCabinCertificate?> GetByNoAsync(string no)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_GetByCode_Input_KeyIsEmpty", "CabinCertificateNo không được rỗng.");
        return await db.MstCabinCertificates.AsNoTracking().FirstOrDefaultAsync(x => x.CabinCertificateNo == k);
    }

    public async Task<MstCabinCertificate?> GetByIdAsync(int id)
        => await db.MstCabinCertificates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCabinCertificate> CreateAsync(MstCabinCertificateCreateReq req, string user)
    {
        var no = (req.CabinCertificateNo ?? "").Trim();
        var ct = (req.CarType ?? "").Trim();
        if (string.IsNullOrEmpty(no))
            throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_Create_CabinCertificateNoNullOrEmpty", "CabinCertificateNo không được rỗng.");
        if (string.IsNullOrEmpty(ct))
            throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_Create_CarTypeNullOrEmpty", "CarType không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_Create_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCabinCertificates.AsNoTracking().AnyAsync(x => x.CabinCertificateNo == no))
            throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_CheckDB_CabinCertificateNoExist", $"Số GCN '{no}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var e = new MstCabinCertificate
        {
            CabinCertificateNo = no,
            CarType = ct,
            FlagActive = fa,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };
        db.MstCabinCertificates.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCabinCertificate> UpdateAsync(string no, MstCabinCertificateUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.MstCabinCertificates.FirstOrDefaultAsync(x => x.CabinCertificateNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_CheckDB_CabinCertificateNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.CarType is not null)
        {
            if (string.IsNullOrWhiteSpace(req.CarType))
                throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_Update_CarTypeNullOrEmpty", "CarType không được rỗng.");
            e.CarType = req.CarType.Trim();
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string no)
    {
        var k = (no ?? "").Trim();
        var e = await db.MstCabinCertificates.FirstOrDefaultAsync(x => x.CabinCertificateNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CabinCertificate_CheckDB_CabinCertificateNoNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCabinCertificates.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCabinCertificateFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CabinCertificate", ["Số GCN", "Loại xe", "Active", "Ngày tạo"], res.Items,
            x => [x.CabinCertificateNo, x.CarType, x.FlagActive, x.CreatedDate.ToString("yyyy-MM-dd")]);
    }
}

// 7. MstCalendar
public class MstCalendarFilter
{
    public string? Year { get; set; }
    public string? CalendarType { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCalendarCreateReq
{
    public string? CalendarType { get; set; } = "WORKINGDAY";
    public string Date { get; set; } = "";
    public string StatusValue { get; set; } = "1";
}

public class MstCalendarUpdateReq
{
    public string? StatusValue { get; set; }
}

public interface IMstCalendarService
{
    Task<PagedResult<MstCalendar>> SearchAsync(MstCalendarFilter f);
    Task<MstCalendar?> GetByKeyAsync(string calendarType, string date);
    Task<MstCalendar?> GetByIdAsync(int id);
    Task<MstCalendar> CreateAsync(MstCalendarCreateReq req, string user);
    Task<MstCalendar> UpdateAsync(string calendarType, string date, MstCalendarUpdateReq req, string user);
    Task DeleteAsync(string calendarType, string date);
    Task<byte[]> ExportAsync(MstCalendarFilter f);
}

public class MstCalendarService(AppDbContext db) : IMstCalendarService
{
    public async Task<PagedResult<MstCalendar>> SearchAsync(MstCalendarFilter f)
    {
        var q = db.MstCalendars.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.CalendarType)) { var ct = f.CalendarType.Trim(); q = q.Where(x => x.CalendarType == ct); }
        if (!string.IsNullOrWhiteSpace(f.Year) && int.TryParse(f.Year.Trim(), out var yr))
        {
            var start = $"{yr:D4}-01-01";
            var end = $"{yr:D4}-12-31";
            q = q.Where(x => string.Compare(x.Date, start) >= 0 && string.Compare(x.Date, end) <= 0);
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.Date).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCalendar>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MstCalendar?> GetByKeyAsync(string calendarType, string date)
    {
        var ct = string.IsNullOrWhiteSpace(calendarType) ? "WORKINGDAY" : calendarType.Trim();
        var d = (date ?? "").Trim();
        return await db.MstCalendars.AsNoTracking().FirstOrDefaultAsync(x => x.CalendarType == ct && x.Date == d);
    }

    public async Task<MstCalendar?> GetByIdAsync(int id)
        => await db.MstCalendars.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCalendar> CreateAsync(MstCalendarCreateReq req, string user)
    {
        var ct = string.IsNullOrWhiteSpace(req.CalendarType) ? "WORKINGDAY" : req.CalendarType.Trim();
        var dt = Wave15Util.ParseDateReq(req.Date, "ErridNDMSSales.Mst_Calendar_Create_InvalidDate", "ErridNDMSSales.Mst_Calendar_Create_InvalidDate", "Date").ToString("yyyy-MM-dd");
        var sv = (req.StatusValue ?? "").Trim();
        if (sv != "1" && sv != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_Calendar_Create_InvalidStatusValue", "StatusValue phải là 1 hoặc 0.");
        if (await db.MstCalendars.AsNoTracking().AnyAsync(x => x.CalendarType == ct && x.Date == dt))
            throw new CarDomainException("ErridNDMSSales.Mst_Calendar_CheckDB_CalendarExist", $"Lịch '{ct}/{dt}' đã tồn tại.", 409);

        var e = new MstCalendar { CalendarType = ct, Date = dt, StatusValue = sv, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstCalendars.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCalendar> UpdateAsync(string calendarType, string date, MstCalendarUpdateReq req, string user)
    {
        var ct = string.IsNullOrWhiteSpace(calendarType) ? "WORKINGDAY" : calendarType.Trim();
        var d = (date ?? "").Trim();
        var e = await db.MstCalendars.FirstOrDefaultAsync(x => x.CalendarType == ct && x.Date == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Calendar_CheckDB_CalendarNotFound", $"Không tìm thấy lịch '{ct}/{d}'.", 404);
        if (req.StatusValue is not null)
        {
            var sv = req.StatusValue.Trim();
            if (sv != "1" && sv != "0")
                throw new CarDomainException("ErridNDMSSales.Mst_Calendar_Update_InvalidStatusValue", "StatusValue phải là 1 hoặc 0.");
            e.StatusValue = sv;
        }
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string calendarType, string date)
    {
        var ct = string.IsNullOrWhiteSpace(calendarType) ? "WORKINGDAY" : calendarType.Trim();
        var d = (date ?? "").Trim();
        if (string.IsNullOrEmpty(d))
            throw new CarDomainException("ErridNDMSSales.Mst_Calendar_Delete_InvalidDate", "Date không được rỗng.");
        var e = await db.MstCalendars.FirstOrDefaultAsync(x => x.CalendarType == ct && x.Date == d);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_Calendar_CheckDB_CalendarNotFound", $"Không tìm thấy lịch '{ct}/{d}'.", 404);
        db.MstCalendars.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCalendarFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_Calendar", ["Loại lịch", "Ngày", "Trạng thái"], res.Items, x => [x.CalendarType, x.Date, x.StatusValue]);
    }
}

// 8. MstCarAllocationByArea
public class MstCarAllocationByAreaFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarAllocationByAreaCreateReq
{
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public decimal MBPercent { get; set; }
    public decimal MTPercent { get; set; }
    public decimal MNPercent { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class MstCarAllocationByAreaUpdateReq
{
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public decimal? MBPercent { get; set; }
    public decimal? MTPercent { get; set; }
    public decimal? MNPercent { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCarAllocationByAreaService
{
    Task<PagedResult<MstCarAllocationByArea>> SearchAsync(MstCarAllocationByAreaFilter f);
    Task<List<MstCarAllocationByArea>> GetAllActiveAsync();
    Task<MstCarAllocationByArea?> GetByCodeAsync(string modelCode, string specCode);
    Task<MstCarAllocationByArea?> GetByIdAsync(int id);
    Task<MstCarAllocationByArea> CreateAsync(MstCarAllocationByAreaCreateReq req, string user);
    Task<MstCarAllocationByArea> UpdateAsync(string modelCode, string specCode, MstCarAllocationByAreaUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string specCode);
    Task<byte[]> ExportAsync(MstCarAllocationByAreaFilter f);
}

public class MstCarAllocationByAreaService(AppDbContext db) : IMstCarAllocationByAreaService
{
    public async Task<PagedResult<MstCarAllocationByArea>> SearchAsync(MstCarAllocationByAreaFilter f)
    {
        var q = db.MstCarAllocationByAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || (x.ModelName != null && EF.Functions.Like(x.ModelName, pat, "\\")) || EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarAllocationByArea>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarAllocationByArea>> GetAllActiveAsync()
        => await db.MstCarAllocationByAreas.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).ToListAsync();

    public async Task<MstCarAllocationByArea?> GetByCodeAsync(string modelCode, string specCode)
    {
        var m = (modelCode ?? "").Trim(); var s = (specCode ?? "").Trim();
        if (string.IsNullOrEmpty(m) || string.IsNullOrEmpty(s))
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_GetByCode_Input_KeyIsEmpty", "ModelCode và SpecCode không được rỗng.");
        return await db.MstCarAllocationByAreas.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == m && x.SpecCode == s);
    }

    public async Task<MstCarAllocationByArea?> GetByIdAsync(int id)
        => await db.MstCarAllocationByAreas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarAllocationByArea> CreateAsync(MstCarAllocationByAreaCreateReq req, string user)
    {
        var mc = (req.ModelCode ?? "").Trim(); var sc = (req.SpecCode ?? "").Trim();
        if (string.IsNullOrEmpty(mc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(sc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        if (req.MBPercent < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_MBPercentLessThanZero", "MBPercent phải >= 0.");
        if (req.MTPercent < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_MTPercentLessThanZero", "MTPercent phải >= 0.");
        if (req.MNPercent < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_MNPercentLessThanZero", "MNPercent phải >= 0.");
        if (req.MBPercent + req.MTPercent + req.MNPercent != 100m)
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_InvalidPercent", "Tổng tỷ lệ MB + MT + MN phải bằng 100%.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCarAllocationByAreas.AsNoTracking().AnyAsync(x => x.ModelCode == mc && x.SpecCode == sc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_CheckDB_CarAllocationByAreaExist", $"Phân bổ '{mc}/{sc}' đã tồn tại.", 409);

        var e = new MstCarAllocationByArea
        {
            ModelCode = mc, ModelName = req.ModelName?.Trim(), SpecCode = sc, SpecDescription = req.SpecDescription?.Trim(),
            MBPercent = req.MBPercent, MTPercent = req.MTPercent, MNPercent = req.MNPercent,
            FlagActive = fa,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarAllocationByAreas.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarAllocationByArea> UpdateAsync(string modelCode, string specCode, MstCarAllocationByAreaUpdateReq req, string user)
    {
        var mc = (modelCode ?? "").Trim(); var sc = (specCode ?? "").Trim();
        var e = await db.MstCarAllocationByAreas.FirstOrDefaultAsync(x => x.ModelCode == mc && x.SpecCode == sc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_CheckDB_CarAllocationByAreaNotFound", $"Không tìm thấy '{mc}/{sc}'.", 404);

        var mb = req.MBPercent ?? e.MBPercent;
        var mt = req.MTPercent ?? e.MTPercent;
        var mn = req.MNPercent ?? e.MNPercent;
        if (mb < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Update_MBPercentLessThanZero", "MBPercent phải >= 0.");
        if (mt < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Update_MTPercentLessThanZero", "MTPercent phải >= 0.");
        if (mn < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Update_MNPercentLessThanZero", "MNPercent phải >= 0.");
        if (mb + mt + mn != 100m)
            throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Update_InvalidPercent", "Tổng tỷ lệ MB + MT + MN phải bằng 100%.");

        e.MBPercent = mb; e.MTPercent = mt; e.MNPercent = mn;
        if (req.ModelName is not null) e.ModelName = req.ModelName.Trim();
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string modelCode, string specCode)
    {
        var mc = (modelCode ?? "").Trim(); var sc = (specCode ?? "").Trim();
        var e = await db.MstCarAllocationByAreas.FirstOrDefaultAsync(x => x.ModelCode == mc && x.SpecCode == sc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarAllocationByArea_CheckDB_CarAllocationByAreaNotFound", $"Không tìm thấy '{mc}/{sc}'.", 404);
        db.MstCarAllocationByAreas.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarAllocationByAreaFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarAllocationByArea",
            ["Model", "Spec", "MB (%)", "MT (%)", "MN (%)", "Active"], res.Items,
            x => [x.ModelCode, x.SpecCode, x.MBPercent, x.MTPercent, x.MNPercent, x.FlagActive]);
    }
}

// 9. MstCarCancelType
public class MstCarCancelTypeFilter
{
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarCancelTypeCreateReq
{
    public string CarCancelType { get; set; } = "";
    public string CarCancelTypeName { get; set; } = "";
}

public class MstCarCancelTypeUpdateReq
{
    public string? CarCancelTypeName { get; set; }
}

public interface IMstCarCancelTypeService
{
    Task<PagedResult<MstCarCancelType>> SearchAsync(MstCarCancelTypeFilter f);
    Task<List<MstCarCancelType>> GetAllActiveAsync();
    Task<MstCarCancelType?> GetByCodeAsync(string code);
    Task<MstCarCancelType?> GetByIdAsync(int id);
    Task<MstCarCancelType> CreateAsync(MstCarCancelTypeCreateReq req, string user);
    Task<MstCarCancelType> UpdateAsync(string code, MstCarCancelTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstCarCancelTypeFilter f);
}

public class MstCarCancelTypeService(AppDbContext db) : IMstCarCancelTypeService
{
    public async Task<PagedResult<MstCarCancelType>> SearchAsync(MstCarCancelTypeFilter f)
    {
        var q = db.MstCarCancelTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CarCancelType, pat, "\\") || EF.Functions.Like(x.CarCancelTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CarCancelType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarCancelType>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarCancelType>> GetAllActiveAsync()
        => await db.MstCarCancelTypes.AsNoTracking().OrderBy(x => x.CarCancelType).ToListAsync();

    public async Task<MstCarCancelType?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return await db.MstCarCancelTypes.AsNoTracking().FirstOrDefaultAsync(x => x.CarCancelType == k);
    }

    public async Task<MstCarCancelType?> GetByIdAsync(int id)
        => await db.MstCarCancelTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarCancelType> CreateAsync(MstCarCancelTypeCreateReq req, string user)
    {
        var c = (req.CarCancelType ?? "").Trim();
        var n = (req.CarCancelTypeName ?? "").Trim();
        if (string.IsNullOrEmpty(c))
            throw new CarDomainException("ErridNDMSSales.Mst_CarCancelType_Create_InvalidCarCancelType", "CarCancelType không được rỗng.");
        if (string.IsNullOrEmpty(n))
            throw new CarDomainException("ErridNDMSSales.Mst_CarCancelType_Create_InvalidCarCancelTypeName", "CarCancelTypeName không được rỗng.");
        if (await db.MstCarCancelTypes.AsNoTracking().AnyAsync(x => x.CarCancelType == c))
            throw new CarDomainException("ErridNDMSSales.Mst_CarCancelType_CheckDB_CarCancelTypeExist", $"Loại hủy '{c}' đã tồn tại.", 409);

        var e = new MstCarCancelType { CarCancelType = c, CarCancelTypeName = n, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstCarCancelTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarCancelType> UpdateAsync(string code, MstCarCancelTypeUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCarCancelTypes.FirstOrDefaultAsync(x => x.CarCancelType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarCancelType_CheckDB_CarCancelTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.CarCancelTypeName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.CarCancelTypeName))
                throw new CarDomainException("ErridNDMSSales.Mst_CarCancelType_Update_CarCancelTypeNameNullOrEmpty", "CarCancelTypeName không được rỗng.");
            e.CarCancelTypeName = req.CarCancelTypeName.Trim();
        }
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCarCancelTypes.FirstOrDefaultAsync(x => x.CarCancelType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarCancelType_CheckDB_CarCancelTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCarCancelTypes.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarCancelTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarCancelType", ["Mã loại hủy", "Tên loại hủy"], res.Items, x => [x.CarCancelType, x.CarCancelTypeName]);
    }
}

// 10. MstCarColor
public class MstCarColorFilter
{
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? ColorIntNameVN { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarColorCreateReq
{
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public string? SpecCode { get; set; }
    public string? ColorExtType { get; set; }
    public string? ColorExtCode { get; set; }
    public string? ColorExtName { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? ColorIntCode { get; set; }
    public string? ColorIntName { get; set; }
    public string? ColorIntNameVN { get; set; }
    public decimal ColorFee { get; set; }
    public string? FlagActive { get; set; } = "1";
    public string? Remark { get; set; }
}

public class MstCarColorUpdateReq
{
    public string? SpecCode { get; set; }
    public string? ColorExtType { get; set; }
    public string? ColorExtCode { get; set; }
    public string? ColorExtName { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? ColorIntCode { get; set; }
    public string? ColorIntName { get; set; }
    public string? ColorIntNameVN { get; set; }
    public decimal? ColorFee { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public interface IMstCarColorService
{
    Task<PagedResult<MstCarColor>> SearchAsync(MstCarColorFilter f);
    Task<List<MstCarColor>> GetAllActiveAsync();
    Task<List<MstCarColor>> GetByModelCodeAsync(string modelCode, string? flagActive = null);
    Task<MstCarColor?> GetByCodeAsync(string modelCode, string colorCode);
    Task<MstCarColor?> GetByIdAsync(int id);
    Task<MstCarColor> CreateAsync(MstCarColorCreateReq req, string user);
    Task<MstCarColor> UpdateAsync(string modelCode, string colorCode, MstCarColorUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string colorCode);
    Task<byte[]> ExportAsync(MstCarColorFilter f);
}

public class MstCarColorService(AppDbContext db) : IMstCarColorService
{
    public async Task<PagedResult<MstCarColor>> SearchAsync(MstCarColorFilter f)
    {
        var q = db.MstCarColors.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = Wave15Util.LikePat(f.ModelCode);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorCode))
        {
            var pat = Wave15Util.LikePat(f.ColorCode);
            q = q.Where(x => EF.Functions.Like(x.ColorCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorExtNameVN))
        {
            var pat = Wave15Util.LikePat(f.ColorExtNameVN);
            q = q.Where(x => x.ColorExtNameVN != null && EF.Functions.Like(x.ColorExtNameVN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorIntNameVN))
        {
            var pat = Wave15Util.LikePat(f.ColorIntNameVN);
            q = q.Where(x => x.ColorIntNameVN != null && EF.Functions.Like(x.ColorIntNameVN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.ColorCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarColor>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarColor>> GetAllActiveAsync()
        => await db.MstCarColors.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ThenBy(x => x.ColorCode).ToListAsync();

    public async Task<List<MstCarColor>> GetByModelCodeAsync(string modelCode, string? flagActive = null)
    {
        var mc = (modelCode ?? "").Trim();
        var q = db.MstCarColors.AsNoTracking().Where(x => x.ModelCode == mc);
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.ColorCode).ToListAsync();
    }

    public async Task<MstCarColor?> GetByCodeAsync(string modelCode, string colorCode)
    {
        var mc = (modelCode ?? "").Trim(); var cc = (colorCode ?? "").Trim();
        if (string.IsNullOrEmpty(mc) || string.IsNullOrEmpty(cc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_GetByCode_InvalidInput", "ModelCode và ColorCode không được rỗng.");
        return await db.MstCarColors.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == mc && x.ColorCode == cc);
    }

    public async Task<MstCarColor?> GetByIdAsync(int id)
        => await db.MstCarColors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarColor> CreateAsync(MstCarColorCreateReq req, string user)
    {
        var mc = (req.ModelCode ?? "").Trim(); var cc = (req.ColorCode ?? "").Trim();
        var extType = (req.ColorExtType ?? "").Trim(); var extCode = (req.ColorExtCode ?? "").Trim();
        var extName = (req.ColorExtName ?? "").Trim(); var extNameVn = (req.ColorExtNameVN ?? "").Trim();
        var intCode = (req.ColorIntCode ?? "").Trim(); var intName = (req.ColorIntName ?? "").Trim();
        var intNameVn = (req.ColorIntNameVN ?? "").Trim();
        if (string.IsNullOrEmpty(mc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(cc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorCodeNullOrEmpty", "ColorCode không được rỗng.");
        if (string.IsNullOrEmpty(extType))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorExtTypeNullOrEmpty", "ColorExtType không được rỗng.");
        if (string.IsNullOrEmpty(extCode))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorExtCodeNullOrEmpty", "ColorExtCode không được rỗng.");
        if (string.IsNullOrEmpty(extName))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorExtNameNullOrEmpty", "ColorExtName không được rỗng.");
        if (string.IsNullOrEmpty(extNameVn))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorExtNameVNNullOrEmpty", "ColorExtNameVN không được rỗng.");
        if (string.IsNullOrEmpty(intCode))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorIntCodeNullOrEmpty", "ColorIntCode không được rỗng.");
        if (string.IsNullOrEmpty(intName))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorIntNameNullOrEmpty", "ColorIntName không được rỗng.");
        if (string.IsNullOrEmpty(intNameVn))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorIntNameVNNullOrEmpty", "ColorIntNameVN không được rỗng.");
        if (req.ColorFee < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_ColorFeeLessThanZero", "ColorFee phải >= 0.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Create_FlagActiveInvalid", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCarColors.AsNoTracking().AnyAsync(x => x.ModelCode == mc && x.ColorCode == cc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarColor_CheckDB_CarColorExist", $"Màu '{mc}/{cc}' đã tồn tại.", 409);

        var vn = CombineColor(extNameVn, intNameVn);
        var en = CombineColor(extName, intName);
        var e = new MstCarColor
        {
            ModelCode = mc, ColorCode = cc, SpecCode = req.SpecCode?.Trim(),
            ColorExtType = extType, ColorExtCode = extCode,
            ColorExtName = extName, ColorExtNameVN = extNameVn,
            ColorIntCode = intCode, ColorIntName = intName,
            ColorIntNameVN = intNameVn, ColorFee = req.ColorFee,
            FlagActive = fa, Remark = req.Remark?.Trim(), Color_Int_Ext_VN = vn, Color_Int_Ext_EN = en,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarColors.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarColor> UpdateAsync(string modelCode, string colorCode, MstCarColorUpdateReq req, string user)
    {
        var mc = (modelCode ?? "").Trim(); var cc = (colorCode ?? "").Trim();
        var e = await db.MstCarColors.FirstOrDefaultAsync(x => x.ModelCode == mc && x.ColorCode == cc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_CheckDB_CarColorNotFound", $"Không tìm thấy '{mc}/{cc}'.", 404);

        if (req.SpecCode is not null) e.SpecCode = req.SpecCode.Trim();
        if (req.ColorExtType is not null) e.ColorExtType = req.ColorExtType.Trim();
        if (req.ColorExtCode is not null) e.ColorExtCode = req.ColorExtCode.Trim();
        if (req.ColorExtName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ColorExtName)) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Update_ColorExtNameNullOrEmpty", "ColorExtName không được rỗng.");
            e.ColorExtName = req.ColorExtName.Trim();
        }
        if (req.ColorExtNameVN is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ColorExtNameVN)) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Update_ColorExtNameVNNullOrEmpty", "ColorExtNameVN không được rỗng.");
            e.ColorExtNameVN = req.ColorExtNameVN.Trim();
        }
        if (req.ColorIntCode is not null) e.ColorIntCode = req.ColorIntCode.Trim();
        if (req.ColorIntName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ColorIntName)) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Update_ColorIntNameNullOrEmpty", "ColorIntName không được rỗng.");
            e.ColorIntName = req.ColorIntName.Trim();
        }
        if (req.ColorIntNameVN is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ColorIntNameVN)) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Update_ColorIntNameVNNullOrEmpty", "ColorIntNameVN không được rỗng.");
            e.ColorIntNameVN = req.ColorIntNameVN.Trim();
        }
        if (req.ColorFee is not null)
        {
            if (req.ColorFee < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Update_ColorFeeLessThanZero", "ColorFee phải >= 0.");
            e.ColorFee = req.ColorFee.Value;
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarColor_Update_FlagActiveInvalid", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        e.Color_Int_Ext_VN = CombineColor(e.ColorExtNameVN, e.ColorIntNameVN);
        e.Color_Int_Ext_EN = CombineColor(e.ColorExtName, e.ColorIntName);
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string modelCode, string colorCode)
    {
        var mc = (modelCode ?? "").Trim(); var cc = (colorCode ?? "").Trim();
        var e = await db.MstCarColors.FirstOrDefaultAsync(x => x.ModelCode == mc && x.ColorCode == cc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarColor_CheckDB_CarColorNotFound", $"Không tìm thấy '{mc}/{cc}'.", 404);
        db.MstCarColors.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarColorFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarColor",
            ["Model", "Mã màu", "Ngoại thất (VN)", "Nội thất (VN)", "Phí màu", "Active"], res.Items,
            x => [x.ModelCode, x.ColorCode, x.ColorExtNameVN, x.ColorIntNameVN, x.ColorFee, x.FlagActive]);
    }

    private static string? CombineColor(string? ext, string? intl)
        => string.IsNullOrWhiteSpace(ext) && string.IsNullOrWhiteSpace(intl) ? null : $"{ext?.Trim()} / {intl?.Trim()}".Trim(' ', '/');
}

// 11. MstCarDriverTest
public class MstCarDriverTestFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarDriverTestCreateReq
{
    public string DrvTestPlateNo { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string DrvTestVIN { get; set; } = "";
    public string? Remark { get; set; }
    public string? DrvTestEngineNo { get; set; }
    public decimal Price { get; set; }
    public decimal AmountSupport1 { get; set; }
    public string? DateSupport1 { get; set; }
    public decimal AmountSupport2 { get; set; }
    public string? DateSupport2 { get; set; }
    public string? ClaimNoSupport { get; set; }
    public string? CarDrvTestGPS { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class MstCarDriverTestUpdateReq
{
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? DealerCode { get; set; }
    public string? DrvTestVIN { get; set; }
    public string? Remark { get; set; }
    public string? DrvTestEngineNo { get; set; }
    public decimal? Price { get; set; }
    public decimal? AmountSupport1 { get; set; }
    public string? DateSupport1 { get; set; }
    public decimal? AmountSupport2 { get; set; }
    public string? DateSupport2 { get; set; }
    public string? ClaimNoSupport { get; set; }
    public string? CarDrvTestGPS { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCarDriverTestService
{
    Task<PagedResult<MstCarDriverTest>> SearchAsync(MstCarDriverTestFilter f);
    Task<List<MstCarDriverTest>> GetAllActiveAsync();
    Task<MstCarDriverTest?> GetByPlateAsync(string plateNo);
    Task<MstCarDriverTest?> GetByIdAsync(int id);
    Task<MstCarDriverTest> CreateHQAsync(MstCarDriverTestCreateReq req, string user);
    Task<MstCarDriverTest> UpdateHQAsync(string plateNo, MstCarDriverTestUpdateReq req, string user);
    Task<MstCarDriverTest> UpdateByAccountantHQAsync(string plateNo, string? dateSupport1, string? dateSupport2, string user);
    Task<MstCarDriverTest> UpdateByMarketingHQAsync(string plateNo, decimal? price, decimal? amountSupport1, decimal? amountSupport2, string? claimNoSupport, string user);
    Task DeleteAsync(string plateNo);
    Task<byte[]> ExportAsync(MstCarDriverTestFilter f);
}

public class MstCarDriverTestService(AppDbContext db) : IMstCarDriverTestService
{
    public async Task<PagedResult<MstCarDriverTest>> SearchAsync(MstCarDriverTestFilter f)
    {
        var q = db.MstCarDriverTests.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DrvTestPlateNo, pat, "\\") || EF.Functions.Like(x.DrvTestVIN, pat, "\\") || EF.Functions.Like(x.DealerCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DrvTestPlateNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarDriverTest>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarDriverTest>> GetAllActiveAsync()
        => await db.MstCarDriverTests.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DrvTestPlateNo).ToListAsync();

    public async Task<MstCarDriverTest?> GetByPlateAsync(string plateNo)
    {
        var p = (plateNo ?? "").Trim();
        return await db.MstCarDriverTests.AsNoTracking().FirstOrDefaultAsync(x => x.DrvTestPlateNo == p);
    }

    public async Task<MstCarDriverTest?> GetByIdAsync(int id)
        => await db.MstCarDriverTests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarDriverTest> CreateHQAsync(MstCarDriverTestCreateReq req, string user)
    {
        var plate = (req.DrvTestPlateNo ?? "").Trim();
        var spec = (req.SpecCode ?? "").Trim();
        var model = (req.ModelCode ?? "").Trim();
        var color = (req.ColorCode ?? "").Trim();
        var dealer = (req.DealerCode ?? "").Trim();
        var vin = (req.DrvTestVIN ?? "").Trim();
        if (string.IsNullOrEmpty(plate))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQ_InvalidDrvTestPlateNo", "DrvTestPlateNo không được rỗng.");
        if (string.IsNullOrEmpty(spec))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQ_InvalidSpecCode", "SpecCode không được rỗng.");
        if (string.IsNullOrEmpty(model))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQ_InvalidModelCode", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(color))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQ_InvalidColorCode", "ColorCode không được rỗng.");
        if (string.IsNullOrEmpty(dealer))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQ_InvalidDealerCode", "DealerCode không được rỗng.");
        if (string.IsNullOrEmpty(vin))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQ_InvalidDrvTestVIN", "DrvTestVIN không được rỗng.");
        if (req.Price < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Create_InvalidPrice", "Price phải >= 0.");
        if (req.AmountSupport1 < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Create_InvalidAmountSupport1", "AmountSupport1 phải >= 0.");
        if (req.AmountSupport2 < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Create_InvalidAmountSupport2", "AmountSupport2 phải >= 0.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQMultiple_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCarDriverTests.AsNoTracking().AnyAsync(x => x.DrvTestPlateNo == plate))
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Create_InvalidPlateNo", $"Biển số '{plate}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var e = new MstCarDriverTest
        {
            DrvTestPlateNo = plate, SpecCode = spec, ModelCode = model, ColorCode = color, DealerCode = dealer, DrvTestVIN = vin,
            Remark = req.Remark?.Trim(), DrvTestEngineNo = req.DrvTestEngineNo?.Trim(),
            Price = 0m, AmountSupport1 = req.AmountSupport1, DateSupport1 = req.DateSupport1?.Trim(),
            AmountSupport2 = req.AmountSupport2, DateSupport2 = req.DateSupport2?.Trim(),
            ClaimNoSupport = req.ClaimNoSupport?.Trim(), CarDrvTestGPS = req.CarDrvTestGPS?.Trim(),
            FlagActive = fa,
            CreatedDate = now, LogLUDateTime = now, LogLUBy = user
        };
        db.MstCarDriverTests.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarDriverTest> UpdateHQAsync(string plateNo, MstCarDriverTestUpdateReq req, string user)
    {
        var p = (plateNo ?? "").Trim();
        var e = await db.MstCarDriverTests.FirstOrDefaultAsync(x => x.DrvTestPlateNo == p);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_PlateNoNotFound", $"Không tìm thấy biển số '{p}'.", 404);

        var d1 = req.DateSupport1 ?? e.DateSupport1;
        var d2 = req.DateSupport2 ?? e.DateSupport2;
        if (!string.IsNullOrWhiteSpace(d1) && !string.IsNullOrWhiteSpace(d2)
            && DateTime.TryParse(d1, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1)
            && DateTime.TryParse(d2, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2)
            && dt1 > dt2)
        {
            throw new CarDomainException("ErridNDMSSales.MstCarDriverTest_UpdateHQ_DateSupportInvalid", "DateSupport1 phải <= DateSupport2.");
        }

        if (req.SpecCode is not null) e.SpecCode = req.SpecCode.Trim();
        if (req.ModelCode is not null) e.ModelCode = req.ModelCode.Trim();
        if (req.ColorCode is not null) e.ColorCode = req.ColorCode.Trim();
        if (req.DealerCode is not null) e.DealerCode = req.DealerCode.Trim();
        if (req.DrvTestVIN is not null) e.DrvTestVIN = req.DrvTestVIN.Trim();
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        if (req.DrvTestEngineNo is not null) e.DrvTestEngineNo = req.DrvTestEngineNo.Trim();
        if (req.Price is not null)
        {
            if (req.Price < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_InvalidPrice", "Price phải >= 0.");
            e.Price = req.Price.Value;
        }
        if (req.AmountSupport1 is not null)
        {
            if (req.AmountSupport1 < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_InvalidAmountSupport1", "AmountSupport1 phải >= 0.");
            e.AmountSupport1 = req.AmountSupport1.Value;
        }
        if (req.DateSupport1 is not null) e.DateSupport1 = req.DateSupport1.Trim();
        if (req.AmountSupport2 is not null)
        {
            if (req.AmountSupport2 < 0) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_InvalidAmountSupport2", "AmountSupport2 phải >= 0.");
            e.AmountSupport2 = req.AmountSupport2.Value;
        }
        if (req.DateSupport2 is not null) e.DateSupport2 = req.DateSupport2.Trim();
        if (req.ClaimNoSupport is not null) e.ClaimNoSupport = req.ClaimNoSupport.Trim();
        if (req.CarDrvTestGPS is not null) e.CarDrvTestGPS = req.CarDrvTestGPS.Trim();
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_CreateHQMultiple_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarDriverTest> UpdateByAccountantHQAsync(string plateNo, string? dateSupport1, string? dateSupport2, string user)
    {
        var p = (plateNo ?? "").Trim();
        var e = await db.MstCarDriverTests.FirstOrDefaultAsync(x => x.DrvTestPlateNo == p);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_PlateNoNotFound", $"Không tìm thấy biển số '{p}'.", 404);
        var d1 = (dateSupport1 ?? "").Trim();
        var d2 = (dateSupport2 ?? "").Trim();
        if (d1 == (e.DateSupport1 ?? "") && d2 == (e.DateSupport2 ?? ""))
            throw new CarDomainException("ErridNDMSSales.MstCarDriverTest_UpdateByAccountantHQ_DateSupportNotChange", "Ngày hỗ trợ không thay đổi.");
        if (!string.IsNullOrEmpty(d1) && !string.IsNullOrEmpty(d2)
            && DateTime.TryParse(d1, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt1)
            && DateTime.TryParse(d2, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2)
            && dt1 > dt2)
            throw new CarDomainException("ErridNDMSSales.MstCarDriverTest_UpdateByAccountantHQ_DateSupportInvalid", "DateSupport1 phải <= DateSupport2.");
        e.DateSupport1 = d1; e.DateSupport2 = d2; e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarDriverTest> UpdateByMarketingHQAsync(string plateNo, decimal? price, decimal? amountSupport1, decimal? amountSupport2, string? claimNoSupport, string user)
    {
        var p = (plateNo ?? "").Trim();
        var e = await db.MstCarDriverTests.FirstOrDefaultAsync(x => x.DrvTestPlateNo == p);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_PlateNoNotFound", $"Không tìm thấy biển số '{p}'.", 404);
        if (price is not null && price < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_InvalidPrice", "Price phải >= 0.");
        if (amountSupport1 is not null && amountSupport1 < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_InvalidAmountSupport1", "AmountSupport1 phải >= 0.");
        if (amountSupport2 is not null && amountSupport2 < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_InvalidAmountSupport2", "AmountSupport2 phải >= 0.");
        var np = price ?? e.Price; var na1 = amountSupport1 ?? e.AmountSupport1; var na2 = amountSupport2 ?? e.AmountSupport2;
        var nc = claimNoSupport is not null ? claimNoSupport.Trim() : (e.ClaimNoSupport ?? "");
        if (np == e.Price && na1 == e.AmountSupport1 && na2 == e.AmountSupport2 && nc == (e.ClaimNoSupport ?? ""))
            throw new CarDomainException("ErridNDMSSales.MstCarDriverTest_UpdateByMarketingHQ_InformationNotChange", "Thông tin Marketing không thay đổi.");
        e.Price = np; e.AmountSupport1 = na1; e.AmountSupport2 = na2; e.ClaimNoSupport = nc;
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string plateNo)
    {
        var p = (plateNo ?? "").Trim();
        var e = await db.MstCarDriverTests.FirstOrDefaultAsync(x => x.DrvTestPlateNo == p);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarDriverTest_Update_PlateNoNotFound", $"Không tìm thấy biển số '{p}'.", 404);
        db.MstCarDriverTests.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarDriverTestFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarDriverTest",
            ["Biển số", "VIN", "Đại lý", "Model", "Spec", "Màu", "Đơn giá", "Active"], res.Items,
            x => [x.DrvTestPlateNo, x.DrvTestVIN, x.DealerCode, x.ModelCode, x.SpecCode, x.ColorCode, x.Price, x.FlagActive]);
    }
}

// 12. MstCardType
public class MstCardTypeFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCardTypeCreateReq
{
    public string IDCardType { get; set; } = "";
    public string IDCardTypeName { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
}

public class MstCardTypeUpdateReq
{
    public string? IDCardTypeName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCardTypeService
{
    Task<PagedResult<MstCardType>> SearchAsync(MstCardTypeFilter f);
    Task<List<MstCardType>> GetAllActiveAsync();
    Task<MstCardType?> GetByCodeAsync(string code);
    Task<MstCardType?> GetByIdAsync(int id);
    Task<MstCardType> CreateAsync(MstCardTypeCreateReq req, string user);
    Task<MstCardType> UpdateAsync(string code, MstCardTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstCardTypeFilter f);
}

public class MstCardTypeService(AppDbContext db) : IMstCardTypeService
{
    public async Task<PagedResult<MstCardType>> SearchAsync(MstCardTypeFilter f)
    {
        var q = db.MstCardTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.IDCardType, pat, "\\") || EF.Functions.Like(x.IDCardTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.IDCardType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCardType>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCardType>> GetAllActiveAsync()
        => await db.MstCardTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.IDCardType).ToListAsync();

    public async Task<MstCardType?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return await db.MstCardTypes.AsNoTracking().FirstOrDefaultAsync(x => x.IDCardType == k);
    }

    public async Task<MstCardType?> GetByIdAsync(int id)
        => await db.MstCardTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCardType> CreateAsync(MstCardTypeCreateReq req, string user)
    {
        var c = (req.IDCardType ?? "").Trim();
        var n = (req.IDCardTypeName ?? "").Trim();
        if (string.IsNullOrEmpty(c) || string.IsNullOrEmpty(n))
            throw new CarDomainException("ErridNDMSSales.Mst_CardType_Get", "IDCardType và IDCardTypeName không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CardType_Get", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCardTypes.AsNoTracking().AnyAsync(x => x.IDCardType == c))
            throw new CarDomainException("ErridNDMSSales.Mst_CardType_CheckDB_CardTypeExist", $"Loại giấy tờ '{c}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var e = new MstCardType
        {
            IDCardType = c, IDCardTypeName = n,
            FlagActive = fa,
            CreatedDate = now, LogLUDateTime = now, LogLUBy = user
        };
        db.MstCardTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCardType> UpdateAsync(string code, MstCardTypeUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCardTypes.FirstOrDefaultAsync(x => x.IDCardType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CardType_CheckDB_CardTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.IDCardTypeName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.IDCardTypeName))
                throw new CarDomainException("ErridNDMSSales.Mst_CardType_Get", "IDCardTypeName không được rỗng.");
            e.IDCardTypeName = req.IDCardTypeName.Trim();
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CardType_Get", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCardTypes.FirstOrDefaultAsync(x => x.IDCardType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CardType_CheckDB_CardTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCardTypes.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCardTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CardType", ["Mã loại GT", "Tên loại giấy tờ", "Active"], res.Items, x => [x.IDCardType, x.IDCardTypeName, x.FlagActive]);
    }
}

// 13. MstCarInvoice
public class MstCarInvoiceFilter
{
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarInvoiceCreateReq
{
    public string SpecCode { get; set; } = "";
    public string? VehiclesType { get; set; }
    public int NumberOfSeats { get; set; } = 5;
    public string? CarType { get; set; }
    public decimal VAT { get; set; } = 10m;
}

public class MstCarInvoiceUpdateReq
{
    public string? VehiclesType { get; set; }
    public int? NumberOfSeats { get; set; }
    public string? CarType { get; set; }
    public decimal? VAT { get; set; }
}

public interface IMstCarInvoiceService
{
    Task<PagedResult<MstCarInvoice>> SearchAsync(MstCarInvoiceFilter f);
    Task<List<MstCarInvoice>> GetAllActiveAsync();
    Task<MstCarInvoice?> GetByCodeAsync(string specCode);
    Task<MstCarInvoice?> GetByIdAsync(int id);
    Task<MstCarInvoice> CreateAsync(MstCarInvoiceCreateReq req, string user);
    Task<MstCarInvoice> UpdateAsync(string specCode, MstCarInvoiceUpdateReq req, string user);
    Task DeleteAsync(string specCode);
    Task<byte[]> ExportAsync(MstCarInvoiceFilter f);
}

public class MstCarInvoiceService(AppDbContext db) : IMstCarInvoiceService
{
    public async Task<PagedResult<MstCarInvoice>> SearchAsync(MstCarInvoiceFilter f)
    {
        var q = db.MstCarInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\") || (x.CarType != null && EF.Functions.Like(x.CarType, pat, "\\")));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarInvoice>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarInvoice>> GetAllActiveAsync()
        => await db.MstCarInvoices.AsNoTracking().OrderBy(x => x.SpecCode).ToListAsync();

    public async Task<MstCarInvoice?> GetByCodeAsync(string specCode)
    {
        var k = (specCode ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_GetByCode_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        return await db.MstCarInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.SpecCode == k);
    }

    public async Task<MstCarInvoice?> GetByIdAsync(int id)
        => await db.MstCarInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarInvoice> CreateAsync(MstCarInvoiceCreateReq req, string user)
    {
        var sc = (req.SpecCode ?? "").Trim();
        if (string.IsNullOrEmpty(sc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_Create_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        if (req.VAT < 0 || req.VAT > 100)
            throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_Create_InvalidVAT", "VAT phải trong khoảng 0..100.");
        if (await db.MstCarInvoices.AsNoTracking().AnyAsync(x => x.SpecCode == sc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_CheckDB_CarInvoiceExist", $"Cấu hình hóa đơn '{sc}' đã tồn tại.", 409);

        var e = new MstCarInvoice
        {
            SpecCode = sc, VehiclesType = req.VehiclesType?.Trim(), NumberOfSeats = req.NumberOfSeats,
            CarType = req.CarType?.Trim(), VAT = req.VAT, LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarInvoices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarInvoice> UpdateAsync(string specCode, MstCarInvoiceUpdateReq req, string user)
    {
        var k = (specCode ?? "").Trim();
        var e = await db.MstCarInvoices.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_CheckDB_CarInvoiceNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.VehiclesType is not null) e.VehiclesType = req.VehiclesType.Trim();
        if (req.NumberOfSeats is not null)
        {
            if (req.NumberOfSeats <= 0)
                throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_Update_InvalidNumberOfSeats", "NumberOfSeats phải > 0.");
            e.NumberOfSeats = req.NumberOfSeats.Value;
        }
        if (req.CarType is not null) e.CarType = req.CarType.Trim();
        if (req.VAT is not null)
        {
            if (req.VAT < 0 || req.VAT > 100)
                throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_Update_InvalidVAT", "VAT phải trong khoảng 0..100.");
            e.VAT = req.VAT.Value;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string specCode)
    {
        var k = (specCode ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_Delete_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        var e = await db.MstCarInvoices.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarInvoice_CheckDB_CarInvoiceNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCarInvoices.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarInvoiceFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarInvoice", ["Mã Spec", "Loại phương tiện", "Số chỗ", "Loại xe", "VAT (%)"], res.Items,
            x => [x.SpecCode, x.VehiclesType, x.NumberOfSeats, x.CarType, x.VAT]);
    }
}

// 14. MstCarModel
public class MstCarModelFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarModelCreateReq
{
    public string ModelCode { get; set; } = "";
    public string ModelProductionCode { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string? SegmentType { get; set; }
    public int QuotaDate { get; set; } = 30;
    public string? FlagBusinessPlan { get; set; } = "1";
    public string? FlagActive { get; set; } = "1";
    public string? ImageUrl { get; set; }
}

public class MstCarModelUpdateReq
{
    public string? ModelProductionCode { get; set; }
    public string? ModelName { get; set; }
    public string? SegmentType { get; set; }
    public int? QuotaDate { get; set; }
    public string? FlagBusinessPlan { get; set; }
    public string? FlagActive { get; set; }
    public string? ImageUrl { get; set; }
}

public interface IMstCarModelService
{
    Task<PagedResult<MstCarModel>> SearchAsync(MstCarModelFilter f);
    Task<List<MstCarModel>> GetAllActiveAsync();
    Task<List<MstCarModel>> GetAllModelAsync();
    Task<MstCarModel?> GetByCodeAsync(string modelCode);
    Task<MstCarModel?> GetByIdAsync(int id);
    Task<MstCarModel> CreateAsync(MstCarModelCreateReq req, string user);
    Task<MstCarModel> UpdateAsync(string modelCode, MstCarModelUpdateReq req, string user);
    Task DeleteAsync(string modelCode);
    Task<byte[]> ExportAsync(MstCarModelFilter f);
}

public class MstCarModelService(AppDbContext db) : IMstCarModelService
{
    public async Task<PagedResult<MstCarModel>> SearchAsync(MstCarModelFilter f)
    {
        var q = db.MstCarModels.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || EF.Functions.Like(x.ModelName, pat, "\\") || EF.Functions.Like(x.ModelProductionCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarModel>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarModel>> GetAllActiveAsync()
        => await db.MstCarModels.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ToListAsync();

    public async Task<List<MstCarModel>> GetAllModelAsync()
        => await db.MstCarModels.AsNoTracking().OrderBy(x => x.ModelCode).ToListAsync();

    public async Task<MstCarModel?> GetByCodeAsync(string modelCode)
    {
        var k = (modelCode ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_GetByCode_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        return await db.MstCarModels.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == k);
    }

    public async Task<MstCarModel?> GetByIdAsync(int id)
        => await db.MstCarModels.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarModel> CreateAsync(MstCarModelCreateReq req, string user)
    {
        var mc = (req.ModelCode ?? "").Trim();
        var mpc = (req.ModelProductionCode ?? "").Trim();
        var mn = (req.ModelName ?? "").Trim();
        if (string.IsNullOrEmpty(mc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(mpc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Create_ModelProductionCodeNullOrEmpty", "ModelProductionCode không được rỗng.");
        if (string.IsNullOrEmpty(mn))
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Create_ModelNameNullOrEmpty", "ModelName không được rỗng.");
        var fbp = string.IsNullOrWhiteSpace(req.FlagBusinessPlan) ? "1" : req.FlagBusinessPlan.Trim();
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fbp != "1" && fbp != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Create_InvalidFlagBusinessPlan", "FlagBusinessPlan phải là 1 hoặc 0.");
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Create_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCarModels.AsNoTracking().AnyAsync(x => x.ModelCode == mc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeExist", $"Model '{mc}' đã tồn tại.", 409);

        var e = new MstCarModel
        {
            ModelCode = mc, ModelProductionCode = mpc, ModelName = mn, SegmentType = req.SegmentType?.Trim(),
            QuotaDate = req.QuotaDate, FlagBusinessPlan = fbp, FlagActive = fa, ImageUrl = req.ImageUrl?.Trim(), LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarModels.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarModel> UpdateAsync(string modelCode, MstCarModelUpdateReq req, string user)
    {
        var k = (modelCode ?? "").Trim();
        var e = await db.MstCarModels.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ModelProductionCode is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ModelProductionCode))
                throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Update_InvalidModelProductionCode", "ModelProductionCode không được rỗng.");
            e.ModelProductionCode = req.ModelProductionCode.Trim();
        }
        if (req.ModelName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ModelName))
                throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Update_InvalidModelName", "ModelName không được rỗng.");
            e.ModelName = req.ModelName.Trim();
        }
        if (req.SegmentType is not null) e.SegmentType = req.SegmentType.Trim();
        if (req.ImageUrl is not null) e.ImageUrl = req.ImageUrl.Trim();
        if (req.QuotaDate is not null) e.QuotaDate = req.QuotaDate.Value;
        if (req.FlagBusinessPlan is not null)
        {
            var fbp = req.FlagBusinessPlan.Trim();
            if (fbp != "1" && fbp != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Update_InvalidFlagBusinessPlan", "FlagBusinessPlan phải là 1 hoặc 0.");
            e.FlagBusinessPlan = fbp;
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarModel_Update_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string modelCode)
    {
        var k = (modelCode ?? "").Trim();
        var e = await db.MstCarModels.FirstOrDefaultAsync(x => x.ModelCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarModel_CheckDB_ModelCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCarModels.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarModelFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarModel",
            ["Mã Model TM", "Mã Model SX", "Tên Model", "Phân khúc", "QuotaDate", "KH", "Active"], res.Items,
            x => [x.ModelCode, x.ModelProductionCode, x.ModelName, x.SegmentType, x.QuotaDate, x.FlagBusinessPlan, x.FlagActive]);
    }
}

// 15. MstCarOCN
public class MstCarOCNFilter
{
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarOCNCreateReq
{
    public string ModelCode { get; set; } = "";
    public string OCNCode { get; set; } = "";
    public string OCNDescription { get; set; } = "";
}

public class MstCarOCNUpdateReq
{
    public string? OCNDescription { get; set; }
}

public interface IMstCarOCNService
{
    Task<PagedResult<MstCarOCN>> SearchAsync(MstCarOCNFilter f);
    Task<List<MstCarOCN>> GetAllActiveAsync();
    Task<List<MstCarOCN>> GetByModelCodeAsync(string modelCode);
    Task<MstCarOCN?> GetByCodeAsync(string modelCode, string ocnCode);
    Task<MstCarOCN?> GetByIdAsync(int id);
    Task<MstCarOCN> CreateAsync(MstCarOCNCreateReq req, string user);
    Task<MstCarOCN> UpdateAsync(string modelCode, string ocnCode, MstCarOCNUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string ocnCode);
    Task<byte[]> ExportAsync(MstCarOCNFilter f);
}

public class MstCarOCNService(AppDbContext db) : IMstCarOCNService
{
    public async Task<PagedResult<MstCarOCN>> SearchAsync(MstCarOCNFilter f)
    {
        var q = db.MstCarOCNs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\") || EF.Functions.Like(x.OCNCode, pat, "\\") || EF.Functions.Like(x.OCNDescription, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.OCNCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarOCN>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarOCN>> GetAllActiveAsync()
        => await db.MstCarOCNs.AsNoTracking().OrderBy(x => x.ModelCode).ThenBy(x => x.OCNCode).ToListAsync();

    public async Task<List<MstCarOCN>> GetByModelCodeAsync(string modelCode)
    {
        var mc = (modelCode ?? "").Trim();
        return await db.MstCarOCNs.AsNoTracking().Where(x => x.ModelCode == mc).OrderBy(x => x.OCNCode).ToListAsync();
    }

    public async Task<MstCarOCN?> GetByCodeAsync(string modelCode, string ocnCode)
    {
        var mc = (modelCode ?? "").Trim(); var oc = (ocnCode ?? "").Trim();
        if (string.IsNullOrEmpty(mc) || string.IsNullOrEmpty(oc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_GetByCode_InvalidKeyInput", "ModelCode và OCNCode không được rỗng.");
        return await db.MstCarOCNs.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == mc && x.OCNCode == oc);
    }

    public async Task<MstCarOCN?> GetByIdAsync(int id)
        => await db.MstCarOCNs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarOCN> CreateAsync(MstCarOCNCreateReq req, string user)
    {
        var mc = (req.ModelCode ?? "").Trim(); var oc = (req.OCNCode ?? "").Trim(); var desc = (req.OCNDescription ?? "").Trim();
        if (string.IsNullOrEmpty(mc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_Create_InvalidModelCode", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(oc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_Create_InvalidOCNCode", "OCNCode không được rỗng.");
        if (string.IsNullOrEmpty(desc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_Create_InvalidOCNDescription", "OCNDescription không được rỗng.");
        if (await db.MstCarOCNs.AsNoTracking().AnyAsync(x => x.ModelCode == mc && x.OCNCode == oc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_CheckDB_CarOCNExist", $"OCN '{mc}/{oc}' đã tồn tại.", 409);

        var e = new MstCarOCN { ModelCode = mc, OCNCode = oc, OCNDescription = desc, LogLUDateTime = DateTime.UtcNow, LogLUBy = user };
        db.MstCarOCNs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarOCN> UpdateAsync(string modelCode, string ocnCode, MstCarOCNUpdateReq req, string user)
    {
        var mc = (modelCode ?? "").Trim(); var oc = (ocnCode ?? "").Trim();
        var e = await db.MstCarOCNs.FirstOrDefaultAsync(x => x.ModelCode == mc && x.OCNCode == oc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_CheckDB_CarOCNNotFound", $"Không tìm thấy '{mc}/{oc}'.", 404);
        if (req.OCNDescription is not null)
        {
            if (string.IsNullOrWhiteSpace(req.OCNDescription))
                throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_Update_InvalidOCNDescription", "OCNDescription không được rỗng.");
            e.OCNDescription = req.OCNDescription.Trim();
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string modelCode, string ocnCode)
    {
        var mc = (modelCode ?? "").Trim(); var oc = (ocnCode ?? "").Trim();
        var e = await db.MstCarOCNs.FirstOrDefaultAsync(x => x.ModelCode == mc && x.OCNCode == oc);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarOCN_CheckDB_CarOCNNotFound", $"Không tìm thấy '{mc}/{oc}'.", 404);
        db.MstCarOCNs.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarOCNFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarOCN", ["Model", "Mã OCN", "Mô tả OCN"], res.Items, x => [x.ModelCode, x.OCNCode, x.OCNDescription]);
    }
}

// 16. MstCarPrice
public class MstCarPriceFilter
{
    public string? SpecCode { get; set; }
    public string? SOType { get; set; }
    public string? EffectiveDate { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? WSPriceGroupCode { get; set; }
    public int? ProductionYear { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarPriceCreateReq
{
    public string SOType { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string EffectiveDate { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public string? WSPriceGroupCode { get; set; } = "ALL";
    public int ProductionYear { get; set; } = 2026;
    public string? WSPriceGroupName { get; set; }
}

public class MstCarPriceUpdateReq
{
    public decimal? UnitPrice { get; set; }
    public string? SpecDescription { get; set; }
    public string? WSPriceGroupName { get; set; }
}

public interface IMstCarPriceService
{
    Task<PagedResult<MstCarPrice>> SearchAsync(MstCarPriceFilter f);
    Task<List<MstCarPrice>> GetAllActiveAsync();
    Task<MstCarPrice?> GetByIdAsync(int id);
    Task<MstCarPrice?> GetByKeyAsync(string soType, string specCode, string effectiveDate, string modelCode, string colorCode, string wsGroup, int year);
    Task<MstCarPrice> CreateAsync(MstCarPriceCreateReq req, string user);
    Task<MstCarPrice> UpdateByIdAsync(int id, MstCarPriceUpdateReq req, string user);
    Task<MstCarPrice> UpdateAsync(string soType, string specCode, string effectiveDate, string modelCode, string colorCode, string wsGroup, int year, MstCarPriceUpdateReq req, string user);
    Task DeleteByIdAsync(int id);
    Task<byte[]> ExportAsync(MstCarPriceFilter f);
}

public class MstCarPriceService(AppDbContext db) : IMstCarPriceService
{
    public async Task<PagedResult<MstCarPrice>> SearchAsync(MstCarPriceFilter f)
    {
        var q = db.MstCarPrices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.SpecCode)) { var s = f.SpecCode.Trim(); q = q.Where(x => x.SpecCode == s); }
        if (!string.IsNullOrWhiteSpace(f.SOType)) { var s = f.SOType.Trim(); q = q.Where(x => x.SOType == s); }
        if (!string.IsNullOrWhiteSpace(f.EffectiveDate)) { var s = f.EffectiveDate.Trim(); q = q.Where(x => x.EffectiveDate == s); }
        if (!string.IsNullOrWhiteSpace(f.ModelCode)) { var s = f.ModelCode.Trim(); q = q.Where(x => x.ModelCode == s); }
        if (!string.IsNullOrWhiteSpace(f.ColorCode)) { var s = f.ColorCode.Trim(); q = q.Where(x => x.ColorCode == s); }
        if (!string.IsNullOrWhiteSpace(f.WSPriceGroupCode)) { var s = f.WSPriceGroupCode.Trim(); q = q.Where(x => x.WSPriceGroupCode == s); }
        if (f.ProductionYear is not null) { var y = f.ProductionYear.Value; q = q.Where(x => x.ProductionYear == y); }
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.EffectiveDate).ThenBy(x => x.ModelCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarPrice>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarPrice>> GetAllActiveAsync()
        => await db.MstCarPrices.AsNoTracking().OrderByDescending(x => x.EffectiveDate).ThenBy(x => x.SpecCode).ToListAsync();

    public async Task<MstCarPrice?> GetByIdAsync(int id)
        => await db.MstCarPrices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarPrice?> GetByKeyAsync(string soType, string specCode, string effectiveDate, string modelCode, string colorCode, string wsGroup, int year)
    {
        var so = (soType ?? "").Trim(); var sp = (specCode ?? "").Trim(); var ef = (effectiveDate ?? "").Trim();
        var mc = (modelCode ?? "").Trim(); var cc = (colorCode ?? "").Trim();
        var wg = string.IsNullOrWhiteSpace(wsGroup) ? "ALL" : wsGroup.Trim();
        return await db.MstCarPrices.AsNoTracking().FirstOrDefaultAsync(x =>
            x.SOType == so && x.SpecCode == sp && x.EffectiveDate == ef && x.ModelCode == mc && x.ColorCode == cc && x.WSPriceGroupCode == wg && x.ProductionYear == year);
    }

    public async Task<MstCarPrice> CreateAsync(MstCarPriceCreateReq req, string user)
    {
        var so = (req.SOType ?? "").Trim(); var sp = (req.SpecCode ?? "").Trim();
        var mc = (req.ModelCode ?? "").Trim(); var cc = (req.ColorCode ?? "").Trim();
        var wg = string.IsNullOrWhiteSpace(req.WSPriceGroupCode) ? "ALL" : req.WSPriceGroupCode.Trim();
        if (string.IsNullOrEmpty(so)) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Create_SOTypeNullOrEmpty", "SOType không được rỗng.");
        if (string.IsNullOrEmpty(sp)) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Create_SpecCodeNullOrEmpty", "SpecCode không được rỗng.");
        if (string.IsNullOrEmpty(mc)) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Create_ModelCodeNullOrEmpty", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(cc)) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Create_ColorCodeNullOrEmpty", "ColorCode không được rỗng.");
        var ef = Wave15Util.ParseDateReq(req.EffectiveDate, "ErridNDMSSales.Mst_CarPrice_Create_EffectiveDateNullOrEmpty", "ErridNDMSSales.Mst_CarPrice_Create_EffectiveDateInvalid", "EffectiveDate").ToString("yyyy-MM-dd");
        if (req.UnitPrice < 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Create_UnitPriceLessThanZero", "UnitPrice phải >= 0.");
        if (req.ProductionYear <= 0)
            throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Create_ProductionYearInvalid", "ProductionYear không hợp lệ.");
        if (await db.MstCarPrices.AsNoTracking().AnyAsync(x =>
                x.SOType == so && x.SpecCode == sp && x.EffectiveDate == ef && x.ModelCode == mc && x.ColorCode == cc && x.WSPriceGroupCode == wg && x.ProductionYear == req.ProductionYear))
            throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_CheckDB_CarPriceExist", "Bảng giá đã tồn tại.", 409);

        var e = new MstCarPrice
        {
            SOType = so, SpecCode = sp, SpecDescription = req.SpecDescription?.Trim(), EffectiveDate = ef,
            UnitPrice = req.UnitPrice, ModelCode = mc, ColorCode = cc, WSPriceGroupCode = wg,
            ProductionYear = req.ProductionYear, WSPriceGroupName = req.WSPriceGroupName?.Trim(),
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarPrices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarPrice> UpdateByIdAsync(int id, MstCarPriceUpdateReq req, string user)
    {
        var e = await db.MstCarPrices.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_CheckDB_CarPriceNotFound", $"Không tìm thấy bảng giá #{id}.", 404);
        return await ApplyPriceUpdate(e, req, user);
    }

    public async Task<MstCarPrice> UpdateAsync(string soType, string specCode, string effectiveDate, string modelCode, string colorCode, string wsGroup, int year, MstCarPriceUpdateReq req, string user)
    {
        var so = (soType ?? "").Trim(); var sp = (specCode ?? "").Trim(); var ef = (effectiveDate ?? "").Trim();
        var mc = (modelCode ?? "").Trim(); var cc = (colorCode ?? "").Trim();
        var wg = string.IsNullOrWhiteSpace(wsGroup) ? "ALL" : wsGroup.Trim();
        var e = await db.MstCarPrices.FirstOrDefaultAsync(x =>
            x.SOType == so && x.SpecCode == sp && x.EffectiveDate == ef && x.ModelCode == mc && x.ColorCode == cc && x.WSPriceGroupCode == wg && x.ProductionYear == year);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_CheckDB_CarPriceNotFound", "Không tìm thấy bảng giá.", 404);
        return await ApplyPriceUpdate(e, req, user);
    }

    private async Task<MstCarPrice> ApplyPriceUpdate(MstCarPrice e, MstCarPriceUpdateReq req, string user)
    {
        if (req.UnitPrice is not null)
        {
            if (req.UnitPrice < 0)
                throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_Update_UnitPriceLessThanZero", "UnitPrice phải >= 0.");
            e.UnitPrice = req.UnitPrice.Value;
        }
        if (req.SpecDescription is not null) e.SpecDescription = req.SpecDescription.Trim();
        if (req.WSPriceGroupName is not null) e.WSPriceGroupName = req.WSPriceGroupName.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteByIdAsync(int id)
    {
        var e = await db.MstCarPrices.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarPrice_CheckDB_CarPriceNotFound", $"Không tìm thấy bảng giá #{id}.", 404);
        db.MstCarPrices.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarPriceFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarPrice",
            ["SOType", "Model", "Spec", "Màu", "Nhóm giá", "Năm SX", "Ngày HL", "Đơn giá"], res.Items,
            x => [x.SOType, x.ModelCode, x.SpecCode, x.ColorCode, x.WSPriceGroupCode, x.ProductionYear, x.EffectiveDate, x.UnitPrice]);
    }
}

// 17. MstCarSpec
public class MstCarSpecFilter
{
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? AssemblyStatus { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarSpecCreateReq
{
    public string ModelCode { get; set; } = "";
    public string? RootSpec { get; set; }
    public string SpecCode { get; set; } = "";
    public string SpecDescription { get; set; } = "";
    public string StdOptCode { get; set; } = "";
    public string OCNCode { get; set; } = "";
    public string? OCNDescription { get; set; }
    public string GradeCode { get; set; } = "";
    public string AssemblyStatus { get; set; } = "CKD";
    public string FlagAmbulance { get; set; } = "0";
    public string FlagInvoiceFactory { get; set; } = "1";
    public int NumberOfSeats { get; set; } = 5;
    public int QuotaDate { get; set; }
    public string FlagActive { get; set; } = "1";
    public decimal UnitPrice { get; set; }
    public string FlagDepositPmt { get; set; } = "0";
    public string? OriginNo { get; set; }
    public string? OriginName { get; set; }
    public string? Remark { get; set; }
}

public class MstCarSpecUpdateReq
{
    public string? SpecDescription { get; set; }
    public string? StdOptCode { get; set; }
    public string? OCNCode { get; set; }
    public string? OCNDescription { get; set; }
    public string? GradeCode { get; set; }
    public string? AssemblyStatus { get; set; }
    public string? FlagAmbulance { get; set; }
    public string? FlagInvoiceFactory { get; set; }
    public int? NumberOfSeats { get; set; }
    public int? QuotaDate { get; set; }
    public string? FlagActive { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? FlagDepositPmt { get; set; }
    public string? OriginNo { get; set; }
    public string? OriginName { get; set; }
    public string? Remark { get; set; }
}

public interface IMstCarSpecService
{
    Task<PagedResult<MstCarSpec>> SearchAsync(MstCarSpecFilter f);
    Task<List<MstCarSpec>> GetAllActiveAsync();
    Task<List<MstCarSpec>> GetByModelCodeAsync(string modelCode, string? flagActive = null);
    Task<MstCarSpec?> GetByCodeAsync(string specCode);
    Task<MstCarSpec?> GetByIdAsync(int id);
    Task<MstCarSpec> CreateAsync(MstCarSpecCreateReq req, string user);
    Task<MstCarSpec> UpdateAsync(string specCode, MstCarSpecUpdateReq req, string user);
    Task DeleteAsync(string specCode);
    Task<byte[]> ExportAsync(MstCarSpecFilter f);
}

public class MstCarSpecService(AppDbContext db) : IMstCarSpecService
{
    public async Task<PagedResult<MstCarSpec>> SearchAsync(MstCarSpecFilter f)
    {
        var q = db.MstCarSpecs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = Wave15Util.LikePat(f.SpecCode);
            q = q.Where(x => EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = Wave15Util.LikePat(f.ModelCode);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecDescription))
        {
            var pat = Wave15Util.LikePat(f.SpecDescription);
            q = q.Where(x => EF.Functions.Like(x.SpecDescription, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.AssemblyStatus)) { var a = f.AssemblyStatus.Trim(); q = q.Where(x => x.AssemblyStatus == a); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarSpec>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarSpec>> GetAllActiveAsync()
        => await db.MstCarSpecs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).ToListAsync();

    public async Task<List<MstCarSpec>> GetByModelCodeAsync(string modelCode, string? flagActive = null)
    {
        var mc = (modelCode ?? "").Trim();
        var q = db.MstCarSpecs.AsNoTracking().Where(x => x.ModelCode == mc);
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        return await q.OrderBy(x => x.SpecCode).ToListAsync();
    }

    public async Task<MstCarSpec?> GetByCodeAsync(string specCode)
    {
        var k = (specCode ?? "").Trim();
        return await db.MstCarSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.SpecCode == k);
    }

    public async Task<MstCarSpec?> GetByIdAsync(int id)
        => await db.MstCarSpecs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarSpec> CreateAsync(MstCarSpecCreateReq req, string user)
    {
        var mc = (req.ModelCode ?? "").Trim(); var sc = (req.SpecCode ?? "").Trim();
        var desc = (req.SpecDescription ?? "").Trim(); var std = (req.StdOptCode ?? "").Trim();
        var ocn = (req.OCNCode ?? "").Trim(); var grd = (req.GradeCode ?? "").Trim();
        var asm = (req.AssemblyStatus ?? "").Trim();
        var fInv = (req.FlagInvoiceFactory ?? "").Trim();
        var fAmb = (req.FlagAmbulance ?? "").Trim();
        var fDep = (req.FlagDepositPmt ?? "").Trim();
        var fa = (req.FlagActive ?? "").Trim();

        if (string.IsNullOrEmpty(sc)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidSpecCode", "SpecCode không được rỗng.");
        if (string.IsNullOrWhiteSpace(req.RootSpec)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidRootSpec", "RootSpec không được rỗng.");
        if (string.IsNullOrEmpty(mc)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidModelCode", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(desc)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidSpecDescription", "SpecDescription không được rỗng.");
        if (string.IsNullOrEmpty(std)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidStdOptCode", "StdOptCode không được rỗng.");
        if (string.IsNullOrEmpty(ocn)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidOCNCode", "OCNCode không được rỗng.");
        if (string.IsNullOrEmpty(grd)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidGradeCode", "GradeCode không được rỗng.");
        if (string.IsNullOrEmpty(asm)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidAssemblyStatus", "AssemblyStatus không được rỗng.");
        if (fInv != "1" && fInv != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidFlagInvoiceFactory", "FlagInvoiceFactory phải là 1 hoặc 0.");
        if (fAmb != "1" && fAmb != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidFlagAmbulance", "FlagAmbulance phải là 1 hoặc 0.");
        if (fDep != "1" && fDep != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidFlagDepositPmt", "FlagDepositPmt phải là 1 hoặc 0.");
        if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
        if (asm == "CBU" && string.IsNullOrWhiteSpace(req.OriginNo))
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_OriginNoIsNullOrEmptyWhileAssemblyStatusCBU", "Xe CBU bắt buộc nhập OriginNo.");
        if (asm == "CKD" && fInv == "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Create_InvalidFlagInvoiceFactoryWhileAssemblyStatusCKD", "Xe CKD không thể có FlagInvoiceFactory = 0.");
        if (await db.MstCarSpecs.AsNoTracking().AnyAsync(x => x.SpecCode == sc))
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeExist", $"Spec '{sc}' đã tồn tại.", 409);

        var e = new MstCarSpec
        {
            ModelCode = mc, RootSpec = req.RootSpec?.Trim(), SpecCode = sc, SpecDescription = desc,
            StdOptCode = std, OCNCode = ocn, OCNDescription = req.OCNDescription?.Trim(), GradeCode = grd,
            AssemblyStatus = asm, FlagAmbulance = fAmb, FlagInvoiceFactory = fInv, NumberOfSeats = req.NumberOfSeats,
            QuotaDate = req.QuotaDate, FlagActive = fa, UnitPrice = req.UnitPrice, FlagDepositPmt = fDep,
            OriginNo = req.OriginNo?.Trim(), OriginName = req.OriginName?.Trim(), Remark = req.Remark?.Trim(),
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarSpecs.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarSpec> UpdateAsync(string specCode, MstCarSpecUpdateReq req, string user)
    {
        var k = (specCode ?? "").Trim();
        var e = await db.MstCarSpecs.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeNotFound", $"Không tìm thấy Spec '{k}'.", 404);

        var asm = req.AssemblyStatus is not null ? req.AssemblyStatus.Trim() : e.AssemblyStatus;
        var fInv = req.FlagInvoiceFactory is not null ? req.FlagInvoiceFactory.Trim() : e.FlagInvoiceFactory;
        var origin = req.OriginNo is not null ? req.OriginNo.Trim() : e.OriginNo;
        if (fInv != "1" && fInv != "0") throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidFlagInvoiceFactory", "FlagInvoiceFactory phải là 1 hoặc 0.");
        if (req.FlagAmbulance is not null && req.FlagAmbulance.Trim() != "1" && req.FlagAmbulance.Trim() != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidFlagAmbulance", "FlagAmbulance phải là 1 hoặc 0.");
        if (req.FlagDepositPmt is not null && req.FlagDepositPmt.Trim() != "1" && req.FlagDepositPmt.Trim() != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidFlagDepositPmt", "FlagDepositPmt phải là 1 hoặc 0.");
        if (req.FlagActive is not null && req.FlagActive.Trim() != "1" && req.FlagActive.Trim() != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidFlagActive", "FlagActive phải là 1 hoặc 0.");
        if (asm == "CBU" && string.IsNullOrWhiteSpace(origin))
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_OriginNoIsNullOrEmptyWhileAssemblyStatusCBU", "Xe CBU bắt buộc nhập OriginNo.");
        if (asm == "CKD" && fInv == "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidFlagInvoiceFactoryWhileAssemblyStatusCKD", "Xe CKD không thể có FlagInvoiceFactory = 0.");

        if (req.SpecDescription is not null)
        {
            if (string.IsNullOrWhiteSpace(req.SpecDescription))
                throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidSpecDescription", "SpecDescription không được rỗng.");
            e.SpecDescription = req.SpecDescription.Trim();
        }
        if (req.StdOptCode is not null)
        {
            if (string.IsNullOrWhiteSpace(req.StdOptCode)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidStdOptCode", "StdOptCode không được rỗng.");
            e.StdOptCode = req.StdOptCode.Trim();
        }
        if (req.OCNCode is not null)
        {
            if (string.IsNullOrWhiteSpace(req.OCNCode)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidOCNCode", "OCNCode không được rỗng.");
            e.OCNCode = req.OCNCode.Trim();
        }
        if (req.OCNDescription is not null) e.OCNDescription = req.OCNDescription.Trim();
        if (req.GradeCode is not null)
        {
            if (string.IsNullOrWhiteSpace(req.GradeCode)) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_Update_InvalidGradeCode", "GradeCode không được rỗng.");
            e.GradeCode = req.GradeCode.Trim();
        }
        e.AssemblyStatus = asm;
        e.FlagInvoiceFactory = fInv;
        if (req.FlagAmbulance is not null) e.FlagAmbulance = req.FlagAmbulance.Trim();
        if (req.NumberOfSeats is not null) e.NumberOfSeats = req.NumberOfSeats.Value;
        if (req.QuotaDate is not null) e.QuotaDate = req.QuotaDate.Value;
        if (req.FlagActive is not null) e.FlagActive = req.FlagActive.Trim();
        if (req.UnitPrice is not null) e.UnitPrice = req.UnitPrice.Value;
        if (req.FlagDepositPmt is not null) e.FlagDepositPmt = req.FlagDepositPmt.Trim();
        if (req.OriginNo is not null) e.OriginNo = req.OriginNo.Trim();
        if (req.OriginName is not null) e.OriginName = req.OriginName.Trim();
        if (req.Remark is not null) e.Remark = req.Remark.Trim();
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string specCode)
    {
        var k = (specCode ?? "").Trim();
        var e = await db.MstCarSpecs.FirstOrDefaultAsync(x => x.SpecCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarSpec_CheckDB_SpecCodeNotFound", $"Không tìm thấy Spec '{k}'.", 404);
        db.MstCarSpecs.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarSpecFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarSpec",
            ["Model", "SpecCode", "Mô tả", "Lắp ráp", "Số chỗ", "Đơn giá", "Active"], res.Items,
            x => [x.ModelCode, x.SpecCode, x.SpecDescription, x.AssemblyStatus, x.NumberOfSeats, x.UnitPrice, x.FlagActive]);
    }
}

// 18. MstCarStdOpt
public class MstCarStdOptFilter
{
    public string? ModelCode { get; set; }
    public string? StdOptCode { get; set; }
    public string? StdOptDescription { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCarStdOptCreateReq
{
    public string ModelCode { get; set; } = "";
    public string StdOptCode { get; set; } = "";
    public string GradeCode { get; set; } = "";
    public string StdOptDescription { get; set; } = "";
    public string GradeDescription { get; set; } = "";
}

public class MstCarStdOptUpdateReq
{
    public string? StdOptDescription { get; set; }
    public string? GradeDescription { get; set; }
}

public interface IMstCarStdOptService
{
    Task<PagedResult<MstCarStdOpt>> SearchAsync(MstCarStdOptFilter f);
    Task<List<MstCarStdOpt>> GetAllActiveAsync();
    Task<MstCarStdOpt?> GetByCodeAsync(string modelCode, string stdOptCode, string gradeCode);
    Task<MstCarStdOpt?> GetByIdAsync(int id);
    Task<MstCarStdOpt> CreateAsync(MstCarStdOptCreateReq req, string user);
    Task<MstCarStdOpt> UpdateAsync(string modelCode, string stdOptCode, string gradeCode, MstCarStdOptUpdateReq req, string user);
    Task DeleteAsync(string modelCode, string stdOptCode, string gradeCode);
    Task<byte[]> ExportAsync(MstCarStdOptFilter f);
}

public class MstCarStdOptService(AppDbContext db) : IMstCarStdOptService
{
    public async Task<PagedResult<MstCarStdOpt>> SearchAsync(MstCarStdOptFilter f)
    {
        var q = db.MstCarStdOpts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = Wave15Util.LikePat(f.ModelCode);
            q = q.Where(x => EF.Functions.Like(x.ModelCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.StdOptCode))
        {
            var pat = Wave15Util.LikePat(f.StdOptCode);
            q = q.Where(x => EF.Functions.Like(x.StdOptCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.StdOptDescription))
        {
            var pat = Wave15Util.LikePat(f.StdOptDescription);
            q = q.Where(x => EF.Functions.Like(x.StdOptDescription, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).ThenBy(x => x.StdOptCode).ThenBy(x => x.GradeCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCarStdOpt>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCarStdOpt>> GetAllActiveAsync()
        => await db.MstCarStdOpts.AsNoTracking().OrderBy(x => x.ModelCode).ThenBy(x => x.StdOptCode).ToListAsync();

    public async Task<MstCarStdOpt?> GetByCodeAsync(string modelCode, string stdOptCode, string gradeCode)
    {
        var mc = (modelCode ?? "").Trim(); var st = (stdOptCode ?? "").Trim(); var gr = (gradeCode ?? "").Trim();
        if (string.IsNullOrEmpty(mc) || string.IsNullOrEmpty(st) || string.IsNullOrEmpty(gr))
            throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_GetByCode_InvalidKeyInput", "ModelCode, StdOptCode và GradeCode không được rỗng.");
        return await db.MstCarStdOpts.AsNoTracking().FirstOrDefaultAsync(x => x.ModelCode == mc && x.StdOptCode == st && x.GradeCode == gr);
    }

    public async Task<MstCarStdOpt?> GetByIdAsync(int id)
        => await db.MstCarStdOpts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCarStdOpt> CreateAsync(MstCarStdOptCreateReq req, string user)
    {
        var mc = (req.ModelCode ?? "").Trim(); var st = (req.StdOptCode ?? "").Trim(); var gr = (req.GradeCode ?? "").Trim();
        var sd = (req.StdOptDescription ?? "").Trim(); var gd = (req.GradeDescription ?? "").Trim();
        if (string.IsNullOrEmpty(mc)) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Create_InvalidModelCode", "ModelCode không được rỗng.");
        if (string.IsNullOrEmpty(st)) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Create_InvalidStdOptCode", "StdOptCode không được rỗng.");
        if (string.IsNullOrEmpty(gr)) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Create_InvalidGradeCode", "GradeCode không được rỗng.");
        if (string.IsNullOrEmpty(sd)) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Create_InvalidStdOptDescription", "StdOptDescription không được rỗng.");
        if (string.IsNullOrEmpty(gd)) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Create_InvalidGradeDescription", "GradeDescription không được rỗng.");
        if (await db.MstCarStdOpts.AsNoTracking().AnyAsync(x => x.ModelCode == mc && x.StdOptCode == st && x.GradeCode == gr))
            throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_CheckDB_CarStdOptExist", $"StdOpt '{mc}/{st}/{gr}' đã tồn tại.", 409);

        var e = new MstCarStdOpt
        {
            ModelCode = mc, StdOptCode = st, GradeCode = gr, StdOptDescription = sd, GradeDescription = gd,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCarStdOpts.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCarStdOpt> UpdateAsync(string modelCode, string stdOptCode, string gradeCode, MstCarStdOptUpdateReq req, string user)
    {
        var mc = (modelCode ?? "").Trim(); var st = (stdOptCode ?? "").Trim(); var gr = (gradeCode ?? "").Trim();
        var e = await db.MstCarStdOpts.FirstOrDefaultAsync(x => x.ModelCode == mc && x.StdOptCode == st && x.GradeCode == gr);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_CheckDB_CarStdOptNotFound", $"Không tìm thấy '{mc}/{st}/{gr}'.", 404);
        if (req.StdOptDescription is not null)
        {
            if (string.IsNullOrWhiteSpace(req.StdOptDescription))
                throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Update_InvalidStdOptDescription", "StdOptDescription không được rỗng.");
            e.StdOptDescription = req.StdOptDescription.Trim();
        }
        if (req.GradeDescription is not null)
        {
            if (string.IsNullOrWhiteSpace(req.GradeDescription))
                throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_Update_InvalidGradeDescription", "GradeDescription không được rỗng.");
            e.GradeDescription = req.GradeDescription.Trim();
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string modelCode, string stdOptCode, string gradeCode)
    {
        var mc = (modelCode ?? "").Trim(); var st = (stdOptCode ?? "").Trim(); var gr = (gradeCode ?? "").Trim();
        var e = await db.MstCarStdOpts.FirstOrDefaultAsync(x => x.ModelCode == mc && x.StdOptCode == st && x.GradeCode == gr);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CarStdOpt_CheckDB_CarStdOptNotFound", $"Không tìm thấy '{mc}/{st}/{gr}'.", 404);
        db.MstCarStdOpts.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCarStdOptFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CarStdOpt",
            ["Model", "StdOptCode", "GradeCode", "Mô tả StdOpt", "Mô tả Grade"], res.Items,
            x => [x.ModelCode, x.StdOptCode, x.GradeCode, x.StdOptDescription, x.GradeDescription]);
    }
}

// 19. MstContractUpdateType
public class MstContractUpdateTypeFilter
{
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstContractUpdateTypeCreateReq
{
    public string ContractUpdateType { get; set; } = "";
    public string ContractUpdateTypeName { get; set; } = "";
}

public class MstContractUpdateTypeUpdateReq
{
    public string? ContractUpdateTypeName { get; set; }
}

public interface IMstContractUpdateTypeService
{
    Task<PagedResult<MstContractUpdateType>> SearchAsync(MstContractUpdateTypeFilter f);
    Task<List<MstContractUpdateType>> GetAllActiveAsync();
    Task<MstContractUpdateType?> GetByCodeAsync(string code);
    Task<MstContractUpdateType?> GetByIdAsync(int id);
    Task<MstContractUpdateType> CreateAsync(MstContractUpdateTypeCreateReq req, string user);
    Task<MstContractUpdateType> UpdateAsync(string code, MstContractUpdateTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstContractUpdateTypeFilter f);
}

public class MstContractUpdateTypeService(AppDbContext db) : IMstContractUpdateTypeService
{
    public async Task<PagedResult<MstContractUpdateType>> SearchAsync(MstContractUpdateTypeFilter f)
    {
        var q = db.MstContractUpdateTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.ContractUpdateType, pat, "\\") || EF.Functions.Like(x.ContractUpdateTypeName, pat, "\\"));
        }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ContractUpdateType).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstContractUpdateType>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstContractUpdateType>> GetAllActiveAsync()
        => await db.MstContractUpdateTypes.AsNoTracking().OrderBy(x => x.ContractUpdateType).ToListAsync();

    public async Task<MstContractUpdateType?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_GetByContractUpdateType_ContractUpdateTypeNullOrEmpty", "ContractUpdateType không được rỗng.");
        return await db.MstContractUpdateTypes.AsNoTracking().FirstOrDefaultAsync(x => x.ContractUpdateType == k);
    }

    public async Task<MstContractUpdateType?> GetByIdAsync(int id)
        => await db.MstContractUpdateTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstContractUpdateType> CreateAsync(MstContractUpdateTypeCreateReq req, string user)
    {
        var c = (req.ContractUpdateType ?? "").Trim();
        var n = (req.ContractUpdateTypeName ?? "").Trim();
        if (string.IsNullOrEmpty(c))
            throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_Create_InvalidContractUpdateType", "ContractUpdateType không được rỗng.");
        if (string.IsNullOrEmpty(n))
            throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_Create_InvalidContractUpdateTypeName", "ContractUpdateTypeName không được rỗng.");
        if (await db.MstContractUpdateTypes.AsNoTracking().AnyAsync(x => x.ContractUpdateType == c))
            throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_CheckDB_ContractUpdateTypeExist", $"Loại điều chỉnh '{c}' đã tồn tại.", 409);

        var e = new MstContractUpdateType { ContractUpdateType = c, ContractUpdateTypeName = n, LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user };
        db.MstContractUpdateTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstContractUpdateType> UpdateAsync(string code, MstContractUpdateTypeUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstContractUpdateTypes.FirstOrDefaultAsync(x => x.ContractUpdateType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_CheckDB_ContractUpdateTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.ContractUpdateTypeName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.ContractUpdateTypeName))
                throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_Update_InvalidContractUpdateTypeName", "ContractUpdateTypeName không được rỗng.");
            e.ContractUpdateTypeName = req.ContractUpdateTypeName.Trim();
        }
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        if (string.IsNullOrEmpty(k))
            throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_Delete_InvalidContractUpdateType", "ContractUpdateType không được rỗng.");
        var e = await db.MstContractUpdateTypes.FirstOrDefaultAsync(x => x.ContractUpdateType == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_ContractUpdateType_CheckDB_ContractUpdateTypeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstContractUpdateTypes.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstContractUpdateTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_ContractUpdateType", ["Mã loại ĐC", "Tên loại điều chỉnh"], res.Items, x => [x.ContractUpdateType, x.ContractUpdateTypeName]);
    }
}

// 20. MstCostType
public class MstCostTypeFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCostTypeCreateReq
{
    public string CostTypeCode { get; set; } = "";
    public string CostTypeName { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
}

public class MstCostTypeUpdateReq
{
    public string? CostTypeName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCostTypeService
{
    Task<PagedResult<MstCostType>> SearchAsync(MstCostTypeFilter f);
    Task<List<MstCostType>> GetAllActiveAsync();
    Task<MstCostType?> GetByCodeAsync(string code);
    Task<MstCostType?> GetByIdAsync(int id);
    Task<MstCostType> CreateAsync(MstCostTypeCreateReq req, string user);
    Task<MstCostType> UpdateAsync(string code, MstCostTypeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstCostTypeFilter f);
}

public class MstCostTypeService(AppDbContext db) : IMstCostTypeService
{
    public async Task<PagedResult<MstCostType>> SearchAsync(MstCostTypeFilter f)
    {
        var q = db.MstCostTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CostTypeCode, pat, "\\") || EF.Functions.Like(x.CostTypeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CostTypeCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCostType>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCostType>> GetAllActiveAsync()
        => await db.MstCostTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CostTypeCode).ToListAsync();

    public async Task<MstCostType?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return await db.MstCostTypes.AsNoTracking().FirstOrDefaultAsync(x => x.CostTypeCode == k);
    }

    public async Task<MstCostType?> GetByIdAsync(int id)
        => await db.MstCostTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCostType> CreateAsync(MstCostTypeCreateReq req, string user)
    {
        var c = (req.CostTypeCode ?? "").Trim();
        var n = (req.CostTypeName ?? "").Trim();
        if (string.IsNullOrEmpty(c))
            throw new CarDomainException("ErridNDMSSales.Mst_CostType_Create_InvalidCostType", "CostTypeCode không được rỗng.");
        if (string.IsNullOrEmpty(n))
            throw new CarDomainException("ErridNDMSSales.Mst_CostType_Create_InvalidCostTypeName", "CostTypeName không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CostType_Create_InvalidInput", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCostTypes.AsNoTracking().AnyAsync(x => x.CostTypeCode == c))
            throw new CarDomainException("ErridNDMSSales.Mst_CostType_CheckDB_CostTypeCodeExist", $"Loại chi phí '{c}' đã tồn tại.", 409);

        var e = new MstCostType
        {
            CostTypeCode = c, CostTypeName = n,
            FlagActive = fa,
            LogLUDTimeUTC = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCostTypes.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCostType> UpdateAsync(string code, MstCostTypeUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCostTypes.FirstOrDefaultAsync(x => x.CostTypeCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CostType_CheckDB_CostTypeCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.CostTypeName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.CostTypeName))
                throw new CarDomainException("ErridNDMSSales.Mst_CostType_Update_InvalidCostTypeName", "CostTypeName không được rỗng.");
            e.CostTypeName = req.CostTypeName.Trim();
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CostType_Update_InvalidInput", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDTimeUTC = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCostTypes.FirstOrDefaultAsync(x => x.CostTypeCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CostType_CheckDB_CostTypeCodeNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCostTypes.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCostTypeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CostType", ["Mã chi phí", "Tên loại chi phí", "Active"], res.Items, x => [x.CostTypeCode, x.CostTypeName, x.FlagActive]);
    }
}

// 21. MstCtmRangeAge
public class MstCtmRangeAgeFilter
{
    public string? KeyWord { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCtmRangeAgeCreateReq
{
    public string RangeAgeCode { get; set; } = "";
    public string RangeAgeName { get; set; } = "";
    public string? FlagActive { get; set; } = "1";
}

public class MstCtmRangeAgeUpdateReq
{
    public string? RangeAgeName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCtmRangeAgeService
{
    Task<PagedResult<MstCtmRangeAge>> SearchAsync(MstCtmRangeAgeFilter f);
    Task<List<MstCtmRangeAge>> GetAllActiveAsync();
    Task<MstCtmRangeAge?> GetByCodeAsync(string code);
    Task<MstCtmRangeAge?> GetByIdAsync(int id);
    Task<MstCtmRangeAge> CreateAsync(MstCtmRangeAgeCreateReq req, string user);
    Task<MstCtmRangeAge> UpdateAsync(string code, MstCtmRangeAgeUpdateReq req, string user);
    Task DeleteAsync(string code);
    Task<byte[]> ExportAsync(MstCtmRangeAgeFilter f);
}

public class MstCtmRangeAgeService(AppDbContext db) : IMstCtmRangeAgeService
{
    public async Task<PagedResult<MstCtmRangeAge>> SearchAsync(MstCtmRangeAgeFilter f)
    {
        var q = db.MstCtmRangeAges.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.RangeAgeCode, pat, "\\") || EF.Functions.Like(x.RangeAgeName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.RangeAgeCode).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCtmRangeAge>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCtmRangeAge>> GetAllActiveAsync()
        => await db.MstCtmRangeAges.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.RangeAgeCode).ToListAsync();

    public async Task<MstCtmRangeAge?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return await db.MstCtmRangeAges.AsNoTracking().FirstOrDefaultAsync(x => x.RangeAgeCode == k);
    }

    public async Task<MstCtmRangeAge?> GetByIdAsync(int id)
        => await db.MstCtmRangeAges.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCtmRangeAge> CreateAsync(MstCtmRangeAgeCreateReq req, string user)
    {
        var c = (req.RangeAgeCode ?? "").Trim();
        var n = (req.RangeAgeName ?? "").Trim();
        if (string.IsNullOrEmpty(c) || string.IsNullOrEmpty(n))
            throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", "RangeAgeCode và RangeAgeName không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCtmRangeAges.AsNoTracking().AnyAsync(x => x.RangeAgeCode == c))
            throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", $"Khoảng tuổi '{c}' đã tồn tại.", 409);

        var e = new MstCtmRangeAge
        {
            RangeAgeCode = c, RangeAgeName = n,
            FlagActive = fa,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCtmRangeAges.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCtmRangeAge> UpdateAsync(string code, MstCtmRangeAgeUpdateReq req, string user)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCtmRangeAges.FirstOrDefaultAsync(x => x.RangeAgeCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", $"Không tìm thấy '{k}'.", 404);
        if (req.RangeAgeName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.RangeAgeName))
                throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", "RangeAgeName không được rỗng.");
            e.RangeAgeName = req.RangeAgeName.Trim();
        }
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string code)
    {
        var k = (code ?? "").Trim();
        var e = await db.MstCtmRangeAges.FirstOrDefaultAsync(x => x.RangeAgeCode == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CtmRangeAge_Get", $"Không tìm thấy '{k}'.", 404);
        db.MstCtmRangeAges.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCtmRangeAgeFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CtmRangeAge", ["Mã khoảng tuổi", "Tên khoảng tuổi", "Active"], res.Items, x => [x.RangeAgeCode, x.RangeAgeName, x.FlagActive]);
    }
}

// 22. MstCtrCancelTypeDtl
public class MstCtrCancelTypeDtlFilter
{
    public string? KeyWord { get; set; }
    public string? CtrCType { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstCtrCancelTypeDtlCreateReq
{
    public string CtrCTDNo { get; set; } = "";
    public string CtrCTDName { get; set; } = "";
    public string CtrCType { get; set; } = "";
    public string? mcct_CtrCTypeName { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class MstCtrCancelTypeDtlUpdateReq
{
    public string? CtrCTDName { get; set; }
    public string? CtrCType { get; set; }
    public string? mcct_CtrCTypeName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IMstCtrCancelTypeDtlService
{
    Task<PagedResult<MstCtrCancelTypeDtl>> SearchAsync(MstCtrCancelTypeDtlFilter f);
    Task<List<MstCtrCancelTypeDtl>> GetAllActiveAsync();
    Task<MstCtrCancelTypeDtl?> GetByNoAsync(string no);
    Task<MstCtrCancelTypeDtl?> GetByIdAsync(int id);
    Task<MstCtrCancelTypeDtl> CreateAsync(MstCtrCancelTypeDtlCreateReq req, string user);
    Task<MstCtrCancelTypeDtl> UpdateAsync(string no, MstCtrCancelTypeDtlUpdateReq req, string user);
    Task DeleteAsync(string no);
    Task<byte[]> ExportAsync(MstCtrCancelTypeDtlFilter f);
}

public class MstCtrCancelTypeDtlService(AppDbContext db) : IMstCtrCancelTypeDtlService
{
    public async Task<PagedResult<MstCtrCancelTypeDtl>> SearchAsync(MstCtrCancelTypeDtlFilter f)
    {
        var q = db.MstCtrCancelTypeDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CtrCTDNo, pat, "\\") || EF.Functions.Like(x.CtrCTDName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.CtrCType)) { var ct = f.CtrCType.Trim(); q = q.Where(x => x.CtrCType == ct); }
        if (!string.IsNullOrWhiteSpace(f.FlagActive)) { var fa = f.FlagActive.Trim(); q = q.Where(x => x.FlagActive == fa); }
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CtrCType).ThenBy(x => x.CtrCTDNo).Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<MstCtrCancelTypeDtl>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<MstCtrCancelTypeDtl>> GetAllActiveAsync()
        => await db.MstCtrCancelTypeDtls.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CtrCType).ThenBy(x => x.CtrCTDNo).ToListAsync();

    public async Task<MstCtrCancelTypeDtl?> GetByNoAsync(string no)
    {
        var k = (no ?? "").Trim();
        return await db.MstCtrCancelTypeDtls.AsNoTracking().FirstOrDefaultAsync(x => x.CtrCTDNo == k);
    }

    public async Task<MstCtrCancelTypeDtl?> GetByIdAsync(int id)
        => await db.MstCtrCancelTypeDtls.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MstCtrCancelTypeDtl> CreateAsync(MstCtrCancelTypeDtlCreateReq req, string user)
    {
        var no = (req.CtrCTDNo ?? "").Trim();
        var name = (req.CtrCTDName ?? "").Trim();
        var ct = (req.CtrCType ?? "").Trim();
        if (string.IsNullOrEmpty(no) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(ct))
            throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_Get", "CtrCTDNo, CtrCTDName và CtrCType không được rỗng.");
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        if (fa != "1" && fa != "0")
            throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_Get", "FlagActive phải là 1 hoặc 0.");
        if (await db.MstCtrCancelTypeDtls.AsNoTracking().AnyAsync(x => x.CtrCTDNo == no))
            throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_CheckDB_CtrCancelTypeDtlExist", $"Lý do hủy '{no}' đã tồn tại.", 409);

        var e = new MstCtrCancelTypeDtl
        {
            CtrCTDNo = no, CtrCTDName = name, CtrCType = ct, mcct_CtrCTypeName = req.mcct_CtrCTypeName?.Trim(),
            FlagActive = fa,
            LogLUDateTime = DateTime.UtcNow, LogLUBy = user
        };
        db.MstCtrCancelTypeDtls.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<MstCtrCancelTypeDtl> UpdateAsync(string no, MstCtrCancelTypeDtlUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.MstCtrCancelTypeDtls.FirstOrDefaultAsync(x => x.CtrCTDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_CheckDB_CtrCancelTypeDtlNotFound", $"Không tìm thấy '{k}'.", 404);
        if (req.CtrCTDName is not null)
        {
            if (string.IsNullOrWhiteSpace(req.CtrCTDName))
                throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_Get", "CtrCTDName không được rỗng.");
            e.CtrCTDName = req.CtrCTDName.Trim();
        }
        if (req.CtrCType is not null) e.CtrCType = req.CtrCType.Trim();
        if (req.mcct_CtrCTypeName is not null) e.mcct_CtrCTypeName = req.mcct_CtrCTypeName.Trim();
        if (req.FlagActive is not null)
        {
            var fa = req.FlagActive.Trim();
            if (fa != "1" && fa != "0") throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_Get", "FlagActive phải là 1 hoặc 0.");
            e.FlagActive = fa;
        }
        e.LogLUDateTime = DateTime.UtcNow; e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(string no)
    {
        var k = (no ?? "").Trim();
        var e = await db.MstCtrCancelTypeDtls.FirstOrDefaultAsync(x => x.CtrCTDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Mst_CtrCancelTypeDtl_CheckDB_CtrCancelTypeDtlNotFound", $"Không tìm thấy '{k}'.", 404);
        db.MstCtrCancelTypeDtls.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(MstCtrCancelTypeDtlFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Mst_CtrCancelTypeDtl",
            ["Mã lý do CT", "Tên lý do chi tiết", "Nhóm lý do", "Tên nhóm", "Active"], res.Items,
            x => [x.CtrCTDNo, x.CtrCTDName, x.CtrCType, x.mcct_CtrCTypeName, x.FlagActive]);
    }
}
