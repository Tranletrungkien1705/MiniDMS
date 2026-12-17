using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm MMS_QC_DocReq — port 1:1 MMSQCDocReqController.SearchHQ.</summary>
public class MMSQCDocReqSearchFilter
{
    public string? DocReqNo { get; set; } // LIKE
    public string? DocReqStatus { get; set; } // ==
    public string? DocReqDtlStatus { get; set; } // ==
    public string? VinReal { get; set; } // LIKE
    public string? OriginNo { get; set; } // LIKE
    public string? FGFormNo { get; set; } // LIKE
    public string? OrderNo { get; set; } // LIKE
    public string? OrdMonth { get; set; } // ==
    public string? ModelCode { get; set; } // ==
    public string? FlagChangedFGFormNo { get; set; } // ==
    public string? DocDeliverTypeCode { get; set; } // ==
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public DateTime? ApprDTimeFrom { get; set; }
    public DateTime? ApprDTimeTo { get; set; }
    public DateTime? FGFormDateFrom { get; set; }
    public DateTime? FGFormDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MMSQCDocReqDtlInput
{
    public string VIN { get; set; } = "";
    public string? VINReal { get; set; }
    public string? DocDeliverTypeCode { get; set; } = MMSQCDocReqConst.DocDeliverType.Normal;
    public string? Mv_ModelCode { get; set; }
    public string? Mv_SpecCode { get; set; }
    public string? Mv_ColorCode { get; set; }
    public string? Mv_EngineNo { get; set; }
    public string? Mv_OriginNo { get; set; }
    public string? Mv_FGFormNo { get; set; }
    public DateTime? Mv_FGFormDate { get; set; }
    public string? Mv_QCNo { get; set; }
    public DateTime? Mv_IssuedDate { get; set; }
    public string? Mv_ClearanceFormNo { get; set; }
    public DateTime? Mv_ClearanceFormDate { get; set; }
    public DateTime? Mv_PDIDate { get; set; }
    public string? Mv_OrderNo { get; set; }
    public string? Mv_OrdMonth { get; set; }
    public string? SpecDescription { get; set; }
    public string? Vin_Color_VN_Combined { get; set; }
    public string? Remark { get; set; }
}

public class MMSQCDocReqCreateReq
{
    public string? DocReqNo { get; set; }
    public string? Remark { get; set; }
    public List<MMSQCDocReqDtlInput> Details { get; set; } = [];
}

public interface IMMSQCDocReqService
{
    Task<PagedResult<MMSQCDocReq>> SearchHQAsync(MMSQCDocReqSearchFilter filter);
    Task<MMSQCDocReq?> GetByIdAsync(int id);
    Task<MMSQCDocReq?> GetByDocReqNoAsync(string docReqNo);
    Task<MMSQCDocReq> CreateHQAsync(MMSQCDocReqCreateReq req, string user);
    Task<MMSQCDocReq> ApproveDtlHQAsync(string docReqNo, List<string> vins, string user);
    Task<MMSQCDocReq> CancelDtlHQAsync(string docReqNo, List<string> vins, string user);
    Task<byte[]> ExportExcelAsync(MMSQCDocReqSearchFilter filter);
}

public class MMSQCDocReqService(AppDbContext db) : IMMSQCDocReqService
{
    static MMSQCDocReqService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<MMSQCDocReq>> SearchHQAsync(MMSQCDocReqSearchFilter f)
    {
        if (!string.IsNullOrWhiteSpace(f.DocDeliverTypeCode)
            && !f.DocDeliverTypeCode.Equals(MMSQCDocReqConst.DocDeliverType.Normal, StringComparison.OrdinalIgnoreCase)
            && !f.DocDeliverTypeCode.Equals(MMSQCDocReqConst.DocDeliverType.Express, StringComparison.OrdinalIgnoreCase))
        {
            throw new CarDomainException("ErridNDMSSales.MMSQCDocReq_SearchHQ_RD_InvalidDocDeliverTypeCode", "Loại giao hồ sơ không hợp lệ (NORMAL / EXPRESS).");
        }

        var q = db.MMSQCDocReqs.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DocReqNo))
        {
            var pat = LikePat(f.DocReqNo);
            q = q.Where(x => EF.Functions.Like(x.DocReqNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DocReqStatus))
        {
            var st = f.DocReqStatus.Trim();
            q = q.Where(x => x.DocReqStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.DocReqDtlStatus))
        {
            var st = f.DocReqDtlStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.DocReqDtlStatus == st));
        }
        if (!string.IsNullOrWhiteSpace(f.VinReal))
        {
            var pat = LikePat(f.VinReal);
            q = q.Where(x => x.Details.Any(d => (d.VINReal != null && EF.Functions.Like(d.VINReal, pat, "\\")) || EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.OriginNo))
        {
            var pat = LikePat(f.OriginNo);
            q = q.Where(x => x.Details.Any(d => d.Mv_OriginNo != null && EF.Functions.Like(d.Mv_OriginNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.FGFormNo))
        {
            var pat = LikePat(f.FGFormNo);
            q = q.Where(x => x.Details.Any(d => d.Mv_FGFormNo != null && EF.Functions.Like(d.Mv_FGFormNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.OrderNo))
        {
            var pat = LikePat(f.OrderNo);
            q = q.Where(x => x.Details.Any(d => d.Mv_OrderNo != null && EF.Functions.Like(d.Mv_OrderNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.OrdMonth))
        {
            var om = f.OrdMonth.Trim();
            q = q.Where(x => x.Details.Any(d => d.Mv_OrdMonth == om));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.Mv_ModelCode == mc));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagChangedFGFormNo))
        {
            var fl = f.FlagChangedFGFormNo.Trim();
            q = q.Where(x => x.Details.Any(d => d.Mv_FlagChangedFGFormNo == fl));
        }
        if (!string.IsNullOrWhiteSpace(f.DocDeliverTypeCode))
        {
            var dt = f.DocDeliverTypeCode.Trim().ToUpperInvariant();
            q = q.Where(x => x.Details.Any(d => d.DocDeliverTypeCode == dt));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime < f.CreateDTimeTo.Value.Date.AddDays(1));
        if (f.ApprDTimeFrom.HasValue)
            q = q.Where(x => x.Details.Any(d => d.ApprDTime != null && d.ApprDTime >= f.ApprDTimeFrom.Value.Date));
        if (f.ApprDTimeTo.HasValue)
            q = q.Where(x => x.Details.Any(d => d.ApprDTime != null && d.ApprDTime < f.ApprDTimeTo.Value.Date.AddDays(1)));
        if (f.FGFormDateFrom.HasValue)
            q = q.Where(x => x.Details.Any(d => d.Mv_FGFormDate != null && d.Mv_FGFormDate >= f.FGFormDateFrom.Value.Date));
        if (f.FGFormDateTo.HasValue)
            q = q.Where(x => x.Details.Any(d => d.Mv_FGFormDate != null && d.Mv_FGFormDate < f.FGFormDateTo.Value.Date.AddDays(1)));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<MMSQCDocReq>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<MMSQCDocReq?> GetByIdAsync(int id)
        => await db.MMSQCDocReqs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<MMSQCDocReq?> GetByDocReqNoAsync(string docReqNo)
    {
        if (string.IsNullOrWhiteSpace(docReqNo))
            throw new CarDomainException("ErridNDMSSales.MMSQCDocReq_GetHQByDocReqNo_DocReqNoNullOrEmpty", "Số đề nghị giao HS QC không được rỗng.");
        var key = docReqNo.Trim();
        return await db.MMSQCDocReqs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.DocReqNo == key);
    }

    public async Task<MMSQCDocReq> CreateHQAsync(MMSQCDocReqCreateReq req, string user)
    {
        var docReqNo = string.IsNullOrWhiteSpace(req.DocReqNo)
            ? $"QC-DOC-{DateTime.Now:yyMMdd}-{await db.MMSQCDocReqs.CountAsync() + 1:D3}"
            : req.DocReqNo.Trim();
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Approve_HQ_arrobjDSDataNull", "Danh sách VIN đề nghị giao hồ sơ QC không được rỗng.");

        if (await db.MMSQCDocReqs.AsNoTracking().AnyAsync(x => x.DocReqNo == docReqNo))
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReq_Get_HQ", $"Số đề nghị '{docReqNo}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var details = new List<MMSQCDocReqDtl>();

        foreach (var d in req.Details)
        {
            var vin = (d.VIN ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(vin) || !seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReq_Get_HQ", $"VIN '{vin}' rỗng hoặc trùng lặp.", 409);

            var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
            details.Add(new MMSQCDocReqDtl
            {
                DocReqNo = docReqNo,
                VIN = vin,
                VINReal = string.IsNullOrWhiteSpace(d.VINReal) ? vin : d.VINReal.Trim().ToUpperInvariant(),
                Mv_VinReal = string.IsNullOrWhiteSpace(d.VINReal) ? vin : d.VINReal.Trim().ToUpperInvariant(),
                DocDeliverTypeCode = string.IsNullOrWhiteSpace(d.DocDeliverTypeCode) ? MMSQCDocReqConst.DocDeliverType.Normal : d.DocDeliverTypeCode.Trim().ToUpperInvariant(),
                CreateDTime = now,
                CreateBy = user,
                DocReqDtlStatus = MMSQCDocReqConst.Status.Pending,
                Mv_ModelCode = d.Mv_ModelCode?.Trim() ?? carVin?.ModelCode,
                Mv_SpecCode = d.Mv_SpecCode?.Trim() ?? carVin?.SpecCode,
                Mv_ColorCode = d.Mv_ColorCode?.Trim() ?? carVin?.ColorCode,
                Mv_EngineNo = d.Mv_EngineNo?.Trim() ?? carVin?.EngineNo,
                Mv_OriginNo = d.Mv_OriginNo?.Trim(),
                Mv_FGFormNo = d.Mv_FGFormNo?.Trim(),
                Mv_FGFormDate = d.Mv_FGFormDate,
                Mv_QCNo = d.Mv_QCNo?.Trim(),
                Mv_IssuedDate = d.Mv_IssuedDate,
                Mv_ClearanceFormNo = d.Mv_ClearanceFormNo?.Trim(),
                Mv_ClearanceFormDate = d.Mv_ClearanceFormDate,
                Mv_PDIDate = d.Mv_PDIDate,
                Mv_OrderNo = d.Mv_OrderNo?.Trim(),
                Mv_OrdMonth = d.Mv_OrdMonth?.Trim(),
                SpecDescription = d.SpecDescription?.Trim(),
                Vin_Color_VN_Combined = d.Vin_Color_VN_Combined?.Trim(),
                Mv_FlagChangedFGFormNo = "0",
                Mv_AvailDocStatus = "1",
                Remark = d.Remark?.Trim(),
                LogLUDTime = now,
                LogLUBy = user
            });
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new MMSQCDocReq
            {
                DocReqNo = docReqNo,
                CreateDTime = now,
                CreateBy = user,
                DocReqStatus = MMSQCDocReqConst.Status.Pending,
                Remark = req.Remark?.Trim(),
                LogLUDTime = now,
                LogLUBy = user,
                Details = details
            };
            db.MMSQCDocReqs.Add(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByDocReqNoAsync(docReqNo))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<MMSQCDocReq> ApproveDtlHQAsync(string docReqNo, List<string> vins, string user)
    {
        if (string.IsNullOrWhiteSpace(docReqNo))
            throw new CarDomainException("ErridNDMSSales.MMSQCDocReq_GetHQByDocReqNo_DocReqNoNullOrEmpty", "Số đề nghị giao HS QC không được rỗng.");
        if (vins == null || vins.Count == 0)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Approve_HQ_arrobjDSDataNull", "Danh sách VIN cần duyệt không được rỗng.");

        var key = docReqNo.Trim();
        var entity = await db.MMSQCDocReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.DocReqNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReq_Get_HQ", $"Không tìm thấy đề nghị giao HS QC '{key}'.", 404);

        var targetSet = vins.Select(v => v.Trim().ToUpperInvariant()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var targets = entity.Details.Where(d => targetSet.Contains(d.VIN)).ToList();
        if (targets.Count == 0)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Approve_HQ", "Không tìm thấy VIN hợp lệ để duyệt trong đề nghị.", 404);
        if (targets.Any(t => t.DocReqDtlStatus != MMSQCDocReqConst.Status.Pending))
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Approve_HQ", "Chỉ được duyệt các chi tiết đang ở trạng thái P.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            foreach (var d in targets)
            {
                d.DocReqDtlStatus = MMSQCDocReqConst.Status.Approved;
                d.ApprDTime = now;
                d.ApprBy = user;
                d.LogLUDTime = now;
                d.LogLUBy = user;
            }

            if (entity.Details.All(d => d.DocReqDtlStatus == MMSQCDocReqConst.Status.Approved))
            {
                entity.DocReqStatus = MMSQCDocReqConst.Status.Approved;
                entity.ApprDTime = now;
                entity.ApprBy = user;
            }
            entity.LUDTime = now;
            entity.LUBy = user;
            entity.LogLUDTime = now;
            entity.LogLUBy = user;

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

    public async Task<MMSQCDocReq> CancelDtlHQAsync(string docReqNo, List<string> vins, string user)
    {
        if (string.IsNullOrWhiteSpace(docReqNo))
            throw new CarDomainException("ErridNDMSSales.MMSQCDocReq_GetHQByDocReqNo_DocReqNoNullOrEmpty", "Số đề nghị giao HS QC không được rỗng.");
        if (vins == null || vins.Count == 0)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Cancel_HQ_arrobjDSDataNull", "Danh sách VIN cần hủy không được rỗng.");

        var key = docReqNo.Trim();
        var entity = await db.MMSQCDocReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.DocReqNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReq_Get_HQ", $"Không tìm thấy đề nghị giao HS QC '{key}'.", 404);

        var targetSet = vins.Select(v => v.Trim().ToUpperInvariant()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var targets = entity.Details.Where(d => targetSet.Contains(d.VIN)).ToList();
        if (targets.Count == 0)
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Cancel_HQ", "Không tìm thấy VIN hợp lệ để hủy trong đề nghị.", 404);
        if (targets.Any(t => t.DocReqDtlStatus == MMSQCDocReqConst.Status.Cancel))
            throw new CarDomainException("ErridNDMSSales.MMS_QC_DocReqDtl_Cancel_HQ", "Chi tiết đã ở trạng thái hủy (C).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            foreach (var d in targets)
            {
                d.DocReqDtlStatus = MMSQCDocReqConst.Status.Cancel;
                d.LogLUDTime = now;
                d.LogLUBy = user;
            }

            if (entity.Details.All(d => d.DocReqDtlStatus == MMSQCDocReqConst.Status.Cancel))
                entity.DocReqStatus = MMSQCDocReqConst.Status.Cancel;

            entity.LUDTime = now;
            entity.LUBy = user;
            entity.LogLUDTime = now;
            entity.LogLUBy = user;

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

    public async Task<byte[]> ExportExcelAsync(MMSQCDocReqSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchHQAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("MMS_QC_DocReq");
        string[] headers = ["DocReqNo", "CreateDTime", "CreateBy", "DocReqStatus", "ApprDTime", "ApprBy", "Remark", "VINCount"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.DocReqNo;
            ws.Cells[r + 2, 2].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r + 2, 3].Value = x.CreateBy ?? "";
            ws.Cells[r + 2, 4].Value = x.DocReqStatus;
            ws.Cells[r + 2, 5].Value = x.ApprDTime?.ToString("yyyy-MM-dd HH:mm") ?? "";
            ws.Cells[r + 2, 6].Value = x.ApprBy ?? "";
            ws.Cells[r + 2, 7].Value = x.Remark ?? "";
            ws.Cells[r + 2, 8].Value = x.Details.Count;
        }
        return pkg.GetAsByteArray();
    }
}
