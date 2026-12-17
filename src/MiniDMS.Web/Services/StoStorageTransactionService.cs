using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Sto_StorageTransaction — port 1:1 StoStorageTransactionController.SearchHQ.</summary>
public class StoStorageTransactionSearchFilter
{
    public string? KeyWord { get; set; } // LIKE VIN / RefNo / RefNoTo / StorageCode
    public string? VIN { get; set; } // ==
    public string? RefNo { get; set; } // ==
    public string? RefType { get; set; } // ==
    public string? StorageCode { get; set; } // ==
    public string? StorageCodeTo { get; set; } // ==
    public string? RefNoTo { get; set; } // ==
    public DateTime? CreatedDTimeFrom { get; set; }
    public DateTime? CreatedDTimeTo { get; set; }
    public DateTime? DTimeFromFrom { get; set; }
    public DateTime? DTimeFromTo { get; set; }
    public DateTime? DTimeToFrom { get; set; }
    public DateTime? DTimeToTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoStorageTransactionCreateReq
{
    public string VIN { get; set; } = "";
    public string RefNo { get; set; } = "";
    public string RefType { get; set; } = StoStorageTransactionConst.RefTypeConst.In;
    public string StorageCode { get; set; } = "";
    public string? StorageCodeTo { get; set; }
    public DateTime? DTimeFrom { get; set; }
    public DateTime? DTimeTo { get; set; }
    public string? RefNoTo { get; set; }
    public string? Remark { get; set; }
}

public class StoStorageTransactionUpdateOutReq
{
    public string StorageCodeTo { get; set; } = "";
    public string RefNoTo { get; set; } = "";
    public DateTime? DTimeTo { get; set; }
    public string? Remark { get; set; }
}

public interface IStoStorageTransactionService
{
    Task<PagedResult<StoStorageTransaction>> SearchHQAsync(StoStorageTransactionSearchFilter filter);
    Task<StoStorageTransaction?> GetByIdAsync(int id);
    Task<StoStorageTransaction> CreateAsync(StoStorageTransactionCreateReq req, string user);
    Task<StoStorageTransaction> UpdateOutAsync(string vin, string refNo, StoStorageTransactionUpdateOutReq req, string user);
    Task<byte[]> ExportHQAsync(StoStorageTransactionSearchFilter filter);
}

public class StoStorageTransactionService(AppDbContext db) : IStoStorageTransactionService
{
    static StoStorageTransactionService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<StoStorageTransaction>> SearchHQAsync(StoStorageTransactionSearchFilter f)
    {
        var q = db.StoStorageTransactions.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.VIN, pat, "\\")
                || EF.Functions.Like(x.RefNo, pat, "\\")
                || EF.Functions.Like(x.StorageCode, pat, "\\")
                || (x.RefNoTo != null && EF.Functions.Like(x.RefNoTo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.VIN == v); }
        if (!string.IsNullOrWhiteSpace(f.RefNo)) { var r = f.RefNo.Trim(); q = q.Where(x => x.RefNo == r); }
        if (!string.IsNullOrWhiteSpace(f.RefType)) { var rt = f.RefType.Trim(); q = q.Where(x => x.RefType == rt); }
        if (!string.IsNullOrWhiteSpace(f.StorageCode)) { var sc = f.StorageCode.Trim(); q = q.Where(x => x.StorageCode == sc); }
        if (!string.IsNullOrWhiteSpace(f.StorageCodeTo)) { var sct = f.StorageCodeTo.Trim(); q = q.Where(x => x.StorageCodeTo == sct); }
        if (!string.IsNullOrWhiteSpace(f.RefNoTo)) { var rnt = f.RefNoTo.Trim(); q = q.Where(x => x.RefNoTo == rnt); }
        if (f.CreatedDTimeFrom.HasValue) { var df = f.CreatedDTimeFrom.Value.Date; q = q.Where(x => x.CreatedDTime >= df); }
        if (f.CreatedDTimeTo.HasValue) { var dt = f.CreatedDTimeTo.Value.Date.AddDays(1); q = q.Where(x => x.CreatedDTime < dt); }
        if (f.DTimeFromFrom.HasValue) { var df = f.DTimeFromFrom.Value.Date; q = q.Where(x => x.DTimeFrom >= df); }
        if (f.DTimeFromTo.HasValue) { var dt = f.DTimeFromTo.Value.Date.AddDays(1); q = q.Where(x => x.DTimeFrom < dt); }
        if (f.DTimeToFrom.HasValue) { var df = f.DTimeToFrom.Value.Date; q = q.Where(x => x.DTimeTo != null && x.DTimeTo >= df); }
        if (f.DTimeToTo.HasValue) { var dt = f.DTimeToTo.Value.Date.AddDays(1); q = q.Where(x => x.DTimeTo != null && x.DTimeTo < dt); }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreatedDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<StoStorageTransaction>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<StoStorageTransaction?> GetByIdAsync(int id)
        => await db.StoStorageTransactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<StoStorageTransaction> CreateAsync(StoStorageTransactionCreateReq req, string user)
    {
        var vin = (req.VIN ?? "").Trim();
        var refNo = (req.RefNo ?? "").Trim();
        var refType = (req.RefType ?? "").Trim();
        var storageCode = (req.StorageCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_AddX_VINIsEmpty", "Số khung VIN không được rỗng.");
        if (string.IsNullOrWhiteSpace(refNo))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_AddX_RefNoIsEmpty", "Mã nghiệp vụ tạo (RefNo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(refType))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_AddX_RefTypeIsEmpty", "Loại nghiệp vụ (RefType) không được rỗng.");
        if (string.IsNullOrWhiteSpace(storageCode))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_AddX_StorageCodeIsEmpty", "Mã kho nhập (StorageCode) không được rỗng.");
        if (!req.DTimeFrom.HasValue)
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_AddX_DTimeFromIsEmpty", "Ngày nhập kho (DTimeFrom) không được rỗng.");

        if (await db.StoStorageTransactions.AsNoTracking().AnyAsync(x => x.VIN == vin && x.RefNo == refNo))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_AddX_DuplicateVIN", $"Giao dịch kho cho VIN '{vin}' với chứng từ '{refNo}' đã tồn tại.", 409);

        var dtimeFrom = req.DTimeFrom.Value;
        var dayStart = dtimeFrom.Date;
        var dayEnd = dayStart.AddDays(1);
        // Rule Storage.cs:22656: nếu VIN có giao dịch xuất kho trước đó cùng ngày vào đúng StorageCode này -> FlagInDay = "1"
        var hasSameDayTransfer = await db.StoStorageTransactions.AsNoTracking()
            .AnyAsync(t => t.VIN == vin
                && t.StorageCodeTo == storageCode
                && t.DTimeTo != null
                && t.DTimeTo >= dayStart && t.DTimeTo < dayEnd);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new StoStorageTransaction
            {
                VIN = vin,
                RefNo = refNo,
                RefType = refType,
                StorageCode = storageCode,
                StorageCodeTo = req.StorageCodeTo?.Trim(),
                DTimeFrom = dtimeFrom,
                DTimeTo = req.DTimeTo,
                RefNoTo = req.RefNoTo?.Trim(),
                CreatedDTime = now,
                CreatedBy = user,
                Remark = req.Remark?.Trim(),
                FlagInDay = hasSameDayTransfer ? "1" : "0",
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.StoStorageTransactions.Add(entity);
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

    public async Task<StoStorageTransaction> UpdateOutAsync(string vin, string refNo, StoStorageTransactionUpdateOutReq req, string user)
    {
        var v = (vin ?? "").Trim();
        var r = (refNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(v))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_UpdateX_VINIsEmpty", "Số khung VIN không được rỗng.");
        if (string.IsNullOrWhiteSpace(r))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_UpdateX_RefNoIsEmpty", "Mã nghiệp vụ tạo (RefNo) không được rỗng.");
        if (!req.DTimeTo.HasValue)
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_UpdateX_DTimeToIsEmpty", "Ngày xuất kho (DTimeTo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(req.StorageCodeTo))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_UpdateX_StorageCodeToIsEmpty", "Mã kho xuất (StorageCodeTo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(req.RefNoTo))
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_UpdateX_RefNoToIsEmpty", "Mã nghiệp vụ xuất (RefNoTo) không được rỗng.");

        var entity = await db.StoStorageTransactions.FirstOrDefaultAsync(x => x.VIN == v && x.RefNo == r);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Sto_StorageTransaction_UpdateX_StorageCodeNotMatch", $"Không tìm thấy giao dịch kho '{v}' / '{r}'.", 404);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            entity.StorageCodeTo = req.StorageCodeTo.Trim();
            entity.RefNoTo = req.RefNoTo.Trim();
            entity.DTimeTo = req.DTimeTo.Value;
            if (req.Remark != null) entity.Remark = req.Remark.Trim();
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

    public async Task<byte[]> ExportHQAsync(StoStorageTransactionSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchHQAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_StorageTransaction");
        string[] headers = ["STT", "VIN", "RefNo", "RefType", "StorageCode", "StorageCodeTo", "DTimeFrom", "DTimeTo", "RefNoTo", "FlagInDay", "CreatedBy", "Remark"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.VIN;
            ws.Cells[r, 3].Value = x.RefNo;
            ws.Cells[r, 4].Value = x.RefType;
            ws.Cells[r, 5].Value = x.StorageCode;
            ws.Cells[r, 6].Value = x.StorageCodeTo;
            ws.Cells[r, 7].Value = x.DTimeFrom.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 8].Value = x.DTimeTo?.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 9].Value = x.RefNoTo;
            ws.Cells[r, 10].Value = x.FlagInDay;
            ws.Cells[r, 11].Value = x.CreatedBy;
            ws.Cells[r, 12].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
