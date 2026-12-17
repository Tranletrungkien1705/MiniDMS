using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Car_DocReqTCGList — port 1:1 CarDocReqTCGListController.SearchHQ/SearchDL.</summary>
public class CarDocReqTcgSearchFilter
{
    public string? DRTCGListCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? DRTCGListStatus { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? DRTCGDtlStatus { get; set; }
    public string? DealerCode { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarDocReqTcgCreateReq
{
    public string? DRTCGListCode { get; set; }
    public string? Remark { get; set; }
    public List<CarDocReqTcgDtlInput> Details { get; set; } = [];
}

public class CarDocReqTcgDtlInput
{
    public string VIN { get; set; } = "";
    public string CarId { get; set; } = "";
    public string DealerCode { get; set; } = "";
}

public class CarDocReqTcgDtlKey
{
    public string DRTCGListCode { get; set; } = "";
    public string VIN { get; set; } = "";
}

public interface ICarDocReqTcgListService
{
    Task<PagedResult<CarDocReqTcgList>> SearchAsync(CarDocReqTcgSearchFilter filter);
    Task<CarDocReqTcgList?> GetByIdAsync(int id);
    Task<CarDocReqTcgList?> GetByCodeAsync(string drTcgListCode);
    Task<string> GetSeqAsync();
    Task<CarDocReqTcgList> CreateAsync(CarDocReqTcgCreateReq req, string user);
    Task<CarDocReqTcgDtl> Approve2DtlHQAsync(string drTcgListCode, string vin, string user);
    Task DeleteDtlDLAsync(List<CarDocReqTcgDtlKey> items, string user);
    Task<byte[]> ExportExcelAsync(CarDocReqTcgSearchFilter filter);
}

public class CarDocReqTcgListService(AppDbContext db) : ICarDocReqTcgListService
{
    static CarDocReqTcgListService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarDocReqTcgList>> SearchAsync(CarDocReqTcgSearchFilter f)
    {
        var q = db.CarDocReqTcgLists.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DRTCGListCode))
        {
            var pat = $"%{f.DRTCGListCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DRTCGListCode, pat));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DRTCGListStatus))
        {
            var statuses = f.DRTCGListStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.DRTCGListStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DRTCGDtlStatus))
        {
            var k = f.DRTCGDtlStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.DRTCGDtlStatus == k));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.DealerCode == k));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarDocReqTcgList>(items, total, idx, size);
    }

    public Task<CarDocReqTcgList?> GetByIdAsync(int id)
        => db.CarDocReqTcgLists.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarDocReqTcgList?> GetByCodeAsync(string drTcgListCode)
    {
        var k = (drTcgListCode ?? "").Trim();
        return db.CarDocReqTcgLists.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.DRTCGListCode == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DRT";
        var existing = await db.CarDocReqTcgLists.AsNoTracking()
            .Where(x => x.DRTCGListCode.StartsWith(prefix))
            .Select(x => x.DRTCGListCode).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<CarDocReqTcgList> CreateAsync(CarDocReqTcgCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.DRTCGListCode) ? await GetSeqAsync() : req.DRTCGListCode.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_Create_InvalidDRTCGListCode", "Mã đề nghị giấy tờ TCG (DRTCGListCode) không hợp lệ.");
        if (await db.CarDocReqTcgLists.AnyAsync(x => x.DRTCGListCode == code))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_CheckDB_DocReqExist", $"Số đề nghị '{code}' đã tồn tại.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_Create_TableDetailBeBlank", "Danh sách xe chi tiết không được trống.");

        var now = DateTime.UtcNow;
        var master = new CarDocReqTcgList
        {
            DRTCGListCode = code,
            CreatedDate = now,
            CreatedBy = user,
            DRTCGListStatus = CarDocReqTcgConst.Status.Pending,
            TypeCRR = CarDocReqTcgConst.TypeCrrDealerTcg,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seenVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in req.Details)
        {
            var vin = (item.VIN ?? "").Trim();
            var carId = (item.CarId ?? "").Trim();
            var dealerCode = (item.DealerCode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin) || !seenVins.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_Create_DuplicateKeyDetail", $"VIN '{vin}' trống hoặc bị trùng trong đề nghị.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == vin && x.CarId == carId && (dealerCode == "" || x.DealerCode == dealerCode))
                ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_Create_CarIdNotFound", $"Không tìm thấy xe CarId='{carId}', VIN='{vin}'.", 404);

            // Kiểm tra xe đã thuộc ĐNGT TCG khác đang hiệu lực (P/A/A1/A2/F)
            var dup = await db.CarDocReqTcgDtls.AsNoTracking()
                .AnyAsync(d => d.VIN == vin && d.DRTCGListCode != code && (d.DRTCGDtlStatus == "P" || d.DRTCGDtlStatus == "A" || d.DRTCGDtlStatus == "A1" || d.DRTCGDtlStatus == "A2" || d.DRTCGDtlStatus == "F"));
            if (dup)
                throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_Create_CarIdBelongToAnotherDocReq", $"VIN '{vin}' đã thuộc một đề nghị giấy tờ TCG khác đang xử lý.");

            master.Details.Add(new CarDocReqTcgDtl
            {
                DRTCGListCode = code,
                VIN = vin,
                CarId = car.CarId,
                DealerCode = string.IsNullOrWhiteSpace(dealerCode) ? car.DealerCode : dealerCode,
                DRTCGDtlStatus = CarDocReqTcgConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.CarDocReqTcgLists.Add(master);
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarDocReqTcgDtl> Approve2DtlHQAsync(string drTcgListCode, string vin, string user)
    {
        var code = (drTcgListCode ?? "").Trim();
        var v = (vin ?? "").Trim();
        var master = await db.CarDocReqTcgLists.Include(x => x.Details).FirstOrDefaultAsync(x => x.DRTCGListCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        var dtl = master.Details.FirstOrDefault(x => x.VIN == v)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGDtl_CheckVIN_DocReqDtlNotFound", $"Không tìm thấy chi tiết VIN '{v}' trong '{code}'.", 404);

        if (dtl.DRTCGDtlStatus != CarDocReqTcgConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGDtl_CheckVIN_DRDtlStatusNotMatched", $"Chi tiết VIN '{v}' phải ở trạng thái P mới được duyệt C2.");

        var now = DateTime.UtcNow;
        dtl.DRTCGDtlStatus = CarDocReqTcgConst.Status.Approved2;
        dtl.ApprovedDate2 = now;
        dtl.ApprovedBy2 = user;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        // Cập nhật trạng thái master nếu tất cả chi tiết đã A2
        if (master.Details.All(d => d.DRTCGDtlStatus == CarDocReqTcgConst.Status.Approved2))
        {
            master.DRTCGListStatus = CarDocReqTcgConst.Status.Approved2;
            master.ApprovedDate2 = now;
            master.ApprovedBy2 = user;
        }
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        await db.SaveChangesAsync();
        return dtl;
    }

    public async Task DeleteDtlDLAsync(List<CarDocReqTcgDtlKey> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGDtl_Delete_TableDetailBeBlank", "Danh sách chi tiết cần xóa không được trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var touchedMasters = new HashSet<CarDocReqTcgList>();
        foreach (var item in items)
        {
            var code = (item.DRTCGListCode ?? "").Trim();
            var vin = (item.VIN ?? "").Trim();
            if (!seen.Add($"{code}|{vin}"))
                throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGDtl_Delete_DuplicateKeyDetail", $"Trùng khóa chi tiết '{code} / {vin}'.");

            var master = await db.CarDocReqTcgLists.Include(x => x.Details).FirstOrDefaultAsync(x => x.DRTCGListCode == code)
                ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

            if (master.DRTCGListStatus != CarDocReqTcgConst.Status.Pending)
                throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGList_CheckDB_DRDtlStatusNotMatched", $"Đề nghị '{code}' phải ở trạng thái P mới được xóa chi tiết.");

            var dtl = master.Details.FirstOrDefault(x => x.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGDtlNotFound", $"Không tìm thấy chi tiết VIN '{vin}' trong '{code}'.", 404);

            if (dtl.DRTCGDtlStatus != CarDocReqTcgConst.Status.Pending)
                throw new CarDomainException("ErridNDMSSales.Car_DocReqTCGDtl_CheckVIN_DRDtlStatusNotMatched", $"Chi tiết VIN '{vin}' phải ở trạng thái P mới được xóa.");

            master.Details.Remove(dtl);
            db.CarDocReqTcgDtls.Remove(dtl);
            master.LogLUDateTime = DateTime.UtcNow;
            master.LogLUBy = user;
            touchedMasters.Add(master);
        }
        foreach (var m in touchedMasters)
        {
            if (m.Details.Count == 0)
            {
                db.CarDocReqTcgLists.Remove(m);
            }
            else if (m.Details.All(d => d.DRTCGDtlStatus == CarDocReqTcgConst.Status.Approved2))
            {
                m.DRTCGListStatus = CarDocReqTcgConst.Status.Approved2;
                m.ApprovedDate2 = DateTime.UtcNow;
                m.ApprovedBy2 = user;
            }
        }
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CarDocReqTcgSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws1 = pkg.Workbook.Worksheets.Add("Car_DocReqTCGList");
        string[] h1 = ["DRListCode", "CreatedDate", "CreatedBy", "ApprovedDate2", "ApprovedBy2", "DRListStatus", "Remark"];
        for (int c = 0; c < h1.Length; c++) ws1.Cells[1, c + 1].Value = h1[c];
        int r1 = 2;
        var ws2 = pkg.Workbook.Worksheets.Add("Car_DocReqTCGDtl");
        string[] h2 = ["DRTCGListCode", "CarId", "VIN", "DealerCode", "DRTCGDtlStatus", "ApprovedDate2", "ApprovedBy2"];
        for (int c = 0; c < h2.Length; c++) ws2.Cells[1, c + 1].Value = h2[c];
        int r2 = 2;

        foreach (var m in res.Items)
        {
            ws1.Cells[r1, 1].Value = m.DRTCGListCode;
            ws1.Cells[r1, 2].Value = m.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws1.Cells[r1, 3].Value = m.CreatedBy;
            ws1.Cells[r1, 4].Value = m.ApprovedDate2?.ToString("yyyy-MM-dd HH:mm");
            ws1.Cells[r1, 5].Value = m.ApprovedBy2;
            ws1.Cells[r1, 6].Value = m.DRTCGListStatus;
            ws1.Cells[r1, 7].Value = m.Remark;
            r1++;
            foreach (var d in m.Details)
            {
                ws2.Cells[r2, 1].Value = d.DRTCGListCode;
                ws2.Cells[r2, 2].Value = d.CarId;
                ws2.Cells[r2, 3].Value = d.VIN;
                ws2.Cells[r2, 4].Value = d.DealerCode;
                ws2.Cells[r2, 5].Value = d.DRTCGDtlStatus;
                ws2.Cells[r2, 6].Value = d.ApprovedDate2?.ToString("yyyy-MM-dd HH:mm");
                ws2.Cells[r2, 7].Value = d.ApprovedBy2;
                r2++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
