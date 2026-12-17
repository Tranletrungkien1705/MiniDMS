using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public class PmtPaymentGPSSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentGPSNo { get; set; }
    public string? PmtMonth { get; set; }
    public string? Status { get; set; }
    public string? CreateDateTimeFrom { get; set; }
    public string? CreateDateTimeTo { get; set; }
    public string? VIN { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentGPSDtlInput
{
    public string VIN { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? GPSID { get; set; }
    public string? GPSStartDate { get; set; }
    public string? RetailDate { get; set; }
    public int PlanCostGPSDate { get; set; } = 30;
    public decimal PriceGPS { get; set; }
    public string? ContractGPS { get; set; }
    public string? CostGPSStartDate { get; set; }
    public string? CostGPSEndDate { get; set; }
    public int DeductDate { get; set; }
    public int? ActualCostGPSDate { get; set; }
    public decimal? AmountGPS { get; set; }
}

public class PmtPaymentGPSCreateReq
{
    public string? PaymentGPSNo { get; set; }
    public string PmtMonth { get; set; } = "";
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentGPSDtlInput> Details { get; set; } = [];
}

public class PmtPaymentGPSUpdateReq
{
    public string? PmtMonth { get; set; }
    public decimal? VAT { get; set; }
    public List<PmtPaymentGPSDtlInput>? Details { get; set; }
}

public interface IPmtPaymentGPSService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentGPS>> SearchHQAsync(PmtPaymentGPSSearchFilter filter);
    Task<PmtPaymentGPS?> GetByIdAsync(int id);
    Task<PmtPaymentGPS?> GetByNoAsync(string no);
    Task<PmtPaymentGPS> CreateHQAsync(PmtPaymentGPSCreateReq req, string user);
    Task<PmtPaymentGPS> UpdateHQAsync(string no, PmtPaymentGPSUpdateReq req, string user);
    Task<PmtPaymentGPS> Approve1HQAsync(string no, string user);
    Task<PmtPaymentGPS> Approve2HQAsync(string no, string user);
    Task<PmtPaymentGPS> TCMSApproveAndSignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentGPS> HTVApproveAndSignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentGPS> CancelHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentGPSSearchFilter filter);
}

