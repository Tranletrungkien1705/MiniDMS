using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Sto_CBReq — port 1:1 StoCBReqController.Search.</summary>
public class StoCBReqSearchFilter
{
    public string? CBReqNo { get; set; }
    public string? CBReqStatus { get; set; } // IN (comma-separated)
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? VIN { get; set; }
    public string? StorageCodeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoCBReqCreateReq
{
    public string? CBReqNo { get; set; }
    public string? Remark { get; set; }
    public List<StoCBReqDtlInput> Details { get; set; } = [];
}

public class StoCBReqUpdateReq
{
    public string? Remark { get; set; }
    public List<StoCBReqDtlInput>? Details { get; set; }
}

public class StoCBReqDtlInput
{
    public string VIN { get; set; } = "";
    public string? StorageCodeFrom { get; set; }
    public string StorageCodeTo { get; set; } = "";
    public string? StorageNameTo { get; set; }
    public string? LoaiThung { get; set; }
    public string? Remark { get; set; }
}

public interface IStoCBReqService
{
    Task<PagedResult<StoCBReq>> SearchAsync(StoCBReqSearchFilter filter);
    Task<StoCBReq?> GetByIdAsync(int id);
    Task<StoCBReq?> GetByNoAsync(string cbReqNo);
    Task<string> GetSeqAsync();
    Task<StoCBReq> CreateHQAsync(StoCBReqCreateReq req, string user);
    Task<StoCBReq> UpdateDetailHQAsync(string cbReqNo, StoCBReqUpdateReq req, string user);
    Task<StoCBReq> ApproveHQAsync(string cbReqNo, bool reject, string? remark, string user);
    Task<byte[]> ExportExcelAsync(StoCBReqSearchFilter filter);
}

public class StoCBReqService(AppDbContext db) : IStoCBReqService
{
    static StoCBReqService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<StoCBReq>> SearchAsync(StoCBReqSearchFilter f)
    {
        var q = db.StoCBReqs.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.CBReqNo))
        {
            var pat = $"%{f.CBReqNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CBReqNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.CBReqStatus))
        {
            var statuses = f.CBReqStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.CBReqStatus));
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
        if (!string.IsNullOrWhiteSpace(f.StorageCodeTo))
        {
            var k = f.StorageCodeTo.Trim();
            q = q.Where(x => x.Details.Any(d => d.StorageCodeTo == k));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<StoCBReq>(items, total, idx, size);
    }

