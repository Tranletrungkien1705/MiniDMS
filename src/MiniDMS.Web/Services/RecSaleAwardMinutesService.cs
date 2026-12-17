using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class RecSaleAwardMinutesSearchFilter
{
    public string? KeyWord { get; set; }
    public string? SaleAwardMinutesNo { get; set; }
    public string? DealerCode { get; set; }
    public string? VIN { get; set; }
    public string? DocumentNo { get; set; }
    public string? CarId { get; set; }
    public string? DeliveryDateFrom { get; set; }
    public string? DeliveryDateTo { get; set; }
    public string? Status { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RecSaleAwardMinutesDtlInput
{
    public string VIN { get; set; } = "";
    public string DocumentNo { get; set; } = "";
    public decimal AmountAward { get; set; }
    public string? Remark { get; set; }
    public string? CarId { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? VINYear { get; set; }
    public string? DeliveryDate { get; set; }
}

public class RecSaleAwardMinutesCreateReq
{
    public string? SaleAwardMinutesNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public List<RecSaleAwardMinutesDtlInput> Details { get; set; } = [];
}

public class RecSaleAwardMinutesUpdateReq
{
    public string? DealerName { get; set; }
    public string? FileName { get; set; }
    public List<RecSaleAwardMinutesDtlInput>? Details { get; set; }
}

public interface IRecSaleAwardMinutesService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<RecSaleAwardMinutes>> SearchAsync(RecSaleAwardMinutesSearchFilter filter);
    Task<RecSaleAwardMinutes?> GetByIdAsync(int id);
    Task<RecSaleAwardMinutes?> GetByNoAsync(string no);
    Task<RecSaleAwardMinutes> CreateMultiHQAsync(RecSaleAwardMinutesCreateReq req, string user);
    Task<RecSaleAwardMinutes> UpdateHQAsync(string no, RecSaleAwardMinutesUpdateReq req, string user);
    Task<RecSaleAwardMinutes> Approve1HQAsync(string no, string user);
    Task<RecSaleAwardMinutes> Approve2HQAsync(string no, string user);
    Task<RecSaleAwardMinutes> FinishDLAsync(string no, string fileName, string user);
    Task<RecSaleAwardMinutes> RejectHQAsync(string no, string user);
    Task<RecSaleAwardMinutes> CancelHQAsync(string no, string user);
    Task<byte[]> ExportExcelAsync(RecSaleAwardMinutesSearchFilter filter);
}

public class RecSaleAwardMinutesService(AppDbContext db) : IRecSaleAwardMinutesService
{
    static RecSaleAwardMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"SAM{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.RecSaleAwardMinutess.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.SaleAwardMinutesNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<RecSaleAwardMinutes>> SearchAsync(RecSaleAwardMinutesSearchFilter f)
    {
        var q = db.RecSaleAwardMinutess.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.SaleAwardMinutesNo, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\") || EF.Functions.Like(d.DocumentNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.SaleAwardMinutesNo)) { var sn = f.SaleAwardMinutesNo.Trim(); q = q.Where(x => x.SaleAwardMinutesNo == sn); }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) { var dc = f.DealerCode.Trim(); q = q.Where(x => x.DealerCode == dc); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.DocumentNo)) { var doc = f.DocumentNo.Trim(); q = q.Where(x => x.Details.Any(d => d.DocumentNo == doc)); }
        if (!string.IsNullOrWhiteSpace(f.CarId)) { var cid = f.CarId.Trim(); q = q.Where(x => x.Details.Any(d => d.CarId == cid)); }
        if (!string.IsNullOrWhiteSpace(f.DeliveryDateFrom)) { var ddf = f.DeliveryDateFrom.Trim(); q = q.Where(x => x.Details.Any(d => d.DeliveryDate != null && string.Compare(d.DeliveryDate, ddf) >= 0)); }
        if (!string.IsNullOrWhiteSpace(f.DeliveryDateTo)) { var ddt = f.DeliveryDateTo.Trim(); q = q.Where(x => x.Details.Any(d => d.DeliveryDate != null && string.Compare(d.DeliveryDate, ddt) <= 0)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.SaleAwardMinutesStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<RecSaleAwardMinutes>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<RecSaleAwardMinutes?> GetByIdAsync(int id)
        => await db.RecSaleAwardMinutess.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<RecSaleAwardMinutes?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.RecSaleAwardMinutess.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.SaleAwardMinutesNo == k);
    }

    public async Task<RecSaleAwardMinutes> CreateMultiHQAsync(RecSaleAwardMinutesCreateReq req, string user)
    {
        var dc = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CreateMulti_Input_Rec_SaleAwardMinutesTblInvalid", "Mã đại lý (DealerCode) không được rỗng.");
        var no = string.IsNullOrWhiteSpace(req.SaleAwardMinutesNo) ? await GetSeqAsync() : req.SaleAwardMinutesNo.Trim();
        if (await db.RecSaleAwardMinutess.AsNoTracking().AnyAsync(x => x.SaleAwardMinutesNo == no))
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CheckDB_SaleAwardMinutesNoExist", $"Số biên bản '{no}' đã tồn tại.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CreateMulti_Input_Rec_SaleAwardMinutesDtlTblInvalid", "Chi tiết biên bản thưởng bán hàng không được rỗng.");
        foreach (var d in inputs)
        {
            if (string.IsNullOrWhiteSpace(d.DocumentNo))
                throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CreateMulti_Input_Detail_DocumentNoIsEmpty", "Số công văn (DocumentNo) không được rỗng.");
            if (d.AmountAward <= 0)
                throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CreateMulti_Input_Detail_AmountAwardNotGreaterThanZero", "Số tiền thưởng phải lớn hơn 0.");
        }

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var e = new RecSaleAwardMinutes
            {
                SaleAwardMinutesNo = no,
                DealerCode = dc,
                DealerName = req.DealerName?.Trim(),
                SaleAwardMinutesStatus = SaleAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateDate = now.ToString("yyyy-MM-dd"),
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = inputs.Select(d => new RecSaleAwardMinutesDtl
                {
                    SaleAwardMinutesNo = no,
                    VIN = d.VIN.Trim(),
                    DealerCode = dc,
                    DealerName = req.DealerName?.Trim(),
                    DocumentNo = d.DocumentNo.Trim(),
                    AmountAward = d.AmountAward,
                    Remark = d.Remark?.Trim(),
                    CarId = d.CarId?.Trim(),
                    ModelCode = d.ModelCode?.Trim(),
                    ModelName = d.ModelName?.Trim(),
                    SpecCode = d.SpecCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    VINYear = d.VINYear?.Trim(),
                    DeliveryDate = d.DeliveryDate?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList()
            };
            db.RecSaleAwardMinutess.Add(e);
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

    public async Task<RecSaleAwardMinutes> UpdateHQAsync(string no, RecSaleAwardMinutesUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.RecSaleAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.SaleAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CheckDB_SaleAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (e.SaleAwardMinutesStatus != SaleAwardMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CheckDB_StatusNotMatched", $"Chỉ được sửa biên bản ở trạng thái P (hiện tại: {e.SaleAwardMinutesStatus}).");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DealerName != null) e.DealerName = req.DealerName.Trim();
            if (req.FileName != null) e.FileName = req.FileName.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                if (req.Details.Any(d => string.IsNullOrWhiteSpace(d.VIN)))
                    throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_UpdateHQ_Input_Detail_VINIsEmpty", "VIN không được rỗng.");
                if (req.Details.Any(d => string.IsNullOrWhiteSpace(d.DocumentNo)))
                    throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_UpdateHQ_Input_Detail_DocumentNoIsEmpty", "Số công văn (DocumentNo) không được rỗng.");
                if (req.Details.Any(d => d.AmountAward <= 0))
                    throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_UpdateHQ_Input_Detail_AmountAwardNotGreaterThanZero", "Số tiền thưởng phải lớn hơn 0.");

                var hasVins = await db.CarVins.AsNoTracking().AnyAsync();
                if (hasVins)
                {
                    foreach (var d in req.Details)
                    {
                        var vin = d.VIN.Trim();
                        if (!await db.CarVins.AsNoTracking().AnyAsync(v => v.VIN == vin))
                            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CreateMulti_Input_Detail_VINNotFound", $"VIN '{vin}' không tồn tại trong hệ thống.");
                    }
                }

                db.RecSaleAwardMinutesDtls.RemoveRange(e.Details);
                e.Details = req.Details.Select(d => new RecSaleAwardMinutesDtl
                {
                    RecSaleAwardMinutesId = e.Id,
                    SaleAwardMinutesNo = e.SaleAwardMinutesNo,
                    VIN = d.VIN.Trim(),
                    DealerCode = e.DealerCode,
                    DealerName = e.DealerName,
                    DocumentNo = d.DocumentNo.Trim(),
                    AmountAward = d.AmountAward,
                    Remark = d.Remark?.Trim(),
                    CarId = d.CarId?.Trim(),
                    ModelCode = d.ModelCode?.Trim(),
                    ModelName = d.ModelName?.Trim(),
                    SpecCode = d.SpecCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    VINYear = d.VINYear?.Trim(),
                    DeliveryDate = d.DeliveryDate?.Trim(),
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

    public Task<RecSaleAwardMinutes> Approve1HQAsync(string no, string user)
        => TransitionAsync(no, [SaleAwardMinutesConst.Status.Pending], SaleAwardMinutesConst.Status.Approved1, user);

    public Task<RecSaleAwardMinutes> Approve2HQAsync(string no, string user)
        => TransitionAsync(no, [SaleAwardMinutesConst.Status.Approved1], SaleAwardMinutesConst.Status.Approved2, user);

    public Task<RecSaleAwardMinutes> FinishDLAsync(string no, string fileName, string user)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_ApproveHQ_Input_FileNameIsEmpty", "Tên file ký điện tử không được rỗng.");
        return TransitionAsync(no, [SaleAwardMinutesConst.Status.Approved2], SaleAwardMinutesConst.Status.Finished, user, fileName.Trim());
    }

    public Task<RecSaleAwardMinutes> RejectHQAsync(string no, string user)
        => TransitionAsync(no, [SaleAwardMinutesConst.Status.Pending, SaleAwardMinutesConst.Status.Approved1], SaleAwardMinutesConst.Status.Rejected, user);

    public Task<RecSaleAwardMinutes> CancelHQAsync(string no, string user)
        => TransitionAsync(no, [SaleAwardMinutesConst.Status.Pending], SaleAwardMinutesConst.Status.Canceled, user);

    private async Task<RecSaleAwardMinutes> TransitionAsync(string no, string[] allowedFrom, string targetStatus, string user, string? fileName = null)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_RejectHQ_Input_SaleAwardMinutesNoNullOrEmpty", "Số biên bản không được rỗng.");
        var e = await db.RecSaleAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.SaleAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CheckDB_SaleAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (!allowedFrom.Contains(e.SaleAwardMinutesStatus))
            throw new CarDomainException("ErridNDMSSales.Rec_SaleAwardMinutes_CheckDB_StatusNotMatched", $"Không thể chuyển trạng thái từ '{e.SaleAwardMinutesStatus}' sang '{targetStatus}'.", targetStatus == SaleAwardMinutesConst.Status.Rejected ? 409 : 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.SaleAwardMinutesStatus = targetStatus;
            if (targetStatus == SaleAwardMinutesConst.Status.Approved1) { e.Appr1DTime = now; e.Appr1Date = now.ToString("yyyy-MM-dd"); e.Appr1By = user; }
            else if (targetStatus == SaleAwardMinutesConst.Status.Approved2) { e.Appr2DTime = now; e.Appr2Date = now.ToString("yyyy-MM-dd"); e.Appr2By = user; }
            else if (targetStatus == SaleAwardMinutesConst.Status.Finished) { e.FinishDTime = now; e.FinishDate = now.ToString("yyyy-MM-dd"); e.FinishBy = user; e.FileName = fileName; e.FilePath = $"/esign/{fileName}"; }
            else if (targetStatus == SaleAwardMinutesConst.Status.Rejected) { e.RejectDTime = now; e.RejectBy = user; }
            else if (targetStatus == SaleAwardMinutesConst.Status.Canceled) { e.CancelDTime = now; e.CancelBy = user; }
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

    public async Task<byte[]> ExportExcelAsync(RecSaleAwardMinutesSearchFilter filter)
    {
        var list = (await SearchAsync(new RecSaleAwardMinutesSearchFilter
        {
            KeyWord = filter.KeyWord, SaleAwardMinutesNo = filter.SaleAwardMinutesNo, DealerCode = filter.DealerCode,
            VIN = filter.VIN, DocumentNo = filter.DocumentNo, CarId = filter.CarId,
            DeliveryDateFrom = filter.DeliveryDateFrom, DeliveryDateTo = filter.DeliveryDateTo, Status = filter.Status,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Rec_SaleAwardMinutes");
        string[] hdr = ["STT", "SaleAwardMinutesNo", "DealerCode", "DealerName", "Status", "CreateDTime", "AmountAward"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.SaleAwardMinutesNo;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.DealerName;
            ws.Cells[r, 5].Value = x.SaleAwardMinutesStatus;
            ws.Cells[r, 6].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.Details.Sum(d => d.AmountAward);
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
