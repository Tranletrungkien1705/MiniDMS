using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Car_InvoiceList — port 1:1 CarInvoiceListController.SearchHQ.</summary>
public class CarInvoiceListSearchFilter
{
    public string? InvoiceListCode { get; set; }
    public string? CarId { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? VIN { get; set; }
    public string? InvoiceNo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarInvoiceListCreateReq
{
    public string? InvoiceListCode { get; set; }
    public List<CarInvoiceListDetailInput> Details { get; set; } = [];
}

public class CarInvoiceListDetailInput
{
    public string CarId { get; set; } = "";
    public string? VIN { get; set; }
    public string InvoiceNo { get; set; } = "";
    public DateTime? InvoiceDate { get; set; }
    public string InvoiceDealerCode { get; set; } = "";
}

public interface ICarInvoiceListService
{
    Task<PagedResult<CarInvoiceList>> SearchAsync(CarInvoiceListSearchFilter filter);
    Task<CarInvoiceList?> GetByIdAsync(int id);
    Task<CarInvoiceList?> GetByCodeAsync(string invoiceListCode);
    Task<string> GetSeqAsync();
    Task<CarInvoiceList> CreateHQAsync(CarInvoiceListCreateReq req, string user);
    Task<byte[]> ExportExcelAsync(CarInvoiceListSearchFilter filter);
    byte[] ExportTemplateExcel();
}

public class CarInvoiceListService(AppDbContext db) : ICarInvoiceListService
{
    static CarInvoiceListService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarInvoiceList>> SearchAsync(CarInvoiceListSearchFilter f)
    {
        var q = db.CarInvoiceLists.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.InvoiceListCode))
        {
            var pat = $"%{f.InvoiceListCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceListCode, pat));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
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
        if (!string.IsNullOrWhiteSpace(f.InvoiceNo))
        {
            var pat = $"%{f.InvoiceNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.InvoiceNo, pat)));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarInvoiceList>(items, total, idx, size);
    }

    public Task<CarInvoiceList?> GetByIdAsync(int id)
        => db.CarInvoiceLists.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarInvoiceList?> GetByCodeAsync(string invoiceListCode)
    {
        var k = (invoiceListCode ?? "").Trim();
        return db.CarInvoiceLists.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.InvoiceListCode == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}IVL";
        var existing = await db.CarInvoiceLists.AsNoTracking()
            .Where(x => x.InvoiceListCode.StartsWith(prefix))
            .Select(x => x.InvoiceListCode).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<CarInvoiceList> CreateHQAsync(CarInvoiceListCreateReq req, string user)
    {
        var code = (req.InvoiceListCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_InvoiceListCodeNullOrEmpty", "Số tham chiếu (InvoiceListCode) không được trống.");
        if (await db.CarInvoiceLists.AnyAsync(x => x.InvoiceListCode == code))
            throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_InvoiceListCodeExist", $"Số tham chiếu '{code}' đã tồn tại.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_LstCarInvoiceListDetailNullOrEmpty", "Danh sách chi tiết hóa đơn không được trống.");

        var now = DateTime.UtcNow;
        var master = new CarInvoiceList
        {
            InvoiceListCode = code,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seenCarIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            var invoiceNo = (d.InvoiceNo ?? "").Trim();
            var dealerCode = (d.InvoiceDealerCode ?? "").Trim();

            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_CarIdNullOrEmpty", "Mã xe (CarId) không được trống.");
            if (string.IsNullOrWhiteSpace(invoiceNo))
                throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_InvoiceNoNullOrEmpty", $"Số hóa đơn cho xe '{carId}' không được trống.");
            if (!d.InvoiceDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_InvoiceDateNullOrEmpty", $"Ngày hóa đơn cho xe '{carId}' không được trống.");
            if (string.IsNullOrWhiteSpace(dealerCode))
                throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_InvoiceDealerCodeNullOrEmpty", $"Mã đại lý hóa đơn cho xe '{carId}' không được trống.");
            if (!seenCarIds.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Car_InvoiceList_Create_HQ_DuplicateCarId", $"Trùng mã xe '{carId}' trong bảng kê.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.CarId == carId && x.FlagActive == CarVinConst.Flag.Active)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe đang hoạt động '{carId}'.", 404);

            master.Details.Add(new CarInvoiceListDetail
            {
                CarId = carId,
                InvoiceListCode = code,
                VIN = string.IsNullOrWhiteSpace(d.VIN) ? car.VIN : d.VIN.Trim(),
                InvoiceNo = invoiceNo,
                InvoiceDate = d.InvoiceDate.Value.Date,
                InvoiceDealerCode = dealerCode,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.CarInvoiceLists.Add(master);
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<byte[]> ExportExcelAsync(CarInvoiceListSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws1 = pkg.Workbook.Worksheets.Add("Car_InvoiceList");
        ws1.Cells[1, 1].Value = "InvoiceListCode";
        ws1.Cells[1, 2].Value = "CreatedDate";
        var ws2 = pkg.Workbook.Worksheets.Add("Car_InvoiceListDetail");
        string[] h2 = ["InvoiceListCode", "CarId", "VIN", "InvoiceNo", "InvoiceDate", "InvoiceDealerCode"];
        for (int c = 0; c < h2.Length; c++) ws2.Cells[1, c + 1].Value = h2[c];
        int r1 = 2, r2 = 2;
        foreach (var m in res.Items)
        {
            ws1.Cells[r1, 1].Value = m.InvoiceListCode;
            ws1.Cells[r1, 2].Value = m.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            r1++;
            foreach (var d in m.Details)
            {
                ws2.Cells[r2, 1].Value = d.InvoiceListCode;
                ws2.Cells[r2, 2].Value = d.CarId;
                ws2.Cells[r2, 3].Value = d.VIN;
                ws2.Cells[r2, 4].Value = d.InvoiceNo;
                ws2.Cells[r2, 5].Value = d.InvoiceDate.ToString("yyyy-MM-dd");
                ws2.Cells[r2, 6].Value = d.InvoiceDealerCode;
                r2++;
            }
        }
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTemplateExcel()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_InvoiceListDetail");
        string[] cols = ["CarId", "InvoiceNo", "InvoiceDate", "InvoiceDealerCode"];
        for (int c = 0; c < cols.Length; c++) ws.Cells[1, c + 1].Value = cols[c];
        return pkg.GetAsByteArray();
    }
}
