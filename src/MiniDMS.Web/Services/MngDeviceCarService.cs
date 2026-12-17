using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Mng_Device_Car — port 1:1 MngDeviceCarController.SearchHQ.</summary>
public class MngDeviceCarSearchFilter
{
    public string? VIN { get; set; } // exact ==
    public string? InputInvoiceNo { get; set; } // exact ==
    public string? DeviceTypeCode { get; set; } // exact ==
    public DateTime? InputInvoiceDateFrom { get; set; }
    public DateTime? InputInvoiceDateTo { get; set; }
    public DateTime? StoreDateFrom { get; set; }
    public DateTime? StoreDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MngDeviceCarCreateReq
{
    public string VIN { get; set; } = "";
    public string DeviceTypeCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorName { get; set; }
    public string? InputInvoiceNo { get; set; }
    public DateTime? InputInvoiceDate { get; set; }
}

public class MngDeviceCarUpdateItem
{
    public string VIN { get; set; } = "";
    public string DeviceTypeCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? InputInvoiceNo { get; set; }
    public DateTime? InputInvoiceDate { get; set; }
}

public interface IMngDeviceCarService
{
    Task<PagedResult<MngDeviceCar>> SearchHQAsync(MngDeviceCarSearchFilter filter);
    Task<MngDeviceCar?> GetByIdAsync(int id);
    Task<MngDeviceCar?> GetByKeyAsync(string vin, string deviceTypeCode, string specCode);
    Task<MngDeviceCar> CreateHQAsync(MngDeviceCarCreateReq req, string user);
    Task<List<MngDeviceCar>> UpdateMultiHQAsync(List<MngDeviceCarUpdateItem> items, string user);
    Task<byte[]> ExportExcelAsync(MngDeviceCarSearchFilter filter);
}

public class MngDeviceCarService(AppDbContext db) : IMngDeviceCarService
{
    static MngDeviceCarService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<MngDeviceCar>> SearchHQAsync(MngDeviceCarSearchFilter f)
    {
        if (f.InputInvoiceDateFrom.HasValue && f.InputInvoiceDateTo.HasValue && f.InputInvoiceDateFrom > f.InputInvoiceDateTo)
            throw new CarDomainException("ErrHTC.MngDeviceCar_SearchHQ_InvalidStoreDateCondition", "Ngày hóa đơn từ phải nhỏ hơn hoặc bằng ngày đến.");
        if (f.StoreDateFrom.HasValue && f.StoreDateTo.HasValue && f.StoreDateFrom > f.StoreDateTo)
            throw new CarDomainException("ErrHTC.MngDeviceCar_SearchHQ_InvalidStoreDateCondition", "Ngày nhập kho từ phải nhỏ hơn hoặc bằng ngày đến.");

        var q = db.MngDeviceCars.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vin = f.VIN.Trim().ToUpperInvariant();
            q = q.Where(x => x.VIN == vin);
        }
        if (!string.IsNullOrWhiteSpace(f.InputInvoiceNo))
        {
            var invNo = f.InputInvoiceNo.Trim();
            q = q.Where(x => x.InputInvoiceNo == invNo);
        }
        if (!string.IsNullOrWhiteSpace(f.DeviceTypeCode))
        {
            var dt = f.DeviceTypeCode.Trim();
            q = q.Where(x => x.DeviceTypeCode == dt);
        }
        if (f.InputInvoiceDateFrom.HasValue)
            q = q.Where(x => x.InputInvoiceDate != null && x.InputInvoiceDate >= f.InputInvoiceDateFrom.Value.Date);
        if (f.InputInvoiceDateTo.HasValue)
            q = q.Where(x => x.InputInvoiceDate != null && x.InputInvoiceDate < f.InputInvoiceDateTo.Value.Date.AddDays(1));
        if (f.StoreDateFrom.HasValue)
        {
            var sf = f.StoreDateFrom.Value.Date;
            q = q.Where(x => db.CarVins.Any(v => v.VIN == x.VIN && v.StoreDate != null && v.StoreDate >= sf));
        }
        if (f.StoreDateTo.HasValue)
        {
            var st = f.StoreDateTo.Value.Date.AddDays(1);
            q = q.Where(x => db.CarVins.Any(v => v.VIN == x.VIN && v.StoreDate != null && v.StoreDate < st));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MngDeviceCar>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MngDeviceCar?> GetByIdAsync(int id)
        => await db.MngDeviceCars.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MngDeviceCar?> GetByKeyAsync(string vin, string deviceTypeCode, string specCode)
    {
        var v = vin.Trim().ToUpperInvariant();
        var d = deviceTypeCode.Trim();
        var s = specCode.Trim();
        return await db.MngDeviceCars.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == v && x.DeviceTypeCode == d && x.SpecCode == s);
    }

