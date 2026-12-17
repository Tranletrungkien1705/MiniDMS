using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Sto_CarRetrieve — port 1:1 StoCarRetrieveController.Search.</summary>
public class StoCarRetrieveSearchFilter
{
    public string? RetrieveOrderNo { get; set; }
    public string? DealerCode { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? RetrieveStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoCarRetrieveCreateReq
{
    public string? RetrieveOrderNo { get; set; }
    public string? DealerCode { get; set; }
    public string? md_DealerName { get; set; }
    public string? Remark { get; set; }
    public List<StoCarRetrieveDtlInput> Details { get; set; } = [];
}

public class StoCarRetrieveUpdateReq
{
    public string? md_DealerName { get; set; }
    public string? Remark { get; set; }
    public List<StoCarRetrieveDtlInput>? Details { get; set; }
}

public class StoCarRetrieveDtlInput
{
    public string CarId { get; set; } = "";
    public string? StorageCode { get; set; }
    public string? DeliveryOrderNo { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public string? Remark { get; set; }
}

public interface IStoCarRetrieveService
{
    Task<PagedResult<StoCarRetrieve>> SearchAsync(StoCarRetrieveSearchFilter filter);
    Task<StoCarRetrieve?> GetByIdAsync(int id);
    Task<StoCarRetrieve?> GetByNoAsync(string retrieveOrderNo);
    Task<string> GetSeqAsync();
    Task<StoCarRetrieve> CreateHQAsync(StoCarRetrieveCreateReq req, string user);
    Task<StoCarRetrieve> UpdateHQAsync(string retrieveOrderNo, StoCarRetrieveUpdateReq req, string user);
    Task<StoCarRetrieve> ApproveHQAsync(string retrieveOrderNo, bool reject, string user);
    Task DeleteDtlHQAsync(string retrieveOrderNo, string carId, string user);
    Task<byte[]> ExportExcelAsync(StoCarRetrieveSearchFilter filter);
}

public class StoCarRetrieveService(AppDbContext db) : IStoCarRetrieveService
{
    static StoCarRetrieveService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<StoCarRetrieve>> SearchAsync(StoCarRetrieveSearchFilter f)
    {
        var q = db.StoCarRetrieves.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.RetrieveOrderNo))
        {
            var pat = $"%{f.RetrieveOrderNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.RetrieveOrderNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = $"%{f.DealerCode.Trim()}%";
            q = q.Where(x => (x.DealerCode != null && EF.Functions.Like(x.DealerCode, pat))
                || x.Details.Any(d => d.DealerCode != null && EF.Functions.Like(d.DealerCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.VIN != null && EF.Functions.Like(d.VIN, pat)));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.RetrieveStatus))
        {
            var k = f.RetrieveStatus.Trim();
            q = q.Where(x => x.RetrieveStatus == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<StoCarRetrieve>(items, total, idx, size);
    }

    public Task<StoCarRetrieve?> GetByIdAsync(int id)
        => db.StoCarRetrieves.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<StoCarRetrieve?> GetByNoAsync(string retrieveOrderNo)
    {
        var k = (retrieveOrderNo ?? "").Trim();
        return db.StoCarRetrieves.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.RetrieveOrderNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}CR";
        var existing = await db.StoCarRetrieves.AsNoTracking()
            .Where(x => x.RetrieveOrderNo.StartsWith(prefix))
            .Select(x => x.RetrieveOrderNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<StoCarRetrieve> CreateHQAsync(StoCarRetrieveCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.RetrieveOrderNo) ? await GetSeqAsync() : req.RetrieveOrderNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveCreate_InvalidRetrieveOrderNo", "Số lệnh thu hồi (RetrieveOrderNo) không hợp lệ.");
        if (await db.StoCarRetrieves.AnyAsync(x => x.RetrieveOrderNo == code))
            throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveStatusNotMatched", $"Số lệnh thu hồi '{code}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveCreate_TableDetailBeBlank", "Danh sách xe chi tiết không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new StoCarRetrieve
        {
            RetrieveOrderNo = code,
            DealerCode = req.DealerCode?.Trim(),
            md_DealerName = req.md_DealerName?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            RetrieveStatus = StoCarRetrieveConst.Status.Pending,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveCreate_DuplicateKeyDetail", $"CarId '{carId}' trống hoặc bị trùng.");

            if (d.ExpectedStartDate.HasValue && d.ExpectedEndDate.HasValue && d.ExpectedEndDate.Value < d.ExpectedStartDate.Value)
                throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveCreate_InvalidDetailExpectedEndDate", "Ngày dự kiến kết thúc không được nhỏ hơn ngày bắt đầu.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId)
                ?? throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveDetailNotFound", $"Không tìm thấy xe '{carId}'.", 404);

            if (!string.IsNullOrWhiteSpace(req.DealerCode) && !string.Equals(car.DealerCode, req.DealerCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveCreate_CarBelongToAnotherDealer", $"Xe '{carId}' thuộc đại lý khác ({car.DealerCode}).");

            // Chỉ thu hồi xe đã được giao (LXX đã duyệt cấp 2 hoặc đã nhận xe)
            if (car.DeliveryStatus != CarCarConst.Stage.Approved && car.DeliveryStatus != CarCarConst.Stage.Finished)
                throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveCreate_InvalidCarDeliveryStatus", $"Xe '{carId}' chưa được giao cho đại lý (trạng thái giao xe '{car.DeliveryStatus}'), không thể tạo lệnh thu hồi.", 409);

            var otherPending = await db.StoCarRetrieveDetails.AsNoTracking()
                .AnyAsync(x => x.CarId == carId && (x.RetrieveDtlStatus == StoCarRetrieveConst.Status.Pending || x.RetrieveDtlStatus == StoCarRetrieveConst.Status.Approved));
            if (otherPending)
                throw new CarDomainException("ErridNDMSSales.CarRetrieve_Create_ExistOther_NotFinshised", $"Xe '{carId}' đang có lệnh thu hồi khác chưa hoàn thành.", 409);

            master.DealerCode ??= car.DealerCode;
            master.Details.Add(new StoCarRetrieveDetail
            {
                RetrieveOrderNo = code,
                CarId = carId,
                DeliveryOrderNo = d.DeliveryOrderNo?.Trim(),
                StorageCode = string.IsNullOrWhiteSpace(d.StorageCode) ? "OTHER" : d.StorageCode.Trim(),
                VIN = car.VIN,
                DealerCode = car.DealerCode,
                ModelCode = car.ModelCode,
                SpecDescription = car.SpecDescription,
                SOCode = car.SOCode,
                ExpectedStartDate = d.ExpectedStartDate ?? DateTime.Today,
                ExpectedEndDate = d.ExpectedEndDate ?? DateTime.Today.AddDays(3),
                RetrieveDtlStatus = StoCarRetrieveConst.Status.Pending,
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.StoCarRetrieves.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<StoCarRetrieve> UpdateHQAsync(string retrieveOrderNo, StoCarRetrieveUpdateReq req, string user)
    {
        var k = (retrieveOrderNo ?? "").Trim();
        var master = await db.StoCarRetrieves.Include(x => x.Details).FirstOrDefaultAsync(x => x.RetrieveOrderNo == k)
            ?? throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveNotFound", $"Không tìm thấy lệnh thu hồi '{k}'.", 404);
        if (master.RetrieveStatus == StoCarRetrieveConst.Status.Finished || master.RetrieveStatus == StoCarRetrieveConst.Status.Rejected)
            throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveStatusNotMatched", $"Trạng thái '{master.RetrieveStatus}' không cho phép cập nhật.");

        if (req.md_DealerName != null) master.md_DealerName = req.md_DealerName.Trim();
        if (req.Remark != null) master.Remark = req.Remark.Trim();

        if (req.Details != null)
        {
            foreach (var d in req.Details)
            {
                var carId = (d.CarId ?? "").Trim();
                var dtl = master.Details.FirstOrDefault(x => x.CarId == carId)
                    ?? throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveDetailNotFound", $"Không tìm thấy CarId='{carId}' trong lệnh '{k}'.", 404);
                var start = d.ExpectedStartDate ?? dtl.ExpectedStartDate;
                var end = d.ExpectedEndDate ?? dtl.ExpectedEndDate;
                if (start.HasValue && end.HasValue && end.Value < start.Value)
                    throw new CarDomainException("ErridNDMSSales.StorageCarRetrieveDetailUpdate_InvalidExpectedEndDate", "Ngày dự kiến kết thúc không hợp lệ.");
                if (d.StorageCode != null) dtl.StorageCode = d.StorageCode.Trim();
                if (d.DeliveryOrderNo != null) dtl.DeliveryOrderNo = d.DeliveryOrderNo.Trim();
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

    public async Task<StoCarRetrieve> ApproveHQAsync(string retrieveOrderNo, bool reject, string user)
    {
        var k = (retrieveOrderNo ?? "").Trim();
        var master = await db.StoCarRetrieves.Include(x => x.Details).FirstOrDefaultAsync(x => x.RetrieveOrderNo == k)
            ?? throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveNotFound", $"Không tìm thấy lệnh thu hồi '{k}'.", 404);
        if (master.RetrieveStatus != StoCarRetrieveConst.Status.Pending)
            throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveStatusNotMatched", $"Chỉ lệnh trạng thái P mới được duyệt/từ chối (hiện tại: {master.RetrieveStatus}).");

        var now = DateTime.UtcNow;
        var nextStatus = reject ? StoCarRetrieveConst.Status.Rejected : StoCarRetrieveConst.Status.Approved;
        master.RetrieveStatus = nextStatus;
        master.ApprovedDate = now;
        master.ApprovedBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.RetrieveDtlStatus = nextStatus;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task DeleteDtlHQAsync(string retrieveOrderNo, string carId, string user)
    {
        var k = (retrieveOrderNo ?? "").Trim();
        var cId = (carId ?? "").Trim();
        var master = await db.StoCarRetrieves.Include(x => x.Details).FirstOrDefaultAsync(x => x.RetrieveOrderNo == k)
            ?? throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveNotFound", $"Không tìm thấy lệnh thu hồi '{k}'.", 404);
        if (master.RetrieveStatus == StoCarRetrieveConst.Status.Finished)
            throw new CarDomainException("ErridNDMSSales.StorageCarRetrieve_Del_RetrieveFinished", "Lệnh thu hồi đã hoàn thành (F), không thể xóa.");
        if (master.RetrieveStatus is "A" or "A1" or "A2" or "FNS" or StoCarRetrieveConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.StorageCarRetrieve_Del_RetrieveApproved", $"Lệnh thu hồi '{k}' đã được duyệt (trạng thái '{master.RetrieveStatus}'), không được xóa dòng xe.", 409);
        var dtl = master.Details.FirstOrDefault(d => d.CarId == cId)
            ?? throw new CarDomainException("ErrHTC.CommonAppData_StorageStorageRetrieveDetailNotFound", $"Không tìm thấy CarId='{cId}'.", 404);

        var hasLinkedTh = await db.StoTranspReqDetails.AsNoTracking()
            .AnyAsync(t => t.RefOrdNo == k && t.CarId == cId && t.TranspReqDtlStatus != "R" && t.TranspReqDtlStatus != "C");
        if (hasLinkedTh)
            throw new CarDomainException("ErridNDMSSales.StorageCarRetrieve_Del_ExistTranspReqTH", $"Xe '{cId}' trong lệnh thu hồi '{k}' đã có Yêu cầu vận tải thu hồi (TH) liên kết, không được xóa.", 409);

        db.StoCarRetrieveDetails.Remove(dtl);
        if (master.Details.Count == 1) db.StoCarRetrieves.Remove(master);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(StoCarRetrieveSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_CarRetrieve");
        string[] headers = ["Số lệnh TH", "Đại lý", "Trạng thái", "Ngày tạo", "Ngày duyệt", "SL xe", "Ghi chú"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.RetrieveOrderNo;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.RetrieveStatus;
            ws.Cells[r, 4].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 5].Value = x.ApprovedDate?.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 6].Value = x.Details.Count;
            ws.Cells[r, 7].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
