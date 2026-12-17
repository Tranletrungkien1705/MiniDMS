using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Sto_StorageRearrange — port 1:1 StoStorageRearrangeController.Search.</summary>
public class StoStorageRearrangeSearchFilter
{
    public string? StorageRearrangeNo { get; set; }
    public string? RearrangeStatus { get; set; } // IN (comma-separated)
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? VIN { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoStorageRearrangeCreateReq
{
    public string? StorageRearrangeNo { get; set; }
    public string? Remark { get; set; }
    public List<StoStorageRearrangeDtlInput> Details { get; set; } = [];
}

public class StoStorageRearrangeUpdateReq
{
    public string? Remark { get; set; }
    public List<StoStorageRearrangeDtlInput>? Details { get; set; }
}

public class StoStorageRearrangeDtlInput
{
    public string VIN { get; set; } = "";
    public string? StorageCodeFrom { get; set; }
    public string StorageCodeTo { get; set; } = "";
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public string? Remark { get; set; }
}

public interface IStoStorageRearrangeService
{
    Task<PagedResult<StoStorageRearrange>> SearchAsync(StoStorageRearrangeSearchFilter filter);
    Task<StoStorageRearrange?> GetByIdAsync(int id);
    Task<StoStorageRearrange?> GetByNoAsync(string storageRearrangeNo);
    Task<string> GetSeqAsync();
    Task<StoStorageRearrange> CreateHQAsync(StoStorageRearrangeCreateReq req, string user);
    Task<StoStorageRearrange> DetailUpdateHQAsync(string storageRearrangeNo, StoStorageRearrangeUpdateReq req, string user);
    Task<StoStorageRearrange> Approve1HQAsync(string storageRearrangeNo, bool reject, string? remark, string user);
    Task<StoStorageRearrange> Approve2HQAsync(string storageRearrangeNo, bool rejectToPending, string? remark, string user);
    Task<byte[]> ExportExcelAsync(StoStorageRearrangeSearchFilter filter);
}

public class StoStorageRearrangeService(AppDbContext db) : IStoStorageRearrangeService
{
    static StoStorageRearrangeService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<StoStorageRearrange>> SearchAsync(StoStorageRearrangeSearchFilter f)
    {
        var q = db.StoStorageRearranges.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.StorageRearrangeNo))
        {
            var pat = $"%{f.StorageRearrangeNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.StorageRearrangeNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.RearrangeStatus))
        {
            var statuses = f.RearrangeStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.RearrangeStatus));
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

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<StoStorageRearrange>(items, total, idx, size);
    }

