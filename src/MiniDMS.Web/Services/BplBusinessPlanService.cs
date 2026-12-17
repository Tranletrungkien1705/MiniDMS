using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm BPL_BusinessPlan — port 1:1 BPLBusinessPlanController.SearchWHHQ/SearchWHDL.</summary>
public class BplBusinessPlanSearchFilter
{
    public string? BusinessPlanCode { get; set; }
    public string? DealerCode { get; set; }
    public string? YearPlan { get; set; }
    public string? BusinessPlanStatus { get; set; }
    public string? Version { get; set; }
    public int? TimesPlan { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class BplBusinessPlanDtlInputItem
{
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public decimal Rtl_TotalQtyDeal { get; set; }
    public decimal Rtl_QtyM1 { get; set; }
    public decimal Rtl_QtyM2 { get; set; }
    public decimal Rtl_QtyM3 { get; set; }
    public decimal Rtl_QtyM4 { get; set; }
    public decimal Rtl_QtyM5 { get; set; }
    public decimal Rtl_QtyM6 { get; set; }
    public decimal Rtl_QtyM7 { get; set; }
    public decimal Rtl_QtyM8 { get; set; }
    public decimal Rtl_QtyM9 { get; set; }
    public decimal Rtl_QtyM10 { get; set; }
    public decimal Rtl_QtyM11 { get; set; }
    public decimal Rtl_QtyM12 { get; set; }
    public decimal Ord_QtyM1 { get; set; }
    public decimal Ord_QtyM2 { get; set; }
    public decimal Ord_QtyM3 { get; set; }
    public decimal Ord_QtyM4 { get; set; }
    public decimal Ord_QtyM5 { get; set; }
    public decimal Ord_QtyM6 { get; set; }
    public decimal Ord_QtyM7 { get; set; }
    public decimal Ord_QtyM8 { get; set; }
    public decimal Ord_QtyM9 { get; set; }
    public decimal Ord_QtyM10 { get; set; }
    public decimal Ord_QtyM11 { get; set; }
    public decimal Ord_QtyM12 { get; set; }
    public decimal BO_TotalQtyBO { get; set; }
    public decimal BO_QtyM1 { get; set; }
    public decimal BO_QtyM2 { get; set; }
    public decimal BO_QtyM3 { get; set; }
    public decimal BO_QtyM4 { get; set; }
    public decimal BO_QtyM5 { get; set; }
    public decimal BO_QtyM6 { get; set; }
    public decimal BO_QtyM7 { get; set; }
    public decimal BO_QtyM8 { get; set; }
    public decimal BO_QtyM9 { get; set; }
    public decimal BO_QtyM10 { get; set; }
    public decimal BO_QtyM11 { get; set; }
    public decimal BO_QtyM12 { get; set; }
}

public class BplBusinessPlanCreateReq
{
    public string? BusinessPlanCode { get; set; }
    public string DealerCode { get; set; } = "VS058";
    public string? DealerName { get; set; }
    public string YearPlan { get; set; } = DateTime.Today.Year.ToString();
    public string? AreaNameDealer { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public List<BplBusinessPlanDtlInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần BPL_BusinessPlan (nullable chống wipe Details khi partial PUT).</summary>
public class BplBusinessPlanUpdateReq
{
    public string? DealerName { get; set; }
    public string? AreaNameDealer { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public List<BplBusinessPlanDtlInputItem>? Details { get; set; }
}

public class BplCalcResult
{
    public string DealerCode { get; set; } = "";
    public string YearPlan { get; set; } = "";
    public int PriorYearDealCount { get; set; }
    public int PriorYearOrderCount { get; set; }
    public List<BplBusinessPlanDtlInputItem> SuggestedDetails { get; set; } = [];
}

public interface IBplBusinessPlanService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<BplBusinessPlan>> SearchAsync(BplBusinessPlanSearchFilter filter);
    Task<BplBusinessPlan?> GetByIdAsync(int id);
    Task<BplBusinessPlan?> GetByCodeAsync(string businessPlanCode);
    Task<BplCalcResult> CalcBusinessPlanDLAsync(string dealerCode, string yearPlan);
    Task<BplBusinessPlan> CreateHQAsync(BplBusinessPlanCreateReq req, string user);
    Task<BplBusinessPlan> UpdateDLAsync(string businessPlanCode, BplBusinessPlanUpdateReq req, string user);
    Task<BplBusinessPlan> Approve1HQAsync(string businessPlanCode, int timesPlan, string user);
    Task<BplBusinessPlan> Approve2HQAsync(string businessPlanCode, string user);
    Task<BplBusinessPlan> UnApproveHQAsync(string businessPlanCode, string user);
    Task DeleteDLAsync(string businessPlanCode, string user);
    Task<byte[]> ExportExcelAsync(BplBusinessPlanSearchFilter filter);
}

public class BplBusinessPlanService(AppDbContext db) : IBplBusinessPlanService
{
    static BplBusinessPlanService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}BPL";
        var existing = await db.BplBusinessPlans.AsNoTracking()
            .Where(x => EF.Functions.Like(x.BusinessPlanCode, $"{prefix}%"))
            .Select(x => x.BusinessPlanCode).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<BplBusinessPlan>> SearchAsync(BplBusinessPlanSearchFilter f)
    {
        var q = db.BplBusinessPlans.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.BusinessPlanCode))
        {
            var k = f.BusinessPlanCode.Trim();
            q = q.Where(x => x.BusinessPlanCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.YearPlan))
        {
            var k = f.YearPlan.Trim();
            q = q.Where(x => x.YearPlan == k);
        }
        if (!string.IsNullOrWhiteSpace(f.BusinessPlanStatus))
        {
            var sts = f.BusinessPlanStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.BusinessPlanStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.Version))
        {
            var k = f.Version.Trim();
            q = q.Where(x => x.Version == k);
        }
        if (f.TimesPlan.HasValue)
            q = q.Where(x => x.TimesPlan == f.TimesPlan.Value);

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<BplBusinessPlan>(items, total, idx, size);
    }

