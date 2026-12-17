using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc lịch sử HĐ bán lẻ — port 1:1 DlrContractDtlHisController.Search.</summary>
public class DlrContractDtlHisSearchFilter
{
    public string? DealerCode { get; set; } // ==
    public string? DlrContractNo { get; set; } // LIKE
    public string? DlrContractNoUser { get; set; } // LIKE
    public string? CreatedDateFrom { get; set; }
    public string? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

/// <summary>Nhóm master Dlr_ContractHis (distinct theo VersionDTimeCurr + DlrContractNo + UpdateBy).</summary>
public class DlrContractHisGroupDto
{
    public int SampleId { get; set; }
    public string DealerCode { get; set; } = "";
    public string VersionDTimeCurr { get; set; } = "";
    public string UpdateBy { get; set; } = "";
    public string? UserName { get; set; }
    public string DlrContractNo { get; set; } = "";
    public string? DlrContractNoUser { get; set; }
    public string? FullName { get; set; }
    public int DetailCount { get; set; }
    public decimal TotalQty { get; set; }
}

public class DlrContractDtlHisCreateReq
{
    public string DealerCode { get; set; } = "";
    public string DlrContractNo { get; set; } = "";
    public string? DlrContractNoUser { get; set; }
    public string? FullName { get; set; }
    public string VersionDTimeCurr { get; set; } = "";
    public string? UpdateBy { get; set; }
    public string? UserName { get; set; }
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string ColorCode { get; set; } = "";
    public string? ColorPairVn { get; set; }
    public string? ColorPairEn { get; set; }
    public decimal Qty { get; set; }
    public string? ContractUpdateType { get; set; }
    public string? DlvExpectedDate { get; set; }
}

public interface IDlrContractDtlHisService
{
    Task<PagedResult<DlrContractHisGroupDto>> SearchAsync(DlrContractDtlHisSearchFilter filter);
    Task<List<DlrContractDtlHis>> GetByKeyAsync(string versionDTimeCurr, string dlrContractNo, string updateBy);
    Task<List<DlrContractDtlHis>> GetByIdAsync(int id);
    Task<DlrContractDtlHis> CreateSnapshotAsync(DlrContractDtlHisCreateReq req, string user);
    Task<byte[]> ExportExcelAsync(DlrContractDtlHisSearchFilter filter);
}

public class DlrContractDtlHisService(AppDbContext db) : IDlrContractDtlHisService
{
    static DlrContractDtlHisService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    private IQueryable<DlrContractDtlHis> ApplyFilter(DlrContractDtlHisSearchFilter f)
    {
        var q = db.DlrContractDtlHiss.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNo))
        {
            var pat = LikePat(f.DlrContractNo);
            q = q.Where(x => EF.Functions.Like(x.DlrContractNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNoUser))
        {
            var pat = LikePat(f.DlrContractNoUser);
            q = q.Where(x => x.DlrContractNoUser != null && EF.Functions.Like(x.DlrContractNoUser, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.CreatedDateFrom) && DateTime.TryParse(f.CreatedDateFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreatedDate >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreatedDateTo) && DateTime.TryParse(f.CreatedDateTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreatedDate < dt.Date.AddDays(1));
        return q;
    }

    public async Task<PagedResult<DlrContractHisGroupDto>> SearchAsync(DlrContractDtlHisSearchFilter f)
    {
        var all = await ApplyFilter(f).OrderByDescending(x => x.VersionDTimeCurr).ThenBy(x => x.DlrContractNo).AsNoTracking().ToListAsync();
        var grouped = all
            .GroupBy(x => new { x.VersionDTimeCurr, x.DlrContractNo, x.UpdateBy })
            .Select(g =>
            {
                var first = g.First();
                return new DlrContractHisGroupDto
                {
                    SampleId = first.Id,
                    DealerCode = first.DealerCode,
                    VersionDTimeCurr = g.Key.VersionDTimeCurr,
                    UpdateBy = g.Key.UpdateBy,
                    UserName = first.UserName,
                    DlrContractNo = g.Key.DlrContractNo,
                    DlrContractNoUser = first.DlrContractNoUser,
                    FullName = first.FullName,
                    DetailCount = g.Count(),
                    TotalQty = g.Sum(r => r.Qty)
                };
            })
            .ToList();

        var total = grouped.Count;
        var items = grouped.Skip(f.PageIndex * f.PageSize).Take(f.PageSize).ToList();
        return new PagedResult<DlrContractHisGroupDto>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<DlrContractDtlHis>> GetByKeyAsync(string versionDTimeCurr, string dlrContractNo, string updateBy)
    {
        var v = (versionDTimeCurr ?? "").Trim();
        var no = (dlrContractNo ?? "").Trim();
        var u = (updateBy ?? "").Trim();
        if (string.IsNullOrWhiteSpace(v) || string.IsNullOrWhiteSpace(no) || string.IsNullOrWhiteSpace(u))
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractHis_GetByKey_KeyIsEmpty", "Khóa tìm kiếm lịch sử hợp đồng (VersionDTimeCurr, DlrContractNo, UpdateBy) không được để trống.");

        var q = db.DlrContractDtlHiss.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(v)) q = q.Where(x => x.VersionDTimeCurr == v);
        if (!string.IsNullOrWhiteSpace(no)) q = q.Where(x => x.DlrContractNo == no);
        if (!string.IsNullOrWhiteSpace(u)) q = q.Where(x => x.UpdateBy == u);
        return await q.OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).ToListAsync();
    }

    public async Task<List<DlrContractDtlHis>> GetByIdAsync(int id)
    {
        var item = await db.DlrContractDtlHiss.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return [];
        return await GetByKeyAsync(item.VersionDTimeCurr, item.DlrContractNo, item.UpdateBy);
    }

    public async Task<DlrContractDtlHis> CreateSnapshotAsync(DlrContractDtlHisCreateReq req, string user)
    {
        var dc = (req.DealerCode ?? "").Trim();
        var no = (req.DlrContractNo ?? "").Trim();
        var mc = (req.ModelCode ?? "").Trim();
        var sc = (req.SpecCode ?? "").Trim();
        var cc = (req.ColorCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc) || string.IsNullOrWhiteSpace(no) || string.IsNullOrWhiteSpace(mc) || string.IsNullOrWhiteSpace(sc))
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractHis_GetByKey_KeyIsEmpty", "DealerCode, DlrContractNo, ModelCode, SpecCode không được rỗng.");

        var now = DateTime.UtcNow;
        var ver = string.IsNullOrWhiteSpace(req.VersionDTimeCurr) ? now.ToString("yyyy-MM-dd HH:mm:ss") : req.VersionDTimeCurr.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var e = new DlrContractDtlHis
            {
                DealerCode = dc,
                DlrContractNo = no,
                DlrContractNoUser = req.DlrContractNoUser?.Trim(),
                FullName = req.FullName?.Trim(),
                VersionDTimeCurr = ver,
                UpdateBy = string.IsNullOrWhiteSpace(req.UpdateBy) ? user : req.UpdateBy.Trim(),
                UserName = req.UserName?.Trim(),
                ModelCode = mc,
                ModelName = req.ModelName?.Trim(),
                SpecCode = sc,
                SpecDescription = req.SpecDescription?.Trim(),
                ColorCode = string.IsNullOrWhiteSpace(cc) ? "DEFAULT" : cc,
                ColorPairVn = req.ColorPairVn?.Trim(),
                ColorPairEn = req.ColorPairEn?.Trim(),
                Qty = req.Qty <= 0 ? 1 : req.Qty,
                ContractUpdateType = req.ContractUpdateType?.Trim(),
                DlvExpectedDate = req.DlvExpectedDate?.Trim(),
                CreatedDate = now
            };
            db.DlrContractDtlHiss.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(DlrContractDtlHisSearchFilter filter)
    {
        var details = await ApplyFilter(filter).OrderByDescending(x => x.VersionDTimeCurr).ThenBy(x => x.DlrContractNo).Take(5000).AsNoTracking().ToListAsync();
        var masters = (await SearchAsync(new DlrContractDtlHisSearchFilter
        {
            DealerCode = filter.DealerCode,
            DlrContractNo = filter.DlrContractNo,
            DlrContractNoUser = filter.DlrContractNoUser,
            CreatedDateFrom = filter.CreatedDateFrom,
            CreatedDateTo = filter.CreatedDateTo,
            PageIndex = 0,
            PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var wsM = pkg.Workbook.Worksheets.Add("Dlr_ContractHis");
        string[] hdrM = ["STT", "DealerCode", "DlrContractNo", "DlrContractNoUser", "FullName", "VersionDTimeCurr", "UpdateBy", "DetailCount", "TotalQty"];
        for (int i = 0; i < hdrM.Length; i++) wsM.Cells[1, i + 1].Value = hdrM[i];
        int r = 2;
        foreach (var m in masters)
        {
            wsM.Cells[r, 1].Value = r - 1;
            wsM.Cells[r, 2].Value = m.DealerCode;
            wsM.Cells[r, 3].Value = m.DlrContractNo;
            wsM.Cells[r, 4].Value = m.DlrContractNoUser;
            wsM.Cells[r, 5].Value = m.FullName;
            wsM.Cells[r, 6].Value = m.VersionDTimeCurr;
            wsM.Cells[r, 7].Value = m.UpdateBy;
            wsM.Cells[r, 8].Value = m.DetailCount;
            wsM.Cells[r, 9].Value = m.TotalQty;
            r++;
        }
        wsM.Cells.AutoFitColumns();

        var wsD = pkg.Workbook.Worksheets.Add("Dlr_ContractDtlHis");
        string[] hdrD = ["STT", "DlrContractNo", "VersionDTimeCurr", "UpdateBy", "ModelCode", "ModelName", "SpecCode", "SpecDescription", "ColorCode", "ColorPairVn", "ColorPairEn", "Qty", "ContractUpdateType", "DlvExpectedDate"];
        for (int i = 0; i < hdrD.Length; i++) wsD.Cells[1, i + 1].Value = hdrD[i];
        r = 2;
        foreach (var d in details)
        {
            wsD.Cells[r, 1].Value = r - 1;
            wsD.Cells[r, 2].Value = d.DlrContractNo;
            wsD.Cells[r, 3].Value = d.VersionDTimeCurr;
            wsD.Cells[r, 4].Value = d.UpdateBy;
            wsD.Cells[r, 5].Value = d.ModelCode;
            wsD.Cells[r, 6].Value = d.ModelName;
            wsD.Cells[r, 7].Value = d.SpecCode;
            wsD.Cells[r, 8].Value = d.SpecDescription;
            wsD.Cells[r, 9].Value = d.ColorCode;
            wsD.Cells[r, 10].Value = d.ColorPairVn;
            wsD.Cells[r, 11].Value = d.ColorPairEn;
            wsD.Cells[r, 12].Value = d.Qty;
            wsD.Cells[r, 13].Value = d.ContractUpdateType;
            wsD.Cells[r, 14].Value = d.DlvExpectedDate;
            r++;
        }
        wsD.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