    public Task<StoStorageRearrange?> GetByIdAsync(int id)
        => db.StoStorageRearranges.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<StoStorageRearrange?> GetByNoAsync(string storageRearrangeNo)
    {
        var k = (storageRearrangeNo ?? "").Trim();
        return db.StoStorageRearranges.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.StorageRearrangeNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DC";
        var existing = await db.StoStorageRearranges.AsNoTracking()
            .Where(x => x.StorageRearrangeNo.StartsWith(prefix))
            .Select(x => x.StorageRearrangeNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<StoStorageRearrange> CreateHQAsync(StoStorageRearrangeCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.StorageRearrangeNo) ? await GetSeqAsync() : req.StorageRearrangeNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_InvalidStorageRearrangeNo", "Số lệnh điều chuyển không hợp lệ.");
        if (await db.StoStorageRearranges.AnyAsync(x => x.StorageRearrangeNo == code))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeFound", $"Số lệnh điều chuyển '{code}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_TableDetailBeBlank", "Danh sách xe chi tiết không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new StoStorageRearrange
        {
            StorageRearrangeNo = code,
            Remark = req.Remark?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            RearrangeStatus = StoStorageRearrangeConst.Status.Pending,
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var vinCode = (d.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vinCode) || !seen.Add(vinCode))
                throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_DuplicateKeyDetail", $"VIN '{vinCode}' trống hoặc bị trùng.");

            var storageTo = (d.StorageCodeTo ?? "").Trim();
            if (string.IsNullOrWhiteSpace(storageTo))
                throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_InvalidStorageCodeTo", $"Kho đến không được trống cho VIN '{vinCode}'.");

            if (d.ExpectedStartDate.HasValue && d.ExpectedEndDate.HasValue && d.ExpectedEndDate.Value < d.ExpectedStartDate.Value)
                throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_InvalidRearrangeEndDate", "Ngày giao xe dự kiến không được nhỏ hơn ngày vận tải.");

            var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vinCode)
                ?? throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_VINNotInStorage", $"VIN '{vinCode}' không tồn tại trong kho.", 404);

            var existOpen = await db.StoStorageRearrangeDetails.AsNoTracking()
                .AnyAsync(x => x.VIN == vinCode && (x.RearrangeDtlStatus == StoStorageRearrangeConst.Status.Pending || x.RearrangeDtlStatus == StoStorageRearrangeConst.Status.Approved1));
            if (existOpen)
                throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_Create_ExistOther_NotFinshised", $"VIN '{vinCode}' đang có lệnh điều chuyển khác chưa hoàn tất.", 409);

            master.Details.Add(new StoStorageRearrangeDetail
            {
                StorageRearrangeNo = code,
                VIN = vinCode,
                StorageCodeFrom = d.StorageCodeFrom?.Trim() ?? vin.StorageCodeCurrent ?? vin.StorageCodeInit,
                StorageCodeTo = storageTo,
                ExpectedStartDate = d.ExpectedStartDate ?? DateTime.Today,
                ExpectedEndDate = d.ExpectedEndDate ?? DateTime.Today.AddDays(2),
                Remark = d.Remark?.Trim(),
                ModelCode = vin.ModelCode,
                ColorCode = vin.ColorCode,
                EngineNo = vin.EngineNo,
                SpecCode = vin.SpecCode,
                ActualSpec = vin.ActualSpec,
                SerialNo = vin.SerialNo,
                RearrangeDtlStatus = StoStorageRearrangeConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.StoStorageRearranges.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<StoStorageRearrange> DetailUpdateHQAsync(string storageRearrangeNo, StoStorageRearrangeUpdateReq req, string user)
    {
        var k = (storageRearrangeNo ?? "").Trim();
        var master = await db.StoStorageRearranges.Include(x => x.Details).FirstOrDefaultAsync(x => x.StorageRearrangeNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeNotFound", $"Không tìm thấy lệnh điều chuyển '{k}'.", 404);
        if (master.RearrangeStatus == StoStorageRearrangeConst.Status.Rejected)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeStatusNotMatched", $"Lệnh '{k}' đã bị từ chối.");

        if (req.Remark != null) master.Remark = req.Remark.Trim();

        if (req.Details != null)
        {
            foreach (var d in req.Details)
            {
                var vinCode = (d.VIN ?? "").Trim();
                var dtl = master.Details.FirstOrDefault(x => x.VIN == vinCode)
                    ?? throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_DetailUpdate_DetailNotFound", $"Không tìm thấy VIN '{vinCode}' trong lệnh '{k}'.", 404);

                var start = d.ExpectedStartDate ?? dtl.ExpectedStartDate;
                var end = d.ExpectedEndDate ?? dtl.ExpectedEndDate;
                if (start.HasValue && end.HasValue && end.Value < start.Value)
                    throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_DetailUpdate_InvalidExpectedEndDate", "Ngày giao xe dự kiến không hợp lệ.");

                if (!string.IsNullOrWhiteSpace(d.StorageCodeTo))
                {
                    var newTo = d.StorageCodeTo.Trim();
                    if (master.RearrangeStatus == StoStorageRearrangeConst.Status.Approved2
                        && !string.Equals(newTo, dtl.StorageCodeTo, StringComparison.OrdinalIgnoreCase))
                        throw new CarDomainException("ErridNDMSSales.Sto_StorageRearrange_DetailUpdate_ApprovedStorageTo", $"Lệnh '{k}' đã duyệt cấp 2, không được đổi kho đích của VIN '{vinCode}'.", 409);
                    dtl.StorageCodeTo = newTo;
                }
                if (d.ExpectedStartDate.HasValue) dtl.ExpectedStartDate = d.ExpectedStartDate;
                if (d.ExpectedEndDate.HasValue) dtl.ExpectedEndDate = d.ExpectedEndDate;
                if (d.Remark != null) dtl.Remark = d.Remark.Trim();
                dtl.LogLUDateTime = DateTime.UtcNow;
                dtl.LogLUBy = user;
            }
        }

        master.LogLUDateTime = DateTime.UtcNow;
        master.LogLUBy = user;
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<StoStorageRearrange> Approve1HQAsync(string storageRearrangeNo, bool reject, string? remark, string user)
    {
        var k = (storageRearrangeNo ?? "").Trim();
        var master = await db.StoStorageRearranges.Include(x => x.Details).FirstOrDefaultAsync(x => x.StorageRearrangeNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeNotFound", $"Không tìm thấy lệnh điều chuyển '{k}'.", 404);
        if (master.RearrangeStatus != StoStorageRearrangeConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeStatusNotMatched", $"Lệnh '{k}' phải ở trạng thái P mới được duyệt C1/từ chối (hiện tại: {master.RearrangeStatus}).");

        var now = DateTime.UtcNow;
        var nextStatus = reject ? StoStorageRearrangeConst.Status.Rejected : StoStorageRearrangeConst.Status.Approved1;
        master.RearrangeStatus = nextStatus;
        if (!string.IsNullOrWhiteSpace(remark)) master.Remark = remark.Trim();
        master.ApprovedDate1 = now;
        master.ApprovedBy1 = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.RearrangeDtlStatus = nextStatus;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<StoStorageRearrange> Approve2HQAsync(string storageRearrangeNo, bool rejectToPending, string? remark, string user)
    {
        var k = (storageRearrangeNo ?? "").Trim();
        var master = await db.StoStorageRearranges.Include(x => x.Details).FirstOrDefaultAsync(x => x.StorageRearrangeNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeNotFound", $"Không tìm thấy lệnh điều chuyển '{k}'.", 404);
        if (master.RearrangeStatus != StoStorageRearrangeConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_StorageStorageRearrangeStatusNotMatched", $"Lệnh '{k}' phải ở trạng thái A1 mới được duyệt C2 (hiện tại: {master.RearrangeStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var nextStatus = rejectToPending ? StoStorageRearrangeConst.Status.Pending : StoStorageRearrangeConst.Status.Approved2;
            master.RearrangeStatus = nextStatus;
            if (!string.IsNullOrWhiteSpace(remark)) master.Remark = remark.Trim();
            master.ApprovedDate2 = now;
            master.ApprovedBy2 = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            foreach (var d in master.Details)
            {
                d.RearrangeDtlStatus = nextStatus;
                if (!rejectToPending)
                {
                    d.ConfirmDate = now;
                    d.ConfirmBy = user;
                    var vin = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == d.VIN);
                    if (vin != null) vin.StorageCodeCurrent = d.StorageCodeTo;
                }
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(StoStorageRearrangeSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_StorageRearrange");
        string[] headers = ["Số lệnh ĐC", "Trạng thái", "Ngày tạo", "Duyệt C1", "Duyệt C2", "SL xe", "Ghi chú"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.StorageRearrangeNo;
            ws.Cells[r, 2].Value = x.RearrangeStatus;
            ws.Cells[r, 3].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 4].Value = x.ApprovedBy1;
            ws.Cells[r, 5].Value = x.ApprovedBy2;
            ws.Cells[r, 6].Value = x.Details.Count;
            ws.Cells[r, 7].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
