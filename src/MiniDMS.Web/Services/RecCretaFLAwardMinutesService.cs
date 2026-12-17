using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class RecCretaFLAwardMinutesSearchFilter
{
    public string? KeyWord { get; set; }
    public string? CretaFLAwardMinutesNo { get; set; }
    public string? DealerCode { get; set; }
    public string? MemberCode { get; set; }
    public string? LicensePlate { get; set; }
    public string? Status { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RecCretaFLAwardMinutesDtlInput
{
    public string? DealerCode { get; set; }
    public string? TransactionDate { get; set; }
    public string? MemberCode { get; set; }
    public string? LicensePlate { get; set; }
    public string? PointType { get; set; }
    public string? PointExpireDate { get; set; }
    public string? TransactionCode { get; set; }
    public string? DecreaseTransactionDate { get; set; }
    public string RefNo { get; set; } = "";
    public decimal PointsBeforeVAT { get; set; }
    public decimal VAT { get; set; }
    public string? Remark { get; set; }
}

public class RecCretaFLAwardMinutesCreateReq
{
    public string? CretaFLAwardMinutesNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public List<RecCretaFLAwardMinutesDtlInput> Details { get; set; } = [];
}

public class RecCretaFLAwardMinutesUpdateReq
{
    public string? DealerName { get; set; }
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public List<RecCretaFLAwardMinutesDtlInput>? Details { get; set; }
}

public interface IRecCretaFLAwardMinutesService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<RecCretaFLAwardMinutes>> SearchHQAsync(RecCretaFLAwardMinutesSearchFilter filter);
    Task<RecCretaFLAwardMinutes?> GetByIdAsync(int id);
    Task<RecCretaFLAwardMinutes?> GetByNoAsync(string no);
    Task<RecCretaFLAwardMinutes> CreateHQAsync(RecCretaFLAwardMinutesCreateReq req, string user);
    Task<RecCretaFLAwardMinutes> UpdateHQAsync(string no, RecCretaFLAwardMinutesUpdateReq req, string user);
    Task<RecCretaFLAwardMinutes> Approve1HQAsync(string no, string user);
    Task<RecCretaFLAwardMinutes> Approve2HQAsync(string no, string user);
    Task<RecCretaFLAwardMinutes> DLESignDLAsync(string no, string fileName, string user);
    Task<RecCretaFLAwardMinutes> RejectHQAsync(string no, string user);
    Task<RecCretaFLAwardMinutes> CancelHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(RecCretaFLAwardMinutesSearchFilter filter);
}

public class RecCretaFLAwardMinutesService(AppDbContext db) : IRecCretaFLAwardMinutesService
{
    static RecCretaFLAwardMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"CRFL{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.RecCretaFLAwardMinutess.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.CretaFLAwardMinutesNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<RecCretaFLAwardMinutes>> SearchHQAsync(RecCretaFLAwardMinutesSearchFilter f)
    {
        var q = db.RecCretaFLAwardMinutess.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.CretaFLAwardMinutesNo, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.RefNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.CretaFLAwardMinutesNo)) { var no = f.CretaFLAwardMinutesNo.Trim(); q = q.Where(x => x.CretaFLAwardMinutesNo == no); }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) { var dc = f.DealerCode.Trim(); q = q.Where(x => x.DealerCode == dc); }
        if (!string.IsNullOrWhiteSpace(f.MemberCode)) { var mc = f.MemberCode.Trim(); q = q.Where(x => x.Details.Any(d => d.MemberCode == mc)); }
        if (!string.IsNullOrWhiteSpace(f.LicensePlate)) { var lp = f.LicensePlate.Trim(); q = q.Where(x => x.Details.Any(d => d.LicensePlate == lp)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.CretaFLAwardMinutesStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<RecCretaFLAwardMinutes>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<RecCretaFLAwardMinutes?> GetByIdAsync(int id)
        => await db.RecCretaFLAwardMinutess.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<RecCretaFLAwardMinutes?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.RecCretaFLAwardMinutess.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.CretaFLAwardMinutesNo == k);
    }

    public async Task<RecCretaFLAwardMinutes> CreateHQAsync(RecCretaFLAwardMinutesCreateReq req, string user)
    {
        var dc = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Create_DealerCodeIsEmpty", "Mã đại lý (DealerCode) không được rỗng.");
        var no = string.IsNullOrWhiteSpace(req.CretaFLAwardMinutesNo) ? await GetSeqAsync() : req.CretaFLAwardMinutesNo.Trim();
        if (await db.RecCretaFLAwardMinutess.AsNoTracking().AnyAsync(x => x.CretaFLAwardMinutesNo == no))
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_CheckDB_CretaFLAwardMinutesNoExist", $"Số biên bản '{no}' đã tồn tại.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.RefNo)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Create_Rec_CretaFLAwardMinutesDetailTblInvalid", "Chi tiết biên bản không được rỗng.");
        foreach (var d in inputs)
        {
            if (d.PointsBeforeVAT < 0)
                throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Create_Detail_PointsBeforeVATLessThanZero", "Điểm trước VAT không được âm.");
            if (d.VAT < 0 || d.VAT > 100)
                throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Create_Detail_VATLessThanZero", "Thuế suất VAT phải nằm trong khoảng 0..100.");
        }

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var e = new RecCretaFLAwardMinutes
            {
                CretaFLAwardMinutesNo = no,
                DealerCode = dc,
                DealerName = req.DealerName?.Trim(),
                CretaFLAwardMinutesStatus = CretaFLAwardMinutesConst.Status.Pending,
                CreateDTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = inputs.Select(d =>
                {
                    var vatAmt = Math.Round(d.PointsBeforeVAT * d.VAT / 100m, 2);
                    return new RecCretaFLAwardMinutesDetail
                    {
                        CretaFLAwardMinutesNo = no,
                        DealerCode = string.IsNullOrWhiteSpace(d.DealerCode) ? dc : d.DealerCode.Trim(),
                        TransactionDate = d.TransactionDate?.Trim(),
                        MemberCode = d.MemberCode?.Trim(),
                        LicensePlate = d.LicensePlate?.Trim(),
                        PointType = d.PointType?.Trim(),
                        PointExpireDate = d.PointExpireDate?.Trim(),
                        TransactionCode = d.TransactionCode?.Trim(),
                        DecreaseTransactionDate = d.DecreaseTransactionDate?.Trim(),
                        RefNo = d.RefNo.Trim(),
                        PointsBeforeVAT = d.PointsBeforeVAT,
                        VAT = d.VAT,
                        VATAmount = vatAmt,
                        PointsWithVAT = d.PointsBeforeVAT + vatAmt,
                        Remark = d.Remark?.Trim(),
                        LogLUDateTime = now,
                        LogLUBy = user
                    };
                }).ToList()
            };
            db.RecCretaFLAwardMinutess.Add(e);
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

    public async Task<RecCretaFLAwardMinutes> UpdateHQAsync(string no, RecCretaFLAwardMinutesUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.RecCretaFLAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.CretaFLAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_CheckDB_CretaFLAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (e.CretaFLAwardMinutesStatus != CretaFLAwardMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_CheckDB_StatusNotMatched", $"Chỉ được sửa biên bản ở trạng thái P (hiện tại: {e.CretaFLAwardMinutesStatus}).");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DealerName != null) e.DealerName = req.DealerName.Trim();
            if (req.FileName != null) e.FileName = req.FileName.Trim();
            if (req.FilePath != null) e.FilePath = req.FilePath.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                var updInputs = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.RefNo)).ToList();
                foreach (var d in updInputs)
                {
                    if (d.PointsBeforeVAT < 0)
                        throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Update_Detail_PointsBeforeVATLessThanZero", "Điểm trước VAT không được âm.");
                    if (d.VAT < 0 || d.VAT > 100)
                        throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Update_Detail_VATLessThanZero", "Thuế suất VAT phải nằm trong khoảng 0..100.");
                }
                db.RecCretaFLAwardMinutesDetails.RemoveRange(e.Details);
                e.Details = updInputs.Select(d =>
                {
                    var vatAmt = Math.Round(d.PointsBeforeVAT * d.VAT / 100m, 2);
                    return new RecCretaFLAwardMinutesDetail
                    {
                        RecCretaFLAwardMinutesId = e.Id,
                        CretaFLAwardMinutesNo = e.CretaFLAwardMinutesNo,
                        DealerCode = string.IsNullOrWhiteSpace(d.DealerCode) ? e.DealerCode : d.DealerCode.Trim(),
                        TransactionDate = d.TransactionDate?.Trim(),
                        MemberCode = d.MemberCode?.Trim(),
                        LicensePlate = d.LicensePlate?.Trim(),
                        PointType = d.PointType?.Trim(),
                        PointExpireDate = d.PointExpireDate?.Trim(),
                        TransactionCode = d.TransactionCode?.Trim(),
                        DecreaseTransactionDate = d.DecreaseTransactionDate?.Trim(),
                        RefNo = d.RefNo.Trim(),
                        PointsBeforeVAT = d.PointsBeforeVAT,
                        VAT = d.VAT,
                        VATAmount = vatAmt,
                        PointsWithVAT = d.PointsBeforeVAT + vatAmt,
                        Remark = d.Remark?.Trim(),
                        LogLUDateTime = now,
                        LogLUBy = user
                    };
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

    public async Task<RecCretaFLAwardMinutes> Approve1HQAsync(string no, string user)
        => await TransitionAsync(no, [CretaFLAwardMinutesConst.Status.Pending], CretaFLAwardMinutesConst.Status.Approved1, user);

    public async Task<RecCretaFLAwardMinutes> Approve2HQAsync(string no, string user)
        => await TransitionAsync(no, [CretaFLAwardMinutesConst.Status.Approved1], CretaFLAwardMinutesConst.Status.Approved2, user);

    public async Task<RecCretaFLAwardMinutes> DLESignDLAsync(string no, string fileName, string user)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_DLESign_Input_EContractFileNameIsEmpty", "Tên file ký điện tử không được rỗng.");
        return await TransitionAsync(no, [CretaFLAwardMinutesConst.Status.Approved2], CretaFLAwardMinutesConst.Status.Finished, user, fileName.Trim());
    }

    public async Task<RecCretaFLAwardMinutes> RejectHQAsync(string no, string user)
        => await TransitionAsync(no, [CretaFLAwardMinutesConst.Status.Pending, CretaFLAwardMinutesConst.Status.Approved1], CretaFLAwardMinutesConst.Status.Rejected, user);

    public async Task<RecCretaFLAwardMinutes> CancelHQAsync(string no, string user)
        => await TransitionAsync(no, [CretaFLAwardMinutesConst.Status.Pending], CretaFLAwardMinutesConst.Status.Cancel, user);

    private async Task<RecCretaFLAwardMinutes> TransitionAsync(string no, string[] allowedFrom, string targetStatus, string user, string? fileName = null)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_Reject_Input_CretaFLAwardMinutesNoIsEmpty", "Số biên bản không được rỗng.");
        var e = await db.RecCretaFLAwardMinutess.Include(x => x.Details).FirstOrDefaultAsync(x => x.CretaFLAwardMinutesNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_CheckDB_CretaFLAwardMinutesNoNotFound", $"Không tìm thấy biên bản '{k}'.", 404);
        if (!allowedFrom.Contains(e.CretaFLAwardMinutesStatus))
            throw new CarDomainException("ErridNDMSSales.Rec_CretaFLAwardMinutes_CheckDB_StatusNotMatched", $"Không thể chuyển trạng thái từ '{e.CretaFLAwardMinutesStatus}' sang '{targetStatus}'.", targetStatus == CretaFLAwardMinutesConst.Status.Rejected ? 409 : 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.CretaFLAwardMinutesStatus = targetStatus;
            if (targetStatus == CretaFLAwardMinutesConst.Status.Approved1) { e.App1DTime = now; e.App1By = user; }
            else if (targetStatus == CretaFLAwardMinutesConst.Status.Approved2) { e.App2DTime = now; e.App2By = user; }
            else if (targetStatus == CretaFLAwardMinutesConst.Status.Finished) { e.DLSignDTime = now; e.DLSignBy = user; e.FileName = fileName; e.FilePath = $"/esign/{fileName}"; }
            else if (targetStatus == CretaFLAwardMinutesConst.Status.Rejected) { e.RejectDTime = now; e.RejectBy = user; }
            else if (targetStatus == CretaFLAwardMinutesConst.Status.Cancel) { e.CancelDTime = now; e.CancelBy = user; }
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

    public async Task<byte[]> ExportHQAsync(RecCretaFLAwardMinutesSearchFilter filter)
    {
        var list = (await SearchHQAsync(new RecCretaFLAwardMinutesSearchFilter
        {
            KeyWord = filter.KeyWord, CretaFLAwardMinutesNo = filter.CretaFLAwardMinutesNo, DealerCode = filter.DealerCode,
            MemberCode = filter.MemberCode, LicensePlate = filter.LicensePlate, Status = filter.Status,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Rec_CretaFLAwardMinutes");
        string[] hdr = ["STT", "CretaFLAwardMinutesNo", "DealerCode", "DealerName", "Status", "CreateDTime", "CreateBy", "PointsWithVAT"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.CretaFLAwardMinutesNo;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.DealerName;
            ws.Cells[r, 5].Value = x.CretaFLAwardMinutesStatus;
            ws.Cells[r, 6].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.CreateBy;
            ws.Cells[r, 8].Value = x.Details.Sum(d => d.PointsWithVAT);
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
