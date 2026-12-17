using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Req_PaymentDiscount — port 1:1 ReqPaymentDiscountController.Search.</summary>
public class ReqPaymentDiscountSearchFilter
{
    public string? PaymentDiscountNo { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public DateTime? HTCApprDTimeFrom { get; set; }
    public DateTime? HTCApprDTimeTo { get; set; }
    public string? DlrSignStatus { get; set; }
    public string? HTCSignStatus { get; set; }
    public string? PmtDctStatus { get; set; }
    public string? CarId { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? VIN { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class ReqPaymentDiscountCreateReq
{
    public string? PaymentDiscountNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? CompanyName { get; set; }
    public decimal DiscountPercent { get; set; } = 1.5m;
    public decimal PenaltyPercent { get; set; }
    public DateTime? DateEndFrom { get; set; }
    public DateTime? DateEndTo { get; set; }
    public List<ReqPaymentDiscountDtlInput> Details { get; set; } = [];
}

public class ReqPaymentDiscountUpdateReq
{
    public string? DealerName { get; set; }
    public string? CompanyName { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? PenaltyPercent { get; set; }
    public List<ReqPaymentDiscountDtlInput>? Details { get; set; }
}

public class ReqPaymentDiscountDtlInput
{
    public string CarId { get; set; } = "";
    public string? GuaranteeNo { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? BankCode { get; set; }
    public decimal? TotalAmount { get; set; }
    public decimal? TotalDiscountPrice { get; set; }
}

public interface IReqPaymentDiscountService
{
    Task<PagedResult<ReqPaymentDiscount>> SearchAsync(ReqPaymentDiscountSearchFilter filter);
    Task<ReqPaymentDiscount?> GetByIdAsync(int id);
    Task<ReqPaymentDiscount?> GetByNoAsync(string paymentDiscountNo);
    Task<string> GetSeqAsync();
    Task<ReqPaymentDiscount> SaveAsync(ReqPaymentDiscountCreateReq req, string user);
    Task<ReqPaymentDiscount> UpdateAsync(string paymentDiscountNo, ReqPaymentDiscountUpdateReq req, string user);
    Task<ReqPaymentDiscount> ApproveHQAsync(string paymentDiscountNo, string user);
    Task<ReqPaymentDiscount> SignDLAsync(string paymentDiscountNo, string fileName, string user);
    Task<ReqPaymentDiscount> SignHQAsync(string paymentDiscountNo, string fileName, string user);
    Task<ReqPaymentDiscount> RejectHQAsync(string paymentDiscountNo, string user);
    Task<ReqPaymentDiscount> CancelHQAsync(string paymentDiscountNo, string user);
    Task DeleteDLAsync(string paymentDiscountNo, string user);
    Task<byte[]> ExportExcelAsync(ReqPaymentDiscountSearchFilter filter);
}

public class ReqPaymentDiscountService(AppDbContext db) : IReqPaymentDiscountService
{
    static ReqPaymentDiscountService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<ReqPaymentDiscount>> SearchAsync(ReqPaymentDiscountSearchFilter f)
    {
        var q = db.ReqPaymentDiscounts.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.PaymentDiscountNo))
        {
            var pat = $"%{f.PaymentDiscountNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.PaymentDiscountNo, pat));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.HTCApprDTimeFrom.HasValue)
            q = q.Where(x => x.HTCApprDTime.HasValue && x.HTCApprDTime.Value >= f.HTCApprDTimeFrom.Value.Date);
        if (f.HTCApprDTimeTo.HasValue)
            q = q.Where(x => x.HTCApprDTime.HasValue && x.HTCApprDTime.Value <= f.HTCApprDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DlrSignStatus))
        {
            var k = f.DlrSignStatus.Trim();
            q = q.Where(x => x.DlrSignStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.HTCSignStatus))
        {
            var k = f.HTCSignStatus.Trim();
            q = q.Where(x => x.HTCSignStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PmtDctStatus))
        {
            var k = f.PmtDctStatus.Trim();
            q = q.Where(x => x.PmtDctStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var pat = $"%{f.GuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.GuaranteeNo != null && EF.Functions.Like(d.GuaranteeNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.VIN != null && EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.BankGuaranteeNo))
        {
            var pat = $"%{f.BankGuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.BankGuaranteeNo != null && EF.Functions.Like(d.BankGuaranteeNo, pat)));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<ReqPaymentDiscount>(items, total, idx, size);
    }

    public Task<ReqPaymentDiscount?> GetByIdAsync(int id)
        => db.ReqPaymentDiscounts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<ReqPaymentDiscount?> GetByNoAsync(string paymentDiscountNo)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        return db.ReqPaymentDiscounts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}CK";
        var existing = await db.ReqPaymentDiscounts.AsNoTracking()
            .Where(x => x.PaymentDiscountNo.StartsWith(prefix))
            .Select(x => x.PaymentDiscountNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<ReqPaymentDiscount> SaveAsync(ReqPaymentDiscountCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlInvalid", "Mã đại lý (DealerCode) không được trống.");

        var code = string.IsNullOrWhiteSpace(req.PaymentDiscountNo) ? await GetSeqAsync() : req.PaymentDiscountNo.Trim();
        if (await db.ReqPaymentDiscounts.AnyAsync(x => x.PaymentDiscountNo == code))
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountExist", $"Số đề nghị chiết khấu '{code}' đã tồn tại.", 409);

        if (!req.DateEndFrom.HasValue)
            throw new CarDomainException("ErridNDMSSales.ReqPaymentDiscountCreate_Input_DateEndFromIsEmpty", "Ngày kết thúc từ (DateEndFrom) không được trống.");
        if (!req.DateEndTo.HasValue)
            throw new CarDomainException("ErridNDMSSales.ReqPaymentDiscountCreate_Input_DateEndToIsEmpty", "Ngày kết thúc đến (DateEndTo) không được trống.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlNotFound", "Danh sách xe chi tiết không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new ReqPaymentDiscount
        {
            PaymentDiscountNo = code,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            CompanyName = req.CompanyName?.Trim(),
            DiscountPercent = req.DiscountPercent,
            PenaltyPercent = req.PenaltyPercent,
            DateEndFrom = req.DateEndFrom,
            DateEndTo = req.DateEndTo,
            DlrSignStatus = ReqPaymentDiscountConst.SignStatus.Pending,
            DlrSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Pending),
            HTCSignStatus = ReqPaymentDiscountConst.SignStatus.Pending,
            HTCSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Pending),
            PmtDctStatus = ReqPaymentDiscountConst.PmtDctStatus.NotSign,
            PmtDctStatusName = ReqPaymentDiscountConst.PmtDctStatus.Get(ReqPaymentDiscountConst.PmtDctStatus.NotSign),
            CreateDTime = now,
            CreateBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlInvalid", $"CarId '{carId}' trống hoặc bị trùng.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (car == null)
                throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlInvalid", $"Không tìm thấy xe '{carId}'.", 404);

            var amt = d.TotalAmount ?? car.UnitPriceActual;
            var discountPrice = d.TotalDiscountPrice ?? Math.Round(amt * (req.DiscountPercent / 100m), 0);

            master.Details.Add(new ReqPaymentDiscountDtl
            {
                PaymentDiscountNo = code,
                DealerCode = dealerCode,
                CarId = carId,
                VIN = car.VIN,
                SOCode = car.SOCode,
                SpecDescription = car.SpecDescription,
                GuaranteeNo = d.GuaranteeNo?.Trim(),
                BankGuaranteeNo = d.BankGuaranteeNo?.Trim(),
                BankCode = d.BankCode?.Trim(),
                UnitPrice = car.UnitPriceInit,
                UnitPriceActual = car.UnitPriceActual,
                PGD_GuaranteeValue = amt,
                TotalAmount = amt,
                DiscountPercentPhase1 = req.DiscountPercent,
                DiscountPricePhase1 = discountPrice,
                TotalDiscountPrice = discountPrice,
                PmtDctDtlStatus = ReqPaymentDiscountConst.SignStatus.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        master.QtyCar = master.Details.Count;
        master.SUMTotalDiscountPrice = master.Details.Sum(x => x.TotalDiscountPrice);
        db.ReqPaymentDiscounts.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<ReqPaymentDiscount> UpdateAsync(string paymentDiscountNo, ReqPaymentDiscountUpdateReq req, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.DlrSignStatus != ReqPaymentDiscountConst.SignStatus.Pending || master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_InvalidDlrSignStatus", $"Chỉ đề nghị chưa ký (NS/P) mới được sửa (hiện tại: {master.PmtDctStatus}/{master.DlrSignStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DealerName != null) master.DealerName = req.DealerName.Trim();
            if (req.CompanyName != null) master.CompanyName = req.CompanyName.Trim();
            var discountChanged = req.DiscountPercent.HasValue && req.DiscountPercent.Value != master.DiscountPercent;
            if (req.DiscountPercent.HasValue) master.DiscountPercent = req.DiscountPercent.Value;
            if (req.PenaltyPercent.HasValue) master.PenaltyPercent = req.PenaltyPercent.Value;

            if (req.Details != null)
            {
                if (req.Details.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlNotFound", "Danh sách xe chi tiết không được trống.");
                db.ReqPaymentDiscountDtls.RemoveRange(master.Details);
                master.Details.Clear();
                var nowD = DateTime.UtcNow;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var d in req.Details)
                {
                    var carId = (d.CarId ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                        throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlInvalid", $"CarId '{carId}' trống hoặc bị trùng.");
                    var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId)
                        ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_Save_Input_Req_PaymentDiscountDtlInvalid", $"Không tìm thấy xe '{carId}'.", 404);
                    var amt = d.TotalAmount ?? car.UnitPriceActual;
                    var discountPrice = d.TotalDiscountPrice ?? Math.Round(amt * (master.DiscountPercent / 100m), 0);
                    master.Details.Add(new ReqPaymentDiscountDtl
                    {
                        PaymentDiscountNo = master.PaymentDiscountNo,
                        DealerCode = master.DealerCode,
                        CarId = carId,
                        VIN = car.VIN,
                        SOCode = car.SOCode,
                        SpecDescription = car.SpecDescription,
                        GuaranteeNo = d.GuaranteeNo?.Trim(),
                        BankGuaranteeNo = d.BankGuaranteeNo?.Trim(),
                        BankCode = d.BankCode?.Trim(),
                        UnitPrice = car.UnitPriceInit,
                        UnitPriceActual = car.UnitPriceActual,
                        PGD_GuaranteeValue = amt,
                        TotalAmount = amt,
                        DiscountPercentPhase1 = master.DiscountPercent,
                        DiscountPricePhase1 = discountPrice,
                        TotalDiscountPrice = discountPrice,
                        PmtDctDtlStatus = ReqPaymentDiscountConst.SignStatus.Pending,
                        LogLUDateTime = nowD,
                        LogLUBy = user
                    });
                }
                master.QtyCar = master.Details.Count;
                master.SUMTotalDiscountPrice = master.Details.Sum(x => x.TotalDiscountPrice);
            }
            else if (discountChanged)
            {
                var nowD = DateTime.UtcNow;
                foreach (var d in master.Details)
                {
                    d.DiscountPercentPhase1 = master.DiscountPercent;
                    d.DiscountPricePhase1 = Math.Round(d.TotalAmount * (master.DiscountPercent / 100m), 0);
                    d.TotalDiscountPrice = d.DiscountPricePhase1;
                    d.LogLUDateTime = nowD;
                    d.LogLUBy = user;
                }
                master.SUMTotalDiscountPrice = master.Details.Sum(x => x.TotalDiscountPrice);
            }

            var now = DateTime.UtcNow;
            master.LUDTime = now;
            master.LUBy = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<ReqPaymentDiscount> ApproveHQAsync(string paymentDiscountNo, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign
            || master.DlrSignStatus != ReqPaymentDiscountConst.SignStatus.Pending
            || master.HTCSignStatus != ReqPaymentDiscountConst.SignStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", "Đề nghị phải ở trạng thái NS / Dlr=P / HTC=P mới được duyệt.");

        var now = DateTime.UtcNow;
        master.HTCSignStatus = ReqPaymentDiscountConst.SignStatus.Approved;
        master.HTCSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Approved);
        master.HTCApprDTime = now;
        master.HTCApprBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<ReqPaymentDiscount> SignDLAsync(string paymentDiscountNo, string fileName, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.ReqPaymentDiscountSignDL_PaymentDiscountNoIsEmpty", "Số đề nghị không được trống.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.ReqPaymentDiscountSignDL_EContractFileNameIsEmpty", "Tên file ký đại lý không được trống.");

        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign
            || master.DlrSignStatus != ReqPaymentDiscountConst.SignStatus.Pending
            || master.HTCSignStatus != ReqPaymentDiscountConst.SignStatus.Approved)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", "Đề nghị phải được HTC duyệt (NS / Dlr=P / HTC=A) trước khi đại lý ký.");

        var now = DateTime.UtcNow;
        master.DlrSignStatus = ReqPaymentDiscountConst.SignStatus.Approved1;
        master.DlrSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Approved1);
        master.DlrSignDTime = now;
        master.DlrSignBy = user;
        master.FileName = fileName.Trim();
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<ReqPaymentDiscount> SignHQAsync(string paymentDiscountNo, string fileName, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.ReqPaymentDiscountSignHQ_PaymentDiscountNoIsEmpty", "Số đề nghị không được trống.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.ReqPaymentDiscountSignHQ_EContractFileNameIsEmpty", "Tên file ký HTC không được trống.");

        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign
            || master.DlrSignStatus != ReqPaymentDiscountConst.SignStatus.Approved1
            || master.HTCSignStatus != ReqPaymentDiscountConst.SignStatus.Approved)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", "Đại lý phải ký (A1) và HTC đã duyệt (A) trước khi HTC ký C2.");

        var now = DateTime.UtcNow;
        master.HTCSignStatus = ReqPaymentDiscountConst.SignStatus.Approved2;
        master.HTCSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Approved2);
        master.PmtDctStatus = ReqPaymentDiscountConst.PmtDctStatus.Finished;
        master.PmtDctStatusName = ReqPaymentDiscountConst.PmtDctStatus.Get(ReqPaymentDiscountConst.PmtDctStatus.Finished);
        master.HTCSignDTime = now;
        master.HTCSignBy = user;
        master.FileName = fileName.Trim();
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.PmtDctDtlStatus = ReqPaymentDiscountConst.SignStatus.Approved2;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<ReqPaymentDiscount> RejectHQAsync(string paymentDiscountNo, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign
            || master.DlrSignStatus != ReqPaymentDiscountConst.SignStatus.Pending
            || master.HTCSignStatus != ReqPaymentDiscountConst.SignStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", "Chỉ đề nghị đang chờ duyệt (NS / P / P) mới được từ chối.");

        var now = DateTime.UtcNow;
        master.PmtDctStatus = ReqPaymentDiscountConst.PmtDctStatus.Cancel;
        master.PmtDctStatusName = ReqPaymentDiscountConst.PmtDctStatus.Get(ReqPaymentDiscountConst.PmtDctStatus.Cancel);
        master.HTCSignStatus = ReqPaymentDiscountConst.SignStatus.Rejected;
        master.HTCSignStatusName = ReqPaymentDiscountConst.SignStatus.Get(ReqPaymentDiscountConst.SignStatus.Rejected);
        master.RejectDTime = now;
        master.RejectBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.PmtDctDtlStatus = ReqPaymentDiscountConst.SignStatus.Rejected;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<ReqPaymentDiscount> CancelHQAsync(string paymentDiscountNo, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign
            || master.DlrSignStatus != ReqPaymentDiscountConst.SignStatus.Pending
            || master.HTCSignStatus != ReqPaymentDiscountConst.SignStatus.Approved)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", "Chỉ đề nghị đã duyệt chờ ĐL ký (NS / P / A) mới được hủy.");

        var now = DateTime.UtcNow;
        master.PmtDctStatus = ReqPaymentDiscountConst.PmtDctStatus.Cancel;
        master.PmtDctStatusName = ReqPaymentDiscountConst.PmtDctStatus.Get(ReqPaymentDiscountConst.PmtDctStatus.Cancel);
        master.CancelDTime = now;
        master.CancelBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.PmtDctDtlStatus = ReqPaymentDiscountConst.PmtDctStatus.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task DeleteDLAsync(string paymentDiscountNo, string user)
    {
        var k = (paymentDiscountNo ?? "").Trim();
        var master = await db.ReqPaymentDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PaymentDiscountNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_PaymentDiscountNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.PmtDctStatus != ReqPaymentDiscountConst.PmtDctStatus.NotSign || master.HTCSignStatus != ReqPaymentDiscountConst.SignStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_PaymentDiscount_CheckDB_StatusNotMatched", "Chỉ đề nghị chưa duyệt (NS / HTC=P) mới được xóa.");

        db.ReqPaymentDiscounts.Remove(master);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(ReqPaymentDiscountSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Req_PaymentDiscount");
        string[] headers = ["Số ĐN", "Đại lý", "SL xe", "Tổng CK", "TT ĐL", "TT HTC", "TT ĐN", "Ngày tạo"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.PaymentDiscountNo;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.Details.Count;
            ws.Cells[r, 4].Value = x.Details.Sum(d => d.TotalDiscountPrice);
            ws.Cells[r, 5].Value = x.DlrSignStatus;
            ws.Cells[r, 6].Value = x.HTCSignStatus;
            ws.Cells[r, 7].Value = x.PmtDctStatus;
            ws.Cells[r, 8].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
