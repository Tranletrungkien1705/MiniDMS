using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm SPL_SPSupportRetail — port 1:1 SPLSPSupportRetailController.SearchHQ.</summary>
public class SplSPSupportRetailSearchFilter
{
    public string? VIN { get; set; } // exact == hoặc comma-separated
    public string? SPSRCode { get; set; } // exact == hoặc comma-separated
    public string? DealerCode { get; set; } // exact == hoặc comma-separated
    public string? SPNo { get; set; } // exact ==
    public DateTime? DateSupport { get; set; } // tháng hỗ trợ
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class SplSPSupportRetailCreateItem
{
    public string SPSRCode { get; set; } = "";
    public string VIN { get; set; } = "";
    public string? DealerCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public decimal AmountSupport { get; set; }
    public decimal AmountHTCAppr { get; set; }
    public DateTime? DateSupport { get; set; }
    public DateTime? HTCDatePayment { get; set; }
    public string? PRDiscountNo { get; set; }
    public string? SPNo { get; set; }
    public string? Remark { get; set; }
}

public class SplSPSupportRetailUpdateItem
{
    public string SPSRCode { get; set; } = "";
    public string VIN { get; set; } = "";
    public string Status { get; set; } = "E"; // E=Edit, D=Delete
    public decimal? AmountSupport { get; set; }
    public decimal? AmountHTCAppr { get; set; }
    public DateTime? DateSupport { get; set; }
    public DateTime? HTCDatePayment { get; set; }
    public string? PRDiscountNo { get; set; }
    public string? Remark { get; set; }
}

public interface ISplSPSupportRetailService
{
    Task<PagedResult<SplSPSupportRetail>> SearchHQAsync(SplSPSupportRetailSearchFilter filter);
    Task<SplSPSupportRetail?> GetByIdAsync(int id);
    Task<SplSPSupportRetail?> GetByKeyAsync(string spsrCode, string vin);
    Task<List<SplSPSupportRetail>> CreateHQAsync(List<SplSPSupportRetailCreateItem> items, string user);
    Task<List<SplSPSupportRetail>> UpdateMultiHQAsync(List<SplSPSupportRetailUpdateItem> items, string user);
    Task DeleteMultiHQAsync(List<(string SPSRCode, string VIN)> keys, string user);
    Task<byte[]> ExportExcelAsync(SplSPSupportRetailSearchFilter filter);
}

public class SplSPSupportRetailService(AppDbContext db) : ISplSPSupportRetailService
{
    static SplSPSupportRetailService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<SplSPSupportRetail>> SearchHQAsync(SplSPSupportRetailSearchFilter f)
    {
        var q = db.SplSPSupportRetails.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var list = f.VIN.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(v => v.ToUpperInvariant()).ToArray();
            if (list.Length == 1) q = q.Where(x => x.VIN == list[0]);
            else if (list.Length > 1) q = q.Where(x => list.Contains(x.VIN));
        }
        if (!string.IsNullOrWhiteSpace(f.SPSRCode))
        {
            var list = f.SPSRCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (list.Length == 1) q = q.Where(x => x.SPSRCode == list[0]);
            else if (list.Length > 1) q = q.Where(x => list.Contains(x.SPSRCode));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var list = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (list.Length == 1) q = q.Where(x => x.DealerCode == list[0]);
            else if (list.Length > 1) q = q.Where(x => list.Contains(x.DealerCode));
        }
        if (!string.IsNullOrWhiteSpace(f.SPNo))
        {
            var spNo = f.SPNo.Trim();
            q = q.Where(x => x.SPNo == spNo);
        }
        if (f.DateSupport.HasValue)
        {
            var mStart = new DateTime(f.DateSupport.Value.Year, f.DateSupport.Value.Month, 1);
            var mEnd = mStart.AddMonths(1);
            q = q.Where(x => x.DateSupport >= mStart && x.DateSupport < mEnd);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate < f.CreatedDateTo.Value.Date.AddDays(1));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<SplSPSupportRetail>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<SplSPSupportRetail?> GetByIdAsync(int id)
        => await db.SplSPSupportRetails.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<SplSPSupportRetail?> GetByKeyAsync(string spsrCode, string vin)
    {
        var c = spsrCode.Trim();
        var v = vin.Trim().ToUpperInvariant();
        return await db.SplSPSupportRetails.AsNoTracking().FirstOrDefaultAsync(x => x.SPSRCode == c && x.VIN == v);
    }