    public async Task<MngDeviceCar> CreateHQAsync(MngDeviceCarCreateReq req, string user)
    {
        var vin = (req.VIN ?? "").Trim().ToUpperInvariant();
        var deviceType = (req.DeviceTypeCode ?? "").Trim();
        var specCode = (req.SpecCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErrHTC.MngDeviceCar_ImportHQ_InvalidVINNullOrEmpty", "Số VIN không được rỗng.");
        if (string.IsNullOrWhiteSpace(deviceType))
            throw new CarDomainException("ErrHTC.MngDeviceCar_ImportHQ_InvalidDeviceTypeCodeNullOrEmpty", "Mã loại thiết bị không được rỗng.");
        if (string.IsNullOrWhiteSpace(specCode))
            throw new CarDomainException("ErrHTC.Mng_Device_Car_CheckDB_Mng_Device_CarNotFound", "Mã đặc tả xe (SpecCode) không được rỗng.");

        if (await db.MngDeviceCars.AsNoTracking().AnyAsync(x => x.VIN == vin && x.DeviceTypeCode == deviceType && x.SpecCode == specCode))
            throw new CarDomainException("ErrHTC.Mng_Device_Car_CheckDB_Mng_Device_CarExist", $"Thiết bị '{deviceType}' cho VIN '{vin}' đã tồn tại.", 409);

        var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
        var now = DateTime.UtcNow;

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new MngDeviceCar
            {
                VIN = vin,
                DeviceTypeCode = deviceType,
                SpecCode = specCode,
                ModelCode = req.ModelCode?.Trim() ?? carVin?.ModelCode,
                SpecDescription = req.SpecDescription?.Trim(),
                ColorCode = req.ColorCode?.Trim() ?? carVin?.ColorCode,
                ColorName = req.ColorName?.Trim(),
                InputInvoiceNo = string.IsNullOrWhiteSpace(req.InputInvoiceNo) ? null : req.InputInvoiceNo.Trim(),
                InputInvoiceDate = req.InputInvoiceDate,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.MngDeviceCars.Add(entity);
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

    public async Task<List<MngDeviceCar>> UpdateMultiHQAsync(List<MngDeviceCarUpdateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErrHTC.Mng_Device_Car_UpdateMulti_TableBlank", "Danh sách cập nhật thiết bị xe không được rỗng.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var updated = new List<MngDeviceCar>();
            foreach (var item in items)
            {
                var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
                var dt = (item.DeviceTypeCode ?? "").Trim();
                var sc = (item.SpecCode ?? "").Trim();

                var entity = await db.MngDeviceCars.FirstOrDefaultAsync(x => x.VIN == vin && x.DeviceTypeCode == dt && x.SpecCode == sc);
                if (entity == null)
                    throw new CarDomainException("ErrHTC.Mng_Device_Car_CheckDB_Mng_Device_CarNotFound", $"Không tìm thấy thiết bị '{dt}' cho VIN '{vin}' (Spec '{sc}').", 404);

                // Nguồn InvoiceHTC.cs:23973: đã có InputInvoiceNo/InputInvoiceDate thì được sửa nhưng không được xóa trắng (chỉ áp dụng khi caller truyền explicit empty "" hoặc null check theo ý định wipe?
                // Lưu ý partial PUT anti-wipe: nếu InputInvoiceNo == null -> giữ nguyên giá trị cũ; nếu truyền "" khi DB đã có giá trị -> chặn InputInvoiceNoNotUpdNull!).
                if (item.InputInvoiceNo != null)
                {
                    if (!string.IsNullOrEmpty(entity.InputInvoiceNo) && string.IsNullOrWhiteSpace(item.InputInvoiceNo))
                        throw new CarDomainException("ErrHTC.Mng_Device_Car_UpdateMulti_InputInvoiceNoNotUpdNull", $"VIN '{vin}' đã có số hóa đơn đầu vào '{entity.InputInvoiceNo}', không được xóa trắng.", 409);
                    entity.InputInvoiceNo = string.IsNullOrWhiteSpace(item.InputInvoiceNo) ? null : item.InputInvoiceNo.Trim();
                }

                if (item.InputInvoiceDate.HasValue)
                {
                    entity.InputInvoiceDate = item.InputInvoiceDate.Value;
                }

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

    public async Task<byte[]> ExportExcelAsync(MngDeviceCarSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchHQAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Mng_Device_Car");
        string[] headers = ["ModelCode", "SpecCode", "SpecDescription", "ColorCode", "ColorName", "VIN", "DeviceTypeCode", "InputInvoiceDate", "InputInvoiceNo"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.ModelCode ?? "";
            ws.Cells[r + 2, 2].Value = x.SpecCode;
            ws.Cells[r + 2, 3].Value = x.SpecDescription ?? "";
            ws.Cells[r + 2, 4].Value = x.ColorCode ?? "";
            ws.Cells[r + 2, 5].Value = x.ColorName ?? "";
            ws.Cells[r + 2, 6].Value = x.VIN;
            ws.Cells[r + 2, 7].Value = x.DeviceTypeCode;
            ws.Cells[r + 2, 8].Value = x.InputInvoiceDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r + 2, 9].Value = x.InputInvoiceNo ?? "";
        }
        return pkg.GetAsByteArray();
    }
}
