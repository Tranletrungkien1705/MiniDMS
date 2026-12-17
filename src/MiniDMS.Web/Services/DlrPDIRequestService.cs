using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_PDIRequest — port 1:1 DlrPDIRequestController.Search.</summary>
public class DlrPDIRequestSearchFilter
{
    public string? DlrPDIReqNo { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? DlrPDIReqStatus { get; set; }
    public string? VIN { get; set; }
    public string? DlrContractNo { get; set; }
    public string? ROStatus { get; set; }
    public string? CtrCarId { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrPDIRequestCreateReq
{
    public string? DlrPDIReqNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string FlagAccessory { get; set; } = CarVinConst.Flag.Inactive;
    public string? Remark { get; set; }
    public List<DlrPDIRequestDtlInput> Details { get; set; } = [];
}

public class DlrPDIRequestUpdateReq
{
    public string? FlagAccessory { get; set; }
    public string? Remark { get; set; }
    public List<DlrPDIRequestDtlInput>? Details { get; set; }
}

public class DlrPDIRequestDtlInput
{
    public string VIN { get; set; } = "";
    public string? DlrContractNo { get; set; }
    public string? CtrCarId { get; set; }
    public string? DDCFullName { get; set; }
    public DateTime? DlvExpectedDate { get; set; }
}

public interface IDlrPDIRequestService
{
    Task<PagedResult<DlrPDIRequest>> SearchAsync(DlrPDIRequestSearchFilter filter);
    Task<DlrPDIRequest?> GetByIdAsync(int id);
    Task<DlrPDIRequest?> GetByNoAsync(string dlrPdiReqNo);
    Task<string> GetSeqAsync();
    Task<DlrPDIRequest> CreateDLAsync(DlrPDIRequestCreateReq req, string user);
    Task<DlrPDIRequest> UpdateDLAsync(string dlrPdiReqNo, DlrPDIRequestUpdateReq req, string user);
    Task<DlrPDIRequest> ApproveDLAsync(string dlrPdiReqNo, string? remark, string user);
    Task DeleteDLAsync(string dlrPdiReqNo, string user);
    Task<byte[]> ExportExcelAsync(DlrPDIRequestSearchFilter filter);
}

public class DlrPDIRequestService(AppDbContext db) : IDlrPDIRequestService
{
    static DlrPDIRequestService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<DlrPDIRequest>> SearchAsync(DlrPDIRequestSearchFilter f)
    {
        var q = db.DlrPDIRequests.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DlrPDIReqNo))
        {
            var pat = $"%{f.DlrPDIReqNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DlrPDIReqNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DlrPDIReqStatus))
        {
            var k = f.DlrPDIReqStatus.Trim();
            q = q.Where(x => x.DlrPDIReqStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNo))
        {
            var pat = $"%{f.DlrContractNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DlrContractNo != null && EF.Functions.Like(d.DlrContractNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.ROStatus))
        {
            var k = f.ROStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.ROStatus == k));
        }
        if (!string.IsNullOrWhiteSpace(f.CtrCarId))
        {
            var k = f.CtrCarId.Trim();
            q = q.Where(x => x.Details.Any(d => d.CtrCarId == k));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<DlrPDIRequest>(items, total, idx, size);
    }

    public Task<DlrPDIRequest?> GetByIdAsync(int id)
        => db.DlrPDIRequests.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlrPDIRequest?> GetByNoAsync(string dlrPdiReqNo)
    {
        var k = (dlrPdiReqNo ?? "").Trim();
        return db.DlrPDIRequests.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrPDIReqNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}PDI";
        var existing = await db.DlrPDIRequests.AsNoTracking()
            .Where(x => x.DlrPDIReqNo.StartsWith(prefix))
            .Select(x => x.DlrPDIReqNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<DlrPDIRequest> CreateDLAsync(DlrPDIRequestCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.DlrPDIReqNo) ? await GetSeqAsync() : req.DlrPDIReqNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_Create_InvalidDlrPDIReqNo", "Số yêu cầu PDI (DlrPDIReqNo) không hợp lệ.");
        if (await db.DlrPDIRequests.AnyAsync(x => x.DlrPDIReqNo == code))
            throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoExist", $"Số yêu cầu PDI '{code}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_Create_TableDetailBeBlank", "Danh sách xe yêu cầu PDI không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        var now = DateTime.UtcNow;
        var master = new DlrPDIRequest
        {
            DlrPDIReqNo = code,
            DealerCode = string.IsNullOrWhiteSpace(req.DealerCode) ? "VS058" : req.DealerCode.Trim(),
            FlagAccessory = req.FlagAccessory == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive,
            Remark = req.Remark?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            DlrPDIReqStatus = DlrPDIRequestConst.Status.Pending,
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var vinCode = (d.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vinCode) || !seen.Add(vinCode))
                throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_Create_DuplicateKeyDetail", $"VIN '{vinCode}' trống hoặc bị trùng.");

            var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vinCode)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vinCode}'.", 404);

            master.Details.Add(new DlrPDIRequestDtl
            {
                DlrPDIReqNo = code,
                VIN = vinCode,
                ModelCode = vin.ModelCode,
                SpecCode = vin.SpecCode,
                DlrContractNo = d.DlrContractNo?.Trim(),
                DCDDlrContractNo = d.DlrContractNo?.Trim(),
                CtrCarId = d.CtrCarId?.Trim(),
                DDCFullName = d.DDCFullName?.Trim(),
                DlvExpectedDate = d.DlvExpectedDate,
                DCDDlvExpectedDate = d.DlvExpectedDate,
                ROStatus = DlrPDIRequestConst.Status.Pending,
                DlrPDIReqDtlStatus = DlrPDIRequestConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.DlrPDIRequests.Add(master);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return master;
    }

    public async Task<DlrPDIRequest> UpdateDLAsync(string dlrPdiReqNo, DlrPDIRequestUpdateReq req, string user)
    {
        var k = (dlrPdiReqNo ?? "").Trim();
        var master = await db.DlrPDIRequests.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrPDIReqNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoNotFound", $"Không tìm thấy yêu cầu PDI '{k}'.", 404);
        if (master.DlrPDIReqStatus != DlrPDIRequestConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoStatusNotMatched", $"Chỉ yêu cầu PDI trạng thái P mới được cập nhật (hiện tại: {master.DlrPDIReqStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.FlagAccessory != null) master.FlagAccessory = req.FlagAccessory == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive;
            if (req.Remark != null) master.Remark = req.Remark.Trim();

            if (req.Details != null)
            {
                if (req.Details.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_Create_TableDetailBeBlank", "Danh sách xe yêu cầu PDI không được trống.");
                db.DlrPDIRequestDtls.RemoveRange(master.Details);
                master.Details.Clear();
                var nowD = DateTime.UtcNow;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var d in req.Details)
                {
                    var vinCode = (d.VIN ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(vinCode) || !seen.Add(vinCode))
                        throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_Create_DuplicateKeyDetail", $"VIN '{vinCode}' trống hoặc bị trùng.");
                    var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vinCode)
                        ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vinCode}'.", 404);
                    master.Details.Add(new DlrPDIRequestDtl
                    {
                        DlrPDIReqNo = master.DlrPDIReqNo,
                        VIN = vinCode,
                        ModelCode = vin.ModelCode,
                        SpecCode = vin.SpecCode,
                        DlrContractNo = d.DlrContractNo?.Trim(),
                        DCDDlrContractNo = d.DlrContractNo?.Trim(),
                        CtrCarId = d.CtrCarId?.Trim(),
                        DDCFullName = d.DDCFullName?.Trim(),
                        DlvExpectedDate = d.DlvExpectedDate,
                        DCDDlvExpectedDate = d.DlvExpectedDate,
                        ROStatus = DlrPDIRequestConst.Status.Pending,
                        DlrPDIReqDtlStatus = DlrPDIRequestConst.Status.Pending,
                        LogLUDateTime = nowD,
                        LogLUBy = user
                    });
                }
            }

            master.LogLUDateTime = DateTime.UtcNow;
            master.LogLUBy = user;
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

    public async Task<DlrPDIRequest> ApproveDLAsync(string dlrPdiReqNo, string? remark, string user)
    {
        var k = (dlrPdiReqNo ?? "").Trim();
        var master = await db.DlrPDIRequests.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrPDIReqNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoNotFound", $"Không tìm thấy yêu cầu PDI '{k}'.", 404);
        if (master.DlrPDIReqStatus != DlrPDIRequestConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoStatusNotMatched", $"Yêu cầu PDI '{k}' phải ở trạng thái P mới được duyệt (hiện tại: {master.DlrPDIReqStatus}).");

        var now = DateTime.UtcNow;
        master.DlrPDIReqStatus = DlrPDIRequestConst.Status.Approved;
        if (!string.IsNullOrWhiteSpace(remark)) master.Remark = remark.Trim();
        master.ApprovedDate = now;
        master.ApprovedBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.DlrPDIReqDtlStatus = DlrPDIRequestConst.Status.Approved;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task DeleteDLAsync(string dlrPdiReqNo, string user)
    {
        var k = (dlrPdiReqNo ?? "").Trim();
        var master = await db.DlrPDIRequests.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrPDIReqNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoNotFound", $"Không tìm thấy yêu cầu PDI '{k}'.", 404);
        if (master.DlrPDIReqStatus != DlrPDIRequestConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_PDIRequest_CheckDB_DlrPDIReqNoStatusNotMatched", $"Chỉ yêu cầu PDI trạng thái P mới được xóa (hiện tại: {master.DlrPDIReqStatus}).");

        db.DlrPDIRequests.Remove(master);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(DlrPDIRequestSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Dlr_PDIRequest");
        string[] headers = ["Số YC PDI", "Đại lý", "Phụ kiện", "Trạng thái", "Ngày tạo", "Ngày duyệt", "SL xe"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.DlrPDIReqNo;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.FlagAccessory;
            ws.Cells[r, 4].Value = x.DlrPDIReqStatus;
            ws.Cells[r, 5].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 6].Value = x.ApprovedDate?.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.Details.Count;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
