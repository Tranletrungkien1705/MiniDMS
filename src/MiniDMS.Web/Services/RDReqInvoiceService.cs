using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm RD_ReqInvoice — port 1:1 RDReqInvoiceController.SearchHQ.</summary>
public class RDReqInvoiceSearchFilter
{
    public string? ReqIVNo { get; set; }          // =
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? ReqIVStatus { get; set; }      // =
    public string? VIN { get; set; }              // LIKE on Details
    public string? CarId { get; set; }            // LIKE on Details
    public string? DealerCode { get; set; }       // = on Details
    public string? TypeRDReqIv { get; set; }      // = on Details
    public string? MortageBankCode { get; set; }  // = on Details
    public string? RDReqIvDtlStatus { get; set; } // = on Details
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RDReqInvoiceDtlInput
{
    public string VIN { get; set; } = "";
    public string CarId { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string TypeRDReqIv { get; set; } = RDReqInvoiceConst.TypeReq.Dealer;
    public string MortageBankCode { get; set; } = "";
    public string? PGBankCode { get; set; }
    public string? PGBankCodeMonitor { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? AC_SpecDescription { get; set; }
}

public class RDReqInvoiceCreateReq
{
    public string? ReqIVNo { get; set; }
    public string? Remark { get; set; }
    public List<RDReqInvoiceDtlInput> Details { get; set; } = [];
}

public interface IRDReqInvoiceService
{
    Task<PagedResult<RDReqInvoice>> SearchAsync(RDReqInvoiceSearchFilter filter);
    Task<RDReqInvoice?> GetByIdAsync(int id);
    Task<RDReqInvoice?> GetByNoAsync(string reqIvNo);
    Task<string> GetSeqAsync();
    Task<RDReqInvoice> CreateHQAsync(RDReqInvoiceCreateReq req, string user);
    Task<RDReqInvoice> ApproveDtlHQAsync(string reqIvNo, string? vin, string user);
    Task<RDReqInvoice> DeleteDtlHQAsync(string reqIvNo, string vin, string carId, string user);
    Task DeleteHQAsync(string reqIvNo, string user);
    Task<byte[]> ExportExcelAsync(RDReqInvoiceSearchFilter filter);
}

public class RDReqInvoiceService(AppDbContext db) : IRDReqInvoiceService
{
    static RDReqInvoiceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<RDReqInvoice>> SearchAsync(RDReqInvoiceSearchFilter f)
    {
        var q = db.RDReqInvoices.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.ReqIVNo))
        {
            var k = f.ReqIVNo.Trim();
            q = q.Where(x => x.ReqIVNo == k);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.ReqIVStatus))
        {
            var k = f.ReqIVStatus.Trim();
            q = q.Where(x => x.ReqIVStatus == k);
        }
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
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.DealerCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.TypeRDReqIv))
        {
            var k = f.TypeRDReqIv.Trim();
            q = q.Where(x => x.Details.Any(d => d.TypeRDReqIv == k));
        }
        if (!string.IsNullOrWhiteSpace(f.MortageBankCode))
        {
            var k = f.MortageBankCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.MortageBankCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.RDReqIvDtlStatus))
        {
            var k = f.RDReqIvDtlStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.RDReqIvDtlStatus == k));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<RDReqInvoice>(items, total, idx, size);
    }

    public Task<RDReqInvoice?> GetByIdAsync(int id)
        => db.RDReqInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<RDReqInvoice?> GetByNoAsync(string reqIvNo)
    {
        var k = (reqIvNo ?? "").Trim();
        return db.RDReqInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqIVNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}RDIV";
        var existing = await db.RDReqInvoices.AsNoTracking()
            .Where(x => x.ReqIVNo.StartsWith(prefix))
            .Select(x => x.ReqIVNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<RDReqInvoice> CreateHQAsync(RDReqInvoiceCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.ReqIVNo) ? await GetSeqAsync() : req.ReqIVNo.Trim();
        if (no.Length < 3)
            throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidReqIVNo", "Số đề nghị giao hồ sơ (ReqIVNo) không hợp lệ.");
        if (await db.RDReqInvoices.AnyAsync(x => x.ReqIVNo == no))
            throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_ExistOther", $"Số đề nghị '{no}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_TableDetailBeBlank", "Danh sách xe đề nghị giao hồ sơ không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var master = new RDReqInvoice
            {
                ReqIVNo = no,
                Remark = req.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                ReqIVStatus = RDReqInvoiceConst.Status.Pending,
                DMReqStatus = RDReqInvoiceConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            };

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in req.Details)
            {
                var vin = (d.VIN ?? "").Trim();
                var carId = (d.CarId ?? "").Trim();
                if (string.IsNullOrWhiteSpace(vin))
                    throw new CarDomainException("ErridNDMSSales.RDReqInvoiceCreateHQ_DetailVINNullOrEmpty", "VIN không được trống.");
                if (string.IsNullOrWhiteSpace(carId))
                    throw new CarDomainException("ErridNDMSSales.RDReqInvoiceCreateHQ_DetailCarIdNullOrEmpty", "CarId không được trống.");
                if (string.IsNullOrWhiteSpace(d.DealerCode))
                    throw new CarDomainException("ErridNDMSSales.RDReqInvoiceCreateHQ_DetailDealerCodeNullOrEmpty", "DealerCode không được trống.");
                if (string.IsNullOrWhiteSpace(d.MortageBankCode))
                    throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidMortageBankCode", "Ngân hàng bàn giao tài sản (MortageBankCode) không được trống.");
                var typeReq = string.IsNullOrWhiteSpace(d.TypeRDReqIv) ? RDReqInvoiceConst.TypeReq.Dealer : d.TypeRDReqIv.Trim().ToUpperInvariant();
                if (typeReq != RDReqInvoiceConst.TypeReq.Dealer
                    && typeReq != RDReqInvoiceConst.TypeReq.Bank
                    && typeReq != RDReqInvoiceConst.TypeReq.BankBL
                    && typeReq != RDReqInvoiceConst.TypeReq.BankLC)
                    throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidTypeRDReqIv", "TypeRDReqIv phải là DEALER, BANK, BANKBL hoặc BANKLC.");

                if (!seen.Add($"{vin}|{carId}"))
                    throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_DuplicateKeyDetail", $"VIN/CarId '{vin}/{carId}' bị trùng.");

                var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
                if (car == null)
                    throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_CarIdNotFound", $"Không tìm thấy xe '{carId}'.", 404);

                var activeOther = await db.RDReqInvoiceDtls.AsNoTracking().AnyAsync(x =>
                    (x.CarId == carId || x.VIN == vin)
                    && x.RDReqIvDtlStatus != RDReqInvoiceConst.Status.Cancel
                    && x.RDReqIvDtlStatus != "R");
                if (activeOther)
                    throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_ExistOther", $"Xe '{carId}' đang có đề nghị giao hồ sơ chưa hủy/từ chối.", 409);

                var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
                if (carVin != null)
                {
                    if (!carVin.RedeemDate.HasValue)
                        throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidRedeemDate", $"VIN '{vin}' chưa có ngày giải chấp (RedeemDate).", 409);
                    if (!string.Equals(carVin.DocumentsStatus, "A", StringComparison.OrdinalIgnoreCase))
                        throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidDocumentsStatus", $"VIN '{vin}' phải có DocumentsStatus = 'A' (hiện tại: '{carVin.DocumentsStatus}').", 409);
                    if (!string.Equals(carVin.MortageBankCode, "HTC.HO", StringComparison.OrdinalIgnoreCase))
                        throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidMortageBankCode", $"VIN '{vin}' phải thuộc MortageBankCode = 'HTC.HO' (hiện tại: '{carVin.MortageBankCode}').", 409);
                    if (carVin.MortageEndDate.HasValue)
                        throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_InvalidMortageEndDate", $"VIN '{vin}' đã có ngày giao hồ sơ (MortageEndDate).", 409);
                    if (await db.CarDocReqDetails.AsNoTracking().AnyAsync(x => x.VIN == vin)
                        && !await db.CarDocReqDetails.AsNoTracking().AnyAsync(x => x.VIN == vin && x.DRDtlStatus == "A2"))
                        throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_RD_ReqInvoiceDtl_Normal_A2", $"VIN '{vin}' chưa có đề nghị giấy tờ trạng thái A2.", 409);
                }

                master.Details.Add(new RDReqInvoiceDtl
                {
                    ReqIVNo = no,
                    VIN = vin,
                    CarId = carId,
                    DealerCode = d.DealerCode.Trim(),
                    DealerName = d.DealerName?.Trim(),
                    TypeRDReqIv = typeReq,
                    MortageBankCode = d.MortageBankCode.Trim(),
                    PGBankCode = d.PGBankCode?.Trim(),
                    PGBankCodeMonitor = d.PGBankCodeMonitor?.Trim(),
                    GuaranteeNo = d.GuaranteeNo?.Trim(),
                    AC_SpecDescription = d.AC_SpecDescription?.Trim() ?? car.SpecDescription,
                    DlrCtrNo = car.DlrCtrNo,
                    FlagDealerContractDMS40 = car.FlagDealerContractDMS40,
                    RDReqIvDtlStatus = RDReqInvoiceConst.Status.Pending
                });
            }

            db.RDReqInvoices.Add(master);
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

    public async Task<RDReqInvoice> ApproveDtlHQAsync(string reqIvNo, string? vin, string user)
    {
        var k = (reqIvNo ?? "").Trim();
        var master = await db.RDReqInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqIVNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_NotExistRD_ReqInvoiceDtl", $"Không tìm thấy đề nghị '{k}'.", 404);

        var targets = string.IsNullOrWhiteSpace(vin)
            ? master.Details.Where(d => d.RDReqIvDtlStatus == RDReqInvoiceConst.Status.Pending).ToList()
            : master.Details.Where(d => d.VIN == vin.Trim()).ToList();

        if (targets.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqInvoiceDtlNotFound", $"Không tìm thấy chi tiết hợp lệ trong đề nghị '{k}'.", 404);
        if (targets.Any(d => d.RDReqIvDtlStatus != RDReqInvoiceConst.Status.Pending))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqInvoiceDtl_RDReqIvDtlStatusNotMatched", "Chi tiết phải ở trạng thái P mới được duyệt.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            foreach (var d in targets)
            {
                d.RDReqIvDtlStatus = RDReqInvoiceConst.Status.Approved;
                d.ApprovedDate = now;
                d.ApprovedBy = user;
            }
            if (master.Details.All(d => d.RDReqIvDtlStatus == RDReqInvoiceConst.Status.Approved))
            {
                master.ReqIVStatus = RDReqInvoiceConst.Status.Approved;
                master.DMReqStatus = RDReqInvoiceConst.Status.Approved;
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

    public async Task<RDReqInvoice> DeleteDtlHQAsync(string reqIvNo, string vin, string carId, string user)
    {
        var k = (reqIvNo ?? "").Trim();
        var master = await db.RDReqInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqIVNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_NotExistRD_ReqInvoiceDtl", $"Không tìm thấy đề nghị '{k}'.", 404);
        var dtl = master.Details.FirstOrDefault(d => d.VIN == vin.Trim() && d.CarId == carId.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqInvoiceDtlNotFound", "Không tìm thấy chi tiết cần xóa.", 404);
        if (dtl.RDReqIvDtlStatus != RDReqInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqInvoiceDtl_RDReqIvDtlStatusNotMatched", "Chỉ chi tiết trạng thái P mới được xóa.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            master.Details.Remove(dtl);
            db.RDReqInvoiceDtls.Remove(dtl);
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

    public async Task DeleteHQAsync(string reqIvNo, string user)
    {
        var k = (reqIvNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.RDReqInvoiceDeleteHQ_ReqIVNoNullOrEmpty", "Số đề nghị không được trống.");
        var master = await db.RDReqInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqIVNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.RD_ReqInvoice_Create_NotExistRD_ReqInvoiceDtl", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (master.ReqIVStatus != RDReqInvoiceConst.Status.Pending || master.Details.Any(d => d.RDReqIvDtlStatus != RDReqInvoiceConst.Status.Pending))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_RD_ReqInvoiceDtl_RDReqIvDtlStatusNotMatched", $"Chỉ đề nghị trạng thái P mới được xóa (hiện tại: {master.ReqIVStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.RDReqInvoices.Remove(master);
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

    public async Task<byte[]> ExportExcelAsync(RDReqInvoiceSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("RD_ReqInvoice");
        string[] headers = ["Số ĐN Giao HS", "Trạng thái", "Số xe", "Ngày tạo", "Người duyệt", "Ghi chú"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.ReqIVNo;
            ws.Cells[r, 2].Value = x.ReqIVStatus;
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
