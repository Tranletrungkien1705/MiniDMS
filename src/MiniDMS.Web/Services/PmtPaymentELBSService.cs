using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class PmtPaymentELBSSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentELBSNo { get; set; }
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

public class PmtPaymentELBSDtlInput
{
    public string VIN { get; set; } = "";
    public string? EngineNo { get; set; }
    public string? SpecCode { get; set; }
    public string? AVMCode { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? VAT { get; set; }
    public string? PaymentELBNo { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentELBSCreateReq
{
    public string? PaymentELBSNo { get; set; }
    public string PmtPeriodStartDTime { get; set; } = "";
    public string PmtPeriodEndDTime { get; set; } = "";
    public decimal? VAT { get; set; }
    public List<PmtPaymentELBSDtlInput>? Details { get; set; }
}

public interface IPmtPaymentELBSService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentELBS>> SearchHQAsync(PmtPaymentELBSSearchFilter filter);
    Task<PmtPaymentELBS?> GetByIdAsync(int id);
    Task<PmtPaymentELBS?> GetByNoAsync(string no);
    Task<PmtPaymentELBS> CreateHQAsync(PmtPaymentELBSCreateReq req, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentELBSSearchFilter filter);
}

public class PmtPaymentELBSService(AppDbContext db) : IPmtPaymentELBSService
{
    static PmtPaymentELBSService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PELBS{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.PmtPaymentELBSs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentELBSNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentELBS>> SearchHQAsync(PmtPaymentELBSSearchFilter f)
    {
        var q = db.PmtPaymentELBSs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentELBSNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentELBSNo)) { var pno = f.PaymentELBSNo.Trim(); q = q.Where(x => x.PaymentELBSNo == pno); }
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
        return new PagedResult<PmtPaymentELBS>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentELBS?> GetByIdAsync(int id)
        => await db.PmtPaymentELBSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentELBS?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.PmtPaymentELBSs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.PaymentELBSNo == k);
    }

    public async Task<PmtPaymentELBS> CreateHQAsync(PmtPaymentELBSCreateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.PmtPeriodStartDTime) || !DateTime.TryParse(req.PmtPeriodStartDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_Create_Input_PmtPeriodStartDTimeIsEmpty", "Ngày bắt đầu kỳ thanh toán không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.PmtPeriodEndDTime) || !DateTime.TryParse(req.PmtPeriodEndDTime.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_Create_Input_PmtPeriodEndDTimeIsEmpty", "Ngày kết thúc kỳ thanh toán không hợp lệ.");
        if (start.Date > end.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_Create_InvalidInput", "Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        var no = string.IsNullOrWhiteSpace(req.PaymentELBSNo) ? await GetSeqAsync() : req.PaymentELBSNo.Trim();
        if (await db.PmtPaymentELBSs.AsNoTracking().AnyAsync(x => x.PaymentELBSNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_CheckDB_PaymentELBSNoExist", $"Số thanh toán ELBS '{no}' đã tồn tại.", 409);

        var overlap = await db.PmtPaymentELBSs.AsNoTracking()
            .AnyAsync(x => x.PmtPeriodStartDTime <= end.Date && x.PmtPeriodEndDTime >= start.Date);
        if (overlap)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_Create_Input_PmtPeriodOverlap", "Kỳ thanh toán ELBS bị trùng lặp.", 409);

        var detailsInput = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (detailsInput.Count == 0)
        {
            var existingVins = (await db.PmtPaymentELBSDetails.AsNoTracking().Select(d => d.VIN).ToListAsync()).ToHashSet();
            var finished = await db.PmtPaymentELBs.AsNoTracking().Include(x => x.Details)
                .Where(x => x.PaymentELBStatus == PaymentELBConst.Status.Finished
                    && x.CreateDTime >= start.Date && x.CreateDTime < end.Date.AddDays(1))
                .ToListAsync();
            foreach (var elb in finished)
            {
                foreach (var d in elb.Details)
                {
                    if (!existingVins.Contains(d.VIN))
                    {
                        existingVins.Add(d.VIN);
                        detailsInput.Add(new PmtPaymentELBSDtlInput
                        {
                            VIN = d.VIN, EngineNo = d.EngineNo, SpecCode = d.SpecCode, AVMCode = d.AVMCode,
                            UnitPrice = d.UnitPrice, VAT = elb.VAT, PaymentELBNo = elb.PaymentELBNo,
                            ModelCode = d.ModelCode, SpecDescription = d.SpecDescription, Remark = d.Remark
                        });
                    }
                }
            }
        }
        if (detailsInput.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_Create_InvalidInputDetail", "Không tìm thấy VIN hợp lệ trong kỳ thanh toán.");

        var resolvedVats = detailsInput.Select(d => d.VAT ?? req.VAT ?? 10m).Distinct().ToList();
        if (resolvedVats.Count > 1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentELBS_Create_Input_Detail_VATNotSame", "Chỉ lưu được khi các xe có chung VAT.");
        var vat = resolvedVats[0];

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = detailsInput.Select(d => new PmtPaymentELBSDetail
            {
                PaymentELBSNo = no,
                VIN = d.VIN.Trim(),
                EngineNo = d.EngineNo?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                AVMCode = d.AVMCode?.Trim(),
                UnitPrice = d.UnitPrice,
                VAT = vat,
                PaymentELBNo = d.PaymentELBNo?.Trim(),
                ModelCode = d.ModelCode?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var amtTotal = details.Sum(d => d.UnitPrice);
            var vatTotal = details.GroupBy(d => d.PaymentELBNo ?? "")
                .Sum(g => Math.Round(g.Sum(x => x.UnitPrice) * vat * 0.01m, 0, MidpointRounding.AwayFromZero));

            var e = new PmtPaymentELBS
            {
                PaymentELBSNo = no,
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
            db.PmtPaymentELBSs.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch { await tx.RollbackAsync(); db.ChangeTracker.Clear(); throw; }
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentELBSSearchFilter filter)
    {
        var list = (await SearchHQAsync(new PmtPaymentELBSSearchFilter
        {
            KeyWord = filter.KeyWord, PaymentELBSNo = filter.PaymentELBSNo, VIN = filter.VIN,
            PmtPeriodStartDTime = filter.PmtPeriodStartDTime, PmtPeriodEndDTime = filter.PmtPeriodEndDTime,
            PmtPeriodFrom = filter.PmtPeriodFrom, PmtPeriodTo = filter.PmtPeriodTo,
            CreateDTimeFrom = filter.CreateDTimeFrom, CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0, PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentELBS");
        string[] hdr = ["STT", "PaymentELBSNo", "PmtPeriodStart", "PmtPeriodEnd", "AmountTotal", "VAT", "VATAmountTotal", "CreateDTime"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.PaymentELBSNo;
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
