using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class RecHTVConfirmTVBHAwardMinutesSearchFilter
{
    public string? KeyWord { get; set; }
    public string? HTVConfirmTVBHAwardMinutesNo { get; set; }
    public string? DealerCode { get; set; }
    public string? RefNo { get; set; }
    public string? Status { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RecHTVConfirmTVBHDtlInput
{
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string RefNo { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string? Remark { get; set; }
}

public class RecHTVConfirmTVBHCreateReq
{
    public string? HTVConfirmTVBHAwardMinutesNo { get; set; }
    public List<RecHTVConfirmTVBHDtlInput> Details { get; set; } = [];
}

public class RecHTVConfirmTVBHUpdateReq
{
    public string? FileName { get; set; }
    public List<RecHTVConfirmTVBHDtlInput>? Details { get; set; }
}

public interface IRecHTVConfirmTVBHAwardMinutesService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<RecHTVConfirmTVBHAwardMinutes>> SearchHQAsync(RecHTVConfirmTVBHAwardMinutesSearchFilter filter);
    Task<RecHTVConfirmTVBHAwardMinutes?> GetByIdAsync(int id);
    Task<RecHTVConfirmTVBHAwardMinutes?> GetByNoAsync(string no);
    Task<RecHTVConfirmTVBHAwardMinutes> CreateHQAsync(RecHTVConfirmTVBHCreateReq req, string user);
    Task<RecHTVConfirmTVBHAwardMinutes> UpdateHQAsync(string no, RecHTVConfirmTVBHUpdateReq req, string user);
    Task<RecHTVConfirmTVBHAwardMinutes> Approve1HQAsync(string no, string user);
    Task<RecHTVConfirmTVBHAwardMinutes> Approve2HQAsync(string no, string user);
    Task<RecHTVConfirmTVBHAwardMinutes> HTVESignHQAsync(string no, string fileName, string user);
    Task<RecHTVConfirmTVBHAwardMinutes> RejectHQAsync(string no, string user);
    Task<RecHTVConfirmTVBHAwardMinutes> CancelHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(RecHTVConfirmTVBHAwardMinutesSearchFilter filter);
}

public class RecHTVConfirmTVBHAwardMinutesService(AppDbContext db) : IRecHTVConfirmTVBHAwardMinutesService
{
    static RecHTVConfirmTVBHAwardMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"HTVTV{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.RecHTVConfirmTVBHAwardMinutess.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.HTVConfirmTVBHAwardMinutesNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<RecHTVConfirmTVBHAwardMinutes>> SearchHQAsync(RecHTVConfirmTVBHAwardMinutesSearchFilter f)
    {
        var q = db.RecHTVConfirmTVBHAwardMinutess.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.HTVConfirmTVBHAwardMinutesNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.DealerCode, pat, "\\") || EF.Functions.Like(d.RefNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.HTVConfirmTVBHAwardMinutesNo)) { var no = f.HTVConfirmTVBHAwardMinutesNo.Trim(); q = q.Where(x => x.HTVConfirmTVBHAwardMinutesNo == no); }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) { var dc = f.DealerCode.Trim(); q = q.Where(x => x.Details.Any(d => d.DealerCode == dc)); }
        if (!string.IsNullOrWhiteSpace(f.RefNo)) { var rf = f.RefNo.Trim(); q = q.Where(x => x.Details.Any(d => d.RefNo == rf)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.HTVConfirmTVBHAwardMinutesStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<RecHTVConfirmTVBHAwardMinutes>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<RecHTVConfirmTVBHAwardMinutes?> GetByIdAsync(int id)
        => await db.RecHTVConfirmTVBHAwardMinutess.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<RecHTVConfirmTVBHAwardMinutes?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.RecHTVConfirmTVBHAwardMinutess.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.HTVConfirmTVBHAwardMinutesNo == k);
    }

    public async Task<RecHTVConfirmTVBHAwardMinutes> CreateHQAsync(RecHTVConfirmTVBHCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.HTVConfirmTVBHAwardMinutesNo) ? await GetSeqAsync() : req.HTVConfirmTVBHAwardMinutesNo.Trim();
        if (await db.RecHTVConfirmTVBHAwardMinutess.AsNoTracking().AnyAsync(x => x.HTVConfirmTVBHAwardMinutesNo == no))
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_CheckDB_HTVConfirmTVBHAwardMinutesNoExist", $"Số biên bản '{no}' đã tồn tại.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.RefNo) && !string.IsNullOrWhiteSpace(d.DealerCode)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_Create_Rec_HTVConfirmTVBHAwardMinutesDetailTblInvalid", "Chi tiết biên bản HTV xác nhận TVBH không được rỗng.");
        if (inputs.Any(d => d.TotalAmount < 0))
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_Update_Detail_TotalAmountLessThanZero", "Tổng tiền hỗ trợ TVBH không được âm.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var e = new RecHTVConfirmTVBHAwardMinutes
            {
                HTVConfirmTVBHAwardMinutesNo = no,
                HTVConfirmTVBHAwardMinutesStatus = HTVConfirmTVBHAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = inputs.Select(d => new RecHTVConfirmTVBHAwardMinutesDetail
                {
                    HTVConfirmTVBHAwardMinutesNo = no,
                    DealerCode = d.DealerCode.Trim(),
                    DealerName = d.DealerName?.Trim(),
                    RefNo = d.RefNo.Trim(),
                    TotalAmount = d.TotalAmount,
                    Remark = d.Remark?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList()
            };
            db.RecHTVConfirmTVBHAwardMinutess.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RecHTVConfirmTVBHAwardMinutes> UpdateHQAsync(string no, RecHTVConfirmTVBHUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.RecHTVConfirmTVBHAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.HTVConfirmTVBHAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_CheckDB_HTVConfirmTVBHAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (e.HTVConfirmTVBHAwardMinutesStatus != HTVConfirmTVBHAwardMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_CheckDB_StatusNotMatched", $"Chỉ được sửa biên bản ở trạng thái P (hiện tại: {e.HTVConfirmTVBHAwardMinutesStatus}).");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.FileName != null) e.FileName = req.FileName.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                if (req.Details.Any(d => d.TotalAmount < 0))
                    throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_Update_Detail_TotalAmountLessThanZero", "Tổng tiền hỗ trợ TVBH không được âm.");
                db.RecHTVConfirmTVBHAwardMinutesDetails.RemoveRange(e.Details);
                e.Details = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.RefNo) && !string.IsNullOrWhiteSpace(d.DealerCode)).Select(d => new RecHTVConfirmTVBHAwardMinutesDetail
                {
                    RecHTVConfirmTVBHAwardMinutesId = e.Id,
                    HTVConfirmTVBHAwardMinutesNo = e.HTVConfirmTVBHAwardMinutesNo,
                    DealerCode = d.DealerCode.Trim(),
                    DealerName = d.DealerName?.Trim(),
                    RefNo = d.RefNo.Trim(),
                    TotalAmount = d.TotalAmount,
                    Remark = d.Remark?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList();
            }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public Task<RecHTVConfirmTVBHAwardMinutes> Approve1HQAsync(string no, string user)
        => TransitionAsync(no, [HTVConfirmTVBHAwardMinutesConst.Status.Pending], HTVConfirmTVBHAwardMinutesConst.Status.Approved1, user);

    public Task<RecHTVConfirmTVBHAwardMinutes> Approve2HQAsync(string no, string user)
        => TransitionAsync(no, [HTVConfirmTVBHAwardMinutesConst.Status.Approved1], HTVConfirmTVBHAwardMinutesConst.Status.Approved2, user);

    public Task<RecHTVConfirmTVBHAwardMinutes> HTVESignHQAsync(string no, string fileName, string user)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_HTVESign_HQ", "Tên file ký điện tử không được rỗng.");
        return TransitionAsync(no, [HTVConfirmTVBHAwardMinutesConst.Status.Approved2], HTVConfirmTVBHAwardMinutesConst.Status.Finished, user, fileName.Trim());
    }

    public Task<RecHTVConfirmTVBHAwardMinutes> RejectHQAsync(string no, string user)
        => TransitionAsync(no, [HTVConfirmTVBHAwardMinutesConst.Status.Pending, HTVConfirmTVBHAwardMinutesConst.Status.Approved1], HTVConfirmTVBHAwardMinutesConst.Status.Rejected, user);

    public Task<RecHTVConfirmTVBHAwardMinutes> CancelHQAsync(string no, string user)
        => TransitionAsync(no, [HTVConfirmTVBHAwardMinutesConst.Status.Pending], HTVConfirmTVBHAwardMinutesConst.Status.Cancel, user);

    private async Task<RecHTVConfirmTVBHAwardMinutes> TransitionAsync(string no, string[] allowedFrom, string targetStatus, string user, string? fileName = null)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_Reject_Input_HTVConfirmTVBHAwardMinutesNoIsEmpty", "Số biên bản không được rỗng.");
        var e = await db.RecHTVConfirmTVBHAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.HTVConfirmTVBHAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_CheckDB_HTVConfirmTVBHAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (!allowedFrom.Contains(e.HTVConfirmTVBHAwardMinutesStatus))
            throw new CarDomainException("ErridNDMSSales.Rec_HTVConfirmTVBHAwardMinutes_CheckDB_StatusNotMatched", $"Không thể chuyển trạng thái từ '{e.HTVConfirmTVBHAwardMinutesStatus}' sang '{targetStatus}'.", targetStatus == HTVConfirmTVBHAwardMinutesConst.Status.Rejected ? 409 : 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVConfirmTVBHAwardMinutesStatus = targetStatus;
            if (targetStatus == HTVConfirmTVBHAwardMinutesConst.Status.Approved1) { e.App1DTime = now; e.App1By = user; }
            else if (targetStatus == HTVConfirmTVBHAwardMinutesConst.Status.Approved2) { e.App2DTime = now; e.App2By = user; }
            else if (targetStatus == HTVConfirmTVBHAwardMinutesConst.Status.Finished) { e.FinishDTime = now; e.FinishBy = user; e.FileName = fileName; e.FilePath = $"/esign/{fileName}"; }
            else if (targetStatus == HTVConfirmTVBHAwardMinutesConst.Status.Rejected) { e.RejectDTime = now; e.RejectBy = user; }
            else if (targetStatus == HTVConfirmTVBHAwardMinutesConst.Status.Cancel) { e.CancelDTime = now; e.CancelBy = user; }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportHQAsync(RecHTVConfirmTVBHAwardMinutesSearchFilter filter)
    {
        var list = (await SearchHQAsync(new RecHTVConfirmTVBHAwardMinutesSearchFilter
        {
            KeyWord = filter.KeyWord, HTVConfirmTVBHAwardMinutesNo = filter.HTVConfirmTVBHAwardMinutesNo,
            DealerCode = filter.DealerCode, RefNo = filter.RefNo, Status = filter.Status,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Rec_HTVConfirmTVBHAwardMinutes");
        string[] hdr = ["STT", "HTVConfirmTVBHAwardMinutesNo", "Status", "CreateDTime", "CreateBy", "TotalAmount"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.HTVConfirmTVBHAwardMinutesNo;
            ws.Cells[r, 3].Value = x.HTVConfirmTVBHAwardMinutesStatus;
            ws.Cells[r, 4].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 5].Value = x.CreateBy;
            ws.Cells[r, 6].Value = x.Details.Sum(d => d.TotalAmount);
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
