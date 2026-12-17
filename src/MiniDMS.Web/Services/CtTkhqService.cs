using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm CT_TKHQ — port 1:1 CTTKHQController.SearchHQ.</summary>
public class CtTkhqSearchFilter
{
    public string? DeclarationNo { get; set; }
    public string? PortCode { get; set; }
    public string? VIN { get; set; }
    public DateTime? OpenDateFrom { get; set; }
    public DateTime? OpenDateTo { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CtTkhqCreateReq
{
    public string DeclarationNo { get; set; } = "";
    public string PortCode { get; set; } = "";
    public DateTime? OpenDate { get; set; }
    public string? Remark { get; set; }
    public List<string> Vins { get; set; } = [];
}

public class CtTkhqTaxPaymentItem
{
    public string DeclarationNo { get; set; } = "";
    public DateTime? TaxPaymentDate { get; set; }
}

public class CtTkhqDetailDto
{
    public CtTkhq Tkhq { get; set; } = null!;
    public List<CarVin> Vins { get; set; } = [];
}

public interface ICtTkhqService
{
    Task<PagedResult<CtTkhq>> SearchAsync(CtTkhqSearchFilter filter);
    Task<CtTkhqDetailDto?> GetByIdAsync(int id);
    Task<CtTkhqDetailDto?> GetByDeclarationNoAsync(string declarationNo);
    Task<CtTkhqDetailDto> CreateHQAsync(CtTkhqCreateReq req, string user);
    Task<List<CtTkhq>> UpdateTaxPaymentDateHQAsync(List<CtTkhqTaxPaymentItem> items, string user);
    Task DeleteHQAsync(string declarationNo, string user);
    Task<byte[]> ExportExcelAsync(CtTkhqSearchFilter filter);
}

public class CtTkhqService(AppDbContext db) : ICtTkhqService
{
    static CtTkhqService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CtTkhq>> SearchAsync(CtTkhqSearchFilter f)
    {
        var q = db.CtTkhqs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DeclarationNo))
        {
            var k = f.DeclarationNo.Trim();
            q = q.Where(x => x.DeclarationNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PortCode))
        {
            var k = f.PortCode.Trim();
            q = q.Where(x => x.PortCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vinKey = f.VIN.Trim();
            var decs = db.CarVins.AsNoTracking().Where(v => v.VIN == vinKey && v.DeclarationNo != null).Select(v => v.DeclarationNo!);
            q = q.Where(x => decs.Contains(x.DeclarationNo));
        }
        if (f.OpenDateFrom.HasValue)
            q = q.Where(x => x.OpenDate >= f.OpenDateFrom.Value.Date);
        if (f.OpenDateTo.HasValue)
            q = q.Where(x => x.OpenDate <= f.OpenDateTo.Value.Date);
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CtTkhq>(items, total, idx, size);
    }

    public async Task<CtTkhqDetailDto?> GetByIdAsync(int id)
    {
        var tk = await db.CtTkhqs.FirstOrDefaultAsync(x => x.Id == id);
        if (tk == null) return null;
        var vins = await db.CarVins.Where(v => v.DeclarationNo == tk.DeclarationNo).OrderBy(v => v.VIN).AsNoTracking().ToListAsync();
        return new CtTkhqDetailDto { Tkhq = tk, Vins = vins };
    }

    public async Task<CtTkhqDetailDto?> GetByDeclarationNoAsync(string declarationNo)
    {
        var key = (declarationNo ?? "").Trim();
        var tk = await db.CtTkhqs.FirstOrDefaultAsync(x => x.DeclarationNo == key);
        if (tk == null) return null;
        var vins = await db.CarVins.Where(v => v.DeclarationNo == tk.DeclarationNo).OrderBy(v => v.VIN).AsNoTracking().ToListAsync();
        return new CtTkhqDetailDto { Tkhq = tk, Vins = vins };
    }

    public async Task<CtTkhqDetailDto> CreateHQAsync(CtTkhqCreateReq req, string user)
    {
        var decNo = (req.DeclarationNo ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(decNo))
            throw new CarDomainException("ErridNDMSSales.CTTKHQCreateHQ_DeclarationNoNullOrEmpty", "Số tờ khai hải quan không được trống.");
        if (decNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Create_InvalidDeclarationNo", $"Số tờ khai '{decNo}' phải >= 5 ký tự.");

        var portCode = (req.PortCode ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(portCode))
            throw new CarDomainException("ErridNDMSSales.CTTKHQCreateHQ_PortCodeNullOrEmpty", "Mã cảng không được trống.");
        if (!req.OpenDate.HasValue)
            throw new CarDomainException("ErridNDMSSales.CTTKHQCreateHQ_OpenDateNullOrEmpty", "Ngày mở tờ khai không được trống.");

        if (await db.CtTkhqs.AnyAsync(x => x.DeclarationNo == decNo))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractTKHQFound", $"Tờ khai '{decNo}' đã tồn tại.", 409);

        var vinsInput = (req.Vins ?? []).Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v.Trim().ToUpperInvariant()).ToList();
        if (vinsInput.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Create_TableDetailBeBlank", "Danh sách VIN tờ khai không được trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var vinEntities = new List<CarVin>();
        foreach (var vin in vinsInput)
        {
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Create_DuplicateKeyDetail", $"VIN '{vin}' bị trùng trong tờ khai.");

            var carVin = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Create_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            if (!string.IsNullOrWhiteSpace(carVin.DeclarationNo) && carVin.DeclarationNo != decNo)
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Create_CarVINExistTKHQOther", $"VIN '{vin}' đã thuộc tờ khai khác '{carVin.DeclarationNo}'.", 409);

            // TKHQ chỉ dành cho xe CBU; chặn xe CKD (khớp Biz Contract.cs:2735-2787)
            var linkedCar = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN == vin);
            if (linkedCar?.AssemblyStatus == CarCarConst.AssemblyStatus.CKD)
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Create_CarVINTbl_InvalidAssemblyStatus", $"VIN '{vin}' là xe CKD, tờ khai HQ chỉ áp dụng cho xe CBU.");

            vinEntities.Add(carVin);
        }

        var now = DateTime.UtcNow;
        var entity = new CtTkhq
        {
            DeclarationNo = decNo,
            PortCode = portCode,
            OpenDate = req.OpenDate.Value.Date,
            Remark = req.Remark?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        foreach (var v in vinEntities)
        {
            v.DeclarationNo = decNo;
            v.LogLUDateTime = now;
            v.LogLUBy = user;
        }

        db.CtTkhqs.Add(entity);
        await db.SaveChangesAsync();
        return new CtTkhqDetailDto { Tkhq = entity, Vins = vinEntities };
    }

    public async Task<List<CtTkhq>> UpdateTaxPaymentDateHQAsync(List<CtTkhqTaxPaymentItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Update_TaxPaymentDate_TableDetailBeBlank", "Danh sách tờ khai cập nhật ngày nộp thuế không được trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var updated = new List<CtTkhq>();
        var now = DateTime.UtcNow;

        foreach (var item in items)
        {
            var decNo = (item.DeclarationNo ?? "").Trim().ToUpperInvariant();
            if (!seen.Add(decNo))
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Update_TaxPaymentDate_DuplicateKeyDetail", $"Tờ khai '{decNo}' bị trùng.");

            var tk = await db.CtTkhqs.FirstOrDefaultAsync(x => x.DeclarationNo == decNo)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractTKHQNotFound", $"Không tìm thấy tờ khai '{decNo}'.", 404);

            if (tk.OpenDate == default)
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Update_TaxPaymentDate_InvalidOpenDate", $"Tờ khai '{decNo}' chưa có ngày mở tờ khai.");
            if (!item.TaxPaymentDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Update_TaxPaymentDate_InvalidTaxPaymentDate", $"Ngày nộp thuế tờ khai '{decNo}' không được trống.");
            if (tk.OpenDate.Date > item.TaxPaymentDate.Value.Date)
                throw new CarDomainException("ErridNDMSSales.CT_TKHQ_Update_TaxPaymentDate_OpenDateAfterTaxPaymentDate", $"Ngày nộp thuế ({item.TaxPaymentDate:yyyy-MM-dd}) không được trước ngày mở tờ khai ({tk.OpenDate:yyyy-MM-dd}).");

            tk.TaxPaymentDate = item.TaxPaymentDate.Value.Date;
            tk.LogLUDateTime = now;
            tk.LogLUBy = user;

            var vins = await db.CarVins.Where(v => v.DeclarationNo == decNo).ToListAsync();
            foreach (var v in vins)
            {
                v.TaxPaymentDate = tk.TaxPaymentDate;
                v.LogLUDateTime = now;
                v.LogLUBy = user;
            }
            updated.Add(tk);
        }

        await db.SaveChangesAsync();
        return updated;
    }

    public async Task DeleteHQAsync(string declarationNo, string user)
    {
        var decNo = (declarationNo ?? "").Trim();
        var tk = await db.CtTkhqs.FirstOrDefaultAsync(x => x.DeclarationNo == decNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractTKHQNotFound", $"Không tìm thấy tờ khai '{declarationNo}'.", 404);

        var now = DateTime.UtcNow;
        var vins = await db.CarVins.Where(v => v.DeclarationNo == decNo).ToListAsync();
        foreach (var v in vins)
        {
            v.DeclarationNo = null;
            v.TaxPaymentDate = null;
            v.LogLUDateTime = now;
            v.LogLUBy = user;
        }

        db.CtTkhqs.Remove(tk);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CtTkhqSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CT_TKHQ");
        string[] headers = ["DeclarationNo", "PortCode", "OpenDate", "TaxPaymentDate", "Remark", "CreatedDate", "CreatedBy"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.DeclarationNo;
            ws.Cells[r, 2].Value = x.PortCode;
            ws.Cells[r, 3].Value = x.OpenDate.ToString("yyyy-MM-dd");
            ws.Cells[r, 4].Value = x.TaxPaymentDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 5].Value = x.Remark;
            ws.Cells[r, 6].Value = x.CreatedDate.ToString("yyyy-MM-dd");
            ws.Cells[r, 7].Value = x.CreatedBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
