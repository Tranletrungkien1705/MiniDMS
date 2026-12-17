using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_CA — port 1:1 DlrCAController.Search.</summary>
public class DlrCASearchFilter
{
    public string? KeyWord { get; set; } // LIKE trên CAIssuer hoặc DealerCode
    public string? FlagActive { get; set; } // IN (comma-separated)
    public string? DealerCode { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrCACreateReq
{
    public string AutoId { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string CAIssuer { get; set; } = "";
    public string CASubject { get; set; } = "";
    public string? FlagActive { get; set; } = CarVinConst.Flag.Active;
}

/// <summary>DTO cập nhật từng phần Dlr_CA (nullable chống wipe khi partial PUT).</summary>
public class DlrCAUpdateReq
{
    public string? DealerCode { get; set; }
    public string? CAIssuer { get; set; }
    public string? CASubject { get; set; }
    public string? FlagActive { get; set; }
}

public class DlrCACheckESignReq
{
    public string DealerCode { get; set; } = "";
    public string CAIssuer { get; set; } = "";
    public string CASubject { get; set; } = "";
}

public interface IDlrCAService
{
    Task<PagedResult<DlrCA>> SearchAsync(DlrCASearchFilter filter);
    Task<List<DlrCA>> GetAllActiveAsync();
    Task<DlrCA?> GetByIdAsync(int id);
    Task<DlrCA?> GetByAutoIdAsync(string autoId);
    Task<DlrCA> CheckESignAsync(DlrCACheckESignReq req);
    Task<DlrCA> CreateAsync(DlrCACreateReq req, string user);
    Task<DlrCA> UpdateAsync(string autoId, DlrCAUpdateReq req, string user);
    Task DeleteAsync(string autoId);
    Task<int> DeleteMultipleAsync(IEnumerable<string> autoIds);
    Task<byte[]> ExportExcelAsync(DlrCASearchFilter filter);
}

public class DlrCAService(AppDbContext db) : IDlrCAService
{
    static DlrCAService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<DlrCA>> SearchAsync(DlrCASearchFilter f)
    {
        var q = db.DlrCAs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var flags = f.FlagActive.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (flags.Length > 0) q = q.Where(x => flags.Contains(x.FlagActive));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CAIssuer, pat) || EF.Functions.Like(x.DealerCode, pat));
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<DlrCA>(items, total, pageIndex, pageSize);
    }

    public Task<List<DlrCA>> GetAllActiveAsync()
        => db.DlrCAs.AsNoTracking()
            .Where(x => x.FlagActive == CarVinConst.Flag.Active)
            .OrderBy(x => x.DealerCode).ThenBy(x => x.AutoId)
            .ToListAsync();

    public Task<DlrCA?> GetByIdAsync(int id)
        => db.DlrCAs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlrCA?> GetByAutoIdAsync(string autoId)
    {
        var key = autoId.Trim();
        return db.DlrCAs.AsNoTracking().FirstOrDefaultAsync(x => x.AutoId == key);
    }

    public async Task<DlrCA> CheckESignAsync(DlrCACheckESignReq req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.CheckESign_DealerCodeInvalid", "Mã đại lý kiểm tra chữ ký số không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.CAIssuer))
            throw new CarDomainException("ErridNDMSSales.CheckESign_IssuerInvalid", "Đơn vị phát hành chứng thư (CAIssuer) không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.CASubject))
            throw new CarDomainException("ErridNDMSSales.CheckESign_SubjectInvalid", "Chủ thể chứng thư (CASubject) không hợp lệ.");

        var ca = await db.DlrCAs.AsNoTracking().FirstOrDefaultAsync(x =>
            x.DealerCode == req.DealerCode.Trim()
            && x.CAIssuer == req.CAIssuer.Trim()
            && x.CASubject == req.CASubject.Trim());

        if (ca == null)
            throw new CarDomainException("ErridNDMSSales.CheckESign_CAInvalid", $"Không tìm thấy chứng thư số hợp lệ cho đại lý '{req.DealerCode}'.", 404);
        if (ca.FlagActive != CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_CheckDB_FlagActiveNotMatched", $"Chứng thư số '{ca.AutoId}' đang ngưng hoạt động.", 409);

        return ca;
    }

    public async Task<DlrCA> CreateAsync(DlrCACreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Create_InvalidInput", "Dữ liệu đầu vào Dlr_CA không hợp lệ.");

        var autoId = (req.AutoId ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();
        var issuer = (req.CAIssuer ?? "").Trim();
        var subject = (req.CASubject ?? "").Trim();

        if (string.IsNullOrWhiteSpace(autoId))
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Create_InvalidAutoId", "Mã chứng thư số (AutoId) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Create_InvalidDealerCode", "Mã đại lý (DealerCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(subject))
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Create_InvalidCASubject", "Đơn vị phát hành (CAIssuer) và chủ thể (CASubject) không được rỗng.");

        if (await db.DlrCAs.AnyAsync(x => x.AutoId == autoId))
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_CheckDB_AutoIdExist", $"Mã chứng thư '{autoId}' đã tồn tại.", 409);

        var entity = new DlrCA
        {
            AutoId = autoId,
            DealerCode = dealerCode,
            CAIssuer = issuer,
            CASubject = subject,
            FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };

        db.DlrCAs.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<DlrCA> UpdateAsync(string autoId, DlrCAUpdateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(autoId))
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Update_InvalidInput", "Dữ liệu cập nhật Dlr_CA không hợp lệ.");

        var key = autoId.Trim();
        var entity = await db.DlrCAs.FirstOrDefaultAsync(x => x.AutoId == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_CheckDB_AutoIdNotFound", $"Không tìm thấy chứng thư số '{key}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DealerCode != null)
            {
                if (string.IsNullOrWhiteSpace(req.DealerCode))
                    throw new CarDomainException("ErridNDMSSales.Dlr_CA_Update_InvalidInput", "DealerCode không được rỗng.");
                entity.DealerCode = req.DealerCode.Trim();
            }
            if (req.CAIssuer != null)
            {
                if (string.IsNullOrWhiteSpace(req.CAIssuer))
                    throw new CarDomainException("ErridNDMSSales.Dlr_CA_Update_InvalidInput", "CAIssuer không được rỗng.");
                entity.CAIssuer = req.CAIssuer.Trim();
            }
            if (req.CASubject != null)
            {
                if (string.IsNullOrWhiteSpace(req.CASubject))
                    throw new CarDomainException("ErridNDMSSales.Dlr_CA_Update_InvalidCASubject", "CASubject không được rỗng.");
                entity.CASubject = req.CASubject.Trim();
            }
            if (req.FlagActive != null)
                entity.FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;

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

    public async Task DeleteAsync(string autoId)
    {
        if (string.IsNullOrWhiteSpace(autoId))
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Delete_InvalidInput", "Mã chứng thư số (AutoId) không được rỗng.");

        var key = autoId.Trim();
        var entity = await db.DlrCAs.FirstOrDefaultAsync(x => x.AutoId == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_CheckDB_AutoIdNotFound", $"Không tìm thấy chứng thư số '{key}'.", 404);

        db.DlrCAs.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<int> DeleteMultipleAsync(IEnumerable<string> autoIds)
    {
        var keys = (autoIds ?? []).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList();
        if (keys.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_Delete_InvalidInput", "Danh sách AutoId cần xóa không được rỗng.");

        var list = await db.DlrCAs.Where(x => keys.Contains(x.AutoId)).ToListAsync();
        if (list.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Dlr_CA_CheckDB_AutoIdNotFound", "Không tìm thấy chứng thư số nào khớp danh sách.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.DlrCAs.RemoveRange(list);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return list.Count;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(DlrCASearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Dlr_CA");
        var headers = new[] { "AutoId", "Mã đại lý", "Đơn vị phát hành (CAIssuer)", "Chủ thể (CASubject)", "Hoạt động", "Cập nhật" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            ws.Cells[row, 1].Value = item.AutoId;
            ws.Cells[row, 2].Value = item.DealerCode;
            ws.Cells[row, 3].Value = item.CAIssuer;
            ws.Cells[row, 4].Value = item.CASubject;
            ws.Cells[row, 5].Value = item.FlagActive;
            ws.Cells[row, 6].Value = item.LogLUDateTime.ToString("yyyy-MM-dd HH:mm");
            row++;
        }
        return pkg.GetAsByteArray();
    }
}
