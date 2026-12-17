using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm St_MinInvBalance — port 1:1 StMinInvBalanceController.Search.</summary>
public class StMinInvBalanceSearchFilter
{
    public string? KeyWord { get; set; } // LIKE StMinInvNo / Remark / SpecCode
    public string? FlagActive { get; set; } = "1"; // ==
    public string? FlagAllDealer { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StMinInvBalanceSpecInput
{
    public string SpecCode { get; set; } = "";
    public string? MCS_SpecDescription { get; set; }
    public string? MCS_ModelCode { get; set; }
}

public class StMinInvBalanceDealerInput
{
    public string DealerCode { get; set; } = "";
    public string? MD_DealerName { get; set; }
}

public class StMinInvBalanceCreateReq
{
    public string? StMinInvNo { get; set; }
    public int TotalQty { get; set; }
    public string? FlagAllDealer { get; set; } = "0";
    public string? Remark { get; set; }
    public List<StMinInvBalanceSpecInput> Specs { get; set; } = [];
    public List<StMinInvBalanceDealerInput> Dealers { get; set; } = [];
}

public class StMinInvBalanceUpdateReq
{
    public string? FlagAllDealer { get; set; }
    public string? Remark { get; set; }
    public List<StMinInvBalanceDealerInput>? Dealers { get; set; }
}

public class StMinInvBalanceBySpecRow
{
    public string StMinInvNo { get; set; } = "";
    public string? ModelCode { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public int TotalQty { get; set; }
    public string ListDealer { get; set; } = "";
}

public interface IStMinInvBalanceService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<StMinInvBalance>> SearchAsync(StMinInvBalanceSearchFilter filter);
    Task<List<StMinInvBalanceBySpecRow>> GetReportAsync();
    Task<StMinInvBalance?> GetByIdAsync(int id);
    Task<StMinInvBalance?> GetByCodeAsync(string stMinInvNo);
    Task<StMinInvBalance> CreateAsync(StMinInvBalanceCreateReq req, string user);
    Task<StMinInvBalance> UpdateAsync(string stMinInvNo, StMinInvBalanceUpdateReq req, string user);
    Task DeleteAsync(string stMinInvNo, string user);
    Task<byte[]> ExportExcelAsync(StMinInvBalanceSearchFilter filter);
}

public class StMinInvBalanceService(AppDbContext db) : IStMinInvBalanceService
{
    static StMinInvBalanceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"STMININV-{DateTime.Today:yyMM}-";
        var count = await db.StMinInvBalances.AsNoTracking().CountAsync(x => x.StMinInvNo.StartsWith(prefix));
        return $"{prefix}{count + 1:D3}";
    }

    public async Task<PagedResult<StMinInvBalance>> SearchAsync(StMinInvBalanceSearchFilter f)
    {
        var q = db.StMinInvBalances.AsNoTracking()
            .Include(x => x.Specs)
            .Include(x => x.Dealers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.StMinInvNo, pat, "\\")
                || (x.Remark != null && EF.Functions.Like(x.Remark, pat, "\\"))
                || x.Specs.Any(s => EF.Functions.Like(s.SpecCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagAllDealer))
        {
            var fad = f.FlagAllDealer.Trim();
            q = q.Where(x => x.FlagAllDealer == fad);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.StMinInvNo)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<StMinInvBalance>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<StMinInvBalanceBySpecRow>> GetReportAsync()
    {
        var active = await db.StMinInvBalances.AsNoTracking()
            .Include(x => x.Specs)
            .Include(x => x.Dealers)
            .Where(x => x.FlagActive == "1")
            .OrderBy(x => x.StMinInvNo)
            .ToListAsync();

        var rows = new List<StMinInvBalanceBySpecRow>();
        foreach (var h in active)
        {
            var dealerList = h.FlagAllDealer == "1"
                ? "ALL"
                : string.Join(", ", h.Dealers.Select(d => d.DealerCode));
            foreach (var s in h.Specs)
            {
                rows.Add(new StMinInvBalanceBySpecRow
                {
                    StMinInvNo = h.StMinInvNo,
                    ModelCode = s.MCS_ModelCode,
                    SpecCode = s.SpecCode,
                    SpecDescription = s.MCS_SpecDescription,
                    TotalQty = h.TotalQty,
                    ListDealer = dealerList
                });
            }
        }
        return rows;
    }

    public async Task<StMinInvBalance?> GetByIdAsync(int id)
        => await db.StMinInvBalances.AsNoTracking()
            .Include(x => x.Specs)
            .Include(x => x.Dealers)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<StMinInvBalance?> GetByCodeAsync(string stMinInvNo)
    {
        var code = (stMinInvNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_GetByCode_Input_KeyIsEmpty", "Mã thiết lập StMinInvNo không được rỗng.");
        return await db.StMinInvBalances.AsNoTracking()
            .Include(x => x.Specs)
            .Include(x => x.Dealers)
            .FirstOrDefaultAsync(x => x.StMinInvNo == code);
    }

    private async Task EnsureNoOverlapAsync(int? excludeId, string flagAllDealer, List<string> specCodes, List<string> dealerCodes)
    {
        var activeOthers = await db.StMinInvBalances.AsNoTracking()
            .Include(x => x.Specs)
            .Include(x => x.Dealers)
            .Where(x => x.FlagActive == "1" && (!excludeId.HasValue || x.Id != excludeId.Value))
            .ToListAsync();

        foreach (var other in activeOthers)
        {
            var sharedSpecs = other.Specs.Select(s => s.SpecCode).Intersect(specCodes, StringComparer.OrdinalIgnoreCase).ToList();
            if (sharedSpecs.Count == 0) continue;

            if (flagAllDealer == "1" || other.FlagAllDealer == "1")
                throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_MapSpecCodeAndDealerExisted",
                    $"Spec '{sharedSpecs[0]}' đã được cấu hình áp dụng trong thiết lập '{other.StMinInvNo}'.", 409);

            var sharedDealers = other.Dealers.Select(d => d.DealerCode).Intersect(dealerCodes, StringComparer.OrdinalIgnoreCase).ToList();
            if (sharedDealers.Count > 0)
                throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_MapSpecCodeAndDealerExisted",
                    $"Cặp Spec '{sharedSpecs[0]}' + Đại lý '{sharedDealers[0]}' đã tồn tại trong thiết lập '{other.StMinInvNo}'.", 409);
        }
    }

    public async Task<StMinInvBalance> CreateAsync(StMinInvBalanceCreateReq req, string user)
    {
        if (req.TotalQty <= 0)
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_InvalidTotalQty", "Ngưỡng tồn kho tối thiểu (TotalQty) phải > 0.");

        var specs = (req.Specs ?? []).Where(s => !string.IsNullOrWhiteSpace(s.SpecCode))
            .GroupBy(s => s.SpecCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();
        if (specs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_SpecTblBlank", "Danh sách Spec xe không được rỗng.");

        var flagAllDealer = req.FlagAllDealer?.Trim() == "1" ? "1" : "0";
        var dealers = (req.Dealers ?? []).Where(d => !string.IsNullOrWhiteSpace(d.DealerCode))
            .GroupBy(d => d.DealerCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();
        if (flagAllDealer == "1" && dealers.Count == 0)
            dealers.Add(new StMinInvBalanceDealerInput { DealerCode = "ALL", MD_DealerName = "Tất cả đại lý" });
        if (dealers.Count == 0)
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_DealerTblBlank", "Danh sách Đại lý áp dụng không được rỗng.");

        var stNo = string.IsNullOrWhiteSpace(req.StMinInvNo) ? await GetSeqAsync() : req.StMinInvNo.Trim();
        if (await db.StMinInvBalances.AsNoTracking().AnyAsync(x => x.StMinInvNo == stNo))
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_MapSpecCodeAndDealerExisted", $"Mã thiết lập '{stNo}' đã tồn tại.", 409);

        await EnsureNoOverlapAsync(null, flagAllDealer, specs.Select(s => s.SpecCode.Trim()).ToList(), dealers.Select(d => d.DealerCode.Trim()).ToList());

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new StMinInvBalance
            {
                StMinInvNo = stNo,
                TotalQty = req.TotalQty,
                FlagAllDealer = flagAllDealer,
                CreateDTime = now,
                CreateBy = user,
                Remark = req.Remark?.Trim(),
                FlagActive = "1",
                LogLUDateTime = now,
                LogLUBy = user,
                Specs = specs.Select(s => new StMinInvBalanceSpec
                {
                    StMinInvNo = stNo,
                    SpecCode = s.SpecCode.Trim(),
                    MCS_SpecDescription = s.MCS_SpecDescription?.Trim(),
                    MCS_ModelCode = s.MCS_ModelCode?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList(),
                Dealers = dealers.Select(d => new StMinInvBalanceDealer
                {
                    StMinInvNo = stNo,
                    DealerCode = d.DealerCode.Trim(),
                    MD_DealerName = d.MD_DealerName?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList()
            };
            db.StMinInvBalances.Add(entity);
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

    public async Task<StMinInvBalance> UpdateAsync(string stMinInvNo, StMinInvBalanceUpdateReq req, string user)
    {
        var code = (stMinInvNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Update_StMinInvNoIsEmpty", "Mã thiết lập StMinInvNo không được rỗng.");

        var entity = await db.StMinInvBalances
            .Include(x => x.Specs)
            .Include(x => x.Dealers)
            .FirstOrDefaultAsync(x => x.StMinInvNo == code && x.FlagActive == "1");
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_CheckDB_NotFound", $"Không tìm thấy thiết lập hoạt động '{code}'.", 404);

        var nextFlagAll = req.FlagAllDealer != null ? (req.FlagAllDealer.Trim() == "1" ? "1" : "0") : entity.FlagAllDealer;
        List<StMinInvBalanceDealerInput>? nextDealers = null;
        if (req.Dealers != null)
        {
            nextDealers = req.Dealers.Where(d => !string.IsNullOrWhiteSpace(d.DealerCode))
                .GroupBy(d => d.DealerCode.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();
            if (nextFlagAll == "1" && nextDealers.Count == 0)
                nextDealers.Add(new StMinInvBalanceDealerInput { DealerCode = "ALL", MD_DealerName = "Tất cả đại lý" });
            if (nextDealers.Count == 0)
                throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Create_DealerTblBlank", "Danh sách Đại lý áp dụng không được rỗng.");
        }

        var checkDealers = nextDealers != null
            ? nextDealers.Select(d => d.DealerCode.Trim()).ToList()
            : entity.Dealers.Select(d => d.DealerCode).ToList();

        await EnsureNoOverlapAsync(entity.Id, nextFlagAll, entity.Specs.Select(s => s.SpecCode).ToList(), checkDealers);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            entity.FlagAllDealer = nextFlagAll;
            if (req.Remark != null) entity.Remark = req.Remark.Trim();
            if (nextDealers != null)
            {
                db.StMinInvBalanceDealers.RemoveRange(entity.Dealers);
                entity.Dealers = nextDealers.Select(d => new StMinInvBalanceDealer
                {
                    StMinInvBalanceId = entity.Id,
                    StMinInvNo = entity.StMinInvNo,
                    DealerCode = d.DealerCode.Trim(),
                    MD_DealerName = d.MD_DealerName?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList();
            }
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

    public async Task DeleteAsync(string stMinInvNo, string user)
    {
        var code = (stMinInvNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_Delete_StMinInvNoIsEmpty", "Mã thiết lập StMinInvNo không được rỗng.");

        var entity = await db.StMinInvBalances.FirstOrDefaultAsync(x => x.StMinInvNo == code && x.FlagActive == "1");
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.St_MinInvBalance_CheckDB_NotFound", $"Không tìm thấy thiết lập hoạt động '{code}'.", 404);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            entity.FlagActive = "0";
            entity.InactiveDTime = now;
            entity.InactiveBy = user;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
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

    public async Task<byte[]> ExportExcelAsync(StMinInvBalanceSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("St_MinInvBalance");
        string[] headers = ["STT", "StMinInvNo", "TotalQty", "FlagAllDealer", "FlagActive", "Specs", "Dealers", "Remark"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.StMinInvNo;
            ws.Cells[r, 3].Value = x.TotalQty;
            ws.Cells[r, 4].Value = x.FlagAllDealer;
            ws.Cells[r, 5].Value = x.FlagActive;
            ws.Cells[r, 6].Value = string.Join(", ", x.Specs.Select(s => s.SpecCode));
            ws.Cells[r, 7].Value = x.FlagAllDealer == "1" ? "ALL" : string.Join(", ", x.Dealers.Select(d => d.DealerCode));
            ws.Cells[r, 8].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
