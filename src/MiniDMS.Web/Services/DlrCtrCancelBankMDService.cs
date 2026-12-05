using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DMS40_DlrCtr_CancelBankMD — port 1:1 DlrCtrCancelBankMDController.Search.</summary>
public class DlrCtrCancelBankMDSearchFilter
{
    public string? CancelBankMDNo { get; set; }     // LIKE
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public string? DlrCtrNo { get; set; }           // LIKE
    public string? BankCodeMD { get; set; }         // =
    public string? CancelBankMDStatus { get; set; } // IN
    public string? DealerCode { get; set; }         // =
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrCtrCancelBankMDCreateReq
{
    public string? CancelBankMDNo { get; set; }
    public string DlrCtrNo { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? BankCodeMD { get; set; }
    public string? MBBankName { get; set; }
    public string? RemarkDlr { get; set; }
}

public interface IDlrCtrCancelBankMDService
{
    Task<PagedResult<Dms40DlrCtrCancelBankMD>> SearchAsync(DlrCtrCancelBankMDSearchFilter filter);
    Task<Dms40DlrCtrCancelBankMD?> GetByIdAsync(int id);
    Task<Dms40DlrCtrCancelBankMD?> GetByNoAsync(string cancelBankMDNo);
    Task<string> GetSeqAsync();
    Task<Dms40DlrCtrCancelBankMD> CreateDLAsync(DlrCtrCancelBankMDCreateReq req, string user);
    Task<Dms40DlrCtrCancelBankMD> ApproveHQAsync(string cancelBankMDNo, string? remarkBank, string user);
    Task<Dms40DlrCtrCancelBankMD> RejectHQAsync(string cancelBankMDNo, string? remarkBank, string user);
    Task DeleteDLAsync(string cancelBankMDNo, string user);
    Task<byte[]> ExportExcelAsync(DlrCtrCancelBankMDSearchFilter filter);
}

public class DlrCtrCancelBankMDService(AppDbContext db) : IDlrCtrCancelBankMDService
{
    static DlrCtrCancelBankMDService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<Dms40DlrCtrCancelBankMD>> SearchAsync(DlrCtrCancelBankMDSearchFilter f)
    {
        var q = db.Dms40DlrCtrCancelBankMDs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.CancelBankMDNo))
        {
            var pat = $"%{f.CancelBankMDNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CancelBankMDNo, pat));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DlrCtrNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeMD))
        {
            var k = f.BankCodeMD.Trim();
            q = q.Where(x => x.BankCodeMD == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CancelBankMDStatus))
        {
            var statuses = f.CancelBankMDStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.CancelBankMDStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).ToListAsync();
        return new PagedResult<Dms40DlrCtrCancelBankMD>(items, total, idx, size);
    }

    public Task<Dms40DlrCtrCancelBankMD?> GetByIdAsync(int id)
        => db.Dms40DlrCtrCancelBankMDs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<Dms40DlrCtrCancelBankMD?> GetByNoAsync(string cancelBankMDNo)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        return db.Dms40DlrCtrCancelBankMDs.AsNoTracking().FirstOrDefaultAsync(x => x.CancelBankMDNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}CBMD";
        var existing = await db.Dms40DlrCtrCancelBankMDs.AsNoTracking()
            .Where(x => x.CancelBankMDNo.StartsWith(prefix))
            .Select(x => x.CancelBankMDNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<Dms40DlrCtrCancelBankMD> CreateDLAsync(DlrCtrCancelBankMDCreateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.DlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CreateDL_Input_DlrCtrNoIsEmpty", "Số hợp đồng (DlrCtrNo) không được trống.");
        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CreateDL_InvalidInput", "Mã đại lý (DealerCode) không được trống.");

        var code = string.IsNullOrWhiteSpace(req.CancelBankMDNo) ? await GetSeqAsync() : req.CancelBankMDNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CreateDL_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không hợp lệ.");
        if (await db.Dms40DlrCtrCancelBankMDs.AnyAsync(x => x.CancelBankMDNo == code))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDExist", $"Yêu cầu hủy NHBL '{code}' đã tồn tại.", 409);

        var dlrCtrNo = req.DlrCtrNo.Trim();
        var hasOther = await db.Dms40DlrCtrCancelBankMDs.AnyAsync(x => x.DlrCtrNo == dlrCtrNo && x.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Rejected);
        if (hasOther)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistCancelBankMD_NotCancel", $"Hợp đồng '{dlrCtrNo}' đã có yêu cầu hủy NHBL chưa từ chối.", 409);

        var hasMinutes = await db.Dms40DlrCtrCancelMinutes.AnyAsync(x => x.DlrCtrNo == dlrCtrNo && x.CancelMinutesStatus != "C");
        if (hasMinutes)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistCancelMinutesNo_NotCancel", $"Hợp đồng '{dlrCtrNo}' đang có biên bản hủy chưa hủy.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var entity = new Dms40DlrCtrCancelBankMD
            {
                CancelBankMDNo = code,
                DlrCtrNo = dlrCtrNo,
                DealerCode = req.DealerCode.Trim(),
                BankCodeMD = req.BankCodeMD?.Trim(),
                MBBankName = req.MBBankName?.Trim(),
                RemarkDlr = req.RemarkDlr?.Trim(),
                CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Pending,
                CreateDTime = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.Dms40DlrCtrCancelBankMDs.Add(entity);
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

    public async Task<Dms40DlrCtrCancelBankMD> ApproveHQAsync(string cancelBankMDNo, string? remarkBank, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_ApproveHQ_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending && entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_StatusNotMatched", $"Trạng thái '{entity.CancelBankMDStatus}' không hợp lệ để duyệt hoàn thành.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Finished;
            if (!string.IsNullOrWhiteSpace(remarkBank)) entity.RemarkBank = remarkBank.Trim();
            entity.ApprovedDTime = now;
            entity.ApprovedBy = user;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;

            var ctr = await db.CtDealerContracts.FirstOrDefaultAsync(c => c.DlrCtrNo == entity.DlrCtrNo);
            if (ctr != null && ctr.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.Cancel)
            {
                ctr.DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Cancel;
                ctr.LogLUDateTime = now;
                ctr.LogLUBy = user;
            }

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

    public async Task<Dms40DlrCtrCancelBankMD> RejectHQAsync(string cancelBankMDNo, string? remarkBank, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_RejectHQ_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending && entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_StatusNotMatched", $"Trạng thái '{entity.CancelBankMDStatus}' không hợp lệ để từ chối.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Rejected;
            if (!string.IsNullOrWhiteSpace(remarkBank)) entity.RemarkBank = remarkBank.Trim();
            entity.RejectDTime = now;
            entity.RejectBy = user;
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

    public async Task DeleteDLAsync(string cancelBankMDNo, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_DeleteDL_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending && entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Rejected)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_InvalidCancelBankMDStatus", $"Chỉ yêu cầu trạng thái P/R mới được xóa (hiện tại: {entity.CancelBankMDStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.Dms40DlrCtrCancelBankMDs.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(DlrCtrCancelBankMDSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CancelBankMD");
        string[] headers = ["Mã hủy NHBL", "Số HĐĐL", "Đại lý", "NH BL", "Trạng thái", "Ngày tạo", "Ghi chú ĐL"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.CancelBankMDNo;
            ws.Cells[r, 2].Value = x.DlrCtrNo;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.BankCodeMD;
            ws.Cells[r, 5].Value = x.CancelBankMDStatus;
            ws.Cells[r, 6].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.RemarkDlr;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