    public async Task<List<SplSPSupportRetail>> CreateHQAsync(List<SplSPSupportRetailCreateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Create_TableDetailBeBlank", "Danh sách hỗ trợ bán lẻ không được rỗng.");

        var now = DateTime.UtcNow;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var toAdd = new List<SplSPSupportRetail>();

        foreach (var item in items)
        {
            var spsrCode = (item.SPSRCode ?? "").Trim();
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(spsrCode))
                throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidSPSRCode", "Số chính sách (SPSRCode) không được rỗng.");
            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Create_InvalidVIN", "VIN không được rỗng.");
            if (!seen.Add($"{vin}|{spsrCode}"))
                throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_DuplicateKeyDetail", $"Trùng cặp VIN '{vin}' - Chính sách '{spsrCode}'.", 409);
            if (item.AmountSupport < 0)
                throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidAmountSupport", $"Số tiền hỗ trợ cho VIN '{vin}' không được âm.");

            if (await db.SplSPSupportRetails.AsNoTracking().AnyAsync(x => x.SPSRCode == spsrCode && x.VIN == vin))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_SPL_SPSupportRetailFound", $"Hỗ trợ bán lẻ cho VIN '{vin}' và chính sách '{spsrCode}' đã tồn tại.", 409);

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.VIN == vin);
            var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
            if (car == null && carVin == null)
                throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidCar_Vin", $"Không tìm thấy xe với VIN '{vin}'.", 404);

            var policy = await db.SplSalesPolicyMsts.AsNoTracking().FirstOrDefaultAsync(p => p.SPSRCode == spsrCode);
            if (policy == null)
                throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidSPSRCode", $"Chính sách '{spsrCode}' không tồn tại.", 404);

            var dealerCode = !string.IsNullOrWhiteSpace(item.DealerCode) ? item.DealerCode.Trim() : (car?.DealerCode ?? "DL01");
            var specCode = !string.IsNullOrWhiteSpace(item.SpecCode) ? item.SpecCode.Trim() : (carVin?.SpecCode ?? car?.SpecCode);
            var modelCode = !string.IsNullOrWhiteSpace(item.ModelCode) ? item.ModelCode.Trim() : (carVin?.ModelCode ?? car?.ModelCode);

            // Guard 1: CarDeliveryOrderDetail — nếu xe có lệnh xuất chưa hủy thì phải có DeliveryEndDate != null
            var carId = car?.CarId;
            var hasAnyDlvOrder = await db.CarDeliveryOrderDetails.AsNoTracking().AnyAsync(d =>
                (d.DeliveryVIN == vin || (carId != null && d.CarId == carId)) && d.ConfirmStatus != "R" && d.ConfirmStatus != "C");
            if (hasAnyDlvOrder)
            {
                var delivered = await db.CarDeliveryOrderDetails.AsNoTracking().AnyAsync(d =>
                    (d.DeliveryVIN == vin || (carId != null && d.CarId == carId)) && d.DeliveryEndDate != null && d.ConfirmStatus != "R" && d.ConfirmStatus != "C");
                if (!delivered)
                    throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_Car_DeliveryOrderDetailNotFound",
                        $"Xe VIN '{vin}' chưa có ngày nhận xe thực tế (DeliveryEndDate) trên lệnh xuất xe.", 409);
            }

