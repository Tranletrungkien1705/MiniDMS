using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm RD_ReqRedeem — port 1:1 RDReqRedeemController.SearchHQ.</summary>
public class RDReqRedeemSearchFilter
{
    public string? ReqDMNo { get; set; }         // =
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? DMReqStatus { get; set; }     // =
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    public string? VIN { get; set; }             // LIKE on Details
    public string? CarId { get; set; }           // LIKE on Details
    public string? DMReqDtlStatus { get; set; }  // = on Details
    public string? TypeDMReq { get; set; }       // LIKE on Details
    public string? MortageBankCode { get; set; } // = on Details
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RDReqRedeemDtlInput
{
    public string VIN { get; set; } = "";
    public string CarId { get; set; } = "";
    public string TypeDMReq { get; set; } = RDReqRedeemConst.TypeDMReq.Direct;
    public string MortageBankCode { get; set; } = "";
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? PGBankCode { get; set; }
    public string? PGBankCodeMonitor { get; set; }
    public string? AC_SpecDescription { get; set; }
}

public class RDReqRedeemCreateReq
{
    public string? ReqDMNo { get; set; }
    public string? Remark { get; set; }
    public List<RDReqRedeemDtlInput> Details { get; set; } = [];
}

public interface IRDReqRedeemService
{
    Task<PagedResult<RDReqRedeem>> SearchAsync(RDReqRedeemSearchFilter filter);
    Task<RDReqRedeem?> GetByIdAsync(int id);
    Task<RDReqRedeem?> GetByNoAsync(string reqDmNo);
    Task<string> GetSeqAsync();
    Task<RDReqRedeem> CreateHQAsync(RDReqRedeemCreateReq req, string user);
    Task<RDReqRedeem> ApproveDtlHQAsync(string reqDmNo, string? vin, string user);
    Task<RDReqRedeem> DeleteDtlHQAsync(string reqDmNo, string vin, string carId, string user);
    Task DeleteHQAsync(string reqDmNo, string user);
    Task<byte[]> ExportExcelAsync(RDReqRedeemSearchFilter filter);
}

public class RDReqRedeemService(AppDbContext db) : IRDReqRedeemService
{
    static RDReqRedeemService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<RDReqRedeem>> SearchAsync(RDReqRedeemSearchFilter f)
    {
        var q = db.RDReqRedeems.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.ReqDMNo))
        {
            var k = f.ReqDMNo.Trim();
            q = q.Where(x => x.ReqDMNo == k);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DMReqStatus))
        {
            var k = f.DMReqStatus.Trim();
            q = q.Where(x => x.DMReqStatus == k);
        }
        if (f.ApprovedDateFrom.HasValue)
            q = q.Where(x => x.ApprovedDate.HasValue && x.ApprovedDate.Value >= f.ApprovedDateFrom.Value.Date);
        if (f.ApprovedDateTo.HasValue)
            q = q.Where(x => x.ApprovedDate.HasValue && x.ApprovedDate.Value <= f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{EscapeLike(f.VIN.Trim())}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{EscapeLike(f.CarId.Trim())}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DMReqDtlStatus))
        {
            var k = f.DMReqDtlStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.DMReqDtlStatus == k));
        }
        if (!string.IsNullOrWhiteSpace(f.TypeDMReq))
        {
            var pat = $"%{EscapeLike(f.TypeDMReq.Trim())}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.TypeDMReq, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.MortageBankCode))
        {
            var k = f.MortageBankCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.MortageBankCode == k));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<RDReqRedeem>(items, total, idx, size);
    }

    public Task<RDReqRedeem?> GetByIdAsync(int id)
        => db.RDReqRedeems.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<RDReqRedeem?> GetByNoAsync(string reqDmNo)
    {
        var k = (reqDmNo ?? "").Trim();
        return db.RDReqRedeems.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqDMNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}RDDM";
        var existing = await db.RDReqRedeems.AsNoTracking()
            .Where(x => x.ReqDMNo.StartsWith(prefix))
            .Select(x => x.ReqDMNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<RDReqRedeem> CreateHQAsync(RDReqRedeemCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.ReqDMNo) ? await GetSeqAsync() : req.ReqDMNo.Trim();
        if (no.Length < 3)
            throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_InvalidReqDMNo", "Số đề nghị giải chấp (ReqDMNo) không hợp lệ.");
        if (await db.RDReqRedeems.AnyAsync(x => x.ReqDMNo == no))
            throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_ExistOther", $"Số đề nghị giải chấp '{no}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_TableDetailBeBlank", "Danh sách xe đề nghị giải chấp không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var master = new RDReqRedeem
            {
                ReqDMNo = no,
                Remark = req.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                DMReqStatus = RDReqRedeemConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            };

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in req.Details)
            {
                var vin = (d.VIN ?? "").Trim();
                var carId = (d.CarId ?? "").Trim();
                if (string.IsNullOrWhiteSpace(vin) || string.IsNullOrWhiteSpace(carId))
                    throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_InvalidRD_ReqRedeemDtl", "VIN và CarId không được trống.");
                if (string.IsNullOrWhiteSpace(d.MortageBankCode))
                    throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_InvalidMortageBankCode", "Ngân hàng bàn giao tài sản (MortageBankCode) không được trống.");
                var typeDm = string.IsNullOrWhiteSpace(d.TypeDMReq) ? RDReqRedeemConst.TypeDMReq.Direct : d.TypeDMReq.Trim().ToUpperInvariant();
                if (typeDm != RDReqRedeemConst.TypeDMReq.Direct && typeDm != RDReqRedeemConst.TypeDMReq.Guarantee)
                    throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_InvalidRD_ReqRedeemDtl", "TypeDMReq phải là DIRECT hoặc GUARANTEE.");
                if (!seen.Add($"{vin}|{carId}"))
                    throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_DuplicateKeyDetail", $"VIN/CarId '{vin}/{carId}' bị trùng.");

                var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
                if (car == null)
                    throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_CarIdNotFound", $"Không tìm thấy xe '{carId}'.", 404);

                var activeOther = await db.RDReqRedeemDtls.AsNoTracking().AnyAsync(x =>
                    (x.CarId == carId || x.VIN == vin)
                    && x.DMReqDtlStatus != RDReqRedeemConst.Status.Cancel
                    && x.DMReqDtlStatus != "R");
                if (activeOther)
                    throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_ExistOther", $"Xe '{carId}' đang có đề nghị giải chấp chưa hủy/từ chối.", 409);

                var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
                if (carVin != null)
                {
                    if (!string.Equals(carVin.DocumentsStatus, "A", StringComparison.OrdinalIgnoreCase))
                        throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_InvalidDocumentsStatus", $"VIN '{vin}' phải có DocumentsStatus = 'A' (hiện tại: '{carVin.DocumentsStatus}').", 409);
                    if (string.IsNullOrWhiteSpace(carVin.MortageBankCode)
                        || string.Equals(carVin.MortageBankCode, "HTC.HO", StringComparison.OrdinalIgnoreCase))
                        throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_InvalidMortageBankCode", $"VIN '{vin}' phải đang thế chấp tại ngân hàng khác 'HTC.HO' (hiện tại: '{carVin.MortageBankCode}').", 409);
                }

                master.Details.Add(new RDReqRedeemDtl
                {
                    ReqDMNo = no,
                    TypeDMReq = typeDm,
                    VIN = vin,
                    CarId = carId,
                    MortageBankCode = d.MortageBankCode.Trim(),
                    DealerCode = d.DealerCode?.Trim() ?? car.DealerCode,
                    DealerName = d.DealerName?.Trim(),
                    GuaranteeNo = d.GuaranteeNo?.Trim(),
                    PGBankCode = d.PGBankCode?.Trim(),
                    PGBankCodeMonitor = d.PGBankCodeMonitor?.Trim(),
                    AC_SpecDescription = d.AC_SpecDescription?.Trim() ?? car.SpecDescription,
                    DMReqDtlStatus = RDReqRedeemConst.Status.Pending,
                    CreatedDate = now
                });
            }

            db.RDReqRedeems.Add(master);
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

    public async Task<RDReqRedeem> ApproveDtlHQAsync(string reqDmNo, string? vin, string user)
    {
        var k = (reqDmNo ?? "").Trim();
        var master = await db.RDReqRedeems.Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqDMNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_NotExistRD_ReqRedeemDtl", $"Không tìm thấy đề nghị giải chấp '{k}'.", 404);

        var targets = string.IsNullOrWhiteSpace(vin)
            ? master.Details.Where(d => d.DMReqDtlStatus == RDReqRedeemConst.Status.Pending).ToList()
            : master.Details.Where(d => d.VIN == vin.Trim()).ToList();

        if (targets.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqRedeemDtlNotFound", $"Không tìm thấy chi tiết hợp lệ trong '{k}'.", 404);
        if (targets.Any(d => d.DMReqDtlStatus != RDReqRedeemConst.Status.Pending))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqRedeemDtl_DMReqDtlStatusNotMatched", "Chi tiết phải ở trạng thái P mới được duyệt.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            foreach (var d in targets)
            {
                d.DMReqDtlStatus = RDReqRedeemConst.Status.Approved;
                d.MortageBankCode = "HTC.HO";
                d.ApprovedDate = now;
                d.ApprovedBy = user;

                // Biz/Redeem.cs:2923-2938: Duyệt giải chấp cập nhật MortageBankCode = "HTC.HO" trên cả RD_ReqRedeemDtl và Car_VIN
                var carVin = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == d.VIN);
                if (carVin != null)
                {
                    carVin.MortageBankCode = "HTC.HO";
                    carVin.LogLUDateTime = now;
                    carVin.LogLUBy = user;
                }
            }
            if (master.Details.All(d => d.DMReqDtlStatus == RDReqRedeemConst.Status.Approved))
            {
                master.DMReqStatus = RDReqRedeemConst.Status.Approved;
                master.ApprovedDate = now;
                master.ApprovedBy = user;
            }
            master.LogLUDateTime = now;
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

    public async Task<RDReqRedeem> DeleteDtlHQAsync(string reqDmNo, string vin, string carId, string user)
    {
        var k = (reqDmNo ?? "").Trim();
        var master = await db.RDReqRedeems.Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqDMNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_NotExistRD_ReqRedeemDtl", $"Không tìm thấy đề nghị '{k}'.", 404);
        var dtl = master.Details.FirstOrDefault(d => d.VIN == vin.Trim() && d.CarId == carId.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqRedeemDtlNotFound", "Không tìm thấy chi tiết cần xóa.", 404);
        if (dtl.DMReqDtlStatus != RDReqRedeemConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqRedeemDtl_DMReqDtlStatusNotMatched", "Chỉ chi tiết trạng thái P mới được xóa.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            master.Details.Remove(dtl);
            db.RDReqRedeemDtls.Remove(dtl);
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

    public async Task DeleteHQAsync(string reqDmNo, string user)
    {
        var k = (reqDmNo ?? "").Trim();
        var master = await db.RDReqRedeems.Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqDMNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.RD_ReqRedeem_Create_NotExistRD_ReqRedeemDtl", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.DMReqStatus != RDReqRedeemConst.Status.Pending || master.Details.Any(d => d.DMReqDtlStatus != RDReqRedeemConst.Status.Pending))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_DMReqStatusNotMatched", $"Chỉ đề nghị trạng thái P mới được xóa (hiện tại: {master.DMReqStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.RDReqRedeems.Remove(master);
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

    public async Task<byte[]> ExportExcelAsync(RDReqRedeemSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("RD_ReqRedeem");
        string[] headers = ["Số ĐN Giải chấp", "Trạng thái", "Số xe", "Ngày tạo", "Người duyệt", "Ghi chú"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.ReqDMNo;
            ws.Cells[r, 2].Value = x.DMReqStatus;
            ws.Cells[r, 3].Value = x.Details.Count;
            ws.Cells[r, 4].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 5].Value = x.ApprovedBy;
            ws.Cells[r, 6].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
