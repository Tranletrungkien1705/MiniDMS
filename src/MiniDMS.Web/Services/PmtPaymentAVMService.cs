using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentAVMSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentAVMNo { get; set; }
    public string? VIN { get; set; }
    public string? Status { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentAVMDtlInput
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

public class PmtPaymentAVMCreateReq
{
    public string? PaymentAVMNo { get; set; }
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentAVMDtlInput> Details { get; set; } = [];
}

public class PmtPaymentAVMUpdateReq
{
    public decimal? VAT { get; set; }
    public string? FileInvPath { get; set; }
    public string? FileInvName { get; set; }
    public List<PmtPaymentAVMDtlInput>? Details { get; set; }
}

public interface IPmtPaymentAVMService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentAVM>> SearchHQAsync(PmtPaymentAVMSearchFilter filter);
    Task<PmtPaymentAVM?> GetByIdAsync(int id);
    Task<PmtPaymentAVM?> GetByNoAsync(string no);
    Task<PmtPaymentAVM> CreateHQAsync(PmtPaymentAVMCreateReq req, string user);
    Task<PmtPaymentAVM> UpdateHQAsync(string no, PmtPaymentAVMUpdateReq req, string user);
    Task<PmtPaymentAVM> Approve1HQAsync(string no, string user);
    Task<PmtPaymentAVM> Approve2HQAsync(string no, string user);
    Task<PmtPaymentAVM> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentAVM> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentAVM> RejectHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentAVMSearchFilter filter);
}

