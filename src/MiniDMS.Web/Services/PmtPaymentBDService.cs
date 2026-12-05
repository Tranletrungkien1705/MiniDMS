using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentBDSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PmtMonth { get; set; }
    public string? Status { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentBDDtlInput
{
    public string VIN { get; set; } = "";
    public string? RefNo { get; set; }
    public string? StorageCode { get; set; }
    public string? StorageDateIn { get; set; }
    public string? BDDate1 { get; set; }
    public string? BDDate2 { get; set; }
    public int BDCount { get; set; } = 1;
    public decimal BDAmount { get; set; }
    public string? ModelCode { get; set; }
    public string? ActualSpec { get; set; }
    public string? ActualSpecDescription { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentBDCreateReq
{
    public string? PaymentBDNo { get; set; }
    public string PmtMonth { get; set; } = "";
    public string PmtPeriodStartDTime { get; set; } = "";
    public string PmtPeriodEndDTime { get; set; } = "";
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentBDDtlInput> Details { get; set; } = [];
}

public class PmtPaymentBDUpdateReq
{
    public decimal? VAT { get; set; }
    public string? FileInvPath { get; set; }
    public List<PmtPaymentBDDtlInput>? Details { get; set; }
}

public interface IPmtPaymentBDService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentBD>> SearchHQAsync(PmtPaymentBDSearchFilter filter);
    Task<PmtPaymentBD?> GetByIdAsync(int id);
    Task<PmtPaymentBD?> GetByNoAsync(string no);
    Task<PmtPaymentBD> CreateHQAsync(PmtPaymentBDCreateReq req, string user);
    Task<PmtPaymentBD> UpdateHQAsync(string no, PmtPaymentBDUpdateReq req, string user);
    Task<PmtPaymentBD> Approve1HQAsync(string no, string user);
    Task<PmtPaymentBD> Approve2HQAsync(string no, string user);
    Task<PmtPaymentBD> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentBD> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentBD> RejectHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentBDSearchFilter filter);
}

public class PmtPaymentBDService(AppDbContext db) : IPmtPaymentBDService
{
    static PmtPaymentBDService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    private static string NormalizeMonth(string? raw)
    {
        var s = (raw ?? "").Trim();
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtMonthIsEmpty", "Tháng thanh toán (PmtMonth) không được rỗng.");
        if (s.Length == 7 && DateTime.TryParseExact(s + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ym))
            return ym.ToString("yyyy-MM-01");
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return new DateTime(dt.Year, dt.Month, 1).ToString("yyyy-MM-dd");
        throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtMonthIsNotDate", $"Tháng thanh toán '{s}' không hợp lệ.");
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PBD{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentBDs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentBDNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentBD>> SearchHQAsync(PmtPaymentBDSearchFilter f)
    {
        var q = db.PmtPaymentBDs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentBDNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PmtMonth))
        {
            var m = NormalizeMonth(f.PmtMonth);
            q = q.Where(x => x.PmtMonth == m);
        }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.PaymentBDStatus == st); }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.PmtMonth).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).ToListAsync();
        return new PagedResult<PmtPaymentBD>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentBD?> GetByIdAsync(int id)
        => await db.PmtPaymentBDs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentBD?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentBDs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentBDNo == k);
    }

    public async Task<PmtPaymentBD> CreateHQAsync(PmtPaymentBDCreateReq req, string user)
    {
        var pmtMonth = NormalizeMonth(req.PmtMonth);
        if (string.IsNullOrWhiteSpace(req.PmtPeriodStartDTime) || !DateTime.TryParse(req.PmtPeriodStartDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtPeriodStartDTimeIsEmpty", "Ngày bắt đầu kỳ không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.PmtPeriodEndDTime) || !DateTime.TryParse(req.PmtPeriodEndDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtPeriodEndDTimeIsEmpty", "Ngày kết thúc kỳ không hợp lệ.");
        if (start.Date > end.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtPeriodStartGreaterThanEnd", "Ngày bắt đầu kỳ không được lớn hơn ngày kết thúc.");

        var monthDt = DateTime.ParseExact(pmtMonth, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (start.Year != monthDt.Year || start.Month != monthDt.Month)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtPeriodStartDTimeNotInPmtMonth", "Ngày bắt đầu kỳ phải nằm trong tháng thanh toán.");
        if (end.Year != monthDt.Year || end.Month != monthDt.Month)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtPeriodEndDTimeNotInPmtMonth", "Ngày kết thúc kỳ phải nằm trong tháng thanh toán.");
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_VATLessThanZero", "VAT không được âm.");

        var no = string.IsNullOrWhiteSpace(req.PaymentBDNo) ? await GetSeqAsync() : req.PaymentBDNo.Trim();
        if (await db.PmtPaymentBDs.AsNoTracking().AnyAsync(x => x.PaymentBDNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoExist", $"Số thanh toán BD '{no}' đã tồn tại.", 409);

        var overlap = await db.PmtPaymentBDs.AsNoTracking()
            .AnyAsync(x => x.PaymentBDStatus != PmtBDStatusConst.Status.Cancel
                && x.PaymentBDStatus != PmtBDStatusConst.Status.Rejected
                && x.PmtPeriodStartDTime <= end.Date && x.PmtPeriodEndDTime >= start.Date);
        if (overlap)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_PmtPeriodOverlap", "Kỳ thanh toán bảo dưỡng bị trùng lặp.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_InvalidInputDetail", "Chi tiết VIN thanh toán bảo dưỡng không được rỗng.");
        if (inputs.Any(d => d.BDAmount < 0))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_Detail_BDAmountLessThanZero", "Chi phí bảo dưỡng không được âm.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = inputs.Select(d => new PmtPaymentBDDetail
            {
                PaymentBDNo = no,
                VIN = d.VIN.Trim(),
                RefNo = d.RefNo?.Trim() ?? $"STO-{d.VIN.Trim()}",
                StorageCode = d.StorageCode?.Trim(),
                StorageDateIn = d.StorageDateIn?.Trim(),
                BDDate1 = d.BDDate1?.Trim(),
                BDDate2 = d.BDDate2?.Trim(),
                BDCount = d.BDCount <= 0 ? 1 : d.BDCount,
                BDAmount = d.BDAmount,
                AmountTotal = d.BDAmount,
                ModelCode = d.ModelCode?.Trim(),
                ActualSpec = d.ActualSpec?.Trim(),
                ActualSpecDescription = d.ActualSpecDescription?.Trim(),
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var e = new PmtPaymentBD
            {
                PaymentBDNo = no,
                PmtMonth = pmtMonth,
                PmtPeriodStartDTime = start.Date,
                PmtPeriodEndDTime = end.Date,
                VAT = req.VAT,
                AmountTotal = details.Sum(d => d.AmountTotal),
                CreateDTime = now,
                CreateBy = user,
                HTVSignStatus = PmtBDStatusConst.Status.Pending,
                TCMSSignStatus = PmtBDStatusConst.Status.Pending,
                PaymentBDStatus = PmtBDStatusConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentBDs.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentBD> UpdateHQAsync(string no, PmtPaymentBDUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentBDs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Chỉ được sửa chứng từ ở trạng thái P.");

        var vat = req.VAT ?? e.VAT;
        if (vat < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_VATLessThanZero", "VAT không được âm.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            e.VAT = vat;
            if (req.FileInvPath != null) { e.FileInvPath = req.FileInvPath.Trim(); e.FileInvUpDTime = now; e.FileInvUpBy = user; }
            if (req.Details != null && req.Details.Count > 0)
            {
                if (req.Details.Any(d => d.BDAmount < 0))
                    throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_Create_Input_Detail_BDAmountLessThanZero", "Chi phí bảo dưỡng không được âm.");
                db.PmtPaymentBDDetails.RemoveRange(e.Details);
                e.Details = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).Select(d => new PmtPaymentBDDetail
                {
                    PmtPaymentBDId = e.Id,
                    PaymentBDNo = e.PaymentBDNo,
                    VIN = d.VIN.Trim(),
                    RefNo = d.RefNo?.Trim() ?? $"STO-{d.VIN.Trim()}",
                    StorageCode = d.StorageCode?.Trim(),
                    StorageDateIn = d.StorageDateIn?.Trim(),
                    BDDate1 = d.BDDate1?.Trim(),
                    BDDate2 = d.BDDate2?.Trim(),
                    BDCount = d.BDCount <= 0 ? 1 : d.BDCount,
                    BDAmount = d.BDAmount,
                    AmountTotal = d.BDAmount,
                    ModelCode = d.ModelCode?.Trim(),
                    ActualSpec = d.ActualSpec?.Trim(),
                    ActualSpecDescription = d.ActualSpecDescription?.Trim(),
                    Remark = d.Remark?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList();
                e.AmountTotal = e.Details.Sum(d => d.AmountTotal);
            }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentBD> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentBDs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.PaymentBDStatus = PmtBDStatusConst.Status.Approved1;
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentBD> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentBDs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.PaymentBDStatus = PmtBDStatusConst.Status.Approved2;
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentBD> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentBDs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Approved2 || e.TCMSSignStatus != PmtBDStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Phải duyệt A2 trước khi TCMS ký.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = "A"; e.TCMSSignDTime = now; e.TCMSSignBy = user;
            e.FilePath = $"/esign/{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentBD> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentBDs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Approved2 || e.TCMSSignStatus != "A")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Phải TCMS ký trước khi HTV ký hoàn thành.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "A"; e.HTVSignDTime = now; e.HTVSignBy = user;
            e.PaymentBDStatus = PmtBDStatusConst.Status.Finished;
            e.FilePath = $"/esign/{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentBD> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentBDs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Pending && e.PaymentBDStatus != PmtBDStatusConst.Status.Approved1 && e.PaymentBDStatus != PmtBDStatusConst.Status.Approved2)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Không thể từ chối ở trạng thái hiện tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.PaymentBDStatus = PmtBDStatusConst.Status.Rejected;
            e.RejectDTime = now; e.RejectBy = user;
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentBDs.FirstOrDefaultAsync(x => x.PaymentBDNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_PaymentBDNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentBDStatus != PmtBDStatusConst.Status.Pending && e.PaymentBDStatus != PmtBDStatusConst.Status.Rejected)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentBD_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P hoặc R.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PmtPaymentBDs.Remove(e);
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentBDSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentBDSearchFilter
        {
            KeyWord = filter.KeyWord, PmtMonth = filter.PmtMonth, Status = filter.Status,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentBD");
        string[] hdr = ["STT", "PaymentBDNo", "PmtMonth", "PmtPeriodStart", "PmtPeriodEnd", "AmountTotal", "VAT", "Status"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentBDNo;
            ws.Cells[r, 3].Value = x.PmtMonth;
            ws.Cells[r, 4].Value = x.PmtPeriodStartDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 5].Value = x.PmtPeriodEndDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 6].Value = x.AmountTotal;
            ws.Cells[r, 7].Value = x.VAT;
            ws.Cells[r, 8].Value = x.PaymentBDStatus;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
