using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm bảng tính CPTC/CKTT — port 1:1 CalcFnExpPmDcController.Search.</summary>
public class CalcFnExpPmDcSearchFilter
{
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public string? CaNo { get; set; }
    public string? DealerCode { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? FlagEarlyCancel { get; set; }
    public string? FlagisHTC { get; set; }
    public string? DlrSignStatus { get; set; }
    public string? HTCSignStatus { get; set; }
    public string? FnExpStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CalcFnExpPmDcCreateReq
{
    public string? CaNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? CAName { get; set; }
    public DateTime? TermFrom { get; set; }
    public DateTime? TermTo { get; set; }
    public DateTime? TermPrevFrom { get; set; }
    public DateTime? TermPrevTo { get; set; }
    public decimal? FnExpPercent { get; set; }
    public decimal? PmtDsTCGPercent { get; set; }
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;
    public List<CalcFnExpPmDcDtlInput> Details { get; set; } = [];
}

public class CalcFnExpPmDcDtlInput
{
    public string CarId { get; set; } = "";
    public string? VIN { get; set; }
    public string? DealerCode { get; set; }
    public decimal? UnitPriceActual { get; set; }
}

public class CalcFnExpPmDcSummaryDto
{
    public Dms40FnExpCalcFnExpPmDc Master { get; set; } = null!;
    public decimal FnTotalAmount_Total { get; set; }
    public decimal PDAmount_Total { get; set; }
}

public interface ICalcFnExpPmDcService
{
    Task<PagedResult<CalcFnExpPmDcSummaryDto>> SearchAsync(CalcFnExpPmDcSearchFilter filter);
    Task<CalcFnExpPmDcSummaryDto?> GetByIdAsync(int id);
    Task<CalcFnExpPmDcSummaryDto?> GetByCaNoAsync(string caNo);
    Task<string> GetSeqAsync(string dealerCode);
    Task<Dms40FnExpCalcFnExpPmDc> CreateHQAsync(CalcFnExpPmDcCreateReq req, string user);
    Task<List<Dms40FnExpCalcFnExpPmDc>> ConfirmMultiDLAsync(List<string> caNos, string user);
    Task<List<Dms40FnExpCalcFnExpPmDc>> ApproveMultiHQAsync(List<string> caNos, string user);
    Task<Dms40FnExpCalcFnExpPmDc> Approve2HQAsync(string caNo, string? filePathFnExp, string? filePathPmtDC, string user);
    Task<Dms40FnExpCalcFnExpPmDc> Approve2DLAsync(string caNo, string user);
    Task<List<Dms40FnExpCalcFnExpPmDc>> CancelMultiHQAsync(List<string> caNos, string user);
    Task DeleteHQAsync(string caNo, string user);
    Task<byte[]> ExportExcelAsync(CalcFnExpPmDcSearchFilter filter);
}

public class CalcFnExpPmDcService(AppDbContext db) : ICalcFnExpPmDcService
{
    static CalcFnExpPmDcService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CalcFnExpPmDcSummaryDto>> SearchAsync(CalcFnExpPmDcSearchFilter f)
    {
        var q = db.Dms40FnExpCalcFnExpPmDcs.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.CaNo))
        {
            var pat = $"%{f.CaNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CaNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var flag = f.FlagisHTC.Trim() switch { "HTC" => "1", "HTV" => "2", var v => v };
            q = q.Where(x => x.FlagisHTC == flag);
        }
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
        if (!string.IsNullOrWhiteSpace(f.FnExpStatus))
        {
            var k = f.FnExpStatus.Trim();
            q = q.Where(x => x.FnExpStatus == k);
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
        if (!string.IsNullOrWhiteSpace(f.FlagEarlyCancel))
        {
            var k = f.FlagEarlyCancel.Trim();
            q = q.Where(x => x.Details.Any(d => d.FlagEarlyCancel == k));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var rows = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();

        // Tổng hợp decimal ở client (tránh bẫy SQLite SumAsync)
        var items = rows.Select(m => new CalcFnExpPmDcSummaryDto
        {
            Master = m,
            FnTotalAmount_Total = m.Details.Sum(d => d.FnTotalAmount),
            PDAmount_Total = m.Details.Sum(d => d.PDAmount)
        }).ToList();

        return new PagedResult<CalcFnExpPmDcSummaryDto>(items, total, idx, size);
    }

    public async Task<CalcFnExpPmDcSummaryDto?> GetByIdAsync(int id)
    {
        var m = await db.Dms40FnExpCalcFnExpPmDcs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);
        return m == null ? null : ToSummary(m);
    }

    public async Task<CalcFnExpPmDcSummaryDto?> GetByCaNoAsync(string caNo)
    {
        var k = (caNo ?? "").Trim();
        var m = await db.Dms40FnExpCalcFnExpPmDcs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.CaNo == k);
        return m == null ? null : ToSummary(m);
    }