    public Task<BplBusinessPlan?> GetByIdAsync(int id)
        => db.BplBusinessPlans.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<BplBusinessPlan?> GetByCodeAsync(string businessPlanCode)
    {
        var key = (businessPlanCode ?? "").Trim();
        return db.BplBusinessPlans.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.BusinessPlanCode == key);
    }

    public async Task<BplCalcResult> CalcBusinessPlanDLAsync(string dealerCode, string yearPlan)
    {
        var dc = (dealerCode ?? "").Trim();
        var yp = (yearPlan ?? DateTime.Today.Year.ToString()).Trim();
        if (!int.TryParse(yp.Length >= 4 ? yp[..4] : yp, out var yr))
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_InvalidYearPlan", $"Năm kế hoạch '{yearPlan}' không hợp lệ.");

        var priorDealCount = await db.DlsDeals.AsNoTracking()
            .CountAsync(d => d.DealerCode == dc && d.DealDate.Year == yr - 1);
        var priorOrderCount = await db.OrdSalesOrderRoots.AsNoTracking()
            .CountAsync(o => o.DealerCode == dc && o.OrderDate.HasValue && o.OrderDate.Value.Year == yr - 1);

        var basePerMonth = Math.Max(1m, Math.Round((priorOrderCount + priorDealCount) / 12m, 0));
        return new BplCalcResult
        {
            DealerCode = dc,
            YearPlan = yp,
            PriorYearDealCount = priorDealCount,
            PriorYearOrderCount = priorOrderCount,
            SuggestedDetails =
            [
                new BplBusinessPlanDtlInputItem
                {
                    ModelCode = "BN7I-CKD",
                    ModelName = "Hyundai Accent",
                    Rtl_TotalQtyDeal = priorDealCount,
                    Rtl_QtyM1 = basePerMonth, Rtl_QtyM2 = basePerMonth, Rtl_QtyM3 = basePerMonth,
                    Ord_QtyM1 = basePerMonth, Ord_QtyM2 = basePerMonth, Ord_QtyM3 = basePerMonth
                }
            ]
        };
    }

    public async Task<BplBusinessPlan> CreateHQAsync(BplBusinessPlanCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.BusinessPlanCode) ? await GetSeqAsync() : req.BusinessPlanCode.Trim().ToUpperInvariant();
        if (code.Length < 5)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_InvalidBusinessPlanCode", $"Mã kế hoạch '{code}' phải >= 5 ký tự.");

        var yearPlan = (req.YearPlan ?? "").Trim();
        if (string.IsNullOrWhiteSpace(yearPlan) || yearPlan.Length < 4)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_InvalidYearPlan", "Năm kế hoạch không hợp lệ.");

        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_ExistBusinessPlanDealer", "Mã đại lý không được trống.");

        if (await db.BplBusinessPlans.AnyAsync(x => x.BusinessPlanCode == code))
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_InvalidBusinessPlanCode", $"Mã kế hoạch '{code}' đã tồn tại.", 409);

        var items = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode)).ToList();
        if (items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_TableDetailBeBlank", "Bảng chi tiết kế hoạch không được trống.");

        ValidateDetails(items);

        var now = DateTime.UtcNow;
        var entity = new BplBusinessPlan
        {
            BusinessPlanCode = code,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            YearPlan = yearPlan,
            BusinessPlanStatus = BplBusinessPlanConst.Status.Pending,
            Version = BplBusinessPlanConst.VersionPlan.Init,
            AreaNameDealer = req.AreaNameDealer?.Trim(),
            HTCStaffInCharge = req.HTCStaffInCharge?.Trim(),
            CreatedDTime = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = items.Select(d => MapDtl(code, yearPlan, d, BplBusinessPlanConst.Status.Pending, BplBusinessPlanConst.VersionPlan.Init, now, user)).ToList()
        };

        db.BplBusinessPlans.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<BplBusinessPlan> UpdateDLAsync(string businessPlanCode, BplBusinessPlanUpdateReq req, string user)
    {
        var entity = await GetByCodeAsync(businessPlanCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanCodeNotFound", $"Không tìm thấy kế hoạch '{businessPlanCode}'.", 404);
        if (entity.BusinessPlanStatus != BplBusinessPlanConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Save_InvalidBusinessPlanStatus", "Chỉ được cập nhật kế hoạch ở trạng thái Chờ duyệt (P).");

        if (req.DealerName != null) entity.DealerName = req.DealerName.Trim();
        if (req.AreaNameDealer != null) entity.AreaNameDealer = req.AreaNameDealer.Trim();
        if (req.HTCStaffInCharge != null) entity.HTCStaffInCharge = req.HTCStaffInCharge.Trim();

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var valid = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.ModelCode)).ToList();
            if (valid.Count == 0)
                throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_TableDetailBeBlank", "Bảng chi tiết kế hoạch không được trống.");
            ValidateDetails(valid);
            db.BplBusinessPlanDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            foreach (var d in valid)
                entity.Details.Add(MapDtl(entity.BusinessPlanCode, entity.YearPlan, d, BplBusinessPlanConst.Status.Pending, entity.Version, now, user));
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<BplBusinessPlan> Approve1HQAsync(string businessPlanCode, int timesPlan, string user)
    {
        var entity = await GetByCodeAsync(businessPlanCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanCodeNotFound", $"Không tìm thấy kế hoạch '{businessPlanCode}'.", 404);
        if (entity.BusinessPlanStatus != BplBusinessPlanConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanStatusInvalid", "Kế hoạch phải ở trạng thái P để duyệt C1.");
        if (timesPlan <= 0)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Approve1_InvliadTimesPlan", "Lần lập kế hoạch (TimesPlan) phải > 0.");

        var yearPrefix = entity.YearPlan.Length >= 4 ? entity.YearPlan[..4] : entity.YearPlan;
        var hasDuplicateTimes = await db.BplBusinessPlans.AnyAsync(x =>
            x.Id != entity.Id && x.DealerCode == entity.DealerCode && x.YearPlan == entity.YearPlan && x.TimesPlan == timesPlan);
        if (hasDuplicateTimes)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_CheckTimesPlan_DuplicateTimesPlan", $"Đã tồn tại kế hoạch lần {timesPlan} cho đại lý {entity.DealerCode} năm {entity.YearPlan}.", 409);

        var hasOtherActual = await db.BplBusinessPlans.AnyAsync(x =>
            x.Id != entity.Id && x.DealerCode == entity.DealerCode && x.Version == BplBusinessPlanConst.VersionPlan.Actual && EF.Functions.Like(x.YearPlan, $"{yearPrefix}%"));
        if (hasOtherActual)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Approve1_ExistDoubleVersionActual", $"Đại lý {entity.DealerCode} năm {yearPrefix} đã có kế hoạch phiên bản ACTUAL.", 409);

        var now = DateTime.UtcNow;
        entity.BusinessPlanStatus = BplBusinessPlanConst.Status.Approve1;
        entity.Version = BplBusinessPlanConst.VersionPlan.Init;
        entity.TimesPlan = timesPlan;
        entity.Appr1DTime = now;
        entity.Appr1By = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.BusinessPlanDtlStatus = BplBusinessPlanConst.Status.Approve;
            d.VersionDtl = BplBusinessPlanConst.VersionPlan.Actual;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<BplBusinessPlan> Approve2HQAsync(string businessPlanCode, string user)
    {
        var entity = await GetByCodeAsync(businessPlanCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanCodeNotFound", $"Không tìm thấy kế hoạch '{businessPlanCode}'.", 404);
        if (entity.BusinessPlanStatus != BplBusinessPlanConst.Status.Approve1)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanStatusInvalid", "Kế hoạch phải ở trạng thái A1 để duyệt C2.");
        if (!entity.TimesPlan.HasValue || entity.TimesPlan.Value <= 0)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Approve1_InvliadTimesPlan", "Kế hoạch chưa có TimesPlan hợp lệ.");

        var yearPrefix = entity.YearPlan.Length >= 4 ? entity.YearPlan[..4] : entity.YearPlan;
        var hasOtherActual = await db.BplBusinessPlans.AnyAsync(x =>
            x.Id != entity.Id && x.DealerCode == entity.DealerCode && x.Version == BplBusinessPlanConst.VersionPlan.Actual && EF.Functions.Like(x.YearPlan, $"{yearPrefix}%"));
        if (hasOtherActual)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Approve2_ExistDoubleVersionActual", $"Đại lý {entity.DealerCode} năm {yearPrefix} đã có kế hoạch phiên bản ACTUAL.", 409);

        var now = DateTime.UtcNow;
        entity.BusinessPlanStatus = BplBusinessPlanConst.Status.Approve2;
        entity.Version = BplBusinessPlanConst.VersionPlan.Actual;
        entity.Appr2DTime = now;
        entity.Appr2By = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.BusinessPlanDtlStatus = BplBusinessPlanConst.Status.Approve;
            d.VersionDtl = BplBusinessPlanConst.VersionPlan.Actual;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<BplBusinessPlan> UnApproveHQAsync(string businessPlanCode, string user)
    {
        var entity = await GetByCodeAsync(businessPlanCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanCodeNotFound", $"Không tìm thấy kế hoạch '{businessPlanCode}'.", 404);
        if (entity.BusinessPlanStatus != BplBusinessPlanConst.Status.Approve2)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanStatusInvalid", "Chỉ được hủy duyệt kế hoạch ở trạng thái A2.");
        if (entity.Version != BplBusinessPlanConst.VersionPlan.Actual)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_VersionInvalid", "Phiên bản kế hoạch phải là ACTUAL để hủy duyệt C2.");

        var now = DateTime.UtcNow;
        entity.BusinessPlanStatus = BplBusinessPlanConst.Status.Pending;
        entity.Version = BplBusinessPlanConst.VersionPlan.Actual;
        entity.Appr1DTime = null;
        entity.Appr1By = null;
        entity.Appr2DTime = null;
        entity.Appr2By = null;
        entity.TimesPlan = null;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.BusinessPlanDtlStatus = BplBusinessPlanConst.Status.Pending;
            d.VersionDtl = BplBusinessPlanConst.VersionPlan.Actual;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteDLAsync(string businessPlanCode, string user)
    {
        var entity = await GetByCodeAsync(businessPlanCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_BusinessPlanCodeNotFound", $"Không tìm thấy kế hoạch '{businessPlanCode}'.", 404);
        if (entity.BusinessPlanStatus != BplBusinessPlanConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Save_InvalidBusinessPlanStatus", "Chỉ được xóa kế hoạch ở trạng thái Chờ duyệt (P).");
        db.BplBusinessPlans.Remove(entity);
        await db.SaveChangesAsync();
    }

    private static void ValidateDetails(List<BplBusinessPlanDtlInputItem> items)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in items)
        {
            var model = d.ModelCode.Trim().ToUpperInvariant();
            if (!seen.Add(model))
                throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_ModelCodeInvalid", $"Model '{model}' bị trùng trong chi tiết kế hoạch.");
            decimal[] nums = [d.Rtl_TotalQtyDeal, d.Rtl_QtyM1, d.Rtl_QtyM2, d.Rtl_QtyM3, d.Rtl_QtyM4, d.Rtl_QtyM5, d.Rtl_QtyM6, d.Rtl_QtyM7, d.Rtl_QtyM8, d.Rtl_QtyM9, d.Rtl_QtyM10, d.Rtl_QtyM11, d.Rtl_QtyM12,
                d.Ord_QtyM1, d.Ord_QtyM2, d.Ord_QtyM3, d.Ord_QtyM4, d.Ord_QtyM5, d.Ord_QtyM6, d.Ord_QtyM7, d.Ord_QtyM8, d.Ord_QtyM9, d.Ord_QtyM10, d.Ord_QtyM11, d.Ord_QtyM12,
                d.BO_TotalQtyBO, d.BO_QtyM1, d.BO_QtyM2, d.BO_QtyM3, d.BO_QtyM4, d.BO_QtyM5, d.BO_QtyM6, d.BO_QtyM7, d.BO_QtyM8, d.BO_QtyM9, d.BO_QtyM10, d.BO_QtyM11, d.BO_QtyM12];
            if (nums.Any(v => v < 0))
                throw new CarDomainException("ErridNDMSSales.BPL_BusinessPlan_Create_InvalidQtyInput", $"Model '{model}' có số lượng âm không hợp lệ.");
        }
    }

    private static BplBusinessPlanDtl MapDtl(string code, string yearPlan, BplBusinessPlanDtlInputItem d, string status, string version, DateTime now, string user) => new()
    {
        BusinessPlanCode = code,
        ModelCode = d.ModelCode.Trim().ToUpperInvariant(),
        ModelName = d.ModelName?.Trim(),
        YearPlan = yearPlan,
        BusinessPlanDtlStatus = status,
        VersionDtl = version,
        Rtl_TotalQtyDeal = d.Rtl_TotalQtyDeal,
        Rtl_QtyM1 = d.Rtl_QtyM1, Rtl_QtyM2 = d.Rtl_QtyM2, Rtl_QtyM3 = d.Rtl_QtyM3, Rtl_QtyM4 = d.Rtl_QtyM4,
        Rtl_QtyM5 = d.Rtl_QtyM5, Rtl_QtyM6 = d.Rtl_QtyM6, Rtl_QtyM7 = d.Rtl_QtyM7, Rtl_QtyM8 = d.Rtl_QtyM8,
        Rtl_QtyM9 = d.Rtl_QtyM9, Rtl_QtyM10 = d.Rtl_QtyM10, Rtl_QtyM11 = d.Rtl_QtyM11, Rtl_QtyM12 = d.Rtl_QtyM12,
        Ord_QtyM1 = d.Ord_QtyM1, Ord_QtyM2 = d.Ord_QtyM2, Ord_QtyM3 = d.Ord_QtyM3, Ord_QtyM4 = d.Ord_QtyM4,
        Ord_QtyM5 = d.Ord_QtyM5, Ord_QtyM6 = d.Ord_QtyM6, Ord_QtyM7 = d.Ord_QtyM7, Ord_QtyM8 = d.Ord_QtyM8,
        Ord_QtyM9 = d.Ord_QtyM9, Ord_QtyM10 = d.Ord_QtyM10, Ord_QtyM11 = d.Ord_QtyM11, Ord_QtyM12 = d.Ord_QtyM12,
        BO_TotalQtyBO = d.BO_TotalQtyBO,
        BO_QtyM1 = d.BO_QtyM1, BO_QtyM2 = d.BO_QtyM2, BO_QtyM3 = d.BO_QtyM3, BO_QtyM4 = d.BO_QtyM4,
        BO_QtyM5 = d.BO_QtyM5, BO_QtyM6 = d.BO_QtyM6, BO_QtyM7 = d.BO_QtyM7, BO_QtyM8 = d.BO_QtyM8,
        BO_QtyM9 = d.BO_QtyM9, BO_QtyM10 = d.BO_QtyM10, BO_QtyM11 = d.BO_QtyM11, BO_QtyM12 = d.BO_QtyM12,
        LogLUDateTime = now,
        LogLUBy = user
    };

    public async Task<byte[]> ExportExcelAsync(BplBusinessPlanSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("BPL_BusinessPlan");
        string[] headers = ["BusinessPlanCode", "DealerCode", "DealerName", "YearPlan", "TimesPlan", "BusinessPlanStatus", "Version", "ModelCode", "Rtl_TotalQtyDeal", "Ord_QtyYear", "BO_TotalQtyBO"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var p in res.Items)
        {
            foreach (var d in p.Details)
            {
                ws.Cells[r, 1].Value = p.BusinessPlanCode;
                ws.Cells[r, 2].Value = p.DealerCode;
                ws.Cells[r, 3].Value = p.DealerName;
                ws.Cells[r, 4].Value = p.YearPlan;
                ws.Cells[r, 5].Value = p.TimesPlan;
                ws.Cells[r, 6].Value = p.BusinessPlanStatus;
                ws.Cells[r, 7].Value = p.Version;
                ws.Cells[r, 8].Value = d.ModelCode;
                ws.Cells[r, 9].Value = d.Rtl_TotalQtyDeal;
                ws.Cells[r, 10].Value = d.TotalOrdYear;
                ws.Cells[r, 11].Value = d.BO_TotalQtyBO;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
