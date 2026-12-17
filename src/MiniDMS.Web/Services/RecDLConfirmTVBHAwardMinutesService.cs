using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class RecDLConfirmTVBHAwardMinutesSearchFilter
{
    public string? KeyWord { get; set; }
    public string? DLConfirmTVBHAwardMinutesNo { get; set; }
    public string? DealerCode { get; set; }
    public string? SMName { get; set; }
    public string? SMPhoneNo { get; set; }
    public string? IdentityCardNo { get; set; }
    public string? Status { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RecDLConfirmTVBHDtlInput
{
    public string VIN { get; set; } = "";
    public string? DealerCode { get; set; }
    public string? OficialDisNumber { get; set; }
    public string? SMCode { get; set; }
    public string? SMName { get; set; }
    public decimal SupportCosts { get; set; }
    public string? SMPhoneNo { get; set; }
    public string? IdentityCardNo { get; set; }
    public string? Remark { get; set; }
}

public class RecDLConfirmTVBHCreateReq
{
    public string? DLConfirmTVBHAwardMinutesNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public List<RecDLConfirmTVBHDtlInput> Details { get; set; } = [];
}

public class RecDLConfirmTVBHUpdateReq
{
    public string? DealerName { get; set; }
    public string? FileName { get; set; }
    public List<RecDLConfirmTVBHDtlInput>? Details { get; set; }
}

public interface IRecDLConfirmTVBHAwardMinutesService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<RecDLConfirmTVBHAwardMinutes>> SearchHQAsync(RecDLConfirmTVBHAwardMinutesSearchFilter filter);
    Task<RecDLConfirmTVBHAwardMinutes?> GetByIdAsync(int id);
    Task<RecDLConfirmTVBHAwardMinutes?> GetByNoAsync(string no);
    Task<RecDLConfirmTVBHAwardMinutes> CreateHQAsync(RecDLConfirmTVBHCreateReq req, string user);
    Task<RecDLConfirmTVBHAwardMinutes> UpdateHQAsync(string no, RecDLConfirmTVBHUpdateReq req, string user);
    Task<RecDLConfirmTVBHAwardMinutes> Approve1HQAsync(string no, string user);
    Task<RecDLConfirmTVBHAwardMinutes> Approve2HQAsync(string no, string user);
    Task<RecDLConfirmTVBHAwardMinutes> DLESignDLAsync(string no, string fileName, string user);
    Task<RecDLConfirmTVBHAwardMinutes> RejectHQAsync(string no, string user);
    Task<RecDLConfirmTVBHAwardMinutes> CancelHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(RecDLConfirmTVBHAwardMinutesSearchFilter filter);
}

public class RecDLConfirmTVBHAwardMinutesService(AppDbContext db) : IRecDLConfirmTVBHAwardMinutesService
{
    static RecDLConfirmTVBHAwardMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"DLTV{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.RecDLConfirmTVBHAwardMinutess.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.DLConfirmTVBHAwardMinutesNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<RecDLConfirmTVBHAwardMinutes>> SearchHQAsync(RecDLConfirmTVBHAwardMinutesSearchFilter f)
    {
        var q = db.RecDLConfirmTVBHAwardMinutess.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DLConfirmTVBHAwardMinutesNo, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DLConfirmTVBHAwardMinutesNo)) { var no = f.DLConfirmTVBHAwardMinutesNo.Trim(); q = q.Where(x => x.DLConfirmTVBHAwardMinutesNo == no); }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) { var dc = f.DealerCode.Trim(); q = q.Where(x => x.DealerCode == dc); }
        if (!string.IsNullOrWhiteSpace(f.SMName)) { var smPat = LikePat(f.SMName); q = q.Where(x => x.Details.Any(d => d.SMName != null && EF.Functions.Like(d.SMName, smPat, "\\"))); }
        if (!string.IsNullOrWhiteSpace(f.SMPhoneNo)) { var sp = f.SMPhoneNo.Trim(); q = q.Where(x => x.Details.Any(d => d.SMPhoneNo == sp)); }
        if (!string.IsNullOrWhiteSpace(f.IdentityCardNo)) { var idc = f.IdentityCardNo.Trim(); q = q.Where(x => x.Details.Any(d => d.IdentityCardNo == idc)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.DLConfirmTVBHAwardMinutesStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<RecDLConfirmTVBHAwardMinutes>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<RecDLConfirmTVBHAwardMinutes?> GetByIdAsync(int id)
        => await db.RecDLConfirmTVBHAwardMinutess.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<RecDLConfirmTVBHAwardMinutes?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.RecDLConfirmTVBHAwardMinutess.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.DLConfirmTVBHAwardMinutesNo == k);
    }

    public async Task<RecDLConfirmTVBHAwardMinutes> CreateHQAsync(RecDLConfirmTVBHCreateReq req, string user)
    {
        var dc = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_Create_DealerCodeIsEmpty", "Mã đại lý (DealerCode) không được rỗng.");
        var no = string.IsNullOrWhiteSpace(req.DLConfirmTVBHAwardMinutesNo) ? await GetSeqAsync() : req.DLConfirmTVBHAwardMinutesNo.Trim();
        if (await db.RecDLConfirmTVBHAwardMinutess.AsNoTracking().AnyAsync(x => x.DLConfirmTVBHAwardMinutesNo == no))
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_CheckDB_DLConfirmTVBHAwardMinutesNoExist", $"Số biên bản '{no}' đã tồn tại.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutesDetail_CheckDB_VINNotFound", "Chi tiết VIN không được rỗng.");
        foreach (var d in inputs)
        {
            if (string.IsNullOrWhiteSpace(d.OficialDisNumber))
                throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_Create_Detail_OficialDisNumberIsEmpty", "Số công văn (OficialDisNumber) không được rỗng.");
            if (d.SupportCosts < 0)
                throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_Create_Detail_SupportCostsLessThanZero", "Chi phí hỗ trợ TVBH không được âm.");
        }

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var e = new RecDLConfirmTVBHAwardMinutes
            {
                DLConfirmTVBHAwardMinutesNo = no,
                DealerCode = dc,
                DealerName = req.DealerName?.Trim(),
                DLConfirmTVBHAwardMinutesStatus = DLConfirmTVBHAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = inputs.Select(d => new RecDLConfirmTVBHAwardMinutesDetail
                {
                    DLConfirmTVBHAwardMinutesNo = no,
                    VIN = d.VIN.Trim(),
                    DealerCode = string.IsNullOrWhiteSpace(d.DealerCode) ? dc : d.DealerCode.Trim(),
                    OficialDisNumber = d.OficialDisNumber?.Trim(),
                    SMCode = d.SMCode?.Trim(),
                    SMName = d.SMName?.Trim(),
                    SupportCosts = d.SupportCosts,
                    SMPhoneNo = d.SMPhoneNo?.Trim(),
                    IdentityCardNo = d.IdentityCardNo?.Trim(),
                    Remark = d.Remark?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList()
            };
            db.RecDLConfirmTVBHAwardMinutess.Add(e);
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

    public async Task<RecDLConfirmTVBHAwardMinutes> UpdateHQAsync(string no, RecDLConfirmTVBHUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.RecDLConfirmTVBHAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.DLConfirmTVBHAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_CheckDB_DLConfirmTVBHAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (e.DLConfirmTVBHAwardMinutesStatus != DLConfirmTVBHAwardMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_CheckDB_StatusNotMatched", $"Chỉ được sửa biên bản ở trạng thái P (hiện tại: {e.DLConfirmTVBHAwardMinutesStatus}).");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DealerName != null) e.DealerName = req.DealerName.Trim();
            if (req.FileName != null) e.FileName = req.FileName.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                var updInputs = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
                foreach (var d in updInputs)
                {
                    if (string.IsNullOrWhiteSpace(d.OficialDisNumber))
                        throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_Create_Detail_OficialDisNumberIsEmpty", "Số công văn (OficialDisNumber) không được rỗng.");
                    if (d.SupportCosts < 0)
                        throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_Create_Detail_SupportCostsLessThanZero", "Chi phí hỗ trợ TVBH không được âm.");
                }
                db.RecDLConfirmTVBHAwardMinutesDetails.RemoveRange(e.Details);
                e.Details = updInputs.Select(d => new RecDLConfirmTVBHAwardMinutesDetail
                {
                    RecDLConfirmTVBHAwardMinutesId = e.Id,
                    DLConfirmTVBHAwardMinutesNo = e.DLConfirmTVBHAwardMinutesNo,
                    VIN = d.VIN.Trim(),
                    DealerCode = string.IsNullOrWhiteSpace(d.DealerCode) ? e.DealerCode : d.DealerCode.Trim(),
                    OficialDisNumber = d.OficialDisNumber?.Trim(),
                    SMCode = d.SMCode?.Trim(),
                    SMName = d.SMName?.Trim(),
                    SupportCosts = d.SupportCosts,
                    SMPhoneNo = d.SMPhoneNo?.Trim(),
                    IdentityCardNo = d.IdentityCardNo?.Trim(),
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

    public Task<RecDLConfirmTVBHAwardMinutes> Approve1HQAsync(string no, string user)
        => TransitionAsync(no, [DLConfirmTVBHAwardMinutesConst.Status.Pending], DLConfirmTVBHAwardMinutesConst.Status.Approved1, user);

    public Task<RecDLConfirmTVBHAwardMinutes> Approve2HQAsync(string no, string user)
        => TransitionAsync(no, [DLConfirmTVBHAwardMinutesConst.Status.Approved1], DLConfirmTVBHAwardMinutesConst.Status.Approved2, user);

    public Task<RecDLConfirmTVBHAwardMinutes> DLESignDLAsync(string no, string fileName, string user)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_DLESign_Input_EContractFileNameIsEmpty", "Tên file ký điện tử không được rỗng.");
        return TransitionAsync(no, [DLConfirmTVBHAwardMinutesConst.Status.Approved2], DLConfirmTVBHAwardMinutesConst.Status.Finished, user, fileName.Trim());
    }

    public Task<RecDLConfirmTVBHAwardMinutes> RejectHQAsync(string no, string user)
        => TransitionAsync(no, [DLConfirmTVBHAwardMinutesConst.Status.Pending, DLConfirmTVBHAwardMinutesConst.Status.Approved1], DLConfirmTVBHAwardMinutesConst.Status.Rejected, user);

    public Task<RecDLConfirmTVBHAwardMinutes> CancelHQAsync(string no, string user)
        => TransitionAsync(no, [DLConfirmTVBHAwardMinutesConst.Status.Pending], DLConfirmTVBHAwardMinutesConst.Status.Cancel, user);

    private async Task<RecDLConfirmTVBHAwardMinutes> TransitionAsync(string no, string[] allowedFrom, string targetStatus, string user, string? fileName = null)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_Reject_Input_DLConfirmTVBHAwardMinutesNoIsEmpty", "Số biên bản không được rỗng.");
        var e = await db.RecDLConfirmTVBHAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.DLConfirmTVBHAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_CheckDB_DLConfirmTVBHAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (!allowedFrom.Contains(e.DLConfirmTVBHAwardMinutesStatus))
            throw new CarDomainException("ErridNDMSSales.Rec_DLConfirmTVBHAwardMinutes_CheckDB_StatusNotMatched", $"Không thể chuyển trạng thái từ '{e.DLConfirmTVBHAwardMinutesStatus}' sang '{targetStatus}'.", targetStatus == DLConfirmTVBHAwardMinutesConst.Status.Rejected ? 409 : 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.DLConfirmTVBHAwardMinutesStatus = targetStatus;
            if (targetStatus == DLConfirmTVBHAwardMinutesConst.Status.Approved1) { e.App1DTime = now; e.App1By = user; }
            else if (targetStatus == DLConfirmTVBHAwardMinutesConst.Status.Approved2) { e.App2DTime = now; e.App2By = user; }
            else if (targetStatus == DLConfirmTVBHAwardMinutesConst.Status.Finished) { e.FinishDTime = now; e.FinishBy = user; e.FileName = fileName; e.FilePath = $"/esign/{fileName}"; }
            else if (targetStatus == DLConfirmTVBHAwardMinutesConst.Status.Rejected) { e.RejectDTime = now; e.RejectBy = user; }
            else if (targetStatus == DLConfirmTVBHAwardMinutesConst.Status.Cancel) { e.CancelDTime = now; e.CancelBy = user; }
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

    public async Task<byte[]> ExportHQAsync(RecDLConfirmTVBHAwardMinutesSearchFilter filter)
    {
        var list = (await SearchHQAsync(new RecDLConfirmTVBHAwardMinutesSearchFilter
        {
            KeyWord = filter.KeyWord, DLConfirmTVBHAwardMinutesNo = filter.DLConfirmTVBHAwardMinutesNo, DealerCode = filter.DealerCode,
            SMName = filter.SMName, SMPhoneNo = filter.SMPhoneNo, IdentityCardNo = filter.IdentityCardNo, Status = filter.Status,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Rec_DLConfirmTVBHAwardMinutes");
        string[] hdr = ["STT", "DLConfirmTVBHAwardMinutesNo", "DealerCode", "DealerName", "Status", "CreateDTime", "SupportCosts"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.DLConfirmTVBHAwardMinutesNo;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.DealerName;
            ws.Cells[r, 5].Value = x.DLConfirmTVBHAwardMinutesStatus;
            ws.Cells[r, 6].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.Details.Sum(d => d.SupportCosts);
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
