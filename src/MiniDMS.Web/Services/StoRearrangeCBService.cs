using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Sto_RearrangeCB — port 1:1 StoRearrangeCBController.Search.</summary>
public class StoRearrangeCBSearchFilter
{
    public string? StoRearCBNo { get; set; } // LIKE
    public string? RearCBStatus { get; set; } // IN (comma-separated)
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? VIN { get; set; } // LIKE
    public DateTime? InspectionDateFrom { get; set; }
    public DateTime? InspectionDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoRearrangeCBDtlInput
{
    public string VIN { get; set; } = "";
    public string CBReqNo { get; set; } = "";
    public string? StorageCodeFrom { get; set; }
    public string StorageCodeTo { get; set; } = "";
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public string? LoaiThung { get; set; }
    public string? TypeCB { get; set; }
    public DateTime? InspectionDate { get; set; }
    public string? Remark { get; set; }
}

public class StoRearrangeCBCreateReq
{
    public string? StoRearCBNo { get; set; }
    public string? Remark { get; set; }
    public List<StoRearrangeCBDtlInput> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần chi tiết Sto_RearrangeCBDetail (nullable chống wipe).</summary>
public class StoRearrangeCBDetailUpdateReq
{
    public string VIN { get; set; } = "";
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public DateTime? InspectionDate { get; set; }
    public string? LoaiThung { get; set; }
    public string? TypeCB { get; set; }
    public string? Remark { get; set; }
}

public interface IStoRearrangeCBService
{
    Task<PagedResult<StoRearrangeCB>> SearchAsync(StoRearrangeCBSearchFilter filter);
    Task<StoRearrangeCB?> GetByIdAsync(int id);
    Task<StoRearrangeCB?> GetByNoAsync(string stoRearCBNo);
    Task<string> GetSeqAsync();
    Task<StoRearrangeCB> CreateHQAsync(StoRearrangeCBCreateReq req, string user);
    Task<StoRearrangeCBDetail> DetailUpdateHQAsync(string stoRearCBNo, StoRearrangeCBDetailUpdateReq req, string user);
    Task<StoRearrangeCB> ApproveHQAsync(string stoRearCBNo, string user);
    Task<StoRearrangeCB> RejectHQAsync(string stoRearCBNo, string? remark, string user);
    Task<byte[]> ExportExcelAsync(StoRearrangeCBSearchFilter filter);
}

public class StoRearrangeCBService(AppDbContext db) : IStoRearrangeCBService
{
    static StoRearrangeCBService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<StoRearrangeCB>> SearchAsync(StoRearrangeCBSearchFilter f)
    {
        var q = db.StoRearrangeCBs.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.StoRearCBNo))
        {
            var pat = $"%{f.StoRearCBNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.StoRearCBNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.RearCBStatus))
        {
            var statuses = f.RearCBStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.RearCBStatus));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat)));
        }
        if (f.InspectionDateFrom.HasValue)
            q = q.Where(x => x.Details.Any(d => d.InspectionDate.HasValue && d.InspectionDate.Value >= f.InspectionDateFrom.Value.Date));
        if (f.InspectionDateTo.HasValue)
            q = q.Where(x => x.Details.Any(d => d.InspectionDate.HasValue && d.InspectionDate.Value <= f.InspectionDateTo.Value.Date.AddDays(1).AddTicks(-1)));

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<StoRearrangeCB>(items, total, pageIndex, pageSize);
    }

    public Task<StoRearrangeCB?> GetByIdAsync(int id)
        => db.StoRearrangeCBs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<StoRearrangeCB?> GetByNoAsync(string stoRearCBNo)
    {
        var key = stoRearCBNo.Trim();
        return db.StoRearrangeCBs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.StoRearCBNo == key);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DCB";
        var existing = await db.StoRearrangeCBs.AsNoTracking()
            .Where(x => EF.Functions.Like(x.StoRearCBNo, $"{prefix}%"))
            .Select(x => x.StoRearCBNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<StoRearrangeCB> CreateHQAsync(StoRearrangeCBCreateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.StoRearCBNo))
            throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_InvalidStoRearCBNo", "Số lệnh điều chuyển đóng thùng (StoRearCBNo) không được rỗng.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_TableDetailBeBlank", "Danh sách chi tiết xe (Sto_RearrangeCBDetail) không được rỗng.");

        var no = req.StoRearCBNo.Trim();
        if (await db.StoRearrangeCBs.AnyAsync(x => x.StoRearCBNo == no))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageRearCBFound", $"Số lệnh '{no}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var seenVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? firstStorageTo = null;
        var details = new List<StoRearrangeCBDetail>();

        foreach (var item in req.Details)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            var cbReqNo = (item.CBReqNo ?? "").Trim();
            var stoTo = (item.StorageCodeTo ?? "").Trim();

            if (string.IsNullOrWhiteSpace(cbReqNo))
                throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_InvalidCBReqNo", $"Số yêu cầu đóng thùng (CBReqNo) cho VIN '{vin}' không được rỗng.");
            if (string.IsNullOrWhiteSpace(stoTo))
                throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_InvalidStorageCodeTo", $"Kho đến đóng thùng (StorageCodeTo) cho VIN '{vin}' không được rỗng.");
            if (firstStorageTo == null) firstStorageTo = stoTo;
            else if (!string.Equals(firstStorageTo, stoTo, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_StorageCodeToInvalid", "Các xe trong cùng lệnh điều chuyển đóng thùng phải cùng một kho đến (StorageCodeTo).");
            if (!seenVins.Add(vin))
                throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_DuplicateKeyDetail", $"VIN '{vin}' bị trùng lặp trong lệnh điều chuyển đóng thùng.");
            if (item.ExpectedStartDate.HasValue && item.ExpectedEndDate.HasValue && item.ExpectedStartDate.Value.Date > item.ExpectedEndDate.Value.Date)
                throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_InvalidRearrangeEndDate", $"Ngày dự kiến giao xe phải lớn hơn hoặc bằng ngày vận tải (VIN '{vin}').");

            // Kiểm tra xung đột nếu VIN đang trong lệnh điều chuyển đóng thùng khác chưa kết thúc (P/A)
            var activeOther = await db.StoRearrangeCBDetails.AsNoTracking()
                .FirstOrDefaultAsync(d => d.VIN == vin && (d.RearCBDtlStatus == StoRearrangeCBConst.Status.Pending || d.RearCBDtlStatus == StoRearrangeCBConst.Status.Approved));
            if (activeOther != null)
                throw new CarDomainException("ErridNDMSSales.StorageRearCBCreate_ExistAnotherStoRearCBNo", $"VIN '{vin}' đang nằm trong lệnh điều chuyển đóng thùng '{activeOther.StoRearCBNo}'.", 409);

            var cbDtl = await db.StoCBReqDetails.AsNoTracking().FirstOrDefaultAsync(d => d.CBReqNo == cbReqNo && d.VIN == vin);
            if (cbDtl == null || cbDtl.CBReqDtlStatus != StoCBReqConst.Status.Approved)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqDtlStatusNotMatched", $"Yêu cầu đóng thùng '{cbReqNo}' cho VIN '{vin}' chưa tồn tại hoặc chưa ở trạng thái duyệt (A).", 409);
            var vinEntity = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);

            details.Add(new StoRearrangeCBDetail
            {
                StoRearCBNo = no,
                VIN = vin,
                CBReqNo = cbReqNo,
                StorageCodeFrom = item.StorageCodeFrom?.Trim() ?? cbDtl?.StorageCodeFrom ?? vinEntity?.StorageCodeCurrent ?? "KHO-NB",
                StorageCodeTo = stoTo,
                ExpectedStartDate = item.ExpectedStartDate ?? DateTime.Today,
                ExpectedEndDate = item.ExpectedEndDate ?? DateTime.Today.AddDays(2),
                ModelCode = vinEntity?.ModelCode ?? cbDtl?.ModelCode,
                ColorCode = vinEntity?.ColorCode ?? cbDtl?.ColorCode,
                EngineNo = vinEntity?.EngineNo ?? cbDtl?.EngineNo,
                SpecCode = vinEntity?.SpecCode ?? cbDtl?.SpecCode,
                ActualSpec = vinEntity?.ActualSpec ?? cbDtl?.ActualSpec,
                SerialNo = vinEntity?.SerialNo ?? cbDtl?.SerialNo,
                LoaiThung = item.LoaiThung?.Trim() ?? cbDtl?.LoaiThung,
                TypeCB = item.TypeCB?.Trim() ?? "CHO-DONG-THUNG",
                InspectionDate = item.InspectionDate,
                RearCBDtlStatus = StoRearrangeCBConst.Status.Pending,
                Remark = item.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new StoRearrangeCB
            {
                StoRearCBNo = no,
                Remark = req.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                RearCBStatus = StoRearrangeCBConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.StoRearrangeCBs.Add(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByNoAsync(no))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<StoRearrangeCBDetail> DetailUpdateHQAsync(string stoRearCBNo, StoRearrangeCBDetailUpdateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(stoRearCBNo) || string.IsNullOrWhiteSpace(req.VIN))
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeCB_DetailUpdate_InvalidInput", "Số lệnh và VIN không được rỗng.");

        var no = stoRearCBNo.Trim();
        var vin = req.VIN.Trim().ToUpperInvariant();
        var dtl = await db.StoRearrangeCBDetails.FirstOrDefaultAsync(d => d.StoRearCBNo == no && d.VIN == vin);
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeCB_DetailUpdate_DetailNotFound", $"Không tìm thấy chi tiết VIN '{vin}' trong lệnh '{no}'.", 404);

        var headerStatus = await db.StoRearrangeCBs.AsNoTracking()
            .Where(x => x.StoRearCBNo == no).Select(x => x.RearCBStatus).FirstOrDefaultAsync();
        if (headerStatus != StoRearrangeCBConst.Status.Pending || dtl.RearCBDtlStatus != StoRearrangeCBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeCB_DetailUpdate_InvalidStatus", $"Lệnh '{no}' đang ở trạng thái '{headerStatus}', chỉ được sửa dòng chi tiết khi lệnh còn ở trạng thái Nháp/Mới (P).", 409);

        var start = req.ExpectedStartDate ?? dtl.ExpectedStartDate;
        var end = req.ExpectedEndDate ?? dtl.ExpectedEndDate;
        if (start.HasValue && end.HasValue && start.Value.Date > end.Value.Date)
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeCB_DetailUpdate_InvalidExpectedEndDate", "ExpectedStartDate không được lớn hơn ExpectedEndDate.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.ExpectedStartDate.HasValue) dtl.ExpectedStartDate = req.ExpectedStartDate;
            if (req.ExpectedEndDate.HasValue) dtl.ExpectedEndDate = req.ExpectedEndDate;
            if (req.InspectionDate.HasValue) dtl.InspectionDate = req.InspectionDate;
            if (req.LoaiThung != null) dtl.LoaiThung = req.LoaiThung.Trim();
            if (req.TypeCB != null) dtl.TypeCB = req.TypeCB.Trim();
            if (req.Remark != null) dtl.Remark = req.Remark.Trim();

            dtl.LogLUDateTime = DateTime.UtcNow;
            dtl.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return dtl;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<StoRearrangeCB> ApproveHQAsync(string stoRearCBNo, string user)
    {
        var key = stoRearCBNo.Trim();
        var entity = await db.StoRearrangeCBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.StoRearCBNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStoRearCBNotFound", $"Không tìm thấy lệnh điều chuyển đóng thùng '{key}'.", 404);
        if (entity.RearCBStatus != StoRearrangeCBConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RearCBStatusNotMatched", $"Chỉ được duyệt lệnh ở trạng thái P (hiện tại '{entity.RearCBStatus}').", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.RearCBStatus = StoRearrangeCBConst.Status.Approved;
            entity.ApprovedDate = now;
            entity.ApprovedBy = user;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            foreach (var d in entity.Details)
            {
                d.RearCBDtlStatus = StoRearrangeCBConst.Status.Approved;
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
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

    public async Task<StoRearrangeCB> RejectHQAsync(string stoRearCBNo, string? remark, string user)
    {
        var key = stoRearCBNo.Trim();
        var entity = await db.StoRearrangeCBs.Include(x => x.Details).FirstOrDefaultAsync(x => x.StoRearCBNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStoRearCBNotFound", $"Không tìm thấy lệnh điều chuyển đóng thùng '{key}'.", 404);
        if (entity.RearCBStatus == StoRearrangeCBConst.Status.Rejected)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RearCBStatusNotMatched", $"Lệnh '{key}' đã bị từ chối trước đó.", 409);

        var hasActiveYcvt = await db.StoTranspReqDetails.AsNoTracking().AnyAsync(t =>
            t.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB
            && t.RefOrdNo == key
            && t.TranspReqDtlStatus != StoTranspReqConst.Status.Rejected
            && t.TranspReqDtlStatus != StoTranspReqConst.Status.Cancel);
        if (hasActiveYcvt)
            throw new CarDomainException("ErridNDMSSales.StorageRearCBApprove_ExistSto_TranspReq", $"Lệnh '{key}' đã phát sinh YCVT đóng thùng chưa hủy/từ chối.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.RearCBStatus = StoRearrangeCBConst.Status.Rejected;
            if (!string.IsNullOrWhiteSpace(remark)) entity.Remark = remark.Trim();
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            foreach (var d in entity.Details)
            {
                d.RearCBDtlStatus = StoRearrangeCBConst.Status.Rejected;
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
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

    public async Task<byte[]> ExportExcelAsync(StoRearrangeCBSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_RearrangeCB");
        var headers = new[] { "Số lệnh", "Trạng thái", "Ngày tạo", "Ngày duyệt", "VIN", "Số YC ĐT", "Kho xuất", "Kho đến", "Loại thùng", "Ngày VT DK", "Ngày giao DK" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            foreach (var d in item.Details)
            {
                ws.Cells[row, 1].Value = item.StoRearCBNo;
                ws.Cells[row, 2].Value = item.RearCBStatus;
                ws.Cells[row, 3].Value = item.CreatedDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 4].Value = item.ApprovedDate?.ToString("yyyy-MM-dd");
                ws.Cells[row, 5].Value = d.VIN;
                ws.Cells[row, 6].Value = d.CBReqNo;
                ws.Cells[row, 7].Value = d.StorageCodeFrom;
                ws.Cells[row, 8].Value = d.StorageCodeTo;
                ws.Cells[row, 9].Value = d.LoaiThung;
                ws.Cells[row, 10].Value = d.ExpectedStartDate?.ToString("yyyy-MM-dd");
                ws.Cells[row, 11].Value = d.ExpectedEndDate?.ToString("yyyy-MM-dd");
                row++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
