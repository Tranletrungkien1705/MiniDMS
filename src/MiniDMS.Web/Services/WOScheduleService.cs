using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm WO_Schedule — port 1:1 WOScheduleController.Search.</summary>
public class WOScheduleSearchFilter
{
    public string? CreatedDateFrom { get; set; }
    public string? CreatedDateTo { get; set; }
    public string? WorkOrderNo { get; set; } // LIKE
    public string? SpecCode { get; set; } // LIKE
    public string? ModelCode { get; set; } // LIKE
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class WOSchedulePlanDateInput
{
    public string PlanDate { get; set; } = "";
    public int QtyPlan { get; set; }
}

public class WOScheduleDetailInput
{
    public string WorkOrderNo { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public int QtyOrder { get; set; }
    public int QtyProduct { get; set; }
    public int QtyRemain { get; set; }
    public int QtyCurrProduct { get; set; }
    public int QtyCurrEstimate { get; set; }
    public int QtyCurrTotal { get; set; }
    public int QtyCFOrder { get; set; }
    public int QtyRemainOrder { get; set; }
    public List<WOSchedulePlanDateInput> PlanDates { get; set; } = [];
}

public class WOScheduleCreateReq
{
    public string CreatedDate { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
    public string? FilePath { get; set; }
    public string? Remark { get; set; }
    public List<WOScheduleDetailInput> Details { get; set; } = [];
}

public class WOScheduleUpdateReq
{
    public string? FilePath { get; set; }
    public string? Remark { get; set; }
    public List<WOScheduleDetailInput>? Details { get; set; }
}

public interface IWOScheduleService
{
    Task<PagedResult<WOSchedule>> SearchAsync(WOScheduleSearchFilter filter);
    Task<WOSchedule?> GetByIdAsync(int id);
    Task<WOSchedule?> GetByDateAsync(string createdDate);
    Task<WOSchedule> CreateHQAsync(WOScheduleCreateReq req, string user);
    Task<WOSchedule> UpdateHQAsync(string createdDate, WOScheduleUpdateReq req, string user);
    Task DeleteHQAsync(string createdDate, string user);
    Task<byte[]> ExportExcelAsync(WOScheduleSearchFilter filter);
}

public class WOScheduleService(AppDbContext db) : IWOScheduleService
{
    static WOScheduleService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<WOSchedule>> SearchAsync(WOScheduleSearchFilter f)
    {
        var q = db.WOSchedules.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.DetailDates)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.CreatedDateFrom))
        {
            var df = f.CreatedDateFrom.Trim();
            q = q.Where(x => string.Compare(x.CreatedDate, df) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.CreatedDateTo))
        {
            var dt = f.CreatedDateTo.Trim();
            q = q.Where(x => string.Compare(x.CreatedDate, dt) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.WorkOrderNo))
        {
            var pat = LikePat(f.WorkOrderNo);
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.WorkOrderNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pat = LikePat(f.SpecCode);
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.SpecCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = LikePat(f.ModelCode);
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.ModelCode, pat, "\\")));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreatedDate)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<WOSchedule>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<WOSchedule?> GetByIdAsync(int id)
        => await db.WOSchedules.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.DetailDates)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<WOSchedule?> GetByDateAsync(string createdDate)
    {
        var d = (createdDate ?? "").Trim();
        return await db.WOSchedules.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.DetailDates)
            .FirstOrDefaultAsync(x => x.CreatedDate == d);
    }

    public async Task<WOSchedule> CreateHQAsync(WOScheduleCreateReq req, string user)
    {
        var createdDate = string.IsNullOrWhiteSpace(req.CreatedDate) ? DateTime.Today.ToString("yyyy-MM-dd") : req.CreatedDate.Trim();
        var details = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.WorkOrderNo) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();

        if (details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.WO_Schedule_Create_HQ_DetailTblInvalid", "Danh sách chi tiết Work Order không được rỗng.");

        if (await db.WOSchedules.AsNoTracking().AnyAsync(x => x.CreatedDate == createdDate))
            throw new CarDomainException("ErridNDMSSales.WO_Schedule_Create_HQ_DataExisting", $"Kế hoạch Work Order ngày '{createdDate}' đã tồn tại.", 409);

        var dupKeys = details.GroupBy(d => $"{d.WorkOrderNo.Trim()}|{d.SpecCode.Trim()}|{d.ColorCode.Trim()}", StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(g => g.Count() > 1);
        if (dupKeys != null)
            throw new CarDomainException("ErridNDMSSales.WO_Schedule_Add_InputDuplicateKeyDetail", $"Trùng khóa chi tiết '{dupKeys.Key}'.", 409);

        foreach (var d in details)
        {
            if (d.QtyOrder < 0)
                throw new CarDomainException("ErridNDMSSales.WO_Schedule_Add_InvalidQtyOrder", $"QtyOrder không hợp lệ cho '{d.WorkOrderNo}'.");
            if (d.PlanDates == null || d.PlanDates.Count == 0)
                throw new CarDomainException("ErridNDMSSales.WO_Schedule_Create_HQ_PlanDateTblInvalid", $"Chi tiết '{d.WorkOrderNo}/{d.SpecCode}' phải có ít nhất 1 ngày kế hoạch (PlanDate).");
        }

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var header = new WOSchedule
            {
                CreatedDate = createdDate,
                CreatedBy = user,
                FilePath = req.FilePath?.Trim(),
                Remark = req.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };
            foreach (var d in details)
            {
                var wo = d.WorkOrderNo.Trim();
                var spec = d.SpecCode.Trim();
                var model = string.IsNullOrWhiteSpace(d.ModelCode) ? spec : d.ModelCode.Trim();
                var color = string.IsNullOrWhiteSpace(d.ColorCode) ? "STD" : d.ColorCode.Trim();
                header.Details.Add(new WOScheduleDetail
                {
                    CreatedDate = createdDate,
                    WorkOrderNo = wo,
                    SpecCode = spec,
                    ModelCode = model,
                    ColorCode = color,
                    QtyOrder = d.QtyOrder,
                    QtyProduct = d.QtyProduct,
                    QtyRemain = d.QtyRemain,
                    QtyCurrProduct = d.QtyCurrProduct,
                    QtyCurrEstimate = d.QtyCurrEstimate,
                    QtyCurrTotal = d.QtyCurrTotal > 0 ? d.QtyCurrTotal : d.QtyCurrProduct + d.QtyCurrEstimate,
                    QtyCFOrder = d.QtyCFOrder,
                    QtyRemainOrder = d.QtyRemainOrder
                });
                foreach (var pd in d.PlanDates.Where(p => !string.IsNullOrWhiteSpace(p.PlanDate)))
                {
                    header.DetailDates.Add(new WOScheduleDetailDate
                    {
                        CreatedDate = createdDate,
                        WorkOrderNo = wo,
                        SpecCode = spec,
                        ModelCode = model,
                        ColorCode = color,
                        PlanDate = pd.PlanDate.Trim(),
                        QtyPlan = pd.QtyPlan
                    });
                }
            }

            db.WOSchedules.Add(header);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return header;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<WOSchedule> UpdateHQAsync(string createdDate, WOScheduleUpdateReq req, string user)
    {
        var dStr = (createdDate ?? "").Trim();
        var header = await db.WOSchedules
            .Include(x => x.Details)
            .Include(x => x.DetailDates)
            .FirstOrDefaultAsync(x => x.CreatedDate == dStr);
        if (header == null)
            throw new CarDomainException("ErridNDMSSales.WO_Schedule_CheckDB_NoExist", $"Không tìm thấy kế hoạch ngày '{dStr}'.", 404);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.FilePath != null) header.FilePath = req.FilePath.Trim();
            if (req.Remark != null) header.Remark = req.Remark.Trim();
            if (req.Details != null && req.Details.Count > 0)
            {
                var validDetails = req.Details.Where(x => !string.IsNullOrWhiteSpace(x.WorkOrderNo) && !string.IsNullOrWhiteSpace(x.SpecCode)).ToList();
                var dupKeys = validDetails.GroupBy(d => $"{d.WorkOrderNo.Trim()}|{d.SpecCode.Trim()}|{(string.IsNullOrWhiteSpace(d.ColorCode) ? "STD" : d.ColorCode.Trim())}", StringComparer.OrdinalIgnoreCase)
                    .FirstOrDefault(g => g.Count() > 1);
                if (dupKeys != null)
                    throw new CarDomainException("ErridNDMSSales.WO_Schedule_Add_InputDuplicateKeyDetail", $"Trùng khóa chi tiết '{dupKeys.Key}'.", 409);
                foreach (var d in validDetails)
                {
                    if (d.QtyOrder < 0)
                        throw new CarDomainException("ErridNDMSSales.WO_Schedule_Add_InvalidQtyOrder", $"QtyOrder không hợp lệ cho '{d.WorkOrderNo}'.");
                }

                var prevPlanDates = header.DetailDates.ToList();
                db.WOScheduleDetails.RemoveRange(header.Details);
                db.WOScheduleDetailDates.RemoveRange(header.DetailDates);
                header.Details.Clear();
                header.DetailDates.Clear();
                foreach (var d in validDetails)
                {
                    var wo = d.WorkOrderNo.Trim();
                    var spec = d.SpecCode.Trim();
                    var model = string.IsNullOrWhiteSpace(d.ModelCode) ? spec : d.ModelCode.Trim();
                    var color = string.IsNullOrWhiteSpace(d.ColorCode) ? "STD" : d.ColorCode.Trim();
                    header.Details.Add(new WOScheduleDetail
                    {
                        WOScheduleId = header.Id,
                        CreatedDate = header.CreatedDate,
                        WorkOrderNo = wo,
                        SpecCode = spec,
                        ModelCode = model,
                        ColorCode = color,
                        QtyOrder = d.QtyOrder,
                        QtyProduct = d.QtyProduct,
                        QtyRemain = d.QtyRemain,
                        QtyCurrProduct = d.QtyCurrProduct,
                        QtyCurrEstimate = d.QtyCurrEstimate,
                        QtyCurrTotal = d.QtyCurrTotal > 0 ? d.QtyCurrTotal : d.QtyCurrProduct + d.QtyCurrEstimate,
                        QtyCFOrder = d.QtyCFOrder,
                        QtyRemainOrder = d.QtyRemainOrder
                    });
                    if (d.PlanDates != null && d.PlanDates.Count > 0)
                    {
                        foreach (var pd in d.PlanDates.Where(p => !string.IsNullOrWhiteSpace(p.PlanDate)))
                        {
                            header.DetailDates.Add(new WOScheduleDetailDate
                            {
                                WOScheduleId = header.Id,
                                CreatedDate = header.CreatedDate,
                                WorkOrderNo = wo,
                                SpecCode = spec,
                                ModelCode = model,
                                ColorCode = color,
                                PlanDate = pd.PlanDate.Trim(),
                                QtyPlan = pd.QtyPlan
                            });
                        }
                    }
                    else
                    {
                        // Anti-wipe: giữ lại DetailDates cũ nếu caller không gửi PlanDates
                        foreach (var oldPd in prevPlanDates.Where(p => p.WorkOrderNo == wo && p.SpecCode == spec && p.ColorCode == color))
                        {
                            header.DetailDates.Add(new WOScheduleDetailDate
                            {
                                WOScheduleId = header.Id,
                                CreatedDate = header.CreatedDate,
                                WorkOrderNo = oldPd.WorkOrderNo,
                                SpecCode = oldPd.SpecCode,
                                ModelCode = oldPd.ModelCode,
                                ColorCode = oldPd.ColorCode,
                                PlanDate = oldPd.PlanDate,
                                QtyPlan = oldPd.QtyPlan
                            });
                        }
                    }
                }
            }
            header.LogLUDateTime = now;
            header.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return header;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteHQAsync(string createdDate, string user)
    {
        var dStr = (createdDate ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dStr))
            throw new CarDomainException("ErridNDMSSales.WOSchedule_Delete_CreatedDateNullOrEmpty", "Ngày lập kế hoạch CreatedDate không được rỗng.");

        var header = await db.WOSchedules
            .Include(x => x.Details)
            .Include(x => x.DetailDates)
            .FirstOrDefaultAsync(x => x.CreatedDate == dStr);
        if (header == null)
            throw new CarDomainException("ErridNDMSSales.WO_Schedule_CheckDB_NoExist", $"Không tìm thấy kế hoạch ngày '{dStr}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.WOSchedules.Remove(header);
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

    public async Task<byte[]> ExportExcelAsync(WOScheduleSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("WO_ScheduleDetail");
        string[] headers = ["STT", "CreatedDate", "WorkOrderNo", "ModelCode", "SpecCode", "ColorCode", "QtyOrder", "QtyProduct", "QtyRemain", "QtyCFOrder"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var h in data.Items)
        {
            foreach (var d in h.Details)
            {
                ws.Cells[r, 1].Value = r - 1;
                ws.Cells[r, 2].Value = d.CreatedDate;
                ws.Cells[r, 3].Value = d.WorkOrderNo;
                ws.Cells[r, 4].Value = d.ModelCode;
                ws.Cells[r, 5].Value = d.SpecCode;
                ws.Cells[r, 6].Value = d.ColorCode;
                ws.Cells[r, 7].Value = d.QtyOrder;
                ws.Cells[r, 8].Value = d.QtyProduct;
                ws.Cells[r, 9].Value = d.QtyRemain;
                ws.Cells[r, 10].Value = d.QtyCFOrder;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
