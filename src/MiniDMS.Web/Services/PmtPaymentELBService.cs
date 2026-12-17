using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentELBSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentELBNo { get; set; }
    public string? VIN { get; set; }
    public string? Status { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentELBDtlInput
{
    public string VIN { get; set; } = "";
    public string? EngineNo { get; set; }
    public string? InStorageDate { get; set; }
    public string? InvoiceDateFactory { get; set; }
    public string? SpecCode { get; set; }
    public string? AVMCode { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Remark { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? AVMName { get; set; }
}

public class PmtPaymentELBCreateReq
{
    public string? PaymentELBNo { get; set; }
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentELBDtlInput> Details { get; set; } = [];
}

public class PmtPaymentELBUpdateReq
{
    public decimal? VAT { get; set; }
    public string? FileInvPath { get; set; }
    public string? FileInvName { get; set; }
    public List<PmtPaymentELBDtlInput>? Details { get; set; }
}

public interface IPmtPaymentELBService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentELB>> SearchHQAsync(PmtPaymentELBSearchFilter filter);
    Task<PmtPaymentELB?> GetByIdAsync(int id);
    Task<PmtPaymentELB?> GetByNoAsync(string no);
    Task<PmtPaymentELB> CreateHQAsync(PmtPaymentELBCreateReq req, string user);
    Task<PmtPaymentELB> UpdateHQAsync(string no, PmtPaymentELBUpdateReq req, string user);
    Task<PmtPaymentELB> Approve1HQAsync(string no, string user);
    Task<PmtPaymentELB> Approve2HQAsync(string no, string user);
    Task<PmtPaymentELB> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentELB> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentELB> RejectHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentELBSearchFilter filter);
}

public class PmtPaymentELBService(AppDbContext db) : IPmtPaymentELBService
{
    static PmtPaymentELBService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PELB{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentELBs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentELBNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentELB>> SearchHQAsync(PmtPaymentELBSearchFilter f)
    {
        var q = db.PmtPaymentELBs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentELBNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentELBNo)) { var pno = f.PaymentELBNo.Trim(); q = q.Where(x => x.PaymentELBNo == pno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.PaymentELBStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var hs = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == hs); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var ts = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == ts); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentELB>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentELB?> GetByIdAsync(int id)
        => await db.PmtPaymentELBs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentELB?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentELBs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentELBNo == k);
    }

    public async Task<PmtPaymentELB> CreateHQAsync(PmtPaymentELBCreateReq req, string user)
    {
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Create_HQ", "VAT không được âm.");
        var no = string.IsNullOrWhiteSpace(req.PaymentELBNo) ? await GetSeqAsync() : req.PaymentELBNo.Trim();
        if (await db.PmtPaymentELBs.AsNoTracking().AnyAsync(x => x.PaymentELBNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoExist", $"Số thanh toán ELB '{no}' đã tồn tại.", 409);

        var hasUnfinished = await db.PmtPaymentELBs.AsNoTracking()
            .AnyAsync(x => x.PaymentELBStatus != PaymentELBConst.Status.Finished
                && x.PaymentELBStatus != PaymentELBConst.Status.Rejected);
        if (hasUnfinished)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Create_InvalidPrevPaymentELBStatus", "Còn thanh toán ELB trước chưa hoàn thành (F/R).", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Save_Input_Pmt_PaymentELBDetailTblNotFound", "Chi tiết VIN thanh toán ELB không được rỗng.");
        if (inputs.Any(d => d.UnitPrice < 0))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Save_InvalidVIN", "Đơn giá không được âm.");

        var reqVins = inputs.Select(d => d.VIN.Trim()).Distinct().ToList();
        var dupVin = await db.PmtPaymentELBDetails.AsNoTracking()
            .Where(d => reqVins.Contains(d.VIN)
                && d.Header != null
                && d.Header.PaymentELBStatus != PaymentELBConst.Status.Rejected
                && d.Header.PaymentELBStatus != PaymentELBConst.Status.Cancel)
            .Select(d => d.VIN)
            .FirstOrDefaultAsync();
        if (dupVin != null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Create_Input_Detail_VINExistPaymentELB", $"VIN '{dupVin}' đã tồn tại trong thanh toán ELB khác chưa R/C.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = inputs.Select(d => new PmtPaymentELBDetail
            {
                PaymentELBNo = no,
                VIN = d.VIN.Trim(),
                EngineNo = d.EngineNo?.Trim(),
                InStorageDate = d.InStorageDate?.Trim(),
                InvoiceDateFactory = d.InvoiceDateFactory?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                AVMCode = d.AVMCode?.Trim(),
                UnitPrice = d.UnitPrice,
                Remark = d.Remark?.Trim(),
                PaymentELBDtlStatus = PaymentELBConst.Status.Pending,
                ModelCode = d.ModelCode?.Trim(),
                ModelName = d.ModelName?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                ColorCode = d.ColorCode?.Trim(),
                ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                AVMName = d.AVMName?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var e = new PmtPaymentELB
            {
                PaymentELBNo = no,
                AmountTotal = details.Sum(d => d.UnitPrice),
                VAT = req.VAT,
                CreateDTime = now,
                CreateBy = user,
                HTVSignStatus = PaymentELBConst.Status.Pending,
                TCMSSignStatus = PaymentELBConst.Status.Pending,
                PaymentELBStatus = PaymentELBConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentELBs.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentELB> UpdateHQAsync(string no, PmtPaymentELBUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentELBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentELBConst.Status.Pending || e.TCMSSignStatus != PaymentELBConst.Status.Pending || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Chỉ được sửa khi chưa duyệt (HTVSignStatus=P, TCMSSignStatus=P, Status=P).");

        var vat = req.VAT ?? e.VAT;
        if (vat < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Save_HQ", "VAT không được âm.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            e.VAT = vat;
            if (req.FileInvPath != null) { e.FileInvPath = req.FileInvPath.Trim(); e.FileInvUpDTime = now; e.FileInvUpBy = user; }
            if (req.FileInvName != null) e.FileInvName = req.FileInvName.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                if (req.Details.Any(d => d.UnitPrice < 0))
                    throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Save_InvalidVIN", "Đơn giá không được âm.");
                foreach (var d in req.Details.Where(x => !string.IsNullOrWhiteSpace(x.VIN)))
                {
                    var vin = d.VIN.Trim();
                    var existing = e.Details.FirstOrDefault(x => x.PaymentELBNo == e.PaymentELBNo && x.VIN == vin);
                    if (existing != null)
                    {
                        existing.EngineNo = d.EngineNo?.Trim() ?? existing.EngineNo;
                        existing.InStorageDate = d.InStorageDate?.Trim() ?? existing.InStorageDate;
                        existing.InvoiceDateFactory = d.InvoiceDateFactory?.Trim() ?? existing.InvoiceDateFactory;
                        existing.SpecCode = d.SpecCode?.Trim() ?? existing.SpecCode;
                        existing.AVMCode = d.AVMCode?.Trim() ?? existing.AVMCode;
                        existing.UnitPrice = d.UnitPrice;
                        existing.Remark = d.Remark?.Trim() ?? existing.Remark;
                        existing.ModelCode = d.ModelCode?.Trim() ?? existing.ModelCode;
                        existing.ModelName = d.ModelName?.Trim() ?? existing.ModelName;
                        existing.SpecDescription = d.SpecDescription?.Trim() ?? existing.SpecDescription;
                        existing.ColorCode = d.ColorCode?.Trim() ?? existing.ColorCode;
                        existing.ColorExtNameVN = d.ColorExtNameVN?.Trim() ?? existing.ColorExtNameVN;
                        existing.AVMName = d.AVMName?.Trim() ?? existing.AVMName;
                        existing.LogLUDateTime = now;
                        existing.LogLUBy = user;
                    }
                    else
                    {
                        e.Details.Add(new PmtPaymentELBDetail
                        {
                            PmtPaymentELBId = e.Id,
                            PaymentELBNo = e.PaymentELBNo,
                            VIN = vin,
                            EngineNo = d.EngineNo?.Trim(),
                            InStorageDate = d.InStorageDate?.Trim(),
                            InvoiceDateFactory = d.InvoiceDateFactory?.Trim(),
                            SpecCode = d.SpecCode?.Trim(),
                            AVMCode = d.AVMCode?.Trim(),
                            UnitPrice = d.UnitPrice,
                            Remark = d.Remark?.Trim(),
                            PaymentELBDtlStatus = PaymentELBConst.Status.Pending,
                            ModelCode = d.ModelCode?.Trim(),
                            ModelName = d.ModelName?.Trim(),
                            SpecDescription = d.SpecDescription?.Trim(),
                            ColorCode = d.ColorCode?.Trim(),
                            ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                            AVMName = d.AVMName?.Trim(),
                            LogLUDateTime = now,
                            LogLUBy = user
                        });
                    }
                }
                e.AmountTotal = e.Details.Sum(d => d.UnitPrice);
            }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentELB> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Approve1_Input_PaymentELBNoIsEmpty", "Số thanh toán ELB không được rỗng.");
        var e = await db.PmtPaymentELBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentELBConst.Status.Pending || e.TCMSSignStatus != PaymentELBConst.Status.Pending || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentELBConst.Status.Approved1;
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentELB> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_Approve2_Input_PaymentELBNoIsEmpty", "Số thanh toán ELB không được rỗng.");
        var e = await db.PmtPaymentELBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentELBConst.Status.Approved1 || e.TCMSSignStatus != PaymentELBConst.Status.Pending || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentELBConst.Status.Approved2;
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentELB> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_TCMSESign_HQ", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentELBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentELBConst.Status.Approved2 || e.TCMSSignStatus != PaymentELBConst.Status.Pending || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Phải duyệt A2 trước khi TCMS ký.");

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

    public async Task<PmtPaymentELB> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_HTVESign_HQ", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentELBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentELBConst.Status.Approved2 || e.TCMSSignStatus != "A" || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Phải TCMS ký trước khi HTV ký hoàn thành.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignDTime = now; e.HTVSignBy = user;
            e.PaymentELBStatus = PaymentELBConst.Status.Finished;
            e.FileName = fileName.Trim(); e.FilePath = $"/esign/{fileName.Trim()}";
            foreach (var d in e.Details) { d.PaymentELBDtlStatus = PaymentELBConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentELB> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentELBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if ((e.HTVSignStatus != PaymentELBConst.Status.Pending && e.HTVSignStatus != PaymentELBConst.Status.Approved1)
            || e.TCMSSignStatus != PaymentELBConst.Status.Pending || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Không thể từ chối ở trạng thái hiện tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentELBConst.Status.Rejected;
            e.PaymentELBStatus = PaymentELBConst.Status.Rejected;
            e.RejectDTime = now; e.RejectBy = user;
            foreach (var d in e.Details) { d.PaymentELBDtlStatus = PaymentELBConst.Status.Rejected; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentELBs.FirstOrDefaultAsync(x => x.PaymentELBNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_PaymentELBNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentELBConst.Status.Pending || e.PaymentELBStatus != PaymentELBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELB_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PmtPaymentELBs.Remove(e);
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentELBSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentELBSearchFilter
        {
            KeyWord = filter.KeyWord, PaymentELBNo = filter.PaymentELBNo, VIN = filter.VIN,
            Status = filter.Status, HTVSignStatus = filter.HTVSignStatus, TCMSSignStatus = filter.TCMSSignStatus,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentELB");
        string[] hdr = ["STT", "PaymentELBNo", "AmountTotal", "VAT", "HTVSignStatus", "TCMSSignStatus", "PaymentELBStatus", "CreateDTime"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentELBNo;
            ws.Cells[r, 3].Value = x.AmountTotal;
            ws.Cells[r, 4].Value = x.VAT;
            ws.Cells[r, 5].Value = x.HTVSignStatus;
            ws.Cells[r, 6].Value = x.TCMSSignStatus;
            ws.Cells[r, 7].Value = x.PaymentELBStatus;
            ws.Cells[r, 8].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
