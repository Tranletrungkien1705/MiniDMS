using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Pmt_GrtClaim — port 1:1 PmtGrtClaimController.Search.</summary>
public class PmtGrtClaimSearchFilter
{
    public string? GrtClaimNo { get; set; }
    public string? DealerCode { get; set; } // IN (comma-separated)
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? SignDateFrom { get; set; }
    public DateTime? SignDateTo { get; set; }
    public string? FlagisHTC { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? BankCode { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? VIN { get; set; }
    public string? DlrCtrNo { get; set; }
    public string? GrtClaimTypeCode { get; set; }
    public string? SignStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtGrtClaimCreateReq
{
    public string? GrtClaimNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;
    public string? GrtClaimTypeCode { get; set; } = PmtGrtClaimConst.TypeCode.DN;
    public string? Remark { get; set; }
    public List<PmtGrtClaimDtlInput> Details { get; set; } = [];
}

public class PmtGrtClaimUpdateReq
{
    public string? DealerName { get; set; }
    public string? GrtClaimTypeCode { get; set; }
    public string? Remark { get; set; }
    public List<PmtGrtClaimDtlInput>? Details { get; set; }
}

public class PmtGrtClaimDtlInput
{
    public string CarId { get; set; } = "";
    public string? VIN { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? PMGBankCode { get; set; }
    public string? BankName { get; set; }
    public string? BankCodeMonitor { get; set; }
    public decimal? GuaranteeValue { get; set; }
}

public interface IPmtGrtClaimService
{
    Task<PagedResult<PmtGrtClaim>> SearchAsync(PmtGrtClaimSearchFilter filter);
    Task<PmtGrtClaim?> GetByIdAsync(int id);
    Task<PmtGrtClaim?> GetByNoAsync(string grtClaimNo);
    Task<string> GetSeqAsync();
    Task<PmtGrtClaim> CreateHQAsync(PmtGrtClaimCreateReq req, string user);
    Task<PmtGrtClaim> UpdateHQAsync(string grtClaimNo, PmtGrtClaimUpdateReq req, string user);
    Task<PmtGrtClaim> ApproveAndSignHQAsync(string grtClaimNo, string? fileSigned, string user);
    Task<PmtGrtClaim> CancelHQAsync(string grtClaimNo, string user);
    Task<PmtGrtClaim> RejectHQAsync(string grtClaimNo, string user);
    Task DeleteHQAsync(string grtClaimNo, string user);
    Task<byte[]> ExportExcelAsync(PmtGrtClaimSearchFilter filter);
}

public class PmtGrtClaimService(AppDbContext db) : IPmtGrtClaimService
{
    static PmtGrtClaimService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<PmtGrtClaim>> SearchAsync(PmtGrtClaimSearchFilter f)
    {
        var q = db.PmtGrtClaims.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.GrtClaimNo))
        {
            var pat = $"%{f.GrtClaimNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.GrtClaimNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var codes = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (codes.Length > 0) q = q.Where(x => codes.Contains(x.DealerCode));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.SignDateFrom.HasValue)
            q = q.Where(x => x.SignDate.HasValue && x.SignDate.Value >= f.SignDateFrom.Value.Date);
        if (f.SignDateTo.HasValue)
            q = q.Where(x => x.SignDate.HasValue && x.SignDate.Value <= f.SignDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var k = f.FlagisHTC.Trim();
            q = q.Where(x => x.FlagisHTC == k);
        }
        if (!string.IsNullOrWhiteSpace(f.GrtClaimTypeCode))
        {
            var k = f.GrtClaimTypeCode.Trim();
            q = q.Where(x => x.GrtClaimTypeCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.SignStatus))
        {
            var k = f.SignStatus.Trim();
            q = q.Where(x => x.SignStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeMonitor))
        {
            var k = f.BankCodeMonitor.Trim();
            q = q.Where(x => x.Details.Any(d => d.BankCodeMonitor == k));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var k = f.BankCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.PMGBankCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var gKey = f.GuaranteeNo.Trim();
            var matchedCarIds = db.PmtGuaranteeDetails.AsNoTracking()
                .Where(g => g.GuaranteeNo == gKey)
                .Select(g => g.CarId);
            q = q.Where(x => x.Details.Any(d => matchedCarIds.Contains(d.CarId)));
        }
        if (!string.IsNullOrWhiteSpace(f.BankGuaranteeNo))
        {
            var pat = $"%{f.BankGuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.BankGuaranteeNo != null && EF.Functions.Like(d.BankGuaranteeNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.VIN != null && EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DlrCtrNo != null && EF.Functions.Like(d.DlrCtrNo, pat)));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<PmtGrtClaim>(items, total, idx, size);
    }

    public Task<PmtGrtClaim?> GetByIdAsync(int id)
        => db.PmtGrtClaims.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PmtGrtClaim?> GetByNoAsync(string grtClaimNo)
    {
        var k = (grtClaimNo ?? "").Trim();
        return db.PmtGrtClaims.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}GC";
        var existing = await db.PmtGrtClaims.AsNoTracking()
            .Where(x => x.GrtClaimNo.StartsWith(prefix))
            .Select(x => x.GrtClaimNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<PmtGrtClaim> CreateHQAsync(PmtGrtClaimCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DealerCodeIsNotEmpty", "Mã đại lý (DealerCode) không được trống.");

        var flagHtc = string.IsNullOrWhiteSpace(req.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : req.FlagisHTC.Trim();
        if (flagHtc != CarVinConst.FlagIsHtc.HTC && flagHtc != CarVinConst.FlagIsHtc.HTV)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_InvalidFlagisHTC", "FlagisHTC phải là 1 (HTC) hoặc 2 (HTV).");

        var claimNo = string.IsNullOrWhiteSpace(req.GrtClaimNo) ? await GetSeqAsync() : req.GrtClaimNo.Trim();
        if (claimNo.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_InvalidGrtClaimNo", "Số công văn (GrtClaimNo) không hợp lệ.");
        if (await db.PmtGrtClaims.AnyAsync(x => x.GrtClaimNo == claimNo))
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoExist", $"Số công văn '{claimNo}' đã tồn tại.", 409);

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_TableDetailBeBlank", "Danh sách xe chi tiết không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new PmtGrtClaim
        {
            GrtClaimNo = claimNo,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            FlagisHTC = flagHtc,
            FlagisHTCName = flagHtc == CarVinConst.FlagIsHtc.HTC ? "HTC" : "HTV",
            GrtClaimTypeCode = string.IsNullOrWhiteSpace(req.GrtClaimTypeCode) ? PmtGrtClaimConst.TypeCode.DN : req.GrtClaimTypeCode.Trim(),
            SignStatus = PmtGrtClaimConst.Status.Pending,
            CreatedDate = now,
            CreatedBy = user,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seenCars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? firstBank = null;
        string? firstBankMonitor = null;

        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_CarIdIsNotEmpty", "Mã xe (CarId) không được trống.");
            if (!seenCars.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DuplicateKeyDetail", $"CarId '{carId}' bị trùng trong công văn.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (car == null || string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_CarIdNotMapVIN", $"Xe '{carId}' không tồn tại hoặc chưa ghép VIN.", 404);

            var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
            if (vin != null && !string.IsNullOrWhiteSpace(vin.FlagisHTC) && vin.FlagisHTC != flagHtc)
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_FlagisHTCMismatch", $"Xe '{carId}' khác pháp nhân với công văn ({flagHtc}).");

            var conflict = await db.PmtGrtClaimDetails.AsNoTracking()
                .AnyAsync(x => x.CarId == carId && (x.VinSignStatus == PmtGrtClaimConst.Status.Pending || x.VinSignStatus == PmtGrtClaimConst.Status.Approved));
            if (conflict)
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_CarIdBelongToAnotherGrtClaim", $"Xe '{carId}' đã thuộc một công văn bảo lãnh khác chưa hủy.", 409);

            var bankCode = d.PMGBankCode?.Trim();
            if (!string.IsNullOrWhiteSpace(bankCode))
            {
                if (firstBank == null) firstBank = bankCode;
                else if (!string.Equals(firstBank, bankCode, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DifferentBank", "Các xe trong cùng công văn phải thuộc cùng ngân hàng bảo lãnh.");
            }
            var bankMon = d.BankCodeMonitor?.Trim();
            if (!string.IsNullOrWhiteSpace(bankMon))
            {
                if (firstBankMonitor == null) firstBankMonitor = bankMon;
                else if (!string.Equals(firstBankMonitor, bankMon, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DifferentBankMonitor", "Các xe trong cùng công văn phải thuộc cùng ngân hàng giám sát.");
            }

            master.Details.Add(new PmtGrtClaimDetail
            {
                GrtClaimNo = claimNo,
                CarId = carId,
                VIN = d.VIN?.Trim() ?? car.VIN,
                ModelCode = car.ModelCode,
                SpecCode = car.SpecCode,
                SpecDescription = car.SpecDescription,
                ColorCode = car.ColorCode,
                BankGuaranteeNo = d.BankGuaranteeNo?.Trim(),
                DlrCtrNo = car.DlrCtrNo,
                FlagDealerContractDMS40 = car.FlagDealerContractDMS40,
                UnitPriceActual = car.UnitPriceActual,
                GuaranteeValue = d.GuaranteeValue ?? car.UnitPriceActual,
                BankName = d.BankName?.Trim(),
                BankCodeMonitor = bankMon,
                PMGBankCode = bankCode,
                DealerCode = car.DealerCode,
                CVFlagisHTC = vin?.FlagisHTC ?? flagHtc,
                VinSignStatus = PmtGrtClaimConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.PmtGrtClaims.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<PmtGrtClaim> UpdateHQAsync(string grtClaimNo, PmtGrtClaimUpdateReq req, string user)
    {
        var k = (grtClaimNo ?? "").Trim();
        var master = await db.PmtGrtClaims.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoNotFound", $"Không tìm thấy công văn '{k}'.", 404);
        if (master.SignStatus != PmtGrtClaimConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", $"Chỉ công văn trạng thái P mới được cập nhật (hiện tại: {master.SignStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DealerName != null) master.DealerName = req.DealerName.Trim();
            if (req.GrtClaimTypeCode != null) master.GrtClaimTypeCode = req.GrtClaimTypeCode.Trim();
            if (req.Remark != null) master.Remark = req.Remark.Trim();

            if (req.Details != null)
            {
                if (req.Details.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_TableDetailBeBlank", "Danh sách xe chi tiết không được trống.");
                db.PmtGrtClaimDetails.RemoveRange(master.Details);
                master.Details.Clear();
                var nowD = DateTime.UtcNow;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string? firstBank = null;
                string? firstBankMonitor = null;
                foreach (var d in req.Details)
                {
                    var carId = (d.CarId ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(carId))
                        throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_CarIdIsNotEmpty", "Mã xe (CarId) không được trống.");
                    if (!seen.Add(carId))
                        throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DuplicateKeyDetail", $"CarId '{carId}' bị trùng.");
                    var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
                    if (car == null || string.IsNullOrWhiteSpace(car.VIN))
                        throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_CarIdNotMapVIN", $"Xe '{carId}' không tồn tại hoặc chưa ghép VIN.", 404);

                    var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
                    if (vin != null && !string.IsNullOrWhiteSpace(vin.FlagisHTC) && vin.FlagisHTC != master.FlagisHTC)
                        throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_FlagisHTCMismatch", $"Xe '{carId}' khác pháp nhân với công văn ({master.FlagisHTC}).");

                    var conflict = await db.PmtGrtClaimDetails.AsNoTracking()
                        .AnyAsync(x => x.GrtClaimNo != master.GrtClaimNo && x.CarId == carId && (x.VinSignStatus == PmtGrtClaimConst.Status.Pending || x.VinSignStatus == PmtGrtClaimConst.Status.Approved));
                    if (conflict)
                        throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_CarIdBelongToAnotherGrtClaim", $"Xe '{carId}' đã thuộc một công văn bảo lãnh khác chưa hủy.", 409);

                    var bankCode = d.PMGBankCode?.Trim();
                    if (!string.IsNullOrWhiteSpace(bankCode))
                    {
                        if (firstBank == null) firstBank = bankCode;
                        else if (!string.Equals(firstBank, bankCode, StringComparison.OrdinalIgnoreCase))
                            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DifferentBank", "Các xe trong cùng công văn phải thuộc cùng ngân hàng bảo lãnh.");
                    }
                    var bankMon = d.BankCodeMonitor?.Trim();
                    if (!string.IsNullOrWhiteSpace(bankMon))
                    {
                        if (firstBankMonitor == null) firstBankMonitor = bankMon;
                        else if (!string.Equals(firstBankMonitor, bankMon, StringComparison.OrdinalIgnoreCase))
                            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CreateMulti_DifferentBankMonitor", "Các xe trong cùng công văn phải thuộc cùng ngân hàng giám sát.");
                    }

                    master.Details.Add(new PmtGrtClaimDetail
                    {
                        GrtClaimNo = master.GrtClaimNo,
                        CarId = carId,
                        VIN = d.VIN?.Trim() ?? car.VIN,
                        ModelCode = car.ModelCode,
                        SpecCode = car.SpecCode,
                        SpecDescription = car.SpecDescription,
                        ColorCode = car.ColorCode,
                        BankGuaranteeNo = d.BankGuaranteeNo?.Trim(),
                        DlrCtrNo = car.DlrCtrNo,
                        FlagDealerContractDMS40 = car.FlagDealerContractDMS40,
                        UnitPriceActual = car.UnitPriceActual,
                        GuaranteeValue = d.GuaranteeValue ?? car.UnitPriceActual,
                        BankName = d.BankName?.Trim(),
                        BankCodeMonitor = bankMon,
                        PMGBankCode = bankCode,
                        DealerCode = car.DealerCode,
                        CVFlagisHTC = vin?.FlagisHTC ?? master.FlagisHTC,
                        VinSignStatus = PmtGrtClaimConst.Status.Pending,
                        LogLUDateTime = nowD,
                        LogLUBy = user
                    });
                }
            }

            master.LogLUDateTime = DateTime.UtcNow;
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

    public async Task<PmtGrtClaim> ApproveAndSignHQAsync(string grtClaimNo, string? fileSigned, string user)
    {
        var k = (grtClaimNo ?? "").Trim();
        var master = await db.PmtGrtClaims.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoNotFound", $"Không tìm thấy công văn '{k}'.", 404);
        if (master.SignStatus != PmtGrtClaimConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", $"Công văn '{k}' phải ở trạng thái P mới được duyệt/ký.");

        var now = DateTime.UtcNow;
        master.SignStatus = PmtGrtClaimConst.Status.Approved;
        master.SignDate = now;
        if (!string.IsNullOrWhiteSpace(fileSigned)) master.FileSigned = fileSigned.Trim();
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.VinSignStatus = PmtGrtClaimConst.Status.Approved;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<PmtGrtClaim> CancelHQAsync(string grtClaimNo, string user)
    {
        var k = (grtClaimNo ?? "").Trim();
        var master = await db.PmtGrtClaims.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoNotFound", $"Không tìm thấy công văn '{k}'.", 404);
        if (master.SignStatus != PmtGrtClaimConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", $"Chỉ công văn đã ký (A) mới được hủy (hiện tại: {master.SignStatus}).");

        var now = DateTime.UtcNow;
        master.SignStatus = PmtGrtClaimConst.Status.Cancel;
        master.CancelDate = now;
        master.CancelBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.VinSignStatus = PmtGrtClaimConst.Status.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<PmtGrtClaim> RejectHQAsync(string grtClaimNo, string user)
    {
        var k = (grtClaimNo ?? "").Trim();
        var master = await db.PmtGrtClaims.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoNotFound", $"Không tìm thấy công văn '{k}'.", 404);
        if (master.SignStatus != PmtGrtClaimConst.Status.Cancel)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", $"Chỉ công văn trạng thái C mới được từ chối (hiện tại: {master.SignStatus}).");

        var now = DateTime.UtcNow;
        master.SignStatus = PmtGrtClaimConst.Status.Rejected;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.VinSignStatus = PmtGrtClaimConst.Status.Rejected;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task DeleteHQAsync(string grtClaimNo, string user)
    {
        var k = (grtClaimNo ?? "").Trim();
        var master = await db.PmtGrtClaims.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_GrtClaimNoNotFound", $"Không tìm thấy công văn '{k}'.", 404);
        if (master.SignStatus != PmtGrtClaimConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaim_CheckDB_InvalidSignStatus", $"Chỉ công văn trạng thái P mới được xóa (hiện tại: {master.SignStatus}).");

        db.PmtGrtClaims.Remove(master);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(PmtGrtClaimSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_GrtClaim");
        string[] headers = ["Số CV", "Đại lý", "Pháp nhân", "Loại CV", "Trạng thái", "Ngày tạo", "Ngày ký", "SL xe", "Tổng GT BL"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.GrtClaimNo;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.FlagisHTCName ?? x.FlagisHTC;
            ws.Cells[r, 4].Value = x.GrtClaimTypeCode;
            ws.Cells[r, 5].Value = x.SignStatus;
            ws.Cells[r, 6].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.SignDate?.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 8].Value = x.Details.Count;
            ws.Cells[r, 9].Value = x.Details.Sum(d => d.GuaranteeValue);
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