            // Guard 2: SplSalesPolicyMstDetails / DetailDealers — nếu chính sách có cấu hình detail thì (Model, Spec[, Dealer]) phải khớp
            var hasPolicyDtl = await db.SplSalesPolicyMstDetails.AsNoTracking().AnyAsync(d => d.SPSRCode == spsrCode)
                || await db.SplSalesPolicyMstDetailDealers.AsNoTracking().AnyAsync(d => d.SPSRCode == spsrCode);
            if (hasPolicyDtl)
            {
                var matchSpec = await db.SplSalesPolicyMstDetails.AsNoTracking().AnyAsync(d =>
                    d.SPSRCode == spsrCode && d.SpecCode == specCode && d.ModelCode == modelCode);
                var matchDealer = await db.SplSalesPolicyMstDetailDealers.AsNoTracking().AnyAsync(d =>
                    d.SPSRCode == spsrCode && d.SpecCode == specCode && d.ModelCode == modelCode && d.DealerCode == dealerCode);
                if (!matchSpec && !matchDealer)
                    throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidSPSRCode",
                        $"Xe VIN '{vin}' ({modelCode}/{specCode}/{dealerCode}) không thuộc phạm vi chính sách '{spsrCode}'.", 409);
            }

            // Guard 3: PrdPaymentReqDiscountDetails — nếu đã gắn PRDiscountNo hoặc có đề nghị CK thì phải ở trạng thái A2
            if (!string.IsNullOrWhiteSpace(item.PRDiscountNo))
            {
                var prNo = item.PRDiscountNo.Trim();
                var prOk = await db.PrdPaymentReqDiscountDetails.AsNoTracking()
                    .Include(d => d.Request)
                    .AnyAsync(d => d.PRDiscountNo == prNo && d.VIN == vin && d.Request != null && d.Request.PRDiscountStatus == PrdDiscountConst.Status.Approve2);
                if (!prOk)
                    throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Create_InvalidVIN",
                        $"Đề nghị CK '{prNo}' cho VIN '{vin}' không tồn tại hoặc chưa duyệt A2.", 409);
            }

            toAdd.Add(new SplSPSupportRetail
            {
                DealerCode = dealerCode,
                SPSRCode = spsrCode,
                VIN = vin,
                SpecCode = specCode,
                ModelCode = modelCode,
                AmountSupport = Math.Round(item.AmountSupport, 0),
                AmountHTCAppr = Math.Round(item.AmountHTCAppr, 0),
                DateSupport = item.DateSupport,
                HTCDatePayment = item.HTCDatePayment,
                PRDiscountNo = item.PRDiscountNo?.Trim(),
                SPNo = !string.IsNullOrWhiteSpace(item.SPNo) ? item.SPNo.Trim() : policy.SPNo,
                Remark = item.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.SplSPSupportRetails.AddRange(toAdd);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return toAdd;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<List<SplSPSupportRetail>> UpdateMultiHQAsync(List<SplSPSupportRetailUpdateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Update_TableDetailBeBlank", "Danh sách cập nhật hỗ trợ bán lẻ không được rỗng.");

        var now = DateTime.UtcNow;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var updated = new List<SplSPSupportRetail>();
            foreach (var item in items)
            {
                var spsrCode = (item.SPSRCode ?? "").Trim();
                var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
                if (!seen.Add($"{vin}|{spsrCode}"))
                    throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Update_DuplicateKeyDetail", $"Trùng cặp VIN '{vin}' - Chính sách '{spsrCode}'.", 409);

                var entity = await db.SplSPSupportRetails.FirstOrDefaultAsync(x => x.SPSRCode == spsrCode && x.VIN == vin);
                if (entity == null)
                    throw new CarDomainException("ErridNDMSSales.CommonAppData_SPL_SPSupportRetailNotFound", $"Không tìm thấy hỗ trợ bán lẻ cho VIN '{vin}', chính sách '{spsrCode}'.", 404);

                if (string.Equals(item.Status, "D", StringComparison.OrdinalIgnoreCase))
                {
                    db.SplSPSupportRetails.Remove(entity);
                    continue;
                }

                if (item.AmountSupport.HasValue)
                {
                    if (item.AmountSupport.Value < 0)
                        throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Update_InvalidAmountSupport", $"Số tiền hỗ trợ cho VIN '{vin}' không được âm.");
                    entity.AmountSupport = Math.Round(item.AmountSupport.Value, 0);
                }
                if (item.AmountHTCAppr.HasValue)
                    entity.AmountHTCAppr = Math.Round(item.AmountHTCAppr.Value, 0);
                if (item.DateSupport.HasValue)
                    entity.DateSupport = item.DateSupport.Value;
                if (item.HTCDatePayment.HasValue)
                    entity.HTCDatePayment = item.HTCDatePayment.Value;
                if (item.PRDiscountNo != null)
                {
                    var prNo = item.PRDiscountNo.Trim();
                    if (!string.IsNullOrWhiteSpace(prNo))
                    {
                        var prOk = await db.PrdPaymentReqDiscountDetails.AsNoTracking()
                            .Include(d => d.Request)
                            .AnyAsync(d => d.PRDiscountNo == prNo && d.VIN == vin && d.Request != null && d.Request.PRDiscountStatus == PrdDiscountConst.Status.Approve2);
                        if (!prOk)
                            throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Create_InvalidVIN",
                                $"Đề nghị CK '{prNo}' cho VIN '{vin}' không tồn tại hoặc chưa duyệt A2.", 409);
                    }
                    entity.PRDiscountNo = prNo;
                }
                var carVinUpd = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
                var carUpd = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.VIN == vin);
                if (carVinUpd == null && carUpd == null)
                    throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidCar_Vin", $"Không tìm thấy xe với VIN '{vin}'.", 404);
                var hasPolicyDtlUpd = await db.SplSalesPolicyMstDetails.AsNoTracking().AnyAsync(d => d.SPSRCode == spsrCode)
                    || await db.SplSalesPolicyMstDetailDealers.AsNoTracking().AnyAsync(d => d.SPSRCode == spsrCode);
                if (hasPolicyDtlUpd)
                {
                    var matchSpec = await db.SplSalesPolicyMstDetails.AsNoTracking().AnyAsync(d =>
                        d.SPSRCode == spsrCode && d.SpecCode == entity.SpecCode && d.ModelCode == entity.ModelCode);
                    var matchDealer = await db.SplSalesPolicyMstDetailDealers.AsNoTracking().AnyAsync(d =>
                        d.SPSRCode == spsrCode && d.SpecCode == entity.SpecCode && d.ModelCode == entity.ModelCode && d.DealerCode == entity.DealerCode);
                    if (!matchSpec && !matchDealer)
                        throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetailCreate_InvalidSPSRCode",
                            $"Xe VIN '{vin}' không thuộc phạm vi chính sách '{spsrCode}'.", 409);
                }
                if (item.Remark != null)
                    entity.Remark = item.Remark.Trim();

                entity.LogLUDateTime = now;
                entity.LogLUBy = user;
                updated.Add(entity);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return updated;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteMultiHQAsync(List<(string SPSRCode, string VIN)> keys, string user)
    {
        if (keys == null || keys.Count == 0)
            throw new CarDomainException("ErridNDMSSales.SPL_SPSupportRetail_Update_TableDetailBeBlank", "Danh sách xóa hỗ trợ bán lẻ không được rỗng.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            foreach (var (spsrCode, vin) in keys)
            {
                var c = spsrCode.Trim();
                var v = vin.Trim().ToUpperInvariant();
                var entity = await db.SplSPSupportRetails.FirstOrDefaultAsync(x => x.SPSRCode == c && x.VIN == v);
                if (entity == null)
                    throw new CarDomainException("ErridNDMSSales.CommonAppData_SPL_SPSupportRetailNotFound", $"Không tìm thấy hỗ trợ bán lẻ '{c}' - '{v}'.", 404);
                db.SplSPSupportRetails.Remove(entity);
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(SplSPSupportRetailSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchHQAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("SPL_SPSupportRetail");
        string[] headers = ["DealerCode", "SPSRCode", "SPNo", "VIN", "AmountSupport", "AmountHTCAppr", "DateSupport", "HTCDatePayment", "PRDiscountNo", "Remark"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.DealerCode;
            ws.Cells[r + 2, 2].Value = x.SPSRCode;
            ws.Cells[r + 2, 3].Value = x.SPNo ?? "";
            ws.Cells[r + 2, 4].Value = x.VIN;
            ws.Cells[r + 2, 5].Value = x.AmountSupport;
            ws.Cells[r + 2, 6].Value = x.AmountHTCAppr;
            ws.Cells[r + 2, 7].Value = x.DateSupport?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r + 2, 8].Value = x.HTCDatePayment?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r + 2, 9].Value = x.PRDiscountNo ?? "";
            ws.Cells[r + 2, 10].Value = x.Remark ?? "";
        }
        return pkg.GetAsByteArray();
    }
}
