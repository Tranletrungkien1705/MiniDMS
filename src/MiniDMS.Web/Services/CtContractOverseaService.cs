using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm CT_ContractOversea — port 1:1 CTContractOverseaController.SearchHQ/SearchAllHQ.</summary>
public class CtContractOverseaSearchFilter
{
    public string? ContractNo { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CtContractOverseaDetailInputItem
{
    public string RefNo { get; set; } = "";
    public string LCTemp { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ColorCode { get; set; }
    public int Quantity { get; set; } = 1;
    public string? PortCode { get; set; }
    public string? PlantCode { get; set; }
}

public class CtContractOverseaCreateReq
{
    public string ContractNo { get; set; } = "";
    public List<CtContractOverseaDetailInputItem> Details { get; set; } = [];
}

public interface ICtContractOverseaService
{
    Task<List<CtContractOversea>> SearchAllAsync();
    Task<PagedResult<CtContractOversea>> SearchAsync(CtContractOverseaSearchFilter filter);
    Task<CtContractOversea?> GetByIdAsync(int id);
    Task<CtContractOversea?> GetByContractNoAsync(string contractNo);
    Task<CtContractOversea> CreateHQAsync(CtContractOverseaCreateReq req, string user);
    Task DeleteHQAsync(string contractNo, string user);
    Task<byte[]> ExportExcelAsync(CtContractOverseaSearchFilter filter);
}

public class CtContractOverseaService(AppDbContext db) : ICtContractOverseaService
{
    static CtContractOverseaService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public Task<List<CtContractOversea>> SearchAllAsync()
        => db.CtContractOverseas.AsNoTracking().Include(x => x.Details).OrderByDescending(x => x.CreatedDate).ToListAsync();

    public async Task<PagedResult<CtContractOversea>> SearchAsync(CtContractOverseaSearchFilter f)
    {
        var q = db.CtContractOverseas.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.ContractNo))
        {
            var k = f.ContractNo.Trim();
            q = q.Where(x => x.ContractNo == k);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CtContractOversea>(items, total, idx, size);
    }

    public Task<CtContractOversea?> GetByIdAsync(int id)
        => db.CtContractOverseas.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CtContractOversea?> GetByContractNoAsync(string contractNo)
    {
        var key = (contractNo ?? "").Trim();
        return db.CtContractOverseas.Include(x => x.Details).FirstOrDefaultAsync(x => x.ContractNo == key);
    }

    public async Task<CtContractOversea> CreateHQAsync(CtContractOverseaCreateReq req, string user)
    {
        var contractNo = (req.ContractNo ?? "").Trim().ToUpperInvariant();
        if (contractNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.ContractContractOverseaCreate_InvalidContractNo", $"Số hợp đồng ngoại '{contractNo}' phải >= 5 ký tự.");

        if (await db.CtContractOverseas.AnyAsync(x => x.ContractNo == contractNo))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractCTOverseaFound", $"Hợp đồng ngoại '{contractNo}' đã tồn tại.", 409);

        var items = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.RefNo) || !string.IsNullOrWhiteSpace(d.LCTemp)).ToList();
        if (items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.ContractContractOverseaCreate_TableDetailBeBlank", "Danh sách chi tiết PI/LCTemp không được trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in items)
        {
            var refNo = (d.RefNo ?? "").Trim().ToUpperInvariant();
            var lcTemp = (d.LCTemp ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(refNo) || string.IsNullOrWhiteSpace(lcTemp))
                throw new CarDomainException("ErridNDMSSales.ContractContractOverseaCreate_PILCTempNotFound", "RefNo và LCTemp không được trống.");
            var key = $"|{refNo}||{lcTemp}|";
            if (!seen.Add(key))
                throw new CarDomainException("ErridNDMSSales.ContractContractOverseaCreate_DuplicateKeyDetail", $"Dòng PI/LCTemp '{refNo}/{lcTemp}' bị trùng.");

            var existedOther = await db.CtContractOverseaDetails.AsNoTracking()
                .FirstOrDefaultAsync(x => x.RefNo == refNo && x.LCTemp == lcTemp);
            if (existedOther != null)
                throw new CarDomainException("ErridNDMSSales.ContractContractOverseaCreate_PILCTempBelongToAnotherContract", $"PI/LCTemp '{refNo}/{lcTemp}' đã thuộc hợp đồng '{existedOther.ContractNo}'.", 409);
        }

        var now = DateTime.UtcNow;
        var entity = new CtContractOversea
        {
            ContractNo = contractNo,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = items.Select(d => new CtContractOverseaDetail
            {
                ContractNo = contractNo,
                RefNo = d.RefNo.Trim().ToUpperInvariant(),
                LCTemp = d.LCTemp.Trim().ToUpperInvariant(),
                ModelCode = d.ModelCode?.Trim(),
                SpecCode = d.SpecCode?.Trim(),
                ColorCode = d.ColorCode?.Trim(),
                Quantity = d.Quantity <= 0 ? 1 : d.Quantity,
                PortCode = d.PortCode?.Trim(),
                PlantCode = d.PlantCode?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList()
        };

        db.CtContractOverseas.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string contractNo, string user)
    {
        var entity = await GetByContractNoAsync(contractNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractCTOverseaNotFound", $"Không tìm thấy hợp đồng ngoại '{contractNo}'.", 404);

        db.CtContractOverseas.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CtContractOverseaSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CT_ContractOversea");
        string[] headers = ["ContractNo", "CreatedDate", "CreatedBy", "RefNo", "LCTemp", "ModelCode", "SpecCode", "ColorCode", "Quantity", "PortCode", "PlantCode"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var h in res.Items)
        {
            foreach (var d in h.Details)
            {
                ws.Cells[r, 1].Value = h.ContractNo;
                ws.Cells[r, 2].Value = h.CreatedDate.ToString("yyyy-MM-dd");
                ws.Cells[r, 3].Value = h.CreatedBy;
                ws.Cells[r, 4].Value = d.RefNo;
                ws.Cells[r, 5].Value = d.LCTemp;
                ws.Cells[r, 6].Value = d.ModelCode;
                ws.Cells[r, 7].Value = d.SpecCode;
                ws.Cells[r, 8].Value = d.ColorCode;
                ws.Cells[r, 9].Value = d.Quantity;
                ws.Cells[r, 10].Value = d.PortCode;
                ws.Cells[r, 11].Value = d.PlantCode;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