    private static CalcFnExpPmDcSummaryDto ToSummary(Dms40FnExpCalcFnExpPmDc m) => new()
    {
        Master = m,
        FnTotalAmount_Total = m.Details.Sum(d => d.FnTotalAmount),
        PDAmount_Total = m.Details.Sum(d => d.PDAmount)
    };

    public async Task<string> GetSeqAsync(string dealerCode)
    {
        var d = string.IsNullOrWhiteSpace(dealerCode) ? "VS058" : dealerCode.Trim().ToUpperInvariant();
        var prefix = $"{d}-{DateTime.Now:yyMM}CA";
        var existing = await db.Dms40FnExpCalcFnExpPmDcs.AsNoTracking()
            .Where(x => x.CaNo.StartsWith(prefix))
            .Select(x => x.CaNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D3}";
    }

    public async Task<Dms40FnExpCalcFnExpPmDc> CreateHQAsync(CalcFnExpPmDcCreateReq req, string user)
    {
        if (!req.TermFrom.HasValue)
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_TermFromNullOrEmpty", "Kỳ tính CPTC từ ngày (TermFrom) không được trống.");
        if (!req.TermTo.HasValue)
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_TermToNullOrEmpty", "Kỳ tính CPTC đến ngày (TermTo) không được trống.");
        if (!req.TermPrevFrom.HasValue)
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_TermPrevFromNullOrEmpty", "Kỳ tính CPTC trước từ ngày (TermPrevFrom) không được trống.");
        if (!req.TermPrevTo.HasValue)
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_TermPrevToNullOrEmpty", "Kỳ tính CPTC trước đến ngày (TermPrevTo) không được trống.");

        if (!req.FnExpPercent.HasValue || req.FnExpPercent.Value < 0 || req.FnExpPercent.Value > 100)
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_FnExpPercentInvalid", "Lãi suất CPTC (%) phải nằm trong khoảng 0..100.");
        if (!req.PmtDsTCGPercent.HasValue || req.PmtDsTCGPercent.Value < 0 || req.PmtDsTCGPercent.Value > 100)
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_PmtDsTCGPercentInvalid", "Lãi suất CKTT (%) phải nằm trong khoảng 0..100.");

        var prevFrom = req.TermPrevFrom.Value.Date;
        var prevTo = req.TermPrevTo.Value.Date;
        var termFrom = req.TermFrom.Value.Date;
        var termTo = req.TermTo.Value.Date;

        // Parity CalcFnExpPmDcController: TermPrevFrom < TermPrevTo < TermFrom < TermTo
        if (!(prevFrom < prevTo && prevTo < termFrom && termFrom < termTo))
            throw new CarDomainException("ErridNDMSSales.CalcFnExpPmDcCreateHQ_InvalidTermDate", "Thứ tự kỳ tính không hợp lệ: phải thỏa TermPrevFrom < TermPrevTo < TermFrom < TermTo.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_Save_Input_DMS40_FnExp_Calc_FnExp_PmDcDtlTblNotFound", "Danh sách xe chi tiết (Details) không được trống.");

        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            dealerCode = (req.Details.FirstOrDefault()?.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_Save_HQ", "Mã đại lý (DealerCode) không được trống.");

        var caNo = string.IsNullOrWhiteSpace(req.CaNo) ? await GetSeqAsync(dealerCode) : req.CaNo.Trim();
        if (await db.Dms40FnExpCalcFnExpPmDcs.AnyAsync(x => x.CaNo == caNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcExist", $"Số bảng tính '{caNo}' đã tồn tại.");

        var now = DateTime.UtcNow;
        var master = new Dms40FnExpCalcFnExpPmDc
        {
            CaNo = caNo,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            CAName = string.IsNullOrWhiteSpace(req.CAName) ? $"Bảng tính CPTC/CKTT {caNo}" : req.CAName.Trim(),
            TermFrom = termFrom,
            TermTo = termTo,
            TermPrevFrom = prevFrom,
            TermPrevTo = prevTo,
            FnExpPercent = req.FnExpPercent.Value,
            PmtDsTCGPercent = req.PmtDsTCGPercent.Value,
            FlagisHTC = string.IsNullOrWhiteSpace(req.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : req.FlagisHTC.Trim(),
            DlrSignStatus = CalcFnExpPmDcConst.SignStatus.Pending,
            HTCSignStatus = CalcFnExpPmDcConst.SignStatus.Pending,
            FnExpStatus = CalcFnExpPmDcConst.FnExpStatus.NotSign,
            CreateDTime = now,
            CreateBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seenCarIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seenCarIds.Add(carId))
                throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_Save_Input_DMS40_FnExp_Calc_FnExp_PmDcDtlTblInvalid", $"Mã xe '{carId}' trống hoặc trùng trong bảng tính.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.CarId == carId);
            var price = d.UnitPriceActual ?? car?.UnitPriceActual ?? 0m;
            var depositEnd = car?.DepositDutyEndDate;
            var dateEnd = car?.DateEnd;
            var completed = car?.TotalCompletedDate;

            int depDays = CalcDaysInTerm(depositEnd, completed, termFrom, termTo, prevTo);
            int grtDays = CalcDaysInTerm(dateEnd, completed, termFrom, termTo, prevTo);
            var depAmt = Math.Round(price * (req.FnExpPercent.Value / 100m) * depDays / 365m, 2);
            var grtAmt = Math.Round(price * (req.FnExpPercent.Value / 100m) * grtDays / 365m, 2);
            int pdDays = (completed.HasValue && dateEnd.HasValue && completed.Value.Date < dateEnd.Value.Date && completed.Value.Date >= termFrom && completed.Value.Date <= termTo)
                ? (dateEnd.Value.Date - completed.Value.Date).Days : 0;
            var pdAmt = Math.Round(price * (req.PmtDsTCGPercent.Value / 100m) * pdDays / 365m, 2);

            master.Details.Add(new Dms40FnExpCalcFnExpPmDcDtl
            {
                CaNo = caNo,
                CarId = carId,
                VIN = d.VIN?.Trim() ?? car?.VIN,
                DealerCode = d.DealerCode?.Trim() ?? car?.DealerCode ?? dealerCode,
                SOCode = car?.SOCode,
                ModelCode = car?.ModelCode,
                SpecDescription = car?.SpecDescription,
                AssemblyStatus = car?.AssemblyStatus,
                FlagEarlyCancel = car?.FlagEarlyCancel ?? CarVinConst.Flag.Inactive,
                UnitPriceActual = price,
                CarCancelDate = car?.CarCancelDate,
                SodApprovedDate = car?.ApprovedDate,
                SodDepositDutyEndDate = depositEnd,
                TotalCompletedDate = completed,
                DateStart = car?.DateStart,
                DateEnd = dateEnd,
                TermActual = car?.TermActual,
                FnDepositCountDate = depDays,
                FnDepositAmount = depAmt,
                FnGrtCountDate = grtDays,
                FnGrtAmount = grtAmt,
                FnTotalAmount = depAmt + grtAmt,
                PDCountDate = pdDays,
                PDAmount = pdAmt,
                FnExpStatusDtl = CalcFnExpPmDcConst.SignStatus.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.Dms40FnExpCalcFnExpPmDcs.Add(master);
        await db.SaveChangesAsync();
        return master;
    }

    private static int CalcDaysInTerm(DateTime? dueDate, DateTime? completedDate, DateTime termFrom, DateTime termTo, DateTime termPrevTo)
    {
        if (!dueDate.HasValue) return 0;
        var due = dueDate.Value.Date;
        if (due > termTo) return 0;
        var end = (completedDate.HasValue && completedDate.Value.Date >= termFrom && completedDate.Value.Date <= termTo)
            ? completedDate.Value.Date : termTo;
        var start = due >= termFrom ? due : termPrevTo;
        return Math.Max(0, (end - start).Days);
    }

    public async Task<List<Dms40FnExpCalcFnExpPmDc>> ConfirmMultiDLAsync(List<string> caNos, string user)
    {
        if (caNos == null || caNos.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_DlrApprove1Multi_TableBlank", "Danh sách số bảng tính không được trống.");

        var now = DateTime.UtcNow;
        var updated = new List<Dms40FnExpCalcFnExpPmDc>();
        foreach (var raw in caNos)
        {
            var caNo = (raw ?? "").Trim();
            var m = await db.Dms40FnExpCalcFnExpPmDcs.FirstOrDefaultAsync(x => x.CaNo == caNo)
                ?? throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", $"Không tìm thấy bảng tính '{caNo}'.", 404);

            if (m.DlrSignStatus != CalcFnExpPmDcConst.SignStatus.Pending
                || m.HTCSignStatus != CalcFnExpPmDcConst.SignStatus.Pending
                || m.FnExpStatus != CalcFnExpPmDcConst.FnExpStatus.NotSign)
                throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_StatusNotMatched", $"Bảng tính '{caNo}' phải ở trạng thái DlrSignStatus=P, HTCSignStatus=P, FnExpStatus=NS mới được đại lý xác nhận C1.");

            m.DlrSignStatus = CalcFnExpPmDcConst.SignStatus.Approved1;
            m.DlrAppr1DTime = now;
            m.DlrAppr1By = user;
            m.LogLUDateTime = now;
            m.LogLUBy = user;
            updated.Add(m);
        }
        await db.SaveChangesAsync();
        return updated;
    }

    public async Task<List<Dms40FnExpCalcFnExpPmDc>> ApproveMultiHQAsync(List<string> caNos, string user)
    {
        if (caNos == null || caNos.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_HTCApprove1Multi_TableBlank", "Danh sách số bảng tính không được trống.");

        var now = DateTime.UtcNow;
        var updated = new List<Dms40FnExpCalcFnExpPmDc>();
        foreach (var raw in caNos)
        {
            var caNo = (raw ?? "").Trim();
            var m = await db.Dms40FnExpCalcFnExpPmDcs.FirstOrDefaultAsync(x => x.CaNo == caNo)
                ?? throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", $"Không tìm thấy bảng tính '{caNo}'.", 404);

            if (m.DlrSignStatus != CalcFnExpPmDcConst.SignStatus.Approved1
                || m.HTCSignStatus != CalcFnExpPmDcConst.SignStatus.Pending
                || m.FnExpStatus != CalcFnExpPmDcConst.FnExpStatus.NotSign)
                throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_StatusNotMatched", $"Bảng tính '{caNo}' phải ở trạng thái Dlr=A1, HTC=P, FnExp=NS mới được HTC duyệt C1.");

            m.HTCSignStatus = CalcFnExpPmDcConst.SignStatus.Approved1;
            m.HTCAppr1DTime = now;
            m.HTCAppr1By = user;
            m.LogLUDateTime = now;
            m.LogLUBy = user;
            updated.Add(m);
        }
        await db.SaveChangesAsync();
        return updated;
    }

    public async Task<Dms40FnExpCalcFnExpPmDc> Approve2HQAsync(string caNo, string? filePathFnExp, string? filePathPmtDC, string user)
    {
        var k = (caNo ?? "").Trim();
        var m = await db.Dms40FnExpCalcFnExpPmDcs.Include(x => x.Details).FirstOrDefaultAsync(x => x.CaNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", $"Không tìm thấy bảng tính '{k}'.", 404);

        if (m.DlrSignStatus != CalcFnExpPmDcConst.SignStatus.Approved1
            || m.HTCSignStatus != CalcFnExpPmDcConst.SignStatus.Approved1
            || m.FnExpStatus != CalcFnExpPmDcConst.FnExpStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_StatusNotMatched", $"Bảng tính '{k}' phải ở trạng thái Dlr=A1, HTC=A1, FnExp=NS mới được HTC ký C2.");

        var now = DateTime.UtcNow;
        var safeName = k.Replace("/", "_");
        m.HTCSignStatus = CalcFnExpPmDcConst.SignStatus.Approved2;
        m.HTCAppr2DTime = now;
        m.HTCAppr2By = user;
        m.LUDTime = now;
        m.LUBy = user;
        m.FilePathFnExp = string.IsNullOrWhiteSpace(filePathFnExp) ? $"UploadedFiles/CalcFnExpPmDc/{safeName}_CPTC.pdf" : filePathFnExp.Trim();
        m.FilePathPmtDC = string.IsNullOrWhiteSpace(filePathPmtDC) ? $"UploadedFiles/CalcFnExpPmDc/{safeName}_CKTT.pdf" : filePathPmtDC.Trim();
        m.LogLUDateTime = now;
        m.LogLUBy = user;
        foreach (var d in m.Details)
        {
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<Dms40FnExpCalcFnExpPmDc> Approve2DLAsync(string caNo, string user)
    {
        var k = (caNo ?? "").Trim();
        var m = await db.Dms40FnExpCalcFnExpPmDcs.Include(x => x.Details).FirstOrDefaultAsync(x => x.CaNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", $"Không tìm thấy bảng tính '{k}'.", 404);

        if (m.DlrSignStatus != CalcFnExpPmDcConst.SignStatus.Approved1
            || m.HTCSignStatus != CalcFnExpPmDcConst.SignStatus.Approved2
            || m.FnExpStatus != CalcFnExpPmDcConst.FnExpStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_StatusNotMatched", $"Bảng tính '{k}' phải ở trạng thái Dlr=A1, HTC=A2, FnExp=NS mới được đại lý ký C2.");

        var now = DateTime.UtcNow;
        m.DlrSignStatus = CalcFnExpPmDcConst.SignStatus.Approved2;
        m.FnExpStatus = CalcFnExpPmDcConst.FnExpStatus.Signed;
        m.DlrAppr2DTime = now;
        m.DlrAppr2By = user;
        m.LUDTime = now;
        m.LUBy = user;
        m.LogLUDateTime = now;
        m.LogLUBy = user;
        foreach (var d in m.Details)
        {
            d.FnExpStatusDtl = CalcFnExpPmDcConst.SignStatus.Approved2;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<List<Dms40FnExpCalcFnExpPmDc>> CancelMultiHQAsync(List<string> caNos, string user)
    {
        if (caNos == null || caNos.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_HTCCancelMulti_TableBlank", "Danh sách số bảng tính không được trống.");

        var now = DateTime.UtcNow;
        var updated = new List<Dms40FnExpCalcFnExpPmDc>();
        foreach (var raw in caNos)
        {
            var caNo = (raw ?? "").Trim();
            var m = await db.Dms40FnExpCalcFnExpPmDcs.FirstOrDefaultAsync(x => x.CaNo == caNo)
                ?? throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", $"Không tìm thấy bảng tính '{caNo}'.", 404);

            if (m.DlrSignStatus != CalcFnExpPmDcConst.SignStatus.Approved1
                || (m.HTCSignStatus != CalcFnExpPmDcConst.SignStatus.Pending && m.HTCSignStatus != CalcFnExpPmDcConst.SignStatus.Approved1)
                || m.FnExpStatus != CalcFnExpPmDcConst.FnExpStatus.NotSign)
                throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_StatusNotMatched", $"Bảng tính '{caNo}' không ở trạng thái cho phép HTC hủy duyệt.");

            m.DlrSignStatus = CalcFnExpPmDcConst.SignStatus.Pending;
            m.HTCSignStatus = CalcFnExpPmDcConst.SignStatus.Pending;
            m.CancelDTime = now;
            m.CancelBy = user;
            m.LUDTime = now;
            m.LUBy = user;
            m.LogLUDateTime = now;
            m.LogLUBy = user;
            updated.Add(m);
        }
        await db.SaveChangesAsync();
        return updated;
    }

    public async Task DeleteHQAsync(string caNo, string user)
    {
        var k = (caNo ?? "").Trim();
        var m = await db.Dms40FnExpCalcFnExpPmDcs.Include(x => x.Details).FirstOrDefaultAsync(x => x.CaNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_CheckDB_DMS40_FnExp_Calc_FnExp_PmDcNotFound", $"Không tìm thấy bảng tính '{k}'.", 404);

        if (m.DlrSignStatus != CalcFnExpPmDcConst.SignStatus.Pending || m.FnExpStatus != CalcFnExpPmDcConst.FnExpStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_FnExp_Calc_FnExp_PmDc_Save_InvalidDlrSignStatus", $"Chỉ được xóa bảng tính '{k}' khi DlrSignStatus=P và FnExpStatus=NS.");

        db.Dms40FnExpCalcFnExpPmDcs.Remove(m);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CalcFnExpPmDcSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DMS40_FnExp_Calc_FnExp_PmDc");
        string[] headers = ["CaNo", "DealerCode", "DealerName", "TermFrom", "TermTo", "FnExpPercent", "PmtDsTCGPercent", "DlrSignStatus", "HTCSignStatus", "FnExpStatus", "FnTotalAmount_Total", "PDAmount_Total"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        int r = 2;
        foreach (var item in res.Items)
        {
            var m = item.Master;
            ws.Cells[r, 1].Value = m.CaNo;
            ws.Cells[r, 2].Value = m.DealerCode;
            ws.Cells[r, 3].Value = m.DealerName;
            ws.Cells[r, 4].Value = m.TermFrom.ToString("yyyy-MM-dd");
            ws.Cells[r, 5].Value = m.TermTo.ToString("yyyy-MM-dd");
            ws.Cells[r, 6].Value = m.FnExpPercent;
            ws.Cells[r, 7].Value = m.PmtDsTCGPercent;
            ws.Cells[r, 8].Value = m.DlrSignStatus;
            ws.Cells[r, 9].Value = m.HTCSignStatus;
            ws.Cells[r, 10].Value = m.FnExpStatus;
            ws.Cells[r, 11].Value = item.FnTotalAmount_Total;
            ws.Cells[r, 12].Value = item.PDAmount_Total;
            r++;
        }
        return pkg.GetAsByteArray();
    }
}
