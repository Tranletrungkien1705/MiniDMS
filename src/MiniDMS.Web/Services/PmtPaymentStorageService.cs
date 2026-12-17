using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public class PmtPaymentStorageSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentStorageNo { get; set; }
    public string? PmtMonth { get; set; }
    public string? CreateDateTimeFrom { get; set; }
    public string? CreateDateTimeTo { get; set; }
    public string? VIN { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public string? Status { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentStorageDtlInput
{
    public string VIN { get; set; } = "";
    public string? RefNo { get; set; }
    public string? CarId { get; set; }
    public string? StorageCode { get; set; }
    public string? StorageDateIn { get; set; }
    public string? InvoiceFactoryDate { get; set; }
    public string? DealerCode { get; set; }
    public string? DateBegin { get; set; }
    public int DelayTransport { get; set; }
    public string? DateEnd { get; set; }
    public int DateCount { get; set; }
    public decimal AmountBCP { get; set; }
    public decimal AmountLK { get; set; }
    public string? ModelCode { get; set; }
    public string? ActualSpec { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentStorageCreateReq
{
    public string? PaymentStorageNo { get; set; }
    public string PmtMonth { get; set; } = "";
    public string PmtPeriodStartDTime { get; set; } = "";
    public string PmtPeriodEndDTime { get; set; } = "";
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentStorageDtlInput> Details { get; set; } = [];
}

public class PmtPaymentStorageUpdateReq
{
    public decimal? VAT { get; set; }
    public string? FileInvPath { get; set; }
    public List<PmtPaymentStorageDtlInput>? Details { get; set; }
}

public interface IPmtPaymentStorageService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentStorage>> SearchHQAsync(PmtPaymentStorageSearchFilter filter);
    Task<PmtPaymentStorage?> GetByIdAsync(int id);
    Task<PmtPaymentStorage?> GetByNoAsync(string no);
    Task<PmtPaymentStorage> CreateHQAsync(PmtPaymentStorageCreateReq req, string user);
    Task<PmtPaymentStorage> UpdateHQAsync(string no, PmtPaymentStorageUpdateReq req, string user);
    Task<PmtPaymentStorage> Approve1HQAsync(string no, string user);
    Task<PmtPaymentStorage> Approve2HQAsync(string no, string user);
    Task<PmtPaymentStorage> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentStorage> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentStorage> RejectHQAsync(string no, string user);
    Task DeleteHQAsync(string no);
    Task<byte[]> ExportHQAsync(PmtPaymentStorageSearchFilter filter);
}

/// <summary>
/// Thanh toán chi phí lưu kho — port 1:1 PmtPaymentStorageController.cs &amp; PaymentStorage.cs:1-3765.
/// </summary>
public class PmtPaymentStorageService(AppDbContext db) : IPmtPaymentStorageService
{
    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PSTG{DateTime.UtcNow:yyyyMMdd}";
        var pat = Wave15Util.PrefixPat(prefix);
        var count = await db.PmtPaymentStorages.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentStorageNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentStorage>> SearchHQAsync(PmtPaymentStorageSearchFilter f)
    {
        var q = db.PmtPaymentStorages.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentStorageNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentStorageNo)) { var sno = f.PaymentStorageNo.Trim(); q = q.Where(x => x.PaymentStorageNo == sno); }
        if (!string.IsNullOrWhiteSpace(f.PmtMonth))
        {
            var m = Wave15Util.NormalizeMonth(f.PmtMonth,
                "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtMonthIsEmpty",
                "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtMonthIsNotDate");
            q = q.Where(x => x.PmtMonth == m);
        }
        if (DateTime.TryParse(f.CreateDateTimeFrom, CultureInfo.InvariantCulture, DateTimeStyles.None, out var df)) q = q.Where(x => x.CreateDateTime >= df.Date);
        if (DateTime.TryParse(f.CreateDateTimeTo, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)) q = q.Where(x => x.CreateDateTime < dt.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var hs = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == hs); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var ts = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == ts); }
        if (!string.IsNullOrWhiteSpace(f.Status)) { var s = f.Status.Trim(); q = q.Where(x => x.PaymentStorageStatus == s); }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.PmtMonth).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentStorage>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentStorage?> GetByIdAsync(int id)
        => await db.PmtPaymentStorages.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentStorage?> GetByNoAsync(string no)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_GetHQByPaymentStorageNo_PaymentStorageNoIsEmpty", "PaymentStorageNo không được rỗng.");
        return await db.PmtPaymentStorages.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
    }

    private static List<PmtPaymentStorageDetail> BuildDetails(string no, List<PmtPaymentStorageDtlInput> inputs, DateTime now, string user, bool isCreate)
    {
        if (inputs.Count == 0)
            throw new CarDomainException(
                isCreate ? "ErridNDMSSales.Pmt_PaymentStorage_Create_InvalidInputDetail" : "ErridNDMSSales.Pmt_PaymentStorage_Create_InvalidInputDetail",
                "Danh sách chi tiết lưu kho không được rỗng.");

        var list = new List<PmtPaymentStorageDetail>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in inputs)
        {
            var vin = (d.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin) || !seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_InvalidVIN", $"VIN '{vin}' rỗng hoặc trùng lặp.");
            if (d.AmountBCP < 0)
                throw new CarDomainException(
                    isCreate ? "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_Detail_AmountBCPLessThanZero" : "ErridNDMSSales.Pmt_PaymentStorage_Update_Input_Detail_AmountBCPLessThanZero",
                    $"Chi phí bạt che phủ cho VIN '{vin}' không được âm.");
            if (d.AmountLK < 0)
                throw new CarDomainException(
                    isCreate ? "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_Detail_AmountLKLessThanZero" : "ErridNDMSSales.Pmt_PaymentStorage_Update_Input_Detail_AmountLKLessThanZero",
                    $"Chi phí lưu kho cho VIN '{vin}' không được âm.");

            list.Add(new PmtPaymentStorageDetail
            {
                PaymentStorageNo = no,
                VIN = vin,
                RefNo = string.IsNullOrWhiteSpace(d.RefNo) ? $"STO-{vin}" : d.RefNo.Trim(),
                CarId = d.CarId?.Trim(),
                StorageCode = d.StorageCode?.Trim(),
                StorageDateIn = d.StorageDateIn?.Trim(),
                InvoiceFactoryDate = d.InvoiceFactoryDate?.Trim(),
                DealerCode = d.DealerCode?.Trim(),
                DateBegin = d.DateBegin?.Trim(),
                DelayTransport = d.DelayTransport,
                DateEnd = d.DateEnd?.Trim(),
                DateCount = d.DateCount,
                AmountBCP = d.AmountBCP,
                AmountLK = d.AmountLK,
                AmountTotal = d.AmountBCP + d.AmountLK,
                ModelCode = d.ModelCode?.Trim(),
                ActualSpec = d.ActualSpec?.Trim(),
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    public async Task<PmtPaymentStorage> CreateHQAsync(PmtPaymentStorageCreateReq req, string user)
    {
        var pmtMonth = Wave15Util.NormalizeMonth(req.PmtMonth,
            "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtMonthIsEmpty",
            "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtMonthIsNotDate");
        var start = Wave15Util.ParseDateReq(req.PmtPeriodStartDTime,
            "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodStartDTimeIsEmpty",
            "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodStartDTimeIsNotDate",
            "Ngày bắt đầu kỳ");
        var end = Wave15Util.ParseDateReq(req.PmtPeriodEndDTime,
            "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodEndDTimeIsEmpty",
            "ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodEndDTimeIsNotDate",
            "Ngày kết thúc kỳ");

        if (start > end)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodStartGreaterThanEnd", "Ngày bắt đầu kỳ không được lớn hơn ngày kết thúc.");

        var monthDt = DateTime.ParseExact(pmtMonth, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (start.Year != monthDt.Year || start.Month != monthDt.Month)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodStartDTimeNotInPmtMonth", "Ngày bắt đầu kỳ phải nằm trong tháng thanh toán.");
        if (end.Year != monthDt.Year || end.Month != monthDt.Month)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodEndDTimeNotInPmtMonth", "Ngày kết thúc kỳ phải nằm trong tháng thanh toán.");
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_VATLessThanZero", "VAT không được âm.");

        var no = string.IsNullOrWhiteSpace(req.PaymentStorageNo) ? await GetSeqAsync() : req.PaymentStorageNo.Trim();
        if (await db.PmtPaymentStorages.AsNoTracking().AnyAsync(x => x.PaymentStorageNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoExist", $"Số thanh toán lưu kho '{no}' đã tồn tại.", 409);

        var overlap = await db.PmtPaymentStorages.AsNoTracking()
            .AnyAsync(x => x.PaymentStorageStatus != PmtStorageStatusConst.Status.Rejected
                && x.PaymentStorageStatus != "C"
                && x.PmtPeriodStartDTime <= end && x.PmtPeriodEndDTime >= start);
        if (overlap)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodOverlap", "Kỳ thanh toán lưu kho bị trùng lặp.", 409);

        var lastPeriod = await db.PmtPaymentStorages.AsNoTracking()
            .Where(x => x.PaymentStorageStatus != PmtStorageStatusConst.Status.Rejected
                && x.PaymentStorageStatus != "C"
                && x.PaymentStorageNo != no)
            .OrderByDescending(x => x.PmtPeriodEndDTime)
            .FirstOrDefaultAsync();
        if (lastPeriod != null && start.Date != lastPeriod.PmtPeriodEndDTime.Date.AddDays(1))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_Input_PmtPeriodNotContinuous",
                $"Kỳ thanh toán phải liên tiếp từ {lastPeriod.PmtPeriodEndDTime.Date.AddDays(1):yyyy-MM-dd}.");

        var prevPending = await db.PmtPaymentStorages.AsNoTracking()
            .AnyAsync(x => x.PaymentStorageStatus != PmtStorageStatusConst.Status.Finished
                && x.PaymentStorageStatus != "C"
                && x.PaymentStorageStatus != PmtStorageStatusConst.Status.Rejected);
        if (prevPending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Create_InvalidPrevPaymentStorageStatus",
                "Chỉ tạo được thanh toán mới khi các chứng từ trước đã hoàn thành (F), hủy (C) hoặc từ chối (R).");

        var now = DateTime.UtcNow;
        var details = BuildDetails(no, (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList(), now, user, isCreate: true);
        var amtTotal = details.Sum(d => d.AmountTotal);
        var amtVat = Math.Round(amtTotal * req.VAT / 100m, 0);

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = new PmtPaymentStorage
            {
                PaymentStorageNo = no,
                PmtMonth = pmtMonth,
                PmtPeriodStartDTime = start,
                PmtPeriodEndDTime = end,
                VAT = req.VAT,
                AmountTotal = amtTotal,
                AmountVAT = amtVat,
                AmountVATTotal = amtTotal + amtVat,
                HTVSignStatus = "P",
                TCMSSignStatus = "P",
                PaymentStorageStatus = PmtStorageStatusConst.Status.Pending,
                CreateDateTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentStorages.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentStorage> UpdateHQAsync(string no, PmtPaymentStorageUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Update_Input_PaymentStorageNoIsEmpty", "PaymentStorageNo không được rỗng.");

        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentStorageStatus != PmtStorageStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Chỉ được sửa chứng từ ở trạng thái P và chưa ký.");

        var now = DateTime.UtcNow;
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            if (req.FileInvPath != null)
            {
                e.FileInvPath = req.FileInvPath.Trim();
                e.FileInvUpDTime = now;
                e.FileInvUpBy = user;
            }
            if (req.Details != null && req.Details.Count > 0)
            {
                var incoming = BuildDetails(e.PaymentStorageNo, req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList(), now, user, isCreate: false);
                foreach (var inp in incoming)
                {
                    var dtl = e.Details.FirstOrDefault(x =>
                        string.Equals(x.VIN, inp.VIN, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(x.RefNo, inp.RefNo, StringComparison.OrdinalIgnoreCase));
                    if (dtl == null)
                        throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Update_Input_Detail_VINNotFound", $"Không tìm thấy (VIN='{inp.VIN}', RefNo='{inp.RefNo}') trong chứng từ '{e.PaymentStorageNo}'.");
                    dtl.AmountBCP = inp.AmountBCP;
                    dtl.AmountLK = inp.AmountLK;
                    dtl.AmountTotal = inp.AmountBCP + inp.AmountLK;
                    if (inp.Remark != null) dtl.Remark = inp.Remark;
                    dtl.LogLUDateTime = now;
                    dtl.LogLUBy = user;
                }
                e.AmountTotal = e.Details.Sum(d => d.AmountTotal);
            }
            e.AmountVAT = Math.Round(e.AmountTotal * e.VAT / 100m, 0);
            e.AmountVATTotal = e.AmountTotal + e.AmountVAT;
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentStorage> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentStorageStatus != PmtStorageStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentStorageStatus = PmtStorageStatusConst.Status.Approved1;
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentStorage> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentStorageStatus != PmtStorageStatusConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentStorageStatus = PmtStorageStatusConst.Status.Approved2;
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentStorage> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_TCMSESign_Input_PaymentStorageNoIsEmpty", "PaymentStorageNo không được rỗng.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_TCMSESign_Input_EContractFileNameIsEmpty", "Tên file ký TCMS không được rỗng.");

        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentStorageStatus != PmtStorageStatusConst.Status.Approved2 || e.HTVSignStatus != "P" || e.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Yêu cầu Status=A2, HTVSign=P, TCMSSign=P trước khi TCMS ký.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = "A";
            e.TCMSSignDTime = now; e.TCMSSignBy = user;
            e.FileName = fileName.Trim();
            e.FilePath = $"/FileCenter/PmtPaymentStorage/{e.PaymentStorageNo}_{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentStorage> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_HTVESign_Input_PaymentStorageNoIsEmpty", "PaymentStorageNo không được rỗng.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_HTVESign_Input_EContractFileNameIsEmpty", "Tên file ký HTV không được rỗng.");

        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.PaymentStorageStatus != PmtStorageStatusConst.Status.Approved2 || e.HTVSignStatus != "P" || e.TCMSSignStatus != "A")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Yêu cầu Status=A2, HTVSign=P, TCMSSign=A trước khi HTV ký hoàn thành.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "A";
            e.HTVSignDTime = now; e.HTVSignBy = user;
            e.PaymentStorageStatus = PmtStorageStatusConst.Status.Finished;
            e.FileName = fileName.Trim();
            e.FilePath = $"/FileCenter/PmtPaymentStorage/{e.PaymentStorageNo}_{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentStorage> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_Reject_Input_PaymentStorageNoIsEmpty", "PaymentStorageNo không được rỗng.");
        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentStorageStatus != PmtStorageStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Chỉ được từ chối chứng từ ở trạng thái P.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentStorageStatus = PmtStorageStatusConst.Status.Rejected;
            e.RejectDTime = now; e.RejectBy = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task DeleteHQAsync(string no)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentStorages.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentStorageNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_PaymentStorageNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P"
            || (e.PaymentStorageStatus != PmtStorageStatusConst.Status.Pending && e.PaymentStorageStatus != PmtStorageStatusConst.Status.Rejected))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentStorage_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P hoặc R khi chưa ký.");

        await Wave15Util.ExecTxAsync(db, async () =>
        {
            db.PmtPaymentStorages.Remove(e);
            await db.SaveChangesAsync();
        });
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentStorageSearchFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchHQAsync(f);
        return Wave15Util.ExportExcel("Pmt_PaymentStorage",
            ["Số TT Lưu kho", "Tháng", "Kỳ từ", "Kỳ đến", "Trước VAT", "VAT (%)", "Sau VAT", "Trạng thái"],
            res.Items,
            x => [x.PaymentStorageNo, x.PmtMonth, x.PmtPeriodStartDTime.ToString("yyyy-MM-dd"), x.PmtPeriodEndDTime.ToString("yyyy-MM-dd"), x.AmountTotal, x.VAT, x.AmountVATTotal, x.PaymentStorageStatus]);
    }
}