    public Task<StoCBReq?> GetByIdAsync(int id)
        => db.StoCBReqs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<StoCBReq?> GetByNoAsync(string cbReqNo)
    {
        var k = (cbReqNo ?? "").Trim();
        return db.StoCBReqs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.CBReqNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}CB";
        var existing = await db.StoCBReqs.AsNoTracking()
            .Where(x => x.CBReqNo.StartsWith(prefix))
            .Select(x => x.CBReqNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<StoCBReq> CreateHQAsync(StoCBReqCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.CBReqNo) ? await GetSeqAsync() : req.CBReqNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Sto_CBReqCreate_InvalidCBReqNo", "Số yêu cầu đóng thùng (CBReqNo) không hợp lệ.");
        if (await db.StoCBReqs.AnyAsync(x => x.CBReqNo == code))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqFound", $"Số yêu cầu '{code}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Sto_CBReqCreate_TableDetailBeBlank", "Danh sách VIN chi tiết không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new StoCBReq
        {
            CBReqNo = code,
            CreatedDate = now,
            CreatedBy = user,
            CBReqStatus = StoCBReqConst.Status.Pending,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var vinCode = (d.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vinCode) || !seen.Add(vinCode))
                throw new CarDomainException("ErridNDMSSales.Sto_CBReqCreate_DuplicateKeyDetail", $"VIN '{vinCode}' trống hoặc bị trùng.");

            var storageTo = (d.StorageCodeTo ?? "").Trim();
            if (string.IsNullOrWhiteSpace(storageTo))
                throw new CarDomainException("ErridNDMSSales.Sto_CBReqCreate_InvalidDetailStorageCodeTo", $"Kho đến (StorageCodeTo) không được trống cho VIN '{vinCode}'.");

            var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vinCode)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vinCode}'.", 404);

            var dupPending = await db.StoCBReqDetails.AsNoTracking()
                .AnyAsync(x => x.VIN == vinCode && x.CBReqDtlStatus == StoCBReqConst.Status.Pending);
            if (dupPending)
                throw new CarDomainException("ErridNDMSSales.Sto_CBReqCreate_ExistCBReqNoForVIN", $"VIN '{vinCode}' đã có yêu cầu đóng thùng ở trạng thái P.", 409);

            master.Details.Add(new StoCBReqDetail
            {
                CBReqNo = code,
                VIN = vinCode,
                ModelCode = vin.ModelCode,
                SpecCode = vin.SpecCode,
                ActualSpec = vin.ActualSpec,
                SerialNo = vin.SerialNo,
                EngineNo = vin.EngineNo,
                ColorCode = vin.ColorCode,
                StorageCodeFrom = d.StorageCodeFrom?.Trim() ?? vin.StorageCodeCurrent ?? vin.StorageCodeInit,
                StorageCodeTo = storageTo,
                StorageNameTo = d.StorageNameTo?.Trim(),
                LoaiThung = d.LoaiThung?.Trim(),
                CBReqDtlStatus = StoCBReqConst.Status.Pending,
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.StoCBReqs.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<StoCBReq> UpdateDetailHQAsync(string cbReqNo, StoCBReqUpdateReq req, string user)
    {
        var k = (cbReqNo ?? "").Trim();
        var master = await db.StoCBReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.CBReqNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqNoNotFound", $"Không tìm thấy yêu cầu đóng thùng '{k}'.", 404);
        if (master.CBReqStatus == StoCBReqConst.Status.Rejected)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqStatusNotMatched", $"Yêu cầu '{k}' đã bị từ chối, không thể cập nhật.");

        if (req.Remark != null) master.Remark = req.Remark.Trim();

        if (req.Details != null)
        {
            foreach (var d in req.Details)
            {
                var vinCode = (d.VIN ?? "").Trim();
                var dtl = master.Details.FirstOrDefault(x => x.VIN == vinCode)
                    ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vinCode}' trong yêu cầu '{k}'.", 404);
                if (!string.IsNullOrWhiteSpace(d.StorageCodeTo)) dtl.StorageCodeTo = d.StorageCodeTo.Trim();
                if (d.StorageNameTo != null) dtl.StorageNameTo = d.StorageNameTo.Trim();
                if (d.LoaiThung != null) dtl.LoaiThung = d.LoaiThung.Trim();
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

    public async Task<StoCBReq> ApproveHQAsync(string cbReqNo, bool reject, string? remark, string user)
    {
        var k = (cbReqNo ?? "").Trim();
        var master = await db.StoCBReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.CBReqNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqNoNotFound", $"Không tìm thấy yêu cầu đóng thùng '{k}'.", 404);

        if (!reject && master.CBReqStatus != StoCBReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqStatusNotMatched", $"Chỉ yêu cầu trạng thái P mới được duyệt (hiện tại: {master.CBReqStatus}).");
        if (reject && master.CBReqStatus != StoCBReqConst.Status.Pending && master.CBReqStatus != StoCBReqConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CBReqStatusNotMatched", $"Trạng thái '{master.CBReqStatus}' không hợp lệ để từ chối.");

        if (reject)
        {
            var hasNext = await db.StoRearrangeCBDetails.AsNoTracking().AnyAsync(d =>
                d.CBReqNo == k
                && d.RearCBDtlStatus != StoRearrangeCBConst.Status.Rejected);
            if (hasNext)
                throw new CarDomainException("ErridNDMSSales.StorageCBReq_Reject_ExistRearrangeCB", $"Yêu cầu đóng thùng '{k}' đã có lệnh điều chuyển đóng thùng liên kết đang hiệu lực, không được từ chối.", 409);
        }

        var now = DateTime.UtcNow;
        var nextStatus = reject ? StoCBReqConst.Status.Rejected : StoCBReqConst.Status.Approved;
        master.CBReqStatus = nextStatus;
        if (!string.IsNullOrWhiteSpace(remark)) master.Remark = remark.Trim();
        master.ApprovedDate = now;
        master.ApprovedBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.CBReqDtlStatus = nextStatus;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<byte[]> ExportExcelAsync(StoCBReqSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_CBReq");
        string[] headers = ["Số YCĐT", "Trạng thái", "Ngày tạo", "Người duyệt", "SL xe", "Ghi chú"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.CBReqNo;
            ws.Cells[r, 2].Value = x.CBReqStatus;
            ws.Cells[r, 3].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 4].Value = x.ApprovedBy;
            ws.Cells[r, 5].Value = x.Details.Count;
            ws.Cells[r, 6].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
