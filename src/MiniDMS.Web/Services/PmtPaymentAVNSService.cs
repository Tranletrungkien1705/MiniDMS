using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentAVNSSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentAVNSNo { get; set; }
    public string? VIN { get; set; }
    public string? Status { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public string? PmtPeriodStartDTime { get; set; }
    public string? PmtPeriodEndDTime { get; set; }
    public string? PmtPeriodFrom { get; set; }
    public string? PmtPeriodTo { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentAVNSDtlInput
{
    public string VIN { get; set; } = "";
    public string? EngineNo { get; set; }
    public string? AVNDate { get; set; }
    public string? AVNSerialNo { get; set; }
    public string? AVNScreenSerialNo { get; set; }
    public string? AVNCode { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? VAT { get; set; }
    public string? PaymentAVNNo { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? AVNName { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentAVNSCreateReq
{
    public string? PaymentAVNSNo { get; set; }
    public string PmtPeriodStartDTime { get; set; } = "";
    public string PmtPeriodEndDTime { get; set; } = "";
    public decimal? VAT { get; set; }
    public List<PmtPaymentAVNSDtlInput>? Details { get; set; }
}

public class PmtPaymentAVNSUpdateReq
{
    public decimal? VAT { get; set; }
    public List<PmtPaymentAVNSDtlInput>? Details { get; set; }
}

public interface IPmtPaymentAVNSService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentAVNS>> SearchHQAsync(PmtPaymentAVNSSearchFilter filter);
    Task<PmtPaymentAVNS?> GetByIdAsync(int id);
    Task<PmtPaymentAVNS?> GetByNoAsync(string no);
    Task<PmtPaymentAVNS> CreateHQAsync(PmtPaymentAVNSCreateReq req, string user);
    Task<PmtPaymentAVNS> UpdateHQAsync(string no, PmtPaymentAVNSUpdateReq req, string user);
    Task<PmtPaymentAVNS> Approve1HQAsync(string no, string user);
    Task<PmtPaymentAVNS> Approve2HQAsync(string no, string user);
    Task<PmtPaymentAVNS> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentAVNS> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentAVNS> RejectHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentAVNSSearchFilter filter);
}

public class PmtPaymentAVNSService(AppDbContext db) : IPmtPaymentAVNSService
{
    static PmtPaymentAVNSService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PAVNS{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentAVNSs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentAVNSNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentAVNS>> SearchHQAsync(PmtPaymentAVNSSearchFilter f)
    {
        var q = db.PmtPaymentAVNSs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentAVNSNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentAVNSNo)) { var pno = f.PaymentAVNSNo.Trim(); q = q.Where(x => x.PaymentAVNSNo == pno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.PaymentAVNSStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var hs = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == hs); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var ts = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == ts); }
        var pFromRaw = !string.IsNullOrWhiteSpace(f.PmtPeriodStartDTime) ? f.PmtPeriodStartDTime : f.PmtPeriodFrom;
        var pToRaw = !string.IsNullOrWhiteSpace(f.PmtPeriodEndDTime) ? f.PmtPeriodEndDTime : f.PmtPeriodTo;
        if (!string.IsNullOrWhiteSpace(pFromRaw) && DateTime.TryParse(pFromRaw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.PmtPeriodEndDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(pToRaw) && DateTime.TryParse(pToRaw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.PmtPeriodStartDTime <= dt.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var cf))
            q = q.Where(x => x.CreateDTime >= cf.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var ct))
            q = q.Where(x => x.CreateDTime < ct.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.PmtPeriodStartDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentAVNS>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentAVNS?> GetByIdAsync(int id)
        => await db.PmtPaymentAVNSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentAVNS?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentAVNSs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
    }

    public async Task<PmtPaymentAVNS> CreateHQAsync(PmtPaymentAVNSCreateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.PmtPeriodStartDTime) || !DateTime.TryParse(req.PmtPeriodStartDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_Input_PmtPeriodStartDTimeIsEmpty", "Ngày bắt đầu kỳ không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.PmtPeriodEndDTime) || !DateTime.TryParse(req.PmtPeriodEndDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_Input_PmtPeriodEndDTimeIsEmpty", "Ngày kết thúc kỳ không hợp lệ.");
        if (start.Date > end.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_InvalidInput", "Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        var no = string.IsNullOrWhiteSpace(req.PaymentAVNSNo) ? await GetSeqAsync() : req.PaymentAVNSNo.Trim();
        if (await db.PmtPaymentAVNSs.AsNoTracking().AnyAsync(x => x.PaymentAVNSNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoExist", $"Số thanh toán AVNS '{no}' đã tồn tại.", 409);

        var hasUnfinished = await db.PmtPaymentAVNSs.AsNoTracking()
            .AnyAsync(x => x.PaymentAVNSStatus != PaymentAVNSConst.Status.Finished
                && x.PaymentAVNSStatus != PaymentAVNSConst.Status.Rejected
                && x.PaymentAVNSStatus != PaymentAVNSConst.Status.Cancel);
        if (hasUnfinished)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_InvalidPrevPaymentAVNSStatus", "Còn chứng từ AVNS trước chưa hoàn thành (F/R/C).", 409);

        var overlap = await db.PmtPaymentAVNSs.AsNoTracking()
            .AnyAsync(x => x.PaymentAVNSStatus != PaymentAVNSConst.Status.Rejected
                && x.PaymentAVNSStatus != PaymentAVNSConst.Status.Cancel
                && x.PmtPeriodStartDTime <= end.Date && x.PmtPeriodEndDTime >= start.Date);
        if (overlap)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_Input_PmtPeriodOverlap", "Kỳ thanh toán AVNS bị trùng lặp.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
        {
            var existingVins = (await db.PmtPaymentAVNSDetails.AsNoTracking().Select(d => d.VIN).ToListAsync()).ToHashSet();
            var finished = await db.PmtPaymentAVNs.AsNoTracking().Include(x => x.Details)
                .Where(x => x.PaymentAVNStatus == PaymentAVNConst.Status.Finished
                    && x.CreateDTime >= start.Date && x.CreateDTime < end.Date.AddDays(1))
                .ToListAsync();
            foreach (var avn in finished)
            {
                foreach (var d in avn.Details)
                {
                    if (!existingVins.Contains(d.VIN))
                    {
                        existingVins.Add(d.VIN);
                        inputs.Add(new PmtPaymentAVNSDtlInput
                        {
                            VIN = d.VIN, EngineNo = d.EngineNo, AVNDate = d.AVNDate, AVNSerialNo = d.AVNSerialNo,
                            AVNScreenSerialNo = d.AVNScreenSerialNo, AVNCode = d.AVNCode, AVNName = d.AVNName,
                            UnitPrice = d.UnitPrice, VAT = avn.VAT, PaymentAVNNo = avn.PaymentAVNNo,
                            ModelCode = d.ModelCode, SpecCode = d.SpecCode, SpecDescription = d.SpecDescription, Remark = d.Remark
                        });
                    }
                }
            }
        }
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_InvalidInputDetail", "Không tìm thấy VIN hợp lệ trong kỳ thanh toán.");

        var resolvedVats = inputs.Select(d => d.VAT ?? req.VAT ?? 10m).Distinct().ToList();
        if (resolvedVats.Count > 1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_Create_Input_Detail_VATNotSame", "Chỉ lưu được khi các xe có chung VAT.");
        var vat = resolvedVats[0];

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = inputs.Select(d => new PmtPaymentAVNSDetail
            {
                PaymentAVNSNo = no,
                VIN = d.VIN.Trim(),
                EngineNo = d.EngineNo?.Trim(),
                AVNDate = d.AVNDate?.Trim(),
                AVNSerialNo = d.AVNSerialNo?.Trim(),
                AVNScreenSerialNo = d.AVNScreenSerialNo?.Trim(),
                AVNCode = d.AVNCode?.Trim(),
                AVNName = d.AVNName?.Trim(),
                UnitPrice = d.UnitPrice,
                VAT = vat,
                PaymentAVNNo = d.PaymentAVNNo?.Trim(),
                ModelCode = d.ModelCode?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                Remark = d.Remark?.Trim(),
                PaymentAVNSDtlStatus = PaymentAVNSConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var amtTotal = details.Sum(d => d.UnitPrice);
            var vatTotal = details.GroupBy(d => d.PaymentAVNNo ?? "")
                .Sum(g => Math.Round(g.Sum(x => x.UnitPrice) * vat * 0.01m, 0, MidpointRounding.AwayFromZero));

            var e = new PmtPaymentAVNS
            {
                PaymentAVNSNo = no,
                AmountTotal = amtTotal,
                VAT = vat,
                VATAmountTotal = vatTotal,
                PmtPeriodStartDTime = start.Date,
                PmtPeriodEndDTime = end.Date,
                CreateDTime = now,
                CreateBy = user,
                HTVSignStatus = PaymentAVNSConst.Status.Pending,
                TCMSSignStatus = PaymentAVNSConst.Status.Pending,
                PaymentAVNSStatus = PaymentAVNSConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentAVNSs.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVNS> UpdateHQAsync(string no, PmtPaymentAVNSUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNSConst.Status.Pending || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Chỉ được sửa khi chưa duyệt.");

        var vat = req.VAT ?? e.VAT;
        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            e.VAT = vat;
            if (req.Details != null && req.Details.Count > 0)
            {
                db.PmtPaymentAVNSDetails.RemoveRange(e.Details);
                e.Details = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).Select(d => new PmtPaymentAVNSDetail
                {
                    PmtPaymentAVNSId = e.Id,
                    PaymentAVNSNo = e.PaymentAVNSNo,
                    VIN = d.VIN.Trim(),
                    EngineNo = d.EngineNo?.Trim(),
                    AVNDate = d.AVNDate?.Trim(),
                    AVNSerialNo = d.AVNSerialNo?.Trim(),
                    AVNScreenSerialNo = d.AVNScreenSerialNo?.Trim(),
                    AVNCode = d.AVNCode?.Trim(),
                    AVNName = d.AVNName?.Trim(),
                    UnitPrice = d.UnitPrice,
                    VAT = vat,
                    PaymentAVNNo = d.PaymentAVNNo?.Trim(),
                    ModelCode = d.ModelCode?.Trim(),
                    SpecCode = d.SpecCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    Remark = d.Remark?.Trim(),
                    PaymentAVNSDtlStatus = PaymentAVNSConst.Status.Pending,
                    LogLUDateTime = now,
                    LogLUBy = user
                }).ToList();
                e.AmountTotal = e.Details.Sum(d => d.UnitPrice);
            }
            e.VATAmountTotal = Math.Round(e.AmountTotal * e.VAT / 100m, 0);
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVNS> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNSConst.Status.Pending || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVNSConst.Status.Approved1;
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVNS> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNSConst.Status.Approved1 || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVNSConst.Status.Approved2;
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVNS> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_TCMSESign_Input_EContractFileNameIsEmpty", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentAVNSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNSConst.Status.Approved2 || e.TCMSSignStatus != PaymentAVNSConst.Status.Pending || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Phải duyệt A2 trước khi TCMS ký.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = "A"; e.TCMSSignDTime = now; e.TCMSSignBy = user;
            e.FileName = fileName.Trim(); e.FilePath = $"/esign/{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVNS> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_HTVESign_Input_EContractFileNameIsEmpty", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentAVNSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNSConst.Status.Approved2 || e.TCMSSignStatus != "A" || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Phải TCMS ký trước khi HTV ký hoàn thành.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignDTime = now; e.HTVSignBy = user;
            e.PaymentAVNSStatus = PaymentAVNSConst.Status.Finished;
            e.FileName = fileName.Trim(); e.FilePath = $"/esign/{fileName.Trim()}";
            foreach (var d in e.Details) { d.PaymentAVNSDtlStatus = PaymentAVNSConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVNS> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if ((e.HTVSignStatus != PaymentAVNSConst.Status.Pending && e.HTVSignStatus != PaymentAVNSConst.Status.Approved1)
            || e.TCMSSignStatus != PaymentAVNSConst.Status.Pending || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Không thể từ chối ở trạng thái hiện tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVNSConst.Status.Rejected;
            e.PaymentAVNSStatus = PaymentAVNSConst.Status.Rejected;
            e.RejectDTime = now; e.RejectlBy = user;
            foreach (var d in e.Details) { d.PaymentAVNSDtlStatus = PaymentAVNSConst.Status.Rejected; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNSs.FirstOrDefaultAsync(x => x.PaymentAVNSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_PaymentAVNSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNSConst.Status.Pending || e.PaymentAVNSStatus != PaymentAVNSConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVNS_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PmtPaymentAVNSs.Remove(e);
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentAVNSSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentAVNSSearchFilter
        {
            KeyWord = filter.KeyWord, PaymentAVNSNo = filter.PaymentAVNSNo, VIN = filter.VIN,
            Status = filter.Status, HTVSignStatus = filter.HTVSignStatus, TCMSSignStatus = filter.TCMSSignStatus,
            PmtPeriodStartDTime = filter.PmtPeriodStartDTime, PmtPeriodEndDTime = filter.PmtPeriodEndDTime,
            PmtPeriodFrom = filter.PmtPeriodFrom, PmtPeriodTo = filter.PmtPeriodTo,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentAVNS");
        string[] hdr = ["STT", "PaymentAVNSNo", "PmtPeriodStart", "PmtPeriodEnd", "AmountTotal", "VAT", "VATAmountTotal", "Status"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentAVNSNo;
            ws.Cells[r, 3].Value = x.PmtPeriodStartDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 4].Value = x.PmtPeriodEndDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 5].Value = x.AmountTotal;
            ws.Cells[r, 6].Value = x.VAT;
            ws.Cells[r, 7].Value = x.VATAmountTotal;
            ws.Cells[r, 8].Value = x.PaymentAVNSStatus;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
