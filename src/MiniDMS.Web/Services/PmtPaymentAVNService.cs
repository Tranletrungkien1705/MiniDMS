using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentAVNSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentAVNNo { get; set; }
    public string? VIN { get; set; }
    public string? Status { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentAVNDtlInput
{
    public string VIN { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? EngineNo { get; set; }
    public string? AVNDate { get; set; }
    public string? AVNSerialNo { get; set; }
    public string? AVNScreenSerialNo { get; set; }
    public string? AVNCode { get; set; }
    public string? AVNName { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentAVNCreateReq
{
    public string? PaymentAVNNo { get; set; }
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentAVNDtlInput> Details { get; set; } = [];
}

public class PmtPaymentAVNUpdateReq
{
    public decimal? VAT { get; set; }
    public string? FileInvPath { get; set; }
    public string? FileInvName { get; set; }
    public List<PmtPaymentAVNDtlInput>? Details { get; set; }
}

public interface IPmtPaymentAVNService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentAVN>> SearchHQAsync(PmtPaymentAVNSearchFilter filter);
    Task<PmtPaymentAVN?> GetByIdAsync(int id);
    Task<PmtPaymentAVN?> GetByNoAsync(string no);
    Task<PmtPaymentAVN> CreateHQAsync(PmtPaymentAVNCreateReq req, string user);
    Task<PmtPaymentAVN> UpdateHQAsync(string no, PmtPaymentAVNUpdateReq req, string user);
    Task<PmtPaymentAVN> Approve1HQAsync(string no, string user);
    Task<PmtPaymentAVN> Approve2HQAsync(string no, string user);
    Task<PmtPaymentAVN> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentAVN> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentAVN> RejectHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentAVNSearchFilter filter);
}

public class PmtPaymentAVNService(AppDbContext db) : IPmtPaymentAVNService
{
    static PmtPaymentAVNService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PAVN{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentAVNs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentAVNNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentAVN>> SearchHQAsync(PmtPaymentAVNSearchFilter f)
    {
        var q = db.PmtPaymentAVNs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentAVNNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentAVNNo)) { var pno = f.PaymentAVNNo.Trim(); q = q.Where(x => x.PaymentAVNNo == pno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.PaymentAVNStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var hs = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == hs); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var ts = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == ts); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentAVN>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentAVN?> GetByIdAsync(int id)
        => await db.PmtPaymentAVNs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentAVN?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentAVNs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
    }

    public async Task<PmtPaymentAVN> CreateHQAsync(PmtPaymentAVNCreateReq req, string user)
    {
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Create_HQ", "VAT không được âm.");
        var no = string.IsNullOrWhiteSpace(req.PaymentAVNNo) ? await GetSeqAsync() : req.PaymentAVNNo.Trim();
        if (await db.PmtPaymentAVNs.AsNoTracking().AnyAsync(x => x.PaymentAVNNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoExist", $"Số thanh toán AVN '{no}' đã tồn tại.", 409);

        var hasUnfinished = await db.PmtPaymentAVNs.AsNoTracking()
            .AnyAsync(x => x.PaymentAVNStatus != PaymentAVNConst.Status.Finished
                && x.PaymentAVNStatus != PaymentAVNConst.Status.Rejected);
        if (hasUnfinished)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Create_InvalidPrevPaymentAVNStatus", "Còn thanh toán AVN trước chưa hoàn thành (F/R).", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Save_Input_Pmt_PaymentAVNDetailTblNotFound", "Chi tiết VIN thanh toán AVN không được rỗng.");
        if (inputs.Any(d => d.UnitPrice < 0))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Save_InvalidVIN", "Đơn giá không được âm.");

        var reqVins = inputs.Select(d => d.VIN.Trim()).Distinct().ToList();
        var dupVin = await db.PmtPaymentAVNDetails.AsNoTracking()
            .Where(d => reqVins.Contains(d.VIN)
                && d.Header != null
                && d.Header.PaymentAVNStatus != PaymentAVNConst.Status.Rejected
                && d.Header.PaymentAVNStatus != PaymentAVNConst.Status.Cancel)
            .Select(d => d.VIN)
            .FirstOrDefaultAsync();
        if (dupVin != null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Create_Input_Detail_VINExistPaymentAVN", $"VIN '{dupVin}' đã tồn tại trong thanh toán AVN khác chưa R/C.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = inputs.Select(d => new PmtPaymentAVNDetail
            {
                PaymentAVNNo = no,
                VIN = d.VIN.Trim(),
                ModelCode = d.ModelCode?.Trim(),
                ModelName = d.ModelName?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                ColorCode = d.ColorCode?.Trim(),
                ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                EngineNo = d.EngineNo?.Trim(),
                AVNDate = d.AVNDate?.Trim(),
                AVNSerialNo = d.AVNSerialNo?.Trim(),
                AVNScreenSerialNo = d.AVNScreenSerialNo?.Trim(),
                AVNCode = d.AVNCode?.Trim(),
                AVNName = d.AVNName?.Trim(),
                UnitPrice = d.UnitPrice,
                Remark = d.Remark?.Trim(),
                PaymentAVNDtlStatus = PaymentAVNConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var e = new PmtPaymentAVN
            {
                PaymentAVNNo = no,
                AmountTotal = details.Sum(d => d.UnitPrice),
                VAT = req.VAT,
                CreateDTime = now,
                CreateBy = user,
                HTVSignStatus = PaymentAVNConst.Status.Pending,
                TCMSSignStatus = PaymentAVNConst.Status.Pending,
                PaymentAVNStatus = PaymentAVNConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentAVNs.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVN> UpdateHQAsync(string no, PmtPaymentAVNUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNConst.Status.Pending || e.TCMSSignStatus != PaymentAVNConst.Status.Pending || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Chỉ được sửa khi chưa duyệt (HTVSignStatus=P, TCMSSignStatus=P, Status=P).");

        var vat = req.VAT ?? e.VAT;
        if (vat < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Save_HQ", "VAT không được âm.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            e.VAT = vat;
            if (req.FileInvPath != null) e.FileInvPath = req.FileInvPath.Trim();
            if (req.FileInvName != null) e.FileInvName = req.FileInvName.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                if (req.Details.Any(d => d.UnitPrice < 0))
                    throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Save_InvalidVIN", "Đơn giá không được âm.");
                foreach (var d in req.Details.Where(x => !string.IsNullOrWhiteSpace(x.VIN)))
                {
                    var vin = d.VIN.Trim();
                    var existing = e.Details.FirstOrDefault(x => x.PaymentAVNNo == e.PaymentAVNNo && x.VIN == vin);
                    if (existing != null)
                    {
                        existing.ModelCode = d.ModelCode?.Trim() ?? existing.ModelCode;
                        existing.ModelName = d.ModelName?.Trim() ?? existing.ModelName;
                        existing.SpecCode = d.SpecCode?.Trim() ?? existing.SpecCode;
                        existing.SpecDescription = d.SpecDescription?.Trim() ?? existing.SpecDescription;
                        existing.ColorCode = d.ColorCode?.Trim() ?? existing.ColorCode;
                        existing.ColorExtNameVN = d.ColorExtNameVN?.Trim() ?? existing.ColorExtNameVN;
                        existing.EngineNo = d.EngineNo?.Trim() ?? existing.EngineNo;
                        existing.AVNDate = d.AVNDate?.Trim() ?? existing.AVNDate;
                        existing.AVNSerialNo = d.AVNSerialNo?.Trim() ?? existing.AVNSerialNo;
                        existing.AVNScreenSerialNo = d.AVNScreenSerialNo?.Trim() ?? existing.AVNScreenSerialNo;
                        existing.AVNCode = d.AVNCode?.Trim() ?? existing.AVNCode;
                        existing.AVNName = d.AVNName?.Trim() ?? existing.AVNName;
                        existing.UnitPrice = d.UnitPrice;
                        existing.Remark = d.Remark?.Trim() ?? existing.Remark;
                        existing.LogLUDateTime = now;
                        existing.LogLUBy = user;
                    }
                    else
                    {
                        e.Details.Add(new PmtPaymentAVNDetail
                        {
                            PmtPaymentAVNId = e.Id,
                            PaymentAVNNo = e.PaymentAVNNo,
                            VIN = vin,
                            ModelCode = d.ModelCode?.Trim(),
                            ModelName = d.ModelName?.Trim(),
                            SpecCode = d.SpecCode?.Trim(),
                            SpecDescription = d.SpecDescription?.Trim(),
                            ColorCode = d.ColorCode?.Trim(),
                            ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                            EngineNo = d.EngineNo?.Trim(),
                            AVNDate = d.AVNDate?.Trim(),
                            AVNSerialNo = d.AVNSerialNo?.Trim(),
                            AVNScreenSerialNo = d.AVNScreenSerialNo?.Trim(),
                            AVNCode = d.AVNCode?.Trim(),
                            AVNName = d.AVNName?.Trim(),
                            UnitPrice = d.UnitPrice,
                            Remark = d.Remark?.Trim(),
                            PaymentAVNDtlStatus = PaymentAVNConst.Status.Pending,
                            LogLUDateTime = now,
                            LogLUBy = user
                        });
                    }
                }
                e.AmountTotal = e.Details.Sum(d => d.UnitPrice);
            }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVN> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Approve1_Input_PaymentAVNNoIsEmpty", "Số thanh toán AVN không được rỗng.");
        var e = await db.PmtPaymentAVNs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNConst.Status.Pending || e.TCMSSignStatus != PaymentAVNConst.Status.Pending || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVNConst.Status.Approved1;
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVN> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_Approve2_Input_PaymentAVNNoIsEmpty", "Số thanh toán AVN không được rỗng.");
        var e = await db.PmtPaymentAVNs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNConst.Status.Approved1 || e.TCMSSignStatus != PaymentAVNConst.Status.Pending || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVNConst.Status.Approved2;
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVN> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_TCMSESign_HQ", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentAVNs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNConst.Status.Approved2 || e.TCMSSignStatus != PaymentAVNConst.Status.Pending || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Phải duyệt A2 trước khi TCMS ký.");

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

    public async Task<PmtPaymentAVN> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_HTVESign_HQ", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentAVNs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNConst.Status.Approved2 || e.TCMSSignStatus != "A" || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Phải TCMS ký trước khi HTV ký hoàn thành.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignDTime = now; e.HTVSignBy = user;
            e.PaymentAVNStatus = PaymentAVNConst.Status.Finished;
            e.FileName = fileName.Trim(); e.FilePath = $"/esign/{fileName.Trim()}";
            foreach (var d in e.Details) { d.PaymentAVNDtlStatus = PaymentAVNConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVN> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if ((e.HTVSignStatus != PaymentAVNConst.Status.Pending && e.HTVSignStatus != PaymentAVNConst.Status.Approved1)
            || e.TCMSSignStatus != PaymentAVNConst.Status.Pending || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Không thể từ chối ở trạng thái hiện tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVNConst.Status.Rejected;
            e.PaymentAVNStatus = PaymentAVNConst.Status.Rejected;
            e.RejectDTime = now; e.RejectBy = user;
            foreach (var d in e.Details) { d.PaymentAVNDtlStatus = PaymentAVNConst.Status.Rejected; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVNs.FirstOrDefaultAsync(x => x.PaymentAVNNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_PaymentAVNNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVNConst.Status.Pending || e.PaymentAVNStatus != PaymentAVNConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVN_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PmtPaymentAVNs.Remove(e);
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentAVNSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentAVNSearchFilter
        {
            KeyWord = filter.KeyWord, PaymentAVNNo = filter.PaymentAVNNo, VIN = filter.VIN,
            Status = filter.Status, HTVSignStatus = filter.HTVSignStatus, TCMSSignStatus = filter.TCMSSignStatus,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentAVN");
        string[] hdr = ["STT", "PaymentAVNNo", "AmountTotal", "VAT", "HTVSignStatus", "TCMSSignStatus", "PaymentAVNStatus", "CreateDTime"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentAVNNo;
            ws.Cells[r, 3].Value = x.AmountTotal;
            ws.Cells[r, 4].Value = x.VAT;
            ws.Cells[r, 5].Value = x.HTVSignStatus;
            ws.Cells[r, 6].Value = x.TCMSSignStatus;
            ws.Cells[r, 7].Value = x.PaymentAVNStatus;
            ws.Cells[r, 8].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
