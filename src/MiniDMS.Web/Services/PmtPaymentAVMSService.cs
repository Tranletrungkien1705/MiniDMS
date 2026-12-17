using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentAVMSSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentAVMSNo { get; set; }
    public string? VIN { get; set; }
    public string? PmtPeriodStartDTime { get; set; }
    public string? PmtPeriodEndDTime { get; set; }
    public string? PmtPeriodFrom { get; set; }
    public string? PmtPeriodTo { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentAVMSDtlInput
{
    public string VIN { get; set; } = "";
    public string? EngineNo { get; set; }
    public string? SpecCode { get; set; }
    public string? AVMCode { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? VAT { get; set; }
    public string? PaymentAVMNo { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentAVMSCreateReq
{
    public string? PaymentAVMSNo { get; set; }
    public string PmtPeriodStartDTime { get; set; } = "";
    public string PmtPeriodEndDTime { get; set; } = "";
    public decimal? VAT { get; set; }
    public List<PmtPaymentAVMSDtlInput>? Details { get; set; }
}

public interface IPmtPaymentAVMSService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentAVMS>> SearchHQAsync(PmtPaymentAVMSSearchFilter filter);
    Task<PmtPaymentAVMS?> GetByIdAsync(int id);
    Task<PmtPaymentAVMS?> GetByNoAsync(string no);
    Task<PmtPaymentAVMS> CreateHQAsync(PmtPaymentAVMSCreateReq req, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentAVMSSearchFilter filter);
}

public class PmtPaymentAVMSService(AppDbContext db) : IPmtPaymentAVMSService
{
    static PmtPaymentAVMSService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PAVMS{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentAVMSs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentAVMSNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentAVMS>> SearchHQAsync(PmtPaymentAVMSSearchFilter f)
    {
        var q = db.PmtPaymentAVMSs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentAVMSNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentAVMSNo)) { var pno = f.PaymentAVMSNo.Trim(); q = q.Where(x => x.PaymentAVMSNo == pno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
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
        return new PagedResult<PmtPaymentAVMS>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentAVMS?> GetByIdAsync(int id)
        => await db.PmtPaymentAVMSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentAVMS?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentAVMSs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentAVMSNo == k);
    }

    public async Task<PmtPaymentAVMS> CreateHQAsync(PmtPaymentAVMSCreateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.PmtPeriodStartDTime) || !DateTime.TryParse(req.PmtPeriodStartDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_Create_Input_PmtPeriodStartDTimeIsEmpty", "Ngày bắt đầu kỳ thanh toán không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.PmtPeriodEndDTime) || !DateTime.TryParse(req.PmtPeriodEndDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_Create_Input_PmtPeriodEndDTimeIsEmpty", "Ngày kết thúc kỳ thanh toán không hợp lệ.");
        if (start.Date > end.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_Create_InvalidInput", "Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        var no = string.IsNullOrWhiteSpace(req.PaymentAVMSNo) ? await GetSeqAsync() : req.PaymentAVMSNo.Trim();
        if (await db.PmtPaymentAVMSs.AsNoTracking().AnyAsync(x => x.PaymentAVMSNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_CheckDB_PaymentAVMSNoExist", $"Số thanh toán AVMS '{no}' đã tồn tại.", 409);

        var overlap = await db.PmtPaymentAVMSs.AsNoTracking()
            .AnyAsync(x => x.PmtPeriodStartDTime <= end.Date && x.PmtPeriodEndDTime >= start.Date);
        if (overlap)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_Create_Input_PmtPeriodOverlap", "Kỳ thanh toán bị trùng lặp với kỳ đã tồn tại.", 409);

        var detailsInput = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (detailsInput.Count == 0)
        {
            var existingVins = (await db.PmtPaymentAVMSDetails.AsNoTracking().Select(d => d.VIN).ToListAsync()).ToHashSet();
            var finishedAvms = await db.PmtPaymentAVMs.AsNoTracking().Include(x => x.Details)
                .Where(x => x.PaymentAVMStatus == PaymentAVMConst.Status.Finished
                    && x.CreateDTime >= start.Date && x.CreateDTime < end.Date.AddDays(1))
                .ToListAsync();
            foreach (var avm in finishedAvms)
            {
                foreach (var d in avm.Details)
                {
                    if (!existingVins.Contains(d.VIN))
                    {
                        existingVins.Add(d.VIN);
                        detailsInput.Add(new PmtPaymentAVMSDtlInput
                        {
                            VIN = d.VIN,
                            EngineNo = d.EngineNo,
                            SpecCode = d.SpecCode,
                            AVMCode = d.AVMCode,
                            UnitPrice = d.UnitPrice,
                            VAT = avm.VAT,
                            PaymentAVMNo = avm.PaymentAVMNo,
                            ModelCode = d.ModelCode,
                            SpecDescription = d.SpecDescription,
                            Remark = d.Remark
                        });
                    }
                }
            }
        }
        if (detailsInput.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_Create_InvalidInputDetail", "Không tìm thấy VIN hợp lệ trong kỳ thanh toán.");

        var resolvedVats = detailsInput.Select(d => d.VAT ?? req.VAT ?? 10m).Distinct().ToList();
        if (resolvedVats.Count > 1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentAVMS_Create_Input_Detail_VATNotSame", "Chỉ lưu được khi các xe có chung VAT.");
        var vat = resolvedVats[0];

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = detailsInput.Select(d => new PmtPaymentAVMSDetail
            {
                PaymentAVMSNo = no,
                VIN = d.VIN.Trim(),
                EngineNo = d.EngineNo?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                AVMCode = d.AVMCode?.Trim(),
                UnitPrice = d.UnitPrice,
                VAT = vat,
                PaymentAVMNo = d.PaymentAVMNo?.Trim(),
                ModelCode = d.ModelCode?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var amtTotal = details.Sum(d => d.UnitPrice);
            var vatTotal = details.GroupBy(d => d.PaymentAVMNo ?? "")
                .Sum(g => Math.Round(g.Sum(x => x.UnitPrice) * vat * 0.01m, 0, MidpointRounding.AwayFromZero));

            var e = new PmtPaymentAVMS
            {
                PaymentAVMSNo = no,
                AmountTotal = amtTotal,
                VAT = vat,
                VATAmountTotal = vatTotal,
                PmtPeriodStartDTime = start.Date,
                PmtPeriodEndDTime = end.Date,
                CreateDTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentAVMSs.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentAVMSSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentAVMSSearchFilter
        {
            KeyWord = filter.KeyWord, PaymentAVMSNo = filter.PaymentAVMSNo, VIN = filter.VIN,
            PmtPeriodStartDTime = filter.PmtPeriodStartDTime, PmtPeriodEndDTime = filter.PmtPeriodEndDTime,
            PmtPeriodFrom = filter.PmtPeriodFrom, PmtPeriodTo = filter.PmtPeriodTo,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentAVMS");
        string[] hdr = ["STT", "PaymentAVMSNo", "PmtPeriodStart", "PmtPeriodEnd", "AmountTotal", "VAT", "VATAmountTotal", "CreateDTime"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentAVMSNo;
            ws.Cells[r, 3].Value = x.PmtPeriodStartDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 4].Value = x.PmtPeriodEndDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 5].Value = x.AmountTotal;
            ws.Cells[r, 6].Value = x.VAT;
            ws.Cells[r, 7].Value = x.VATAmountTotal;
            ws.Cells[r, 8].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
