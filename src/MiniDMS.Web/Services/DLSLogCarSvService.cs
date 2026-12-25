using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DLS_LogCarSv — port 1:1 DLSLogCarSvController.</summary>
public class DLSLogCarSvSearchFilter
{
    public string? KeyWord { get; set; } // LIKE VIN / DealNo / FuncCode / ErrCode
    public string? VIN { get; set; } // ==
    public string? CarId { get; set; } // ==
    public string? DealerCode { get; set; } // ==
    public string? DealNo { get; set; } // ==
    public DateTime? CreatedDateTimeFrom { get; set; }
    public DateTime? CreatedDateTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DLSLogCarSvCreateReq
{
    public string DealerCode { get; set; } = "";
    public string DealNo { get; set; } = "";
    public string CarId { get; set; } = "";
    public string VIN { get; set; } = "";
    public string? FuncCode { get; set; }
    public string? ErrCode { get; set; }
}

public interface IDLSLogCarSvService
{
    Task<PagedResult<DLSLogCarSv>> SearchAsync(DLSLogCarSvSearchFilter filter);
    Task<DLSLogCarSv?> GetByIdAsync(int id);
    Task<DLSLogCarSv?> GetByVinAsync(string vin);
    Task<DLSLogCarSv> CreateAsync(DLSLogCarSvCreateReq req, string user);
    Task<byte[]> ExportExcelAsync(DLSLogCarSvSearchFilter filter);
}

public class DLSLogCarSvService(AppDbContext db) : IDLSLogCarSvService
{
    static DLSLogCarSvService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<DLSLogCarSv>> SearchAsync(DLSLogCarSvSearchFilter f)
    {
        var q = db.DLSLogCarSvs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.VIN, pat, "\\")
                || EF.Functions.Like(x.DealNo, pat, "\\")
                || (x.FuncCode != null && EF.Functions.Like(x.FuncCode, pat, "\\"))
                || (x.ErrCode != null && EF.Functions.Like(x.ErrCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vin = f.VIN.Trim();
            q = q.Where(x => x.VIN == vin);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var cid = f.CarId.Trim();
            q = q.Where(x => x.CarId == cid);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.DealNo))
        {
            var dn = f.DealNo.Trim();
            q = q.Where(x => x.DealNo == dn);
        }
        if (f.CreatedDateTimeFrom.HasValue)
        {
            var from = f.CreatedDateTimeFrom.Value.Date;
            q = q.Where(x => x.CreatedDateTime >= from);
        }
        if (f.CreatedDateTimeTo.HasValue)
        {
            var to = f.CreatedDateTimeTo.Value.Date.AddDays(1);
            q = q.Where(x => x.CreatedDateTime < to);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreatedDateTime).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<DLSLogCarSv>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<DLSLogCarSv?> GetByIdAsync(int id)
        => await db.DLSLogCarSvs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<DLSLogCarSv?> GetByVinAsync(string vin)
    {
        var v = vin.Trim();
        return await db.DLSLogCarSvs.AsNoTracking()
            .Where(x => x.VIN == v)
            .OrderByDescending(x => x.CreatedDateTime)
            .FirstOrDefaultAsync();
    }

    public async Task<DLSLogCarSv> CreateAsync(DLSLogCarSvCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        var dealNo = (req.DealNo ?? "").Trim();
        var carId = (req.CarId ?? "").Trim();
        var vin = (req.VIN ?? "").Trim();

        if (dealNo.Length < 3)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Create_InvalidDealNo", "Số giao dịch bán lẻ (DealNo) không hợp lệ.");
        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.DLS_LogCarSv_Create_InvalidVIN", "Số khung VIN không được rỗng.");
        if (string.IsNullOrWhiteSpace(carId))
            throw new CarDomainException("ErridNDMSSales.DLS_LogCarSv_Create_InvalidCarId", "Mã xe (CarId) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DLS_LogCarSv_Get", "Mã đại lý (DealerCode) không được rỗng.");

        var now = DateTime.UtcNow;
        var nextAutoId = (await db.DLSLogCarSvs.IgnoreQueryFilters().AsNoTracking().Select(x => (long?)x.AutoID).MaxAsync() ?? 0) + 1;

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new DLSLogCarSv
            {
                AutoID = nextAutoId,
                DealerCode = dealerCode,
                DealNo = dealNo,
                CarId = carId,
                VIN = vin,
                FuncCode = req.FuncCode?.Trim(),
                ErrCode = req.ErrCode?.Trim(),
                CreatedDateTime = now,
                CreatedBy = user
            };
            db.DLSLogCarSvs.Add(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return entity;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(DLSLogCarSvSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DLS_LogCarSv");
        string[] headers = ["STT", "AutoID", "DealerCode", "DealNo", "CarId", "VIN", "FuncCode", "ErrCode", "CreatedDateTime", "CreatedBy"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in data.Items)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.AutoID;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.DealNo;
            ws.Cells[r, 5].Value = x.CarId;
            ws.Cells[r, 6].Value = x.VIN;
            ws.Cells[r, 7].Value = x.FuncCode;
            ws.Cells[r, 8].Value = x.ErrCode;
            ws.Cells[r, 9].Value = x.CreatedDateTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 10].Value = x.CreatedBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
