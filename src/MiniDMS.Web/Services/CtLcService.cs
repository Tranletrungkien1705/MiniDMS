using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm CT_LC — port 1:1 CTLCController.SearchHQ/SearchAllHQ.</summary>
public class CtLcSearchFilter
{
    public string? LCNo { get; set; }
    public string? ContractNo { get; set; }
    public string? BankName { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CtLcCreateReq
{
    public string LCNo { get; set; } = "";
    public string ContractNo { get; set; } = "";
    public string BankName { get; set; } = "";
}

public interface ICtLcService
{
    Task<List<CtLc>> SearchAllAsync();
    Task<PagedResult<CtLc>> SearchAsync(CtLcSearchFilter filter);
    Task<CtLc?> GetByIdAsync(int id);
    Task<CtLc?> GetByLCNoAsync(string lcNo);
    Task<CtLc> CreateHQAsync(CtLcCreateReq req, string user);
    Task DeleteHQAsync(string lcNo, string user);
    Task<byte[]> ExportExcelAsync(CtLcSearchFilter filter);
}

public class CtLcService(AppDbContext db) : ICtLcService
{
    static CtLcService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public Task<List<CtLc>> SearchAllAsync()
        => db.CtLcs.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync();

    public async Task<PagedResult<CtLc>> SearchAsync(CtLcSearchFilter f)
    {
        var q = db.CtLcs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.LCNo))
        {
            var k = f.LCNo.Trim();
            q = q.Where(x => x.LCNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.ContractNo))
        {
            var k = f.ContractNo.Trim();
            q = q.Where(x => x.ContractNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.BankName))
            q = q.Where(x => EF.Functions.Like(x.BankName, $"%{f.BankName.Trim()}%"));
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CtLc>(items, total, idx, size);
    }

    public Task<CtLc?> GetByIdAsync(int id)
        => db.CtLcs.FirstOrDefaultAsync(x => x.Id == id);

    public Task<CtLc?> GetByLCNoAsync(string lcNo)
    {
        var key = (lcNo ?? "").Trim();
        return db.CtLcs.FirstOrDefaultAsync(x => x.LCNo == key);
    }

    public async Task<CtLc> CreateHQAsync(CtLcCreateReq req, string user)
    {
        var contractNo = (req.ContractNo ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(contractNo))
            throw new CarDomainException("ErridNDMSSales.CT_LC_Create_ContractNoNullOrEmpty", "Số hợp đồng ngoại không được trống.");

        var lcNo = (req.LCNo ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(lcNo))
            throw new CarDomainException("ErridNDMSSales.CT_LC_Create_LCNoNullOrEmpty", "Số LC không được trống.");
        if (lcNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.CT_LC_Create_InvalidLCNo", $"Số LC '{lcNo}' phải >= 5 ký tự.");

        var bankName = (req.BankName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(bankName))
            throw new CarDomainException("ErridNDMSSales.CT_LC_Create_BankNameNullOrEmpty", "Tên ngân hàng không được trống.");

        if (!await db.CtContractOverseas.AnyAsync(x => x.ContractNo == contractNo))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractCTOverseaNotFound", $"Không tìm thấy hợp đồng ngoại '{contractNo}'.", 404);

        if (await db.CtLcs.AnyAsync(x => x.LCNo == lcNo))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractLCFound", $"Số LC '{lcNo}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var entity = new CtLc
        {
            LCNo = lcNo,
            ContractNo = contractNo,
            BankName = bankName,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        db.CtLcs.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string lcNo, string user)
    {
        var entity = await GetByLCNoAsync(lcNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractLCNotFound", $"Không tìm thấy LC '{lcNo}'.", 404);
        db.CtLcs.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CtLcSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CT_LC");
        string[] headers = ["LCNo", "ContractNo", "BankName", "CreatedDate", "CreatedBy"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.LCNo;
            ws.Cells[r, 2].Value = x.ContractNo;
            ws.Cells[r, 3].Value = x.BankName;
            ws.Cells[r, 4].Value = x.CreatedDate.ToString("yyyy-MM-dd");
            ws.Cells[r, 5].Value = x.CreatedBy;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
