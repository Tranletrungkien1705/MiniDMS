using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public class PmtPaymentPremiumSSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentPremiumSNo { get; set; }
    public string? VIN { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public string? PmtPeriodStartDTime { get; set; }
    public string? PmtPeriodEndDTime { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentPremiumSCreateReq
{
    public string? PaymentPremiumSNo { get; set; }
    public string PmtPeriodStartDTime { get; set; } = "";
    public string PmtPeriodEndDTime { get; set; } = "";
}

public interface IPmtPaymentPremiumSService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentPremiumS>> SearchHQAsync(PmtPaymentPremiumSSearchFilter filter);
    Task<PmtPaymentPremiumS?> GetByIdAsync(int id);
    Task<PmtPaymentPremiumS?> GetByNoAsync(string no);
    Task<PmtPaymentPremiumS> CreateHQAsync(PmtPaymentPremiumSCreateReq req, string user);
    Task DeleteHQAsync(string no);
    Task<byte[]> ExportHQAsync(PmtPaymentPremiumSSearchFilter filter);
}

/// <summary>
/// Tổng hợp thanh toán dán Tem Premium theo kỳ — port 1:1 PmtPaymentPremiumSController.cs &amp; Payment.cs:70265-71350.
/// </summary>
public class PmtPaymentPremiumSService(AppDbContext db) : IPmtPaymentPremiumSService
{
    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PPREMS{DateTime.UtcNow:yyyyMMdd}";
        var pat = Wave15Util.PrefixPat(prefix);
        var count = await db.PmtPaymentPremiumSs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentPremiumSNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentPremiumS>> SearchHQAsync(PmtPaymentPremiumSSearchFilter f)
    {
        var q = db.PmtPaymentPremiumSs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentPremiumSNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentPremiumSNo)) { var sno = f.PaymentPremiumSNo.Trim(); q = q.Where(x => x.PaymentPremiumSNo == sno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (DateTime.TryParse(f.CreateDTimeFrom, CultureInfo.InvariantCulture, DateTimeStyles.None, out var cdf)) q = q.Where(x => x.CreateDTime >= cdf.Date);
        if (DateTime.TryParse(f.CreateDTimeTo, CultureInfo.InvariantCulture, DateTimeStyles.None, out var cdt)) q = q.Where(x => x.CreateDTime < cdt.Date.AddDays(1));
        if (DateTime.TryParse(f.PmtPeriodStartDTime ?? f.DateFrom, CultureInfo.InvariantCulture, DateTimeStyles.None, out var df)) q = q.Where(x => x.PmtPeriodStartDTime >= df.Date);
        if (DateTime.TryParse(f.PmtPeriodEndDTime ?? f.DateTo, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)) q = q.Where(x => x.PmtPeriodEndDTime <= dt.Date);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentPremiumS>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentPremiumS?> GetByIdAsync(int id)
        => await db.PmtPaymentPremiumSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentPremiumS?> GetByNoAsync(string no)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremiumS_GetHQByPaymentPremiumSNo_PaymentPremiumSNoIsEmpty", "PaymentPremiumSNo không được rỗng.");
        return await db.PmtPaymentPremiumSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumSNo == k);
    }

    public async Task<PmtPaymentPremiumS> CreateHQAsync(PmtPaymentPremiumSCreateReq req, string user)
    {
        var start = Wave15Util.ParseDateReq(req.PmtPeriodStartDTime,
            "ErridNDMSSales.Pmt_PaymentPremiumS_Create_Input_PmtPeriodStartDTimeIsEmpty",
            "ErridNDMSSales.Pmt_PaymentPremiumS_Create_Input_PmtPeriodStartDTimeIsEmpty",
            "Ngày bắt đầu kỳ");
        var end = Wave15Util.ParseDateReq(req.PmtPeriodEndDTime,
            "ErridNDMSSales.Pmt_PaymentPremiumS_Create_Input_PmtPeriodEndDTimeIsEmpty",
            "ErridNDMSSales.Pmt_PaymentPremiumS_Create_Input_PmtPeriodEndDTimeIsEmpty",
            "Ngày kết thúc kỳ");

        var no = string.IsNullOrWhiteSpace(req.PaymentPremiumSNo) ? await GetSeqAsync() : req.PaymentPremiumSNo.Trim();
        if (await db.PmtPaymentPremiumSs.AsNoTracking().AnyAsync(x => x.PaymentPremiumSNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremiumS_CheckDB_PaymentPremiumSNoExist", $"Số tổng hợp '{no}' đã tồn tại.", 409);

        var overlap = await db.PmtPaymentPremiumSs.AsNoTracking()
            .AnyAsync(x => x.PmtPeriodStartDTime <= end && x.PmtPeriodEndDTime >= start && x.PaymentPremiumSNo != no);
        if (overlap)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremiumS_Create_Input_PmtPeriodOverlap", "Kỳ thanh toán không được trùng với kỳ thanh toán đã tồn tại.", 409);

        var usedVins = await db.PmtPaymentPremiumSDetails.AsNoTracking().Select(x => x.VIN).ToListAsync();
        var usedSet = new HashSet<string>(usedVins, StringComparer.OrdinalIgnoreCase);

        var endExclusive = end.AddDays(1);
        var sources = await db.PmtPaymentPremiums.AsNoTracking().Include(x => x.Details)
            .Where(x => x.PaymentPremiumStatus == PmtPremiumStatusConst.Status.Finished
                && x.CreateDTime >= start && x.CreateDTime < endExclusive)
            .ToListAsync();

        var candidateDetails = new List<(PmtPaymentPremium Header, PmtPaymentPremiumDetail Dtl)>();
        foreach (var h in sources)
            foreach (var d in h.Details)
                if (!usedSet.Contains(d.VIN))
                    candidateDetails.Add((h, d));

        if (candidateDetails.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremiumS_Create_InvalidInputDetail", "Không có chứng từ Pmt_PaymentPremium hoàn thành (F) chưa tổng hợp trong kỳ.");

        var vats = candidateDetails.Select(x => x.Header.VAT).Distinct().ToList();
        if (vats.Count > 1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremiumS_Create_Input_Detail_VATNotSame", "Các chứng từ trong kỳ có mức VAT khác nhau.");

        var vat = vats[0];
        var now = DateTime.UtcNow;

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var details = candidateDetails.Select(x => new PmtPaymentPremiumSDetail
            {
                PaymentPremiumSNo = no,
                VIN = x.Dtl.VIN,
                EngineNo = x.Dtl.EngineNo,
                InStorageDate = x.Dtl.InStorageDate,
                PaymentPremiumNo = x.Header.PaymentPremiumNo,
                InvoiceDateFactory = x.Dtl.InvoiceDateFactory,
                VAT = x.Header.VAT,
                SpecCode = x.Dtl.SpecCode,
                AVMCode = x.Dtl.AVMCode,
                UnitPrice = x.Dtl.UnitPrice,
                Remark = x.Dtl.Remark,
                ModelCode = x.Dtl.ModelCode,
                ModelName = x.Dtl.ModelName,
                SpecDescription = x.Dtl.SpecDescription,
                ColorExtNameVN = x.Dtl.ColorExtNameVN,
                AVMName = x.Dtl.AVMName,
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList();

            var amtTotal = details.Sum(d => d.UnitPrice);
            var vatAmtTotal = details
                .GroupBy(d => d.PaymentPremiumNo)
                .Sum(g => Math.Round(g.Sum(x => x.UnitPrice) * vat * 0.01m, 0, MidpointRounding.AwayFromZero));

            var e = new PmtPaymentPremiumS
            {
                PaymentPremiumSNo = no,
                AmountTotal = amtTotal,
                VATAmountTotal = vatAmtTotal,
                VAT = vat,
                PmtPeriodStartDTime = start,
                PmtPeriodEndDTime = end,
                CreateDTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentPremiumSs.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task DeleteHQAsync(string no)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentPremiumSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremiumS_CheckDB_PaymentPremiumSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        await Wave15Util.ExecTxAsync(db, async () =>
        {
            db.PmtPaymentPremiumSs.Remove(e);
            await db.SaveChangesAsync();
        });
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentPremiumSSearchFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchHQAsync(f);
        return Wave15Util.ExportExcel("Pmt_PaymentPremiumS",
            ["Số tổng hợp", "Kỳ từ", "Kỳ đến", "Trước VAT", "VAT (%)", "Tiền VAT", "Số VIN"],
            res.Items,
            x => [x.PaymentPremiumSNo, x.PmtPeriodStartDTime.ToString("yyyy-MM-dd"), x.PmtPeriodEndDTime.ToString("yyyy-MM-dd"), x.AmountTotal, x.VAT, x.VATAmountTotal, x.Details.Count]);
    }
}