/// <summary>
/// Thanh toán phí quản lý GPS — port 1:1 PmtPaymentGPSController.cs &amp; Payment.cs:18298-22020.
/// </summary>
public class PmtPaymentGPSService(AppDbContext db) : IPmtPaymentGPSService
{
    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PGPS{DateTime.UtcNow:yyyyMMdd}";
        var pat = Wave15Util.PrefixPat(prefix);
        var count = await db.PmtPaymentGPSs.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentGPSNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentGPS>> SearchHQAsync(PmtPaymentGPSSearchFilter f)
    {
        var q = db.PmtPaymentGPSs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentGPSNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\") || (d.GPSID != null && EF.Functions.Like(d.GPSID, pat, "\\"))));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentGPSNo)) { var gno = f.PaymentGPSNo.Trim(); q = q.Where(x => x.PaymentGPSNo == gno); }
        if (!string.IsNullOrWhiteSpace(f.PmtMonth))
        {
            var m = Wave15Util.NormalizeMonth(f.PmtMonth,
                "ErridNDMSSales.Pmt_PaymentGPS_Save_HQ",
                "ErridNDMSSales.Pmt_PaymentGPS_Save_HQ");
            q = q.Where(x => x.PmtMonth == m);
        }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var st = f.Status.Trim(); q = q.Where(x => x.PaymentGPSStatus == st); }
        if (DateTime.TryParse(f.CreateDateTimeFrom, CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDateTime >= df.Date);
        if (DateTime.TryParse(f.CreateDateTimeTo, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDateTime < dt.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var hs = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == hs); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var ts = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == ts); }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.PmtMonth).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentGPS>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentGPS?> GetByIdAsync(int id)
        => await db.PmtPaymentGPSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentGPS?> GetByNoAsync(string no)
    {
        var k = (no ?? "").Trim();
        return await db.PmtPaymentGPSs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
    }

    private async Task<List<PmtPaymentGPSDetail>> BuildDetailsAsync(string no, List<PmtPaymentGPSDtlInput> inputs, DateTime now, string user, string status)
    {
        if (inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_Input_Pmt_PaymentGPSDetailTblNotFound", "Danh sách chi tiết GPS không được rỗng.");

        var list = new List<PmtPaymentGPSDetail>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in inputs)
        {
            var vin = (d.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin) || !seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidVin", $"VIN '{vin}' rỗng hoặc trùng lặp.");
            if (!string.IsNullOrWhiteSpace(d.CostGPSStartDate) && !string.IsNullOrWhiteSpace(d.CostGPSEndDate)
                && DateTime.TryParse(d.CostGPSStartDate.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var cs)
                && DateTime.TryParse(d.CostGPSEndDate.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var ce)
                && ce <= cs)
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidCostGPSDate", $"CostGPSEndDate phải lớn hơn CostGPSStartDate cho VIN '{vin}'.");
            if (d.PriceGPS < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidPriceGPS", $"Đơn giá GPS cho VIN '{vin}' không được âm.");
            if (d.DeductDate < 0 || d.PlanCostGPSDate < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidDeductDate", $"Số ngày khấu trừ / dự kiến cho VIN '{vin}' không hợp lệ.");

            var actualDays = d.ActualCostGPSDate ?? Math.Max(0, d.PlanCostGPSDate - d.DeductDate);
            var amt = d.AmountGPS ?? Math.Round(d.PriceGPS * actualDays, 0);
            list.Add(new PmtPaymentGPSDetail
            {
                PaymentGPSNo = no,
                VIN = vin,
                ModelCode = d.ModelCode?.Trim(),
                ModelName = d.ModelName?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                GPSID = d.GPSID?.Trim(),
                GPSStartDate = d.GPSStartDate?.Trim(),
                RetailDate = d.RetailDate?.Trim(),
                PlanCostGPSDate = d.PlanCostGPSDate,
                PriceGPS = d.PriceGPS,
                ContractGPS = d.ContractGPS?.Trim(),
                CostGPSStartDate = d.CostGPSStartDate?.Trim(),
                CostGPSEndDate = d.CostGPSEndDate?.Trim(),
                DeductDate = d.DeductDate,
                ActualCostGPSDate = actualDays,
                AmountGPS = amt,
                PaymentGPSDtlStatus = status,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        var vinList = seen.ToList();
        var dupInDb = await db.PmtPaymentGPSDetails.AsNoTracking()
            .AnyAsync(x => x.PaymentGPSNo != no
                && vinList.Contains(x.VIN)
                && x.PaymentGPSDtlStatus != "R" && x.PaymentGPSDtlStatus != "C"
                && db.PmtPaymentGPSs.Any(h => h.PaymentGPSNo == x.PaymentGPSNo && h.PaymentGPSStatus != "R" && h.PaymentGPSStatus != "C"));
        if (dupInDb)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidVin", "VIN đã tồn tại trong chứng từ GPS khác chưa bị hủy/từ chối.");

        return list;
    }

    public async Task<PmtPaymentGPS> CreateHQAsync(PmtPaymentGPSCreateReq req, string user)
    {
        var pmtMonth = Wave15Util.NormalizeMonth(req.PmtMonth,
            "ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidCostGPSDate",
            "ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidCostGPSDate");
        var no = string.IsNullOrWhiteSpace(req.PaymentGPSNo) ? await GetSeqAsync() : req.PaymentGPSNo.Trim();
        if (await db.PmtPaymentGPSs.AsNoTracking().AnyAsync(x => x.PaymentGPSNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoExist", $"Số thanh toán GPS '{no}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var details = await BuildDetailsAsync(no, (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList(), now, user, PmtGPSStatusConst.Status.Pending);
        var amtTotal = details.Sum(d => d.AmountGPS);
        var vatAmt = Math.Round(amtTotal * req.VAT / 100m, 0);

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = new PmtPaymentGPS
            {
                PaymentGPSNo = no,
                PmtMonth = pmtMonth,
                PmtMonthView = pmtMonth[..7],
                CreateDateTime = now,
                CreateBy = user,
                VAT = req.VAT,
                AmountTotal = amtTotal,
                UnitPriceVAT = vatAmt,
                TotalAmountVAT = amtTotal + vatAmt,
                HTVSignStatus = "P",
                TCMSSignStatus = "P",
                PaymentGPSStatus = PmtGPSStatusConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentGPSs.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentGPS> UpdateHQAsync(string no, PmtPaymentGPSUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentGPSStatus != PmtGPSStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidTCMSSignStatusAndHTVSignStatus", "Chỉ được sửa chứng từ ở trạng thái P (chưa ký).");

        var now = DateTime.UtcNow;
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (req.PmtMonth != null)
            {
                var m = Wave15Util.NormalizeMonth(req.PmtMonth,
                    "ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidCostGPSDate",
                    "ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidCostGPSDate");
                e.PmtMonth = m;
                e.PmtMonthView = m[..7];
            }
            if (req.VAT.HasValue) e.VAT = req.VAT.Value;
            if (req.Details != null && req.Details.Count > 0)
            {
                var built = await BuildDetailsAsync(e.PaymentGPSNo, req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList(), now, user, e.PaymentGPSStatus);
                db.PmtPaymentGPSDetails.RemoveRange(e.Details);
                e.Details = built;
                foreach (var d in e.Details) d.PmtPaymentGPSId = e.Id;
                e.AmountTotal = e.Details.Sum(d => d.AmountGPS);
            }
            e.UnitPriceVAT = Math.Round(e.AmountTotal * e.VAT / 100m, 0);
            e.TotalAmountVAT = e.AmountTotal + e.UnitPriceVAT;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentGPS> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentGPSStatus != PmtGPSStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentGPSStatus = PmtGPSStatusConst.Status.Approved1;
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentGPSDtlStatus = PmtGPSStatusConst.Status.Approved1; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentGPS> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentGPSStatus != PmtGPSStatusConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentGPSStatus = PmtGPSStatusConst.Status.Approved2;
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentGPSDtlStatus = PmtGPSStatusConst.Status.Approved2; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentGPS> TCMSApproveAndSignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_TCMSApproveAndSign_HQ", "Tên tệp ký TCMS không được rỗng.");
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentGPSStatus != PmtGPSStatusConst.Status.Approved2 || e.TCMSSignStatus != "P" || e.HTVSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_StatusNotMatched", "Phải duyệt A2 và chưa ký TCMS/HTV.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = "A";
            e.TCMSSignDTime = now;
            e.FilePath = $"/FileCenter/PmtPaymentGPS/{e.PaymentGPSNo}_{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentGPS> HTVApproveAndSignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_HTVApproveAndSign_HQ", "Tên tệp ký HTV không được rỗng.");
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentGPSStatus != PmtGPSStatusConst.Status.Approved2 || e.TCMSSignStatus != "A" || e.HTVSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_StatusNotMatched", "Yêu cầu đã duyệt A2 và TCMS đã ký trước khi HTV ký.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "A";
            e.HTVSignDTime = now;
            e.PaymentGPSStatus = PmtGPSStatusConst.Status.Finished;
            e.FilePath = $"/FileCenter/PmtPaymentGPS/{e.PaymentGPSNo}_{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentGPSDtlStatus = PmtGPSStatusConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentGPS> CancelHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentGPSStatus != PmtGPSStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_StatusNotMatched", "Chỉ được hủy chứng từ ở trạng thái P.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentGPSStatus = PmtGPSStatusConst.Status.Cancel;
            e.CancelDTime = now; e.CancelBy = user; e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentGPSDtlStatus = PmtGPSStatusConst.Status.Cancel; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentGPSs.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentGPSNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_CheckDB_PaymentGPSNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentGPS_Save_InvalidTCMSSignStatusAndHTVSignStatus", "Chỉ được xóa chứng từ khi chưa ký.");

        await Wave15Util.ExecTxAsync(db, async () =>
        {
            db.PmtPaymentGPSs.Remove(e);
            await db.SaveChangesAsync();
        });
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentGPSSearchFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchHQAsync(f);
        return Wave15Util.ExportExcel("Pmt_PaymentGPS",
            ["Số TT GPS", "Tháng", "Trước VAT", "VAT (%)", "Tiền VAT", "Sau VAT", "HTV ký", "TCMS ký", "Trạng thái"],
            res.Items,
            x => [x.PaymentGPSNo, x.PmtMonth, x.AmountTotal, x.VAT, x.UnitPriceVAT, x.TotalAmountVAT, x.HTVSignStatus, x.TCMSSignStatus, x.PaymentGPSStatus]);
    }
}
