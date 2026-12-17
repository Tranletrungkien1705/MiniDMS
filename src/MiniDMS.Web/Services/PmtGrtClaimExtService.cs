using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Pmt_GrtClaimExt — port 1:1 PmtGrtClaimExtController.Search.</summary>
public class PmtGrtClaimExtSearchFilter
{
    public string? GrtClaimExtNo { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? CreatedDateTimeFrom { get; set; }
    public DateTime? CreatedDateTimeTo { get; set; }
    public DateTime? SignDateTimeFrom { get; set; }
    public DateTime? SignDateTimeTo { get; set; }
    public string? FlagisHTC { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? BankCode { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? VIN { get; set; }
    public string? DlrCtrNo { get; set; }
    public string? CarId { get; set; }
    public string? GrtClaimExtStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtGrtClaimExtCreateReq
{
    public string? GrtClaimExtNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? MD_DealerName { get; set; }
    public int NumberOfGuaranteeExt { get; set; } = 30;
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;
    public string? Remark { get; set; }
    public List<PmtGrtClaimExtDtlInput> Details { get; set; } = [];
}

public class PmtGrtClaimExtUpdateReq
{
    public string? MD_DealerName { get; set; }
    public int? NumberOfGuaranteeExt { get; set; }
    public string? Remark { get; set; }
    public List<PmtGrtClaimExtDtlInput>? Details { get; set; }
}

public class PmtGrtClaimExtDtlInput
{
    public string CarId { get; set; } = "";
    public string? GuaranteeNo { get; set; }
    public string? PG_BankGuaranteeNo { get; set; }
    public string? GrtBankCode { get; set; }
    public string? MonitorBankCode { get; set; }
    public decimal? PGD_GuaranteeValue { get; set; }
    public DateTime? GRTDateExpired { get; set; }
}

public interface IPmtGrtClaimExtService
{
    Task<PagedResult<PmtGrtClaimExt>> SearchAsync(PmtGrtClaimExtSearchFilter filter);
    Task<PmtGrtClaimExt?> GetByIdAsync(int id);
    Task<PmtGrtClaimExt?> GetByNoAsync(string grtClaimExtNo);
    Task<string> GetSeqAsync();
    Task<PmtGrtClaimExt> SaveHQAsync(PmtGrtClaimExtCreateReq req, string user);
    Task<PmtGrtClaimExt> UpdateHQAsync(string grtClaimExtNo, PmtGrtClaimExtUpdateReq req, string user);
    Task<PmtGrtClaimExt> ApproveHQAsync(string grtClaimExtNo, string? fileSigned, string user);
    Task<PmtGrtClaimExt> CancelHQAsync(string grtClaimExtNo, string user);
    Task DeleteHQAsync(string grtClaimExtNo, string user);
    Task<byte[]> ExportExcelAsync(PmtGrtClaimExtSearchFilter filter);
}

public class PmtGrtClaimExtService(AppDbContext db) : IPmtGrtClaimExtService
{
    static PmtGrtClaimExtService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<PmtGrtClaimExt>> SearchAsync(PmtGrtClaimExtSearchFilter f)
    {
        var q = db.PmtGrtClaimExts.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.GrtClaimExtNo))
        {
            var pat = $"%{f.GrtClaimExtNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.GrtClaimExtNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = $"%{f.DealerCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat));
        }
        if (f.CreatedDateTimeFrom.HasValue)
            q = q.Where(x => x.CreatedDateTime >= f.CreatedDateTimeFrom.Value.Date);
        if (f.CreatedDateTimeTo.HasValue)
            q = q.Where(x => x.CreatedDateTime <= f.CreatedDateTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.SignDateTimeFrom.HasValue)
            q = q.Where(x => x.SignDateTime.HasValue && x.SignDateTime.Value >= f.SignDateTimeFrom.Value.Date);
        if (f.SignDateTimeTo.HasValue)
            q = q.Where(x => x.SignDateTime.HasValue && x.SignDateTime.Value <= f.SignDateTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var k = f.FlagisHTC.Trim();
            q = q.Where(x => x.FlagisHTC == k);
        }
        if (!string.IsNullOrWhiteSpace(f.GrtClaimExtStatus))
        {
            var k = f.GrtClaimExtStatus.Trim();
            q = q.Where(x => x.GrtClaimExtStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.VIN != null && EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeMonitor))
        {
            var k = f.BankCodeMonitor.Trim();
            q = q.Where(x => x.Details.Any(d => d.MonitorBankCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var k = f.BankCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.GrtBankCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var pat = $"%{f.GuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.GuaranteeNo != null && EF.Functions.Like(d.GuaranteeNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.BankGuaranteeNo))
        {
            var pat = $"%{f.BankGuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.PG_BankGuaranteeNo != null && EF.Functions.Like(d.PG_BankGuaranteeNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.D4CTDC_DlrCtrNo != null && EF.Functions.Like(d.D4CTDC_DlrCtrNo, pat)));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDateTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<PmtGrtClaimExt>(items, total, idx, size);
    }

    public Task<PmtGrtClaimExt?> GetByIdAsync(int id)
        => db.PmtGrtClaimExts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PmtGrtClaimExt?> GetByNoAsync(string grtClaimExtNo)
    {
        var k = (grtClaimExtNo ?? "").Trim();
        return db.PmtGrtClaimExts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimExtNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}GE";
        var existing = await db.PmtGrtClaimExts.AsNoTracking()
            .Where(x => x.GrtClaimExtNo.StartsWith(prefix))
            .Select(x => x.GrtClaimExtNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<PmtGrtClaimExt> SaveHQAsync(PmtGrtClaimExtCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_GenAuto_DealerCodeEmpty", "Mã đại lý (DealerCode) không được trống.");

        var flagHtc = string.IsNullOrWhiteSpace(req.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : req.FlagisHTC.Trim();
        if (flagHtc != CarVinConst.FlagIsHtc.HTC && flagHtc != CarVinConst.FlagIsHtc.HTV)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_InvalidFlagisHTC", "FlagisHTC phải là 1 (HTC) hoặc 2 (HTV).");

        var code = string.IsNullOrWhiteSpace(req.GrtClaimExtNo) ? await GetSeqAsync() : req.GrtClaimExtNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_InvalidGrtClaimExtNo", "Số công văn gia hạn không hợp lệ.");
        if (await db.PmtGrtClaimExts.AnyAsync(x => x.GrtClaimExtNo == code))
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_GrtClaimExtNoExist", $"Số công văn gia hạn '{code}' đã tồn tại.", 409);

        if (req.NumberOfGuaranteeExt <= 0)
            throw new CarDomainException("ErridNDMSSales.PmtGrtClaimExt_GenAuto_NumberOfDaysInvalid", "Số ngày đề nghị gia hạn phải lớn hơn 0.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_Input_Pmt_GrtClaimExtDtlTblNotFound", "Danh sách xe chi tiết không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new PmtGrtClaimExt
        {
            GrtClaimExtNo = code,
            DealerCode = dealerCode,
            MD_DealerName = req.MD_DealerName?.Trim(),
            NumberOfGuaranteeExt = req.NumberOfGuaranteeExt,
            TotalCarId_NoStart = req.Details.Count,
            FlagisHTC = flagHtc,
            FlagisHTCName = flagHtc == CarVinConst.FlagIsHtc.HTC ? "HTC" : "HTV",
            GrtClaimExtStatus = PmtGrtClaimExtConst.Status.Pending,
            CreatedDateTime = now,
            CreatedBy = user,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_GenAuto_DuplicateCarId", $"CarId '{carId}' trống hoặc bị trùng.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (car == null || string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_Detail_CarVINNotFound", $"Không tìm thấy xe/VIN cho CarId='{carId}'.", 404);

            var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
            if (vin != null && !string.IsNullOrWhiteSpace(vin.FlagisHTC) && vin.FlagisHTC != flagHtc)
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_Detail_InvalidFlagisHTC", $"Xe '{carId}' có pháp nhân không khớp với công văn.");

            master.Details.Add(new PmtGrtClaimExtDtl
            {
                GrtClaimExtNo = code,
                CarId = carId,
                VIN = car.VIN,
                CC_ModelCode = car.ModelCode,
                MCS_SpecCode = car.SpecCode,
                MCS_SpecDescription = car.SpecDescription,
                ColorCode = car.ColorCode,
                CC_SOCode = car.SOCode,
                GuaranteeNo = d.GuaranteeNo?.Trim(),
                PG_BankGuaranteeNo = d.PG_BankGuaranteeNo?.Trim(),
                GrtBankCode = d.GrtBankCode?.Trim(),
                MonitorBankCode = d.MonitorBankCode?.Trim(),
                PGD_GuaranteeValue = d.PGD_GuaranteeValue ?? car.UnitPriceActual,
                PMGD_GuaranteeValueOrg = d.PGD_GuaranteeValue ?? car.UnitPriceActual,
                CC_UnitPriceActual = car.UnitPriceActual,
                GRTDateExpired = d.GRTDateExpired ?? DateTime.Today.AddDays(master.NumberOfGuaranteeExt),
                D4CTDC_DlrCtrNo = car.DlrCtrNo,
                CC_FlagDealerContractDMS40 = car.FlagDealerContractDMS40,
                GrtClaimExtStatusDtl = PmtGrtClaimExtConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.PmtGrtClaimExts.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<PmtGrtClaimExt> UpdateHQAsync(string grtClaimExtNo, PmtGrtClaimExtUpdateReq req, string user)
    {
        var k = (grtClaimExtNo ?? "").Trim();
        var master = await db.PmtGrtClaimExts.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimExtNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_GrtClaimExtNoNotFound", $"Không tìm thấy công văn gia hạn '{k}'.", 404);
        if (master.GrtClaimExtStatus != PmtGrtClaimExtConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_StatusNotMatched", $"Chỉ công văn gia hạn trạng thái P mới được cập nhật (hiện tại: {master.GrtClaimExtStatus}).");
        if (req.NumberOfGuaranteeExt.HasValue && req.NumberOfGuaranteeExt.Value <= 0)
            throw new CarDomainException("ErridNDMSSales.PmtGrtClaimExt_GenAuto_NumberOfDaysInvalid", "Số ngày đề nghị gia hạn phải lớn hơn 0.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
        if (req.MD_DealerName != null) master.MD_DealerName = req.MD_DealerName.Trim();
        if (req.NumberOfGuaranteeExt.HasValue) master.NumberOfGuaranteeExt = req.NumberOfGuaranteeExt.Value;
        if (req.Remark != null) master.Remark = req.Remark.Trim();

        if (req.Details != null)
        {
            if (req.Details.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_Input_Pmt_GrtClaimExtDtlTblNotFound", "Danh sách xe chi tiết không được trống.");
            db.PmtGrtClaimExtDtls.RemoveRange(master.Details);
            master.Details.Clear();
            var nowD = DateTime.UtcNow;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in req.Details)
            {
                var carId = (d.CarId ?? "").Trim();
                if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                    throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_GenAuto_DuplicateCarId", $"CarId '{carId}' trống hoặc bị trùng.");
                var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
                if (car == null || string.IsNullOrWhiteSpace(car.VIN))
                    throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_Detail_CarVINNotFound", $"Không tìm thấy xe/VIN cho CarId='{carId}'.", 404);
                var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
                if (vin != null && !string.IsNullOrWhiteSpace(vin.FlagisHTC) && vin.FlagisHTC != master.FlagisHTC)
                    throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_SaveX_Detail_InvalidFlagisHTC", $"Xe '{carId}' có pháp nhân không khớp với công văn.");
                master.Details.Add(new PmtGrtClaimExtDtl
                {
                    GrtClaimExtNo = master.GrtClaimExtNo,
                    CarId = carId,
                    VIN = car.VIN,
                    CC_ModelCode = car.ModelCode,
                    MCS_SpecCode = car.SpecCode,
                    MCS_SpecDescription = car.SpecDescription,
                    ColorCode = car.ColorCode,
                    CC_SOCode = car.SOCode,
                    GuaranteeNo = d.GuaranteeNo?.Trim(),
                    PG_BankGuaranteeNo = d.PG_BankGuaranteeNo?.Trim(),
                    GrtBankCode = d.GrtBankCode?.Trim(),
                    MonitorBankCode = d.MonitorBankCode?.Trim(),
                    PGD_GuaranteeValue = d.PGD_GuaranteeValue ?? car.UnitPriceActual,
                    PMGD_GuaranteeValueOrg = d.PGD_GuaranteeValue ?? car.UnitPriceActual,
                    CC_UnitPriceActual = car.UnitPriceActual,
                    GRTDateExpired = d.GRTDateExpired ?? DateTime.Today.AddDays(master.NumberOfGuaranteeExt),
                    D4CTDC_DlrCtrNo = car.DlrCtrNo,
                    GrtClaimExtStatusDtl = PmtGrtClaimExtConst.Status.Pending,
                    LogLUDateTime = nowD,
                    LogLUBy = user
                });
            }
            master.TotalCarId_NoStart = master.Details.Count;
        }

        var now = DateTime.UtcNow;
        master.LUDateTime = now;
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

    public async Task<PmtGrtClaimExt> ApproveHQAsync(string grtClaimExtNo, string? fileSigned, string user)
    {
        var k = (grtClaimExtNo ?? "").Trim();
        var master = await db.PmtGrtClaimExts.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimExtNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_GrtClaimExtNoNotFound", $"Không tìm thấy công văn gia hạn '{k}'.", 404);
        if (master.GrtClaimExtStatus != PmtGrtClaimExtConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_StatusNotMatched", $"Công văn '{k}' phải ở trạng thái P mới được duyệt (hiện tại: {master.GrtClaimExtStatus}).");

        var now = DateTime.UtcNow;
        master.GrtClaimExtStatus = PmtGrtClaimExtConst.Status.Approved;
        master.SignDateTime = now;
        master.SignBy = user;
        if (!string.IsNullOrWhiteSpace(fileSigned)) master.FileSigned = fileSigned.Trim();
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.GrtClaimExtStatusDtl = PmtGrtClaimExtConst.Status.Approved;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<PmtGrtClaimExt> CancelHQAsync(string grtClaimExtNo, string user)
    {
        var k = (grtClaimExtNo ?? "").Trim();
        var master = await db.PmtGrtClaimExts.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimExtNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_GrtClaimExtNoNotFound", $"Không tìm thấy công văn gia hạn '{k}'.", 404);
        if (master.GrtClaimExtStatus != PmtGrtClaimExtConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_StatusNotMatched", $"Chỉ công văn đã duyệt (A) mới được hủy (hiện tại: {master.GrtClaimExtStatus}).");

        var now = DateTime.UtcNow;
        master.GrtClaimExtStatus = PmtGrtClaimExtConst.Status.Cancel;
        master.CancelDateTime = now;
        master.CancelBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.GrtClaimExtStatusDtl = PmtGrtClaimExtConst.Status.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task DeleteHQAsync(string grtClaimExtNo, string user)
    {
        var k = (grtClaimExtNo ?? "").Trim();
        var master = await db.PmtGrtClaimExts.Include(x => x.Details).FirstOrDefaultAsync(x => x.GrtClaimExtNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_GrtClaimExtNoNotFound", $"Không tìm thấy công văn gia hạn '{k}'.", 404);
        if (master.GrtClaimExtStatus != PmtGrtClaimExtConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_GrtClaimExt_CheckDB_StatusNotMatched", $"Chỉ công văn trạng thái P mới được xóa (hiện tại: {master.GrtClaimExtStatus}).");

        db.PmtGrtClaimExts.Remove(master);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(PmtGrtClaimExtSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_GrtClaimExt");
        string[] headers = ["Số CV gia hạn", "Đại lý", "Số ngày ĐN", "SL xe", "Pháp nhân", "Trạng thái", "Ngày tạo", "Ngày ký"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.GrtClaimExtNo;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.NumberOfGuaranteeExt;
            ws.Cells[r, 4].Value = x.Details.Count;
            ws.Cells[r, 5].Value = x.FlagisHTCName ?? x.FlagisHTC;
            ws.Cells[r, 6].Value = x.GrtClaimExtStatus;
            ws.Cells[r, 7].Value = x.CreatedDateTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 8].Value = x.SignDateTime?.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
