using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public class PmtPaymentPremiumSearchFilter
{
    public string? KeyWord { get; set; }
    public string? PaymentPremiumNo { get; set; }
    public string? VIN { get; set; }
    public string? CreateDTimeFrom { get; set; }
    public string? CreateDTimeTo { get; set; }
    public string? Status { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentPremiumDtlInput
{
    public string VIN { get; set; } = "";
    public string? EngineNo { get; set; }
    public string? InStorageDate { get; set; }
    public string? InvoiceDateFactory { get; set; }
    public string? SpecCode { get; set; }
    public string? AVMCode { get; set; }
    public string? AVMName { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? ColorExtNameVN { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentPremiumCreateReq
{
    public string? PaymentPremiumNo { get; set; }
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentPremiumDtlInput> Details { get; set; } = [];
}

public class PmtPaymentPremiumUpdateReq
{
    public decimal? VAT { get; set; }
    public string? FileInvPath { get; set; }
    public List<PmtPaymentPremiumDtlInput>? Details { get; set; }
}

public interface IPmtPaymentPremiumService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentPremium>> SearchHQAsync(PmtPaymentPremiumSearchFilter filter);
    Task<PmtPaymentPremium?> GetByIdAsync(int id);
    Task<PmtPaymentPremium?> GetByNoAsync(string no);
    Task<PmtPaymentPremium> CreateHQAsync(PmtPaymentPremiumCreateReq req, string user);
    Task<PmtPaymentPremium> UpdateHQAsync(string no, PmtPaymentPremiumUpdateReq req, string user);
    Task<PmtPaymentPremium> Approve1HQAsync(string no, string user);
    Task<PmtPaymentPremium> Approve2HQAsync(string no, string user);
    Task<PmtPaymentPremium> TCMSESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentPremium> HTVESignHQAsync(string no, string fileName, string user);
    Task<PmtPaymentPremium> RejectHQAsync(string no, string user);
    Task<PmtPaymentPremium> CancelHQAsync(string no, string user);
    Task DeleteHQAsync(string no, string user);
    Task<byte[]> ExportHQAsync(PmtPaymentPremiumSearchFilter filter);
}

/// <summary>
/// Thanh toán dán Tem Premium theo ngày — port 1:1 PmtPaymentPremiumController.cs &amp; Payment.cs:54718-59950.
/// </summary>
public class PmtPaymentPremiumService(AppDbContext db) : IPmtPaymentPremiumService
{
    public async Task<string> GetSeqAsync()
    {
        var prefix = $"PPREM{DateTime.UtcNow:yyyyMMdd}";
        var pat = Wave15Util.PrefixPat(prefix);
        var count = await db.PmtPaymentPremiums.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.PaymentPremiumNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    public async Task<PagedResult<PmtPaymentPremium>> SearchHQAsync(PmtPaymentPremiumSearchFilter f)
    {
        var q = db.PmtPaymentPremiums.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.PaymentPremiumNo, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentPremiumNo)) { var pno = f.PaymentPremiumNo.Trim(); q = q.Where(x => x.PaymentPremiumNo == pno); }
        if (!string.IsNullOrWhiteSpace(f.VIN)) { var v = f.VIN.Trim(); q = q.Where(x => x.Details.Any(d => d.VIN == v)); }
        if (DateTime.TryParse(f.CreateDTimeFrom, CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreateDTime >= df.Date);
        if (DateTime.TryParse(f.CreateDTimeTo, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreateDTime < dt.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(f.Status)) { var s = f.Status.Trim(); q = q.Where(x => x.PaymentPremiumStatus == s); }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus)) { var h = f.HTVSignStatus.Trim(); q = q.Where(x => x.HTVSignStatus == h); }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus)) { var t = f.TCMSSignStatus.Trim(); q = q.Where(x => x.TCMSSignStatus == t); }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentPremium>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PmtPaymentPremium?> GetByIdAsync(int id)
        => await db.PmtPaymentPremiums.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PmtPaymentPremium?> GetByNoAsync(string no)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_GetHQByPaymentPremiumNo_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        return await db.PmtPaymentPremiums.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
    }

    private static List<PmtPaymentPremiumDetail> BuildDetails(string no, List<PmtPaymentPremiumDtlInput> inputs, DateTime now, string user, bool isCreate)
    {
        if (inputs.Count == 0)
            throw new CarDomainException(
                isCreate ? "ErridNDMSSales.Pmt_PaymentPremium_Create_InvalidInputDetail" : "ErridNDMSSales.Pmt_PaymentPremium_Update_InvalidInputDetail",
                "Danh sách chi tiết VIN không được rỗng.");

        var list = new List<PmtPaymentPremiumDetail>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in inputs)
        {
            var vin = (d.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin) || !seen.Add(vin))
                throw new CarDomainException(
                    isCreate ? "ErridNDMSSales.Pmt_PaymentPremium_Create_Input_Detail_VINIsEmpty" : "ErridNDMSSales.Pmt_PaymentPremium_Update_Input_Detail_VINIsEmpty",
                    $"VIN '{vin}' rỗng hoặc trùng lặp.");
            if (d.UnitPrice < 0)
                throw new CarDomainException(
                    isCreate ? "ErridNDMSSales.Pmt_PaymentPremium_Create_Input_Detail_UnitPriceLessThanZero" : "ErridNDMSSales.Pmt_PaymentPremium_Update_Input_Detail_UnitPriceLessThanZero",
                    $"Đơn giá cho VIN '{vin}' không được âm.");
            list.Add(new PmtPaymentPremiumDetail
            {
                PaymentPremiumNo = no,
                VIN = vin,
                EngineNo = d.EngineNo?.Trim(),
                InStorageDate = d.InStorageDate?.Trim(),
                InvoiceDateFactory = d.InvoiceDateFactory?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                AVMCode = d.AVMCode?.Trim(),
                AVMName = d.AVMName?.Trim(),
                ModelCode = d.ModelCode?.Trim(),
                ModelName = d.ModelName?.Trim(),
                ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                UnitPrice = d.UnitPrice,
                Remark = d.Remark?.Trim(),
                PaymentPremiumDtlStatus = PmtPremiumStatusConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    public async Task<PmtPaymentPremium> CreateHQAsync(PmtPaymentPremiumCreateReq req, string user)
    {
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Create_Input_VATLessThanZero", "VAT không được âm.");

        var no = string.IsNullOrWhiteSpace(req.PaymentPremiumNo) ? await GetSeqAsync() : req.PaymentPremiumNo.Trim();
        if (await db.PmtPaymentPremiums.AsNoTracking().AnyAsync(x => x.PaymentPremiumNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoExist", $"Số thanh toán Premium '{no}' đã tồn tại.", 409);

        if (await db.PmtPaymentPremiums.AsNoTracking().AnyAsync(x => x.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Finished && x.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Rejected))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Create_InvalidPrevPaymentPremiumStatus", "Chỉ tạo được thanh toán mới khi các chứng từ trước đã hoàn thành (F) hoặc bị từ chối (R).");

        var now = DateTime.UtcNow;
        var details = BuildDetails(no, (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList(), now, user, isCreate: true);
        var vins = details.Select(d => d.VIN).ToList();
        var vinExists = await db.PmtPaymentPremiumDetails.AsNoTracking()
            .AnyAsync(d => vins.Contains(d.VIN)
                && d.PaymentPremiumDtlStatus != "R" && d.PaymentPremiumDtlStatus != "C"
                && db.PmtPaymentPremiums.Any(h => h.PaymentPremiumNo == d.PaymentPremiumNo && h.PaymentPremiumStatus != "R" && h.PaymentPremiumStatus != "C"));
        if (vinExists)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Create_Input_Detail_VINExistPaymentPremium", "VIN đã tồn tại trong chứng từ thanh toán Premium khác.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var e = new PmtPaymentPremium
            {
                PaymentPremiumNo = no,
                VAT = req.VAT,
                AmountTotal = details.Sum(d => d.UnitPrice),
                CreateDTime = now,
                CreateBy = user,
                HTVSignStatus = "P",
                TCMSSignStatus = "P",
                PaymentPremiumStatus = PmtPremiumStatusConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtPaymentPremiums.Add(e);
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> UpdateHQAsync(string no, PmtPaymentPremiumUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Update_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");

        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Chỉ được sửa chứng từ khi chưa duyệt/ký.");

        var vat = req.VAT ?? e.VAT;
        if (vat < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Update_Input_VATLessThanZero", "VAT không được âm.");

        var now = DateTime.UtcNow;
        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            e.VAT = vat;
            if (req.FileInvPath != null)
            {
                e.FileInvPath = req.FileInvPath.Trim();
                e.FileInvUpDTime = now;
                e.FileInvUpBy = user;
            }
            if (req.Details != null && req.Details.Count > 0)
            {
                var incoming = BuildDetails(e.PaymentPremiumNo, req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList(), now, user, isCreate: false);
                foreach (var inp in incoming)
                {
                    var dtl = e.Details.FirstOrDefault(x => string.Equals(x.VIN, inp.VIN, StringComparison.OrdinalIgnoreCase));
                    if (dtl == null)
                        throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Update_Input_Detail_VINNotFound", $"Không tìm thấy VIN '{inp.VIN}' trong chứng từ '{e.PaymentPremiumNo}'.");
                    dtl.UnitPrice = inp.UnitPrice;
                    if (inp.Remark != null) dtl.Remark = inp.Remark;
                    dtl.LogLUDateTime = now;
                    dtl.LogLUBy = user;
                }
                e.AmountTotal = e.Details.Sum(d => d.UnitPrice);
            }
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> Approve1HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Approve1_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A1.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "A1";
            e.App1DTime = now; e.App1By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> Approve2HQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Approve2_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "A1" || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Trạng thái không hợp lệ để duyệt A2.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "A2";
            e.App2DTime = now; e.App2By = user; e.LogLUDateTime = now; e.LogLUBy = user;
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> TCMSESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_TCMSESign_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_TCMSESign_Input_EContractFileNameIsEmpty", "Tên file ký TCMS không được rỗng.");

        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "A2" || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Yêu cầu HTVSignStatus=A2 và TCMSSignStatus=P trước khi TCMS ký.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = "A";
            e.TCMSSignDTime = now;
            e.TCMSSignBy = user;
            e.FileName = fileName.Trim();
            e.FilePath = $"/FileCenter/PmtPaymentPremium/{e.PaymentPremiumNo}_{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentPremiumDtlStatus = PmtPremiumStatusConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> HTVESignHQAsync(string no, string fileName, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_HTVESign_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_HTVESign_Input_EContractFileNameIsEmpty", "Tên file ký HTV không được rỗng.");

        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "A2" || e.TCMSSignStatus != "A" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Yêu cầu HTVSignStatus=A2 và TCMSSignStatus=A trước khi HTV ký hoàn tất.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "F";
            e.HTVSignDTime = now;
            e.HTVSignBy = user;
            e.PaymentPremiumStatus = PmtPremiumStatusConst.Status.Finished;
            e.FileName = fileName.Trim();
            e.FilePath = $"/FileCenter/PmtPaymentPremium/{e.PaymentPremiumNo}_{fileName.Trim()}";
            e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentPremiumDtlStatus = PmtPremiumStatusConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> RejectHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Reject_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if ((e.HTVSignStatus != "P" && e.HTVSignStatus != "A1") || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Chỉ được từ chối chứng từ khi HTVSignStatus in {P, A1}, TCMSSignStatus=P.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = "R";
            e.PaymentPremiumStatus = PmtPremiumStatusConst.Status.Rejected;
            e.RejectDTime = now; e.RejectBy = user; e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentPremiumDtlStatus = PmtPremiumStatusConst.Status.Rejected; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task<PmtPaymentPremium> CancelHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Chỉ được hủy chứng từ ở trạng thái P.");

        return await Wave15Util.ExecTxAsync(db, async () =>
        {
            var now = DateTime.UtcNow;
            e.PaymentPremiumStatus = PmtPremiumStatusConst.Status.Cancel;
            e.LogLUDateTime = now; e.LogLUBy = user;
            foreach (var d in e.Details) { d.PaymentPremiumDtlStatus = PmtPremiumStatusConst.Status.Cancel; d.LogLUDateTime = now; d.LogLUBy = user; }
            await db.SaveChangesAsync();
            return e;
        });
    }

    public async Task DeleteHQAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_Delete_Input_PaymentPremiumNoIsEmpty", "PaymentPremiumNo không được rỗng.");
        var e = await db.PmtPaymentPremiums.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentPremiumNo == k);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_PaymentPremiumNoNotFound", $"Không tìm thấy '{k}'.", 404);
        if (e.HTVSignStatus != "P" || e.TCMSSignStatus != "P" || e.PaymentPremiumStatus != PmtPremiumStatusConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPremium_CheckDB_StatusNotMatched", "Chỉ được xóa chứng từ ở trạng thái P.");

        await Wave15Util.ExecTxAsync(db, async () =>
        {
            db.PmtPaymentPremiums.Remove(e);
            await db.SaveChangesAsync();
        });
    }

    public async Task<byte[]> ExportHQAsync(PmtPaymentPremiumSearchFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchHQAsync(f);
        return Wave15Util.ExportExcel("Pmt_PaymentPremium",
            ["Số TT Premium", "Tổng tiền", "VAT (%)", "HTV ký", "TCMS ký", "Trạng thái", "Ngày tạo"],
            res.Items,
            x => [x.PaymentPremiumNo, x.AmountTotal, x.VAT, x.HTVSignStatus, x.TCMSSignStatus, x.PaymentPremiumStatus, x.CreateDTime.ToString("yyyy-MM-dd")]);
    }
}
