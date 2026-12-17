using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DMS40_Ord_SalesOrderRoot — port 1:1 OrdSalesOrderRootController.Search.</summary>
public class OrdSalesOrderRootSearchFilter
{
    public string? SORCode { get; set; }
    public string? SOType { get; set; }
    public string? DealerCode { get; set; }
    public string? OrderMonth { get; set; }
    public string? SPCode { get; set; }
    public string? SORStatus { get; set; }
    public string? SORStatusDtl { get; set; }
    public string? AreaCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ColorCode { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class OrdSalesOrderRootDetailInputItem
{
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string? OCNDescription { get; set; }
    public string? Color_Int_Ext_VN { get; set; }
    public string? Color_Int_Ext_EN { get; set; }
    public string? QuotaCode { get; set; }
    public decimal UnitPriceInit { get; set; }
    public int RequestedQuantity { get; set; }
    public int QtyMonthCalculationN1 { get; set; }
    public string? Remark { get; set; }
}

public class OrdSalesOrderRootCreateReq
{
    public string? SORCode { get; set; }
    public string SOType { get; set; } = OrdSalesOrderRootConst.SOType.UnPlan;
    public string DealerCode { get; set; } = "";
    public string SPCode { get; set; } = "CSC";
    public string? MonthOrder { get; set; }
    public DateTime? OrderDate { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? DealerName { get; set; }
    public string? ContactName { get; set; }
    public string? CompanyName { get; set; }
    public string? PhoneNo { get; set; }
    public string? FaxNo { get; set; }
    public string? TaxCode { get; set; }
    public string? CompanyAddress { get; set; }
    public List<OrdSalesOrderRootDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần DMS40_Ord_SalesOrderRoot (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class OrdSalesOrderRootUpdateReq
{
    public string? SPCode { get; set; }
    public string? MonthOrder { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string? HTCStaffInCharge { get; set; }
    public string? DealerName { get; set; }
    public string? ContactName { get; set; }
    public string? CompanyName { get; set; }
    public string? PhoneNo { get; set; }
    public string? FaxNo { get; set; }
    public string? TaxCode { get; set; }
    public string? CompanyAddress { get; set; }
    public List<OrdSalesOrderRootDetailInputItem>? Details { get; set; }
}

public class OrdSalesOrderRootApproveItem
{
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public int ApprovedQuantity { get; set; }
    public DateTime ApprovedDate { get; set; } = DateTime.Today;
    public decimal? UnitPriceInit { get; set; }
    public string? Remark { get; set; }
}

public class OrdSalesOrderRootApproveReq
{
    public List<OrdSalesOrderRootApproveItem> Details { get; set; } = [];
}

public sealed record OrdSalesOrderLineLimitCheck(
    string ModelCode,
    string SpecCode,
    string ColorCode,
    int RequestedQuantity,
    decimal? QuotaLimit,
    decimal ExistingApprovedInMonth,
    decimal AmplitudeMaxPercent,
    decimal? InventoryThreshold,
    int CurrentDealerStock,
    decimal? CatalogUnitPrice,
    bool WithinLimits,
    string Note);

public sealed record OrdSalesOrderQuotaCheckResult(
    string SORCode,
    string DealerCode,
    string OrderMonth,
    bool AllWithinLimits,
    List<OrdSalesOrderLineLimitCheck> Lines);

public interface IOrdSalesOrderRootService
{
    Task<string> GetSeqForOrdSalesOrderRootAsync(string soType);
    Task<PagedResult<OrdSalesOrderRoot>> SearchAsync(OrdSalesOrderRootSearchFilter filter);
    Task<OrdSalesOrderRoot?> GetByIdAsync(int id);
    Task<OrdSalesOrderRoot?> GetBySORCodeAsync(string sorCode);
    Task<OrdSalesOrderQuotaCheckResult> CheckLimitsAsync(string sorCode);
    Task<OrdSalesOrderRoot> CreateDLAsync(OrdSalesOrderRootCreateReq req, string user);
    Task<OrdSalesOrderRoot> UpdateDLAsync(string sorCode, OrdSalesOrderRootUpdateReq req, string user);
    Task DeleteDLAsync(string sorCode, string user);
    Task<OrdSalesOrderRoot> Approve1HQAsync(string sorCode, OrdSalesOrderRootApproveReq req, string user);
    Task<OrdSalesOrderRoot> Approve2HQAsync(string sorCode, OrdSalesOrderRootApproveReq req, string user);
    Task<OrdSalesOrderRoot> FinishHQAsync(string sorCode, string user);
    Task<OrdSalesOrderRoot> Cancel1HQAsync(string sorCode, string user);
    Task<OrdSalesOrderRoot> Cancel2HQAsync(string sorCode, string user);
    Task<byte[]> ExportExcelAsync(OrdSalesOrderRootSearchFilter filter);
}

public class OrdSalesOrderRootService(AppDbContext db) : IOrdSalesOrderRootService
{
    static OrdSalesOrderRootService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForOrdSalesOrderRootAsync(string soType)
    {
        var type = (soType ?? "").Trim().ToUpperInvariant();
        if (type != OrdSalesOrderRootConst.SOType.Plan && type != OrdSalesOrderRootConst.SOType.UnPlan)
            throw new CarDomainException("ErridNDMSSales.SequenceGetForDMSOrdSalesOrderRoot_SOTypeOrFlagTCGInvalid", $"Loại đơn hàng SOType='{soType}' không hợp lệ (chỉ nhận P hoặc U).");

        var prefix = $"{DateTime.Now:yyMM}SO{type}";
        var existing = await db.OrdSalesOrderRoots.AsNoTracking()
            .Where(x => EF.Functions.Like(x.SORCode, $"{prefix}%"))
            .Select(x => x.SORCode)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max)
                max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<OrdSalesOrderRoot>> SearchAsync(OrdSalesOrderRootSearchFilter f)
    {
        if (f.CreateDTimeFrom.HasValue && f.CreateDTimeTo.HasValue && f.CreateDTimeFrom.Value > f.CreateDTimeTo.Value)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Search_InvalidDateRange", "CreateDTimeFrom không được lớn hơn CreateDTimeTo.");

        var q = db.OrdSalesOrderRoots.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.SORCode))
        {
            var pat = $"%{f.SORCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SORCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.SOType))
        {
            var st = f.SOType.Trim();
            q = q.Where(x => x.SOType == st);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dl = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dl);
        }
        if (!string.IsNullOrWhiteSpace(f.OrderMonth))
        {
            var om = f.OrderMonth.Trim();
            q = q.Where(x => x.OrderMonth == om || x.MonthOrder == om);
        }
        if (!string.IsNullOrWhiteSpace(f.SPCode))
        {
            var pat = $"%{f.SPCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SPCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.SORStatus))
        {
            var st = f.SORStatus.Trim();
            q = q.Where(x => x.SORStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.SORStatusDtl))
        {
            var std = f.SORStatusDtl.Trim();
            q = q.Where(x => x.Details.Any(d => d.SORStatusDtl == std));
        }
        if (!string.IsNullOrWhiteSpace(f.AreaCode))
        {
            var pat = $"%{f.AreaCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.AreaCode ?? "", pat));
        }
        if (f.CreateDTimeFrom.HasValue)
        {
            var d = f.CreateDTimeFrom.Value.Date;
            q = q.Where(x => x.CreateDTime >= d);
        }
        if (f.CreateDTimeTo.HasValue)
        {
            var d = f.CreateDTimeTo.Value.Date.AddDays(1);
            q = q.Where(x => x.CreateDTime < d);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = $"%{f.ModelCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.ModelCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = $"%{f.SpecCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.SpecCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorCode))
        {
            var pat = $"%{f.ColorCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.ColorCode, pat)));
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<OrdSalesOrderRoot>(items, total, pageIndex, pageSize);
    }

    public Task<OrdSalesOrderRoot?> GetByIdAsync(int id)
        => db.OrdSalesOrderRoots.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<OrdSalesOrderRoot?> GetBySORCodeAsync(string sorCode)
    {
        if (string.IsNullOrWhiteSpace(sorCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_GetBySORCode_SORCodeRequired", "Số đơn hàng SORCode không được để trống.");
        var key = sorCode.Trim();
        return db.OrdSalesOrderRoots.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
    }

    public async Task<OrdSalesOrderQuotaCheckResult> CheckLimitsAsync(string sorCode)
    {
        var entity = await GetBySORCodeAsync(sorCode)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{sorCode}'.", 404);

        var orderMonth = entity.OrderMonth ?? entity.MonthOrder ?? DateTime.Today.ToString("yyyy-MM");
        var dealerCode = entity.DealerCode;
        var results = new List<OrdSalesOrderLineLimitCheck>();

        foreach (var d in entity.Details)
        {
            var quota = await db.MngQuotas.AsNoTracking()
                .FirstOrDefaultAsync(q => q.DealerCode == dealerCode && q.SpecCode == d.SpecCode && q.FlagActive == "1");
            var amp = await db.MstAmplitudeApprOrds.AsNoTracking()
                .FirstOrDefaultAsync(a => a.DealerCode == dealerCode && a.ModelCode == d.ModelCode);
            var thresh = await db.MstDealerInventoryThresholds.AsNoTracking()
                .FirstOrDefaultAsync(t => t.DealerCode == dealerCode && t.ModelCode == d.ModelCode && t.FlagActive == "1");

            var existingApproved = await db.OrdSalesOrderRootDetails.AsNoTracking()
                .Where(x => x.SORCode != entity.SORCode
                         && x.SpecCode == d.SpecCode
                         && x.SalesOrderRoot != null
                         && x.SalesOrderRoot.DealerCode == dealerCode
                         && (x.SalesOrderRoot.OrderMonth == orderMonth || x.SalesOrderRoot.MonthOrder == orderMonth)
                         && (x.SalesOrderRoot.SORStatus == "A" || x.SalesOrderRoot.SORStatus == "F"))
                .Select(x => x.Approved1QuantityTotal)
                .ToListAsync();
            var usedQty = existingApproved.Sum();

            var stockCount = await db.CarCars.AsNoTracking()
                .CountAsync(c => c.DealerCode == dealerCode
                              && c.ModelCode == d.ModelCode
                              && c.FlagActive == "1"
                              && c.DeliveryStatus != "F");

            var priceRow = await LookupCarPriceAsync(entity.SOType, d.ModelCode, d.SpecCode, d.ColorCode, dealerCode);
            var ampPct = amp?.AmplitudeOrdMax ?? 0m;
            var ok = true;
            var notes = new List<string>();

            if (quota is { QtyQuota: > 0m })
            {
                var maxAllowed = quota.QtyQuota * (1m + ampPct / 100m);
                if (usedQty + d.RequestedQuantity > maxAllowed)
                {
                    ok = false;
                    notes.Add($"Vượt Quota ({usedQty + d.RequestedQuantity} > {maxAllowed:0.##})");
                }
                else
                {
                    notes.Add($"Quota OK ({usedQty + d.RequestedQuantity}/{maxAllowed:0.##})");
                }
            }
            else
            {
                notes.Add("Chưa khóa Quota");
            }

            if (thresh is { Qty: > 0m })
            {
                if (stockCount + d.RequestedQuantity > thresh.Qty)
                {
                    ok = false;
                    notes.Add($"Vượt trần tồn ĐL ({stockCount + d.RequestedQuantity} > {thresh.Qty:0.##})");
                }
                else
                {
                    notes.Add($"Tồn ĐL OK ({stockCount}/{thresh.Qty:0.##})");
                }
            }

            if (priceRow != null)
                notes.Add($"Giá NY: {priceRow.UnitPrice:N0} đ");

            results.Add(new OrdSalesOrderLineLimitCheck(
                d.ModelCode,
                d.SpecCode,
                d.ColorCode,
                d.RequestedQuantity,
                quota?.QtyQuota,
                usedQty,
                ampPct,
                thresh?.Qty,
                stockCount,
                priceRow?.UnitPrice,
                ok,
                string.Join(" · ", notes)));
        }

        return new OrdSalesOrderQuotaCheckResult(
            entity.SORCode,
            dealerCode,
            orderMonth,
            results.All(r => r.WithinLimits),
            results);
    }

    /// <summary>Kiểm tra ngưỡng tồn kho đại lý (Mst_DealerInventoryThreshold) nếu có cấu hình trong DB.</summary>
    private async Task EnsureDealerInventoryThresholdAsync(string dealerCode, string modelCode, int approvedQty, string stage)
    {
        var thresh = await db.MstDealerInventoryThresholds.AsNoTracking()
            .FirstOrDefaultAsync(t => t.DealerCode == dealerCode && t.ModelCode == modelCode && t.FlagActive == "1");
        if (thresh is not { Qty: > 0m } || approvedQty <= 0) return;

        var stock = await db.CarCars.AsNoTracking()
            .CountAsync(c => c.DealerCode == dealerCode
                          && c.ModelCode == modelCode
                          && c.FlagActive == "1"
                          && c.DeliveryStatus != "F");
        if (stock + approvedQty > thresh.Qty)
            throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_OverInventoryThreshold",
                $"Không thể {stage}: tồn kho đại lý '{dealerCode}' model '{modelCode}' sau duyệt sẽ là {stock + approvedQty} (tồn hiện tại {stock} + duyệt {approvedQty}), vượt ngưỡng tồn kho cho phép {thresh.Qty:0.##}.", 409);
    }

    private async Task<MstCarPrice?> LookupCarPriceAsync(string soType, string modelCode, string specCode, string colorCode, string dealerCode)
    {
        var dealer = await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(d => d.DealerCode == dealerCode);
        string? wsGroup = null;
        if (!string.IsNullOrWhiteSpace(dealer?.ProvinceCode))
        {
            wsGroup = await db.MstWSPriceGroupProvinces.AsNoTracking()
                .Where(p => p.ProvinceCode == dealer.ProvinceCode)
                .Select(p => p.WSPriceGroupCode)
                .FirstOrDefaultAsync();
        }

        var prices = await db.MstCarPrices.AsNoTracking()
            .Where(p => p.ModelCode == modelCode && p.SpecCode == specCode)
            .OrderByDescending(p => p.EffectiveDate)
            .ToListAsync();

        return prices.FirstOrDefault(p =>
                   (p.SOType == soType || p.SOType == "ALL")
                   && (p.ColorCode == colorCode || p.ColorCode == "ALL")
                   && (!string.IsNullOrEmpty(wsGroup) ? (p.WSPriceGroupCode == wsGroup || p.WSPriceGroupCode == "ALL") : p.WSPriceGroupCode == "ALL"))
               ?? prices.FirstOrDefault();
    }

    public async Task<OrdSalesOrderRoot> CreateDLAsync(OrdSalesOrderRootCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidInput", "Dữ liệu đơn đặt hàng không hợp lệ.");

        var sorCode = (req.SORCode ?? "").Trim();
        var soType = (req.SOType ?? "").Trim().ToUpperInvariant();
        var dealerCode = (req.DealerCode ?? "").Trim();
        var spCode = (req.SPCode ?? "").Trim();

        if (sorCode.Length < 5)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidSOCode", $"Số đơn hàng '{sorCode}' phải có tối thiểu 5 ký tự.");

        if (soType != OrdSalesOrderRootConst.SOType.Plan && soType != OrdSalesOrderRootConst.SOType.UnPlan)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidInput", $"Loại đơn hàng '{soType}' không hợp lệ (chỉ nhận P hoặc U).");

        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidInput", "Mã đại lý DealerCode không được để trống.");

        if (string.IsNullOrWhiteSpace(spCode))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesPolicy_CheckDB_SPCodeNotFound", "Chính sách đơn hàng SPCode không được để trống.");

        if (soType == OrdSalesOrderRootConst.SOType.Plan && !spCode.Equals("CSC", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidSPCode", "Đơn hàng kế hoạch (P) bắt buộc sử dụng chính sách CSC.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_Input_DMS40_Ord_SalesOrderRootDetailTblNotFound", "Bảng chi tiết DMS40_Ord_SalesOrderRootDetail không được để trống.");

        if (await db.OrdSalesOrderRoots.AnyAsync(x => x.SORCode == sorCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootExist", $"Số đơn hàng '{sorCode}' đã tồn tại.", 409);

        var now = DateTime.Now;
        var monthOrder = string.IsNullOrWhiteSpace(req.MonthOrder) ? now.ToString("yyyy-MM") : req.MonthOrder.Trim();
        var orderMonthDate = DateTime.TryParse($"{monthOrder}-01", out var parsedMonth) ? parsedMonth : new DateTime(now.Year, now.Month, 1);
        var orderMonth = orderMonthDate.ToString("yyyy-MM");
        var productionMonth = soType == OrdSalesOrderRootConst.SOType.UnPlan ? orderMonth : orderMonthDate.AddMonths(1).ToString("yyyy-MM");
        var expectedMonth = soType == OrdSalesOrderRootConst.SOType.UnPlan ? orderMonth : orderMonthDate.AddMonths(2).ToString("yyyy-MM");

        var details = BuildDetails(sorCode, req.Details, user, now);

        var entity = new OrdSalesOrderRoot
        {
            SORCode = sorCode,
            SOType = soType,
            SOTypeName = OrdSalesOrderRootConst.SOType.Get(soType),
            DealerCode = dealerCode,
            SPCode = spCode,
            MonthOrder = monthOrder,
            OrderMonth = orderMonth,
            ProductionMonth = productionMonth,
            ExpectedMonth = expectedMonth,
            ExpectTime = expectedMonth,
            OrderDate = req.OrderDate ?? now.Date,
            SORStatus = OrdSalesOrderRootConst.Status.Pending,
            AreaCode = req.AreaCode?.Trim(),
            AreaName = req.AreaName?.Trim(),
            HTCStaffInCharge = req.HTCStaffInCharge?.Trim(),
            DealerName = req.DealerName?.Trim(),
            ContactName = req.ContactName?.Trim(),
            CompanyName = req.CompanyName?.Trim(),
            PhoneNo = req.PhoneNo?.Trim(),
            FaxNo = req.FaxNo?.Trim(),
            TaxCode = req.TaxCode?.Trim(),
            CompanyAddress = req.CompanyAddress?.Trim(),
            CreateDTime = now,
            CreateBy = user,
            LUDTime = now,
            LUBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details
        };

        db.OrdSalesOrderRoots.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<OrdSalesOrderRoot> UpdateDLAsync(string sorCode, OrdSalesOrderRootUpdateReq req, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidSORStatus", $"Đơn hàng '{key}' có trạng thái '{entity.SORStatus}', chỉ cho phép sửa khi đang Chờ duyệt (P).", 409);

        var now = DateTime.Now;
        if (!string.IsNullOrWhiteSpace(req.SPCode))
        {
            var spCode = req.SPCode.Trim();
            if (entity.SOType == OrdSalesOrderRootConst.SOType.Plan && !spCode.Equals("CSC", StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidSPCode", "Đơn hàng kế hoạch (P) bắt buộc sử dụng chính sách CSC.");
            entity.SPCode = spCode;
        }
        if (!string.IsNullOrWhiteSpace(req.MonthOrder))
        {
            entity.MonthOrder = req.MonthOrder.Trim();
            if (DateTime.TryParse($"{entity.MonthOrder}-01", out var m))
            {
                entity.OrderMonth = m.ToString("yyyy-MM");
                entity.ProductionMonth = entity.SOType == OrdSalesOrderRootConst.SOType.UnPlan ? entity.OrderMonth : m.AddMonths(1).ToString("yyyy-MM");
                entity.ExpectedMonth = entity.SOType == OrdSalesOrderRootConst.SOType.UnPlan ? entity.OrderMonth : m.AddMonths(2).ToString("yyyy-MM");
                entity.ExpectTime = entity.ExpectedMonth;
            }
        }
        entity.AreaCode = req.AreaCode ?? entity.AreaCode;
        entity.AreaName = req.AreaName ?? entity.AreaName;
        entity.HTCStaffInCharge = req.HTCStaffInCharge ?? entity.HTCStaffInCharge;
        entity.DealerName = req.DealerName ?? entity.DealerName;
        entity.ContactName = req.ContactName ?? entity.ContactName;
        entity.CompanyName = req.CompanyName ?? entity.CompanyName;
        entity.PhoneNo = req.PhoneNo ?? entity.PhoneNo;
        entity.FaxNo = req.FaxNo ?? entity.FaxNo;
        entity.TaxCode = req.TaxCode ?? entity.TaxCode;
        entity.CompanyAddress = req.CompanyAddress ?? entity.CompanyAddress;

        if (req.Details != null)
        {
            if (req.Details.Count == 0)
                throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_Input_DMS40_Ord_SalesOrderRootDetailTblNotFound", "Bảng chi tiết DMS40_Ord_SalesOrderRootDetail không được để trống.");
            db.OrdSalesOrderRootDetails.RemoveRange(entity.Details);
            entity.Details = BuildDetails(entity.SORCode, req.Details, user, now);
        }

        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteDLAsync(string sorCode, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_InvalidSORStatus", $"Đơn hàng '{key}' có trạng thái '{entity.SORStatus}', chỉ cho phép xóa khi đang Chờ duyệt (P).", 409);

        db.OrdSalesOrderRoots.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<OrdSalesOrderRoot> Approve1HQAsync(string sorCode, OrdSalesOrderRootApproveReq req, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_StatusNotMatched", $"Đơn hàng '{key}' đang ở trạng thái '{entity.SORStatus}', yêu cầu P để duyệt cấp 1.", 409);

        if (req?.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve_Input_SalesOrderRootDetailTblNotFound", "Chưa truyền danh sách dòng duyệt cấp 1.");

        if (req.Details.Count != entity.Details.Count)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve_InvalidDetailRowCount", "Số dòng duyệt phải khớp đúng số dòng chi tiết của đơn hàng.");

        var distinctDates = req.Details.Select(d => d.ApprovedDate.Date).Distinct().Count();
        if (distinctDates > 1)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve1HQ_NotSameApprovedDate", "Ngày duyệt cấp 1 của mọi dòng chi tiết phải trùng nhau.");

        var now = DateTime.Now;
        foreach (var d in entity.Details)
        {
            var inp = req.Details.FirstOrDefault(x =>
                x.SpecCode.Trim() == d.SpecCode &&
                x.ModelCode.Trim() == d.ModelCode &&
                x.ColorCode.Trim() == d.ColorCode);
            if (inp == null)
                throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve_Input_SalesOrderRootDetailTblInvalid", $"Thiếu dòng duyệt cho Spec '{d.SpecCode}' / Model '{d.ModelCode}' / Màu '{d.ColorCode}'.");
            if (inp.ApprovedQuantity < 0 || inp.ApprovedQuantity > d.RequestedQuantity)
                throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve_InvalidValue", $"Số lượng duyệt ({inp.ApprovedQuantity}) phải nằm trong [0..{d.RequestedQuantity}].");

            d.Approved1Quantity = inp.ApprovedQuantity;
            d.Approved1Date = inp.ApprovedDate.Date;
            d.Approved1QuantityTotal = inp.ApprovedQuantity;
            d.SORStatusDtl = OrdSalesOrderRootConst.Status.Approved;
            d.QtyRemain = Math.Max(0, d.RequestedQuantity - d.Approved1QuantityTotal - d.Approved2QuantityTotal);
            if (inp.UnitPriceInit.HasValue && inp.UnitPriceInit.Value > 0)
            {
                d.UnitPriceInit = inp.UnitPriceInit.Value;
                d.UnitPrice = inp.UnitPriceInit.Value;
                d.TotalAmount = d.UnitPriceInit * d.RequestedQuantity;
            }
            else if (d.UnitPriceInit <= 0)
            {
                var priceRow = await LookupCarPriceAsync(entity.SOType, d.ModelCode, d.SpecCode, d.ColorCode, entity.DealerCode);
                if (priceRow != null && priceRow.UnitPrice > 0)
                {
                    d.UnitPriceInit = priceRow.UnitPrice;
                    d.UnitPrice = priceRow.UnitPrice;
                    d.TotalAmount = priceRow.UnitPrice * d.RequestedQuantity;
                }
            }

            // Kiểm tra hạn mức Quota (Mng_Quota) + Biên độ duyệt (Mst_AmplitudeApprOrd) nếu có cấu hình
            var quota = await db.MngQuotas.AsNoTracking()
                .FirstOrDefaultAsync(q => q.DealerCode == entity.DealerCode && q.SpecCode == d.SpecCode && q.FlagActive == "1");
            if (quota is { QtyQuota: > 0m } && inp.ApprovedQuantity > 0)
            {
                var amp = await db.MstAmplitudeApprOrds.AsNoTracking()
                    .FirstOrDefaultAsync(a => a.DealerCode == entity.DealerCode && a.ModelCode == d.ModelCode);
                var ampFactor = 1m + ((amp?.AmplitudeOrdMax ?? 0m) / 100m);
                var orderMonth = entity.OrderMonth ?? entity.MonthOrder ?? DateTime.Today.ToString("yyyy-MM");
                var existingUsed = (await db.OrdSalesOrderRootDetails.AsNoTracking()
                    .Where(x => x.SORCode != entity.SORCode
                             && x.SpecCode == d.SpecCode
                             && x.SalesOrderRoot != null
                             && x.SalesOrderRoot.DealerCode == entity.DealerCode
                             && (x.SalesOrderRoot.OrderMonth == orderMonth || x.SalesOrderRoot.MonthOrder == orderMonth)
                             && (x.SalesOrderRoot.SORStatus == "A" || x.SalesOrderRoot.SORStatus == "F"))
                    .Select(x => x.Approved1QuantityTotal)
                    .ToListAsync()).Sum();
                var maxQuota = quota.QtyQuota * ampFactor;
                if (existingUsed + inp.ApprovedQuantity > maxQuota)
                    throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_Approve1_OverQuota",
                        $"SL duyệt ({existingUsed + inp.ApprovedQuantity}) vượt hạn mức Quota + biên độ ({maxQuota:0.##}) cho đại lý '{entity.DealerCode}' / Spec '{d.SpecCode}'.", 409);
            }

            await EnsureDealerInventoryThresholdAsync(entity.DealerCode, d.ModelCode, inp.ApprovedQuantity, "duyệt cấp 1");

            if (!string.IsNullOrWhiteSpace(inp.Remark))
                d.Remark = inp.Remark.Trim();
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        if (entity.Details.Sum(x => x.Approved1Quantity) <= 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve_TotalApprovedQuantityInvalid", "Tổng số lượng duyệt cấp 1 phải lớn hơn 0.");

        entity.SORStatus = OrdSalesOrderRootConst.Status.Approved;
        entity.ApprDTime = now;
        entity.ApprBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<OrdSalesOrderRoot> Approve2HQAsync(string sorCode, OrdSalesOrderRootApproveReq req, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_StatusNotMatched", $"Đơn hàng '{key}' phải ở trạng thái Đã duyệt (A) để duyệt cấp 2.", 409);

        if (req?.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Approve_Input_SalesOrderRootDetailTblNotFound", "Chưa truyền danh sách dòng duyệt cấp 2.");

        var now = DateTime.Now;
        foreach (var d in entity.Details)
        {
            var inp = req.Details.FirstOrDefault(x =>
                x.SpecCode.Trim() == d.SpecCode &&
                x.ModelCode.Trim() == d.ModelCode &&
                x.ColorCode.Trim() == d.ColorCode);
            if (inp == null) continue;
            var maxRemain = d.RequestedQuantity - d.Approved1QuantityTotal;
            if (inp.ApprovedQuantity < 0 || inp.ApprovedQuantity > maxRemain)
                throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_Approve2_InvalidDetailApprovedQuantity", $"SL duyệt cấp 2 ({inp.ApprovedQuantity}) vượt quá SL còn lại ({maxRemain}).");

            if (inp.ApprovedQuantity > 0)
                await EnsureDealerInventoryThresholdAsync(entity.DealerCode, d.ModelCode, d.Approved1QuantityTotal + inp.ApprovedQuantity, "duyệt cấp 2");

            d.Approved2Quantity = inp.ApprovedQuantity;
            d.Approved2Date = inp.ApprovedDate.Date;
            d.Approved2QuantityTotal = inp.ApprovedQuantity;
            d.QtyRemain = Math.Max(0, d.RequestedQuantity - d.Approved1QuantityTotal - d.Approved2QuantityTotal);
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<OrdSalesOrderRoot> FinishHQAsync(string sorCode, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_StatusNotMatched", $"Đơn hàng '{key}' đang ở trạng thái '{entity.SORStatus}', chỉ kết thúc đơn Đã duyệt (A).", 409);

        var allowedSp = new[] { "CSC", "KCK", "CCK", "DLM", "NG" };
        if (!allowedSp.Contains(entity.SPCode.Trim(), StringComparer.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Finish_NotAllowSPCode", $"Chính sách '{entity.SPCode}' không được phép kết thúc đơn hàng (chỉ hỗ trợ CSC, KCK, CCK, DLM, NG).", 409);

        var now = DateTime.Now;
        foreach (var d in entity.Details)
        {
            // Không ghi đè Approved2 đã được nhập ở bước duyệt cấp 2; chỉ điền mặc định khi chưa có giá trị
            if (d.Approved2Quantity <= 0 && d.Approved2QuantityTotal <= 0)
            {
                d.Approved2Quantity = d.Approved1Quantity;
                d.Approved2QuantityTotal = d.Approved1QuantityTotal;
                d.Approved2Date ??= d.Approved1Date;
            }
            d.SORStatusDtl = OrdSalesOrderRootConst.Status.Finished;
            d.UnApprovedQuantityTotal = d.QtyRemain;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        entity.SORStatus = OrdSalesOrderRootConst.Status.Finished;
        entity.FinishDTime = now;
        entity.FinishBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        // Side-effect End-to-End: tự động sinh các xe đặt hàng Car_Car tương ứng số lượng đã duyệt nếu chưa sinh
        var alreadyGenerated = await db.CarCars.AsNoTracking().AnyAsync(c => c.SOCode == entity.SORCode);
        if (!alreadyGenerated)
        {
            var specCache = new Dictionary<string, MstCarSpec?>(StringComparer.OrdinalIgnoreCase);
            var pmTerms = await db.MstPaymentTerms.AsNoTracking()
                .Include(pt => pt.Details)
                .Include(pt => pt.Dealers)
                .ToListAsync();

            var carIdx = 0;
            foreach (var d in entity.Details)
            {
                var qty = d.Approved2Quantity > 0 ? d.Approved2Quantity : d.Approved1Quantity;
                if (qty <= 0) continue;

                if (!specCache.TryGetValue(d.SpecCode, out var specObj))
                {
                    specObj = await db.MstCarSpecs.AsNoTracking().FirstOrDefaultAsync(s => s.SpecCode == d.SpecCode);
                    specCache[d.SpecCode] = specObj;
                }

                var price = d.UnitPriceInit > 0
                    ? d.UnitPriceInit
                    : (await LookupCarPriceAsync(entity.SOType, d.ModelCode, d.SpecCode, d.ColorCode, entity.DealerCode))?.UnitPrice
                      ?? specObj?.UnitPrice
                      ?? 550_000_000m;

                var pmTerm = pmTerms.FirstOrDefault(pt =>
                    pt.Dealers.Any(dl => string.Equals(dl.DealerCode, entity.DealerCode, StringComparison.OrdinalIgnoreCase))
                    && pt.Details.Any(pd => string.Equals(pd.SpecCode, d.SpecCode, StringComparison.OrdinalIgnoreCase)));
                var depEndDays = pmTerm?.DepositDutyEndDays > 0 ? pmTerm.DepositDutyEndDays : 7;
                var grtEndDays = pmTerm?.GuaranteeEndDays > 0 ? pmTerm.GuaranteeEndDays : 30;

                for (int q = 0; q < qty; q++)
                {
                    carIdx++;
                    var carId = $"CAR-{entity.SORCode}-{carIdx:D3}";
                    if (await db.CarCars.AsNoTracking().AnyAsync(c => c.CarId == carId)) continue;

                    db.CarCars.Add(new CarCar
                    {
                        CarId = carId,
                        DealerCode = entity.DealerCode,
                        SOCode = entity.SORCode,
                        SPCode = entity.SPCode,
                        OrderMonth = entity.OrderMonth ?? entity.MonthOrder ?? now.ToString("yyyy-MM"),
                        ModelCode = d.ModelCode,
                        RootSpec = specObj?.RootSpec ?? d.SpecCode,
                        SpecCode = d.SpecCode,
                        SpecDescription = d.SpecDescription ?? specObj?.SpecDescription,
                        ColorCode = d.ColorCode,
                        AssemblyStatus = specObj?.AssemblyStatus ?? (d.ModelCode.Contains("CBU", StringComparison.OrdinalIgnoreCase) ? "CBU" : "CKD"),
                        UnitPriceInit = price,
                        UnitPriceActual = price,
                        ApprovedDate = d.Approved2Date ?? d.Approved1Date ?? now.Date,
                        DepositDutyEndDate = now.Date.AddDays(depEndDays),
                        GrtEndDate = now.Date.AddDays(grtEndDays),
                        PaymentStatus = CarCarConst.Stage.Pending,
                        DeliveryStatus = CarCarConst.Stage.Null,
                        FlagMapVIN = CarVinConst.Flag.Active,
                        FlagAllowChangeVIN = CarVinConst.Flag.Active,
                        FlagActive = CarVinConst.Flag.Active,
                        CreatedDate = now,
                        CreatedBy = user,
                        LogLUDateTime = now,
                        LogLUBy = user
                    });
                }
            }
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<OrdSalesOrderRoot> Cancel1HQAsync(string sorCode, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_StatusNotMatched", $"Đơn hàng '{key}' đang ở trạng thái '{entity.SORStatus}', Cancel1HQ chỉ áp dụng cho trạng thái P.", 409);

        if (entity.SOType != OrdSalesOrderRootConst.SOType.UnPlan)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Cancel1_InvalidSOType", "Cancel1HQ chỉ áp dụng cho đơn hàng ngoài kế hoạch (SOType=U).", 409);

        var now = DateTime.Now;
        foreach (var d in entity.Details)
        {
            d.SORStatusDtl = OrdSalesOrderRootConst.Status.Cancel;
            d.CancelQuantityTotal = d.RequestedQuantity;
            d.QtyRemain = 0;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        entity.SORStatus = OrdSalesOrderRootConst.Status.Cancel;
        entity.CancelDTime = now;
        entity.CancelBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<OrdSalesOrderRoot> Cancel2HQAsync(string sorCode, string user)
    {
        var key = (sorCode ?? "").Trim();
        var entity = await db.OrdSalesOrderRoots.Include(x => x.Details).FirstOrDefaultAsync(x => x.SORCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_SalesOrderRootNotFound", $"Không tìm thấy đơn hàng '{key}'.", 404);

        if (entity.SORStatus != OrdSalesOrderRootConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_CheckDB_StatusNotMatched", $"Đơn hàng '{key}' có trạng thái '{entity.SORStatus}', Cancel2HQ yêu cầu trạng thái Đã duyệt (A).", 409);

        if (entity.SOType != OrdSalesOrderRootConst.SOType.UnPlan)
            throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Cancel2_InvalidSOType", "Cancel2HQ chỉ áp dụng cho đơn hàng ngoài kế hoạch (SOType=U).", 409);

        var now = DateTime.Now;
        foreach (var d in entity.Details)
        {
            d.SORStatusDtl = OrdSalesOrderRootConst.Status.Pending;
            d.Approved1Quantity = 0;
            d.Approved1QuantityTotal = 0;
            d.Approved1Date = null;
            d.QtyRemain = d.RequestedQuantity;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        entity.SORStatus = OrdSalesOrderRootConst.Status.Pending;
        entity.ApprDTime = null;
        entity.ApprBy = null;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<byte[]> ExportExcelAsync(OrdSalesOrderRootSearchFilter filter)
    {
        var res = await SearchAsync(new OrdSalesOrderRootSearchFilter
        {
            SORCode = filter.SORCode,
            SOType = filter.SOType,
            DealerCode = filter.DealerCode,
            SPCode = filter.SPCode,
            SORStatus = filter.SORStatus,
            AreaCode = filter.AreaCode,
            ModelCode = filter.ModelCode,
            SpecCode = filter.SpecCode,
            ColorCode = filter.ColorCode,
            CreateDTimeFrom = filter.CreateDTimeFrom,
            CreateDTimeTo = filter.CreateDTimeTo,
            PageIndex = 0,
            PageSize = 200
        });

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Ord_SalesOrderRoot");
        string[] headers = ["STT", "SORCode", "SOType", "DealerCode", "SPCode", "MonthOrder", "SORStatus", "ModelCode", "SpecCode", "ColorCode", "RequestedQty", "Approved1Qty", "Approved2Qty", "UnitPriceInit", "TotalAmount"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2, stt = 0;
        foreach (var o in res.Items)
        {
            if (o.Details.Count == 0)
            {
                stt++;
                ws.Cells[r, 1].Value = stt;
                ws.Cells[r, 2].Value = o.SORCode;
                ws.Cells[r, 3].Value = o.SOType;
                ws.Cells[r, 4].Value = o.DealerCode;
                ws.Cells[r, 5].Value = o.SPCode;
                ws.Cells[r, 6].Value = o.MonthOrder;
                ws.Cells[r, 7].Value = o.SORStatus;
                r++;
                continue;
            }
            foreach (var d in o.Details)
            {
                stt++;
                ws.Cells[r, 1].Value = stt;
                ws.Cells[r, 2].Value = o.SORCode;
                ws.Cells[r, 3].Value = o.SOType;
                ws.Cells[r, 4].Value = o.DealerCode;
                ws.Cells[r, 5].Value = o.SPCode;
                ws.Cells[r, 6].Value = o.MonthOrder;
                ws.Cells[r, 7].Value = o.SORStatus;
                ws.Cells[r, 8].Value = d.ModelCode;
                ws.Cells[r, 9].Value = d.SpecCode;
                ws.Cells[r, 10].Value = d.ColorCode;
                ws.Cells[r, 11].Value = d.RequestedQuantity;
                ws.Cells[r, 12].Value = d.Approved1Quantity;
                ws.Cells[r, 13].Value = d.Approved2Quantity;
                ws.Cells[r, 14].Value = d.UnitPriceInit;
                ws.Cells[r, 15].Value = d.TotalAmount;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static List<OrdSalesOrderRootDetail> BuildDetails(string sorCode, List<OrdSalesOrderRootDetailInputItem> items, string user, DateTime now)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<OrdSalesOrderRootDetail>();
        foreach (var item in items)
        {
            var spec = (item.SpecCode ?? "").Trim();
            var model = (item.ModelCode ?? "").Trim();
            var color = (item.ColorCode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(spec) || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(color))
                throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_ỊnvalidValue", "SpecCode, ModelCode và ColorCode không được để trống.");

            var key = $"{spec}|{model}|{color}";
            if (!seen.Add(key))
                throw new CarDomainException("ErridNDMSSales.Ord_SalesOrder_Create_DuplicateKeyDetail", $"Trùng cặp chi tiết '{key}'.", 409);

            if (item.RequestedQuantity <= 0)
                throw new CarDomainException("ErridNDMSSales.DMS40_Ord_SalesOrderRoot_Save_RequestedQuantityInvalid", $"Số lượng đặt hàng '{key}' phải lớn hơn 0.");

            list.Add(new OrdSalesOrderRootDetail
            {
                SORCode = sorCode,
                SpecCode = spec,
                ModelCode = model,
                ColorCode = color,
                ModelName = item.ModelName?.Trim(),
                SpecDescription = item.SpecDescription?.Trim(),
                OCNDescription = item.OCNDescription?.Trim(),
                Color_Int_Ext_VN = item.Color_Int_Ext_VN?.Trim(),
                Color_Int_Ext_EN = item.Color_Int_Ext_EN?.Trim(),
                QuotaCode = item.QuotaCode?.Trim(),
                UnitPriceInit = item.UnitPriceInit,
                UnitPrice = item.UnitPriceInit,
                RequestedQuantity = item.RequestedQuantity,
                QtyMonthCalculationN1 = item.QtyMonthCalculationN1,
                QtyRemain = item.RequestedQuantity,
                SORStatusDtl = OrdSalesOrderRootConst.Status.Pending,
                TotalAmount = item.UnitPriceInit * item.RequestedQuantity,
                Remark = item.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        return list;
    }
}