public class PmtPaymentAVMService(AppDbContext db) : IPmtPaymentAVMService
{
    static PmtPaymentAVMService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PAVM{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentAVMs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentAVMNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentAVM>> SearchHQAsync(PmtPaymentAVMSearchFilter f)
    {
        var q = db.PmtPaymentAVMs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentAVMNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentAVMNo)) { var pno = f.PaymentAVMNo.Trim(); q = q.Where(x => x.PaymentAVMNo == pno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.PaymentAVMStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var hs = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == hs); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var ts = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == ts); }
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeFrom) && DateTime.TryParse(f.CreateDTimeFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreateDTimeTo) && DateTime.TryParse(f.CreateDTimeTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentAVM>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentAVM?> GetByIdAsync(int id)
        => await db.PmtPaymentAVMs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentAVM?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentAVMs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
    }

    public async Task<PmtPaymentAVM> CreateHQAsync(PmtPaymentAVMCreateReq req, string user)
    {
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Create_HQ", "VAT không được âm.");
        var no = string.IsNullOrWhiteSpace(req.PaymentAVMNo) ? await GetSeqAsync() : req.PaymentAVMNo.Trim();
        if (await db.PmtPaymentAVMs.AsNoTracking().AnyAsync(x => x.PaymentAVMNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoExist", $"Số thanh toán AVM '{no}' đã tồn tại.", 409);

        var hasUnfinished = await db.PmtPaymentAVMs.AsNoTracking()
            .AnyAsync(x => x.PaymentAVMStatus != PaymentAVMConst.Status.Finished
                && x.PaymentAVMStatus != PaymentAVMConst.Status.Rejected);
        if (hasUnfinished)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Create_InvalidPrevPaymentAVMStatus", "Chỉ tạo được thanh toán khi các thanh toán trước đó đều có trạng thái F hoặc R.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Save_Input_Pmt_PaymentAVMDetailTblNotFound", "Chi tiết VIN thanh toán AVM không được rỗng.");
        if (inputs.Any(d => d.UnitPrice < 0))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Save_InvalidVIN", "Đơn giá thiết bị AVM không được âm.");

        var reqVins = inputs.Select(d => d.VIN.Trim()).Distinct().ToList();
        var dupVin = await db.PmtPaymentAVMDetails.AsNoTracking()
            .Where(d => reqVins.Contains(d.VIN)
                && d.Header != null
                && d.Header.PaymentAVMStatus != PaymentAVMConst.Status.Rejected
                && d.Header.PaymentAVMStatus != PaymentAVMConst.Status.Cancel)
            .Select(d => d.VIN)
            .FirstOrDefaultAsync();
        if (dupVin != null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Create_Input_Detail_VINExistPaymentAVM", $"VIN '{dupVin}' đã tồn tại trong chứng từ thanh toán AVM khác chưa R/C.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = inputs.Select(d => new PmtPaymentAVMDetail
            {
                PaymentAVMNo = no,
                VIN = d.VIN.Trim(),
                EngineNo = d.EngineNo?.Trim(),
                InStorageDate = d.InStorageDate?.Trim(),
                InvoiceDateFactory = d.InvoiceDateFactory?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                AVMCode = d.AVMCode?.Trim(),
                UnitPrice = d.UnitPrice,
                Remark = d.Remark?.Trim(),
                PaymentAVMDtlStatus = PaymentAVMConst.Status.Pending,
                ModelCode = d.ModelCode?.Trim(),
                ModelName = d.ModelName?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                ColorCode = d.ColorCode?.Trim(),
                ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                AVMName = d.AVMName?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var e = new PmtPaymentAVM
            {
                PaymentAVMNo = no,
                AmountTotal = details.Sum(d => d.UnitPrice),
                VAT = req.VAT,
                CreateDTime = now,
                CreateBy = user,
                HTVSignStatus = PaymentAVMConst.Status.Pending,
                TCMSSignStatus = PaymentAVMConst.Status.Pending,
                PaymentAVMStatus = PaymentAVMConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentAVMs.Add(e);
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

    public async Task<PmtPaymentAVM> UpdateHQAsync(string no, PmtPaymentAVMUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVMs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy thanh toán AVM '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVMConst.Status.Pending || e.TCMSSignStatus != PaymentAVMConst.Status.Pending || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", $"Chỉ được sửa khi chưa duyệt (HTVSignStatus=P, TCMSSignStatus=P, Status=P).");

        var vat = req.VAT ?? e.VAT;
        if (vat < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Save_HQ", "VAT không được âm.");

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
                    throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Save_InvalidVIN", "Đơn giá không được âm.");
                foreach (var d in req.Details.Where(x => !string.IsNullOrWhiteSpace(x.VIN)))
                {
                    var vin = d.VIN.Trim();
                    var existing = e.Details.FirstOrDefault(x => x.PaymentAVMNo == e.PaymentAVMNo && x.VIN == vin);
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
                        e.Details.Add(new PmtPaymentAVMDetail
                        {
                            PmtPaymentAVMId = e.Id,
                            PaymentAVMNo = e.PaymentAVMNo,
                            VIN = vin,
                            EngineNo = d.EngineNo?.Trim(),
                            InStorageDate = d.InStorageDate?.Trim(),
                            InvoiceDateFactory = d.InvoiceDateFactory?.Trim(),
                            SpecCode = d.SpecCode?.Trim(),
                            AVMCode = d.AVMCode?.Trim(),
                            UnitPrice = d.UnitPrice,
                            Remark = d.Remark?.Trim(),
                            PaymentAVMDtlStatus = PaymentAVMConst.Status.Pending,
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

    public async Task<PmtPaymentAVM> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Approve1_Input_PaymentAVMNoIsEmpty", "Số thanh toán AVM không được rỗng.");
        var e = await db.PmtPaymentAVMs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVMConst.Status.Pending || e.TCMSSignStatus != PaymentAVMConst.Status.Pending || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVMConst.Status.Approved1;
            e.App1DTime = now;
            e.App1By = user;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVM> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_Approve2_Input_PaymentAVMNoIsEmpty", "Số thanh toán AVM không được rỗng.");
        var e = await db.PmtPaymentAVMs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVMConst.Status.Approved1 || e.TCMSSignStatus != PaymentAVMConst.Status.Pending || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVMConst.Status.Approved2;
            e.App2DTime = now;
            e.App2By = user;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVM> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_TCMSESign_HQ", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentAVMs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVMConst.Status.Approved2 || e.TCMSSignStatus != PaymentAVMConst.Status.Pending || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", "Phải duyệt A2 trước khi TCMS ký.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = "A";
            e.TCMSSignDTime = now;
            e.TCMSSignBy = user;
            e.FileName = fileName.Trim();
            e.FilePath = $"/esign/{fileName.Trim()}";
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVM> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_HTVESign_HQ", "Tên file ký điện tử không được rỗng.");
        var e = await db.PmtPaymentAVMs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVMConst.Status.Approved2 || e.TCMSSignStatus != "A" || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", "Phải TCMS ký trước khi HTV ký hoàn thành.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignDTime = now;
            e.HTVSignBy = user;
            e.PaymentAVMStatus = PaymentAVMConst.Status.Finished;
            e.FileName = fileName.Trim();
            e.FilePath = $"/esign/{fileName.Trim()}";
            foreach (var d in e.Details) { d.PaymentAVMDtlStatus = PaymentAVMConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<PmtPaymentAVM> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVMs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if ((e.HTVSignStatus != PaymentAVMConst.Status.Pending && e.HTVSignStatus != PaymentAVMConst.Status.Approved1)
            || e.TCMSSignStatus != PaymentAVMConst.Status.Pending || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", "Không thể từ chối ở trạng thái hiện tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PaymentAVMConst.Status.Rejected;
            e.PaymentAVMStatus = PaymentAVMConst.Status.Rejected;
            e.RejectDTime = now;
            e.RejectBy = user;
            foreach (var d in e.Details) { d.PaymentAVMDtlStatus = PaymentAVMConst.Status.Rejected; d.LogLUDateTime = now; d.LogLUBy = user; }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentAVMs.FirstOrDefaultAsync(x => x.PaymentAVMNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_PaymentAVMNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != PaymentAVMConst.Status.Pending || e.PaymentAVMStatus != PaymentAVMConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVM_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PmtPaymentAVMs.Remove(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentAVMSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentAVMSearchFilter
        {
            KeyWord = filter.KeyWord, PaymentAVMNo = filter.PaymentAVMNo, VIN = filter.VIN,
            Status = filter.Status, HTVSignStatus = filter.HTVSignStatus, TCMSSignStatus = filter.TCMSSignStatus,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentAVM");
        string[] hdr = ["STT", "PaymentAVMNo", "AmountTotal", "VAT", "HTVSignStatus", "TCMSSignStatus", "PaymentAVMStatus", "CreateDTime"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentAVMNo;
            ws.Cells[r, 3].Value = x.AmountTotal;
            ws.Cells[r, 4].Value = x.VAT;
            ws.Cells[r, 5].Value = x.HTVSignStatus;
            ws.Cells[r, 6].Value = x.TCMSSignStatus;
            ws.Cells[r, 7].Value = x.PaymentAVMStatus;
            ws.Cells[r, 8].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
