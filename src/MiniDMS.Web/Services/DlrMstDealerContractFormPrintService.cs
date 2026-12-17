using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_Mst_DealerContractFormPrint — port 1:1 DlrMstDealerContractFormPrintController.</summary>
public class DlrMstDealerContractFormPrintSearchFilter
{
    public string? KeyWord { get; set; } // LIKE TempPrint / TempPrintName / DealerCode
    public string? TempPrintType { get; set; } // ==
    public string? DealerCode { get; set; } // ==
    public string? FlagActive { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrMstDealerContractFormPrintSaveReq
{
    public string TempPrint { get; set; } = "";
    public string? DealerCode { get; set; }
    public string? TempPrintType { get; set; } = DlrMstDealerContractFormPrintConst.TempPrintTypeConst.DlrContract;
    public string? TempPrintName { get; set; }
    public string? TempPrintBody { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public interface IDlrMstDealerContractFormPrintService
{
    Task<PagedResult<DlrMstDealerContractFormPrint>> SearchAsync(DlrMstDealerContractFormPrintSearchFilter filter);
    Task<DlrMstDealerContractFormPrint?> GetByIdAsync(int id);
    Task<DlrMstDealerContractFormPrint?> GetByCodeAsync(string tempPrint);
    Task<DlrMstDealerContractFormPrint> SaveAsync(DlrMstDealerContractFormPrintSaveReq req, string user);
    Task DeleteAsync(string tempPrint, string user);
    Task<byte[]> ExportExcelAsync(DlrMstDealerContractFormPrintSearchFilter filter);
}

public class DlrMstDealerContractFormPrintService(AppDbContext db) : IDlrMstDealerContractFormPrintService
{
    static DlrMstDealerContractFormPrintService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<DlrMstDealerContractFormPrint>> SearchAsync(DlrMstDealerContractFormPrintSearchFilter f)
    {
        var q = db.DlrMstDealerContractFormPrints.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TempPrint, pat, "\\")
                || EF.Functions.Like(x.TempPrintName, pat, "\\")
                || (x.DealerCode != null && EF.Functions.Like(x.DealerCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.TempPrintType))
        {
            var tpt = f.TempPrintType.Trim();
            q = q.Where(x => x.TempPrintType == tpt);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TempPrint)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<DlrMstDealerContractFormPrint>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<DlrMstDealerContractFormPrint?> GetByIdAsync(int id)
        => await db.DlrMstDealerContractFormPrints.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<DlrMstDealerContractFormPrint?> GetByCodeAsync(string tempPrint)
    {
        var code = tempPrint.Trim();
        return await db.DlrMstDealerContractFormPrints.AsNoTracking().FirstOrDefaultAsync(x => x.TempPrint == code);
    }

    /// <summary>
    /// Lưu/Cập nhật mẫu in theo khóa TempPrint — port 1:1 Master.cs:42268 (Dlr_Mst_DealerContractFormPrint_Save).
    /// Giữ nguyên CreateDTimeUTC/CreateBy khi cập nhật; partial update chống mất dữ liệu.
    /// </summary>
    public async Task<DlrMstDealerContractFormPrint> SaveAsync(DlrMstDealerContractFormPrintSaveReq req, string user)
    {
        var code = (req.TempPrint ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.Dlr_Mst_DealerContractFormPrint_Save_InvalidTempPrint", "Mã mẫu in (TempPrint) không được rỗng.");

        var now = DateTime.UtcNow;
        var existing = await db.DlrMstDealerContractFormPrints.FirstOrDefaultAsync(x => x.TempPrint == code);

        if (existing == null && string.IsNullOrWhiteSpace(req.TempPrintName))
            throw new CarDomainException("ErridNDMSSales.Dlr_Mst_DealerContractFormPrint_Save_InvalidInput", "Tên mẫu in (TempPrintName) không được rỗng khi tạo mới.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (existing == null)
            {
                existing = new DlrMstDealerContractFormPrint
                {
                    TempPrint = code,
                    DealerCode = req.DealerCode?.Trim(),
                    TempPrintType = string.IsNullOrWhiteSpace(req.TempPrintType) ? DlrMstDealerContractFormPrintConst.TempPrintTypeConst.DlrContract : req.TempPrintType.Trim(),
                    TempPrintName = req.TempPrintName!.Trim(),
                    TempPrintBody = req.TempPrintBody,
                    CreateDTimeUTC = now,
                    CreateBy = user,
                    Remark = req.Remark?.Trim(),
                    FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = user
                };
                db.DlrMstDealerContractFormPrints.Add(existing);
            }
            else
            {
                if (req.DealerCode != null) existing.DealerCode = req.DealerCode.Trim();
                if (!string.IsNullOrWhiteSpace(req.TempPrintType)) existing.TempPrintType = req.TempPrintType.Trim();
                if (req.TempPrintName != null) existing.TempPrintName = req.TempPrintName.Trim();
                if (req.TempPrintBody != null) existing.TempPrintBody = req.TempPrintBody;
                if (req.Remark != null) existing.Remark = req.Remark.Trim();
                if (req.FlagActive != null) existing.FlagActive = req.FlagActive.Trim();
                existing.LogLUDTimeUTC = now;
                existing.LogLUBy = user;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return existing;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteAsync(string tempPrint, string user)
    {
        var code = (tempPrint ?? "").Trim();
        var entity = await db.DlrMstDealerContractFormPrints.FirstOrDefaultAsync(x => x.TempPrint == code);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_Mst_DealerContractFormPrint_CheckDB_TempPrintNotFound", $"Không tìm thấy mẫu in '{code}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.DlrMstDealerContractFormPrints.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(DlrMstDealerContractFormPrintSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DealerContractFormPrint");
        string[] headers = ["STT", "TempPrint", "DealerCode", "TempPrintType", "TempPrintName", "FlagActive", "Remark", "LogLUDTimeUTC", "LogLUBy"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.TempPrint;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.TempPrintType;
            ws.Cells[r, 5].Value = x.TempPrintName;
            ws.Cells[r, 6].Value = x.FlagActive;
            ws.Cells[r, 7].Value = x.Remark;
            ws.Cells[r, 8].Value = x.LogLUDTimeUTC.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 9].Value = x.LogLUBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
